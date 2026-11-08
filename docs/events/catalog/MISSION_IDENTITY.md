# Emergency Events - 任务身份矩阵

> 2026-11-07 更新：`FOUNDATION_E11_SWEEP` 已从事件目录删除。下文 E11 相关条目及替换测试为历史分析，不表示保留该事件；其他单位和枪械不受影响。

本文件回答“谁来，为什么是它”，用于后续事件内容审查。它不是 MTF 百科，也不是新的事件列表。

**当前状态边界：** DD-01 暂停 Nu-7 CBRN 独立事件并保留其任务配置方向；DD-02 暂缓独立 UIU；DD-07 暂停 QRT 独立事件。Eta-10 原方案与光学隔离提案均暂缓；V2 新增 MTF 不进入部署阵容，V1 MTF 精简审查现在优先进行。下方身份分数与冲突分析仍是研究材料，不构成最终 roster 或重开已批准决定。

## 1. 范围与证据边界

本矩阵收录 EVENT_DESIGN 当前实际使用或明确列入分支目录的 Foundation MTF、QRT 与 GOI。事件 ID 只用于引用，不在这里重写事件流程。Nu-7 分支和 GOC / Chaos 的行动方向属于任务配置，不是新的组织。

仓库中的设定依据 只说明当前仓库怎样描述单位。EVENT_DESIGN §3.1/§3.2 有“原著定位”表，但本轮没有重查 SCP Wiki；这些条目只能称为“仓库记录”，不能视为本轮确认的原著事实。EVENT_DESIGN 未建立某组织的职责时写明这一点。所有单位的研究状态均为 NOT RESEARCHED（未研究）。

本矩阵中的频率、复杂度、身份分和 SL 分是设计建议或初步审查，不是 M05 配置，也不构成最终 设定契合度、正典准确性 或 47 张事件卡的 KEEP/CUT 裁决。

分类：
- 基金会标准响应：基金会通用设施响应基准。
- 基金会专业 MTF：有明确威胁、情报、辖权或环境专长的单位。
- 基金会重型响应：营级/重型力量。
- 基金会快速响应：快速补位力量。
- GOI：基金会以外组织；组织内任务配置另列为任务配置（配置）。

触发来源标签：
- NATIVE_SL：SCP:SL 原生角色、门、发电机、Warhead、房间、物品、撤离等回合状态。
- CURRENT_EE_FACT：当前 EE/M01–M07 已有的可读事实；它仍不自动代表 M05 已能用它作资格条件。
- EVENT_DERIVED：由某 EventInstance 生成的实体、阶段或结果。
- PENDING_PROVIDER：当前没有已定义且可依赖的事实提供方。
- CUSTOM_SCENARIO：必须先由专门场景制造的对象或状态。

自然触发测试：
- STRONG：常见原生战况本身可触发。
- MODERATE：需要 EE 扩展阈值或聚合，但仍以真实回合状态为基础。
- WEAK：需要事件先创建主要目标。
- NONE：离开定制场景后基本没有任务对象。

使命身份辨识度评的是行为可识别度，不是设定契合度。SCP:SL 整合度 沿用 EVENT_GAMEPLAY_DESIGN 的 0–5 标尺。各卡分数均为 PROVISIONAL（暂定）。

## 2. 矩阵总览

### Foundation

| 单位 | 分类 | 主要使命 / 行动 | 频率 | 身份辨识度 / SCP:SL 整合度 | E11 替换测试 | 需要补充研究 |
|---|---|---|---|---:|---|---|
| Epsilon-11 | 标准响应 | 设施失控后的通用清扫 / 清剿（Sweep） | 常规（STANDARD）| 4 / 5 | 基准 | 是（YES）|
| Beta-7 | 专业 MTF | 控制并清除生化危害 / 净化（Cleanse） | 专业（SPECIALIST）| 5 / 4 | 否（NO）| 是（YES）|
| Eta-10 | 专业 MTF | 处置视觉认知危害 / 收容（Contain）；本项目旧方向已暂缓 | 专业（SPECIALIST）| 5 / 4 | 否（NO）| 是（YES）|
| Nu-7 | 重型响应 | 大规模武装战况下恢复设施控制 / 控制（Secure） | 专业（SPECIALIST）| 4 / 4 | 部分（PARTIALLY）| 是（YES）|
| Alpha-1 | 专业 MTF · 指挥安全 | 保障最高级指挥链 / 控制（Secure） | 专业（SPECIALIST）| 4 / 3 | 否（NO）| 是（YES）|
| Alpha-4 | 专业 MTF · 异常物流 | 拦截并回收异常运输物 / 回收（Recover） | 专业（SPECIALIST）| 4 / 2 | 部分（PARTIALLY）| 是（YES）|
| Alpha-9 | 专业 MTF · 人形异常协同 | 组织人形异常协同 / 护送（Escort） | 稀有（RARE）| 3 / 2 | 部分（PARTIALLY）| 是（YES）|
| Beta-1 | 专业 MTF · 反渗透 | 验证并遏止内部渗透 / 识别（Identify） | 专业（SPECIALIST）| 4 / 2 | 否（NO）| 是（YES）|
| Delta-5 | 专业 MTF · 深度掩护回收 | 抢先回收敌对组织争夺的目标 / 拦截（Intercept） | 专业（SPECIALIST）| 4 / 3 | 部分（PARTIALLY）| 是（YES）|
| Gamma-5 | 专业 MTF · 信息收容 | 阻断敏感信息扩散 / 误导（Deceive） | 专业（SPECIALIST）| 4 / 2 | 否（NO）| 是（YES）|
| Iota-10 | 专业 MTF · 管辖权移交 | 回收证据并移交执法管辖 / 回收（Recover） | 专业（SPECIALIST）| 4 / 2 | 部分（PARTIALLY）| 是（YES）|
| Kappa-10 | 专业 MTF · AIC / 网络异常 | 隔离具自主行为的网络异常 / 收容（Contain） | 稀有（RARE）| 4 / 1 | 否（NO）| 是（YES）|
| Lambda-5 | 专业 MTF · 现实异常 | 对现实/时空异常实施稳定作业 / 收容（Contain） | 稀有（RARE）| 3 / 1 | 部分（PARTIALLY）| 是（YES）|
| Mu-4 | 专业 MTF · 电子异常 | 回收并隔离异常电子设备 / 回收（Recover） | 专业（SPECIALIST）| 4 / 2 | 部分（PARTIALLY）| 是（YES）|
| Mu-13 | 专业 MTF · 非实体异常 | 追踪非实体目标并建立交战窗口 / 追踪（Track） | 稀有（RARE）| 3 / 1 | 否（NO）| 是（YES）|
| Omega-1 | 专业 MTF · 伦理审查执行 | 对获授权的高层违规实施问责 / 控制（Secure） | 稀有（RARE）| 4 / 2 | 否（NO）| 是（YES）|
| Psi-7 | 专业 MTF · 异常建筑 | 勘察并封控异常建筑 / 收容（Contain） | 稀有（RARE）| 4 / 2 | 部分（PARTIALLY）| 是（YES）|
| Sigma-9 | 专业 MTF · 空中支援 | 为地面单位标定空中支援 / 侦察（Observe） | 稀有（RARE）| 3 / 2 | 部分（PARTIALLY）| 是（YES）|
| Tau-5 | 专业 MTF · 奇术 / 灵能响应 | 处理奇术或灵能威胁 / 收容（Contain） | 稀有（RARE）| 4 / 1 | 否（NO）| 是（YES）|
| Theta-90 | 专业 MTF · 拓扑异常 | 标定并封闭异常拓扑路径 / 收容（Contain） | 稀有（RARE）| 3 / 1 | 否（NO）| 是（YES）|
| Zeta-9 | 专业 MTF · 地下行动 | 探查并标记地下路线 / 侦察（Observe） | 专业（SPECIALIST）| 4 / 3 | 部分（PARTIALLY）| 是（YES）|
| 基金会 QRT | 快速响应 | 在常规响应未到位时填补即时战力 / 防守（Defend） | 专业（SPECIALIST）| 1 / 3 | 是（YES）| 是（YES） |

Eta-5 和 Chi-7 仅在 EVENT_DESIGN §3.1/§3.2 的参考/分支目录中出现，没有当前事件卡；列入后文“仅作参考”，不计入 22 个活动身份条目。Nu-7 的六个分支也不重复计为组织。

### GOI / 外部组织

| 组织 | 当前 EE 任务配置 | 主要使命 / 行动 | 频率 | 身份辨识度 / SCP:SL 整合度 | 普通枪手替换测试 | 需要补充研究 |
|---|---|---|---|---:|---|---|
| GOC | 评估、设施突袭、生物样本回收、奇术打击 | 以组织化竞逐方式介入异常目标 / Interdict | 专业（SPECIALIST）| 3 / 3 | 部分（PARTIALLY）| 是（YES）|
| UIU | Investigation；另有 Chain UIU Biohybrid Raid | 依法取得异常案件证据与管辖 / 调查（Investigate） | 专业（SPECIALIST）| 2 / 3 | 是（YES）| 是（YES） |
| Chaos Insurgency | Alpha 重型突击、破坏小组 | 夺取或破坏基金会控制的设施资源 / 破坏（Sabotage） | 专业（SPECIALIST）| 2 / 4 | 部分（PARTIALLY）| 是（YES）|
| GRU-P | 合同介入 | 按合同取得指定异常目标 / 回收（Recover） | 稀有（RARE）| 3 / 3 | 是（YES）| 是（YES） |
| Serpent’s Hand | 异常救援 | 解救异常个体并建立撤离路径 / 救援（Rescue） | 专业（SPECIALIST）| 3 / 2 | 部分（PARTIALLY）| 是（YES）|
| 猩红之子教会（仓库事件用名） | 仪式 | 完成仪式阶段并维护仪式目标 / 坚守（Hold） | 稀有（RARE）| 2 / 1 | 部分（PARTIALLY）| 是（YES）|

这里的分数只反映当前事件稿能支持的身份区分。GOI 组织级行动教义 多数仍需 研究；普通枪手替换测试 为 YES/PARTIALLY 的项目不能仅凭阵营名称进入实现。

## 3. 评分与共用研究问题

身份分数：
- 5：不看名称也能从任务行为辨认。
- 4：任务职责和交互方式明显专业化。
- 3：职责合理，但与相邻单位有重叠。
- 2：主要靠任务文本区分。
- 1：主要靠名称、装备或颜色区分。
- 0：纯换皮。

SCP:SL 整合度：
- 5：自然 SL 状态即可支持。
- 4：只需轻量 EE 扩展。
- 3：有一个事件目标，但主要互动来自 SL 原生对象。
- 2：依赖多个插件生成对象/任务状态。
- 1：主要是插件独立小游戏。
- 0：与 SL 回合几乎无关。

所有卡共用以下七个待研究问题；每卡另列单位专属问题。
- R1：原著中该单位最核心的职责是什么？
- R2：当前 EE 使命是否过度游戏化？
- R3：SCP:SL 社区是否常用该单位名做类似玩法？
- R4：大型服务器如何实现类似单位？
- R5：玩家是否能区分它与 Epsilon-11（GOI 则与普通敌对武装）？
- R6：标志玩法是否容易拖局？
- R7：有没有更自然的 SL 原生机制承载它？
所有问题均为未回答，不能把仓库内容当成研究结果。

每个身份都应通过 EVENT_GAMEPLAY_DESIGN 的概念适配与玩法门槛，再进入外部研究和运行时门槛。共用 SpawnCoordinator、Containment、Recovery、Transport、Escort 或 Area Control 不构成换皮；部署原因、目标、信息、反制与成功含义相同才是身份碰撞。

## 4. 基金会身份卡

### Epsilon-11 — 常规设施响应基准

- 分类：基金会标准响应。事件：FOUNDATION_E11_SWEEP。
- 仓库中的设定依据：EVENT_DESIGN §3.1 将其记为基金会内部设施安全、标准协议失效或多重收容失效时的基准单位；本轮未复核该来源。
- 使命身份说明：在 Site-02 的常规收容与武装安全失效时恢复基础秩序，覆盖没有更专门单位负责的设施威胁。
- 自然部署触发条件：SCP 逃逸/存活、武装威胁、设施通道状态 [NATIVE_SL]；实际门槛和聚合 [CURRENT_EE_FACT/PENDING_PROVIDER]。自然触发测试：STRONG。
- 主要使命：清扫直接威胁并恢复通行安全。次要玩法动词 任务：护送可撤离人员；协助收容区控制。
- 范围之外：专门生化净化；证据管辖权争端；自主网络/现实异常；仅因“需要再来一波 MTF”刷新。
- 主要行动：Sweep；次要行动：Secure、Escort。标志性机制：基于真实设施路线的分区清扫与路线恢复。
- 行动原则：优先事项：清除阻碍回合安全的直接威胁；避免：分散追逐无关目标；升级条件：多区失控；撤出条件：基础设施秩序恢复且没有剩余任务。
- 部署 / 复杂度：STANDARD / STANDARD。
- 暂定使命身份辨识度：4/5；SCP:SL 整合度：5/5。E11 替换测试：基准，不适用。为何不能由 E11 替代：这是 E11 基线；专业单位必须在其普通清扫职责之外给出理由。
- Nearest Alternative：Nu-7 Infantry；E11 处理常规设施威胁，Nu-7 面向营级/大规模武装或设施失控。
- Custom Scenario Dependency LOW；Can Natural SL Support YES。研究状态：NOT RESEARCHED（未研究）；R1–R7；本单位问题：普通回合的“标准协议失效”应由哪些可观察状态定义？

