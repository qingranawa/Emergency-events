# Phase 7.5 — Event Audit Quality Review

**审查基线：**本地 main，Starting HEAD 747b4ba（docs(events): audit event content and gameplay identity）。工作区起始干净；分支领先 origin/main 9 个本地提交。本报告不修改 Phase 7 原 Verdict，也不代表 Owner Approval。

**范围：**独立复核 EVENT_CONTENT_AUDIT.md 对 EVENT_DESIGN.md 47 张正式卡的结论、证据使用、分类、Research Backlog 和后续入口。Phase 4 的五张 Dossier 与样板仅用于交叉核对；其余事件没有被外部研究，本报告不新增外部资料。

**结论速览：**Phase 7 的逐卡观察整体有用，覆盖、DD-01 至 DD-06 边界和大部分原卡引用经核对成立。主要质量问题不是整体失实，而是把内容处置、开发动作和出现频率塞进同一项 Verdict；Phase 8 把设计/Runtime工作称为 Research；以及一些相似性、稀有性判断需要降为候选。当前 47 卡的 Verdict 支持度为：SUPPORTED 24、PARTIALLY SUPPORTED 21、NOT SUPPORTED 2、INSUFFICIENT EVIDENCE 0。建议重分类仅两项：FOUNDATION_QRT、FOUNDATION_ZETA9_MOLE_RATS；不因此删除 Event ID 或单位。

## 1. 质量审查方法

逐卡对照原卡的条件、动作、目标、结果与 Phase 7 引用；核对 Phase 0 的 Verdict 定义、Phase 4 Dossier 的结论与置信度、Phase 6.1 已批准决定，以及 M05 当前源码字段。对设计质量判断与事实/实现判断分别处理。

| 结果标签 | 含义 |
|---|---|
| SUPPORTED | Phase 7 的原 Verdict 与卡片现状、适用证据相符。 |
| PARTIALLY SUPPORTED | 问题观察成立，但 Verdict 混合了不同问题、相似性/稀有性还未证实，或证据只够支持候选。 |
| NOT SUPPORTED | 当前 Verdict 类别无法描述卡片实际问题，或从现有卡面无法推出该类别。不是说事件应保留。 |
| INSUFFICIENT EVIDENCE | 现有卡面与资料不足以支持或推翻该结论。 |

校准矩阵中的简写 PARTIAL 等于 PARTIALLY SUPPORTED。

复核置信度描述“对本次审查判断的把握”，不是 Lore Confidence，也不表示外部研究质量。原卡直接矛盾、负责人决定或源码可确认的事项可为 HIGH；需要判断体验或组织差别的事项一般为 MEDIUM/LOW。

### 1.1 方法检查结果

| 审查项 | 结果 | 依据 |
|---|---|---|
| 47 个正式 Event ID 覆盖 | NO ISSUE | §2 的注册目录、逐卡章节与 Verdict Register 均为 47；没有重复或遗漏。 |
| 未说明与机制不存在的区别 | NO ISSUE | Phase 7 明确“未说明”只表示当前卡片无法传达，不替设计者补写事实。 |
| Phase 5 Sample 与正式卡的区别 | NO ISSUE | Phase 7 多处说明样板不等于正式卡已迁移。 |
| 概念、完整玩法、生产就绪的区别 | PARTIAL | 文中说明 ProductionReady=NO 不等于玩法失败；但单一 Verdict 仍难表达“概念成立、当前卡不完整、生产受阻”同时为真。 |
| Verdict 分类可比性 | CLASSIFICATION AMBIGUITY | REWORK 是内容动作；MERGE_FRAMEWORK 是实现框架建议；RARE 是出现频率/场景属性；PENDING 是审查状态。四者不是同一维度。 |
| Phase 8 工作类别 | METHODOLOGY ERROR | §9 将项目决定、源码契约审查、实服验证与外部 Research 混排；其中不少事项无法通过联网研究回答。 |
| Lore / 外部主张 | NO SYSTEMATIC EVIDENCE ERROR FOUND | Phase 7 明确说明仅五张 Sample 有 Phase 4 外部研究，其他身份依据仓库 provisional 内容；本次未发现把未研究内容普遍宣称为已核实原著的明确例子。仍有若干身份判断应保留 RESEARCH REQUIRED。 |
| 负责人决定边界 | NO ISSUE | DD-01 至 DD-06 的实际边界见 §12；Nu-7 与独立 UIU 状态未被反向批准。 |

**建议的后续审计格式：**Phase 0 的正式 Verdict 体系本轮不改。将来逐卡同时填写两个独立字段：Primary Content Verdict（KEEP / REWORK / RARE / CUT / PENDING）与 Framework Recommendation（NONE / SHARE FRAMEWORK / MERGE FRAMEWORK）。这样共享 Item Tracking 或 Resource Lease 不会被误读成两张卡的玩法应该合并。

## 2. Verdict 分布与零 KEEP / 零 CUT

Phase 7 原统计 REWORK 25、MERGE_FRAMEWORK 8、RARE 12、PENDING 2、KEEP 0、CUT 0，合计正确。以下解释只针对当前正式卡文，不是 47 张概念的最终价值判决。

### 2.1 KEEP = 0

零 KEEP 对“当前正式卡完整度与可读性”的判断可以成立，但不应被解释为“47 个核心概念都不成立”。正式卡中有明确的权限、资格、目标、结果或生命周期缺口；其中部分已研究的方向本身有可保留核心：E11 的短 briefing / 可选方向、Beta-7 的环境危害与角色威胁分离、Blackout 的局部可选事故。它们仍不是正式卡已迁移，也不能因 Sample 的 GAMEPLAY COMPLETE 状态直接把原卡判 KEEP。

可作为未来“概念可保留、卡片需补全”候选的方向：

- FOUNDATION_E11_SWEEP：研究支持有限引导可试，但原卡还混有 D-Class、Scientist、SCP、GOI 多个目标；按 DD-03 需去除额外 D-Class 政策含义。
- FOUNDATION_BETA7_BIO：环境危害方向成立为研究后设计输入，但 §5.3 正式卡仍以 049-2 阈值和全图清零为主，与样板不同。
- SYSTEM_ARI_DOOR_OVERRIDE / SYSTEM_ARI_LIGHTS：局部设施状态影响是清晰的 Gameplay Profile 方向；触发、范围、到期、安全路径和资源仲裁未定。
- Alpha-4、Delta-5、Iota-10：可能各自保留不同的运输、竞速、证据管辖身份，但当前动作结构相似且目标来源/接收结果不全。

因此结论是：**当前正式卡没有足够依据从 Phase 7 的 REWORK / MERGE / RARE 类别直接改为 KEEP；但零 KEEP 遮蔽了概念层的保留价值。** 不应仅凭所有卡 ProductionReady=NO 推导 REWORK；每项需指出实际内容缺口。

### 2.2 CUT = 0

零 CUT 是合理的保守结论。Phase 7 没有对另外 42 张卡做原著、社区或服务器研究；欠缺玩法细节、Custom Scenario Provider 或 Runtime 合约，不能单独证明事件没有价值。当前没有足够依据把任何组织身份、Event ID 或正式卡判为应删除。

不过 Phase 7 对独立概念去留可以更明确。以下是**有条件的 CUT INDEPENDENT CONCEPT 候选**，仅当下一轮仍不能提供独立使命时再评估；不得解释成删单位或立即删卡：

- FOUNDATION_QRT：当前卡是一次 SpawnOnly 补位，没有独立目标或结果；若只需要一波补防，应评估是否作为刷新 Profile，而非独立 Event。
- CHAIN_RANDOM_CHAMBERS：当前是一张可随机抽取发电机、物品、终端、守点、角色处理的通用容器，欠缺稳定 Event Identity；若固定目标池与统一使命仍不存在，可评估移出正式 Event 库。
- SYSTEM_079_FACILITY_TAKEOVER：若最终只模拟 Door/Light 效果，且不能与原生 SCP-079 和 ARI / Blackout 区分，则独立卡的价值可能不存在；需先回答其事故来源与玩家处理方式。

这三项目前只应进入 CONCEPT REWORK / OWNER REVIEW，不足以升级成正式 CUT 建议。Phase 7 的零 CUT 没有证据错误，但低估了“重概念失败后可停止单卡投入”这一决策出口。

## 3. 12 张 RARE 深度复核

RARE 只能说明“若成立，应低频且有真实前置”；不代表当前玩法完整、原著合适、已经批准或可进入生产。以下逐卡按前置、可感知性、核心动作、差异和复杂度审查。当前没有任何卡可称为已验证的 Rare Event。

