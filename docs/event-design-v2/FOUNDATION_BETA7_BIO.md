# FOUNDATION_BETA7_BIO — 环境危害现场处置

**Draft status：GAMEPLAY COMPLETE（设计候选）· NOT APPROVED · NOT RUNTIME READY · NOT PRODUCTION READY**
**Content Treatment：REWORK（proposal）** · **Framework Strategy：SHARED（WorldEffect / participant / HUD primitives）** · **Deployment Frequency：SPECIALIST（proposal; Director eligibility pending）**

本稿重构正式卡的玩法方向，尚未替换 EVENT_DESIGN 中的 47 张卡。完整 Beta-7 响应只在真实、仍有效、可被处理且能够被玩家识别的环境危害存在时成立。049 或 049-2 的数量、M04 的 BIO Crisis 标签和环境危害实例是不同事实。

## 1. 设计摘要

### Event Overview / Situation

SCP-049 能在房间建立由 M07 表示的、带有 Biohazard、Contamination 和 Cleanseable 标签的 WorldEffect。该效果会影响房间中的符合条件的人类角色；它不是 SCP:SL 原生的房间污染，也不是由 049-2 数量推算出来的污染。效果可能在响应队伍到场前自行到期。

本事件要解决的是一个仍然存在的局部环境危害实例。若当前只有活动的 SCP-049 / 049-2，而没有满足资格条件的 Environmental Hazard，Beta-7 完整净化任务不成立；原版战斗照常继续，不为 Beta-7 另造污染。

**SOURCE FACT：**当前唯一已登记的污染 producer 是 SCP-049 的 M07 能力。污染是 room-scoped；当前配置默认持续 45 秒，但可配置，具体服务器值与真实到场窗口未验证。[SL-008, SL-009; RoleVariantConfig.cs](../../RoleVariants/RoleVariantConfig.cs)；[ScpAugmentationRuntimeService.cs](../../RoleVariants/Runtime/ScpAugmentationRuntimeService.cs)

### Deployment Reason / Why Beta-7

**SOURCE FACT：**Phase 4 使用的 Task Forces Hub 将 Beta-7 描述为收容极端生物、化学和放射危害并处理受影响区域的单位。该来源支持环境危害职责，不支持把 Beta-7 定义为 SCP-049 专队。[LORE-001; Beta-7 Research Dossier §3]

**DESIGN PROPOSAL：**Beta-7 的具体任务是确认并清除一处有效的房间危害效果。E11 可以压制人物威胁、继续普通设施响应，但不能用击杀或清扫代替环境效果的处置。

**Why not E11?**如果只有普通角色威胁，E11 或原版 Foundation 波次足以参战；Beta-7 的完整资格来自另一个需要专业处置的环境实例。

**Why not Nu-7 CBRN?**当前只讨论局部环境危害的识别与处置。DD-01 已暂停 Nu-7 CBRN 独立事件；它保留为 Nu-7 Mission Profile，不是可自动替换本任务的已实现单位配置。[DD-01]

### Mission Doctrine

- **Priority：**确认环境效果在当前房间仍有效、可处理，再决定是否进入和发起短处理动作。
- **Avoid：**把 049、049-2 或 BIO Crisis 单独当成污染证据；为满足事件资格延长、复制或转移 WorldEffect。
- **Escalate When：**效果仍有效但房间入口受真实敌对玩家压制；队伍可以争取短暂入口窗口，也可以中止本次处理。
- **Withdraw When：**目标已自然到期、房间不可达、没有匹配效果或队伍无法继续。未解决不等于成功；人员仍按原版回合状态行动。

## 2. Mission 与资格边界

| 概念 | 本事件中的含义 | 不可替代的概念 |
|---|---|---|
| M04 Crisis BIO | M04 对当前局势形成的生物危机事实 | 不证明某房间当前有可处理污染 |
| Role Threat | SCP-049、049-2 等实际角色及其原版威胁 | 不表示环境危害仍 active |
| Environmental Hazard | 当前 RoundId、具体房间内仍 active、包含本任务所需标签且 IsCleanseable 的 WorldEffect 实例 | 不由角色数量或事件需要推断 |
| Mission Eligibility | 该事件自己的声明式资格：Crisis condition AND 本任务所需事实 | 不由 Event Pack 重算 M04 Crisis，也不等同 RequiredCrisisTags |