### Beta-7 — 生化危害响应

- 分类：基金会专业 MTF。事件：FOUNDATION_BETA7_BIO；NU-7 CBRN 是近邻而非同组织。
- 仓库中的设定依据：EVENT_DESIGN §3.1 将其方向记为生物、化学、放射性危害的获取、收容与清理；本轮未复核原著。
- 使命身份说明：当危险在于污染或传播而不只是一个敌对角色时，限制危害扩散并完成清除/净化。
- 自然部署触发条件：049/049-2 与 M07 污染 WorldEffect [CURRENT_EE_FACT]；LCZ 设施污染/净化状态 [NATIVE_SL/CURRENT_EE_FACT]。自然触发测试：MODERATE。
- 主要使命：控制可传播的生化危害。次要玩法动词 任务：取样；清理污染区域。
- 范围之外：普通 SCP 清扫；以大量击杀替代净化；对一切 CBRN 事件自动拥有设施级战区指挥权。
- 主要行动：Cleanse；次要行动：Contain、Recover。标志性机制：读取 typed Biohazard/Contamination WorldEffect 并通过 Cleanse contract 净化。
- 行动原则：优先事项：阻断扩散再清除源头；避免：为追击离开污染边界；升级条件：污染超出可控区域；撤出条件：污染被清除或移交。
- 部署 / 复杂度：SPECIALIST / STANDARD。
- 暂定使命身份辨识度：5/5；SCP:SL 整合度：4/5。E11 替换测试：NO；为何不能由 E11 替代：E11 能参与战斗，但本任务要求识别、隔离和清除污染状态。
- Nearest Alternative：Nu-7 CBRN；Why This 单位 Instead：Beta-7 适合专业污染处置，Nu-7 CBRN 应体现武装/设施级 CBRN 行动；具体边界待研究。
- Custom Scenario Dependency LOW；Can Natural SL Support PARTIAL。研究状态：NOT RESEARCHED（未研究）；R1–R7；本单位问题：Beta-7 与 Nu-7 CBRN 的实际权限边界是什么？

### Eta-10 — 视觉危害处置

- 分类：基金会专业 MTF。事件：FOUNDATION_ETA10_VISUAL。
- 仓库中的设定依据：EVENT_DESIGN §3.1 将其定位为视觉认知危害、视觉模因和间接观察；本轮未复核原著。
- 使命身份说明：当观察行为本身构成危害时，安排安全观察、遮蔽与收容，而不是把危险实体当作普通目标追杀。
- 自然部署触发条件：SCP-096/173 live role [NATIVE_SL]；视觉危险是否正在影响人员 [PENDING_PROVIDER]。自然触发测试：MODERATE。
- 主要使命：控制危险观察路径并降低暴露。次要玩法动词 任务：识别受影响区域；引导人员避开危险视线。
- 范围之外：泛化 SCP 猎杀；把任何可见敌人都改造成视觉危害。
- 主要行动：Contain；次要行动：Observe、Evacuate。标志性机制：通过 1344/视线限制等现有游戏机制管理“看见目标”的风险。
- 行动原则：优先事项：先降低暴露；避免：无防护直视或无目的追击；升级条件：暴露区域扩大；撤出条件：危险观察链被切断。
- 部署 / 复杂度：SPECIALIST / STANDARD。
- 暂定使命身份辨识度：5/5；SCP:SL 整合度：4/5。E11 替换测试：NO；为何不能由 E11 替代：任务威胁来自观察条件，不能仅按武装威胁清扫。
- Nearest Alternative：E11；Why This 单位 Instead：只有在视觉危害本身构成目标时才选择 Eta-10。
- Custom Scenario Dependency LOW；Can Natural SL Support PARTIAL。研究状态：NOT RESEARCHED（未研究）；R1–R7；本单位问题：当前事件的视线目标和原版观察规则是否足以支撑该身份？

### Nu-7 — 营级重型响应（Parent 身份）

- 分类：基金会重型响应。事件：FOUNDATION_NU7_CBRN、FOUNDATION_NU7_INFANTRY_ASSAULT、FOUNDATION_NU7_ENGINEER_RESPONSE、FOUNDATION_NU7_NWS_SECURITY；HQ/Recon/Heavy Support 是 §3.2 中的设计负载标签。
- 仓库中的设定依据：EVENT_DESIGN §3.1/§3.2 将 Nu-7 记为营级武装力量并列出多分支编制；本轮未复核原著，也不把项目分支名当作原著正式编制。
- 使命身份说明：当 Site-02 已超出一支普通 MTF 小队可控范围时，按专业分支投入重型力量，恢复战区级设施控制。
- 自然部署触发条件：多名武装敌对人类/GOI 存活、门禁/核设施失控 [NATIVE_SL/CURRENT_EE_FACT]；规模阈值与多分支协同 [PENDING_PROVIDER]。自然触发测试：MODERATE。
- 主要使命：在大规模武装或设施级危机中恢复控制。次要玩法动词 任务：部署工程、CBRN、NWS 等分支；提供区域支援。
- 范围之外：作为比 E11 更强的常规刷怪波；把全部分支塞入小人口事件；每张 Nu-7 卡都做普通步兵清场。
- 主要行动：Secure；次要行动：Defend、Repair、Cleanse。标志性机制：依事件风险选择一个营级专业分支，而不是固定四人套装。
- 行动原则：优先事项：集中力量恢复关键设施/战区控制；避免：拆分成互不相关的小队；升级条件：普通响应失效且危机跨区域；撤出条件：战区职责结束或移交。
- 部署 / 复杂度：SPECIALIST / COMPLEX。
- 暂定使命身份辨识度：4/5；SCP:SL 整合度：4/5。E11 替换测试：PARTIALLY；为何不能由 E11 替代：E11 可作基础清扫，但 Nu-7 的部署理由是规模和分支能力，不是单纯换重武器。
- Nearest Alternative：E11；Why This 单位 Instead：只在危机规模、区域和支援资源足以证明营级力量时用 Nu-7。
- Custom Scenario Dependency MEDIUM；Can Natural SL Support PARTIAL。研究状态：NOT RESEARCHED（未研究）；R1–R7；本单位问题：仓库所列营级资产在 SL 中可用哪些真实机制表达，而不伪造载具？

### Alpha-1 — 指挥安全

- 分类：基金会专业 MTF · 指挥安全。事件：FOUNDATION_ALPHA1_COMMAND。
- 仓库中的设定依据：EVENT_DESIGN §3.1 记为向 O5 直接报告的高保密行动；Site-02 指挥安全是项目适配，未作原著复核。
- 使命身份说明：在指挥链面临明确夺权、失联或高价值威胁时保护授权链与关键人员，而不是替代设施守军。
- 自然部署触发条件：Warhead 状态、可观察的指挥/管理角色 [NATIVE_SL]；指挥链受损/授权关系 [PENDING_PROVIDER]。自然触发测试：WEAK。
- 主要使命：保证关键指挥链继续可用。次要玩法动词 任务：保护授权目标；确认控制权归属。
- 范围之外：普通 SCP 搜索；没有指挥链威胁时作为精英步兵；仅因高层角色在线就自动部署。
- 主要行动：Secure；次要行动：Identify、Defend。标志性机制：授权核验后转移或保护明确的指挥权限。
- 行动原则：优先事项：保护授权链；避免：为普通战斗追击离开保护对象；升级条件：控制链被夺取或关键节点失效；撤出条件：指挥控制恢复。
- 部署 / 复杂度：SPECIALIST / COMPLEX。
- 暂定使命身份辨识度：4/5；SCP:SL 整合度：3/5。E11 替换测试：NO；为何不能由 E11 替代：E11 保设施安全，Alpha-1 的任务对象是明确授权的指挥链。
- Nearest Alternative：Omega-1；Why This 单位 Instead：本任务保护指挥连续性；伦理问责归 Omega-1。
- Custom Scenario Dependency MEDIUM；Can Natural SL Support PARTIAL。研究状态：NOT RESEARCHED（未研究）；R1–R7；本单位问题：Site-02 可观察到哪些可信的指挥授权事实？

### Alpha-4 — 异常运输回收

- 分类：基金会专业 MTF · 异常物流。事件：FOUNDATION_ALPHA4_COURIER。
- 仓库中的设定依据：EVENT_DESIGN §3.1 将其关联异常邮政/包裹的追踪、拦截和回收，并明确 Site-02 玩法是 项目改编；未复核原著。
- 使命身份说明：异常物已经进入运输链或被转移时追踪其流向、拦截载荷并保持可验证的交接链。
- 自然部署触发条件：拾取物/包裹持有与门区路线 [NATIVE_SL]；特定异常物品身份、运输来源 [EVENT_DERIVED/PENDING_PROVIDER]。自然触发测试：WEAK。
- 主要使命：拦截并回收具有运输链的异常载荷。次要玩法动词 任务：追踪持有人；交付至指定安全点。
- 范围之外：任意 SCP 物品搜集；一般人员护送；没有运输来源的区域清扫。
- 主要行动：Recover；次要行动：Track、Transport。标志性机制：具有来源与持有者变化记录的载荷移交链。
- 行动原则：优先事项：先定位载荷与当前持有人；避免：为普通战斗丢失交接路线；升级条件：载荷被敌方转移；撤出条件：载荷交接完成。
- 部署 / 复杂度：SPECIALIST / STANDARD。
- 暂定使命身份辨识度：4/5；SCP:SL 整合度：2/5。E11 替换测试：PARTIALLY；为何不能由 E11 替代：E11 能保护运输，但 Alpha-4 任务围绕异常载荷来源和流向。
- Nearest Alternative：Iota-10；Why This 单位 Instead：Alpha-4 回收异常货物，Iota-10 接管执法证据与法定管辖。
- Custom Scenario Dependency MEDIUM；Can Natural SL Support PARTIAL。研究状态：NOT RESEARCHED（未研究）；R1–R7；本单位问题：邮件/包裹设定应保留到何种程度才不脱离 Site-02？

### Alpha-9 — 人形异常协同

- 分类：基金会专业 MTF · 人形异常协同。事件：FOUNDATION_ALPHA9_SURFACE。
- 仓库中的设定依据：EVENT_DESIGN §3.1 将其记为训练并部署人形 SCP 的现场力量；本项目使用 Tutorial/异常承载是适配，未复核原著。
- 使命身份说明：当某个可沟通的人形异常被授权参与任务时，管理其协同行动、目标边界与安全撤离。
- 自然部署触发条件：活着的可合作异常目标 [PENDING_PROVIDER/CUSTOM_SCENARIO]；普通 SCP live role 不足以证明可合作。自然触发测试：WEAK。
- 主要使命：与已授权的人形异常协同完成有限目标。次要玩法动词 任务：保护异常参与者；控制协同边界。
- 范围之外：把任意 SCP 自动当盟友；普通地表清扫；用玩家阵营颜色代替明确授权。
- 主要行动：Escort；次要行动：Defend、Secure。标志性机制：可撤销的合作授权与目标边界；当前 事件包/M07 handoff 不存在。
- 行动原则：优先事项：保持任务目标与合作对象安全；避免：将合作对象当普通增援；升级条件：合作授权或安全边界失效；撤出条件：合作目标完成或授权撤回。
- 部署 / 复杂度：RARE / COMPLEX。
- 暂定使命身份辨识度：3/5；SCP:SL 整合度：2/5。E11 替换测试：PARTIALLY；为何不能由 E11 替代：E11 可护送，但人形异常协作授权是本单位存在理由。
- Nearest Alternative：E11；Why This 单位 Instead：只有可合作异常本身是任务核心才使用 Alpha-9。
- Custom Scenario Dependency HIGH；Can Natural SL Support NO。研究状态：NOT RESEARCHED（未研究）；R1–R7；本单位问题：如何在不把“异常”泛化为盟友的前提下表达协作许可？

### Beta-1 — 反渗透