| Event ID | 低频理由 / 特殊前置 | 当前 Loop、感知与玩家决策 | SL Anchor / 复杂度及普通事件会失去什么 | 复核建议 |
|---|---|---|---|---|
| GOI_GOC_THAMATURGIC_STRIKE | 需真实存在、已批准的奇术仪式/节点；目前依赖自定义节点。 | 三件 SCP-244-A 运至三节点并各维持 25 秒；目标可见性、节点变化和风险差异未定义，三次静态保持容易重复。 | SCP-244-A、房间、Pickup 是原生锚点；节点/仪式状态是自定义。特殊仪式行动可形成低频 GOC 任务，但当前没有显示普通事件为何承担不了。 | RARE CANDIDATE；先补可感知前置及不同节点决策，否则回到 Gameplay Rework。 |
| GOI_SCARLET_KING_RITUAL | 仪式是强自定义场景；低频理由有方向但组织与 Lore 尚未核实。 | 把 SCP-244-A 带到 HCZ_106 并维持 240 秒；目标/容器描述冲突，后三阶段近似守点，真实仪式结果未定义。 | SCP-244-A、房间、玩家；仪式变化为插件内容。普通事件会失去一次独特仪式场景，但现卡没有证明该场景的真实世界影响。 | RARE CANDIDATE，需 Gameplay Rework；不可因设定名目自动判成立。 |
| FOUNDATION_ALPHA9_SURFACE | 获批合作的人形异常与跨阵营护送属于少见前置；目前目标可能是 Tutorial 或 049-2，性质差异很大。 | 找到、保护、护送至 Surface，循环可理解；目标自主性、选择、身份可见和 Tutorial 退出规则缺失。 | SCP/玩家、房间、Surface、Escape；特殊目标承载和 Relation 需要新增契约。普通事件会失去获批异常合作这一罕见对局，但前置事实与权限未决。 | RARE SUPPORTED 仅限候选类别；任务需先统一目标类型与授权。 |
| FOUNDATION_TAU5_RECURSION | 自定义复生会显著改变普通死亡/刷新规则，若批准则低频合理。 | 处理两个异常节点并在有限复生次数内争夺；“封锁/净化/带走控制权”是不同成功路径，复生比任务本身更明确。 | 玩家/Spectator、异常节点是自定义；需 M02 / Round End 边界。普通事件会失去特殊复生实验，但这不能替代独立 Gameplay。 | RARE CANDIDATE，前置是审批复生政策与独立目标；不等于批准复生。 |
| FOUNDATION_ZETA9_MOLE_RATS | 当前卡没有说明何种特殊回合状态使三房间行动必须低频。 | 带定位器按序穿过三个自定义地下房间并返核弹区；每房目标不明确，路线依赖短距传送。 | Room/HCZ、门、Pickup 有锚点；地下路线/传送为自定义。普通事件可能只损失一次特殊路线，但没有足够描述证明其值得 RARE 复杂度。 | REWORK INSTEAD：先定义独特地下异常及自然路线；现有卡面不足以支撑 RARE。 |
| FOUNDATION_PSI7_ENGINEERING | 仅当本局确有异常建筑时可能稀有；配置一个 RoomGroup 本身不等于异常存在。 | 勘察、隔离、封存/拆除有框架；“异常建筑”如何被看到、勘察改变什么、封存和拆除差别未写。 | Room/Door/Light/SCP-2176/Generator；结果不改几何，当前接近普通工程标记。普通事件可能失去独特空间异常处置，但异常需真实可感知。 | RARE CANDIDATE；先证明目标是异常而非日常设施故障。 |
| FOUNDATION_KAPPA10_CYBER_ANOMALY | 可独立存在的 AIC / 网络会话是特殊前置，且当前为 PENDING_PROVIDER。 | 找模块、取得记录、双终端验证会话；两终端提供何种新信息和结果反馈未定义。 | Workstation、物品和房间可用；会话是插件对象。普通事件会失去对自主网络实体的处理，但没有事实 Provider 时不应创建该任务。 | PENDING RESEARCH / PROVIDER；若只是设备故障，转入 Mu-4 物理电子任务框架。 |
| FOUNDATION_LAMBDA5_REALITY_STABILIZATION | 需要真实、显著的空间现实异常；未定义前置是高定制依赖。 | 把两只雾罐送至两个点并保持 30 秒；现实变化、不同决策和路线结果不可见。 | RoomPair/Room/门及 Pickup；动态连接为自定义。普通事件会失去可感知的空间异常，但当前描述可能只是搬物到点。 | RARE CANDIDATE；没有可见世界变化前不进入 Rare 内容结论。 |
| FOUNDATION_THETA90_TOPOLOGY | 需要真实空间拓扑变化或有界循环结构；目前只有 Provider 名称。 | 按顺序送路线锚点并闭合循环；怎样看出路线错误、空间实际变化和恢复方式未说明。 | 原生 Room/Door/路线可承载；白名单 RoomPair/路线计数是自定义。普通事件会失去布局改变，但“节点搬运”本身不足以证明独特性。 | RARE CANDIDATE；若地图未发生可感知拓扑变化，降为 REWORK / MERGE FRAMEWORK 讨论。 |
| FOUNDATION_MU13_INCORPOREAL | 非实体异常是特殊场景前置，Natural Trigger 在 Matrix 中为 NONE。 | 追踪 Tutorial 目标、建立两锚点、在暴露窗口行动；目标本体、可见性、攻击/封存结局不清。 | 玩家、房间、SCP-1344、SCP-2176；目标/暴露状态自定义且牵涉 Tutorial。普通事件会失去“可追踪非实体目标”场景，但目前重度依赖新对象。 | RARE CANDIDATE，需先确认目标呈现、权限和 Round End；不能以 Rare 跳过这些问题。 |
| SYSTEM_POCKET_RIFT | 可验证的两处空间连接异常可支持低频系统事故；不应每局随机制造。 | 雾罐/传送区域使玩家跨房移动，两点各需站人关闭；出入口和传送原因可能不可见，失败惩罚其他玩家。 | RoomPair、房间、传送、SCP-244-A；空间效果属自定义。普通事件会失去真实路线异常，但当前风险/回报尚不清楚。 | RARE CANDIDATE；需要安全传送、显示、规避反馈和无响应结案验证。 |
| SYSTEM_MEMETIC_BROADCAST | 认知信息危害属于特殊事件前提，但错误广播本身不能证明玩家受影响。 | 从矛盾信息中找真实地点；情报对象在简述与规格中不一致，信息验证机制和可撤销错误提示不清。 | CASSIE/Radio/Shared HUD/真实房间；危害本身为自定义。普通事件会失去一场信息判断场景，但若只靠 HUD 撒谎则不构成可信异常玩法。 | RARE CANDIDATE；需短文本、可验证证据、安全退出和 UI 负担测试。 |

**归纳：**Phase 7 把 RARE 明确称为候选，这是正确的。需要改进的是每张卡的 RARE 前置依据：四类候选有明显特别场景但未验证；Zeta-9 缺少何以低频的异常条件，更适合先 REWORK。未发现足够证据把其余 11 张判 CUT；当前的 RARE 不能作为垃圾桶，也不能被读作通过 Gate。

## 4. 8 张 MERGE_FRAMEWORK 深度复核

表中的“相似”只表示当前卡片展示的玩家流程，不代表身份相同。共享框架建议与内容审查分轴；七张的框架共享有工程价值，但独立内容仍有需要改写的情况。

| Event ID | 原卡差异与相似程度 | 可共享 / 必须保留 | Phase 7 Verdict 复核 / 可选替代 |
|---|---|---|---|
| FOUNDATION_ALPHA4_COURIER | 与 DELTA5、IOTA10 都有取物—携行—交接，当前体验为 LIKELY SIMILAR；部署意图不同：异常货运链，不是抢先打断或管辖裁定。 | 共享 Item Identity、Custody、Drop/Recover、Handoff、到期结案。保留货物来源与异常物运输身份。 | PARTIALLY SUPPORTED：共享 Transport/Recovery Framework 合理，不能据此当作内容 Verdict。卡片仍需来源、接收人和世界结果；可记 REWORK 内容 + SHARE FRAMEWORK。 |
| FOUNDATION_DELTA5_SWEEP | 与 Alpha-4/Iota-10 的动作壳相似；独有点应为阻断对手已开始的回收，而非普通取物。现卡未写清对手是否已持物。 | 共享争夺目标、易手、找回与交接设施；保留竞速和改变敌方计划的意图。 | PARTIALLY SUPPORTED：框架建议成立，但使命差别还没有变成玩家可观察事实；需补对手行动和谁先交接的结果。 |
| FOUNDATION_QRT | SpawnOnly 补位，没有目标物、共同目标或 Objective Loop；与 E11 等只能共享候选人、角色转换、失败恢复等基础刷新基础设施。 | 只共享 SpawnCoordinator / Participant lifecycle；不存在可据当前卡合并的任务目标框架。保留“快速补位”是否是独立事件仍需决策。 | NOT SUPPORTED：MERGE_FRAMEWORK 不适合描述一张没有共同任务框架的卡。建议替换为 REWORK；评估转成刷新 Profile 或停止独立事件投资，不删除 QRT 单位。 |
| FOUNDATION_NU7_ENGINEER_RESPONSE | 修理/封锁设施节点与 Chaos sabotage、ARI Door、Generator Cascade 共用设施状态，但双方动作与成功目的不同。 | 共享 Door/Generator Adapter、短交互、中断和 EventResource lease；保留工程恢复通路/设施状态的目的。 | PARTIALLY SUPPORTED：共享对象/执行基础设施成立，玩法同一性未证实。内容依然需选清“修复、封锁、重新上锁”之一类结果；DD-06 保留真实结果。 |
| FOUNDATION_MU4_CYBER_RESPONSE | 物理电子模块回收与 KAPPA10 会话处置有物件追踪/终端共用；若 Kappa 真有 AIC 会话，玩家体验并不相同。 | 共享目标 Item tracking、终端授权/日志及状态提交；保留 Mu-4 操作可识别的实体模块，与 Kappa 自主会话不同。 | PARTIALLY SUPPORTED：技术共享合理，不能以同一 Workstation 判为玩法合并。来源、模块结果和 AIC Provider 需分开。 |
| FOUNDATION_IOTA10_JURISDICTION | 与 Alpha-4、Delta-5、GOC Bio Recovery 都有证据/目标交接；独特身份应是经接收方确认的管辖移交。 | 共享 Custody/Handoff/证据真伪标记；保留接收方确认与管辖事实，而不是仅运到 Gate B。 | PARTIALLY SUPPORTED：框架复用有效，当前玩法是否足够区别仍 LIKELY SIMILAR；先定义来源、接收方和批准事实。 |
| SYSTEM_ARI_DOOR_OVERRIDE | 产生强制开门/锁门的短时路线状态；与 Lights/Blackout/079 共用设施资源寿命，但玩家互动和影响对象不同。 | 共享 EventInstanceId、Door state lease、优先权、Round End 安全检查和自然过期；保留“路线门状态异常”。 | PARTIALLY SUPPORTED：共享 resource/lifecycle，不是重复 Gameplay。可保留概念方向；门范围、安全出口和触发需设计/实服验证。 |
| SYSTEM_ARI_LIGHTS | 对房间或全设施灯光施加短时异常；相对 Door Override 是不同的感知与路线体验，和 Blackout 影响范围更接近。 | 共享 Light lease、079 仲裁、分区恢复与事件结束处理；保留局部照明故障及玩家规避/响应选择。 | PARTIALLY SUPPORTED：共享 Incident Profile 资源框架成立，不能说与 ARI Door gameplay 完全重复。区域/全设施两种模式需选定。 |

**8 项复核结论：**7 项可保留为 Framework Recommendation，QRT 的 MERGE_FRAMEWORK 分类本身不成立。除 QRT 外不建议仅基于“相似动作”更改原 Verdict；对 Alpha-4、Delta-5、Nu-7 工兵、Mu-4、Iota-10 应另外评估内容完整度。最明确的重复目前是相同物件转运流程（LIKELY SIMILAR），不是所有组织身份都重复。

### 4.1 玩法维度逐项对照

| 对照 | Trigger / Mission | Objective / 玩家动作 / 对象 | Counterplay / Success-Failure / World Impact | 应共享与应保留 | 复核 |
|---|---|---|---|---|---|
| Alpha-4 vs Delta-5 | Alpha-4追回已转移的异常货运；Delta-5应抢在敌对GOI之前破坏其回收计划。前者追踪 custody chain，后者是对手先手/竞速。 | 两者都携带一个可转交目标至地表；Alpha-4对象为异常包裹/资料，Delta-5对象由敌方行动事实决定。 | 两者都可被夺物、摧毁、超时/全灭；Delta-5还可由对手先交接失败。实际交付改变什么尚未说明。 | 共享Item custody、last-known、recovery、handoff；保留“追踪异常物流”与“阻断对方任务”的触发信息和胜利意义。 | 玩家动作目前 CONFIRMED SIMILAR；部署信息/结果的身份差异仅部分定义。 |
| Iota-10 vs Alpha-4 / Delta-5 | Iota-10应由证据管辖/接收授权触发；目前目标 Provider 未定义。 | 取物—核验—送交接点；对象应为证据包，而非异常货物或任意敌方目标。 | 可抢物、毁证、竞速；成功需真实 custody 转移/接收方确认，当前只写成员离开交接区，世界后果缺失。 | 共享追踪与交接设施；保留法定接收/管辖确认，且不能从敌方持有直接推断违法。 | 若目标只是一件 pickup，则 LIKELY SIMILAR；身份是否进入玩家动作尚未成立。 |
| QRT vs E11 / 增援波 | QRT由指挥官报告的防线缺口触发；E11由常规设施失控响应触发。 | QRT只刷出补防、护门或人员协助，没有独立 Objective、对象或玩家阶段；E11具清扫/路线任务。 | QRT没有独立成功/失败和世界变化，刷新后继续原版回合；E11也是可保留的原版战斗。 | 共享候选人选择、Role转换、Loadout、失败回滚；保留快速补位的调度表达，但不将刷新框架称为同一任务框架。 | 不是已确认 gameplay duplicate；问题是 QRT 单卡当前没有独立事件内容，支持改为 REWORK / Profile评估。 |
| NU-7 Engineer vs Chaos Sabotage / ARI Door | NU-7应恢复已损设施/通路；Chaos想破坏目标；ARI则是自动系统异常。Trigger 和动机不同。 | 工兵卡把修复、封锁、重新上锁混在两目标；Chaos放置装置；ARI改变门状态。共同对象可能是 Door / Generator。 | 对手打断或抢点；工兵成功应恢复实际设施可用性，Chaos可造成真实破坏，ARI结束按租约释放；cleanup不能回滚非临时结果。 | 共享 Door/Generator adapter、中断、lease 与安全检查；保留动作目的和状态提交规则。 | 对象与技术框架共享已确认；玩法不是相同事件。 |
| Mu-4 vs Kappa-10 | Mu-4针对可携带/观察的物理电子异常；Kappa-10只有在独立AIC/session事实存在时触发。 | Mu-4收集模块/记录并恢复指定设备；Kappa-10验证会话并隔离它。当前两终端的不同信息尚未写。 | 两者均有目标丢失/超时风险；Mu-4可交接实物，Kappa成功需有玩家可见的会话状态变化。 | 可共享目标物 identity、Workstation授权和cleanup；保留实体载体 vs 自主会话。 | Framework share合理；Kappa没有会话 Provider 前，不能说已成立身份差异。 |
| ARI Door vs ARI Lights | 两者可在 SYS 条件/Manual Trigger 下运行；无派遣队伍。 | Door卡使指定门Open/Locked；Lights卡改变指定房间/区域灯光，影响路线或视线。 | 玩家目前只能等待/绕路，主动反制未定义；自然到期/恢复状态是事件结果。 | 共享 M05 Lifecycle、EventResource Ownership、Round End到期与079 arbitration；保留门通行与能见度两种不同环境效果。 | CONFIRMED SHARED RESOURCE FRAMEWORK；没有证据支持两者应合成一张内容卡。 |

