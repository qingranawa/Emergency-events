# M05 — Event Director

M05 是声明式候选筛选、仲裁与生命周期协调框架，读取 M01–M04.5 已发布事实。它不会从事件卡自动生成角色、装备或玩法，也不负责事件执行器。

**状态：`PARTIAL`。** `EventDefinition`、候选合法性、来源选择、重验证、成本边界、O4 协议和第二槽位模型存在；当前插件将空的生产定义表传给 Director，未启动自动 Director cadence，也没有把 现有事件卡注册成可运行 Event Pack。

## 候选筛选与周期推进

`DirectorContext` 由同轮有效 D-LRC 评估、CrisisAssessment、FDI、M02 波次历史、可用人员、FacilityState 和 O4 selector 可用性组成。M05 不重算这些事实。EventDefinition 声明 EventId、显示名、SUPPORT/NON_SUPPORT 类别、来源、最低 `RequiredResponseLevel`、所需 Crisis Tags、按五档设置的 target/minimum 人数、启用状态、Priority、Weight 与地下设施要求。

资格检查先剔除关闭或定义不合法的候选，再核验 Evaluation 有效性/同轮、响应等级、Crisis Episode、人口计划、可用人员和 FacilityState。`RequiredCrisisTags` 是 AND：要求 BIO 与 SYS 的候选必须同时看到二者 Active。人口解析若 available ≥ target，按 target；若处于 minimum 与 target 之间且允许 downscale，按 available；少于 minimum 或不允许缩减时低于 target 则拒绝。候选/Selected 都只是计划，不代表玩家已生成。

专业响应在普通来源仲裁前优先检查。每个 Crisis Episode 的同一 `EventResponseLevel` 只可在成功 Commit 后消耗一次；候选、选择、准备或 Start 失败不消耗。普通 SUPPORT 只在合法的 Foundation/Chaos/GOI 候选间抽来源；每个来源的候选权重先取 `max(Weight × max(1, Priority))`，再乘来源配置权重及 FDI band 因子：LOW 时 Foundation×0.8、其他×1.2；HIGH 时 Foundation×1.2、其他×0.8；MEDIUM 不变。抽出来源后候选按 Priority 降序、Weight 降序、EventId 升序选出。NON_SUPPORT 只用同样的稳定优先序，不参与 FDI 仲裁。

若 Foundation 有多个普通 SUPPORT 合法候选，M05 可交给 M06 一个最多两项的 shortlist。M06 缺席时，该 O4-required SUPPORT 机会被跳过，不改由其他来源顶替。单候选不建立投票。O4 结果绑定 RoundId/CycleId/SessionId，M05 在启动和提交前仍须验证候选。

声明周期依次经过 `Evaluating → Selected → Prepared → Started → Committed → Completed`，失败时也可能进入 `Failed/RolledBack`。`TryStart` 会用最新 context 重新验证候选；`Commit` 同样需要最新 context，Professional Response 缺少该上下文时会被拒绝。Commit 成功前会执行 cost boundary；若随后失败并回滚，不扣成本，也不消费 Episode。当前 Plugin 使用默认 `NoOpEventCostBoundary`，尚无正式的世界资源消耗适配器。

第二槽位 NON_SUPPORT 不是 M06 的二选一 shortlist。Director 只会在第一 SUPPORT 已进入 Started、随后成功 Commit 后排程；DueAt 按 `ActualFirstSlotStartedAt + SecondSlotDelaySeconds` 计算，默认延迟 60 秒。所有 M05 事件（包括不同危机周期和第二槽位）进入 `Started` 至少间隔 120 秒；因此第二槽位到 DueAt 后若仍在全局冷却期内会保留 DueAt，直到冷却结束再启动。若第一事件未成功 Commit，就不会排程第二槽位。`SecondSlotFailurePolicy` 虽然在配置和枚举中声明了 `Skip/Independent`，但当前没有运行时代码读取该字段。第二槽位调度与 M03 的 30 秒评估周期分离，使用 DueAt 状态检查，不依赖 `Task.Delay`。

