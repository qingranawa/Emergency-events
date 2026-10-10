# Phase 8 — Research Gaps and Non-Research Decisions

## Purpose

This register separates missing evidence from decisions that belong to the project or Runtime. It does not silently resolve Phase 4 question statuses, DD-01..06, or Phase 7 conclusions. Phase 4 totals remain: 2 CONFLICTING, 10 INSUFFICIENT, 26 PARTIALLY ANSWERED, 2 ANSWERED. Exact original question statuses are retained in the Phase 4 dossiers and summary. Any Phase 8 follow-up is new work and must not be inserted into the frozen Phase 4 Evidence Index without a new evidence record.

## Phase 4 questions still conflicting

| Question | Why it matters | Existing evidence | Missing evidence | Best source / next validation | Stop condition |
|---|---|---|---|---|---|
| E11 Q1 — Should ordinary MTF receive more late-game objective direction? | Determines whether E11 remains free-form response or gains optional mission cues. | Conflicting individual views on extra goals vs partial-information immersion. Phase4 E11 dossier; Phase8 P8-COMM-001. | Comparable play sessions, unfamiliar-reader comprehension, retention/participation measures. | Controlled target-server sessions with a short brief vs no brief, plus interviews across waves. | Stop after a few comparable server runs reveal whether cues change first action without reducing vanilla play; if still mixed, keep objective optional. |
| Blackout Q1 — Does darkness create useful atmosphere or mainly frustration/advantage? | Scope and duration determine whether incident preserves agency or becomes a vision penalty. | Historical/community comments show both horror appeal and navigation/agency complaints. Phase4 Blackout dossier; P8-COMM-008/009. | Current 14.2.x first-person footage, map visibility, flashlight use, SCP/human advantage under controlled duration. | Full round recording and post-round feedback with active/no 079, local/global variants. | Stop after target build and representative map establish safe visibility/agency bounds; keep uncertain preference as a project choice. |

## Phase 4 questions still insufficient

| Question | Why it matters | Existing evidence | Missing evidence | Best source / query or validation | Stop condition |
|---|---|---|---|---|---|
| E11 Q3 — Are particular routes/target timing fair? | Standard-response map flow and travel time. | Wiki maps/zones only; no EE route telemetry. | Current target-map walk time, crowd/choke behavior. | Real test server, each production map/config; route walk plus adversarial run. | Stop when supported route constraints are recorded for maps in scope; otherwise mark map-specific. |
| Nu-7 Q3 — Does a two-player carry loop have value / viable minimum? | The original profile proposal could reduce to a fragile courier. | No matched player/server instance. | Minimum team size and alternate action requirements. | Two-player and larger-team adversarial playtest only if owner reopens an independent concept; DD-01 currently suspends it. | Do not research while suspended; reopen only after a separately approved design question. |
| Nu-7 Q6 — Is there a server practice for specialist CBRN carry/escort and anti-stall? | Determines whether carrying can be contestable without hiding the target. | Generic transport and item precedents only. | Comparable CBRN scenario, loss/recovery and player outcomes. | Public full match recordings or direct operator interview after approved Nu-7 concept. | Stop after specific comparable play evidence or document unavailable. |
| Nu-7 Q8 — How often should specialist reinforcement appear? | Frequency can dilute E11 or make specialist identity routine. | Opposing individual wave views. | Multi-server frequency, population and acceptance evidence. | Server config/changelog plus player data across server styles. | Research cannot set EE frequency without project policy; use evidence only to bound tradeoffs. |
| UIU Q2 — Do investigation branches exist in mature server play? | Whether a staged evidence chain has a proven play pattern. | One UIU wave discussion is not investigation evidence. | Full investigation gameplay and observed branch decisions. | Public full event recordings or operator docs after DD-02 is reopened. | Do not undertake while independent UIU event is deferred unless owner authorizes research for a new premise. |
| UIU Q3 — Do short evidence interactions fit SL tempo? | Long reading/terminal activity can conflict with fast FPS combat. | No user test; Phase4 suggested short text/physical action. | Novel-reader comprehension and in-round time/attention. | Unfamiliar-reader walk-through first, then a test server only if premise approved. | Stop after test shows whether one short clue/action is understood; not a population preference study. |
| UIU Q7 — Can players be required to surrender a custom evidence object? | Affects authority, opposition, counterplay and potential abuse. | Lore does not grant blanket authority; no server rule precedent researched. | Server policy and player reaction to requests/compulsion. | Specific server's rules/operator interview; project policy review before playtest. | Owner decides permissible authority; external practice cannot approve coercion. |
| UIU Q8 — How does UIU/custom faction affect Round End and participant release? | Tutorial/Winner/faction lifecycle can prolong or misdeclare the round. | Official Tutorial/round pages are limited; no accessible server proof. | Current API/source path and actual server end behavior. | Runtime source review plus isolated live server test; not internet preference research. | Stop only when implementation and live Round End behavior are observed on target build. |
| Blackout Q4 — Can players understand/locate a non-forcing response? | Determines whether incident has agency without mandatory waypoint. | No current server test of optional clues. | Blind player route choice and clue comprehension. | Read test, then gameplay observation with no forced objective marker. | Stop after unfamiliar players locate or appropriately ignore the incident without HUD map dump. |
| Blackout Q7 — Can no-response expiry differ clearly from success? | A no-action branch must not accidentally reward inaction. | No player study of the exact design. | Player comprehension of failure/expiry and world state. | Target server test with separate success/failure/expiry messaging and outcome observation. | Stop after testers distinguish states and no branch stalls vanilla round. |

