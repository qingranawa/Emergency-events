# Emergency Events — 事件包开发

## 当前边界与权威来源

M05 是 `FRAMEWORK READY / PRODUCTION EVENT PACK NOT STARTED`，当前没有注册生产事件。新事件必须先通过 [EVENT_GAMEPLAY_DESIGN](EVENT_GAMEPLAY_DESIGN.md) 的设计 Gate，由 [EVENT_DESIGN](../catalog/EVENT_DESIGN.md) 提供逐卡玩家流程，再由 [EVENT_TECHNICAL_SPEC](../catalog/EVENT_TECHNICAL_SPEC.md) 映射成 EventDefinition 与 executor；模块状态所有权留在 [ARCHITECTURE](../../current/ARCHITECTURE.md) / [RUNTIME_CONTRACTS](../../current/RUNTIME_CONTRACTS.md)。未实现的概念契约不能当现成 API。

完整模块职责与状态所有权以[现行架构总览](../../current/ARCHITECTURE.md)和[运行时契约](../../current/RUNTIME_CONTRACTS.md)为准，本开发指南不另设第二份模块权限表。对 事件包 来说，`Director = Decision`、`事件包 = Execution`：事件不能重算、伪造或覆盖上游事实，也不能把事件刷新冒充 M02 Major Wave。

## EventDefinition 与人口规格

字段必须使用 [EventDefinition](../../../Director/EventDefinition.cs) 的真实名称：`EventId`、`DisplayName`、`Category`、`Source`、`RequiredResponseLevel`、`RequiredCrisisTags`、`TargetPersonnel`、`MinimumPersonnel`、`IsEnabled`、`Priority`、`Weight`、`RequiresUndergroundFacility`。Category 为 Support/NonSupport，来源 为 Foundation/Chaos/Goi/ProfessionalCrisisResponse/Internal，不由 SpawnOnly/目标/System 自动推导。

专业响应必须 来源=ProfessionalCrisisResponse，且 RequiredCrisisTags 非空；带危机题材的 Foundation 卡不自动等于专业响应。身份或 gate 不唯一时保持 PENDING DESIGN。FDI 只影响普通 SUPPORT 来源，NON_SUPPORT 不读取 FDI，O4 不选择来源或绕过资格。

`PopulationTier` 在开局锁定；五份 [EventPopulationProfile](../../../Director/EventPopulationProfile.cs) 的字段为 TargetPersonnel/MinimumPersonnel/AllowDownscale/CompositionProfileId/LoadoutProfileId。最低人数不是 Target 的别名，禁止从旧设计自动取 1 或默认可缩减。Resolver 先验证 Minimum；AllowDownscale=false 时要求足额；成功 Planned=min(Target,Available)。executor 消费 ResolvedEventPopulation，不再按在线总人数选档。

当前 EventDefinition 构造器只能从两个 TierPersonnelPlan 建立默认、只读 配置：AllowDownscale=true、两个 ID 为空。尚无自定义 配置 注入入口，`PENDING PROFILE CONFIGURATION CONTRACT`。声明类型支持字段不代表 事件包 已能传入自定义 配置。System 的 Population=None 与当前数值计划之间为 `PENDING SYSTEM POPULATION CONTRACT`，不得编造零人 Composition/Loadout。

ProductionReady、备选资格条件、事实要求、实现切片 是文档元数据，不是构造器参数。未决 Priority、Weight、Minimum、AllowDownscale 等字段不能用猜测补齐；Pending 卡不启用注册。EventRegistry 仅提供基础校验，不代替规格门禁。

## 资格判断、AnyOf 与事实

`RequiredResponseLevel` 是对 D-LRC FinalLevel 的最低要求，不是 Crisis Severity。`RequiredCrisisTags=[BIO,SYS]` 只表达 BIO AND SYS。AnyOf(CON,GOI)、L3 OR crisis、角色/对象的 OR 均不是该数组语义；当前 EventDefinition/EventEligibilityService 没有通用 AnyOf/Fact predicate 字段。

所有额外事实必须声明状态与来源：