**资格提案：**完整 Beta-7 任务要求 M04 BIO 条件和至少一个独立有效 Environmental Hazard 事实同时成立；危害需在启动/提交阶段重新确认。该表述落实 DD-04 的声明式方向，但不是 M05 已有表达能力。

该资格仅是本卡的设计提案，不是全项目 BIO 事件的统一规则。其他 BIO 事件必须各自声明所需的 Crisis condition 与 mission facts，不得机械套用 Beta-7 的环境危害门槛。

若只有大量 049-2、没有污染效果，则不派遣完整 Beta-7 污染任务。若污染已自然结束，不能把到场或结束事件记录成 Cleanse 成功。该事件不提供“低配 Beta-7 清扫僵尸”的后备分支。

## 3. Brief 与 Information Flow

### Player Brief 示例

> **报告：设施内发现一处疑似生物环境危害。报告区域仅供接近参考；到场后确认房间危害是否仍存在。049 与 049-2 是独立角色威胁。危害不存在或不可处理时，不执行净化。**

简报只提供最后报告的大区，不能冒充当前目标仍 active 的证明，也不公开 SCP-049 精确位置。

| 时点 | 玩家知道 | 玩家不知道 | 信息来源 / 设计状态 |
|---|---|---|---|
| 刷新时 | 自己是环境危害响应人员；最后报告的大区；角色威胁与房间危害分开判断 | 到达时效果是否仍 active、精确房间、049 位置、入口是否安全 | Brief；报告事实的 Provider 尚未实现 |
| 接近报告区 | 原生门、走廊、交火和队友报告能说明通路风险 | 是否存在有效污染、操作时是否会被敌人压制 | 原生现场观察；不显示敌人雷达 |
| 进入候选房间 | 若成功呈现，能观察到本房间危害提示并获得本地可处理状态 | 该提示是否稳定可见、显示是否会泄露过多源头信息 | M07 room visual lease 当前只是尝试能力，可能不可用；可靠玩家提示 PENDING PRESENTATION DESIGN |
| 交互前后 | 处理请求结果与效果是否仍 active | 自然到期和净化成功不能只靠一句相同提示区分 | 未来 Event 与 M07 的结果桥接；目前无 Event Pack 接线 |

如果没有可靠可见提示，不能把“只在 HUD 显示一串危害数值”当作玩家已确认。任务要么不给出净化动作，要么在 Runtime 能提供可辨认的本地提示前保持不启动。

## 4. Gameplay Walkthrough

以下是设计时间顺序，不是效果时长、固定倒计时或生产参数。污染 45 秒只是当前 M07 默认配置值造成的 **MISSION VIABILITY RISK**；不承诺队伍能及时到场，也不在事件层延长该效果。

### Deployment — 有条件的专业响应

Director 只有在其声明式资格事实成立时才可选择本事件。参与者从约定的安全入口加入回合；Wave、人数、出生位置和与 M02 的交接仍未定义。队伍收到上面的短简报，不要求先集结到固定人数，也没有为满足玩法而生成污染。

### First minute — 前往报告区域

玩家沿原生可用的房间和门接近最后报告的大区。队伍按现场信息决定分开观察相邻通路，或一起推进；不要求全员经过三个固定房间，不显示 049 的精确位置。若报告已过时，现场事实优先于简报。

玩家第一步是确认“报告区域仍否存在一个可处理房间效果”，不是寻找/击杀 049。入口被 049-2 或其他敌对力量占据时，队伍先处理即时威胁或放弃这条入口；战斗是取得处理窗口的代价，不是任务成功条件。

### Approach — 从门口观察，不盲目站进危害区

队员在门口或相邻安全位置检查本房间的可见提示和真实敌情。需要用原生 Door 进入时，正常操作门；Beta-7 没有额外门禁、特殊道具或透视能力。看不到危害提示、无法确认目标事实，或房间已无匹配效果时，不发起处理。

视觉颜色当前由 M07 尝试申请 RoomVisualLease；配置可关闭，能力获取也可能失败而 gameplay effect 仍然活动。因此视觉提示“已可靠可见”不是当前事实。若 Runtime 未提供另一个经验证的提示，队伍需要停止，而不是猜测污染位置。[ScpAugmentationRuntimeService.cs](../../RoleVariants/Runtime/ScpAugmentationRuntimeService.cs)

### Assessment — 确认任务对象与战术窗口

