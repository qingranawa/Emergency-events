#!/usr/bin/env bash
set -euo pipefail
tag="${1:?expected release tag}"
version="${tag#v}"
output="artifacts/release"
assembly="bin/Release/net48/EmergencyEvents.dll"
rm -rf "$output"
mkdir -p "$output/package"
[[ -s "$assembly" ]] || { echo "Release assembly missing: $assembly" >&2; exit 1; }
cp "$assembly" "$output/package/EmergencyEvents.dll"
dotnet run --project scripts/AssemblyValidation/AssemblyValidation.csproj -c Release -- "$assembly" "$version"
cat > "$output/package/README.txt" <<'EOF'
EmergencyEvents SCP:SL plugin

Install EmergencyEvents.dll into the EXILED plugins directory on a server running the declared EXILED baseline.
EXILED and SCP:SL game assemblies are supplied by the server and are intentionally not bundled.
EOF
python3 - "$output/package/EmergencyEvents.dll" "$tag" <<'PY'
import sys
import struct
from pathlib import Path
p = Path(sys.argv[1])
data = p.read_bytes()
if len(data) < 256 or data[:2] != b"MZ":
    raise SystemExit("Output is not a valid PE assembly")
pe = struct.unpack_from("<I", data, 0x3c)[0]
if data[pe:pe+4] != b"PE\0\0":
    raise SystemExit("Invalid PE signature")
print(f"Validated non-empty PE image for release {sys.argv[2]} ({len(data)} bytes).")
PY
if find "$output/package" -type f | grep -Ei '\.(pdb|deps\.json|runtimeconfig\.json|dll\.config)$|Assembly-CSharp|UnityEngine|Exiled|LabAPI|test' >/dev/null; then
  echo "Prohibited dependency, debug, test, or server file in package" >&2
  exit 1
fi
(cd "$output/package" && zip -q -r "../EmergencyEvents-${tag}.zip" .)
sha256sum "$output/EmergencyEvents-${tag}.zip" > "$output/SHA256SUMS"
dotnet tool install CycloneDX --version 6.3.2 --tool-path .tools >/dev/null
.tools/dotnet-CycloneDX EmergencyEvents.csproj -o "$output" -fn emergency-events.cdx.json
[[ -s "$output/emergency-events.cdx.json" ]] || { echo "SBOM generation failed" >&2; exit 1; }
printf 'tag=%s\ncommit=%s\n' "$tag" "${GITHUB_SHA:-unknown}" > "$output/BUILD-INFO.txt"
echo "Package, SHA-256 manifest, and CycloneDX SBOM created in $output."
