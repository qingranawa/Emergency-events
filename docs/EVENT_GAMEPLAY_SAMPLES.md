# Five Gameplay Design Samples / 五张完整玩法样板

本文件记录五张既有 Event 的 Phase 5 证据驱动修订。研究依据见 [Evidence Index](research/EVIDENCE_INDEX.md)、[Query Log](research/QUERY_LOG.md)、五份 [Research Dossier](research/) 与 [Cross-Sample Synthesis](research/CROSS_SAMPLE_SYNTHESIS.md)。本文不替换 [EVENT_DESIGN](EVENT_DESIGN.md) 中的正式 47 张事件卡；原卡参数、胜负和 Director Header 仍以原文为准。

**状态：POST-RESEARCH REVISION · NOT FINAL · NOT RUNTIME READY · NOT PRODUCTION READY。** Phase 4 只研究了这五张 Sample。本文把研究结果映射为设计建议，不把低置信度结论写成已验证最佳实践。没有新增外部研究、源码或 Runtime 能力。

设计状态：
- E11：GAMEPLAY COMPLETE / RESEARCH REVIEWED；Research Gate PARTIAL。
- Beta-7：GAMEPLAY COMPLETE / RESEARCH REVIEWED；Research Gate PARTIAL。
- Nu-7 CBRN：RECONCEPT REQUIRED；当前概念 DESIGN VALIDATION FAILED。
- UIU：DESIGN BLOCKED；Research Gate PARTIAL。
- Facility Blackout：GAMEPLAY COMPLETE / RESEARCH REVIEWED；Research Gate PARTIAL。

所有设计时长、空间范围、刷新频率及交互持续时间均为 TBD，须由地图走测、Runtime Review 或 Live Validation 决定。本文中的 SAMPLE ACCEPTANCE 只评文档内的设计完整性，不代表陌生玩家测试或实服验证。

## 0. Phase 2 Diagnosis 与 Phase 5 风险分类

### 12 项 Risk 的处理状态

状态含义：RESOLVED_IN_DESIGN 只表示样板已明确一个保守设计边界；REDUCED 表示风险下降但未消失；PENDING_RUNTIME、PENDING_LIVE_VALIDATION、PENDING_PROJECT_DECISION、PENDING_RESEARCH 分别保留对应未决工作。

| ID | 归类 | Phase 5 设计动作 | 最终状态 |
|---|---|---|---|
| R01 污染约 45 秒，到场前可能消失 | DESIGN_RESOLVE_NOW + LIVE_VALIDATION | Beta-7 不依赖固定 45 秒完成任务；只有抵达时仍存在且可处理的环境危害才启动完整污染处置。不得延长 M07 效果。 | REDUCED + PENDING_LIVE_VALIDATION |
| R02 Beta-7 纯角色分支像 E11 | DESIGN_RESOLVE_NOW | 只有 049/049-2 而没有环境危害时，不构成完整 Beta-7 事件。 | RESOLVED_IN_DESIGN |
| R03 两人 Nu-7 可能退化成搬物 | DESIGN_RESOLVE_NOW + LIVE_VALIDATION | 删除搬运样本作为核心机制；人数改 TBD。当前 Nu-7 CBRN 概念仍未证明值得保留。 | REDUCED + PENDING_LIVE_VALIDATION |
| R04 BIO Source / AnyOf 未冻结 | RUNTIME_BLOCKER + PROJECT_DECISION | 两张 Sample 不再用角色计数 OR 污染来包装资格。谁能作为 Professional Source、哪些 M05 事实是 AND，须单独决定。 | PENDING_PROJECT_DECISION + PENDING_RUNTIME |
| R05 UIU 授权与证据 Provider 缺失 | DESIGN_RESOLVE_NOW + RUNTIME_BLOCKER | Sample 提出一次性基金会联合邀请与有限案件授权；它是 Project Adaptation，必须有可验证 Provider 才能运行。 | REDUCED + PENDING_PROJECT_DECISION + PENDING_RUNTIME |
| R06 Tutorial Round End、阵营与装备生命周期 | RUNTIME_BLOCKER | UIU 不得阻塞原版 Round End；Tutorial 仅是原卡现有承载提案，不被视为已安全。 | PENDING_RUNTIME |
| R07 Generator 被误写成普通供电恢复 | DESIGN_RESOLVE_NOW | Blackout 完全移除 Generator 修复语义；它仍只按原版 079 收容链工作。 | RESOLVED_IN_DESIGN |
| R08 门灯多来源仲裁与安全出口 | RUNTIME_BLOCKER + LIVE_VALIDATION | Blackout 只描述局部、有界灯光事故；与 079 或其他 owner 冲突时事件必须让出或拒绝开始。 | PENDING_RUNTIME + PENDING_LIVE_VALIDATION |
| R09 样本/证据藏匿与找回 | DESIGN_RESOLVE_NOW + RUNTIME_BLOCKER | Nu-7 不再以物件运输为主；UIU 证据丢失时允许结案为未证实。仍需物品身份、最后确认区域与回收契约。 | REDUCED + PENDING_RUNTIME |
| R10 没有陌生读者或实服验证 | LIVE_VALIDATION | 五张文案均未做陌生玩家复述或真实服试玩；本轮不把内部脑补当用户测试。 | PENDING_LIVE_VALIDATION |
| R11 E11 对 D-Class 的处置/救援口径冲突 | PROJECT_DECISION + DESIGN_RESOLVE_NOW | E11 核心流程只接应已确认的 Foundation personnel；D-Class 明确排除在本 Sample 任务外，不作处决或救援决定。正式 47 卡仍待项目决策。 | REDUCED + PENDING_PROJECT_DECISION |
| R12 正式胜负与 Optional Objective 边界 | PROJECT_DECISION + RUNTIME_BLOCKER | 所有额外目标只结算事件自身结果，不改原版赢家、逃脱、复活票或 Round End。正式 Event Card 的 Objective/SpawnOnly 及资格语义仍需冻结。 | PENDING_PROJECT_DECISION + PENDING_RUNTIME |

Phase 4 的 40 个问题及 12 项 Risk 逐项映射位于各 Sample 和 §8。状态和引用保持原 Dossier 结果，未重做研究。

---

## 1. FOUNDATION_E11_SWEEP — Epsilon-11 局部设施应急响应

**Phase 2 Diagnosis 保留：**原卡已有地表入口、普通战斗装备、SCP/敌对武装清扫与幸存者接应；缺少首次路线选择、信息更新和清扫终点。“处理 SCP”容易变成追杀全图最后一人。D-Class 处置与救援仍有口径冲突。

**设计成熟度：**GAMEPLAY COMPLETE / RESEARCH REVIEWED。此处的“标准响应基准”只指 Emergency Events 内用于对照普通 Foundation MTF 的玩法基线，不声称 Epsilon-11 在来源材料中是普通巡逻队。Lore 来源把 E11 放在标准协议失效、多重 breach 的紧急设施响应情境。[LORE-001]

### Revision Basis

| 决定 | 设计响应 | 依据 |
|---|---|---|
| KEEP | 真实门、房间、入口、SCP 与人员状态；可选、局部的路线任务；不要求击杀最后一只 SCP。 | [SL-004, SL-005, SL-014] |
| CHANGE | 把部署叙事写成 Site-02 多重收容风险下的一次有限应急响应；方向信息只给已知区域和一个当前问题。 | [LORE-001, COMM-001..005] |
| REMOVE | 强制线性 Checklist、全图清扫、专属任务物、固定多人站点、强制护送不愿撤离者。 | [COMM-001..005, COMM-009] |
| VERIFY LATER | 入口/路线公平性、玩家能否在首分钟理解提示、接应意愿，以及事件参加者对原版 M02 波次的影响。 | [SL-003, SL-005, Dossier Q2–Q4/Q7] |
| PROJECT DECISION | 本 Sample 不处理 D-Class。正式卡中的处置、救援或无关范围不能靠 Lore 研究代替项目选择。 | [LORE-001, Dossier Q5] |

### Event Overview / Situation

Site-02 出现多个收容风险，E11 接手入口附近一条受阻通路。当前问题是一个可观察的局部设施安全缺口：门后或相邻走廊有活动威胁，Foundation personnel 无法安全通过。若没有人处理，通路仍不可靠；不要求把整座设施清空后才结束事件目标。

**Deployment Reason：**标准协议已不足以处理当下的设施风险，需有组织的紧急响应。使用 E11 作为本项目的 Foundation 应急基线，不代表所有普通 MTF 增援都应转成任务小队。

**Mission Doctrine：**
- Priority：安全进入、确认局部局势、清除直接阻路威胁、报告路线状态。
- Avoid：为了完成任务文字而绕过原版战斗/逃生选择，或追逐远离响应范围的最后一名 SCP。
- Escalate When：当前路线被重新占据或无法通过时，队员可选择已确认的替代通路。
- Withdraw When：局部通路已可用、现场目标失效或本次有限响应结束；存活 E11 继续普通 Foundation 战斗，不凭空撤走。

**Primary Mission：**对入口附近一条实际受阻的设施路线恢复局部可通行状态。
**Secondary Mission：**接触并接应愿意同行的 Foundation personnel；记录尚未确认的区域风险。
**Out of Scope：**全图 SCP 清零、污染净化、D-Class 裁决/救援、异常证据执法、替代全队的原版胜负目标。

