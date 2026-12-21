#!/usr/bin/env python3
"""Check event subscriptions in the plugin's enable/disable lifecycle pair."""
import re
import sys
from pathlib import Path

source = Path(__file__).resolve().parents[1].joinpath("Plugin.cs").read_text(encoding="utf-8-sig")
enabled = re.search(r"public override void OnEnabled\(\)(.*?)(?=public override void OnDisabled\(\))", source, re.S)
disabled = re.search(r"public override void OnDisabled\(\)(.*?)(?=private void OnWaitingForPlayers\()", source, re.S)
if enabled is None or disabled is None:
    print("Could not locate plugin lifecycle methods", file=sys.stderr)
    raise SystemExit(1)

pattern = re.compile(r"([A-Za-z_][\w?.]*(?:\.[A-Za-z_][\w?]*)*)\s*([+-])=\s*([A-Za-z_][\w]*)")

def subscriptions(body: str, operator: str) -> set[tuple[str, str]]:
    return {
        (target.replace("?.", "."), handler)
        for target, op, handler in pattern.findall(body)
        if op == operator
    }

added = subscriptions(enabled.group(1), "+")
removed = subscriptions(disabled.group(1), "-")
missing = sorted(added - removed)
stale = sorted(removed - added)
if missing or stale:
    for item in missing:
        print(f"Missing disable unsubscribe: {item[0]} -= {item[1]}", file=sys.stderr)
    for item in stale:
        print(f"Disable unsubscribe has no enable subscription: {item[0]} -= {item[1]}", file=sys.stderr)
    raise SystemExit(1)
print(f"Lifecycle subscription symmetry verified for {len(added)} event subscriptions.")
