# Five Gameplay Design Samples / 五张完整玩法样板

本文件只展开五张既有事件的 Gameplay Design，用于验证 [设计规则](EVENT_GAMEPLAY_DESIGN.md) 与 [Mission Identity](MISSION_IDENTITY.md)。原始事件卡、人数、装备和 Director Header 仍保留在 [EVENT_DESIGN](EVENT_DESIGN.md)，本文件不替换它们。

**共同标记：DESIGN SAMPLE · RESEARCH REQUIRED · NOT FINAL · NOT PRODUCTION READY。** Research Status = NOT RESEARCHED。下文 PASS 是文档内部验收，不是陌生读者盲测、社区认可或实服验证。所有时间目标、交互方式和评分都是待验证的设计提案。

后续外部研究须按 [EVENT_RESEARCH_PROTOCOL](EVENT_RESEARCH_PROTOCOL.md) 执行；当前所有 Research Evidence 仍为 NOT RESEARCHED。

## 0. 阅读与能力边界

先读每张的 Gameplay Design，最后读 Runtime Mapping。玩法可以提出未来需求，但不把需求写成当前实现。

- CURRENTLY AVAILABLE：原版角色、房间、门、物品、逃脱、发电机等实体，以及当前上游快照、M07 WorldEffect 查询/Cleanse、Shared HUD 基础能力。实体存在不代表已具备本样板的任务交互。
- PLUGIN REQUIREMENT / PENDING RUNTIME DESIGN：Event Pack 的参与者预约、交互目标、目标物追踪、关系、共享 Badge、设施资源仲裁和阶段执行。统一遵守 [Event Pack contract](EVENT_PACK_DEVELOPMENT.md)，不另造 M07 技能、SSS 或污染系统。
- 四张小队样板消费原卡 E–A 的 2–6 人设计及未来 M05 的实际解析计划；Minimum/AllowDownscale 仍 Pending。缺人不能由 executor 抢原版波次成员。成员死亡回普通 Spectator，无事件复活。事件刷新不计为 M02 Primary Wave。
- 目标信息使用本实例 Shared HUD owner，队友报告可用无线电。CASSIE 只负责公共粗略警报，词库仍待服务器验证；广播失败不阻塞核心任务。身份/阵营不得借 staff/server Rank 表示。
- 实际 Round End、LOW_POPULATION_SUSPENDED 或插件停止优先终止事件；本文件不设计 Round End 阻塞或原版赢家改写。UIU 的 Tutorial 承载尤其不能假定会延长回合。
- 世界结果必须来自实际发生的事情。清理只释放本实例资源；不复活死者、不回收已正常逃脱人员、不撤销原版发电机收容、不恢复他人的门灯状态，不伪造 D-LRC/BIO/FDI 结果。
- M07 049 污染默认约 45 秒（服端可配置）；不人为续时，不把门当传播开关，不声称毒雾会自行扩散到别的房间。污染可在 owner 死亡后保留至到期。自然到期与 Cleanse 分别报告。
- 两张 BIO 样板的净化交互是未来共用 Objective 输入：靠近已确认的污染房间入口，在合法操作点保持任务键；移动离开、开火、死亡或目标失效中断。键位、距离、是否要求双手空闲和短交互时长 TBD，不复用 M07 主动技能槽。操作权限仅给本次已预约且仍有效的危害处置队员，不把同阵营所有人自动变成净化员。不是“使用原版急救包就能净化”。

### 事实引用与样板分类

污染时长依据 [RoleVariantConfig](../RoleVariants/RoleVariantConfig.cs)，净化范围与结果依据 [WorldEffectService](../RoleVariants/WorldEffects/WorldEffectService.cs) / [CleanseRequest](../RoleVariants/WorldEffects/CleanseRequest.cs)。这些源码引用只确认当前能力边界，不证明本样板 executor 已存在。

| 样板 | Event Type / 当前展开 | Similarity Tags | Design Review Verdict |
|---|---|---|---|
| E11 | SpawnOnly/Objective；展开可选 Objective | Combat, Escort, Facility | PENDING |
| Beta-7 | Objective | Cleanse, Combat, Facility | PENDING |
| Nu-7 CBRN | SpawnOnly/Objective；展开 CBRN Objective | Transport, Escort, Facility, Recovery | PENDING |
| UIU | Objective | Investigate, Information, Recovery, Escape | PENDING |
| Blackout | Chain/System | SystemControl, Facility, Escape | PENDING |

### 样板相对原卡提出的变化

| 样板 | 提案差异；未修改原卡 |
|---|---|
| E11 | 从无边界扫图细化成有限通路清扫/人员接应；原卡 D 级处理与救援文字的冲突仍需关系设计决定 |
| Beta-7 | 增加可感知污染处置；把环境结果与角色威胁分开，不再用全图最后一个 049-2 作为唯一结束门槛 |
| Nu-7 CBRN | 提议以武装危害区通路控制和撤出为主、净化为辅；不沿用原卡“处理全部目标 OR 单人撤离”的宽松判胜 |
| UIU | 用线索改变下一步行动和证据交付替代三个终端打卡；不依据一次击杀或 Badge 自动宣布犯罪 |
| Blackout | 提议玩家响应决定是否升级；发电机与区域恢复的关联是插件表示，不是原版电网功能 |

这些变化需要 Research Gate 与后续设计决定，不自动成为 M05 资格、原卡胜负或生产配置。

## 1. FOUNDATION_E11_SWEEP — 标准响应基准

### Current Design Diagnosis

原卡已有地表入口、普通战斗装备、SCP/敌对武装清扫与幸存者接应。缺少首次路线选择、队员分工、信息更新和清扫终点；“处理 SCP”容易变成追杀全图最后一人。SpawnOnly 与可选 Objective 的结束边界不清楚，D 级人员处理与救援描述也存在口径冲突。本样板展开可选 Objective，不增加专业能力。

### Event Overview / Situation

设施里的 SCP 和敌对武装已切断一条通向出入口的主要通路，附近基金会人员无法安全通过。问题是普通收容失效后的区域失控，而非一种新异常。不响应时，幸存者继续被困，随后进入设施的增援也缺少可用通路。

### Deployment Reason / Mission Doctrine

这就是 E11 的标准任务：进入设施、确认战况、清出可通行路线、接应人员。无需净化、证据鉴别或异常专用装置。

- Priority：先建立可靠进入/返回路径，再清扫造成阻断的实际威胁。
- Avoid：把整队拆散追逐远处 SCP，或擅自接手专业危害。
- Escalate When：当前路线无法通过，改走第二条已确认路线并报告原因。
- Withdraw When：接应任务已结束；留下仍能作战的队员按正常基金会角色继续行动。

**Primary Mission：** 恢复指定出入口通路的基本通行能力。**Secondary Mission：** 接应沿线幸存基金会人员；压制沿线 SCP/敌对武装。**Out of Scope：** 全图零 SCP、净化污染、裁决人员罪责、专用异常收容。

### Player Brief / Initial Knowledge / Unknown Information

玩家刷新时看到：“进入设施，确认通往出口的受阻通路，接应沿线人员。最后报告来自 EZ 边界，路线情况未确认。”知道入口、集结点、最后报告区域；不知道敌人准确位置、仍有多少幸存者、备用路是否可走。不提供全图 SCP 坐标。

### Information Flow

公共广播仅通知 E11 已进入。进入 EZ 后，先遣队通过开门、观察、听声与无线电核实房间和路口。HUD 只记录本队确认的通路/接应状态与报告时间；旧情报标为“未重新确认”。幸存者通过无线电或见面告知位置，插件不凭空生成全知救援名单。

### Spawn and Entry / Expected Gameplay Duration