| 状态 | 契约 |
|---|---|
| IMPLEMENTED | 上游事实/读取接口已有；原始事实存在不代表 M05 已支持该资格谓词 |
| EVENT_DERIVED | 指定 EventInstance/阶段生成的对象或成果；生产 producer 未实现，必须先于使用它的 Candidate 存在 |
| PENDING_PROVIDER | 来源/语义/聚合门槛尚未定义；后续 Agent 不得自行发明 Provider |

SCP live role count 消费当前上游 snapshot；049 污染查询 M07 WorldEffect。hostile GOI object、command-chain restoration、AIC session、reality instability、confirmed infiltration、air marker、incorporeal target 等语义不能从原生 Role/位置/名字擅自推断。必须先决定 Provider 的 所有者、RoundId、有效期、查询与发布边界，再独立任务接入 M05。本轮不实现 AnyOf 或 Provider。

Manual 触发 是独立入口设计，不把管理员调用伪装成普通自动 eligibility，也不默认绕过成本、RoundId 或上游有效性；当前正式 事件包 manual trigger contract 为 PENDING DESIGN。

## Director 重验证与执行前提

M05 以 latest DirectorContext 在 Candidate 筛选、Selected 计划重验证、Start/Commit 前判断 ResponseLevel、RequiredCrisisTags、人口计划/Available Personnel、Professional Response/Episode、FacilityState、RoundId/Evaluation validity。`TryStart` 与 `RevalidateBeforeCommit` 有重验证；`Commit(... latestContext)` 参数可省略，未来 executor 调用方必须提供最新上下文，不能假设所有普通 Commit 自动重验证。

事件包 只验证执行前提：被选玩家仍可使用、房间/目标物仍存在、SpawnLocation 安全、Role/装备成功、门/发电机/核弹等对象可访问、独占资源可取得。危机解除或人员减少由 M05 重验证决定 abort；executor 不重算 Crisis/D-LRC/FDI/PopulationTier/Professional Eligibility/来源仲裁。

若 Candidate Available=6、Target=4、Minimum=3，Start 时 Available=2，必须由 M05 拒绝；本实例 rollback，不消费 事件 Cost/专业响应、不伪造 ActualSpawnTime、不安排 事件 #2。Candidate 的 BIO/L4 在 Start 前失效也必须 abort。

## M07 接入与 WorldEffect / Cleanse

M07 权威角色表见 EVENT_DESIGN §2.3 与源码 catalog。事件包 仅引用稳定 Variant/配置 ID，不重写技能、CD、SSS、effect/modifier lease。公开 AssignVariant 不包含 role 转换、事件配额、参与者预留 和完整回滚：`EVENT ATTACH CONTRACT = NOT IMPLEMENTED`。

默认只使用合资格 Spectator。不得直接覆写存活 M07 玩家的 Role/Badge/Faction/Ability state。未来若事件声明 ConsumesExistingPlayer，必须先有正式 handoff；该名称是规划元数据，当前不是 EventDefinition 字段。标准 SCP augmentation 随当前原生角色 hook 接入，不能再注册第二套。

通过 Plugin.WorldEffects / IWorldEffectService 查询 typed tags，并以 CleanseRequest/TryCleanse/CleanseResult 净化。区分角色威胁与环境污染，不依据具体 Scp049 类作为唯一污染类型。GetEffects(room,tag) 与 AllowedTags 使用任一 flag 相交；IsCleanseable 另外检查，不把它当 RequiredCrisisTags AND。NoMatchingEffect 不是完成一次净化。详细字段见 EVENT_DESIGN §2.3.2。

查询/净化可复用；事件包 不调用公共服务的 BeginRound/EndRound/Tick 来接管全局生命周期。公共 IWorldEffectService 当前没有注册入口。事件包 新建 WorldEffect 的共享注册、所有者/round 清理 接线是 `PENDING SHARED WORLD EFFECT REGISTRATION CONTRACT`，不得用 downcast 或复制一套 WorldEffect 绕过。

## Shared HUD 与 Badge

objective、timer、status、warning 通过现有 SharedPlayerHudService 发布，使用独立 所有者/source，例如 `EventPack:<RoundId>:<EventInstanceId>`。长驻状态禁止直接 玩家.ShowHint；最终 ShowHint 由共享 renderer 调用。清理 只 Clear 本实例 fragment，不能清 M07、M06.O4 或另一事件。事件 channel/priority 映射仍需冻结，不重构现有 Shared HUD priority。

