#!/usr/bin/env bash
set -euo pipefail

: "${RUNNER_TEMP:?RUNNER_TEMP is required}"
: "${SL_REFERENCES:?Install the official SCP:SL server before checking the latest EXILED API}"

latest_version="$(python3 - <<'PY'
import json
import re
import urllib.request

request = urllib.request.Request(
    "https://api.github.com/repos/ExMod-Team/EXILED/releases/latest",
    headers={"Accept": "application/vnd.github+json", "User-Agent": "EmergencyEvents-compatibility-watch"},
)
with urllib.request.urlopen(request, timeout=20) as response:
    release = json.load(response)
version = release.get("tag_name", "").removeprefix("v")
if not re.fullmatch(r"\d+\.\d+\.\d+", version):
    raise SystemExit(f"Unexpected official EXILED release tag: {release.get('tag_name')!r}")
print(version)
PY
)"

source_dir="$RUNNER_TEMP/exiled-api-check"
rm -rf "$source_dir"
mkdir -p "$source_dir"
git archive HEAD | tar -x -C "$source_dir"
python3 - "$source_dir/EmergencyEvents.csproj" "$latest_version" <<'PY'
import re
import sys
from pathlib import Path

path = Path(sys.argv[1])
text = path.read_text(encoding="utf-8-sig")
updated, count = re.subn(
    r'(<PackageReference Include="ExMod\.Exiled" Version=")[^"]+("\s*/>)',
    rf"\g<1>{sys.argv[2]}\g<2>",
    text,
)
if count != 1:
    raise SystemExit(f"Expected one ExMod.Exiled reference, found {count}")
path.write_text(updated, encoding="utf-8-sig")
PY

project="$source_dir/EmergencyEvents.csproj"
dotnet restore "$project" -p:NuGetAuditLevel=low -warnaserror
dotnet build "$project" -c Release --no-restore -warnaserror -p:SL_REFERENCES="$SL_REFERENCES"
if [[ -n "${GITHUB_STEP_SUMMARY:-}" ]]; then
  printf '\n- Latest official EXILED API compile: source compiled against EXILED %s and the current official SCP:SL server Managed assemblies in a temporary checkout. Production dependency files were not changed; this is compile evidence only, not a latest-runtime smoke.\n' "$latest_version" >> "$GITHUB_STEP_SUMMARY"
fi
echo "EmergencyEvents compiled against the latest official EXILED API ${latest_version} in a temporary checkout."
