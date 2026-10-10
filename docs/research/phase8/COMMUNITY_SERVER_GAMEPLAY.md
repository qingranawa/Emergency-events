# Phase 8 — Player Community and Server Practice

## Scope and confidence

This cluster searched public English Reddit/Steam discussions, Chinese public plugin/server material, GitHub repositories and public event-server documentation. Accessible sources were opened directly and indexed in [Evidence Index](EVIDENCE_INDEX.md). The result is **not** a representative player survey: most player evidence is one self-selected Reddit/Steam thread (S4/D), and server sources are mostly README/rules/announcements (S2/D). The research can identify concrete risks and implementation patterns, but cannot say what “players generally like,” compare win rates, or prove that a server feature was successful.

Coverage gaps are explicit: no accessible Bilibili gameplay video or public Chinese player feedback thread was recovered; private Discord content was not accessed; complete round recordings with participant feedback, event frequency and abandonment/round-duration data were not found. Therefore `CHINESE COMMUNITY COVERAGE GAP` and `SERVER OPERATIONS EVIDENCE GAP` remain open.

## Player experience evidence

| Finding ID | Observation | What the evidence supports | What it does not support |
|---|---|---|---|
| C-F-01 | A late-game MTF/Chaos discussion asked for more to do; one proposed extracting items while a reply valued entering without full context as immersive. | Short optional direction may help some late-wave players; information incompleteness may also be part of the vanilla experience. P8-COMM-001. | That objective markers improve retention or that all waves need missions. Single discussion. |
| C-F-02 | A spectator-wait thread contains a report of roughly four minutes and replies describing spectator as a chance to view the map/socialize/rest. | Waiting is a real individual complaint, while spectator time is not experienced identically by all posters. Event-reserving a spectator should be treated as a cost. P8-COMM-002. | The reported duration as a general server average, or how an EE wave would change it. |
| C-F-03 | A post about identifying MTF vs Chaos includes a player saying they struggle to distinguish teams; the same thread is a single, older community example. | A custom faction needs readable team identity and relation cues; color/name alone may not be enough. P8-COMM-003. | Misidentification rates or current 14.2.7 visibility. |
| C-F-04 | A 2025 spawn-wave complaint receives counter-arguments in favor of smaller, more coordinated waves. | Spawn count/frequency has opposing perceived tradeoffs; “fewer elite players” is not automatically better or worse. P8-COMM-004. | Population-level preference or the correct EE squad size. |
| C-F-05 | Separate 049-2 threads range from enjoyment of becoming part of a horde to complaints about repetitive attacks and missing later reinforcement; a 2026 thread contains disagreement on whether zombies are boring or powerful. | Infection/role conversion can offer re-entry and group tactics, but can also feel repetitive or displace expected waves. P8-COMM-005..007. | Current mode balance, snowball rate, or a majority view. Historical versions differ. |
| C-F-06 | Blackout posts include attraction to horror atmosphere and complaints about visibility, forced running, camping or SCP advantage; a 2020 Steam post positively proposes a full-round blackout. | Darkness has both atmospheric upside and agency/navigation downside; scope and duration must be tested in current maps. P8-COMM-008..009. | Current 14.2.7 blackout sentiment or long-term acceptance. |
| C-F-07 | A “Rate my plugins” thread describes an 8-player-max UIU support wave as better-equipped but fewer than MTF. A reply objects to its Lore, gear, and added spectator wait; another suggests a narrower late-round/post-nuke use. | Faction identity, gear advantage, population displacement, timing and vanilla outcome must be considered together. P8-COMM-010. | Accepted UIU premise, safe Round End integration, actual continuing operation, or broad player preference. |

### Finding about community sentiment

No repeated independent sample supports “players prefer complex missions,” “special MTFs are popular,” “players dislike investigation,” or “blackouts are bad.” Multiple points above are observations **within single threads**, not independent-source trends. The most defensible current result is `INSUFFICIENT EVIDENCE` for overall reception and precise duration/frequency. The contradictory 049-2 and blackout views should remain visible in Phase 9 rather than being averaged into a false consensus.

## Public server and plugin precedents