按原卡 MTF_SURFACE 入场，用现有钥匙卡与电梯进设施。选择出入口附近一段包含两处相邻路口的有限响应范围，具体地图配置 Pending。MEDIUM，目标 3–6 分钟；人数较少时只处理一条路径，不能要求两人同时守多个区域。

### Gameplay Flow

1. **Deployment：** 小队在入口集结，持卡者带队通过电梯。首分钟明确当前响应范围与返回点，一名队员观察后方，其他人跟随。未能进入就报告入口阻断，不假定瞬移越门。
2. **Information Acquisition：** 到达首个路口后先观察可见门后与走廊。一侧有实际 SCP/交火，另一侧尚未确认；队长依据队友所见选择清扫或绕行。玩家需要开真实门、听声、询问幸存者，而非等待任务扫描条。
3. **First Interaction：** 先遣队开门推进，火力队员保护路口。发现人员后，把撤出方向告诉对方，接应组实际陪同穿过危险路段。救援是走出通路，不是靠近即自动传送。
4. **Opposition / State Change：** SCP 冲击前队或敌方从后方重新关门、设伏时，小队决定回头接人还是继续压制。未确认的路径不会因地图进度自动变安全；被重新夺回的路口需要重新通过。
5. **Final Objective：** 接应人员到达约定集结点；具有原版逃脱能力的角色是否逃脱仍由原版决定。无可接应人员时，只完成通路确认和威胁压制，不虚构被救人数。
6. **Resolution：** 能通行且本次接受接应的人员已经到达集结点，结束这段有限任务。若发现污染等专业危害，报告“通路受专业危害阻断”，保护可撤人员并结束为部分完成；专业队资格仍由 M05 决定。

### Player Actions

持卡开门、乘电梯、观察路口、交火、无线电报告、走在幸存者前后护送、确认人员实际到达。没有站点读条或新增能力。幸存者可拒绝同行；不把全队成败绑在一个拒绝撤离者身上。D 级人员是否可被本事件接应，须先冻结原卡关系口径；此样板不授予按角色直接处决的权限。

### Opposition / Counterplay / Escalation / Branches

沿线 SCP 与敌对武装可以封住实际通路、切断前后队联系、关闭合法门、诱使队伍离开接应人员，迫使 E11 换路线；普通玩家也可绕开交火继续逃生。升级来自通路被再次切断或人员伤亡，不是后台刷一波新敌人。分支为直接清扫、改道接应、专业危害阻断后的有限撤出。E11 不承担整个服务器的任务进度。

### Success Outcome / Failure Outcome / Post-Event State

成功：真实人员离开危险通路，基金会建立了一条当时可用的进出路径。失败：队伍全灭、入口始终不可达或响应预算结束时路线仍阻断；未救人员与威胁仍按原回合运行，无额外惩罚。部分完成分别记录通路与接应结果。结束后存活队员继续正常基金会行动，门不永久锁定为友方控制，敌方仍可夺路。

### Signature Mechanic / Gameplay Verbs / Difference From Similar Events

Signature Mechanic：有限通路清扫与实际人员接应的标准协同，不依赖专属系统。Primary Gameplay Verb = Sweep；Secondary = Secure、Escort。E11 的价值是可靠处理普通通路战况；Beta-7 处理污染本身，Nu-7 CBRN 为危害区撤出任务建立武装通路。发现专业危害后 E11 报告并避让，不获得替代专家的净化权限。

### SL Anchors / Lore / Identity Basis

NATIVE SL FACT：原版 MTF、SCP、门、电梯、钥匙卡、无线电、人员与 Escape。PLUGIN REPRESENTATION：有限响应范围与任务摘要。CUSTOM FICTION：无新增异常。仓库身份依据见 E11 Identity Card；人数、路线任务与分工为 Project Adaptation。Lore Fit = NOT RESEARCHED；Repository Alignment = PROVISIONAL。

### Stall Risk / Possible Stall Cases / Anti-Stall

Stall Risk = LOW。最后一只 SCP 躲藏：不要求全图击杀；人员不配合：记录拒绝接应，撤出其他人；门锁死：尝试已确认备用路径，没有路径则任务失败/部分完成；队伍全灭：立即结束目标追踪。有限任务时间到不是自动成功。

### Spectator Value / Complexity Budget

按原卡 2–6 人重新入场，不额外预约全服观察者。死亡后回普通等待序列，不保证下一次刷新。与 Primary Wave 的预约竞争必须由公共契约解决。Complexity Budget = LIGHT（Spawn）/ STANDARD（本样板 Objective）；不需要每次 E11 都附带任务。

### Research Questions

1. 社区是否更接受有限通路任务，还是认为 E11 应完全自由行动？
2. 玩家能否在首分钟理解“接应通路”而不需要精确坐标？
3. 哪些地图路口适合两人小队，哪些会把任务变成必死冲门？
4. 护送自愿玩家的失败率与拒绝同行率如何？
5. 原卡 D 级处置/救援口径应怎样与服务器规则一致？
6. 标准响应任务是否干扰原版 MTF 的胜利目标与节奏？
7. 类似服务器如何让队员汇报真实情况而非自动雷达？
8. E11 在专业危害前退出是否让玩家觉得任务被强制剥夺？

### Runtime Mapping

CURRENTLY AVAILABLE：原版角色/入口/门/物品/逃脱状态、Shared HUD；上游人员事实不等于已有幸存者求助 Provider。PLUGIN REQUIREMENT / PENDING RUNTIME DESIGN：公共 Spawn/Participant、有限任务区域、队伍确认/自愿接应记录、HUD producer。无新增伤害加成、无 M07 profile attach、无专业污染操作。Cleanup 按公共 owner 契约。

### Scores / Design Status

SL Fit 5；Gameplay Value 4；Novelty 2；Mission Identity Strength 4；SL Integration Strength 5。原生动作充分，但标准清扫本身不追求稀有机制。Research Status = NOT RESEARCHED；Design Status = RESEARCH REQUIRED；NOT PRODUCTION READY。

### Sample Acceptance Tests

| 检查 | 结果 | 依据/风险 |
|---|---|---|
| 5–10 Minute Visualization Test | PASS | 可复述进入、选路、接应、撤出；实际目标时长更短 |
| Player Action Clarity | PASS | 门、电梯、观察、交火、步行接应 |
| Counterplay | PASS | 敌方断路与重新夺路，不限于击杀 |
| Information Flow | PASS | 最后报告区域 → 玩家现场确认 |
| World Impact | PASS | 实际通路与人员位置改变 |
| Mission Identity | PASS | 普通响应，专业危害明确让位 |
| SL Anchor | PASS | 不生成新异常 |
| Anti-Stall | PASS | 有限区域，不追全图最后一人 |
| Difference From Similar Event | PASS | 与净化/武装撤出区分；D 级关系仍为 RISK |

## 2. FOUNDATION_BETA7_BIO — 生物危害响应

### Current Design Diagnosis

原卡以 049、049-2 数量与处置结果为主体，已注明 WorldEffect/Cleanse，但胜利仍是 049 收容且全图没有 049-2。缺少污染房间的具体操作、owner 死亡后的处置、污染自然消退分支；容易成为专业名字包装的 SCP 清扫。本样板提出环境/角色双线结果，不把旧胜负直接当生产配置。

### Event Overview / Situation

049 及其衍生威胁已让一段设施通路无法正常使用，当前可能存在会实际伤害进入者的污染房间。生物危害队需要判断“房间危险”与“感染角色危险”分别来自哪里；杀掉 049 不保证现存污染立刻消失。不处理时，人员仍遭受现存污染与 049-2 袭击，但不会凭空发生未实现的传染扩散。

### Deployment Reason / Mission Doctrine

**Why Not E11?** E11 能压制 049-2，却不能代替对环境危害的识别与净化。**Why Beta-7 Instead of Nu-7 CBRN?** 此处主要缺口是危害处置，不是武装争夺中把人员和货物送穿整片设施。

