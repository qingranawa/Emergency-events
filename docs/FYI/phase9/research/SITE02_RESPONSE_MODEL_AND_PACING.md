# Site-02 收容失效响应模型与回合节奏研究

研究日期：2026-10-11。状态：**Phase 9 研究输入；未批准、未实现、未实服验证**。

本文件将 SCP 原著应急框架、SCP:SL 实际回合规则与当前 Emergency 事件 M01–M05 契约分开。它不建立新 MTF 阵容、不更改 DD-01～07、不修改正式 事件 ID，也不要求每局产生事件。Eta-10 继续暂缓；V2 新增 MTF 不纳入阵容；M08 仍只预留未来 Spawn Presentation。

## 结论摘要

1. **Site-02 需要一套“响应逻辑”，不需要每个威胁都生成一个 MTF 事件。**响应可以是原版 E11 执行的普通现场处理、一个可选 任务配置、一个 M07 技能附加，只有当目标和多方互动值得独立生命周期时才需要 M05 事件。
2. **《封锁程序》给出的是一套可选择的响应体系，不是一条统一的全站锁门命令。**它把威胁来源、响应优先度、Lockdown Degree、O4 授权、ARI、MTF/AMTF、人员撤离和恢复分开；特定 SCP 程序可以覆盖一般撤离建议。
3. **普通 E11 已经承担了相当广的工作。**SCP:SL 中的 Epsilon-11 能参与 SCP 重收容/击杀、Scientist 救援、D-Class 缴械押送/处置和敌对人类交战。一个专业单位若只带更强枪、广播和“搜索—交互—守点—撤离”文字，身份差异很弱。
4. **不建议全局固定“收容响应保护期”，不建议默认限制人工核弹。**更稳妥的研究基线是：在有效、获准的危机期间，让 M05 有一次正常候选评估机会；机会可以因无候选、无参与者、危机解决或原版终局而跳过，不保证事件数量，也不阻止原版选择。
5. **如确实需要可玩干预，先研究事件专属、可反制的单点局部门禁租约。**全局 Surface 封锁和无来源区分的 Warhead 拦截会直接破坏增援、逃脱、核弹控制与残局，并且当前设施状态事实不足以安全实现。
6. **设施 recovery 应首先表示插件拥有的资源已释放、局部危机状态被复核、恢复报告已登记。**不得把门/灯/核弹/079 等原生状态重置成虚假的“正常”，不得回滚真实逃脱、净化、核爆或原版 回合 End。

## 1. 方法与证据标签

- **原著事实**：引用 SCP Wiki 单篇文章或指南实际写出的内容。SCP Wiki 是多作者协作作品，单篇文章不是整个 SCP 宇宙的唯一正史。
- **官方游戏机制**：Northwood 官方 SCP:SL Wiki、官方补丁说明或游戏商店页。数值以版本与服务器配置为准。
- **仓库事实**：当前仓库代码、架构与正式契约。接口或枚举存在不代表生产事件已接线。
- **设计推论**：从上述事实推导的 Site-02 玩法建议，尚未批准或实现。
- **未知/未验证**：没有可靠 provider、当前版本说明、源码、目标服务器实测或完整录像支持的主张。

