# API Reference

以下名称和字段以当前源码为准。文档不是对源码的复制，具体行为以接口和测试为准。

## 三个事件资格维度

### Population Tier

`EmergencyEvents.RoundCore.PopulationTier` 的值为 `E`、`D`、`C`、`B`、`A`。它在回合开始时锁定，决定读取哪一份人口计划，不会因为后续掉人自动换档。

### EventResponseLevel

`Director.EventResponseLevel` 为 `L0` 至 `L5`。`EventDefinition.RequiredResponseLevel` 只有一个值，当前语义是最低要求：当前最终等级低于要求时拒绝，达到或超过要求后继续其他资格判断。

### CrisisTag

`Crisis.CrisisTag` 当前值为 `BIO`、`SYS`、`CON`、`SEC`、`GOI`、`WAR`、`END`。标签只描述目标危机，不附带独立等级。

## Round Core API

M01 锁定 `RoundComposition.ScpCount`、`SecurityOpeningPoolCount`、Class-D 和 Scientist 槽位，并持有唯一的 `RoundCoreState.RoundId`。M07 只在开局分配回调中消费这些槽位；M02 中途刷新不会调用 M07 allocator。

`RoleVariantDefinition` 使用稳定 `VariantId`，定义 BaseRole、Faction、初始生命值、被动/主动技能、Badge 和选择约束。`ScpRosterAllocator` 用注入的 `IRandomSource` 做加权抽取，并按 VariantId 应用 `Unique`/`MaxPerRound`。正常 SCP roster 来自原 Round Core roster，通用 SCP-939 项由 `scp939.53`、`scp939.89` 和 `scp939.101` 替代；三者各自最多一次，可以同局出现。全局关闭 SCP Variant 系统，或单独关闭全部三种 939 Variant 时，allocator 使用无技能的 Vanilla SCP-939 fallback；M07 开启时旧的 BaseRole 两只限制已移除。若关闭整个 `RoleVariants.Enabled`，兼容路径继续使用 M01 `ScpRolePolicy`，SCP-939 最多两只、其他 SCP 物种最多各一只。

M07 Security pool 先组成 `floor(N/2)` 个 Guard + Chaos Infiltrator 对；奇数剩余槽留给 Vanilla Facility Guard，fallback code 为 `SecuritySplitOddSlotFallback`。现有 16–45 人编制行的 Security pool 均为偶数。Chaos Infiltrator 使用真实 `ChaosConscript` BaseRole，从回合开始就是 Chaos 阵营。

现有 `SecurityTitle` 配置通过同一 viewer-local badge projection 展示给基金会阵营队友，不写全局 RankName/RankColor，也不进入 Players List。Chaos Infiltrator 保留 M07 专属“混沌渗透者” Badge；分配了 Variant 的玩家不会再被通用开局阵营标题覆盖。

`AbilityRuntime` 统一执行 ActiveSlot1–3 的冷却和拒绝策略，SSS `KeybindSetting` 绑定由玩家配置。初始身份和紧凑技能 HUD 从当前 `KeybindSetting.KeyCode` 显示绑定键与逻辑槽位；无法读取绑定时显示未绑定槽位。`SharedPlayerHudService` 是唯一 `ShowHint` 渲染点；`VariantBadgeDefinition` 将可见性、头顶显示和 Players List 显示分开。M07 AlliesOnly 头顶身份使用 EXILED viewer-local CustomInfo 投影，不写 RankName/RankColor。

当前插件锁定 `ExMod.Exiled 9.14.2`。该官方 NuGet 包的 `Assembly-CSharp-Publicized.dll` 中 `GameCore.Version` 常量为 SCP:SL `14.2.7`，EXILED loader 的 `RequiredSCPSLVersion` 文档也将程序集版本定义为生成 EXILED 的游戏版本。项目仍未 pin 服务端 DLL；完整 Managed 引用需由构建机通过 `SCPSL_SERVER_PATH` / `SL_REFERENCES` 或忽略目录 `.test-server` 提供。本工作区没有完整服务端 Managed 目录。

EXILED 9.14.2 的 `SetPlayerInfoForTargetOnly` 提供 viewer-local `CustomInfo`，可按阵营投影 overhead 身份，staff/server RankName 与 RankColor 不会被改写。`PlayerListElement` 在 SCP:SL 14.2.7 服务端引用中只有客户端 UI 的 `TextBadge` 字段；服务端 Badge 数据来自 `ServerRoles` 的权限组/签名 GlobalBadge。EXILED 没有独立 gameplay Player List 写入面。M07 可以保存 `ShowInPlayerList=true` 声明并投影 viewer-local overhead，但不得覆盖权限组或签名 GlobalBadge，因此真实 Player List 投影目前受 API 阻塞。

