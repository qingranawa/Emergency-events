# Phase 8 — Facility and System Event Findings

## Baseline and evidence boundary

Latest official release found at access was SCP:SL **14.2.7** (30 May 2026; P8-SL-001). The official Wiki pages opened for mechanics are maintained and are not build-pinned. They establish the described native systems, but exact timing, visibility, door types, API behavior and server build must be verified on the target test server. Relevant records: P8-SL-002..008; prior Phase 4 SL-003/005/006/007/014; approved DD-05 and DD-06.

## Native mechanism findings

| Native anchor | Confirmed page-level behavior | Design consequence |
|---|---|---|
| MTF / Chaos respawn | Native reinforcement uses a Respawn token flow from Spectator population; details vary by server configuration and wave mode. P8-SL-002 / Phase 4 SL-003. | A custom event wave consumes or redirects real waiting players unless the runtime explicitly defines otherwise. Count normal-wave delay on the target server; public pages do not quantify EE impact. |
| Generator / Emergency Power Station | Three Emergency Power Stations in HCZ are part of SCP-079 containment: access/start triggers an opposed sequence and notification to 079. They are not ordinary building electrical repair. P8-SL-003 / Phase 4 SL-006. | `SYSTEM_GENERATOR_CASCADE` cannot use native Generator as generic power restoration. If Generator state is touched, it is a change to 079 containment facts and must be treated as real round state, not a temporary light switch. |
| SCP-079 / blackout / doors | Native 079 has room/area blackout and door control capabilities. P8-SL-004 / Phase 4 SL-007. | An EE blackout or door override overlaps with native 079 resources. Design cannot assume exclusive ownership, and a script must not impersonate or silently override active 079 behavior. |
| Victory conditions | Native round outcomes derive from original team/state conditions; the public page lists winner inputs and excludes 049-2 as “living SCP” for that calculation. P8-SL-005 / Phase 4 SL-014. | Event objective success, event lifecycle, participant exit and vanilla winner remain separate under DD-06. Tutorial/custom team Round End behavior remains unverified. |
| Decontamination | Native LCZ decontamination announces and closes the zone as the round space compresses. P8-SL-007. | This is not a reversible generic bio timer. An event that triggers it must accept its real irreversible consequence and provide evacuation readability; cleanup must not pretend the zone reopened. |
| Warhead | Native Alpha Warhead can destroy underground facility and force Surface evacuation. P8-SL-008. | Treat detonation and state changes as irreversible world facts; event success cannot assign a vanilla winner. Objective permissions must be resolved before active use. |
| Rooms / zones / route | Official maps divide LCZ/HCZ/EZ/Surface and have a real movement/visibility layout; map travel time and route reachability are build/map-dependent. Phase 4 SL-005 and sample live-validation gaps. | Randomized room objectives, three-zone search and long transport require actual map-path testing; no universal duration can be inferred from Wiki layout alone. |
| Pickup / inventory | Inventory and world objects are native; original items can be held and moved. Details of death/drop/recovery are referenced in Phase 4 SL-010, not inferred from P8-SL-006 alone. | EE custody identity, custom item tracking and anti-hide/recovery are not vanilla contracts. Treat them as separate runtime dependencies. |

## System / chain event mapping

