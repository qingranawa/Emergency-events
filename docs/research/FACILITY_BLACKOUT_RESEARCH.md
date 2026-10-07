# Event Research Dossier — CHAIN_FACILITY_BLACKOUT

**Status:** RESEARCH COMPLETE WITH COVERAGE GAPS · **Research Confidence:** LOW · **Research date:** 2026-10-07
**Research recommendation:** MODERATE_REWORK; treat as a bounded, optional environment incident, not a “repair Generator to restore power” task. This is not a final Event Verdict.
**Question types:** native mechanics are RESEARCHABLE; player experience is PARTIALLY RESEARCHABLE; concurrency and end-state behavior are RUNTIME / DESIGN DECISIONS.

## 1. Research Target

This system event has no participant squad. The current sample proposes a limited blackout or localized facility failure that players notice, interpret and can influence. The response is allowed to fail and release; it does not automatically become a success after a timer. SCP, Chaos/GOI, Foundation and civilians should have different opportunities to exploit, avoid, assist or interrupt the failure.

The critical issue is that SCP:SL already has SCP-079 blackout / door control, and native Emergency Power Stations are part of 079 recontainment rather than ordinary power restoration.

## 2. Native SL Baseline

- **FACT:** SCP-079 can turn out lights in rooms/at zone scale and manipulate doors. Thus the native system already allows an actor with strategic intent to cause darkness and change routes. [SL-007]
- **FACT:** Native Emergency Power Stations are a 079 containment chain: activate all three and press the chamber button; they are not a safe “facility electricity restoration” interaction. [SL-006]
- **FACT:** The official Door Mechanics page warns that its public mechanics information may be outdated or incorrect. Exact forced-door timing, hierarchy and escape safety cannot be inferred from its current page. [SL-012]
- **FACT:** official page documents Generator 125-second boot time and 079 notification; map layout and room path differ. [SL-005..006]
- **DESIGN INFERENCE:** Blackout effect is not intrinsically interactive. It becomes an objective only when a player observes a meaningful state, can choose whether/where to respond, can be opposed, and sees a finite result. Event must not override native 079 recontainment or lock the only viable exit.

## 3. Lore Baseline

No MTF/GOI identity is in scope. “Facility malfunction” is an Event-derived incident premise. The source needs a provider or an explicit chain-event trigger; a dark room alone does not prove an electrical grid failure.

## 4. Community Evidence

The player feedback is **conflicting and old/current-version limited**:

- 2018 lighting discussion: one player calls darkness too dark/obstructive; other replies value atmosphere, hiding and night-vision usefulness. [COMM-007]
- 2020 full-dark-start suggestion: replies complain about lacking flashlights, sticking to a group and making play annoying. [COMM-008]
- 2025 14.0 discussion: one side says zone blackout became an inconvenience because light-emitting objects reduce its threat; another wants longer blackout for horror. [COMM-006]
- 2026/14.2-era Bilibili blackout video pages could not be opened; they are not evidence.

No accessible report separates “duration” from “visibility”, “door loss”, “camping”, “SCP advantage” or “079 interference” using controlled/current server experience. There is no community-wide conclusion.

## 5. Server / Plugin Precedent

- An old EXILED “Blackout” plugin starts a full-round lights-off condition, gives players flashlight/lantern access and restores light when all three native Generators are activated. This is a documented technical design, but it couples two game concepts in a way that conflicts with current official Generator semantics. [TECH-004, SL-006]
- Another old EXILED “Lights” plugin writes room/zone light state and can lock every door in a room; its README labels lockdown “works weird.” This warns about exact state ownership and exit safety, not about current compatibility. [TECH-003]
- Northwood server policy allows declared modded events, but does not endorse full-round or forced-blackout mechanics. [SERVER-001]
- No mature, inspectable server postmortem described participation, round duration, camping, escape effect, or player satisfaction for the exact localized reactive design.

## 6. Plugin / Technical Precedent