**Expected Gameplay Duration：**SHORT，目标约 3–6 分钟；这是设计目标，不是已测时长。**Complexity Budget：**LIGHT，一条局部路线状态和一个可选接应，不增加自定义技能、物品或多段 Objective。**Spectator Value：**只在 M02 正常候选规则下按已验证小队规模预约；不能占用整个 Primary Wave。死亡后如何回到普通 Spectator 仍依赖 ParticipantLease / M02 lifecycle 契约，待 Runtime 确认。

### Player Brief 与 Information Flow

刷新时的 Brief 控制在两句内，例如：“Site-02 多处收容风险。确认入口附近的最后报告区域，恢复一条可用通路；远处威胁按原版局势处理。”Brief 只提供入口、最后报告的大区和已确认直接危险。

未知信息：威胁是否仍在、具体哪扇门后安全、是否有人接受接应。队员通过目视、听声、开门、交火和无线电逐步确认。短 HUD 只显示本队已确认的“待核实 / 受阻 / 已通行”，附报告时间；不显示精确敌人坐标，不要求持续阅读任务日志。旧报告过期后降级为“最后已知”，不能继续当作当前事实。

### Spawn and Entry / Gameplay Flow

预计 3–6 分钟的局部响应；具体路线随地图布局，须实服走测。2 人也可沿一条路线行动，不要求同时守两处。

1. **进入：**队伍从原卡入口进入。持卡者开真实门，其他人保持队形并观察交叉口。无法进入时通过无线电报告，不能假设瞬移或自动开门。
2. **取得局势：**抵达最后报告的大区，玩家根据门、走廊、听声、敌人和队友报告选择先清扫还是绕路。没有扫描条或隐藏任务对象。
3. **处理受阻路线：**队伍对当前直接威胁进行正常战斗并推进。掩护与观察是协作建议，不是固定职业槽。遇到重新占据的路口，可回头清除、换已确认路线或终止局部目标。
4. **可选接应：**若遇到可辨识且愿意同行的 Foundation personnel，队员告知出口方向并实际护送穿过已确认通路。拒绝者不触发失败，也不被自动传送。D-Class 不属于本 Sample 的接应对象。
5. **结案：**该路段已可通行时，记录局部响应完成；若仍阻断、队伍全灭或现场目标已失效，记录未解决/部分完成。无论事件目标如何，其他 MTF 继续原版职责。

### Player Actions、Opposition 与 Counterplay

动作只有原生移动、开门、观察、交火、无线电和自愿同行；不增加任务专属道具或站点。对手可以占据门后、重新压回路口、切断队伍视线或利用队伍接应时的分心。普通玩家可以选择绕行或继续自己的原版目标。反制改变路线与人员风险，不需要新增 PvP 权限。

### Escalation、Branches 与 Anti-Stall

升级只来自实际威胁仍控制路线或响应队伍遭遇伤亡，不自动刷敌人。分支为原路推进、经已确认路线绕行、完成有限接应、或因路线不可达而结案未解决。没有可选目标、目标失效或确认通路后，立即停止任务性提示并继续原版玩法。

**Stall Risk：LOW。**不追最后一名藏匿 SCP；没有愿意接应者也能结案；死锁门不重试无限次；队伍全灭时释放本 Event 自有 HUD/参与者状态，不改变原版尸体、逃脱或赢家。

### Success / Failure / Post-Event State

成功改变的是现场路段是否已被 E11 实际清通，以及是否有同意同行的 Foundation personnel 到达安全点。失败时阻路威胁与人员状态照常留在回合里，不伪造“全区安全”，也不加核爆或全队惩罚。任务目标结束后，原版战斗、撤离和 M02/M03 结果继续决定回合。

### Identity / Anchors / Runtime

**Signature Mechanic：**有限应急范围内的局势感知与自适应清扫，不靠专属技能。

**Lore / Identity Basis：**来源依据支持标准协议失效、多重 breach 下的紧急设施响应；“局部路线目标”是本项目为 SL 回合节奏做的 Project Adaptation，不是原著固定任务。[LORE-001] **Primary Gameplay Verb：**Sweep。**Secondary Verbs：**Secure、Escort。**Difference From Similar Events：**不净化污染、不核验异常证据，也不以跨区武装控制为使命。

**SL Anchors：**NATIVE SL FACT 为 MTF、房间、门、电梯、SCP、Foundation personnel、逃脱与复活规则。[SL-003..005, SL-014] 目标范围与状态摘要是 Plugin Representation；不增加 Custom Fiction。

**Runtime Requirements：**短 Brief、有限目标范围、当前确认状态及接应意愿须有 Event-scoped provider；参与者仍受预约与死亡回归契约约束。不得改原版 M02 队列，不改胜负，不长期占用 HUD。

**Scores（修订后暂定）：**SL Fit 4/5；Gameplay Value 3/5；Novelty 2/5；Mission Identity Strength 3/5（仅代表本项目 E11 基线的识别度）；SL Integration Strength 4/5。Lore Confidence = MEDIUM（单一协作式 Task Forces Hub）；Research Confidence = MEDIUM，玩家偏好与路线部分仅 LOW。[LORE-001, SL-003..005, COMM-001..005]

### Research Question → Design Response

| Q | Phase 4 状态 | Design Response |
|---|---|---|
| Q1 额外 MTF 目标是否更好 | CONFLICTING EVIDENCE | Brief 只给局部方向；路线目标不强制，保留原版自由战斗。 [COMM-001, COMM-004..005] |
| Q2 新人能否理解目标 | PARTIALLY ANSWERED | 首分钟只给一个最后报告大区与一个局部目的；陌生读者复述仍待测。 [COMM-001..002] |
| Q3 路线/两人安全 | INSUFFICIENT EVIDENCE | 不冻结坐标或 choke；地图走测前只能使用当前可见路线。 [SL-005] |
| Q4 自愿接应是否可行 | PARTIALLY ANSWERED | 接应非必要、可拒绝；拒绝不影响事件结果。 [SL-004, SL-014] |
| Q5 D-Class 口径 | PARTIALLY ANSWERED | D-Class 排除本 Sample 核心流程；正式处置权限留 PROJECT DECISION。 [LORE-001] |
| Q6 额外任务影响原版结果 | PARTIALLY ANSWERED | 事件结果与原版赢家/复活分开；不改 M02/M03。 [SL-014, COMM-002..003] |
| Q7 briefing 与自动定位 | PARTIALLY ANSWERED | 用 last-known 区域和队友观察，不用实时雷达；提示效果待读者测试。 [SL-003..004, SERVER-002] |
| Q8 遇到专业危害时 E11 如何处理 | PARTIALLY ANSWERED | 避让、报告、维持可撤路线，不获得专业 Cleanse 权限。 [LORE-001] |

### Acceptance 与 Research Gate

| 检查 | 状态 | 说明 |
|---|---|---|
| 5–10 Minute Visualization Test | PASS | 可复述进入、判断路线、清扫/绕路、可选接应与结案；地图时长仍待验证。 |
| Player Action Clarity | PASS | 全部为真实移动、开门、观察、交火、无线电、步行接应。 |
| Counterplay | PASS | 对手重占通路/切断接应会改变路线。 |
| Information Flow | PASS | 最后报告不是精确雷达，队伍现场更新。 |
| World Impact | PASS | 实际路段与人员移动改变；事件不改全局回合胜负。 |
| Mission Identity | PARTIAL | 符合 E11 紧急设施应对，不能称作普通巡逻队；D-Class 与身份措辞待正式对齐。 |
| SL Anchor | PASS | 没有新增异常或终端。 |
| Anti-Stall | PASS | 目标失效或全灭能结案，不追全图最后一人。 |
| Difference From Similar Events | PASS | 不做净化、证据核验或跨区武装运送。 |
| Research Integration | PASS | 设计直接响应 Q1–Q8，引用见上。 |

**Research Gate：PARTIAL。**关键原生事实和 E11 来源已核对，但社区意见冲突、路线缺乏地图测试、无陌生读者测试；不进入 Runtime Spec。

---

## 2. FOUNDATION_BETA7_BIO — 环境危害识别与局部处置

**Phase 2 Diagnosis 保留：**原卡以 049、049-2 数量与处置结果为主体，虽提到 WorldEffect/Cleanse，胜利仍要求 049 收容且全图没有 049-2。原流程没有说明污染如何发现、净化如何中断，容易变成专业名称包装的 SCP 清扫。

**设计成熟度：**GAMEPLAY COMPLETE / RESEARCH REVIEWED。完整 Beta-7 响应要求环境危害事实；只出现 049 或 049-2 不够。

### Revision Basis

| 决定 | 设计响应 | 依据 |
|---|---|---|
| KEEP | 环境污染与 049/049-2 角色威胁是不同事实；污染只在实际房间范围存在，不自动扩散。 | [SL-008..009, M07 WorldEffect runtime contract] |
| CHANGE | 完整响应以抵达时仍有效、可感知且可 Cleanse 的环境危害为门槛。赶路期间自然到期则不生成替代目标、不算成功。 | [SL-003, SL-005, Phase 4 Q2] |
| REMOVE | 049/049-2-only 的完整 Beta-7 事件资格、长时间静态站点、默认 45 秒必达承诺、全图僵尸清零。 | [LORE-001, SL-008..009, COMM-010] |
| VERIFY LATER | 到达分布、危害提示能否被玩家发现、短处理动作的可读性与中断率。 | [SL-003, SL-005, COMM-010] |
| RUNTIME / PROJECT | M05 Source/Tag 条件、现有 WorldEffect 的玩家可见提示、Cleanse 交互 provider 不在样板中假设已存在。 | [R04, RUNTIME CONTRACT] |

### Event Overview / Situation

