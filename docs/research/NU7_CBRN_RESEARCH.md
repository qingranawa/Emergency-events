# Event Research Dossier — FOUNDATION_NU7_CBRN

**Status:** RESEARCH COMPLETE WITH MAJOR COVERAGE GAPS · **Research Confidence:** LOW · **Research date:** 2026-10-07
**Research recommendation:** MAJOR_REWORK; possible RARE_CANDIDATE if retained as a site-scale armed response. This is not a final Event Verdict.
**Question types:** Lore and player/server questions are RESEARCHABLE/PARTIALLY RESEARCHABLE; target provenance, AnyOf, and the formal event scale are DESIGN / RUNTIME DECISIONS.

## 1. Research Target

Current sample is a 2–6 person armed CBRN response into a compromised hazard area. Players identify the hazard, secure/restore a route, retrieve a real pickup sample and escort willing survivors to surface. Cleanup is secondary; no custom infection spread or weapon power is proposed.

The core assumption under review is that a facility-scale armed environment justifies a distinct Nu-7 CBRN mission instead of Beta-7 with heavier equipment.

## 2. Native SL Baseline

- Zone, checkpoint, elevator, Door, Pickup, inventory and surface escape are native objects; map layouts vary, and Decontamination constrains time. [SL-005, SL-010]
- SCP:SL provides no native CBRN meter, sample identity, serialized evidence chain, area-control objective or safe transport ledger. Those would be Event-derived/runtime facts.
- A task Pickup can be moved/thrown and can change owner, but native mechanics do not supply anti-hiding, last-known area or recovered/destroyed status. [SL-010]
- No accessible native map evidence establishes whether each candidate route yields a fair 2–6 player extraction; this needs a real map walk.

## 3. Lore Baseline

The Task Forces hub depicts Nu-7 as a **battalion-strength armed force** with infantry, light armor, tanks, helicopters, CBRN platoon, combat engineers, NWS and support. It responds to lost communications with a major Foundation facility when site-wide breach, enemy compromise or another catastrophe is suspected. [LORE-001]

This supports large-scale armed facility recovery as a **SOURCE-DERIVED** parent mission. It does not establish a standalone Nu-7 CBRN raid as a common routine. The existence of a CBRN platoon is real within this hub, but reducing a battalion task force to two or three selected players is a **Project Adaptation** and requires the rest of the mission to preserve site-scale armed response.

The same hub gives Beta-7 broad biological, chemical and radiological hazard containment/cleanup duties, including wide-area contingency planning. Thus there is no simple canon split “Beta-7 handles contamination; Nu-7 handles CBRN.” The sample must distinguish incident mission, not just force level.

## 4. Community Evidence

No direct community source reviewed a Nu-7 CBRN pickup-and-extraction event, a two-person Bio/Chem escort, or the legibility of Beta-7 versus Nu-7 by player actions. [COMM-001..009]

One 2026 player asks for late-game MTF/CI objectives and suggests extracting SCP objects; another current-era player dislikes MTF/CI phase and repeated waiting. [COMM-001, COMM-004] These do not validate this specific transport loop. A separate respawn complaint argues repeated waves create relentless pressure on SCPs, which is counterevidence against adding specialist wave pressure indiscriminately. [COMM-009]

## 5. Server / Plugin Precedent

- Chinese public server listing advertises extra task forces and special events, but provides no inspectable Nu-7 CBRN objective or player evidence. [SERVER-003]
- Public faction/role repositories demonstrate custom role, route, loadout and faction flows; they do not document a contested CBRN sample transport experience. [TECH-006, TECH-007]
- AutoEvent and Noah’s Nation examples skew toward full mini-game takeover rather than a small side objective in a live vanilla round. [TECH-002, SERVER-002]
- No server precedent with measured team size, carry duration, item-loss frequency, map-specific route or anti-stall outcome was found.

## 6. Plugin / Technical Precedent

Current game allows carrying/dropping/throwing inventory items. Existing EE code already has WorldEffect query and Cleanse contracts; a “sealed sample” identity, source, transfer chain, handoff and loss recovery would require a new Event Pack provider/ownership contract. [SL-010]

The sample explicitly does not permit copying or respawning a hidden/destroyed item automatically. That is a meaningful anti-abuse constraint, but without serial tracking and last-known-location disclosure the event can resolve as a failure before the player can recover the target. This is a runtime limitation, not an API fact proven by external research.

## 7. Failure Modes and Positive Patterns

- **Failure risks:** `OBJECTIVE_HIDING`, `TARGET_LOSS`, `EXCESSIVE_TRAVEL`, `ROLE_CONFUSION`, `ONLY_KILL_COUNTERPLAY`, `RESPAWN_STARVATION`, `ONE_SIDED_FUN`, `CUSTOM_OBJECT_CONFUSION`.
- **Positive patterns to preserve:** `AREA_CONTROL` in service of a concrete exit route, `OBJECTIVE_RECOVERY`, `TEAM_COORDINATION`, `VISIBLE_WORLD_CHANGE`, `OPTIONAL_PARTICIPATION`.
- **Counter-evidence:** Bigger-scale incident may justify Nu-7 in lore, but a low-player-count team with only a carry object can still play exactly like ordinary armed reinforcement. Adding heavy gear changes balance, not Mission Identity. [LORE-001, COMM-009]

