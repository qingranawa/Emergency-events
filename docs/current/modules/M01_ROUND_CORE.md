# M01 — Round Core

M01 在每局开场决定 Emergency Events 是否介入，并在开局时锁定人口档位和角色编制。它拥有本局 `RoundId` 与开局名单；下游模块读取这些已定事实，不能自行换档或补改人数。

**状态：`IMPLEMENTED`。** 支持区间内的 16–45 人组成表和运行状态已接入。少于 `MinimumPlayers` 的回合保持原版开局；超过 45 人时虽然档位解析为 A，精确组成表并不存在，M01 跳过开局改编并保留原版角色。

## 运行过程

`Plugin.OnRoundStarted` 先让 `PluginRuntimeCoordinator.BeginRound` 根据当前可参与人数和 `EmergencyEventsEnabled` 锁定本局是否活动。活动回合随后由 `RoundCoreManager.CaptureRoundStart` 收集已连接且不是 Spectator/Overwatch 的玩家，分配递增的 `RoundId`，锁定开局人数、玩家 ID、时间、人口档位及组成结果。人数 16–45 时必须恰好命中一条编制；其他人数不会套用临近档位的编制。

开局改编在 `AllPlayersSpawned` 时执行；若该回调没有可用状态，插件还会安排带 `RoundId` 校验的 fallback。重复回调、旧回合回调和正在执行的分配会被忽略。分配时只使用锁定名单中仍在线的玩家；离线槽位不会由稍后加入的玩家顶替。每次成功改职后，再由 M07 处理变体身份、技能和增强；M01 自己拥有总人数与槽位，不决定变体技能。

| 档位 | 开局人数 | SCP 槽位 | Security Opening Pool | D-Class 槽位 | Scientist 槽位 |
|---|---:|---:|---:|---:|---:|
| E | 16–19 | 3 | 4 | 6–8 | 3–4 |
| D | 20–25 | 4 | 6 | 7–10 | 3–5 |
| C | 26–31 | 4–5 | 8 | 9–12 | 5–6 |
| B | 32–37 | 5–6 | 10 | 11–14 | 6–7 |
| A | 38–45 | 6–7 | 12 | 13–17 | 7–9 |

四类槽位之和等于开局人数。`SecurityOpeningPool` 是 Guard/Chaos Infiltrator 的合计池；M07 正常将它一半分给原版 `FacilityGuard`，另一半分给 `ChaosConscript`。当前 16–45 人行均为偶数。各人数的精确行见 [`CompositionTable`](../../../RoundCore/CompositionTable.cs)。

档位按锁定人数解析：E=16–19、D=20–25、C=26–31、B=32–37、A=38–45。人数变化不会动态调整已锁编制，也不会把 D-LRC、FDI 或已生成的事件人口计划切换到新的档位。

## 人口暂停与退出

`MinimumPlayers` 默认是 16。开局未达到最低人数时，协调器进入 `STANDBY`，本局保持原版处理。活动回合中，人口观测一旦低于最低值，就进入 `LOW_POPULATION_SUSPENDED`：这是本局不可逆状态，即使玩家随后补回到 16 人也不会恢复 M01 或下游模块。插件会取消待执行的开局 fallback，并通知各模块清理或暂停；下一局重新评估。

`RoundEnded`、`RestartingRound`、`WaitingForPlayers`、管理员禁用和插件卸载会清理回合状态。开局已实际应用到玩家身上的角色、物品、传送等效果不会在本局被反向改写；原版 round winner 和 round end 仍由游戏决定。`PluginRuntimeState.ERROR` 是已定义状态枚举值，当前没有常规路径将其作为业务阶段使用。

## 配置

默认值来自根级 `Config`，而不是仓库内某份服务器 YAML；部署服生成的配置仍应单独核对。

| 配置键 | 类型 | 当前默认值 | 作用与边界 |
|---|---|---:|---|
| `EmergencyEventsEnabled` | `bool` | `true` | 是否允许下一局由 EE 介入；运行中由管理员切换不会在本局重开模块 |
| `MinimumPlayers` | `int` | `16` | 开局启动及活动中继续运行的最低人数 |
| `RoundCoreEnabled` | `bool` | `true` | 是否应用支持人口表中的开局组成 |
| `TeleportOpeningTeamsToHczElevators` | `bool` | `true` | 是否把 Security/Chaos 开局人员分配到 HCZ Elevator A/B |
| `MirroredStartingItems` | `List<string>` | `KeycardGuard`, `SurfaceAccessPass`, `GunCOM18`, `Medkit` | 同时发给开局 Security 与 Chaos 阵营的物品名称 |
| `SecurityExtraStartingItems` | `List<string>` | `Radio` | 额外发给 Security 的物品名称 |
| `SecurityTitle` | `string` | `安保人员` | M07 viewer-local 阵营标题 |
| `ChaosTitle` | `string` | `混沌渗透者` | M07 viewer-local 阵营标题 |

`MinimumPlayers` 小于 1 时，协调器内部将其归一化为 1；它不自动修改 `Config` 回显值。配置列表的物品名称在应用时解析，错误物品会记录失败而不创建替代装备。

## 所有权、调用链与异常

关键路径为 `Plugin.OnRoundStarted` → `PluginRuntimeCoordinator.BeginRound` → `RoundCoreManager.CaptureRoundStart` → `CompositionResolver.GetComposition` → `RoundCoreState` → `OnAllPlayersSpawned`/fallback → `RoundCoreManager.ApplyOpeningComposition`。`RoundCoreState` 提供 `RoundId`、`StartPopulation`、`Resolution.Tier`、开局 ID 列表和分配结果；M02、M03、M04.5、M05 与 M06 使用同一回合 ID 校验事实。

`RoundCoreManager` 调用 M07 的 `M07OpeningAllocationService` 生成分配；失败的单个 `Role.Set` 不会被记入已分配名单。配置表没有精确人数行、回合状态缺失、玩家名册变化或开局异常时会记录原因并避免重复执行。M01 不接管原版波次、SCP 事件判定、危机资格或事件执行。

## 测试与维护

纯逻辑组成与档位覆盖位于 `Evaluation.Tests/Program.cs`（`CompositionResolver`、16–45 全行求和、档位锁定与 `ScpRolePolicy` 兼容分支）；M07 开局分配另见 [`RoleVariantTests.cs`](../../../Evaluation.Tests/RoleVariantTests.cs)。这些测试能证明表和策略，不证明当前线上玩家名册、真实 `AllPlayersSpawned` 时序或服务器改职成功。

运行时 Hook 和清理顺序见 [`Plugin.cs`](../../../Plugin.cs)、[`RoundCoreManager.cs`](../../../RoundCore/RoundCoreManager.cs)、[`PluginRuntimeCoordinator.cs`](../../../Runtime/PluginRuntimeCoordinator.cs) 与[运行时契约](../RUNTIME_CONTRACTS.md)。低人口防抖仍待设计。目前一次观测低于最低人数就会触发暂停，没有等待宽限期。
