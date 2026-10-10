# Phase 7 — Event Content Audit

**审计状态：**审计完成；仅为 Phase 7 内容审计建议，不是事件重写、负责人批准、实现准入或删除决定。
**基线：**本地 main，起始 HEAD d48acfe67f1b9b96a66b393d06d905bea233a89b。
**审计范围：**EVENT_DESIGN.md 中现存的 47 个正式 Event ID。仅读取仓库文档、当前源码契约与 Phase 4 已归档研究；本轮没有开展外部研究。

本文回答“卡片目前写了什么、玩家能否据此理解、差异是否成立、下一步需要什么”。原卡、Phase 5 Sample、Mission Identity 与证据档案均未修改。Phase 5 Sample 只用作已研究样板和差异参照，不能视为正式卡已迁移。

## 1. 审计基线与判定口径

| 检查项 | 仓库现状 |
|---|---|
| 正式 Event ID | 47 个，唯一，无重复 |
| 有参与者 Tier Profiles | 37 张 |
| Population: None | 10 张 |
| ProductionReady | 47 张均为 NO |
| IsEnabled | 47 张均为 false，标注未注册 / Pending 注册门禁 |
| 当前 M05 Category | 仅 Support / NonSupport；卡片 Event Type 不是 M05 Category |
| Event Pack | 尚未实现；文档中的接口/服务不能据此视为生产能力 |

ProductionReady=NO 表示正式 Director Header / population / eligibility / runtime 门禁尚未满足，不等同于每张卡的玩法都失败。反之，玩法有趣也不会让卡片自动 Ready。

### 1.1 逐卡审计维度

每张卡均记录：

- **现有流程：**只复述 EVENT_DESIGN 卡片中的目标、阶段和动作；空白视为未写，不补成设计事实。
- **清晰度：**能否从卡片知道当前目标、下一行动、目标识别方式和停止条件。
- **玩家行为：**卡片是否明确谁拿、去哪、做什么、什么会中断或易手。
- **信息与反制：**目标如何被发现；对手除击杀外能否改变目标状态。
- **回合影响：**成功/失败是否改变实际对象或局势；是否把插件结算误当作原版胜负。
- **身份与重复：**按部署原因、目标类型、行动流程、信息、反制、成功含义比较；共享底层框架不自动构成换皮。
- **停滞与复杂度：**丢失目标、长时间站点、路线不可达、等待、强制参与、回合结束等风险。
- **依赖与状态：**未实现 Provider、资源所有权、参与者生命周期、条件表达、Source/Category 等均单列为待办。

“未说明”不等于机制不存在；审计只判断读者能否从当前卡片得知。过度依赖项目内部缩写或后台标记时，记录为可读性问题，不替作者补写解释。

### 1.2 Verdict 的含义

每个 Event ID 仅给一个审计建议：KEEP、REWORK、MERGE_FRAMEWORK、RARE、CUT 或 PENDING。它们均不是 M05 字段，也不授权重写、删除、合并 Event ID 或改变负责人决定。

- **KEEP：**当前核心定位值得保留；局部边界仍须按批准决定和 Runtime Contract 收敛。
- **REWORK：**卡片中的流程、权限、结果或条件需要重做后再评。
- **MERGE_FRAMEWORK：**保留身份与 Event ID 的前提下，建议共享目标/执行框架；不等于合并组织或删除卡片。
- **RARE：**仅建议作为低频、高前置的候选；不代表已批准 Rare Scenario。
- **CUT：**建议 Phase 9 评估是否保留该独立卡；不是删除决定。
- **PENDING：**负责人已暂停/暂缓，或缺少足以形成当前可审设计的关键决定；不得被误读为 KEEP。

### 1.3 已批准决定边界

