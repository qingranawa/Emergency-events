# M04 — Crisis

M04 在每次合法 D-LRC 评估后，以无状态检测器读取同一份快照，维护 BIO、SYS、CON、SEC、GOI、WAR、END 七类危机事实及其 Episode 生命周期。危机标签描述当前局势，不附带通用 Severity，也不重新计算 D-LRC。

**状态：`PARTIAL`。** BIO、SYS、CON、SEC、GOI、END Detector 已接入；WAR 在当前默认配置中关闭。GOI 的上游敌对第三方事实仍为 `INTERFACE READY / PROVISIONAL`，CON 检查和 END 地表僵持也受快照事实完整性约束。

## 评估与 Episode

M04 不单独计时或独立轮询。`CrisisManager.Evaluate` 只消费 M03 发布的同轮、有效 `DlrcEvaluationCompletedEvent`，并拒绝 RoundId 不符或已处理的 EvaluationId。因而首次检查、默认每 30 秒 `PERIODIC` 检查、主波后 `POST_MAJOR_WAVE` 检查及 RA `MANUAL_RA` 检查，都沿用 M03 的触发频率。

每个 Detector 每次返回 Active/Inactive 和 metrics。`Inactive → Active` 时生成新的 EpisodeId；连续 Active 保持同一 Episode，不重复激活；`Active → Inactive` 结束旧 Episode；再次激活生成新 ID。`CrisisAssessment` 同时给出 `ActiveTags`、`ActivatedTags`、`ResolvedTags` 和 `EpisodeIds`。回合结束、重启、等待玩家或禁用时，全部 Episode 与 Detector 跨评估状态清空。没有 debounce；状态可能在相邻评估间直接切换。

## 检测条件与来源

| Tag | 实际输入与激活条件 | 解除/状态规则 | 频率和限制 |
|---|---|---|---|
| BIO | `RoundSnapshot.Scp0492Count` 大于等于锁定人口档位阈值；默认 E/D=3、C/B=4、A=5 | 低于相同阈值即在下次评估解除；仅代表丧尸数量事实 | 每次 M03 评估；不读取环境污染，也不把普通 SCP-049 当作 049-2 数量 |
| SYS | SCP-079 存在、Tier 有效且 Tier ≥3 | 079 消失、Tier 无效或降至 3 以下即解除 | 每次 M03 评估；无 079 环境控制的其他独立标记 |
| CON | 至少有两条已完成 Foundation/MTF 主波且第二波基线有效；以第二波完成时 SCP Combat Equivalent 为基线，每个 300 秒检查点要求当前值至少下降 1 | 通过检查点把失败 streak 归零；单次失败令 streak 加 1，streak >0 时 Active；第二波/基线不可用则重置跟踪并解除 | 仅 Foundation/MTF 波，Chaos 永不成为 checkpoint；检查只在下一次 M03 评估运行，过期时不会补跑所有漏掉的 checkpoint |
| SEC | 有 `MainScpAlive`、Chaos 战斗人员或第三方敌对战斗人员之一，且 Foundation 战斗人数 ≤ 本档阈值；默认 E=1、D/C=2、B=4、A=5 | 敌对威胁消失，或 Foundation 人数超过阈值即解除 | 每次 M03 评估；049-2 数量不直接列为此检测器的 threat flag |
| GOI | `HostileThirdPartyActive`、第三方战斗人数 >0、`FinalLevel ≥3`，且 FoundationStrength 为 WEAK/CRITICAL | 任一输入不成立即解除 | 每次 M03 评估；生产第三方 provider 仍为 provisional，不应声称已可靠识别目标服 GOI |
| WAR | 仅在 `CrisisWarEnabled=true` 时注册；检测器在未爆炸且 `WarheadUnlocked=true` 时就返回 Active | 爆炸或锁定状态为 false 时解除 | 当前默认关闭；Detector 即使配置开启，也没有验证 GOC “启动核弹”来源，且源码并不要求 `WarheadActive=true` |
| END | Warhead 已爆炸且有 `WarheadDetonatedAt`；地表同时存在至少两个敌对阵营/类别形成僵持，并持续 300 秒 | 没有爆炸事实、时间戳缺失或僵持中断就重置持续时间并解除 | 每次 M03 评估；依赖 M03 的实际爆炸时间和地表人数组成快照 |