未来的资格 Provider 必须验证同一轮次中的房间范围、active 状态、有效期限、所需 tags 和可 Cleanse 状态。required tags 应按“全部具备”验证；当前 GetEffects(room, tag) 对 flags 的查询是任意位匹配，不能把组合位查询误当全标签验证。

若房间确有危害且提示可辨认，队伍决定是否进入。一个人作为操作员，其他成员观察门口、报告威胁或压制正冲击入口的角色；不强制岗位数量。若一个方向已被占据，队伍可等待一个自然的交火空档、换入口或放弃。操作员不是靠站立时间把环境条“刷满”。

### Short Vulnerable Treatment — 一次本地、可中止的操作

**DESIGN PROPOSAL / PENDING RUNTIME DESIGN：**操作员从受影响房间内或明确的门槛范围，对本房间当前的危害提示使用一次交互输入，提交短时处理请求。候选输入是普通 Interact 键，不需要虚构的控制台、携带物、扫描器或第二套污染系统；准确操作位置、持续窗口和中断条件须在正式 Runtime 设计中确定。

动作应短、可读且有风险：操作员负责发起；队友在入口观察、掩护和应对逼近者。SCP-049-2 可冲击房间入口或直接攻击操作员；敌方也可占住入口迫使队伍改道。没有额外伤害中断规则可声称为现有能力；攻击是否会中断动作必须由 Runtime 契约决定并实服验证。操作员死亡、断线、离开有效范围、效果自然到期或请求失去目标时，本次动作不得提交成功。

当前 M07 的 CleanseRequest 由代码构造，TryCleanse 按 room scope 和 allowed tags 匹配，并可能清除该房间所有与允许标签有交集的可净化效果。它没有玩家输入、逐实例目标选择或 Event owner 语义。正式接入前需限制本任务准许清理的目标集合，避免清掉别的 owner/其他系统效果。

### Result — 按真实效果状态报告

- 若 CleanseResult 为 Success 且目标效果实际消失：只报告本房间匹配环境效果已清除。
- 若效果在请求前自行过期或已消失：报告自然结束/目标失效，不报告 Beta-7 净化成功。
- 若目标仍 active、请求无匹配、不可净化或调用失败：记为未解决/中止，不自动重试到成功。
- Event 只清理自己的简报和交互状态；不得调用全局清空或改写 M07 效果期限。

任务结果不收容 049、不消灭 049-2、不关闭 M04 Episode，也不直接改变 Vanilla Winner。已经真实发生的伤亡、逃脱、门状态等继续按原版游戏结果处理。[APPROVED PROJECT DECISION：DD-06]

## 5. 分支与反制

| 当前局势 | Beta-7 的处理 |
|---|---|
| 049 存活，目标效果仍 active | 角色威胁和环境效果并行存在。队伍判断能否取得短处理窗口；049 可继续原版行动，Event 不追踪其位置。 |
| 049 已死亡，效果仍 active | 仍可执行环境任务；Effect 生命周期不由“049 已死”推断。 |
| 049-2 数量很多但没有有效效果 | 不满足完整事件资格；按普通角色威胁处理，不创建 Cleanse 目标。 |
| 污染已提前自然结束 | 不派遣或在重验证时取消；若候选/部署后才失效，则结束本地任务为 EXPIRED/NO TARGET，不算成功。 |
| 操作员死亡或断线 | 本次尝试中止；余队可在效果仍 active 且交互条件重新满足时换人，否则任务未解决或过期。具体 reservation/重试策略待定。 |
| 房间暂时不可达或被敌方控制 | 选择另一条真实可用路径、等战术窗口或放弃；不得传送、改门或把任务永久挂起。 |
| 处理成功但仍有 049 / 049-2 | 环境目标完成，角色威胁继续存在；成员回到本地/原版战斗或按原版状态行动。 |
| 处理提示不可见 | 玩家无法可靠识别目标时，不允许设计靠猜测完成；标记 Presentation blocker 并停止该次交互。 |

**非击杀反制：**敌方占据入口、迫使换道或抢占短暂处理窗口；049-2 可直接威胁操作员。它们不需要夺走虚构任务物。Beta-7 可因现场压力放弃，环境效果仍按自身生命周期继续。
**Escalation：**只来自尚存的真实角色威胁和活动环境效果；不自动扩散、不增生污染、不生成第二目标。
**Anti-Stall：**目标自然到期、不可达或失去可处理状态时，任务以未解决/过期结束；不无限等最后一个僵尸、不自动成功、不延长效果、不强迫全员留在房间。