SCP:SL 14.2.7 的 EXILED `Player.Hurt(Player, float, Vector3, int)` 将向量传入 `DamageHandler.StartVelocity`，表示一次性初速度/击退冲量，没有持续时间参数。939-101 使用该经过引用验证的冲量；约 1.5 秒是设计反馈尺度，不是服务器可配置的状态时长。

SCP:SL 14.2.7 原版 `ScpSpawner` 在构造 `EnqueuedScps` 时不会重复加入同一 `RoleTypeId`。但 M07 不走该原版随机队列：它按 M01 槽位将每名玩家单独交给 `Player.Role.Set`，最终进入 `PlayerRoleManager.ServerSetRole`。反编译的 `ServerSetRole` / `InitializeNewRole` 对 `Scp939` 没有唯一性检查，且 `Scp939Role` 提供可池化 Role template。因此静态调用链未发现阻止两个或三个 939 的引擎级限制；仍需隔离服务器实际生成 2 和 3 个 939 做运行时确认。

Phase 2 named/global Badge 可安全实现全玩家 viewer-local overhead。四天启和 Maynard 的 `ShowInPlayerList=true` 只表达在 M07 Badge model 中；在不覆盖 staff Rank 的约束下，EXILED 9.14.2/SCP:SL 14.2.7 没有找到可用的独立 player-list gameplay Badge API。

Phase 2 opening allocator 沿用 M01 的 ClassD/Scientist slot 数并逐槽替换。0–10 槽位的特殊配额固定为 `0,1,1,2,3,3,4,5,6,6,7`；更大 roster 按 70% 四舍五入，并保留至少一个 Vanilla 槽位。8 个 D-Class Variant 和 7 个 Scientist Variant 都是 `MaxPerRound=1`。Scientist 先分配最多一个 NamedDoctor；本局开局 SCP roster 有 079 且 Scientist 特殊配额至少 2 时，Maynard 必须占一个 special slot。

Maynard 的 `BaseRole=Scientist` 与 M07 `FactionIdentity=SCP` 分开保存。当前 M07 Badge/敌我筛选/Variant targeting 使用该 override；原生 `Role.Team`、游戏原生友军伤害和 round winner 判断仍按 Scientist/Foundation role 处理。Phase 2 不重写原生胜负结算。

SCP:SL 14.2.7 的 `Exiled.Events.EventArgs.Player.ReceivingEffectEventArgs.Effect` 实际是 `CustomPlayerEffects.StatusEffectBase`；通过 EXILED 的 `TryGetEffectType` 才能识别 Cardiac Arrest。D-20384 仅拦截由近期 SCP-207 使用产生的 `DamageType.Scp207`，或本人抛出的 SCP-018 `DamageType.Scp018`；不能把 SCP-207 的混合分类整体取消，否则会一并移除其移动收益。其他没有 item-specific negative damage type 的效果不会被伪称为已免疫。

当前源码已使用真实 EXILED 9.14.2 API 的 shim-assisted typecheck 编译完整插件；Unity、Mirror 和 MEC 在该检查中由临时 shim 提供，因此它只能发现 API 签名/源码问题，不能替代使用匹配 SCP:SL Dedicated Server Managed assemblies 的正式构建或服务器测试。项目引用通过 `SL_REFERENCES` 加载服务器 Managed 文件，并显式引用 `MEC.dll`。

ExMod.Exiled 9.14.2 XML 文档确认 `EffectType.Fade` 强度 255 完全透明、`EffectType.Scp1344` 是隔墙视觉、`EffectType.Slowness` 每级强度减速 1%，`EffectType.Ensnared` 禁止移动。因此 939-53 使用 Fade 255、939-89 使用 Slowness 10、939-101 恐惧效果使用短时 Ensnared。

### M07 SCP augmentation 与 WorldEffect

标准 `Scp049`、`Scp079`、`Scp096`、`Scp106`、`Scp173` 的 enabled augmentation 在开局 SCP assignment 后自动挂载；任意玩家在活动回合转为 `Scp0492` 时，也在 role-change 延迟回调中挂载 700 HP augmentation。它们不重新进入 SCP roster allocator。Augmentation 使用普通 M07 Variant lifecycle、ActiveSlot binding、Shared HUD、movement/effect leases；标准 SCP augmentation 不增加特殊 overhead Badge。