以上把原卡能够支持的触发、行动、对象、反制和结果列开。多个字段未定义时，结论应是“规格不足”，而不是假定系统最终会产生重复体验。

## 5. 2 张 PENDING 深度复核

| Event ID | Phase 7 结论 | 决定/内容判断 | 复核 |
|---|---|---|---|
| FOUNDATION_NU7_CBRN | PENDING（INDEPENDENT_EVENT_SUSPENDED） | DD-01 已批准保留 CBRN Mission Profile、暂停当前独立 Event 概念、保留 ID 和历史，不自动批准 Rare/Profile 实现。 | SUPPORTED，HIGH。Audit 对原卡多种循环和当前独立概念验证失败作了记录，且明确不安排 V03。后续只有负责人重新批准独立提案才重审。 |
| GOI_UIU_INVESTIGATION | PENDING（DESIGN_DEFERRED） | DD-02 暂缓独立事件，不批准 UIU Site-02 管辖，也不批准 Phase 5 的联合调查设定。 | SUPPORTED，HIGH。当前原卡权限与终端内容可记录为历史审查问题，但不得转换成开发前置或自动采用的 UIU premise。CHAIN_UIU_BIOHYBRID_RAID 是另一张卡，不受此状态自动延期。 |

**分类改进：**PENDING 表示管理/证据状态，不是内容质量分数。下一轮应在 PENDING 旁单列“内容观察”与“重新开启条件”，避免其被统计为已通过或已判废。

## 6. 25 张 REWORK：问题类型校准

下表给每张一个“主类型”；次要问题可同时是 Runtime、Owner Decision、Live Validation 或 Research Gap。计数只按主类型统计，不能解读成每类问题互斥。

| 主类型 | 含义 | 数量 | Event ID |
|---|---|---:|---|
| DETAIL EXPANSION | 核心方向可保留，正式卡主要缺玩家可读流程、目标集合或完成反馈；不等于只补文字即可实现。 | 3 | FOUNDATION_ETA10_VISUAL, FOUNDATION_E11_SWEEP, SYSTEM_EMERGENCY_EVACUATION |
| GAMEPLAY REWORK | 需要改变核心交互/信息推进/反制或阶段结构。 | 5 | GOI_GOC_ASSESSMENT, GOI_CHAOS_SABOTAGE_CELL, FOUNDATION_BETA7_BIO, FOUNDATION_GAMMA5_AP5, CHAIN_FACILITY_BLACKOUT |
| MISSION REWORK | 部署理由、主目标或权限需要重选；单纯扩写不能修复。 | 7 | GOI_FACILITY_ASSAULT, GOI_CHAOS_ALPHA_ASSAULT, GOI_GRU_P_INTERVENTION, FOUNDATION_ALPHA1_COMMAND, FOUNDATION_NU7_INFANTRY_ASSAULT, FOUNDATION_NU7_NWS_SECURITY, SYSTEM_DEADMAN_SWITCH |
| CONCEPT REWORK | 当前核心任务框架/对象定义尚不足以构成独立事件，需重审存在理由。 | 5 | GOI_SERPENTS_HAND_RESCUE, FOUNDATION_SIGMA9_RECON, SYSTEM_079_FACILITY_TAKEOVER, SYSTEM_GENERATOR_CASCADE, CHAIN_RANDOM_CHAMBERS |
| DEPENDENCY BLOCKED | 玩法可继续讨论，但当前缺少授权、事实 Provider 或原生不可逆状态契约；缺依赖本身不等于概念失败。 | 5 | GOI_GOC_BIO_RECOVERY, CHAIN_UIU_BIOHYBRID_RAID, FOUNDATION_OMEGA1_ETHICS_REVIEW, FOUNDATION_BETA1_COUNTERINFILTRATION, SYSTEM_DECONTAMINATION_OVERRIDE |

类别数核对：3 + 5 + 7 + 5 + 5 = 25。复核中没有把所有 REWORK 归结为“再详细写一遍”。最少需要核心机制或使命更改的是 Gameplay / Mission / Concept 三类；Detail Expansion 主要候选为 ETA-10、E11 和紧急疏散，但它们仍有条件、权限、Outcome 等附属问题。

### 6.1 内容类型与下一步的映射

| 类型 | 靠补完整规格能解决吗？ | 应优先做什么 |
|---|---|---|
| DETAIL EXPANSION | 多数卡的可读性可以，但目标或权限缺口不能只用文字填。 | E11 先迁移已研究的轻量方向并保留 DD-03；ETA-10 拆清 096/173 分支；疏散卡先界定参与集合和原生 Escape。 |
| GAMEPLAY REWORK | 否；需要玩家动作、信息变化或反制结构改变。 | GOC Assessment 不要三次同样扫描；Beta-7 完整响应依赖真实 Environment Hazard；Blackout 采用已批准的局部可选 Incident Profile。 |
| MISSION REWORK | 否；先由 Project/Design 确认“为什么该组织处理”。 | Warhead 权限/谁授权、Chaos 开路目标、GRU-P 合同对象、Nu-7 区域控制和 NWS 行动立场。 |
| CONCEPT REWORK | 否；先决定这是否值得作为独立 Event 存在。 | 不能把 Generator 改称供电维修；不在没有自然目标时用随机/空中支援/假 079 说明事件。 |
| DEPENDENCY BLOCKED | 不能通过外部研究替代。 | 先做 Runtime Provider/权限契约盘点；只有事实或组织身份仍不清时才启动定向 Research。 |

### 6.2 代表性 REWORK 深度复核

| Event ID | 原卡直接依据 | 概念 / 独立价值 | 复核的主问题 | 继续 REWORK 的原因 / 可解决路径 |
|---|---|---|---|---|
| GOI_FACILITY_ASSAULT | §4.1 让 GOC 抢占 HCZ 核弹控制并在 Surface 启动核弹；成功条件还要求成员撤出。 | 改变真实 Warhead 状态可产生强回合影响，但只剩占区/启动时 Generic Gunmen Test 仍成立。 | 使命、授权与不可逆 Outcome，而非缺少枪械或阶段。 | 先选一个合法控制前提和明确不可逆点，再设计 GOC 特有任务行为；不得用恢复快照抹掉原版已发生状态。 |
| GOI_GOC_ASSESSMENT | §4.2 每个随机房间都相同地扫描20秒，第三次扫描才有结果。 | 调查可以独立于战斗，但当前三个交互未形成判断或路线变化。 | GAMEPLAY REWORK；不能仅扩写“扫描房间”。 | 每次信息需改变下步行动，否则重新设计核心 Loop；L3 与 OR 条件另列 Runtime/Condition Model。 |
| GOI_CHAOS_ALPHA_ASSAULT | §4.5 同时出现 SpawnOnly结束、击杀所有基金会和“为D-Class开路”目标。 | Chaos突围有 SL 关系可能；卡片当前像重装备杀敌波。 | MISSION REWORK；目标与阵营政策混用。 | 确定开哪条真实通路、帮助哪类已批准目标、结束后状态；不借此制定非 E11 的 D-Class政策。 |
| GOI_CHAOS_SABOTAGE_CELL | §4.6 携装置至多种设施目标，安装20秒、倒计时90秒、任意玩家可拆除；Cleanup恢复原门/发电机快照。 | 破坏目标被争夺，玩家操作本身有对抗基础。 | GAMEPLAY + Runtime Outcome；原生状态与临时对象清理混淆。 | 固定一个设施功能和真实结果；被制止时标未完成，不能回滚玩家/原版已造成的不可逆改变。 |
| GOI_GOC_BIO_RECOVERY | §4.10 以“049存活或049-2过阈值”与 BIO 组合作为前提，拿未指定来源的 Sample 撤出。 | 竞争样本回收可能区别 Beta-7 Cleanse。 | FACT / Provider 不够，而非已证明 GOC 不适合。 | 需要样本来源、争夺方、样本改变回合什么；逐卡分开 Crisis、Role Threat 与 Environment，不机械套 Beta-7资格。 |
| CHAIN_UIU_BIOHYBRID_RAID | §4.11 3个终端、2个终端触发、三件记录器、049-2或区域伤害备用分支并列。 | Biohybrid Chain可具信息和感染压力，但现卡没有清楚因果链。 | DESIGN BLOCKER + GAMEPLAY REWORK。 | 先有独立UIU授权事实和第一阶段信息结果，再决定是否保留 Chain；第三方反制需围绕证据/路径，而非堆目标。 |
| FOUNDATION_BETA7_BIO | §5.3 仅按049-2数量触发并要求全图清零；Phase 5 Sample 则要求实际污染 WorldEffect。 | 专业环境危害身份有 Phase 4 支持，正式卡与方向严重错位。 | 核心资格与成功条件需改，不是增加说明。 | 将有效环境危害作为完整任务资格；角色威胁另列；Cleanse交互/到场窗仍需Runtime和实服。 |
| FOUNDATION_E11_SWEEP | §5.11 同时处理D-Class、保护Scientists、阻止SCP逃逸和应对GOI；配置决定是SpawnOnly还是Objective。 | Phase 5 有已研究但仍待验证的轻量方向。 | 正式卡范围与DD-03冲突；不等于E11概念失败。 | 迁移短状态Brief/可选方向；去掉额外D-Class政策暗示；路线、人数与交接仍需验证。 |
| FOUNDATION_SIGMA9_RECON | §5.14 要持标定器站30秒，目标为敌对集结点或空中异常，随后由插件制造支援效果。 | 若支援目标与标定信息改变路径/战术，可能独特；当前目标事实并无Provider。 | CONCEPT REWORK；不能只补交互秒数。 | 先确定真实地表目标、标定信息的可见反馈和支援结果；否则暂停人工空袭机制。 |
| FOUNDATION_NU7_INFANTRY_ASSAULT | §5.15 要求区域至少4敌人或有capture marker，清除并占领。 | AreaControl可影响实际通路，存在非击杀反制。 | MISSION REWORK；区域变化和Nu-7规模没有定义，E11替换测试为YES。 | 明确何种设施控制失效必须由Nu-7恢复；如果行动仍只是标准清扫，转Profile/shared AreaControl 而非更强 E11。 |
| FOUNDATION_OMEGA1_ETHICS_REVIEW | §5.23 有令牌/授权核验、审查、拘束及“移交或处置”；未经授权需取消。 | Internal oversight有潜在身份，但当前关系变化和拘束权限影响真实玩家。 | DEPENDENCY BLOCKED + Owner Policy；不能从职位/Badge推导有罪。 | 先由项目给授权人与可审目标事实；再写可申诉、拒绝、保护无关Foundation玩家的动作。 |
| FOUNDATION_BETA1_COUNTERINFILTRATION | §5.25 用泄密记录核验嫌疑人并控制确认渗透者，但确认来源是事件标记。 | 有证据核验与信息封存潜力。 | 当前没有公开证据链；误标会把审查变成剧情判罪和错误伤害。 | 没有可验证的确认事实前不得赋 Hostile/处决权；先解决Provider与授权，再开发交互。 |
| SYSTEM_GENERATOR_CASCADE | §6.6 将三台原版 Generator 激活描述为应急供电/灯光恢复。 | 逐阶段设施变化可被看见，但目标错误借用了原生对象语义。 | CONCEPT REWORK；强原生机制事实，不是仅需调数值。 | 另找清楚可见的 Event-specific 设施事故状态，或暂停；不把 Generator/SCP-079 收容步骤重新解释为普通维修。 |
| CHAIN_RANDOM_CHAMBERS | §6.10 随机抽Generator、物品、终端、守点、角色处理，消耗复活代币，完成三房再撤离。 | 可复玩性假设存在，但可能只是把其他事件拼成随机小游戏。 | CONCEPT REWORK，且有M02/胜负运行时阻塞。 | 先决定它到底是一张完整任务还是测试/模板容器；只有统一身份、受限目标池和不抢原版wave的条件成立才继续。 |
| CHAIN_FACILITY_BLACKOUT | §6.11 30秒阶段推进门/灯停摆，Generator修复压回，最终可触发全服疏散。 | Phase 5 Sample 研究后支持“局部、有限、可忽略”的方向；不是正式卡已迁移。 | GAMEPLAY REWORK，含原生语义与回合干扰。 | 正式卡须另行迁移成DD-05下的M05 Profile；无人响应有限结束，门灯/079和安全出口由Runtime/live验证。 |