- 分类：基金会专业 MTF · 反渗透。事件：FOUNDATION_BETA1_COUNTERINFILTRATION。
- 仓库中的设定依据：EVENT_DESIGN §3.1 将其职责记为基金会内部渗透、间谍和泄密处置；本轮未复核原著。
- 使命身份说明：在有可核查线索指向内部渗透时验证身份、限制接触并封存泄漏证据。
- 自然部署触发条件：可疑记录/终端与不同阵营身份 [NATIVE_SL/CURRENT_EE_FACT]；“已确认渗透者”不能由位置或角色单独推断 [PENDING_PROVIDER]。自然触发测试：WEAK。
- 主要使命：识别并限制有证据支持的内部渗透。次要玩法动词 任务：保全泄露记录；拘捕已确认目标。
- 范围之外：无证据逮捕普通基金会人员；通用情报收集；对一切 GOI 交战。
- 主要行动：Identify；次要行动：Investigate、Capture。标志性机制：先取证、后确认、再限制目标的分阶段证据门槛。
- 行动原则：优先事项：保全证据并避免误捕；避免：未授权拘留；升级条件：证据确认泄露路径；撤出条件：目标与信息链均被控制。
- 部署 / 复杂度：SPECIALIST / COMPLEX。
- 暂定使命身份辨识度：4/5；SCP:SL 整合度：2/5。E11 替换测试：NO；为何不能由 E11 替代：清扫不要求调查内部身份和泄露证据；若无证据验证流程则身份不成立。
- Nearest Alternative：Gamma-5；Why This 单位 Instead：Beta-1 找出渗透源，Gamma-5 限制信息传播和误导外部认知。
- Custom Scenario Dependency HIGH；Can Natural SL Support PARTIAL。研究状态：NOT RESEARCHED（未研究）；R1–R7；本单位问题：玩家可读线索如何支持合理怀疑而不靠隐藏脚本判凶？

### Delta-5 — 深度掩护目标回收

- 分类：基金会专业 MTF · 深度掩护回收。事件：FOUNDATION_DELTA5_SWEEP。
- 仓库中的设定依据：EVENT_DESIGN §3.1 记为深度掩护并抢先回收其他 GOI 关注的异常；未复核原著。
- 使命身份说明：在敌对组织也正在争夺同一异常目标时，以低可见度行动抢先取得目标并退出争夺区。
- 自然部署触发条件：敌对 GOI 玩家/目标 [CURRENT_EE_FACT]；目标异常物被标记或转移 [EVENT_DERIVED/PENDING_PROVIDER]。自然触发测试：MODERATE。
- 主要使命：在敌方回收前抢先取得指定异常目标。次要玩法动词 任务：追踪转移；避开无关交战。
- 范围之外：区域清场；普通物资搜集；与 Alpha-4 相同的任何包裹运输任务。
- 主要行动：Intercept；次要行动：Recover、Extract。标志性机制：目标争夺与持有权变化，而非清理一个静态区域。
- 行动原则：优先事项：抢占指定目标；避免：为消灭所有敌人暴露掩护；升级条件：目标持有权转向竞争方；撤出条件：目标安全撤出。
- 部署 / 复杂度：SPECIALIST / STANDARD。
- 暂定使命身份辨识度：4/5；SCP:SL 整合度：3/5。E11 替换测试：PARTIALLY；为何不能由 E11 替代：E11 清除威胁，Delta-5 处理双方争夺的单一回收目标。
- Nearest Alternative：Alpha-4；Why This 单位 Instead：敌对 GOI 争夺异常目标时用 Delta-5；可追溯运输载荷才偏向 Alpha-4。
- Custom Scenario Dependency MEDIUM；Can Natural SL Support PARTIAL。研究状态：NOT RESEARCHED（未研究）；R1–R7；本单位问题：深度掩护如何通过 SL 原生身份/路线反馈给玩家？

### Gamma-5 — 信息控制

- 分类：基金会专业 MTF · 信息收容。事件：FOUNDATION_GAMMA5_AP5。
- 仓库中的设定依据：EVENT_DESIGN §3.1 将其任务记为阻断异常知识/事件信息扩散并使用记忆处理或误导；未复核原著。
- 使命身份说明：危险在于信息继续传播时，控制传播路径、隔离信息并用可识别的误导降低外泄风险。
- 自然部署触发条件：Intercom、录音/终端等原生传播对象 [NATIVE_SL]；异常信息是否已传播 [PENDING_PROVIDER]。自然触发测试：WEAK。
- 主要使命：阻断敏感异常信息扩散。次要玩法动词 任务：限制传播媒介；恢复安全信息状态。
- 范围之外：查明谁是内鬼；普通终端维修；单纯广播成功文本。
- 主要行动：Deceive；次要行动：Contain、Disable。标志性机制：真假信息争夺及有成本的传播控制；不把普通 Hint 文案冒充信息玩法。
- 行动原则：优先事项：限制传播范围；避免：为追逐个人而放任广播/记录传播；升级条件：新传播节点出现；撤出条件：传播媒介被隔离或信息风险解除。
- 部署 / 复杂度：SPECIALIST / COMPLEX。
- 暂定使命身份辨识度：4/5；SCP:SL 整合度：2/5。E11 替换测试：NO；为何不能由 E11 替代：E11 保护设施，Gamma-5 的对象是信息流本身。
- Nearest Alternative：Beta-1；Why This 单位 Instead：信息已泄露时控制传播用 Gamma-5，追查泄漏者用 Beta-1。
- Custom Scenario Dependency HIGH；Can Natural SL Support PARTIAL。研究状态：NOT RESEARCHED（未研究）；R1–R7；本单位问题：能否让玩家在游戏内辨认真实传播与误导，而不是读取后台状态？

### Iota-10 — 执法辖权与证据移交

- 分类：基金会专业 MTF · 管辖权移交。事件：FOUNDATION_IOTA10_JURISDICTION。
- 仓库中的设定依据：EVENT_DESIGN §3.1 将其记为卧底执法及异常证据管辖移交；未复核原著。
- 使命身份说明：当异常案件落入可识别的执法/证据争端时，取得证据并完成可追溯的保管权移交。
- 自然部署触发条件：Pickup、Keycard、证据物及敌对持有人 [NATIVE_SL]；合法管辖权/移交对象 [EVENT_DERIVED/PENDING_PROVIDER]。自然触发测试：WEAK。
- 主要使命：将案件证据移交至指定管辖方。次要玩法动词 任务：从敌对持有人取回；保护证物完整。
- 范围之外：追捕所有犯罪玩家；异常包裹常规运输；未授权的内部伦理审查。
- 主要行动：Recover；次要行动：Secure、Transport。标志性机制：有持有人和交接记录的证据保管链。
- 行动原则：优先事项：证据完整和合法移交；避免：为击杀改变证物状态；升级条件：证物被夺或保管链断裂；撤出条件：接收方确认接管。
- 部署 / 复杂度：SPECIALIST / STANDARD。
- 暂定使命身份辨识度：4/5；SCP:SL 整合度：2/5。E11 替换测试：PARTIALLY；为何不能由 E11 替代：E11 可守护区域，但本任务胜负取决于证据保管与辖权转移。
- Nearest Alternative：Alpha-4；Why This 单位 Instead：执法案件证据用 Iota-10，异常运输货物用 Alpha-4。
- Custom Scenario Dependency MEDIUM；Can Natural SL Support PARTIAL。研究状态：NOT RESEARCHED（未研究）；R1–R7；本单位问题：原生物品能否承载足够清晰的证据身份和交接反馈？

### Kappa-10 — AIC/网络异常

- 分类：基金会专业 MTF · AIC / 网络异常。事件：FOUNDATION_KAPPA10_CYBER_ANOMALY。
- 仓库中的设定依据：EVENT_DESIGN §3.1 将其记为 AIC 与研究人员处理网络/电子异常；未复核原著。
- 使命身份说明：只有当系统中存在可识别的自主智能或网络异常实体时，隔离该会话并验证其状态。
- 自然部署触发条件：SCP-079 原生存在 [NATIVE_SL]；独立 AIC/session 身份 [PENDING_PROVIDER]。自然触发测试：WEAK。
- 主要使命：隔离自主网络异常。次要玩法动词 任务：验证身份；保护受影响的网络节点。
- 范围之外：普通 Intercom/Workstation 故障；把任何终端故障称为 AIC；一般 IT 支援。
- 主要行动：Contain；次要行动：Identify、Disable。标志性机制：有来源认证、隔离与验证步骤的 AIC 会话对象；Provider 尚未定义。
- 行动原则：优先事项：隔离明确会话而非盲目断电；避免：破坏无关设施；升级条件：会话跨节点扩散；撤出条件：会话被安全封存。
- 部署 / 复杂度：RARE / COMPLEX。
- 暂定使命身份辨识度：4/5；SCP:SL 整合度：1/5。E11 替换测试：NO；为何不能由 E11 替代：清扫小队无法证明或隔离 AIC 会话。
- Nearest Alternative：Mu-4；Why This 单位 Instead：只有具自主行为的会话而非单个异常电子设备时选 Kappa-10。
- Custom Scenario Dependency HIGH；Can Natural SL Support NO。研究状态：NOT RESEARCHED（未研究）；R1–R7；本单位问题：SCP:SL 可感知的 AIC 载体与会话证据是什么？

### Lambda-5 — 现实/时空异常

- 分类：基金会专业 MTF · 现实异常。事件：FOUNDATION_LAMBDA5_REALITY_STABILIZATION。
- 仓库中的设定依据：EVENT_DESIGN §3.1 将其记为不稳定现实、空间/时间异常应对；未复核原著。
- 使命身份说明：在现实或时空结构异常可见地改变路径/空间关系时，识别受影响边界并执行稳定作业。
- 自然部署触发条件：房间/路径 [NATIVE_SL]；Reality instability node 与稳定状态 [CUSTOM_SCENARIO/PENDING_PROVIDER]。自然触发测试：NONE。
- 主要使命：稳定明确的现实/时空异常区域。次要玩法动词 任务：标定边界；维持安全路线。
- 范围之外：普通房间导航；没有玩家可见变化的抽象稳定指数；把门/传送器故障自动称作现实异常。
- 主要行动：Contain；次要行动：Observe、Secure。标志性机制：可见空间路径变化与分区稳定；当前节点是定制场景概念。
- 行动原则：优先事项：先确认异常边界；避免：在边界未知时分散人员；升级条件：路径变化扩大；撤出条件：区域恢复或被封控。
- 部署 / 复杂度：RARE / RARE。
- 暂定使命身份辨识度：3/5；SCP:SL 整合度：1/5。E11 替换测试：PARTIALLY；为何不能由 E11 替代：E11 可处理封锁，但不能解释异常空间结构。
- Nearest Alternative：Theta-90；Why This 单位 Instead：现实/时空效应本身用 Lambda-5，异常拓扑路径结构用 Theta-90。
- Custom Scenario Dependency HIGH；Can Natural SL Support NO。研究状态：NOT RESEARCHED（未研究）；R1–R7；本单位问题：该任务能否利用地图路径变化让玩家直接感知异常？

### Mu-4 — 异常电子设备

- 分类：基金会专业 MTF · 电子异常。事件：FOUNDATION_MU4_CYBER_RESPONSE。
- 仓库中的设定依据：EVENT_DESIGN §3.1 将其记为异常电子设备、传输和网络事件处置；未复核原著。
- 使命身份说明：当异常集中在一个可搬运或可隔离的电子设备/传输载体时，取回设备并恢复安全通信。
- 自然部署触发条件：Intercom/Workstation/电子设备原生交互 [NATIVE_SL]；异常设备身份 [EVENT_DERIVED/PENDING_PROVIDER]。自然触发测试：WEAK。
- 主要使命：回收并隔离异常电子载体。次要玩法动词 任务：恢复安全传输；交接模块。
- 范围之外：普通终端故障排查；具自主意志的 AIC 会话；房间级系统接管。
- 主要行动：Recover；次要行动：Disable、Restore。标志性机制：携带式电子模块与可见的节点交换/恢复。
- 行动原则：优先事项：找到载体并切断传播；避免：同时操作无关终端；升级条件：载体转移或传输继续；撤出条件：载体封存且通信恢复。
- 部署 / 复杂度：SPECIALIST / STANDARD。
- 暂定使命身份辨识度：4/5；SCP:SL 整合度：2/5。E11 替换测试：PARTIALLY；为何不能由 E11 替代：E11 可看守设备，Mu-4 的主要工作是处理异常设备本身。
- Nearest Alternative：Kappa-10；Why This 单位 Instead：物理设备异常用 Mu-4，自主会话/网络实体用 Kappa-10。
- Custom Scenario Dependency MEDIUM；Can Natural SL Support PARTIAL。研究状态：NOT RESEARCHED（未研究）；R1–R7；本单位问题：当前两类电子异常能否形成不同的玩家交互，而非同一终端搬运任务？

### Mu-13 — 无形/非实体异常

