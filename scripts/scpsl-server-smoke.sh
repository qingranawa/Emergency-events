#!/usr/bin/env bash
set -euo pipefail

server_path="${SCPSL_SERVER_PATH:?SCPSL_SERVER_PATH must point at the job-local official SCP:SL server install}"
managed="${SL_REFERENCES:-$server_path/SCPSL_Data/Managed}"
exiled_version="9.14.2"
exiled_sha256="127d0173e0fffa23dfd9f4f87c0bf39eb5d373a1933b137c4862c5e4f9745976"
run_root="${RUNNER_TEMP:?RUNNER_TEMP is required}/scpsl-smoke"
framework_archive="$run_root/Exiled.tar.gz"
framework_root="$run_root/framework"
server_home="$run_root/home"
server_log="artifacts/scpsl-server.log"

[[ -d "$managed" ]] || { echo "SCP:SL managed assemblies not found under $managed" >&2; exit 1; }
export SL_REFERENCES="$managed"
mkdir -p "$framework_root" "$server_home/.config" artifacts

curl -fsSL --retry 3 --retry-delay 2 \
  "https://github.com/ExMod-Team/EXILED/releases/download/v${exiled_version}/Exiled.tar.gz" \
  -o "$framework_archive"
printf '%s  %s\n' "$exiled_sha256" "$framework_archive" | sha256sum --check --status || {
  echo "EXILED ${exiled_version} official release archive checksum did not match" >&2
  exit 1
}
tar -xzf "$framework_archive" -C "$framework_root"
exiled_api_dir="$framework_root/SCP Secret Laboratory/LabAPI/dependencies/global"
[[ -s "$exiled_api_dir/Exiled.API.dll" ]] || { echo "EXILED API is missing from the pinned release archive" >&2; exit 1; }

dotnet restore EmergencyEvents.csproj --locked-mode
dotnet build EmergencyEvents.csproj -c Release --no-restore -warnaserror
dotnet build RuntimeHarness/RuntimeHarness.csproj -c Release -p:ExiledReferences="$exiled_api_dir"

cp -a "$framework_root/SCP Secret Laboratory" "$server_home/.config/"
cp -a "$framework_root/EXILED" "$server_home/.config/"
mkdir -p "$server_home/.steam/sdk64"
cp "$server_path/.steam/sdk64/steamclient.so" "$server_home/.steam/sdk64/steamclient.so"
plugin_dir="$server_home/.config/EXILED/Plugins"
mkdir -p "$plugin_dir"
cp bin/Release/net48/EmergencyEvents.dll "$plugin_dir/EmergencyEvents.dll"
export HOME="$server_home"

input_pipe="$run_root/server.stdin"
server_pid=''
cleanup() {
  if [[ -n "$server_pid" ]]; then
    printf 'EXIT\n' >&3 2>/dev/null || true
    for _ in {1..15}; do
      if ! ps -p "$server_pid" >/dev/null 2>&1; then break; fi
      sleep 1
    done
    if ps -p "$server_pid" >/dev/null 2>&1; then
      kill -TERM -- "-$server_pid" 2>/dev/null || true
      sleep 2
      kill -KILL -- "-$server_pid" 2>/dev/null || true
    fi
    wait "$server_pid" 2>/dev/null || true
  fi
  exec 3>&- || true
  [[ ! -p "$input_pipe" ]] || unlink "$input_pipe"
}
trap cleanup EXIT

mkfifo "$input_pipe"
setsid "$server_path/LocalAdmin" 7777 < "$input_pipe" > "$server_log" 2>&1 &
server_pid=$!
exec 3<>"$input_pipe"

expected='[EmergencyEvents] Plugin enabled; Round Core handlers registered.'
deadline=$((SECONDS + 300))
while (( SECONDS < deadline )); do
  if grep -Fq "$expected" "$server_log"; then
    echo "Dedicated server loaded EmergencyEvents from EXILED ${exiled_version}."
    if [[ -n "${GITHUB_STEP_SUMMARY:-}" ]]; then
      printf '\n- Real dedicated-server smoke: SCP:SL reached EXILED plugin enable for EmergencyEvents (EXILED %s).\n' "$exiled_version" >> "$GITHUB_STEP_SUMMARY"
    fi
    exit 0
  fi
  server_state="$(ps -p "$server_pid" -o stat= 2>/dev/null || true)"
  if [[ -z "$server_state" || "$server_state" == Z* ]]; then
    echo "SCP:SL dedicated server exited before EmergencyEvents enabled." >&2
    tail -n 120 "$server_log" >&2 || true
    exit 1
  fi
  sleep 5
done

echo "Timed out waiting for the EmergencyEvents enable log from the dedicated server." >&2
tail -n 120 "$server_log" >&2 || true
exit 1