EXILED / LabAPI can expose plugin-controlled events/mechanics, and public plugins can change light state or lock doors. That is only **TECHNICAL PRECEDENT EXISTS**. The current Emergency Events runtime still needs source-owned light/door leases and arbitration with SCP-079 and other plugins; it cannot assume those capabilities are safely provided by the framework. [TECH-001, TECH-003..004]

## 7. Failure Modes and Positive Patterns

- **Failure risks:** `EVENT_HIJACKS_ROUND`, `NO_COUNTERPLAY`, `STATIC_HOLD`, `MAP_DEPENDENCY`, `EXCESSIVE_TRAVEL`, `UNCLEAR_OBJECTIVE`, `ROUND_STALL`, `OVERPOWERED_SPECIAL_UNIT` (079), `ONE_SIDED_FUN`, `UI_OVERLOAD`.
- **Positive patterns to preserve:** `ROUND_STATE_REACTIVITY`, `OPTIONAL_PARTICIPATION`, `VISIBLE_WORLD_CHANGE`, `ACTIVE_COUNTERPLAY`, `AREA_CONTROL` and a bounded recovery/release.
- **Counter-evidence:** Some players want more blackout for horror; others call it inconvenient/annoying. A Blackout objective requiring everyone to repair the same object is likely to turn optional reaction into forced participation; no survey establishes actual level of that risk.

## 8. Blackout Player Experience Findings

| Dimension | Evidence class | Finding | Current confidence |
|---|---|---|---|
| Visibility | COMMUNITY SENTIMENT | Some old players report dark areas reduce visibility/readability; other players say darkness gives horror, cover and night-vision value. [COMM-007] | LOW; historical, small threads |
| Navigation | DESIGN INFERENCE | Multiple layouts/checkpoints plus blackout can make a route objective hard to find; no current map walk or player test. [SL-005] | LOW |
| Camping | OPEN QUESTION | No accessible evidence directly measures camping during event blackout. Door control and loss of visibility could enable it, but that's a risk inference. [SL-007, SL-012] | LOW |
| SCP Advantage | DESIGN INFERENCE + COMMUNITY SENTIMENT | 079 owns native lights/doors; older players disagree whether darkness is too weak or a meaningful horror buff. [SL-007, COMM-006..007] | LOW |
| Human Advantage | OPEN QUESTION | Light equipment, night vision, glow objects and coordination change outcomes; no 14.2.7 comparative test found. [COMM-006..008] | LOW |
| 079 Interaction | FACT | Native 079 already has light/door actions and uses generators as its recontainment chain; extra event writes conflict on shared resources. [SL-006..007] | HIGH for role/semantic separation, not plugin arbitration |
| Duration | COMMUNITY SENTIMENT | Posts ask both for shorter/less annoying darkness and longer horror atmosphere; sample is historically version-sensitive. [COMM-006..008] | LOW |
| Player Agency | DESIGN INFERENCE | A bounded interaction that changes the next incident state is more legible than staged darkness timers, but there is no direct player test. | LOW |
| Forced Participation | DESIGN INFERENCE | If every human must repair the same object or an event prevents exit/end, it hijacks the round; current sources do not establish an acceptable participation rate. [SERVER-001, COMM-004..005] | LOW |
| Recovery Objective | FACT + OPEN QUESTION | Native Generator is 079 recontainment, not power recovery; a separate service-owned objective would need its own clear object/state. Actual tested alternatives are unknown. [SL-006, TECH-004] | HIGH on the native fact; LOW on preferred solution |

## 9. Research Question Resolution

