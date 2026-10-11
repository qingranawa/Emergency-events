# Emergency Events — 事件技术规格

> 本文集中保存共通运行时规则、逐卡 Director 配置、事实要求、生产门禁与广播原稿。玩家流程以 [EVENT_DESIGN](EVENT_DESIGN.md) 为入口。这里的字段和 Pending 项不代表能力已实现。

# 紧急事件插件事件设计稿

> 设计状态：事件内容规格；调度器配置摘要 已按当前本地 M01–M07 契约迁移，未决字段不是可注册配置。
>
> 本文保留 47 张事件卡的玩法。当前生产 事件包 未注册；规格完成不代表实现或实服验证完成。
>
> 新事件的 玩法设计 准入规则见 [EVENT_GAMEPLAY_DESIGN](../standards/EVENT_GAMEPLAY_DESIGN.md)；本文负责事件身份、目标、人数、装备、地点、关系、胜负、执行前提与实现切片。模块所有权以 [ARCHITECTURE](../../current/ARCHITECTURE.md) / [RUNTIME_CONTRACTS](../../current/RUNTIME_CONTRACTS.md) 为准；开发接线以 [EVENT_PACK_DEVELOPMENT](../standards/EVENT_PACK_DEVELOPMENT.md) 为准，M07 角色以当前源码为准。
>
> Foundation/GOI 的单位部署理由与任务边界见 [MISSION_IDENTITY](MISSION_IDENTITY.md)；该矩阵是仓库现有设计归纳，不替代外部原著研究。

> 五张独立 玩法设计 样板见 [EVENT_GAMEPLAY_SAMPLES](../samples/EVENT_GAMEPLAY_SAMPLES.md)。样板待研究，未替换本文件事件卡或改变生产准入状态。

## 0. 总设计：把事件做成可以插入回合的场景

Emergency 事件 参考 Gmod RXSEND Breach 的多阵营结构，也吸收 SCP: 5K 的调查、突袭、阶段目标、随机房间、团队续命和撤离玩法。

一个事件最少做三件事：

1. 找出一批可以参加事件的玩家。
2. 把他们以事件指定的身份刷新到明确地点。
3. 给他们应用这次事件的装备、物品、状态效果、阵营关系和攻击关系。

这只是事件的入口。事件后面可以继续拥有自己的内容：

- 只有刷新动作的轻量事件；
- 需要完成目标的行动事件；
- 会改变地图或回合规则的系统事件；
- 有多阶段、分支、团队复活和阵营胜利的完整事件。

事件不需要在逻辑上假扮成原版 MTF 或 Chaos 增援。它可以借用原版的出生点、角色和物品，也可以用 Tutorial 承载自定义人员，再由插件把参与者送到指定地点。

### 0.1 每个事件的基础字段

| 字段 | 说明 |
|---|---|
| 事件 ID | 稳定、唯一的事件标识 |
| 事件名称 | 玩家看到的名称 |
| 事件类型 | SpawnOnly、目标、System 或 Chain |
| 刷新条件 | 人口、D-LRC、Crisis、回合时间、目标存在情况或人工调用 |
| 刷新地点 | MTF、Chaos、Surface、Tutorial Tower、指定房间或安全点 |
| 刷新主体 | MTF、GOI、UIU、SCP 相关参与者或系统对象 |
| 刷新人数 | 固定数量或人口档位表 |
| 角色承载 | 原版角色、Tutorial 或其他自定义角色 |
| 装备 | 枪械、弹药、钥匙卡、护甲、药品、SCP 物品和特殊武器 |
| 阵营关系 | 对各原版和自定义阵营的初始关系 |
| 攻击关系 | 允许伤害、禁止伤害、目标标记或阶段关系 |
| 广播 | CASSIE 语音、字幕、随机呼号和广播时机 |
| 行动目标 | 参与者需要完成的目标，可为空 |
| 自定义系统 | 计时器、区域、物品、阶段、能力或复活，可为空 |
| 胜利条件 | 事件内部成功/失败条件，可为空 |
| 清理 | 取消、回合结束、插件禁用和启动失败的清理方案 |

### 0.2 三种事件规模

#### 刷新型事件

事件完成刷新、传送、装备和广播后就结束事件流程。玩家仍然留在回合里，按照事件给出的阵营关系继续游戏。

适合：

- 普通 Epsilon-11；
- 普通 QRT；
- 普通混沌突击；
- 只提供火力的基金会或 GOI 支援。

#### 目标型事件

事件刷新后继续监听少量明确目标。目标必须来自真实的玩家、角色、房间、物品、门、发电机、核弹、逃脱或计时器状态。

适合：

- GOC 核弹行动；
- UIU 调查；
- Beta-7 生物危机；
- Alpha-4 异常物运输回收；
- Psi-7 修复。

#### 系统型或链式事件

事件本身拥有多个阶段、地图状态或规则变化。它可以衍生后续事件，也可以形成自己的阵营胜利。

适合：

- 猩红之子仪式；
- GOC 奇术攻击；
- UIU 生物混合体突袭；
- 随机房间行动；
- 黑障扩散；
- 空间裂隙。

### 0.3 刷新流程与事件运行分开

事件使用统一的启动事务：`Prepare → Reserve → Apply Role → Teleport → Loadout → Relation → HUD/Badge → Commit`。必需 步骤失败时按 事件包运行时契约 回滚，只撤销本实例拥有的修改。

SpawnOnly 在成功刷新后可以结束调度流程；目标/System/Chain 继续监听目标与阶段。Director 周期完成不等于销毁所有事件所有权：只要参与者仍需要事件身份、关系或显示，相应 participant/resource lease 就必须保留到明示的释放边界。这些 lease 尚待实现，不能用“刷新完成”无条件清理，也不能永久无人管理。

### 0.4 内容优先原则

D-LRC、Crisis、FDI 和 事件 Director 的作用是帮助事件找到合适的出现时机。它们不应决定所有事件必须拥有怎样的内容。

当前阶段优先顺序：

~~~text
事件刷新地点
→ 刷新主体和人数
→ 装备与物品
→ 阵营关系与攻击关系
→ 广播
→ 玩家行动目标
→ 必要的自定义系统
→ 必要的胜利条件
→ 评估系统接入
~~~

简单事件可以使用简单条件。只有确实依赖战局状态的事件，才增加 D-LRC、Crisis、FDI 或 Director 的细分条件。

### 0.5 条件写法约定

`L0–L5` 表示 `EventResponseLevel`，要求 D-LRC `FinalLevel` 达标；Crisis 没有 Severity。`BIO/SYS/CON/SEC/GOI/WAR/END` 是独立 Crisis Tags；正文的斜杠或“或”必须按每卡 备选资格条件 解释，不能自动转为 AND。

**Director Revalidation：** M05 使用 latest `DirectorContext` 在候选筛选、Selected 计划重验证、Start 与 Commit 前验证 `RequiredResponseLevel`、`RequiredCrisisTags`、锁定 `PopulationTier`、Available Personnel、Professional Response/Episode、FacilityState、RoundId 和 Evaluation validity。`TryStart` / `RevalidateBeforeCommit` 已提供重验证；`Commit` 的 latestContext 是可选参数，未来调用方必须传入，不能声称任何 Commit 都自动受保护。

**Execution Preconditions：** 事件包 只检查选中玩家仍可使用、目标房间/物品仍存在、安全 SpawnLocation、Role 转换与装备发放成功、Door/Generator/Warhead 等执行对象可访问、event-exclusive 资源可取得。失败向 M05 报告，按事务回滚。

事件包 不得重新计算 D-LRC、Crisis、FDI、PopulationTier、Professional Eligibility 或 Director source arbitration。原始事实存在不表示 M05 已支持额外资格谓词；缺失的 AnyOf / 事实提供器 接线必须保持 Pending。

### 0.6 人口档位与事件预算

当前 回合 Core 使用回合开始人数锁定人口档位。事件表中的五档编制以此为基准：

| 档位 | 回合开始人数 | 原版开局编制概览 | 事件设计含义 |
|---|---:|---|---|
| E | 16–19 | SCP 3、设施警卫2、混沌2、D级6–8、科研人员3–4 | 只允许小型事件；每个参与者都必须对目标有贡献 |
| D | 20–25 | SCP 4、设施警卫3、混沌3、D级7–10、科研人员3–5 | 可以形成2–4人的完整小队 |
| C | 26–31 | SCP 4–5、设施警卫4、混沌4、D级9–12、科研人员5–6 | 允许加入一名指挥、支援或目标专家 |
| B | 32–37 | SCP 5–6、设施警卫5、混沌5、D级11–14、科研人员6–7 | 可以形成双组协同或一支复杂目标小队 |
| A | 38–45 | SCP 6–7、设施警卫6、混沌6、D级13–17、科研人员7–9 | 才允许大型链式事件和多角色编制 |

每张参与者事件卡必须有自己的“人口编制与装备”表。表中人数是该档位的 `TargetPersonnel`，并同时写明职业组成和装备；M05 按 `MinimumPersonnel` 与 `AllowDownscale` 解析最终人数：允许缩减才取 Target 与 Available 的较小值；禁止缩减则要求足额。原稿没有冻结各档 Minimum 与 AllowDownscale，逐卡标为 PENDING DESIGN，不能把构造器默认值当设计决定。系统事件不刷新玩家，必须明确写出“无人员、无装备”。

装备平衡遵循三个约束：E/D 档不同时发放多件高威胁特殊武器；C 档最多配置一件改变战局的特殊武器；B/A 档才允许两件或以上特殊武器，但必须绑定目标、弹药、冷却或撤离条件。任何一张事件卡都不能因为人口档位变大而只增加血量，必须说明新增人数承担的岗位和装备。

### 0.7 设计稿与源码边界

当前已有 M01–M07 与 M05 框架，生产 事件包 未注册。卡片的 `ProductionReady` 只表示可进入正式实现的规格状态，不表示已完成代码；`YES` 需要资格可表达、必要 Provider 已存在、基础设施契约已确定，`NO` 表示仍有设计/Provider/契约待定，`BLOCKED` 表示关键能力被当前 API 阻断。

卡片使用 事件 实现切片 描述可分别实现的部分；§8 的 实现批次 只安排开发顺序。旧 P0–P3 不再表示整卡完成度或同时充当阶段。只有一个 Spawn slice 完成时，不得宣称整张 目标/Chain 卡完成。

### 0.8 玩家说明与实际承载物

事件卡先写给玩家和策划看，再写给开发者看。正文使用社区常见的中文叫法；第一次出现时在后面补英文，方便和游戏、插件文档对照。`Event ID`、`ItemType`、角色 ID 和 API 名称属于实现标识，继续保留原文。

“节点”“终端”“锚点”“核心”“证据包”可以作为剧情里的名字，但它们不能只停留在概念上。只要它是事件的任务目标，默认就要绑定成一件运行时生成的可拾取物品。插件可以拿原版物品做替身，再给它换名字、改尺寸、改颜色和附加效果；这和用一个放大的硬币（Coin）代替 SCP-035 面具是同一种做法。发电机、门和灯光只在事件本来就处理设施状态时直接使用，不拿它们冒充一个不存在的“终端”。

常用承载方式如下：

| 剧情叫法 | 实际承载物 | 玩家看到或操作的东西 | 插件负责的部分 |
|---|---|---|---|
| 节点终端、异常核心 | 放大的硬币（Coin）或自定义物品 | 房间里的一件可以拾取、丢下和争夺的物品 | 改名、外观、大小、进度和特殊效果 |
| 奇术节点、现实锚点 | SCP-244-A/B（雾罐） | 指定房间里的罐体 | 记录它属于哪个事件、是否被搬走、两件物品之间的状态 |
| 生物样本、资料、证据 | SCP-1507 录音带、钥匙卡或自定义物品 | 可以被某个玩家带走的实体 | 拾取、掉落、交接、摧毁和携带者死亡后的处理 |
| 网络终端 | 放大的硬币（Coin）或自定义物品 | 一件可以拿在手里的“网络模块” | 拾取、携带、交接和使用时改变指定的广播台或改枪台状态 |
| 工程节点 | 发电机（Generator）或具体的门（Door） | 玩家能走到并操作的门、发电机 | 记录临时故障、修复进度与 按来源归属 resource lease |
| 核武器目标 | 地下核弹控制杆、地表核弹控制室和核弹状态 | 玩家实际拉动的控制杆或核弹控制流程 | 监听核弹启动、停止、锁定和爆炸 |
| 人形目标 | 具体玩家、教程角色（Tutorial）或 SCP-049-2 | 一个能移动、受伤、死亡和逃脱的目标 | 临时身份、敌友关系、护送状态和胜负判定 |
| 区域目标 | 具体房间、走廊、门前区域或地表撤离区 | 玩家能进入或守住的地图位置 | 判断玩家是否在场、人数是否足够和计时是否完成 |
| 无形目标 | 教程角色玩家或插件生成的可追踪物品 | 目标在暴露前不可见，暴露后能被看到或攻击 | 隐藏、暴露窗口、可伤害状态和追踪效果 |

如果没有合适的原版物品，才使用插件生成物。它仍然必须有一个原版 ItemType 作为底层可拾取物，或者由 Custom Item 明确指定承载物；插件只负责改显示名、尺寸、颜色和效果，不要求修改 Unity 地图。插件生成物必须写明底层物品、显示名称、模型或尺寸、拾取/丢弃方式、谁能操作、被破坏后的结果和回合结束时的清理方式。没有这些说明的“节点”只算设计想法，还不能进入实现清单。

