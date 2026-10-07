# Event Research Dossier — FOUNDATION_E11_SWEEP

**Status:** RESEARCH COMPLETE WITH COVERAGE GAPS · **Research Confidence:** MEDIUM · **Research date:** 2026-10-07
**Research recommendation:** MODERATE_REWORK to mission framing and direction burden; this is not a final Event Verdict.
**Research question types:** Q1/Q2/Q3/Q4/Q6/Q7/Q8 = RESEARCHABLE or PARTIALLY RESEARCHABLE; Q5 = DESIGN DECISION informed by source/role facts.

## 1. Research Target

Current sample: 2–6 Epsilon-11 participants enter a limited portion of Site-02, receive a last-known report, choose one route, restore a usable approach, and escort willing Foundation personnel toward an exit. It avoids requiring a whole-map SCP hunt.

Primary questions: Does a defined task improve the ordinary reinforcement experience, or make E11 a checklist squad? How much uncertainty is useful? Does E11’s lore identity support this scale and task? See the eight original questions in the table below; the sample itself remains unchanged.

## 2. Native SL Baseline

- **FACT:** MTF reinforcement is a timed/token system with Spectator selection, Mini-waves, influence and server-configurable timing. A new event participant consumes time/availability that otherwise belongs to native reinforcement; any exclusive reservation must account for M02 selection. [SL-003]
- **FACT:** MTF’s ordinary in-game role already enters the facility, engages SCP/hostiles and supports evacuation. A special objective is not required to create a basic player goal. [SL-004, SL-014]
- **FACT:** zone/room layouts and LCZ-to-HCZ/Surface paths vary; Decontamination creates an external time pressure. [SL-005]
- **DESIGN INFERENCE:** one confirmed route and one alternate route can give direction without a precision waypoint, but route viability and two-person push safety cannot be established from wiki maps. Do not publish exact coordinates until map-seed testing.

## 3. Lore Baseline

The Task Forces hub describes Epsilon-11 as internal-security support under Alpha-1, deployed at Foundation Sites when standard protocols fail and multiple breaches are imminent. That is more specialized and escalated than an ordinary patrol/sweep. [LORE-001]

The sample’s entry into a compromised Site and restricted movement is a **REASONABLE ADAPTATION** to SCP:SL’s ordinary MTF mechanics, but calling it “standard response baseline” is only true relative to the game’s MTF role, not the cited Epsilon-11 source definition. A small unit escorting civilians is compatible as a compressed adaptation; rescuing D-Class as a default E11 mission is not established by this source.

## 4. Community Evidence

- One recent discussion argues late MTF/Chaos waves become repeated unplanned pushes and suggests a material-extraction goal. [COMM-001]
- One new player says team-switching and the incentive to win are hard to understand; replies explain different objectives per life and include disagreement about whether this is a problem. [COMM-002]
- Another current-era new player explicitly dislikes the MTF/Chaos phase and prefers early-round escape/horror; comments say that phase is core or point toward RP servers. [COMM-004]
- A 2025 argument about changing team loyalty on respawn is split: one side calls it punishing, another says the game is intentionally casual/non-competitive. [COMM-003]

Together, these sources support testing briefings and legible local goals. They do **not** show that all players want an extra mission or that free-form fights are a defect. The same evidence supports a counter-claim: avoid forcing all reinforcement players into mandatory event objectives.

## 5. Server / Plugin Precedent

- Northwood permits declared modding and short staff-run events under community-server rules. This establishes an operational category, not that a mid-round objective is desirable. [SERVER-001]
- Noah’s Nation’s public AutoEvents repo describes event votes, independently run game modes and winner rewards. It is a round-mode precedent, not evidence of a lightweight native-round mission. [SERVER-002]
- Public custom respawn-wave and Chinese faction examples show technical role selection, dispatch, announcements and faction branching. No accessible public case documented a low-interference, finite E11 sweep with route choice and voluntary escort outcomes. [TECH-005, TECH-006]

## 6. Plugin / Technical Precedent

LabAPI provides server-side event/mechanics wrappers, and custom wave repos exist. This does not prove safe interoperability with M02 or current Event Director participant selection. [TECH-001, TECH-005]

## 7. Failure Modes and Positive Patterns

- **Failure risks:** `UNCLEAR_OBJECTIVE`, `EVENT_HIJACKS_ROUND`, `RESPAWN_STARVATION`, `ROLE_CONFUSION`, `EXCESSIVE_TRAVEL` (map-dependent), `ONE_SIDED_FUN` if the team is forced to escort unwilling players.
- **Patterns supported:** `CLEAR_SHORT_TERM_GOAL`, `OPTIONAL_PARTICIPATION`, `ROUND_STATE_REACTIVITY`, `TEAM_COORDINATION`—as design hypotheses, not community-proven outcomes.
- **Counter-evidence:** “more to do” and “the later phase is a drag” coexist; event participation could instead lengthen the phase or add instructions to a game some players value for uncertainty. [COMM-001, COMM-004, COMM-005]