- 分类：基金会专业 MTF · 非实体异常。事件：FOUNDATION_MU13_INCORPOREAL。
- 仓库中的设定依据：EVENT_DESIGN §3.1 将其记为无形、非实体、具有智能或适应性的异常应对；未复核原著。
- 使命身份说明：追踪无法持续被看见或直接命中的目标，通过可观察线索建立短暂定位/交战窗口。
- 自然部署触发条件：普通 SCP live role 不表达无形状态 [NATIVE_SL不足]；无形目标与锚点 [CUSTOM_SCENARIO/PENDING_PROVIDER]。自然触发测试：NONE。
- 主要使命：追踪非实体目标并建立可处置窗口。次要玩法动词 任务：识别活动锚点；封控移动路线。
- 范围之外：普通 SCP 清扫；用隐藏脚本让玩家猜目标位置；无视觉/声音反馈的后台追踪任务。
- 主要行动：Track；次要行动：Observe、Contain。标志性机制：由可感知线索显现目标窗口；必须解决定制目标可见性。
- 行动原则：优先事项：收集线索再交战；避免：无线索地持续攻击；升级条件：锚点变化或目标转移；撤出条件：目标被固定或窗口关闭。
- 部署 / 复杂度：RARE / RARE。
- 暂定使命身份辨识度：3/5；SCP:SL 整合度：1/5。E11 替换测试：NO；为何不能由 E11 替代：普通清扫不能命中/定位一个非实体目标。
- Nearest Alternative：Theta-90；Why This 单位 Instead：目标是具智能的非实体个体时才选 Mu-13，结构性空间路径异常归 Theta-90。
- Custom Scenario Dependency HIGH；Can Natural SL Support NO。研究状态：NOT RESEARCHED（未研究）；R1–R7；本单位问题：怎样用 SL 现有声音、物件或可视状态让目标线索公平可读？

### Omega-1 — 伦理委员会问责

- 分类：基金会专业 MTF · 伦理审查执行。事件：FOUNDATION_OMEGA1_ETHICS_REVIEW。
- 仓库中的设定依据：EVENT_DESIGN §3.1 将其记为向 Ethics Committee 负责、处置经判定不道德的基金会高层；未复核原著。
- 使命身份说明：仅在已有授权和证据指向基金会内部严重违规时，取得记录并执行正式问责/移交。
- 自然部署触发条件：基金会人员/实验记录载体 [NATIVE_SL]；伦理授权与违规认定 [PENDING_PROVIDER]。自然触发测试：WEAK。
- 主要使命：执行经授权的伦理问责。次要玩法动词 任务：取得实验记录；移交被问责人员。
- 范围之外：SCP 猎杀；凭职位直接拘捕；未经授权处理一般内部争执。
- 主要行动：Secure；次要行动：Investigate、Capture。标志性机制：授权令牌解锁调查与拘留阶段。
- 行动原则：优先事项：验证授权；避免：未授权先拘留；升级条件：证据达到授权条件；撤出条件：人员/记录已交接或授权撤回。
- 部署 / 复杂度：RARE / COMPLEX。
- 暂定使命身份辨识度：4/5；SCP:SL 整合度：2/5。E11 替换测试：NO；为何不能由 E11 替代：E11 保护设施，Omega-1 的对象是经授权的内部问责。
- Nearest Alternative：Alpha-1；Why This 单位 Instead：伦理违规问责归 Omega-1，指挥安全归 Alpha-1。
- Custom Scenario Dependency HIGH；Can Natural SL Support PARTIAL。研究状态：NOT RESEARCHED（未研究）；R1–R7；本单位问题：玩家如何区分正式伦理授权与普通高层身份？

### Psi-7 — 异常建筑

- 分类：基金会专业 MTF · 异常建筑。事件：FOUNDATION_PSI7_ENGINEERING。
- 仓库中的设定依据：EVENT_DESIGN §3.1 将其记为调查、收容或拆除异常建筑，尤其居民建筑；Site-02 房间群是项目适配，未复核原著。
- 使命身份说明：目标本身是具有异常行为的建筑/结构时，勘察其范围并封控或拆除异常部分。
- 自然部署触发条件：真实房间与门结构 [NATIVE_SL]；异常建筑属性/范围 [CUSTOM_SCENARIO/PENDING_PROVIDER]。自然触发测试：WEAK。
- 主要使命：封控异常建筑结构。次要玩法动词 任务：定位结构范围；拆除或禁用危险节点。
- 范围之外：普通发电机维修；一般门禁恢复；把普通房间集合改名为异常建筑。
- 主要行动：Contain；次要行动：Investigate、Disable。标志性机制：结构范围影响行动路线，调查结果改变可用路径。
- 行动原则：优先事项：先确定结构边界；避免：未知房间内无计划推进；升级条件：结构影响扩散；撤出条件：结构封控/拆除完成。
- 部署 / 复杂度：RARE / COMPLEX。
- 暂定使命身份辨识度：4/5；SCP:SL 整合度：2/5。E11 替换测试：PARTIALLY；为何不能由 E11 替代：E11 可进入房间，但不能替代对异常建筑本体的勘察和处理。
- Nearest Alternative：Nu-7 Engineer；Why This 单位 Instead：异常建筑行为用 Psi-7，普通门/发电机和设施节点修复用 Nu-7 Engineer。
- Custom Scenario Dependency HIGH；Can Natural SL Support NO。研究状态：NOT RESEARCHED（未研究）；R1–R7；本单位问题：Site-02 的真实房间/门能否让“建筑本体异常”而非单纯维修变得可感知？

### Sigma-9 — 空中支援标定

- 分类：基金会专业 MTF · 空中支援。事件：FOUNDATION_SIGMA9_RECON。
- 仓库中的设定依据：EVENT_DESIGN §3.1 将其记为空中支援与空中异常作战；空袭由插件模拟是明确 项目改编，未复核原著。
- 使命身份说明：为地面行动提供有条件、有目标区的远程空中支援，而不是把一支侦察步兵队改名为空军。
- 自然部署触发条件：Surface 区域与地面冲突 [NATIVE_SL]；空中平台/打击效果 [CUSTOM_SCENARIO]。自然触发测试：WEAK。
- 主要使命：标定并协调一次明确的空中支援窗口。次要玩法动词 任务：观察目标区；传达打击后状态。
- 范围之外：室内侦察；可驾驶飞机承诺；无目标反馈的空袭数值增益。
- 主要行动：Observe；次要行动：Interdict、Secure。标志性机制：可视标定区与有延迟/反制窗口的支援效果；现稿插件模拟。
- 行动原则：优先事项：提供有效标定；避免：在友军/目标不明时请求打击；升级条件：地面威胁超出本队控制；撤出条件：支援窗口关闭。
- 部署 / 复杂度：RARE / STANDARD。
- 暂定使命身份辨识度：3/5；SCP:SL 整合度：2/5。E11 替换测试：PARTIALLY；为何不能由 E11 替代：只有远程支援窗口本身是任务对象时，Sigma-9 才有理由出现。
- Nearest Alternative：Nu-7 Recon/Support；Why This 单位 Instead：空中支援概念用 Sigma-9，地面标记/通信支援可归 Nu-7 分支。
- Custom Scenario Dependency HIGH；Can Natural SL Support NO。研究状态：NOT RESEARCHED（未研究）；R1–R7；本单位问题：如何让玩家看见目标标记、支援到达和效果边界？

### Tau-5 — 奇术/灵能响应

- 分类：基金会专业 MTF · Rare Specialist。事件：FOUNDATION_TAU5_RECURSION。
- 仓库中的设定依据：EVENT_DESIGN §3.1 将其描述为不死半机械克隆体并关联奇术/灵能威胁；复生事件是项目适配，本轮未复核原著。
- 使命身份说明：仅当威胁确属奇术/灵能并超出常规响应时投入高成本专队；复生规则不能代替任务身份。
- 自然部署触发条件：当前原生 SCP/回合状态不足以证明奇术/灵能节点 [CUSTOM_SCENARIO/PENDING_PROVIDER]。自然触发测试：NONE。
- 主要使命：处理被确认的奇术/灵能威胁。次要玩法动词 任务：控制异常区域；在高危窗口内完成目标。
- 范围之外：普通 MTF 增援；把复活次数当作唯一玩法；没有奇术目标的通用清场。
- 主要行动：Contain；次要行动：Interdict、Extract。标志性机制：在明确奇术目标下使用受限的重复投入/再进入；不把“不死”本身当任务玩法。
- 行动原则：优先事项：先处置威胁源；避免：消耗重入机会打普通战斗；升级条件：奇术威胁扩张；撤出条件：目标封控或可安全移交。
- 部署 / 复杂度：RARE / RARE。
- 暂定使命身份辨识度：4/5；SCP:SL 整合度：1/5。E11 替换测试：NO；为何不能由 E11 替代：只有奇术/灵能目标与高风险再投入机制成立时，普通清扫单位不能替代。
- Nearest Alternative：Lambda-5；Why This 单位 Instead：奇术/灵能敌对源用 Tau-5，现实/时空稳定作业用 Lambda-5。
- Custom Scenario Dependency HIGH；Can Natural SL Support NO。研究状态：NOT RESEARCHED（未研究）；R1–R7；本单位问题：怎样在不靠死亡/复生惩罚拖局的情况下体现其任务身份？

### Theta-90 — 拓扑/几何异常

- 分类：基金会专业 MTF · Rare Specialist。事件：FOUNDATION_THETA90_TOPOLOGY。
- 仓库中的设定依据：EVENT_DESIGN §3.1 将其记为异常拓扑、几何和时空结构；未复核原著。
- 使命身份说明：当路径关系本身异常改变时标定、验证并关闭拓扑路径。
- 自然部署触发条件：房间、门与路线 [NATIVE_SL]；循环走廊/有序路径标记 [CUSTOM_SCENARIO/PENDING_PROVIDER]。自然触发测试：NONE。
- 主要使命：识别并封闭异常拓扑路线。次要玩法动词 任务：验证路径顺序；保护标定点。
- 范围之外：普通导航任务；把地图循环或迷路直接称为拓扑异常；重复 Lambda-5 的现实稳定节点。
- 主要行动：Contain；次要行动：Observe、Disable。标志性机制：路径顺序验证与拓扑闭合。
- 行动原则：优先事项：验证路线闭环条件；避免：把单一错误标记当成功；升级条件：新路径关系出现；撤出条件：路径恢复。
- 部署 / 复杂度：RARE / RARE。
- 暂定使命身份辨识度：3/5；SCP:SL 整合度：1/5。E11 替换测试：NO；为何不能由 E11 替代：E11 不处理空间路径关系本身异常。
- Nearest Alternative：Lambda-5；Why This 单位 Instead：明确路径/几何结构异常用 Theta-90，现实状态失稳用 Lambda-5。
- Custom Scenario Dependency HIGH；Can Natural SL Support NO。研究状态：NOT RESEARCHED（未研究）；R1–R7；本单位问题：有序路径标记能否让玩家理解拓扑变化而不只是在找点？

### Zeta-9 — 地下渗透/探查

- 分类：基金会专业 MTF · 地下行动。事件：FOUNDATION_ZETA9_MOLE_RATS。
- 仓库中的设定依据：EVENT_DESIGN 当前卡把任务放在 HCZ 地下区域；仓库 §3.1 没有足以确认其更广原著职责的描述，故不补写原著设定。
- 使命身份说明：当危险或路线位于地下区域、上层响应无法直接确认时，探查地下路径并将路线/状态带回。
- 自然部署触发条件：HCZ/EZ/LCZ 房间与通道 [NATIVE_SL]；地下异常位置标记/特定深层任务 [EVENT_DERIVED/PENDING_PROVIDER]。自然触发测试：MODERATE。
- 主要使命：探查并标记地下路线。次要玩法动词 任务：报告阻断点；带回定位信息。
- 范围之外：通用 HCZ 清场；普通房间巡逻；需要完全自定义地图才能行动的任务却不标明。
- 主要行动：Observe；次要行动：Track、Investigate。标志性机制：深入路线上的连续勘察与可交接的路线信息。
- 行动原则：优先事项：建立连续路线图；避免：丢失定位物后盲目推进；升级条件：返回通路被切断；撤出条件：路线情报已交回或危险超出探查范围。
- 部署 / 复杂度：SPECIALIST / STANDARD。
- 暂定使命身份辨识度：4/5；SCP:SL 整合度：3/5。E11 替换测试：PARTIALLY；为何不能由 E11 替代：E11 清理已知危险，Zeta-9 的当前项目身份是未知地下路线探查。
- Nearest Alternative：Nu-7 Engineer；Why This 单位 Instead：未知地下路径信息用 Zeta-9，确认的设施损坏修复用 Nu-7 Engineer。
- Custom Scenario Dependency MEDIUM；Can Natural SL Support PARTIAL。研究状态：NOT RESEARCHED（未研究）；R1–R7；本单位问题：现有设施纵深是否足够支持“地下探查”而不虚构新区域？

### Foundation QRT — 快速反应部队