这组深审覆盖原卡措辞、玩法价值与为何需要哪种修订；它不将“技术能否实现”当成内容可玩性的替代答案。

## 7. 五张已研究 Sample 与 40 个 Research Questions

Phase 4 的 40 项状态合计与 Dossier 一致：ANSWERED 2、PARTIALLY ANSWERED 26、CONFLICTING EVIDENCE 2、INSUFFICIENT EVIDENCE 10。Phase 7 对五张 Sample 的引用总体遵守了“研究输入不等于正式卡已迁移”；未发现把 Sample 直接当正式卡的明确越界。

状态序列按 Dossier Q1–Q8 排列：

| Sample | Research Confidence / Gate | Q1–Q8 状态 | 对 Phase 7 的校准 |
|---|---|---|---|
| FOUNDATION_E11_SWEEP | MEDIUM / PARTIAL | CONFLICTING, PARTIAL, INSUFFICIENT, PARTIAL, PARTIAL, PARTIAL, PARTIAL, PARTIAL | 可支持轻量、可选方向与 D-Class 不作推论；不能声称玩家普遍希望新增目标或路线已测。 |
| FOUNDATION_BETA7_BIO | LOW–MEDIUM / PARTIAL | ANSWERED, PARTIAL, PARTIAL, PARTIAL, PARTIAL, PARTIAL, ANSWERED, PARTIAL | 角色威胁与 Environmental Hazard 分离有证据；45 秒窗口、Cleanse 时长、玩家可读性和服务器流程未被证明。 |
| FOUNDATION_NU7_CBRN | LOW / FAIL | PARTIAL, PARTIAL, INSUFFICIENT, PARTIAL, PARTIAL, INSUFFICIENT, PARTIAL, INSUFFICIENT | 父级规模与 CBRN 能力有有限来源依据，未证明独立小队任务、玩家接受度或与 Beta-7 的生产级边界。DD-01 已令独立概念暂停。 |
| GOI_UIU_INVESTIGATION | LOW / PARTIAL | PARTIAL, INSUFFICIENT, INSUFFICIENT, PARTIAL, PARTIAL, PARTIAL, INSUFFICIENT, INSUFFICIENT | 可以支持不假设全面管辖权；不支持 Site-02 合作 premise、服务器调查先例或 Tutorial 安全性。DD-02 暂缓后不应继续投入该卡。 |
| CHAIN_FACILITY_BLACKOUT | LOW / PARTIAL | CONFLICTING, PARTIAL, PARTIAL, INSUFFICIENT, PARTIAL, PARTIAL, INSUFFICIENT, PARTIAL | Generator/079 语义证据强；暗度、时长、玩家乐趣、可忽略性与恢复方式证据弱且旧。必须做当前服验证。 |

五张的改进方向可供审计 formal card，但 Lore 与玩家接受度不能外推到其余单位/事件。样板中的“环境事故”“授权调查”等写法也不能抵消已批准的 DD-05 / DD-02 边界。

## 8. Top 10 问题独立复核

Phase 7 §8 的 10 行逐项判断如下。表中“确认”是仍需解决的问题，不代表本轮修复了它。

| Phase 7 问题 | 复核 | 内容、Runtime 与严重度校准 |
|---|---|---|
| Director 条件与额外 Mission Facts 混淆 | CONFIRM；P0 Runtime/Design Gate | M05 EventDefinition 只有 RequiredResponseLevel 与 RequiredCrisisTags；Eligibility 逐一要求所有 tags 活动，Professional Response 至少要有一个 Crisis tag。没有通用 Fact Predicate 或 AnyOf。它是接口/条件模型限制，不是每张卡已经被证明不成立。 |
| Generator 被当作通用电力维修 | CONFIRM；P0 内容事实 | Phase 4 SL-006 与原卡 §6.6/§6.11 支持原生语义冲突；Generator 是 079 收容链对象，不能承担普通供电语义。会影响工程卡时须逐项说明行为，不能一概否定真实 Generator adapter。 |
| Outcome、Cleanup、原版 Round Result 混淆 | CONFIRM；P0 跨卡契约 | DD-06 已批准四种状态分开；核弹、净化、已交付物、门灯临时覆盖的不可逆性须逐卡映射。不是“所有事件不得改变回合”：真实世界状态可间接改变原版胜负。 |
| 多事件争用资源 | CONFIRM；P0 Runtime | Door/Light/Warhead/WorldEffect/HUD/Relation 需有 owner 与释放语义；当前 Event Pack 未实现。不能把方案说明称为已实现 Lease。 |
| Item / Sample / Evidence 丢失和藏匿 | CONFIRM；P1 Runtime + Gameplay | 原卡明确列了可掉落/交接目标，但许多没有 recover/expiry 结案。先把被追踪对象、超时和失败策略具体化，再做 item provider；不是每个目标都必须是插件物品。 |
| 武装增援身份泛化 | CONFIRM，但缩小范围；P1 Content | E11、QRT、Nu-7 Infantry、Chaos Alpha、GOC Assault 卡面共享战斗/控制目标；只有 E11、Beta-7、Nu-7 Profile 有 Phase 4 相关 Lore 资料。其余单位不得被审成 Lore 不匹配，需保留 UNVERIFIED。 |
| 终端/定时交互无信息变化 | CONFIRM；P1 Gameplay | GOC Assessment 的三扫描、UIU 的五终端、Biohybrid 的终端与样本流程直接支持“当前卡未说明新信息”；玩家是否厌恶重复站点仍是待验证风险，不是已知民意。 |
| Tutorial / Participant / Respawn / Round End | CONFIRM；P0 Runtime | Alpha-9、Mu-13、Random Chambers、GOI自定义阵营等可能影响 M02、玩家 faction 与原版 Round End。卡片文字或旧插件不能当作当前安全实现。 |
| 高概念事件缺事实 Provider / 可见性 | CONFIRM；P1 Content Gate | Tau-5、Lambda-5、Theta-90、Mu-13、Pocket Rift、Memetic 等依赖指定异常状态；需先列实际触发事实和玩家可感知表现。不能因自定义依赖就自动判 CUT/RARE。 |
| 五张样板与 47 张正式卡未同步 | DOWNGRADE to Migration Risk；P1 管理事项 | 这是确实存在的文档迁移状态，但不构成卡片设计缺陷或外部 Research 问题。应以逐卡决策和受控迁移处理；样板不可自动覆盖正式卡。 |

### 8.1 修订后的 Top 10 Validated Design Problems

这是给 Phase 8/9 排序的独立队列；优先级不是原版严重度或生产缺陷等级。

1. **权限和目标身份没有可信来源** — UIU、Omega-1、Beta-1、Alpha-1，以及部分 GOC/内部目标。原卡把 Badge、事件标记或阵营名称用作权限/罪责；需 Project Premise / Provider，DD-02 仅针对独立 UIU Event。
2. **Eligibility 条件和事实来源不一致** — Crisis BIO、Role Threat、Environment Hazard、GOI/CON OR、SCP 目标条件不可混用；M05 当前只有 AND Crisis tags。
3. **Generator / 079 语义误用** — Generator Cascade 和 Blackout 是最明确例子；其他事件必须逐个核对，不得将它用作普通电力设施。
4. **任务结果、事件结束与原版胜负混合** — Warhead、Decontamination、Escape、目标交接的真实变化与 cleanup 必须分开。
5. **目标物 / 证据没有有限丢失和结案路径** — 目标被藏、永久离场、持有者断线或被摧毁时，事件要能恢复、降级或以未完成状态结束。
6. **“武装响应”可能没有单位专属使命** — 多张卡只以击杀/夺区支持身份；需区分 E11、Nu-7、GOC、Chaos 等，不凭武器档位证明使命。
7. **多阶段目标未改变信息或决定** — 重复终端/站点若每次只加进度，缺少调查、转向或路线选择。
8. **参与者独占、退出和 M02 wave 交互缺契约** — 事件不能重复占用同一 Spectator，也不能饿死普通 Primary Wave；Tutorial 仍需 Round End 实证。
9. **自定义异常停留在后台状态** — 节点、AIC、Topology、Memetic、Air support 等需可见、可操作、可终止的事实，而不是只写目标名。
10. **System Incident 的范围、资源仲裁与无人响应后的释放** — ARI、079、Blackout 等需要有界且可忽略；当前 slot、并发、门灯仲裁未批准/未实现。

相较 Phase 7，#1 权限/目标授权被提升为跨卡内容问题；Phase 7 的 Sample migration 被移出内容 Top 10，仍保留为文件管理工作。

## 9. 横向相似性聚类复核

“Confirmed”只用于原卡明确写出的同一动作结构，不把内容缺失当成重复证据。

