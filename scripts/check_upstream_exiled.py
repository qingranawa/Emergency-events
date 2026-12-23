#!/usr/bin/env python3
"""Compare the pinned EXILED dependency with the official latest release."""
import json
import os
import re
import urllib.request
import xml.etree.ElementTree as ET
from pathlib import Path

project = ET.parse(Path(__file__).resolve().parents[1] / "EmergencyEvents.csproj").getroot()
current = next(
    item.attrib["Version"]
    for item in project.findall(".//PackageReference")
    if item.attrib.get("Include") == "ExMod.Exiled"
)
request = urllib.request.Request(
    "https://api.github.com/repos/ExMod-Team/EXILED/releases/latest",
    headers={"Accept": "application/vnd.github+json", "User-Agent": "EmergencyEvents-compatibility-watch"},
)
with urllib.request.urlopen(request, timeout=20) as response:
    release = json.load(response)
latest_tag = release.get("tag_name", "")
latest = latest_tag.removeprefix("v")
if not re.fullmatch(r"\d+\.\d+\.\d+", latest):
    raise SystemExit(f"Unexpected EXILED release tag: {latest_tag!r}")

def parsed(version: str) -> tuple[int, int, int]:
    if not re.fullmatch(r"\d+\.\d+\.\d+", version):
        raise SystemExit(f"Unexpected pinned EXILED version: {version!r}")
    return tuple(int(part) for part in version.split("."))

if parsed(latest) > parsed(current):
    status = f"REVIEW REQUIRED: official EXILED {latest} is newer than pinned {current}; no automatic dependency upgrade was made."
    print(f"::notice title=EXILED update available::{status}")
else:
    status = f"Pinned EXILED {current} is at or ahead of official latest release {latest}."
    print(status)

summary = (
    "## EXILED compatibility watch\n\n"
    f"- Pinned package: `{current}`\n"
    f"- Latest official release: [{latest_tag}]({release.get('html_url', '')})\n"
    f"- Published: {release.get('published_at', 'unknown')}\n"
    f"- Assessment: {status}\n"
    "- The compatibility workflow separately installs the current official SCP:SL server build and runs a bounded real plugin-load smoke with the pinned EXILED runtime. This assesses the current build only and does not promote it as a production dependency.\n"
)
summary_path = os.environ.get("GITHUB_STEP_SUMMARY")
if summary_path:
    with open(summary_path, "a", encoding="utf-8") as output:
        output.write(summary)