以下以 [EVENT_DESIGN_DECISIONS.md §3](EVENT_DESIGN_DECISIONS.md#3-ratified-decisions-integration-status-and-phase-7-baseline) 为准：

- DD-01：FOUNDATION_NU7_CBRN 的独立事件概念为 INDEPENDENT_EVENT_SUSPENDED；保留 ID 与历史，CBRN 仅为 Nu-7 Mission Profile；没有自动获得 Rare 资格或 Profile 实现。
- DD-02：GOI_UIU_INVESTIGATION 为 DESIGN_DEFERRED；不批准 Site-02 进入前提或任何具体 UIU Mission Premise。CHAIN_UIU_BIOHYBRID_RAID 另行审查，不因名称自动延期。
- DD-03：E11 Event 不增加 D-Class 处置规则；不得由它改写原版关系、权限或 Winner。
- DD-04：Crisis BIO、Role Threat、Environmental Hazard、Mission Eligibility 分开声明；M05 RequiredCrisisTags 仍为 AND，缺失的 AnyOf / Fact Provider 不得假设已实现。
- DD-05：Facility Blackout 继续由 M05 Event 生命周期管理；Incident 是 Gameplay Profile，不是新的调度类别；slot、并发、持续时间和资源仲裁未批。
- DD-06：事件结果与生命周期、参与者状态、原版胜负分开；真实世界变化可间接影响回合，但常规事件不直接指定原版 Winner 或强制 Round End。

## 2. 47 卡目录与现行门禁

“Tier Profiles”表示卡片定义 E/D/C/B/A 人数计划；“None”表示文档明确没有刷新人员。所有卡目前均未注册且 ProductionReady=NO。

| Event ID | 原卡位置 | Event Type | Population | ProductionReady |
|---|---:|---|---|---|
| GOI_FACILITY_ASSAULT | §4.1 | Objective | Tier Profiles | NO |
| GOI_GOC_ASSESSMENT | §4.2 | Objective/Chain | Tier Profiles | NO |
| GOI_GOC_THAMATURGIC_STRIKE | §4.3 | System/Objective | Tier Profiles | NO |
| GOI_UIU_INVESTIGATION | §4.4 | Objective | Tier Profiles | NO |
| GOI_CHAOS_ALPHA_ASSAULT | §4.5 | SpawnOnly/Objective | Tier Profiles | NO |
| GOI_CHAOS_SABOTAGE_CELL | §4.6 | Objective | Tier Profiles | NO |
| GOI_GRU_P_INTERVENTION | §4.7 | Objective | Tier Profiles | NO |
| GOI_SCARLET_KING_RITUAL | §4.8 | System/Objective | Tier Profiles | NO |
| GOI_SERPENTS_HAND_RESCUE | §4.9 | Objective/System | Tier Profiles | NO |
| GOI_GOC_BIO_RECOVERY | §4.10 | Objective | Tier Profiles | NO |
| CHAIN_UIU_BIOHYBRID_RAID | §4.11 | Chain | Tier Profiles | NO |
| FOUNDATION_NU7_CBRN | §5.1 | SpawnOnly/Objective | Tier Profiles | NO |
| FOUNDATION_ALPHA1_COMMAND | §5.2 | Objective | Tier Profiles | NO |
| FOUNDATION_BETA7_BIO | §5.3 | Objective | Tier Profiles | NO |
| FOUNDATION_ETA10_VISUAL | §5.4 | Objective | Tier Profiles | NO |
| FOUNDATION_ALPHA4_COURIER | §5.5 | Objective | Tier Profiles | NO |
| FOUNDATION_DELTA5_SWEEP | §5.6 | Objective | Tier Profiles | NO |
| FOUNDATION_GAMMA5_AP5 | §5.7 | System/Objective | Tier Profiles | NO |
| FOUNDATION_QRT | §5.8 | SpawnOnly | Tier Profiles | NO |
| FOUNDATION_ALPHA9_SURFACE | §5.9 | Objective | Tier Profiles | NO |
| FOUNDATION_TAU5_RECURSION | §5.10 | Objective/System | Tier Profiles | NO |
| FOUNDATION_E11_SWEEP | §5.11 | SpawnOnly/Objective | Tier Profiles | NO |
| FOUNDATION_ZETA9_MOLE_RATS | §5.12 | Objective/System | Tier Profiles | NO |
| FOUNDATION_PSI7_ENGINEERING | §5.13 | Objective | Tier Profiles | NO |
| FOUNDATION_SIGMA9_RECON | §5.14 | Objective | Tier Profiles | NO |
| FOUNDATION_NU7_INFANTRY_ASSAULT | §5.15 | Objective | Tier Profiles | NO |
| FOUNDATION_NU7_ENGINEER_RESPONSE | §5.16 | Objective | Tier Profiles | NO |
| FOUNDATION_NU7_NWS_SECURITY | §5.17 | Objective | Tier Profiles | NO |
| FOUNDATION_MU4_CYBER_RESPONSE | §5.18 | Objective | Tier Profiles | NO |
| FOUNDATION_KAPPA10_CYBER_ANOMALY | §5.19 | Objective/System | Tier Profiles | NO |
| FOUNDATION_LAMBDA5_REALITY_STABILIZATION | §5.20 | Objective/System | Tier Profiles | NO |
| FOUNDATION_THETA90_TOPOLOGY | §5.21 | Objective/System | Tier Profiles | NO |
| FOUNDATION_IOTA10_JURISDICTION | §5.22 | Objective | Tier Profiles | NO |
| FOUNDATION_OMEGA1_ETHICS_REVIEW | §5.23 | Objective | Tier Profiles | NO |
| FOUNDATION_MU13_INCORPOREAL | §5.24 | Objective | Tier Profiles | NO |
| FOUNDATION_BETA1_COUNTERINFILTRATION | §5.25 | Objective | Tier Profiles | NO |
| SYSTEM_ARI_DOOR_OVERRIDE | §6.1 | System | None | NO |
| SYSTEM_ARI_LIGHTS | §6.2 | System | None | NO |
| SYSTEM_EMERGENCY_EVACUATION | §6.3 | System | None | NO |
| SYSTEM_079_FACILITY_TAKEOVER | §6.4 | System | None | NO |
| SYSTEM_DECONTAMINATION_OVERRIDE | §6.5 | System | None | NO |
| SYSTEM_GENERATOR_CASCADE | §6.6 | System/Objective | None | NO |
| SYSTEM_POCKET_RIFT | §6.7 | System | None | NO |
| SYSTEM_MEMETIC_BROADCAST | §6.8 | System | None | NO |
| SYSTEM_DEADMAN_SWITCH | §6.9 | System/Objective | None | NO |
| CHAIN_RANDOM_CHAMBERS | §6.10 | Chain | Tier Profiles | NO |
| CHAIN_FACILITY_BLACKOUT | §6.11 | Chain/System | None | NO |

## 3. GOI 与跨组织事件逐卡审计

### 3.1 GOI_FACILITY_ASSAULT — REWORK

- **原卡 / 状态：**§4.1；GOC 从 Gate B 进入，控制 HCZ 核弹操作后前往 Surface 启动弹头；胜利为核弹进入不可逆阶段且至少一名成员撤离。ProductionReady=NO，IsEnabled=false。
- **清晰度与动作：**路线、两个原生控制区域和阶段可理解；“将弹头切换到 Ready”与核弹授权、锁定和撤离的状态顺序仍需要明确适配，不同动作不是同一目标。
- **信息、反制、结果：**对手可在路线上阻挡并争夺控制；实际 Warhead 状态会改变回合，属于高影响且不可轻易回滚的目标。卡片同时写“失败转换恢复”与真实核弹状态，必须按 DD-06 区分临时资源 cleanup 和已经发生的原版状态。
- **身份与风险：**若只剩武装夺区和启动核弹，Generic Gunmen Test 仍成立；GOC 的专属交战/成功意义尚未形成。Tutorial 撤离不能自动算原版 Escape 或 Winner。
- **依赖 / Phase 8：**Warhead adapter、Tutorial outcome、Source/Category、人员计划、授权规则；地图阶段和锁定边界需 Runtime/实服验证。Lore/Server/GOC 身份没有本卡专属外部证据。
- **修订方向：**保留“改变 Warhead 争夺”的设计价值；先冻结许可对象、不可逆点、Foundation/GOC 的胜败影响，再写完整对抗过程。

### 3.2 GOI_GOC_ASSESSMENT — REWORK

- **原卡 / 状态：**§4.2；GOC 从 Gate A 带记录器检查 3 个随机房间，每处交互 20 秒；完成 2 个目标可申请后续事件，完成 3 个并撤离才胜利。ProductionReady=NO，IsEnabled=false。
- **清晰度与动作：**“扫描/记录/检查”没有说明每房提供何种不同信息、玩家怎样发现目标或扫描后如何改变计划；卡片中的“房间里拿起记录器”和“携带一件扫描记录器”对象关系不一致。
- **反制、世界影响：**基金会可以攻击，混沌可以抢记录器，但没有重选/找回/失效结案规则。扫描本身没有定义可观察的设施变化；后续请求才是潜在世界影响。
- **身份与风险：**容易成为随机三房间站点模板，和 UIU Investigation / Iota-10 证据处理共用“取得信息—交接”外壳。Assessment 与执法证据必须在信息用途和后续决定上分开。
- **依赖 / Phase 8：**L3 与 GOI/CON 的 OR 冲突是待 Condition Model 的语义问题；M05 Crisis AND 不可用来替代。后续事件的先决事实、记录器 identity、携带丢失恢复、交互对象 Provider 均待定。
- **修订方向：**若保留，三次调查必须产生不同的判断或路线，而不是三次等时长扫描；未完成 2/3 的状态和后续资格需一致定义。

### 3.3 GOI_GOC_THAMATURGIC_STRIKE — RARE

- **原卡 / 状态：**§4.3；GOC 把三件 SCP-244-A/异常雾罐送至三个节点，每处交互 25 秒，关闭关联仪式或通道。ProductionReady=NO，IsEnabled=false。
- **清晰度与动作：**拾取、搬运、放置、维持交互、目标消失的框架可脑补；每个节点如何被看见、为什么要去、效果如何逐步升级仍未说明。三处相同读条有 STATIC_HOLD / EXCESSIVE_TRAVEL 风险。
- **反制、结果：**目标可被抢，属于非击杀反制；关闭节点会改变事件生成的仪式/裂隙，但当前没有统一 Node Provider 或定义什么算“关闭”。
- **身份与风险：**奇术任务适合低频特殊场景，但目前目标由猩红之子或“其他异常节点”提供，组织身份和可感知性均依赖定制场景。与 Tau-5、Lambda-5、Theta-90 的“多个异常标记点”有框架风险，不足以认定玩法相同。
- **依赖 / Phase 8：**AnyOf(node exists) 不能被写成 RequiredCrisisTags AND；节点来源、有效期、玩家视觉表现、异常效果、资源 cleanup 未实现。Lore 未在 Phase 4 专门研究。
- **修订方向：**仅保留为 Rare 候选；需一个已批准、玩家可观察且能被反制的具体仪式/奇术事件作为前置。

### 3.4 GOI_UIU_INVESTIGATION — PENDING（DESIGN_DEFERRED）

- **原卡 / 状态：**§4.4；卡片写 UIU 进 Site-02 取证并能依据 Badge 识别“违法人员”；规格要求入口区 5 个调查终端，每个 30 秒，至少完成 3 个后撤离。ProductionReady=NO，IsEnabled=false；DD-02 已暂缓该独立事件。
- **清晰度与权限：**简要玩法讲调查记录器与线索，正式目标却是 5 个重复终端；“违法 Badge”由事件击杀生成，且卡片没有授权人、案件、证据规则或拒绝合作的处理。这不仅是 Runtime 缺 Provider，还是 UIU 进入和处置的 Project Premise 未批准。
- **反制、世界影响：**原卡未定义对手能否移动/藏匿终端、改变证据结论或拒绝交接；“带走资料”没有指定实际对象。成功/失败与任务证据状态不一致。
- **身份与风险：**调查意图可以区别枪手，但原规格退化为武装人员连续站点；Phase 4 Dossier 认为 Generic Gunmen Test 仅 PARTIAL，证据与授权仍未解决。[UIU Dossier：LORE-002..004、TECH-009、SL-010..011]
- **依赖 / Phase 8：**DD-02 不批准 Phase 5 的有限联合调查；不得以该候选写进设计结论。Tutorial、Relation、证据、权限等均不能因此开始开发。
- **修订方向：**保留历史与 Event ID，维持 PENDING；只有负责人重新开启该事件并批准 Mission Premise 后再审。不可把 UIU 默认 Site-02 管辖权当现有事实。

### 3.5 GOI_CHAOS_ALPHA_ASSAULT — REWORK

- **原卡 / 状态：**§4.5；Alpha 重装队从地表推进、清除 Foundation 战斗力量并为 D-Class 开路；卡片又称 SpawnOnly 无独立胜利，Objective 模式则要求 Foundation 目标清空且成员撤离。ProductionReady=NO，IsEnabled=false。
- **清晰度与动作：**“突破指定防线”出现在简要玩法，规则却把目标写成清除所有现存 Foundation 战力，没有指定哪条路线、谁是目标或是否必须护送 D-Class。
- **反制、结果：**仅有战斗与全灭反制；人员逃离不是强制目标，缺少实际世界状态的成功定义。目标策略在 SpawnOnly 与 Objective 两种模式间未冻结。
- **身份与风险：**Mission Identity Matrix 明确标出 Generic Gunmen 风险；重装备不是身份。与 Nu-7 Infantry / QRT / GOC Assault 共用武装推进外壳。
- **依赖 / Phase 8：**Chaos 目标路线、D-Class 选择/关系、参与者胜负、Source/Category 和 M02 刷新关系；本轮不制定 D-Class 政策（DD-03 只约束 E11）。
- **修订方向：**先决定 Chaos 要为谁开出什么通路、成功后哪项真实逃生/控制状态改变；若只需要多一波 Chaos，应作为共享刷新框架审查，而非把装备当独立目标。

### 3.6 GOI_CHAOS_SABOTAGE_CELL — REWORK

- **原卡 / 状态：**§4.6；携带伪装破坏装置到发电机、门、Intercom 等目标，两个点放置 20 秒、随后 90 秒倒数；任意玩家可拆除。ProductionReady=NO，IsEnabled=false。
- **清晰度与动作：**目标对象、位置和装置是什么未固定，四类目标中“指定门”没有枚举；正文先说装好后守一小段，规格又说需至少 2 个目标、每个倒数 90 秒。
- **反制、结果：**抢夺和拆除清楚；清理却要求恢复 Door/Generator 原状态，可能覆盖玩家已造成的真实状态，违反 DD-06 对真实结果与临时资源 Cleanup 的区分。
- **身份与风险：**设施破坏可作为 Chaos Profile 的识别点；和 NU-7 Engineer / Generator Cascade / Door Override 共用真实设施目标，但阵营目的可不同。若“炸装置—站点—恢复快照”成为唯一玩法，则真实世界影响不稳。
- **依赖 / Phase 8：**目标/Item Identity、安装/拆除动作、对象破坏是否真实可逆、资源 ownership 与 EventInstanceId；SYS/SEC/GOI 的 OR 条件未实现。
- **修订方向：**明确破坏哪种实际功能、什么状态不可回滚，及对手怎样复原；不能把原生 Generator 的 SCP-079 收容流程当普通设施损坏。

### 3.7 GOI_GRU_P_INTERVENTION — REWORK

- **原卡 / 状态：**§4.7；每局最多三次的合同小队随机选择 Foundation/Chaos Support，取得一个指定 SCP 物品或 Sample 并带到 Gate B。ProductionReady=NO，IsEnabled=false。
- **清晰度与动作：**流程可理解，但合同交付方、具体物品池、为何目标是该物、如何得知最后位置没有定义；“合同物品可能是录音带、钥匙卡、SCP Item”跨越不同语义。
- **反制、结果：**他人可抢夺、持有者死亡掉落并显示最后已知位置；毁损和永久离场失败。未解释如何防藏匿/为何交付会改变回合。
- **身份与风险：**Mission Identity Matrix 的 Generic Gunmen Test 为 YES；合同词汇本身未证明是 GRU-P 专属。与 Alpha-4 / Delta-5 / Iota-10 共用取物交接外壳。
- **依赖 / Phase 8：**Round-scoped 出场次数事实、合同来源、Item ID、Source 与 Relation 决策、失物追踪与 Tutorial Round End。
- **修订方向：**若保留，先建立合同方和目标类别如何改变玩家决策；固定一个有意义的交付结果，不随机换名称来代替使命差异。

### 3.8 GOI_SCARLET_KING_RITUAL — RARE

- **原卡 / 状态：**§4.8；教团把 SCP-244-A 带至 HCZ_106 连续维持 240 秒；仪式失败可由抢走容器或区域失守触发。ProductionReady=NO，IsEnabled=false。
- **清晰度与动作：**载体和目标位置明确，但简要玩法称“手提灯”，规则称 SCP-244-A；容器是仪式火种、节点还是效果展示未定。四阶段中后三段主要是静态守点。
- **反制、结果：**敌人可以夺物/带离，非击杀反制成立；失败后容器损毁/区域状态与仪式的实际结果没有具体世界变化。
- **身份与风险：**独特性依赖高概念组织和被看见的祭仪状态；MISSION_IDENTITY 将其 Natural Trigger Test 记为 NONE、Custom Scenario Dependency HIGH。与 GOC Thaumaturgic Strike 都是定制节点/仪式状态，但阵营目的不同，宜共享事件节点框架，不直接判成换皮。
- **依赖 / Phase 8：**组织来源与名词证据未研究；SCP-244-A 与容器/区域识别、240 秒静态体验、SCP 关系分支、条件 OR、效果回滚需设计/验证。
- **修订方向：**保留低频候选，缩短或拆解纯守点时间须由后续玩法重审决定；不要把卡片自称的组织身份当已核实 Lore。

### 3.9 GOI_SERPENTS_HAND_RESCUE — REWORK

- **原卡 / 状态：**§4.9；二选一：护送一名选定 SCP 到 Surface，或带出 2 个可回收 SCP 物品；另有固定双 Wormhole 和 90 秒冷却。ProductionReady=NO，IsEnabled=false。
- **清晰度与动作：**“愿意合作的人形异常”与“指定 SCP 物品”是完全不同的主体，缺少如何选择、是否同意、是否可被移动及谁触发传送的规则。
- **反制、结果：**Foundation 可拦截、Chaos 可抢、SCP 可能误判；但事件关系会禁止对选定 SCP 伤害，可能覆盖其自主行为。成功撤离有实际世界状态，但原版 Escape 与插件传送必须分开。
- **身份与风险：**救援对象选择权可区别 Alpha-9，但当前关系保护和固定 Wormhole 不等于组织身份。高定制传送可能压过 SL 原生路线。
- **依赖 / Phase 8：**对象同意/选择 Provider、SCP faction relation、Item identity/数量、临时传送和范围安全、死亡/重收容状态。
- **修订方向：**每张任务只采用一种救援主体；让被救目标有可理解的目标/意愿和失败方式。传送不能抹掉路线反制。

### 3.10 GOI_GOC_BIO_RECOVERY — REWORK

- **原卡 / 状态：**§4.10；L4 + BIO，要求 SCP-049 或“很多”049-2；从 049 区/随机 BIO 房间回收 Sample 至 Gate B。ProductionReady=NO，IsEnabled=false。
- **清晰度与条件：**实体样本易手与运输可读；但样本生成来源、可见标记和如何取回未定义。“BIO 且 049 alive 或 049-2 过阈值”将 Crisis 与 Role Threat 混作任务资格，未要求环境污染。
- **反制、结果：**夺物和死亡掉落是有效反制；Sample 被删/被毁如何影响世界未定义，cleanup 删除目标本身也不能取代结算记录。
- **身份与重复：**它是竞争性样本回收，不等于 Beta-7 的环境净化；但当前卡没有写明样本为何属于 GOC、与谁竞争、取走后改变什么。与 Alpha-4/GRU-P 等取物卡共享框架风险。
- **依赖 / Phase 8：**遵守 DD-04：按本卡目标声明 Crisis + Role Threat + 是否需要 Environmental Hazard，不套用 Beta-7 条件；M05 目前没有该 Mission Fact predicate。Sample Provider、阈值、AnyOf 与清理/世界结果均待定。[Beta-7 Dossier：SL-008..009、LORE-001；Phase 4 没有证明 GOC 样本流程已验证]
- **修订方向：**保留 Bio Recovery 与 Cleanse 的职责差异；先定义回收目标的来源、竞争方与真实价值，再冻结资格条件。

### 3.11 CHAIN_UIU_BIOHYBRID_RAID — REWORK

- **原卡 / 状态：**§4.11；UIU 先关闭三个实验终端，第二阶段在完成两个终端后生成 049-2，最后取样本撤离。ProductionReady=NO，IsEnabled=false。
- **清晰度与流程：**三个终端/两个终端的触发矛盾；简要玩法说“收集三件记录器”，规格却是关闭终端。第一阶段没有可复述的信息变化，目标点随机，末段 Sample 来源未指定。
- **反制、结果：**基金会可封路线、GOI 可抢 Sample；若无 Spectator 则改成伤害区域，替代机制改变玩家/阵营玩法却没有说明。失败/Outcome 不能只删对象。
- **身份与重复：**比独立 UIU Investigation 多出 BIO 目标，但未解决 UIU 为什么到场、能否对该实验室行动；不能因 DD-02 自动延期，也不能据 UIU 身份自动授权。与 GOC Bio Recovery 共用 Sample 护送框架。
- **依赖 / Phase 8：**单独冻结 Chain 前置、授权来源、终端发现的 hybrid fact、049-2 参与者来源、备用伤害区、安全退出与 DD-06 Outcome；RequiredCrisisTags AND 不可表示当前 OR。
- **修订方向：**逐阶段必须出现有因果联系的信息/局势变化；先确认此卡 UIU 前提是否独立获批，再进入玩法重写。

## 4. Foundation MTF 与内部任务逐卡审计

### 4.1 FOUNDATION_NU7_CBRN — PENDING（INDEPENDENT_EVENT_SUSPENDED）

- **原卡 / 状态：**§5.1；Nu-7 CBRN 组以 049/049-2 阈值或 CON+BIO 触发，可选污染目标/雾罐。ProductionReady=NO，IsEnabled=false。DD-01 已暂停独立事件概念，保留 Mission Profile、ID 与历史。
- **完整性：**原卡把基础 SpawnOnly、消灭角色、处理污染和搬运雾罐并列为不同模式，成功条件也在“目标全部处理/至少一人撤离/无独立胜利”间切换。玩家无法从卡片知道哪一种才是本事件主循环。
- **身份、反制与结果：**Phase 4 只部分支持 Nu-7 parent 级灾难响应；独立 CBRN 样本被判 RECONCEPT REQUIRED。当前两人起步/轻装配并不能建立规模差异，雾罐掉落/找回也没有提供者。[Nu-7 Dossier：LORE-001、SL-005、SL-010；LOW confidence]
- **依赖：**按 DD-04，BIO Crisis、Role Threat、Environmental Hazard、Profile attach 必须分开；M05/Provider 不具备完整条件表达。Profile 没有生产 attach contract。
- **修订方向：**本卡审计建议维持 PENDING，不为独立概念安排 V03。只有负责人重新批准独立事件提案后，才重新审查规模、目标和 Beta-7 边界。

### 4.2 FOUNDATION_ALPHA1_COMMAND — REWORK

- **原卡 / 状态：**§5.2；Alpha-1 保护指挥链/核弹控制，目标可为 GOI、钥匙卡、核弹区域。ProductionReady=NO，IsEnabled=false。
- **清晰度与动作：**简要玩法使用“可能是”保护 O5 Keycard、驱赶非法接近者、护送关键物品等多种目标；资格又写 GOI、WarheadUnlocked 或 command-chain provider。任务开始后玩家拿什么、核验谁获授权、最终交给谁没有单一答案。
- **反制、结果：**核弹占领/护送可产生真实影响；“目标 GOI 清除”与“占领控制点”两个胜利分支没有统一 Mission Outcome。被判断为非法的 Foundation 玩家缺少证据、撤权与申诉规则。
- **身份与重复：**命令安全可与 Omega-1 伦理问责、Beta-1 反渗透区分；当前都依赖授权目标和高层身份，但区别未落到一条具体可操作规则。
- **依赖 / 修订：**指挥链 Provider、授权/目标事实、Warhead adapter、玩家可见识别、内部关系政策均待定义。先选定一个指挥连续性失效场景，后续再写对抗过程；不能以最高身份或核弹可用推导部署理由。

### 4.3 FOUNDATION_BETA7_BIO — REWORK（正式卡与已研究 Sample 不一致）

- **原卡 / 状态：**§5.3；以场上 049-2 数量不少于 6 人触发，先清零 049-2，再重新收容 049。ProductionReady=NO，IsEnabled=false。
- **清晰度与动作：**“找到数量最多区域并逐个压下去”有动作方向，但缺少数量何时足够、区域如何定位、之后重收容由谁完成；失败“净化开始时仍未完成”也没有给出本卡启动了什么净化流程。
- **身份、对手与结果：**角色威胁直接成为资格与胜利条件；没有要求真实可处理的环境危害。与 Beta-7 专业污染识别/处置的 Sample 基线冲突。M07 污染与 049/049-2 是不同事实；Phase 4 明确 049/049-2 本身不能替代环境污染。[Beta-7 Dossier：SL-008、SL-009、LORE-001、COMM-010；LOW–MEDIUM confidence]
- **反制与世界影响：**卡片主要反制是战斗，且必须归零全场僵尸；049 死亡/转换、其他角色继续战斗时事件是否成功不明确。Outcome 与污染是否清除没有映射。
- **依赖 / 修订：**按 DD-04，需要针对本卡声明 Environmental Hazard 是否为完整 Beta-7 任务必要条件；不得把 Crisis BIO 当污染实例，也不得重算 M04。Phase 5 Sample 是研究后的方向但未改正式卡，Phase 9 应先解决两份规格的分歧。

### 4.4 FOUNDATION_ETA10_VISUAL — REWORK

- **原卡 / 状态：**§5.4；SCP-096 或 SCP-173 存在即可刷新，分发 SCP-1344，协助重新收容。ProductionReady=NO，IsEnabled=false。
- **清晰度与动作：**“减少错误触发”“观察目标位置”未说明玩家怎样决定安全观察、SCP-173 的观察条件如何表现、SCP-1344 的任务作用是什么。一个入口 OR 条件覆盖两种机制不同的目标。
- **信息、反制、结果：**对手和目标如何改变视觉处理过程未定义；胜利只看 SCP 被收容，没有定义小队应做的具体协作行为或失败后的角色状态。
- **身份与重复：**视觉危害处理可与普通清扫区分；目前更像标准 E11 装备 SCP-1344 后猎捕 SCP。MISSION_IDENTITY 的 provisional identity 不等于已验证玩法。
- **依赖 / Phase 8：**AnyOf(096,173) 不能塞入 RequiredCrisisTags；相应目标在 Candidate/Start/Commit 仍须有效。SCP-1344 的展示、消耗和收尾行为需按当前版本及 M07 实际能力核对。
- **修订方向：**拆分目标条件或明确两者共用的“视觉危害”行动规则；写明玩家看见什么、观察/接近如何操作、失败是否造成新的真实状态。

### 4.5 FOUNDATION_ALPHA4_COURIER — MERGE_FRAMEWORK

- **原卡 / 状态：**§5.5；找回敌对组织转移的异常包裹，带至 Gate A 交接并撤离；有最后已知位置。ProductionReady=NO，IsEnabled=false。
- **清晰度与动作：**目标物、掉落和交接动作比较清楚，但“异常物或资料包”身份和何以属于运输链未定义；指定目标由 Provider 产生。
- **反制、结果：**目标可被抢、毁、永久带离，失败条件明确但没有有限恢复规则；成功交接对世界的影响未定义。
- **身份与重复：**可与 Delta-5、Iota-10 共用 Pickup / Custody / Handoff 框架；身份边界应为“有来源与运输链的异常货物”，而非所有人都能拿的物资。MISSION_IDENTITY 把 SL Integration 评为 provisional 2/5、Natural Trigger WEAK。
- **修订方向：**保留 Alpha-4 运输链身份，按共同目标物 ownership 框架设计；先定包裹来源、serial/custody 和损毁后的终止方式。

### 4.6 FOUNDATION_DELTA5_SWEEP — MERGE_FRAMEWORK

- **原卡 / 状态：**§5.6；Delta-5 抢在敌对 GOI 前取走其目标，并从另一条路线交接撤出。ProductionReady=NO，IsEnabled=false。
- **清晰度与动作：**“Director 确定敌方正在找的目标”与目标是否已由敌人持有不清楚；目标类型、来源、情报怎么发现没有定义。
- **反制、结果：**敌方先交接可失败，形成有效竞速；但不清楚双方如何完成同一目标的 custody 交接，也没有隐藏/转运/超时后的 recovery 规则。
- **身份与重复：**与 Alpha-4 的核心差别应是“抢先阻断对方的既有回收行动”，与 Alpha-4 的“追踪异常运输链”不同；当前两者都是取目标物—送交接点，容易显得换名。
- **修订方向：**共享目标物争夺框架，但保留身份差别；把敌方意图、先后状态和结果含义写成事件条件，而非只改小队名称。

### 4.7 FOUNDATION_GAMMA5_AP5 — REWORK

- **原卡 / 状态：**§5.7；Gamma-5 放置假情报牌并保护真实撤离资料，目标到达正确地点即胜利。ProductionReady=NO，IsEnabled=false。
- **清晰度与动作：**玩家可以携带情报并布置假牌，但谁会收到何种消息、如何判断真伪、错误信息会改变哪一方路线未写清。目标是“建立错误情报”还是“保护真实路线”也有双重读法。
- **反制与结果：**真假信息和争夺真实资料提供信息型反制，但牌的标识、分发范围、错误信息如何被发现以及误导是否影响真实世界/玩家都未说明。失败为真目标被发现，没有替代退出状态。
- **身份与重复：**信息控制可与 Beta-1（证据识别渗透）、UIU（案件核验）区分；当前缺少信息传播状态，容易退化成摆放道具+撤离。MISSION_IDENTITY 标记其 Natural Trigger WEAK。
- **依赖 / Phase 8：**假消息由谁看到、哪些玩家不被强制参与、个人 Hint/共享 HUD、信息事实 Provider、任何记忆效果是否需要实现。
- **修订方向：**确定信息的目标受众与真实影响，再写玩家如何验证/利用/反制；如果只是给不同队伍发冲突 Hint，应评估是否值得作为独立 Event。

### 4.8 FOUNDATION_QRT — MERGE_FRAMEWORK

- **原卡 / 状态：**§5.8；QRT 接收指挥者给出的当前缺口，补防线、护门或协助幸存人员；刷新后事件流程结束。ProductionReady=NO，IsEnabled=false。
- **清晰度与动作：**目标由场上“最危险缺口”决定，但卡片没有定义谁判断、怎么报点或目标是否必需。失败只有候选人不足/角色转换失败，成功没有任务完成条件。
- **反制与结果：**作为增援没有必要再制造独立失败胜利；其实际参与应自然延续原版回合。若另加撤离/护送任务会和 E11 冲突。
- **身份与重复：**MISSION_IDENTITY 的 provisional E11 replacement 为 YES、identity strength 1/5；目前 QRT 是一种快速补位叙述，不是独立行动身份。保留 QRT 名称与未来机会，建议共享增援/任务框架，不能仅靠装备差异造独立 Event。
- **依赖 / 修订方向：**先规定其是快速响应 Profile 还是单独任务；手动调用和自动资格分开；不能从 manual trigger 推导普通自动资格。

### 4.9 FOUNDATION_ALPHA9_SURFACE — RARE

- **原卡 / 状态：**§5.9；Alpha-9 护送“获批合作的人形异常”至 Surface；候选主体可为 Tutorial 玩家或被标记的 049-2。ProductionReady=NO，IsEnabled=false。
- **清晰度与动作：**护送方向和共同撤离目标明白，但主体选择、为何合作、本人是否同意、谁授权、Tutorial 角色变化方式未定义；“异常玩家”与“复生 049-2”不是同种交互。
- **反制、结果：**目标死亡、关系初始化失败、Alpha-9 全灭或 Warhead 锁定可失败；其他方可截击。原版逃离事实、插件目标完成和目标是否有自主权须分开。
- **身份与重复：**协同授权可以与 Serpent’s Hand 的外部救援立场形成不同身份；但当前 Scenario Dependency HIGH、Natural Support NO，目标前置人为。
- **依赖 / Phase 8：**M07 不提供任意特殊 Variant attach contract；ParticipantLease、authorization/handoff、Tutorial RoundEnd、Faction/Badge/Relation、事件终止后角色释放未实现。
- **修订方向：**作为 Rare 候选，不把任意 SCP 自动标盟友；只围绕一个已授权且可表达选择/合作的主体构建任务。

### 4.10 FOUNDATION_TAU5_RECURSION — RARE

- **原卡 / 状态：**§5.10；Tau-5 处理两个奇术/灵能节点；团队全灭后最多从 Spectator 重选成员两轮。ProductionReady=NO，IsEnabled=false。
- **清晰度与动作：**两件物品需要怎样被“封锁/净化”、哪里是封锁区、节点控制权撤离具体是什么，没有说明。重新选人和两次复生比目标流程更清楚。
- **反制、结果：**物品可以被抢但找回/损毁结案未知；复生不消费原版 Primary Wave Token，实质改变参与者生命周期。Success 分支“节点处理”与“携带节点控制权撤离”并非同一结果。
- **身份与重复：**高概念且 Custom Scenario Dependency 高；与 GOC 奇术打击、Lambda-5 稳定节点同属异常节点操作，但 Tau-5 的复生规则不是足够的玩法身份。
- **依赖：**事件复活与 M02/原版 RoundEnd、ParticipantLease、节点 Provider、无敌窗口和真实世界后果都缺。不得用新波次实现伪装成普通 MTF wave。
- **修订方向：**维持低频候选；先决定复生是否是必要且有界的规则变化，随后再证明目标玩法独立于装备/复生能力。

### 4.11 FOUNDATION_E11_SWEEP — REWORK（DD-03 对齐）

- **原卡 / 状态：**§5.11；E11 扫描威胁、保护 Scientists 和 D-Class 去出口、处理 SCP/GOI；胜利取决于 SpawnOnly 或 Objective 配置。ProductionReady=NO，IsEnabled=false。
- **清晰度与动作：**它同时是清扫、护送、守门、收容、阻止 SCP 外逃与处理 D-Class，没有一个可识别的 primary mission；Objective 成功又由配置决定，玩家不能从卡片判断何时结束。
- **DD-03 冲突：**“处理 D-Class”与“协助 Scientist 撤离”会被理解成事件设定的拘押/处置政策；负责人已批准 E11 不增加 D-Class 专属规则。本审计建议移除此类暗示，不替项目决定跨事件 D-Class 政策。
- **证据与样板差异：**Phase 5 E11 Sample 的轻量、可选方向与正式卡不同；研究认为额外任务不一定比自由 MTF 战斗更好，路线和两人小队尚未验证。[E11 Dossier：LORE-001、SL-003..005、SL-014、COMM-001..005；MEDIUM lore/native、LOW preference/route]
- **反制、结果：**使用原版清扫、战斗和逃离是自然底座；若加入可选人员接应，拒绝/失败不能变成强制事件失败，也不得改变 Vanilla Winner。
- **修订方向：**保留标准响应基准，使用短状态 Brief 与局部可选方向；把事件 Outcome 与原版任务、D-Class policy 分开，正式卡留待 Phase 9 同步。

### 4.12 FOUNDATION_ZETA9_MOLE_RATS — RARE

- **原卡 / 状态：**§5.12；带定位物依序进入 3 个地下房间、处理目标、返回核弹区；以固定房间连接/短距离传送模拟地下穿行。ProductionReady=NO，IsEnabled=false。
- **清晰度与动作：**顺序和返回点明确，但“定位物”“每个房间目标”未固定；目标是在每房“找到/处理”何物不明。HCZ OR SYS 是待定义事实，不应将区域存在误当 Crisis。
- **反制、结果：**定位物掉落便无法开放下一段，缺找回和替代路径；全灭/房间失效/超时结束。成功只表示回收物件交接，未定义对回合状态的变化。
- **身份与重复：**地下调查可有独立空间路线，但短距传送点不等同原生地下空间；与 Theta-90/Lambda-5 的路径节点也有定制路线相似。
- **依赖：**Room provider、地图可达性、安全传送、目标 pool、objective ownership、HCZ 条件事实和反卡局策略。
- **修订方向：**只有当实机地图能自然支持独特地下路线时才保留；不以传送代替需要真实路线提供的身份。

### 4.13 FOUNDATION_PSI7_ENGINEERING — RARE

- **原卡 / 状态：**§5.13；把可配置的异常房间组封锁、勘察，再解除封锁；用 SCP-2176 / AreaTrigger / 门灯状态表现。ProductionReady=NO，IsEnabled=false。
- **清晰度与动作：**玩家有封锁物、勘察、归还三步，但异常建筑是什么、怎样发现、勘察如何改变判断、封存与拆除结果有何差异均未说明。
- **反制与结果：**敌对 GOI 可拿封锁物，SCP 可干扰；没有封锁物丢失后的替代行动。胜利写封存或拆除，真实地图几何又明确不改变，结果对世界状态不清楚。
- **身份与重复：**异常结构本身可支持高概念专业身份；若只操作门/灯/发电机，便与 NU-7 Engineer 和 SYSTEM_ARI 重复。Natural Support WEAK，取决于定制房间 Provider。
- **依赖 / 修订方向：**需要可感知结构异常、房间标记、对象归属和状态结果；不能把普通设施故障重新命名成异常建筑。

### 4.14 FOUNDATION_SIGMA9_RECON — REWORK

- **原卡 / 状态：**§5.14；Sigma-9 在地表持有标定器维持 30 秒，再由插件生成照明/压制/区域伤害。ProductionReady=NO，IsEnabled=false。
- **清晰度与动作：**30 秒站点动作具体，但“敌对集结点或空中异常标记”是两个性质不同的目标；目标离开地表即失败，谁提供位置与标记器无说明。
- **反制与结果：**敌人打断标定可反制，支援落点成功会产生实际伤害/照明，但命中、范围、目标归属、是否伤及非目标玩家未知；失败没有可调整路线。
- **身份与重复：**玩家行为仍是举物站点，外部支援由插件虚构；Mission Identity Matrix 标记强 custom/provider 风险。与 NU-7 Recon/Heavy Support 也有身份空间冲突。
- **依赖 / Phase 8：**Hostile assembly/Air marker、RemoteSupportAdapter、地表安全与 Friendly Fire、SUPPORT 成效/清理。
- **修订方向：**若保留，必须把支援对象、标定信息和战术选择落实到可见事件，而不是只用一段计时和数值打击。

### 4.15 FOUNDATION_NU7_INFANTRY_ASSAULT — REWORK

- **原卡 / 状态：**§5.15；指定区域有至少 4 名武装敌对者或 capture marker 时，步兵夺区并保持占领。ProductionReady=NO，IsEnabled=false。
- **清晰度与动作：**“清除标记目标并完成占领计时”比纯清扫更具体，但区域范围、占领由谁触发、空区后持续时间和敌方重夺条件缺失。
- **反制与结果：**重夺区域可形成非击杀目标反制；对局变化为区域归属，但失败和时间上限不明。
- **身份与重复：**符合 Nu-7 parent 的设施恢复方向，但当前四名武装者与一段占点不足以证明重型/营级规模，可能只是更强 E11。Mission Identity Matrix 指出 E11 Replacement YES 的风险。
- **依赖 / 修订方向：**先说明哪种设施控制状态必须由重型区域响应恢复、以及区域影响哪些路线/目标；如果任务不改变行动规模与操作，改作为共享 AreaControl framework profile。

### 4.16 FOUNDATION_NU7_ENGINEER_RESPONSE — MERGE_FRAMEWORK

- **原卡 / 状态：**§5.16；工兵修复/封锁 2 个被标记的 Door、Generator 或节点后带工程记录撤出。ProductionReady=NO，IsEnabled=false。
- **清晰度与动作：**“在旁工作、敌人赶走便中断”有动作/中断；但修复、封锁、重新上锁和记录交接被混在一个目标里，不能看出每种行为带来的结果。
- **反制、结果：**敌人打断并重新夺取对象是合理对抗；成功要件需固定，不能仅有物件状态变化又把它复位。
- **身份与重复：**适合作为 Nu-7 Parent 中工程分支，与 Chaos Sabotage / ARI Door / Generator Cascade 共用设施对象及交互框架；它需体现恢复通路/工程状态，不是普通按门。
- **依赖 / 修订方向：**具体被标记损坏事实、设施对象 adapter、门灯/发电机资源仲裁、Outcome 对实际对象状态的映射；Generator 不可被误写为普通供电恢复。

### 4.17 FOUNDATION_NU7_NWS_SECURITY — REWORK

- **原卡 / 状态：**§5.17；当 Warhead Ready/Starting 或 GOI 争夺控制权时，NWS 可取消非法流程或保护合法启动，胜利包含安全取消或合法启动。ProductionReady=NO，IsEnabled=false。
- **清晰度与目标：**“非法争夺”与“合法启动”需要不同指挥主体及目标；卡片没有定义谁授予权限，安全锁定、取消和启动成功不能同时成为对立方的通用胜利。
- **反制、结果：**Warhead 真实状态影响回合且不可逆；卡片写爆炸后失败、cleanup 不逆转爆炸，正确保留了边界，但要和 DD-06 outcome/lifecycle 分开。
- **身份与重复：**核弹安全可作为 Nu-7 专业 Profile 区分步兵和 E11；与 Alpha-1 Command、GOC Facility Assault 都争夺 Warhead，但要区分“保护核资产”“指挥权限”“GOC改动核局势”。
- **依赖 / Phase 8：**合法 controller 事实、Warhead Ready/lock adapter、来源资格、退出流程及对原版胜负的影响。
- **修订方向：**先由项目指定单一行动立场/触发态，再写事件，不同时把取消和启动视为同一事件的双向成功。

### 4.18 FOUNDATION_MU4_CYBER_RESPONSE — MERGE_FRAMEWORK

- **原卡 / 状态：**§5.18；找回两个异常电子模块，带至 EZ_INTERCOM 交回日志，恢复 Intercom 或 Workstation。ProductionReady=NO，IsEnabled=false。
- **清晰度与动作：**模块 pickup/交回明确，但“隔离、读取、恢复”各自对玩家的步骤没有分开；目标同时列 Intercom/Workstation/传输节点。
- **反制、结果：**敌对方抢物、摧毁或阻止带回；日志丢失失败。然而一次恢复全部节点或返还原状态的规则未说明。
- **身份与重复：**可以与 Kappa-10 共用电子目标/模块追踪框架。区别应是 Mu-4 处理可识别的物理电子载体，Kappa-10 只在自主 AIC/网络会话真实存在时成立；Mission Identity Matrix 已明确该边界。
- **依赖 / Phase 8：**异常设备 Provider、模块与普通物品识别、目标数量、设备恢复效果、藏匿/丢失结案。
- **修订方向：**保留实体电子异常回收，缩小目标池并说明交回后的真实设施差异；不要自动发展成普通断电恢复。

### 4.19 FOUNDATION_KAPPA10_CYBER_ANOMALY — RARE

- **原卡 / 状态：**§5.19；隔离 AIC/研究网络/异常会话，携模块与记录完成双终端验证。ProductionReady=NO，IsEnabled=false。
- **清晰度与动作：**两件材料、验证地点、携带距离有初步动作；为什么先找会话模块再找录音带、两个验证端各自透露什么未写。
- **反制、结果：**模块被抢会重置验证；失败为扩散到未标记终端/超时/全灭。成功“会话被隔离并完成验证”没有清楚说明网络状态或玩家可见反馈。
- **身份与重复：**若是真实有身份/自主性的网络会话，可区别 Mu-4 的物理电子载体；若只是异常 Intercom/Workstation 模块，则与 Mu-4 同卡。MISSION_IDENTITY 记为 Rare、Natural Trigger WEAK。
- **依赖 / Phase 8：**AIC/session Provider、无此 Provider 时不得自造资格；双端验证对象、会话隔离、状态显示、Event resource ownership。
- **修订方向：**只在存在可被玩家感知的自主网络事实时保留高概念 profile；否则归并至物理电子回收框架。

### 4.20 FOUNDATION_LAMBDA5_REALITY_STABILIZATION — RARE

- **原卡 / 状态：**§5.20；携带两只雾罐校准两个现实节点，稳定 30 秒后打开异常 RoomPair。ProductionReady=NO，IsEnabled=false。
- **清晰度与动作：**寻找两个已标点、带物、到房间交互的次序可描述；“现实不稳定”在游戏里表现为何、路线如何错乱、校准为什么恢复线路未说明。
- **反制、结果：**敌方可拿罐或带到错误房间；但节点超时、房间被净化/核爆覆盖的失败条件对玩家不可预知。RoomPair/传送成功是插件结果，世界变化没有独立说明。
- **身份与重复：**与 Theta-90 的路径闭合、Pocket Rift 的节点传送、GOC/Tau-5 的异常节点操作共用自定义位置/标记框架。需区分“现实状态恢复”与“拓扑关系闭合”。
- **依赖 / Phase 8：**真实事件前置 Provider、玩家可感知表现、节点/雾罐身份、RoomPair 所有权及传送安全。MISSION_IDENTITY 的 SL Integration provisional 1/5。
- **修订方向：**RARE 候选；没有清晰的可观察现实异常前，不以道具和定时节点单独作为事件核心。

### 4.21 FOUNDATION_THETA90_TOPOLOGY — RARE

- **原卡 / 状态：**§5.21；按顺序携两枚路线锚点通过异常房间组，闭合循环路线后撤离。ProductionReady=NO，IsEnabled=false。
- **清晰度与动作：**两个锚点、顺序和门路线有一定可执行性；“走错回原点”的规则、玩家怎样识别顺序、完成后原生房间/门如何变化未说明。
- **反制、结果：**敌方抢锚点可以干扰；目标锚点失效/净化/核爆和计时失败，但物件被隐藏后缺 recovery。所谓循环走廊并非原生机制，需玩家确实看到空间关系变化。
- **身份与重复：**与 Lambda-5 相邻；两者都容易退化成搬物到两点。区别应是路线关系验证 vs 现实状态稳定，不是换雾罐或名称。
- **依赖 / 修订方向：**拓扑异常房间 Provider、地图可达性、路径变化的视觉/导航表示、物件追踪、爆炸/净化回退。仅作为 Rare 高概念候选。

### 4.22 FOUNDATION_IOTA10_JURISDICTION — MERGE_FRAMEWORK

- **原卡 / 状态：**§5.22；从敌对 GOI 持有人手中回收证据包，送至地表交接点并离开。ProductionReady=NO，IsEnabled=false。
- **清晰度与动作：**取得—确认管辖—交接有顺序；但“异常证据包/移交标记/敌对 GOI 证据链”三者可以独立满足条件，目标接收者和管辖事实没有说明。
- **反制、结果：**敌人可抢证物/完成交接；物证被毁或超时失败。若只有持有和运送，成功改变物品 custody 的规则未定义。
- **身份与重复：**可与 Alpha-4、Delta-5 共享物件交接框架，但保持“法定管辖/证据接收方确认”的身份；Alpha-4 处理异常货运，Delta-5 抢先破坏对手的回收计划。
- **依赖 / Phase 8：**接收方 Provider、证据真实性、管辖事实、Relation 与权限。Mission Identity Matrix 对该组织基础只给仓库记录，Lore 尚未研究。
- **修订方向：**保留身份边界，设计一个可验证的交接批准事实；不得将一般敌对 GOI 或物品持有人自动认定为违法者。

### 4.23 FOUNDATION_OMEGA1_ETHICS_REVIEW — REWORK

- **原卡 / 状态：**§5.23；有 SEC 与授权审查目标时，核验令牌、调查高层/实验记录，再移交/处置。ProductionReady=NO，IsEnabled=false。
- **清晰度与权限：**任务循环有明确权限先后；但令牌是谁签发、什么行为构成违规、Foundation 是否可拒绝、Restrained 是什么真实对象状态均未定义。Source Foundation/Internal、Category 也尚未确定。
- **反制、结果：**被审对象可逃离或毁证，其他 Foundation 可协助或争夺证据；“移交/处置”仍允许不等价结局，结果和玩家权限风险高。
- **身份与重复：**伦理问责可区别 Alpha-1 指挥安全和 Beta-1 反渗透，但同样依赖内部授权/识别流程；当前卡还不能看出何时是伦理监督而非普通内战。
- **依赖 / 修订方向：**授权者、证据、被审目标、临时关系/拘束和 Outcome 都需要 Provider 与项目政策；不得将职位或身份本身当作罪责。

### 4.24 FOUNDATION_MU13_INCORPOREAL — RARE

- **原卡 / 状态：**§5.24；追踪被标为 Tutorial 的无形异常，靠近两枚锚点时短暂暴露并攻击/封存。ProductionReady=NO，IsEnabled=false。
- **清晰度与动作：**目标、暴露窗口和锚点有框架；暴露如何让玩家理解、谁能看到、攻击后如何确认封存未写。事件对象是另一名玩家还是 pickup 也留有歧义。
- **反制、结果：**目标能逃跑或移动锚点，属于可行动反制；但“击破/封存”把伤害、玩家死亡、撤出白名单区合成多种结局。
- **身份与风险：**非实体目标是独立高概念，但 Natural Trigger NONE / Scenario Dependency HIGH；需避免把 Tutorial 角色自动设为无形敌人。与 Theta-90/Alpha-9 的自定义 Tutorial 对象冲突面较广。
- **依赖 / Phase 8：**目标授权/身份、暴露与观测范围、ParticipantLease、Tutorial faction/round end、死亡和异常消失结果。
- **修订方向：**RARE 候选；只有当目标行为能被被追踪玩家和旁观者看懂时保留。

### 4.25 FOUNDATION_BETA1_COUNTERINFILTRATION — REWORK

- **原卡 / 状态：**§5.25；取得泄密记录、核验嫌疑人、控制确认渗透者并带回证据。ProductionReady=NO，IsEnabled=false。
- **清晰度与动作：**“根据记录核验身份”是潜在独特操作，但当前证据内容、嫌疑池、核验规则和合法控制动作未写；仅靠玩家最后身份状态无法推导谁是渗透者。
- **反制、结果：**嫌疑人可逃、对手可制造混乱、证据可被毁；失败条件有信息扩散，但没有可观察的传播尺度/状态。
- **身份与重复：**应与 Gamma-5（限制信息传播）、UIU（外部案件取证）、Iota-10（证据管辖移交）分开。当前都使用终端/身份/携物，区分只在文字中。
- **依赖 / Phase 8：**confirmed infiltration/leak Provider、证据门槛、授权捕获和玩家识别、Faction/Relation。Mission Identity Matrix 已将此列为 Custom Scenario 高风险。
- **修订方向：**身份验证必须通过公开可理解且可被反证的证据链；不得把错误怀疑者或一般 Foundation 玩家自动转成 Hostile。


## 5. System 与 Chain 事件逐卡审计

### 5.1 SYSTEM_ARI_DOOR_OVERRIDE — MERGE_FRAMEWORK

- **原卡 / 状态：**§6.1；System、无参与者，对配置的 Door 集合短时强制 Open 或 Locked，再按资源仲裁释放。ProductionReady=NO，未注册。
- **清晰度与行为：**对象和世界变化明确；但卡片未说明门为何异常、玩家怎样知道哪些门受影响，也未定义“基金会夺回控制”的可观察操作。计时结束自动恢复是系统效果，不是玩家任务成功。
- **反制与回合影响：**路线变化会改变玩家移动和交战选择；目前主要反制是等待/绕路，玩家没有显式干预动作。与独立灯光事件共用 Facility Incident 资源框架更合适。
- **身份与重复：**与 ARI_LIGHTS、079_FACILITY_TAKEOVER、BLACKOUT 争用 Door/Room 状态。此卡可保留“短时路线故障”用途，但不能据此建立新的调度类别。
- **依赖 / 修订方向：**DD-05 允许 M05 Event 生命周期内的 Gameplay Profile；Door lease、079 原生状态仲裁、门的安全白名单、Round End 不阻塞均待 Runtime。共享框架不等于删除 ID 或本轮合并卡片。

### 5.2 SYSTEM_ARI_LIGHTS — MERGE_FRAMEWORK

- **原卡 / 状态：**§6.2；System、无参与者，区域灯光短时关闭，时间到恢复；与 Generator Cascade 有前置关系的备选条件。ProductionReady=NO，未注册。
- **清晰度与行为：**局部黑暗容易被玩家感知，但卡片在“区域化”和“无法局部控制时全设施关闭”间摆动；没有指定安全路线、最低能见度或玩家能否协助恢复。
- **反制与影响：**玩家可等待、避开或利用黑暗；主动修复动作未定义。全设施模式可能强迫全服改变玩法，且与 079 控灯直接冲突。
- **身份与重复：**它是短时环境扰动，可与 ARI Door / Blackout 共享 incident lifecycle、区域范围、恢复策略和资源租约；不是普通“恢复电力”任务，也不应新增 Incident Director。
- **依赖 / 修订方向：**DD-05 的 M05 Event Profile 边界、RequiredCrisisTags AND 语义、灯光 lease、079 arbitration、最低可见度和自然过期均需先定。Phase 5 黑障样板不能视为此正式卡已改写。

### 5.3 SYSTEM_EMERGENCY_EVACUATION — REWORK

- **原卡 / 状态：**§6.3；System、无刷新队，广播要求全设施撤往 Surface；插件撤离点/人数目标或倒计时触发结算。ProductionReady=NO，未注册。
- **清晰度与行为：**“即刻撤离”易理解，但谁必须离开、计数哪些玩家、任务物品可否放弃、以及出口如何识别未冻结。原生 Escape、插件撤离区、Round End 的关系混在一起。
- **反制与回合影响：**堵路和救援同伴属于自然阻碍；但系统广播可能强迫所有阵营中断本来目标。撤离达到人数不是原版 Winner，也不能由插件结束回合（DD-06）。失败后的设施/玩家真实状态没有定义。
- **身份与重复：**与各类撤出/运输事件共用目标区域和生命状态，但本卡是全服系统提示，不是独立阵营任务。若仅是有界提示，应减少其独立胜负语义。
- **依赖 / 修订方向：**需要明确是否使用原生 Escape、参与者集合与匿名人数规则、Warhead/Decontamination并发、安全路径、自动到期及 DD-06 Outcome。不得以全服任务名义自动改写阵营权限。

### 5.4 SYSTEM_079_FACILITY_TAKEOVER — REWORK

- **原卡 / 状态：**§6.4；System、无参与者，用 Door、灯光、CASSIE/HUD 模拟 079 风格接管；60 秒持续或指定恢复操作成功后结束。ProductionReady=NO，未注册。
- **清晰度与行为：**门、灯和矛盾广播可见；所谓“基金会恢复操作”没有对象、地点或步骤，广播给错信息也没有可靠真相来源。把效果称作 079 接管会让玩家误认为原生 SCP-079 正在驱动它。
- **反制与回合影响：**恢复路径尚未设计；真实 079 可以同时控制门灯。没有专属参与者不等于无玩法，但多资源覆盖会影响所有对局者，且其必要性高于普通局部故障。
- **身份与重复：**与 ARI Door/Lights、Blackout、System Generator Cascade 重叠；“模拟 079”在 079 实际存在时最容易角色混淆。Gameplay Profile 可归入共享设施事故框架，不代表扩展 M05 Category。
- **依赖 / 修订方向：**先决定是否保留独立“接管”概念，或降为具名事件来源的设施事故；再定义恢复交互和真实/错误信息呈现。Door/Light/079 仲裁、资源 owner、Source/条件 Provider 和自然过期都是阻塞。

### 5.5 SYSTEM_DECONTAMINATION_OVERRIDE — REWORK

- **原卡 / 状态：**§6.5；System、无参与者，提前启动 LCZ 原版净化；玩家需撤离，净化真正开始后不回滚。ProductionReady=NO，未注册。
- **清晰度与行为：**广播、区域和紧迫感明确，但“胜利是指定人员全部撤离”中的人员集合未定义；提前启动由 BIO/CON 触发也没有具体事实条件。卡片容易把原版 Decontamination 误当作可逆插件计时器。
- **反制与结果：**通过出口离开、堵塞路线、协助/放弃同伴都会改变玩家决策；净化开始是不可逆原版世界状态，后果真实。若启动后事件取消或玩家仍在 LCZ，Outcome 不得清除已发生的净化。
- **身份与重复：**属于设施状态干预而非独立阵营任务；与 Evacuation、Blackout 共享疏散/到期语义。只因 BIO 不能推导应启动原版净化。
- **依赖 / 修订方向：**净化 adapter 的授权、条件表达、参与者统计、与原版 Round End 的兼容、出口路径和不可逆状态记录需先定义；危机标签不得由 Event Pack 重算。

### 5.6 SYSTEM_GENERATOR_CASCADE — REWORK

- **原卡 / 状态：**§6.6；System/Objective、无参与者，要求逐个激活三台 Emergency Power Station，并用灯光故障表现级联。ProductionReady=NO，未注册。
- **清晰度与行为：**连续目标和阶段反馈易读，但“发电机故障—维修—灯光/门回稳”的语义不符合当前官方机制基线：游戏 Generator 参与 SCP-079 收容流程，不能泛化成普通电网维修。当前卡又把“激活原版 Generator”当修复。
- **反制与结果：**敌人阻挠维修是可行对抗；成功会改变真实 Generator 状态，可能推进/影响 079 收容链，不能在事件结束时回滚。把三台都启动视为设施恢复可能覆盖原版局势。
- **身份与重复：**与 Nu-7 Engineer、Chaos Sabotage、ARI Lights 和 Blackout 都碰设施对象，但不能把原版 Generator 作为通用供电小游戏。若设计目标本质是设施灯光扰动，应转向独立 incident 表示，而非重解释 Generator。
- **依赖 / 修订方向：**Generator 目标资格、原生 079 关系、不可逆结果与事件结算先决；没有可靠非原生替代物时宁可暂停该玩法。Phase 4 已确认 Generator 语义风险 [SL-006]；不得再将其称为普通电力修理。

### 5.7 SYSTEM_POCKET_RIFT — RARE

- **原卡 / 状态：**§6.7；System、无参与者，在两处随机安全房间生成两个雾罐/传送区域；玩家接近会传送，Foundation 双点守候关闭。ProductionReady=NO，未注册。
- **清晰度与行为：**可见雾罐承载裂隙概念，但简要玩法称“短暂送到另一边”，规格却以不可见/低装饰触发区和随机位移为主；玩家不一定理解原因或出口。关闭依赖两处各一人静态保持 20 秒。
- **反制与结果：**移动/夺取雾罐可反制；失败则扩大并造成伤害或随机位移，可能惩罚未参与玩家而缺少规避信息。RoomPair、安全位置与核爆/净化房间排除是关键。
- **身份与重复：**高概念、插件空间变化依赖强，属 Rare 候选；与 Lambda-5、Theta-90 共用异常空间表示，但只有玩家能感知路线改变时才有价值。
- **依赖 / 修订方向：**前置异常事实、传送区域表现、RoomPair安全、物件身份与追回、受影响玩家告知、事件结束的局部状态恢复。原卡依赖 Custom Scenario Provider，不能凭随机生成的裂隙事实证明 Director 资格。

### 5.8 SYSTEM_MEMETIC_BROADCAST — RARE

- **原卡 / 状态：**§6.8；System、无参与者，以互相冲突的全服广播和个人 Hint 提供真假路线；携带真实情报至正确房间停止危害。ProductionReady=NO，未注册。
- **清晰度与行为：**“真假消息”是识别点，但情报牌身份、谁能看到真假、玩家如何验证真伪及如何获得路线没有定义；设计理由称“手里有一份情报”，正式机制却只定义个人 Hint，存在核心对象不一致。
- **反制与结果：**错误信息、夺取线索可形成信息战；若假目标会导致玩家走入死路或离开安全区，需有可理解的反馈和退出路径。信息真伪若仅由私有 HUD 揭示，会把核心任务变成猜提示/服从 UI。
- **身份与重复：**认知危害可作为 Rare 情境；与 Gamma-5、Beta-1、UIU 的信息玩法共享底层证据/线索框架，但目标应是认知污染的可见来源和信息验证，而非单纯让广播撒谎。
- **依赖 / 修订方向：**真实/虚假信息的来源、可携线索实体或可见机制、Shared HUD分层、信息重置与 CASSIE 限制；自定义异常事实、Director 条件与回合信息影响均待定。

### 5.9 SYSTEM_DEADMAN_SWITCH — REWORK

- **原卡 / 状态：**§6.9；System/Objective、无刷新队，Warhead Ready 且指定控制者存在；其死亡后触发倒计时，基金会可取消，或原版核弹继续推进。ProductionReady=NO，未注册。
- **清晰度与行为：**目标风险容易理解，但“谁是授权控制者”及 Warhead Ready 与解锁/启动阶段的差异均是 Pending；简要玩法和胜利条件对成功方、取消/锁定结果的叙述不完全一致。
- **反制与结果：**护送/保护控制者、阻止死亡、赶往控制室和攻击均可影响事件；核弹行为是强烈且可能不可逆的原版世界变化。卡片不能把“核弹启动成功”视为某阵营获胜，也不能在 cleanup 时复原爆炸。
- **身份与重复：**和 NWS Security、Alpha-1 Command、GOC Facility Assault 都触及 Warhead，但分别需要先明确安全控制、命令权限与对抗行动的区别；当前无效的控制者授权使其像任意人为安排的全局灾害。
- **依赖 / 修订方向：**DD-06 outcome 边界、Warhead 状态/授权 Provider、原版取消流程、失败与Round End时序、安全触发策略必须先定。不能绕过通常的 Director 资格；管理员触发需单独标 Manual Trigger。

### 5.10 CHAIN_RANDOM_CHAMBERS — REWORK

- **原卡 / 状态：**§6.10；刷新自定义 Foundation/UIU/GOC/GOI 小队，依序完成三间随机房间目标，可能含发电机、SCP物品、区域保持或角色处理，可消费续命代币后撤离。ProductionReady=NO，未注册。
- **清晰度与行为：**玩家入房后才知道目标，有探索感；但随机目标池跨越不同权限、角色、Item、Generator和静态区域玩法，没有固定事件身份或一致的行动技能。下一目标解锁原因明确，目标怎样呈现和安全性未统一。
- **反制与结果：**目标房间争夺和阻止交互可能存在；Event Revival Token、Spectator再次进入和队伍全灭后的替补改变 M02 生命周期，可能抢占普通 Primary Wave 并延长死者等待。撤离是原版/插件路径边界，未说明每类阵营结果。
- **身份与重复：**卡本身是随机玩法容器，参与者Source/Category待定；三间房并不构成独立Mission Identity。它可复用目标模板，但不能把所有其它事件的缩略玩法抽入同一正式事件来规避设计。
- **依赖 / 修订方向：**目标池与相应Provider、角色关系、ParticipantLease、M02 wave优先权、续命规则、固定胜负/撤出语义、Room安全筛选及公平约束。不能靠随机数把“完整事件设计”替换成三类机制抽签。

### 5.11 CHAIN_FACILITY_BLACKOUT — REWORK（正式卡仍待迁移 Phase 5 样板）

- **原卡 / 状态：**§6.11；无参与者，HCZ→门禁→EZ 的三段计时停电，并在最后触发疏散；基金会/Psi-7 可启动指定 Generator 修复。ProductionReady=NO，未注册。
- **清晰度与行为：**范围、阶段和升级结果写得具体，但顺序主要由 30 秒计时推动，玩家是否成功修复只改变“压回去”而不清楚改变哪些区域；后段把停电导向全服疏散，可能劫持正常对局。
- **原生语义与对抗：**原卡以 Generator 修复电网，需按 Phase 4 [SL-006] 修正；灯/门也与 SCP-079共享原生控制。Foundation修复只是一个阵营视角，SCP、Chaos、其他GOI和普通幸存者可利用/规避的回合影响未逐一界定。
- **差异与结果：**Phase 5样板倾向有界、局部、可忽略的环境事故，但该样板不是正式卡的自动更新；本卡尚未移除强制分阶段/疏散或冻结slot、并发、恢复资源策略。
- **依赖 / 修订方向：**遵守 DD-05：由 M05 Event 生命周期管理的Gameplay Profile，不新增Incident Director；Generator不作普通供电修复；Event/079 Door-Light资源仲裁、无响应自然结束、DD-06 outcome与实服能见度测试仍待做。保留 Phase 5 差异为正式迁移输入，不在本轮替换卡片。

## 6. 横向玩法重复与身份聚类

以下是基于47张当前卡片和仓库 Matrix 的结构比较，不是社区普遍性结论，也不因为共享框架就判为重复。Phase 4外部证据只覆盖五张样板；其他卡的身份与Lore结论仍是仓库内 provisional basis。

| Cluster | 相关 Event ID | 共同玩法外壳 | 可成立的身份差异 | 当前主要问题 |
|---|---|---|---|---|
| 标准清扫与武装夺区 | FOUNDATION_E11_SWEEP、FOUNDATION_QRT、FOUNDATION_NU7_INFANTRY_ASSAULT、GOI_CHAOS_ALPHA_ASSAULT、GOI_FACILITY_ASSAULT | 进入设施、战斗、控制路线/区域、撤出或守住 | 标准收容清扫、快速增援、设施级区域恢复、Chaos突围、GOC改变Warhead/设施控制 | 很多卡用武器/人数/敌人清除代表身份，目标、权限和成功后果未分开。E11与QRT/Nu-7需任务规模差别；GOC/Chaos Generic Gunmen风险高。 |
| 物品回收 / 护送 / 交接 | FOUNDATION_ALPHA4_COURIER、FOUNDATION_DELTA5_SWEEP、FOUNDATION_NU7_CBRN（独立事件暂停）、FOUNDATION_IOTA10_JURISDICTION、GOI_GRU_P_INTERVENTION、GOI_SERPENTS_HAND_RESCUE、GOI_UIU_INVESTIGATION（暂缓）、GOI_GOC_BIO_RECOVERY、CHAIN_UIU_BIOHYBRID_RAID | 取得、携带、护送、送达某处 | 异常货物运输、竞争方截获、设施级行动载荷、法定证据移交、合同物、救援主体、Bio样本回收 | 持有/运输流程高度复用；目的、接收者、易手后处理、物件回收/防藏匿常缺。不要把不同单位身份归结为物品名字。 |
| Biohazard / 感染 / 疏散 | FOUNDATION_BETA7_BIO、FOUNDATION_NU7_CBRN、GOI_GOC_BIO_RECOVERY、CHAIN_UIU_BIOHYBRID_RAID、SYSTEM_DECONTAMINATION_OVERRIDE、SYSTEM_GENERATOR_CASCADE、CHAIN_FACILITY_BLACKOUT | 污染危机、角色威胁、区域封控/撤离与局部设施状态 | Beta-7的环境危害控制；Nu-7 CBRN作为parent profile的武装设施响应；GOC争夺样本；UIU事件前提；净化不可逆后果 | Crisis BIO、049/049-2、M07 WorldEffect、样本目标和原版净化未分离。DD-04要求逐卡声明mission facts；Beta-7资格不能套给所有BIO卡。 |
| 信息 / 身份 / 证据 | GOI_UIU_INVESTIGATION（暂缓）、CHAIN_UIU_BIOHYBRID_RAID、FOUNDATION_GAMMA5_AP5、FOUNDATION_BETA1_COUNTERINFILTRATION、FOUNDATION_OMEGA1_ETHICS_REVIEW、FOUNDATION_IOTA10_JURISDICTION、FOUNDATION_MU4_CYBER_RESPONSE、FOUNDATION_KAPPA10_CYBER_ANOMALY、SYSTEM_MEMETIC_BROADCAST | 发现、核验、保密或移交信息 | 外部调查、信息封锁、渗透识别、伦理监督、管辖确认、物理电子载体、AIC会话异常、认知信息污染 | 多卡使用终端/徽章/记录器，但没有区别证据是什么、如何验证、谁有权限、结果改变什么。DD-02只暂缓独立UIU Investigation，不自动批准或暂停其他UIU卡。 |
| 门、灯与设施状态 | SYSTEM_ARI_DOOR_OVERRIDE、SYSTEM_ARI_LIGHTS、SYSTEM_079_FACILITY_TAKEOVER、SYSTEM_GENERATOR_CASCADE、CHAIN_FACILITY_BLACKOUT、GOI_CHAOS_SABOTAGE_CELL、FOUNDATION_NU7_ENGINEER_RESPONSE、FOUNDATION_PSI7_ENGINEERING | 门/灯/Generator状态变化、操作、恢复/破坏 | 系统性短时路线异常、局部灯光事故、原生079主导、真实破坏、专业工兵封控/恢复 | 资源用途及owner冲突，且Generator不是通用供电对象。先有统一资源/不可逆世界状态语义，再分开每卡动作与结果。 |
| Command / Warhead / Round末期 | FOUNDATION_ALPHA1_COMMAND、FOUNDATION_NU7_NWS_SECURITY、GOI_FACILITY_ASSAULT、SYSTEM_DEADMAN_SWITCH、SYSTEM_EMERGENCY_EVACUATION | 权限、核弹阶段、撤离和终局信息 | 命令链安全、NWS控制、GOC改变核弹局势、死手协议、全设施疏散 | 授权来源、合法控制者、结算与原版Winner界限未冻结。全部需DD-06；不得让事件成功/失败直接决定原版胜负。 |
| 定制空间 / 特殊现象 | GOI_GOC_THAMATURGIC_STRIKE、GOI_SCARLET_KING_RITUAL、FOUNDATION_TAU5_RECURSION、FOUNDATION_LAMBDA5_REALITY_STABILIZATION、FOUNDATION_THETA90_TOPOLOGY、FOUNDATION_MU13_INCORPOREAL、FOUNDATION_ALPHA9_SURFACE、SYSTEM_POCKET_RIFT、SYSTEM_MEMETIC_BROADCAST | 可见异常、节点/路线或非原生对象 | 奇术打击、仪式、循环异常、现实稳定、拓扑闭合、无形目标、人形异常合作、裂隙、认知危害 | 大量依赖Event-derived/CUSTOM_SCENARIO Provider；可感知性、安全地图和对正常回合影响不足。应先核实触发事实再发卡，不为单位凭空造异常。 |

## 7. System / Chain 设计结论

| 审计问题 | 结论 |
|---|---|
| 没有刷新队是否等于没有玩法？ | 否。门、灯、净化和Warhead等原生世界状态能改变所有人的路线与风险；但系统事件必须定义范围、可见反馈、自然到期和不强迫参与。 |
| System Event 是否拥有阵营胜负？ | 当前卡把系统效果持续时间、阵营胜利和Objective Failure混用。按DD-06，系统结果可以单独记录或改变真实世界状态，但不直接声明Vanilla Winner/强制Round End。 |
| 现有设施事件是否可同时运行？ | 不能据文档宣称可以；Door/Light/Warhead/Decontamination共享资源的owner与优先级仍未定，slot与并发也未批准。 |
| Generator 是否是通用电力维修对象？ | 否。正式卡的Generator Cascade和Blackout使用了容易误导的供电恢复语义；Phase 4原生事实要求先重做目标语义/对象，不能用照明效果反推原生供电能力。[SL-006] |
| Blackout 正式卡是否已按样板更新？ | 否。CHAIN_FACILITY_BLACKOUT仍是§6.11原卡；Phase 5样板只是设计修订材料。DD-05只批准M05生命周期中的Event Profile。 |
| 链式系统可以自动产生后续事件吗？ | 当前M05具备Event #1 + NON_SUPPORT的调度边界，但卡片中的事件链、事实前置、失败解锁和资源清理不能由Event Pack重算/臆定。 |

## 8. 全库高优先级内容问题

下表区分内容设计问题与实现契约；“Critical/Major”是本审计队列优先级，不是生产严重度，也不意味着全库已经获准实现。

| 优先级 | 问题 | 主要影响 | 审计依据 / 需要的下一步 |
|---|---|---|---|
| CRITICAL | Director资格条件与卡片目标事实混淆：Crisis tags 是 AND，许多卡需要 OR / AnyOf / mission facts。 | GOC Assessment/Bio、Beta-7、Nu-7 Profile、System/Chain多卡 | 先定M05可声明语义与Fact Provider来源；Event Pack不能重算M04/M05。DD-04只批准资格设计方向，没有新增接口。 |
| CRITICAL | 原生 Generator 被多卡用作普通电力维修/黑障复原。 | Generator Cascade、Facility Blackout、工程类卡片 | 按[SL-006]区分真实Generator收容链与独立设施事故；明确不可逆结果，不用普通电力站语义覆盖原版机制。 |
| CRITICAL | Outcome、清理与原版回合结算在若干卡内混合。 | Warhead、Evacuation、System、GOI、Chain | 执行DD-06：任务结果、事件生命周期、参与者状态、Vanilla Winner分开；真实发生的原版效果不可由cleanup假复原。 |
| MAJOR | 多事件争用Door/Light/Warhead/Room/WorldEffect等共享资源。 | ARI、079、Blackout、Chaos Sabotage、Nu-7 Engineer、WorldEffect卡 | EventInstanceId owner/lease、exclusive与shareable规则、079优先权和资源释放待Runtime。 |
| MAJOR | 目标物、证据、样本、标记物经常可掉落/隐藏/丢失，但恢复/销毁/持有者离开没有通用结案。 | 运输/调查/回收事件、Random Chambers | 定义object identity与Event-scoped tracking、last-seen、recoverable boundary和失效策略；否则高停滞风险。 |
| MAJOR | 多张武装增援卡的成功条件退化为清敌、控制房间或撤离。 | E11、QRT、Nu-7 Infantry、Chaos Alpha、GOC Assault | 逐卡明确组织部署原因、非击杀目标/实际世界影响；共享AreaControl不等于共享使命。只有部分样板有外部研究，不能替其他卡做Lore判决。 |
| MAJOR | 终端、定时交互和多个节点常只列数量，未定义信息变化或操作结果。 | GOC Assessment、UIU、Gamma-5、Biohybrid、高概念节点卡 | 玩家行为和新信息必须不同于计时打卡；逐阶段说明发现、可视对象、反制和下一状态。 |
| MAJOR | 参与者选择、Tutorial角色、复活代币与Round End边界未实现/未验证。 | 刷新事件、自定义GOI、高概念事件、Random Chambers | ParticipantLease、M02 wave关系、Tutorial Faction/Winner/Round End、退出和reload cleanup；不能从卡文推断这些运行时能力存在。 |
| MAJOR | Phase 5五张样板与正式47卡没有同步；正式卡仍各自是原设计。 | E11、Beta-7、Nu-7 CBRN、UIU、Facility Blackout | 后续需决定样板迁移与正式卡的修订范围；Nu-7独立事件暂停、UIU独立事件暂缓；样板不是现行Runtime Specification。 |
| MAJOR | Custom Scenario依赖、未知目标和高概念现象存在于后台事实，玩家呈现不足。 | Thamaturgic、Scarlet、Tau-5、Lambda-5、Theta-90、Mu-13、Pocket Rift、Memetic等 | 每个异常/角色/节点须有可核验Provider与可感知表现；缺失时PENDING或Rare候选，不凭单位名字造目标。 |

## 9. Phase 8 — 内容决策与规格迁移研究队列

本队列是后续工作的输入，不是本轮新增研究或已完成的设计修复。优先顺序同时考虑跨卡阻塞和已批准决定；外部研究继续引用Phase 4档案，若需新资料需明确标成新研究阶段。

| Priority | 审查/研究问题 | 影响卡片 | 所需工作与停止条件 |
|---|---|---|---|
| P0 | M05 RequiredCrisisTags AND、AnyOf、额外Mission Facts与Professional Response如何声明？ | 所有专业危机卡，重点BIO、GOC Assessment、System/Chain | 先做代码/契约映射与负责人决策，列出现存Provider。每个条件可被明确表达或标PENDING后，才进入卡片Eligibility迁移。 |
| P0 | DD-06的Objective、Event Lifecycle、Participant与原版Outcome边界如何落到文档/Runtime接口？ | Warhead、Evacuation、System、GOI、Chain | 逐类列不可逆世界事实、owner cleanup和原版结算输入；契约统一且无“任务成功=阵营胜利”残留后停止。 |
| P0 | 资源争用、参与者独占与WorldEffect/Badge/HUD清理有哪些当前真实接口？ | 系统、链、刷新GOI/MTF、M07集成卡 | 只做源码契约审查；区分已有服务、缺接口、需实服验证。形成Runtime依赖图，不补生产代码。 |
| P1 | Phase 5证据支持的5张样板如何决定迁移、暂停或保留原卡？ | E11、Beta-7、Nu-7 CBRN、UIU、Blackout | 负责人决定正式卡同步范围；尊重Nu-7保留Profile但暂停独立事件、UIU独立事件暂缓。外部证据已有设计输入，玩家偏好问题转为真人测试。 |
| P1 | Bio类事件如何分别声明Crisis、Role Threat、Environmental Hazard与Event-specific Mission Eligibility？ | Beta-7、Nu-7 Profile、GOC Bio Recovery、UIU Biohybrid、Decon | 逐卡建立条件真值表；无有效环境危害不得借049-2数量推污染。Provider不存在的条件标PENDING；AnyOf不得塞入M05 AND数组。 |
| P1 | 取物/证据目标丢失、藏匿、持有者离开时如何避免卡死？ | 所有transport/recovery/investigation事件 | 列出可观察识别、归属、可恢复、无法恢复与自然超时结案；先做陌生读者/adversarial review再进入实现讨论。 |
| P1 | Facility Incident / System Event 如何在当前M05 Category/Source中呈现且不增加新调度类别？ | ARI Door/Lights、079、Blackout、Generator、Evac | 对齐DD-05；用既有Event生命周期表达Gameplay Profile；slot、并发、固定时长、资源租约均保持未批准，直至负责人选择。 |
| P1 | E11与其他武装响应身份如何由Mission和结果区别？ | E11、QRT、Nu-7 Infantry、Chaos Alpha、GOC Assault | 只对E11已有Phase 4证据作研究结论；其他单位需后续定向Lore/社区证据，不把项目描述当已核实原著。 |
| P2 | 高概念卡的玩家可感知异常与自然SL触发事实是否成立？ | Tau-5、Lambda-5、Theta-90、Mu-13、Pocket Rift、Memetic、Thamaturgic、Scarlet | 先做Project/设计评审；仅对决策仍依赖外部Lore/社区事实的题目开展定向研究。缺触发Provider时保留PENDING/RARE建议。 |
| P2 | 服务器接受度、中文可读性、特殊刷新对Spectator等待和回合时长的实际影响？ | 47卡；优先高复杂度/高人数卡 | 阶段性招募未参与设计者与测试服样本；记录平台/地区/人数和失败案例，不能以个别服务器代表总体。 |
| P2 | 各卡能力是否能自然落在现有SL地图和当前Runtime？ | Room、Door、Generator、Escape、Tutorial与自定义对象卡 | 使用当前源码/API和指定测试服验证；API先例不等于当前插件安全契约。按对象类型与依赖收敛，不逐卡重复发明框架。 |

## 10. Phase 9 — 建议的审查/实现优先级

这是建议的工作波次，不是实现批准；每波进入下一波前，应有负责人决定、Runtime Contract、回滚/资源边界及适当验证。

| Wave | 重点 | 代表事件/产物 | 进入条件 |
|---|---|---|---|
| 0 — 决策与公共契约 | M05条件/Provider、DD-06结果、ParticipantLease、Resource Ownership、M02生命周期、WorldEffect/Cleanse、HUD/Badge | 横向契约；不注册47卡 | 负责人接受边界；源码核对确定缺口；Runtime owners及失败/cleanup行为写明 |
| 1 — 低依赖基准卡 | 轻量、原生房间/路线/可选方向，不涉及新阵营权限或不可逆系统控制 | E11正式卡迁移评审；适合时再选简单QRT/增援框架 | 遵循DD-03；不加D-Class政策；陌生读者理解与目标服务器路线测通过 |
| 2 — 明确专业危害响应 | 以实际M07 Environmental Hazard为mission fact，角色威胁另列 | Beta-7 BIO；若资格事实不成立则不启动完整专业任务 | DD-04资格语义、WorldEffect可见性、Cleanse交互和失效/恢复策略确定；实服结果可观测 |
| 3 — 设施状态与可选Incident | 使用M05生命周期、较少参与者依赖、明确自然到期且不劫持回合 | Blackout / ARI Door或Lights中择一验证 | DD-05资源仲裁、并发/slot由负责人决策；排除Generator通用供电解释；079共存与出口安全验证 |
| 4 — 有明确身份与权限的目标事件 | 证据、运输、Capture、关系改变、外部组织参与 | Alpha-4 / Delta-5 / GOC Bio / Chaos sabotage等按单卡资格审查 | 目标Provider、Participant/Relation、对抗和世界影响均有契约；不以共享框架替代使命审查 |
| 5 — 高概念 / 稀有 / Chain | 多阶段、Tutorial、自定义异常、不可逆Warhead、复杂多方关系 | Tau-5、Lambda-5、Thamaturgic、Scarlet、Random Chambers、Deadman等 | 触发事实可信且可感知；Tutorial/Outcome/资源生命周期已验证；必要时重新提交Rare/独立事件决定 |

## 11. 跨卡决策与未解决风险

下列状态沿用 [Decision Implementation Status](EVENT_DESIGN_DECISIONS.md)：批准方向并不代表已集成或已验证。此表是Phase 7的观察，不修改已批准决定。

| 项目 | Phase 7审计观察 | 当前类别 |
|---|---|---|
| Nu-7 CBRN | 保留Profile与历史ID，独立Event暂停；正式卡仍包含多条互相冲突的独立玩法分支。 | 已批准方向；独立事件重概念仍DEFERRED；运行时Profile未实现 |
| UIU Investigation | 具体Mission Premise仍未批准；原正式卡有未授权执法/重复终端问题。Biohybrid Raid是单独卡，须单独审查。 | DESIGN_DEFERRED；授权与Evidence Provider待定 |
| E11/D-Class | E11不增加处置规则；原正式卡任何“人员接应”措辞需区分Foundation/Scientist/Guard/Class-D，不能制定新政策。 | DD-03 APPROVED；跨事件Faction Policy仍OPEN |
| BIO条件 | Crisis BIO不是真实可处理Environmental Hazard，也不是049/049-2角色Threat。每一事件独立声明所需事实。 | DD-04方向APPROVED；Condition Model / Fact Provider未实现 |
| Blackout | M05管理的Event Profile；不能用新Incident Director或Generator修电语义。 | DD-05方向APPROVED；slot/并发/灯门资源仲裁未决 |
| Event Outcome | 任务结算、事件生命周期、参与者生存与原版Winner分开；cleanup不回滚已发生的真实世界变化。 | DD-06方向APPROVED；数据/Runtime契约未实现 |
| 47卡状态 | 全部ProductionReady=NO且IsEnabled=false；本审计不授权注册。 | 各卡仍需合规设计与Runtime审核 |

**仍需项目选择或Phase 8讨论：**UIU重开条件与未来Premise、D-Class跨卡政策是否需要独立Decision、Facility Incident并发/slot策略、特殊响应与普通Primary Wave竞争边界、各卡是否接受Manual Trigger以及Rare定义落到调度前的内容门槛。

**仍需Runtime / live validation：**M05条件与事实Provider、ParticipantLease、M02与Tutorial Round End、EventInstanceId资源租约、WorldEffect Presentation/Cleanse、物品身份与回收、Door/Light/079仲裁、Blackout恢复表示、Outcome API、地图安全点/路线、所有时长/人口/可读性。

## 12. 审计完整性与审计建议总表

### 12.1 覆盖检查

| 项目 | 结果 |
|---|---|
| 正式事件数量 | 47 |
| 唯一 Event ID | 47，无重复 |
| 逐卡审核章节 | GOI/跨组织11张 + Foundation 25张 + System/Chain 11张 = 47张 |
| Director/Population目录 | 37张列 Tier Profiles；10张列 Population: None |
| 正式卡生产门禁 | 47张均 NO / IsEnabled=false |
| Phase 5 样板迁移 | 未视作正式卡已更新；仅在对应卡标注差异 |
| 外部研究范围 | 没有扩大Phase 4以外的事件或开展新调查 |
| 代码 / 配置 / 事件注册 | 未修改 |
| 原 EVENT_DESIGN 正式卡 | 未修改 |

### 12.2 Verdict Register

Verdict 是后续审查建议。PENDING尊重DD-01/DD-02的暂停/暂缓状态；MERGE_FRAMEWORK只建议共享底层执行框架，不删ID或抹除身份。

| 建议 | 数量 | Event ID |
|---|---:|---|
| KEEP | 0 | — |
| REWORK | 25 | GOI_FACILITY_ASSAULT, GOI_GOC_ASSESSMENT, GOI_CHAOS_ALPHA_ASSAULT, GOI_CHAOS_SABOTAGE_CELL, GOI_GRU_P_INTERVENTION, GOI_SERPENTS_HAND_RESCUE, GOI_GOC_BIO_RECOVERY, CHAIN_UIU_BIOHYBRID_RAID, FOUNDATION_ALPHA1_COMMAND, FOUNDATION_BETA7_BIO, FOUNDATION_ETA10_VISUAL, FOUNDATION_GAMMA5_AP5, FOUNDATION_E11_SWEEP, FOUNDATION_SIGMA9_RECON, FOUNDATION_NU7_INFANTRY_ASSAULT, FOUNDATION_NU7_NWS_SECURITY, FOUNDATION_OMEGA1_ETHICS_REVIEW, FOUNDATION_BETA1_COUNTERINFILTRATION, SYSTEM_EMERGENCY_EVACUATION, SYSTEM_079_FACILITY_TAKEOVER, SYSTEM_DECONTAMINATION_OVERRIDE, SYSTEM_GENERATOR_CASCADE, SYSTEM_DEADMAN_SWITCH, CHAIN_RANDOM_CHAMBERS, CHAIN_FACILITY_BLACKOUT |
| MERGE_FRAMEWORK | 8 | FOUNDATION_ALPHA4_COURIER, FOUNDATION_DELTA5_SWEEP, FOUNDATION_QRT, FOUNDATION_NU7_ENGINEER_RESPONSE, FOUNDATION_MU4_CYBER_RESPONSE, FOUNDATION_IOTA10_JURISDICTION, SYSTEM_ARI_DOOR_OVERRIDE, SYSTEM_ARI_LIGHTS |
| RARE | 12 | GOI_GOC_THAMATURGIC_STRIKE, GOI_SCARLET_KING_RITUAL, FOUNDATION_ALPHA9_SURFACE, FOUNDATION_TAU5_RECURSION, FOUNDATION_ZETA9_MOLE_RATS, FOUNDATION_PSI7_ENGINEERING, FOUNDATION_KAPPA10_CYBER_ANOMALY, FOUNDATION_LAMBDA5_REALITY_STABILIZATION, FOUNDATION_THETA90_TOPOLOGY, FOUNDATION_MU13_INCORPOREAL, SYSTEM_POCKET_RIFT, SYSTEM_MEMETIC_BROADCAST |
| PENDING | 2 | FOUNDATION_NU7_CBRN, GOI_UIU_INVESTIGATION |
| CUT | 0 | — |

数量核对：REWORK 25 + MERGE_FRAMEWORK 8 + RARE 12 + PENDING 2 = 47。每个 ID 的 Verdict 与逐卡小节一致；None of the Verdicts are M05 fields or deletion/implementation approvals.

### 12.3 最终阅读边界

本文审计当前卡片文本与跨卡结构。它不批准 Phase 8 设计、不开新 Lore/Community 研究、不改变负责人决定，也不授权生产工作。未来修改正式卡时应保留稳定 ID，并为每个关键改动记录证据或决策依据。