当前仓库唯一已实现的污染 producer 是 SCP-049；它在房间创建带有 M07 typed tags（Biohazard、Contamination、Cleanseable）的 WorldEffect。角色生命状态与已创建的 Effect instance 是分开的事实，Effect 按自身 owner 和生命周期存在。Beta-7 的任务对象是仍有效且可 Cleanse 的 Effect，而不是 049/049-2 数量；没有该 Effect 时，049/049-2 仍按原版继续战斗和转化，但不构成完整 Beta-7 事件。未来若有其他危害来源，必须另有明确 Provider，本 Sample 不假设它已存在。

**Deployment Reason：**只在一次局部处置确有环境 hazard 时，才由 Beta-7 承担危害识别、隔离和净化。它不是 049 专队。
**Why Not E11：**E11 可压制角色威胁，但不能替代对污染房间的识别与 Cleanse。
**Why Not Nu-7 CBRN：**本场景只处理局部环境危害；多区域武装设施控制仍是未通过验证的 Nu-7 候选方向，不是当前已成立的对照事件。
**Primary Mission：**让一处已确认、仍有效且具有上述 typed tags 的污染房间不再受到该 WorldEffect 影响。
**Secondary Mission：**在处理点保持短时安全窗口；报告仍活动的 049/049-2。
**Out of Scope：**追杀远处 049、治疗/复活 049-2、全设施区域控制、虚构传播、为满足事件而延长污染。

**Expected Gameplay Duration：**SHORT，目标约 3–6 分钟；到场与交互时长仍待实服测量。**Complexity Budget：**STANDARD，一个环境危害事实、一次到场判断和一次可中断处理；不增加感染计量或传播小游戏。**Spectator Value：**专业响应只预约经测试所需的少量候选者，不得抽空 M02 Primary Wave；死亡回到普通 Spectator 的时序依赖 Runtime 生命周期契约。

### Player Brief / Initial Knowledge / Unknown Information

Brief 只给一个最后报告大区和提示：“检查报告房间。角色威胁与房间危害分别确认；没有有效环境危害时不执行净化。”玩家初始不知道到达时效果是否仍 active、房间是否可 Cleanse、049 是否仍在场。信息从公开的本房间危害提示、队员现场观察与角色报告中逐步更新。

如果当前 M07 视觉/提示不足以让现场玩家确认污染存在、可处理与已结束，则标记 **PENDING PRESENTATION DESIGN**；不能用一个未落地的 HUD 数字替代可感知危害。

### Spawn and Entry / Gameplay Flow

预计 3–6 分钟，但 45 秒是当前 M07 效果的默认风险值而非事件承诺。完整事件只在队伍到达时环境危害仍存在且可净化时成立。若到达前已结束，跳过/关闭污染 Objective；不是自动成功，也不凭空造第二个感染源。

1. **接近：**从原卡入口前往一个已报告大区。队员知道一个待确认房间，不知道 049 的精确位置；路程中可按原版队伍目标行动。
2. **Assessment：**到入口后确认房间危害提示与 matching tags。没有 active、带有匹配 tags 且可 Cleanse 的 WorldEffect 时，Beta-7 不启动完整事件；只有角色威胁时交回普通 Foundation 战斗。
3. **Preparation：**有危害时，队员判断能否从门口接近、是否需要先压制逼近的敌人。一个队员可负责短操作，其他人观察门口或压制造成即时威胁者；不要求固定人数岗位。
4. **Short Vulnerable Treatment：**操作员在明确操作点提交本次目标范围的 Cleanse；动作持续时间 TBD，离开、受击/开火或目标失效时中断。队友可保护、压制威胁或选择撤离。不得用一次长读条填充时间。
5. **Result：**请求结果若实际清掉匹配的效果，报告“本房间环境危害已清除”；若效果在交互前自然到期，报告“危害自然结束”；如果仍存在，则报告未解决。自然到期与 Cleanse 不可混为一谈。
6. **Role Threat 分线：**049 死亡不自动结束环境任务；049-2 数量也不是 Cleanse 资格或污染数值。环境处理后仍活着的角色威胁继续作为原版战斗，Beta-7 不追全图僵尸。

### Player Actions、Counterplay 与 Escalation

玩家先从门口识别房间危害，再选择短暂处理或撤出；操作需要处于指定范围，必须能被对手中断，队友保护入口而不是站着等待进度。049-2 可冲击处理点，其他敌对角色可占据相邻通道迫使换人或放弃；这构成非纯击杀反制。升级只来自当前真实效果仍在或现场实际威胁，不刷新额外污染。

### Success / Failure / Post-Event State

成功只表示本次 Cleanse 返回了实际清除的 WorldEffect；房间不再受这些匹配效果影响。它不表示 049 已收容、所有 049-2 消失或 M05 的 BIO Episode 已结束。失败时污染按 M07 自身 owner 与期限继续；事件清理不得调用全局 WorldEffect 清除。遭遇结束、队伍全灭或污染到期后，本地任务停止并将结果标为已清理/自然结束/未解决。

### Identity / Anchors / Runtime

**Signature Mechanic：**把环境危害与活动角色威胁分线处理。Primary Verb = Cleanse；Secondary = Contain、Secure。污染是使命对象，049/049-2 是可能同时存在的角色威胁，不是专业身份替代品。

**Lore / Identity Basis：**仓库证据支持 Beta-7 处理极端生化/化学/放射危害；把 M07 房间效果作为本 Sample 的污染对象属于 Project Adaptation，不代表原著已有相同 Cleanse 设备。[LORE-001, SL-008..009] **Difference From Similar Events：**E11 清理普通阻路威胁；Nu-7 候选如成立则控制多区域武装通路，不以 Cleanse 为主。

**SL Anchors：**SCP-049、049-2、房间、门、玩家战斗是 NATIVE SL FACT；M07 typed WorldEffect 和 Cleanse 是 CURRENT EE FACT；具体发现提示与任务操作点是 PLUGIN REQUIREMENT。[SL-008..009, TECH-008]

**Runtime Requirements：**可感知 hazard marker、到场资格 revalidation、短交互的中断、CleanseResult 与事件文案需实现；M07 effect lifetime 归原 owner，事件不得续时。M05 当前 AND 标签和专业响应 Source 接线待正式决策。

**Scores（修订后暂定）：**SL Fit 4/5；Gameplay Value 3/5；Novelty 3/5；Mission Identity Strength 4/5（仅当有效环境危害成立）；SL Integration Strength 4/5。Lore Confidence = MEDIUM（单一协作式 Hub，Canon 多元）；Research Confidence = LOW–MEDIUM。玩家清理体验和到场时间没有直接测试。[LORE-001, SL-003, SL-005, SL-008..009]

### Research Question → Design Response

| Q | Phase 4 状态 | Design Response |
|---|---|---|
| Q1 原生 049/049-2 与污染是否同一事实 | ANSWERED | 保留两条独立状态与结果。 [SL-008..009] |
| Q2 45 秒是否可赶到 | PARTIALLY ANSWERED | 不把 45 秒写成保证；只处理到场时仍有效的 WorldEffect，需实服测时。 [SL-003, SL-005] |
| Q3 短净化是否有反制而不站桩 | PARTIALLY ANSWERED | 提议一个短、可中断窗口，时长 TBD；没有玩家验证，不声称体验已成立。 |
| Q4 只有 049/049-2 时是否应派 Beta-7 | PARTIALLY ANSWERED | 否，不算完整 Beta-7；必须有环境危害事实。 [LORE-001] |
| Q5 提示会泄露多少源头位置 | PARTIALLY ANSWERED | 只显示受影响房间/状态，不公开 049 精确位置；现场提示仍待 Presentation 设计。 |
| Q6 是否另建感染系统 | PARTIALLY ANSWERED | 不另造感染条；复用 M07 WorldEffect/Cleanse。现有感染插件不当作同玩法证明。 [TECH-008] |
| Q7 049-2 清零是否为环境胜利条件 | ANSWERED | 删除全图零僵尸门槛；报告本地角色威胁与环境结果。 [SL-008..009] |
| Q8 Beta-7 / Nu-7 边界 | PARTIALLY ANSWERED | Beta-7 处理污染本身；Nu-7 候选不能以 Cleanse 为主，仍未证明值得独立存在。 [LORE-001] |

### Acceptance 与 Research Gate

| 检查 | 状态 | 说明 |
|---|---|---|
| 5–10 Minute Visualization Test | PASS | 可复述接近、判断、准备、短处理/撤出、结果分线；到场机会需测。 |
| Player Action Clarity | PASS | 门口确认、守入口、短时操作与可中断条件明确。 |
| Counterplay | PASS | 冲击操作点、占据通路和迫使换人。 |
| Information Flow | PARTIAL | 房间提示具体，但现有玩家可读 Presentation 未经验证。 |
| World Impact | PASS | 成功结果确实清除匹配污染，而非广播或击杀计数。 |
| Mission Identity | PASS | 完整事件要求环境危害；角色-only不再冒充 Beta-7。 |
| SL Anchor | PASS | 角色事实与环境 WorldEffect 分开，后者明确为 EE 表示。 |
| Anti-Stall | PASS | 效果到期、目标不可 Cleanse 或全灭均能结案，不造新目标。 |
| Difference From Similar Events | PASS | 与 E11 清扫和 Nu-7 候选的线路控制不同。 |
| Research Integration | PASS | Q1–Q8 映射并保留不确定性。 |

**Research Gate：PARTIAL。**Source 基础和事实边界清楚，但时序、玩家提示和净化体验均未验证；不进入 Runtime Spec。

---