## 8. Research Question Resolution

| # | Question resolution | Evidence / finding | Design impact |
|---|---|---|---|
| 1 | **CONFLICTING EVIDENCE** | Some players ask for late-game goals; others prefer only the early escape/horror portion or regard event rounds as a modded-server feature. [COMM-001, COMM-004, COMM-005] | MINOR_CHANGE — keep route/task optional and bounded; do not claim more objectives are inherently better. |
| 2 | **PARTIALLY ANSWERED** | One newcomer could not infer a clear goal; another player values joining a military wave without knowing the whole story. [COMM-001, COMM-002] | MINOR_CHANGE — give objective, one last-known area and one local clue; verify with unfamiliar readers. |
| 3 | **INSUFFICIENT EVIDENCE** | Wiki establishes layout variation but no timings, choke rates or two-person survival data. [SL-005] | MODERATE_REWORK — route map walk and two-player live test required before fixing route list. |
| 4 | **PARTIALLY ANSWERED** | Native escape contributes to Foundation outcomes, but public sources do not show refusal rates or how a mission escort changes that. [SL-004, SL-014] | MINOR_CHANGE — keep “willing personnel” and report refusal as partial completion; no forced escort. |
| 5 | **PARTIALLY ANSWERED** | E11 source describes emergency site deployment, not routine D-Class custody; native team roles and server policies vary. [LORE-001, SL-004] | DESIGN DECISION — freeze whether D-Class are out of scope, neutralized, or rescued; never infer this from an old card. |
| 6 | **PARTIALLY ANSWERED** | Round outcomes are based on native populations/escapes; community feedback shows team-shuffle and role incentive are already confusing. [SL-014, COMM-002, COMM-003] | MINOR_CHANGE — do not alter respawn tickets/winner rules; keep mission result separate from native match victory. |
| 7 | **PARTIALLY ANSWERED** | MTF identity is announced, but no researched server case describes squad report vs automated radar. [SL-003, SL-004, SERVER-002] | MODERATE_REWORK — use a short briefing and one real-world cue; test whether radio/team report is enough. |
| 8 | **PARTIALLY ANSWERED** | E11’s emergency role and Beta-7’s specialist hazard role differ in the lore hub. [LORE-001] | NO_CHANGE — withdrawal to a specialist response is mission-consistent; show a concrete hazard boundary, not an arbitrary event cutoff. |

## 9. Design Findings

1. **A vanilla baseline is defensible; E11 is not “generic MTF” in the cited lore.** The sample should frame a compact site-emergency response, not claim it defines all E11 duties.
2. **Direction is useful as a testable hypothesis, not a conclusion.** Use a bounded objective that does not suppress players choosing ordinary MTF combat/evacuation.
3. **The strongest current design issue is the D-Class role/outcome language.** It is a project decision, not something external comments can decide.
4. **No precise route or 2-person risk should be frozen without map walk.** Layout variability and Decontamination timing make route decisions build/layout sensitive.

## 10. Design Impact and Confidence

**MODERATE_REWORK** to frame E11 as game-baseline / site emergency rather than lore-generic standard unit; retain a small optional route task as an experiment. Do not add equipment, a special power, map-wide SCP hunt or forced escort.
**Confidence: MEDIUM** for lore/vanilla mechanics; **LOW** for player preference and route viability. Sources cover official wiki, Reddit and Steam but not live player observation, Chinese player discussion or a diverse server sample.

## 11. Bias / Coverage Gaps

Reddit and Steam are English, self-selected and vocal-minority samples. Current threads are few; one high-vote respawn post is still one post. Bilibili pages for the Chinese 5K / custom-MTF leads could not be opened; there is no usable Chinese player-sentiment sample. No server telemetry or test participants were available.

## 12. Phase 5 Design Revision Inputs

- **KEEP:** Limited objective, one last-known zone, actual Door / Room / evacuation interactions, voluntary escort, no need to clear every SCP.
- **CHANGE:** State E11 as a Site emergency response rather than a universal “ordinary standard” MTF identity; make the mission optional to normal reinforcement play; resolve D-Class language.
- **REMOVE:** Any implication that winning the event requires killing the last SCP or following a mandatory whole-map checklist.
- **VERIFY LATER:** Route visibility, two-player choke risk, useful level of briefing detail, and whether M02 needs a separate participant reserve.

## 13. Research Question Status Summary

0 ANSWERED · 6 PARTIALLY ANSWERED · 1 CONFLICTING EVIDENCE · 1 INSUFFICIENT EVIDENCE. (Q1 is conflicting; Q2/Q4–Q8 are partial; Q3 is insufficient.)