## 6. Outcome、参与者与回合状态

| 状态轴 | 本事件语义 |
|---|---|
| Objective Success / Failure | 成功仅为有效 Cleanse 实际移除本任务允许的环境效果；自然过期、目标丢失、失败请求均非成功。 |
| Event Completed / Aborted / Expired | M05/Event Pack 负责其生命周期；开始、取消与结果记录尚无 Event-facing contract。 |
| Participant Survival / Withdrawal | 参与者继续原版生命、死亡、断线和回合状态；Event Completed 不自动清除参与者或替换其阵营。 |
| Vanilla Round Victory / Round End | 不指定赢家、不阻止或强制触发 Round End；原版结果继续读取真实玩家/游戏状态。[APPROVED PROJECT DECISION：DD-06] |

**World Impact：**成功改变一个真实 M07 房间效果的活动状态；这不是改变 SCP-049、049-2、房门或原版胜负。失败不恢复已发生的真实游戏事实。
**Spectator Value：**只从经批准且不会侵占 M02 Primary Wave 的参与者来源选择专业响应人员；死亡后如何回归普通 Spectator 依赖尚未实现的 ParticipantLease。

## 7. 身份、锚点与暂定评分

- **Primary Mission：**识别并处理一个现实存在、仍有效的房间环境危害实例。
- **Primary Gameplay Verb：**Cleanse。**Secondary Verbs：**Assess、Contain、Secure。
- **Signature Mechanic：**环境危害与角色威胁分线处置；不是个人技能或伤害 Buff。
- **Difference From Similar Events：**E11 清除其所选路线上的即时威胁并继续原版响应；Beta-7 只有在真实环境效果存在时才有专业任务。它不是“更强的 E11”，也不是“049 专队”。
- **SL Anchors：**NATIVE SL FACT：049、049-2、Room、Door、玩家战斗。CURRENT EE FACT：房间范围 WorldEffect、typed tags、expiry、Cleanse request/result。PLUGIN REQUIREMENT：让玩家发现/发起处理的可见提示和交互；没有把虚构装置当原版对象。
- **Lore Anchors：**Source-derived：Beta-7 的极端生物/化学/放射危害收容与受影响区域处理。[LORE-001] Project Adaptation：将长期危害清理压缩成一局中的房间级操作。Original Fiction：具体 Site-02 事故及最后报告区域。

| 维度 | 暂定评分 | 边界 |
|---|---:|---|
| SL Fit | 4/5 | 原生角色和房间承载冲突；污染效果是插件扩展。 |
| Lore Fit | 4/5 | 与已索引的 Beta-7 hazard remit 一致；不代表唯一 Canon 判决。 |
| Gameplay Value | 3/5 | 目标与反制清楚，但交互体验无玩家验证。 |
| Novelty | 3/5 | 局部 room effect 与角色威胁分线，尚无相似服务器实践证明其独特性。 |
| Mission Identity Strength | 4/5 | 只有环境危害事实成立时才有区别。 |
| SL Integration Strength | 3/5 | 依赖当前 M07 WorldEffect，但玩家入口、资格事实与安全集成缺失。 |

**Lore Confidence：MEDIUM；Research Confidence：LOW–MEDIUM。**沿用 Phase 4 研究，不代表新增研究、真人盲测或实服结果。[Beta-7 Research Dossier §§2–11; SL-003, SL-005, SL-008, SL-009, LORE-001, TECH-008, COMM-010]

## 8. Runtime Mapping