## 3. FOUNDATION_NU7_CBRN — 当前概念未获验证

**Phase 2 Diagnosis 保留：**原卡试图把污染房间、049/049-2、搬运样本与撤出组合起来；数量阈值和更重装备不足以解释为什么不用 Beta-7。Phase 4 进一步发现，Beta-7 与 Nu-7 Parent 的来源描述都覆盖 CBRN，Nu-7 CBRN 的独立日常任务没有 Server/Player 证据。

**设计成熟度：**RECONCEPT REQUIRED；当前 NU-7 CBRN 样板 **DESIGN VALIDATION FAILED**。这不是对 Nu-7 Parent 身份的否定，也不是正式 47 卡的删除决定。

### Revision Basis 与重概念审问

| 决定 | 结论 | 依据 |
|---|---|---|
| KEEP | Nu-7 Parent 的大规模武装设施响应有该 Task Forces Hub 的来源依据；CBRN 可作为其能力之一。 | [LORE-001] |
| REMOVE | “Beta-7 加重装备”、以 049-2 数量单独触发、污染清零、两人搬运样本作为足以证明身份的核心 Loop。 | [LORE-001, SL-008..010, Dossier Q2/Q3/Q5] |
| CHANGE | 若重返设计，使命必须是 CBRN 环境中的多区域武装设施控制；Hazard 是通路条件，不是主要 Cleanse 任务。 | [LORE-001]；这是待测试的 Project Adaptation，不是研究结论。 |
| VERIFY LATER | 目标人数、区域规模、普通 MTF 是否无法承担、玩家能否从操作而非装备辨认 Nu-7。 | [Dossier Q2–Q6, COMM-001/004/009] |
| PROJECT DECISION | 是否值得保留独立 CBRN Profile，或改作 Nu-7 Parent 的 Rare Scenario/共享框架/删除候选。 | [LORE-001；研究样本不足] |

**重概念审问：**
1. **为什么需要 Nu-7？** 只有当本局是大规模、跨区域、武装控制失效的设施灾难时，Nu-7 Parent 的部署理由才成立；单一污染房间不成立。
2. **为什么需要 CBRN Profile？** 若 CBRN 环境实质改变多区推进和人员通路，它可作为项目分支；目前没有证据证明该分支自然或常见。
3. **为什么 Beta-7 不够？** Beta-7 是环境危害识别/清除的专业选择。Nu-7 候选若只是消灭感染者或净化污染，Beta-7 足够。
4. **为什么普通 Nu-7 Infantry 不够？** 必须有一个在 CBRN 暴露环境中造成不同路线/控制选择的动作目标；装备更重不算答案。当前 Sample 尚未证成。
5. **任务处理什么？** 候选方向是危险环境下的设施级武装通路控制，不是危害本身的净化。若无需多区控制，该 Profile 不成立。
6. **编制规模是否合理？** 不知道。原卡 Target 人数不在本轮改动；Sample 的适用人数一律 TBD。少数玩家代表营级行动是重大 Project Adaptation。

**替代单位边界（淘汰测试，不代表身份已成立）：**普通 E11 足以处理局部普通威胁和单一路段；普通 Nu-7 Infantry 足以处理不改变路线选择的武装响应；Beta-7 应处理危害识别与 Cleanse。只有 CBRN 环境确实改变多区域武装控制和通路选择时，才有理由继续探索 Nu-7 CBRN。Phase 4 尚未证明存在这样的稳定任务目标。

### 有条件的 Future Candidate（不构成通过的 Gameplay Design）

只有同时存在以下事实，才考虑重新打开此 Sample：一个当前可读的 CBRN 环境危害，以及跨多个关键通路的真实武装控制争夺；至少有实际 Foundation 参与者需要通过该区域。资格阈值、对象 Provider 与 Minimum 人数没有依据，须由项目和 M05 决定。在这些条件缺失时不刷 Nu-7 CBRN。

候选 Primary Verb = Secure。候选任务不是净化或搬样本，而是清开一条跨越受争夺区域的实际通路，让现有 Foundation personnel 能够通过；Cleanse 如存在，只能由已核准的危害处置职责承担。对手可夺回路口、锁住可操作门、逼迫队伍改道。成功需有实际人员通过或明确的设施路线状态变化；未发生则是未完成/撤出，不自动成功。

**目前未能把以上候选展开成可接受的完整流程：**当前事件没有可信的“危害区为什么必须跨越”事实、被保护的实际人员/目标、稳定的跨区任务终点或队伍规模证据。若现在继续写路线、NPC、货物、污染 spread、强制友军或任务载荷，都会凭空造 Provider。因此保留为重概念条件，不能伪装成已完成 Sample。

**Expected Gameplay Duration：**TBD；没有通过的 Gameplay Flow，不能给当前概念估时。**Complexity Budget：**RARE candidate only；只有证明真实跨区武装危害值得低频复杂任务时再分配。**Spectator Value：**在重概念通过且小队规模经验证前，不创建 Nu-7 专属预约；未来也必须与 M02 Primary Wave 共存，死亡回归路径仍待 Runtime 验证。**Lore / Identity Basis：**Nu-7 Parent 的规模与武装设施响应有来源依据；单独的 CBRN Profile 任务身份未获支持。[LORE-001] **Signature Mechanic：**NEEDS DESIGN。**Primary Verb：**Secure（未验证候选）。**Secondary Verbs：**TBD。**Difference From Similar Events：**当前不能证明与 E11 或 Beta-7 有足够区别。

### SL / Lore / Runtime 边界

NATIVE SL FACT：房间、门、电梯、普通玩家、SCP、Pickup 与撤离。[SL-005, SL-010] 当前污染是 M07 WorldEffect，不是原生 CBRN 仪表。[LORE-001, SL-008..009] 项目若以现有污染作为通路约束，必须有到场时仍有效的实例事实；不能依赖已失效效果。

Runtime/Design blockers：M05 的任务性质资格、Provider、AnyOf/AND 冻结、参与者规模、路线和停止条件均待定。任何样本对象身份/序列追踪尚未提供。不得从 049-2 数量自行构造 CBRN 资格。

**Scores（仅对当前未通过的概念作暂定诊断）：**SL Fit 3/5；Gameplay Value 2/5；Novelty 2/5；Mission Identity Strength 2/5；SL Integration Strength 2/5。Lore Confidence = LOW（Nu-7 Parent 有依据，独立 CBRN Profile 边界弱）；Research Confidence = LOW。分数不是保留建议。[LORE-001, SL-005/010, Dossier Q1–Q8]

### Research Question → Design Response

| Q | Phase 4 状态 | Design Response |
|---|---|---|
| Q1 Nu-7 父级使命与 2–6 人回收任务是否一致 | PARTIALLY ANSWERED | 保留 Parent 的 site-scale 基础；当前小队搬运 Loop 不视为已获支持。 [LORE-001] |
| Q2 玩家能否区分 Beta-7 | PARTIALLY ANSWERED | 不能靠装备；候选须改变跨区武装通路目标。当前差异仍未证明。 [LORE-001] |
| Q3 两人运送是否只是普通搬物 | INSUFFICIENT EVIDENCE | 移除搬样本为 Primary Loop；不冻结人数，需真人对抗试玩。 |
| Q4 哪些路线可行 | PARTIALLY ANSWERED | 不指定固定路线；在目标 Provider 和现场地图布局都明确前不设计具体路线。 [SL-005] |
| Q5 怎样防止物品被藏/丢 | PARTIALLY ANSWERED | 主设计移除任务物；若未来重新引入必须有可恢复的 owner-scoped tracking。 [SL-010] |
| Q6 服务器危害区运输经验 | INSUFFICIENT EVIDENCE | 没有可比运行数据；不借用通用插件先例证明该 Loop。 [SERVER-003, TECH-005..008] |
| Q7 45 秒污染与长任务关系 | PARTIALLY ANSWERED | 污染只作当前危害事实，不作长计时器；到场和触发仍待实服验证。 |
| Q8 部署频率 | INSUFFICIENT EVIDENCE | 不提频率结论；稀有化/合并/移除是后续 Project Decision。 [COMM-001, COMM-004] |

### Acceptance 与 Research Gate

| 检查 | 状态 | 说明 |
|---|---|---|
| 5–10 Minute Visualization Test | FAIL | 现有事实不足以给出不虚构 Provider 的完整玩家流程。 |
| Player Action Clarity | FAIL | 没有被证据和当前项目事实共同支持的确定主目标。 |
| Counterplay | PARTIAL | 区域夺回/改道只是候选反制，尚未建立可运行目标。 |
| Information Flow | PARTIAL | 危害与敌情可以是真实信息，缺具体、可信的任务事实源。 |
| World Impact | FAIL | 尚无足够证据确定成功要改变的设施/目标事实。 |
| Mission Identity | FAIL | Parent Identity 不等于独立 CBRN Profile 已成立。 |
| SL Anchor | PARTIAL | 原生区域/角色存在，但当前核心目标不够。 |
| Anti-Stall | PARTIAL | 已拒绝无法恢复的搬运物；新流程尚未成型。 |
| Difference From Similar Events | FAIL | 仅作为候选方向，不足以确认与 Beta-7 / E11 的独立体验。 |
| Research Integration | PASS | 诚实移除无证据的载荷主循环并标出失败。 |

**Research Gate：FAIL（当前 CBRN Sample）。**重概念前不得进入 Runtime Specification 或注册正式事件。

---

## 4. Beta-7 vs Nu-7 CBRN Gameplay Boundary