| Evidence | Declared feature / visible pattern | Reusable design lesson | Limits |
|---|---|---|---|
| P8-SERVER-001, AutoEvents | `Protect the President` describes escorting a Scientist President to Escape while opponents can stop them; repository also lists other event modes. | An escort objective can attach to a real player and native Escape state, with an opposing role. Define target identity, participant ownership, death/drop/escape behavior. | Archived private-server repository; no round video, operational effect, balancing result or current compatibility verified. |
| P8-SERVER-002, Characters and Factions | Public Chinese plugin lists specialized respawns/factions (GOC, Hand, Alpha-9, CI/MTF profiles) and role instructions; README self-identifies some abilities as excessive/too powerful. | Role instructions and spawn timing matter; loadout strength can overwhelm mission identity. | README/self-report, EXILED 8.x era, deployment and user outcomes unknown. |
| P8-SERVER-003, AutoEvent 5K Mode | Public Chinese LabAPI plugin README describes multiple factions and endings, and self-reports overpowered role/faction balance. | Multiple endings and custom faction concepts are technically attempted; faction count alone increases balancing and readability burden. | No verified active server, player telemetry or current compatibility. |
| P8-SERVER-004, Blackout plugin | README says it disables all lights, gives everyone flashlights, disables Tesla and uses three original Generators to end the event. | This is a concrete implementation example of broad global blackout and intervention. It exposes that reusing Generator can change the native 079 containment chain; do not copy its semantics. | Old/unknown runtime version, one-star repository at access, no player outcome evidence; existence is not endorsement. |
| P8-SERVER-005, Kigen public rules | Public role rules require roles to follow assigned tasks and restrict unsupported/guess-based attacks. | A custom role needs readable permission boundaries and anti-abuse rules. | Scale, date, enforcement and user feedback unknown. |
| P8-SERVER-006, Einfach Gaming event-server announcement | Announcement describes an event channel, feedback avenue and anti-spawn-teamkill safeguards. | Operators may need out-of-game event communication and spawn protection policy. | Announced/planned operation; no confirmed event footage or post-run evaluation. |
| P8-SERVER-007, Northwood server guidelines | Official guidance addresses modded-server transparency. | Clearly distinguish modified/event rules from vanilla expectations. | Policy evidence, not evidence of fun or balance. |

`P8-TECH-001..003` add framework/script precedents. They do not establish current Emergency Events contracts for leases, participant reservation, faction victory, cleanup, safe map/door state, HUD arbitration or custody tracking.

## Design patterns supported by evidence and gameplay analysis

These are **bounded design inferences**, not proven popularity claims.

| Pattern | Basis | Affected cards | Design use |
|---|---|---|---|
| Keep event direction optional when vanilla already supplies the core fight. | P8-COMM-001 shows both desire for direction and value in incomplete information; P8-SL-004/005 show native objectives/round continue independently. | E11, QRT, late-wave cards | Short state brief and opportunistic action, not a mandatory quest list. |
| Treat special-wave capacity as a scarce resource. | P8-COMM-002/004/010 raise wait/size concerns; P8-SL-002 says waves are a spectator-fed system. | All MTF/GOI participants | Validate who is selected, how many and whether normal waves remain viable; the sources do not supply numbers. |
| Make custom faction identity immediately legible. | P8-COMM-003/010; P8-SERVER-002/003 | CI, GOC, UIU, Alpha-9 | Communicate friend/enemy, goal and limits using more than a name or weapon tier. Verify in an unfamiliar-player read test. |
| Separate threat role from environmental state. | Native 049/049-2 and M07 WorldEffect are separate facts; Phase 4 DD-04 and Beta-7 research. | Beta-7, GOC Bio, UIU Biohybrid, Nu-7 profile | A role count cannot stand in for contamination; each event declares its own eligibility facts. |
| Turn transport into contestable custody, not empty travel. | AutoEvents President escort precedent; Phase 4 item-drop evidence SL-010; ordinary item mechanics P8-SL-006. | Alpha-4, Delta-5, Iota-10, GRU-P, GOC Bio, Serpent’s Hand | Identify target, last-known location, recover/drop rules and recipient; no evidence says any duration is optimal. |
| Bound environmental disturbance and preserve player choice. | Conflicting blackout sentiments P8-COMM-008/009; P8-SERVER-004 demonstrates a global-dark implementation, not its success. | Blackout, ARI Lights, 079 facility events | Local/temporary scope, visible safe routes, optional response and natural expiry are testable hypotheses, not currently verified outcomes. |
| Preserve native outcome semantics. | Official Generator/079 and victory facts P8-SL-003..005; DD-05/06. | Blackout, Generator Cascade, Decon, Warhead, Evacuation | Treat original objects as their actual systems. Event status and vanilla winner remain separate. |

