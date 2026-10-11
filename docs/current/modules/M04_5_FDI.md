# M04.5 — Facility Disorder Index（FDI）

FDI 用 0–100 的增量状态记录设施秩序变化，向管理员和研究提供可解释历史，并暂时参与 M05 普通 SUPPORT 来源的权重仲裁。FDI 不重新计算 D-LRC，不创建 Crisis，也不决定 Professional Crisis Response 资格。

**状态：`IMPLEMENTED`；权重与恢复平衡 `UNVERIFIED`。** 纯逻辑、事件去重、stock 去重、恢复 gate 和生命周期有测试；当前参数仍是 provisional，缺少真人回合校准。

## 初始化与周期结算

FDI 在活动回合开始时清空状态并确认开局人数达到 `FacilityDisorder.MinimumPlayers`（默认 16）。若活动回合人数降到该值以下，会不可逆暂停到本局结束。开局编制完成后延迟一次力量基线采样；玩家死亡、改职、进出和原版波次会通过合并回调刷新人员事实。该采样只是记录变化，不负责回合事件调度。

第一次有效 M03 `PERIODIC` 评估才初始化数值，窗口由首次成功评估前 120 秒和之前失败的首次评估时点决定。公式为：

```text
InitialFDI = clamp(InitialBase + CurrentStockAdjustment + RecentTransientDelta, 0, 100)
```

当前存量包括 MTF、Chaos、049-2、其他敌对力量、079 Tier、活动 Crisis 和核弹状态。近窗中的事件若已被当前存量表达，会从 `RecentTransientDelta` 去重；例如主波人数变化、049-2 出生和 Crisis transition 不应在同一初始化窗口重复计入。Combat death 是即时事实，保留为 transient。

后续只有成功的 `PERIODIC` 执行正式结算：

```text
NextFDI = clamp(PreviousFDI + NewEventDelta + OrderRecoveryDelta, 0, 100)
```

`POST_MAJOR_WAVE` 和 `MANUAL_RA` 可以观察输入，但不结算数值、不消费窗口。若 Evaluation、Snapshot、RoundId 或 CrisisAssessment 无效，保留 FDI 和待处理事件，且不前移 `LastProcessedAt` / `LastSettlementAt`。这避免坏输入让未结算事实永久消失。

| Band | 区间 |
|---|---:|
| LOW | 0–29 |
| MEDIUM | 30–59 |
| HIGH | 60–100 |

## 默认事件增量

正数代表 disorder 上升，负数代表 disorder 下降。所有值来自 `FacilityDisorderConfig`，都是有限数值；服务会在最终 settlement 将结果限制到 0–100。