| 维度 | Beta-7 | Nu-7 CBRN 的候选边界 |
|---|---|---|
| Deployment Trigger | 到达时仍有效、可观察、可处理的局部环境危害 | 仅当环境危害同时影响多区武装设施控制，且存在实际通行需求 |
| Operational Scale | 一个污染房间及相邻通路；小队压缩是 Project Adaptation | 候选为多区域设施危机；当前无最小人数依据，规模 TBD |
| Primary Mission | 改变房间污染状态 | 候选是恢复穿越受争夺危害区的设施通路，不以清洁为主 |
| Primary Verb | Cleanse | 候选 Secure；尚未验证 |
| Hazard Relationship | 危害本身是目标 | 危害改变推进路线/风险，是环境条件 |
| Combat Role | 战斗为保护短处置提供窗口 | 候选为跨区武装控制是主任务；当前未证明不只是更强 E11 |
| Area Control | 围绕一个真实危险房间和入口 | 候选为多个有实际通行意义的路口，未经地图/玩家验证 |
| Cleanse | 使用现有 M07 Cleanse contract | 不是 Primary Loop；如用则职责来源仍需冻结 |
| Transport | 无任务载荷 | 移除原样本搬运物；不以物品运输维持身份 |
| Hostile GOI | 可能阻挠危险处置，但非必要资格 | 只有真实武装争夺才支持候选；普通敌人数量不能自动升格 |
| Success Meaning | 清掉匹配 WorldEffect，房间不再受其影响 | 需要实际人员通过/路线控制等事实；目前缺完整结果契约 |
| Why Not Other Unit | E11 不执行专业环境危害清理 | Beta-7 做危害清理；普通 Nu-7 infantry 若无需 CBRN 条件就更合适 |

**Boundary Verdict：PARTIAL，且当前 Nu-7 Sample 验证失败。**相较 Phase 4，设计上移除了“带着更重武器搬污染物”作为区分方式，提出了“局部危害处置”与“多区域武装设施通路控制”的候选边界。但第二半仍缺目标事实、规模与运行数据，不能称 BOUNDARY CLEAR，也不能据此保留当前 CBRN Event。若下阶段无法提供自然触发事实与可玩的跨区控制目标，应考虑合并到 Nu-7 Parent、降为 Rare Scenario 或放弃独立 Sample；这是 PROJECT DECISION。

---

## 5. GOI_UIU_INVESTIGATION — 有限授权下的案件核验

**Phase 2 Diagnosis 保留：**原卡目标写作执法取证，但仍以三个终端打卡和撤离为主；线索不改变判断，违法目标 Provider 缺失，击杀/Badge 不足以证明犯罪。

**设计成熟度：**DESIGN BLOCKED / RESEARCH REVIEWED。以下是一个明确的 Project Adaptation 提案，不是 Lore 事实或已授权生产设定。只有项目决定接受该 premise 且 Runtime 有正式 Provider 后才能继续。

### Mission Premise（先于 Gameplay Flow）

- **Who authorized entry?** Site-02 的 Foundation 事故负责人针对一个具名转移案件发出一次性、限范围联合调查请求。
- **Why is UIU here?** 该案件涉及一件已列入双方交接记录的异常物，Foundation 需要外部异常案件调查方核对一条记录冲突。SCP Wiki 支持 UIU 处理美国境内异常案件及个别合作故事；Site-02 共同调查是 Project Adaptation。[LORE-002..004]
- **What does UIU believe happened?** UIU 只相信：现有案件包记录和现场可查对象之间存在一个待核差异；尚未确认谁违规或是否有犯罪。
- **Allowed:** 查看该案件包中列出的两项记录；检查一个具名目标及其当前归属；请求交付；将可验证材料交给指定 Foundation liaison。
- **Not allowed:** 全站搜查、无证搜身、拘留/处决、按阵营/Badge/击杀判罪、无条件拿走普通玩家物品。
- **Who accepts the evidence?** 本实例授权文件指明的 Foundation liaison / Gate A handoff。若该 receiver provider 不存在，样板不启动。
- **If Foundation disputes authority:** UIU 暂停进入未授权区域、保全已取得的材料并撤出；不靠 Relation Matrix 自动强制承认管辖。

**Project Decision Required：**项目是否接受“Site-02 一次性邀请外部 UIU 核对一件具名转移”的设定。它是明确的 Project Adaptation，不是通用 UIU 权限。

### Revision Basis

| 决定 | 设计响应 | 依据 |
|---|---|---|
| KEEP | 调查必须改变下一步决定；没有证据就给“未证实”而不是定罪。 | [LORE-002..004, COMM-002] |
| CHANGE | 从一项已授权、有限范围的记录核验开始；不再默认 UIU 有 Site-02 全面执法权。 | [LORE-002..004, Dossier Q1/Q4/Q5] |
| REMOVE | 三个互不相关终端、Workstation 原生档案库、自动识别“罪犯”、证据不足时强制逮捕。 | [SL-011, TECH-009] |
| VERIFY LATER | 两段短文本是否能在战斗节奏中读懂；物件被藏时是否可接受结案为未证实。 | [Dossier Q2/Q3/Q6/Q7] |
| RUNTIME BLOCKER | 授权、案件包、目标身份与 custody provider 尚不存在；Tutorial Round End/关系/装备契约未确认。 | [SL-010, SL-013..014, R06/R09] |

### Event Overview / Situation 与 Gameplay Flow（条件式提案）

一件实际 Pickup 的身份与一份案件记录的预期交接不一致。UIU 必须判断是有效授权交接、记录不完整还是目标去向未明。事件包只提供它明示的本案事实，不生成玩家历史，不声称 Workstation 是原版档案库。

1. **Brief / Entry：**刷新时展示一次性授权范围、一个案件号和最后记录的大区；不显示犯罪人名单。UIU 从原卡入口进入，和 Foundation liaison 的接收地点明确。
2. **First Clue：**队员在已指示的大区找到一件可辨认的实际记录 Pickup。短文字只包含该案的物件编号与下一处核验方向。记录被拿走、掉落时物理易手；系统不得凭空定位持有者。
3. **Verification：**队员前往记录指定房间观察对应现实 Pickup。通过对照编号/批准状态，得出“匹配”“不匹配”或“证据不足”。不需要读三台终端或长段 HUD 文本。若没有目标或 Provider 无法确认其身份，直接得到“无法核验”。
4. **Decision：**若记录匹配，UIU 不拿走合法交接物，只将记录带回。若不匹配但授权文件允许对这一个目标实施保全，才可请求/执行该项保全；拒绝交付不能自动成为罪证。证据矛盾或缺失时，UIU 带现有材料撤出并报告未证实。
5. **Opposition / Handoff：**其他玩家可以抢记录、移动目标、封锁可访问房间；Foundation 可以质疑授权并要求 UIU 停止。UIU 可协商、改走授权路线或撤出，不因为身份自动变成全员 Hostile。
6. **Resolution：**在指定 handoff 点由 Provider 确认材料已交付；结果为授权交接、限权保全、未证实或失败。任务不得自动启动下一支 Chain 队伍；需由 M05 重新资格判定。

### Player Actions、Counterplay 与 Anti-Stall

玩家读取两段以内的短材料、在具名房间核对真实物件、对比编号、请求交付、携带证据步行交接。死亡后物品按普通掉落/拾取；被藏或毁损时提交未证实，不能自动补件。敌对方可以夺物/改路线；Foundation 可以拒绝授权或交接。读文本、调查不应耗尽全部队伍时间；如果玩家看不懂材料，接受“未核验”结案，不无限找最后一件物品。

**Stall Risk：MEDIUM。**缺授权接收者、物件 Provider、可访问记录或目标时不启动。事件开始后证据遗失可结为未证实；Tutorial 引发原版 Round End 时中止，不阻塞回合。

### Success / Failure / Post-Event State

成功改变一个可核验目标的交接/保全状态或确认其合法交接，并将本案记录交给指定接收者。失败留下真实物件归属和不完整调查结果；不定罪、不罚玩家、不把证据自动复制到安全点。普通阵营目标继续，存活 UIU 的身份释放边界须按 Runtime contract 定义。

### Generic Gunmen Test / Anchors / Runtime

**Generic Gunmen Test：PARTIALLY。** 去掉 UIU 名称后，记录核验与限权处置仍需要一个独立的外部调查身份，设计不只是抢物撤离；但许多组织都可承担类似调查工作，来源材料没有证明该 Project Adaptation 是 UIU 专属。不能声称 Identity 已解决。若玩家只记得“枪手拿走目标”，实际会退化。

**Expected Gameplay Duration：**MEDIUM，初始目标约 3–6 分钟，时长与阅读负担均 TBD，需陌生玩家测试。**Complexity Budget：**STANDARD，一条证据链和一个基于证据的处置分支；不加入解谜题、长文本或多个独立终端。**Spectator Value：**UIU 不得抢占原版 M02 主波次或把全体 Spectator 锁入案件；仅可在参与者/角色生命周期契约确认后安排有限候选者。Tutorial 的 Round End、关系和装备生命周期仍是 Runtime blocker。[R06, SL-013..014] **Primary Gameplay Verb：**Investigate。**Secondary Verbs：**Verify、Recover、Deliver。**Signature Mechanic：**新证据改变下一步调查/是否保全的决定；案件授权和证据实体仍是 Project Adaptation。**Difference From Similar Events：**与普通回收的区别在证据核验和限权授权，但 Generic Gunmen Test 仍为 PARTIAL。

