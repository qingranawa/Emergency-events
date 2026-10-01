# Architecture

## 端到端调用链

```text
Round Start
  -> M01 Round Core
  -> Locked Population Tier
  -> M02 Reinforcement Integration
  -> M03 D-LRC Evaluation
  -> M04 Crisis Assessment
  -> M04.5 Facility Disorder Index
  -> M05 Event Director
  -> M06 O4 Panel / Human Selection Layer
  -> Future Event Pack execution
```

模块之间通过已完成的快照、事件和只读上下文传递事实。下游可以消费上游结果，但不得用另一套算法重新推导同一事实。

## M01 — Round Core

**Purpose**：判断本局是否由 Emergency Events 接管，并在回合开始时锁定人口档位。

**Inputs**：当前在线人数、配置启用状态、回合生命周期事件。

**Outputs**：`PluginRuntimeState`、回合开始人口、`PopulationTier`、开局角色编制、可供后续模块使用的生命周期边界。

**State owner**：`Runtime.PluginRuntimeCoordinator` 和 Round Core 管理器。

**Lifecycle**：回合开始时少于 `MinimumPlayers`（默认 16）时保持 STANDBY；活动回合中降到最低人数以下后进入 `LOW_POPULATION_SUSPENDED`，本回合不可逆恢复。下一局重新判断。

**Must not do**：不选择事件来源，不实现危机，不修改原版 Primary Wave 的职业、装备或阵营决定。

### M07 — Opening Role & Ability System

**Purpose**：消费 M01 的开局槽位，分配具体 Variant，并负责 Variant 身份、技能、HUD、gameplay Badge 和回合内生命周期。M01 仍拥有总槽位与人口档位；M07 不处理 M02 中途 Primary Wave/Mini-Wave。

**Phase 1**：Security Opening Pool 按 1:1 配成 Vanilla Facility Guard 与真实 Chaos Conscript BaseRole 的 Chaos Infiltrator；开局 SCP roster 由 M07 抽取，普通 SCP 与 `scp939.53`、`scp939.89`、`scp939.101` 共用同一 selection pool。三个 939 Variant 各自 `MaxPerRound=1`，可以同局出现；旧的“两只 939”规则已删除。

**Phase 2**：按冻结的小人口配额为 D-Class 和 Scientist 槽位选择唯一特殊 Variant：0–10 个槽位分别固定为 0、1、1、2、3、3、4、5、6、6、7 个特殊角色；更多槽位按 70% 四舍五入，并在至少两个槽位时保留一个 Vanilla 槽位。D-Class 的八个 Variant、四天启、Iceberg、Light 和 Maynard 都沿用 Variant lifecycle、Ability Runtime、SSS binding、Shared HUD、统一阵营判断和 Badge projection。Scientist 分配先选最多一个四天启成员；SCP-079 在本局 opening roster 且特殊配额至少为两个时必须再分配 Maynard。Maynard 的 M07 faction override 会让 M07 敌友、目标筛选和 Badge 视图把他视为 SCP，但不会更改原生 Scientist Role/Team。原生 `RoundSummary` 按 `ReferenceHub.GetTeam()` 统计胜负阵营，因此 Maynard 仍按 Scientist Team 参与基础游戏胜负统计。

**已确认的外部限制**：Maynard 的死亡转移会选择并等待复核最近的人类候选，但当前没有安全的原子玩家身体/控制/物品状态交换 API，因此保持 `PreparedButUnsupported`，不消耗次数、不执行假接管。四天启和 Maynard 的 `ShowInPlayerList=true` 保留在 Badge model，EXILED 9.14.2 没有不覆盖 staff/server Rank 的独立 gameplay Player List 投影 API。Dr. Light 的门交互速度子项也没有 per-player API；移动速度 aura 正常运行，并记录受限子项。

**Phase 3**：096、049、106、079、173 和游戏中转化得到的 049-2 作为标准 SCP 的 M07 augmentation profile 自动挂载，不进入 SCP opening roster 的第二套变体池。049 通过 ActiveSlot1 创建 45 秒、每秒对敌对人类造成 8 HP 的房间污染 WorldEffect；污染按回合结束而非 owner death 清理，并支持按 room/tag/source 请求 Cleanse。096 rage、106 movement lease、079 experience/power hooks、173 blink/door/collateral hooks、049-2 coordination/COM-15 ownership 和 049 succession 共用现有 Variant lifecycle、modifier/effect ownership、Ability Runtime 与 Shared HUD。

**已确认的外部限制**：Maynard 的死亡转移会选择并等待复核最近的人类候选，但当前没有安全的原子玩家身体/控制/物品状态交换 API，因此保持 `PreparedButUnsupported`，不消耗次数、不执行假接管。四天启和 Maynard 的 `ShowInPlayerList=true` 保留在 Badge model，EXILED 9.14.2 没有不覆盖 staff/server Rank 的独立 gameplay Player List 投影 API。Dr. Light 的门交互速度子项没有 per-player API。SCP-079 的 Level 4 room-blackout 次数上限暴露为只读能力，M07 能将其 AP cost 设为 0，但不能解除原生次数上限。SCP-106 当前角色没有通用 stamina drain surface。SCP-049 room light 没有可安全捕获的可恢复状态时，污染伤害继续运行并跳过视觉 tint。

**Must not do**：M07 不新增或删除 M01 槽位，不重复 Variant，不接管 M02 reinforcement；不实现 MTF/普通 CI/Guard 强化、BIO MTF、Event Pack、O4 新功能或其他未定义 SCP 增强。WorldEffect 是跨模块 contract，不承担 event scheduling。

当 `RoleVariants.Enabled=false` 时，M01 走兼容分配路径，保留最多两只 SCP-939、其他 SCP 物种各不重复的旧规则；M07 开启时三种 939 Variant 各自最多一次，并允许同局出现。

