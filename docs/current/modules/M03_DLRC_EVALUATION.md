# M03 — Dynamic Lockdown Response Code（D-LRC）

M03 用同一份 `RoundSnapshot` 计算响应分数、战场控制状态和最终响应等级。它是插件的局势评估信号，不是 SCP Wiki LRC Priority A–E 的复刻，也不负责判断具体 Crisis 是否 Active。

**状态：`IMPLEMENTED`；参数平衡 `UNVERIFIED`。** 纯逻辑、周期评估与主波后评估均有实现；默认阈值尚未通过目标服真人数据校准。

## 采样与发布时序

`DlrcEvaluatorService.StartRound` 从 M01 拿到唯一 `RoundId`、锁定档位及开局 SCP 数，首次正式评估默认安排在回合经过 391 秒（6 分 31 秒）时，其后每 30 秒执行一次 `PERIODIC`。成功记录的 Foundation/MTF 主要波完成后另发 `POST_MAJOR_WAVE` 评估；该评估不移动 30 秒周期。RA 手动评估使用 `MANUAL_RA`，也不移动周期。评估重入时 POST_MAJOR_WAVE 最多暂存一个待算机会，重复机会会合并；旧 RoundId 或清理后的回调无效。

每次执行都重新读取 M01、当前玩家/角色/生命状态、M02 波次历史、近 120 秒死亡窗口、核弹事实和回合经过时间，生成新的 `RoundSnapshot`。服务保留最近评估结果、历史 ring buffer（默认 20 条）及 079/波次等输入所需的有限窗口。没有独立快照 TTL：旧结果按 `RoundId`、`IsValid` 和 EvaluationId 校验，不能当成当前刷新事实。坏数值和无效成员由 Snapshot/计算器做归一化；上游无效时下游不能消费。

## 分数计算

记 `NaturalResponseScore` 为 R。表中各项相加后限制在 0–100；Crisis Tag 不参与 D-LRC 核心分数的加权。

| 项目 | 计算方式 | 上限 |
|---|---|---:|
| SCP 存活压力 | `20 × clamp(MainScpAlive / StartingScpCount, 0, 1)`；初始 SCP 数小于等于 0 时为 0 | 20 |
| SCP 生命压力 | 活着且可读生命值的非 079 SCP，其 `(Health + Hume)/(MaxHealth + MaxHume)` 比例总和除以初始 SCP 数，再乘 10 | 10 |
| 049-2 压力 | `4 × clamp(Scp0492Count / ZombieFullPressureCount, 0, 1)`，默认满压数 6 | 4 |
| 079 压力 | Tier 2/3/4/5 分别是 1.5/3/4.5/6；缺席或未知 Tier 为 0 | 6 |
| 基金会战场压力 | 由基金会战斗人数占比及 Spectator 占当前在线玩家比例组成，分段见下文 | 20 |
| 基金会主波失败 | 最新一波 Foundation/MTF 完成存活率的失败分；最近两波均达到失败分 8 时额外 +5 | 20 |
| 时间压力 | 回合 10 分钟前 0；10/15/20/25/30 分钟门槛之后逐档 2/4/6/8/10 | 10 |
| 战略危害 | `min(核弹取消次数 × WarheadCancelScore, WarheadCancelMaxScore)`，结果夹在 0–10 | 10 |

SCP Combat Equivalent = `MainScpAlive + Scp0492Count / 3`。战斗总量为 Foundation + Chaos + 其他敌对战斗人员 + SCP Combat Equivalent；Foundation Combat Share 为 Foundation/总量（总量为 0 时按 1 处理）。战斗压力分段为占比 ≥50%:0，≥40%:3，≥30%:6，≥20%:10，≥10%:12，否则 14。Spectator Ratio 分段为 <10%:0，<20%:1，<30%:2，<40%:3，<50%:4，否则 6。

主波存活率依次对应失败分：>75% 为 0，>50% 为 4，>25% 为 8，>0 为 12，0 为 15。只读取已经完成存活观察、人数大于 0 的 NTF/MTF 主波；Chaos 不会参与失败评分或 Foundation Collapse Wave 语义。实际服务调用未提供 persistent adjustment，故当前默认 `PersistentAdjustment=0`；计算 API 支持未来显式传入该项，但 FDI 不写入它。

## 理论等级与控制上限

每档 6 个阈值从 L0 到 L5，最终取分数达到的最高阈值：