NATIVE SL FACT：房间、门、Pickup、物件易手、Surface。SCP:SL 原生没有转移档案数据库或 UIU 管辖权。[SL-010..011, LORE-002..004] PLUGIN REPRESENTATION：本案授权、记录、目标 serial、核验分支和交接。上述每项均须有具名 Provider；没有 Provider 不启动。

### Scores（修订后暂定）与 Research Question → Design Response

SL Fit 3/5；Gameplay Value 3/5；Novelty 3/5；Mission Identity Strength 3/5；SL Integration Strength 2/5。Lore Confidence = LOW–MEDIUM（支持调查身份，不支持 Site-02 默认管辖）；Research Confidence = LOW。[LORE-002..004, TECH-009]

| Q | Phase 4 状态 | Design Response |
|---|---|---|
| Q1 UIU 的调查定位是否符合研究到的职责 | PARTIALLY ANSWERED | 用异常案件核验作为方向，但明确 Site-02 邀请为 Project Adaptation。 [LORE-002..004] |
| Q2 是否有成熟证据改变决策的服务器玩法 | INSUFFICIENT EVIDENCE | 不宣称已被验证；本 Sample 仍是待测设计。 [TECH-009] |
| Q3 短文本是否符合 SL 节奏 | INSUFFICIENT EVIDENCE | 限两段短文本、每段改变路线/选择；陌生玩家读者测试。 |
| Q4 合法与未授权是否形成真实分支 | PARTIALLY ANSWERED | 匹配/不匹配/不足对应不同行动，但案件 Provider 与项目授权仍需决定。 [LORE-002..004] |
| Q5 UIU 是否有全面搜查/没收权 | PARTIALLY ANSWERED | 明确只有单案授权，不从阵营关系或单位名推导权力。 [LORE-003..004] |
| Q6 物件隐藏/丢失如何避免拖局 | PARTIALLY ANSWERED | 缺件允许结案未证实；serial/找回提示仍缺 Runtime Provider。 [SL-010] |
| Q7 玩家拒绝配合时能否拘束/处罚 | INSUFFICIENT EVIDENCE | 默认请求、协商或撤出，不新增处罚；是否存在其他授权留作项目决定。 |
| Q8 Tutorial 对 Round End / 身份释放 | INSUFFICIENT EVIDENCE | 回合结束优先中止；真正 Tutorial/关系/装备 lifecycle 仍 PENDING RUNTIME。 [SL-013..014] |

### Acceptance 与 Research Gate

| 检查 | 状态 | 说明 |
|---|---|---|
| 5–10 Minute Visualization Test | PARTIAL | 案件流程可复述，但授权、目标和交接事实未有 Provider。 |
| Player Action Clarity | PARTIAL | 拾取、核对、交付明确；证据实体仍未实现。 |
| Counterplay | PASS | 夺物、移位、封路、质疑授权改变路线。 |
| Information Flow | PASS | 首条记录决定下一次核验，不给犯罪名单。 |
| World Impact | PARTIAL | 目标归属/案件状态能改变，前提是具名现实 Pickup 和 handoff。 |
| Mission Identity | PARTIAL | 调查身份成立为概念，但 UIU 专属性与 Site-02 适配仍弱。 |
| SL Anchor | PARTIAL | Pickup/房间原生；案件记录与管辖关系为 Plugin Representation。 |
| Anti-Stall | PASS | 可撤出并报告未证实，不强制补齐证据。 |
| Difference From Similar Events | PARTIAL | 与通用回收的差别来自判断/权限，但并非只有 UIU 能执行。 |
| Research Integration | PASS | Q1–Q8 保留证据与项目未决边界。 |

**Research Gate：PARTIAL。Design Gate A 仍 BLOCKED**，直到项目接受单案授权 premise；随后还需 Runtime Provider 和 Tutorial 生命周期审查。不得把本 Sample 标为已实现或可注册。

---

## 6. CHAIN_FACILITY_BLACKOUT — 有界的局部设施事故

**Phase 2 Diagnosis 保留：**原卡没有刷新小队，但以三个定时阶段扩散，玩家如何发现、操作和改变结果不明确。原稿把 Generator 同普通供电恢复绑定，且未说明如何与 SCP-079 的原生照明/门控制共存。

**设计成熟度：**GAMEPLAY COMPLETE / RESEARCH REVIEWED；Research Gate PARTIAL。它是环境 incident 和可选响应，不是全服必须参与的主要目标。

### Revision Basis

| 决定 | 设计响应 | 依据 |
|---|---|---|
| KEEP | 没有专属队伍也可以改变现有玩家的路线/可见性决策；响应是可选的。 | [COMM-004..005, SERVER-001] |
| CHANGE | 仅一片局部区域发生短时照明故障；提供一个事件专属恢复交互点。数值和地图位置 TBD。 | [COMM-006..008, SL-005] |
| REMOVE | Generator 供电修复、全图长期全黑、固定 30/60 秒表演、锁死全部出口。 | [SL-006..007, TECH-004] |
| VERIFY LATER | 当前 build 下的能见度、玩家是否看懂事故、79 重叠、灯门 owner 仲裁、安全出口。 | [SL-007, SL-012, TECH-003] |
| RUNTIME BLOCKER | 事件自身灯光 lease、故障 Provider、恢复点 presentation 与其他 owner 仲裁均未实现/核验。 | [R08, SL-007, SL-012] |

### Situation / Deployment Reason / Scope

Site-02 一处局部设施支路短时失去照明。无新队伍进场；所有现有阵营仍有自己的战斗、逃生或撤离选择。Incident 若无人响应，在有限窗口结束后自然复原或结束为未恢复状态；不是通过自动成功结算来拖住全局。

**Primary Mission：**让现有玩家感知并选择是否处理一处有界照明事故。
**Secondary Mission：**在不封死出口、不覆盖 079 的前提下减少受影响区域或缩短影响。
**Out of Scope：**全服强制维修、模拟通用电网、修改 Generator/079 目标、阻止 Round End、创造一支维修队。

**Expected Gameplay Duration：**SHORT；事故生命周期与可选响应窗口均 TBD，不设置超时强制玩家参与。**Complexity Budget：**LIGHT，一个局部环境变化、一个可选恢复点和一个有界结束状态。**Spectator Value：**没有专属刷新队伍或 Spectator 目标；不预约玩家，观察者保持原版旁观，不因 Incident 延长其等待。

### Player Brief / Information Flow

事故开始时，受影响走廊出现局部明暗变化，并发一次短警报，指出受影响的大区与可选恢复方向。它不公布完整路线/敌人坐标。接近恢复点后，玩家看见明确的事件标记和“可操作/资源冲突/已结束”状态；如果现有客户端反馈无法清楚表示这些状态，则不启动该版本 Incident。

SCP、Chaos、GOI 可以用暗区改变伏击和移动路线；Foundation 可选择回应；普通幸存者可绕行、使用自身照明或继续原目标。无人响应也不产生惩罚，不强迫所有阵营转向同一对象。

### Gameplay Flow（分支取决于玩家行为）

1. **Onset：**仅对一个可安全修改的局部灯光组产生短时降光/熄灯；相邻安全区域保持可读，不使全设施长期纯黑。事故广播一次，Shared HUD 提供可选恢复方向。
2. **选择：**玩家可绕行、借暗处行动、等待局部故障自然消退，或前往一个事件专属恢复交互点。该点是 PLUGIN REPRESENTATION，不称作原版发电机/控制台。
3. **接近恢复点：**玩家确认当前资源状态。如果 SCP-079 或其他 owner 正控制这组灯/门，事件按 fail-safe 规则让出该资源或不开始；具体仲裁尚待 Runtime。
4. **恢复动作：**一名玩家在可见、单一交互点执行短操作，持续时间 TBD；其他人可掩护，也可不参与。对手可以占据入口、阻断操作或趁暗绕行。没有三个地点的打卡链。
5. **成功分支：**事件确认自己拥有的局部照明影响已解除后，显示“本地事故已处理”；不会改写其他 owner 灯光、079 能力或任何 Generator 状态。
6. **无人响应/失败分支：**在有界 Incident 生命周期结束时，报告“事故自然结束/未恢复”，释放且只释放 Event-owned 状态。它不计作玩家成功，也不强迫下一阶段。若事件设定的是持续性物理损坏而非短时故障，则不能自然复原；该场景没有 Provider，故不启动本样板。

### Player Actions / Counterplay / Anti-Stall

玩家观察明暗与一次警报，自行选择到一个恢复点做短操作、保护操作员、绕行或不响应。SCP 可以利用阴影埋伏，敌对玩家可以控制访问路线，Foundation 也可利用亮区保护撤离；不要求每个阵营各有任务。反制不只是杀死“维修者”，但当前主动争夺目标仍需真人试玩验证。

**Stall Risk：MEDIUM。** 恢复点不可达、资源冲突、没人响应、唯一出口可能变暗时都不延长事件；若安全出口无法保证，根本不应用该局部区域。Natural expiry 不是成功。事件永不阻塞原版 Round End。

### Success / Failure / Post-Event State

成功：恢复点的动作让该事故自有灯光状态停止作用，实际视野变化可观察。
失败/无人响应：若前置 Provider 明确该事故为可自然恢复的瞬态故障，事故按其有界生命周期结束并记录未恢复；若前置是持续故障，不能假装灯自动修好，本 Sample 必须取消或结为设施故障未解除。
资源清理只在正式 owner 仲裁允许时释放自身 lease；不能覆盖 079 或其他插件的新状态。灯光变化不改原版赢家、出口状态、核弹或 Generator。

### Anchors / Runtime / Scores

