# M06 — O4 Panel

M06 为有资格的 O4 观察者提供单 Hint 状态面板，并只在 M05 已经合法化的 Foundation 普通 SUPPORT 多候选 shortlist 中收集一次二选一投票。它是展示和人类选择层，不是 GUI 控制面板，也不创建事件。

**状态：`PARTIAL`。** Hint、客户端 `o4vote` 命令、动态资格、绑定会话结果及清理逻辑已实现；真实客户端视觉位置、命令输入可达性、观察者断线/复活和投票体验仍需实服验证。

## 可见信息与投票流程

回合开始后，M06 启动 Hint 刷新。首次 D-LRC 评估前显示“未评估”和 M03 的首次评估倒计时；评估无效时显示 `SYSTEM UNAVAILABLE`。有效评估到达后，面板展示 D-LRC 代码/等级、控制状态、FDI band、Active Crisis Tags 和下次 M03 周期倒计时。每个字段由 M03/M04/FDI 提供，M06 只格式化。

当前可参与者是连接中的 `Spectator`、`Overwatch` 或 `IsOverwatchEnabled` 玩家。M05 传入一项候选时，M06 直接把它作为唯一结果返回，不开会话；传入两项时才开启会话。选民在线状态和 O4 资格在投票时及结算时重新检查，已离开 O4 状态或断线的票不会作为有效票。会话开始后新进入 O4 状态的玩家可以加入投票；单个 O4 在一个 session 只能投一次，不能改票。

O4 输入 `o4vote <1|2>`（别名 `eevote`），由 `ClientCommandHandler` 接收；这不是 RemoteAdmin 或 LocalAdmin 命令。`ee o4 status` 是 RemoteAdmin 只读诊断。 Hint 展示候选序号、名字与 ID、类别、来源、剩余秒数和收到/符合资格人数。多数有效票返回 shortlist 中的赢家；平票返回最高票候选集合，由 M05 在其中按既有规则裁决。无 O4 时返回 `SKIPPED / NO_O4_AVAILABLE`，不自动替代候选、不消费 Crisis response/cost，也不创建第二候选。

## 配置

| 配置键 | 类型 | 默认值 | 生效范围 |
|---|---|---:|---|
| `O4Panel.Enabled` | `bool` | `true` | 是否开启面板运行时 |
| `O4Panel.ShowNormalPanel` | `bool` | `true` | 是否展示普通状态面板 |
| `O4Panel.EnableEventSelection` | `bool` | `true` | 是否可提供 M05 人类选择器 |
| `O4Panel.RefreshIntervalSeconds` | `double` | `1.0` | 限制为 0.5–5 秒；默认尚待调优 |
| `O4Panel.HintDurationSeconds` | `double` | `1.3` | 限制为 0.5–5 秒；默认尚待调优 |
| `O4Panel.VoteDurationSeconds` | `int` | `20` | 限制为 5–120 秒；默认尚待真人调优 |
| `O4Panel.MaxCandidates` | `int` | `2` | 限制为 1–2；M05 仅提供合法候选 |
| `O4Panel.ShowFdi` / `ShowCrisis` / `ShowNextEvaluation` / `ShowControlState` | `bool` | 全部 `true` | 只控制对应 Hint 文本是否显示 |
| `O4Panel.HistoryCapacity` | `int` | `256` | 无效值归一到 256，最大 256 条匿名选择结果 |

EXILED 9.14.2 的 `Player.ShowHint(string, float)` 没有经验证的 Hint anchor/offset 契约，因此文档不承诺固定位置。当前体验是普通 Hint，而不是 GUI/canvas。

## M05 接口与异常处理

M05 通过 `IO4EventSelector` 提交 `O4SelectionRequest`，绑定 RoundId、CycleId、SessionId 和最多两个 `O4CandidateView`；M06 不生成、筛选、排序、过滤或替换 EventId。结果同样携带绑定字段，M05 用 `MatchesBinding(...)` 拒绝过期回复，且仍在 Start/Commit 前重新验证。

当 M06 禁用、回合暂停、selector 不可用、没有合格 O4、已有 session 未结束、客户端输入无效、会话超时、O4 身份变化或回合清理时，按 Skip/Fallback/Cancelled 的显式状态结束，不能让候选偷偷回退。投票历史默认最多 256 项，不记录 Steam/account 身份。

Hint 刷新与投票超时在 WaitingForPlayers、Restart、RoundEnded、Plugin Disable、低人口暂停和 runtime cleanup 时停止；清除 session、round-local O4 ID 和 O4 Hint owner。`SharedPlayerHudService` 负责与 M07 合并输出，避免多个模块各自调用 ShowHint 覆盖。

## 源码、测试与验证缺口

核心实现位于 [`O4PanelRuntimeService.cs`](../../../O4/O4PanelRuntimeService.cs)、[`O4VoteService.cs`](../../../O4/O4VoteService.cs)、[`O4PanelRenderer.cs`](../../../O4/O4PanelRenderer.cs)、[`ExiledO4EligibilityProvider.cs`](../../../O4/ExiledO4EligibilityProvider.cs) 与 [`O4PanelConfig.cs`](../../../O4/O4PanelConfig.cs)。纯逻辑投票与绑定测试在 `Evaluation.Tests/Program.cs`；runtime probe 和当前 NOT RUN 实服列表见[测试与验证](../TESTING.md)。

实服验收需检查 Hint 是否被其他系统覆盖、实际显示位置、客户端命令是否可用，以及玩家进出 O4、断线、复活、超时和低人口清理等情况。纯逻辑测试、RuntimeHarness 和 `ProjectedByM07` 等服务端日志只能证明服务端路径，不能证明客户端已看到面板或成功投票。
