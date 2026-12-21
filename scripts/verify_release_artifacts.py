"""Verify the exact release asset set without executing its contents."""

import argparse
import hashlib
import json
from pathlib import Path
import re
import stat
import sys
import zipfile


def verify(folder: Path, tag: str, source_sha: str) -> None:
    if not re.fullmatch(r"v[0-9]+\.[0-9]+\.[0-9]+", tag):
        raise ValueError("invalid release tag")
    if not re.fullmatch(r"[0-9a-f]{40}", source_sha):
        raise ValueError("invalid verified commit")
    zip_name = f"EmergencyEvents-{tag}.zip"
    entries = list(folder.iterdir())
    expected = {zip_name, "SHA256SUMS", "emergency-events.cdx.json", "BUILD-INFO.txt"}
    if {entry.name for entry in entries} != expected or any(
        not stat.S_ISREG(entry.lstat().st_mode) for entry in entries
    ):
        raise ValueError("release assets must be exactly four regular files")
    with (folder / zip_name).open("rb") as stream:
        checksum = hashlib.file_digest(stream, "sha256").hexdigest()
    if (folder / "SHA256SUMS").read_text(encoding="ascii") != f"{checksum}  {zip_name}\n":
        raise ValueError("ZIP checksum or asset basename does not match SHA256SUMS")
    if (folder / "BUILD-INFO.txt").read_text(encoding="ascii") != (
        f"tag={tag}\ncommit={source_sha}\n"
    ):
        raise ValueError("release metadata does not match the tag and verified commit")
    sbom = json.loads((folder / "emergency-events.cdx.json").read_text(encoding="utf-8"))
    if not isinstance(sbom, dict) or sbom.get("bomFormat") != "CycloneDX" or not sbom.get("specVersion"):
        raise ValueError("expected a CycloneDX SBOM")
    with zipfile.ZipFile(folder / zip_name) as archive:
        members = archive.infolist()
        if len(members) != 2 or {item.filename for item in members} != {
            "EmergencyEvents.dll", "README.txt"
        }:
            raise ValueError("ZIP must contain exactly the plugin DLL and install note")
        for item in members:
            kind = stat.S_IFMT(item.external_attr >> 16)
            if item.is_dir() or item.flag_bits & 1 or kind not in (0, stat.S_IFREG) or not item.file_size:
                raise ValueError("ZIP member must be an unencrypted non-empty regular file")
        if archive.testzip() is not None:
            raise ValueError("invalid ZIP member contents")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("folder", type=Path)
    parser.add_argument("tag")
    parser.add_argument("source_sha")
    args = parser.parse_args()
    try:
        verify(args.folder, args.tag, args.source_sha)
    except (OSError, ValueError, zipfile.BadZipFile) as err:
        sys.exit(f"Release asset check failed: {err}")
    print("Release assets match the expected files, checksums, tag and commit.")
