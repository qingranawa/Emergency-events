# CI/CD maintenance

## Workflow and check matrix

| Workflow / check | Trigger | Evidence and blocking scope |
| --- | --- | --- |
| CI — Workflow validation | Push/PR to `main`, manual | Runs `actionlint`; blocks invalid workflow syntax and common expression errors. |
| .NET CI — NuGet dependency audit | Push/PR to `main`, manual | Locked restore treats low-severity and higher NuGet audit advisories as errors; also prints the transitive vulnerability report. |
| .NET CI — Linux and Windows test harness | Push/PR to `main`, manual | Locked restore, Release build with warnings as errors, meaningful deterministic unit tests on both OSes. Linux also uploads Cobertura output. |
| .NET CI — Linux and Windows plugin build | PR, manual | Installs the official SCP:SL dedicated server from Valve SteamCMD in each ephemeral hosted runner and Release-builds the plugin against its job-local Managed assemblies. Linux also builds `RuntimeHarness` against checksum-verified EXILED references. This check does not launch a server or validate plugin loading; game and framework files are not uploaded. |
| SCP:SL plugin lifecycle/static checks | Push/PR to `main`, manual | Checks declared framework/plugin metadata, game-reference handling, and event subscription/unsubscription symmetry. Static analysis only. |
| SCP:SL dedicated-server smoke | Release tag; scheduled or manually dispatched Compatibility watch | Linux runner installs the official server and pinned EXILED runtime, launches `LocalAdmin`, and requires the plugin-enabled log line within five minutes. This is a real dedicated-server load smoke; it is not a multiplayer client test. The server log is retained as a short-lived Actions artifact; game assemblies stay on the ephemeral runner. |
| Security — Gitleaks | Push/PR to `main`, weekly, manual, release tag | Scans repository history. Fork PRs receive only the read-only token. |
| Security — CodeQL C# | Push/PR to `main`, weekly, manual, release tag | Extracts C# from the linked-source policy test harness during normal CI. Release validation also compiles the plugin source before analysis. |
| Compatibility watch | Weekly, manual | Reports the latest official EXILED release, compiles a temporary source checkout against that API and current official server assemblies, then runs a pinned-runtime smoke against the current SCP:SL build. It never changes the pinned production dependency. |
| Release | `vX.Y.Z` tag | Requires the tagged commit on `main`, checks version metadata, runs Linux real-server smoke/tests and a Windows full plugin build, packages the validated DLL, checksums and CycloneDX SBOM, then creates a GitHub Release only after both jobs succeed. |

All GitHub-hosted jobs use disposable runners and public official distributions. The Valve SteamCMD client fetches SCP:SL app `996560` at the current public branch. EXILED runtime `9.14.2` is downloaded from the official ExMod-Team release and SHA-256 checked before use. Server and framework files remain in runner temporary storage and are not included in uploaded artifacts. A short-lived server log is uploaded only by workflows that actually run the server smoke.

## Compatibility baseline

| Component | Declared baseline | Validation state |
| --- | --- | --- |
| .NET target | .NET Framework 4.8 (`net48`), C# 12, nullable enabled | Locked restore and warnings-as-errors Release builds run on Windows and Linux. The net48 reference assemblies come from the SDK/NuGet restore path. |
| Plugin framework | EXILED via `ExMod.Exiled` NuGet `9.14.2`; `Plugin.RequiredExiledVersion` is `9.14.2` | Pinned compile-time/runtime baseline. The matching official EXILED runtime archive is checksum-verified for server smoke. |
| SCP:SL game | SCP:SL `14.2.7` is the game version recorded by the publicized game assembly in the pinned EXILED package | Declared baseline evidence, not a fixed game-server binary in the repository. PR CI compiles against the current public server assemblies. The dedicated release and compatibility smoke assesses whether the pinned loader can start the plugin on that build; a passing result applies only to the exact game build in that run. |
| Latest EXILED release | Read from the official `ExMod-Team/EXILED` releases API each week | A temporary checkout is restored and compiled against the newest NuGet API plus current official game assemblies. This detects source-level API removals and compiler diagnostics; the pinned production package, lock file, and runtime remain unchanged. The latest runtime itself is not yet loaded by the smoke. |
| EXILED API surface comparison | Official NuGet packages `ExMod.Exiled` 9.14.2 vs 9.15.3, checked with Microsoft ApiCompat 8.0.425 | Incomplete evidence: ApiCompat reported a new abstract `PrimaryMagazine.AmmoItemType` property and unresolved `UnityEngine.CoreModule`, `Mirror`, and `Assembly-CSharp` references. Current source has no `PrimaryMagazine` use. This is not a clean compatibility result and does not authorize an upgrade. |
| Newer game/framework releases | Current public SCP:SL build and latest EXILED release are evaluated by scheduled CI | A clean current-server smoke does not establish compatibility with every older/newer game release. Release still requires a passing smoke; PR CI does not run that check. Investigate failures in the separate compatibility workflow. |