| 档位 | L0–L5 阈值 |
|---|---|
| E | 0, 18, 32, 48, 65, 82 |
| D | 0, 20, 34, 50, 67, 84 |
| C | 0, 22, 36, 52, 69, 86 |
| B | 0, 24, 38, 54, 71, 88 |
| A | 0, 26, 40, 56, 73, 90 |

这得到 `TheoreticalLevel`，随后由 `ControlEvaluator` 形成独立控制判断。威胁趋势比较当前 SCP 威胁与 300 秒前的已存结果：差值 ≤−5 为改善、≥5 为恶化；变化较小时当前威胁 ≥28 为高位停滞，否则稳定；历史不足则为 `INSUFFICIENT`。Foundation Combat Share ≥45/30/15% 分别为 STRONG/ADEQUATE/WEAK，低于 15% 为 CRITICAL。最近 Foundation 波的存活表现为 `WavePerformance`。最近 120 秒若敌方死亡（敌对人类加主 SCP）至少 3 且比 Foundation 死亡多至少 2，则动量偏基金会；反向条件成立则偏敌方。

控制信号将趋势改善、Foundation 强、良好 Foundation 波和正向动量各计一正项；趋势恶化/高位停滞、Foundation 弱/危急、失败/灾难波和负向动量各计一负项。满足任一条件即 COLLAPSE：Foundation 战斗人数为 0 且 SCP Threat 大于 0；或 Share <10%、趋势恶化/高位停滞且自然分数 ≥65；或最近两次 Foundation 波均灾难且趋势不是改善。否则负项至少 2 为 UNCONTROLLED；正项至少 2、负项为 0，并且趋势改善或 Foundation 强时为 ADVANTAGE；其余为 CONTROLLED。

控制状态并不重新计算分数，只给理论等级设上限：ADVANTAGE=2、CONTROLLED=3、UNCONTROLLED=4、COLLAPSE=5。`FinalLevel = min(TheoreticalLevel, ControlLevelCap)`。代码由最终等级生成 `DLRC-{PopulationTier}{FinalLevel}`，例如 `DLRC-A4`；M04 可在展示代码后附加 Active Crisis Tag，如 `DLRC-A4-BIO`，此标签不改变等级。

## 配置

| 配置键 | 默认值 | 类型与校验 |
|---|---:|---|
| `DlrcEvaluatorEnabled` | `true` | `bool` |
| `DlrcEvaluatorStartTimeSeconds` | `391` | `int`；实际调度正值最小归一为 1 秒 |
| `DlrcEvaluatorIntervalSeconds` | `30` | `int`；实际调度正值最小归一为 1 秒 |
| `DlrcZombieFullPressureCount` | `6` | 正整数；非法回退 6 |
| `DlrcThreatTrendWindowSeconds` | `300` | 正整数；非法回退 300 |
| `DlrcMomentumWindowSeconds` | `120` | 正整数；非法回退 120 |
| `DlrcWarheadCancelScore` | `5` | 非负有限数；非法回退 5 |
| `DlrcWarheadCancelMaxScore` | `10` | 非负有限数；低于单次分值时调整为单次分值 |
| `DlrcEvaluationHistoryCapacity` | `20` | 正整数；非法回退 20 |
| `DlrcResponseThresholdsE/D/C/B/A` | 见阈值表 | 每项须恰好 6 个有限、非负且非递减的数，否则整档回退默认 |

## 依赖、测试与校准缺口

快照来自 `SnapshotCollector`、M01 `RoundCoreState` 和 M02 `MajorWaveHistory`。M03 评估结果以 `EvaluationCompleted` 交给 M04；M04.5 只在合法的 `PERIODIC` 评估后结算；M05 和 M06 只消费同一 RoundId/EvaluationId 的正式结果。源码/API 契约见 [`Evaluation/`](../../../Evaluation/)、[API 参考](../API_REFERENCE.md)和[运行时契约](../RUNTIME_CONTRACTS.md)。

`Evaluation.Tests/Program.cs` 覆盖公式分段、档位阈值、控制上限、失败波次过滤、主波后重评、周期不漂移和无效结果。历史测试成绩见[`测试与验证`](../TESTING.md)，不代表本轮重新运行。L3–L5 的人口可达性、较小主波造成的波动，以及 Foundation=0 时触发 Collapse 的平衡仍待审查。D-LRC 评估局势，不保证特定事件出现，也不代替 Crisis Detector。