| Phase 7 Cluster | 复核标签 | 原卡直接支持的共同点 | 不应合并的差异 / 下步问题 |
|---|---|---|---|
| 标准清扫与武装夺区 | LIKELY SIMILAR | E11、QRT、Nu-7 Infantry、Chaos Alpha、GOC Assault 都有进场后战斗/区域控制要素。 | E11 标准收容响应、QRT 快速补位、Nu-7 设施控制、Chaos 开路、GOC 改变 Warhead 是不同使命假设。仅凭“有枪+占区”不能宣称相同体验。优先查任务对象和成功影响。 |
| 物品回收 / 护送 / 交接 | CONFIRMED SIMILARITY（动作外壳） | Alpha-4、Delta-5、Iota-10 以及 GOC Bio Recovery 明确有取物、携行/抢夺、交接或撤出动作；GRU-P 和 Serpent’s Hand 也有类似部分。 | 运输/Recovery Framework 可共享；货运、抢先破坏对手回收、管辖移交、GOC样本价值、救援对象必须不同。确认的是取放动作，不是 Mission Identity 或完整体验。 |
| BIO / 感染 / 疏散 | INSUFFICIENT DETAIL（除少数事实线外） | Beta-7 正式卡使用 049-2 清零；GOC Bio/Chain UIU 把 Sample 带出；System Decon 改变 LCZ 状态。 | 这些目标对象与结果不相同；Crisis BIO、Role Threat、Environmental Hazard、原版 Decontamination 不能归成同一玩法。只有实际实施步骤重复时才升级相似度。 |
| 信息 / 身份 / 证据 | CONFIRMED SIMILARITY（交互壳）＋ INSUFFICIENT DETAIL（核心体验） | GOC Assessment、UIU Investigation、Biohybrid 明确有多点终端/扫描；Gamma-5、Beta-1、Omega-1、Iota-10、Mu-4、Kappa-10 都涉及信息或身份。 | 多终端打卡已确认是共同表层，但不等于相同任务。要比较信息如何改变行动、谁有权限、信息可信度及结果；否则不能声称各组织事件高度重复。 |
| 门、灯与设施状态 | CONFIRMED SHARED RESOURCE / INSUFFICIENT GAMEPLAY SIMILARITY | ARI Door、ARI Lights、079、Blackout 操作共享设施资源；Chaos sabotage、NU-7 Engineer 也可能碰同一 Door/Generator。 | 资源仲裁框架可共享；事故扰动、SCP-079控制、破坏、工程恢复是不同玩家行为。先解决 DD-05 与 lease，不以同对象推导内容合并。 |
| Command / Warhead / Round 末期 | LIKELY SIMILAR | Alpha-1、NU-7 NWS、GOC Assault、Deadman、Evacuation 都可能改变 Warhead/撤离相关的终局状态。 | 命令链保护、设施核弹安全、GOC夺控、指定控制者死亡后的协议、全服疏散并非同一任务。需比较授权源、不可逆点、谁作出选择和世界结果。 |
| 定制空间 / 特殊现象 | LIKELY SHARED FRAMEWORK；玩法 INSUFFICIENT DETAIL | Thamaturgic、Scarlet、Tau-5、Lambda-5、Theta-90、Mu-13、Pocket Rift、Memetic 依赖自定义节点/状态/表现。 | 相同 Provider/AreaTrigger 不等于相同体验；需要实物、空间变化、追踪或信息验证的不同玩法。先评估异常前置是否可观察、可自然触发，再投入 Lore/社区研究。 |

**修正结论：**Phase 7 的聚类适合作为复核索引，不是重复度判决。较强的同类动作只有“目标物交接”与“多点终端/扫描”；专业队伍的部署使命仍不能折叠成几个通用框架。资源复用、玩家动作重复、Event Identity 是三种不同关系。

## 10. Lore 与证据质量复核

| 范围 | 可得结论 | 不可推出 |
|---|---|---|
| Phase 4 已研究对象 | Epsilon-11、Beta-7、Nu-7、UIU 有 Dossier。E11 Confidence MEDIUM；Beta-7 LOW–MEDIUM；Nu-7 LOW；UIU LOW。 | 这些结论不能覆盖同单位的全部 Event，也不能证明所有 Project Adaptation 都符合来源。 |
| 其余 Foundation MTF / QRT | MISSION_IDENTITY 中是仓库内 provisional 描述，Research Status 仍 NOT RESEARCHED。 | 不得称其职责已被 SCP 原著核实；包括 ETA-10、Alpha-1、QRT、Gamma-5、Iota-10、Omega-1 等。 |
| GOC / Chaos / GRU-P / Serpent’s Hand / Scarlet-aligned group | Phase 7 只能引用仓库的 Mission Identity 和卡文；Phase 4 没有为这些身份完成专门 Lore Dossier。 | 不能从服装、别称、枪械或项目里的单位介绍推导 Canon Accuracy。必要时标 LORE NOT VERIFIED / RESEARCH REQUIRED。 |
| SCP:SL Native Mechanic | Phase 4 对 Generator、079、Door/Light、049/049-2、Pickup/Respawn 等五张 Sample 相关事实有证据。 | 不能将样本范围扩成所有地图版本/API行为；当前 Door/Light 冲突和地图安全仍需源码/实服验证。 |
| Community / Server | Phase 4 只有小规模、平台偏置材料；中文玩家情绪和当前大型服运营数据明显不足。 | “社区普遍认为”“服务器标准做法”“此时长最佳”都不成立。Phase 7没有此类新研究。 |

**Evidence Error：**本次未确认 Phase 7 系统性把仓库描述冒充为原著事实。Phase 7 §6 的身份差异明确是按仓库 Matrix 做结构比较，并注明外部研究只覆盖五张 Sample；该范围声明合适。部分“组织能区别于普通枪手”仍是待设计命题，不能按已成立身份记录。

**Phase 8 Lore 处理：**以 Mission Identity Matrix 为候选研究目录，不对 47 张卡逐张重复搜索同一组织。只有在初步内容筛选后仍可能保留、且使命差别依赖原著职责的单位，才创建单位级 Lore Dossier；该 Dossier 供多张事件复用，并记录 Project Adaptation。

## 11. DD-01 至 DD-06 遵守情况

| 决定 | Phase 7 用法 | 复核 |
|---|---|---|
| DD-01 Nu-7 CBRN | FOUNDATION_NU7_CBRN 为 PENDING / INDEPENDENT_EVENT_SUSPENDED；保留 ID/Profile，不安排现样本进入测试。 | NO ISSUE。不能把 PENDING 改成 Rare 已批准或删卡。 |
| DD-02 UIU | GOI_UIU_INVESTIGATION 为 PENDING / DESIGN_DEFERRED；有限联合调查保留为未批准前提。Biohybrid 单独审。 | NO ISSUE。不得开发 UIU 授权系统；重开时必须走 Owner Decision。 |
| DD-03 E11/D-Class | E11 额外 D-Class 处置被列为冲突，并建议清除政策暗示；没有制定跨事件政策。 | NO ISSUE。该建议需在正式卡迁移中落实，不能被扩成全局敌友规则。 |
| DD-04 BIO 资格 | BIO Crisis、049/049-2 Role Threat、环境污染、逐卡 Mission Facts 分开；提醒 M05 tags 为 AND。 | NO ISSUE。实际附加 Fact Provider / 专业响应资格还未实现，不应写作已可表达。 |
| DD-05 Blackout | 继续由 M05 管理的 Gameplay Profile；没有新增 Incident Director；Generator 语义和 Door/Light/079 仲裁保留待办。 | NO ISSUE。slot、并发、灯光租约与时长没有被当作已批准。 |
| DD-06 Outcome | 事件 outcome、Participant、Vanilla Winner/Round End 分开；真实不可逆世界变化不得 cleanup 回滚。 | NO ISSUE。Rare 例外未获批，任何 Event 不得直接决定原版 Winner。 |

## 12. 47-Event Verdict Calibration Matrix

表中每卡都列原 Verdict、独立复核结论、当前卡可读性/玩法价值、Lore 状态、主要依赖与下一步。Lore “UNVERIFIED”表示 Phase 4 未调查该单位/组织，不代表错误。P0/GATE 表示先做项目/Runtime 决定，不是应立即开展外部搜索；DEFER 表示负责人已暂缓。

