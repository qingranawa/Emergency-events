# M02 — Reinforcement

M02 在原版主要增援波次周围执行边界策略并记录可供 D-LRC、Crisis 和 FDI 使用的事实。阵营选择、Influence、Respawn Token、原版计时器、候选挑选、兵种装备和出生流程仍归 SCP:SL 原版所有。

**状态：`IMPLEMENTED`。** 主要波次数量 cap、Mini-Wave 取消、实际到场记录、存活观察和一次性计时器扩展均有代码与纯逻辑覆盖。原版计时和 Dead Man’s Switch 的实服交互未在本工作区验证。

## 一次主要波次的实际时序

原版到达选择重生阵营的阶段时，M02 不拦截 `SelectingRespawnTeam`，也不重排候选。进入 `RespawningTeam` 时，若这是配置要求取消的 Mini-Wave，M02 设置 `ev.IsAllowed = false` 并清除暂存的主波事实；否则只对原版 `NtfWave` 或 `ChaosWave` 将 `MaximumRespawnAmount` 限制为“原版上限”和锁定人口档位 cap 的较小值。它不增加原版计划人数。

只有原版流程实际完成后，M02 才检查候选玩家是否已连接、存活且属于目标阵营，并用实际成功出生人数建立波次记录。零人或改职失败的波次不会生成完成事件。约 120 秒后再观察成员存活数，供 M03 计算波次表现；玩家死亡、离开、复活/重生均按成员 ID 和阵营身份更新记录。一次波次只发布一次 `MajorWaveCompletedEvent`。

成功的主要 NTF/Chaos 波次可以在原版 timer reset/recalculation 之后，对当前计时器的 `TimePassed` 作一次调整，从而延长下一次主要波剩余等待时间。默认出生阵营加 60 秒、对方加 15 秒；波次阵营不同，两项会相应交换。应用前要确认原版 timer reset 已发生，最多重试 3 次、每次相隔 0.1 秒。该增量不写入下一波基础 interval，也不对 Mini-Wave、零人波次或未完成波次执行。

## 人数 cap 与配置

cap 是最大值，不是期望人数。筛选后的实际出生数不会超过原版 `MaximumRespawnAmount`，也不会超过下表 cap。

| 档位 | cap |
|---|---:|
| E | 6 |
| D | 6 |
| C | 8 |
| B | 14 |
| A | 18 |

| 配置键 | 类型 | 当前默认值 | 有效范围或归一化 |
|---|---|---:|---|
| `ReinforcementEnabled` | `bool` | `true` | 关闭后 M02 不干预、也不记录波次 |
| `DisableMiniWaves` | `bool` | `true` | 仅在 `RespawningTeam` 边界取消 Mini-Wave |
| `PrimaryWaveCaps.E/D/C/B/A` | `int` | `6/6/8/14/18` | 逐档上限，低于 0 的值按 0 处理 |
| `SpawningFactionTimerExtensionSeconds` | `int` | `60` | 0–300 秒；非法值回退 60 秒 |
| `OpposingFactionTimerExtensionSeconds` | `int` | `15` | 0–300 秒；非法值回退 15 秒 |

主要 cap 通过 `Config.PrimaryWaveCaps` 读取 M01 锁定档位。项目源码没有覆盖或设置 Influence、Respawn Token、阵营权重或原版波次基础间隔的其他 M02 配置项。

## 波次事实与 Dead Man’s Switch

`MajorWaveHistory` 保存 `CurrentWave`、`LastMajorWave`、`PreviousMajorWave` 和有界记录，默认容量 256、最小 2；WaveId 去重。每条 `MajorWaveRecord` 包含阵营、锁定人口档位、实际出生数、成员 ID、开始/完成时间、出生时 SCP Combat Equivalent、存活观察结果，以及定时器扩展和 POST_MAJOR_WAVE 的单次发布标记。记录只描述发生过什么，不直接宣布本次波次“成功”。

源码中没有 M02 专属的 DMS 计时器、状态机或控制权。项目的 [SCP:SL 回合循环研究](../../research/phase9/SCP_SL_ROUND_LOOP.md) 汇总了 Dead Man’s Switch 作为原版重生耗尽后自动残局流程的资料；插件不得拦截、延期、取消或重置它。M02 的 Mini-Wave 开关是其自身策略，可能改变原版可观察到的波次节奏；该策略与 DMS 之间的实际版本行为关系尚未实服验证，不能声称“完全无影响”。

## 依赖、失败处理与清理

`Plugin` 将 `RespawningTeam`、`RespawnedTeam`、`WaveManager.OnWaveSpawned`、玩家死亡/离开/出生 Hook 交给 `ReinforcementManager`。M03 消费完成波次与延迟存活数据，M04 的 CON 只把 Foundation/MTF 主要波视为 containment checkpoint；Chaos 波留在历史里，但不成为 Foundation 的收容检查点。M07 只分配开局角色，不接管中途波次。

无效 timer、未知波次、原版处理先行拒绝、找不到已生成 Wave 对象或关闭扩展时都按原因跳过扩展。重置、低人口暂停、禁用、回合结束及卸载清理 pending wave、timer work item 和波次历史；计时扩展与存活观察都有去重保护。

## 验证与约束

纯逻辑测试位于 `Evaluation.Tests/Program.cs`（cap、Mini-Wave 边界、原版 selection 保留、timer extension 条件、wave history、去重和 survivor 语义）。`RuntimeHarness` 的 wave probe 能检查已载入实例中的波次事实，但需要隔离服；真人选择、真实出生、原版 timer reset 与 DMS 仍需 matching dedicated server 验证。测试入口和验证层级见[测试与验证](../TESTING.md)及[`ReinforcementManager.cs`](../../../Reinforcement/ReinforcementManager.cs)。

cap 只限制人数，不是配额。M02 不调用 ForceWave，也不接管原版候选、阵营决定或 DMS；计时增量只会在原版主波完成并重置计时器后施加。