`IWorldEffectService` 是供未来 BIO 类角色、明确获准清理的 MTF 或特别指定 Event 使用的跨模块 contract。调用方提交 `CleanseRequest(RoundId, Room, SourcePlayerId?, SourceAbilityId, AllowedTags, Reason)`；服务只查询同 Room、tag 相交且 active 的 effect，再调用 effect cleanup。调用方不需要引用 `Scp049ContaminationEffect` 类型。`CleanseResult` 返回状态、EffectId 和 InstanceId。当前 scope 只有 Room，当前唯一 gameplay effect 是 SCP-049 contamination；没有 BIO consumer 或 Event consumer。

SCP-049 contamination 的 stable tags 为 `Biohazard | Contamination | RoomPersistent | Scp049 | Cleanseable`，每个 Room 同时最多一个。激活成功后 AbilityRuntime 才启动 90 秒 cooldown；被提前 Cleanse 不会修改 VariantState cooldown。WorldEffect 每秒最多伤害每位当前 Room 内的敌对人类一次，延迟 scheduler tick 不追补成 burst。Room 色彩通过 source-owned lease 尝试设置，清理只在 M07 写入的色值仍是当前值时恢复之前的色值。

真实 EXILED hook 使用 `Scp096.Enraging/CalmingDown`、SCP-079 XP/level 与 AuxiliaryPowerCost 事件、`Scp173.Blinking`、`Player.Died`、`Player.DamagingDoor`、`Player.Shooting` 和 `Player.DroppingItem`。SCP-079 Level 4 的 room blackout capacity 公开只读，故 M07 只实现零 AP cost，不能解除次数限制。SCP-173 collateral 只在主目标死亡事件确认后运行，并用递归保护；门加强只提高原版允许且 `BreakableDoor.IsBreakable && !IsDestroyed` 的伤害值。049-2 COM-15 使用 Item serial 所有权，只有该枪的 `Shooting` hook 会补充 Nato9 reserve；具体客户端装备、射击和补弹仍需真实 server/client smoke test。

## Crisis API

### `CrisisDetectionResult`

构造参数为 `Tag`、`IsActive`、`Reason` 和 `Metrics`。Detector 输出事实判断，不生成危机等级。

### `CrisisAssessment`

重要属性：

- `EvaluationId`、`Trigger`、`Snapshot`、`Result`：绑定同一次评估。
- `Detections`：按 CrisisTag 保存检测结果。
- `ActiveTags`：本次活动标签。
- `ActivatedTags`：相对上一份 Assessment 新进入 Active 的标签。
- `ResolvedTags`：相对上一份 Assessment 从 Active 变为 Inactive 的标签。
- `EpisodeIds`：当前 Active 标签对应的 Episode ID。
- `Code`：D-LRC 代码加当前 Active 标签展示，不表示危机等级。
- `IsActive(tag)`、`TryGetEpisodeId(tag, out id)`：下游资格判断入口。

状态序列 `Inactive -> Active -> Active -> Inactive -> Active` 会产生两个 Episode；持续 Active 不重复 Activated，重新 Active 会获得新 Episode。

### `CrisisManager`

`Evaluate(DlrcEvaluationCompletedEvent)` 只接受有效且 RoundId 一致的结果，并去重 processed evaluation ID。`TryDiagnose`、`TryRunContainmentCheckpoint` 和 `TryDiagnoseEndSimulation` 是诊断/模拟入口，默认不写入真实评估状态。

processed evaluation ID 的回合内去重容量为 512；回合清理时全部清空。

当前 Detector 语义：

| Tag | Active 条件摘要 | 事实来源 |
| --- | --- | --- |
| BIO | `Scp0492Count >=` 当前人口档位的 ActivationThreshold。默认 E/D=3、C/B=4、A=5。 | `RoundSnapshot.Scp0492Count` |
| SYS | SCP-079 存在、Tier 有效且 `Tier >= 3`。 | 079 事实 |
| CON | 第二个已完成的 Foundation/MTF 大波存在，且 containment checkpoint 出现失败 streak。 | `MajorWaveHistory` 与 `CrisisState` |
| SEC | 有敌对威胁且 Foundation 人数不超过当前人口档位的 Security ActivationThreshold。 | 人员与威胁快照 |
| GOI | 已注册敌对第三方有战斗人员、FinalLevel 至少为 3 且 Foundation 为 WEAK/CRITICAL。 | GOI 输入目前 PROVISIONAL |
| WAR | 当前正式运行默认关闭；未来仅在 GOC 开启核弹的可靠事实接入后启用。启用时才消费核弹事实。 | Warhead facts / GOC trigger pending |
| END | 核弹已爆炸，且地表存在持续敌对僵持达到 `EndActivationSeconds`（默认 300 秒）。 | `WarheadDetonatedAt` 与地表事实 |