- Priority：区分污染与角色威胁，先消除实际阻碍人员通行的危害。
- Avoid：为追杀远处 049-2 放弃当前危害处置。
- Escalate When：049 再次在响应区施加污染，或净化位置被压制。
- Withdraw When：本区处置完成；无法进入时报告危害仍在，撤出存活队员。

**Primary Mission：** 消除指定响应区内可处置的生物环境危害。**Secondary Mission：** 压制本区 049/049-2；重新开放人员通路。**Out of Scope：** 全设施军事实控、货物护送、治愈并还原 049-2、自动判定 BIO 已解除。

### Player Brief / Initial Knowledge / Unknown Information

“BIO 响应：报告区域存在 049 衍生威胁。确认房间污染状态，再处理通路威胁。击杀源头不等于完成净化。”出生知道报告区域与入口，不知道污染是否还有效、具体受影响房间或 049 是否已死亡。

### Information Flow

沿报告路线到达门口后，发现房间的公开危害提示，HUD 显示经确认的污染类型、是否可净化和剩余时间。视觉变色可作辅助手段，不把它当唯一识别方式。角色威胁通过观察/队友报告更新；环境列表来自现存 WorldEffect，不把原生 SCP 数量转成污染百分比。

### Spawn and Entry / Expected Gameplay Duration

沿原卡 MTF_SURFACE 路线进入，响应范围为一处危害房间及相邻通路。MEDIUM，目标 3–6 分钟，包括接近与战斗；单次净化是短交互，时长 TBD，不能把 45 秒危害包装成一分钟固定站点。

### Gameplay Flow

1. **Deployment / Approach：** 队伍先到报告区域外围，至少一人观察入口、一人确认危害。首分钟可以在赶路，但必须知道下一处应核实的区域。
2. **Assessment：** 在门口确认是否有有效污染。污染已到期则显示“自然消退”，立即转入角色威胁处理；049 已死亡但污染仍在，则保留环境任务。没有污染、只有大量 049-2 时进入角色压制分支，不生成新毒雾凑任务。
3. **First Interaction：** 有污染且可净化时，一人到安全可操作点按住任务键，队友守门/走廊，必要时先压制逼近的 049-2。操作员离开、开火、死亡都会中断，其他队员可重新接手；不消耗一件虚构万能药。
4. **Opposition / State Change：** 049-2 冲击门口可逼操作员放弃净化；049 可以利用原有能力与冷却再制造危害。完成交互时重新确认当前污染：成功净化后，该效果的伤害与视觉被清理；恰好到期则显示自然消退，不算本队净化功绩。
5. **Role Threat：** 环境安全后，小队沿本区通路压制仍活动的 049-2，并对本区 049 进行原版战斗。这里的“收容”指真实威胁被解除，不是任务按钮把 SCP 转 Spectator。049 已离开范围时记录源头未控制，不逼队员全图追踪。
6. **Resolution：** 分别报告“环境已净化/自然消退/仍危险”和“本区角色威胁已解除/仍活动”。完整本地响应要求通路可用且本区威胁得到控制；源头在区外仍活动只能报告本地处置完成、战略威胁未解决，交还上游评估。

### Player Actions

在真实房间门口识别危害提示、走到操作点、保持任务键完成短净化、掩护操作员、对逼近的 049-2 开火、确认通路可走。不要求搬罐到三个站点。角色-only 分支只有侦察和压制，因此专业辨识度较弱，属于 RISK，不能假装依旧完成了 Cleanse。

### Opposition / Counterplay / Escalation / Branches

049/049-2 可占门口、迫使操作员移动、绕到掩护者后方或离开处置区诱使队伍分散。其他敌对武装能封路，关系仍按原卡与正式关系契约，不自动扩大允许伤害对象。升级来自真实新的污染实例和攻击；新实例仍遵守原有 duration/cooldown，无任务专属无限污染。分支：环境+角色、纯环境（owner 已死）、纯角色、自然消退、当前不可净化的效果转为避让/报告。

### Success Outcome / Failure Outcome / Post-Event State

成功实际消除匹配危害，人员可在该效果不再伤害的房间通过；角色线成功减少真实敌对威胁。失败保留尚未结束的污染和活动角色，不额外扩散到邻室。任务方全灭或时间到结束本实例追踪，现存污染由其原 owner 正常到期；不能在 Event cleanup 时顺手全清污染。存活队员回普通基金会行动。

### Signature Mechanic / Gameplay Verbs / Difference From Similar Events

Signature Mechanic：识别环境与角色两个独立威胁，并通过净化改变房间可用性。Primary Gameplay Verb = Cleanse；Secondary = Contain、Secure。E11 不做环境处置；Nu-7 CBRN 可以净化瓶颈，但主要目的是把人/货送出武装危害区。没有污染时，本卡与 E11 的边界仍需后续调整资格，不能用更强装备补身份。

### SL Anchors / Lore / Identity Basis

NATIVE SL FACT：049、049-2、房间、门、真实伤害、原版战斗。PLUGIN REPRESENTATION：当前 M07 污染，以及未来的任务净化操作/状态提示。CUSTOM FICTION：不新增传播模型。仓库 Beta-7 身份支持专业危害处置；具体队员操作与任务范围为 Project Adaptation。Lore Fit = NOT RESEARCHED；Repository Alignment = PROVISIONAL。

### Stall Risk / Possible Stall Cases / Anti-Stall

Stall Risk = MEDIUM。污染在赶路时消失：转角色分支/报告危害自然消退，不重建污染；效果不可净化：避让并报告；最后一只 049-2 躲到区外：不作为本地任务卡死条件；操作员死亡：换人接手；49 全死但污染在：仍按真实剩余时间处置；全队死亡：任务结束，效果不因 Event 结束改变生命周期。

### Spectator Value / Complexity Budget

原卡 2–6 人，至少覆盖确认/操作与掩护，两人档位不设置第三个必需岗位。复杂交互不能延长观察者预约直到“最后一只僵尸”死亡。死亡回普通 Spectator。Complexity Budget = STANDARD。

### Research Questions

1. 玩家是否能理解“击杀源头”和“净化房间”不是一回事？
2. 45 秒污染是否通常在队伍赶到前消失，净化任务还有多少实际机会？
3. 短净化交互需要多久才能有反制而不沦为站点？
4. 没有污染时，Beta-7 是否仍值得作为专业响应出现？
5. 污染提示应该提供哪些信息，是否会泄露 SCP 的隐蔽位置？
6. 类似服务器如何做可见、可反制的 BIO 净化，而不造第二套感染条？
7. 玩家是否接受本地处置结果，而不是全图 049-2 清零？
8. 仓库 Beta-7 与 Nu-7 CBRN 的职责边界是否符合原著及服务器先例？

### Runtime Mapping

CURRENTLY AVAILABLE：049/049-2 快照、IWorldEffectService 查询、CleanseRequest/Result、Shared HUD。净化完成时按 RoundId、房间 scope、typed tags 请求，检查 IsCleanseable；当前 tag 匹配是任一位交集，不是所有 tags 的 AND。请求可能清除同房间多个匹配效果，结果只报告实际 CleansedInstanceIds；不假装能指定一个 instance 精确移除。NoMatchingEffect 不算成功。

PLUGIN REQUIREMENT / PENDING RUNTIME DESIGN：危害发现提示、任务操作点/输入、中断判定、本地角色威胁事实及双线结果。Event Pack 不调用 WorldEffect 的全局 BeginRound/Tick/EndRound，也不延长 M07 污染。Professional Source、角色-only资格与 AnyOf 仍交设计/M05 门禁处理。

### Scores / Design Status

