#!/usr/bin/env bash
set -euo pipefail

server_path="${1:?usage: install_scpsl_server.sh <install-path>}"
install_root="$server_path"
steamcmd_path="${RUNNER_TEMP:?RUNNER_TEMP is required}/steamcmd"
archive="${RUNNER_TEMP}/steamcmd_linux.tar.gz"
mkdir -p "$server_path" "$steamcmd_path"
curl -fsSL --retry 3 --retry-delay 2 \
  https://steamcdn-a.akamaihd.net/client/installer/steamcmd_linux.tar.gz \
  -o "$archive"
tar -xzf "$archive" -C "$steamcmd_path"
steamcmd="$steamcmd_path/linux64/steamcmd"
bootstrap="$steamcmd_path/steamcmd.sh"
[[ -x "$bootstrap" ]] || { echo "Valve SteamCMD Linux bootstrap script not found after extraction" >&2; exit 1; }
for attempt in 1 2 3; do
  set +e
  "$bootstrap" +quit
  bootstrap_result=$?
  set -e
  [[ -x "$steamcmd" ]] && break
  if [[ "$bootstrap_result" != 0 && "$bootstrap_result" != 42 ]]; then
    echo "Valve SteamCMD bootstrap failed with exit code $bootstrap_result" >&2
    exit "$bootstrap_result"
  fi
  if [[ "$attempt" != 3 ]]; then sleep 5; fi
done
[[ -x "$steamcmd" ]] || { echo "Valve SteamCMD did not install its Linux 64-bit client" >&2; exit 1; }

preflight_log="$RUNNER_TEMP/scpsl-app-info.log"
preflight_result=1
for attempt in 1 2 3; do
  set +e
  "$steamcmd" +login anonymous +app_info_update 1 +app_info_print 996560 +quit > "$preflight_log" 2>&1
  preflight_result=$?
  set -e
  [[ "$preflight_result" == 0 ]] && break
  sleep 5
done
[[ "$preflight_result" == 0 ]] || { echo "SteamCMD could not fetch public app metadata (exit $preflight_result)" >&2; tail -n 80 "$preflight_log" >&2 || true; exit "$preflight_result"; }

managed=''
install_log="$RUNNER_TEMP/scpsl-install.log"
server_ready() {
  assembly="$(find "$install_root" -type f -name UnityEngine.CoreModule.dll -print -quit)"
  [[ -n "$assembly" ]] || return 1
  managed="${assembly%/*}"
  [[ "${managed##*/}" == Managed && "$(basename "$(dirname "$managed")")" == *_Data ]] || return 1
  server_path="$(dirname "$(dirname "$managed")")"
  [[ -x "$server_path/LocalAdmin" ]] || return 1
  for assembly in Assembly-CSharp-firstpass.dll UnityEngine.CoreModule.dll UnityEngine.PhysicsModule.dll Mirror.dll; do
    [[ -s "$managed/$assembly" ]] || return 1
  done
}
ready=false
for attempt in 1 2 3; do
  set +e
  "$steamcmd" +force_install_dir "$server_path" +login anonymous +app_update 996560 validate +quit 2>&1 | tee "$install_log"
  result=${PIPESTATUS[0]}
  set -e
  if server_ready; then
    ready=true
    break
  fi
  if [[ "$attempt" != 3 ]]; then sleep 5; fi
done
if [[ "$ready" != true ]]; then
  echo "Official SCP:SL app 996560 did not install the required Managed assemblies under $install_root (last SteamCMD exit $result)" >&2
  find "$install_root" -type f \( -name 'Assembly-CSharp*.dll' -o -name 'UnityEngine.CoreModule.dll' -o -name 'UnityEngine.PhysicsModule.dll' -o -name 'Mirror.dll' -o -name 'MEC.dll' -o -name 'LocalAdmin' \) -print >&2 || true
  tail -n 120 "$install_log" >&2 || true
  exit 1
fi
mkdir -p "$server_path/.steam/sdk64"
cp "$steamcmd_path/linux64/steamclient.so" "$server_path/.steam/sdk64/steamclient.so"
printf 'SL_REFERENCES=%s\n' "$managed" >> "${GITHUB_ENV:?GITHUB_ENV is required}"
if [[ -n "${GITHUB_STEP_SUMMARY:-}" ]]; then
  printf '\n- Official SteamCMD SCP:SL app 996560 installed in the Linux runner; managed API references remained local to the job.\n' >> "$GITHUB_STEP_SUMMARY"
fi
printf 'SCPSL_SERVER_PATH=%s\n' "$server_path" >> "${GITHUB_ENV:?GITHUB_ENV is required}"
