#!/usr/bin/env bash
set -euo pipefail
tag="${1:?expected version tag, such as v0.1.0}"
version="${tag#v}"
[[ "$tag" =~ ^v[0-9]+\.[0-9]+\.[0-9]+$ ]] || { echo "Invalid release tag: $tag" >&2; exit 1; }
project_version="$(python3 -c 'import xml.etree.ElementTree as E; print(E.parse("EmergencyEvents.csproj").findtext(".//Version"))')"
plugin_version="$(python3 - <<'PY'
import re
from pathlib import Path
text = Path("Plugin.cs").read_text(encoding="utf-8-sig")
match = re.search(r"Version\s*=>\s*new Version\(([^)]*)\)", text)
if not match:
    raise SystemExit("Plugin.Version was not found")
print(".".join(value.strip() for value in match.group(1).split(",")))
PY
)"
[[ "$version" == "$project_version" && "$version" == "$plugin_version" ]] || {
  echo "Tag $version must match csproj $project_version and Plugin.Version $plugin_version" >&2
  exit 1
}
echo "Release version $version matches project and plugin metadata."