SL Fit 4；Gameplay Value 4；Novelty 4；Mission Identity Strength 5；SL Integration Strength 4。现有危害提供专业核心，但净化操作未实现，角色-only分支身份下降。Research Status = NOT RESEARCHED；Design Status = RESEARCH REQUIRED；NOT PRODUCTION READY。

### Sample Acceptance Tests

| 检查 | 结果 | 依据/风险 |
|---|---|---|
| 5–10 Minute Visualization Test | PASS | 接近、判别、掩护净化、压制、双线报告 |
| Player Action Clarity | PASS | 一人短交互，队友守实际通路 |
| Counterplay | PASS | 冲击入口/迫使移动可中断 |
| Information Flow | PASS | 粗区域 → 门口确认 → 环境/角色结果 |
| World Impact | PASS | 清除真实危害，不只广播 |
| Mission Identity | PASS | 环境线专业明确；角色-only为 RISK |
| SL Anchor | PASS | 基于真实角色与现存污染 |
| Anti-Stall | PASS | 到期/全灭/出区目标均有出口 |
| Difference From Similar Event | PASS | 与通路清扫、武装撤出不同；45秒机会窗待研究 |

## 3. FOUNDATION_NU7_CBRN — 武装危害区撤出

### Current Design Diagnosis

原卡已有大规模危害响应、污染目标搬运、携带者死亡掉落与地表报告，但 CBRN 可选协议和 SpawnOnly 混合，判胜的“全部处理 OR 单人撤离”与正文流程不一致。数量阈值不足以解释为什么不用 Beta-7。此样板把 Nu-7 Parent 的设施级武装行动落实到通路和撤出，不只是增加武器重量。

### Event Overview / Situation

生物威胁与敌对武装交错占据一段撤出路线，内侧存在需要带出的一件封存样本与可能被困的人员。单独净化一间房无法保证货物和人员穿过电梯/路口。若无人建立撤出通路，样本继续留在争夺区，人员无法安全离开。

### Deployment Reason / Mission Doctrine

**Why Not E11?** 普通扫路不足以同时维持危害区进入、装载与撤出。**Why Nu-7 CBRN Instead of Beta-7?** 主要任务是武装环境中的通路控制与撤出；净化只是绕不开瓶颈时的手段。没有武装争夺/撤出需求、只有污染房间时不应由此样板升级 Nu-7。

- Priority：围绕实际撤出目标建立通路，让载荷穿过危害区。
- Avoid：为全区清零 SCP 放弃运输与接应。
- Escalate When：撤出路被夺回、携带者阵亡或关键通路出现新污染。
- Withdraw When：载荷与已接受接应的人员到达地表；无法完成时撤出余员并报告损失。

**Primary Mission：** 建立并使用武装危害区撤出通路。**Secondary Mission：** 搬运样本；接应人员；净化必要瓶颈。**Out of Scope：** 全图生物清零、完成所有污染净化、无关 GOI 追杀。Primary Verb 提议从 Phase 1 Profile 的 Cleanse 调整为 Secure，是待研究的任务边界提案，不修改身份矩阵。

### Player Brief / Initial Knowledge / Unknown Information

“危害区撤出：抵达报告房间，带出封存样本，接应沿途愿意同行的人员。净化仅服务于通路，不追击无关目标。”知道大致目标房间、进入路线与地表交接点；不知道谁控制两个瓶颈、污染是否仍在、样本是否被移走。

### Information Flow

先遣队报告第一个路口与电梯能否通过，再确认目标房间。样本只在实际发现后显示物品标识与最后确认区域，不显示敌方持有者实时 GPS。路线失守与掉落可由队友报告；长期失联后给粗区域提示属于未来防藏匿机制，不是全知雷达。

### Spawn and Entry / Expected Gameplay Duration

原卡 MTF_SURFACE 进入。任务范围限于目标房间、两处通路瓶颈及地表交接区；地图安全点待配置验证。LONG，目标 6–9 分钟。两人档位需要串行推进/共同带货，不要求一人留守永远不动；若无法缩减为一条可走路线，不能启动该 Objective slice。

### Gameplay Flow

1. **Deployment / Recon：** 首分钟进入设施并确认最外侧瓶颈。选直达但危险的路线或较长的备用路线。队伍要看真实门锁、敌人和污染剩余时间，不靠后台“区域控制百分比”。
2. **Approach / Area Control：** 先遣与掩护协同通过路口，一部分在较安全的下一房间观察返程。面对短时污染，可以等它真实到期、绕行或执行同一短净化操作；不创造永久毒雾证明专业身份。
3. **Load：** 在目标房间发现一件明确标识的封存样本 Pickup。玩家实际拾起占用背包格的物品，队友保护房间出入口。样本是争夺载荷，不是提供能力的个人技能；底层 ItemType/可见标识 Pending，不拿 SCP-244 的原生寒冷效果冒充安全净化剂。
4. **Transport / Conflict：** 携带者与队友沿已确认路线走向电梯。敌方可在载荷经过后重新夺回前一瓶颈，迫使队伍选择反攻、改道或放弃部分接应。载荷不能因“房间已清扫”自动传到地表。
5. **Recovery / Escalation：** 携带者死亡后样本作为实际 Pickup 留在现场，其他队员可捡回；敌方同样可抢走。人员接应是自愿跟随，不远程强制角色/传送。路线失守时优先把已带出的对象送出去，不把目标换成全图歼灭。
6. **Final Objective / Resolution：** 至少一名事件队员将样本带到地表交接区并交付；已确认愿意同行的人员分别记录实际撤出/死亡/失散。完整结果要求载荷成功且既定接应任务结案；单人空手逃离只算余员撤出，不算完成任务。

### Player Actions

开门、侦察、掩护、电梯行进、背包拾取/丢下/交接样本、掉落抢救、必要时短净化、地表交付。样本须能在地面辨认、在物品栏识别，不假定当前 API 已支持任意新模型。任何原生允许拾取者都能抢走/搬运，最终任务交付只接受本实例有效队员；满背包须自己腾格，禁止自动删除普通物品。对普通原生逃脱点不做替代；地表交付也不自动给整个小队转阵营。

### Opposition / Counterplay / Escalation / Branches

敌对 GOI 可夺样本、封电梯入口、绕过守点队员截返回路；SCP 利用受污染房间逼队员换路。携带者可交给更健康队友，但没有事件专属负重 Buff。分支：短路线净化突破、长路线绕行、载荷夺回、人员优先撤出后的不完整任务。无人被困时明确不设虚构人数要求；样本不存在或安全生成点不可取得则启动失败，不能边走边生成任意新目标。

### Success Outcome / Failure Outcome / Post-Event State

成功改变真实样本归属，并使已接应人员脱离危险区；049 可以仍在活动，不要求全污染清空。失败时货物仍被敌方控制、被困者未能撤出或队伍全灭，分别记录实际结果；不附加核爆。结束后的普通人员、逃脱与伤亡保持原版结果。任务样本是事件生成的表示物，交付后收走本实例样本；取消时按预先声明的 owner 政策收回表示物，保留丢失/争夺事实，不删除同类普通物品。

### Signature Mechanic / Gameplay Verbs / Difference From Similar Events

Signature Mechanic：载荷经过武装危害通路时的移动控制，守区只是为了实际撤出。Primary Gameplay Verb = Secure；Secondary = Transport、Escort、Cleanse。与 Beta-7 的核心差别是可以完成任务而不清除全部污染，但必须把东西送出去；枪械/甲不是身份来源。

### SL Anchors / Lore / Identity Basis

NATIVE SL FACT：门、电梯、真实战斗、Pickup/背包、人员、Surface。PLUGIN REPRESENTATION：样本身份、交付与区域/载荷事实；复用 M07 污染。CUSTOM FICTION：封存样本的任务来历需有前置实例或正式 Provider，不能从 BIO 自动推断。Nu-7 Parent 与 CBRN Profile 为仓库依据，通路撤出流程为 Project Adaptation。Lore Fit = NOT RESEARCHED；Repository Alignment = PROVISIONAL。