玩法 Badge 禁止直接写 player.CustomInfo、RankName、RankColor。当前 M07 VariantBadgeService 的 viewer-local 投影不是 事件包 的公共 按来源归属 display API：`PENDING SHARED BADGE CONTRACT`。先定义共享投影/仲裁入口，不能直接调用 M07 私有 runtime service 或把 staff/server Rank 当游戏身份。Global 玩家 List gameplay Badge 仍 API BLOCKED。

## 阵营关系矩阵仲裁

以下是待实现的 按来源归属 relationship lease 契约，不声称当前已有 RelationMatrix。Key 至少包括 attacker/viewer faction、target faction、event source、EventInstanceId 与 Priority；同一实例只能撤销自己的 lease。

确定的覆盖层次从低到高：原生默认关系 → M07 FactionIdentity 特殊阵营事实 → 事件专属 relationship lease → 显式脚本 temporary override。M07 faction 只是关系解析输入，不改写原生 队伍、M03/M05 snapshot 或 回合摘要 winner。

关系 Priority 是 lease 仲裁配置，不默认等于 EventDefinition 的调度 Priority。同层不同事件对同一方向/资源关系冲突时，高 Priority 生效；相同 Priority 且行为冲突，拒绝新增冲突 lease，不凭字典迭代顺序选胜者。双向关系要明确声明两个方向；一次事件 清理 不能删除另一个实例关系。具体 Priority 数值、NEUTRAL 转敌对是否传播双方/其他实例、脚本 override 的授权者仍 `PENDING DESIGN`，不得凭此文直接实现全局 friendly-fire 重写。

## 事件资源所有权

这是 事件包 开发前必须落实的概念契约，当前无通用 EventResourceOwnership 服务。每次修改关联 RoundId、EventInstanceId、负责人、ResourceKey、AppliedState、Cleanup策略；只在取得资源所有权后写入。

| 资源类型 | 例子 | 并发与清理 |
|---|---|---|
| Exclusive | Warhead control、特定 Door forced state、特定 Room light state、Intercom global override、Decontamination trigger | 同一 key 只有一活动 所有者；冲突由卡显式声明 Reject/Degrade/Wait。未声明时拒绝，不偷偷抢占 |
| 可共享 / 可叠加 | HUD fragment、objective item、AreaTrigger、支持并存的 WorldEffect、relation lease | 实例独立 key/source；清理 只删除本 所有者，是否可叠加由具体资源 contract 决定 |

Door/Room key 以真实对象稳定身份为准，不能按名字识别。不能每个事件“保存原值→修改→恢复旧值”：另一个事件可能已合法接管。释放时由仲裁层决定当前有效状态；如果原版或外部插件变更导致 所有权 不可证明，保留/报告不确定状态，不无脑恢复快照。WorldEffect 生命周期继续复用既有架构，不创建第二套 registry。M07 已有门/灯/effect/modifier lease 不表示 事件包 已有共享写入权限；与 M07/原版/外部来源的共享 adapter 和仲裁接线仍 Pending，不能只处理两个 事件 的冲突而覆盖 M07。

不可逆资源如已经爆炸的 Warhead、完成的 Decontamination 不能 rollback 成未发生。控制权释放与恢复不可逆游戏事实必须区分。回合 清理/disable 取消本 所有者 回调与等待，不触碰其他插件资源。具体门/灯/广播/核弹 adapter 能力和冲突降级路线仍需逐资源确认。

## ParticipantLease 与 SpawnCoordinator

**当前进展（2026-11-07）：**`EventParticipantReservations` 提供未接入生产的纯逻辑基础：同回合按 EventInstanceId 及连接/生命身份预留；同一连接不能同时属于两个实例；批量预留全有或全无。准备期间成员失效、释放或预留到期会释放该实例的整批预留并结束实例，重新计划需要新实例；激活后的预留保留至明确释放、成员失效、实例结束或回合关闭。每回合实例和并发预留分别上限 256，时间与身份由调用方提供。过期在后续预留或激活操作时检查，不是独立定时器。