| Event ID | Phase 7 | Review | 规格完整度 / 独立玩法价值 | Lore Confidence | Runtime / Owner Dependency | Alternative / Priority | Review confidence & basis |
|---|---|---|---|---|---|---|---|
| GOI_FACILITY_ASSAULT | REWORK | PARTIALLY SUPPORTED | 有进场、夺控与 Warhead 阶段；GOC身份与两种核弹状态结果尚未清楚。潜在世界影响高，当前授权/胜负不完整。 | UNVERIFIED | Warhead、参与者撤出、授权、DD-06 | REWORK 保留；P1 GOC mission research + P0 outcome gate | MED；原卡§4.1 与 DD-06。 |
| GOI_GOC_ASSESSMENT | REWORK | PARTIALLY SUPPORTED | 三房间扫描动作明确，但信息不产生不同决策；重复交互与 L3/GOI/CON 条件冲突。当前独立价值偏低。 | UNVERIFIED | M05 AnyOf、目标/记录器 Provider、后续链事实 | REWORK；P1 GOC mission/玩法 | HIGH；原卡§4.2 明确写 3 次同类扫描和条件矛盾。 |
| GOI_GOC_THAMATURGIC_STRIKE | RARE | PARTIALLY SUPPORTED | 取罐—送节点—交互能执行；节点目的、显示、反制和结果不全。 | UNVERIFIED | 节点事实/呈现、Condition、资源清理 | 保留 Rare 候选；P2，先概念屏查 | MED；原卡§4.3 与 Phase 7 已指出未定义。 |
| GOI_UIU_INVESTIGATION | PENDING | SUPPORTED | 原卡仍是重复终端/撤出，权限与证据目标未成立；不能因 PENDING 判玩法通过。 | LOW（研究范围有限） | DD-02、授权、证据 Provider、Tutorial | 保持 DESIGN_DEFERRED；DEFER | HIGH；DD-02 与原卡§4.4。 |
| GOI_CHAOS_ALPHA_ASSAULT | REWORK | SUPPORTED | 战斗/突围方向可见，但 SpawnOnly / Objective、杀清全部基金会、为 D-Class 开路三种目标混在一起。 | UNVERIFIED | Relation、目标路线、Outcome、M02 | REWORK；P1 Chaos mission identity | HIGH；原卡§4.5 与 Phase 7。 |
| GOI_CHAOS_SABOTAGE_CELL | REWORK | SUPPORTED | 安装/拆除具备对抗；多个设施目标与清理恢复原状态有冲突。Gameplay 有基础但结果需重做。 | UNVERIFIED | Item ID、Door/Generator lease、DD-06 | REWORK；P1 after objective choice | HIGH；原卡§4.6 直接写两点倒计时与快照恢复。 |
| GOI_GRU_P_INTERVENTION | REWORK | SUPPORTED | 取合同物撤出清楚；合同来源、物品池与组织身份无稳定联系，价值未说明。 | UNVERIFIED | 合同 Provider、物品身份、Relation | REWORK；P1 only if premise retained | MED；原卡§4.7 与 Matrix provisional identity。 |
| GOI_SCARLET_KING_RITUAL | RARE | PARTIALLY SUPPORTED | 容器运输和占点明确；容器定义冲突，长时间静态守点，结果/组织依据未证。 | UNVERIFIED | 自定义 ritual state、物件 identity、Lore | Rare candidate + Gameplay Rework；P2 | MED；原卡§4.8。 |
| GOI_SERPENTS_HAND_RESCUE | REWORK | SUPPORTED | 可护送 SCP 或运两个物件，两条不同主玩法并列；难以形成单一可测试事件。 | UNVERIFIED | 合作目标选择/意愿、关系、Escape adapter | CONCEPT REWORK；P1 premise/lore before implementation | HIGH；原卡§4.9 明确双路径。 |
| GOI_GOC_BIO_RECOVERY | REWORK | SUPPORTED | 样本运输可玩，但 Sample 来源、对手和价值不清；BIO + 049 OR 049-2 threshold 不能说明污染。 | UNVERIFIED（Beta-7 Dossier不能替GOC Lore） | DD-04、Sample Provider、AnyOf、Custody | Rework；P0 condition model、P1 GOC source | HIGH；原卡§4.10 与 DD-04。 |
| CHAIN_UIU_BIOHYBRID_RAID | REWORK | SUPPORTED | 终端计数不一致、样本来源不明；因果链尚不能复述。 | LOW（仅UIU研究；本卡 premise 未验证） | 授权、Hybrid事实、049-2来源、交接 | Rework；P0 owner/premise + Provider | HIGH；原卡§4.11；DD-02 不自动覆盖本卡。 |
| FOUNDATION_NU7_CBRN | PENDING | SUPPORTED | 原卡把 SpawnOnly、049/049-2、污染、SCP-244 与撤离多模式混排；独立任务验证失败。 | LOW | DD-01；Profile attach 未实现；DD-04 facts | 保持 INDEPENDENT_EVENT_SUSPENDED；DEFER | HIGH；DD-01、Phase 5 fail、原卡§5.1。 |
| FOUNDATION_ALPHA1_COMMAND | REWORK | SUPPORTED | 保护指挥/钥匙卡/GOI/核弹多个目标无主次；当前目标权限和接收人未知。 | UNVERIFIED | 指挥授权 Provider、Relation、Warhead | Mission Rework；P1 only after owner premise | HIGH；原卡§5.2。 |
| FOUNDATION_BETA7_BIO | REWORK | SUPPORTED | 正式卡主体为清零049-2并收容049；研究样板要求有效环境危害，正式卡尚未迁移。研究支持区分事实，不证明具体 Cleanse 好玩。 | LOW–MEDIUM | DD-04、WorldEffect presentation、Cleanse interaction Provider | REWORK formal card；P0 condition/Runtime，LIVE | HIGH；§5.3 与 Beta-7 Dossier Q1/Q7。 |
| FOUNDATION_ETA10_VISUAL | REWORK | PARTIALLY SUPPORTED | 有 SCP-1344 与目标收容，缺视觉危害下玩家实际协作；096/173 入口并列但机制不同。 | UNVERIFIED | Candidate facts、两种 target rule、item behavior | Detail/condition split；P1 unit research | MED；原卡§5.4。 |
| FOUNDATION_ALPHA4_COURIER | MERGE_FRAMEWORK | PARTIALLY SUPPORTED | 取异常包裹并交接；内容身份仍取决于来源/接收者。可与其他物件任务复用流程。 | UNVERIFIED | Target Provider、Custody/Recovery | Framework share；P1 transport cluster | MED；原卡§5.5，内容异同未验证。 |
| FOUNDATION_DELTA5_SWEEP | MERGE_FRAMEWORK | PARTIALLY SUPPORTED | 抢在敌对 GOI 前取得并交接；敌方预先持有/目标情报未定义。竞速潜力存在。 | UNVERIFIED | Rival custody/target fact、handoff | Framework share；P1 transport cluster | MED；原卡§5.6。 |
| FOUNDATION_GAMMA5_AP5 | REWORK | SUPPORTED | 假情报牌与真实路线保护方向有差异；谁收到、怎样被误导/验证、对局改变什么未定义。 | UNVERIFIED | 信息受众/消息事实、Shared HUD | Gameplay Rework；P1 information cluster | HIGH；原卡§5.7。 |
| FOUNDATION_QRT | MERGE_FRAMEWORK | NOT SUPPORTED | 当前是一次补防/守门/协助人员的 SpawnOnly 增援，没有目标框架或 Event Outcome；基础刷新可共享，但不能算任务框架合并。 | UNVERIFIED | Profile 与 standalone Event边界、M02 | RECLASSIFY to REWORK；P1 Owner/identity screen；保留单位 | HIGH；原卡§5.8 与 Matrix 的 E11 replacement YES、identity 1/5。 |
| FOUNDATION_ALPHA9_SURFACE | RARE | PARTIALLY SUPPORTED | 护送友好异常到 Surface 可成独立场景；目标可能是 Tutorial 或 049-2，权限、主体意愿、释放规则缺失。 | UNVERIFIED | ParticipantLease、Relation、Tutorial、Escape | Rare candidate；P2 after premise/Runtime | MED；原卡§5.9。 |
| FOUNDATION_TAU5_RECURSION | RARE | PARTIALLY SUPPORTED | 异常节点与多次复生能带来罕见规则变化；当前失败/成功分支互不等价，复生规则压过任务。 | UNVERIFIED | M02/respawn token、Round End、node Provider | Rare candidate; first owner/runtime gate then P2 | MED；原卡§5.10。 |
| FOUNDATION_E11_SWEEP | REWORK | SUPPORTED | Phase 5 轻量样板本身为 GAMEPLAY COMPLETE / Research Gate PARTIAL；正式卡仍把清扫、Scientists、D-Class、SCP/GOI 混作目标。 | MEDIUM（仅E11样本证据） | DD-03、formal migration、M02/route live test | 保持正式卡 REWORK；LIVE/P1 migration | HIGH；§5.11 与 E11 Dossier。 |
| FOUNDATION_ZETA9_MOLE_RATS | RARE | NOT SUPPORTED | 当前三房间任务没有清楚稀有前置或独特目标；空间路线依赖插件短传送，目标内容未定。 | UNVERIFIED | 房间/路线 Provider、安全传送、目标 pool | RECLASSIFY to REWORK；P1 concept screen；若补出异常前置再评 Rare | MED；原卡§5.12 只有通用多房间目标和返回。 |
| FOUNDATION_PSI7_ENGINEERING | RARE | PARTIALLY SUPPORTED | 异常建筑是潜在高辨识目标，但目前只写配置 RoomGroup 与门灯/SCP-2176处理；异常的可见变化和状态结果欠缺。 | UNVERIFIED | Anomalous room Provider、资源 lease | Rare candidate, P2 only after visible premise | MED；原卡§5.13。 |
| FOUNDATION_SIGMA9_RECON | REWORK | SUPPORTED | 标定器站点明确，但空中异常/敌对集结、支援命中、友军影响均无事实来源；当前独立价值靠插件空袭。 | UNVERIFIED | Air/hostile target Provider、RemoteSupport、damage policy | Concept Rework；P1 premise/technical precedent | HIGH；原卡§5.14。 |
| FOUNDATION_NU7_INFANTRY_ASSAULT | REWORK | SUPPORTED | 有夺区/占领计时与重夺反制；区域具体控制什么、为何 E11 不足未写，可能只是强化 E11。 | LOW（Nu-7 parent only） | target population、AreaControl、scale / role | Mission Rework；P1 Nu-7/E11 boundary | HIGH；原卡§5.15、Nu-7 Dossier。 |
| FOUNDATION_NU7_ENGINEER_RESPONSE | MERGE_FRAMEWORK | PARTIALLY SUPPORTED | 修/封/上锁不同动作被合并；可与工程对象共享 Adapter，但本卡目标结果仍需定义。 | LOW（Nu-7 parent only） | Door/Generator adapter、DD-06、leases | Framework share; 内容单独修订；P1 | MED；原卡§5.16。 |
| FOUNDATION_NU7_NWS_SECURITY | REWORK | SUPPORTED | 同一事件允许取消非法流程或保护合法启动；没有单一立场/授权者。 | LOW（Nu-7 parent only） | Warhead owner/authorization、DD-06 | Mission Rework；P1 owner premise | HIGH；原卡§5.17。 |
| FOUNDATION_MU4_CYBER_RESPONSE | MERGE_FRAMEWORK | PARTIALLY SUPPORTED | 回收实体电子模块有可辨动作；“恢复Intercom/Workstation/网络”目标池过广。与 Kappa 共享追踪实现不等于同玩法。 | UNVERIFIED | module Provider/identity、resource result | Framework share; P2 after source identity screen | MED；原卡§5.18。 |
| FOUNDATION_KAPPA10_CYBER_ANOMALY | RARE | PARTIALLY SUPPORTED | AIC/session若是真实前置可区别 Mu-4；当前两个终端验证缺各自信息价值，AIC Provider 缺失。 | UNVERIFIED | AIC session Provider、terminal lease | Rare candidate / P2 only if provider exists | MED；原卡§5.19。 |
| FOUNDATION_LAMBDA5_REALITY_STABILIZATION | RARE | PARTIALLY SUPPORTED | 两个 RoomPair 校准具有空间任务可能性；异常表现、路线变化和失效可见性未写。 | UNVERIFIED | RoomPair/phenomenon Provider、safe return | Rare candidate; P2 after premise screen | MED；原卡§5.20。 |
| FOUNDATION_THETA90_TOPOLOGY | RARE | PARTIALLY SUPPORTED | 两锚点路线循环是候选谜题；当前没有玩家看见拓扑变化的机制，容易变成两次运输。 | UNVERIFIED | Topology Provider、map safety、item recovery | Rare candidate; P2 after visible anomaly | MED；原卡§5.21。 |
| FOUNDATION_IOTA10_JURISDICTION | MERGE_FRAMEWORK | PARTIALLY SUPPORTED | 找证据、确认管辖、交接有独立含义；批准者与证据真实性缺 Provider，当前也像目标物运输。 | UNVERIFIED | jurisdiction/recipient Provider、custody | Framework share; P1 Lore + objective | MED；原卡§5.22。 |
| FOUNDATION_OMEGA1_ETHICS_REVIEW | REWORK | SUPPORTED | 授权核验、审查、移交/处置是潜在独特流程，但对象和合法性不能由身份推出；无批准目标 Provider。 | UNVERIFIED | authority, target status, Relation / restraint | Dependency-blocked mission rework；P0 owner/runtime gate | HIGH；原卡§5.23。 |
| FOUNDATION_MU13_INCORPOREAL | RARE | PARTIALLY SUPPORTED | 非实体追踪提供不同玩法潜力；当前是 Tutorial 目标、暴露、攻击/封存多种结果，生命周期与可见性欠缺。 | UNVERIFIED | target Provider、Tutorial Round End、Relation | Rare candidate; P2 only after provider | MED；原卡§5.24。 |
| FOUNDATION_BETA1_COUNTERINFILTRATION | REWORK | SUPPORTED | 核验、控制、带证据的核心可区别泛化 combat；但目标是由事件标记而非可审计证据确认，误判权限风险高。 | UNVERIFIED | confirmed-infiltration fact、authorization、Relation | Dependency blocked; P0 fact/permission contract | HIGH；原卡§5.25。 |
| SYSTEM_ARI_DOOR_OVERRIDE | MERGE_FRAMEWORK | PARTIALLY SUPPORTED | 打开/锁定明确改变路线；玩家如何获知/回应未知。与 Lights 共用资源生命周期但动作不同。 | N/A | Door lease/079 arbitration/safe exit | 保留 Profile方向；framework share；P0 Runtime/live | MED；原卡§6.1。 |
| SYSTEM_ARI_LIGHTS | MERGE_FRAMEWORK | PARTIALLY SUPPORTED | 灯光关闭可感知，但区域与全图两模式冲突；主动响应未写。 | N/A | Light lease/079 arbitration | 保留局部 Profile候选；P0 Runtime/live | MED；原卡§6.2。 |
| SYSTEM_EMERGENCY_EVACUATION | REWORK | SUPPORTED | 撤离要求直观；人数集合、原生 Escape、插件点、失败影响与 Round End 混在一起。 | N/A | Escape/participants/DD-06/Round End | Detail expansion after policy; P0 design/runtime | HIGH；原卡§6.3。 |
| SYSTEM_079_FACILITY_TAKEOVER | REWORK | SUPPORTED | Door/Light/CASSIE 模拟可见，但“Foundation恢复操作”未定义；可能与原生079身份混淆。 | N/A | Door/Light lease/079 source/expiry | Concept Rework; P1 project screen | HIGH；原卡§6.4。 |
| SYSTEM_DECONTAMINATION_OVERRIDE | REWORK | SUPPORTED | 原版 LCZ 净化是清晰且不可逆的影响；触发、撤离集合与cleanup界限欠缺。 | N/A | native decon trigger/participant rule/DD-06 | Dependency blocked; P0 Runtime/Project | HIGH；原卡§6.5。 |
| SYSTEM_GENERATOR_CASCADE | REWORK | SUPPORTED | 三台 Generator 激活被写成修电和灯光恢复；会真实影响079收容链，不能用cleanup复原。 | N/A | Generator/079 state; separate incident representation | Concept Rework; P0 design/runtime | HIGH；SL-006 与原卡§6.6。 |
| SYSTEM_POCKET_RIFT | RARE | PARTIALLY SUPPORTED | 两点传送/关闭有明确动作但要两人守点；不响应会区域伤害/位移，安全性与感知不足。 | N/A | provider、teleport safety、map/round state | Rare candidate; P2 after safety design | MED；原卡§6.7。 |
| SYSTEM_MEMETIC_BROADCAST | RARE | PARTIALLY SUPPORTED | 真/假信息提供独立体验可能；信息对象与 Hint 不一致，需安全验证而非只让 UI 指路。 | N/A | source facts/Shared HUD/CASSIE/expiry | Rare candidate; P2 after concept screen | MED；原卡§6.8。 |
| SYSTEM_DEADMAN_SWITCH | REWORK | SUPPORTED | Warhead Ready 与控制者死亡带来具体终局压力；授权者、目标状态与哪方成功不清。 | N/A | controller Provider/Warhead/DD-06 | Mission/permission rework; P0 owner/runtime | HIGH；原卡§6.9。 |
| CHAIN_RANDOM_CHAMBERS | REWORK | SUPPORTED | 三个随机房间/多种目标有重复游玩可能，但目标池混合不同使命、生命周期与胜负，无法形成一致事件。 | UNVERIFIED（模板组织待定） | ParticipantLease/M02/tokens/target providers | Concept Rework; P0/Owner screen before research | HIGH；原卡§6.10。 |
| CHAIN_FACILITY_BLACKOUT | REWORK | SUPPORTED | Phase 5 Blackout 样板研究后方向可读，但正式卡仍是计时三级停电、Generator修电、强制疏散。样板没有改原卡。 | N/A | DD-05、DD-06、Door/Light/079 leases、live visibility | 保持 REWORK；P0 Runtime + LIVE | HIGH；原卡§6.11 与 SL-006/Phase 5 Sample。 |