### Stall Risk / Possible Stall Cases / Anti-Stall

Stall Risk = MEDIUM。样本被恶意藏匿：失联阈值后披露最后确认粗区域，具体追踪能力 Pending；物品进入不可达点/销毁：失败，不自动复制；携带者死：普通掉落换人；人员拒绝走：结案为拒绝接应；两条路径都断：撤出余员并记录失败；任务方全灭：立即结案，不留无限区域控制。时间预算到不强制传送成功。

### Spectator Value / Complexity Budget

原卡 2–6 人承担侦察、掩护与运输，可动态换岗；不要为分工额外索取超过 M05 计划的观察者。两人时身份边界最脆弱，应在 Research 后决定是否允许 Objective 缩减，当前不修改 Minimum。Complexity Budget = COMPLEX；无专属复活、货币或主动技能。

### Research Questions

1. Nu-7 CBRN 的设施级撤出使命是否符合仓库以外的原著资料？
2. 玩家能否仅靠操作区别本任务与 Beta-7，而不是看武器颜色？
3. 两人任务是否退化为普通搬物，是否应该只运行 Spawn slice？
4. 实际地图哪些通路允许可争夺但不过度折返的撤出？
5. 拾取物争夺如何避免藏在地图夹缝或故意销毁拖局？
6. 服务器已有危害区运输玩法，哪些信息提示有效？
7. 45 秒污染在较长运输任务中是否只剩偶发背景？
8. 怎样选择专业任务频率，不让 Nu-7 稀释普通 E11 的作用？

### Runtime Mapping

CURRENTLY AVAILABLE：房间/门、电梯、Pickup/背包、角色/伤亡、WorldEffect 查询和 Cleanse、Shared HUD。PLUGIN REQUIREMENT / PENDING RUNTIME DESIGN：目标来历 Provider 或前置 Event、样本 serial/可见身份、交付、掉落所有权、防藏匿、接应结案与通路任务事实。正式污染操作复用 Beta-7 的共用交互与公开 Cleanse，禁止第二套毒雾。装备/原卡 Source/AnyOf/Minimum 不由本样板冻结。

### Scores / Design Status

SL Fit 4；Gameplay Value 4；Novelty 3；Mission Identity Strength 4；SL Integration Strength 3。武装撤出有独立结果，但样本来历/身份和两人规模仍缺证据。Research Status = NOT RESEARCHED；Design Status = RESEARCH REQUIRED；NOT PRODUCTION READY。

### Sample Acceptance Tests

| 检查 | 结果 | 依据/风险 |
|---|---|---|
| 5–10 Minute Visualization Test | PASS | 推进、装载、返程被截、回收、交付 |
| Player Action Clarity | PASS | 实际拾取运输，换岗与路线选择 |
| Counterplay | PASS | 夺货/截路/移动目标 |
| Information Flow | PASS | 报告区域 → 勘路 → 确认载荷 |
| World Impact | PASS | 载荷归属与人员撤出 |
| Mission Identity | PASS | 区域控制为撤出服务；低人数为 RISK |
| SL Anchor | PASS | 原生通路/战斗/物品，样本表示明确 Pending |
| Anti-Stall | PASS | 丢失/不可达/全灭均可失败结案 |
| Difference From Similar Event | PASS | 和 Beta-7 目标不同，部署资格边界仍为 PARTIAL |

## 4. Beta-7 vs NU-7 CBRN Gameplay Boundary

| 维度 | Beta-7 | Nu-7 CBRN |
|---|---|---|
| Deployment Situation | 局部危害处置缺口 | 武装危害区存在撤出/载荷任务 |
| Primary Mission | 消除本区环境危害 | 建立并使用撤出通路 |
| Typical Scale | 一个危害房间及相邻通路 | 目标房间、瓶颈与地表之间 |
| Primary Verb | Cleanse | Secure |
| Relationship to Contamination | 危害本身是主要对象 | 危害是通路约束，可净化/避让/等到期 |
| Relationship to 049 / 049-2 | 分别处理环境与本地源头威胁 | 压制阻挡撤出的威胁，不追求清零 |
| Relationship to hostile GOI | 阻挡处置的敌方，非默认主目标 | 争夺载荷/线路的直接对手 |
| Area Control | 保护短净化操作 | 随载荷移动的进入与返程控制 |
| Equipment Role | 支持危害操作和近距离掩护 | 支持突破/运输，不靠数值证明身份 |
| Signature Mechanic | 改变房间危害状态 | 危害环境下的载荷撤出 |
| Success Meaning | 环境安全与本区威胁结果 | 真实载荷交付和人员结案 |
| Why Not The Other Unit | 没有跨危害区运输/武装任务需求 | 清掉一个污染房间仍无法完成撤出 |

**Boundary Verdict：PARTIAL。** 玩家流程和成功意义已有明确差别；但当前原卡资格主要依赖角色数量/危机，尚无“武装撤出需求”事实来源，小人数 Nu-7 也容易退化为 Beta-7 带货。Design Intent 是让 Director 依据任务性质而非单纯更高 L 值区分候选；本轮不设计或实现 M05 新算法。污染与角色数量相同不构成任意升级 Nu-7 的理由。

## 5. GOI_UIU_INVESTIGATION — 证据改变行动

### Current Design Diagnosis

原卡已要求证据/执法而非纯枪战，但表格仍是五个 EZ 终端、做三个 30 秒交互后撤离。终端内容不影响判断，违法目标 Provider 缺失，击杀触发可处决 Badge 的说法也不能证明犯罪。缺乏证据争夺、可信来源和信息分支。本样板以一件真实物品的转移调查替代打卡，不设计全服司法模拟。

### Event Overview / Situation

一次有记录的异常物转移，其批准记录和现场去向尚未核对。UIU 要确认是合法转移还是未经许可带离，并保全能解释结果的证据。无人调查时，争议物品继续流动，各阵营只能依据不完整消息行动；不是因为“刷了 UIU”就宣布某玩家有罪。

### Deployment Reason / Mission Doctrine

UIU 的任务是确认事实、取得可交付证据，决定下一步追索对象。普通基金会小队可以占房或杀敌，但不能用这些动作替代证据核验。

- Priority：先核对记录与物品身份，再作出行动。
- Avoid：按角色名称、一次击杀或 Badge 判罪；把所有人设为敌方。
- Escalate When：经核实的证据/目标被移动或抢走，改变追索路线。
- Withdraw When：证据已交付，或任务预算耗尽，提交不完整调查。

**Primary Mission：** 查明并保全一次指定异常物转移的证据。**Secondary Mission：** 回收未经许可转移的目标；安全交付调查材料。**Out of Scope：** 全服犯罪评分、自动处决、强制把玩家变成犯人、无证据 SCP 猎杀。

### Player Brief / Initial Knowledge / Unknown Information

“转移记录需核验。最后记录位于 EZ 某区域；确认批准与物品去向，保护证据并从 Gate A 交付。”知道案件范围和一个记录线索；不知道是否获批准、目标当前归属、谁阻碍调查。绝不出生就标全图“罪犯”。

### Information Flow

信息分三类：记录中声称的事实、现场观察、已经匹配验证的事实。第一条记录指向一个具体房间/物品编号；第二次核对决定是合法交接还是追索未授权物品，路线因此不同。HUD 用短句解释“为什么下一步去那里”，无线电分享发现；不能读到的内容不提前显示。

### Spawn and Entry / Expected Gameplay Duration

原卡 Tutorial 小队从 GATE_A_SURFACE 入场，2–6 人。MEDIUM，目标 5–8 分钟。参加者与普通玩家的中立/自卫规则须先落实正式关系契约；不能以 Tutorial 原生 Team 代替。原版提前结束回合时中止调查，不阻塞 Round End。