该组件未接入 M05、M02、玩家事件或服务端身份来源，不证明与原版波次的原子协调，也不执行出生、角色切换、装备、Commit 或资源回滚。`TryActivate` 只确认本组件仍有预留，不替代 M05 的最新资格、人数、目标与其他执行前提重验证；调用方必须校验后才可使用。真实玩家断线、死亡、换职和回合生命周期清理仍需接线及隔离服验证。

同一玩家不能同时作为两个 active event 的 exclusive participant，除非未来显式设计嵌套。Key 为 RoundId + player session/life identity，所有者 为 EventInstanceId，避免 reconnect 的 runtime ID 复用。Candidate 可看到 eligible Spectator；Start 原子 Reserve 成功才执行，失败 rollback reservation，不能抢占另一事件成员。

规划事务：Prepare（latest M05 plan、执行对象、安全点与 rollback 方案）→ Reserve（人员与 required 独占资源）→ Apply Role → Teleport → Loadout → Relation → HUD/Badge → Commit（latestContext）。任何 必需 步骤失败，撤销本次取得的 leases/物品/HUD 等可逆修改并向 M05 rollback。可选广播等失败按声明降级。不要恢复已发生的原版死亡、爆炸或其他不可逆事实；role mutation 与 M07 hook 的可回滚 handoff 仍待定义，不能假设事后能完整恢复玩家。

SpawnOnly 结束调度后仍可能需保留身份/关系/显示 lease；participant lifetime 的终点必须明示为死亡、合法 role handoff、离开、事件取消或 round 清理 等。不能 Spawn 完立即释放后让另一事件复用存活玩家；也不能保存永久成员列表。

## 并发事件契约

M05 第一事件与 事件 #2 NonSupport 可能同时活动；两个事件永远按 EventInstanceId 隔离，不以 EventId 作为唯一 runtime key。

| 并发场景 | 必须满足 |
|---|---|
| 抢同一 Spectator | 原子 ParticipantLease；先获得者使用，后者重新获取合法计划或失败回滚 |
| 同一 Door / Room | 按具体 resource key 申请；Room scope 相同不等于允许同时写同一 light/door |
| Warhead / global Intercom | exclusive 所有者；显式拒绝/降级/等待，不无序写入 |
| 关系覆盖 | 按来源归属 lease 与上述优先层，清理仅本实例 |
| 同名目标物 / AreaTrigger | 实例 ID + object identity；目标名称不作所有权标识 |
| 事件 A 结束 | 清理 A 的资源/回调；不能恢复覆盖 B 的状态或取消 B |

等待队列、超时、Start 时重新选择参与者的次数、重复实例是否允许仍 `PENDING DESIGN`。未定义时不得自动无限等待/重试。

<a id="tutorial-event-participants-and-round-ending"></a>
## Tutorial 事件参与者与回合结束

当前状态： `PENDING DESIGN`。Tutorial 可承载自定义 GOI；现行 4.4 UIU 使用 Facility Guard 模型，4.1–4.3 和 4.7–4.10 的具体模型见正式事件卡。原版回合摘要不一定按事件身份识别 active fighter；不能假设自定义阵营必然阻止回合结束，或计入事件期望的原版赢家。

未来必须显式决定：哪些 active participant 可以阻止 回合 End、哪些仅附加单位、目标 进行中是否阻塞、完成/失败/离开如何释放、核爆后如何处理。任何依赖 Tutorial 活到目标完成的卡，在这项契约未定时 ProductionReady 不能 YES。本轮不实现 RoundEnding hook。

回合 continuation 不等于 winner override。不能默认 Tutorial=Foundation/Chaos/SCP，重写胜负阵营需要独立设计，目前 `PENDING DESIGN`。

## 注册、验证与实现顺序

先冻结 Pending 设计，再实现 Wave 0 公共底层。通过 EventRegistry 注册前校验整卡所需资格、Provider、人口门槛、resource/handoff 与 API 能力；部分 slice 的 harness 演示不能启用整张卡。