版本基线：截至研究日可查到的 SCP:SL 最新稳定公告是 14.2.7（2026-05-30）；官方 Wiki 的 14.2.6 条目在 2026-10-10 更新，但 14.2.7 公告已经发布。DMS 的本文数值以 14.2.3 官方补丁为校准。不能把公开默认配置直接当作目标服务器现行配置。[14.2.7 公告](https://scpslgame.com/news/)、[14.2.6 官方 Wiki](https://en.scpslgame.com/index.php?title=Updates%2F14.2.6)、[14.2.3 补丁](https://en.scpslgame.com/index.php?title=Updates%2F14.2.3)

## 2. 把《封锁程序》读成框架，而非游戏规则

《[Lockdown Procedures](https://scp-wiki.wikidot.com/lockdown-procedures)》与[中文译文](https://scp-cn.wiki/lockdown-procedures)是具体叙事文本中的 Foundation Orientation Manual。其贡献是把应急响应拆成可读的组织流程，不代表整个 SCP 宇宙统一采用 Site-81 的细节。

| 原文概念 | 原文可支持的含义 | 转成 Site-02 时的边界 |
|---|---|---|
| LRC | 现场发出包含 Site Number、Priority、Class 的压缩求援信息。 | 项目 D-LRC 不是 LRC。D-LRC 评估回合压力、控制和响应级；不要把名称相近写成同一规则。 |
| Priority A–E | 响应紧迫度；A 最紧急。原文所列小时级响应时限属于故事设定。 | 不要把小时数换算成游戏秒数。 |
| Threat Class | 描述威胁来源/性质，可组合；文章明确区分来源类别 与紧迫度 Priority。 | 不要把一项危机标签或 MTF 名称当作严重度。 |
| Lockdown Degree | O4 评估后的封锁响应层级；更高 Degree 会提高 ARI 使用程度。 | 文本没有完整 Degree 阈值表，不能据此发明 L1–L5 世界控制权。 |
| O4 Command | 负责接收 LRC/警报、组织和授权跨站响应的通讯调度团队。 | 不是“在线的一名高等级玩家”，也不等于 M05 Director。M06 只是现有 M05 Foundation 普通 SUPPORT 多候选的有限选择层。 |
| ARI | 针对特定风险的自动化措施。例：AR-1 是经 O4 lead operator 批准的人工确认地表 Alpha warhead；AR-5 可按范围控制门、通信、供电、通风；AR-6 以不同药剂应对特定威胁并涉及伦理授权。 | 原文支持的是有限、分型和授权，不是插件可任意关闭所有门、广播和核弹。 |
| MTF/AMTF | 承担封锁期间的即时响应；重型 AMTF 面向更大规模或特殊威胁。 | MTF 不等于统一职业树，也不要求所有异常都由新队伍处理。 |
| 撤离与恢复 | 先按风险疏散/避难；威胁已中和或重收容后再提取、隔离、清点、清理、转运、调查与恢复。 | 不能照搬 2–3 分钟避难室关门、把 SL 玩家强制关在区域或取消原版逃脱。 |

《[Security Clearance Levels](https://scp-wiki.wikidot.com/security-clearance-levels)》也明确把 clearance 描述为信息访问许可，并受 need-to-know 与披露负责人约束；它不是简单军衔，也不自动赋予每名高级玩家所有现场权限。该页面是写作指导文章，并非法律或实时游戏权限规则。

《[Mobile Task Forces](https://scp-wiki.wikidot.com/task-forces)》是组织索引，各条目描述不同使命；索引中的列表可给单位定位证据，但不能证明所有不同 canon 都服从一个统一编制。Eta-10 的页面定位是调查、获取和初始收容视觉认知危害、视觉模因或需要间接/替代观察的对象；此事实只用于解释文献，不重开项目当前 Eta-10 暂缓决定。

《[Dr. Mackenzie’s Containment Protocols](https://scp-wiki.wikidot.com/mackenzie-containment)》是作者公开标注为主观写作建议的文章。它的设计价值是：程序要针对异常的特殊性质；常规设施安保可视为默认能力，不必每个对象都重复；只保留有理由的特殊步骤，避免冗长模板。这是文章写作指导，不是全部原著的硬规则。

## 3. Site-02 响应流程：原著参考与项目原创分层

建议把响应系统看作一组阶段与分型操作，不新增一个重算危机严重度的“总威胁分数”。

| 阶段 | 来自原著/官方游戏的事实 | Site-02 项目适配（设计推论） | 退出条件 |
|---|---|---|---|
| 0. 常态与基础安保 | 多异常设施有普通安保、权限控制和响应资源（Mackenzie 写作指导）；SCP:SL 本身已有 SCP、人类、门、物品、发电站、核弹和波次。 | 常规局势由原版阵营和原版事件规则处理。MTF 事件 不是每局的开局必选项。 | 出现可信的异常、设施或外部袭击事实。 |
| 1. 发现与报告 | LRC 传达站点、优先度和来源类别；授权人员可发报。 | M01/M03/M04/M04.5 是当前项目各自所有的回合事实。只有同一 RoundId 的有效评估和活跃 Episode 可以进入候选；Warhead 可用、单一角色存在或 FDI 高不能独自充当“危机”。 | 事实过期、Episode 解决、回合结束或不满足任务所需目标。 |
| 2. 威胁定型与操作教义 | LRC Class 描述威胁类型；ARI、人员行为和撤离指引因类型而异。 | 通过获准的 Crisis Tag 和任务专属事实组合，选择“战斗/隔离/避让/观察/证据保全”等行为。D-LRC 仍是压力/控制评估，不被重新解释成原著 LRC 或危机严重度。 | 处置路径已明确，或事实不足时退回普通响应/等待，不伪造条件。 |
| 3. 选择响应规模 | 原文由 O4 决定响应并按需要部署 MTF/AMTF/ARI；现场安保仍有职责。 | 不同情况可使用常规安保、E11、已有 MTF 任务配置，或可选 M05 事件。普通 E11 能完成的工作无需专属 MTF 卡。 | 候选不存在、参与人数不足、条件不合法时跳过。 |
| 4. 现场处置 | MTF 参与即时响应；具体 SCP 的特殊程序可能要求避开、隔离或以特定手段处理。 | M05 事件 要引入清楚的玩家选择、敌方反制与事件状态。M07 技能改变一个关键时机/路线/风险，不因有技能就强行做独立事件。 | 目标被处理、危害到期、现场状态失效、风险超过任务范围，或原版终局接管。 |
| 5. 稳定、撤离、重收容 | Lockdown Procedures 先疏散/避难，MTF 承担即时救援与恢复；特定对象可能禁止撤离。 | 不统一规定所有人撤离。按 SCP 的暴露、传染、空间或行为风险处理；保留 Scientist/D-Class 原版逃脱、MTF/CI 出生与原版战斗。 | 危险事实消失或原版回合进入净化、手动 Warhead、DMS、回合 End。 |
| 6. 记录与恢复 | 原文把人员清点、医治、重收容、损害评估和原因调查放在恢复期；MTF 不永久驻场。 | 当前对局内只做必要的 事件 Complete/Fail/Rollback、释放插件自有资源和简报。大规模清理、检查、隔离可作为叙事结果，不伪装成对局中全图状态。 | 自有 lease 清理完成；原生事件与 回合 End 保持真实。 |

## 4. 同一“封锁”不能覆盖四种不同异常

Mackenzie 的“特殊收容程序必须特殊”与具体文章的程序互相印证：普适 Lockdown 是应急组织层；特殊程序由异常的传播、观察、接触和空间性质决定。

| 对象 | 原著明确内容 | 对封锁/撤离的启发 | 不能偷换成 |
|---|---|---|---|
| SCP-106 | 主体不允许物理接触；双层、悬浮收容单元；二级收容区出现异常活动会触发全站 Lockdown；腐蚀或失踪要上报，失踪人员视为失踪/阵亡，不得尝试营救。 | 这是隔离与观察优先的特殊程序。碰到 106 不等于“普通 E11 搜索并追杀”；强行救援可能违背文章专属程序。 | 游戏里要生成口袋维度目标，或可以安全读取腐蚀/失踪事实。原文程序也不能覆盖 SCP:SL 当前 106 玩法。 |
| SCP-008 | 008 被归为极端生物危害；感染经暴露黏膜和体液传播，不是空气或水传播；发生突破时文本要求焚毁/辐照，并明确 G2 sites 不应准备撤离程序。 | 可能需留在设施内、隔离并阻断外流，而非把感染者送到 Surface。生物危害的“撤离”必须按传播途径另行设计。 | 把所有 BIO 事件都做成向地表撤退，或声称 008 是空气传播。 |
| SCP-096 | 关押在气密钢立方体；禁止室内摄像/光学观察，改用压力传感器和激光探测；直接、视频或照片看到面部都可能触发反应。 | 信息控制和暴露管理可能比火力更关键：避免增加曝光媒介，区分目击者与未暴露者，不能用全图摄像头“侦察”解决一切。 | 把 Eta-10 当前暂缓变成已批准玩法；也不能把 SL 游戏中的 096 视线触发等同于文章的照片/视频设定。 |
| SCP-079 | 原著文章里的老电脑被双锁、离线存放，禁止联网/外设；SCP:SL 则将其作为可控设施系统的可玩阵营能力。 | 必须分别引用 SCP 原著与 SCP:SL 对局设计。游戏中的发电站、门、灯控制是 PvPvE 的可争夺机制；处理它时要保留玩家反制和 079 的权限，不可让插件无条件夺权。 | 声称原著 SCP-079 本来就以 SCP:SL 的方式控制 Site-02 全设施，或由事件强制重置原生门灯。 |

来源：[SCP-106](https://scp-wiki.wikidot.com/scp-106)、[SCP-008](https://scp-wiki.wikidot.com/scp-008)、[SCP-096](https://scp-wiki.wikidot.com/scp-096)、[SCP-079](https://scp-wiki.wikidot.com/scp-079)。

## 5. 普通 E11 已经覆盖什么

SCP:SL 官方 MTF 说明把 Site-02 的 Epsilon-11 定位为站点军方响应：重收容或终止 SCP、营救 Scientist、处置其他威胁；游戏中可消灭 CI，也能选择杀死或缴械押送 D-Class 到 Surface。MTF 的军衔、武器和波次规模本身已经带来战斗层级变化。官方 14.2.6 说明确认装备负重还会影响移动与耐力。[官方 MTF 页面](https://en.scpslgame.com/index.php?title=Mobile_Task_Force)、[官方重生机制](https://en.scpslgame.com/index.php?title=Spawning_Mechanics)、[14.2.6 装备移动改动](https://en.scpslgame.com/index.php?title=Updates%2F14.2.6)

| Vanilla E11 可做 | 仅在有证据/新机制时才值得专业化 |
|---|---|
| 使用枪械和装备与 SCP/敌对人类交战；选择推进、守点、撤退、转线。 | 依异常特定程序识别并处理不应被枪击解决的危害，如感染、视觉曝光、异常地形/拓扑、现实稳定。 |
| 重收容/击杀 SCP，处理武装威胁，协助原版设施恢复。 | 需要专用信息链、授权来源、保管关系、污染事实或安全路线 provider 的工作。 |
| 保护和营救仍在设施内的 Scientist。 | 操作改变危害传播/路线状态且有可见反制窗口的有限工具动作。 |
| 按原版规则对 D-Class 交战或缴械押送逃脱点；不能扩成 MTF 事件 独立的 D-Class 政策，DD-03 已批准不为 E11 增加特殊处置规则。 | 营级/重型部署必须改变行动规模或战区控制，而不只是把 E11 换成更强枪械。 |
| 使用门卡、门、发电机/079相关设施互动和 Surface 核弹控制点。 | 获取、保全或移交某件真实且有可验证身份/保管人的异常证物；不能只写“找到一个目标物”。 |

**E11 替代测试：**把单位名称替换成 E11 后，若队伍仍能以同一路线、同一交战方式、同一目标完成使命，当前提案更适合是 E11 任务配置、局部 M07 能力附加，或暂停。新 MTF 的名字、播报、装备色、目标数量都不构成独立玩法。

## 6. 任务配置、M07 技能、M05 目标的组合

以下是职责拆分建议，不改变当前模块边界。M07 现阶段不接 M02 主要 Wave，也没有已批准的 MTF 技能接口；当前架构声明 M07 不实现 MTF/GOI 强化或 事件包。任何 MTF M07 附加都需未来 负责人/运行时 明确批准，不能借用 SCP M07 角色能力合同直接视为可用。

| 层 | 应回答的问题 | 合理产物 | 不应承担 |
|---|---|---|---|
| 使命身份 / 配置 | 为什么这个响应者比普通 E11 更适合？ | 一种行动教义、工作范围、briefing 权限或可选路径。可以挂在常规 E11/既有响应上，不一定独占事件。 | 单独保证出场、胜利或特殊阵营。 |
| M07 技能 | 玩家多了哪个会改变决策的动作？ | 单次/短时、可中断、能被看见并有反制的工具；如一次小范围清除、一次信息标定。 | 仅加伤害、血量、HUD 标记或无代价免疫。 |
| M05 事件 | 为什么需要独立生命周期与多玩家协作？ | 存在具体有效目标，玩家与敌方有争夺/打断/绕行选择，结果可观察且不接管原版胜负。 | 以 MTF 身份在线、WarheadUnlocked、角色数量或 D-LRC 高值伪造危机。 |

适合作为后续研究的组合示例：

- **E11 Sweep：**默认 Foundation 响应，无 M05 事件、无额外 M07 技能。保持真实战斗、路线和原版目标。这是其他身份的比较基准。
- **Beta-7：**只在 M04 BIO 与独立、仍有效且可处理的环境危害事实同时成立时考虑。已有 M07 WorldEffect/Cleanse 生命周期能力，不等于有玩家交互输入、稳定 HUD 或 M05 hazard provider。若污染在参与者赶到前自然失效，就跳过或让其按既有时限结束，不延长污染。DD-04 已批准分离 Crisis 和 任务 facts；本建议不改该决定。
- **Nu-7：**DD-01 已把独立 CBRN 事件 暂停为 Nu-7 任务配置。更广义的步兵/工程/重型响应仍需证明多区域规模和普通 E11 无法承担的实际结果；不得通过 M02 扩波、改阵营或强行加出生人数证明“营级”。V2 新增 MTF 当前不进入阵容。
- **Alpha-4 / Delta-5：**研究上可比较成同一类“真实目标保管权 / 对抗回收”机制，然后由任务教义、触发来源或操作限制区分 配置；若同一张卡都只是拾取、携带、交接，则可能合并或只保留一个有效候选。当前无物件身份、保管状态 provider，仍不具备启动条件。
- **Eta-10：**文献定位确实远广于 096/173，但项目明确暂缓。此处不提出当前卡、能力或 事件 方案，不借本研究变相复活。

## 7. 前中期响应机会与回合节奏

### 为什么不建议全局固定保护期

SCP:SL 的波次和 DMS 就是回合节奏系统。官方 14.2.0 将默认主波间隔从 300 秒调到 330 秒、默认出生比例从 75% 降到 65%，理由是降低对 SCP 的压力。任何“暂时不能按核弹/不能出 Surface/不能逃脱”的机制都可能抵消原版平衡，并导致玩家认为系统替对局裁判。M05 出现合法候选，不等于必须开始事件。

另外校正之前 Phase 9 文档的一项陈旧 DMS 数值：14.2.3 把主波取得时 DMS 重置值调为 210 秒（此前 160 秒），DMS 默认进度为 240 秒，Mini-Wave 增加的进度调为 60 秒（此前 40 秒）；DMS 起爆倒计时期间暂停所有重生。版本页仍可能保留旧说明，正式研究应以对应补丁注释为准。[14.2.0 波次变更](https://en.scpslgame.com/index.php?title=Updates%2F14.2.0)、[14.2.3 DMS 变更](https://en.scpslgame.com/index.php?title=Updates%2F14.2.3)、[Warhead 页面](https://en.scpslgame.com/index.php?title=Warhead_Detonation)

### 四种方案比较

这些方案彼此不能叠加成累计管制链。下表参数是研究选项，不是批准值。

| 方案 | 触发与流程 | 明确退出条件 | 可玩性 / 代价 | 风险与适用人口 |
|---|---|---|---|---|
| A. 无世界控制的软响应观察窗（推荐研究基线） | M03 同回合结果有效；M04 有一项明确获准的 Active Episode；事件专属 D-LRC 门槛达标；M05 启用且现有正常调度有完整上下文时，只允许一次正常候选周期。没有候选、参与者不足或 M05 不可用时立即跳过。 | 完成一次正常候选评估；Episode resolved；回合 End/LOW_POPULATION_SUSPENDED；手动 Warhead 或 DMS 真正启动；或首个 Foundation 主要 Wave 已实际到场并记入 M02 时，关闭“前置响应机会”。不用这条规则取消之后正常 M05 调度。若未来提供 cycle cadence，研究上限可比较一个周期、最多约 45–60 秒；当前 M05 默认 CadenceSeconds=0，且评估处理只缓存上下文、周期另行显式创建，因此今天没有可依赖的自动计时机会。 | SCP、CI、Scientist、D-Class 都不失去选项；不会保证任何 事件。几乎没有玩家可见新鲜度，但最不伤原版。 | “响应保护”只有调度语义，不改变世界。16–45 人皆可跳过式使用；低人口没有候选也不需找替代玩法。**当前未实现 M05 自动调度链或生产 事件包。** |
| B. 人工核弹一次短暂启动仲裁（高风险备选） | 只研究第一次人工按键请求、且尚未开始倒数时的 10–20 秒公开确认；需有效获准危机、确实处在首个 Foundation 主要 Wave 到场前、控制未 Collapse、设施状态可信、触发来源能可靠区分人工与 DMS。它不能保证 事件 启动。 | 到期自动放开；首波已实际到场、Episode resolved、真实设施已 Collapse/Destroyed、回合结束、低人口暂停、人工倒计时已开始、DMS 启动或无法确认来源时立即放开。开始的原版倒计时不得暂停/加时/取消。 | 贴近 Lockdown Procedures 的 AR-1“需人类确认”设定，但游戏里会被体验为插件延迟玩家终局选项。 | 小人口 E/D 不建议；C 以上也只有在完整对局遥测证明首波前核弹常常抢跑且确实破坏对局时才值得试。当前 Warhead snapshot 没有可靠 Manual/DMS 来源事实，设施状态仍临时，故不能启用。 |
| C. 事件专属局部设施控制 | 某个已经合法开始的 M05 事件 选择一扇已地图验收的内部门/一条分支路。玩家需暴露操作并可被打断；至少留一条可走路径。效果建议 10–20 秒，门外有清晰提示。对手能绕行、抢路线、干扰或等待恢复。 | TTL 到期；事件 rollback/complete；门 owner 变化；079 原生控制竞争；Episode resolved；核弹手动启动/DMS/净化关区/回合 End/LOW_POPULATION_SUSPENDED。失败一律 fail-open。 | 产生真实的移动与路线选择，玩家反制明确；局部后果比全局禁令更自然。 | 16–19 不锁门；20–25 先做提示、不改门；26–31 可纸面/封闭服验证单门；32–45 才有空间验证，但仍不必增加同时封门数量。缺 Door lease、079 仲裁、地图安全路线 Provider、断线/卸载释放契约。2176 对插件门的反制不能假设已支持。 |
| D. 全局固定“保护期”/整个 Surface 封闭 | 在回合前中期固定若干分钟不让人工启动、全区上锁或不许通过 Surface。 | 通常只有计时到期；异常/低人口/技术失败时容易无清晰中止。 | 对 MTF 到场看起来有帮助，但玩家选择被系统强制冻结、损害最明显。 | 不建议。Surface 同时承载 MTF/CI 出生、Scientist/D-Class 逃脱和人工核弹控制；它是核爆后仍开放的区域。全封 Surface 会切断核心原版玩法。 |

### 核弹、DMS、区域门禁、Surface 必须拥有不同的权威

| 机制 | 游戏中的权威/职责 | 项目响应设计 |
|---|---|---|
| 人工 Alpha Warhead | 地下 Silo 将系统切到 Ready 后，持 Nuke Access 的玩家在 Surface 控制室按键启动；原版有公告、可取消阶段和最后不可取消阶段。 | 可以讨论一次短仲裁，但不得隐藏吞按键；没有可信来源判别或可逆 Adapter 就不做。倒计时开始后原版规则拥有权威。 |
| Dead Man’s Switch | 资源耗尽后的原版自动终局保护，获新重生会重置进度；14.2.3 后主波重置值 210 秒、基础进度 240 秒、Mini-Wave 增加进度 60 秒；触发后序列不应被插件停止。 | 绝不拦截、延期、取消、重置或通过伪造重生影响它。 |
| 局部门禁 | 单门/单区域可改变玩家路线与风险，可与 SCP-079 原生设施控制冲突。 | 只允许 事件 实例自己的短租约；门 owner、冲突仲裁、可见提示、绕行路线和失败释放都必须明确。 |
| Surface | MTF/CI 出生、逃脱、Warhead 按键与地表交火共用的回合空间；官方地图页称其始终可访问。 | 不全域封闭、不锁出生区、逃脱路线、电梯、Gate A/B 或整个核弹控制面。局部 Warhead 控制室门控也不是“封 Surface”。 |
| Decontamination / 回合 End | 原版空间/胜负推进。 | 事件可以读取并退出，不能重置、伪造或压过原版结算。 |

来源：[官方 Warhead](https://en.scpslgame.com/index.php?title=Warhead_Detonation)、[官方 Surface Zone](https://en.scpslgame.com/index.php?title=Surface_Zone)、[官方 Victory Conditions](https://en.scpslgame.com/index.php?title=Victory_Conditions)。

## 8. 对 16–45 人服务器的影响

本项目人口档按回合开始玩家数锁定：E=16–19、D=20–25、C=26–31、B=32–37、A=38–45。回合 Core 默认少于 16 不进入活动回合；活动中跌破最低人数会使当局不可逆 LOW_POPULATION_SUSPENDED。下表是设计适配建议，不是已经平衡的数据。

| 档位 | 设计约束 | 建议容许的响应形态 |
|---|---|---|
| E / 16–19 | 一个参与者死亡会显著改变人类/异常战力；任何锁门或参加人数竞争的影响最大。 | 只读候选与提示；不保留玩家、不禁门、不延迟手动核弹；没有合法参与者就跳过。 |
| D / 20–25 | 可以形成小队，但第二个玩家目标就可能把主战线抽空。 | 软观察机会；配置 优先复用已经到场的原版响应，不强建独立 事件 队。 |
| C / 26–31 | 可能有足够玩家做 2–3 人协作，但 MTF/CI/Scientist/D-Class/ SCP 仍共同争夺有限人数。 | 纸面走位后，可验证一个局部、有旁路、短租约的环境交互；不扩充 M02 人数。 |
| B / 32–37 | 有较高机会分出可观察目标与干扰者，但不应默认双方均匀分工。 | 可比较 配置 / 单一 M05 事件；参与者来源、死亡/断线、M02 同步与敌方反制必须在原型中真实验证。 |
| A / 38–45 | 可以容纳更复杂对抗，但也更容易出现拥挤、门控冲突、阵营滚雪球和 Surface 交通阻塞。 | 只扩大并发互动空间，不增加同时出现的事件数量或封控范围；主波比例与人数 cap 仍按原版/M02 边界。 |

官方 SCP:SL 14.2.0 默认最大出生比例由 75% 降到 65%，主波间隔从 300 秒增加到 330 秒，目的是降低增援对 SCP 的压力；目标服可改设置。项目 M02 cap 是上限而不是目标人数，也不应将 事件 participant 与普通 M02 wave 混为额外人口。[14.2.0 patch](https://en.scpslgame.com/index.php?title=Updates%2F14.2.0)、[项目 M02 契约](../../current/RUNTIME_CONTRACTS.md#m02-wave-contract)

## 9. 当前 M01–M05 能力与必要缺口

| 模块 | 当前可支撑 | 不能假设 |
|---|---|---|
| M01 | ACTIVE、RoundId、PopulationTier、最低人口暂停和开局槽位边界。 | 不提供 MTF 事件 额外槽位；不能在中途重新分档。 |
| M02 | 保留 Vanilla MTF/CI 阵营、Influence、Respawn Token、原版计时、候选选择、装备和出生；记录 主要 Wave 完成事实，且可配置 Mini-Wave 策略与人数 cap。 | 不提供 ForceWave、自选队伍、事件留人或额外 wave 参与者预留。 |
| M03 | 独立计算压力、Control、Theoretical/Final Response Level；M05 可读有效结果。 | 不读 Crisis Severity；不是 LRC，也不是事件强制时钟。 |
| M04 | Crisis Tags、Active/Resolved、Episode ID 与评估绑定。 | 没有 Severity；M04 Tag 不等于原著 Threat Class 或具体可操作目标。 |
| M04.5 | 设施秩序指数、历史与普通 SUPPORT 仲裁输入。 | 不是收容等级，不决定专业资格，也不证明某扇门/某个房间确实封锁。 |
| M05 | 读取 M01–M04.5 facts，筛选、重验并开始未来 事件；RequiredCrisisTags 是 AND。 | 没有通用 AnyOf/任务事实提供器/door ownership；Cadence 默认 0；HandleEvaluation 缓存上下文，显式周期创建单独调用；当前生产 事件包 未证实。 |
| FacilityState | 枚举有 Normal/Lockdown/Evacuation/Destroyed。 | Snapshot provider 只可靠地以核爆判为 Destroyed；其它仍暂时映射 Normal。因此不能基于它锁门、判断安全或解封。 |

若后续 Wave 要研究局部封控或恢复，真正必要而非“方便”的契约至少是：可信同轮 Incident/FacilityState 来源；可定位的 Zone/Room/Door 身份；事件独占、带失效自动释放的资源租约；与 SCP-079/原版 Door 控制优先级；地图旁路/出口安全验证；手动 Warhead 与 DMS 的来源阶段；回合 End、低人口、插件卸载、owner 死亡/断线的 fail-open cleanup。以上在当前快照中不齐全，属于运行时未知或待设计，不是已有功能。

## 10. 建议供后续 Wave 的结论与停止条件

- 先把 E11 当作 Site-02 正常应急行动的玩家体验基准。
- 当危机有真实、专属事实但不需要多人独立胜负目标时，优先考虑 任务配置 或一项受限 M07 能力；不自动申请新的 M05 事件。
- 只有当目标对象持续有效、需要多人分工、对手能主动干扰且结果可复核时，才让 M05 管理独立 事件。
- 没有目标 provider、路线验证或稳定撤离规则时，停在研究，不用事件创建的道具/房间替代缺失的真实危机。
- Eta-10 暂缓、V2 新增 MTF 不入阵容、DD-01～07 不变、M08 不承载节奏/设施控制。本文件不做最终 V1 MTF 审查。
- 研究优先推荐 A 软窗口；只有目标服务器的完整回合数据证明首波前人工核弹抢跑确实造成显著体验损失，才让 负责人 讨论 B；C 先做地图纸面走位和接口评估；D 不建议。

## 来源清单

- 原著/设定：[Lockdown Procedures](https://scp-wiki.wikidot.com/lockdown-procedures)、[中文译文](https://scp-cn.wiki/lockdown-procedures)、[Security Clearance Levels](https://scp-wiki.wikidot.com/security-clearance-levels)、[Task Forces](https://scp-wiki.wikidot.com/task-forces)、[Dr. Mackenzie’s Containment Protocols](https://scp-wiki.wikidot.com/mackenzie-containment)、[SCP-106](https://scp-wiki.wikidot.com/scp-106)、[SCP-008](https://scp-wiki.wikidot.com/scp-008)、[SCP-096](https://scp-wiki.wikidot.com/scp-096)、[SCP-079](https://scp-wiki.wikidot.com/scp-079)。
- 游戏：[SCP:SL MTF](https://en.scpslgame.com/index.php?title=Mobile_Task_Force)、[Spawning Mechanics](https://en.scpslgame.com/index.php?title=Spawning_Mechanics)、[Alpha Warhead/DMS](https://en.scpslgame.com/index.php?title=Warhead_Detonation)、[Surface Zone](https://en.scpslgame.com/index.php?title=Surface_Zone)、[Victory Conditions](https://en.scpslgame.com/index.php?title=Victory_Conditions)、[14.2.0](https://en.scpslgame.com/index.php?title=Updates%2F14.2.0)、[14.2.3](https://en.scpslgame.com/index.php?title=Updates%2F14.2.3)、[14.2.6](https://en.scpslgame.com/index.php?title=Updates%2F14.2.6)、[14.2.7 公告](https://scpslgame.com/news/)。
- 项目事实：[ARCHITECTURE](../../current/ARCHITECTURE.md)、[RUNTIME_CONTRACTS](../../current/RUNTIME_CONTRACTS.md)、[EVENT_DESIGN_DECISIONS](../../events/catalog/EVENT_DESIGN_DECISIONS.md)、[MISSION_IDENTITY](../../events/catalog/MISSION_IDENTITY.md)、[Phase 9 回合循环](SCP_SL_ROUND_LOOP.md)、[Phase 9 封锁与节奏专题](LOCKDOWN_RESPONSE_AND_TEMPO.md)。
