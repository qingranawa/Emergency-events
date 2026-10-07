# Event Research Dossier — GOI_UIU_INVESTIGATION

**Status:** RESEARCH COMPLETE WITH MAJOR COVERAGE GAPS · **Research Confidence:** LOW · **Research date:** 2026-10-07
**Research recommendation:** MAJOR_REWORK to jurisdiction and evidence provider before gameplay refinement; this is not a final Event Verdict.
**Question types:** lore fit and information design are PARTIALLY RESEARCHABLE; approval, custody and legal disposition require explicit project decisions and runtime facts.

## 1. Research Target

The sample has UIU agents enter Site-02 under an event-authorized arrangement, collect two pieces of evidence, compare them, learn an additional clue and choose an authorized handoff or an “unauthorized/insufficient evidence” withdrawal. It avoids treating a role badge, custom info or item possession as guilt. A real Pickup is contestable, while case records, authorization and identity require a provider.

The main test is whether the player activity is genuinely investigation and whether UIU has a plausible right to conduct it inside a Foundation facility.

## 2. Native SL Baseline

- Native gameplay supports rooms, movement, players, inventory, pickup/drop/throw, Workstations and combat. [SL-005, SL-010, SL-011]
- A Workstation only supports weapon attachments, not case files or objective records. Any evidence display and action-gated narrative are Event-derived/plugin objects. [SL-011]
- A physical item can change hands or be thrown; native behavior does not provide evidence chain of custody or the “last confirmed room” recovery contract. [SL-010]
- Tutorial is an unused class spawned through Remote Admin; native Round End conditions list the ordinary teams. The effect of custom Tutorial faction/Team composition on actual end timing remains unknown. [SL-013, SL-014]

## 3. Lore Baseline

The UIU Hub frames the unit as an FBI component addressing paranormal/unusual cases. The Groups of Interest page contains examples of UIU investigation and interaction/cooperation with the Foundation; an individual case file can show a particular jurisdiction or negotiation. [LORE-002..004]

This supports **REASONABLE ADAPTATION** for investigation, anomaly evidence and a joint operation when the case has a stated authorization. It does **not** establish a standing right to enter Site-02, seize evidence/items, interrogate personnel or compel a player. The current sample’s authorization and custody branch is Project Adaptation that needs its own source/provider, not a fact the UIU name supplies.

## 4. Community Evidence

No accessible high-quality player or server report reviewed an SCP:SL investigation event where collected evidence changes the next objective. The sample’s two-record interaction and short texts have no external playtest data.

One old UIU plugin made a UIU Rescue Squad replace an NTF wave and announced which faction appeared; it did not implement investigation. [TECH-009] This is counter-evidence to assuming “UIU” automatically reads as investigator: the publicly visible gameplay precedent is a combat support squad.

Community threads show basic team objective confusion and disagreement about whether unknown/incomplete mission context is a flaw or part of the roleplay/social experience. [COMM-001, COMM-002]

## 5. Server / Plugin Precedent

- `UIU Rescue Squad` is explicitly abandoned; it replaces NTF with up to a configured squad and CASSIE notice. The implementation is old and offers no quality feedback. [TECH-009]
- The Chinese Dream Cherry listing advertises custom roles/factions/events, and the Chinese STS plugin shows custom faction/announcement/HUD patterns; neither exposes a UIU investigation flow. [SERVER-003, TECH-007]
- Accessible event server examples skew toward takeover minigames and custom factions rather than a small information branch inside a native match. [SERVER-002, TECH-002]

## 6. Plugin / Technical Precedent

The sample requires facts absent from native inventory: case approval/authority, expected chain of custody, identity of an item, readable evidence records, and branch result. Those facts need an event Provider; role, badge, pickup possession or killing cannot create criminal/unauthorized status. Runtime evidence must be separately permissioned from the contested physical item.

There is no public technical precedent found that proves a UIU evidence provider is standard or available in Emergency Events. UIURescueSquad is a historical “replacement spawn” pattern only. [TECH-009]

## 7. Failure Modes and Positive Patterns

- **Failure risks:** `UNCLEAR_OBJECTIVE`, `EXCESSIVE_TRAVEL`, `OBJECTIVE_HIDING`, `TARGET_LOSS`, `ROLE_CONFUSION`, `CUSTOM_OBJECT_CONFUSION`, `ONLY_KILL_COUNTERPLAY`, `ONE_SIDED_FUN`, `ROUND_STALL`.
- **Patterns worth preserving:** `INFORMATION_DISCOVERY`, `MEANINGFUL_BRANCHING`, `OBJECTIVE_RECOVERY`, `ACTIVE_COUNTERPLAY`, `CLEAR_SHORT_TERM_GOAL`.
- **Counter-evidence:** Investigation fits the UIU concept, but native match rhythm is short-turn / combat-heavy; two long text stops could become an RPG fetch quest. No user study proves that evidence-text branching works here.