| 领域 | 当前真实能力 | 设计要求 / 缺口 |
|---|---|---|
| Event ID / Formal card | 正式 ID 为 FOUNDATION_BETA7_BIO；原卡本轮不变 | 保留 ID；本稿不冻结旧卡人口、Source、装备、阈值或 IsEnabled |
| Category / Source / Response Level | 当前 M05 有 Support/NonSupport、Foundation/Chaos/Goi/ProfessionalCrisisResponse/Internal 与 RequiredResponseLevel 等字段 | 本稿不提交新的 Director Header；正式 Source、Category、响应等级与 M05 eligibility 需后续逐项决定，不能由 Gameplay proposal 自动继承旧字段 |
| Crisis / Director | [EventDefinition.cs](../../Director/EventDefinition.cs) 声明 RequiredCrisisTags；[EventEligibilityService.cs](../../Director/EventEligibilityService.cs) 逐个检查 tag，因此当前是 AND；ProfessionalCrisisResponse 要求至少一个 Crisis tag | DD-04 允许把 Crisis Condition 与 mission facts 声明组合；M05 没有本任务 fact field/provider，不改现有 AND，也不由 Pack 重算 Crisis |
| Population / Participant Source | M05 有按人口档目标/最小人数定义；M02 拥有原版 Primary Wave 选择与时序 | 不冻结团队人数或是否使用 Spectator；Event participant 来源必须通过未来 ParticipantLease 与 M02 协调，不得调用 ForceWave 或占用正常 Primary Wave |
| Spawn / Loadout / Relation | 正式卡保留其旧配置；本轮不核定出生安全点、装备或关系变化 | 沿用什么既有配置需后续审计；本稿不发新武器、不设新 faction relation、不改角色权限 |
| Environmental Hazard | [IWorldEffectService.cs](../../RoleVariants/WorldEffects/IWorldEffectService.cs) 可查询当前轮次效果、房间、标签、IsActive/expiry，并有 TryCleanse | DirectorContext 无 WorldEffect facts；Event-facing fact/provider、候选与 Start/Commit 重验证缺失 |
| Tag / cleanse scope | SCP-049 当前效果带 Biohazard、Contamination、RoomPersistent、Scp049、Cleanseable；按房间唯一；默认时长配置 45s。[Scp049 effect registration](../../RoleVariants/Runtime/ScpAugmentationRuntimeService.cs) 中的 TryCleanse allowed tags 按相交匹配，可能清除房间内多个匹配效果 | eligibility 要求完整标签集合；清理范围、实例归属和未来多 producer 安全规则需设计 |
| Presentation | 当前可尝试 room visual lease；配置可关闭，获取失败时 gameplay effect 仍活动 | 对所有相关玩家可靠的目标提示、失败降级与“不可见则不启动”状态待定 |
| Player action | M07 有代码可调用的 [CleanseRequest](../../RoleVariants/WorldEffects/CleanseRequest.cs)、TryCleanse 与 [CleanseResult](../../RoleVariants/WorldEffects/CleanseResult.cs) | 没有 Beta-7 的玩家输入/操作窗口/中断 contract；互动动作不能由本设计假称已存在 |
| Shared HUD / Resource Ownership | Shared HUD 与模块级 owner 能力有文档契约；Event Pack 适配尚无生产实现 | Brief 与局部提示须使用独立 owner/source；资源键绑定 RoundId/EventInstanceId；不得覆盖或清理其他模块的内容 |
| Outcome / Cleanup | M07 WorldEffect 有自身 owner 与 expiry；没有 Event Outcome adapter | Event 只清自己的临时提示/交互状态；清理不移除未完成 WorldEffect、不回滚真实结果、不直接影响原版胜负 |

### Runtime Blockers

1. M05 条件模型与 Environmental Hazard Fact Provider，以及 Candidate / Start / Commit 的一致重验证。
2. Professional Crisis Response 的完整资格映射；不得把 BIO Crisis 自动等同于 hazard。
3. 玩家可读的 WorldEffect Presentation；视觉 lease 失败时安全取消。
4. Beta-7 操作输入、中断、目标范围及 Cleanse 调用 owner；当前 service 是程序接口，不是交互系统。
5. Cleanse allowed-tags 范围可能匹配同房间多个 effect；未来多个 provider 出现时需实例/owner 级目标限制。
6. ParticipantLease 与 M02 Primary Wave、死亡/断线/失败恢复的生命周期。
7. Event-owned Shared HUD / outcome / cleanup contract。

## 9. Legacy Difference

| 正式旧卡 | v2 提案 | 未决边界 |
|---|---|---|
| 以 049-2 人数和 049 状态作为主要触发/胜利判断，并要求全图清除角色威胁。 | 完整资格改为独立有效环境危害；角色威胁单独记录；本地 Cleanse 成功不代表 049 收容或僵尸清零。 | Formal card 仍旧；没有迁移批准，也没有新增 Event registration。 |
| 提到 WorldEffect / Cleanse，但未说明玩家如何识别、操作、被中断。 | 用房间目标确认、队友守入口、短的本地处理动作描述期望体验。 | 玩家输入和中断均为 Runtime proposal；未有合适交互 provider。 |
| 旧卡的固定时间/人数/Source 条件可被理解为完整资格。 | 45 秒保留为当前配置风险，不作为可到场保证；BIO 与目标事实分列。 | 不改 M05、旧参数或污染时长；具体资格与人数需后续批准。 |
| “清理成功”容易和原版胜负、事件失败、所有角色威胁混在一起。 | 依 DD-06 分开目标结果、事件生命周期、参与者状态、Vanilla outcome。 | 结果数据契约待 Runtime。 |