The workflow does not automatically upgrade EXILED or select a newly discovered release for production. When considering a version change, review official release notes, update the NuGet lock files and runtime archive checksum deliberately, inspect compiler/API changes, then obtain a passing full build and real server smoke.

## Test boundaries and unimplemented checks

`Evaluation.Tests` is a real deterministic unit-test harness over linked production policy code; it does not mock the SCP:SL process and is not a multiplayer integration test. `RuntimeHarness` is built with job-local server/framework references; it is not executed by PR CI. Passing PR checks provides build, metadata, and unit-test evidence only. The separate release and compatibility smoke runs the actual SCP:SL server and EXILED loader and checks that the plugin reaches its enabled state. It does not connect clients or verify player event ordering, gameplay outcomes, live round restart/reload behavior, Unity main-thread scheduling, or all coroutine cancellation paths.

Release builds treat compiler and nullable diagnostics as blocking errors. Roslyn performance hints CA1822, CA1825, CA1854, CA1859, and CA1861 remain visible as warnings because they suggest optional micro-optimizations or local style changes across existing code; they do not suppress type-safety, nullable, or compiler diagnostics.

Static lifecycle checks inspect the plugin's entry-point event registrations and cleanup symmetry. They do not dynamically prove all nested subscriptions or detect every resource leak. There is no previous public EmergencyEvents assembly baseline for API-break comparison. Dependency graph restore/audit is covered by NuGet lock files and `dotnet list package --vulnerable`; no additional package-conflict checker is configured because the current single plugin project resolves one locked graph. ILVerify is not used because the net48 Unity/Mirror server reference set is not a supported standalone verification target here. Coverage is collected without a percentage gate until maintainers agree on a baseline that includes core behavior.

Multiplayer integration remains an explicit gap: it needs a reproducible client fixture, test accounts, server orchestration, and a maintainable way to trigger/observe player interactions. Do not describe the current headless server smoke as multiplayer validation.

## Release and repository settings

Before creating a tag, update the project `<Version>` and `Plugin.Version` together, review lock-file changes, and require the complete PR checks. Release tags must be exactly `vX.Y.Z`, point to a commit already reachable from `main`, and match both metadata values. The package contains only `EmergencyEvents.dll` and an install note; game/framework assemblies, debug symbols, tests, and development files are rejected. The workflow records the tag and source commit, writes SHA-256 and CycloneDX SBOM files, and creates a release only after its exact tag checkout passes Linux server smoke/tests and a Windows plugin build. Release publishing is tag-triggered; do not create/push a release tag until the release is authorized.

Recommended `main` branch protection: require pull requests and passing checks for workflow validation, dependency audit, Linux/Windows unit-test jobs, Linux/Windows plugin-build jobs, Gitleaks, CodeQL, and declared SCP:SL compatibility. Dismiss stale approvals and require the branch to be current if practical. Protect `v*` tags with repository rulesets and limit tag creation to maintainers. This repository does not change branch protection or publish/deploy from pull requests.

Third-party Actions are pinned to full commit SHAs. Review the pins, .NET SDK cadence, SteamCMD and upstream runtime behavior periodically. A new game server is downloaded only to evaluate it; it is never promoted into production automatically.