## M02 — Reinforcement Integration

**Purpose**：在原版刷新流程周围记录可复用的波次事实，并执行 Emergency Events 自己拥有的边界策略。

**Vanilla-owned facts**：MTF/CI 阵营、Influence、Respawn Token、原版计时器、原版玩家选择、职业组成、装备和实际出生流程。

**EmergencyEvents-owned facts**：Mini-Wave 禁用策略、Primary Wave 人数 cap、实际出生人数、成员 ID、阵营、完成时间、波次历史、Timer Extension 和 `POST_MAJOR_WAVE` 通知。

`MajorWaveHistory` 保存 `CurrentWave`、`LastMajorWave`、`PreviousMajorWave` 和有界记录。每个 Primary Wave 只允许产生一次 `MajorWaveCompletedEvent`。

**Must not do**：不得主动扩充原版计划人数，不得重实现原版候选选择或职业组成，不得把 Chaos Wave 当作 Foundation containment checkpoint。

## M03 — D-LRC Evaluator

**Purpose**：根据一次 `RoundSnapshot` 计算 Response Score、Control 和最终 D-LRC 等级。

**Inputs**：锁定的人口档位、SCP 状态、人员和 Spectator、波次快照、死亡窗口、核弹事实和已发布时间事实。

**Outputs**：`DlrcEvaluationResult`、`ResponseBreakdown`、Theoretical/Final Level、Control State、代码和有界 Evaluation History。

五个主要压力方向是 SCP Threat、Foundation Pressure、Foundation Reinforcement Failure、Time Pressure 和 Strategic Hazard。Foundation Reinforcement Failure 只读取 Foundation/MTF Primary Wave，Chaos Wave 不能进入该项或 Collapse C 的 Foundation 失败语义。

**Must not do**：不读取 Crisis Severity，不让危机标签改变 Global D-LRC 的独立计算，不把未来平衡阈值当作最终设计。

## M04 — Crisis System

**Purpose**：用无状态 Detector 读取快照，聚合危机 Active/Inactive 状态并维护 Episode。

**Inputs**：`RoundSnapshot`、同一次评估的 `DlrcEvaluationResult`、`CrisisState`。

**Outputs**：`CrisisAssessment`、ActiveTags、ActivatedTags、ResolvedTags、每个活动标签的 Episode ID，以及 `CrisisChanged` 事件。

**State owner**：`CrisisManager` 管理活动 Episode 和有界 processed evaluation IDs；各 Detector 不拥有跨评估业务状态，CON/END 的必要时序事实由 `CrisisState` 保存。

**Must not do**：不得创建危机自身的 L3/L4/L5。事件的 L4 是 `EventResponseLevel`，不是危机等级。

## M04.5 — Facility Disorder Index

**Purpose**：在 0–100 范围内记录设施秩序扰动，作为历史/诊断事实，并临时影响 M05 普通 SUPPORT 来源仲裁。

**Inputs**：合法的同回合 M03 Evaluation、同一次 Evaluation 的 CrisisAssessment、当前库存快照和 DisorderEvent。

**Outputs**：`FacilityDisorderState`、`FacilityDisorderSettlement`、事件历史和解释信息。

首次结算在 06:31 语义上由 Current Stock 与最近 120 秒的瞬时事件组成，并过滤已被 Current Stock 表达的重复状态。后续周期只使用 `PreviousFDI + NewEventDelta`。

**Must not do**：不把 FDI 变成 D-LRC，不参与 Professional Crisis Response 资格，不在上游 Evaluation 无效时消费事件或推进窗口。

## M05 — Event Director

**Purpose**：选择和协调未来事件的声明式生命周期，不生成正式 Event Pack 内容。

**Inputs**：`DirectorContext` 中的 M03、M04、M04.5、M02 和 M01 官方事实。

**Outputs**：`EventCandidate`、`DirectorCycle`、来源选择、人数计划、生命周期日志和第二槽位 DueAt。

**专业响应**：优先于普通 SUPPORT 来源，资格由 D-LRC Response Level、Active Crisis Tags、Episode、人口计划和事件要求决定。

**普通 SUPPORT**：只有合法候选参加来源仲裁，FDI 只影响 Foundation、Chaos、GOI 的临时权重。

**NON_SUPPORT**：不读取 FDI，不参与普通 SUPPORT 来源抽取。

**Must not do**：不重算上游状态，不实现 Event Pack 的枪械/装备/职业执行；M06 不可用时不得自动替代 O4-required SUPPORT，当前支援机会由 M05 跳过并释放生命周期。

## M06 — O4 Panel

**Purpose**：向在线 Spectator/Overwatch 展示单 Hint 状态面板，并仅对 M05 已经确定的 Foundation 多候选普通 SUPPORT shortlist 提供二选一人类选择层。

**Inputs**：已完成的 D-LRC、CrisisAssessment、FDI band、M03 下一次排程时间，以及 M05 已排序、已合法化的最多两个候选。

**Outputs**：只读 Hint、绑定 RoundId/CycleId/SessionId 的 `O4SelectionResult`、有界会话历史和只读 `ee o4 status`。结果可以是多数赢家、TIE 候选集合、SKIPPED 或生命周期取消。

**Must not do**：不生成/排序候选，不选择来源，不直接召唤或阻止 Chaos/GOI，不消费专业响应，不改变 M03 PERIODIC、M05 cadence 或 Event #2。O4 选民资格必须动态读取；无 O4 时跳过当前 O4-required SUPPORT，平票候选交回 M05 既有系统规则裁决，单候选直接返回后仍由 M05 重验证。

详细接口与运行时限制见 [O4 Panel](O4_PANEL.md)。