## 10. Design Change Log

| Change ID | Old Design | New Proposal | Reason | Evidence / Decision / Inference | Remaining Risk |
|---|---|---|---|---|---|
| B7-V2-01 | 049/049-2 角色数量可作为主要污染/成功事实 | 环境效果是独立任务对象；Role Threat 单独处理 | 原版角色状态与 M07 effect 是不同事实；LORE-001 支持危害而非 049 专队 | SL-008/009; LORE-001; DD-04 | 资格 Provider 不存在 |
| B7-V2-02 | 资格可能只看 BIO Crisis 或角色阈值 | 提案为 Crisis condition AND 当前有效、可处理 hazard facts | DD-04 批准声明式专业资格，不批准 Pack 重算 M04 | DD-04; EventDefinition.cs; EventEligibilityService.cs | M05 无附加 Fact 字段/Provider |
| B7-V2-03 | 净化流程没有具体玩家动作，长站点风险未处理 | 描述一次短、本地、可中止 Interact 动作；不新增物件 | COMM-010 对角色战斗评价分歧；Cleanse 无直接玩家/服务器验证 | Beta-7 Research Dossier Q2/Q3/Q6; TECH-008 只作不同技术先例 | 动作时间、可读性、反制均待测试 |
| B7-V2-04 | 净化与 049 收容、全图 049-2 清零可能合并 | 只在 Cleanse 实际移除允许效果时成功 | DD-06 与实际 CleanseResult 边界 | DD-06; WorldEffectService.cs | Outcome bridge 尚未实现 |
| B7-V2-05 | 污染表现/持续期可被假设足以支撑任务 | 默认 45 秒只作为 viability risk；视觉 lease 可能缺失 | 当前源码和配置；Phase 4 没到场时间样本 | RoleVariantConfig.cs; ScpAugmentationRuntimeService.cs; SL-003/005 | 目标服配置和实测数据未知 |

## 11. 文档验收与研究映射

### Player Walkthrough Acceptance

以下是设计稿自检，不是真人测试结果。

| 问题 | 状态 | 稿内答案 |
|---|---|---|
| 为什么我会刷成 Beta-7？ | PASS | 设计前提是 M04 BIO 与独立有效环境危害同时成立；M05 接线尚缺。 |
| 我的角色是什么？ | PASS | 环境危害识别/处置响应员，不是 049 专队。 |
| 我现在要做什么？ | PASS | 到报告区域确认效果仍 active、可见且可处理。 |
| 我第一步去哪？ | PARTIAL | 去最后报告的大区；Provider/大区信息仍待实现。 |
| 怎样知道具体目标在哪？ | PARTIAL | 房间级危害提示为设计要求，当前 room visual lease 不保证成功。 |
| 到达后具体怎么操作？ | PARTIAL | 进入受影响房间附近，以普通 Interact 发起短处理；输入/范围/时长尚待 Runtime。 |
| 队友在做什么？ | PASS | 观察入口、报告敌情、保护操作窗口；无固定岗位。 |
| 敌方怎么阻止？ | PASS | 049-2 冲击操作员，敌人占门/通道迫使改道或撤出。 |
| 中间变化怎么办？ | PASS | 目标消失则取消而非成功；049 死亡不抹除仍 active 效果；角色威胁继续独立处理。 |
| 什么算完成，失败后如何？ | PASS | 只有真实 Cleanse success 算完成；失败/到期不改原版胜负，现场状态按原版保留。 |

### 设计质量检查

