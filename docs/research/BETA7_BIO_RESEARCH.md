# Event Research Dossier — FOUNDATION_BETA7_BIO

**Status:** RESEARCH COMPLETE WITH COVERAGE GAPS · **Research Confidence:** LOW–MEDIUM · **Research date:** 2026-10-07
**Research recommendation:** MODERATE_REWORK. Retain the environmental-hazard distinction, remove the assumption that 049/049-2 alone makes a Beta-7 mission; this is not a final Event Verdict.
**Question types:** Q1–Q3, Q5–Q8 = RESEARCHABLE / PARTIALLY RESEARCHABLE; Q4 also needs a project eligibility decision.

## 1. Research Target

Current sample separates a typed M07 room contamination WorldEffect from SCP-049 / 049-2 role threats. A player confirms the marked affected room, completes a short interruptible Cleanse interaction, protects a route and reports either cleared environmental hazard or a role threat that remains. No second infection meter or automatic spread is proposed.

The principal challenge is whether this constitutes a genuine BIO hazard mission rather than a blue uniform plus combat, and whether a 45-second WorldEffect can be reached and used in time.

## 2. Native SL Baseline

- **FACT:** Original SCP-049 kills and resurrects players into SCP-049-2; the native player pages do not define room contamination or a Cleanse mechanic. [SL-008, SL-009]
- **FACT:** M07 WorldEffect contamination is a plugin representation. Thus `049 alive`, `049-2 count`, and `contamination effect active/cleanseable` are different facts and must not be substituted for each other.
- **FACT:** `049-2` are a native role threat, while the exact effects and tags in the current sample are M07-specific. [SL-008, SL-009]
- **OPEN QUESTION:** Official respawn pages and zone maps do not establish travel time from the event trigger to the affected room. The sample’s ~45s source-effect lifetime is repository state; actual opportunity depends on how the event selects/starts participants and current config. [SL-003, SL-005]

## 3. Lore Baseline

The Task Forces hub gives Beta-7 a broad role: acquisition/containment of extreme biological, chemical and radiological hazards, rapid containment and cleanup of affected areas, and contingencies for wide-area/pandemic anomalous contagion. [LORE-001]

Environmental hazard identification and affected-area cleanup are **SOURCE-DERIVED / REASONABLE ADAPTATION** in that specific hub. SCP-049 and 049-2 are a plausible related threat in the game, but a mission that exists only because they are present is **WEAKLY RELATED** to the cited hazard remit; the source does not make Beta-7 a dedicated 049 unit. The in-round scale and Cleanse input are **Project Adaptation**, not source material.

## 4. Community Evidence

No accessible high-quality player discussion directly evaluated an SCP:SL Beta-7 room-Cleanse objective. A public SCP-008 plugin uses infection source, ongoing health effect, death conversion and cure items; this is a distinct infection loop, not player feedback about cleanup. [TECH-008]

Community evidence does not show whether local Cleanse, interruptible holding, 049 support or a local room result is preferred. One 2026 discussion on SCP-049-2 gameplay is split: a player says zombies feel repetitive and some self-terminate, while replies describe coordinated zombie hordes as powerful and fun. [COMM-010] This is a reason not to treat either “049-2 is boring” or “049-2 is sufficient gameplay” as universal.

The current sample’s “no second infection bar/no forced global zombie zero” remains a strong design rationale, not a researched player preference.

## 5. Server / Plugin Precedent

- SCP-008-X demonstrates one plugin infection/medical treatment implementation. It does not implement M07 room contamination or a decontamination workflow. [TECH-008]
- Public server evidence did not reveal an inspectable Beta-7/Cleanse server event with duration, team size, route or counterplay. [SERVER-001..003]
- `No comparable public server example found` is not evidence that the idea is bad or unprecedented; it is a coverage limit.

## 6. Plugin / Technical Precedent

Current sample maps to existing M07 `IWorldEffectService` and `CleanseRequest/Result`, not a second contamination service. Runtime implications already present in the sample: Cleanse is scope/tag-based; matching may clear multiple effects in that room; `NoMatchingEffect` is not success. The interaction/task provider remains future runtime work and must not extend WorldEffect lifetime. No production API behavior was changed or revalidated in this research phase.

## 7. Failure Modes and Positive Patterns

- **Failure risks:** `STATIC_HOLD`, `EXCESSIVE_TRAVEL`, `UNCLEAR_OBJECTIVE`, `ROLE_CONFUSION`, `ONE_SIDED_FUN`, `EVENT_HIJACKS_ROUND`, “role-only branch becomes generic combat.”
- **Patterns worth preserving:** `VISIBLE_WORLD_CHANGE`, `NATURAL_SL_OBJECT`, `ROLE_SPECIALIZATION`, `CLEAR_SHORT_TERM_GOAL`, `ROUND_STATE_REACTIVITY`.
- **Counter-evidence:** Native 049 gameplay is about combat/resurrection; native death/respawn creates changing sides. A Cleanse objective that requires long uninterrupted standing could steal focus from those native interactions. No external playtest has established that short interruptions are enough counterplay.