矩阵计数：SUPPORTED 24、PARTIALLY SUPPORTED 21、NOT SUPPORTED 2、INSUFFICIENT EVIDENCE 0。逐项复核置信度：HIGH / MEDIUM / LOW 记录在最后一列；Lore 状态独立列示。NOT SUPPORTED 只表示原 Phase 7 类别不合适，不代表内容价值为零。

## 13. Phase 8 Research Backlog 质量审查

Phase 7 §9 的十项队列识别了重要工作，但将四种不同工作都叫 Research：外部证据、Project Decision、Runtime Contract Review、Live Validation。Phase 8 应先按工作类型拆分，再谈优先级。

| Phase 7 队列 | 复核分类 | 质量问题 / 修订 |
|---|---|---|
| P0 M05 AND / AnyOf / Facts / Professional Response | RUNTIME + DESIGN | 不是外部 Research。问题已由 M05 源码与 DD-04限定：RequiredCrisisTags 是 AND、Professional Response 要求至少一个 tag；需要 Runtime 明确可声明事实接口与重验证。若项目需在通用 DSL 和最小 Provider 间选择，这是设计/Owner 决定。完成条件是每张资格要么可表达、要么明确 PENDING。 |
| P0 DD-06 Outcome / Vanilla boundary | PROJECT + RUNTIME | DD-06 方向已批准；后续任务应映射到状态/接口并逐卡标真实不可逆变化，不是再研究“事件是否能决定赢家”。完成条件是四类状态能区分、cleanup不回滚真实结果。 |
| P0 Participant / Resource / WorldEffect / HUD contracts | RUNTIME REVIEW | 只读源码盘点、公共 API/owner/rollback 设计与后续实服测试。不要用公开插件能做某事来宣称当前 EE 能做。 |
| P1 五张 Sample 到正式卡迁移 | CONTENT MIGRATION / OWNER SCOPE | 不再是 Research Question。DD-01/02 已明确暂停；其余卡是否纳入正式迁移计划需由项目确定。将 Sample 与正式卡并列做差异清单，不自动覆盖。 |
| P1 Bio 资格真值表 | DESIGN + RUNTIME | 有现成证据区分 Crisis/Role/Environment；新增“哪些 BIO 任务需要哪些事实”是逐卡设计，M05 Provider 是 Runtime。外部社区搜索不决定资格。 |
| P1 Item 丢失 / 藏匿 / 断线 | DESIGN + RUNTIME + LIVE | 按真实目标对象设计可恢复、降级、超时未完成等结果；Item identity/last-seen 为 Runtime。对候选玩法做对抗走查/实服测试，不泛搜“搬运好不好玩”。 |
| P1 Facility Incident / M05 Category | RUNTIME + OWNER OPEN (slot/concurrency) | DD-05 已批准不新建 Incident category。当前需用既有 Event Lifecycle 表达 Gameplay Profile。Slot、并发和资源优先权仍需明确决定；不是 Research。 |
| P1 E11 与武装响应身份 | MIXED | E11 自身已有 Phase 4 研究；其他单位没有。先按具体使命筛选候选，再做单位级 Lore Research；不要给所有武装事件重复做泛化玩家搜索。 |
| P2 高概念异常前置 | DESIGN SCREEN → CONDITIONAL RESEARCH | 先写自然触发事实、玩家可见变化和核心动作；如果只有抽象节点名，先 REWORK/暂停，不要先搜社区是否“喜欢异常事件”。留下的候选再研究 Lore / SL 先例。 |
| P2 接受度、中文可读性、Spectator等待 | LIVE / READER VALIDATION + SELECTIVE RESEARCH | 需在明确的原型/文本上进行陌生读者测试、路线走测和服务器遥测。社区帖子只能提供失败案例线索；小样本不能代表 47 卡总体。 |
| P2 地图/API适配 | RUNTIME + LIVE VALIDATION | 源码/API先做静态检查，再针对具体地图、光门并发、玩家路线验证。不能把路线、光照和物理安全都叫外部研究。 |

### 13.1 Phase 4 Coverage Gaps 的实际影响

| 已记录缺口 | 影响范围 | 当前决策价值 | 后续方法 |
|---|---|---|---|
| E11 Q1 / Blackout Q1 为 CONFLICTING EVIDENCE | 是否增加后期目标、黑暗体验偏好 | 不阻止保守、可选的原型；不能声称玩家普遍支持/反对。 | 不再扩大关键词搜索。对具体 Brief/局部黑障原型进行对照测试，记录不同服/玩家体验。 |
| E11 Q3；Nu-7 Q3/Q6/Q8；UIU Q2/Q3/Q7/Q8；Blackout Q4/Q7 为 INSUFFICIENT EVIDENCE | 路线/规模、搬运先例、UIU读文本与权限、黑障响应和自然到期 | UIU、Nu-7 已 DEFER/SUSPENDED；这些缺口不应驱动继续投入。Blackout/E11/Beta-7 的实服和读者验证直接相关。 | 针对每个实际候选给出具体测试刺激和终止标准；只在答案会改变卡片决策时补来源。 |
| 中文社区资料不充分 | 玩家语气、信息清晰度、服务器习惯 | 不能用英文 Reddit/Steam 代替中文玩家。 | 招募中文测试者读卡/试玩；公开中文服资料仅作案例，记录不可访问来源。 |
| 现代大型服运营数据缺少 | 特殊刷新频率、观众等待、回合时长 | 不足以推导频率或胜率平衡。 | 先有可测 prototype，再收集指定服的匿名队列/时长/参与率；停止条件是样本覆盖预设服务器类型并出现稳定决策信号，而非追求任意数量。 |

Question Status 原始清单核对：

- CONFLICTING EVIDENCE：FOUNDATION_E11_SWEEP Q1、CHAIN_FACILITY_BLACKOUT Q1。
- INSUFFICIENT EVIDENCE：FOUNDATION_E11_SWEEP Q3；FOUNDATION_NU7_CBRN Q3/Q6/Q8；GOI_UIU_INVESTIGATION Q2/Q3/Q7/Q8；CHAIN_FACILITY_BLACKOUT Q4/Q7。
- 本轮没有把上述状态改成 ANSWERED，也没有新增 Evidence ID。

## 14. 建议的 Phase 8 优先级与研究簇

### 14.1 优先级定义

- **P0 / GATE：**项目/Runtime/权限问题未解决；不应花费外部研究预算试图替代决定。
- **P1：**候选方向进入内容审查前，必须有针对该使命的证据或可观察测试。
- **P2：**只在概念通过初筛后研究平衡、出现频率、可复玩性或高概念先例。
- **HOLD：**已获批暂停/暂缓，除非 Owner 明确重开，不研究该独立事件。

P0 不是“最高优先级的联网搜索”。Phase 4 的既有事实也应复用；不为相同条件对十张卡重复搜索。

### 14.2 可执行研究任务