| 检查 | 状态 | 边界 |
|---|---|---|
| SL Fit | PASS（暂定 4/5） | 原生角色/房间承载；环境危害为 EE 插件扩展。 |
| Mission Identity | PASS（暂定 4/5） | 有实际 hazard 才与 E11 区别。 |
| Gameplay Value | PARTIAL（3/5） | 流程可描述，具体交互未验证。 |
| Novelty | PARTIAL（3/5） | 有事实分离，不证明社区中独特。 |
| Counterplay | PASS | 存在非纯击杀的占路/窗口反制。 |
| World Impact | PASS | Cleanse 实际改变 effect 状态；不声称改变其他原版事实。 |
| Information Flow | PARTIAL | 需要稳定 presentation 与最后报告 Provider。 |
| Anti-Stall | PASS（设计层） | 无目标时结束未解决，不等人、不自动成功。 |
| Round Integration | PARTIAL | 遵守 DD-06；参与者与 M02 lifecycle 未接线。 |
| Research Integration | PASS | 使用 Phase 4 结论并显式保留低置信度缺口；未扩展研究。 |

### Research Integration

| Finding | Evidence | Design Response |
|---|---|---|
| 049/049-2 和污染效果不是同一事实；原版 049 玩法本身不定义房间 Cleanse | SL-008, SL-009; LORE-001 | 保留环境目标与角色威胁分线，不建 049 专队目标 |
| 45 秒是配置/机会风险，资料没有证明通常能及时到场 | SL-003, SL-005; Beta-7 Dossier Q2 | 不承诺窗口、不续时；测试不到则取消本任务 |
| Cleanse 体验和时长无直接玩家证据；长站点可能造成静态玩法 | COMM-010; Dossier Q3; TECH-008 仅为不同技术先例 | 只提出短且易中止动作；不冻结数值，不称已证明好玩 |
| 任务物/新感染条没有必要 | TECH-008 的限制及 Phase 4 结论 | 不新建 Infection meter、工具或污染对象 |
| M05 Crisis tag 不能替代 mission fact | DD-04; EventDefinition.cs; EventEligibilityService.cs | 把资格拆为声明式 Crisis AND facts，标 Runtime gap |

### Research Question → Design Response

| Phase 4 问题 | 状态 | 设计响应 |
|---|---|---|
| Q1：原版 049/049-2 与污染是否同一机制？ | ANSWERED | 不同；本稿保留事实分离。NO CHANGE。 |
| Q2：到场能否赶上效果窗口？ | PARTIALLY ANSWERED | 不依赖固定 45 秒；保持 MISSION VIABILITY RISK，待 V02。 |
| Q3：短交互是否有趣且可反制？ | PARTIALLY ANSWERED | 仅定义短且可中断方向，不冻结时长/中断规则；待 V02。 |
| Q4：是否把 Beta-7 过度收窄为 049 单位？ | PARTIALLY ANSWERED | 不把 049 作为资格；污染/其他 CBRN provider 不在本稿假设。 |
| Q5：危害提示会不会泄露源头位置？ | PARTIALLY ANSWERED | 只提供报告大区和受影响房间，不提供 049 精确位置。 |
| Q6：是否另建感染系统？ | PARTIALLY ANSWERED | 不另建；复用 M07 WorldEffect/Cleanse。 |
| Q7：是否要求清零全部 049-2？ | ANSWERED | 删除全图清零作为环境任务结果；残留威胁继续原版战斗。 |
| Q8：Beta-7 与 Nu-7 CBRN 的分界是否成立？ | PARTIALLY ANSWERED | 局部危害处置与设施级武装响应是设计意图；Nu-7 独立事件暂停，边界不是两张已批准事件。 |

**Research Gate：PARTIAL。**核心事实边界有来源，玩家提示、到场、交互与服务器实践仍有缺口。该状态沿用 Phase 4/5，不授予 Runtime 或生产准入。

## 12. 未验证事项

- 目标服务器真实 M07 配置、污染到期分布与从事件选人到达房间的耗时；当前 45 秒默认值导致 **MISSION VIABILITY RISK**。
- 房间提示是否在目标客户端可见且足以辨认污染/可处理状态；视觉获取失败时的安全 fallback。
- M05 是否能在 Candidate、Start、Commit 一致表达并验证 Crisis 条件与 hazard facts。
- 具体交互输入、有效范围、短操作时长、中断和换人继续规则。
- Cleanse 是否可以无副作用地限制到 Beta-7 允许的效果集合。
- 两人/低人数队伍的路线、战斗压力和死亡/断线处理。
- 陌生玩家是否理解“049-2 可继续存活，但环境目标已完成”。
- 所有评分都是基于有限 Phase 4 证据的设计判断；没有新增外部研究或实服验证。