## 8. Research Question Resolution

| # | Question resolution | Evidence / finding | Design impact |
|---|---|---|---|
| 1 | **PARTIALLY ANSWERED** | UIU source material supports FBI unusual/paranormal casework; exact Site-02 entry and removal authority are not established. [LORE-002..004] | MAJOR_REWORK — define the joint invitation / mandate or change the mission target. |
| 2 | **INSUFFICIENT EVIDENCE** | No documented mature server investigation mechanic where evidence changes the next branch was found; UIU plugin is only reinforcement replacement. [TECH-009] | VERIFY LATER — ask servers/developers in future research; do not call this a validated precedent. |
| 3 | **INSUFFICIENT EVIDENCE** | No player test says whether two short records fit the round tempo. | MODERATE_REWORK — keep texts short and pair each with an immediate physical action; validate with unfamiliar players. |
| 4 | **PARTIALLY ANSWERED** | Canon examples support jurisdiction/negotiation being situation-specific, but the project has no authoritative case approval provider. [LORE-002..004] | DESIGN DECISION — both branches need a tangible next action/outcome, and “unauthorized” must not equal guilt. |
| 5 | **PARTIALLY ANSWERED** | UIU can be a cooperative law-enforcement body in selected stories; no evidence gives it blanket confiscation power inside Site-02. [LORE-003, LORE-004] | MAJOR_REWORK — establish non-hostile access/authority; do not assign cross-faction relation solely from UIU label. |
| 6 | **PARTIALLY ANSWERED** | Native items can be dropped/thrown; there is no native serial/last-seen or evidence custody tracking. [SL-010] | MODERATE_REWORK — bounded evidence recovery and owner-scoped tracking are required before the objective can resist hiding. |
| 7 | **INSUFFICIENT EVIDENCE** | No researched server rules describe when players may be compelled to surrender a custom object; no valid law authority can be inferred from the UIU name. | DESIGN DECISION — default to request/negotiation and withdrawal; do not create player guilt/penalty without explicit design and server rules. |
| 8 | **INSUFFICIENT EVIDENCE** | Official sources establish Tutorial is unused/RA-spawned, but no accessible server document describes UIU round-end / identity release behavior. [SL-013, SL-014] | RUNTIME DECISION — actual victory/end hooks and participant release need code/live test; research cannot settle them. |

## 9. Design Findings

### Generic Gunmen Test — **PARTIALLY**

At the concept level, comparing evidence and changing the next action is unlike a generic gunman assault. At the current implementation-contract level, the evidence/authorization facts do not exist and the only found UIU plugin precedent is an NTF replacement squad. If the sample ships without those facts and interaction, players can reduce it to armed entry + item pickup + extraction. Evidence: [LORE-002..004, TECH-009, SL-010..011].

1. UIU identity can support investigation but cannot supply jurisdiction automatically.
2. The most important design requirement is an explicit joint mandate and accessible, authored case facts—not extra guns or “legal” text.
3. Evidence should reveal one actionable next step. A Workstation is not a native terminal, and text-only stops risk slow RPG cadence.
4. Physical evidence can be contested; logical records should not be treated as an actual physical object unless the design supplies it.

## 10. Design Impact and Confidence

**MAJOR_REWORK** before sample can be considered runtime-ready: freeze a joint-operation reason, authority scope, handoff and custody facts; then make each evidence interaction produce a route/decision change. Preserve a non-coercive unresolved branch.
**Confidence: LOW.** Lore signal is useful but Canon-plural; direct player/server investigation precedent and user readability data are absent.

## 11. Bias / Coverage Gaps

English SCP Wiki and Reddit/Steam dominate. Chinese server/video research is incomplete; original Bilibili pages could not be opened. No interviews or public server policy review regarding lawful item transfer were completed. The sample’s claim that the generic-gunmen test is `NO` is a concept-level claim, not an empirical outcome.

## 12. Phase 5 Design Revision Inputs

- **KEEP:** Information discovery that changes the next action; no role/badge-based guilt; separate authored records from contested physical evidence; unresolved/insufficient-evidence result.
- **CHANGE:** State why UIU is invited into Site-02 and what authority it has; use short in-situ evidence interactions that affect route or handoff.
- **REMOVE:** Any default assumption of unilateral custody/seizure/interrogation authority, or the use of Workstation as if it were an original case terminal.
- **VERIFY LATER:** Text readability, item recovery, neutral-faction behavior, actual Tutorial round-end lifecycle, and whether the investigation is understandable to new players.

## 13. Research Question Status Summary

0 ANSWERED · 4 PARTIALLY ANSWERED · 0 CONFLICTING EVIDENCE · 4 INSUFFICIENT EVIDENCE.
