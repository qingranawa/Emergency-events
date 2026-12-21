#!/usr/bin/env bash
set -euo pipefail

server_path="${1:?usage: install_scpsl_server.sh <install-path>}"
steamcmd_path="${RUNNER_TEMP:?RUNNER_TEMP is required}/steamcmd"
archive="${RUNNER_TEMP}/steamcmd_linux.tar.gz"
mkdir -p "$server_path" "$steamcmd_path"
curl -fsSL --retry 3 --retry-delay 2 \
  https://steamcdn-a.akamaihd.net/client/installer/steamcmd_linux.tar.gz \
  -o "$archive"
tar -xzf "$archive" -C "$steamcmd_path"
steamcmd="$steamcmd_path/linux64/steamcmd"
[[ -x "$steamcmd" ]] || { echo "Valve SteamCMD Linux client not found after extraction" >&2; exit 1; }

attempt=1
while :; do
  set +e
  "$steamcmd" +force_install_dir "$server_path" +login anonymous +app_update 996560 validate +quit
  result=$?
  set -e
  if [[ "$result" == 42 && "$attempt" == 1 ]]; then
    attempt=2
    continue
  fi
  [[ "$result" == 0 ]] || { echo "SteamCMD failed with exit code $result" >&2; exit "$result"; }
  break
done

managed="$server_path/SCPSL_Data/Managed"
for assembly in Assembly-CSharp.dll UnityEngine.CoreModule.dll MEC.dll; do
  [[ -s "$managed/$assembly" ]] || { echo "Official SCP:SL server assembly is missing: $managed/$assembly" >&2; exit 1; }
done
mkdir -p "$server_path/.steam/sdk64"
cp "$steamcmd_path/linux64/steamclient.so" "$server_path/.steam/sdk64/steamclient.so"
printf 'SL_REFERENCES=%s\n' "$managed" >> "${GITHUB_ENV:?GITHUB_ENV is required}"
if [[ -n "${GITHUB_STEP_SUMMARY:-}" ]]; then
  printf '\n- Official SteamCMD SCP:SL app 996560 installed in the Linux runner; managed API references remained local to the job.\n' >> "$GITHUB_STEP_SUMMARY"
fi
printf 'SCPSL_SERVER_PATH=%s\n' "$server_path" >> "${GITHUB_ENV:?GITHUB_ENV is required}"