## 8. Research Question Resolution

| # | Question resolution | Evidence / finding | Design impact |
|---|---|---|---|
| 1 | **PARTIALLY ANSWERED** | Nu-7’s source scale and catastrophic facility response are explicit; no source confirms the exact 2–6 player retrieval mission as routine. [LORE-001] | MAJOR_REWORK — make the Project Adaptation explicit and preserve facility-wide operational stakes or demote the profile. |
| 2 | **PARTIALLY ANSWERED** | Lore supports armed response and a CBRN platoon, but does not provide a gameplay boundary distinct from Beta-7. [LORE-001] | MAJOR_REWORK — boundary must come from mission objective/state, not loadout or “more dangerous.” |
| 3 | **INSUFFICIENT EVIDENCE** | No accessible player/server record measures two-person transport vs ordinary carry or identifies a fun minimum squad. | RARE_CANDIDATE / MODERATE_REWORK — test 2-player runs and be prepared to run only the Spawn slice. Do not invent MinimumPersonnel. |
| 4 | **PARTIALLY ANSWERED** | Official map pages confirm multiple zone layouts and paths but no pathing times or route fairness. [SL-005] | MODERATE_REWORK — select routes after map-seed walk and adversarial route test. |
| 5 | **PARTIALLY ANSWERED** | Native items can be thrown/transferred; the event’s recoverability and out-of-bounds handling are not native. [SL-010] | MODERATE_REWORK — require serial tracking, recoverable coarse last-known region and bounded target-loss termination before production. |
| 6 | **INSUFFICIENT EVIDENCE** | Public server search found no detailed CBRN carry/escort prompt or anti-stall case. Chinese 5K material is inaccessible at video level. [SERVER-003, coverage gap] | VERIFY LATER — do not call generic server patterns proof of this objective. |
| 7 | **PARTIALLY ANSWERED** | M07 contamination duration is a repository fact; external native mechanics cannot establish its remaining duration at event arrival. The sample already separates it from transport. | MODERATE_REWORK — treat contamination as optional/side state, never as a long mission timer; test event initiation under server config. |
| 8 | **INSUFFICIENT EVIDENCE** | No sample of server frequencies/player acceptance shows when specialist reinforcement dilutes E11. [COMM-001, COMM-004 are opposite individual views] | DESIGN DECISION — use rarity/eligibility policy after broader event balancing; research alone cannot choose frequency. |

## 9. Design Findings

1. **The parent identity is stronger than this profile.** Nu-7’s large armed response to a catastrophic facility condition is well supported in the cited hub; its CBRN platoon is one component, not a separate identity by itself.
2. **The cleanest contrast with Beta-7 is still a design hypothesis:** Beta-7 is the hazard containment/area cleanup lead; Nu-7 is an armed facility-control operation in an adversarial/catastrophic site, with CBRN capability embedded. The present sample needs to prove the latter through player actions and outcomes.
3. **A sample carry loop is not enough.** If the only differentiated action is pick up/drop/extract, the profile collapses into “heavier MTF courier.”
4. **Public evidence is too thin to establish team size or frequency.** A Rare scenario or single deployment profile may be more defensible than a common 2-player branch.

## 10. Design Impact and Confidence

**MAJOR_REWORK** to mission framing and likely scale; consider **RARE_CANDIDATE** if a live-round CBRN operation cannot preserve site-level armed response. Keep CBRN as a Nu-7 capability but do not present it as canonically distinct from Beta-7 solely by equipment.
**Confidence: LOW.** One collaborative task-force hub supports parent doctrine, but no direct server/player evidence supports the sample mission loop or its team size.

## 11. Bias / Coverage Gaps

English community platforms dominate. Chinese 5K videos and custom role examples were discoverable but not viewable in this browser; no comments were reviewed. Server repos provide implementation claims only. No player observation, map timing, carry-loss logs or team-size telemetry were available.

## 12. Phase 5 Design Revision Inputs

- **KEEP:** Facility-level armed response as Nu-7 parent; CBRN as a profile/capability; native route, pickup and Surface exit anchors; no second pollution system.
- **CHANGE:** Give this profile a site-control objective that actually needs armed CBRN capability; state the scale reduction as Project Adaptation; clarify when it is distinct from Beta-7.
- **REMOVE:** “Heavier equipment” as the sole distinction, and any assumption that a two-person carrier team is automatically meaningful.
- **VERIFY LATER:** Map route and carry time; sample hiding/recovery; 2-player counterplay; relation to the 45s M07 effect; event frequency and Spectator cost.

## 13. Research Question Status Summary

0 ANSWERED · 5 PARTIALLY ANSWERED · 0 CONFLICTING EVIDENCE · 3 INSUFFICIENT EVIDENCE.
