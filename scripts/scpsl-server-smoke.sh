#!/usr/bin/env bash
set -euo pipefail
server="${SCPSL_SERVER_PATH:?SCPSL_SERVER_PATH must point at a privately installed SCP:SL dedicated server}"
managed="$server/SCPSL_Data/Managed"
[[ -d "$managed" ]] || { echo "SCP:SL managed assemblies not found under $managed" >&2; exit 1; }
export SL_REFERENCES="$managed"
dotnet restore EmergencyEvents.csproj --locked-mode
dotnet build EmergencyEvents.csproj -c Release --no-restore -warnaserror
dotnet build RuntimeHarness/RuntimeHarness.csproj -c Release
echo "Compile smoke passed against local server assemblies. This script does not start or exercise a multiplayer server."