- 分类：基金会快速响应。事件：FOUNDATION_QRT。
- 仓库中的设定依据：仓库只将 QRT 作为快速响应力量，没有提供足以证明其独立组织职责的材料。
- 使命身份说明：当前稿中的 QRT 是快速补充可用战力；若没有更具体的任务对象，它只是通用 MTF reinforcements，不构成独立身份。
- 自然部署触发条件：可用 Spectator、当前危机等级/事件资格 [CURRENT_EE_FACT/PENDING_PROVIDER]。自然触发测试：MODERATE。
- 主要使命：在明确危机中快速填补响应缺口。次要玩法动词 任务：保护关键通道；向专队移交。
- 范围之外：任何局势都能刷出的额外枪手；以“QRT”命名 E11/普通增援；无危机对象的独立行动。
- 主要行动：Defend；次要行动：Secure、Escort。标志性机制：NEEDS DESIGN；需要定义区别于 M02 增援的独立响应触发/任务。
- 行动原则：优先事项：支援明确缺口；避免：脱离被支援单位单独开新战线；升级条件：被支援目标失守；撤出条件：专队接管或缺口关闭。
- 部署 / 复杂度：SPECIALIST / LIGHT。
- 暂定使命身份辨识度：1/5；SCP:SL 整合度：3/5。E11 替换测试：YES；Why Not ordinary Foundation reinforcement：当前卡没有说明 QRT 特有的任务对象/权限/机制；名称替换后仍完全成立。
- Nearest Alternative：E11 / M02 reinforcement；Why This 单位 Instead：只有明确的即时任务授权或独立响应能力才足以选 QRT，目前未建立。
- Custom Scenario Dependency LOW；Can Natural SL Support YES。研究状态：NOT RESEARCHED（未研究）；R1–R7；本单位问题：QRT 在项目语境中是独立单位、临时值勤组还是普通增援标签？

## 5. Nu-7 上级单位行动教义与任务配置

Nu-7 是一个 Parent 身份。以下六项是项目 任务配置，不是六个不同组织；§3.2 所列 HQ、Recon/Support、Heavy Support 也是项目分支/负载名称，不能宣称为原著正式命名。

### NU7_CBRN

DD-01 保留 CBRN 任务配置、暂停 `FOUNDATION_NU7_CBRN` 独立事件。此身份分析不批准它附着到哪项任务；既有 049/049-2 数量阈值不得替代独立 Environmental Hazard 事实，具体事实边界见 DD-04。

- 分类：Nu-7 任务配置 · CBRN。事件：FOUNDATION_NU7_CBRN。
- 仓库中的设定依据：§3.2 关联 049-2、SCP-244、污染区与样本状态；未复核原著。
- 使命身份说明：在武装 CBRN 风险和设施战况并存时，以战区规模控制污染源、区域和样本。
- 自然部署触发条件：049-2、SCP-244/门区 [NATIVE_SL/CURRENT_EE_FACT]；大规模区域危险/样本状态 [PENDING_PROVIDER]。自然触发测试：MODERATE。
- 主要使命：在受武装威胁区域控制 CBRN 危害。次要玩法动词 任务：封控污染区；保护样本/路线。
- 范围之外：替代 Beta-7 的专业净化身份；无污染条件的普通步兵清场。
- 主要行动：Cleanse；次要行动：Secure、Recover。标志性机制：污染处置与战区控制一体化。行动原则：先控武装边界，再控污染；避免将整营拆散；危害跨区时升级，安全交接后撤出。
- 频率 / 复杂度：SPECIALIST / COMPLEX。暂定使命身份辨识度：4/5；SCP:SL 整合度：4/5。E11 Test PARTIALLY；为何不能由 E11 替代：规模化武装 CBRN 战区需要 Nu-7 编制。Nearest Alternative Beta-7；Why This 任务配置：设施/武装战区与生化专业净化需拆边界。
- Custom Scenario Dependency MEDIUM；Can Natural SL Support PARTIAL。研究状态：NOT RESEARCHED（未研究）；R1–R7；专属问题：Beta-7 的污染净化专业性与 Nu-7 战区 CBRN 的授权边界是什么？

### NU7_INFANTRY

- 分类：Nu-7 任务配置 · Infantry。事件：FOUNDATION_NU7_INFANTRY_ASSAULT。
- 仓库中的设定依据：§3.2 将步兵 A/B/C 写为项目分组名，承担武装 GOI/暴乱及设施夺回；非固定原著连级名称。
- 使命身份说明：对多个区域的武装敌对势力执行集中设施夺回。
- 自然部署触发条件：多名武装敌对人类/GOI 存活 [NATIVE_SL/CURRENT_EE_FACT]；区域控制状态 [EVENT_DERIVED/PENDING_PROVIDER]。自然触发测试：MODERATE。
- 主要使命：夺回被武装敌对方控制的设施区域。次要玩法动词 任务：压制抵抗；建立安全通道。
- 范围之外：普通 SCP 收容；把平民/中立 D-Class 自动算作敌人；无目标标记的通用刷兵。
- 主要行动：Secure；次要行动：Sweep、Defend。标志性机制：分入口清区并将区域控制交接。
- 行动原则：集中夺回目标区；避免追击离区；控制点持续受争夺时升级；区域交接后撤出。
- 频率 / 复杂度：SPECIALIST / STANDARD。暂定使命身份辨识度：3/5；SCP:SL 整合度：4/5。E11 Test YES；为何不能由 E11 替代：当前稿只写武装敌对区清除/占领，未明确营级规模或编制差异，因此容易成为重装 E11。
- Nearest Alternative E11；Why This 任务配置：只有多区/强敌和营级部署的实际需要才选 Nu-7 Infantry。
- Custom Scenario Dependency MEDIUM；Can Natural SL Support PARTIAL。研究状态：NOT RESEARCHED（未研究）；R1–R7；专属问题：设施夺回的规模阈值如何区别于 E11 清扫？

### NU7_ENGINEER

- 分类：Nu-7 任务配置 · Combat Engineer。事件：FOUNDATION_NU7_ENGINEER_RESPONSE。
- 仓库中的设定依据：§3.2 描述门、发电机与设施节点维修/封锁；未复核原著。
- 使命身份说明：在受威胁环境中恢复或限制关键设施功能，使其他响应力量重新可行动。
- 自然部署触发条件：Door、Generator、锁定/破坏状态 [NATIVE_SL]；战斗工程作业授权 [CURRENT_EE_FACT/PENDING_PROVIDER]。自然触发测试：MODERATE。
- 主要使命：恢复或封锁对危机关键的设施节点。次要玩法动词 任务：维持工程作业窗口；引导队伍通过安全路线。
- 范围之外：异常建筑调查；无损坏/威胁时的普通门操作；只是占点计时。
- 主要行动：Repair；次要行动：Secure、Restore。标志性机制：在敌对压力下完成有中断反馈的设施维修/封锁。
- 行动原则：先处理阻断任务的真实节点；避免离开工程目标追击；作业点被争夺时请求保护；功能恢复/封锁后移交。
- 频率 / 复杂度：SPECIALIST / STANDARD。暂定使命身份辨识度：4/5；SCP:SL 整合度：4/5。E11 Test PARTIALLY；为何不能由 E11 替代：常规清扫可以开门，但设施节点恢复是核心胜利条件。
- Nearest Alternative Psi-7；Why This 任务配置：可访问的 Door/Generator 故障用 Nu-7 Engineer，异常建筑本体用 Psi-7。
- Custom Scenario Dependency LOW；Can Natural SL Support YES。研究状态：NOT RESEARCHED（未研究）；R1–R7；专属问题：哪些真实 Door/Generator 状态支持实际 repair，而非虚构进度条？

### NU7_NWS

- 分类：Nu-7 任务配置 · Nuclear Weapons Security。事件：FOUNDATION_NU7_NWS_SECURITY。
- 仓库中的设定依据：§3.2 列核武器专家组并关联 Warhead；项目分支名称非原著核实结论。
- 使命身份说明：围绕 Warhead 控制权与核流程安全保护/中止核武器流程。
- 自然部署触发条件：Warhead Ready/Starting/Detonation 状态 [NATIVE_SL]；非法控制方身份/授权 [CURRENT_EE_FACT/PENDING_PROVIDER]。自然触发测试：STRONG。
- 主要使命：维持合法且安全的 Warhead 控制。次要玩法动词 任务：阻止未授权启动；移交控制权限。
- 范围之外：普通设施守卫；核弹状态未出现时刷新的通用步兵。
- 主要行动：Secure；次要行动：Disable、Defend。标志性机制：控制权验证与可逆的安全锁定/流程中止。
- 行动原则：先确认真实 Warhead 状态；避免未经授权触发或停用；控制权受争夺时升级；流程安全后交接。
- 频率 / 复杂度：SPECIALIST / STANDARD。暂定使命身份辨识度：4/5；SCP:SL 整合度：4/5。E11 Test NO；为何不能由 E11 替代：核心对象是核武器流程及其控制权。
- Nearest Alternative Alpha-1；Why This 任务配置：Warhead 实际安全作业用 Nu-7 NWS，最高指挥链保护用 Alpha-1。
- Custom Scenario Dependency LOW；Can Natural SL Support YES。研究状态：NOT RESEARCHED（未研究）；R1–R7；专属问题：哪些 Warhead 状态/API能安全表达 NWS，而不改变原版核爆语义？

### NU7_RECON_SUPPORT

- 分类：Nu-7 任务配置 · Recon/Support。事件：无独立 事件 ID；§3.2 仅作负载标签。
- 仓库中的设定依据：§3.2 说标记敌对 GOI、通信和支援，不直接生成虚假航空器。
- 使命身份说明：为 Nu-7 主力提供可验证的敌情/路线信息，避免独立变成第二支步兵队。
- 自然部署触发条件：敌对 GOI/区域 [CURRENT_EE_FACT]；可共享的目标标记和报告 [PENDING_PROVIDER]。自然触发测试：WEAK。
- 主要使命：为一个已部署 Nu-7 分支提供侦察信息。次要玩法动词 任务：维护通信；标记威胁路线。
- 范围之外：独立夺区；虚构可驾驶载具；无接收方的标记小游戏。
- 主要行动：Observe；次要行动：Identify、Track。标志性机制：标记必须改变主分支可见信息或路线决策。
- 行动原则：服务明确接收分支；不独立升级任务；信息不确定时标记置信度；任务接收方撤出时结束。
- 频率 / 复杂度：SPECIALIST / LIGHT。暂定使命身份辨识度：3/5；SCP:SL 整合度：2/5。E11 Test PARTIALLY；为何不能由 E11 替代：单独成为事件时身份很弱，应作为其他 Nu-7 任务配置 的功能。
- Nearest Alternative Sigma-9；Why This 任务配置：地面侦察/通信服务 Nu-7，远程空中支援标定才用 Sigma-9。
- Custom Scenario Dependency MEDIUM；Can Natural SL Support PARTIAL。研究状态：NOT RESEARCHED（未研究）；R1–R7；专属问题：这是可玩的单位任务还是更适合做分支辅助角色？

### AMTF_HEAVY_SUPPORT

- 分类：Nu-7 任务配置 · Heavy Support。事件：无独立 事件 ID；§3.2 仅作负载标签。
- 仓库中的设定依据：§3.2 将轻装甲、重火力和地表封锁列为项目模拟方式，不代表游戏内有可驾驶坦克/直升机。
- 使命身份说明：在真实地表重火力需求下给主力提供区域封锁；若只是更强枪械则无独立身份。
- 自然部署触发条件：Surface 武装冲突/区域 [NATIVE_SL]；重型支援窗口 [EVENT_DERIVED/PENDING_PROVIDER]。自然触发测试：WEAK。
- 主要使命：建立有限时段的重火力区域控制。次要玩法动词 任务：封锁撤离路线；支援步兵推进。
- 范围之外：替代任何 E11/Nu-7 infantry；承诺真实可驾驶装甲载具；纯武器数值升级。
- 主要行动：Defend；次要行动：Hold、Interdict。标志性机制：有部署区域/时长/反制窗口的火力支援，不是个人伤害 Buff。
- 行动原则：支援指定作战区；不离开支援边界追人；被压制时重设支援窗口；地面部队离场后停止支援。
- 频率 / 复杂度：RARE / STANDARD。暂定使命身份辨识度：2/5；SCP:SL 整合度：2/5。E11 Test YES；为何不能由 E11 替代：当前只有重型武器/封锁模拟，尚无足够单位专属任务机制。
- Nearest Alternative Sigma-9；Why This 任务配置：区域地面重火力支持用 Nu-7 Heavy Support，空中标定/远程支援用 Sigma-9。
- Custom Scenario Dependency HIGH；Can Natural SL Support NO。研究状态：NOT RESEARCHED（未研究）；R1–R7；专属问题：如何呈现重型火力而不让其退化为数值更高的普通增援？

## 6. 其他仓库列名单位（仅作参考）

### Eta-5 — Jäger Bombers