NATIVE SL FACT：Room、Door、Lights、079 原生 blackout/door control、玩家手电和路线。[SL-005..007] Generator 仅是 079 containment chain，绝非通用电源恢复。[SL-006] 一个事件交互点和本事故状态属于 PLUGIN REPRESENTATION。**Lore / Identity Basis：**N/A；这是系统环境 Incident，不归属 MTF/GOI 使命。**Primary Gameplay Verb：**Restore。**Secondary Verbs：**Observe、Route。**Signature Mechanic：**玩家可选择响应的局部照明事故，局部影响能被观察、改变或有界结束。**Difference From Similar Events：**不以 WorldEffect Cleanse、证据调查或刷新单位清扫为目标。

Runtime Blockers：事故 Fact Provider；区域选择；受影响灯组可访问性；79/其他 owner 资源仲裁；安全出口检查；一次性视觉标记；有限 lifecycle 与诚实的成功/自然结束/失败结果。均未实现。

Scores（修订后暂定）：SL Fit 3/5；Gameplay Value 3/5；Novelty 2/5；Mission Identity Strength 3/5（系统事件身份，非单位身份）；SL Integration Strength 3/5。Lore Fit = N/A；Research Confidence = LOW（玩家资料旧且正反冲突）；对 Generator 语义的置信度 HIGH。[SL-006..007, COMM-006..008, TECH-003..004]

### Research Question → Design Response

| Q | Phase 4 状态 | Design Response |
|---|---|---|
| Q1 黑暗体验支持还是反对 | CONFLICTING EVIDENCE | 区域化、短时、保留亮区；不把任一玩家意见当共识。 [COMM-006..008] |
| Q2 Generator 是否可作普通电力修复 | PARTIALLY ANSWERED | 文案完全移除 Generator 修电；原版功能只作 079 收容。 [SL-006] |
| Q3 恢复流程是否赶得上/地图公平 | PARTIALLY ANSWERED | 持续时间与恢复窗 TBD；按当前地图和对象逐图走测。 [SL-005..006] |
| Q4 提示如何可懂而不强迫全服 | INSUFFICIENT EVIDENCE | 只给 affected zone 和可选方向，需玩家理解测试。 |
| Q5 如何与 079 灯门功能共存 | PARTIALLY ANSWERED | 原生能力与事件共享资源；运行时让出/拒绝启动，具体仲裁未决。 [SL-007, TECH-003] |
| Q6 怎样保持安全出口 | PARTIALLY ANSWERED | 永不意图锁死所有出口；仍需地图/door API 实测。 [SL-012] |
| Q7 自然结束会不会被误认为自动成功 | INSUFFICIENT EVIDENCE | 成功、自然到期、未恢复三种文案分开；需 live readability test。 |
| Q8 没有专属小队的 System Event 是否可选 | PARTIALLY ANSWERED | 不预约 Spectator，响应可选；玩家接受度仍未知。 [COMM-001, COMM-004..005] |

### Acceptance 与 Research Gate

| 检查 | 状态 | 说明 |
|---|---|---|
| 5–10 Minute Visualization Test | PASS | 可复述发现局部事故、选择响应/绕行、短操作或不响应与结案。 |
| Player Action Clarity | PARTIAL | 玩家动作明确，但恢复点尚是未来 Plugin Representation。 |
| Counterplay | PASS | 阻断访问、利用暗处和改道。 |
| Information Flow | PASS | 局部报警与近点状态逐步揭示，非全知 waypoint。 |
| World Impact | PASS | 实际局部视野改变；失败/自然结束不谎报修复。 |
| Mission Identity | PASS | 环境 Incident，不伪装刷新小队或全服主任务。 |
| SL Anchor | PARTIAL | 真实 Lights/079/路线为基础，事件恢复对象需要插件表现。 |
| Anti-Stall | PASS | 无人参与有限结束，不阻塞 Round End；持续损坏场景不启动。 |
| Difference From Similar Events | PASS | 无携带物、污染清除或侦查许可流程。 |
| Research Integration | PASS | Q1–Q8 直接映射，低置信度保持。 |

**Research Gate：PARTIAL。**Generator 语义明确修正，但用户体验、地图安全、Door/Light owner 与 Panel API 尚未验证。

---

## 7. Post-Research Cross-Sample Review

### 五张事件的身份与流程

- **基础最稳：**E11。其循环直接依赖原生房间、门、路线和战斗，但社区证据仍不支持“额外任务越多越好”。
- **最需重做：**Nu-7 CBRN；当前 Sample 的主目标、身份差异和世界结果都未通过验证。UIU 也被项目授权 premise 阻塞。
- **最贴近自然回合：**E11。Blackout 也可作为环境 Incident 插入，但恢复点和照明仲裁依赖未来插件能力。
- **E11 任务化边界：**保留一个短 Brief 和一条局部响应方向；接应是可选项，不用连续 Checklist、固定顺序或强制站点。
- **Beta-7 与 Nu-7 CBRN：**有设计方向差别但边界仍 PARTIAL。Beta-7 改变污染房间；Nu-7 候选要承担多区武装设施控制。Nu-7 当前流程未成立，不能说已分开或证明值得并存。
- **UIU Generic Gunmen：**PARTIAL。有限授权和“核验后才决定是否保全”是设计差异，但组织专属性和事实 Provider 不足；其证物藏匿/易手是最明显的拖局风险，虽可结为未证实。
- **Blackout：**应保持可忽略、有界的环境 Incident，而不是全服主 Objective；不要求全服修设施，也不把 Generator 当电站。仍可能因灯光冲突而无法安全运行。
- **流程重复：**E11 有路线清扫；Beta-7 有短危害操作；Nu-7 候选是区域争夺但未通过；UIU 是证据改变决定；Blackout 是环境 incident。没有统一三阶段模板。Interaction/短操作仍共用，不能以此代替事件差异。
- **插件对象依赖：**UIU 最高（授权包、记录/目标身份和 custody）；Blackout 次之（事故 Provider、恢复点、灯组 lease）；Beta-7 复用现有 M07 WorldEffect，但感知和交互仍需补齐。
- **拖局风险：**UIU 目标丢失最需要可结束的回退；Blackout 有界结束降低风险；Nu-7 没有完整流程，因此风险尚不能评级。
- **原生机制使用：**E11 最多；Beta-7 使用 M07 已有 WorldEffect；UIU 的记录/授权是人工表示；Nu-7 缺充分支事实，故不能借自然 SL 锚点掩盖玩法缺失。

### Post-Research Gameplay Pattern Matrix

| Sample | Primary Verb | Combat | Investigation | Cleanse | Transport | Area Control | Facility Interaction | Information Discovery | Hold | Escape | Custom Object Dependency | Counterplay | World Impact | Optionality |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| E11 | Sweep | 高 | 低 | 无 | 无 | 局部路线 | 原生门/电梯 | 低到中 | 短时观察 | 可选 | 低 | 重占路线/切断队伍 | 路线与人员移动 | Objective 可选，原版战斗继续 |
| Beta-7 | Cleanse | 中 | 中 | 核心 | 无 | 房间入口 | 房间与操作点 | 高 | 短、可中断 | 可撤 | 低；提示/交互需插件 | WorldEffect 实际清除 | 攻击打断/占道 | 只对 active hazard 启动 |
| Nu-7 CBRN | Secure 候选 | 未定 | 低 | 非核心 | 移除 | 多区候选 | 门/区域 | 未定 | 未定 | 候选 | 未定 | 候选路权 | 未定 | Sample 未通过 |
| UIU | Investigate | 低 | 核心 | 无 | 证物步行交接 | 低 | 房间/物件检查 | 核心 | 无 | 交付 | 高 | 夺物/封路/拒绝授权 | 物件和证据状态 | 限权、可撤 |
| Blackout | Restore | 可选 | 低 | 无 | 无 | 局部 | 灯光/一个自定义恢复点 | 中 | 单次短操作 | 保持路线 | 中 | 占恢复点/利用暗处 | 局部灯光状态 | 无人响应也结束 |

**相对 Phase 2 的重复变化：**删掉了 Beta-7 的清零僵尸终点、Nu-7 的污染罐搬运身份和 UIU 的三终端计数；保留的共用动作是开门、短互动和携带实际目标，它们服务不同结果。Nu-7 仍是主要未解重复风险，不能算已解决。

---

## 8. Phase 4 40 个 Research Question → Design Response 汇总

状态沿用 Dossier，不重新解释为全体玩家共识。各行 Q 号指向相应 Dossier 中的原问题文本。

### FOUNDATION_E11_SWEEP

| Q | 状态 | 设计响应 |
|---|---|---|
| Q1 | CONFLICTING EVIDENCE | 目标 optional，短 Brief，不强制任务化。 |
| Q2 | PARTIALLY ANSWERED | 一个大区提示；安排陌生读者复述。 |
| Q3 | INSUFFICIENT EVIDENCE | 不冻结路径和两人战术；地图走测。 |
| Q4 | PARTIALLY ANSWERED | 接应自愿、拒绝可结案；测拒绝/撤出行为。 |
| Q5 | PARTIALLY ANSWERED | D-Class 排除 Sample，正式处理口径仍由项目定。 |
| Q6 | PARTIALLY ANSWERED | 事件结果与原版赢家/波次分离。 |
| Q7 | PARTIALLY ANSWERED | last-known 区域与无线电，不做实时追踪。 |
| Q8 | PARTIALLY ANSWERED | E11 遇专业危害避让并报告，不顶替 Beta-7。 |

### FOUNDATION_BETA7_BIO