### Gameplay Flow

1. **Deployment：** 首分钟进入已报告的 EZ 区域，HUD 说明记录来源尚未核验。小队分为现场观察与材料携带，人数少时合并；不创建三个独立终端目标。
2. **First Evidence：** 在报告房间发现可拾取的转移记录。拾起后可查看所载物品编号、预期交接房间和批准记录位置。记录是插件标识的原版 Pickup 表示物；模型/ItemType Pending，但必须能在地上辨认、掉落与争夺。
3. **Verification：** 到对应批准记录位置，在房间中合法可达的 Workstation 旁读取本案文件。Workstation 是可识别位置，不声称原版存有转移数据库。读取是一次明确任务交互，不是 30 秒站点；是否需要持有记录和短查看时长 TBD。文件内容来自预先定义的本案权威事实，不临场伪造玩家行为史。
4. **Branch / State Change：** 若编号与批准一致，下一步确认目标确实完成合法交接，保留记录即可；不没收合法物品。若不匹配，沿最后确认去向寻找该序列物品，请求交付/现场回收。证据矛盾时结论是“未证实”，不能随机生成罪犯。
5. **Opposition / Recovery：** 敌方可抢走物品或记录、改变其所在地、封住文件房间；UIU 因缺材料改变路线，或选择带现有证据撤出。玩家口头谎报可用记录匹配来反驳，不新增复杂假证小游戏。拒绝交付只记录阻碍，不自动授权处决中立玩家。
6. **Final Objective：** 带核实记录到 Gate A 交付。合法分支提交批准与交接事实；未授权分支交付证据和实际回收物，若物品丢失则提交仅证据的部分调查。下一步链式行动需要 M05 正式重新资格验证，此样板不保证自动刷出后继小队。

### Player Actions

拾取记录、查看简明文字、找到记录所指的真实房间、在 Workstation 旁核对编号、询问/观察持有者、捡回掉落物、把材料走送到 Gate A、交付。材料持有者死亡后掉落，队友可接手；目标被偷会改变去向。原生拘束/投降仅在实际服务器允许时可用，不是任务必需，更不假定有不可反抗的逮捕接口。

### Opposition / Counterplay / Escalation / Branches

敌对武装可夺材料、藏/带走实际目标、拒绝房间访问、利用信息差诱导走错路。中立玩家可以展示合法交接材料或拒绝配合，并承担信息不完整的后果；没有插件凭空裁定其阵营。升级是材料移位、目标离开、证据丢失，不是增加第三第四个终端。分支为合法转移、未授权转移、证据矛盾/不足、仅材料撤出。

### Success Outcome / Failure Outcome / Post-Event State

成功保全可核实的信息，并按分支改变真实目标物归属或确认合法交接。不是只有任务完成字幕。失败保留目标目前的实际去向，证据可能被敌方带走；不自动处罚某位玩家。普通玩家可以继续原回合，UIU 不强迫全服参加调查。存活 UIU 的事件身份/关系保留到正式撤出或死亡的明示边界，不在完成播报时提前清成无身份 Tutorial；该释放边界仍 Pending。

### Signature Mechanic / Gameplay Verbs / Difference From Similar Events

Signature Mechanic：证据核验改变“回收目标”还是“确认合法交接”的下一步行动。Primary Gameplay Verb = Investigate；Secondary = Identify、Recover、Extract。与普通武装回收的差别是不能先认定回收正当，战斗不能代替事实。

**Generic Gunmen Test：NO（设计层）。** 替换成普通敌对枪手后，核验、克制与合法交接分支不再成立。实服中玩家若只把物品抢走，仍可能退化；任务授权/关系和信息理解属于 RISK，不宣称已解决服务器执法能力。

### SL Anchors / Lore / Identity Basis

NATIVE SL FACT：EZ 房间、门、Pickup、背包、Workstation 位置、真实物品移动、Surface。PLUGIN REPRESENTATION：一案记录、批准事实、物品序列关联与交付。CUSTOM FICTION：本案背景必须声明为 Event-derived 案件或具名 Provider，不声称原生全历史日志。仓库 UIU 执法/调查身份可作依据；文件内容与核验方式为 Project Adaptation。Lore Fit = NOT RESEARCHED；Repository Alignment = PROVISIONAL。

### Stall Risk / Possible Stall Cases / Anti-Stall

Stall Risk = MEDIUM。材料被藏/销毁：提交不足结论或追索最后确认区域，不自动补齐证据；持有者死亡：按掉落处理；授权记录不可访问：不得定罪，撤出并报告；玩家拒绝合作：可以结案为未完成，不强行无限等待；Tutorial 导致原版 Round End：中止并记录。任务预算到不自动判合法或非法。

### Spectator Value / Complexity Budget

原卡 2–6 人，携带/观察/掩护不要求一人一岗。物品丢失不得延长观察者预约或反复补刷调查员。死亡回普通 Spectator，无链式自动复活。Complexity Budget = STANDARD；不引入司法系统、货币或自定义个人技能。

### Research Questions

1. UIU 的仓库调查定位与正式原著职责有多少重叠？
2. 社区/服务器是否有证据改变下一步行动的成熟先例？
3. 玩家是否愿意读两条短记录，怎样避免阅读拖慢 SL 战斗节奏？
4. 合法与未授权分支是否提供真实选择，而非只是不同字幕？
5. 中立关系如何避免 UIU 以调查名义抢普通玩家装备？
6. 实际目标物如何既可争夺又不被恶意藏匿拖局？
7. 对目标不交付的玩家，哪些服务器规则允许干预而不假造罪责？
8. Tutorial 提前 Round End 与撤出后的身份释放，类似服务器怎样处理？

### Runtime Mapping

CURRENTLY AVAILABLE：Pickup/物品移动、房间、Workstation 实体、Shared HUD。PLUGIN REQUIREMENT / PENDING RUNTIME DESIGN：本案批准与来源 Provider、记录显示/身份、序列追踪与交接事实、读取交互（本案内容只向有效调查队员披露，记录实物仍可争夺）、证据分支、合法授权与事件关系、Tutorial 结束边界。当前没有可假定存在的全回合转移数据库；不得由击杀/CustomInfo 创建犯罪事实。共享 Badge 仍 Pending，Rank 不变。

### Scores / Design Status

SL Fit 3；Gameplay Value 4；Novelty 4；Mission Identity Strength 4；SL Integration Strength 3。真实物品争夺支撑流程，但证据内容和批准来源仍是插件需求；本轮不是 Lore 核验。Research Status = NOT RESEARCHED；Design Status = RESEARCH REQUIRED；NOT PRODUCTION READY。

### Sample Acceptance Tests

| 检查 | 结果 | 依据/风险 |
|---|---|---|
| 5–10 Minute Visualization Test | PASS | 取线索、核验、改变路线、追索/确认、交付 |
| Player Action Clarity | PASS | 拾取、阅读、房间核对与交付 |
| Counterplay | PASS | 夺证据/移目标/阻访问 |
| Information Flow | PASS | 每条信息改变判断，不是打卡计数 |
| World Impact | PASS | 实物归属及可核实信息改变 |
| Mission Identity | PASS | 不先判罪；授权规则为 RISK |
| SL Anchor | PASS | 原生物品/房间支撑，文件系统明确 Pending |
| Anti-Stall | PASS | 可结案为不足，不强制补证成功 |
| Difference From Similar Event | PASS | 判断合法性决定是否回收，而非默认抢物 |

## 6. CHAIN_FACILITY_BLACKOUT — 玩家响应决定升级

### Current Design Diagnosis

原卡没有刷新小队，已有灯光/门/发电机与链式恢复，但具体流程为三个 30 秒阶段。玩家如何发现、操作何物、干预何时生效不明确，“修发电机”还可能误写原版 079 收容为供电。本样板以可阻止升级的区域故障展开，不把三个定时灯光演出视为完整玩法。