| 事件或存量 | 配置键 | 默认值 | 说明 |
|---|---|---:|---|
| Foundation 被 SCP 击杀 | `FoundationKilledByScp` | +3 | Combat death transient |
| Foundation 被 Chaos 击杀 | `FoundationKilledByChaos` | +2 | Combat death transient |
| Foundation 被 hostile GOI 击杀 | `FoundationKilledByHostileGoi` | +2 | 配置存在；当前 death mapper 未产生此类 attacker delta |
| Foundation 击杀 hostile human | `FoundationKillsHostileHuman` | -2 | 当前 mapper 覆盖 Chaos hostile human |
| SCP 被消灭 | `ScpEliminated` | -3 | 主要 SCP 消灭事实 |
| MTF 新增/损失战斗人员 | `MtfGainPerCombatant` / `MtfLossPerCombatant` | -1 / +2 | 当前力量差异事件 |
| Chaos 新增/损失战斗人员 | `ChaosGainPerCombatant` / `ChaosLossPerCombatant` | +1 / -1 | 当前力量差异事件 |
| GOI 新增/损失战斗人员 | `GoiGainPerCombatant` / `GoiLossPerCombatant` | +1 / -1 | 配置预留；当前 runtime reconcile 只读 MTF/Chaos/049-2 |
| 049-2 新增/损失 | `GainPerZombie` / `LossPerZombie` | +1 / -1 | 新增量主要经角色/波次 reconcile 记录 |
| 079 Tier 上升/下降 | `Scp079TierIncreasePerLevel` / `Scp079TierDecreasePerLevel` | +2 / -2 | 乘以 Tier 差；SYS 同步切换时抑制重复 delta |
| 079 被移除 | `Scp079Removed` | -3 | SYS 同步转换时由 Crisis delta 表达，避免重复 |
| Crisis 激活/解除 | `CrisisActivated` / `CrisisResolved` | +3 / -4 | 每个标签的 transition；首次 assessment 无前态时不记录 |
| Warhead 解锁/倒数/取消/爆炸 | `WarheadUnlocked` / `WarheadCountdownActive` / `WarheadCancelled` / `WarheadDetonated` | +2 / +3 / -2 / +5 | 运行时转换检测器目前只记录倒数从 Active 变为非 Active、且尚未爆炸的取消增量（默认 -2）；其他三项仅有配置字段，未作为独立 transient 事件写入 |
| 阵营优势变化 | `FactionAdvantageChanged` | 0 | 只保留历史，不贡献增量 |

首次 stock 调整还会使用下表的独立系数。若状态被活动 Crisis 表达，对应 Crisis 状态不再重复计入；079/SYS、WAR/END 也有针对性去重。

| 当前存量项 | 配置键 | 默认值 |
|---|---|---:|
| MTF 人数 | `CurrentMtfPerCombatant` | -1/人 |
| Chaos 人数 | `CurrentChaosPerCombatant` | +1/人 |
| 049-2 数量 | `CurrentZombiePerUnit` | +1/只 |
| SCP 与其他敌对力量合计 | `CurrentHostilePerCombatant` | +1/人 |
| 有效且未由 SYS 表达的 079 Tier | `CurrentScp079Tier` | +2/Tier |
| 每项 Active Crisis | `CurrentCrisisPerActive` | +1/项 |
| 核弹 unlocked / countdown / detonated（WAR/END 未表达时） | `CurrentWarheadUnlocked` / `CurrentWarheadCountdownActive` / `CurrentWarheadDetonated` | +2 / +3 / 0 |

## MODEL D 被动秩序恢复

正常 `PERIODIC` 结算时，在已有静默窗口后才尝试恢复；每次恢复或新的普通事件 Delta 会重新开始窗口。它必须同时满足：恢复已启用、设施未 Destroyed、没有 Active Crisis、没有强敌优势、此结算没有普通事件 Delta，且静默窗口达到配置值。

强敌 gate 当前有两条判定：Chaos 人数 ≥4 且高于 MTF；或其他敌对力量 ≥8 且高于 MTF 的两倍。默认静默窗口 90 秒，HIGH/MEDIUM/LOW 的恢复增量分别为 -2/-1/0。低 Band 不产生负值；回合 End、低人口暂停、禁用和卸载取消 reconciliation 句柄并使过期 generation 回调失效。

## 完整配置索引

