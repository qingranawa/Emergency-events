#!/usr/bin/env python3
"""Exercise smoke log classification using only fake local tools and files."""
from pathlib import Path
import os
import subprocess
import tempfile
import unittest

SMOKE = Path(os.environ.get("SCPSL_SMOKE_FIXTURE_SCRIPT", Path(__file__).with_name("scpsl-server-smoke.sh"))).resolve()
MARKER = "[EmergencyEvents] Plugin enabled; Round Core handlers registered."
PROMPT = "[fixture LocalAdmin] Do you accept the EULA? [yes/no]"
PERMISSION_ERROR = "LocalAdmin is waiting for interactive acceptance of the SCP:SL EULA"
DENIED_UNSHARE = "#!/bin/bash\nprintf '%s\\n' 'fixture: network namespaces unavailable' >&2\nexit 75\n"
NO_NAMESPACE = '#!/bin/bash\nwhile [[ "$1" != -- ]]; do shift; done\nshift; exec "$@"\n'
SIMULATED = {
    "curl": "#!/bin/bash\nwhile (( $# )); do if [[ $1 == -o ]]; then : > \"$2\"; exit 0; fi; shift; done\nexit 2\n",
    "sha256sum": "#!/bin/bash\ncat >/dev/null\n",
    "tar": "#!/bin/bash\nwhile (( $# )); do if [[ $1 == -C ]]; then d=\"$2/SCP Secret Laboratory/LabAPI/dependencies/global\"; mkdir -p \"$d\" \"$2/EXILED\"; printf 'fixture' > \"$d/Exiled.API.dll\"; exit 0; fi; shift; done\nexit 2\n",
    "dotnet": "#!/bin/bash\n[[ -z \"${ACCEPT_SCPSL_EULA:-}\" && -z \"${EE8_AUTHORIZED_TEST_EULA:-}\" ]] || exit 90; if [[ $1 == build && $2 == EmergencyEvents.csproj ]]; then mkdir -p bin/Release/net48; printf 'fixture' > bin/Release/net48/EmergencyEvents.dll; fi\n",
    "sleep": "#!/bin/bash\nexec /usr/bin/sleep 0.05\n",
}
FAKE_ADMIN = """#!/bin/bash
[[ "$PWD" == "$SCPSL_SERVER_PATH" && -f ./SCPSL.x86_64 ]] || {
  echo "fixture: relative executable requires server cwd" >&2
  exit 43
}
if [[ "$FIXTURE_CASE" == isolated ]]; then
  [[ "$#" == 2 && "$1" == 7777 && "$2" == --useDefault ]] || exit 44
else
  [[ "$#" == 1 && "$1" == 7777 ]] || exit 44
fi
[[ "${ACCEPT_SCPSL_EULA:-}" == "$FIXTURE_EXPECT_EULA" &&
   -z "${EE8_AUTHORIZED_TEST_EULA:-}" && "$XDG_CONFIG_HOME" == "$HOME/.config" &&
   ! -e "$HOME/stale-previous-acceptance" ]] || {
  echo "fixture: unexpected startup acceptance environment or reused config" >&2
  exit 44
}
if [[ "$FIXTURE_CASE" == isolated ]]; then
  python3 - <<'CHECK' || exit 45
import errno
import os
from pathlib import Path
import socket
assert os.readlink("/proc/self/ns/net") != os.environ["FIXTURE_OUTSIDE_NETNS"]
assert os.readlink("/proc/self/ns/user") != os.environ["FIXTURE_OUTSIDE_USERNS"]
assert [line.split(":")[0].strip()
        for line in Path("/proc/net/dev").read_text().splitlines()[2:]] == ["lo"]
with socket.socket(socket.AF_INET, socket.SOCK_DGRAM) as udp:
    udp.bind(("127.0.0.1", 0))
    try:
        udp.connect(("192.0.2.1", 9))
    except OSError as e:
        assert e.errno == errno.ENETUNREACH, e
    else:
        raise AssertionError("unexpected external route")
CHECK
  bash -c 'echo "$BASHPID" > "$1"; exec /usr/bin/sleep 30' bash "$FIXTURE_CHILD_PID" &
  for _ in {1..40}; do
    [[ -s "$FIXTURE_CHILD_PID" ]] && break
    /usr/bin/sleep 0.01
  done
  [[ -s "$FIXTURE_CHILD_PID" ]] || exit 46
fi
printf '%s\\n' "$HOME" > "$FIXTURE_START_LOG"
printf '%s\\n' "$FIXTURE_OUTPUT"
if [[ "$FIXTURE_CASE" == exit ]]; then exit 42; fi
while IFS= read -r -t 1 response; do
  printf '%s\\n' "$response" >> "$FIXTURE_STDIN_LOG"
  [[ "$response" != EXIT ]] || exit 0
done
"""