### Event Overview / Situation

一次有来源的设施故障先让 HCZ 的一片通路失去照明；若未建立恢复条件，故障会干扰边界门与相邻 EZ 通路。玩家从环境变化发现问题，选择争夺恢复入口、借暗处行动或撤离。没有专属小队，原回合各阵营仍有自己的目标。

### Deployment Reason / Mission Doctrine

N/A：不部署组织。系统事件的职责是给现有玩家一个可感知、可响应的设施问题，而非派人打另一套任务。

- Priority：公布受影响区域与一个可用恢复路径，让正常行动仍可继续。
- Avoid：全图无预告黑屏、永久关死唯一出口、重置原版发电机进度。
- Escalate When：当前窗口内未建立恢复条件，或原生允许的中断导致恢复失败。
- Withdraw When：恢复完成、进入有限疏散分支或真实 Round End。

**Primary Mission：** 对现有玩家提供可恢复的区域黑障。**Secondary Mission：** 保持可理解的撤离选择。**Out of Scope：** 创造新阵营、要求全服参与、改写 079 胜负/核弹规则、自动强制结束回合。

### Player Brief / Initial Knowledge / Unknown Information

首个受影响区域的 HUD/公共警报：“HCZ 某通路照明故障。已标识恢复入口，尚未建立恢复条件。”玩家知道受影响区域与大致恢复方向，不知道敌人是否控制入口、下一处是否会被波及。局部房间灯光与门旁提示证明问题存在，不只有后台故障值。

### Information Flow

先看到房间熄灯并收到区域警告；走近恢复入口才获知对应对象与当前条件。HUD 区分“尚未启动、原生计时中、中断、恢复完成”，不是所有人得到每扇门坐标。升级时说明未成功的条件以及新增影响区域；普通逃生者得到可用撤出方向，而非被强制接下维修任务。

### Spawn and Entry / Expected Gameplay Duration

Population = None；不刷新、不预约任何玩家。MEDIUM，目标 2–6 分钟，受原生发电机完成时间约束而非改其数值。设计样板只在可关联的原生发电机仍存在、可用且不与其他实例冲突时成立；无恢复对象不能启动此 slice，不能现场虚构电力终端。

### Gameplay Flow

1. **Onset：** 获准前置实例或正式 SYS 条件进入事件后，只让一片 HCZ 通路失去本事件照明。玩家可以继续战斗/逃生，手电和路线记忆仍有价值。区域 HUD 指明故障方向与一个恢复入口。
2. **Discovery / First Interaction：** 持有合适权限的玩家到达关联发电机，按原版动作开柜并启动。队友可护门，独行者可先开柜再决定风险；没有免费解锁、万能维修键或专属工程能力。
3. **Opposition / Decision：** 敌方可以合法中断正在进行的原生发电机流程、封住附近通路或夺钥匙卡。其他玩家可选择趁黑通过另一条路线，不必参与恢复。原生计时完成前若窗口将结束，任务提示说明是否来得及，不靠猜。
4. **First Resolution：** 原生完成事实满足关联恢复条件，提前释放本事件区域灯光 lease，后续升级取消。发电机本来属于 079 收容系统；与区域恢复的关联是 PLUGIN REPRESENTATION，不能说它原生给灯供电。所有 079 收容后果继续生效。
5. **Escalation：** 未满足条件时，故障影响扩展到相邻 EZ 边界，少量预先声明的门出现临时干扰。仍保留出口，不把全部门锁死。玩家在新通路风险下选择继续夺恢复入口，或沿仍可走的路线撤出；不是再去按第二、第三个按钮。
6. **Late Recovery：** 玩家完成同一有效原生流程后，先释放本实例对关键通路的干扰，再释放其余灯光状态。若另有原生 079 黑暗或别的 owner，显示“本次故障解除，仍有外部干扰”，不冒充真实灯已亮。
7. **Final Branch / Resolution：** 最终预算内仍未恢复，发布可行撤出路线与故障未解除结论。短疏散窗口后释放本实例有限门灯状态，结案为未恢复，不算自动成功。后继疏散事件需正式 Chain/M05 接口，未实现时只有警告/正常撤离，不擅自启动核弹或净化。

### Player Actions

观察熄灯/区域提示、选择恢复或利用黑暗、拿原有卡开原生发电机柜、启动/保护原生倒计时、依法中断敌方流程、关真实门、绕路、步行撤出。窗口应足够覆盖所选原生流程与到达时间，具体预算 TBD；若这在地图上无法成立，任务 slice 失败，不通过修改原生时间补救。

### Opposition / Counterplay / Escalation / Branches

Foundation 可恢复或保撤出通路；Chaos/敌对 GOI 可占入口、偷卡或趁暗转移目标；SCP 可利用视野不足设伏，079 仅使用实际可用的原生干预；普通幸存者可以绕行、使用手电，或有权限时帮助启动。没有任何阵营因为“事件要求”必须交战。分支由恢复是否实际完成决定，而非固定 30/30/30 演出。未参与的玩家继续原版目标。

### Success Outcome / Failure Outcome / Post-Event State

成功取消本次后续升级，释放本事件对房间/门的实际干扰；原生发电机的收容效果保留。失败实际经历更广的通路干扰与撤出压力，随后受限 lease 到期结束，不追加惩罚黑障或强制核爆。正常角色/胜负保持，设施仍可受其他来源影响；不把有限故障结案写成全局 FacilityState.Normal/Evacuation 已实现。

### Signature Mechanic / Gameplay Verbs / Difference From Similar Events

Signature Mechanic：恢复动作能阻止黑障升级，各阵营围绕同一设施状态做不同选择。Primary Gameplay Verb = Restore；Secondary = Secure、Evacuate。没有额外队员或目标物，区别于刷新支援/净化/调查；计时只给响应窗口，不自行决定所有阶段都演完。

### SL Anchors / Lore / Identity Basis

NATIVE SL FACT：房间照明、门、原生发电机、钥匙卡、079 收容、手电/逃离路线。PLUGIN REPRESENTATION：故障区域、发电机恢复关联与有界升级。CUSTOM FICTION：供能故障原因来自前置 Event/正式 Provider，不从一次发电机中断推断新现实异常。单位 Lore Fit = N/A（无单位）；Research Evidence 仍 NOT RESEARCHED。Repository Alignment = PROVISIONAL。

### Stall Risk / Possible Stall Cases / Anti-Stall

Stall Risk = MEDIUM。发电机已被他人完成：启动前重验证并选择合法可用对象，否则不启动；中途原生完成：正常满足关联条件，不重置；对象销毁/地图不支持：进入有限失败释放；队伍全灭：没有专属队伍，剩余玩家仍可回应，但预算不无限续时；只剩无卡玩家：撤出仍可行，不免费发卡；别的 owner 占资源：启动拒绝/释放自身状态。失败退出不是恢复成功。

### Spectator Value / Complexity Budget

无直接 Spectator 入场价值，不延迟或改变原版波次。事件不能为了等维修玩家而阻止回合结束。Complexity Budget = STANDARD（区域恢复）/ COMPLEX（受控升级）；不要求全图多区域大演出才能有辨识度。

### Research Questions

1. 社区在黑障玩法中最反感的是持续时间、视野还是门控失灵？
2. 用原生 079 发电机承载恢复条件会不会让玩家误解原版机制？
3. 原生流程长度与实际地图跑图距离是否适合响应窗口？
4. 哪些灯光提示能让人知道方向，而不强制所有玩家修同一目标？
5. 类似服务器如何避免故障与 079 黑暗相互覆盖、不可读？
6. 门干扰怎样保留逃生路线，又给敌方非击杀反制？
7. 恢复失败后自然有限释放，会不会被理解成“等一下自动成功”？
8. 没有专属小队的 System Event 如何展示贡献，而不形成全服强制任务？

