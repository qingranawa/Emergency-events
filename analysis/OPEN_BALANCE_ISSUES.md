# Open Balance Issues

## BALANCE-001：D-LRC 评估与当前场上局面略有不合理

**记录日期：** 2026-09-09
**状态：** OPEN / PENDING BALANCE REVIEW
**类型：** 评分模型与战场语义的平衡问题，不是当前已确认的代码计算 Bug
**影响模块：** M03 D-LRC Evaluator；间接影响 M05 特定支援资格

### 问题主体

在一局 D 档对局中，当场上仍有 4 只主要 SCP 存活、有效人类约 6 名时，D-LRC 仍可能停留在 L2。由于当前特定支援要求至少 L3，这会让支援出现时间晚于直觉上合理的时点。

当前模型对“活人类数量很少”的表达主要依赖 Foundation 战斗占比、Spectator 比例、波次失败和时间压力，没有独立的“有效人类战斗力量不足”分项。因此“4 SCP 对 6 名人类”不会自动转换成一个固定的高压加分。

### 实服证据

匹配本问题的一次评估事实为：

```text
PopulationTier=D
StartingScpCount=4
MainScpAlive=4
FoundationCombatants=4
ChaosCombatants=1
ScientistsAlive=1
CurrentOnlinePlayers=24
EligibleSpectators=13
```

对应分项为：

```text
SCP Threat            = 30
Foundation Pressure   = 9
Reinforcement Failure = 8
Time Pressure         = 2
Strategic Hazard      = 0
Natural Total         = 49
Effective Total       = 49
Theoretical Level     = 2
Final Level           = 2
```

D 档当前阈值为：

```text
L0=0, L1=20, L2=34, L3=50, L4=67, L5=84
```

因此 `49 < 50`，当前 L2 是代码严格执行现有阈值的结果。日志证据位于隔离服 `LocalAdmin Log 2026-09-09 09.03.55.txt` 的对应 `EvaluationDetail` 记录；评分实现见 [`Evaluation/ResponseScoreCalculator.cs`](../Evaluation/ResponseScoreCalculator.cs)，阈值定义见 [`Evaluation/EvaluationOptions.cs`](../Evaluation/EvaluationOptions.cs)。

### 当前判断

评估器和等级解析器当前没有发现算术错误或越过阈值的实现错误。问题在于现有评分规划可能偏保守，尤其是：

1. 主 SCP 存活和满血在当前分配下最多直接贡献 30 分；079 和 049-2 的压力是另外的分项。
2. 人类剩余数量没有作为独立压力项，具体阵营构成会明显改变结果。
3. D 档 L3 门槛为 50；同样的 49 分在 E 档已经会进入 L3。
4. 危机标签不会自动抬高 Global D-LRC；L3 是评分结果，不是“有 SCP 就自动激活”的危机等级。

### 待决定事项

后续平衡调整前，需要先决定目标语义：

- 如果“4 只 SCP 对 6 名人类”应立即解锁 L3，则需要增加有效人类战斗力量不足的表达，或重新校准 D 档 L3 门槛。
- 如果 L3 必须同时要求波次失败、时间压力、079/049-2 或其他压力，则当前 L2 可以保留，但需要把这一点写进正式规则，避免实服验收时产生歧义。
- 单纯把 D 档 L3 从 50 降到 49，只能解决接近 10 分钟、已有波次失败的临界情况；如果目标是在首次 06:31 评估时就进入 L3，仍需要更大的模型调整。

### 暂不执行

本问题暂不修改 D-LRC 权重、阈值或 M05 资格条件。后续应使用更多固定时间点和不同人类构成采集实服数据，再确定是改阈值、改分项，还是增加明确的场景规则。