## 当前实现与配置

| 配置键 | 类型 | 默认值 | 实际作用 |
|---|---|---:|---|
| `EventDirector.Enabled` | `bool` | `false` | 默认不选择事件 |
| `EventDirector.CadenceSeconds` | `int` | `0` | 归一化为 ≥0；当前未接入自动周期启动器 |
| `EventDirector.SecondSlotDelaySeconds` | `int` | `60` | 归一化为 ≥1 秒 |
| `EventDirector.MaxLogEntries` | `int` | `256` | 至少 1 条的诊断历史容量 |
| `EventDirector.SecondSlotFailurePolicy` | enum | `Skip` | 配置与枚举已声明 `Skip/Independent`，但当前运行时代码没有读取该字段；第二槽位目前只会在第一 SUPPORT 成功 Commit 后排程 |
| `EventDirector.FoundationWeight` / `ChaosWeight` / `GoiWeight` | `double` | `1 / 1 / 1` | 有限正数保留，非正或非法值归零 |

`CadenceSeconds` 有字段和归一化，但当前 `Plugin` 的评估回调只拼接并保存 `LastContext`；源码中没有该值驱动的生产周期调度器，也没有生产调用 `TryCreateExplicitCycle`。测试 harness 的 `Enabled=true` 和显式调用只证明框架可被测试驱动，不代表线上自动触发。

生产注册表由 `new EventDirector(Array.Empty<EventDefinition>(), ...)` 创建。`Director/TestEvents/TestEventDefinitions.cs` 里的 fake definitions 仅用于测试且默认禁用。定义结构没有 per-definition `ExclusiveGroup`、冷却或正式最近事件历史过滤字段；Director 另有固定 120 秒的全局 M05 启动间隔。`RecentEventHistory` 和日志是不同数据，不能把它们写成已有事件去重策略。

## 依赖、异常与清理

主要类型包括 `EventDefinition`、`EventRegistry`、`EventCandidate`、`DirectorContext`、`EventEligibilityService`、`EventSelectionService`、`SupportSourceArbitrator`、`ProfessionalResponseTracker`、`EventPopulationResolver`、`EventDirector`、`EventDirectorRuntimeManager` 和 `EventDirectorScheduler`。Plugin 通过 `EvaluationCompleted` 接收评估，在同轮校验成功后拼接上下文；M05 不回写 M01–M04.5。

候选失效、RoundId/Evaluation mismatch、设施 Destroyed、人员降至 minimum 以下、Episode 改变、提交成本异常或 stale O4 结果都会拒绝或回滚。回合结束、低人口暂停、Restart、禁用、runtime cleanup 会释放 CurrentCycle、Busy 标志、DueAt 和 professional response 状态。日志默认有界保存 256 条。

## 验证与未完成工作

`Evaluation.Tests/Program.cs` 有 Eligibility、来源抽取、RequiredTags AND、专业响应消费、最新 context 重验、回滚、O4 shortlist 和 second-slot due 检查；`RuntimeHarness/DirectorRuntimeHarnessCommand.cs` 是隔离 probe。当前构建和 RuntimeHarness 限制见[测试与验证](../TESTING.md)。完整的正式 Event Pack 需要独立注册、玩家体验流程、装备/生成/退出/清理适配器及实服测试；文档模块本身不构成 Runtime Ready 或 Production Ready。

维护时新增的资格字段需要明确 AND/OR 语义和事实 owner；不能给 `CrisisTag` 增加 Severity。DD-05 继续规定 Blackout Incident 归 M05 生命周期管理、Incident 是玩法配置；DD-06 要求事件结果与原版 Winner/RoundEnd 分离。V1 MTF roster 仍待负责人审查结论，Eta-10、V2 新增 MTF、DD-01～07 边界见[未来计划索引](../../plans/README.md)。