| Q | 状态 | 设计响应 |
|---|---|---|
| Q1 | ANSWERED | 保留原版角色威胁与 M07 环境污染为两种事实。 |
| Q2 | PARTIALLY ANSWERED | 45 秒不是保证；到场复核 active 状态，实服测时。 |
| Q3 | PARTIALLY ANSWERED | 采用短、可中断 Cleanse 提案，长度 TBD，不声称已验证。 |
| Q4 | PARTIALLY ANSWERED | 无污染不启动完整 Beta-7；049/049-2-only 归普通响应。 |
| Q5 | PARTIALLY ANSWERED | 只报受影响房间，不泄露 049 精确位置。 |
| Q6 | PARTIALLY ANSWERED | 不建第二套感染/清洁系统，复用 M07 contract。 |
| Q7 | ANSWERED | 不需要全图 049-2 清零才算环境处置。 |
| Q8 | PARTIALLY ANSWERED | Beta-7 局部 Cleanse；Nu-7 只有设施级候选，尚未证明。 |

### FOUNDATION_NU7_CBRN

| Q | 状态 | 设计响应 |
|---|---|---|
| Q1 | PARTIALLY ANSWERED | Nu-7 Parent 有依据，独立小队回收流程不等于来源任务。 |
| Q2 | PARTIALLY ANSWERED | 用多区武装控制作为待验证差异，不靠装备。 |
| Q3 | INSUFFICIENT EVIDENCE | 删除两人搬运假设；人数 TBD，需对抗试玩。 |
| Q4 | PARTIALLY ANSWERED | 不指定房间路线，真实地图和可达目标是门槛。 |
| Q5 | PARTIALLY ANSWERED | 当前移除载荷；未来要有 object tracking/recovery Provider。 |
| Q6 | INSUFFICIENT EVIDENCE | 未找到同类服务器先例，不作为好坏结论。 |
| Q7 | PARTIALLY ANSWERED | 不以 45 秒充当主任务倒计时；时序仍需实服测。 |
| Q8 | INSUFFICIENT EVIDENCE | 不定频率；作为项目的保留/稀有/合并决策。 |

### GOI_UIU_INVESTIGATION

| Q | 状态 | 设计响应 |
|---|---|---|
| Q1 | PARTIALLY ANSWERED | 案件调查可作为改编，Site-02 授权须明示。 |
| Q2 | INSUFFICIENT EVIDENCE | 不把没有服务器先例写成已验证设计。 |
| Q3 | INSUFFICIENT EVIDENCE | 两段短材料 + 每段改变行动；仍需读者测试。 |
| Q4 | PARTIALLY ANSWERED | 匹配/不匹配改变是否保全目标；授权未由外部代决。 |
| Q5 | PARTIALLY ANSWERED | 只有具名案件限权，不给全站搜查权。 |
| Q6 | PARTIALLY ANSWERED | 丢失可结案未证实；serial/回收仍待 Provider。 |
| Q7 | INSUFFICIENT EVIDENCE | 不处罚拒绝合作者；后续需项目决定合法权限边界。 |
| Q8 | INSUFFICIENT EVIDENCE | 事件随原版 Round End 中止；Tutorial lifecycle 仍 Runtime blocker。 |

### CHAIN_FACILITY_BLACKOUT

| Q | 状态 | 设计响应 |
|---|---|---|
| Q1 | CONFLICTING EVIDENCE | 选择局部、短时、保留亮区，不赌全黑对玩家一定好。 |
| Q2 | PARTIALLY ANSWERED | 删除 Generator 修电语义。 |
| Q3 | PARTIALLY ANSWERED | 不给恢复窗和阶段时长定值；地图走测。 |
| Q4 | INSUFFICIENT EVIDENCE | 提示只给局部区域/可选方向，需玩家理解验证。 |
| Q5 | PARTIALLY ANSWERED | 079 可控灯/门；Runtime 决定 owner 仲裁。 |
| Q6 | PARTIALLY ANSWERED | 不锁死所有出口，但需 API/地图实测。 |
| Q7 | INSUFFICIENT EVIDENCE | 自然结束、修复、未恢复三种结果明确区分。 |
| Q8 | PARTIALLY ANSWERED | 响应可选，不占 Spectator、不阻塞 Round End。 |

---

## 9. Runtime Blockers、Live Validation 与 Project Decisions

### PENDING RUNTIME

- M07 WorldEffect 玩家可见危险状态、到场 eligibility、Cleanse 交互与结果映射。
- M05 Source、普通/专业资格、AND tags、替代条件和事件 cost 的正式接线；Sample 不实现 AnyOf。
- EventInstance-scoped ParticipantLease、实际人数/Minimum、退出和死亡生命周期；不能侵占 M02 Primary Wave。
- UIU 的单案授权 Provider、记录与目标 item identity、serial/custody/交接、不同 Relation 与 Tutorial role/Round End/装备清理契约。
- Blackout 事故 Fact Provider、恢复点呈现、Area/light lease、SCP-079 与其他插件的 door/light owner 仲裁。
- Nu-7 如重新概念化，需要有真实任务对象/入口/人员通行状态与规模 Provider；当前没有可实现的目标契约。
- 所有事件仍须遵守 Shared HUD owner、原版 Round End、Event Resource Ownership 与 cleanup/rollback。

### PENDING LIVE VALIDATION

- E11：不同地图入口和路线、2 人小队安全、Brief 信息量、自愿接应。
- Beta-7：到达污染房间时间分布、45 秒配置下任务是否存在、污染是否能被现场玩家辨识、短 Cleanse 时长/打断体验。
- Nu-7：最低有效小队数、多区控制是否区别于 E11、目标是否可恢复、不拖局；先决定是否值得进行试玩。
- UIU：玩家是否理解两条记录、是否接受有限邀请 premise、证据丢失后未证实分支是否清楚。
- Blackout：14.2.7 实际地图可见度/亮区、079 同时存在时的体验、出口安全、事件状态是否可读。
- 五张均须陌生读者复述和真实服试玩；Phase 4 外部帖子不能代替本项目用户验证。

### PENDING PROJECT DECISION

- 是否接受 UIU 的 Site-02 单案联合邀请 Project Adaptation；谁是授权者/接收者，是否允许对单一具名目标保全。
- E11 正式卡中 D-Class 的处置、救援或排除策略。
- Nu-7 CBRN 独立 Sample 是保留、重概念为 Rare、共享 Parent framework、合并或移除候选。
- BIO 事件的普通/Professional Source、标签组合、事件目标资格与正式胜负边界。
- 是否批准局部 Blackout incident、其自然恢复设定及其与 079 的优先级原则。
- 所有事件目标是否可选、是否仅影响 Event Outcome；正式卡的 Director/胜负声明如何同步，须另行决策。

## 10. Sample Status 与下一步

| Sample | Gameplay Design Status | Research Gate | 当前裁决 |
|---|---|---|---|
| FOUNDATION_E11_SWEEP | GAMEPLAY COMPLETE / RESEARCH REVIEWED | PARTIAL | 有限、可选的局部响应；待读者/地图验证。 |
| FOUNDATION_BETA7_BIO | GAMEPLAY COMPLETE / RESEARCH REVIEWED | PARTIAL | 环境危害才形成完整 Beta-7 任务；到场与提示待验证。 |
| FOUNDATION_NU7_CBRN | RECONCEPT REQUIRED | FAIL | 当前设计验证失败；不得进入 Runtime Spec。 |
| GOI_UIU_INVESTIGATION | DESIGN BLOCKED / RESEARCH REVIEWED | PARTIAL | 先由项目决定单案授权 premise，再补事实 Provider。 |
| CHAIN_FACILITY_BLACKOUT | GAMEPLAY COMPLETE / RESEARCH REVIEWED | PARTIAL | 有界局部 Incident；灯门资源仲裁待完成。 |

没有 Sample 被标记 RUNTIME SPEC READY 或 PRODUCTION READY。

## 11. 所有 PARTIAL / FAIL / Blocked 项

**FAIL：**
- Nu-7 CBRN 当前概念的 Visualization、Player Action Clarity、World Impact、Mission Identity、Difference from similar event。
- Nu-7 CBRN 的 Research Gate。
- Nu-7 CBRN 作为独立 CBRN Profile 的当前资格与两人搬运循环。

**PARTIAL：**
- Beta-7 Information Flow（玩家可读 Presentation 未验证）。
- Nu-7 Counterplay、Information Flow、SL Anchor、Anti-Stall 及边界。
- UIU Visualization、Player Action Clarity、World Impact、Mission Identity、SL Anchor、Difference from Similar Events。
- Blackout Player Action Clarity、SL Anchor；事件恢复交互仍是 Plugin Requirement。
- 五张的 Research Gate 均未通过；E11、Beta-7、UIU、Blackout 为 PARTIAL。

**DESIGN BLOCKED：**
- UIU：未获得项目对 Site-02 一次性联合调查 premise 的决定，且案件授权/接收 Provider 与 Tutorial Runtime contract 缺失。

**RECONCEPT REQUIRED：**
- FOUNDATION_NU7_CBRN。现有样本流程未证明独立玩法价值。

**PENDING LIVE VALIDATION：**
- E11 路线与接应、Beta-7 到场/提示/Cleanse、Nu-7 有效规模及目标、UIU 可读性、Blackout 可见度/79共存/出口；以及全部样板的陌生读者复述。

**PENDING PROJECT DECISION：**
- UIU 单案授权；E11 D-Class 关系；Nu-7 CBRN 是否保留；BIO Source/AND 资格；Blackout incident premise/owner 优先原则；正式 Event Outcome 与原版胜负的边界。
