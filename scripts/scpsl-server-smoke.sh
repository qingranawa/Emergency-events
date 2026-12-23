#!/usr/bin/env bash
set -euo pipefail

require_isolated_netns="${SCPSL_REQUIRE_ISOLATED_NETNS:-0}"
authorized_test_eula="${EE8_AUTHORIZED_TEST_EULA:-0}"
# Neither inherited acceptance nor the scoped request goes to downloads/builds.
unset ACCEPT_SCPSL_EULA EE8_AUTHORIZED_TEST_EULA
if [[ "$require_isolated_netns" != 0 && "$require_isolated_netns" != 1 ]] ||
   [[ "$authorized_test_eula" != 0 && "$authorized_test_eula" != 1 ]]; then
  echo "SCP:SL smoke isolation and authorization flags must be 0 or 1." >&2
  exit 1
fi
if [[ "$authorized_test_eula" == 1 && "$require_isolated_netns" != 1 ]]; then
  echo "An authorized SCP:SL test requires SCPSL_REQUIRE_ISOLATED_NETNS=1." >&2
  exit 1
fi

if [[ "$require_isolated_netns" == 1 ]]; then
  launcher="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd -P)/scpsl-loopback-launch.py"
  if ! command -v unshare >/dev/null || ! command -v python3 >/dev/null || [[ ! -r "$launcher" ]]; then
    echo "Required SCP:SL isolation cannot be prepared; refusing to start LocalAdmin." >&2
    exit 1
  fi
  outer_netns="$(readlink /proc/self/ns/net)"
  outer_userns="$(readlink /proc/self/ns/user)"
fi

server_path="${SCPSL_SERVER_PATH:?SCPSL_SERVER_PATH must point at the job-local official SCP:SL server install}"
managed="${SL_REFERENCES:-$server_path/SCPSL_Data/Managed}"
exiled_version="9.14.2"
exiled_sha256="127d0173e0fffa23dfd9f4f87c0bf39eb5d373a1933b137c4862c5e4f9745976"
run_root="${RUNNER_TEMP:?RUNNER_TEMP is required}/scpsl-smoke"
framework_archive="$run_root/Exiled.tar.gz"
framework_root="$run_root/framework"
server_log="artifacts/scpsl-server.log"

[[ -d "$managed" ]] || { echo "SCP:SL managed assemblies not found under $managed" >&2; exit 1; }
# LocalAdmin's hoster policy can override HOME and put consent in the install.
hoster_policy="$server_path/hoster_policy.txt"
if [[ -e "$hoster_policy" || -L "$hoster_policy" ]]; then
  if grep -Fqi 'gamedir_for_configs: true' "$hoster_policy"; then
    echo "SCP:SL hoster policy redirects LocalAdmin configuration into the game install." >&2
    exit 1
  elif [[ $? != 1 ]]; then
    echo "SCP:SL hoster policy could not be safely read." >&2
    exit 1
  fi
fi
export SL_REFERENCES="$managed"
mkdir -p "$framework_root" artifacts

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

# Northwood persists acceptance in LocalAdmin's config, even when passed via env.
server_home="$(mktemp -d "$run_root/home.XXXXXX")"
input_pipe="$server_home/server.stdin"
server_pid=''
cleanup() {
  if [[ -n "$server_pid" ]]; then
    printf 'EXIT\n' >&3 2>/dev/null || true
    for _ in {1..15}; do
      if ! ps -p "$server_pid" >/dev/null 2>&1; then break; fi
      sleep 1
    done
    # Kill remaining group members even if LocalAdmin already exited.
    if kill -0 -- "-$server_pid" 2>/dev/null; then
      kill -TERM -- "-$server_pid" 2>/dev/null || true
      sleep 2
      kill -KILL -- "-$server_pid" 2>/dev/null || true
    fi
    wait "$server_pid" 2>/dev/null || true
  fi
  exec 3>&- || true
  [[ ! -p "$input_pipe" ]] || unlink "$input_pipe"
  rm -rf -- "$server_home"
}
trap cleanup EXIT
trap 'exit 130' INT
trap 'exit 143' TERM

mkdir -p "$server_home/.config" "$server_home/.steam/sdk64"
cp -a "$framework_root/SCP Secret Laboratory" "$server_home/.config/"
cp -a "$framework_root/EXILED" "$server_home/.config/"
cp "$server_path/.steam/sdk64/steamclient.so" "$server_home/.steam/sdk64/steamclient.so"
plugin_dir="$server_home/.config/EXILED/Plugins"
mkdir -p "$plugin_dir"
cp bin/Release/net48/EmergencyEvents.dll "$plugin_dir/EmergencyEvents.dll"
export HOME="$server_home" XDG_CONFIG_HOME="$server_home/.config"

: > "$server_log"
mkfifo "$input_pipe"
if [[ "$require_isolated_netns" == 1 ]]; then
  # Dependencies were prepared above. Only this server launch has a private network.
  (cd "$server_path" && exec setsid unshare --user --map-root-user --net -- \
    python3 "$launcher" "$outer_netns" "$outer_userns" "$authorized_test_eula") \
    < "$input_pipe" > "$server_log" 2>&1 &
else
  # LocalAdmin resolves the game executable relative to its working directory.
  (cd "$server_path" && exec setsid ./LocalAdmin 7777) < "$input_pipe" > "$server_log" 2>&1 &
fi
server_pid=$!
exec 3<>"$input_pipe"

expected='[EmergencyEvents] Plugin enabled; Round Core handlers registered.'
deadline=$((SECONDS + 300))
while (( SECONDS < deadline )); do
  if grep -Fq "$expected" "$server_log"; then
    if [[ "$require_isolated_netns" == 1 ]] &&
       ! grep -Fq 'SCP:SL launch verified a fresh loopback-only network namespace.' "$server_log"; then
      echo "The isolated server log is missing its required namespace proof." >&2
      exit 1
    fi
    echo "Dedicated server loaded EmergencyEvents from EXILED ${exiled_version}."
    if [[ -n "${GITHUB_STEP_SUMMARY:-}" ]]; then
      printf '\n- Real dedicated-server smoke: SCP:SL reached EXILED plugin enable for EmergencyEvents (EXILED %s).\n' "$exiled_version" >> "$GITHUB_STEP_SUMMARY"
    fi
    exit 0
  fi
  if grep -Fq 'Do you accept the EULA? [yes/no]' "$server_log"; then
    echo "LocalAdmin is waiting for interactive acceptance of the SCP:SL EULA; the smoke test will not accept terms on the operator's behalf." >&2
    tail -n 120 "$server_log" >&2 || true
    exit 1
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
