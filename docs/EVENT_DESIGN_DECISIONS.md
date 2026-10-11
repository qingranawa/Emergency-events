# Emergency Events — Phase 6.1 Owner Decisions Ratification

**Decision Record：DD-01 至 DD-06 已于 2026-10-09 批准；DD-07 已于 2026-10-10 批准。** 批准确认的是设计方向和边界，不代表设计已全面同步、运行时契约已完成、生产实现已存在或实服验证已通过。

**依据：** Phase 4 研究档案、Phase 5 样板状态、当前本地 `main` 源码与项目负责人明确批准的 DD-01 至 DD-07。未开展新一轮外部研究；本轮不修改正式事件卡、Gameplay Sample 或生产代码。

## Owner Decision Sheet

| Decision ID | Decision Question | Previous Agent Recommendation | Approved Option / Owner Choice | Decision Status | Approved On |
|---|---|---|---|---|---|
| DD-01 | Nu-7 CBRN 是否保留独立事件？ | B；当前独立卡按 D 暂停 | **B — 保留为 Nu-7 Mission Profile；暂停当前独立事件概念** | APPROVED | 2026-10-09 |
| DD-02 | 是否开发独立 UIU Investigation Event？ | D；若继续再评估 A | **D — 暂缓独立 UIU Event**；不批准任何具体 Mission Premise | APPROVED | 2026-10-09 |
| DD-03 | E11 Event 是否规定 D-Class 处置？ | A；不增加事件规则 | **A — 不增加 E11 专属 D-Class 规则** | APPROVED | 2026-10-09 |
| DD-04 | BIO 专业响应如何声明资格？ | C；分离 Crisis 与目标事实 | **C — 声明式专业资格，区分 Crisis 与 Mission-specific Facts** | APPROVED | 2026-10-09 |
| DD-05 | Facility Blackout 在调度中的定位？ | A；M05 Event + Facility Incident Profile | **A — 继续由 M05 Event 生命周期管理；Incident 仅为 Gameplay Profile** | APPROVED | 2026-10-09 |
| DD-06 | Event Outcome 如何与原版胜负分开？ | B；独立结算 + 真实世界状态间接影响 | **B — 独立结算；真实状态可间接影响原版结果，不直接指定 Winner 或强制结束回合** | APPROVED | 2026-10-09 |
| DD-07 | 是否继续推进 `FOUNDATION_QRT` 独立事件？ | 暂停当前独立事件；保留 Response Profile 为未来候选 | **C — 暂停当前独立事件设计；Profile 仅为未来候选，尚未批准** | APPROVED | 2026-10-10 |

> 下方每张 Decision Card 保留原候选、比较与 Phase 6 Agent 建议作为历史记录，并分别列出负责人批准的决定及仍未解决的问题。批准不等于实现或验证。

## 1. Current Baseline

### 1.1 五张 Sample 与研究状态

以下是 Phase 5 已记录状态；Phase 6.1 仅在决策索引中增补管理状态，不改 Sample 正文。

| Sample | Phase 5 状态 | Phase 4 Research Gate | Phase 6.1 当前决策状态 |
|---|---|---|---|
| FOUNDATION_E11_SWEEP | GAMEPLAY COMPLETE / RESEARCH REVIEWED | PARTIAL | DD-03 已批准不增加 D-Class 规则；DD-06 已批准常规 Outcome 边界；Sample 未修改 |
| FOUNDATION_BETA7_BIO | GAMEPLAY COMPLETE / RESEARCH REVIEWED | PARTIAL | DD-04 已批准 Crisis 与 Mission-specific Fact 分层；运行时资格仍受阻；Sample 未修改 |
| FOUNDATION_NU7_CBRN | RECONCEPT REQUIRED；当前概念验证失败 | 未通过 | DD-01 保留 Mission Profile、暂停独立事件；Event ID / Sample 正文保留 |
| GOI_UIU_INVESTIGATION | DESIGN BLOCKED | PARTIAL | DD-02 暂缓独立 Event；不批准具体 Mission Premise 或 Site-02 权限 |
| CHAIN_FACILITY_BLACKOUT | GAMEPLAY COMPLETE / RESEARCH REVIEWED | PARTIAL | DD-05 批准 M05 Event Profile；slot、并发与资源仲裁仍开放；Sample 未修改 |

Phase 4 汇总了 40 个 Research Question：2 ANSWERED、26 PARTIALLY ANSWERED、2 CONFLICTING EVIDENCE、10 INSUFFICIENT EVIDENCE。证据索引记录 40 条材料；研究档案没有中文玩家体验的可用样本，也没有现代服务器的运营时长、满意度或失败率数据。五张 Sample 都没有通过完整 Research Gate。详细材料见 [Cross-Sample Synthesis](research/CROSS_SAMPLE_SYNTHESIS.md)、[Evidence Index](research/EVIDENCE_INDEX.md) 及各自 [Research Dossiers](research/)。

### 1.2 Phase 5 Risk Crosswalk

“Phase 5 状态”列保留当时记录；“Phase 6.1 当前状态”按已批准决定更新。旧的待批准标签不代表负责人决定仍未作出。

| Risk | Phase 5 状态（历史） | Phase 6.1 当前状态 | 本轮决定后的处理 |
|---|---|---|---|
| R01 — 污染窗口可能短于到场时间 | REDUCED + PENDING LIVE VALIDATION | LIVE VALIDATION REQUIRED | Beta-7 不依赖固定 45 秒到场前提；V02 测到场与污染有效期，不延长 M07 effect。 |
| R02 — Beta-7 纯角色分支像 E11 | RESOLVED IN DESIGN | DESIGN BASELINE RETAINED | 完整环境危害任务需实际有效的 Environmental Hazard；Role Threat 不替代环境目标。 |
| R03 — 两人 Nu-7 退化为搬运 | REDUCED + PENDING LIVE VALIDATION | DEFERRED | 独立 `FOUNDATION_NU7_CBRN` 已暂停；只有未来重新提出独立事件并获批后才准备 V03。 |
| R04 — BIO Source / AnyOf 未冻结 | PENDING PROJECT DECISION + RUNTIME | OWNER DECISION APPROVED; RUNTIME BLOCKED | DD-04 已批准声明式资格方向；现有 `RequiredCrisisTags` 继续保持 AND，M05 尚不能组合 Mission-specific Facts / AnyOf，Fact Provider 也未实现。 |
| R05 — UIU 授权与 Evidence Provider 缺失 | REDUCED + PENDING PROJECT DECISION + RUNTIME | DEFERRED; RUNTIME BLOCKED | 独立 UIU Event 暂缓；具体授权 premise 未获批，也不得启动相关 Provider 开发。 |
| R06 — Tutorial Round End、阵营与装备生命周期 | PENDING RUNTIME | RUNTIME BLOCKED; LIVE VALIDATION REQUIRED | DD-06 不允许常规 Event 阻止原版 RoundEnd；Tutorial 自定义阵营行为仍未确认。 |
| R07 — Generator 被误写成普通供电恢复 | RESOLVED IN DESIGN | DESIGN BASELINE RETAINED | Generator 保持原版 SCP-079 收容语义，不作为一般电力修复装置。 |
| R08 — 门灯多来源仲裁与安全出口 | PENDING RUNTIME + PENDING LIVE VALIDATION | RUNTIME BLOCKED; LIVE VALIDATION REQUIRED | Blackout Slot/并发、Door/Light/079 仲裁与安全出口仍待契约和实服验证。 |
| R09 — 证据物品藏匿与找回 | REDUCED + PENDING RUNTIME | DEFERRED; RUNTIME BLOCKED | UIU 独立事件暂缓；若未来重开并采用证据物，需先有 Identity/Tracking/Recovery 契约。 |
| R10 — 陌生读者和实服验证缺失 | PENDING LIVE VALIDATION | LIVE VALIDATION REQUIRED | V01–V05 与陌生读者问卷均为未执行计划；V03/V04 受重新批准门槛约束。 |
| R11 — E11 的 D-Class 处置口径冲突 | REDUCED + PENDING PROJECT DECISION | OWNER DECISION APPROVED; DESIGN INTEGRATION PARTIAL | DD-03 已批准 E11 不增加规则；正式卡旧表述留待 Phase 7 内容审计，不在本轮修改。 |
| R12 — 正式胜负及 Optional Objective 边界 | PENDING PROJECT DECISION + RUNTIME | OWNER DECISION APPROVED; RUNTIME BLOCKED | DD-06 已批准常规 Outcome 边界；数据契约、Tutorial 生命周期和清理实现仍缺失。 |

本 crosswalk 是状态映射，不会改写 Phase 5 Sample 或正式事件卡。来源见 [Phase 5 Sample 风险表](EVENT_GAMEPLAY_SAMPLES.md) 与 [Phase 4 Risk 回访](research/CROSS_SAMPLE_SYNTHESIS.md)。

### 1.3 当前代码边界