| 配置字段 | 默认值 | 类型 / 实际边界 |
|---|---:|---|
| `Enabled` | `true` | `bool` |
| `IsProvisionalBalance` | `true` | `bool`；标示参数尚非真人校准 |
| `MinimumPlayers` | `16` | `int`；小于 1 回退 16 |
| `InitialBase` | `50` | `double`；非有限值回退 50 |
| `InitialLookbackSeconds` | `120` | `int`；小于 1 回退 120 |
| `SettlementHistoryCapacity` / `EventHistoryCapacity` | `256` / `512` | `int`；小于 1 回退默认 |
| `LowMinimum` / `LowMaximum` | `0` / `29` | `double` band 边界 |
| `MediumMinimum` / `MediumMaximum` | `30` / `59` | `double` band 边界 |
| `HighMinimum` / `HighMaximum` | `60` / `100` | `double` band 边界 |
| `FoundationKilledByScp` / `FoundationKilledByChaos` / `FoundationKilledByHostileGoi` | `3` / `2` / `2` | `double` combat delta |
| `FoundationKillsHostileHuman` / `ScpEliminated` | `-2` / `-3` | `double` combat delta |
| `MtfGainPerCombatant` / `MtfLossPerCombatant` | `-1` / `2` | `double` force delta |
| `ChaosGainPerCombatant` / `ChaosLossPerCombatant` | `1` / `-1` | `double` force delta |
| `GoiGainPerCombatant` / `GoiLossPerCombatant` | `1` / `-1` | `double` force delta；runtime provider 未接入 |
| `GainPerZombie` / `LossPerZombie` | `1` / `-1` | `double` zombie force delta |
| `Scp079TierIncreasePerLevel` / `Scp079TierDecreasePerLevel` / `Scp079Removed` | `2` / `-2` / `-3` | `double` |
| `CrisisActivated` / `CrisisResolved` | `3` / `-4` | `double` |
| `WarheadUnlocked` / `WarheadCountdownActive` / `WarheadCancelled` / `WarheadDetonated` | `2` / `3` / `-2` / `5` | `double` |
| `FactionAdvantageChanged` | `0` | `double`；history-only |
| `OrderRecoveryEnabled` | `true` | `bool` |
| `OrderRecoveryQuietWindowSeconds` | `90` | `int`；夹在 30–600 秒 |
| `OrderRecoveryHighDelta` / `OrderRecoveryMediumDelta` / `OrderRecoveryLowDelta` | `-2` / `-1` / `0` | `double`；分别限制在 -10 至 0 |
| `CurrentMtfPerCombatant` / `CurrentChaosPerCombatant` / `CurrentZombiePerUnit` / `CurrentHostilePerCombatant` | `-1` / `1` / `1` / `1` | `double` stock 系数 |
| `CurrentScp079Tier` / `CurrentCrisisPerActive` | `2` / `1` | `double` stock 系数 |
| `CurrentWarheadUnlocked` / `CurrentWarheadCountdownActive` / `CurrentWarheadDetonated` | `2` / `3` / `0` | `double` stock 系数 |

各增量可配置有限正负值；非有限浮点值回退到默认值。Band 边界若倒置或重叠，全部恢复为 0–29、30–59、60–100。最终 FDI 值始终 clamp 到当前配置低、高端点（默认 0–100）。

## 源码、测试与缺口

Runtime observer 位于 [`FacilityDisorderRuntimeManager.cs`](../../../Disorder/FacilityDisorderRuntimeManager.cs)，结算模型位于 [`FacilityDisorderService.cs`](../../../Disorder/FacilityDisorderService.cs)，stock 公式见 [`FacilityDisorderStockCalculator.cs`](../../../Disorder/FacilityDisorderStockCalculator.cs)，恢复 gate 见 [`FacilityDisorderRecoveryDecision.cs`](../../../Disorder/FacilityDisorderRecoveryDecision.cs)。测试位于 `Evaluation.Tests/Program.cs` 的 FDI 公式、stock 去重、Recovery gate、无效评估保留和有界历史用例；加载后 probe 另见[测试与验证](../TESTING.md)。

源码与配置之间仍有几处差异：GOI 力量增减配置尚无对应的 runtime reconcile；`FoundationKilledByHostileGoi` 还没有 death mapper 写入；`WarheadUnlocked`、`WarheadCountdownActive` 和 `WarheadDetonated` 这三个 transient 配置目前没有状态转换写入，独立取消检测使用的是 `WarheadCancelled`。此外，`CurrentHostilePerCombatant` stock 合计 SCP、其他 hostile 和 hostile third party。配置键存在本身不能证明对应事实已接入生产链。