### 已删除的旧模型

Runtime 中的 `CrisisSeverity`、`RequiredCrisisSeverity` 和 `RespondedSeverities` 已删除，当前 Runtime old severity references 为 0。历史迁移文档若出现这些名称，必须标记为 `OBSOLETE` 或 `REMOVED`。

## M03 API

### `RoundSnapshot`

快照包含 `RoundId`、`Timestamp`、`RoundElapsedTime`、`PopulationTier`、`RoundStartPopulation`、人员计数、SCP 状态、079、核弹、波次历史、120 秒死亡窗口、ActivePlayerIds、地表事实和 `WarheadDetonatedAt`。构造时会规范化负值、非法档位、重复玩家 ID 和非法数值。

### `MajorWaveSnapshot`

重要字段为 `Name`、`Faction`、`StartingCount`、`SurvivingCountAtEvaluation`、`IsEvaluationComplete`、`BaseFailureScore`、`IsCatastrophic`、`StartedAt`、`CompletedAt`、`EvaluatedAt`、`MemberIds` 和 `ScpCombatEquivalentAtCompletion`。

### `DlrcEvaluationResult`

重要属性为 `RoundId`、`Timestamp`、`PopulationTier`、`NaturalResponseScore`、`PersistentAdjustment`、`EffectiveResponseScore`、`ResponseBreakdown`、`TheoreticalLevel`、`ControlAssessment`、`ControlState`、`FinalLevel`、`IsValid` 和 `Code`。

## M02 API

### `MajorWaveHistory`

公开属性为 `Capacity`、`Count`、`CurrentWave`、`LastMajorWave`、`PreviousMajorWave` 和只读 `Records`。`Record(...)` 按 WaveId 去重，更新当前/上一次/上上次记录并按容量淘汰最旧记录；默认容量为 256，最小容量为 2。`Clear()` 在回合清理时清空全部映射。

### `MajorWaveCompletedEvent`

包含 `RoundId`、`WaveId`、`Faction`、`PopulationTier`、`ActualSpawnedCount` 和 `CompletedAt`，供 M03/M04/FDI 消费。

Primary cap 是上限，不是目标：E=6、D=6、C=8、B=14、A=18。实际人数不得超过 Vanilla planned、Vanilla eligible 和档位 cap 中的最小值。

## M05 API

### `EventDefinition`

当前真实字段为：

| 字段 | 用途 |
| --- | --- |
| `EventId` / `DisplayName` | 稳定标识和展示名。 |
| `Category` | `Support` 或 `NonSupport`。 |
| `Source` | `Foundation`、`Chaos`、`Goi`、`ProfessionalCrisisResponse` 或 `Internal`。 |
| `RequiredResponseLevel` | 唯一的 L0–L5 要求。 |
| `RequiredCrisisTags` | 专业事件要求的 Active 标签集合，当前为 AND。 |
| `TargetPersonnel` / `MinimumPersonnel` | 五个档位的人数计划。 |
| `PopulationProfiles` | 每个档位解析出的 `EventPopulationProfile`。 |
| `IsEnabled` / `Priority` / `Weight` | 选择与启用策略。非法权重会归零。 |
| `RequiresUndergroundFacility` | DESTROYED 时过滤地下事件。 |
| `IsProfessionalResponse` | `Source == ProfessionalCrisisResponse`。 |

当前没有把 Intensity、ExclusiveGroup、CanOverlap 或 Alignment 当作已实现的正式字段；相关方向见 Roadmap。

### `EventPopulationProfile` 与 `ResolvedEventPopulation`

`EventPopulationProfile` 包含 `TargetPersonnel`、`MinimumPersonnel`、`AllowDownscale`、`CompositionProfileId` 和 `LoadoutProfileId`。`ResolvedEventPopulation` 另外输出 `Tier`、`Available`、`Planned`、`IsViable` 和 `RejectReason`。当前 `EventDefinition` 构造器从 `TierPersonnelPlan` 自动生成五份 Profile，并使用默认 `AllowDownscale=true`、空的 Composition/Loadout ID；自定义执行 Profile 仍是扩展接口，而不是已接线的生产 Event Pack。

`IEventPopulationResolver.Resolve(EventDefinition, PopulationTier, availablePersonnel)` 是统一人口计划入口。典型行为：Target=6、Minimum=4、允许缩减时，Available=8/5/4 得到 Planned=6/5/4，Available=3 拒绝；不允许缩减时，Available 小于 Target 直接拒绝。