| Event ID | Native anchor and finding | Design implication | Open dependency |
|---|---|---|---|
| `SYSTEM_ARI_DOOR_OVERRIDE` | Real door state is a navigation/control resource; native 079 also operates doors. P8-SL-004. | Can be a bounded M05 gameplay profile, but lock/unlock changes a real route and must not trap players or suppress native 079. | Door lease/priority/safe-exit arbitration; no current EE lease assumed. |
| `SYSTEM_ARI_LIGHTS` | Darkness is an existing facility effect and 079 action. Community response to blackout is split (P8-COMM-008/009). | Prefer local and bounded scope as a design hypothesis; no evidence proves exact scope/duration is best. | Light lease, 079 coexistence, map visibility testing. |
| `SYSTEM_EMERGENCY_EVACUATION` | Native Escape, Surface and Warhead are actual world states (P8-SL-005/008). | Define who is asked to leave and how this differs from vanilla end/winner; do not make every player stop play without a premise. | Participant scope, Escape adapter, Round End integration. |
| `SYSTEM_079_FACILITY_TAKEOVER` | Native 079 already controls doors/lights/blackout. P8-SL-004. | A second “079” incident risks duplicating/overriding an active playable SCP; either define non-079 cause and affected resources or reconcept. | Resource arbitration and attribution. |
| `SYSTEM_DECONTAMINATION_OVERRIDE` | Native LCZ decontamination is an advancing irreversible round state. P8-SL-007. | Use only if the event premise accepts closure and real player evacuation; don't reset decon during cleanup. | Trigger permission, evacuation boundary, DD-06 integration. |
| `SYSTEM_GENERATOR_CASCADE` | Generator is part of 079 containment, not generic electric supply. P8-SL-003/004. | Existing “activate generators to repair lights/power” framing is contradicted by native semantics; select a distinct facility incident representation or suspend. | New event-specific recovery representation, object visibility and ownership. |
| `SYSTEM_POCKET_RIFT` | Native rooms, doors and traversal are real; the two-point teleport phenomenon is custom. P8-LORE-004 offers a story-level topology example, not runtime support. | If retained, the anomaly must be visible/avoidable and safe; “room teleport” is not an assumed native feature. | Custom phenomenon provider, safe teleporting and map validation. |
| `SYSTEM_MEMETIC_BROADCAST` | Shared HUD, CASSIE/Radio are information channels, not proof of a real memetic effect. P8-LORE-003; runtime shared HUD contract. | False information cannot be a free-form UI lie with no evidence path; players need a perceivable and testable information hazard source. | Source facts, information presentation, Shared HUD channel and CASSIE availability. |
| `SYSTEM_DEADMAN_SWITCH` | Warhead is a real, high-impact world state. P8-SL-008. | Decide authorized controller, cancellation and what “success” changes before implementing; participant death must not silently become vanilla victory. | Controller/authorization facts, Warhead adapter and DD-06 outcome contract. |
| `CHAIN_RANDOM_CHAMBERS` | Uses mixed native objects (rooms, Generator, items) plus random task pool and event-specific participant rules. | Randomness does not make several incompatible mission loops one event; preserve only if the goal and allowed objective pool form one coherent scenario. | Provider pool, participant lease, M02, cleanup, round end. |
| `CHAIN_FACILITY_BLACKOUT` | Native 079 can blackout/control doors; original Generator is a containment objective. P8-SL-003/004. | Under DD-05 remain an M05-managed Event with Facility Incident Gameplay Profile. It is not a new Director category, not an “all players repair power” objective, and does not block native Round End. | Slot/concurrency, Door/Light/079 arbitration, recovery object, duration and real visibility validation remain open. |

## Three design classifications (not M05 categories)

- **Environmental Incident:** bounded environment change that modifies risk or routes; response can remain optional. Example candidate: localized lighting disturbance. It must have a natural expiry and must not imply that every player has joined a mission.
- **Objective Event:** a declared player group has a task, visible objective and defined resolution. It uses the existing Event lifecycle; this label does not create a new Director category.
- **Chain Scenario:** player actions and real game state change which subsequent phase is available. Each phase needs a causal state transition, not only a timer.

These labels are research/design vocabulary. M05 publicly exposes the current EventDefinition fields and current categories; do not infer a new Incident scheduler or Director behavior from this taxonomy. DD-05 expressly keeps Blackout under the M05 Event lifecycle. Concurrency, slot usage and exact timing are **not approved** by this research.

## Counter-evidence and limits

P8-COMM-008/009 show both blackout-atmosphere interest and complaints about blindness/forced movement; P8-SERVER-004 shows a plugin implementing total darkness and Generator-based ending but has no reported outcome data. Therefore no claim is made that “darkness is fun,” “blackout is inherently annoying,” or that a particular duration is suitable. The only strong conclusion is that darkness reduces information while possibly adding atmosphere, so scope, navigation and agency need direct target-server testing. Active 079, each door/light resource and safe egress must be monitored.

## Runtime / live boundary

This research did not implement or verify current EE interfaces. Before any facility card enters Runtime Specification, inspect source for the existing event registration, resource ownership, round-end checks and current 079/M07 integrations. Then run target-server tests for a normal 14.2.x server build, active 079 and no 079, each affected door/light, extraction/exit safety and expiry/reload. Do not treat external LabAPI/EXILED hooks as an Emergency Events production contract.