- 分类：基金会专业 MTF · 仅作参考。Existing EE 事件：无；§3.1 仅列参考，不得据此新建事件。
- 仓库中的设定依据：仓库记录为追踪/捕获/收容 30 米以上大型侵略目标；本轮未复核原著。
- 使命身份说明：仅当大型侵略目标真实存在时，Eta-5 负责捕获/收容该目标。
- 自然部署触发条件：大型自定义目标 [CUSTOM_SCENARIO]。自然触发测试：NONE。
- 主要使命：捕获/收容大型侵略目标；次要玩法动词 任务：追踪、建立收容边界。范围之外：普通设施清扫、小型 SCP。
- 主要行动：Capture；次要行动：Track、Contain。标志性机制：NEEDS DESIGN，须先解决 SL 中大型目标如何真实存在。
- 行动原则：优先确认大型目标；不把普通 SCP 放大命名；威胁进入人口区时升级；目标被收容后撤出。
- 频率 / 复杂度：RARE / RARE。暂定使命身份辨识度：3/5；SCP:SL 整合度：1/5。E11 Test NO：大型目标本身需要专门能力，但当前无事件支撑。Nearest Alternative Nu-7 Heavy Support；只有存在大型实体才选 Eta-5。
- Custom Scenario Dependency HIGH；Can Natural SL Support NO。研究状态：NOT RESEARCHED（未研究）；R1–R7；额外问题：SL 地图/模型/碰撞是否支持 30 米级威胁？

### Chi-7 — Plague Tamers

- 分类：基金会专业 MTF · 仅作参考 / Beta-7 branch candidate。Existing EE 事件：无。
- 仓库中的设定依据：EVENT_DESIGN §3.1 只建议作为 Beta-7 高危专门分支；未复核原著，当前不是活动 任务配置。
- 使命身份说明：仅在高风险微生物/病原危害具有独立目标和流程时，Chi-7 才作为 Beta-7 专门分支存在。
- 自然部署触发条件：高风险微生物/病原危害 [CUSTOM_SCENARIO/PENDING_PROVIDER]。自然触发测试：WEAK。
- 主要使命：处置需专门病原控制的危害；次要玩法动词 任务：隔离、取样。范围之外：重复 Beta-7 普通生化净化；无特定病原的通用战斗。
- 主要行动：Contain；次要行动：Cleanse、Recover。标志性机制：NEEDS DESIGN，先证明与 Beta-7 的权限和玩法差异。
- 行动原则：优先隔离病原样本；避免扩大接触；传播失控时升级；样本封存后移交。
- 频率 / 复杂度：RARE / STANDARD。暂定使命身份辨识度：3/5；SCP:SL 整合度：2/5。E11 Test NO（以专业病原目标成立为前提）。Nearest Alternative Beta-7；当前边界未建立，故暂不启用。
- Custom Scenario Dependency MEDIUM；Can Natural SL Support PARTIAL。研究状态：NOT RESEARCHED（未研究）；R1–R7；额外问题：是否有独立的病原对象/操作流程能证明它不是 Beta-7 换皮？

## 7. GOI 上级组织身份 与 任务配置

### 全球组织总体定位

下列组织卡定义 分类、仓库中的设定依据 与组织级 研究状态；每个嵌套的 GOC/Chaos 任务配置 的 分类 为所属 GOI，仓库中的设定依据 与 研究状态 继承组织卡，并另列自身事件、触发、任务和边界。仓库当前没有足够材料证明 GOC、UIU、Chaos、GRU-P、Serpent’s Hand 或“猩红之子教会”的完整组织级行动教义。以下 使命身份 是对现有事件稿的项目化归纳，不是外部原著结论；所有组织均须保持 研究状态：NOT RESEARCHED（未研究）（未研究）。GOI 普通枪手替换测试 的 YES 表示当前流程换成普通敌对武装后仍基本成立；PARTIALLY 表示目标/信息仍保留组织差异但流程有通用化风险；NO 表示当前核心目标离开组织行为就不成立。

### 全球超自然联盟（GOC）

- 分类：GOI。事件：GOI_FACILITY_ASSAULT、GOI_GOC_ASSESSMENT、GOI_GOC_THAMATURGIC_STRIKE、GOI_GOC_BIO_RECOVERY。
- 仓库中的设定依据：事件稿提供四种 GOC 行动，但没有完整组织级行动教义；本轮不补外部设定。
- 使命身份说明：若保留为统一组织框架，需说明这些行动怎样共享组织目标/决策原则，而不只是“另一支基金会队伍”。当前为 PROVISIONAL，RESEARCH REQUIRED。
- 自然部署触发条件：异常目标与设施控制 [NATIVE_SL/CURRENT_EE_FACT]；GOC 组织行动资格 [PENDING_PROVIDER]。自然触发测试：MODERATE。
- 主要使命：以竞争性组织行动影响异常目标归属。次要玩法动词 任务：评估、回收、阻断对手行动。
- 范围之外：无目标的普通杀戮；直接复制基金会 MTF 响应流程。
- 主要行动：Interdict；次要行动：Recover、Assess、Secure。标志性机制：同一 GOC 任务配置 内围绕组织目标的不同任务方式；组织级机制 NEEDS RESEARCH。
- 行动原则：优先事项：推进组织任务目标；避免：只打人不操作目标；升级条件：目标被基金会/其他 GOI 控制；撤出条件：本次目标完成或失去价值。
- 频率 / 复杂度：SPECIALIST / COMPLEX。暂定使命身份辨识度：3/5；SCP:SL 整合度：3/5。普通枪手替换测试 PARTIALLY：部分卡有评估/污染/奇术目标，但 设施 Assault 可退化为武装夺权。
- Nearest Alternative Foundation MTF；Why GOC：必须由竞争性目标、策略或交战规则体现，而非仅换阵营。Custom Scenario Dependency MEDIUM；Can Natural SL Support PARTIAL。研究状态：NOT RESEARCHED（未研究）；R1–R7；专属问题：GOC 在本项目中怎样形成跨四种行动一致的组织 行动教义？

#### GOC 任务配置: 设施 Assault / Warhead

- 分类：GOI 任务配置 · GOC。仓库中的设定依据：继承 GOC 组织卡；当前仓库只提供该事件玩法，未建立组织级来源依据。
- 事件：GOI_FACILITY_ASSAULT。使命身份说明：以夺取/改变 Warhead 与区域控制为目标的 GOC 武装行动。
- 自然部署触发条件：Warhead、HCZ/Surface、门状态 [NATIVE_SL]；GOC资格/Warhead权力规则 [PENDING_PROVIDER]。自然触发测试：MODERATE。
- 主要使命：干预设施核武器控制。次要玩法动词 任务：控制区域、在失败前撤离。范围之外：普通突击杀人、把 Warhead 变成不受限制的按键占点。
- 主要行动：Interdict；次要行动：Secure、Evacuate。标志性机制：Warhead控制权与区域推进的互锁；具体规则需保留事件稿待审。
- 行动原则：优先目标控制；避免无意义清场；对方锁定控制时调整/撤出；任务失败则执行撤离。
- 频率 / 复杂度：RARE / COMPLEX；暂定使命身份辨识度：2/5；SCP:SL 整合度：4/5。普通枪手替换测试 YES：若只剩占区/切 Warhead，普通武装队完全可替代，身份弱。
- Nearest Alternative Chaos Alpha；Why GOC：要有不同的 Warhead 目标逻辑/撤离意义，不能只靠阵营名。Custom Scenario Dependency LOW；Can Natural SL Support PARTIAL。研究状态：NOT RESEARCHED（未研究）；R1–R7；额外问题：原著/服务器中的 GOC 核设施行动有哪些独有交战规则？

#### GOC 任务配置: 评估

- 分类：GOI 任务配置 · GOC。仓库中的设定依据：继承 GOC 组织卡；当前仓库只提供该事件玩法，未建立组织级来源依据。
- 事件：GOI_GOC_ASSESSMENT。使命身份说明：先侦察、记录异常现场，再将情报交给后续行动。
- 自然部署触发条件：房间、SCP与录音/记录载体 [NATIVE_SL]；评估目标标签 [EVENT_DERIVED/PENDING_PROVIDER]。自然触发测试：WEAK。
- 主要使命：完成并保护异常现场评估资料。次要玩法动词 任务：取回记录、抵抗干扰。
- 范围之外：只刷人杀戮；把收集三个物品当作完整组织身份。
- 主要行动：Assess；次要行动：Investigate、Recover。标志性机制：评估数据必须影响后续组织决定/信息，而不能只累计数量。
- 行动原则：先采集可信信息；避免未评估就破坏现场；资料丢失时重取或撤退；交接完成后结束。
- 频率 / 复杂度：SPECIALIST / STANDARD；暂定使命身份辨识度：3/5；SCP:SL 整合度：3/5。普通枪手替换测试 PARTIALLY：调查采样有区分，但当前“找三处记录”仍可通用化。
- Nearest Alternative UIU；Why GOC：GOC评估目标与UIU执法证据/管辖应不同。Custom Scenario Dependency MEDIUM；Can Natural SL Support PARTIAL。研究状态：NOT RESEARCHED（未研究）；R1–R7；额外问题：评估结果应如何改变当局或后续任务？

#### GOC 任务配置: Bio Recovery

- 分类：GOI 任务配置 · GOC。仓库中的设定依据：继承 GOC 组织卡；当前仓库只提供该事件玩法，未建立组织级来源依据。
- 事件：GOI_GOC_BIO_RECOVERY。使命身份说明：竞争性回收一个生化样本或污染相关目标。
- 自然部署触发条件：049/049-2及 M07 WorldEffect [CURRENT_EE_FACT]；样本归属 [EVENT_DERIVED/PENDING_PROVIDER]。自然触发测试：MODERATE。
- 主要使命：在竞争压力下取得指定生化目标。次要玩法动词 任务：保护样本；撤离交接。
- 范围之外：替代 Beta-7 对污染区净化；仅以击杀 SCP 完成回收。
- 主要行动：Recover；次要行动：Extract、Secure。标志性机制：样本争夺/归属变化；污染查询走 WorldEffect/Cleanse contract，不把角色数当污染。
- 行动原则：先确保样本身份；避免破坏目标；样本受争夺时集中力量；交接或目标不可恢复时撤出。
- 频率 / 复杂度：SPECIALIST / STANDARD；暂定使命身份辨识度：3/5；SCP:SL 整合度：3/5。普通枪手替换测试 PARTIALLY：目标回收能区分流程，但组织方法未被定义。
- Nearest Alternative Beta-7；Why GOC：抢回样本属于竞争性目标，清理污染归 Beta-7。Custom Scenario Dependency MEDIUM；Can Natural SL Support PARTIAL。研究状态：NOT RESEARCHED（未研究）；R1–R7；额外问题：如何区分 GOC 样本回收与基金会专业净化？

#### GOC 任务配置: Thaumaturgic Strike

- 分类：GOI 任务配置 · GOC。仓库中的设定依据：继承 GOC 组织卡；当前仓库只提供该事件玩法，未建立组织级来源依据。
- 事件：GOI_GOC_THAMATURGIC_STRIKE。使命身份说明：针对可感知的奇术仪式/节点实施打击。
- 自然部署触发条件：门/房间与目标区域 [NATIVE_SL]；仪式节点 [CUSTOM_SCENARIO/PENDING_PROVIDER]。自然触发测试：WEAK。
- 主要使命：中断并结束指定奇术仪式。次要玩法动词 任务：搬运/布置烟雾物、守护作业区。
- 范围之外：把烟雾弹占点当作奇术本身；无奇术目标时的通用突击。
- 主要行动：Interdict；次要行动：Disable、Hold。标志性机制：由玩家可见的仪式实体/状态变化驱动打击；当前节点需清楚设计。
- 行动原则：识别仪式源；避免只守无关区域；仪式扩大时优先中断；源被关闭后撤出。
- 频率 / 复杂度：RARE / COMPLEX；暂定使命身份辨识度：3/5；SCP:SL 整合度：2/5。普通枪手替换测试 PARTIALLY：目标内容特殊，但搬运与守点流程仍通用。
- Nearest Alternative Tau-5；Why GOC：当前事件行动身份是团队打击仪式源，Tau-5 是基金会专队；不可仅用阵营区别。Custom Scenario Dependency HIGH；Can Natural SL Support NO。研究状态：NOT RESEARCHED（未研究）；R1–R7；额外问题：奇术对象怎样呈现且不与 Tau-5 任务重叠？

### UIU — FBI 特异事故处