## 8. Research Question Resolution

| # | Question resolution | Evidence / finding | Design impact |
|---|---|---|---|
| 1 | **ANSWERED** | Official 049/049-2 mechanics are corpse resurrection and role threat; room pollution is not native. [SL-008, SL-009] | NO_CHANGE — keep role threat vs environmental effect separate and show the distinct result. |
| 2 | **PARTIALLY ANSWERED** | Official respawn default/time system and map layout provide timing constraints, but no route timings or server sample confirms arrival before 45s. [SL-003, SL-005] | MODERATE_REWORK — do not promise the 45s opportunity is routinely reachable; collect server telemetry and trigger-time data. |
| 3 | **PARTIALLY ANSWERED** | A short interaction with interrupts is plausible, but no direct player evidence establishes a satisfying duration, defense window or interruption exploit. | MODERATE_REWORK — use a short multi-step action/interruptible window only after unfamiliar-player and server test; never force a static hold solely to fill time. |
| 4 | **PARTIALLY ANSWERED** | Beta-7 source identity centers hazards and contaminated areas, not ordinary 049 combat. [LORE-001] | MODERATE_REWORK — role-threat-only should not qualify as a full Beta-7 mission without a separate hazard fact. |
| 5 | **PARTIALLY ANSWERED** | A room-level environmental marker can locate hazard, but no research establishes how much location detail leaks SCP identity/location. [SL-008, current sample] | MINOR_CHANGE — report affected room and hazard state, not source SCP position unless explicitly observed. Test UI readability. |
| 6 | **PARTIALLY ANSWERED** | SCP-008-X shows an infection plugin pattern with treatment, but no comparable public room-Cleanse precedent was found. [TECH-008] | MODERATE_REWORK — reuse M07 WorldEffect/Cleanse; do not invent infection spread bar or equate an infection plugin with existing runtime. |
| 7 | **ANSWERED** | Native 049/049-2 threats and M07 local WorldEffect are independent facts; full global removal of every 049-2 is not the event’s environmental success condition. [SL-008, SL-009] | NO_CHANGE — retain local hazard resolution while reporting remaining combat threat separately. |
| 8 | **PARTIALLY ANSWERED** | Beta-7 explicitly handles broad extreme CBRN hazards; Nu-7 includes a CBRN platoon in a battalion-scale catastrophe response. This creates overlap rather than a clean canonical split. [LORE-001] | MAJOR_REWORK — refer to the separate boundary dossier in synthesis; define incident scale/armed facility operation, not just “more dangerous BIO.” |

## 9. Design Findings

1. **Strongest existing distinction:** Room contamination is not 049’s body count. The sample is correct to model and resolve those states independently.
2. **Main weakness:** The role-threat-only fallback does not preserve Beta-7’s source-derived specialization. Remove it as a qualification path or make it an explicitly partial/no-BIO-objective branch.
3. **Timer risk is real but not resolved by research.** 45 seconds is a known project duration; current external evidence cannot tell whether participant arrival normally occurs in that window. This is a telemetry/map-time question, not a community poll alone.
4. **Cleanse is not player-validated.** An interruptible room action should stay a hypothesis until its duration, visibility and counterplay are playtested.

## 10. Design Impact and Confidence

**MODERATE_REWORK:** keep the dual-track facts and M07 Cleanse; remove the idea that only 049/049-2 is enough to call a full Beta-7 biohazard response. Revisit the arrival window through server timing and design flow.
**Confidence: LOW–MEDIUM.** Lore source is direct but canon-plural; native mechanics are strong; player and server samples for Cleanse are insufficient. The only new 049-2 sentiment is one split Reddit thread.

## 11. Bias / Coverage Gaps

Research is English-source heavy. Bilibili custom event pages could not be opened. No player test measured Cleanse comprehension or standing duration. No comparable server configuration or telemetry was accessible. Current M07 behavior is repository-based, not a new live verification.

## 12. Phase 5 Design Revision Inputs

- **KEEP:** Separate active 049/049-2 role threats from a room-scoped WorldEffect; local Cleanse result; no autonomous spread; no global zombie-zero requirement.
- **CHANGE:** Make an active contamination/CBRN fact the entry condition for full Beta-7 identity; make role-only presence partial scouting/containment assistance or not an event.
- **REMOVE:** Any implicit claim that Beta-7 is a 049-specialist unit, or that 45s guarantees a reachable objective.
- **VERIFY LATER:** Actual time-to-site distribution, Cleanse completion time/interruption rate, hint location precision, low-population wave conditions, and player comprehension.

## 13. Research Question Status Summary

2 ANSWERED · 6 PARTIALLY ANSWERED · 0 CONFLICTING EVIDENCE · 0 INSUFFICIENT EVIDENCE. These statuses mean the sample questions received research-based responses; several are only partially resolved.