- M05 `EventDefinition` 当前仅有 `Support` / `NonSupport` 两种 `EventCategory`，`Source` 是 `Foundation`、`Chaos`、`Goi`、`ProfessionalCrisisResponse`、`Internal`；没有 `Incident` 类别、Event Outcome 字段或通用 Fact Predicate。[EventEnums.cs](../Director/EventEnums.cs#L19-L35) · [EventDefinition.cs](../Director/EventDefinition.cs#L17-L66)
- `RequiredCrisisTags` 是逐个检查的合取语义；`DirectorContext` 暂无 WorldEffect / 环境污染字段。`BIO` 当前由 M04 的 `Scp0492Count >= ActivationThreshold` 判定，因此是危机评估事实，不等同于房间内仍活动、可感知、可处理的环境危害。[EventEligibilityService.cs](../Director/EventEligibilityService.cs#L53-L117) · [DirectorContext.cs](../Director/DirectorContext.cs#L13-L73) · [BioCrisisDetector.cs](../Crisis/Detectors/BioCrisisDetector.cs#L18-L32)
- `ProfessionalCrisisResponse` 要求至少一个 Crisis Tag；候选使用 eligible spectators，专业响应 tracker 按 tag 和响应等级消费。它没有额外任务目标资格语义。[EventEligibilityService.cs](../Director/EventEligibilityService.cs#L58-L77) · [EventDirector.cs](../Director/EventDirector.cs#L248-L304)
- M02 保留原版刷新阵营、队列和职业选择，截断原版 Primary Wave 人数并记录实际出生成员；没有事件小队的原子预留接口。[ReinforcementManager.cs](../Reinforcement/ReinforcementManager.cs#L176-L241) · [ReinforcementManager.cs](../Reinforcement/ReinforcementManager.cs#L244-L312)
- M07 已有 room-scoped typed WorldEffect 查询、Cleanse 请求和结果；目前 SCP-049 是该污染 effect 的 producer。污染表现会尝试获取 M07 自己的房间视觉 lease，失败时 effect 仍可活动并记录能力缺失。没有 Event Pack 的 WorldEffect 注册/owner 接线或 Cleanse 交互入口。[IWorldEffectService.cs](../RoleVariants/WorldEffects/IWorldEffectService.cs) · [ScpAugmentationRuntimeService.cs](../RoleVariants/Runtime/ScpAugmentationRuntimeService.cs#L588-L637) · [EVENT_PACK_DEVELOPMENT](EVENT_PACK_DEVELOPMENT.md)
- Shared HUD 的 fragment 发布/清理服务和 M07 Badge projection 已有实现，但现有 Event Pack 尚未建立 source-owned 对接契约；Badge 服务由 M07 runtime 内部持有。不能推定 Event Pack 可以安全写入 M07 身份或玩家 Rank。[SharedPlayerHudService.cs](../RoleVariants/Runtime/SharedPlayerHudService.cs#L61-L100) · [VariantBadgeService.cs](../RoleVariants/Runtime/VariantBadgeService.cs#L28-L88)
- M05 框架已有候选、重验证、成本/专业响应消费和 M05 生命周期；生产 Event Pack 尚未开始，当前没有 EventInstance 执行、ParticipantLease、通用 EventResourceOwnership、UIU provider、Blackout recovery service 或 Event-to-Vanilla outcome adapter。[EVENT_PACK_DEVELOPMENT](EVENT_PACK_DEVELOPMENT.md#当前边界与权威来源) · [RUNTIME_CONTRACTS](RUNTIME_CONTRACTS.md#m05-director-contract)

### 1.4 本轮判断用语

`SUPPORTED` 表示既有来源支持限定事实；`PLAUSIBLE` 表示设计推论仍需验证；`UNRESOLVED` 表示当前证据/契约不足；`NEEDS LIVE VALIDATION` 表示要在实际地图、客户端或服务器核实；`PROJECT DECISION` 表示外部证据不能替项目决定。这里的定性比较不是新评分，不修改 Mission Identity 分数或 Sample 状态。

## 2. Decision Register

以下候选、比较和 Agent 推荐均为历史提案；每卡的 Approved Decision 与 Owner Decision 字段是当前有效决定。

## DD-01 — Nu-7 CBRN 是否保留独立事件

**Decision Question**\
`FOUNDATION_NU7_CBRN` 应继续成为一张独立任务卡，改为 Nu-7 的共用任务配置，降为 Rare Scenario，还是暂停当前事件概念？这不决定是否保留 Nu-7 组织或其 CBRN 能力。

**Current State**\
Phase 5 将当前 CBRN 卡标为 `RECONCEPT REQUIRED`，并判定当前概念验证失败；Phase 6.1 的独立事件管理状态为 `INDEPENDENT_EVENT_SUSPENDED`：独立使命与 Beta-7 重叠，低人数搬运不足以构成大规模武装行动，重装备不能单独产生身份。Nu-7 父级的设施级武装响应有仓库研究依据；Nu-7 CBRN 作为独立小队任务仍属 Project Adaptation，尚无足够玩家/服务器先例支持。[Nu-7 Dossier](research/NU7_CBRN_RESEARCH.md) · [Beta-7 vs Nu-7 Comparison](research/CROSS_SAMPLE_SYNTHESIS.md#2-beta-7-vs-nu-7-cbrn-research-comparison) · [Mission Identity: Nu-7](MISSION_IDENTITY.md)

**Evidence Basis**\
`LORE-001` 将 Nu-7 描述为营级武装力量，包含 CBRN 排，并用于大型设施失联、全站突破、敌对渗透或灾难响应；同一资料也把 Beta-7 的生化/化学/放射危害处置写得很广。当前研究给出的 Boundary 是 `PARTIALLY SUPPORTED`，不是两张独立事件已被证明成立。`SL-005` 支持真实区域、门、电梯、出口和净化时间压力，但不支持预设路线时长。`SL-010` 支持拾取物可移动/丢弃，却没有任务序号、藏匿防护或找回账本。Phase 4 对两人运输玩法和目标频率都为证据不足。[LORE-001 / SL-005 / SL-010](research/EVIDENCE_INDEX.md) · [Nu-7 Q3/Q6/Q8](research/NU7_CBRN_RESEARCH.md#8-research-question-resolution)

### Candidate Options and Comparison

| Option | SL Fit | Lore Fit / Mission Identity | Gameplay Value / Novelty / Counterplay | Round Integration | Complexity / Runtime Dependencies | Live Validation / Main Risks |
|---|---|---|---|---|---|---|
| **A — 独立重概念**：在有明确设施级复合危机时，设计武装危害区行动 | 真实区域、门、设施状态、撤离可提供锚点；需一个明确且可感知的危害事实 | 父级 Nu-7 有依据；CBRN 独立使命需标 `Project Adaptation`。若目标行为是设施区域夺控而非样本清理，身份潜力较高 | 可以组合路线控制、压制、护送/撤出；非击杀反制需由具体危机自然产生；当前没有完整玩法证明其独特性 | 中高：大量玩家/敌对方可能被卷入，必须可终止、不改原版胜负 | 高：需要规模和目标事实 Provider、区域控制/参与者安排、目标丢失处理及资源所有权 | 必须通过设施规模、意图清晰、对照 E11/Beta-7 的实服测试。风险：人为编造危机、重装 E11、Beta-7 加枪 |
| **B — Nu-7 Mission Profile**：CBRN 是 Nu-7 的行动配置，不要求独立完整 Event | 依赖承载它的实际任务，可继续使用 SL 原生区域和状态 | 与营级 Nu-7 父级身份一致；承认 CBRN 是组成能力而非独立 Canon 组织 | 有实际设施控制目标时可支援 Nu-7 事件；Profile 本身不制造第二套体验，也避免单独卡重复 Beta-7 | 由承载事件决定，不额外创建一条刷新/胜负链 | 低至中：仍须定义 host Event 的任务边界、装备、参与者和污染接口；当前 Profile/Loadout 注入契约也未完成 | 只在某张已批准任务确实需要时测；风险：如果 Profile 被当成单纯装备变体，仍是换皮 |
| **C — Rare Scenario**：只在设施级复合危机下启用独立 Nu-7 CBRN | 需真实回合状态支持；若前置完全由脚本创造，则 SL Fit 降低 | Rare 只解释低频，不会自行证明职责与 Beta-7 不同 | 可以留给高辨识度多区域行动，但目前没有确认的目标、反制或 Rare 前置 | 低频可降低增援压力，但仍会改变 Round 节奏 | 高：复杂前置、分支、故障回收和 Rare 防重入仍需实现 | 先完成概念与前置事实审核，再做 live；风险：用 “Rare” 掩盖使命没有成立 |
| **D — 暂停当前概念**：保留 Event ID / 历史记录，不进入候选 | 不引入新的 SL 玩法 | 不作独立 Lore 声称；Nu-7 和 CBRN 能力仍可在其他设计中存在 | 当前无独立玩法价值；避免和 E11/Beta-7 重复 | 最低干扰 | 最低，不消耗 Event Pack 执行资源 | 不需实服测试；风险：Nu-7 内容少一张，但能避免未验证卡进入生产 |

**Previous Proposal — Agent Recommendation (pre-ratification): B（当前独立卡先按 D 暂停）**\
把 CBRN 保留为 Nu-7 的 Mission Profile，而不是要求它必须有独立 Event。只有某个经批准的设施级任务确实需要 CBRN 能力，而且玩家行动、区域控制结果和 E11/Beta-7 边界都已写清时，才重新评估 A 或 C。这样保留丰富单位体系，不把 CBRN 排/重装备当独立玩法凭据。代价是 Nu-7 CBRN Event 暂无生产候选资格。

**Discouraged**\
不要按当前卡直接保留；不要仅提高人数、枪械或污染阈值来制造区别；不要因为名字属于 Nu-7 就把搬运循环认作设施级任务。

**Approved Decision — 2026-10-09**\
B — 保留 Nu-7 CBRN 作为 Nu-7 体系内的 Mission Profile；暂停当前独立事件概念。保留 `FOUNDATION_NU7_CBRN` Event ID 和历史规格；未来只有在出现明确、独立且可玩的任务后，才能重新提出独立事件。此决定不自动批准 Rare Scenario，也不表示 Profile 已实现。管理状态标记为 `INDEPENDENT_EVENT_SUSPENDED`。

**Remaining Open Questions**

- Nu-7 Profile 将来附着到哪项经批准的任务。
- 是否存在不重复 E11/Beta-7、且规模与武装需求有依据的独立任务。
- Profile / Loadout 的 Runtime attach contract。

**Decision Owner：** PROJECT OWNER（本次选择已批准；任何重新提出独立卡的请求仍需负责人审批）；DESIGN（若将来存在承载任务，再界定 Mission Profile）。\
**Owner Decision：** APPROVED · **Owner Choice：** Option B · **Approval Date：** 2026-10-09。

## DD-02 — UIU 进入 Site-02 的任务前提

**Decision Question**\
项目是否愿意设定一个明确的 Project Adaptation，说明 UIU 为什么能进入 Site-02、被允许接触哪些信息/物件，以及 Foundation 如何合作或拒绝？若不愿意，该卡应暂停。

**Current State**\
`GOI_UIU_INVESTIGATION` 的 Phase 5 状态仍为 `DESIGN BLOCKED`，Phase 6.1 管理状态改为 `DESIGN_DEFERRED`。Phase 5 提出的“一次性、限范围基金会联合调查邀请”是候选 Project Adaptation，不是已批准世界事实。当前没有证据说明 UIU 默认有 Site-02 管辖、搜查、扣押、审讯或拘留权限；Tutorial 自定义阵营的 Round End 和生命周期也未确认。[UIU Dossier](research/UIU_INVESTIGATION_RESEARCH.md) · [Mission Identity: UIU](MISSION_IDENTITY.md)

**Evidence Basis**\
`LORE-002` 支持 UIU 是 FBI 下处理异常/超常案件的机构；`LORE-003..004` 给出个别跨组织合作与管辖案例，不能推出对 Site-02 的普遍授权。`TECH-009` 只是已弃用的 UIU 替代 NTF 刷新插件，不是调查玩法先例。`SL-010..011` 表明物品可转移而 Workstation 是武器配件台，不是原生案件终端。现样板 Generic Gunmen Test 为 `PARTIALLY`。[Evidence Index](research/EVIDENCE_INDEX.md#lore-002-uiu-原始机构身份) · [UIU findings](research/UIU_INVESTIGATION_RESEARCH.md#9-design-findings)

### Candidate Options and Comparison

| Option | Premise and Authority | SL Fit / Lore Fit / Mission Identity | Gameplay Value / Novelty / Counterplay | Round Integration | Complexity / Runtime Dependencies / Validation / Risks |
| --- | --- | --- | --- | --- | --- |
| **A — 有限联合调查** | Foundation 为具名案件邀请 UIU；授权限于指定证据、房间和时段，可暂停。UIU 只知道案由与一个核对线索。Foundation 可配合、质疑或中止；对手可夺取/隐藏物件、封路或误导。 | SL Fit：可用真实房间、Pickup、玩家与设施事实，但没有原生案件证据对象。Lore Fit：个案合作支持有限 Project Adaptation，不支持 Site-02 通用授权。Mission Identity：若证据改变下一步行动，可区别 E11。 | Gameplay Value：有分支潜力但未验证。Novelty：中等/未知。Counterplay：争夺/隐藏证据、封路、误导；Foundation 可拒绝或中止。 | 以证据交接、授权撤回或到期结束；不自动改变原版胜负。 | 高：需授权/证据 Provider、关系状态、物件 custody、安全退出；Tutorial 生命周期未验证。V04 与陌生读者验证必需。风险：授权只在 Brief 中而运行时无法表示/撤回，最终退化成武装取物。 |
| **B — 外部案件延伸** | UIU 从 Site-02 外部追踪异常案件线索，怀疑与设施有关但不知道内部情况；必须通过当前回合开放路线、Foundation 接洽或另一个已批准事实进入。仅可接触案件相关线索。 | SL Fit：真实路线/区域可承载，但没有天然入场机制。Lore Fit：调查身份合理，入场是更强 Project Adaptation。Mission Identity：案外线索来源可区别 E11。 | Gameplay Value：情报路线可形成分支但依赖证据设计。Novelty：中等/未知。Counterplay：破坏线索、误导、拒绝访问；不得从身份推断有罪。 | 访问被拒或线索核验后撤出；不把拒绝自动转成敌对关系。 | 很高：需外部案件 Provider、入场授权、证据、追踪与关系决定。需先做读者测试。风险：为入场伪造开放边界或最终变成 E11 任务。 |
| **C — 信息交接任务** | UIU 与 Foundation 约定在边界接收/核验特定证据；只可接触已授权交接物，不得搜查/拘留其他人。Foundation 可交付、拒绝或要求核验；敌方可截获、替换或藏匿。 | SL Fit：真实 Pickup、玩家和交接点可用，核验物件可能需要自定义。Lore Fit：调查/合作是 Project Adaptation。Mission Identity：弱化“进入 Site-02 侦查”的原卡身份。 | Gameplay Value：有物件争夺，但信息决策弱时像运输。Novelty：低到中/未知。Counterplay：截获、拒绝、替换或藏匿。 | 交接失败时撤回；不自动影响原版胜负。 | 高：需物件身份/真实性、source、custody、防藏匿、handoff Provider 和临时关系。需验证交接原型。风险：玩法价值低而系统复杂。 |
| **D — 暂缓独立 UIU Event** | 不设定 UIU 已获授权，也不令 UIU 进入设施；获批某个 premise 后再恢复设计。 | SL Fit：当前无事件玩法。Lore Fit：不新增主张。Mission Identity：保留待定义，不作判决。 | Gameplay Value / Novelty：当前无玩法。Counterplay：N/A。 | 不触碰原版关系或胜负。 | 最低：暂停时无本卡 Runtime 依赖或实服测试。风险：推迟 UIU 专属内容，但避免未经授权进入和处置玩家。 |

**Previous Proposal — Agent Recommendation (pre-ratification): D；若项目批准继续，再优先细化 A**\
先暂停独立卡，直到项目负责人明确接受某个有边界的案件与邀请事实。A 最容易说明“谁批准、范围是什么、Foundation 如何拒绝”，比 B/C 少一层额外情节。即使选择 A，仍需定义授权事实与可验证证据对象，不能把 PROJECT OWNER 的书面决定直接当成 Runtime Provider 已实现。

**Discouraged**\
拒绝“UIU 名称本身带来进入权”的方案；不默认搜查全部设施、收走普通玩家物品、惩罚拒绝交物或拘留 Foundation 人员；不把 Tutorial 当作已能安全阻止 Round End 的角色。

**Approved Decision — 2026-10-09**\
D — 暂缓 `GOI_UIU_INVESTIGATION` 独立事件开发；保留 UIU 身份、历史设计、研究成果和 Event ID。UIU 默认 Site-02 管辖权未获批准；Phase 5 的有限联合调查仅是候选方案，未获批准。不得因本决定启动授权、证据或 Tutorial 系统开发。管理状态为 `DESIGN_DEFERRED`。

**Remaining Open Questions**

- UIU 将来可接受的 Mission Premise 是否以及何时重新提交负责人审议。
- 授权、关系、证据事实与参与者表示的 Runtime contract（仅在获批重开后）。
- 本决定不自动暂停其他使用 UIU 的 Event；逐卡审查其自身 premise。

**Decision Owner：** PROJECT OWNER（未来若重开则审批 Mission Premise）；DESIGN（仅在重开后定义权限范围和可玩性）；RUNTIME（仅在获批后处理授权、关系、物品事实）；LIVE VALIDATION（可读性）。\
**Owner Decision：** APPROVED · **Owner Choice：** Option D · **Approval Date：** 2026-10-09。

## DD-03 — E11 与 D-Class 的处置口径

**Decision Question**\
D-Class 是否属于 `FOUNDATION_E11_SWEEP` 的事件目标？如果需要跨回合统一处理，应由 E11 单卡决定，还是由更高层 Faction / Relation / Mission Policy 统一规定？

**Current State**\
正式卡把“处理 D-Class”列作玩家目标，同时还要求协助 Scientists 撤离，且关系/攻击规则对待救援人员另有说明；Phase 5 Sample 讲的是愿意接应的 Foundation personnel，并没有把 Class-D 明确纳入，也没有区分 Scientists、Guards、Foundation personnel 与 Class-D。故当前是文档口径冲突，不能由事件实现者自行补齐。

**Evidence Basis**\
`LORE-001` 支持 E11 在标准协议失效、多重收容失效时响应，不足以决定其在 EE 中如何处置 D-Class。E11 Dossier 明确把 Q5 归为 `DESIGN DECISION`：来源没有建立一般 D-Class custody 职责，服务器政策也可能不同。`SL-004` 可支撑原版 MTF 进入设施、对抗 SCP/敌对威胁并协助疏散的基本回合语境，但不要求 E11 加一个 D-Class 目标。`SL-014` 提醒不能把该目标默认为改写胜负规则。[E11 Dossier Q5](research/E11_SWEEP_RESEARCH.md#8-research-question-resolution) · [LORE-001 / SL-004 / SL-014](research/EVIDENCE_INDEX.md)

### Candidate Options and Comparison

| Option | Policy | SL Fit / Lore Fit / Mission Identity | Gameplay Value / Novelty / Counterplay | Round Integration | Complexity / Runtime / Live Validation / Risks |
| --- | --- | --- | --- | --- | --- |
| **A — Event 不增加 D-Class 规则** | D-Class 接应、拘押、处决或护送不作为该事件的目标、胜负或资格条件；沿用已批准的项目阵营/伤害/胜负语义，未明确时 Sample 不补写。 | SL Fit：不改原生行为。Lore Fit：不作 E11 custody 主张。Mission Identity：保留标准应急响应身份。 | Gameplay Value：不额外增加 D-Class 目标。Novelty：低但不是该决策目的。Counterplay：沿用原版路线与战斗选择。 | 不引入跨阵营关系或额外胜负条件。 | 最低：无新增 Runtime 依赖；仍需后续统一正式卡旧表述。通常无需单独实服测试。 |
| **B — 非强制任务说明** | Brief 区分 Scientists、Guards、Foundation personnel 与 Class-D，并说明本次行动不替代项目 D-Class 总规则；不要求接应/伤害，也不改变关系或胜负。 | SL Fit：以信息为主，不改机制。Lore Fit：不作超出证据的主张。Mission Identity：E11 仍是标准响应。 | Gameplay Value：略增人员类别可读性。Novelty：低。Counterplay：玩家可自由接触或忽略；任何报告需对应真实对象。 | 不产生新的规则变化，且不得自然语言暗示权限。 | 低：需要简报可读性检查。风险：读者仍把说明误解成接应或攻击授权。 |
| **C — 独立 D-Class 接应/拘押 Objective** | 明确目标、授权者、接应/拘押规则、拒绝/反制、结果及其与胜负关系。 | SL Fit：可用玩家和设施，但需自定义授权。Lore Fit：现证据未建立此项职责。Mission Identity：会把 E11 推向执法/拘押行动。 | Gameplay Value：有争夺/逃脱潜力但未设计完整。Novelty：对 E11 有差异但依据不足。Counterplay：拒绝、逃脱、抢先撤离需明定。 | 高：关系和原版胜负可能变化。 | 高：需项目批准及 relation/attack/outcome contract；必须做实服行为测试。风险：改变原版关系或冲突服务器政策。 |

**Previous Proposal — Agent Recommendation (pre-ratification): A；若必须写到 Brief，采用 B 的非强制边界**\
这项决定不应由 E11 卡新建一套 D-Class 政策。统一的 D-Class faction、伤害、逃脱和胜负语义若要改变，应在更高层项目政策中先定，再由各事件引用。本轮推荐不是批准现行原版政策，也不是裁定 D-Class 应敌对、获救或被处置；它只建议 E11 Event 不成为新规则的来源。

**Discouraged**\
不采用 C，除非项目负责人另行批准完整任务授权与结局；不要继续使用含糊的 `survivor/personnel` 统称来同时指 Scientists、Guards 和 Class-D。

**Approved Decision — 2026-10-09**\
A — `FOUNDATION_E11_SWEEP` 不新增 D-Class 专属处置规则，不改变原版阵营关系、胜负或玩家权限。E11 可选接应不得被解释为强制救援或强制处决。维持现有原版行为及已经获批的高层规则；本决定不制定新的跨事件 D-Class 政策。

**Remaining Open Questions**

- 若项目将来需要统一 D-Class 处置政策，另作跨事件 Faction / Mission Policy 决定。
- 正式事件卡旧表述的修订属于后续内容整合；本轮不改事件正文。

**Decision Owner：** PROJECT OWNER（仅对未来跨事件政策负责）；DESIGN（落实 E11 不新增规则）；RUNTIME（仅在另有获批政策需要改关系时）。\
**Owner Decision：** APPROVED · **Owner Choice：** Option A · **Approval Date：** 2026-10-09。

## DD-04 — BIO Crisis、环境危害与 Beta-7 资格

**Decision Question**\
完整 Beta-7 专业响应在 Director 候选、Start、Commit 时，是否要求活动 BIO Crisis、有效环境危害实例，还是由另一个声明式 Mission Eligibility 组合两类事实？

**Current State**\
必须区分三类事实：

1. **Crisis BIO：** 当前 M04 的 BIO Detector 只按 RoundSnapshot 中 `Scp0492Count` 与人口档位门槛判定。M05 的 `RequiredCrisisTags=[BIO]` 表示该危机标签活动。
2. **Environmental Hazard：** 一项真实活动、房间 scoped、对玩家有可感知表现、可行动处理的环境危害实例，例如 M07 WorldEffect；它可以在 049 死亡后继续存在，也可能在 Beta-7 到场/Start 前结束。
3. **Role Threat：** SCP-049 和 SCP-049-2 的角色数量/状态，不等同于污染实例。049-2 数量能够触发当前 BIO，不代表环境污染一定存在。

Phase 5 已规定只有环境危害事实成立时，才可能执行完整 Beta-7 hazard mission；它没有授权 Event Pack 重算 M04，也没有冻结 Professional Response 的 source 资格。[BioCrisisDetector.cs](../Crisis/Detectors/BioCrisisDetector.cs#L18-L32) · [EventEligibilityService.cs](../Director/EventEligibilityService.cs#L53-L117) · [Beta-7 Sample](EVENT_GAMEPLAY_SAMPLES.md) · [R04](EVENT_GAMEPLAY_SAMPLES.md#12-项-risk-的处理状态)

**Evidence Basis**\
`SL-008/009` 将原版 049/049-2 角色威胁与插件环境危害分开；`LORE-001` 支持 Beta-7 的广泛 CBRN hazard 收容/清理，但不让 Beta-7 变成 049 专属队。Beta-7 Q1/Q7 已答复事实分离；Q2/Q3/Q4/Q6 的到场窗口/互动体验/专业资格仍有未解决部分。`M07` 已有 `Biohazard`、`Contamination`、`Cleanseable` tags 和 Cleanse contract，但 M05 context 没有这些 WorldEffect facts，Event Pack 也没有公共注册入口。[Beta-7 Dossier](research/BETA7_BIO_RESEARCH.md) · [SL-008/009、LORE-001](research/EVIDENCE_INDEX.md)

### Candidate Options and Comparison

| Option | Eligibility Semantics | SL Fit / Lore Fit / Mission Identity | Gameplay Value / Novelty / Counterplay | Round Integration | Complexity / Runtime Dependencies | Live Validation Requirements / Risks |
| --- | --- | --- | --- | --- | --- | --- |
| **A — 仅 Crisis BIO** | `RequiredCrisisTags=[BIO]` 即可候选；当前这实际只证明 049-2 count 达到 M04 门槛。 | SL Fit：M05 可表达，但只锚定 Role Threat，不保证有环境目标。Lore Fit：专业危害缺位。Mission Identity：弱，接近 E11 加装备。 | Gameplay Value：无污染时需另找任务。Novelty：低。Counterplay：主要只剩战斗。 | 容易把 Crisis episode 误当污染生命周期。 | 最低：只用当前 M05 AND 字段。 | 不接受为完整环境危害事件资格；若称有限支援须另作设计并验证。风险：误派专业队。 |
| **B — BIO AND active actionable Environmental Hazard** | 要求当前 `BIO` 活动，且至少一项仍有效、可感知、可处理的环境危害；两类事实严格相与。 | SL Fit：两类事实有独立来源。Lore Fit：专业 hazard 方向合理。Mission Identity：比 A 清楚。 | Gameplay Value：环境目标可被处理而不只击杀。Novelty：中等/未知。Counterplay：可打断处理或争夺区域，细节仍需设计。 | Candidate/Start/Commit 重验可避免目标过期后空启动。 | 中到高：需 Runtime Provider 与一致的 RoundId/expiry。 | 仍需测污染表现与到场时间。风险：强制 BIO 可能漏掉其他环境危害来源。 |
| **C — 拆分 Crisis Context 与声明式 Mission Fact（推荐）** | 保留 M04 Crisis Tag 作为 M05 的既有合取条件；额外目标资格由指定 Provider 提供。对当前完整 Beta-7 声明 `BIO AND eligible environmental hazard exists`，不把 hazard 伪装成 CrisisTag，也不把 tags 列表当 OR。 | SL Fit：遵循事实所有权。Lore Fit：环境危害成为专业理由。Mission Identity：围绕 hazard，而非 049 专队。 | Gameplay Value：有效 hazard 驱动任务。Novelty：中等/未验证。Counterplay：处理可被打断，049/049-2 增加压力但不替代目标。 | M05 从已发布 Provider snapshot 读取，并在 Candidate/Start/Commit 重新验证；Event Pack 不自算 BIO、D-LRC 或人口。 | 最高：需 Fact contract（owner、RoundId、active/expiry、tags、可处理状态、可读性）和 M05 注入/重验证接线；不需先建通用条件 DSL。 | 需集成与实服测试失效竞争。风险：Provider 缺失时不能启动，不能静默降级或自动成功。 |

**Previous Proposal — Agent Recommendation (pre-ratification): C 的窄范围实现语义**\
对完整 Beta-7，建议把资格写成“已批准的 M05 Crisis 要求”与“独立有效 Environment Fact”两项声明式合取。若保留 `BIO`，它只表示 M04 当前定义的生物危机；额外环境条件必须来自明确 Provider。Event Pack 不能为此遍历玩家/效果重新计算危机。当前条件接口不能表达第二项，因此没有 Provider + M05 revalidation 前，Beta-7 不得注册/启动成完整污染响应。

**边界答案**

- 只有 049-2、没有 Environment Hazard：不满足完整 Beta-7 hazard mission；可否出现其他有限支援属于另一个设计决定，不能偷作 fallback。
- 污染太短、到场时已消失：不延长 M07 效果、不自动判胜；候选/Start 尚未开始则拒绝该专业任务，已进入的任务依正式失败/失效政策结束。
- 污染在 049 死亡后仍存在：仍按环境事实判断；049 是否存活不能覆盖它。
- 049 存活但污染消失：仍是 Role Threat；不能继续称为完整环境危害处置。
- Crisis 标签与 Mission Eligibility：前者是 M04 上游结论；后者是 M05 对上游危机条件和其他已发布 Fact 的资格组合。M05 当前没有通用附加 Fact 谓词。

**Discouraged**\
不采用 A 作为完整 Beta-7 条件；不把 `RequiredCrisisTags=[BIO, ...]` 写成 OR；不把 WorldEffect tags 当作 M04 CrisisTags；不延长 M07 污染以配合事件时间表。

**Approved Decision — 2026-10-09**\
C — 以声明式 Mission Eligibility 区分 M04 Crisis BIO、Role Threat、独立有效 Environmental Hazard 和具体专业任务资格。各 BIO 事件可声明不同条件；Beta-7 的完整环境净化任务要求实际存在、可处理的环境危害，不能仅凭 049-2 数量推定污染。其他 BIO 响应不得机械继承 Beta-7 条件。设计层可表达 `Crisis Condition AND Mission-specific Facts`；当前 M05 是否能表达和重验证仍未实现。不得改变 `RequiredCrisisTags` 的 AND 语义、把 OR 静默转成 AND、由 Event Pack 重算 M04 Crisis 或假定 Fact Provider 已有。

**Remaining Open Questions**

- Condition Model 如何声明 AND / AnyOf 而不改变当前 M05 语义。
- M05 如何获取、按 RoundId 标识并在 Candidate/Start/Commit 重验证 Fact Provider。
- Professional Crisis Response 的 source 资格如何与任务目标资格分开。
- 每张 BIO Event 的具体任务事实仍须逐卡设计。

**Decision Owner：** PROJECT OWNER（本次资格设计方向已批准）；DESIGN（逐卡声明目标事实与降级）；RUNTIME（未来定义 Provider 和重验证契约）。\
**Owner Decision：** APPROVED · **Owner Choice：** Option C · **Approval Date：** 2026-10-09。

## DD-05 — Facility Blackout 的事件定位

**Decision Question**\
`CHAIN_FACILITY_BLACKOUT` 应作为 M05 Event 中一个设施事故玩法 Profile、独立 Incident 调度类型，还是降低为简单局部环境修饰？需要同时决定它是否占用 M05 Slot，以及如何避免覆盖原生 SCP-079/其他插件对门灯的控制。

**Current State**\
Phase 5 把 Blackout 改为有界、局部、可忽略的环境事故：不需要专属参与者，不要求全服响应，不把 Generator 当普通供电修复，也不自动成功。研究支持 `Generator=079 recontainment chain`，并记录 SCP-079 已有原生灯光/门控制；社区对黑暗好坏的材料相互冲突且大多版本较旧。当前 M05 没有 `Incident` enum，也没有独立于 Support/NonSupport 的自由调度入口。

**Evidence Basis**\
`SL-006` 直接确认 Emergency Power Station/Generator 属于 079 收容流程；`SL-007` 说明 079 自身有 blackout/door control；`SL-012` 声明门机制页可能过时。`COMM-006..008` 的黑暗体验正反并存、版本敏感。`TECH-003/004` 只证明旧插件改过灯/门或全局 Blackout，不证明当前安全或好玩。Cross-sample synthesis 推荐“环境 Incident + 可选响应”是设计推论，不是已实现的 M05 类型。[Blackout Dossier](research/FACILITY_BLACKOUT_RESEARCH.md) · [EventDefinition / enums](../Director/EventDefinition.cs#L17-L93) · [M05 Event #2](RUNTIME_CONTRACTS.md#m05-director-contract)

### Candidate Options and Comparison

| Option | Scheduling / Scope | SL Fit / Lore Fit / Mission Identity / Gameplay Value / Novelty / Counterplay | Round Integration | Complexity / Runtime Dependencies | Live Validation Requirements / Risks |
| --- | --- | --- | --- | --- | --- |
| **A — M05 Event + Facility Incident Gameplay Profile** | 仍是普通 M05 候选；Facility Incident 只是设计/Event Pack profile，不新增 EventCategory。不刷新参与者，不要求专属胜利。 | SL Fit：真实房间、灯与路线。Lore Fit：N/A。Mission Identity：局部设施事故，不是召援行动。Gameplay Value：改变路线/风险但可忽略。Novelty：低到中。Counterplay：绕行、协助或被其他阵营利用。 | 会消耗它映射到的既有 M05 slot；Event #1 与 NonSupport Event #2 并发仍须资源仲裁。 | 低至中：复用 M05 生命周期，但需资源 lease、bounded expiry、恢复表示及 079 仲裁。 | 需实测无人响应、079 并发、出口与恢复。风险：竞争 Slot 或与其他 owner 抢资源。 |
| **B — 设计层独立 Incident，与 Event 共用生命周期基础设施** | Incident 与召援/Objective Event 分开建模，可共用 RoundId、cleanup、资源与生命周期，不假设由当前 M05 管。 | SL Fit：可基于真实灯/门状态。Lore Fit：N/A。Mission Identity：强调系统事故。Gameplay Value：可与其他玩法并发。Novelty：中等但未验证。Counterplay：利用、绕行、恢复或干扰。 | 可不占 M05 slot，但必须定义独立预算、重验证、并发和结束策略。 | 高：当前无 Incident type/queue/eligibility/lifecycle contract，可能产生第二 Scheduler。 | 需额外验证并发与取消。风险：调度所有权分裂、Incident 无界叠加。 |
| **C — 降为简单环境修饰/低复杂度事件** | 仅发生有限区域灯光变化，在边界内自然结束；无独立主动目标或特殊结果。 | SL Fit：直接使用原生环境。Lore Fit：N/A。Mission Identity：系统事故的最轻表达。Gameplay Value：主要是环境变化。Novelty：低。Counterplay：绕行或利用，直接响应有限。 | 对原版干扰最小；仍须决定由谁调度和清理。 | Gameplay 复杂度最低，但灯光写入及 079 仲裁仍不可省略。 | 需验证光照与出口。风险：纯装饰、随机不便或形成不公平。 |

**Previous Proposal — Agent Recommendation (pre-ratification): A，先保留 M05 生命周期**\
在当前架构里把它当作一张 M05 管理的 Event，但“Facility Incident”只是玩法规格，不是新增代码类别。它没有专属参与者、不单独结算胜负，玩家可以不响应；自然到期/状态失效时释放本实例资源并终止。`Generator` 继续只保留原版 079 语义。代价是最终 Category/Source 可能让它占据 Event #1 或 #2 的机会，必须明确声明其槽位策略；不允许暗中另开无限 Incident 通道。

**运行边界建议（待 Runtime 规格）**

- 事件仅申请指定 Room/Light/Door 的 source-owned resource。已经由 SCP-079 或其他 owner 控制时，拒绝、降级或等待策略必须先冻结；在没有仲裁服务前，Blackout 不写该资源。
- 不能锁死全部逃生路线，不重写 079 收容进度，也不要求玩家响应。
- 恢复使用清楚可见、明确属于事件的局部状态/交互，或有界自然结束；不得假扮原版 Generator 功能。
- 结束只释放自身 lease；不直接恢复缓存快照，避免覆盖 079、原版或并发事件的新状态。

**Discouraged**\
不在本轮新增 M05 Incident category；不把 Generator 作为电力恢复；不默认全设施长时间全黑、不锁全门，也不让 Blackout 阻止 Round End。

**Approved Decision — 2026-10-09**\
A — `CHAIN_FACILITY_BLACKOUT` 继续按 M05 Event 生命周期管理；Facility Incident 只是 Gameplay Profile，不是新的调度类别，也不新增独立 Incident Director。不得把 Generator 解释成普通供电修复装置，不强迫全体玩家参与修复，也不阻塞原版回合结束。Slot、并发、持续时间、灯光资源租约和恢复装置仍未获批准或实现。

**Remaining Open Questions**

- Blackout 使用哪个 M05 Event Slot，以及 Category/Source 映射。
- 能否与 Event #1/#2 或其他同类资源事件并发。
- 持续时间、Door/Light/079 ownership/arbitration 和恢复表示。

**Decision Owner：** PROJECT OWNER（未来决定 Slot / 并发策略）；DESIGN（落实玩家可选程度）；RUNTIME（category mapping、resource arbitration、恢复语义）；LIVE VALIDATION（照明/出口）。\
**Owner Decision：** APPROVED · **Owner Choice：** Option A · **Approval Date：** 2026-10-09。

## DD-06 — Event Outcome 与 Vanilla Round Outcome

**Decision Question**\
Objective success/failure、Event lifecycle、参与者状态和原版 Round Victory/Round End 之间，采用什么默认边界？哪些特殊场景若要影响 Round End/Winner，必须另行批准？

**Current State**\
M05 的生命周期包含 `Started/Committed/Failed/RolledBack/Completed` 等 Director 状态；它不是事件 Objective Success/Failure 的全套语义。`EventDefinition` 没有 Event Outcome 或 Winner 字段。原版 Round End/Winner 按原生队伍和状态运行；Tutorial 是 unused/custom 用途，其 Round End、Faction、Winner 边界未由当前 Event Pack 接口证明。当前 47 卡内容包含胜负/失败描述，不表示 Event Pack 已可改原版结局。[EventLifecycleState](../Director/EventEnums.cs#L48-L62) · [EventDefinition.cs](../Director/EventDefinition.cs#L69-L95) · [Tutorial contract](EVENT_PACK_DEVELOPMENT.md#tutorial-event-participants-and-round-ending) · [SL-013/014](research/EVIDENCE_INDEX.md#sl-013-tutorial-当前不是常规刷新职业)

**Evidence Basis**\
`SL-014` 记录原版结束与胜负条件；`SL-013` 说明 Tutorial 不是普通阵营，并且公开材料没有确认自定义阵营如何影响 Round End。`TECH-007` 是强行改变胜利/核弹的插件实现先例，不是推荐实践。Phase 4 的 E11 Q6 为“不改变原版 respawn/winner”；R12 被归类为 Project + Runtime Decision。[E11 Dossier](research/E11_SWEEP_RESEARCH.md#8-research-question-resolution) · [Cross-Sample R12](research/CROSS_SAMPLE_SYNTHESIS.md#11-initial-12-risk-回访)

### Candidate Options and Comparison

| Option | Outcome Model | SL Fit / Lore Fit / Mission Identity / Gameplay Value / Novelty / Counterplay | Round Integration | Complexity / Runtime Dependencies | Live Validation Requirements / Risks |
| --- | --- | --- | --- | --- | --- |
| **A — 完全独立结算** | 单独记录 Objective Success/Failure/Abandoned，不向 Vanilla Winner/RoundEnd 提交结果；不写入会改变原版胜负判定的状态。 | SL Fit：保留原生结算。Lore Fit：N/A，逐卡决定。Mission Identity：由具体事件决定。Gameplay Value：部分卡可能只剩提示/记录。Novelty：低到中。Counterplay：仍需逐卡定义。 | 完全隔离，不把事件结果接入原版胜负。 | 最低：独立记录 Event 与 Objective outcome 即可。 | 验证玩家是否理解独立结算。风险：没有真实世界影响时违反 Event Design 的 World Impact 要求。 |
| **B — 独立结算 + 真实世界状态间接影响原版（推荐常规默认）** | 分别记录 Objective outcome、Event Completed/Aborted/Expired、Participant 状态；Event 可改变自己拥有的真实对象，原版只依据原生状态，不接收 Event winner 指令。 | SL Fit：结果落在原生世界对象/状态。Lore Fit：N/A，逐卡判断。Mission Identity：由逐卡目标决定。Gameplay Value：有真实局势变化。Novelty：来自原生状态组合。Counterplay：双方行为可以影响结果。 | 不改变原版 Victory/RoundEnd，不强行结束，也不因 Event 成功让成员消失；角色释放必须另有明确规则。 | 中：需 outcome/resource cleanup contract、Tutorial 不阻止 RoundEnd、RoundEnd 时释放资源。 | 实服检查 Round Summary、vanilla winner 与 cleanup。风险：Brief/HUD 使玩家误以为任务成功等于阵营胜利。 |
| **C — 仅 Rare Scenario 深度接入胜负/Round End** | 普通卡采用 B；另行批准的 Rare 才可提议延迟/续接 Round End、脚本胜利或特殊结局。 | SL Fit：对原生规则改动大。Lore Fit：N/A，逐案审核。Mission Identity：仅用于确实依赖全局结局的特殊场景。Gameplay Value：高概念场景可能需要。Novelty：潜在较高但不自动成立。Counterplay：需要定义全局反制和失败边界。 | 对原版回合改变最大；必须明确核爆后、失败/放弃、人员退出、生命周期、Winner 与 RoundSummary 行为。 | 很高：需 RoundEnd adapter、Winner policy、Tutorial 身份归属、断线/清理及各结束路径验证。 | 需项目专项批准并按当前版本实测。风险：影响全服回合，不得从普通 Event/Tutorial 身份继承。 |

**Previous Proposal — Agent Recommendation (pre-ratification): 常规事件采用 B；C 仅作为独立未来提案**\
四个状态轴分别记录：

1. **Objective Outcome：** 成功、失败、未决/放弃（具体终态由卡声明）。
2. **Event Lifecycle：** 执行已提交、完成、被取消、过期或启动失败；不得将 M05 的 `Completed` 误当 Objective 成功。
3. **Participant State：** 生存、死亡、断线、主动撤出/role handoff；不自动等于整张事件成败。
4. **Vanilla Outcome：** SCP:SL 原生 Round End 和 Winner。常规 Event 不直接更改它，只让真实原生状态按原版规则自然影响结果。

**五张 Sample 的推荐套用边界**

- **E11：** optional route/接应完成不是 Foundation 胜利；E11 参与者按明确释放规则继续原版战斗/撤离。只有真实 `Escaped` 等原生状态可自然影响原版结算。
- **Beta-7：** Cleanse 只改变对应环境危害；049/049-2 的角色状态仍由原版控制，净化成功不自动判 Foundation 赢。污染在到场前失效也不能“任务成功”。
- **Nu-7：** 在独立概念被项目重新批准前不产生额外胜负；未来的设施区域任务不自动授予赢家。
- **UIU：** 证据交接只表示授权范围内的 Event 目标结果，不决定 Foundation/GOI 获胜或任何普通玩家有罪；Tutorial RoundEnd 未验证时不得用它阻止结算。
- **Blackout：** 事故结束/到期仅释放局部 incident；不通过强制持续、锁门或阻止 RoundEnd 取得所谓胜利。

**Discouraged**\
不把 `Objective Success=Foundation Victory`、`Event Failure=force end round` 或 `Task completed=participant despawn` 设成默认；不把 Tutorial 自动归为 Foundation/Chaos/SCP winner。

**Approved Decision — 2026-10-09**\
B — 明确分开 Objective Success/Failure、Event Completed/Aborted/Expired、Participant Survival/Withdrawal 与 Vanilla Round Victory/Round End。常规 Event 可以独立记录结果并通过真实游戏行为改变世界状态，从而间接影响原版胜负；不得直接指定原版 Winner、强制结束回合，或因事件成功立即清除参与者。临时资源 Cleanup 与真实世界状态变化分开处理。任何 Rare Scenario 胜负集成须另行获批；本次没有批准 Rare Outcome 例外。

**Remaining Open Questions**

- 四类 Outcome 的 Runtime 数据契约、RoundEnd 清理和 Tutorial 生命周期。
- 每张事件的 Outcome 是否有真实世界影响，以及临时资源与持久状态边界。
- 未来如提出 Rare Scenario 胜负例外，必须重新提交负责人批准。

**Decision Owner：** PROJECT OWNER（常规边界已批准；任何 Rare 例外须另批）；DESIGN（逐卡世界影响）；RUNTIME（Event Outcome / Vanilla Outcome adapter 与清理）；LIVE VALIDATION（round end / summary）。\
**Owner Decision：** APPROVED · **Owner Choice：** Option B · **Approval Date：** 2026-10-09。

## DD-07 — FOUNDATION_QRT 是否保留为独立事件

**Decision Question**\
是否继续设计 `FOUNDATION_QRT` 作为独立 Event，改为 Nu-7 式 Response Profile，还是暂停当前独立事件设计？本决定只确定设计管理状态，不改变生产事件注册。

**Current State**\
Phase 9 的 QRT 审查认为，当前独立概念没有区别于 E11 / 普通 Foundation reinforcement 的已验证触发事实、任务循环或局势结果。快速补位、护门和协助人员本身不足以证明独立 Event Identity。Response Profile 可作为未来候选继续研究，但当前没有已批准的宿主任务、响应资格或 attach contract。[`FOUNDATION_QRT_REVIEW.md`](event-design-v2/FOUNDATION_QRT_REVIEW.md)

**Candidate Options（历史比较）**

| Option | 处理方式 | 当前边界 |
|---|---|---|
| A — 独立 Event | 继续重概念当前独立卡 | 需要新的、可验证且不同于 E11 的任务事实与玩法；本次未选。 |
| B — Response Profile | 将 QRT 作为其他获批任务中的响应配置 | 可保留为未来候选，但尚未批准，不代表存在宿主、资格或生产配置。 |
| C — 暂停独立事件（批准） | 暂停当前 `FOUNDATION_QRT` 独立事件设计，保留单位身份、Event ID 与历史规格 | 不删除 Event、不改事件注册、不实现 Profile；未来可在新证据和明确方案基础上重新提交。 |

**Approved Decision — 2026-10-10**\
C — 暂停当前独立 QRT 事件设计。保留 `FOUNDATION_QRT` Event ID、QRT 单位身份和历史规格。Response Profile 仅作为未来候选方案，尚未批准。不得删除事件、修改生产事件注册或据此实现代码。此决定不把 QRT 单位本身删除，也不自动批准独立 Event、Rare Scenario 或 Profile attach。

**Remaining Open Questions**

- 是否存在不同于 E11 的自然响应触发事实与宿主任务。
- Response Profile 是否值得重新提出；提出不等于获批或已实现。
- 任何未来重开独立 Event 或批准 Profile 的请求均需明确的设计/负责人审议；Profile attach 还需 Runtime contract。

**Decision Owner：** PROJECT OWNER（暂停独立事件已批准；未来重开或批准 Profile 需另行决定）；DESIGN / RUNTIME（仅在未来获批重开后定义任务及契约）。\
**Owner Decision：** APPROVED · **Owner Choice：** Option C · **Approval Date：** 2026-10-10。

## 3. Ratified Decisions, Integration Status and Phase 7 Baseline

### 3.1 Decision Implementation Status

Status meanings: **Owner Decision** records approval of direction/boundaries only. **Design Integration** tracks propagation into the relevant design cards and shared documents. **Runtime Implementation** records actual code/contracts. **Validation** records observed tests. `PARTIAL` means this decision document now records the approved direction, while affected Samples/formal event cards remain unchanged by scope.

| Decision | Owner Decision | Design Integration | Runtime Implementation | Validation | Current note |
|---|---|---|---|---|---|
| DD-01 Nu-7 CBRN | APPROVED | PARTIAL | NOT IMPLEMENTED | NOT TESTED | `INDEPENDENT_EVENT_SUSPENDED` is a design-management label only; no production profile attach contract. |
| DD-02 UIU | APPROVED | PARTIAL | NOT IMPLEMENTED | NOT TESTED | `DESIGN_DEFERRED`; no premise approved and no UIU runtime work authorized. |
| DD-03 E11 / D-Class | APPROVED | PARTIAL | NOT APPLICABLE | NOT TESTED | No new E11 behavior is approved; formal card wording remains for Phase 7 review. |
| DD-04 BIO eligibility | APPROVED | PARTIAL | NOT IMPLEMENTED | NOT TESTED | Declarative semantics approved; M05 condition/fact integration and providers absent. |
| DD-05 Blackout | APPROVED | PARTIAL | NOT IMPLEMENTED | NOT TESTED | M05 lifecycle direction approved; slot, concurrency and resource/recovery contracts open. |
| DD-06 Outcome boundary | APPROVED | PARTIAL | NOT IMPLEMENTED | NOT TESTED | Policy approved; no Event Outcome data contract or vanilla outcome adapter. |
| DD-07 QRT | APPROVED | PARTIAL | NOT IMPLEMENTED | NOT TESTED | Independent event design is suspended; Event ID, identity and history are retained. Response Profile is an unapproved future candidate only. |

Approval does not change the Phase 5 Sample states: E11, Beta-7 and Blackout remain `GAMEPLAY COMPLETE / RESEARCH REVIEWED` with Research Gate `PARTIAL`; Nu-7 remains `RECONCEPT REQUIRED`; UIU remains `DESIGN BLOCKED`. QRT's independent event is deferred by DD-07. No status in this table claims production readiness.

### 3.2 Cross-Document Impact Index

| Decision | Affected Events | Affected Documents | Required Future Design Change | Runtime Dependency | Phase 7 Implication |
|---|---|---|---|---|---|
| DD-01 | `FOUNDATION_NU7_CBRN` | `EVENT_DESIGN.md`, `EVENT_GAMEPLAY_SAMPLES.md`, `MISSION_IDENTITY.md` | Preserve the Event ID/history; mark the independent concept `INDEPENDENT_EVENT_SUSPENDED`; retain CBRN only as a Mission Profile unless a distinct event is re-proposed and approved. | Profile attachment is not implemented; no production profile may be inferred. | Audit the card as suspended, not deleted or production-eligible; do not require a live test for the suspended independent concept. |
| DD-02 | `GOI_UIU_INVESTIGATION`; conditional cross-check only for `CHAIN_UIU_BIOHYBRID_RAID` if it relies on the same Site-02 authority premise | `EVENT_DESIGN.md`, `EVENT_GAMEPLAY_SAMPLES.md`, `MISSION_IDENTITY.md`, `EVENT_PACK_DEVELOPMENT.md` | Mark the independent UIU event `DESIGN_DEFERRED`; keep any future premise as unapproved. Do not automatically defer another event solely because it mentions UIU. | Authorization, evidence, relation and Tutorial contracts are not implemented and are not authorized by this decision. | Preserve ID/history; do not assign Site-02 jurisdiction. Review other UIU cards on their own premise. |
| DD-03 | `FOUNDATION_E11_SWEEP` | `EVENT_DESIGN.md`, `EVENT_GAMEPLAY_SAMPLES.md`, `MISSION_IDENTITY.md` | Remove any implication that the E11 event itself creates a D-Class rescue, execution, custody, relation or winner rule; do not create a cross-event policy in this phase. | No new runtime behavior; existing approved/native behavior must not be overridden by this event. | Identify and recommend correction of legacy card wording, without changing it during Phase 6.1. |
| DD-04 | `FOUNDATION_BETA7_BIO`, `FOUNDATION_NU7_CBRN`, `GOI_GOC_BIO_RECOVERY`, `CHAIN_UIU_BIOHYBRID_RAID`, plus any BIO card found in the audit | `EVENT_DESIGN.md`, `EVENT_GAMEPLAY_SAMPLES.md`, `EVENT_PACK_DEVELOPMENT.md`, `RUNTIME_CONTRACTS.md` | Declare Crisis condition, Role Threat, Environmental Hazard and mission-specific eligibility separately for each card; do not propagate Beta-7's hazard requirement to every BIO response. | M05 Condition Model, professional eligibility contract and Fact Providers are absent; `RequiredCrisisTags` remains AND. | Audit each BIO card's predicates separately; keep OR conditions pending until representable without semantic change. |
| DD-05 | `CHAIN_FACILITY_BLACKOUT` | `EVENT_DESIGN.md`, `EVENT_GAMEPLAY_SAMPLES.md`, `EVENT_PACK_DEVELOPMENT.md`, `RUNTIME_CONTRACTS.md` | Keep M05 Event lifecycle and treat Facility Incident as a gameplay profile; do not create a new Director category. | Slot/category/source mapping, concurrency, Door/Light/079 arbitration, recovery representation and duration remain open. | Do not infer slot, concurrency, recovery or safe resource ownership from the approved profile direction. |
| DD-06 | All events with objective/lifecycle/participant/outcome language, including custom-faction/Tutorial cards and chain events | `EVENT_DESIGN.md`, `EVENT_PACK_DEVELOPMENT.md`, `RUNTIME_CONTRACTS.md`, `TESTING.md` | Separate objective outcome, Event lifecycle, participant state and vanilla winner/end; preserve real world changes as distinct from temporary cleanup. | Event Outcome data contract, participant lifecycle, RoundEnd cleanup and Tutorial behavior are not implemented/verified. | Review every card against the four axes; no event result may directly award a vanilla Winner or force RoundEnd by default. |
| DD-07 | `FOUNDATION_QRT` | `docs/event-design-v2/FOUNDATION_QRT_REVIEW.md`, `docs/event-design-v2/README.md`, this decision register | Suspend the current independent event design; preserve Event ID, QRT identity and historical specification. Keep Response Profile as an unapproved future candidate only. | No QRT Profile attach contract or production configuration is approved or implemented. No event registration/code change. | Preserve the card and history; record the independent design as deferred, not deleted. Do not treat a Response Profile as approved or production-ready. |

### 3.3 Open Issue Register

| Issue | Status | Remaining question / boundary |
|---|---|---|
| Nu-7 CBRN future task | DEFERRED; DESIGN OPEN | What concrete host mission, if any, naturally needs the CBRN Profile? Independent event requires a new distinct proposal and approval. |
| QRT future response role | DEFERRED; DESIGN OPEN | The independent event is suspended. A Response Profile remains an unapproved future candidate; no host task or attach contract is established. |
| UIU Mission Premise | DEFERRED; DESIGN OPEN | No Site-02 entry premise or authority is approved. Reopening requires a separate owner decision. |
| Shared Faction / Mission Policy | DESIGN OPEN | Which cross-event role, relation and handling rules are centrally authoritative remains outside DD-03. |
| M05 Condition Model | RUNTIME BLOCKED | No AnyOf or general mission-fact predicate; maintain current AND semantics. |
| Professional Crisis Response Eligibility | RUNTIME BLOCKED | Crisis-tag eligibility and mission-target eligibility do not yet share a public contract. |
| Fact Provider | RUNTIME BLOCKED | Provider ownership, RoundId, active/expiry state and Candidate/Start/Commit revalidation are absent. |
| ParticipantLease | RUNTIME BLOCKED | No atomic participant reservation/rollback or M02 wave boundary contract. |
| Event Resource Ownership / EventInstanceId | RUNTIME BLOCKED | No generic owner-scoped door/light/object/HUD/relation resource contract. |
| M02 event participant lifecycle | RUNTIME BLOCKED | Death, disconnect, role change and vanilla wave interaction for Event participants remain undefined. |
| Blackout slot / concurrency | DESIGN OPEN; RUNTIME BLOCKED | The M05 lifecycle is approved, but Slot use, concurrent Event policy and duration are not decided. |
| Door / Light / SCP-079 arbitration | RUNTIME BLOCKED; LIVE VALIDATION REQUIRED | Ownership, conflict behavior and safe exit constraints need a Runtime contract and actual map testing. |
| Event Outcome data contract | RUNTIME BLOCKED | Four outcome axes are approved conceptually; no shared data/cleanup contract exists. |
| Tutorial Round End / Faction / Winner | RUNTIME BLOCKED; LIVE VALIDATION REQUIRED | Do not rely on Tutorial as an active faction or RoundEnd blocker until current-version behavior is verified. |
| M07 WorldEffect presentation / Cleanse interaction | RUNTIME BLOCKED; LIVE VALIDATION REQUIRED | Existing query/Cleanse service does not provide Event Pack registration, presentation guarantees or player interaction by itself. |
| Sample server validation | LIVE VALIDATION REQUIRED | V01–V05 are plans only; V03/V04 have explicit re-approval gates. No live results exist. |
| Phase 4 evidence gaps | RESEARCH GAP | Two conflicting findings, ten insufficient questions, Chinese community coverage and modern server operating data remain as recorded in Phase 4 dossiers. |
| Rare Scenario outcome exception | DEFERRED | DD-06 Option C was not approved; any exception needs a new explicit owner decision. |

### 3.4 Phase 7 Audit Constraints

The Phase 7 audit is content review, not automatic rewriting or deletion. It must:

1. Follow all seven approved decisions and their scope boundaries.
2. Treat Nu-7 CBRN as suspended for independent-event development, not as a deleted unit or Event ID.
3. Avoid rejecting a unit identity solely because its Mission Profile shares a framework with another unit.
4. Keep unimplemented Runtime capability separate from design readiness and production readiness.
5. Not re-approve or revive a rejected, deferred or unapproved concrete premise by implication.
6. If recommending a change to an approved decision, mark it `REOPEN DECISION` and wait for owner approval.
7. Not use high Lore Fit to mask low Gameplay Value.
8. Not treat complete technical parameters as proof of complete Gameplay Design.
9. Not invent an anomaly merely to create a task for a specific MTF/GOI.
10. Use `KEEP / REWORK / MERGE_FRAMEWORK / RARE / CUT / PENDING` only as audit recommendations, not as automatic implementation or deletion instructions.
11. Preserve `FOUNDATION_QRT` and its historical specification while treating its current independent design as deferred; do not treat the unapproved Response Profile as an approved event or production configuration.

## 4. Runtime Blocker Register

下列 Blocker 状态以批准后的 DD-01 至 DD-07 为前提；决定方向已确认，契约和实现仍按表中状态跟踪。

Priority 解释：**P0** 是在冻结跨卡 Event 规格或做第一张正式 Event Pack 前需统一的语义/安全边界；**P1** 是实现对应 Sample 前必须补齐的单卡 Runtime contract；**P2** 可留到具体 vertical slice 或美术/呈现验收阶段，但不能被记成已存在能力。优先级不是估算工时。

| Blocker | Existing Capability（当前代码/契约） | Missing Contract | Affected Events | Priority | Dependency | Validation Method |
|---|---|---|---|---|---|---|
| M05 条件表达与附加 Fact | `EventDefinition` 有 RequiredResponseLevel/RequiredCrisisTags；`EventEligibilityService` 逐项判 Active；`DirectorContext` 有 M01–M04.5 facts | 没有 AnyOf、事件额外 Fact predicate/provider、目标有效性读取；声明 `IMPLEMENTED` 不代表 M05 支持资格 | Beta-7、Nu-7、UIU；以及依赖 OR/额外事实的正式卡 | P0 | DD-04；项目决定危机与目标的分层 | 静态契约审查 + M05 eligibility 单测/集成测试（未来实现后）；验证 `AND`、AnyOf 未支持时拒绝注册 |
| Professional Crisis Response 资格 | Source enum、必填 crisis tag 检查、eligible spectator 人数、按 tag/level 消费已有 | “专业危机响应”与“存在该专业单位可处理目标”分离；Provider facts 重验证；哪些 Source 可用于哪些 Mission | Beta-7、可能 Nu-7 及其他专业响应卡 | P0 | DD-04 与 DD-01 | 静态检查 + Candidate/Start/Commit 集成测试；分别测危机有/目标无和危机消失 |
| ParticipantLease / 原子 reserve | M05 计算候选计划；M02 保留原版波次选人并记录实际 Primary Wave 成员；无 Event Pack participant service | EventInstanceId/session/life key、多个 Event 争夺同一 Spectator、与 M02 native selection 原子互斥、失败 rollback | E11、Beta-7、Nu-7、UIU；所有刷新型事件 | P0 | DD-06；Event Pack Wave 0；M02 不能改写 vanilla selection | 纯 policy 测试 + 两事件并发 harness + 实服重生/死亡/断线验证 |
| EventInstanceId Resource Ownership | M07 自己有 effect/modifier/room visual lease；Event Pack 规范描述概念 owner，无通用服务 | 统一 RoundId + EventInstanceId + ResourceKey + owner + applied state + cleanup policy；并发冲突 reject/degrade/wait；不回写 stale snapshot | Blackout、UIU handoff、未来所有控制门/房间/广播/Warhead/EventEffect 的卡 | P0 | DD-05、DD-06；资源类型 adapter | policy 单测 + 并发 RuntimeHarness；同资源不同 owner 的 acquire/release/reconcile |
| M02 与 Event Participant 生命周期 | M02 观测并保留原版 Primary Wave 的 roster、alive/eliminated 事实；不负责 Event 参与者生成 | Event 玩家如何预留、死亡/断线/重生/阵营变化后何时释放；避免饿死原版 wave 或创建第二套 wave | E11、Beta-7、Nu-7、UIU；所有 Spectator participant | P0 | ParticipantLease；event-source 与 vanilla-wave 责任界定 | 单测 + 原版 wave 集成回归 + 低人口/高等待时实服观察 |
| M07 WorldEffect Presentation | `IWorldEffectService` 有查询/expiry/Cleanse；049 污染可尝试 M07 room visual lease | Event 资格所需的 hazard 如何被所有相关玩家可靠感知；失败时能否降级/不启动；Event-created effect 如何 source-owned 注册 | Beta-7；若 Nu-7 未来用环境事实 | P1 | DD-04；Event Fact Provider；Shared HUD/Room Visual adapter | M07 静态接口审查 + 集成验证视觉失败/效果活动 + 客户端表现实服测试 |
| Cleanse 玩家交互入口 | `CleanseRequest/TryCleanse/CleanseResult` 可由代码请求；清理按 room/tag 等已有策略执行 | 谁、何时、用什么玩家动作发起；允许 tags 语义、目标范围、中断/失败/无匹配后的玩家反馈 | Beta-7 | P1 | DD-04；WorldEffect provider/可见性 | 纯 policy 测试 + 正式服务调用测试 + V02 客户端实测 |
| UIU 授权与 Evidence Provider | 尚无 UIU provider；已有的上游 player/room facts 不等于证据/权限 | 授权 issuer/scope/expiry/revocation、有效证据源、交接/拒绝/争议、谁可读/互动 | UIU | P1（该卡） | DD-02；Outcome/关系边界 | 静态数据契约审查 + 伪造/过期/撤权测试 + V04陌生玩家测试 |
| Custom Pickup Identity / Tracking | 原版 pickup 可持有/丢弃/传递；普通 item serial 不自动等于任务物 owner contract | EventInstance-scoped object identity、last-known region、掉落/藏匿/越界/销毁/携带者断线后的找回或结案 | UIU；Nu-7 若未来有任务物 | P1（使用 pickup 的卡） | DD-01/02 的目标物设计；EventResourceOwnership | policy 单测 + 目标物被抢/藏/死亡掉落的 adversarial harness + V04/V03 |
| Tutorial Round End / Faction / Winner | Tutorial 是 RA/unused class；`RoundSummary` / native outcome 不自动承认自定义身份；当前无 Event Pack hook contract | Tutorial 是否影响 RoundEnd、如何识别临时 faction、死亡/断线/事件结束后的角色与装备 lifecycle | UIU 及任何 Tutorial 承载 GOI/外部组织卡 | P1；凡使用 Tutorial 时为门禁 | DD-02、DD-06；participant lifecycle | 先按当前 server references 静态审查，再做 RoundEnd/round summary/role-change 实服验证；任何不确定时禁止依赖其阻止结束 |
| Door/Light/SCP-079 仲裁 | M07 有自己的 room visual lease；原版 SCP-079 能控制灯与门；M05 只知道 FacilityState 等，不拥有此资源仲裁 | 原生 079/插件/Event owner 的优先级、可拒绝/降级规则、保持安全出口、owner cleanup reconciliation | Blackout；其他使用 door/light 的卡 | P1（Blackout 实现前门禁） | DD-05；EventResourceOwnership | policy/adapter 测试 + 同时有 079 操作的实服冲突测试 + V05 |
| Blackout 恢复表示 | 没有 Event-specific facility recovery service；Generator 只保留原生 079 语义 | 局部故障如何看见、响应/忽略、bounded expiry、结束/无法处理反馈；不伪装成 Generator | Blackout | P1 | DD-05；Door/Light owner policy | 设计读者测试 + Room/Light 服务集成 + V05 no-response / recovery 场景 |
| Event Outcome / Vanilla Outcome 边界 | M05 lifecycle 和原版胜负条件分别存在；无 event outcome/winner adapter | Objective、Event execution、participant state、vanilla victory 四轴数据；不能让普通 Event 改 Winner/RoundEnd | 五张 Sample 及全部事件卡 | P0 | DD-06；Tutorial/RoundEnd policy | 纯 outcome mapping 测试 + Event abort/expiry cleanup + native round-end 实服回归 |
| Shared HUD / Badge 接入 | SharedPlayerHudService 可发布/清理 owner fragment；M07 Badge projection 做 viewer-local Overhead，服务在 M07 runtime 内部 | Event-facing HUD source API/priority/channel/cleanup；共享 Badge projection owner 与和 M07 仲裁方式；无 Rank 写入 | 五张 Sample；其他需显示身份的事件 | P1 | DD-01/02/04/05 的玩家提示；resource ownership | 接口/contract 测试 + 并发 owner cleanup + 真实客户端可见性验证；确认 staff Rank 未变 |

## 5. Targeted Validation Plan

以下是待执行计划，不是测试结果。每次测试记录服务器精确 SCP:SL build、EXILED/LabAPI 版本、配置、地图/布局、人数、相关插件和测试日期。没有测试服、对应 Runtime contract 或能安全准备场景时，标 BLOCKED，不以纸面测试替代实服验证。

### V01 — E11 路线与任务可读性

- **Preconditions：** DD-03 已批准不把 D-Class 作为 E11 Event 的额外规则或自动目标；已冻结一版短 briefing、确认的 route clue 和 optional objective；M02 participant reservation 已明示不会替代原版 wave selection；测试布局/出入口可达。
- **Test Scenario：** E11 小队从批准的刷新点进入不同实际布局；一组玩家做 optional 接应，一组忽略它并按原版任务继续。包含首个路线 clue 不准确/目标失效的情况。
- **Steps：** 1) 测试者只读玩家 brief 后口述“第一步”和可选目标；2) 按 clue 寻路，不给额外坐标；3) 测接应目标可达、拒绝/不同行和区域确认；4) 忽略 optional 目标继续战斗/疏散；5) 记录遭遇 SCP、敌人和路线阻断；6) 事件结束后观察角色/关系/HUD 是否允许继续原版行动；7) 对比原版 MTF wave 等待和结果。
- **Observable Result：** 读者第一步理解率、路线到达/受阻记录、Optional 是否影响结案、实际移动时间、参与人数、正常 wave 可用候选、玩家是否在事件完成后仍留在回合。
- **Pass Criteria：** 玩家能从简报说出一个当前可执行动作；路线线索不要求固定 checklist；optional 忽略不判事件失败、不阻止原版玩法；任何路径不可达有明确降级/结束；事件清理不覆盖他方 HUD/Relation。
- **Failure Criteria：** 玩家不知道去哪；需要指令外精确地图知识；Optional 实际强制；目标失效造成无限追踪/重试；事件夺走正常 wave 玩家；完成后玩家身份或关系卡住。
- **Required Instrumentation：** 时间戳记录：brief shown/first action/route reached/objective interaction/end；地图布局截图或路线图；M05 candidate/commit、M02 wave roster、participant owner 日志（未来需求）；观察者问卷。不要每 tick 记录。
- **Dependencies：** E11 Event flow/route 方案、ParticipantLease/M02 边界、DD-03；如身份变化涉及胜负则 DD-06。

### V02 — Beta-7 污染与 Cleanse

- **Preconditions：** DD-04 已批准 Crisis / Hazard / Mission Fact 分层语义；同 RoundId 下可读取 M07 WorldEffect tags、room、active/expiry 与可处理状态；污染对玩家可感知；有明确玩家动作能调用公开 Cleanse contract；测试可安全控制污染开始/结束，不改变 M07 时长。
- **Test Scenario：** 分别设置：有效污染且 049 存活；有效污染但 049 已死亡；049/049-2 存在但无污染；污染在候选前过期；候选后/Start 前过期；Cleanse 被打断/无匹配；有敌对 049-2 干扰。
- **Steps：** 1) 记录 Crisis BIO、Environment Fact、Role Threat 三种独立状态；2) 触发一次候选并记录 participant 到场时间；3) 到污染房间识别提示/视觉；4) 开始处理，由对手用非击杀动作中断、夺区或逼退；5) 成功后检查环境 effect 是否仅在本房间结束，049/049-2 状态仍各自存在；6) 在污染消失/Start 重验证失败场景确认不延长 effect、不误报成功；7) 在“只有 049-2”场景确认不获得完整 Beta-7 hazard mission。
- **Observable Result：** effect activation/expiry/cleanse 时间、危机 Tag 与 Environment Fact 状态、到场分布、提示理解、interaction duration/interrupt result、房间表现、伤害/回合影响及成功/无匹配结果。
- **Pass Criteria：** 玩家无需将 049 位置当污染位置；无污染而只有角色威胁时不进入完整污染任务；049 死亡不清除仍有效污染；污染消失不会被报告为 Event Cleanse 成功；Start/Commit 检查环境事实仍有效；处理不会延长 M07 effect，Cleanse 结果与世界变化一致。
- **Failure Criteria：** BIO tag 被误解/使用为污染；到场后无可见目标却仍启动；长站点无法被中断；“NoMatchingEffect”被报成成功；污染消失后 event 卡住或自动成功；事件因 M07 presentation 失效仍执行。
- **Required Instrumentation：** M04 Candidate/Start/Commit context；WorldEffect registered/expiry/cleansed ID + RoundId/room/tags；玩家到场/交互/中断时间；清洁前后 hazard 状态；玩家问卷/画面记录。若需新增这些日志，先列为 Runtime work，本计划不宣称它们已完整存在。
- **Dependencies：** DD-04 已批准的资格语义、Environmental Hazard Fact Provider、WorldEffect Presentation、Cleanse interaction、M05 revalidation；测试前不运行真实生产事件。

### V03 — Nu-7 候选方案

- **Gate：** 当前不执行。只有负责人未来另行批准重开独立事件、且新任务通过设计审查后，才允许启动 V03；保留 Mission Profile 本身不触发测试。
- **Preconditions：** 已批准一条设施级武装危害区任务；能回答控制区域、武装必要性、危害怎样影响行动、Beta-7 为什么不足、普通 Nu-7 Infantry 为什么不足；目标不是只搬运样本；队伍规模标 TBD 的依据和最低可玩方案已写明；pickup/provider、participant 和 anti-stall 契约可用。
- **Test Scenario：** 玩家面对同一危机简报分别判断当前是 E11、Beta-7、Nu-7 Infantry 还是 Nu-7 CBRN 的工作；随后在少人数及预期完整队伍配置下执行有敌方区域争夺的行动。
- **Steps：** 1) 读 brief 并口述部署原因；2) 进入有多条现实路线的 hazard area；3) 建立/失去所定义的区域控制；4) 测敌对武装阻碍、改变路线和撤出；5) 验证危害事实如何影响行动而不是只显示数字；6) 比较 E11/Beta-7/Nu-7 玩家对岗位与胜利含义的理解；7) 目标物或关键路线失效时走降级/终止分支。
- **Observable Result：** 玩家是否能辨识本单位独有任务；哪些行为确实需要武装规模；少人数下的贡献/安全；区域状态变化；搬运占用时间；spectator 和原版 wave 影响。
- **Pass Criteria：** 任务有可识别的设施级控制目标；危险环境实际改变行动；不是仅靠装备区分；两个规模下均有可理解的贡献或有明确不启动门槛；对手至少有一种非纯击杀反制；丢失目标不会无限挂起。
- **Failure Criteria：** 与 E11 逐项相同；与 Beta-7 的主要动作仍是同一套 Cleanse/搬运；“规模”只体现在血量/武器；人数不足时只剩无意义跑图；缺少有效退出/恢复。
- **Required Instrumentation：** 区域控制状态时间线、玩家人数/角色/有效行动、目标 pickup identity/last-known region、参与者生命周期、Round state、测试后区分度问卷及屏幕录像。
- **Dependencies：** 未来如重新提出并批准独立任务，需先完成重概念与 Gate A/B 重新审查、ParticipantLease、ResourceOwnership、必要 Event Facts；否则记录 NOT RUN，而非测试失败。