CON 的 SCP Combat Equivalent 是 `MainScpAlive + Scp0492Count / 3`。检测器在第二条 Foundation 波完成时建立基线；到点后若当前值 `<= baseline - 1` 算通过并以当前值更新下一检查点基线，否则失败 streak 加一。因为调用受评估触发约束，300 秒是逻辑间隔，不表示定时器能在某一秒精确触发。

END 的僵持组条件是 Foundation 与 Chaos/SCP/其他敌对者冲突，或 Chaos 与 SCP/其他敌对者冲突，或 SCP 与其他敌对者冲突；要求至少两个类别有人在 Surface。它不代表原版已宣布回合结束，也不会强制宣布 winner。

## 配置与设计一致性

| 配置键 | 类型 | 默认值 | 实际规则 |
|---|---|---:|---|
| `CrisisSystemEnabled` | `bool` | `true` | 是否在插件中创建危机评估器 |
| `CrisisWarEnabled` | `bool` | `false` | 是否将 WAR Detector 注册到集合 |
| `CrisisBioThresholdsE/D/C/B/A.ActivationThreshold` | `int` | `3/3/4/4/5` | BIO 的每档 049-2 数量阈值；要求 >0，否则回退各自默认 |
| `CrisisSecurityThresholdsE/D/C/B/A.ActivationThreshold` | `int` | `1/2/2/4/5` | SEC 的每档 Foundation 人数阈值；要求 ≥0，否则回退默认 |
| `CrisisContainmentCheckpointSeconds` | `int` | `300` | CON 检查间隔，必须 >0，否则回退 300 |
| `CrisisContainmentEquivalentReduction` | `double` | `1` | CON 最低下降量，必须是有限正数，否则回退 1 |
| `CrisisEndActivationSeconds` | `int` | `300` | END 连续僵持时长，必须 >0，否则回退 300 |

**WAR 设计一致性待确认：** 正式文档边界要求等候 GOC 开启核弹的可靠事实；当前配置默认确实关闭。若有人直接启用配置，现有 Detector 会把“解锁但未爆炸”视为 Active，即使倒数未开始；M03 快照没有可靠区分 Manual、DMS 与 GOC 来源的字段。不能把“默认关闭”表述为 WAR Detector 已安全支持 GOC 行为，也不能在文档中建议线上打开。

## 所有权、错误与测试

`CrisisManager` 管 Episode、processed EvaluationId 和当前/前次 assessment；BIO/CON/SEC/END Detector 只使用配置及 `CrisisState` 所需的跨评估观测。SYS、GOI、WAR 不拥有独立历史状态。处理容量为 512 个 EvaluationId；回合清理会清空该集合。无效上游评估、重复 ID、RoundId mismatch 时返回当前 assessment，不改变 episode。

测试位于 `Evaluation.Tests/Program.cs` 的 Crisis detector、Episode、CON checkpoint、END 持续时间和 dry-run 诊断用例。`TryDiagnose`、CON checkpoint 和 END simulation 默认在状态副本工作；诊断不能伪装成服务器实际状态。Hook、参数构建和状态来源见 [`CrisisManager.cs`](../../../Crisis/CrisisManager.cs)、[`Plugin.cs`](../../../Plugin.cs) 及 [API 参考](../API_REFERENCE.md)。

新增危机仍由 Detector 提供事实、由单一 Episode owner 管理生命周期，不另设 severity，也不把 Crisis Tag 直接当作事件权限。DD-04 规定的附加事实与 AnyOf 资格形式尚未在 M05 实现；当前多个 `RequiredCrisisTags` 按 AND 判断。
