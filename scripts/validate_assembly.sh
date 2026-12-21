#!/usr/bin/env bash
set -euo pipefail

assembly="${1:-bin/Release/net48/EmergencyEvents.dll}"
expected_version="${2:-$(python3 -c 'import xml.etree.ElementTree as E; print(E.parse("EmergencyEvents.csproj").findtext(".//Version"))')}"
validator="scripts/AssemblyValidation/AssemblyValidation.csproj"

dotnet restore "$validator" --locked-mode
dotnet run --project "$validator" -c Release --no-restore -- "$assembly" "$expected_version"