### V04 — UIU 调查可读性

- **Gate：** 当前不执行。只有负责人未来另行重开独立 UIU Event 并批准具体 Mission Premise，且授权范围与最小 Evidence interaction 已定义后，才允许进入。若仍依赖 Tutorial 且其 Round End/faction 生命周期未通过 Runtime 验证，则实服角色测试不得开始。
- **Preconditions：** 已明确 Who Authorized Entry、权限范围、Foundation 可拒绝/中止方式、UIU 初始信息、哪些对象是证据、证据的 EventInstance identity / source / custody / recovery，以及交接/撤回结局；不得默认强制搜查或定罪。
- **Test Scenario：** 无设计背景的新玩家拿到简短 UIU brief；在争夺中的真实房间/路线上获得第一条证据，信息揭示改变第二步；敌方可隐藏、转移、替换或阻止读取。
- **Steps：** 1) 测试者口述 UIU 为什么来、可以碰什么、不能做什么；2) 在没有地图坐标的情况下找到第一个线索；3) 读取不超过必要长度的信息并选择下一步；4) 对手尝试封路、藏物、拒绝交接或制造反向线索；5) 测回收、持有人死亡/断线、物件失效后的处理；6) 让 Foundation 玩家选择合作或拒绝；7) 验证交付、授权撤回、证据不足、期限到期等退出分支；8) 检查 RoundEnd 与 role cleanup。
- **Observable Result：** 授权复述正确性、证据识别/查找/丢失时间、线索对路线或行动的实际改变、误判/虚假指控数、双方操作时间、交互时长、退出理由、物件 cleanup、Round End。
- **Pass Criteria：** UIU 玩家理解有限权限；Foundation 知道其可以拒绝且不会自动 hostile；证据行为产生可观察的新信息和差异行动；证据可争夺但有有界恢复/结束；不存在角色/Badge=有罪逻辑；UIU 即使拿掉名称也不是普通取物撤离流程；RoundEnd 不靠未证实 Tutorial 规则被阻塞。
- **Failure Criteria：** 玩家认为 UIU 天然能搜查 Site-02；必须长读文本才知下一步；物件藏匿永久卡局；Foundation 只能被迫配合；证据只累加、不改变判断；需要用任意敌我关系制造执法权；Tutorial 让原版胜负行为不确定。
- **Required Instrumentation：** authorization record & scope/expiry；Evidence ID/object identity 与 custody 事件；branch/action timestamps；拒绝/抢夺/丢失/回收日志；RoundSummary 与角色变化日志；匿名读者回答和复盘录像。
- **Dependencies：** 未来如重新提出并批准 UIU Mission Premise，需 Authorization + Evidence Provider、Custom Pickup Tracking、Relation/Participant ownership、DD-06 Runtime contract；如使用 Tutorial，先通过对应生命周期测试。