完整边界是：Available 大于或等于 Target 时按 Target 计划；Available 在 Minimum 与 Target 之间（含 Minimum）且允许缩减时按 Available 计划；Available 小于 Minimum 时拒绝；不允许缩减时只要 Available 小于 Target 就以 `TargetPersonnelUnavailable` 拒绝。Available 会先规范化为不小于 0 的整数。

### `DirectorContext`

它拼接 M01–M04.5 的官方事实，包括 RoundId、时间、PopulationTier、M03 结果、CrisisAssessment、FDI 状态、Current/Last/Previous Major Wave、人员事实、FacilityState、`HasO4Selector` 和 FDI band。Director 只能消费它，不能在其中重算上游结果。

### `EventDirector`

重要成员为 `SelectCycle`、`TryStart`、`RevalidateBeforeCommit`、`Commit`、`TryBeginSecondSlot` 和 `CleanupRound`，以及 `IsBusy`、`CurrentCycle`、`Tracker`、`Scheduler` 和有界 `Logs`。

`Commit` 在调用方提供 `latestContext` 时执行 Commit 前重验证；Professional Response 没有最新上下文时直接拒绝。需要最新事实保护的生产适配器必须显式传入最新上下文。

### `ProfessionalResponseTracker`

按 CrisisTag 维护当前 Episode 和已成功消费的 `EventResponseLevel` 集合。同一 Episode 的同一 Response Level 只能成功消费一次；只有 Commit 成功后才调用 `Consume`。危机解除后，新 Episode 重新获得资格。

### 来源仲裁

`SupportSourceArbitrator` 只接收合法普通 SUPPORT 候选；专业响应在 `EventSelectionService` 中优先处理。普通来源权重经过有限正数检查，Random 可通过 `IRandomSource` 注入，`SeededRandomSource` 可复现；容器遍历顺序不会决定随机结果。

## M06 API

### `O4PanelConfig`

配置 M06 启用状态、普通 Hint、选择功能、刷新/Hint 时长、投票时长、显示字段与最近选择结果容量。`RefreshIntervalSeconds` 限制为 0.5–5，`HintDurationSeconds` 限制为 0.5–5，`VoteDurationSeconds` 限制为 5–120，`MaxCandidates` 限制为 1–2，`HistoryCapacity` 最大 256。投票改票配置已删除，每个 O4 每个 Session 只能投一次。Refresh、Hint、VoteDuration 和投票数量呈现均为 `PROVISIONAL / PENDING LIVE TEST`。EXILED 9.14.2 没有可验证的 Hint anchor API，因此不存在伪造的位置字段。

### `IO4EventSelector` 与 `O4SelectionRequest`

M05 唯一通过 `IO4EventSelector` 请求、取消 O4 会话。`O4SelectionRequest` 绑定 RoundId、CycleId、SessionId 和由 M05 提供的 candidate views；M06 不接受候选之外的 event ID，也不携带或制造 O4 fallback candidate。

### `O4SelectionResult`

结果包含同一组 RoundId/CycleId/SessionId、Outcome、SelectedEventId、Reason、匿名投票统计和 `TiedCandidateIds`。`EXPLICIT_WINNER` 只有在多数有效票选择当前 shortlist 内候选时出现；`TIE` 只返回最高票候选集合，由 M05 在该集合内按既有系统规则裁决；`SKIPPED / NO_O4_AVAILABLE` 表示跳过当前 O4-required SUPPORT；`CANCELLED` 由生命周期清理产生。M05 必须通过 `MatchesBinding(...)` 拒绝 stale 结果。

### `O4PanelRuntimeService`

运行时服务使用 `Player.ShowHint(string, float)` 向当前在线 Spectator/Overwatch 写 Hint，使用 MEC 管理刷新和投票超时。客户端命令为 `o4vote <1|2>`（别名 `eevote`），由 `ClientCommandHandler` 接收；RA 不提供投票命令。`ee o4 status` 是只读管理诊断。

## Runtime Provider

`IFacilityStateProvider.GetState(RoundSnapshot)` 是 Facility 状态入口。当前 `SnapshotFacilityStateProvider` 可靠使用 `WarheadDetonated` 映射 `FacilityState.Destroyed`，其余状态仍为 `PROVISIONAL`。`HasO4Selector=false` 在 M06 被禁用、无合法 O4、低人口暂停或运行时不可用时是合法状态；如果 O4-required SUPPORT 没有合法 O4，该支援机会必须跳过，不得自动替代。

`IRecentEventHistory` 只定义由上游提供的只读最近事件列表，不在 M05 内部维护事件历史。`EventDirector.Logs` 才是 Director 自己拥有的诊断历史，容量由 `EventDirectorConfig.MaxLogEntries` 控制，默认 256 条。