- 分类：GOI / External Law Enforcement。现行事件：GOI_UIU_INVESTIGATION。
- 历史事件：`CHAIN_UIU_BIOHYBRID_RAID` 于 2026-11-08 按负责人要求移出现行目录；仅保留历史身份与广播审计记录，不作为当前事件候选。
- 仓库中的设定依据：事件名和目标由仓库卡片建立；未找到充分的组织级行为资料，本轮不作原著结论。
- 使命身份说明：围绕可调查案件、执法证据与案件移交行动；UIU身份必须落在取证、身份确认、执法权限，而不是普通三终端搜集队。
- 自然部署触发条件：Intercom、房间、Pickup/记录载体 [NATIVE_SL]；案件辖权与证据状态 [EVENT_DERIVED/PENDING_PROVIDER]。自然触发测试：WEAK。
- 主要使命：取得可验证的案件证据并形成执法结论。次要玩法动词 任务：确认目标身份；安全移交证据/嫌疑人。
- 范围之外：无差别突袭；把任意敌人定为罪犯；单纯基金会资源争夺。
- 主要行动：Investigate；次要行动：Identify、Capture、Recover。标志性机制：证据驱动的案件确认和执法门槛，不能只有终端计数。
- 行动原则：先建立事实再限制目标；避免无证据拘捕；线索失效时重查；证据与目标移交后结束。
- 部署 / 复杂度：SPECIALIST / COMPLEX。暂定使命身份辨识度：2/5；SCP:SL 整合度：3/5。普通枪手替换测试 YES：当前终端取证/抓捕可以被普通敌对小队模仿，缺案件授权/法律流程的独特交互。
- Nearest Alternative Beta-1；Why UIU：UIU 应执法取证，Beta-1 是基金会内部反渗透。Custom Scenario Dependency MEDIUM；Can Natural SL Support PARTIAL。研究状态：NOT RESEARCHED（未研究）；R1–R7；额外问题：社区对 UIU 的游戏化是否强调执法、调查还是基金会侧协作？

### 混沌分裂者 — 组织总体身份

- 分类：GOI。事件：GOI_CHAOS_ALPHA_ASSAULT、GOI_CHAOS_SABOTAGE_CELL。
- 仓库中的设定依据：仓库只提供两种行动卡和组织名；未建立充分的跨卡组织 行动教义。
- 使命身份说明：在 EE 里必须有区别于原版 Chaos Wave 的明确目标：影响设施控制、破坏关键功能或为人员/资源开路。
- 自然部署触发条件：设施门、Generator、Intercom、Surface 与 Chaos/基金会人员 [NATIVE_SL/CURRENT_EE_FACT]。自然触发测试：STRONG。
- 主要使命：夺取或削弱基金会的设施控制。次要玩法动词 任务：破坏关键节点；为人员/资源转移创造窗口。
- 范围之外：只比原版 Chaos 多刷枪手；无目标击杀基金会；把所有 Chaos 分支都当重装突击。
- 主要行动：Sabotage；次要行动：Interdict、Extract、Secure。标志性机制：对基金会设施控制造成持续、可见的功能变化。
- 行动原则：优先事项：实际改变控制/资源；避免：只打人不推进目标；目标失效时转撤离；完成目标后结束作战。
- 部署 / 复杂度：SPECIALIST / STANDARD。暂定使命身份辨识度：2/5；SCP:SL 整合度：4/5。普通枪手替换测试 PARTIALLY：设施破坏可区分，但 Alpha Assault 可能退化成普通攻坚。
- Nearest Alternative GOC；Why Chaos：应由改变设施功能/为 Insurgency 目标开路的任务目的区分，组织 行动教义 仍待研究。
- Custom Scenario Dependency LOW；Can Natural SL Support YES。研究状态：NOT RESEARCHED（未研究）；R1–R7；额外问题：EE Chaos 事件与原版 Chaos wave 的资源、组织目标应如何区别？

#### Chaos 任务配置: Alpha Heavy Assault

- 分类：GOI 任务配置 · Chaos Insurgency。仓库中的设定依据：继承 Chaos 组织卡；当前仓库只提供该事件玩法，未建立组织级来源依据。
- 事件：GOI_CHAOS_ALPHA_ASSAULT。使命身份说明：重型力量打破基金会防线，为人员/目标建立通过路线。
- 自然部署触发条件：Surface/通道、基金会人员与门 [NATIVE_SL]；目标路线 [EVENT_DERIVED]。自然触发测试：MODERATE。
- 主要使命：打开并维持一条达成混沌目标的通路。次要玩法动词 任务：压制防守；掩护撤出。
- 范围之外：原版 Chaos wave 增员；只杀人不打开/控制路线。
- 主要行动：Interdict；次要行动：Defend、Extract。标志性机制：攻破防线后为具体人员/资源建立路线，而非单纯胜负击杀。
- 行动原则：优先突破目标路线；避免追击偏离路线；防线反制时集中火力；路线目标完成后撤出。
- 频率 / 复杂度：SPECIALIST / STANDARD；暂定使命身份辨识度：2/5；SCP:SL 整合度：4/5。普通枪手替换测试 YES：若仅“重装刷出并杀基金会”，普通枪手完全可替代。
- Nearest Alternative Nu-7 Infantry；Why Chaos：其任务服务 Insurgency 的人员/资源通路，而 Nu-7 恢复基金会控制。Custom Scenario Dependency LOW；Can Natural SL Support YES。研究状态：NOT RESEARCHED（未研究）；R1–R7；额外问题：与原版 Chaos wave 相比应多出什么可观察目标？

#### Chaos 任务配置: Sabotage Cell

- 分类：GOI 任务配置 · Chaos Insurgency。仓库中的设定依据：继承 Chaos 组织卡；当前仓库只提供该事件玩法，未建立组织级来源依据。
- 事件：GOI_CHAOS_SABOTAGE_CELL。使命身份说明：将设备带至具体设施点并安装，使目标设施功能受损。
- 自然部署触发条件：Generator/Door/Intercom [NATIVE_SL]；设备安装与持有变化 [EVENT_DERIVED]。自然触发测试：MODERATE。
- 主要使命：让指定设施节点失效。次要玩法动词 任务：保护装置；抢回被夺设备。
- 范围之外：无后果的占点计时；普通重装突击；目标物不可见/不可抢夺。
- 主要行动：Sabotage；次要行动：Hold、Recover。标志性机制：装置可以被敌方夺取/拆除，且改变真实设施状态。
- 行动原则：优先安装在有战略价值的节点；避免将设备留在无关路线；被拆除则重新争夺或撤离；设施改变后结束。
- 频率 / 复杂度：SPECIALIST / STANDARD；暂定使命身份辨识度：3/5；SCP:SL 整合度：4/5。普通枪手替换测试 PARTIALLY：安装目标可区分，但当前操作可被任一敌对小队复制。
- Nearest Alternative GOC 设施 Assault；Why Chaos：任务应服务 Insurgency 对设施控制的持续削弱，而非单次核控行动。Custom Scenario Dependency LOW；Can Natural SL Support YES。研究状态：NOT RESEARCHED（未研究）；R1–R7；额外问题：安装结果能否真正改变门/发电机/广播状态并产生反制？

### GRU-P — 合同介入

- 分类：GOI / External 组织。事件：GOI_GRU_P_INTERVENTION。
- 仓库中的设定依据：仓库提供合同目标和回收流程，未建立该组织级来源依据。
- 使命身份说明：以合同指定的异常目标为唯一主要目标，在多方争夺中取得并交付；不要求消灭整座设施的对手。
- 自然部署触发条件：Pickup/Keycard/SCP item 和多方持有者 [NATIVE_SL]；合同身份/交付方 [EVENT_DERIVED/PENDING_PROVIDER]。自然触发测试：WEAK。
- 主要使命：完成合同目标的获取与交付。次要玩法动词 任务：避开强敌；从第三方手中夺回目标。
- 范围之外：通用阵营战争；没有指定目标的突击；与 Delta-5 相同的基金会内部回收。
- 主要行动：Recover；次要行动：Intercept、Extract。标志性机制：合同目标/交付点而非胜负清场；合同来源目前为项目设定。
- 行动原则：优先事项：完成指定合同；避免：为非目标交战；目标失窃时追踪持有人；交付后离开。
- 部署 / 复杂度：RARE / STANDARD。暂定使命身份辨识度：3/5；SCP:SL 整合度：3/5。普通枪手替换测试 YES：目标回收与撤离流程可由任何雇佣武装替代，组织特色未建立。
- Nearest Alternative Delta-5；Why GRU-P：当前稿依合同介入而非基金会掩护行动；需要研究证实区别。Custom Scenario Dependency MEDIUM；Can Natural SL Support PARTIAL。研究状态：NOT RESEARCHED（未研究）；R1–R7；额外问题：合同方和目标选择怎样使该行动区别于普通雇佣兵？

### Serpent’s Hand — 异常救援

- 分类：GOI。事件：GOI_SERPENTS_HAND_RESCUE。
- 仓库中的设定依据：仓库卡片目标是解救 SCP/异常个体并通过传送路径撤离；没有足够组织资料，本轮不宣称原著定位。
- 使命身份说明：将被控制的异常个体作为需要解救的对象，争夺其离开设施的路线与选择权。
- 自然部署触发条件：SCP live role、房间、Surface/逃逸路径 [NATIVE_SL]；可救援/愿意撤离的目标 [PENDING_PROVIDER/CUSTOM_SCENARIO]。自然触发测试：WEAK。
- 主要使命：救出并撤离指定异常对象。次要玩法动词 任务：打开撤离通路；保护对象不被重新控制。
- 范围之外：把所有 SCP 都设为盟友；通用设施突击；对象不能选择/移动却称为救援。
- 主要行动：Rescue；次要行动：Escort、Extract。标志性机制：异常对象的可感知选择/移动与争夺撤离路径。
- 行动原则：优先让救援对象离开控制区；避免为击杀对手放弃对象；路线受阻时开辟替代路线；目标撤离或失去救援条件时结束。
- 部署 / 复杂度：SPECIALIST / COMPLEX。暂定使命身份辨识度：3/5；SCP:SL 整合度：2/5。普通枪手替换测试 PARTIALLY：解救目标与撤离有区别，但任何武装队也可护送目标，需建立该组织的异常解放立场。
- Nearest Alternative Alpha-9；Why Serpent’s Hand：前者代表基金会授权协作，后者在项目中代表外部救援/解放；组织身份需研究。Custom Scenario Dependency HIGH；Can Natural SL Support PARTIAL。研究状态：NOT RESEARCHED（未研究）；R1–R7；额外问题：救援对象如何表达自愿/配合并与 Alpha-9 区分？

### 猩红之子教会（仓库事件用名）— 仪式行动

- 分类：GOI / 稀有场景。事件：GOI_SCARLET_KING_RITUAL。
- 仓库中的设定依据：仅事件标题和仪式玩法使用该名称；不能由本轮推断一个已核实组织实体或 行动教义。
- 使命身份说明：项目稿把其任务写成保护仪式目标并完成仪式阶段；组织存在依据和与其他 GOI 的关系均需研究。
- 自然部署触发条件：SCP-106 房间/门 [NATIVE_SL]；灯笼、祭仪状态与效果 [CUSTOM_SCENARIO/PENDING_PROVIDER]。自然触发测试：NONE。
- 主要使命：完成一个玩家可感知且可被对手中断的仪式。次要玩法动词 任务：守护仪式载体；夺回被抢物件。
- 范围之外：只在房间站点计时；把其他 GOI 普遍说成“仪式组织”；没有真实世界影响的隐藏仪式值。
- 主要行动：Hold；次要行动：Recover、Defend。标志性机制：实体祭仪目标、可争夺载体与仪式状态变化。
- 行动原则：保护具体仪式对象；避免只追杀敌人；对象被夺时优先夺回；仪式完成/被破坏后结束。
- 部署 / 复杂度：RARE / RARE。暂定使命身份辨识度：2/5；SCP:SL 整合度：1/5。普通枪手替换测试 PARTIALLY：当前守灯笼/占点仍通用，仪式目标提供有限差异。
- Nearest Alternative Serpent’s Hand；Why This 组织：当前卡目标是仪式而非救援，但组织级依据尚无。Custom Scenario Dependency HIGH；Can Natural SL Support NO。研究状态：NOT RESEARCHED（未研究）；R1–R7；额外问题：仓库名称对应的组织/仪式说法是否有可核验证据？

## 8. 相似性分组

以下是当前事件身份的重叠审查簇，不是最终合并/删除建议。

- **Containment / 危险控制**：E11、Beta-7、Eta-10、Nu-7 CBRN、Nu-7 NWS、Lambda-5、Theta-90、Psi-7、GOC Thaumaturgic Strike。区分目标是普通敌人、污染、视觉暴露、Warhead、现实效应、拓扑结构、异常建筑或仪式源；若实际流程都变为“到房间站点计时”，身份会坍缩。
- **Recovery / Transport / 证据**：Alpha-4、Delta-5、Iota-10、GOC Bio Recovery、GOC 评估、GRU-P、Serpent’s Hand。可共用回收框架，但必须区分货运来源、敌我争夺、执法证据、评估资料、合同交付与救援对象。
- **Internal Security / 信息**：Alpha-1、Beta-1、Gamma-5、Omega-1、Iota-10。区分指挥连续性、已证实渗透、传播控制、伦理授权问责、外部执法管辖。
- **设施 Control / Engineering**：Nu-7 Infantry、Nu-7 Engineer、Nu-7 NWS、Chaos Alpha、Chaos Sabotage、GOC 设施 Assault、QRT。区分夺回区域、恢复真实设施功能、核流程安全、为混沌目标开路、持续破坏、核控制权干预、快速填补缺口。
- **Electronic / 信息 Anomaly**：Mu-4、Kappa-10、Gamma-5、Beta-1。区分物理电子载体、自主网络会话、信息传播和渗透证据。
- **High-concept Spatial/Entity**：Lambda-5、Theta-90、Mu-13、Tau-5、Eta-5、Alpha-9。目标应可感知且各自交互不能都退化成找标记点。