### V05 — Facility Blackout

- **Preconditions：** DD-05 已批准 M05 Event 生命周期，但具体 Slot/Category/Source 映射仍待决定；有指定房间的 EventResourceOwnership；079/其他 owner 冲突策略、安全出口检查、局部恢复表示与 bounded expiry 已实现；不使用 Generator 作为普通供电恢复。
- **Test Scenario：** 在当前实际地图分别进行：无 079 资源冲突、079 同期控制目标灯/门、事件 #1/#2 并发写相邻或相同资源、无人响应、玩家主动响应、出口/可达性受影响。
- **Steps：** 1) 让不同阵营玩家在正常玩法中观察局部 Incident，不在开场强制全体集合；2) 记录视线、路线、可用光源、安全出口；3) 部分玩家选择响应，其他玩家继续原任务；4) SCP/Chaos/GOI 可利用/避开事故但不必接 Objective；5) 079 尝试原生灯/门操作，观察事件拒绝/让出或依获批策略处理；6) 无人响应直到自然到期，再测手动恢复/状态失效；7) Event A 结束或 RoundEnd 后检查 Event B/079 状态未被错误恢复覆盖。
- **Observable Result：** 受影响范围与可见度、脱离路线、安全出口、玩家 response rate/action choice、079 effect/door state、owner leases、持续时间、客户端视觉、Round duration 与末态。
- **Pass Criteria：** 玩家可识别是局部事故但不必被迫响应；事故无响应也有界结束；至少有经验证的安全离开路线；事件不伪造/复位 079 Generator chain；遇到 079 或其他 owner 冲突按明确策略让出/拒绝；结束只释放自己状态，世界可安全恢复或结束在可说明状态；不阻止原版 RoundEnd。
- **Failure Criteria：** 视线/导航影响导致不可玩或不安全；全部出口封死；079 状态被覆盖；事件恢复旧快照覆盖后来状态；玩家误以为 Generator 是供电按钮；无响应导致无限黑；M05 slot 导致无意挤出更高优先事件而未有政策。
- **Required Instrumentation：** actual build/map/room identifiers；每次 ResourceKey owner acquire/reject/release；079 原生动作与事件动作的并发时间线；灯光截图/视频；安全出口路径；响应人数、事件开始到结束、vanilla round end；测试者主观可读性。
- **Dependencies：** DD-05 已批准的 M05 生命周期方向、EventResourceOwnership、079 arbitration、Recovery representation、M05 slot mapping、DD-06；未经以上就绪不做效果测试。