## Failure patterns and mitigations

| Failure mode | Evidence basis | Affected events | Phase 9 mitigation |
|---|---|---|---|
| `ROLE_CONFUSION` / custom-faction unreadability | P8-COMM-003; P8-COMM-010 shows disagreement about UIU gear and identity. | Chaos Alpha/Sabotage, GOC, UIU, Alpha-9, QRT | Show faction/relation/goal at a glance; test with first-time readers; don't infer friends from Lore names. |
| `RESPAWN_STARVATION` / added waiting | P8-COMM-002/004/010 plus spectator-fed native waves P8-SL-002. | Special MTF and GOI wave events | Treat selection as a limited allocation; do not assume the event creates net new players. Measure normal wave timing on target server. |
| `ONLY_KILL_COUNTERPLAY` / generic gunmen | P8-SERVER-002 declares several faction waves but often uses combat; Community sources do not prove combat-only is broadly disliked. | GOC Assault, Chaos Alpha, GRU-P, some MTF assaults | Require a distinctive objective consequence or explicitly keep as simple spawn profile, not a falsely “unique” mission. |
| `STATIC_HOLD` / darkness disables agency | P8-COMM-008/009; P8-SERVER-004 demonstrates a broad dark interval. | Ritual, blackout, generator, protect/hold | Test sightlines and alternate actions; convert long holds only where there is a natural contest, not automatic timers. |
| `OBJECTIVE_HIDING` / `TARGET_LOSS` | Native inventory is transferable; event plugin docs show objectives depend on plugin handling. P8-SL-006; Phase4 SL-010; P8-SERVER-001. | All pickup/sample/record/item transport cards | Require recoverability, owner-scoped tracking and clear expiry behavior before production; these are EE runtime gaps. |
| `NOVELTY_ONLY` / powerful unit replaces task identity | P8-COMM-010 and P8-SERVER-002/003 include gear/balance concerns. | Alpha/Chaos specialized wave, Nu-7 profiles, UIU | Unit identity must change mission behavior, not just loadout; use standard loadouts unless the role justifies otherwise. |
| `EVENT_HIJACKS_ROUND` | Low-quality but direct blackout examples and special-wave wait concerns; vanilla Generator, decon and Warhead are high-impact real systems. | Global blackout, evacuation, Warhead, decon and chain cards | Keep optional scope and bound duration; all irreversible state changes need DD-06 semantics. |

## Regional and platform comparison

**`INSUFFICIENT COMPARABLE EVIDENCE`.** International evidence in this pass is mostly English Reddit/Steam plus public GitHub. Chinese evidence is mainly plugin README/rules and a Chinese newsletter page about the same Scripted Events developer project; no reliable player feedback sample or accessible Bilibili playthrough was obtained. These samples differ in evidence type and cannot support a claim that Chinese and international players prefer different event styles.

## What remains for Phase 9 / live validation

- Recruit unfamiliar Chinese and English readers separately; ask each to restate mission, relation, first action, counterplay, success/failure and what happens after event completion.
- Run a target-server pilot with normal Respawn tracking: queue size, event slots, time-to-next-wave, proportion of participants who know the objective, optional objective participation, round duration and abandonment/AFK signals. No such telemetry was found in public sources.
- Record full gameplay, not highlight clips, for escort, blackout, custom factions and biohazard; include player interviews from both sides and from spectators.
- Keep server-specific values out of design claims unless multiple comparable operations or a controlled test supports them.