| # | Question resolution | Evidence / finding | Design impact |
|---|---|---|---|
| 1 | **CONFLICTING EVIDENCE** | Darkness is described as too dark/annoying/inconvenient in some posts and as horror, cover or underpowered in others; almost all is 2018–2025 and version-sensitive. [COMM-006..008] | MODERATE_REWORK — keep local/short and give a readable exit clue; validate on current build. |
| 2 | **PARTIALLY ANSWERED** | Generator is unambiguously part of SCP-079 containment, but no user study measured whether the sample’s wording misleads players. [SL-006] | MODERATE_REWORK — do not use Generator as power repair; preserve native recontain; replace object/label and test player understanding. |
| 3 | **PARTIALLY ANSWERED** | Native Generator steps can take 125s each and map movement varies; no sample timing establishes a fair incident response window. [SL-005..006] | MODERATE_REWORK — never equate native 079 timings with a new recovery timer; conduct map walk/telemetry. |
| 4 | **INSUFFICIENT EVIDENCE** | No public current server case tests non-forcing area clues or optional repair response. | VERIFY LATER — show affected room/zone and consequence, not a universal waypoint; playtest information flow. |
| 5 | **PARTIALLY ANSWERED** | 079 and old plugins both modify lighting/doors; old Lights warning says lockdown behaves oddly. No current service contract proves safe arbitration. [SL-007, SL-012, TECH-003] | RUNTIME DECISION — source-owned leases, 079 coexistence policy and safe exit checks are prerequisites. |
| 6 | **PARTIALLY ANSWERED** | Door reference is explicitly stale and older plugin door lock behavior is questionable; no reliable current static exit-safety proof. [SL-012, TECH-003] | MODERATE_REWORK — no event may lock every route or declare door interference safe before live map test. |
| 7 | **INSUFFICIENT EVIDENCE** | No community source assessed finite failure release versus auto-success in this exact design. | NO_CHANGE — keep design principle that failure releases without success; validate whether players can distinguish it. |
| 8 | **PARTIALLY ANSWERED** | Some players want objectives for later waves; other players find the MTF/CI phase a drag or event rounds inappropriate to vanilla. System event lacks dedicated participant data. [COMM-001, COMM-004..005] | MODERATE_REWORK — retain optional/ambient response, no spectator reservation and no round-end lock. |

## 10. Design Findings

1. **Reframe Generator immediately at design-revision time.** The native object is a 079 recontainment resource; calling it “power restoration” is factually misleading and risks conflicting with an irreversible native win path.
2. **Use bounded environmental incident language, not a second 079 blackout.** There must be a named Event-derived fault fact and explicit policy for 079/another plugin already owning a light/door state.
3. **The evidence does not choose one ideal blackout length.** Player reports conflict and are old; a short localized prototype and current-build test is more responsible than pretending consensus.
4. **An environmental chain event can have gameplay without a spawned team, but it must not force the whole server to participate.** Keep it readable, opportunistic and dismissible if exits/round state change.

## 11. Design Impact and Confidence

**MODERATE_REWORK:** keep environmental incident framing and player-response branches; decouple from native Generator / 079 recontainment, keep exits safe and allow no-response/failure release. Do not add a full-round forced blackout on the strength of an old plugin.
**Confidence: LOW** for player experience and ideal duration; **HIGH** for the native Generator/079 semantic separation.

## 12. Bias / Coverage Gaps

Community evidence spans 2018–2025, predates current lighting/map updates and is small. Bilibili original pages were not accessible. There is no contemporary Chinese or international controlled player test, no live server log, no map route experiment and no multi-plugin door/light arbitration test. Reddit/Steam viewpoint is platform-biased and likely vocal minority.

## 13. Phase 5 Design Revision Inputs

- **KEEP:** No dedicated squad required; event reacts to real round state; players may choose to respond; timeout/failure is not success; preserve SCP/Chaos/GOI ways to exploit or ignore it.
- **CHANGE:** Replace the Generator-as-restoration association with an explicit separate Event-derived/local recovery state; link escalation to player-visible choices; expose a safe route and finite release.
- **REMOVE:** Any claim that native 079 Generator completion simply restores facility lights, and any full-map permanent blackout that commandeers the 079 containment chain.
- **VERIFY LATER:** Current-build visibility, flashlight/bright-object balance, route readability, door/light ownership, SCP and human advantage, player response rate and whether the incident prolongs the match.

## 14. Research Question Status Summary

0 ANSWERED · 5 PARTIALLY ANSWERED · 1 CONFLICTING EVIDENCE · 2 INSUFFICIENT EVIDENCE.