测试覆盖：AND 与 AnyOf 不混淆、事实 RoundId/失效时间、五档人口、Candidate→Start 人员/危机变化、两事件抢参与者/资源、required 步骤失败、rollback 不覆盖其他 所有者、RoundEnd/disable、M07 hook 共存、Tutorial 提前结束场景。纯逻辑、正式 server-reference build、RuntimeHarness 与真人服结果分开，后续实机流程以 [TESTING](../../current/TESTING.md) 为准。

当前先进行 V1 MTF 阵容精简审查；[技术规格 §8](../catalog/EVENT_TECHNICAL_SPEC.md#8-实现顺序) 中 E11、Beta-7 与基础框架只保留为历史技术候选，不构成当前实现顺序或排期。之后仍须逐卡审查资格、真实环境事实、玩法完整度与实现授权。QRT（DD-07）、独立 UIU（DD-02）和独立 Nu-7 CBRN（DD-01）不得列入开发计划；其他复杂目标没有自动排期。Warhead/Reality/Topology/Chain 仍须逐卡审查，不把 GOC 核弹行动作为第一张生产事件。

CASSIE 语音令牌与显示文本相互独立，未通过目标服 cassiewords 的内容为 CASSIE_VALIDATION_PENDING；非法 voice 跳过并保留中文 Shared HUD、记录 CapabilityUnavailable，除非该卡明确 必需。物品调用以 ItemType.X 为准，数字仅版本参考，不能硬编码。

## EVENT_DESIGN 迁移说明

- §2.3 不再复制 M07 技能数值；角色 catalog 与 runtime 是权威，事件只引用 ID 与能力边界。
- RequiredCrisisTags 是 AND，原稿 OR 留在 备选资格条件；AnyOf 未实现前不注册，不能偷偷改变资格。
- Fact 状态分清已有上游读数、事件阶段产物与未定义 Provider，避免事件自己重算模块事实。
- Resource/Participant/Relation 需要实例 所有者，避免并发写入和 清理 相互覆盖；这是一组待实现契约，不是现成服务。
- Tutorial 身份不等于原版 RoundEnd/Winner 阵营，相关目标仍 Pending，不能用文档承诺假装已有 hook。

## 迁移审核表

| 问题 | 处理状态 | 文档位置 |
|---|---|---|
| M07 duplicated roles | RESOLVED | EVENT_DESIGN §2.3 引用表 |
| 049 outdated design | RESOLVED | EVENT_DESIGN §2.3.2 |
| M05 required fields | DOCUMENTED PENDING | EVENT_DESIGN §0.9/逐卡 Header；本稿人口规格 |
| OR/AND | DOCUMENTED PENDING | 逐卡 备选资格条件；本稿 Eligibility |
| QRT crisis severity | RESOLVED | FOUNDATION_QRT 响应等级/刷新条件 |
| execution revalidation | RESOLVED | EVENT_DESIGN §0.5；本稿 Revalidation |
| Shared HUD | RESOLVED | 本稿 Shared HUD |
| Badge | DOCUMENTED PENDING | PENDING SHARED BADGE CONTRACT |
| WorldEffect | DOCUMENTED PENDING | 查询/净化已有；注册 所有者 接线 Pending |
| 资源所有权字段 | DOCUMENTED PENDING | EventResourceOwnership |
| 参与者所有权 | PARTIAL / NOT WIRED | 已有纯逻辑预留；服务端身份、M02 协调与 SpawnCoordinator 待实现 |
| Tutorial round end | DOCUMENTED PENDING | Tutorial 事件 Participants and 回合 Ending |
| concurrent events | DOCUMENTED PENDING | Concurrent 事件 Contract |
| 事实提供器 | DOCUMENTED PENDING | 逐卡 事实要求；本稿 Eligibility |
| P0–P3 ambiguity | RESOLVED | 逐卡 Slices 与 EVENT_DESIGN §8 Waves |
| CASSIE | DOCUMENTED PENDING | EVENT_DESIGN §2.2；目标服词库验证 |
| ItemType IDs | DOCUMENTED PENDING | EVENT_DESIGN §2.1.1；版本快照 |
| implementation order | RESOLVED | EVENT_DESIGN §8 |