### Runtime Mapping

CURRENTLY AVAILABLE：原生发电机/门/房间与玩家动作、Shared HUD。PLUGIN REQUIREMENT / PENDING RUNTIME DESIGN：原生完成/中断事实到任务阶段的适配、恢复关联、兼容原生 079 的 Room light/door resource arbitration、有界扩散、可行撤出方向、Chain outcome handoff。原生 Generator 不是安全供电 API，具体观察事件与实际灯门写入须验证。Population None、AnyOf 和前置 Provider 仍 Pending；无新碰撞/门维修/电网系统。

### Scores / Design Status

SL Fit 4；Gameplay Value 4；Novelty 4；Mission Identity Strength 4（指 System 事件身份，不是 MTF 身份）；SL Integration Strength 4。设施对象原生，但供能关联和仲裁必须显式实现/验证。Research Status = NOT RESEARCHED；Design Status = RESEARCH REQUIRED；NOT PRODUCTION READY。

### Sample Acceptance Tests

| 检查 | 结果 | 依据/风险 |
|---|---|---|
| 5–10 Minute Visualization Test | PASS | 发现 → 抢恢复入口/利用黑暗 → 成功停升级或撤出 |
| Player Action Clarity | PASS | 使用原生发电机，不抽象修电力值 |
| Counterplay | PASS | 中断原生流程/夺卡/封路/利用暗处 |
| Information Flow | PASS | 区域告警 → 对象发现 → 恢复/扩散原因 |
| World Impact | PASS | 真实门灯干扰与通路选择 |
| Mission Identity | PASS | System 给现有玩家局势，不新增枪队 |
| SL Anchor | PASS | 发电机供能关联明确为插件表示，兼容性 RISK |
| Anti-Stall | PASS | 有限失败退出，不锁回合 |
| Difference From Similar Event | PASS | 响应改变升级，无三按钮模板 |

## 7. Gameplay Pattern Matrix

“高/中/低/无”表示流程比重，不是性能或完成度。Hold 指守位，非固定读条。所有 PvP 反制均受正式关系与权限契约约束。

| 样板 | Primary / Secondary Verbs | Combat | Investigation | Transport | Hold | Facility | Cleanse | Information | Area Control | Escape | Custom Object Dependency | Player-vs-Player Counterplay | World Impact |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| E11 | Sweep / Secure, Escort | 高 | 低 | 无 | 中 | 中 | 无 | 中 | 高 | 中 | 低 | 断路、伏击、夺路 | 人员与通路 |
| Beta-7 | Cleanse / Contain, Secure | 中 | 中 | 无 | 中 | 高 | 高 | 高 | 中 | 低 | 低（现存污染） | 冲击操作点、中断 | 房间危害与角色威胁 |
| Nu-7 CBRN | Secure / Transport, Escort, Cleanse | 高 | 低 | 高 | 中 | 高 | 中 | 中 | 高 | 高 | 中（样本） | 抢载荷、截返程 | 物品归属与撤出 |
| UIU | Investigate / Identify, Recover, Extract | 低 | 高 | 中 | 低 | 低 | 无 | 高 | 低 | 高 | 中（记录/案例） | 夺证据、移目标、阻访问 | 确实信息与物品归属 |
| Blackout | Restore / Secure, Evacuate | 可选 | 低 | 无 | 中 | 高 | 无 | 中 | 中 | 中 | 低（无新实体） | 抢入口、夺卡、中断 | 实际设施干扰 |

## 8. Cross-Sample Analysis

### 身份与流程验证

- E11 与专业队已有不同终点：有限通路与人员接应不需要净化/证据权限，也不追求每局新系统。
- Beta-7 与 Nu-7 CBRN 不再以装备区分：前者改变危害房间，后者把目标穿过危害区。边界仍 PARTIAL，缺少任务性质 Provider 和小人数实证，不能据此冻结 Director 权重。
- UIU 在设计上摆脱 Generic Gunmen：信息会决定应不应该回收，而非三个终端增加同一计数。授权真实性与中立关系是实现前置，不能用 Badge 代替。
- Blackout 没有专属参加者，但玩家的原生交互可停止升级，其他人能利用或规避；因此不只是灯光时间轴。原生发电机含义冲突必须先验证。
- 没有共同的“三点读条撤离”结构。短任务键只在污染净化复用；物品运输、证据阅读和原生发电机各有不同动作与结果。共用输入/区域/物品框架合理，不等于任务同质。

### 规则的实际作用与不足

Player Actions、Information Flow、Counterplay、World Impact、Out of Scope 和 Anti-Stall 直接暴露了原卡的流程空缺。Natural Trigger 与 Replacement Test 让“有 BIO 就刷更重小队”无法充当使命。5–10 分钟脑补检查逼迫说明首次路线、操作与结束。

仍需改进的规则：评分没有服务器证据时只能暂定；“清晰信息”还缺真实玩家理解测量；System 的 Mission Identity 分数需要与单位身份分开解释。Conceptual PASS 不能替代陌生读者复述测试、地图走测或 API 验证。本轮不修改规则文档的评分体系，只记录下一阶段议题。

### 新设计缺口与 FAIL / RISK

本轮九项/样板文档内部验收共 45 项 PASS、0 项 FAIL。没有记录真实受试者通过，以下 RISK 仍存在，RESEARCH REQUIRED 本身不是失败。

| ID | 范围 | RISK / 下一步需验证 |
|---|---|---|
| R01 | Beta-7 / Nu-7 | 45 秒污染到达前已消退，净化机会不足；不能靠改 M07 时长补身份 |
| R02 | Beta-7 | 只有角色威胁时仍像 E11；是否保留此分支/资格需研究 |
| R03 | Nu-7 | 两人通路运输可能与 Beta-7 重叠；Objective 缩减与 Minimum 未冻结 |
| R04 | BIO 两卡 | 武装撤出需求、目标来历和 Source/AnyOf 接线 Pending，不因样板完整就可注册 |
| R05 | UIU | 批准事实、材料身份与合法处置规则没有现成 Provider，不能现场发明犯罪历史 |
| R06 | UIU | Tutorial Round End/撤出身份边界，以及玩家把调查当抢装备的风险 |
| R07 | Blackout | 原生发电机属于 079 收容，关联恢复需避免误导且不能逆转原生收容 |
| R08 | Blackout | 079/其他 owner 对同一门灯的叠加与唯一出口安全；需地图与仲裁验证 |
| R09 | Nu-7 / UIU | 目标被藏/销毁的真实可恢复性、视觉标识和粗区域提示能力未确定 |
| R10 | 全部 | 本轮为作者内部脑补验收，无陌生读者/实服/社区证据 |
| R11 | E11 | 原卡 D 级“处理”与“救援”口径冲突，不以样板擅自增加处决权限 |
| R12 | 原卡对照 | Nu-7 胜负 OR/AND、BIO 资格和可选 Objective 的正式版本还需设计冻结 |

## 9. Research Handoff / Follow-up Notes

每张 8 个问题，共 40 个，Research Status 全为 NOT RESEARCHED。Research Evidence 的 SL Official Evidence、Lore Evidence、Community Evidence、Server Precedent、Known Failure Modes、Design Lessons、Confidence 全部为 NOT RESEARCHED；仓库引用是 Repository Basis，不是本轮外部证据。

后续先围绕上表问题建立研究协议，验证玩家理解、站点/跑图成本、目标争夺拖局、自然触发与单位职责，再决定这些提案是否进入原事件卡。其他 42 张事件、正式 Header/装备/人数、原著结论与 Event Pack 实现均不在本轮范围。这里没有新增正式 Event ID，也不提前给整套 47 卡 KEEP/CUT 裁决。