def write_exec(path, content):
    path.write_text(content, encoding="utf-8")
    path.chmod(0o700)

class SmokeLogFixture(unittest.TestCase):
    def run_smoke(self, mode, output, *, isolated=False, approved=False, denied=False,
                  expected_eula="", inherited_eula=None, ineffective=False, hoster_override=False):
        with tempfile.TemporaryDirectory(prefix="scpsl-smoke-fixture-") as d:
            root = Path(d)
            tools = root / "tools"
            tools.mkdir()
            for name, content in SIMULATED.items():
                write_exec(tools / name, content)
            if denied or ineffective:
                write_exec(tools / "unshare", DENIED_UNSHARE if denied else NO_NAMESPACE)
            server = root / "fake-server"
            (server / "SCPSL_Data" / "Managed").mkdir(parents=True)
            (server / ".steam" / "sdk64").mkdir(parents=True)
            (server / ".steam" / "sdk64" / "steamclient.so").write_text("fixture")
            (server / "SCPSL.x86_64").touch()
            write_exec(server / "LocalAdmin", FAKE_ADMIN)
            if hoster_override:
                (server / "hoster_policy.txt").write_text("gamedir_for_configs: true\n")
            work = root / "work"
            work.mkdir()
            runner = root / "runner"
            runner.mkdir()
            stale_home = runner / "scpsl-smoke" / "home"
            stale_home.mkdir(parents=True)
            (stale_home / "stale-previous-acceptance").touch()
            report = root / "step-summary"
            stdin_log = root / "stdin-log"
            start_log = root / "start-log"
            child_pid = root / "child-pid"
            env = {
                "PATH": str(tools) + ":/usr/bin:/bin",
                "HOME": str(root),
                "SCPSL_SERVER_PATH": str(server),
                "RUNNER_TEMP": str(runner),
                "GITHUB_STEP_SUMMARY": str(report),
                "FIXTURE_CASE": mode,
                "FIXTURE_OUTPUT": output,
                "FIXTURE_STDIN_LOG": str(stdin_log),
                "FIXTURE_START_LOG": str(start_log),
                "FIXTURE_CHILD_PID": str(child_pid),
                "FIXTURE_EXPECT_EULA": expected_eula,
                "FIXTURE_OUTSIDE_NETNS": os.readlink("/proc/self/ns/net"),
                "FIXTURE_OUTSIDE_USERNS": os.readlink("/proc/self/ns/user"),
            }
            if isolated:
                env["SCPSL_REQUIRE_ISOLATED_NETNS"] = "1"
            if approved:
                env["EE8_AUTHORIZED_TEST_EULA"] = "1"
            if inherited_eula is not None:
                env["ACCEPT_SCPSL_EULA"] = inherited_eula
            proc = subprocess.run([str(SMOKE)], env=env, cwd=work,
                                  capture_output=True, text=True, timeout=8)
            if not hoster_override and not (approved and not isolated):
                self.assertTrue((work / "artifacts" / "scpsl-server.log").is_file())
            if mode == "isolated":
                self.assertTrue(child_pid.exists(), proc.stderr)
                stat = Path("/proc") / child_pid.read_text().strip() / "stat"
                try:
                    state = stat.read_text().split()[2]
                except FileNotFoundError:
                    state = "gone"
                self.assertIn(state, {"gone", "Z"},
                              "synthetic LocalAdmin child ran after smoke stopped")
            if start_log.exists():
                self.assertFalse(Path(start_log.read_text().strip()).exists(),
                                 "the one-run home and any consent written in it must be removed")
            self.assertTrue((stale_home / "stale-previous-acceptance").exists())
            self.assertFalse(list((runner / "scpsl-smoke").glob("*/server.stdin")))
            return (
                proc,
                report.read_text() if report.exists() else "",
                stdin_log.read_text().splitlines() if stdin_log.exists() else [],
                start_log.exists(),
            )

    def test_interactive_prompt_fails_without_acceptance_or_success_summary(self):
        proc, summary, stdin, _started = self.run_smoke("prompt", PROMPT)
        self.assertNotEqual(proc.returncode, 0)
        self.assertIn(PERMISSION_ERROR, proc.stderr)
        self.assertIn(PROMPT, proc.stderr)
        self.assertFalse(summary)
        self.assertTrue(all(response == "EXIT" for response in stdin), stdin)

    def test_observed_plugin_enable_can_pass(self):
        proc, summary, _stdin, _started = self.run_smoke("ready", MARKER)
        self.assertEqual(proc.returncode, 0, proc.stderr)
        self.assertIn("plugin enable for EmergencyEvents", summary)

    def test_nonprompt_eula_reference_is_not_treated_as_the_prompt(self):
        proc, summary, _stdin, _started = self.run_smoke("exit", "For documentation, see the SCP:SL EULA.")
        self.assertNotEqual(proc.returncode, 0)
        self.assertNotIn(PERMISSION_ERROR, proc.stderr)
        self.assertIn("exited before EmergencyEvents enabled", proc.stderr)
        self.assertFalse(summary)

    def test_missing_isolation_does_not_run_server(self):
        proc, summary, stdin, started = self.run_smoke(
            "ready", MARKER, isolated=True, approved=True, denied=True,
            inherited_eula="TRUE",
        )
        self.assertNotEqual(proc.returncode, 0)
        self.assertIn("fixture: network namespaces unavailable", proc.stderr)
        self.assertFalse(started)
        self.assertFalse(summary)
        self.assertEqual(stdin, [])

    def test_namespace_launcher_that_did_not_isolate_does_not_run_server(self):
        proc, summary, stdin, started = self.run_smoke(
            "ready", MARKER, isolated=True, approved=True, ineffective=True,
        )
        self.assertNotEqual(proc.returncode, 0)
        self.assertIn("not in fresh user and network namespaces", proc.stderr)
        self.assertFalse(started)
        self.assertFalse(summary)
        self.assertEqual(stdin, [])

    def test_game_install_cannot_redirect_consent_outside_temporary_home(self):
        proc, summary, stdin, started = self.run_smoke(
            "ready", MARKER, isolated=True, approved=True, hoster_override=True
        )
        self.assertNotEqual(proc.returncode, 0)
        self.assertIn("redirects LocalAdmin configuration into the game install", proc.stderr)
        self.assertFalse(started)
        self.assertFalse(summary)
        self.assertEqual(stdin, [])

    def test_authorization_without_isolation_does_not_run_server(self):
        proc, summary, stdin, started = self.run_smoke("ready", MARKER, approved=True)
        self.assertNotEqual(proc.returncode, 0)
        self.assertIn("requires SCPSL_REQUIRE_ISOLATED_NETNS=1", proc.stderr)
        self.assertFalse(started)
        self.assertFalse(summary)
        self.assertEqual(stdin, [])

    def test_default_launch_does_not_inherit_vendor_acceptance(self):
        proc, summary, _stdin, started = self.run_smoke("ready", MARKER, inherited_eula="TRUE")
        self.assertEqual(proc.returncode, 0, proc.stderr)
        self.assertTrue(started)
        self.assertIn("plugin enable for EmergencyEvents", summary)

    def test_isolated_launch_has_only_loopback_and_cleans_up_child(self):
        probe = subprocess.run(
            ["/usr/bin/unshare", "--user", "--map-root-user", "--net", "--", "true"],
            capture_output=True, text=True, timeout=4,
        )
        if probe.returncode != 0:
            self.skipTest("This runner does not permit a user/network namespace: "
                          + probe.stderr.strip())
        for granted, acceptance in ((False, ""), (True, "TRUE")):
            with self.subTest(authorized=granted):
                proc, summary, stdin, started = self.run_smoke(
                    "isolated", MARKER, isolated=True, approved=granted, expected_eula=acceptance,
                )
                self.assertEqual(proc.returncode, 0, proc.stderr)
                self.assertTrue(started)
                self.assertIn("plugin enable for EmergencyEvents", summary)
                self.assertEqual(stdin, ["EXIT"])

if __name__ == "__main__":
    unittest.main()