## 6. Stranger-Readability Validation

这是一套无服务器测试设计；本轮没有招募真人，也没有完成测试。五张 Sample 的状态保持 Phase 5 记录。

### 测试说明

1. 选没有参与文档设计、没看源码的读者；分别提供一张 Sample 的 Gameplay Design，不提供 Runtime Mapping、Dossier 结论或口头补充。
2. 阅读后先让其自由复述，再填下表。主持人只记录原话，不引导答案。
3. 每题按 `Correct / Partially Correct / Incorrect / Not Clear From Design` 标记，并保留判断理由。`Not Clear From Design` 表示文字无法推断，不归咎测试者。
4. 每张记录读者人数、语言、是否玩过 SCP:SL、阅读时间、偏离文本的主持人提示。低样本只作可读性检查，不称统计结论。

### 可直接给测试者的问题

| # | 问题 | 记录类别 |
|---:|---|---|
| 1 | 这件事为什么发生？ | Correct / Partially Correct / Incorrect / Not Clear From Design |
| 2 | 你在事件里扮演什么单位/角色？ | 同上 |
| 3 | 你的首要任务是什么？哪些只是可选？ | 同上 |
| 4 | 你第一步会做什么？ | 同上 |
| 5 | 你怎么知道目标在哪里或怎样发现下一条线索？ | 同上 |
| 6 | 对手能用哪些不只是杀人的方式阻止/改变任务？ | 同上 |
| 7 | 怎样才算完成？这与原版回合赢家是什么关系？ | 同上 |
| 8 | 如果没完成、目标消失或你死亡，接下来会怎样？ | 同上 |