## Cross-cutting external evidence gaps

### CHINESE COMMUNITY COVERAGE GAP

Chinese searches used public terms for 特殊九尾狐、自定义阵营、服务器事件、特殊复活、停电、感染、活动服 and plugins. Accessible results were mainly public plugin documentation, server rules/listings and a translated developer feature. One Bilibili video page returned an internal access error; title/snippet/thumbnail were not used as evidence. No comparable sample of Chinese players discussing the same event loop was found. Do not infer cultural differences.

### SERVER OPERATIONS EVIDENCE GAP

Public repositories/announcements establish that a feature was described or coded, not that it was deployed continuously, understood, balanced or retained after feedback. Missing: complete round videos, deployment frequency, concurrent wave counts, average round duration, event abandonment, player interview, and revision/changelog after failures. A single server cannot define “best practice.”

### 14.2.7 behavior validation gap

14.2.7 was the newest official release found at access, but official Wiki mechanics pages are not pinned to that build and no target EE test server was identified. The exact map, item drop, 079/door/light behavior, visibility and Tutorial lifecycle must be verified on the actual intended server. Historical community claims are not converted into current mechanics.

### Lore coverage gap

MTF/GOI hubs provide a useful cross-unit overview, but a Hub is not a representative collection of every story or canon. Specific group doctrines (GRU-P, Scarlet-aligned groups), QRT, Alpha-9 and high-concept capability limits need article/story-specific checking if a card depends on them. This pass checked SCP-3673 and SCP-1730 for Zeta-9/Tau-5 only as case studies. Do not use their special scenes as universal rules.

### High-concept play gap

No public evidence located that measures player comprehension, fairness, safe map behavior or novelty decay for the EE's exact topology, reality, AIC, incorporeal, rift, memetic or custom ritual loops. External technical precedent for plugins does not prove that a target effect exists in current EE or will be fun.

## Project decision, Runtime decision and Live validation (not internet research)

| Issue | Type | Why research cannot decide it | Next action |
|---|---|---|---|
| Reopen Nu-7 CBRN independent event or UIU Investigation | PROJECT DECISION | DD-01/02 already approve suspension/deferment; research does not reverse approval. | Reopen only by explicit Owner request. |
| Cross-event D-Class / faction handling policy | PROJECT DECISION | Lore and server precedent do not establish this project's desired player permissions. | Separate owner decision if a consistent policy is needed. |
| Warhead, Omega-1, Beta-1, UIU authority | PROJECT DECISION + DESIGN | External source cannot grant Site-02/round permission or determine who is justified. | State authorized premise and limits before objective design. |
| M05 Conditions, Crisis AND, mission facts, Professional Response eligibility | RUNTIME DECISION | Current API/compiler constraints and Provider facts decide expression, not server examples. | Source-contract review; keep AnyOf and new Provider pending. |
| ParticipantLease / M02 / Tutorial Round End / custom faction | RUNTIME DECISION + LIVE VALIDATION | Must inspect implementation and observe actual round lifecycle. | Trace source, then isolated server test. |
| Item identity/custody and recovery | RUNTIME DECISION | Vanilla pickups do not provide EE serial/custody contract. | Define identity, owner, drop, recovery and expiry; inspect current APIs. |
| Door/Light/079/resource ownership and Blackout slot/concurrency | RUNTIME DECISION + LIVE VALIDATION | Current ownership/precedence/slot policy is not derived from public plugin examples. | Define event instance lease and validate with active 079, exit routes and parallel events. |
| WorldEffect presentation / Cleanse entry | RUNTIME DECISION + LIVE VALIDATION | Source says current service exists, but player-facing visibility and usable interaction need current EE source/server. | Read current service and inspect actual room/prompt in test server. |
| Event outcome vs vanilla winner | PROJECT/RUNTIME | DD-06 fixed boundary; concrete adapters and rare exception approval remain separate. | Preserve four distinct outcome states; never assign vanilla winner by event default. |

## Stop conditions

- A specific fact question stops when an authoritative page directly answers the narrow fact; version details still need a server build check.
- A preference question stops only when the sample is adequate for its claim; otherwise record insufficient evidence rather than search indefinitely.
- If sources conflict, preserve both and shift the issue to a scoped project choice or controlled validation.
- Do not reopen broad external research before a concrete Phase 9 design question identifies which evidence would change.