| 优先级 / 研究簇 | 要验证的问题与影响卡 | 已有 / 缺少什么 | 来源及正反方向 | 支持 / 重做门槛与停止条件 |
|---|---|---|---|---|
| P0 — Owner / Runtime Gate | 哪些事件拥有何种身份、武力、证据、Warhead或Faction权限？如何表示 Mission Facts、参与者所有权、资源 owner 和 Outcome？ | DD-01..06 已解决六项边界；源码确认 M05无泛化 facts、M02无ParticipantLease、Event Pack未实现。缺的是项目级额外权限决策和具体接口。 | 不做泛搜索；读当前代码、Runtime Contracts，并将不属于已批准范围的权力问题列 Owner Choice。 | 有明确Owner或Runtime owner、状态来源、RoundId、cleanup/不可逆规则即可止步。未知处标 PENDING，不用外部“惯例”填充。 |
| P1 — 专业 MTF Mission Identity | 对候选的 Nu-7 Infantry/Engineer/NWS、Alpha-1、Eta-10、Gamma-5 等，任务行为是否体现各自使命而非换装增援？ | Phase 4 只研究 E11/Beta-7/Nu-7 parent；其余 Matrix 均 provisional。缺少单位原始职责、运营规模和项目适配边界。 | Source Class S1 为单位原始来源/Task Forces hub；反向找与当前行动不匹配的职责案例；S2/S3 只作实践补充。 | 支持：至少有一个任务动作/目标/结果由职责解释；重做：换 E11 仍完整成立且无其他区分。若来源文本多版本冲突可停为 conflicting/owner review；每个单位建立一份可复用 Dossier。 |
| P1 — GOI Premise / Authority | GOC assault/Bio、Chaos Alpha/Sabotage、GRU-P、Serpent’s Hand 是否有明确入场理由、目标和行动权限？ | 当前原卡有行为假设；GOC/Chaos等未在 Phase 4 专门研究。UIU standalone 已 HOLD。缺少原著、双方关系与批准的Project Premise。 | 先查每个仍候选组织的 primary source，再查服务器如何表达对抗/盟友关系；反向搜过度军事化、generic gunmen、权限无依据案例。 | 支持：使命差别落到目标、行动/非击杀反制、结果；重做/暂停：只剩入场、杀人、撤离或权限凭组织名推断。若卡本身没有可审前提，先Owner/Design决策，不做广泛社区搜索。 |
| P1 — Recovery / Evidence Lifecycle | Alpha-4、Delta-5、Iota-10、GOC Bio等目标物交接何时有不同决策，怎样处理丢失？ | 原卡常写 Pickup、掉落、永久离场；SL支持物品移动，但无插件持有/最后确认区事实。缺 server anti-stall 与当前 Runtime contract。 | S2公开配置/插件实现、当前 Item API、服务器规则；正向找可识别/可恢复目标，反向找藏物/无限搜索/退出拖局案例。 | 支持：身份、追踪、易手、重新获得、超时结案都可观察；重做：核心乐趣只靠目标不被藏。无公开先例时不据此判坏，转Runtime prototype；当被追踪对象类别定好后停止泛研究。 |
| P1 — Native Facility Incident | ARI/Blackout/Generator事件如何不与079/门灯/核弹/疏散冲突？ | Generator/079事实已确认；黑暗社区意见有冲突且过时；当前门灯仲裁未实现。缺的是本插件资源owner、地图出口与视觉强度测试。 | 不重查 Generator 基础语义；S2/Technical只作 adapter 先例；反向找低能见度、camping、出口封锁、全员被迫维修。 | 支持：局部、有界、可忽略、退出安全，且资源冲突有明确仲裁；重做：全图覆盖、无安全出口、结束阻止Round End。时长/亮度只能由当前目标服实测。 |
| P1 — Vanilla Response / Spectator | 普通或专业刷新任务会否占用原版 Primary Wave、引发队列饥饿、延长死亡等待？ | Phase4 有一些复活机制信息与两种玩家观点，无当期EE Participant数据；当前代码无原子 ParticipantLease。 | 当前服 wave/队列行为，服务器配置与日志；反向看 respawn starvation、forced participation、早死后长等待。 | 支持：事件不重复预占、不阻止原版选择、不延迟Round End；否则缩小/移除事件预约。完成一套 M02 integration test 和限定人口实服回合后停止。 |
| P2 — High-concept anomaly | Sigma-9、Psi-7、Kappa-10、Lambda-5、Theta-90、Mu-13、Pocket Rift、Memetic等是否有自然 SL 触发和可见循环？ | 卡片多数只有自定义 Provider 名称；Phase4没有研究这些事件。缺少具体现象、受影响玩家动作和真实先例。 | 先由设计列一个可观察、可复现前置；再查相关 Lore/原生对象/服先例；反向找“后台百分比、无感知节点、只读HUD、任意传送”问题。 | 支持：玩家能看到/听到/携带/经过的异常，行动会改变世界状态；不支持：只有抽象变量且不能用原生对象或有限可见标记表达。未写出具体前置前停止，不做无对象的社区调查。 |
| P2 — Human Readability / Portfolio Novelty | 五张已研究样板和后续保留卡能否被陌生玩家复述、在同一事件库里区分？ | Sample已有文档验收但无真人测试；没有代表性中文、国际玩家数据。 | 招募非作者阅读/小规模试玩；记录平台/语言/熟悉度。正反问题固定，不能只问“喜欢吗”。 | 按可复述目标、行动、反制、完成/失败标准判断；如失败即改文本/流程，无法靠更多线上搜索替代。样本只支持迭代提示，不作总体玩家偏好结论。 |

## 15. 尚未解决的问题

| 问题 | 类别 | 处理边界 |
|---|---|---|
| QRT 是否作为独立 Event、快速刷新 Profile 或仅作为共享增援配置 | DESIGN / OWNER OPEN | 不删除单位；下一轮决定它是否有独立玩家任务。 |
| Nu-7 CBRN 将来具体附着到什么 Profile / Event | DEFERRED | DD-01 已暂停独立概念；除非有明确提案，不继续研究或实现。 |
| UIU 是否重新提出具名、有限 Mission Premise | DEFERRED / OWNER OPEN | DD-02 未批准任何进入理由；不预建授权/证据服务。 |
| D-Class 跨事件政策是否需要 Faction/Mission Policy | PROJECT DECISION | DD-03 只决定 E11 不增加规则，不决定全项目政策。 |
| BIO各事件需要何种 Crisis 与任务事实 | DESIGN + RUNTIME | DD-04 方向已批；逐卡真值表和 Provider 仍缺，不能重算 M04。 |
| M05 条件表达、Professional Response eligibility、Fact Provider | RUNTIME BLOCKED | 当前源仅AND Crisis tags；需要明确数据来源与重验证接线。 |
| ParticipantLease、EventInstanceId Resource Ownership、M02 生命周期 | RUNTIME BLOCKED | 无实现；不能由文档或插件先例视为已存在。 |
| WorldEffect Presentation、Cleanse入口、Event Badge / Shared HUD接口 | RUNTIME / LIVE | M07本地能力存在，不等于 Event Pack 公共集成已定义。 |
| Tutorial Faction / Winner / Round End | RUNTIME / LIVE | 所有相关 Event 继续标 Blocked，不能推断Tutorial能阻止回合结束。 |
| Blackout Slot、并发、Door/Light/079 owner、恢复设备 | DESIGN / RUNTIME / LIVE | DD-05只批准M05 Event Profile；具体选项未批准。 |
| 事件完成后参与者是否保留/撤离/回归Spectator | DESIGN + RUNTIME | DD-06没有批准“完成即清除玩家”；逐卡须先写身份和结果。 |
| Phase 7 文档中的 Project/Research/Runtime priority 统一 | PROCESS | 本报告给出拆分法；后续文档审查应用，不更改原Phase7。 |

## 16. Phase 8 Entry Recommendations

1. **优先做什么外部研究？**先筛选仍有独立使命候选的事件，再按“专业单位身份”“GOI premise/权限”“物件回收”“高概念异常”共享研究簇查。对已研究五张优先做针对性真人读者和测试服验证，而非重复做宽泛社区搜索。
2. **哪些先由负责人决定？**新的跨卡关系/武力规则、QRT独立 Event 形态、GOI/内部审查目标授权、Warhead合法控制方、是否重新开启 Nu-7 CBRN 或 UIU。DD-01..06 本身已批准，不重新走选择。
3. **哪些主要需要补玩法？**ETA-10 两类视觉目标、GOC Assessment 信息变化、Gamma-5消息受众、紧急疏散集合与E11正式卡的轻量范围；前提是通过身份/条件 Gate。补细节不能替代授权。
4. **哪些需要专项 Lore？**尚未研究的 Foundation 专队与 GOI 组织身份，按单位而非每事件建档；E11/Beta-7/Nu-7/UIU已有资料不重复泛搜，但涉及独立新使命时可补缺失主张。
5. **哪些要研究服务器已有实现？**物件 custody/recovery、Custom MTF/GOI wave、黑障门灯、信息/调查交互、Participant占用。先用具体玩法提问；找不到先例不证明设计失败。
6. **哪些只能实服验证？**地图路线和到场时间、Beta-7污染可见性/Cleanse打断、Blackout亮度/出口/079竞争、任何HUD可读性与真实轮次时长；代码静态审阅不能给这些答案。
7. **资料不足时的保守设计？**未验证的异常/目标不给自动资格；不延长M07 WorldEffect；不改原版关系或胜负；不锁全部出口；非必需目标可跳过；未完成只记录未完成而不自动成功。
8. **哪些暂停投入？**DD-01的 Nu-7 CBRN 独立卡、DD-02的独立 UIU Investigation；暂不为没有可观察前置的抽象节点卡做社区偏好研究。SYSTEM_079_FACILITY_TAKEOVER、QRT、Random Chambers先过独立概念审查，再决定是否研究。

### 16.1 Phase 8 Entry Gate

- 保留 Phase 7 47 卡 Verdict 与原卡不动；将本矩阵作为校准输入，不覆盖原始记录。
- 先把 P0/GATE 的 Owner 与 Runtime 事项从 Research Backlog 分离，并给每项指定决定主体。
- 给仍候选的事件建立最小的“使命/目标/玩家动作/世界结果”摘要；没有核心动作就不启动外部研究。
- 以组织/机制簇复用 Evidence，再逐卡写 Design Impact；不会因为相同单位或框架自动复制 Verdict。
- 每项外部研究都有正向与反向搜索、明确会支持/重做/暂停的发现和停止条件；研究低置信度的事项不自动进入 production。
- 对任何引用 Phase 4 的新结论，保留 Evidence ID 和原置信度；本轮没有补写新证据。

**建议下一阶段名称：**Phase 8 — Candidate Selection & Targeted Validation。先做P0/Owner/Runtime Gate和候选筛选，再执行P1研究簇；不是马上对47张卡全面联网搜索。

## 17. 本轮边界与结论

- 本报告是独立质量复核，所有建议仍是建议；没有给47张卡做新Owner Decision。
- 没有开展外部Research、服务器实测或陌生读者测试。
- 没有修改 EVENT_CONTENT_AUDIT 的原Verdict、EVENT_DESIGN 的正式47张卡、五张Gameplay Sample、MISSION_IDENTITY、Phase 4 Dossier/Evidence Index 或任何生产/测试代码。
- PENDING 的 Nu-7 CBRN 与 UIU仍按已批准状态暂停/暂缓。
- 本轮建议重分类：FOUNDATION_QRT 的 MERGE_FRAMEWORK → REWORK；FOUNDATION_ZETA9_MOLE_RATS 的 RARE → REWORK。两项都不改变 Event ID、不删除单位；具体卡片修改须另行批准/进入后续阶段。
- 可能的独立概念 CUT 候选仅为 QRT standalone、Random Chambers 容器、079模拟接管，并明确是条件性候选，不构成当前 CUT Verdict。
- 未解决的首要风险是：内容 Verdict 与框架/频率/审查状态维度混用；资格和权限事实没有正式 Provider；普通回合/自定义参与者的资源与生命周期仍未验证。

## 18. Source Index

- [Phase 7 Event Content Audit](EVENT_CONTENT_AUDIT.md)
- [正式 47 张 Event Design](EVENT_DESIGN.md)
- [Gameplay Design Rules](EVENT_GAMEPLAY_DESIGN.md)
- [Mission Identity Matrix](MISSION_IDENTITY.md)
- [五张 Gameplay Samples](EVENT_GAMEPLAY_SAMPLES.md)
- [Owner Design Decisions](EVENT_DESIGN_DECISIONS.md)
- [Research Protocol](EVENT_RESEARCH_PROTOCOL.md)
- [Event Pack Development Contract](EVENT_PACK_DEVELOPMENT.md)
- [Architecture](ARCHITECTURE.md) / [Runtime Contracts](RUNTIME_CONTRACTS.md)
- [Evidence Index](research/EVIDENCE_INDEX.md) / [Cross-Sample Synthesis](research/CROSS_SAMPLE_SYNTHESIS.md)
- [E11 Dossier](research/E11_SWEEP_RESEARCH.md) / [Beta-7 Dossier](research/BETA7_BIO_RESEARCH.md) / [Nu-7 Dossier](research/NU7_CBRN_RESEARCH.md) / [UIU Dossier](research/UIU_INVESTIGATION_RESEARCH.md) / [Blackout Dossier](research/FACILITY_BLACKOUT_RESEARCH.md)