### 评估与行动规则

- **Pass（可进入下一轮修订）**：读者能正确说出首要任务、第一步、目标信息来源和事件与原版胜负关系；关键项没有 `Not Clear From Design`；对失效/失败能说出有界结果。
- **Partial**：玩家知道大概任务但不清楚授权、Optional、反制或到期结果；返回设计补清，不加口头讲解兜底。
- **Fail**：任务目标被误解，或读者推断出文档没有授权的玩家处置/原版胜负行为，或根本无法知道第一步/目标。不得标记 GAMEPLAY COMPLETE（后续修订时再评状态）。

建议在 V01、V02、V04、V05 之前先做对应纸面版本；V03 仅在 DD-01 继续重概念后执行。测试结果记录在后续 Validation Log，不回填为 Phase 4 Research Evidence。

## 7. Research Gap Register

以下问题已经在 Phase 4 留有状态。本轮不补搜，不把新增发现混入 Evidence Index。每项是否必须补证据，见表格最后一列 `Decision Rule`；这与负责人能否直接选择项目偏好方案是两回事。

| Gap | Research Question / Phase 4 状态 | Why It Matters / Existing Evidence | Missing Evidence | Best Source Type / Suggested Query or Validation | Stop Condition | Decision Rule |
|---|---|---|---|---|---|---|
| RG-01 | E11 Q1：明确目标是否改善后期增援体验？**CONFLICTING EVIDENCE** | `COMM-001..005` 同时有“后期 MTF/CI 缺目标”与“不喜欢后期阶段/事件应留给 modded server”等声音 | 当前 build 上，短 Optional briefing 是否减少迷路且不延长回合/等待 | 对照 vanilla wave 与 optional-briefing wave 的陌生玩家测试；需要时抽样不同 server culture | 两组可描述自己的 first action，且关键负面/反向体验都记录；无需追求社区共识 | **不阻止**选择“可选且有限”的项目偏好；若要把它改成 mandatory mission，必须有现场证据 |
| RG-02 | Blackout Q1：黑暗是氛围还是不便？**CONFLICTING EVIDENCE** | `COMM-006..008` 正反观点并存，主要是旧版本；Phase 4 没有当前灯光实测 | 14.2.7/current deployed build 的 visibility、导航、camping 和不同玩家配置体验 | V05 当前服短时局部测试；询问不同视力/光源使用者；避免全局“玩家都喜欢/讨厌”结论 | 当前 build 至少可明确辨识安全路与事故范围，关键失败/不适可复现或被证伪 | 无需更多网上意见才能定“局部有界/可忽略”；若强度/时长无法安全验证则不部署 |
| RG-03 | E11 Q3：支持区域路线与两人推进的真实地图成本？**INSUFFICIENT EVIDENCE** | `SL-005` 证明布局/路径变化；无真实步行数据 | 目标房间路径、门/电梯/Decon影响、队伍分散/Choke风险 | 每个支持布局 map walk、实际玩家计时与路线阻断记录 | 每种实际支持 layout 都有可重复路线与不可达 fallback | **选 E11 路线前必须验证**；不阻止先做其他卡的内容审计 |
| RG-04 | Nu-7 Q3：两人搬运/最低队伍规模是否可玩？**INSUFFICIENT EVIDENCE** | 无相似 server/player 数据；`SL-010` 只证明 pickup 可移交 | 有反制的少人数设施控制玩法、个人贡献、故意藏匿/路线攻击压力 | 只有未来重开独立 Nu-7 事件并经负责人批准后才考虑 V03 对抗测试；不要用单纯 carry 时长代替 | 测试能解释为什么需要每个岗位，且目标丢失有结束路径；如果不能，暂停独立卡 | 不构成保留独立卡的证据；当前已批准 B，独立卡保持暂停 |
| RG-05 | Nu-7 Q6：社区是否有可比 CBRN 运输/控制先例？**INSUFFICIENT EVIDENCE** | 公开样本只找到通用自定义角色/队伍和目录条目，没有可观察的 CBRN 目标流程 | 真实服务器中的提示、目标、反制、队伍人数与失败处理 | 后续可直接问公开服务器开发/运营者，查询 public config/postmortem；仅在 A/C 仍是候选时进行 | 一个可检查的实例或合理多轮检索仍无细节后，标不足，不继续无限搜 | **不是保留事件的必要条件**；不能把插件仓库当好玩证据 |
| RG-06 | Nu-7 Q8：专业增援出现频率如何避免稀释 E11？**INSUFFICIENT EVIDENCE** | `COMM-001` 与 `COMM-004` 观点方向不同；没有服务器频率/接受度数据 | 多局事件频率、参与人数、等待和单位识别变化 | 后续候选池整体审计与测试服 round log；跨多局观察 | 有项目预期的频率预算和足量回合数据可比较；停止时仍写成项目平衡决策 | 属于 Project / Balancing Decision，外部研究不能给通用阈值 |
| RG-07 | UIU Q2：有无玩家能理解信息改变分支的调查事件先例？**INSUFFICIENT EVIDENCE** | `TECH-009` 是已弃用 NTF 替代队，非调查；暂无可比公开 server flow | 真实调查事件如何逐步揭示目标、耗时和反制 | 只有 UIU 独立事件被重新提出并获批具体 premise 后，才向公开服务器/作者询问；查当前可玩的公开规则/视频而非搜索摘要 | 找到一个可实看流程或多轮查询仍无可用案例后停止并标缺口 | **不能**代替陌生读者与 V04，也不阻止项目选一个小型试点 |
| RG-08 | UIU Q3：短文本与证据动作是否适配 SL 回合速度？**INSUFFICIENT EVIDENCE** | 研究档案没有玩家阅读/决策测试 | 阅读时长、理解、移动中 HUD 负担、分支行动速度 | Stranger-readability test + 之后 V04；对照短 brief 和长记录 | 多数受试能在 brief 后立即讲出第一步与下一 clue；剩余分歧记录为低置信 | 若没有明确 Evidence Provider，纸面读者测试仍不能批准 UIU runtime |
| RG-09 | UIU Q7：拒绝交付/拒绝搜查应怎样处理？**INSUFFICIENT EVIDENCE / PROJECT DECISION** | 没有可适用的社区规则证据；UIU 名称不创建权力 | 项目是否接受有限邀请、请求/协商/撤回而非强制；服规与设定范围 | 由 PROJECT OWNER 明确项目政策；仅当要宣称符合特定原著/服务器法权时查对应一手材料 | 有书面权限范围、拒绝后果与禁止事项；更广泛搜索不能替项目立法 | **当前独立事件已暂缓**；任何未来 premise 必须另经项目批准，外部调查只约束措辞，不授予权限 |
| RG-10 | UIU Q8：Tutorial 自定义成员如何影响 Round End/lifecycle？**INSUFFICIENT EVIDENCE / RUNTIME DECISION** | `SL-013/014` 不覆盖自定义 faction end behavior；无合格 server doc | 当前 server refs 下的 end-condition、winner、复活、装备/role lifecycle | 静态源码/API审查 + 测试服 RoundEnd 场景；只用当前实际引用版本 | 若不能证明其安全退出、不阻止未授权 RoundEnd，则不得依赖 Tutorial active-fighter 行为 | **实现 UIU Tutorial 承载前必需**；不必等这项先完成才能决定暂缓 D |
| RG-11 | Blackout Q4：玩家是否能理解非强迫的局部事故提示？**INSUFFICIENT EVIDENCE** | `SL-005` 有地图/zone facts；没有当前用户阅读/参与数据 | 一句提示是否足以定位范围与影响，不给精确 marker 会否让人迷路 | Stranger-readability + V05；记录首个观察/反应而非推测 | 不同玩家能指出事故影响区和可选响应，或文案完成一次修订 | 可在基本定位清楚后继续做小规模测试；若只能靠全屏导航解决，重新评估设计 |
| RG-12 | Blackout Q7：无人响应、bounded failure 是否被理解且接受？**INSUFFICIENT EVIDENCE** | 原则来自 Round Integration；没真实玩家评估“过期/故障释放” | 无响应分支的可读性、玩家是否误认为自动成功/回合被卡 | V05 无人响应试次 + 问卷；不是新一轮网络 survey | incident 到期后玩家理解“不影响 vanilla winner，局部事故已结束/失败”且状态安全释放 | bounded no-response 是保守项目规则，可直接审批；测试决定显示/结束提示是否需调整 |
| RG-13 | 中文玩家覆盖缺口 | Phase 4 试过 Bilibili/中文社区/服务器关键词；原视频页面无法访问，搜索摘要未纳入证据 | 可访问中文玩家对 E11 指引、定制单位、调查和 Blackout 的具体体验 | 用中文原始视频/公开讨论/受试者测试；记录平台/版本与视角 | 找到可打开原始来源或明确记录覆盖不足；不要用服务器目录当玩家评价 | 不阻止保守的 Common Policy 决定；对“玩家普遍偏好”的断言一直禁止 |
| RG-14 | 现代服务器运营数据缺口 | 公开仓库/目录只证明有插件或服务器，不证明长期运营成功 | 当前 build 的频率、玩家参与率、round duration、失败/滥用、Spectator等待 | 选不同规模/改造强度的服主访谈或公开配置/日志；至少标样本偏差 | 取得可复查运营记录，或合理尝试后标 `INSUFFICIENT EVIDENCE` 并不把先例说成最佳实践 | 只有要声称“成熟服务器验证”时才必须补；没有它仍可用本服试点验证 |

