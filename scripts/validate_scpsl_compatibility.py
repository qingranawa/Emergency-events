#!/usr/bin/env python3
"""Check repository declarations without claiming runtime compatibility."""
import argparse
import re
import sys
import xml.etree.ElementTree as ET
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
PROJECT = ROOT / "EmergencyEvents.csproj"
PLUGIN = ROOT / "Plugin.cs"

def fail(message: str) -> None:
    print(f"ERROR: {message}", file=sys.stderr)
    raise SystemExit(1)

def main() -> None:
    parser = argparse.ArgumentParser()
    parser.add_argument("--references", action="store_true")
    parser.add_argument("--report", action="store_true")
    args = parser.parse_args()
    root = ET.parse(PROJECT).getroot()
    target = root.findtext(".//TargetFramework")
    assembly = root.findtext(".//AssemblyName")
    version = root.findtext(".//Version")
    packages = {node.attrib["Include"]: node.attrib.get("Version") for node in root.findall(".//PackageReference")}
    plugin = PLUGIN.read_text(encoding="utf-8-sig")
    required = re.search(r"RequiredExiledVersion\s*=>\s*new Version\(([^)]*)\)", plugin)
    plugin_version = re.search(r"Version\s*=>\s*new Version\(([^)]*)\)", plugin)
    if target != "net48":
        fail(f"Expected existing plugin target net48; got {target!r}")
    if assembly != "EmergencyEvents":
        fail(f"Unexpected plugin assembly name: {assembly!r}")
    if packages.get("ExMod.Exiled") != "9.14.2":
        fail("ExMod.Exiled NuGet baseline must be explicitly pinned to 9.14.2")
    if required is None or ", ".join(part.strip() for part in required.group(1).split(",")) != "9, 14, 2":
        fail("Plugin.RequiredExiledVersion does not match the NuGet baseline 9.14.2")
    if plugin_version is None:
        fail("Plugin.Version declaration is missing")
    code_version = ".".join(part.strip() for part in plugin_version.group(1).split(","))
    if code_version != version:
        fail(f"Plugin.Version ({code_version}) and project Version ({version}) differ")
    if args.references:
        for item in root.findall(".//Reference"):
            if item.findtext("Private", default="true").lower() != "false":
                fail(f"Game/server reference {item.attrib.get('Include')} must not be copied to release output")
    print(f"Declared baseline: .NET Framework {target}, {assembly} {version}, EXILED {packages['ExMod.Exiled']}")
    if args.report:
        print("Game baseline: SCP:SL 14.2.7 is recorded by the publicized game assembly in the pinned EXILED package; CI also smokes the current public dedicated-server build.")
        print("EXILED API: compile-time package baseline only; no historical public API baseline is available for break detection.")
        print("New upstream versions are evaluated against the current public server by scheduled smoke CI; a pass applies to that build only and never upgrades the pinned production dependency.")

if __name__ == "__main__":
    main()