运行时实现优先使用 EXILED 的 `Pickup.CreateAndSpawn(ItemType, Vector3, ...)` 生成地上的物品，再按需要设置 `Pickup.Scale`；如果需要统一管理名称和效果，则使用 Custom Item（自定义物品）并指定一个底层 ItemType。插件监听物品拾取、丢弃、使用、携带者死亡和物品被销毁等状态，就可以实现“抢走终端”“把样本带走”“把面具交给别人”等玩法。相关接口：[EXILED Pickup API](https://exmod-team.github.io/EXILED/api/Exiled.API.Features.Pickups.Pickup.html)、[EXILED CustomItem API](https://exmod-team.github.io/EXILED/api/Exiled.CustomItems.API.Features.CustomItem.html)。

### 0.9 调度器配置摘要 与卡片阅读规则

字段名对齐 [EventDefinition](../../../Director/EventDefinition.cs) / [EventPopulationProfile](../../../Director/EventPopulationProfile.cs)。`ProductionReady`、事实要求、备选资格条件 和 实现切片 是文档元数据，不是现有 C# 字段。

```yaml
EventId: <稳定 ID>
DisplayName: <玩家名称>
Director:
  Category: Support | NonSupport | PENDING DESIGN
  Source: Foundation | Chaos | Goi | ProfessionalCrisisResponse | Internal | PENDING DESIGN
  RequiredResponseLevel: L0..L5 | PENDING CONDITION MODEL
  RequiredCrisisTags: [] # 仅 AND；不能把 AnyOf 写入此列表
  IsEnabled: false # Pending 卡的注册门禁；当前并未注册
  Priority: PENDING DESIGN
  Weight: PENDING DESIGN
  RequiresUndergroundFacility: true | false | PENDING DESIGN
PopulationProfiles:
  E: {TargetPersonnel: <人数>, MinimumPersonnel: PENDING DESIGN, AllowDownscale: PENDING DESIGN, CompositionProfileId: PENDING DESIGN, LoadoutProfileId: PENDING DESIGN}
  # D/C/B/A 同样声明；卡片以五档 Target 表与共同待定字段压缩表示
ProductionReady: NO
```

当前 `EventDefinition` 从 Target/Minimum 的 `TierPersonnelPlan` 构造五档只读 配置，默认 AllowDownscale=true、两个 配置 ID 为空。类型虽有这些字段，构造器尚无自定义 配置 注入入口：`PENDING PROFILE CONFIGURATION CONTRACT`。人数设计表不等于已经存在的 Composition/Loadout 注册表。`RequiresUndergroundFacility=true` 当前只让 M05 在 FacilityState.Destroyed 时拒绝，不证明房间可达或 Spawn 安全；Normal/Lockdown/Evacuation 正式状态来源仍 PROVISIONAL，见 RUNTIME_CONTRACTS。

系统事件写 `Population: None`；不伪造零人 CompositionProfile。当前 EventDefinition 仍要求两份数值 TierPersonnelPlan，如何承载 None 是 `PENDING SYSTEM POPULATION CONTRACT`。

卡内“恢复/删除/清除”均指本实例所有权：释放资源由仲裁决定恢复状态，Hint 只清本 owner fragment，Badge/关系只撤销本 source；不能照字面恢复旧快照、写 Rank 或全局 Clear。

卡内位置/机制表示 Spawn/范围；阵营关系与攻击关系表示 Relations；设计目标/目标/机制表示 Goal；胜利与失败表示 结果；清理表示 Cleanup。纯系统卡不新增阵营，Relations 为 None，伤害作用对象另按卡内机制。所有卡遵守 事件包运行时契约，仅列本卡差异。

原始快照来源为 [EvaluationModels.RoundSnapshot](../../../Evaluation/EvaluationModels.cs) / [SnapshotCollector](../../../Evaluation/SnapshotCollector.cs)，Crisis 来自 [CrisisAssessment](../../../Crisis/CrisisAssessment.cs)。新聚合/语义事实的 事实提供器未定义前，不用现场遍历重建模块结论。

事实要求 的状态：`IMPLEMENTED` = 上游事实或公共读取能力存在，**不代表 M05 已接入此谓词**；`EVENT_DERIVED` = 明确由事件实例生成/记录，当前生产 producer 未实现，必须声明由哪一实例、哪个阶段先产生；`PENDING_PROVIDER` = 没有已定义来源，不得由后续 Agent 自行发明。事件 Start 才生成的对象不能倒过来用于自身 Candidate 资格。

RequiredCrisisTags 只保存无争议的 AND 门槛。标有 PENDING CONDITION MODEL 的 备选资格条件 必须在模型落地前保持 ProductionReady=NO；Pending Header 不能用空数组替换后注册。CASSIE 全部按 §2.2 的未验证状态处理。

## 1. 运行时设计

### 1.1 参与者选择

默认从 M05 解析出的合资格 Spectator 计划选择参与者，按 `Prepare → Reserve → Apply Role → Teleport → Loadout → Relation → HUD/Badge → Commit` 执行。Start 必须原子取得 ParticipantLease，避免两个事件选择同一玩家；角色、位置、装备等 必需 步骤失败则回滚本实例拥有的修改。

ParticipantLease、SpawnCoordinator 与完整 handoff 尚未实现，见 事件包运行时契约。不能直接覆写现有 M07 Variant 玩家；`ConsumesExistingPlayer` 也不是当前 EventDefinition 字段，需要正式 handoff 后才能使用。

### 1.2 刷新地点

| 地点 ID | 位置 | 用途 |
|---|---|---|
| MTF_SURFACE | 地表 MTF 出生区域 | 基金会 MTF、QRT |
| CHAOS_SURFACE | 地表 Chaos 出生区域 | 混沌事件 |
| GATE_A_SURFACE | Gate A 地表一侧 | 外部组织进入、UIU、蛇之手 |
| GATE_B_SURFACE | Gate B 地表一侧 | GOC、样本回收、外部撤离 |
| TUTORIAL_TOWER | 地表 Tutorial Tower | Tutorial 承载的自定义组织 |
| HCZ_NUKE | HCZ 阿尔法弹头井 | 核弹、地下渗透、破坏事件 |
| SURFACE_NUKE | 地表核弹控制室 | 核弹启动、核弹拦截 |
| HCZ_049 | SCP-049 收容区域 | 生物危机和样本事件 |
| HCZ_096 | SCP-096 收容区域 | 视觉危机 |
| HCZ_106 | SCP-106 收容区域 | 仪式和 SCP 救援 |
| EZ_INTERCOM | Entrance Zone Intercom 区域 | QRT、Gamma-5、修复事件 |
| ESCAPE_SURFACE | 地表逃生区域 | 护送、救援、样本撤离 |
| RANDOM_SAFE_ROOMS | 配置好的安全房间集合 | 清扫、随机房间、侦察 |

刷新位置不能进入墙体、深坑、净化区域、核弹爆炸地下区或不可达的封闭空间。若指定房间不存在，使用该事件配置的安全后备点。

### 1.3 自定义阵营

Tutorial 没有 Foundation、Chaos、GOI 或 SCP 的原版敌友关系。事件必须保存事件参与者集合，并通过关系矩阵处理伤害：

| 关系 | 行为 |
|---|---|
| FRIENDLY | 阻止双方伤害 |
| HOSTILE | 允许正常伤害 |
| NEUTRAL | 初始不互相伤害，受到攻击后转敌对 |
| SELECTIVE | 只有指定目标或 Badge 可以被攻击 |
| SCRIPTED | 根据事件阶段改变 |

伤害关系应在 Hurting/Hurt 事件中处理。角色死亡应在 Died 事件中记录。玩家切换角色、离开、进入观察者或逃脱时要更新事件成员状态。

### 1.4 事件系统模块

以下是未来 事件包 的模块规划，不是已存在的服务注册表。先实现公共底层，再按卡片 slice 接入；不得平行复制当前 M07/HUD/WorldEffect：

| 模块 | 功能 |
|---|---|
| SpawnCoordinator | 选择玩家、转换角色、传送和回滚 |
| LoadoutService | 清理背包、发放装备、应用效果和恢复 |
| RelationMatrix | 初始与动态敌我关系 |
| AreaTrigger | 房间、区域、半径和玩家进出检测 |
| InteractionObjective | 终端、发电机、门、Workstation 和交互进度 |
| ItemObjective | 物品拾取、放置、掉落、归属和摧毁 |
| WarheadAdapter | 核弹杆、启动、取消、锁定和爆炸 |
| EscapeAdapter | Escaping、Escaped、地表撤离和自定义撤离 |
| StageController | 阶段推进、分支和一次性触发 |
| TimerService | 阶段计时、冷却和超时 |
| OutcomeService | 事件成功、失败、奖励和后续事件 |
| CleanupService | 回合结束、插件禁用和事件取消的统一清理 |

### 1.5 真实机制边界

优先使用：

- 玩家 角色、生命值、死亡和击杀；
- 玩家.Position 和 Room；
- Door、Generator、Workstation 和 Intercom；
- Keycard、Firearm、Armor、治疗物品和 SCP 物品；
- SCP-049、SCP-049-2、SCP-096、SCP-173 等真实角色；
- Alpha Warhead、Decontamination、Escape 和 Respawn；
- CASSIE（词库验证后）和现有 SharedPlayerHudService（独立 event owner）；
- EXILED 的 玩家、Warhead、Door、Item 和交互事件。

以下内容必须明确写成插件系统，不能冒充原版状态：

- O5 指挥权限实体；
- 证据调查完成；
- 仪式核心和魔法结界；
- 全设施统一撤离状态；
- 自定义传送门；
- 自定义复活；
- 事件专属感染、污染和任务进度；
- 新武器、新模型和新 NPC。

### 1.6 连锁事件

一个事件可以触发另一个事件，但必须绑定来源和冷却：

~~~text
Assessment 达到高危
→ GOC Containment Team

Assessment 达到失控
→ GOC High Noble Phantom / Aether Storm

UIU Investigation 完成
→ UIU Biohybrid Raid

Generator Cascade 失败
→ Facility Blackout

Scarlet King Ritual 建立节点
→ GOC Thaumaturgic Strike

Random Chambers 完成
→ 事件奖励或下一组随机目标
~~~

后续事件不能因为“上一个事件刷新过”就自动合法；M05 重验证回合、人口、设施状态和可用人员，事件包 只检查后续阶段执行对象。上图的 successor 名称是玩法分支，不新增正式 事件 ID；Chain handoff / 事实提供器 接线仍 Pending。

## 2. 装备与广播

### 2.1 常用装备模板

| 模板 | 配置 |
|---|---|
| MTF_STANDARD | MTF-E11-SR、MTF Operative Keycard、Combat Armor、急救包、Radio |
| MTF_COMMAND | FR-MG-0 或 MTF-E11-SR、MTF Captain/O5 Keycard、Combat/Heavy Armor、急救包、肾上腺素 |
| MTF_CBRN | MTF-E11-SR、MTF Captain Keycard、Combat Armor、急救包×2、肾上腺素，可选 SCP-1853 |
| MTF_VISUAL | MTF-E11-SR、Containment Access Keycard、Combat Armor、SCP-1344；永久视觉效果由插件维护，不发放额外治疗物品 |
| CHAOS_ASSAULT | AK、Logicer 或 Shotgun、Chaos Insurgency Access Device、Combat/Heavy Armor、急救包、SCP-1853 |
| GOI_OPERATION | MTF-E11-SR 或 FR-MG-0、Chaos Insurgency Access Device、Combat Armor、Radio、肾上腺素 |
| UIU_OPERATION | MTF-E11-SR、MTF Captain Keycard、Combat Armor、Flashbang、Radio、手电筒 |
| SCARLET_RITUAL | MTF-E11-SR/AK、SCP-244-A、SCP-1853、Radio、手提灯；仪式强化由插件实现，不发放消耗品替代物 |

### 2.1.1 游戏物品 ID 对照表

`ItemType.X` 调用名才是实现 来源 of Truth，禁止在 事件包 硬编码数字。下表数字是 `VERSION SNAPSHOT / NEEDS SERVER VERIFICATION`；本轮未用目标服务器依赖证实其一致性，保留为参考快照。

下表按当前项目使用的 EXILED 9.14.2 依赖和公开 EXILED/NW Documentation 整理。代码中调用的是 `ItemType.X`，其中“数值 ID”是游戏枚举的当前数值；游戏更新可能改变数字，实际插件应优先使用调用名，并在目标服务器重新确认。

| 中文名称 | 数值 ID | 调用 ID 名 | 类别 |
|---|---:|---|---|
| 无物品 | -1 | `ItemType.None` | 空值 |
| 清洁工钥匙卡 | 0 | `ItemType.KeycardJanitor` | 钥匙卡 |
| 科研人员钥匙卡 | 1 | `ItemType.KeycardScientist` | 钥匙卡 |
| 科研主管钥匙卡 | 2 | `ItemType.KeycardResearchCoordinator` | 钥匙卡 |
| 区域主管钥匙卡 | 3 | `ItemType.KeycardZoneManager` | 钥匙卡 |
| 设施警卫钥匙卡 | 4 | `ItemType.KeycardGuard` | 钥匙卡 |
| MTF 列兵钥匙卡 | 5 | `ItemType.KeycardMTFPrivate` | 钥匙卡 |
| 收容工程师钥匙卡 | 6 | `ItemType.KeycardContainmentEngineer` | 钥匙卡 |
| MTF 特工钥匙卡 | 7 | `ItemType.KeycardMTFOperative` | 钥匙卡 |
| MTF 指挥官钥匙卡 | 8 | `ItemType.KeycardMTFCaptain` | 钥匙卡 |
| 设施主管钥匙卡 | 9 | `ItemType.KeycardFacilityManager` | 钥匙卡 |
| 混沌分裂者钥匙卡 | 10 | `ItemType.KeycardChaosInsurgency` | 钥匙卡 |
| O5 钥匙卡 | 11 | `ItemType.KeycardO5` | 钥匙卡 |
| 无线电 | 12 | `ItemType.Radio` | 通讯 |
| COM-15 手枪 | 13 | `ItemType.GunCOM15` | 枪械 |
| 急救包 | 14 | `ItemType.Medkit` | 医疗 |
| 手电筒 | 15 | `ItemType.Flashlight` | 工具 |
| Micro H.I.D. | 16 | `ItemType.MicroHID` | 特殊武器 |
| SCP-500 | 17 | `ItemType.SCP500` | SCP 物品 |
| SCP-207 | 18 | `ItemType.SCP207` | SCP 物品 |
| 12号霰弹 | 19 | `ItemType.Ammo12gauge` | 弹药 |
| MTF-E11-SR | 20 | `ItemType.GunE11SR` | 枪械 |
| Crossvec | 21 | `ItemType.GunCrossvec` | 枪械 |
| 5.56×45 弹药 | 22 | `ItemType.Ammo556x45` | 弹药 |
| FSP-9 | 23 | `ItemType.GunFSP9` | 枪械 |
| Logicer | 24 | `ItemType.GunLogicer` | 枪械 |
| 高爆手雷 | 25 | `ItemType.GrenadeHE` | 投掷物 |
| 闪光弹 | 26 | `ItemType.GrenadeFlash` | 投掷物 |
| .44口径弹药 | 27 | `ItemType.Ammo44cal` | 弹药 |
| 7.62×39 弹药 | 28 | `ItemType.Ammo762x39` | 弹药 |
| 9×19 弹药 | 29 | `ItemType.Ammo9x19` | 弹药 |
| COM-18 手枪 | 30 | `ItemType.GunCOM18` | 枪械 |
| SCP-018 | 31 | `ItemType.SCP018` | SCP 物品 |
| SCP-268 | 32 | `ItemType.SCP268` | SCP 物品 |
| 肾上腺素 | 33 | `ItemType.Adrenaline` | 医疗 |
| 止痛药 | 34 | `ItemType.Painkillers` | 医疗 |
| 硬币 | 35 | `ItemType.Coin` | 杂项 |
| 轻型护甲 | 36 | `ItemType.ArmorLight` | 护甲 |
| 战斗护甲 | 37 | `ItemType.ArmorCombat` | 护甲 |
| 重型护甲 | 38 | `ItemType.ArmorHeavy` | 护甲 |
| 左轮手枪 | 39 | `ItemType.GunRevolver` | 枪械 |
| AK 步枪 | 40 | `ItemType.GunAK` | 枪械 |
| 霰弹枪 | 41 | `ItemType.GunShotgun` | 枪械 |
| SCP-330 糖果碗 | 42 | `ItemType.SCP330` | SCP 物品 |
| SCP-2176 | 43 | `ItemType.SCP2176` | SCP 物品 |
| SCP-244-A | 44 | `ItemType.SCP244a` | SCP 物品 |
| SCP-244-B | 45 | `ItemType.SCP244b` | SCP 物品 |
| SCP-1853 | 46 | `ItemType.SCP1853` | SCP 物品 |
| 3-X 粒子裂解器 | 47 | `ItemType.ParticleDisruptor` | 特殊武器 |
| COM-45 手枪 | 48 | `ItemType.GunCom45` | 枪械 |
| SCP-1576 | 49 | `ItemType.SCP1576` | SCP 物品 |
| Jailbird 囚鸟 | 50 | `ItemType.Jailbird` | 特殊武器 |
| 反 SCP-207 | 51 | `ItemType.AntiSCP207` | 医疗 |
| FR-MG-0 | 52 | `ItemType.GunFRMG0` | 枪械 |
| A-7 | 53 | `ItemType.GunA7` | 枪械 |
| 手提灯 | 54 | `ItemType.Lantern` | 工具 |
| SCP-1344 | 55 | `ItemType.SCP1344` | SCP 物品 |
| 雪球 | 56 | `ItemType.Snowball` | 投掷物 |
| 煤炭 | 57 | `ItemType.Coal` | 杂项 |
| 特殊煤炭 | 58 | `ItemType.SpecialCoal` | 杂项 |
| SCP-1507 录音带 | 59 | `ItemType.SCP1507Tape` | SCP 物品 |
| 调试布娃娃移动器 | 60 | `ItemType.DebugRagdollMover` | 调试 |
| 地表通行证 | 61 | `ItemType.SurfaceAccessPass` | 通行物品 |
| SCP-127 | 62 | `ItemType.GunSCP127` | 枪械/SCP 物品 |
| 自定义特遣队钥匙卡 | 63 | `ItemType.KeycardCustomTaskForce` | 自定义钥匙卡 |
| 自定义 Site-02 钥匙卡 | 64 | `ItemType.KeycardCustomSite02` | 自定义钥匙卡 |
| 自定义管理钥匙卡 | 65 | `ItemType.KeycardCustomManagement` | 自定义钥匙卡 |
| 自定义金属箱钥匙卡 | 66 | `ItemType.KeycardCustomMetalCase` | 自定义钥匙卡 |
| 棉花糖物品 | 67 | `ItemType.MarshmallowItem` | 杂项 |
| SCP-1509 | 68 | `ItemType.SCP1509` | SCP 物品 |
| SCP-021-J | 69 | `ItemType.Scp021J` | SCP 物品 |

自定义武器、GOC 装甲、样板、异常节点、事件徽章和任务终端不属于上表原版 `ItemType`；它们必须使用 Custom Item、Role 状态或 Plugin Object 单独注册，不能伪装成某个原版数值 ID。

### 2.2 CASSIE 规则

本稿全部广播为 `CASSIE_VALIDATION_PENDING`。display text/中文字幕与 voice token 分开，必须在目标服务器通过 `cassiewords` 验证 link 内容。文字看起来是英语不证明可播。非法 token 跳过，保留中文字幕/Shared HUD 并记录 `CapabilityUnavailable`；广播默认非 必需，不导致 Start 失败，除非事件后续显式冻结为 必需。

CASSIE 是预录词库系统。组织缩写使用分开的字母：

~~~text
G O C
F B I
C B R N
A R I
~~~

常用短语：

~~~text
MtfUnit
HasEntered
AllRemaining
AllSecured
NoSCPsLeft
~~~

随机呼号必须保存两个值：

~~~text
VoiceToken: NATO_E
DisplayCallsign: ECHO
~~~

语音使用 VoiceToken，字幕、Hint、日志和后续广播显示 DisplayCallsign。NATO_A 到 NATO_Z 的映射表保留在 NU-7 CBRN 事件中。

每次游戏更新后，在 RA 或 Localadmin 执行 cassiewords，以当前版本的词库为准。

公开查词参考：[C.A.S.S.I.E. - All Words](https://steamcommunity.com/sharedfiles/filedetails/?id=1577299753)。该页面只用于设计阶段核对；实际服务器以当前版本 `cassiewords` 输出为准。事件广播的字幕可以写完整中文和呼号，但 link 参数内只能放合法 CASSIE 词/短语、字母、数字、NATO 代号和已验证的控制指令。

## 2.3 M07 角色集成

M07 拥有 opening allocation、D-Class/Scientist Variant、Chaos Infiltrator、939 Variant、standard SCP augmentation、Ability 运行时、SSS、共用 HUD 接入、Badge、WorldEffect、modifier/effect lease 和 role lifecycle。这里不维护第二套技能或数值；定义、行为与可用性以 [RoleVariants](../../../RoleVariants) 为准。

事件包 只能引用稳定 Variant/配置 ID，不能在 executor 重写技能、Cooldown、SSS、直接 ShowHint、CustomInfo 或同名 Badge。下表 ID 是当前 M07 标识，不是已经存在的 事件包 配置 registry。

`EVENT ATTACH CONTRACT = NOT IMPLEMENTED`：当前 [RoleVariantRuntimeManager.AssignVariant](../../../RoleVariants/Runtime/RoleVariantRuntimeManager.cs) 是公开 attach 方法，但没有 Spectator→BaseRole 转换、事件配额/ParticipantLease、完整 handoff 与原子回滚。写 ProfileId 不会自动把玩家变成特殊角色。不要绕过 opening 唯一性配额，或直接覆盖已有 M07 玩家。

| Stable Variant/配置 ID | Display Name | Kind | Base Role | M07 Faction | Opening-only? | Can 事件包 Attach? | 状态 |
|---|---|---|---|---|---|---|---|
| `dclass.d9341.survivor` | D-9341 · 幸存者 | Variant | `ClassD` | `ClassD` | 当前 allocation 是 | NOT IMPLEMENTED | 静态实现；未实机验证 |
| `dclass.d11424.veteran` | D-11424 · 老兵 | Variant | `ClassD` | `ClassD` | 当前 allocation 是 | NOT IMPLEMENTED | 静态实现；未实机验证 |
| `dclass.d7294.musician` | D-7294 · 音乐家 | Variant | `ClassD` | `ClassD` | 当前 allocation 是 | NOT IMPLEMENTED | 静态实现；未实机验证 |
| `dclass.d00341.observer` | D-00341 · 观察者 | Variant | `ClassD` | `ClassD` | 当前 allocation 是 | NOT IMPLEMENTED | 静态实现；未实机验证 |
| `dclass.d20384.experimenter` | D-20384 · 实验狂徒 | Variant | `ClassD` | `ClassD` | 当前 allocation 是 | NOT IMPLEMENTED | 静态实现；未实机验证 |
| `dclass.d11424.lucky` | D-11424 · 倒霉幸运儿 | Variant | `ClassD` | `ClassD` | 当前 allocation 是 | NOT IMPLEMENTED | 静态实现；未实机验证 |
| `dclass.d2179.disaster-survivor` | D-2179 · 灾难幸存者 | Variant | `ClassD` | `ClassD` | 当前 allocation 是 | NOT IMPLEMENTED | 静态实现；未实机验证 |
| `dclass.d217.infection-carrier` | D-217 · 感染载体 | Variant | `ClassD` | `ClassD` | 当前 allocation 是 | NOT IMPLEMENTED | 静态实现；未实机验证 |
| `doctor.bright` | Dr. Bright | Variant | `Scientist` | `Foundation` | 当前 allocation 是 | NOT IMPLEMENTED | 静态实现；未实机验证 |
| `doctor.clef` | Dr. Clef | Variant | `Scientist` | `Foundation` | 当前 allocation 是 | NOT IMPLEMENTED | 静态实现；未实机验证 |
| `doctor.kondraki` | Dr. Kondraki | Variant | `Scientist` | `Foundation` | 当前 allocation 是 | NOT IMPLEMENTED | 静态实现；未实机验证 |
| `doctor.gears` | Dr. Gears | Variant | `Scientist` | `Foundation` | 当前 allocation 是 | NOT IMPLEMENTED | 静态实现；未实机验证 |
| `scientist.iceberg` | Dr. Iceberg | Variant | `Scientist` | `Foundation` | 当前 allocation 是 | NOT IMPLEMENTED | 静态实现；未实机验证 |
| `scientist.light` | Dr. Light | Variant | `Scientist` | `Foundation` | 当前 allocation 是 | NOT IMPLEMENTED | 静态实现；未实机验证 |
| `scientist.maynard` | Dr. Maynard · 梅纳德博士 | Variant | `Scientist` | `Scp` | 当前 allocation 是 | NOT IMPLEMENTED | 静态实现；未实机验证 |
| `chaos.infiltrator` | Chaos Infiltrator | Variant | `ChaosConscript` | `Chaos` | 当前 allocation 是 | NOT IMPLEMENTED | 静态实现；未实机验证 |
| `scp939.53` | SCP-939-53 | Variant | `Scp939` | `Scp` | 当前 allocation 是 | NOT IMPLEMENTED | 静态实现；未实机验证 |
| `scp939.89` | SCP-939-89 | Variant | `Scp939` | `Scp` | 当前 allocation 是 | NOT IMPLEMENTED | 静态实现；未实机验证 |
| `scp939.101` | SCP-939-101 | Variant | `Scp939` | `Scp` | 当前 allocation 是 | NOT IMPLEMENTED | 静态实现；未实机验证 |
| `scp096.augmentation` | SCP-096 | 标准 augmentation | `Scp096` | `Scp` | 否；当前原生角色 attach hook | 原生角色 hook 自动接入；非任意 配置 attach | 静态实现；未实机验证 |
| `scp049.augmentation` | SCP-049 | 标准 augmentation | `Scp049` | `Scp` | 否；当前原生角色 attach hook | 原生角色 hook 自动接入；非任意 配置 attach | 静态实现；未实机验证 |
| `scp106.augmentation` | SCP-106 | 标准 augmentation | `Scp106` | `Scp` | 否；当前原生角色 attach hook | 原生角色 hook 自动接入；非任意 配置 attach | 静态实现；未实机验证 |
| `scp079.augmentation` | SCP-079 | 标准 augmentation | `Scp079` | `Scp` | 否；当前原生角色 attach hook | 原生角色 hook 自动接入；非任意 配置 attach | 静态实现；未实机验证 |
| `scp173.augmentation` | SCP-173 | 标准 augmentation | `Scp173` | `Scp` | 否；当前原生角色 attach hook | 原生角色 hook 自动接入；非任意 配置 attach | 静态实现；未实机验证 |
| `scp0492.augmentation` | SCP-049-2 | 标准 augmentation | `Scp0492` | `Scp` | 否；当前原生角色 attach hook | 原生角色 hook 自动接入；非任意 配置 attach | 静态实现；未实机验证 |

开局原生 SCP roster ID 与以上 standard augmentation ID 不是同一层。augmentation 在当前回合/config 允许时随原生 SCP role attach，包括 049-2 与继任 049；事件不得再实现同名增强。M07 Faction 是模块身份事实，不等于改写原生 队伍 或 回合摘要 winner。

### 2.3.1 M07 Capability 注记

| 能力 | 当前边界 |
|---|---|
| Bright body possession | API BLOCKED；仅候选与 8 秒复核，PreparedButUnsupported，不执行接管 |
| Light per-player door interaction speed | API BLOCKED；不能用广播或全局门参数冒充 |
| 079 blackout capacity removal | API BLOCKED；AP cost 能力与次数上限必须区分 |
| 106 stamina reduction | UNSUPPORTED BY CURRENT ROLE；速度增强不代表 stamina 支持 |
| Global 玩家 List gameplay Badge | API BLOCKED；禁止借用 staff/server Rank；Overhead 是独立路径 |
| 173 撞门 producer | NEEDS LIVE TEST；只增强既有 DamagingDoor，不能宣称普通碰撞必然产生事件 |
| Maynard safe teleport | 有安全 resolver；真实房间布局/可达性 NEEDS LIVE TEST |
| 049-2 firearm | ownership/drop/ammo 代码存在；NEEDS LIVE TEST |

实机步骤与 L01–L03 证据见 [TESTING / M07 实服验证 Checklist](../../current/TESTING.md#m07-live-validation-checklist)。本轮不重新核查原著或实现这些限制项。

### 2.3.2 WorldEffect / Cleanse 集成

SCP-049 使用当前 M07 augmentation；事件处理污染通过公开 WorldEffect/Cleanse contract，不保留旧职业技能/数值表。

`Plugin.WorldEffects` 的 [IWorldEffectService](../../../RoleVariants/WorldEffects/IWorldEffectService.cs) 提供 GetAllEffects/GetEffects/GetEffectsBy负责人/TryGet/TryCleanse。BIO/CBRN 优先读取 `Biohazard`、`Contamination`、`Cleanseable` 等 typed tags，不以是否为 049 类实例作为唯一判定。`GetEffects(room, tag)` 与 CleanseRequest 的 AllowedTags 当前是任一位相交，不是 Director 的 AND；是否可清除还检查 IsCleanseable。需要多标签同时满足时由正式 事实提供器 规定，不能误读 mask。

[CleanseRequest](../../../RoleVariants/WorldEffects/CleanseRequest.cs) 使用当前 RoundId、WorldEffect范围 room、sourcePlayerId/sourceAbilityId、allowedTags、reason；检查 [CleanseResult](../../../RoleVariants/WorldEffects/CleanseResult.cs) 的 状态/成功/CleansedInstanceIds/ReasonCode，NoMatchingEffect 不算成功净化。污染不会因原 owner 死亡消失，净化不退款技能 CD。

当前公共接口可查询/净化，没有 事件包 注册 WorldEffect 的公开入口；未来注册与 EventInstance owner 接线为 `PENDING SHARED WORLD EFFECT REGISTRATION CONTRACT`，不得 downcast 后绕过所有权。049/049-2 live role count 是角色威胁事实，污染是环境事实；不得混为 BIO 数量，也不得给原事件偷偷增加新的净化胜利条件。

## 3. 事件总表

| 事件 ID | 名称 | 类型 | 规模 |
|---|---|---|---|
| GOI_FACILITY_ASSAULT | GOC 攻击组核弹行动 | 目标 | GOC 小队 |
| GOI_GOC_ASSESSMENT | GOC 评估组侦察 | 目标/Chain | 评估小队 |
| GOI_GOC_THAMATURGIC_STRIKE | GOC 奇术攻击组 | System/目标 | 奇术小队 |
| GOI_UIU_INVESTIGATION | FBI 特异事故处调查行动 | 目标 | UIU 小队 |
| GOI_CHAOS_ALPHA_ASSAULT | 混沌 Alpha 重型突击 | SpawnOnly/目标 | 重装小队 |
| GOI_CHAOS_SABOTAGE_CELL | 混沌破坏小组 | 目标 | 破坏小组 |
| GOI_GRU_P_INTERVENTION | GRU-P 介入行动 | 目标 | 合同小组 |
| GOI_SCARLET_KING_RITUAL | 猩红之子仪式 | System/目标 | 仪式小组 |
| GOI_SERPENTS_HAND_RESCUE | 蛇之手救援 | 目标/System | 救援小组 |
| GOI_GOC_BIO_RECOVERY | GOC 生物样本回收 | 目标 | 回收小组 |
| CHAIN_UIU_BIOHYBRID_RAID | UIU 生物混合体突袭 | Chain | 突袭小组 |
| FOUNDATION_NU7_CBRN | NU-7 CBRN 代号小组 | SpawnOnly/目标 | CBRN 小组 |
| FOUNDATION_ALPHA1_COMMAND | Alpha-1 指挥安全行动 | 目标 | 指挥小组 |
| FOUNDATION_BETA7_BIO | Beta-7 生物危机响应 | 目标 | 生物响应 |
| FOUNDATION_ETA10_VISUAL | ETA-10 视觉危机响应 | 目标 | 视觉响应 |
| FOUNDATION_ALPHA4_COURIER | Alpha-4 异常物运输回收 | 目标 | 回收小组 |
| FOUNDATION_DELTA5_SWEEP | Delta-5 深度掩护回收 | 目标 | 掩护小组 |
| FOUNDATION_GAMMA5_AP5 | Gamma-5 AP-5 信息行动 | System/目标 | 信息小组 |
| FOUNDATION_QRT | 基金会快速反应部队 | SpawnOnly | 快速支援 |
| FOUNDATION_ALPHA9_SURFACE | Alpha-9 人形异常协同 | 目标 | 协同小组 |
| FOUNDATION_TAU5_RECURSION | Tau-5 轮回复生行动 | 目标/System | 复生小组 |
| FOUNDATION_E11_SWEEP | Epsilon-11 常规清扫 | SpawnOnly/目标 | 基础 MTF |
| FOUNDATION_ZETA9_MOLE_RATS | Zeta-9 地下渗透 | 目标/System | 地下小组 |
| FOUNDATION_PSI7_ENGINEERING | Psi-7 异常建筑处理 | 目标 | 工程小组 |
| FOUNDATION_SIGMA9_RECON | Sigma-9 空中支援标定 | 目标 | 空中支援小组 |
| FOUNDATION_NU7_INFANTRY_ASSAULT | NU-7 步兵连设施夺回 | 目标 | 步兵分支 |
| FOUNDATION_NU7_ENGINEER_RESPONSE | NU-7 战斗工兵响应 | 目标 | 工兵分支 |
| FOUNDATION_NU7_NWS_SECURITY | NU-7 核武器安全 | 目标 | 核武器专家组 |
| FOUNDATION_MU4_CYBER_RESPONSE | Mu-4 电子异常响应 | 目标 | 电子响应小组 |
| FOUNDATION_KAPPA10_CYBER_ANOMALY | Kappa-10 网络异常处理 | 目标/System | 网络异常小组 |
| FOUNDATION_LAMBDA5_REALITY_STABILIZATION | Lambda-5 现实稳定行动 | 目标/System | 现实稳定小组 |
| FOUNDATION_THETA90_TOPOLOGY | Theta-90 拓扑异常处理 | 目标/System | 拓扑小组 |
| FOUNDATION_IOTA10_JURISDICTION | Iota-10 证据管辖移交 | 目标 | 卧底执法小组 |
| FOUNDATION_OMEGA1_ETHICS_REVIEW | Omega-1 基金会伦理审查 | 目标 | 内部审查小组 |
| FOUNDATION_MU13_INCORPOREAL | Mu-13 无形异常追踪 | 目标 | 无形异常小组 |
| FOUNDATION_BETA1_COUNTERINFILTRATION | Beta-1 反渗透行动 | 目标 | 反渗透小组 |
| SYSTEM_ARI_DOOR_OVERRIDE | ARI 远程门禁接管 | System | 系统事件 |
| SYSTEM_ARI_LIGHTS | ARI 灯光与电力异常 | System | 系统事件 |
| SYSTEM_EMERGENCY_EVACUATION | 设施紧急疏散 | System | 系统事件 |
| SYSTEM_079_FACILITY_TAKEOVER | 系统级设施接管 | System | 系统事件 |
| SYSTEM_DECONTAMINATION_OVERRIDE | LCZ 净化协议提前启动 | System | 系统事件 |
| SYSTEM_GENERATOR_CASCADE | 应急发电机级联故障 | System/目标 | 系统事件 |
| SYSTEM_POCKET_RIFT | 空间裂隙 | System | 系统事件 |
| SYSTEM_MEMETIC_BROADCAST | 认知危害广播 | System | 系统事件 |
| SYSTEM_DEADMAN_SWITCH | 核弹死手协议 | System/目标 | 系统事件 |
| CHAIN_RANDOM_CHAMBERS | 随机房间行动 | Chain | 多阶段事件 |
| CHAIN_FACILITY_BLACKOUT | 设施黑障扩散 | Chain/System | 多阶段事件 |

### 3.1 MTF 原著校对原则

SCP 基金会的 MTF 不是“换一套皮肤的普通九尾狐”。原著中的每支 MTF 通常围绕特定威胁类型、情报任务、环境或组织权限建立。下面的任务方向来自 SCP Foundation 的 Mobile Task Forces 资料；人数、装备、刷新点和插件胜负条件属于本项目对 Site-02 的游戏化适配，不是原著固定数值。

| 分队 | 原著定位 | 本项目适配 |
|---|---|---|
| Alpha-1「红右手」 | 向 O5 委员会直接报告，执行最高保密级别行动 | 指挥安全、内部黑行动和关键目标处理；不作为普通清场波次 |
| Alpha-4「Pony Express」 | 追踪、拦截和回收通过邮政/包裹运输的异常物 | 改成 Site-02 的异常物品运输与回收，不再使用 Gamma-4 名义做普通护送 |
| Alpha-9「Last Hope」 | 训练并使用人形 SCP 执行现场任务 | 事件目标应包含可合作的异常人形或 Tutorial 承载目标，不能只写普通地表清扫 |
| Beta-1「Cauterizers」 | 处理基金会内部渗透、间谍和信息泄露 | 针对伪装 GOI、叛变人员和泄密终端 |
| Beta-7「Maz Hatters」 | 生物、化学、放射性危害的获取、收容与清理 | 当前 Beta-7 生物危机事件符合定位 |
| Delta-5「Front Runners」 | 深度掩护小组，抢先回收其他 GOI 感兴趣的异常 | 改成敌对 GOI 目标物抢先回收，不再叫普通区域清扫 |
| Epsilon-11「Nine-Tailed Fox」 | 基金会内部安全，标准协议失效和多重收容失效时部署 | 当前常规清扫符合定位，是 Site-02 的基准 MTF |
| Eta-5「Jäger Bombers」 | 追踪、捕获和收容30米以上的大型侵略者 | Site-02 默认不刷新；只有存在大型自定义目标时才开放 |
| Eta-10「See No Evil」 | 视觉认知危害、视觉模因和间接观察 | 当前视觉危机事件符合定位 |
| Gamma-5「Red Herrings」 | 阻止异常知识和事件信息扩散，使用记忆处理和误导 | 当前 AP-5 信息行动符合定位 |
| Iota-10「Damn Feds」 | 卧底执法、异常证据移交和管辖权转移 | 新增法律管辖和证据接管事件 |
| Kappa-10「Skynet」 | 使用 AIC 和研究人员处理网络/电子异常 | 新增网络异常事件；不把普通 Intercom 故障冒充 Kappa-10 |
| Lambda-5「White Rabbits」 | 不稳定现实、空间和时间异常 | 新增现实稳定事件 |
| Mu-4「Debuggers」 | 异常电子设备、传输和网络事件 | 新增终端/电子设备回收事件 |
| Mu-13「Ghostbusters」 | 无形、非实体、具有智能或适应性的异常 | 新增无形异常追踪事件 |
| Nu-7「Hammer Down」 | 营级 Armed Mobile Task Force，应对大规模军事化或设施级灾难 | 按营级拆分多个 AMTF/排级事件，不能固定成一支四人小队 |
| Omega-1「Law's Left Hand」 | 向伦理委员会负责，处置被判定为不道德的高层基金会人员 | 新增基金会内部审查事件，不把它当 SCP 猎杀队 |
| Psi-7「Home Improvement」 | 调查、收容或拆除异常建筑，尤其是居民建筑 | 将原 Psi-7 发电机维修事件改为异常建筑处理 |
| Sigma-9「Valkyries」 | 空中支援和空中异常作战 | 将原 Sigma-9 室内侦察改为空中支援标定，空袭效果由插件模拟 |
| Tau-5「Samsara」 | 不死半机械克隆体，处理奇术和灵能威胁 | 当前轮回复生事件保留，但目标应偏向奇术/灵能异常 |
| Theta-90「Angle Grinders」 | 异常拓扑、几何和时空结构 | 新增拓扑异常事件 |
| Chi-7「Plague Tamers」 | 微生物、病原体和生化异常 | 可作为 Beta-7 的高危专门分支；本轮先放入分支目录 |

原著定位只约束“他们为什么会来、擅长处理什么”。本项目可以给他们配置 Site-02 内的枪械、钥匙卡和插件技能，但这些内容必须标记为 `项目设定改编`，不能写成 SCP Wiki 已经规定的固定装备。

### 3.2 NU-7「落锤」营级编制与 AMTF 分支

原著条目把 Armed Mobile Task Force Nu-7 描述为营级力量，包含三个连级特战步兵单位、轻装甲连、坦克排、直升机分队、CBRN 排、战斗工兵排、核武器专家组和支援人员。本项目将 `AMTF` 用作 Armed Mobile Task Force 的部署标签，不把它当成独立于 MTF 的新阵营。

| 分支 | 任务对象 | Site-02 中的可实现玩法 |
|---|---|---|
| NU7_HQ | 指挥、通信、任务分配 | 事件标记、目标分配和一次撤离路线广播 |
| NU7_INFANTRY_A/B/C | 敌对 GOI、武装暴乱和设施夺回 | 使用不同刷新点进入，分组清除指定区域；三个连级名义是项目编制，不宣称原著固定字母命名 |
| NU7_CBRN | 生物、化学、放射性污染 | 读取 SCP-049-2、SCP-244、污染区域和样本状态 |
| NU7_ENGINEER | 被破坏的门、发电机和设施节点 | 维修或封锁门禁，激活发电机，设置工程目标进度 |
| NU7_NWS | 核武器、弹头和核材料安全 | 保护、锁定或取消核弹流程，监听 Warhead 状态 |
| NU7_RECON/SUPPORT | 侦察、通信、火力支援 | 标记敌对 GOI、提供补给和区域报告；不直接生成虚假空中载具 |
| AMTF_HEAVY_SUPPORT | 轻装甲、重火力和地表封锁 | 用 Heavy Armor、FR-MG-0、A-7 和区域封锁效果模拟重型支援；不伪造可驾驶坦克或直升机 |

NU-7 事件不再只使用一个“2–6人落锤小队”模板。较小人口只刷新一个排级分支；B/A 档才允许两个分支协同，例如 CBRN + 工兵、步兵 + NWS 或侦察 + 重火力。每个分支都有独立的响应等级、人口编制、装备预算和目标对象。

本稿对应的设计事件卡为：`FOUNDATION_NU7_CBRN`（CBRN）、`FOUNDATION_NU7_INFANTRY_ASSAULT`（步兵）、`FOUNDATION_NU7_ENGINEER_RESPONSE`（工兵）和 `FOUNDATION_NU7_NWS_SECURITY`（核武器安全）。`NU7_HQ`、`NU7_RECON/SUPPORT` 和 `AMTF_HEAVY_SUPPORT` 先作为这些卡的设计编制/负载标签（不是已经注册的 CompositionProfileId/LoadoutProfileId）；只有在确实需要独立目标时再拆成单独事件，避免小人口回合一次刷新整营。

原著参考：[SCP Foundation Mobile Task Forces](https://scp-wiki.wikidot.com/task-forces)。

### 3.3 迁移门禁概览

ProductionReady：YES=0、NO=47、BLOCKED=0。NO 不是 API BLOCKED：所有卡缺 Priority/Weight，人员卡另缺最低人数/配置 接线，系统卡缺 None population 承载/adapter。M07 外部能力限制见 §2.3.1，不据此把无依赖的事件误标 BLOCKED。

存在 `PENDING CONDITION MODEL` 的事件如下；其余卡也可能有 PENDING DESIGN/Provider，不能因此视为就绪：

- `GOI_GOC_ASSESSMENT`
- `GOI_GOC_THAMATURGIC_STRIKE`
- `GOI_UIU_INVESTIGATION`
- `GOI_CHAOS_SABOTAGE_CELL`
- `GOI_SCARLET_KING_RITUAL`
- `GOI_SERPENTS_HAND_RESCUE`
- `GOI_GOC_BIO_RECOVERY`
- `CHAIN_UIU_BIOHYBRID_RAID`
- `FOUNDATION_NU7_CBRN`
- `FOUNDATION_ALPHA1_COMMAND`
- `FOUNDATION_ETA10_VISUAL`
- `FOUNDATION_ALPHA4_COURIER`
- `FOUNDATION_GAMMA5_AP5`
- `FOUNDATION_ALPHA9_SURFACE`
- `FOUNDATION_TAU5_RECURSION`
- `FOUNDATION_E11_SWEEP`
- `FOUNDATION_ZETA9_MOLE_RATS`
- `FOUNDATION_PSI7_ENGINEERING`
- `FOUNDATION_SIGMA9_RECON`
- `FOUNDATION_NU7_INFANTRY_ASSAULT`
- `FOUNDATION_NU7_ENGINEER_RESPONSE`
- `FOUNDATION_NU7_NWS_SECURITY`
- `FOUNDATION_KAPPA10_CYBER_ANOMALY`
- `FOUNDATION_LAMBDA5_REALITY_STABILIZATION`
- `FOUNDATION_IOTA10_JURISDICTION`
- `FOUNDATION_BETA1_COUNTERINFILTRATION`
- `SYSTEM_ARI_LIGHTS`
- `SYSTEM_EMERGENCY_EVACUATION`
- `SYSTEM_079_FACILITY_TAKEOVER`
- `SYSTEM_DECONTAMINATION_OVERRIDE`
- `SYSTEM_GENERATOR_CASCADE`
- `SYSTEM_POCKET_RIFT`
- `SYSTEM_MEMETIC_BROADCAST`
- `CHAIN_FACILITY_BLACKOUT`

## 4. GOI 事件


## 4–6. 逐卡技术配置与广播

### 4.1 GOC 攻击组核弹行动

<a id="GOI_FACILITY_ASSAULT"></a>

事件 ID：GOI_FACILITY_ASSAULT
类型：目标

响应等级：L3（要求 D-LRC FinalLevel ≥ L3）。

#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | GOC 攻击组核弹行动 |
| Category | PENDING DESIGN |
| 来源 | Goi |
| RequiredResponseLevel | L3 |
| RequiredCrisisTags（AND） | [] |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | true |
| PopulationProfiles.TargetPersonnel | E=2, D=3, C=4, B=5, A=6 |
| PopulationProfiles 其余字段 | E/D/C/B/A 的 MinimumPersonnel / AllowDownscale / CompositionProfileId / LoadoutProfileId 均 PENDING DESIGN（§0.9） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| IMPLEMENTED | RoundSnapshot.WarheadDetonated；真实 Warhead/Room 读取 API 存在，安全点/控制须由 adapter 验证。 |
| PENDING_PROVIDER | Ready/Lock/escape adapter 的可用事实与控制权限，不能把 Unlocked 当 Ready。 |

**备选资格条件：** None

**ProductionReady：NO** — Priority/Weight 未定；Minimum/AllowDownscale 与 配置 接线未定；必要 Provider 待定；Tutorial 回合结束/身份契约 Pending。

**实现切片：** Slice 0: Spawn/Loadout/Relation；Slice 1: 核弹与区域控制；Slice 2: 锁定后撤离/结果。

#### 原卡广播

~~~text
<color=red>外部威胁警报。</color><link=" External Threat Alarm "><split>所有人员请注意，<color=#990033>全球超自然联盟攻击组</color>已进入设施。<link=" Attention All Facility Personnel . The G O C Attack Team HasEntered "><split>请立即阻止其未经授权启动阿尔法弹头。<link=" All Personnel Immediately Stop Unauthorized Warhead Activation ">
~~~

### 4.2 GOC 评估组侦察

<a id="GOI_GOC_ASSESSMENT"></a>

事件 ID：GOI_GOC_ASSESSMENT
类型：目标/Chain

响应等级：L3（要求 D-LRC FinalLevel ≥ L3）。

#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | GOC 评估组侦察 |
| Category | PENDING DESIGN |
| 来源 | Goi |
| RequiredResponseLevel | PENDING CONDITION MODEL（L3 与 OR 分支冲突） |
| RequiredCrisisTags（AND） | PENDING CONDITION MODEL |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | true |
| PopulationProfiles.TargetPersonnel | E=1, D=2, C=3, B=4, A=5 |
| PopulationProfiles 其余字段 | E/D/C/B/A 的 MinimumPersonnel / AllowDownscale / CompositionProfileId / LoadoutProfileId 均 PENDING DESIGN（§0.9） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| IMPLEMENTED | CrisisAssessment GOI/CON、WarheadDetonated。 |
| EVENT_DERIVED | 本实例扫描目标/进度与 successor request；现有 M05 不读取该成果谓词。 |

**备选资格条件：** L3 与刷新条件中的 OR 冲突。方案 A：始终 L3 + qualifying crisis requirement；方案 B：L3 OR qualifying crisis path（含 AnyOf(GOI, CON)）。PENDING CONDITION MODEL，需设计决定；不选择其一。

**ProductionReady：NO** — Priority/Weight 未定；Minimum/AllowDownscale 与 配置 接线未定；条件模型 Pending；Tutorial 回合结束/身份契约 Pending。

**实现切片：** Slice 0: Spawn/Relation；Slice 1: 房间扫描；Slice 2: 后续事件 handoff。

#### 原卡广播

~~~text
<color=#990033>全球超自然联盟评估单位</color>已进入设施。<link=" Attention All Personnel . The G O C Unit HasEntered "><split>检测到异常活动，请报告位置。<link=" Anomaly Activity Detected . All Personnel Report Location ">
~~~

### 4.3 GOC 奇术攻击组

<a id="GOI_GOC_THAMATURGIC_STRIKE"></a>

事件 ID：GOI_GOC_THAMATURGIC_STRIKE
类型：System/目标

响应等级：L4（要求 D-LRC FinalLevel ≥ L4）。

#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | GOC 奇术攻击组 |
| Category | PENDING DESIGN |
| 来源 | Goi |
| RequiredResponseLevel | L4 |
| RequiredCrisisTags（AND） | [] |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | true |
| PopulationProfiles.TargetPersonnel | E=2, D=3, C=4, B=5, A=6 |
| PopulationProfiles 其余字段 | E/D/C/B/A 的 MinimumPersonnel / AllowDownscale / CompositionProfileId / LoadoutProfileId 均 PENDING DESIGN（§0.9） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| EVENT_DERIVED | 猩红之子实例建立的 ritual nodes（须先于本卡 Candidate）。 |
| PENDING_PROVIDER | 其他异常节点的统一来源/有效期。 |

**备选资格条件：** PENDING CONDITION MODEL: AnyOf(ritual node exists, other anomaly node exists)，或未来统一 Node Provider；不能凭空生成满足候选的节点。

**ProductionReady：NO** — Priority/Weight 未定；Minimum/AllowDownscale 与 配置 接线未定；条件模型 Pending；必要 Provider 待定；Tutorial 回合结束/身份契约 Pending。

**实现切片：** Slice 0: Spawn/Relation；Slice 1: 节点交互；Slice 2: 灯光/视觉状态与结果。

#### 原卡广播

~~~text
<color=#990033>全球超自然联盟奇术攻击组</color>已进入设施。<link=" Attention All Personnel . The G O C Attack Team HasEntered "><split>检测到异常活动，请报告位置。<link=" Anomaly Activity Detected . All Personnel Report Location ">
~~~

### 4.4 FBI 特异事故处调查行动

<a id="GOI_UIU_INVESTIGATION"></a>

事件 ID：GOI_UIU_INVESTIGATION
类型：目标

响应等级：L4（要求 D-LRC FinalLevel ≥ L4）。

#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | FBI 特异事故处调查行动 |
| Category | PENDING DESIGN |
| 来源 | Goi |
| RequiredResponseLevel | L4 |
| RequiredCrisisTags（AND） | PENDING CONDITION MODEL |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | true |
| PopulationProfiles.TargetPersonnel | E=2, D=3, C=4, B=5, A=6 |
| PopulationProfiles 其余字段 | E/D/C/B/A 的 MinimumPersonnel / AllowDownscale / CompositionProfileId / LoadoutProfileId 均 PENDING DESIGN（§0.9） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| EVENT_DERIVED | 本实例终端/证据/目标标记。 |
| PENDING_PROVIDER | 可授权调查的违法目标；Badge 名称不是可信资格事实。 |

**备选资格条件：** PENDING CONDITION MODEL: AnyOf(GOI, SEC)。

**ProductionReady：NO** — Priority/Weight 未定；Minimum/AllowDownscale 与 配置 接线未定；条件模型 Pending；必要 Provider 待定；Tutorial 回合结束/身份契约 Pending。

**实现切片：** Slice 0: Spawn/Loadout/Relation；Slice 1: Terminal 目标；Slice 2: Chain Successor。

#### 原卡广播

~~~text
<color=#FF7F50>联邦调查局特异事故处</color>已进入设施。<link=" jam_040_2 Attention All Personnel . The F B I Anomaly Unit HasEntered "><split>所有人员停止武装冲突并配合检查。<link=" All Personnel Stop and Cooperate ">
~~~

### 4.5 混沌 Alpha 重型装备队

<a id="GOI_CHAOS_ALPHA_ASSAULT"></a>

事件 ID：GOI_CHAOS_ALPHA_ASSAULT
类型：SpawnOnly/目标

响应等级：L3（要求 D-LRC FinalLevel ≥ L3）。

#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | 混沌 Alpha 重型装备队 |
| Category | Support |
| 来源 | Chaos |
| RequiredResponseLevel | L3 |
| RequiredCrisisTags（AND） | [] |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | PENDING DESIGN |
| PopulationProfiles.TargetPersonnel | E=2, D=3, C=4, B=5, A=6 |
| PopulationProfiles 其余字段 | E/D/C/B/A 的 MinimumPersonnel / AllowDownscale / CompositionProfileId / LoadoutProfileId 均 PENDING DESIGN（§0.9） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| IMPLEMENTED | 当前快照 Foundation combatants；“可攻击”还需最终 relation policy。 |
| EVENT_DERIVED | 若启用可选目标，目标清单由本实例记录。 |

**备选资格条件：** None；SpawnOnly 与可选 目标 分开切片。

**ProductionReady：NO** — Priority/Weight 未定；Minimum/AllowDownscale 与 配置 接线未定。

**实现切片：** Slice 0: 基础 Spawn/Loadout/Relation；Slice 1: 可选目标/结果。

#### 原卡广播

~~~text
<color=red>外部威胁警报。</color><link=" External Threat Alarm "><split><color=#7FFF00>混沌分裂者 Alpha 重型装备队</color>已进入设施。<link=" Attention All Personnel . ChaosInsurgency Alpha Heavy Team HasEntered "><split>设施进入全面警戒状态。<link=" Facility Is in Full Alert ">
~~~

### 4.6 混沌破坏小组

<a id="GOI_CHAOS_SABOTAGE_CELL"></a>

事件 ID：GOI_CHAOS_SABOTAGE_CELL
类型：目标

响应等级：L3（要求 D-LRC FinalLevel ≥ L3）。

#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | 混沌破坏小组 |
| Category | PENDING DESIGN |
| 来源 | Chaos |
| RequiredResponseLevel | L3 |
| RequiredCrisisTags（AND） | PENDING CONDITION MODEL |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | true |
| PopulationProfiles.TargetPersonnel | E=1, D=2, C=3, B=4, A=4 |
| PopulationProfiles 其余字段 | E/D/C/B/A 的 MinimumPersonnel / AllowDownscale / CompositionProfileId / LoadoutProfileId 均 PENDING DESIGN（§0.9） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| IMPLEMENTED | WarheadDetonated；Door/Generator/Intercom 等真实对象读取。 |
| EVENT_DERIVED | 本实例破坏装置、目标与进度。 |

**备选资格条件：** PENDING CONDITION MODEL: AnyOf(SYS, SEC, GOI)。

**ProductionReady：NO** — Priority/Weight 未定；Minimum/AllowDownscale 与 配置 接线未定；条件模型 Pending。

**实现切片：** Slice 0: Spawn/Relation；Slice 1: 目标装置；Slice 2: 延时破坏与结果。

#### 原卡广播

~~~text
<color=red>外部威胁警报。</color><link=" External Threat Alarm "><split>混沌分裂者破坏单位已进入设施。<link=" ChaosInsurgency Unit HasEntered "><split>所有人员保持警惕。<link=" All Personnel Stay Alert ">
~~~

### 4.7 GRU-P 介入行动

<a id="GOI_GRU_P_INTERVENTION"></a>

事件 ID：GOI_GRU_P_INTERVENTION
类型：目标

响应等级：L3（要求 D-LRC FinalLevel ≥ L3）。

#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | GRU-P 介入行动 |
| Category | PENDING DESIGN |
| 来源 | Goi |
| RequiredResponseLevel | L3 |
| RequiredCrisisTags（AND） | [] |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | PENDING DESIGN |
| PopulationProfiles.TargetPersonnel | E=2, D=3, C=4, B=4, A=5 |
| PopulationProfiles 其余字段 | E/D/C/B/A 的 MinimumPersonnel / AllowDownscale / CompositionProfileId / LoadoutProfileId 均 PENDING DESIGN（§0.9） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| EVENT_DERIVED | 本实例随机合同关系/选定回收物/已启动次数（每局最多3次）；需要 round-scoped history 门禁，不能依赖截断的 recent history 保证全局次数。 |

**备选资格条件：** None；Foundation Support / Chaos Support 是实例关系模板，不把 来源 从 Goi 改成随机枚举。

**ProductionReady：NO** — Priority/Weight 未定；Minimum/AllowDownscale 与 配置 接线未定；Tutorial 回合结束/身份契约 Pending。

**实现切片：** Slice 0: Spawn/合同关系；Slice 1: 物品回收/交接；Slice 2: 次数门禁与结果。

#### 原卡广播

~~~text
<color=red>外部威胁警报。</color><link=" External Threat Alarm "><split>G R U P 单位已进入设施。<link=" G R U P Unit HasEntered "><split>所有人员保持警惕。<link=" All Personnel Stay Alert ">
~~~

### 4.8 猩红之子仪式

<a id="GOI_SCARLET_KING_RITUAL"></a>

事件 ID：GOI_SCARLET_KING_RITUAL
类型：System/目标

响应等级：L4（要求 D-LRC FinalLevel ≥ L4）。

#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | 猩红之子仪式 |
| Category | PENDING DESIGN |
| 来源 | Goi |
| RequiredResponseLevel | L4 |
| RequiredCrisisTags（AND） | PENDING CONDITION MODEL |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | true |
| PopulationProfiles.TargetPersonnel | E=3, D=4, C=5, B=6, A=7 |
| PopulationProfiles 其余字段 | E/D/C/B/A 的 MinimumPersonnel / AllowDownscale / CompositionProfileId / LoadoutProfileId 均 PENDING DESIGN（§0.9） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| EVENT_DERIVED | 本实例容器、ritual state 与目标标记。 |
| IMPLEMENTED | Room 对象可读取；HCZ_106 存在/安全性为 execution precondition。 |

**备选资格条件：** PENDING CONDITION MODEL: AnyOf(CON, GOI)。SCP Neutral/Friendly 分支仍 PENDING DESIGN。

**ProductionReady：NO** — Priority/Weight 未定；Minimum/AllowDownscale 与 配置 接线未定；条件模型 Pending；Tutorial 回合结束/身份契约 Pending。

**实现切片：** Slice 0: Spawn/Relation；Slice 1: 仪式物与计时；Slice 2: 结果/节点事实发布。

#### 原卡广播

~~~text
<color=red>所有人员注意，设施进入全面警戒状态。</color><link=" Attention All Personnel . Facility Is in Full Alert "><split><color=red>猩红之子教会</color>已进入设施。<link=" Red King Group HasEntered "><split>检测到异常活动，立即阻止该组织。<link=" Anomaly Activity Detected . All Personnel Stop the Red King Group ">
~~~

### 4.9 蛇之手救援行动

<a id="GOI_SERPENTS_HAND_RESCUE"></a>

事件 ID：GOI_SERPENTS_HAND_RESCUE
类型：目标/System

响应等级：L3（要求 D-LRC FinalLevel ≥ L3）。

#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | 蛇之手救援行动 |
| Category | PENDING DESIGN |
| 来源 | Goi |
| RequiredResponseLevel | L3 |
| RequiredCrisisTags（AND） | [] |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | PENDING DESIGN |
| PopulationProfiles.TargetPersonnel | E=2, D=3, C=4, B=5, A=6 |
| PopulationProfiles 其余字段 | E/D/C/B/A 的 MinimumPersonnel / AllowDownscale / CompositionProfileId / LoadoutProfileId 均 PENDING DESIGN（§0.9） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| IMPLEMENTED | 当前快照 live SCP count。 |
| PENDING_PROVIDER | 可回收 SCP 物品的目标分类/数量事实；单有 ItemType 不代表符合回收设计。 |
| EVENT_DERIVED | 本实例选择目标与临时传送点。 |

**备选资格条件：** PENDING CONDITION MODEL: AnyOf(live SCP >= 1, recoverable SCP items >= 2)。

**ProductionReady：NO** — Priority/Weight 未定；Minimum/AllowDownscale 与 配置 接线未定；条件模型 Pending；必要 Provider 待定；Tutorial 回合结束/身份契约 Pending。

**实现切片：** Slice 0: Spawn/目标关系；Slice 1: 物品或SCP救援；Slice 2: 临时传送/撤离。

#### 原卡广播

~~~text
<color=#7B68EE>蛇之手单位</color>已进入设施。<link=" Attention All Personnel . Serpents Hand HasEntered "><split>所有人员保持警惕。<link=" All Personnel Stay Alert ">
~~~

### 4.10 GOC 生物样本回收

<a id="GOI_GOC_BIO_RECOVERY"></a>

事件 ID：GOI_GOC_BIO_RECOVERY
类型：目标

响应等级：L4（要求 D-LRC FinalLevel ≥ L4）。

#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | GOC 生物样本回收 |
| Category | PENDING DESIGN |
| 来源 | Goi |
| RequiredResponseLevel | L4 |
| RequiredCrisisTags（AND） | [BIO] |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | PENDING DESIGN |
| PopulationProfiles.TargetPersonnel | E=2, D=3, C=4, B=5, A=6 |
| PopulationProfiles 其余字段 | E/D/C/B/A 的 MinimumPersonnel / AllowDownscale / CompositionProfileId / LoadoutProfileId 均 PENDING DESIGN（§0.9） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| IMPLEMENTED | 当前快照 049/049-2 与 M07 WorldEffect tags。 |
| PENDING_PROVIDER | “大量049-2”阈值（PENDING DESIGN）。 |
| EVENT_DERIVED | 本实例 样板。 |

**备选资格条件：** PENDING CONDITION MODEL: BIO AND AnyOf(049 alive, 049-2 count 达到待定阈值)。

**ProductionReady：NO** — Priority/Weight 未定；Minimum/AllowDownscale 与 配置 接线未定；条件模型 Pending；必要 Provider 待定；Tutorial 回合结束/身份契约 Pending。

**实现切片：** Slice 0: Spawn/Relation；Slice 1: 样板/护送；Slice 2: 环境污染接口/结果。

环境污染接口：按 §2.3.2 / 事件包运行时契约 查询 typed WorldEffect tags，净化用公开 Cleanse contract。角色数量与环境污染分开；保持本卡目标，不自动增加净化胜利条件。

#### 原卡广播

~~~text
<color=#990033>全球超自然联盟生物回收单位</color>已进入设施。<link=" Attention All Personnel . The G O C Unit HasEntered "><split>检测到生物危害。<link=" Biological Hazard Detected "><split>所有人员保持警惕。<link=" All Personnel Stay Alert ">
~~~

### 4.11 UIU 生物混合体突袭

<a id="CHAIN_UIU_BIOHYBRID_RAID"></a>

事件 ID：CHAIN_UIU_BIOHYBRID_RAID
类型：Chain

响应等级：L4（要求 D-LRC FinalLevel ≥ L4）。

#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | UIU 生物混合体突袭 |
| Category | PENDING DESIGN |
| 来源 | Goi |
| RequiredResponseLevel | PENDING CONDITION MODEL（L4 与 OR 分支冲突） |
| RequiredCrisisTags（AND） | PENDING CONDITION MODEL |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | true |
| PopulationProfiles.TargetPersonnel | E=2, D=3, C=4, B=5, A=6 |
| PopulationProfiles 其余字段 | E/D/C/B/A 的 MinimumPersonnel / AllowDownscale / CompositionProfileId / LoadoutProfileId 均 PENDING DESIGN（§0.9） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| IMPLEMENTED | BIO 与角色快照、WorldEffect tags。 |
| EVENT_DERIVED | 前置 UIU 终端最后阶段发现的 hybrid target（先发布再 Candidate）、本实例终端/样板/049-2 标记；chain fact consumer 未实现。 |

**备选资格条件：** PENDING CONDITION MODEL: AnyOf(BIO AND L4, prior terminal discovers hybrid)。第二路径是否仍强制 L4 需设计决定，不能暗中增加全局门槛。

**ProductionReady：NO** — Priority/Weight 未定；Minimum/AllowDownscale 与 配置 接线未定；条件模型 Pending；Tutorial 回合结束/身份契约 Pending。

**实现切片：** Slice 0: Spawn/Relation；Slice 1: 终端/样板/混合体阶段；Slice 2: Chain handoff。

环境污染接口：按 §2.3.2 / 事件包运行时契约 查询 typed WorldEffect tags，净化用公开 Cleanse contract。角色数量与环境污染分开；保持本卡目标，不自动增加净化胜利条件。

#### 原卡广播

~~~text
<color=#FF7F50>联邦调查局特异事故处</color>已进入设施。<link=" Attention All Personnel . The F B I Anomaly Unit HasEntered "><split>检测到生物危害。<link=" Biological Hazard Detected "><split>立即报告异常位置。<link=" Immediately Report Anomaly Location ">
~~~

### 5.1 NU-7“落锤” CBRN 代号作战小组

<a id="FOUNDATION_NU7_CBRN"></a>

事件 ID：FOUNDATION_NU7_CBRN
类型：SpawnOnly/目标

响应等级：L4（要求 D-LRC FinalLevel ≥ L4）。

#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | NU-7“落锤” CBRN 代号作战小组 |
| Category | Support |
| 来源 | PENDING DESIGN |
| RequiredResponseLevel | L4 |
| RequiredCrisisTags（AND） | PENDING CONDITION MODEL |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | PENDING DESIGN |
| PopulationProfiles.TargetPersonnel | E=2, D=3, C=4, B=5, A=6 |
| PopulationProfiles 其余字段 | E/D/C/B/A 的 MinimumPersonnel / AllowDownscale / CompositionProfileId / LoadoutProfileId 均 PENDING DESIGN（§0.9） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| IMPLEMENTED | 049/049-2 snapshot 与 M07 WorldEffect tags。 |
| PENDING_PROVIDER | CBRN role-count threshold（数值 PENDING DESIGN）。 |
| EVENT_DERIVED | 本实例 CBRNProtocol/目标；不是当前 M07 同名技能。 |

**备选资格条件：** PENDING CONDITION MODEL: AnyOf(CON AND BIO, role count 达到 CBRN threshold)。普通 Foundation 与 ProfessionalCrisisResponse 路径需分别决定，不能将列表强制设为 [CON,BIO]。

**ProductionReady：NO** — Priority/Weight 未定；Minimum/AllowDownscale 与 配置 接线未定；条件模型 Pending；必要 Provider 待定。

**实现切片：** Slice 0: Spawn/代号/Loadout；Slice 1: CBRN角色目标；Slice 2: 环境污染/Cleanse 边界。

环境污染接口：按 §2.3.2 / 事件包运行时契约 查询 typed WorldEffect tags，净化用公开 Cleanse contract。角色数量与环境污染分开；保持本卡目标，不自动增加净化胜利条件。

#### 原卡广播

~~~text
注意。<link=" Attention "><split>机动特遣队 <color=#70C3FF>NU-7“落锤”</color> <color=#FFFF00>CBRN 排·ECHO 作战小组</color> 已进入设施。<link=" MtfUnit NU 7 C B R N Team Designated NATO_E HasEntered "><split><link=" AllRemaining ">建议所有幸存人员继续执行标准疏散方案，直至 NU-7 CBRN ECHO 小组抵达您所处的位置。<split>NU-7 CBRN ECHO 小组将报告 SCP 收容与生物危害状态。<link=" Report SCP And Biological Hazard Status ">
~~~

### 5.2 Alpha-1“红右手”指挥安全行动

<a id="FOUNDATION_ALPHA1_COMMAND"></a>

事件 ID：FOUNDATION_ALPHA1_COMMAND
类型：目标

响应等级：L4（要求 D-LRC FinalLevel ≥ L4）。

#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | Alpha-1“红右手”指挥安全行动 |
| Category | Support |
| 来源 | Foundation |
| RequiredResponseLevel | L4 |
| RequiredCrisisTags（AND） | PENDING CONDITION MODEL |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | true |
| PopulationProfiles.TargetPersonnel | E=1, D=2, C=3, B=4, A=5 |
| PopulationProfiles 其余字段 | E/D/C/B/A 的 MinimumPersonnel / AllowDownscale / CompositionProfileId / LoadoutProfileId 均 PENDING DESIGN（§0.9） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| IMPLEMENTED | GOI、RoundSnapshot.WarheadUnlocked。 |
| PENDING_PROVIDER | Foundation command chain needs restoration / 可授权目标。 |
| EVENT_DERIVED | 本实例控制区与进度。 |

**备选资格条件：** PENDING CONDITION MODEL: AnyOf(GOI, WarheadUnlocked, command chain needs restoration)。

**ProductionReady：NO** — Priority/Weight 未定；Minimum/AllowDownscale 与 配置 接线未定；条件模型 Pending；必要 Provider 待定。

**实现切片：** Slice 0: Spawn/指挥关系；Slice 1: 核弹占领/指挥目标；Slice 2: 结果。

#### 原卡广播

~~~text
机动特遣队 <color=#003DCA>Alpha-1“红右手”</color> 已进入设施。<link=" MtfUnit Alpha 1 HasEntered "><split>所有存活单位立即向 MTF 团队报告。<link=" All Personnel Report to MtfUnit "><split>阻止未经授权的核弹启动。<link=" Stop Unauthorized Warhead Activation ">
~~~

### 5.3 Beta-7“疯帽商”生物危机响应

<a id="FOUNDATION_BETA7_BIO"></a>

事件 ID：FOUNDATION_BETA7_BIO
类型：目标

响应等级：L3（要求 D-LRC FinalLevel ≥ L3）。

#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | Beta-7“疯帽商”生物危机响应 |
| Category | Support |
| 来源 | PENDING DESIGN |
| RequiredResponseLevel | L3 |
| RequiredCrisisTags（AND） | PENDING DESIGN |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | PENDING DESIGN |
| PopulationProfiles.TargetPersonnel | E=2, D=3, C=4, B=5, A=6 |
| PopulationProfiles 其余字段 | E/D/C/B/A 的 MinimumPersonnel / AllowDownscale / CompositionProfileId / LoadoutProfileId 均 PENDING DESIGN（§0.9） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| IMPLEMENTED | snapshot 049-2 count >= 6、049 alive 与 M07 WorldEffect tags。 |
| EVENT_DERIVED | 本实例目标计数。角色数量门槛虽可读取，当前 EventDefinition 无该 Fact predicate。 |

**备选资格条件：** None（原门槛为049-2>=6）。PENDING DESIGN：采用 Foundation 普通响应，还是 ProfessionalCrisisResponse 并正式决定 BIO 强制门槛；不能擅自加 BIO。

**ProductionReady：NO** — Priority/Weight 未定；Minimum/AllowDownscale 与 配置 接线未定。

**实现切片：** Slice 0: Spawn/Loadout；Slice 1: 049/049-2角色目标；Slice 2: WorldEffect查询/Cleanse边界。

环境污染接口：按 §2.3.2 / 事件包运行时契约 查询 typed WorldEffect tags，净化用公开 Cleanse contract。角色数量与环境污染分开；保持本卡目标，不自动增加净化胜利条件。

#### 原卡广播

~~~text
机动特遣队 <color=#FFFF00>Beta-7“疯帽商”</color> 已进入设施。<link=" MtfUnit Beta 7 HasEntered "><split>检测到生物危害。收容程序启动。<link=" Biological Hazard Detected . Containment Procedure Initiated "><split><link=" AllRemaining ">建议所有幸存人员继续执行标准疏散方案，直至 Beta-7 小队抵达您所处的位置。
~~~

### 5.4 ETA-10“非礼勿视”视觉危机响应

<a id="FOUNDATION_ETA10_VISUAL"></a>

事件 ID：FOUNDATION_ETA10_VISUAL
类型：目标

响应等级：L3（要求 D-LRC FinalLevel ≥ L3）。

#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | ETA-10“非礼勿视”视觉危机响应 |
| Category | Support |
| 来源 | PENDING DESIGN |
| RequiredResponseLevel | L3 |
| RequiredCrisisTags（AND） | PENDING DESIGN |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | PENDING DESIGN |
| PopulationProfiles.TargetPersonnel | E=1, D=2, C=3, B=4, A=5 |
| PopulationProfiles 其余字段 | E/D/C/B/A 的 MinimumPersonnel / AllowDownscale / CompositionProfileId / LoadoutProfileId 均 PENDING DESIGN（§0.9） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| IMPLEMENTED | 当前快照 096/173 alive。 |
| EVENT_DERIVED | 本实例目标与协作标记；SCP-1344 物品不是新的危机类别。 |

**备选资格条件：** PENDING CONDITION MODEL: AnyOf(096 alive, 173 alive)。PENDING DESIGN：普通 Foundation 或专业响应；不存在 Visual CrisisTag，不能自造或替换为 CON。

**ProductionReady：NO** — Priority/Weight 未定；Minimum/AllowDownscale 与 配置 接线未定；条件模型 Pending。

**实现切片：** Slice 0: Spawn/1344 Loadout；Slice 1: 视觉目标/结果。

#### 原卡广播

~~~text
机动特遣队 <color=#0096FF>ETA-10“非礼勿视”</color> 已进入设施。<link=" MtfUnit Eta 10 HasEntered "><split><link=" AllRemaining ">建议所有幸存人员继续执行标准疏散方案，直至 ETA-10 小队抵达您所处的位置。<split>禁止直视 SCP-096。<link=" Do Not Look At SCP 0 9 6 ">
~~~

### 5.5 Alpha-4“Pony Express”异常物运输回收

<a id="FOUNDATION_ALPHA4_COURIER"></a>

事件 ID：FOUNDATION_ALPHA4_COURIER
类型：目标

响应等级：L2（要求 D-LRC FinalLevel ≥ L2）。
项目改编：Site-02 的运输回收适配。


#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | Alpha-4“Pony Express”异常物运输回收 |
| Category | Support |
| 来源 | Foundation |
| RequiredResponseLevel | L2 |
| RequiredCrisisTags（AND） | PENDING CONDITION MODEL |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | PENDING DESIGN |
| PopulationProfiles.TargetPersonnel | E=2, D=3, C=4, B=5, A=6 |
| PopulationProfiles 其余字段 | E/D/C/B/A 的 MinimumPersonnel / AllowDownscale / CompositionProfileId / LoadoutProfileId 均 PENDING DESIGN（§0.9） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| PENDING_PROVIDER | 已存在的指定异常物/资料包及运送权限。 |
| EVENT_DERIVED | 明确前置事件生成的包可成为目标；本实例交接/携带状态与 round-once 记录。 |

**备选资格条件：** PENDING CONDITION MODEL: AnyOf(CON, GOI) AND target exists；同回合最多一次的 M05 fact gate 未接入。

**ProductionReady：NO** — Priority/Weight 未定；Minimum/AllowDownscale 与 配置 接线未定；条件模型 Pending；必要 Provider 待定。

**实现切片：** Slice 0: Spawn/Loadout；Slice 1: 回收/交接；Slice 2: 逃脱与次数门禁。

#### 原卡广播

~~~text
机动特遣队 <color=#EE9A00>Alpha-4“Pony Express”</color> 已进入设施。<link=" MtfUnit Alpha 4 HasEntered "><split><link=" AllRemaining ">建议所有幸存人员继续执行标准疏散方案，直至 Alpha-4 小队抵达您所处的位置。<split>报告 SCP 收容状态。<link=" Report SCP Status ">
~~~

### 5.6 Delta-5“前线奔跑者”深度掩护回收

<a id="FOUNDATION_DELTA5_SWEEP"></a>

事件 ID：FOUNDATION_DELTA5_SWEEP
类型：目标

响应等级：L3（要求 D-LRC FinalLevel ≥ L3）。

#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | Delta-5“前线奔跑者”深度掩护回收 |
| Category | Support |
| 来源 | Foundation |
| RequiredResponseLevel | L3 |
| RequiredCrisisTags（AND） | [GOI] |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | PENDING DESIGN |
| PopulationProfiles.TargetPersonnel | E=1, D=2, C=3, B=4, A=4 |
| PopulationProfiles 其余字段 | E/D/C/B/A 的 MinimumPersonnel / AllowDownscale / CompositionProfileId / LoadoutProfileId 均 PENDING DESIGN（§0.9） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| PENDING_PROVIDER | hostile GOI object / transport ownership。 |
| EVENT_DERIVED | 前置事件的具体物品可供本实例引用；本实例掩护标记与交接状态。 |

**备选资格条件：** None；不能仅凭 GOI 角色/物品名推出被授权目标。

**ProductionReady：NO** — Priority/Weight 未定；Minimum/AllowDownscale 与 配置 接线未定；必要 Provider 待定。

**实现切片：** Slice 0: Spawn/掩护关系；Slice 1: 物品回收/交接；Slice 2: 结果。

#### 原卡广播

~~~text
机动特遣队 <color=#FFA07A>Delta-5“前线奔跑者”</color> 已进入设施。<link=" MtfUnit Delta 5 HasEntered "><split>检测到严重收容失效。<link=" Serious Containment Breach Detected "><split>所有人员远离设施出口。<link=" All Personnel Avoid Facility Exit ">
~~~

### 5.7 Gamma-5“红鲱鱼”AP-5 信息行动

<a id="FOUNDATION_GAMMA5_AP5"></a>

事件 ID：FOUNDATION_GAMMA5_AP5
类型：System/目标

响应等级：L3（要求 D-LRC FinalLevel ≥ L3）。

#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | Gamma-5“红鲱鱼”AP-5 信息行动 |
| Category | PENDING DESIGN |
| 来源 | Foundation |
| RequiredResponseLevel | L3 |
| RequiredCrisisTags（AND） | PENDING CONDITION MODEL |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | true |
| PopulationProfiles.TargetPersonnel | E=1, D=2, C=3, B=4, A=5 |
| PopulationProfiles 其余字段 | E/D/C/B/A 的 MinimumPersonnel / AllowDownscale / CompositionProfileId / LoadoutProfileId 均 PENDING DESIGN（§0.9） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| IMPLEMENTED | snapshot 敌对人员原始数量。 |
| PENDING_PROVIDER | “人数较多”阈值与 hostile faction 口径。 |
| EVENT_DERIVED | 本实例真假目标/每局最多一次记录。 |

**备选资格条件：** PENDING CONDITION MODEL: AnyOf(GOI, hostile count 达到待定门槛)。

**ProductionReady：NO** — Priority/Weight 未定；Minimum/AllowDownscale 与 配置 接线未定；条件模型 Pending；必要 Provider 待定。

**实现切片：** Slice 0: Spawn/Relation；Slice 1: AP-5信息与目标；Slice 2: 次数门禁/结果。

#### 原卡广播

~~~text
机动特遣队 <color=#8B4C39>Gamma-5“红鲱鱼”</color> 已进入设施。<link=" MtfUnit Gamma 5 HasEntered "><split>A P 5 协议已启动。<link=" A P 5 Protocol Initiated "><split>所有人员远离设施出口。<link=" All Personnel Avoid Facility Exit ">
~~~

### 5.8 基金会快速反应部队

<a id="FOUNDATION_QRT"></a>

事件 ID：FOUNDATION_QRT
类型：SpawnOnly

响应等级：L2（要求 D-LRC FinalLevel ≥ L2）。

#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | 基金会快速反应部队 |
| Category | Support |
| 来源 | Foundation |
| RequiredResponseLevel | L2 |
| RequiredCrisisTags（AND） | PENDING DESIGN |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | PENDING DESIGN |
| PopulationProfiles.TargetPersonnel | E=2, D=3, C=4, B=5, A=6 |
| PopulationProfiles 其余字段 | E/D/C/B/A 的 MinimumPersonnel / AllowDownscale / CompositionProfileId / LoadoutProfileId 均 PENDING DESIGN（§0.9） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| IMPLEMENTED | D-LRC FinalLevel/EventResponseLevel 与 Active Crisis Tags 分别可读取。 |
| PENDING_PROVIDER | Head of Foundation 授权/自动资格组合；不能从 keycard 自行推断指挥权限。 |

**备选资格条件：** PENDING DESIGN：自动路径具体 Tags 与组合；Manual 触发 单独定义，不是普通 auto eligibility，也不默认 bypass L2/成本。

**ProductionReady：NO** — Priority/Weight 未定；Minimum/AllowDownscale 与 配置 接线未定；必要 Provider 待定。

**实现切片：** Slice 0: Spawn/Loadout/Relation；Slice 1: Manual/auto入口契约验证。

#### 原卡广播

~~~text
<color=#40E0D0>快速反应部队警报。</color><link=" jam_040_2 Attention All Personnel . Foundation Backup Unit HasEntered "><split>后备小队正在赶来。<link=" Foundation Backup Unit Is On The Way "><split>所有单位保持警惕。<link=" All Personnel Stay Alert ">
~~~

### 5.9 Alpha-9“最后的希望”人形异常协同

<a id="FOUNDATION_ALPHA9_SURFACE"></a>

事件 ID：FOUNDATION_ALPHA9_SURFACE
类型：目标

响应等级：L4（要求 D-LRC FinalLevel ≥ L4）。

#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | Alpha-9“最后的希望”人形异常协同 |
| Category | Support |
| 来源 | Foundation |
| RequiredResponseLevel | L4 |
| RequiredCrisisTags（AND） | PENDING CONDITION MODEL |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | PENDING DESIGN |
| PopulationProfiles.TargetPersonnel | E=2, D=3, C=4, B=4, A=5 |
| PopulationProfiles 其余字段 | E/D/C/B/A 的 MinimumPersonnel / AllowDownscale / CompositionProfileId / LoadoutProfileId 均 PENDING DESIGN（§0.9） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| PENDING_PROVIDER | approved cooperative humanoid anomaly / authorization。 |
| IMPLEMENTED | Warhead.IsLocked 可读取，原生 Scientist/M07身份不可冒充已批准目标。 |
| EVENT_DERIVED | 本实例协作标记/护送；已有玩家需 handoff。 |

**备选资格条件：** PENDING CONDITION MODEL: AnyOf(CON, GOI) AND approved target exists。

**ProductionReady：NO** — Priority/Weight 未定；Minimum/AllowDownscale 与 配置 接线未定；条件模型 Pending；必要 Provider 待定；Tutorial 回合结束/身份契约 Pending。

**实现切片：** Slice 0: Spawn/协作关系；Slice 1: handoff/护送；Slice 2: 结果。

#### 原卡广播

~~~text
机动特遣队 <color=#082E54>Alpha-9“最后的希望”</color> 已进入设施。<link=" MtfUnit Alpha 9 HasEntered "><split><link=" AllRemaining ">建议所有幸存人员继续执行标准疏散方案，直至 Alpha-9 小队抵达您所处的位置。<split>报告 SCP 收容状态。<link=" Report SCP Status ">
~~~

### 5.10 Tau-5“轮回”复生行动

<a id="FOUNDATION_TAU5_RECURSION"></a>

事件 ID：FOUNDATION_TAU5_RECURSION
类型：目标/System

响应等级：L5（要求 D-LRC FinalLevel ≥ L5）。

#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | Tau-5“轮回”复生行动 |
| Category | Support |
| 来源 | ProfessionalCrisisResponse |
| RequiredResponseLevel | L5 |
| RequiredCrisisTags（AND） | PENDING CONDITION MODEL |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | true |
| PopulationProfiles.TargetPersonnel | E=2, D=3, C=4, B=4, A=5 |
| PopulationProfiles 其余字段 | E/D/C/B/A 的 MinimumPersonnel / AllowDownscale / CompositionProfileId / LoadoutProfileId 均 PENDING DESIGN（§0.9） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| EVENT_DERIVED | 前置事件的 thaumaturgic nodes 可作为明确目标；本实例复生次数/WaveIndex。 |
| PENDING_PROVIDER | 其他奇术/灵能节点；Director allows resurrection 的授权事实/模型（现无该字段）。 |

**备选资格条件：** PENDING CONDITION MODEL: AnyOf(SYS, CON) AND node exists AND resurrection allowed。

**ProductionReady：NO** — Priority/Weight 未定；Minimum/AllowDownscale 与 配置 接线未定；条件模型 Pending；必要 Provider 待定。

**实现切片：** Slice 0: Spawn/Loadout；Slice 1: 节点目标；Slice 2: 限定续命与结果。

#### 原卡广播

~~~text
<color=red>紧急响应。</color><link=" Emergency "><split>机动特遣队 <color=#8B1A1A>Tau-5“轮回”</color> 已进入设施。<link=" Emergency MtfUnit Tau 5 HasEntered "><split>收容程序启动。<link=" Containment Procedure Initiated ">
~~~

### 5.11 Epsilon-11 常规清扫

<a id="FOUNDATION_E11_SWEEP"></a>

事件 ID：FOUNDATION_E11_SWEEP
类型：SpawnOnly/目标

响应等级：L2（要求 D-LRC FinalLevel ≥ L2）。

#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | Epsilon-11 常规清扫 |
| Category | Support |
| 来源 | Foundation |
| RequiredResponseLevel | L2 |
| RequiredCrisisTags（AND） | PENDING CONDITION MODEL |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | PENDING DESIGN |
| PopulationProfiles.TargetPersonnel | E=2, D=3, C=4, B=5, A=6 |
| PopulationProfiles 其余字段 | E/D/C/B/A 的 MinimumPersonnel / AllowDownscale / CompositionProfileId / LoadoutProfileId 均 PENDING DESIGN（§0.9） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| IMPLEMENTED | M05 ordinary Foundation source arbitration、CON assessment。 |
| EVENT_DERIVED | 若选择可选 目标，本实例目标。 |

**备选资格条件：** PENDING CONDITION MODEL：CON OR Director ordinary Foundation response；普通无 Tags 路径可用，但是否另有 crisis 分支需冻结，不能直接只注册 [CON]。

**ProductionReady：NO** — Priority/Weight 未定；Minimum/AllowDownscale 与 配置 接线未定；条件模型 Pending。

**实现切片：** Slice 0: 基础 Spawn/Loadout/Relation；Slice 1: 可选清扫目标。

#### 原卡广播

~~~text
机动特遣队 <color=#70C3FF>Epsilon-11</color> 已进入设施。<link=" MtfUnit Epsilon 11 HasEntered "><split><link=" AllRemaining ">建议所有幸存人员继续执行标准疏散方案，直至 Epsilon-11 小队抵达您所处的位置。<split>报告 SCP 收容状态。<link=" Report SCP Status ">
~~~

### 5.12 Zeta-9“鼹鼠”地下渗透

<a id="FOUNDATION_ZETA9_MOLE_RATS"></a>

事件 ID：FOUNDATION_ZETA9_MOLE_RATS
类型：目标/System

响应等级：L3（要求 D-LRC FinalLevel ≥ L3）。

#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | Zeta-9“鼹鼠”地下渗透 |
| Category | Support |
| 来源 | PENDING DESIGN |
| RequiredResponseLevel | L3 |
| RequiredCrisisTags（AND） | PENDING CONDITION MODEL |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | true |
| PopulationProfiles.TargetPersonnel | E=1, D=2, C=3, B=4, A=5 |
| PopulationProfiles 其余字段 | E/D/C/B/A 的 MinimumPersonnel / AllowDownscale / CompositionProfileId / LoadoutProfileId 均 PENDING DESIGN（§0.9） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| IMPLEMENTED | Room/HCZ 是否存在可读取。 |
| PENDING_PROVIDER | “HCZ危机”指的资格事实（HCZ 不是 CrisisTag）。 |
| EVENT_DERIVED | 本实例路线与传送点。 |

**备选资格条件：** PENDING CONDITION MODEL：原文 HCZ OR SYS；需先定义 HCZ 事实，不能猜成 CON。

**ProductionReady：NO** — Priority/Weight 未定；Minimum/AllowDownscale 与 配置 接线未定；条件模型 Pending；必要 Provider 待定。

**实现切片：** Slice 0: Spawn/Loadout；Slice 1: 白名单路线/传送；Slice 2: 目标结果。

#### 原卡广播

~~~text
机动特遣队 <color=#B8860B>Zeta-9“鼹鼠”</color> 已进入设施。<link=" MtfUnit Zeta 9 HasEntered "><split><link=" AllRemaining ">建议所有幸存人员继续执行标准疏散方案，直至 Zeta-9 小队抵达您所处的位置。<split>检测到严重收容失效。<link=" Serious Containment Breach Detected ">
~~~

### 5.13 Psi-7“Home Improvement”异常建筑处理

<a id="FOUNDATION_PSI7_ENGINEERING"></a>

事件 ID：FOUNDATION_PSI7_ENGINEERING
类型：目标

响应等级：L3（要求 D-LRC FinalLevel ≥ L3）。

#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | Psi-7“Home Improvement”异常建筑处理 |
| Category | Support |
| 来源 | ProfessionalCrisisResponse |
| RequiredResponseLevel | L3 |
| RequiredCrisisTags（AND） | PENDING CONDITION MODEL |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | true |
| PopulationProfiles.TargetPersonnel | E=1, D=2, C=3, B=4, A=5 |
| PopulationProfiles 其余字段 | E/D/C/B/A 的 MinimumPersonnel / AllowDownscale / CompositionProfileId / LoadoutProfileId 均 PENDING DESIGN（§0.9） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| PENDING_PROVIDER | configured anomalous room group 的异常标记/有效性；配置存在不等于已有异常。 |
| EVENT_DERIVED | 本实例处理目标与房间机制。 |

**备选资格条件：** PENDING CONDITION MODEL: AnyOf(CON, SYS) AND anomalous room group accessible。

**ProductionReady：NO** — Priority/Weight 未定；Minimum/AllowDownscale 与 配置 接线未定；条件模型 Pending；必要 Provider 待定。

**实现切片：** Slice 0: Spawn/Loadout；Slice 1: 建筑目标；Slice 2: 门灯资源/结果。

#### 原卡广播

~~~text
机动特遣队 <color=#9370DB>Psi-7“Home Improvement”</color> 已进入设施。<link=" MtfUnit Psi 7 HasEntered "><split>设施系统故障已确认。<link=" Facility System Failure Detected "><split>收容程序启动。<link=" Containment Procedure Initiated ">
~~~

### 5.14 Sigma-9“Valkyries”空中支援标定

<a id="FOUNDATION_SIGMA9_RECON"></a>

事件 ID：FOUNDATION_SIGMA9_RECON
类型：目标

响应等级：L3（要求 D-LRC FinalLevel ≥ L3）。

#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | Sigma-9“Valkyries”空中支援标定 |
| Category | Support |
| 来源 | Foundation |
| RequiredResponseLevel | L3 |
| RequiredCrisisTags（AND） | PENDING CONDITION MODEL |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | false |
| PopulationProfiles.TargetPersonnel | E=1, D=2, C=3, B=4, A=4 |
| PopulationProfiles 其余字段 | E/D/C/B/A 的 MinimumPersonnel / AllowDownscale / CompositionProfileId / LoadoutProfileId 均 PENDING DESIGN（§0.9） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| PENDING_PROVIDER | hostile surface assembly / air anomaly marker；当前 surface combatant count 不能替代具名集结点。 |
| EVENT_DERIVED | 本实例标定区/支援回调。 |

**备选资格条件：** PENDING CONDITION MODEL: AnyOf(GOI, CON) AND AnyOf(hostile assembly, air anomaly marker)。

**ProductionReady：NO** — Priority/Weight 未定；Minimum/AllowDownscale 与 配置 接线未定；条件模型 Pending；必要 Provider 待定。

**实现切片：** Slice 0: Spawn/Loadout；Slice 1: 地表标定；Slice 2: 支援效果/结果。

#### 原卡广播

~~~text
机动特遣队 <color=#708090>Sigma-9“Valkyries”</color> 已进入设施。<link=" MtfUnit Sigma 9 HasEntered "><split><link=" AllRemaining ">建议所有幸存人员继续执行标准疏散方案，直至 Sigma-9 小队抵达您所处的位置。<split>报告设施状态。<link=" Report Facility Status ">
~~~

### 5.15 NU-7 步兵连设施夺回

<a id="FOUNDATION_NU7_INFANTRY_ASSAULT"></a>

事件 ID：FOUNDATION_NU7_INFANTRY_ASSAULT
类型：目标

响应等级：L4（要求 D-LRC FinalLevel ≥ L4）。
项目改编：NU-7 营级编制的步兵分支适配。


#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | NU-7 步兵连设施夺回 |
| Category | Support |
| 来源 | Foundation |
| RequiredResponseLevel | L4 |
| RequiredCrisisTags（AND） | [GOI] |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | PENDING DESIGN |
| PopulationProfiles.TargetPersonnel | E=2, D=3, C=4, B=5, A=6 |
| PopulationProfiles 其余字段 | E/D/C/B/A 的 MinimumPersonnel / AllowDownscale / CompositionProfileId / LoadoutProfileId 均 PENDING DESIGN（§0.9） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| PENDING_PROVIDER | 指定区域 armed hostile humans count / facility capture marker；snapshot 总人数不等于持械区域聚合。 |
| EVENT_DERIVED | 本实例占领区与进度。 |

**备选资格条件：** PENDING CONDITION MODEL: GOI AND AnyOf(area armed hostile >=4, facility capture marker)。

**ProductionReady：NO** — Priority/Weight 未定；Minimum/AllowDownscale 与 配置 接线未定；条件模型 Pending；必要 Provider 待定。

**实现切片：** Slice 0: Spawn/Loadout；Slice 1: 区域目标；Slice 2: 占领结果。

#### 原卡广播

~~~text
机动特遣队 <color=#70C3FF>NU-7“落锤”步兵分支</color> 已进入设施。<link=" MtfUnit Nu 7 HasEntered "><split>检测到严重收容失效。<link=" Serious Containment Breach Detected "><split><link=" AllRemaining ">建议所有幸存人员继续执行标准疏散方案，直至 NU-7 步兵分支抵达您所处的位置。
~~~

### 5.16 NU-7 战斗工兵响应

<a id="FOUNDATION_NU7_ENGINEER_RESPONSE"></a>

事件 ID：FOUNDATION_NU7_ENGINEER_RESPONSE
类型：目标

响应等级：L3（要求 D-LRC FinalLevel ≥ L3）。
项目改编：NU-7 战斗工兵排适配。


#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | NU-7 战斗工兵响应 |
| Category | Support |
| 来源 | ProfessionalCrisisResponse |
| RequiredResponseLevel | L3 |
| RequiredCrisisTags（AND） | PENDING CONDITION MODEL |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | PENDING DESIGN |
| PopulationProfiles.TargetPersonnel | E=1, D=2, C=3, B=4, A=5 |
| PopulationProfiles 其余字段 | E/D/C/B/A 的 MinimumPersonnel / AllowDownscale / CompositionProfileId / LoadoutProfileId 均 PENDING DESIGN（§0.9） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| IMPLEMENTED | Door/Generator 原始对象可读取。 |
| PENDING_PROVIDER | marked damaged/blocked facility node 语义与来源。 |
| EVENT_DERIVED | 本实例工程目标/进度。 |

**备选资格条件：** PENDING CONDITION MODEL: AnyOf(SYS, CON) AND marked node exists。

**ProductionReady：NO** — Priority/Weight 未定；Minimum/AllowDownscale 与 配置 接线未定；条件模型 Pending；必要 Provider 待定。

**实现切片：** Slice 0: Spawn/Loadout；Slice 1: 工程交互；Slice 2: 资源恢复/结果。

#### 原卡广播

~~~text
机动特遣队 <color=#70C3FF>NU-7“落锤”战斗工兵排</color> 已进入设施。<link=" MtfUnit Nu 7 HasEntered "><split>设施系统故障已确认。<link=" Facility System Failure Detected "><split>修复程序启动。<link=" Repair Procedure Initiated ">
~~~

### 5.17 NU-7 核武器安全分支

<a id="FOUNDATION_NU7_NWS_SECURITY"></a>

事件 ID：FOUNDATION_NU7_NWS_SECURITY
类型：目标

响应等级：L4（要求 D-LRC FinalLevel ≥ L4）。
项目改编：NU-7 核武器专家组适配。


#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | NU-7 核武器安全分支 |
| Category | Support |
| 来源 | Foundation |
| RequiredResponseLevel | L4 |
| RequiredCrisisTags（AND） | PENDING CONDITION MODEL |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | true |
| PopulationProfiles.TargetPersonnel | E=1, D=2, C=3, B=4, A=5 |
| PopulationProfiles 其余字段 | E/D/C/B/A 的 MinimumPersonnel / AllowDownscale / CompositionProfileId / LoadoutProfileId 均 PENDING DESIGN（§0.9） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| IMPLEMENTED | RoundSnapshot.WarheadActive / 原始核弹对象。 |
| PENDING_PROVIDER | Ready 状态模型及 illegal control contest/operation authorization；Ready不是Unlocked。 |
| EVENT_DERIVED | 本实例控制区与允许操作员。 |

**备选资格条件：** PENDING CONDITION MODEL: AnyOf(Ready, Starting, GOI illegal control contest)，仍需全局 L4。

**ProductionReady：NO** — Priority/Weight 未定；Minimum/AllowDownscale 与 配置 接线未定；条件模型 Pending；必要 Provider 待定。

**实现切片：** Slice 0: Spawn/Loadout；Slice 1: 控制区/操作权限；Slice 2: WarheadAdapter/结果。

#### 原卡广播

~~~text
机动特遣队 <color=#70C3FF>NU-7“落锤”核武器安全分支</color> 已进入设施。<link=" MtfUnit Nu 7 HasEntered "><split>阻止未经授权的核弹启动。<link=" Stop Unauthorized Warhead Activation ">
~~~

### 5.18 Mu-4“Debuggers”电子异常响应

<a id="FOUNDATION_MU4_CYBER_RESPONSE"></a>

事件 ID：FOUNDATION_MU4_CYBER_RESPONSE
类型：目标

响应等级：L3（要求 D-LRC FinalLevel ≥ L3）。
项目改编：电子传输异常适配。


#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | Mu-4“Debuggers”电子异常响应 |
| Category | Support |
| 来源 | ProfessionalCrisisResponse |
| RequiredResponseLevel | L3 |
| RequiredCrisisTags（AND） | [SYS] |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | true |
| PopulationProfiles.TargetPersonnel | E=1, D=2, C=3, B=4, A=4 |
| PopulationProfiles 其余字段 | E/D/C/B/A 的 MinimumPersonnel / AllowDownscale / CompositionProfileId / LoadoutProfileId 均 PENDING DESIGN（§0.9） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| PENDING_PROVIDER | 两个 abnormal Intercom/Workstation/transmission node 的标记。 |
| EVENT_DERIVED | 本实例日志物与交互目标；启动后产物不能反向满足自身 Candidate。 |

**备选资格条件：** None；SYS门槛明确，额外节点 predicate 仍未接入。

**ProductionReady：NO** — Priority/Weight 未定；Minimum/AllowDownscale 与 配置 接线未定；必要 Provider 待定。

**实现切片：** Slice 0: Spawn/Loadout；Slice 1: 日志/节点交互；Slice 2: 结果。

#### 原卡广播

~~~text
机动特遣队 <color=#708090>Mu-4“Debuggers”</color> 已进入设施。<link=" MtfUnit Mu 4 HasEntered "><split>设施系统故障已确认。<link=" Facility System Failure Detected "><split>报告设施状态。<link=" Report Facility Status ">
~~~

### 5.19 Kappa-10“Skynet”网络异常处理

<a id="FOUNDATION_KAPPA10_CYBER_ANOMALY"></a>

事件 ID：FOUNDATION_KAPPA10_CYBER_ANOMALY
类型：目标/System

响应等级：L4（要求 D-LRC FinalLevel ≥ L4）。
项目改编：AIC/网络异常的插件系统。


#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | Kappa-10“Skynet”网络异常处理 |
| Category | Support |
| 来源 | ProfessionalCrisisResponse |
| RequiredResponseLevel | L4 |
| RequiredCrisisTags（AND） | [SYS] |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | true |
| PopulationProfiles.TargetPersonnel | E=1, D=2, C=3, B=4, A=4 |
| PopulationProfiles 其余字段 | E/D/C/B/A 的 MinimumPersonnel / AllowDownscale / CompositionProfileId / LoadoutProfileId 均 PENDING DESIGN（§0.9） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| PENDING_PROVIDER | AIC session / research network / anomalous session marker。 |
| EVENT_DERIVED | 本实例 AICSession 阶段与载体；不是实际网络接管事实。 |

**备选资格条件：** PENDING CONDITION MODEL: SYS AND AnyOf(AIC, research network, anomalous session marker)。

**ProductionReady：NO** — Priority/Weight 未定；Minimum/AllowDownscale 与 配置 接线未定；条件模型 Pending；必要 Provider 待定。

**实现切片：** Slice 0: Spawn/Loadout；Slice 1: 会话/载体目标；Slice 2: 阶段结果。

#### 原卡广播

~~~text
机动特遣队 <color=#708090>Kappa-10“Skynet”</color> 已进入设施。<link=" MtfUnit Kappa 10 HasEntered "><split>设施系统故障已确认。<link=" Facility System Failure Detected "><split>报告设施状态。<link=" Report Facility Status ">
~~~

### 5.20 Lambda-5“White Rabbits”现实稳定行动

<a id="FOUNDATION_LAMBDA5_REALITY_STABILIZATION"></a>

事件 ID：FOUNDATION_LAMBDA5_REALITY_STABILIZATION
类型：目标/System

响应等级：L4（要求 D-LRC FinalLevel ≥ L4）。
项目改编：现实稳定插件系统。


#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | Lambda-5“White Rabbits”现实稳定行动 |
| Category | Support |
| 来源 | ProfessionalCrisisResponse |
| RequiredResponseLevel | L4 |
| RequiredCrisisTags（AND） | PENDING CONDITION MODEL |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | true |
| PopulationProfiles.TargetPersonnel | E=2, D=3, C=4, B=4, A=5 |
| PopulationProfiles 其余字段 | E/D/C/B/A 的 MinimumPersonnel / AllowDownscale / CompositionProfileId / LoadoutProfileId 均 PENDING DESIGN（§0.9） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| PENDING_PROVIDER | reality instability nodes（两处、可达、有效期）。 |
| EVENT_DERIVED | 本实例白名单 RoomPair、交互物与稳定进度。 |

**备选资格条件：** PENDING CONDITION MODEL: AnyOf(SYS, CON) AND two reachable instability nodes。

**ProductionReady：NO** — Priority/Weight 未定；Minimum/AllowDownscale 与 配置 接线未定；条件模型 Pending；必要 Provider 待定。

**实现切片：** Slice 0: Spawn/Loadout；Slice 1: RoomPair/节点；Slice 2: 稳定结果。

#### 原卡广播

~~~text
机动特遣队 <color=#9370DB>Lambda-5“White Rabbits”</color> 已进入设施。<link=" MtfUnit Lambda 5 HasEntered "><split>检测到严重收容失效。<link=" Serious Containment Breach Detected "><split>收容程序启动。<link=" Containment Procedure Initiated ">
~~~

### 5.21 Theta-90“Angle Grinders”拓扑异常处理

<a id="FOUNDATION_THETA90_TOPOLOGY"></a>

事件 ID：FOUNDATION_THETA90_TOPOLOGY
类型：目标/System

响应等级：L4（要求 D-LRC FinalLevel ≥ L4）。
项目改编：异常拓扑插件系统。


#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | Theta-90“Angle Grinders”拓扑异常处理 |
| Category | Support |
| 来源 | ProfessionalCrisisResponse |
| RequiredResponseLevel | L4 |
| RequiredCrisisTags（AND） | [CON] |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | true |
| PopulationProfiles.TargetPersonnel | E=1, D=2, C=3, B=4, A=4 |
| PopulationProfiles 其余字段 | E/D/C/B/A 的 MinimumPersonnel / AllowDownscale / CompositionProfileId / LoadoutProfileId 均 PENDING DESIGN（§0.9） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| PENDING_PROVIDER | topology abnormal room group。 |
| EVENT_DERIVED | 本实例锚点与路线记录；不能通过门名字认定异常拓扑。 |

**备选资格条件：** None；CON门槛明确，异常房间组 predicate 未接入。

**ProductionReady：NO** — Priority/Weight 未定；Minimum/AllowDownscale 与 配置 接线未定；必要 Provider 待定。

**实现切片：** Slice 0: Spawn/Loadout；Slice 1: 锚点/路线；Slice 2: Topology 结果。

#### 原卡广播

~~~text
机动特遣队 <color=#9370DB>Theta-90“Angle Grinders”</color> 已进入设施。<link=" MtfUnit Theta 90 HasEntered "><split>检测到严重收容失效。<link=" Serious Containment Breach Detected "><split>报告设施状态。<link=" Report Facility Status ">
~~~

### 5.22 Iota-10“Damn Feds”证据管辖移交

<a id="FOUNDATION_IOTA10_JURISDICTION"></a>

事件 ID：FOUNDATION_IOTA10_JURISDICTION
类型：目标

响应等级：L3（要求 D-LRC FinalLevel ≥ L3）。
项目改编：卧底执法和证据移交适配。


#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | Iota-10“Damn Feds”证据管辖移交 |
| Category | PENDING DESIGN |
| 来源 | Foundation |
| RequiredResponseLevel | L3 |
| RequiredCrisisTags（AND） | [GOI] |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | PENDING DESIGN |
| PopulationProfiles.TargetPersonnel | E=1, D=2, C=3, B=4, A=4 |
| PopulationProfiles 其余字段 | E/D/C/B/A 的 MinimumPersonnel / AllowDownscale / CompositionProfileId / LoadoutProfileId 均 PENDING DESIGN（§0.9） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| PENDING_PROVIDER | jurisdiction handoff / hostile GOI evidence chain /授权交接人员。 |
| EVENT_DERIVED | 前置事件生成的 evidence package 可引用，本实例交接/日志。 |

**备选资格条件：** PENDING CONDITION MODEL: GOI AND AnyOf(evidence package, jurisdiction marker, hostile GOI evidence chain)。

**ProductionReady：NO** — Priority/Weight 未定；Minimum/AllowDownscale 与 配置 接线未定；条件模型 Pending；必要 Provider 待定。

**实现切片：** Slice 0: Spawn/授权关系；Slice 1: 证据交接；Slice 2: 结果。

#### 原卡广播

~~~text
机动特遣队 <color=#708090>Iota-10“Damn Feds”</color> 已进入设施。<link=" MtfUnit Iota 10 HasEntered "><split><link=" AllRemaining ">建议所有幸存人员继续执行标准疏散方案，直至 Iota-10 小队抵达您所处的位置。<split>报告设施状态。<link=" Report Facility Status ">
~~~

### 5.23 Omega-1“Law’s Left Hand”基金会伦理审查

<a id="FOUNDATION_OMEGA1_ETHICS_REVIEW"></a>

事件 ID：FOUNDATION_OMEGA1_ETHICS_REVIEW
类型：目标

响应等级：L4（要求 D-LRC FinalLevel ≥ L4）。
项目改编：基金会内部目标事件。


#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | Omega-1“Law’s Left Hand”基金会伦理审查 |
| Category | PENDING DESIGN |
| 来源 | PENDING DESIGN |
| RequiredResponseLevel | L4 |
| RequiredCrisisTags（AND） | [SEC] |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | PENDING DESIGN |
| PopulationProfiles.TargetPersonnel | E=1, D=2, C=3, B=4, A=5 |
| PopulationProfiles 其余字段 | E/D/C/B/A 的 MinimumPersonnel / AllowDownscale / CompositionProfileId / LoadoutProfileId 均 PENDING DESIGN（§0.9） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| PENDING_PROVIDER | authorized ethics review target / Director authorization；当前 EventDefinition/DirectorContext 无此授权字段。 |
| EVENT_DERIVED | 本实例授权确认与审查日志。 |

**备选资格条件：** None；来源=Foundation还是Internal、Category、Restrained能力与授权者为 PENDING DESIGN。

**ProductionReady：NO** — Priority/Weight 未定；Minimum/AllowDownscale 与 配置 接线未定；必要 Provider 待定。

**实现切片：** Slice 0: Spawn/审查关系；Slice 1: 授权/目标；Slice 2: 审查结果。

#### 原卡广播

~~~text
机动特遣队 <color=#8B1A1A>Omega-1“Law’s Left Hand”</color> 已进入设施。<link=" MtfUnit Omega 1 HasEntered "><split>所有单位保持警惕。<link=" All Personnel Stay Alert "><split>报告设施状态。<link=" Report Facility Status ">
~~~

### 5.24 Mu-13“Ghostbusters”无形异常追踪

<a id="FOUNDATION_MU13_INCORPOREAL"></a>

事件 ID：FOUNDATION_MU13_INCORPOREAL
类型：目标

响应等级：L4（要求 D-LRC FinalLevel ≥ L4）。
项目改编：无形异常插件系统。


#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | Mu-13“Ghostbusters”无形异常追踪 |
| Category | Support |
| 来源 | ProfessionalCrisisResponse |
| RequiredResponseLevel | L4 |
| RequiredCrisisTags（AND） | [CON] |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | PENDING DESIGN |
| PopulationProfiles.TargetPersonnel | E=2, D=3, C=4, B=4, A=5 |
| PopulationProfiles 其余字段 | E/D/C/B/A 的 MinimumPersonnel / AllowDownscale / CompositionProfileId / LoadoutProfileId 均 PENDING DESIGN（§0.9） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| PENDING_PROVIDER | incorporeal/adaptive target marker。 |
| EVENT_DERIVED | 明示前置实例 PhaseTarget 可引用，本实例锚点/暴露窗口；普通 Fade 不是无形目标事实。 |

**备选资格条件：** None；额外 target predicate 未接入。

**ProductionReady：NO** — Priority/Weight 未定；Minimum/AllowDownscale 与 配置 接线未定；必要 Provider 待定。

**实现切片：** Slice 0: Spawn/Loadout；Slice 1: PhaseTarget/锚点；Slice 2: 暴露与结果。

#### 原卡广播

~~~text
机动特遣队 <color=#708090>Mu-13“Ghostbusters”</color> 已进入设施。<link=" MtfUnit Mu 13 HasEntered "><split>检测到严重收容失效。<link=" Serious Containment Breach Detected "><split>收容程序启动。<link=" Containment Procedure Initiated ">
~~~

### 5.25 Beta-1“Cauterizers”反渗透行动

<a id="FOUNDATION_BETA1_COUNTERINFILTRATION"></a>

事件 ID：FOUNDATION_BETA1_COUNTERINFILTRATION
类型：目标

响应等级：L4（要求 D-LRC FinalLevel ≥ L4）。
项目改编：基金会内部反渗透适配。


#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | Beta-1“Cauterizers”反渗透行动 |
| Category | Support |
| 来源 | Foundation |
| RequiredResponseLevel | L4 |
| RequiredCrisisTags（AND） | PENDING CONDITION MODEL |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | PENDING DESIGN |
| PopulationProfiles.TargetPersonnel | E=1, D=2, C=3, B=4, A=4 |
| PopulationProfiles 其余字段 | E/D/C/B/A 的 MinimumPersonnel / AllowDownscale / CompositionProfileId / LoadoutProfileId 均 PENDING DESIGN（§0.9） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| PENDING_PROVIDER | confirmed infiltration / information leak /授权目标；不能从 M07 Chaos Infiltrator 身份直接推导已确认渗透。 |
| EVENT_DERIVED | 本实例证据/终端与核验成果。 |

**备选资格条件：** PENDING CONDITION MODEL: AnyOf(SEC, GOI) AND confirmed infiltration/leak。

**ProductionReady：NO** — Priority/Weight 未定；Minimum/AllowDownscale 与 配置 接线未定；条件模型 Pending；必要 Provider 待定。

**实现切片：** Slice 0: Spawn/授权关系；Slice 1: 证据/终端核验；Slice 2: 结果。

#### 原卡广播

~~~text
机动特遣队 <color=#8B4C39>Beta-1“Cauterizers”</color> 已进入设施。<link=" MtfUnit Beta 1 HasEntered "><split>所有单位保持警惕。<link=" All Personnel Stay Alert "><split>报告设施状态。<link=" Report Facility Status ">
~~~

### 6.1 ARI 远程门禁接管

<a id="SYSTEM_ARI_DOOR_OVERRIDE"></a>

事件 ID：SYSTEM_ARI_DOOR_OVERRIDE
类型：System

响应等级：L2（要求 D-LRC FinalLevel ≥ L2）。

#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | ARI 远程门禁接管 |
| Category | NonSupport |
| 来源 | Internal |
| RequiredResponseLevel | L2 |
| RequiredCrisisTags（AND） | [SYS] |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | true |
| Population | None（无人员、无装备）；数值计划接线 PENDING SYSTEM POPULATION CONTRACT |
| PopulationProfiles / TargetPersonnel / MinimumPersonnel | N/A（内容规格）；当前构造器承载方式 Pending，不伪造0人CompositionProfile |
| Relations | None（不新增阵营；影响对象按下方机制） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| IMPLEMENTED | SYS assessment、真实 Door 读取。 |
| PENDING_PROVIDER | Manual 触发 的授权入口（独立设计）。 |
| EVENT_DERIVED | 本实例门资源 lease 与计时。 |

**备选资格条件：** None；Manual 触发 独立于 SYS auto 路径，不默认为可 bypass。

**ProductionReady：NO** — Priority/Weight 未定；System Population/资源 adapter 待接线；必要 Provider 待定。

**实现切片：** Slice 0: 门状态exclusive lease；Slice 1: 计时/释放。

#### 原卡广播

~~~text
<color=#00FF00>[ARI]</color> ARI 安全系统生效，设施门控制系统已被 AR-500 协议接管。<link=" A R 5 0 0 Protocol Initiated . Facility Door System Taken Over ">
~~~

### 6.2 ARI 灯光与电力异常

<a id="SYSTEM_ARI_LIGHTS"></a>

事件 ID：SYSTEM_ARI_LIGHTS
类型：System

响应等级：L2（要求 D-LRC FinalLevel ≥ L2）。

#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | ARI 灯光与电力异常 |
| Category | NonSupport |
| 来源 | Internal |
| RequiredResponseLevel | L2 |
| RequiredCrisisTags（AND） | PENDING CONDITION MODEL |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | true |
| Population | None（无人员、无装备）；数值计划接线 PENDING SYSTEM POPULATION CONTRACT |
| PopulationProfiles / TargetPersonnel / MinimumPersonnel | N/A（内容规格）；当前构造器承载方式 Pending，不伪造0人CompositionProfile |
| Relations | None（不新增阵营；影响对象按下方机制） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| IMPLEMENTED | SYS、Room lights 原始对象。 |
| EVENT_DERIVED | 前置 Generator Cascade outcome 与本实例灯光 lease。 |
| PENDING_PROVIDER | Manual 触发 授权入口。 |

**备选资格条件：** PENDING CONDITION MODEL: AnyOf(SYS, generator cascade)，Manual 触发 单列。

**ProductionReady：NO** — Priority/Weight 未定；System Population/资源 adapter 待接线；条件模型 Pending；必要 Provider 待定。

**实现切片：** Slice 0: 区域灯光exclusive lease；Slice 1: 阶段恢复。

#### 原卡广播

~~~text
<color=#00FF00>[ARI]</color> ARI 安全系统生效，设施电力系统已被 AR-500 协议接管。<link=" A R 5 0 0 Protocol Initiated . Facility Power System Taken Over ">
~~~

### 6.3 设施紧急疏散协议

<a id="SYSTEM_EMERGENCY_EVACUATION"></a>

事件 ID：SYSTEM_EMERGENCY_EVACUATION
类型：System

响应等级：L4（要求 D-LRC FinalLevel ≥ L4）。

#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | 设施紧急疏散协议 |
| Category | NonSupport |
| 来源 | Internal |
| RequiredResponseLevel | L4 |
| RequiredCrisisTags（AND） | PENDING CONDITION MODEL |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | PENDING DESIGN |
| Population | None（无人员、无装备）；数值计划接线 PENDING SYSTEM POPULATION CONTRACT |
| PopulationProfiles / TargetPersonnel / MinimumPersonnel | N/A（内容规格）；当前构造器承载方式 Pending，不伪造0人CompositionProfile |
| Relations | None（不新增阵营；影响对象按下方机制） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| IMPLEMENTED | END/CON、RoundSnapshot.WarheadActive/WarheadDetonated。 |
| PENDING_PROVIDER | evacuation eligibility、具体 warhead 状态、CON路径的 D-LRC 门槛（PENDING DESIGN）；Manual 触发 入口。 |
| EVENT_DERIVED | 本实例疏散区与 timer。 |

**备选资格条件：** PENDING CONDITION MODEL: AnyOf(END, qualifying warhead state, CON AND 待定D-LRC门槛)。不能定义 Crisis Severity。

**ProductionReady：NO** — Priority/Weight 未定；System Population/资源 adapter 待接线；条件模型 Pending；必要 Provider 待定。

**实现切片：** Slice 0: 疏散区/HUD；Slice 1: 区域计时/结果。

#### 原卡广播

~~~text
所有人员注意，设施紧急疏散协议已启动。<link=" Attention All Personnel . Facility Emergency Evacuation Protocol Initiated "><split>所有人员立即撤离。<link=" All Personnel Evacuate Immediately ">
~~~

### 6.4 系统级设施接管

<a id="SYSTEM_079_FACILITY_TAKEOVER"></a>

事件 ID：SYSTEM_079_FACILITY_TAKEOVER
类型：System

响应等级：L3（要求 D-LRC FinalLevel ≥ L3）。

#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | 系统级设施接管 |
| Category | NonSupport |
| 来源 | Internal |
| RequiredResponseLevel | L3 |
| RequiredCrisisTags（AND） | PENDING CONDITION MODEL |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | true |
| Population | None（无人员、无装备）；数值计划接线 PENDING SYSTEM POPULATION CONTRACT |
| PopulationProfiles / TargetPersonnel / MinimumPersonnel | N/A（内容规格）；当前构造器承载方式 Pending，不伪造0人CompositionProfile |
| Relations | None（不新增阵营；影响对象按下方机制） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| IMPLEMENTED | 079 live/level 原始 snapshot。 |
| PENDING_PROVIDER | “特定状态”门槛（PENDING DESIGN）。 |
| EVENT_DERIVED | 本实例门/灯/广播阶段。 |

**备选资格条件：** PENDING CONDITION MODEL: AnyOf(SYS, qualifying 079 state)。

**ProductionReady：NO** — Priority/Weight 未定；System Population/资源 adapter 待接线；条件模型 Pending；必要 Provider 待定。

**实现切片：** Slice 0: 门灯广播leases；Slice 1: 阶段目标/恢复。

#### 原卡广播

~~~text
<color=red>警告。</color><link=" Warning "><split>设施系统故障。<link=" Facility System Failure "><split>安全门控制系统已被接管。<link=" Security Door System Taken Over ">
~~~

### 6.5 LCZ 净化协议提前启动

<a id="SYSTEM_DECONTAMINATION_OVERRIDE"></a>

事件 ID：SYSTEM_DECONTAMINATION_OVERRIDE
类型：System

响应等级：L3（要求 D-LRC FinalLevel ≥ L3）。

#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | LCZ 净化协议提前启动 |
| Category | NonSupport |
| 来源 | Internal |
| RequiredResponseLevel | L3 |
| RequiredCrisisTags（AND） | PENDING CONDITION MODEL |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | true |
| Population | None（无人员、无装备）；数值计划接线 PENDING SYSTEM POPULATION CONTRACT |
| PopulationProfiles / TargetPersonnel / MinimumPersonnel | N/A（内容规格）；当前构造器承载方式 Pending，不伪造0人CompositionProfile |
| Relations | None（不新增阵营；影响对象按下方机制） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| IMPLEMENTED | BIO/CON、LCZ 原始对象与净化状态可读取。 |
| PENDING_PROVIDER | 正式 Decontamination adapter 的启动权限/可操作事实；不得重算危机。 |

**备选资格条件：** PENDING CONDITION MODEL: AnyOf(BIO, CON)。

**ProductionReady：NO** — Priority/Weight 未定；System Population/资源 adapter 待接线；条件模型 Pending；必要 Provider 待定。

**实现切片：** Slice 0: 净化exclusive control；Slice 1: 倒计时/释放（不逆转已开始净化）。

#### 原卡广播

~~~text
<color=red>危险。</color><link=" Danger "><split>Light Zone 净化程序已启动。<link=" Light Zone Decontamination Initiated "><split>立即撤离。<link=" Evacuate Immediately ">
~~~

### 6.6 应急发电机级联故障

<a id="SYSTEM_GENERATOR_CASCADE"></a>

事件 ID：SYSTEM_GENERATOR_CASCADE
类型：System/目标

响应等级：L2（要求 D-LRC FinalLevel ≥ L2）。

#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | 应急发电机级联故障 |
| Category | NonSupport |
| 来源 | Internal |
| RequiredResponseLevel | L2 |
| RequiredCrisisTags（AND） | PENDING CONDITION MODEL |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | true |
| Population | None（无人员、无装备）；数值计划接线 PENDING SYSTEM POPULATION CONTRACT |
| PopulationProfiles / TargetPersonnel / MinimumPersonnel | N/A（内容规格）；当前构造器承载方式 Pending，不伪造0人CompositionProfile |
| Relations | None（不新增阵营；影响对象按下方机制） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| IMPLEMENTED | SYS与 Generator 原始状态。 |
| PENDING_PROVIDER | abnormal generator fact 与 Manual 触发 入口。 |
| EVENT_DERIVED | 本实例级联进度/失败事实。 |

**备选资格条件：** PENDING CONDITION MODEL: AnyOf(SYS, abnormal generator)，Manual 触发 单列。

**ProductionReady：NO** — Priority/Weight 未定；System Population/资源 adapter 待接线；条件模型 Pending；必要 Provider 待定。

**实现切片：** Slice 0: Generator 目标；Slice 1: 灯光leases；Slice 2: 结果事实。

#### 原卡广播

~~~text
<color=red>警告。</color><link=" Warning "><split>发电机故障已确认。<link=" Generator Failure Detected "><split>所有发电机必须被激活。<link=" All Generators Must Be Activated ">
~~~

### 6.7 空间裂隙

<a id="SYSTEM_POCKET_RIFT"></a>

事件 ID：SYSTEM_POCKET_RIFT
类型：System

响应等级：L4（要求 D-LRC FinalLevel ≥ L4）。

#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | 空间裂隙 |
| Category | NonSupport |
| 来源 | Internal |
| RequiredResponseLevel | L4 |
| RequiredCrisisTags（AND） | PENDING CONDITION MODEL |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | true |
| Population | None（无人员、无装备）；数值计划接线 PENDING SYSTEM POPULATION CONTRACT |
| PopulationProfiles / TargetPersonnel / MinimumPersonnel | N/A（内容规格）；当前构造器承载方式 Pending，不伪造0人CompositionProfile |
| Relations | None（不新增阵营；影响对象按下方机制） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| EVENT_DERIVED | 指定前置异常阶段事实与本实例 room pair/触发区。 |
| PENDING_PROVIDER | 没有具名前置实例时的 anomaly stage 来源。 |

**备选资格条件：** PENDING CONDITION MODEL: AnyOf(CON, GOI, qualifying anomaly stage)。

**ProductionReady：NO** — Priority/Weight 未定；System Population/资源 adapter 待接线；条件模型 Pending；必要 Provider 待定。

**实现切片：** Slice 0: 安全RoomPair/触发区；Slice 1: 传送/计时。

#### 原卡广播

~~~text
<color=red>警告。</color><link=" Warning "><split>检测到异常活动。<link=" Anomaly Activity Detected "><split>立即撤离区域。<link=" Evacuate Area ">
~~~

### 6.8 认知危害广播

<a id="SYSTEM_MEMETIC_BROADCAST"></a>

事件 ID：SYSTEM_MEMETIC_BROADCAST
类型：System

响应等级：L4（要求 D-LRC FinalLevel ≥ L4）。

#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | 认知危害广播 |
| Category | NonSupport |
| 来源 | Internal |
| RequiredResponseLevel | L4 |
| RequiredCrisisTags（AND） | PENDING CONDITION MODEL |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | PENDING DESIGN |
| Population | None（无人员、无装备）；数值计划接线 PENDING SYSTEM POPULATION CONTRACT |
| PopulationProfiles / TargetPersonnel / MinimumPersonnel | N/A（内容规格）；当前构造器承载方式 Pending，不伪造0人CompositionProfile |
| Relations | None（不新增阵营；影响对象按下方机制） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| EVENT_DERIVED | 指定前置认知危害阶段与本实例分组/假目标。 |
| PENDING_PROVIDER | 未声明前置实例时的 memetic stage 来源。 |

**备选资格条件：** PENDING CONDITION MODEL: AnyOf(SYS, GOI, memetic hazard stage)。

**ProductionReady：NO** — Priority/Weight 未定；System Population/资源 adapter 待接线；条件模型 Pending；必要 Provider 待定。

**实现切片：** Slice 0: CASSIE/Shared HUD；Slice 1: 分组信息/结果。

#### 原卡广播

~~~text
<color=red>警告。</color><link=" Warning "><split>广播系统故障。<link=" Announcement System Malfunction "><split>重复。<link=" Repeat ">
~~~

### 6.9 核弹死手协议

<a id="SYSTEM_DEADMAN_SWITCH"></a>

事件 ID：SYSTEM_DEADMAN_SWITCH
类型：System/目标

响应等级：L4（要求 D-LRC FinalLevel ≥ L4）。

#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | 核弹死手协议 |
| Category | NonSupport |
| 来源 | Internal |
| RequiredResponseLevel | L4 |
| RequiredCrisisTags（AND） | [] |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | true |
| Population | None（无人员、无装备）；数值计划接线 PENDING SYSTEM POPULATION CONTRACT |
| PopulationProfiles / TargetPersonnel / MinimumPersonnel | N/A（内容规格）；当前构造器承载方式 Pending，不伪造0人CompositionProfile |
| Relations | None（不新增阵营；影响对象按下方机制） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| PENDING_PROVIDER | Warhead Ready 模型、指定 controller identity/authorization 与 Manual 触发 入口。 |
| EVENT_DERIVED | 本实例 deadman timer；不能把原生解锁当 Ready。 |

**备选资格条件：** None（自动路径 Ready AND 指定控制者存在；Manual 触发 单列）。自动门槛的额外 Fact predicate 未接入。

**ProductionReady：NO** — Priority/Weight 未定；System Population/资源 adapter 待接线；必要 Provider 待定。

**实现切片：** Slice 0: Warhead exclusive control；Slice 1: controller/deadman timer。

#### 原卡广播

~~~text
<color=red>警告。</color><link=" Warning "><split>检测到未经授权的核弹启动。<link=" Unauthorized Warhead Activation "><split>起爆程序已启动。<link=" Detonation Sequence Initiated ">
~~~

### 6.10 随机房间行动

<a id="CHAIN_RANDOM_CHAMBERS"></a>

事件 ID：CHAIN_RANDOM_CHAMBERS
类型：Chain

响应等级：L3（要求 D-LRC FinalLevel ≥ L3）。

#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | 随机房间行动 |
| Category | PENDING DESIGN |
| 来源 | PENDING DESIGN |
| RequiredResponseLevel | L3 |
| RequiredCrisisTags（AND） | [] |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | true |
| PopulationProfiles.TargetPersonnel | E=2, D=3, C=4, B=5, A=6 |
| PopulationProfiles 其余字段 | E/D/C/B/A 的 MinimumPersonnel / AllowDownscale / CompositionProfileId / LoadoutProfileId 均 PENDING DESIGN（§0.9） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| IMPLEMENTED | 当前响应等级 >=L3 与 Room 对象可读取。 |
| EVENT_DERIVED | 本实例阵营模板、目标房间、金币/续命代币与进度；player对象需ParticipantLease。 |

**备选资格条件：** None；“L3或更高”统一为>=L3，不是 AnyOf。具体身份 来源/Category 与 continuation 为 PENDING DESIGN。

**ProductionReady：NO** — Priority/Weight 未定；Minimum/AllowDownscale 与 配置 接线未定。

**实现切片：** Slice 0: Spawn/阵营模板；Slice 1: 随机房间目标；Slice 2: 限定续命/Chain。

#### 原卡广播

~~~text
<color=#40E0D0>设施行动警报。</color><link=" Attention All Personnel . Facility Operation Initiated "><split>所有单位报告。<link=" All Personnel Report ">
~~~

### 6.11 设施黑障扩散

<a id="CHAIN_FACILITY_BLACKOUT"></a>

事件 ID：CHAIN_FACILITY_BLACKOUT
类型：Chain/System

响应等级：L3（要求 D-LRC FinalLevel ≥ L3）。

#### 调度器配置摘要

| 字段 | 规格 |
|---|---|
| DisplayName | 设施黑障扩散 |
| Category | NonSupport |
| 来源 | Internal |
| RequiredResponseLevel | L3 |
| RequiredCrisisTags（AND） | PENDING CONDITION MODEL |
| IsEnabled | false（未注册；Pending 注册门禁） |
| Priority / Weight | 均 PENDING DESIGN |
| RequiresUndergroundFacility | true |
| Population | None（无人员、无装备）；数值计划接线 PENDING SYSTEM POPULATION CONTRACT |
| PopulationProfiles / TargetPersonnel / MinimumPersonnel | N/A（内容规格）；当前构造器承载方式 Pending，不伪造0人CompositionProfile |
| Relations | None（不新增阵营；影响对象按下方机制） |

#### 事实要求

| 状态 | 事实与来源 |
|---|---|
| EVENT_DERIVED | 前置 Generator Cascade failure / ARI stage，及本实例扩散状态。 |
| PENDING_PROVIDER | 无具名实例时的 ARI gate/链式入口。 |

**备选资格条件：** PENDING CONDITION MODEL: AnyOf(SYS, generator cascade, ARI stage)。

**ProductionReady：NO** — Priority/Weight 未定；System Population/资源 adapter 待接线；条件模型 Pending；必要 Provider 待定。

**实现切片：** Slice 0: Room light/door leases；Slice 1: 扩散阶段；Slice 2: 结果/恢复。

#### 原卡广播

~~~text
<color=red>警告。</color><link=" Warning "><split>设施电力故障。<link=" Facility Power Failure "><split>灯光已关闭。<link=" Lights Deactivated ">
~~~

## 7. 事件开发验收表

### 7.1 基础刷新验收

- 事件 ID 唯一且稳定。
- 刷新条件明确。
- SpawnLocation 明确，且有安全后备点。
- 参与者数量有固定值或完整人口档位。
- 参与者来源明确，通常从在线 Spectator 选择。
- 角色承载方式明确。
- 角色转换失败可以回滚。
- 装备添加失败不会留下半套装备。
- 广播在角色和装备成功后只播放一次。
- 事件成功刷新后，简单事件可以立即结束调度。

### 7.2 阵营与攻击验收

- Foundation、Chaos、SCP、Class-D、Scientist 和其他 GOI 的关系逐项写明。
- Tutorial 参与者不依赖原版 队伍 自动获得敌友关系。
- 伤害关系能在 Hurting/Hurt 事件中判断。
- 玩家死亡由 Died 事件记录。
- 动态关系有明确的阶段或触发事件。
- 玩家离开、复活、逃脱或切换角色后关系不会残留。

### 7.3 目标与系统验收

- 每个目标都有真实状态来源。
- 每个计时器都有唯一句柄和取消入口。
- 每个交互目标都有进度、离开范围、重复操作和失败处理。
- 每个物品目标都能处理拾取、掉落、摧毁和携带者死亡。
- 每个阶段只能推进一次。
- 后续事件重新检查资格，不直接继承上一个事件的合法性。
- 事件胜利不会未经配置直接结束整局。

### 7.4 清理验收

- 回合 End 清理。
- WaitingForPlayers 清理。
- LOW_POPULATION_SUSPENDED 清理。
- 插件禁用清理。
- 事件取消清理。
- 事件包 启动失败回滚。
- 门、灯光、物品、Hint、Badge、关系和传送点全部有归属。
- 自定义复活不污染原版 主要 Wave 的 Influence、Respawn Token 和历史。

## 8. 实现顺序

### 实现批次 0 — 事件包基础框架

先定义/实现 EventInstance、ParticipantLease、SpawnCoordinator、LoadoutService、RelationMatrix 基础版、共用 HUD 接入、Cleanup/Rollback、EventResourceOwnership 基础版与 RuntimeHarness。解决 配置注入机制、共用 Badge、Tutorial 回合结束 等门禁；不注册 47 张生产事件。

### 实现批次 1 — SpawnOnly vertical slices

优先 `FOUNDATION_E11_SWEEP` 的 Spawn slice、`FOUNDATION_QRT` 的 Spawn slice。先冻结其 Pending eligibility/人数门槛。再用 `GOI_CHAOS_ALPHA_ASSAULT` 的基础 Spawn slice 验证自定义承载/关系/HUD/Badge/cleanup；若实际承载不需要 Tutorial，则另用 `GOI_UIU_INVESTIGATION` 的明确 Spawn slice 验证 Tutorial，自身终端与 Chain 仍未完成。不能把 slice 成功冒充整卡 ProductionReady/完成。

### 实现批次 2 — First 目标

`FOUNDATION_BETA7_BIO`：先明确 ordinary/professional gate，使用真实 049/049-2 状态与 BIO 事实；接入 WorldEffect/Cleanse 的明确边界，目标清楚，不依赖复杂终端网络。保持原胜负设计，污染处理需独立声明，不自动扩充目标。

### 实现批次 3

再进入 GOC 评估、Chaos Sabotage、NU-7 CBRN、Alpha-4 与工程事件；先解决 AnyOf/事实提供器 与资源仲裁，再实现目标。

### Later

Warhead-heavy、Topology、Reality、Chain、Memetic、Tau-5、Scarlet King 与复杂 GOI 事件后置。`GOI_FACILITY_ASSAULT` 保留完整玩法，但涉及 WarheadAdapter、conditional relation、HCZ/Surface control、escape adapter、objective lifecycle 与 round ending，适合 WarheadAdapter 成熟后的 vertical validation，不作为首个 production event。

## 9. 参考资料与转译原则

本稿参考了以下资料中的玩法结构：

- RXSEND Breach 的多阵营刷新、独立装备、角色能力、GOC 核弹路线、UIU 终端目标、猩红之子仪式、蛇之手救援和快速反应部队。
- SCP: 5K 的 UIU Area-12 突袭、GOC 外勤调查、异常目标、合作任务、半随机房间、团队全灭后的复活和挑战房间。
- SCP:SL 官方资料中的核弹、逃生室、Tutorial、SCP-049/049-2、SCP-096、SCP-1344、SCP-1853、SCP-244、Jailbird、Micro H.I.D.、钥匙卡、发电机和 CASSIE。
- EXILED 官方事件、玩家、Warhead、Door、Item 和交互事件 API。

RXSEND 和 SCP: 5K 的数值、模型、地图、角色名称和具体实现不直接复制。这里借鉴的是事件结构：不同势力有不同目标、装备、能力和撤离方式；大型事件可以有阶段、随机目标、续命和独立胜利。

参考资料：

- [RXSEND Breach 玩家指南](https://steamcommunity.com/sharedfiles/filedetails/?id=3256575768)
- [RXSEND Breach Wiki](https://rxsendbreach.wiki.gg/zh/)
- [SCP: 5K Steam 商店页面](https://store.steampowered.com/app/872670/_/?l=english)
- [SCP: 5K 官方开发公告](https://steamcommunity.com/app/872670/announcements/?l=polish)
- [SCP: Secret Laboratory English Official Wiki](https://en.scpslgame.com/index.php?title=SCP%3A_Secret_Laboratory)
- [SCP:SL C.A.S.S.I.E.](https://en.scpslgame.com/index.php?title=C.A.S.S.I.E.)
- [SCP:SL Alpha Warhead](https://en.scpslgame.com/index.php?title=Alpha_Warhead)
- [SCP:SL Keycards](https://en.scpslgame.com/index.php?title=Keycards)
- [EXILED 官方事件文档](https://github.com/Exiled-队伍/EXILED/blob/master/docs/docs/Plugins/事件.md)
- [EXILED 玩家 API](https://exmod-team.github.io/EXILED/api/Exiled.API.Features.玩家.html)
- [EXILED Warhead 事件 API](https://exmod-team.github.io/EXILED/api/Exiled.事件.Handlers.Warhead.html)

---

> 事件作者：清然（2816401189）<br>
> 监制：黑奴 & 新怒：虚无<br>
> 重制版作者；事件指导：Awni（MVP）

##### 紧急事件制作组

- 本项目采用 CC BY-SA 3.0 许可协议进行授权。
- 基于 SCP：基金会世界观的插件，适用于 SCP：秘密实验室。