### 哪些 Gap 阻止决定

- **项目选择可直接作决定：** DD-01 可选择暂停独立卡；DD-02 可选择暂缓；DD-03 可选择 Event 层不加规则；DD-05 可选择有界/可忽略；DD-06 可采用保守 outcome 边界。这些不需等社区共识。
- **要批准积极设计方案时须补足：** UIU 若获准进入需有权限与 evidence Provider，不是研究越多就自动存在；Nu-7 若保留独立卡需有明确目标和规模理由，并经对抗测试；Beta-7 若要启动完整污染响应需有 hazard Fact Provider/实服可读性；Blackout 若控制门灯需通过 owner 与出口验证。
- **只影响参数/落地，通常不挡 47 卡初审：** E11 具体路线、Beta-7 到场时间与 Cleanse 时长、Blackout 光照感受/布局、Pickup 找回范围。初审应写 Pending evidence，不猜数值。

## 8. Dependency / Decision Order

负责人已批准 DD-01 至 DD-06。后续依赖是设计整合、Runtime 契约和验证顺序，不是等待本轮决定。

| 顺序 | 工作 | 依赖 | 对后续 47 卡审计的影响 |
|---:|---|---|---|
| 1 | 将 DD-06 四类 Outcome 边界用作全卡审计基线 | 已批准；逐卡区分目标、生命周期、参与者、Vanilla Round Outcome | 审计可开始；无 Event 可默认指定 Vanilla Winner 或强制 RoundEnd。 |
| 2 | 将 DD-04 声明式资格语义用作 Crisis / Fact 审核规则 | 已批准；M05 当前仅有 crisis tags 合取，附加 Fact/AnyOf 未实现 | BIO 与其他依赖附加事实的卡可审，但未表达的 OR/Fact 必须标 Pending。 |
| 3 | 将 DD-03 作为 E11 / D-Class 边界 | 已批准；不新增事件规则，不决定跨事件政策 | 识别正式卡旧口径并提出后续内容修订；不阻止其他卡审计。 |
| 4 | 按 DD-01 标注 Nu-7 CBRN 独立事件暂停 | 已批准；Profile 保留，不等于生产配置 | 保留 Event ID；审计其他 Nu-7 内容可继续。独立卡只能作为暂停项记录。 |
| 5 | 按 DD-02 标注独立 UIU Event 暂缓 | 已批准；无 Site-02 默认授权，具体 premise 未批准 | 保留 UIU ID/历史；其他 UIU 卡仍逐卡审查，不能继承 Site-02 权限。 |
| 6 | 按 DD-05 审核 Facility Incident Profile | 已批准 M05 生命周期方向；slot/并发/资源策略仍开放 | 内容审计可进行；生产映射与测试保持 Pending。 |
| 7 | 建立公共 Runtime contract 与逐卡依赖映射 | Condition/Fact、participant/resource ownership、outcome、HUD/Badge 等未实现 | 审计不得把 Pending contract 说成生产能力；ProductionReady 结论需要对应契约。 |
| 8 | 执行陌生读者和实服验证 | 对应设计获准、Runtime 已有、服务器/仪器准备齐全 | 只对实际测试对象更新验证状态；不能继承到未测事件。 |