## 9. 身份冲突分析

| 配对 / 分组 | 重叠点 | 关键差异 | 当前设计问题 | 建议边界 |
|---|---|---|---|---|
| Alpha-4 vs Iota-10 | 搬运/交接一个目标物 | 异常货运来源 vs 执法证据和辖权 | 两者都可能只是取物并送点 | Alpha-4 必须有运输来源/异常载荷；Iota-10 必须有案件证据与接收方确认 |
| Beta-1 vs Gamma-5 | 信息与渗透 | 找出泄漏者 vs 限制信息继续传播 | 两卡都有终端和身份信息 | Beta-1 有证据门槛和拘留；Gamma-5 改变传播可达性/认知风险 |
| Mu-4 vs Kappa-10 | 网络/终端目标 | 物理电子设备 vs 自主 AIC/会话 | 都出现模块、终端和验证 | Mu-4 处理可回收载体；Kappa-10 只有在会话具有身份/自主性时成立 |
| E11 vs Nu-7 Infantry | 清区、攻击敌对人员 | 小队恢复常规设施安全 vs 营级武装区域/设施夺回 | Infantry 当前卡可能只是较强清扫 | Nu-7 必须有规模阈值、多区/分支或区域控制；否则归 E11 |
| Beta-7 与 Nu-7 CBRN | 生化危害 | 专业污染处置 vs 武装 CBRN 战区行动 | 当前两卡事实源可能都是 049/049-2/污染 | Beta-7 负责污染净化机制；Nu-7 CBRN 只有当战区级武装/设施条件改变玩法时保留 |
| Psi-7 vs Nu-7 Engineer | 房间、门和设施修复 | 异常建筑本体 vs 原生设施节点 | “工程”用词容易吞并所有门/发电机互动 | Psi-7 目标须展示结构异常；原生 Door/Generator 修复归 Nu-7 Engineer |
| Alpha-1 vs Omega-1 | 高层/权限目标 | 指挥链保护 vs 伦理违规问责 | 都依赖授权 token/高层角色 | Alpha-1 维持合法指挥连续性；Omega-1 需经授权调查违规，不能以职位直接拘捕 |
| Beta-1 vs Iota-10 | 调查与人员/证据限制 | 基金会内部渗透 vs 外部执法案件管辖 | 同样可能找终端、抓持有人 | Beta-1 先确认内部泄漏；Iota-10 以外部案件证据交接为目标 |
| Lambda-5 vs Theta-90 | 空间/路径异常 | 现实状态稳定 vs 拓扑关系识别/闭合 | 两者都可能使用房间标记和烟雾物 | Lambda-5 必须影响空间/现实状态；Theta-90 必须验证路径关系 |
| GOC Assault vs Chaos Alpha | 武装夺区/设施控制 | 核控制权目标 vs 为 Insurgency 打开人员/资源通路 | 两者都可写成表面枪战 | 保留不同控制对象、撤离条件和成功结果；不具备时身份弱 |

## 10. 身份风险登记表

风险标记可并存；不是最终 KEEP/CUT 结论。

### MISSION_IDENTITY_WEAK

- Foundation QRT：当前只表示快速增援，普通 MTF 替换测试 YES。Nearest conflict：E11/M02 wave。Next question：它有什么独立任务授权和非通用机制？
- Nu-7 Infantry：当前主要是清区域/守区域，E11 替换测试 YES。Nearest conflict：E11。Next question：规模、分区和战区控制是否改变玩家流程？
- Nu-7 Heavy Support：当前主要是重武器/区域火力，E11 替换测试 YES。Nearest conflict：Sigma-9/E11。Next question：怎样呈现支援任务而非数值升级？
- GOC 设施 Assault：Generic Gunmen YES；核控权/交战目标需成为组织特定任务。Nearest conflict：Chaos Alpha。Next question：GOC 与 Chaos 的 Warhead 目标语义有何不同？
- UIU Investigation：当前可退化成普通小队找终端。Nearest conflict：Beta-1/GOC 评估。Next question：案件、证据和执法权限怎样可操作？
- Chaos Alpha Assault：若只剩重装杀敌即普通 Chaos wave。Nearest conflict：Nu-7 Infantry。Next question：人员/资源通路是否是实际胜利目标？
- GRU-P Intervention：合同目标回收可被任意枪手替代。Nearest conflict：Delta-5。Next question：合同、交付方和目标选择的专属关系是什么？
- 猩红之子仪式：当前守灯笼可通用于任意武装队，组织身份和仪式意义未建立。Nearest conflict：Serpent’s Hand/GOC Thaumaturgy。Next question：组织资料和可感知仪式如何支持其独立身份？
- Sigma-9：当前空中支援由插件模拟，玩家侧任务身份有限。Nearest conflict：Nu-7 Recon/Heavy Support。Next question：标定是否产生可读、可反制的任务状态？

### SL_INTEGRATION_RISK

本表列出 SCP:SL 整合度 ≤2 的单位/配置；高 Custom Scenario Dependency 是相关但不同的字段。

| 单位 / 任务配置 | 理由 | 最接近的冲突对象 | 下一阶段问题 |
|---|---|---|---|
| Kappa-10 | AIC/session 身份与活动没有原生事实 | Mu-4 | 什么玩家可见机制能证明 autonomous session 存在？ |
| Lambda-5 | 现实稳定节点由定制场景创建 | Theta-90 | 地图/路径是否能呈现现实状态改变？ |
| Mu-13 | 无形目标和锚点没有原生角色状态 | Theta-90 | 哪些 SL 声音、拾取物或状态能公平暴露目标？ |
| Tau-5 | 奇术/灵能目标及重入规则为定制内容 | Lambda-5 | 如何表达奇术目标且不依赖复活拖局？ |
| Theta-90 | 拓扑标记与路径闭合由场景创建 | Lambda-5 | 玩家怎样识别路线关系发生变化？ |
| Eta-5 | 需要原生回合不存在的大型实体 | Nu-7 Heavy Support | SL 地图和碰撞是否承载大型目标？ |
| Alpha-4 | 异常载荷来源/身份需 Provider | Iota-10 | 哪些原生 Pickup 能有稳定运输来源？ |
| Alpha-9 | 可合作异常的许可与 handoff 不存在 | Serpent’s Hand | 如何证明合作授权并保留目标主动性？ |
| Beta-1 | 确认渗透者需要证据/授权 Provider | Gamma-5 | 玩家如何验证线索而非读取后台判定？ |
| Gamma-5 | 异常信息传播状态没有 Provider | Beta-1 | 信息扩散如何成为玩家可观察、可阻断的状态？ |
| Iota-10 | 管辖权与证据接收方需事件状态 | Alpha-4 | 交接对象如何确认真实 保管权 transfer？ |
| Mu-4 | 异常电子载体需事件生成 | Kappa-10 | 载体回收和 AIC 会话能否形成不同交互？ |
| Omega-1 | 伦理授权/违规认定需 Provider | Alpha-1 | 如何区别伦理授权与单纯高层身份？ |
| Psi-7 | Site-02 房间需被定义为异常建筑 | Nu-7 Engineer | 如何让结构异常区别于真实设施维修？ |
| Sigma-9 | 空中平台/打击由插件模拟 | Nu-7 Recon/Heavy Support | 是否能呈现标定、支援到达和反制窗口？ |
| Chi-7 | 只有 Beta-7 分支设想，无独立事实/事件 | Beta-7 | 有无不同于 Beta-7 的病原交互和目标？ |
| NU7_RECON_SUPPORT | 标记/报告 事实提供器未定义 | Sigma-9 | 是独立玩家使命还是主力分支辅助能力？ |
| AMTF_HEAVY_SUPPORT | 主要是装备/火力模拟 | Sigma-9 / Nu-7 Infantry | 重型支援如何改变区域玩法而非数值？ |
| GOC Thaumaturgic Strike | 仪式节点是定制对象 | Tau-5 | 仪式源如何可见且不与 Tau-5 重叠？ |
| Serpent’s Hand Rescue | 目标自愿/可移动状态需 Provider | Alpha-9 | 救援对象如何选择并沿原生路线撤离？ |
| 猩红之子 仪式 | 仪式目标/状态均为定制 | GOC Thaumaturgic Strike | 仪式结果如何改变可见世界状态？ |

### OVERLAP_RISK

| 单位 / 配对 | 理由 | 最接近的冲突对象 | 下一阶段问题 |
|---|---|---|---|
| Alpha-4 / Iota-10 | 都可能变成拿物品后送交付点 | Delta-5 | 目标来源是异常运输链还是执法证据？ |
| Beta-1 / Gamma-5 | 都可能变成读终端、找身份 | Iota-10 | 核心结果是确认泄漏者还是限制信息传播？ |
| Mu-4 / Kappa-10 | 都使用终端/模块/网络词汇 | Gamma-5 | 目标是物理设备、AIC 会话还是信息流？ |
| E11 / Nu-7 Infantry | 都可能是清区和守区 | QRT | 规模与区域状态是否实质改变部署和流程？ |
| Beta-7 / Nu-7 CBRN | 都以污染/049-2 为触发 | Eta-10 | 专业净化与武装战区 CBRN 的分界是什么？ |
| Psi-7 / Nu-7 Engineer | 都使用房间、门、工程互动 | Lambda-5 | 目标本身异常还是设施节点损坏？ |
| Alpha-1 / Omega-1 | 都接触高层、授权和内部行动 | Beta-1 | 任务是指挥连续性还是伦理问责？ |
| Beta-1 / Iota-10 | 都调查并限制人员、搬运证据 | Gamma-5 | 对象属于内部渗透还是外部执法案件？ |
| Lambda-5 / Theta-90 | 都围绕空间/路径节点 | Mu-13 | 是现实状态改变还是拓扑关系闭合？ |
| GOC 设施 Assault / Chaos Alpha | 都可能退化为武装夺区 | Nu-7 Infantry | 成功结果分别改变什么控制/人员状态？ |

### 其他风险

- LORE_RESEARCH_REQUIRED：所有单位均未完成外部验证；优先 Alpha-1、Beta-1、Gamma-5、Iota-10、Omega-1、Kappa-10、Mu-4、Mu-13、Tau-5、Theta-90、六个 GOI/组织名。
- CUSTOM_SCENARIO_DEPENDENT（Custom Scenario Dependency HIGH）：Alpha-9、Beta-1、Gamma-5、Kappa-10、Lambda-5、Mu-13、Omega-1、Psi-7、Sigma-9、Tau-5、Theta-90、AMTF_HEAVY_SUPPORT、Eta-5、GOC Thaumaturgic Strike、Serpent’s Hand Rescue、猩红之子仪式。
- SIGNATURE_MECHANIC_MISSING：Foundation QRT、Eta-5、Chi-7、Nu-7 Heavy Support（当前偏装备/火力），GOC 组织级行动教义，UIU 案件授权交互。
- GENERIC_GUNMEN_RISK：UIU、GRU-P、GOC 设施 Assault、Chaos Alpha；以及任何仅保留“到点/站点/杀人”的 GOC/Chaos 任务配置。

## 11. Phase 研究问题与后续边界

每个 身份 Card 已继承 R1–R7，并列专属问题。统一研究证据字段沿用 EVENT_GAMEPLAY_DESIGN：
- SL Official 证据：NOT RESEARCHED
- 设定 证据：NOT RESEARCHED
- 社区 证据：NOT RESEARCHED
- 服务器 先例：NOT RESEARCHED
- 已知 失败模式：NOT RESEARCHED
- Design 经验：NOT RESEARCHED
- 置信度：NOT RESEARCHED

下一阶段应先做 MTF 使命身份 矩阵 的 研究，不把本文件的 PROVISIONAL 分数当定论。随后选少量样板卡验证单位身份和玩家流程，再进入 47 张卡内容审计。新单位/新 事件 ID 不在本阶段增加。

职责边界：
- MISSION_IDENTITY.md：谁来、为什么是它、专业边界和相邻单位差异。
- EVENT_GAMEPLAY_DESIGN.md：什么样的事件设计完整、好玩且可审查。
- EVENT_DESIGN.md：当前具体事件卡。
- ARCHITECTURE.md / RUNTIME_CONTRACTS.md：模块所有权与运行时契约。

所有现有事件如进入后续设计，都应同时满足 使命身份、玩法设计 Rules 与当前 运行时 Contract；三者不能相互替代。