### Phase 7 全面内容审计入口

Phase 7 可在本决策基线下开始，不需要等待 Runtime 实现或实服测试。审计必须保留 47 个 Event ID，并对每张分别记录 Gameplay Design、Research Gap、Runtime Blocker、Project Decision 与 Live Validation 状态。Nu-7 CBRN、独立 UIU Event 和当前独立 QRT 设计的暂停/暂缓不等于删除；与之有关的未决身份/权限只标 Pending。任何需要推翻 DD-01 至 DD-07 的意见必须标记 `REOPEN DECISION`，不得在审计中静默改写决定。

以下工作可推迟到各卡准备进入 Runtime Specification / 实现之前：具体路线、秒数、可见性/提示参数、物件模型、Blackout 房间选择与恢复时间、UIU 新 premise、Nu-7 独立任务设计。尚未解决时不能标为 Production Ready。

## 9. Approval Checklist

负责人批准已记录；下列勾选只代表决定归档，不代表文档整合、运行时实现或测试完成。

- [x] DD-01：Option B，保留 Nu-7 Mission Profile；独立事件概念暂停；2026-10-09。
- [x] DD-02：Option D，暂缓独立 UIU Event；具体 Mission Premise 未批准；2026-10-09。
- [x] DD-03：Option A，E11 不增加 D-Class 处置规则；不制定跨事件政策；2026-10-09。
- [x] DD-04：Option C，采用声明式专业资格；M05 / Fact Provider 能力仍未实现；2026-10-09。
- [x] DD-05：Option A，Blackout 保持 M05 Event 生命周期，Incident 仅为 Gameplay Profile；2026-10-09。
- [x] DD-06：Option B，独立结算与真实世界影响分离 Vanilla Winner/RoundEnd；未批准 Rare 例外；2026-10-09。
- [x] DD-07：Option C，暂停当前 QRT 独立事件设计；保留 Event ID、单位身份与历史规格；Response Profile 未批准；2026-10-10。
- [ ] Design Integration、Runtime Implementation 与 Validation 按各自状态继续跟踪，不因 Owner Decision = APPROVED 而自动完成。
- [ ] Phase 4 证据与实服验证结果继续分开记录；本轮未修改 Evidence Index 或 Dossiers。

## 10. Next Phase Entry Criteria

### 面向 Phase 7 的准入基线

- 本 Decision Register 的七项批准选择作为内容审计的固定基线。
- 审计者需核验 47 个 Event ID 全部保留；暂缓/暂停仅影响管理状态，不代表删除。
- 对 Crisis Tag、Role Threat、Environmental Hazard、Mission-specific Fact、Event Outcome 与 Vanilla Outcome 分开记账；无法映射到当前 M05 的条件保持 Pending。
- E11 不增加 D-Class 特殊处置规则；任何跨事件政策问题单独列为 Project Decision。
- UIU 独立事件继续 `DESIGN_DEFERRED`；不要把有限联合调查或任何其他 premise 当成获批事实。
- `FOUNDATION_QRT` 独立事件设计按 DD-07 暂停；保留 Event ID 和历史规格，Response Profile 仅为未批准的未来候选。
- `CHAIN_FACILITY_BLACKOUT` 继续作为 M05 管理的 Event Profile；Slot、并发、时长与门灯恢复均不由 Phase 6.1 推定。
- Phase 7 的 `KEEP / REWORK / MERGE_FRAMEWORK / RARE / CUT / PENDING` 仅为审核建议；如要改变批准决定，需 `REOPEN DECISION`。

### 后续 Runtime / Live Validation 入口

- **E11：** V01 仍需路线、Optional 目标可读性、Participant/M02 边界与原版继续行为验证；不增加 D-Class 规则。
- **Beta-7：** V02 依赖 Fact Provider、WorldEffect 表现、Cleanse interaction 与 M05 重验证；不延长污染 effect。
- **Nu-7：** Profile 保留，但 V03 不启动；只有未来独立事件获批后才进入新设计与测试 Gate。
- **UIU：** V04 不启动；需未来明确批准独立事件与具体 premise，随后补齐授权/证据/Relation/participant contract，并验证 Tutorial 行为（若使用）。
- **Blackout：** V05 依赖 Slot/Category/Source mapping、资源所有权、079 仲裁、安全出口、恢复表示与时长策略。
- **全体：** 测试服当前 build、配置、日志/观察方法和原版 round 对照条件都要在执行时记录；目前没有实服验证结果。

### 不构成生产准入

六项 Owner Decision 获批、Phase 7 审计完成或 Sample Research Reviewed 都不代表 `RUNTIME SPEC READY` 或 `PRODUCTION READY`。实现仍需按 Event Pack 契约完成 Owner、Rollback、M05 最新事实重验证、测试和正式服务器构建。Phase 5 五张 Sample 状态不因本文件自动变化。
