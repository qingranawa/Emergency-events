# Emergency Events 开发文档

这套文档描述当前工作树中的 Emergency Events 真实架构、公开契约和扩展边界。它面向维护者、未来的 Coding Agent 和 Event Pack 开发者，不是玩家宣传页。

## 模块状态

| 模块 | 当前状态 | 说明 |
| --- | --- | --- |
| M01 — Round Core | READY | 回合资格、人口锁定、生命周期边界和开局 SCP 物种抽取规则。 |
| M02 — Reinforcement Integration | READY | 保留原版 Primary Wave，补充人数上限、Mini-Wave 策略和波次事实。 |
| M03 — D-LRC Evaluator | LOGIC READY / BALANCE PENDING | 纯逻辑和接口已实现；人口可达性、L3/L4/L5 分布和 `BALANCE-001` 仍需后续验证。 |
| M04 — Crisis System | READY | Active/Inactive 危机与 Episode 模型。 |
| M04.5 — Facility Disorder | LOGIC READY / BALANCE PENDING | FDI 结算和去重已实现，秩序恢复参数仍需真人数据校准。 |
| M05 — Event Director | FRAMEWORK READY / PRODUCTION EVENT PACK NOT STARTED | Director、资格判断和运行时安全边界已实现，正式事件未注册。 |
| M06 — O4 Panel | CORE IMPLEMENTED / LIVE VALIDATION PENDING | 动态 O4 observer decision layer、单 Hint 面板、临时客户端投票通道、M05 shortlist 边界和生命周期清理。 |

## 阅读顺序

- [Architecture](ARCHITECTURE.md)：模块调用链、状态所有权和边界。
- [API Reference](API_REFERENCE.md)：当前类、接口、字段和生命周期契约。
- [Event Pack Development](EVENT_PACK_DEVELOPMENT.md)：未来新增事件的步骤和禁止事项。
- [Runtime Contracts](RUNTIME_CONTRACTS.md)：回合状态、危机、FDI、波次和 Director 的运行规则。
- [Testing](TESTING.md)：自动化、RuntimeHarness、隔离服和真人验证的区别。

`analysis/BALANCE_ANALYSIS_PHASE1.md` 及其 CSV 是 2026-08-27 的历史离线分析归档，所有结果均为模拟数据；它们不代表当前实现，当前行为以源码和本目录中的现行契约文档为准。
- [Roadmap](ROADMAP.md)：未决定事项和明确延期事项。

## 核心原则

1. Population Tier、D-LRC Response Level 和 Crisis Tag 是事件资格的三个独立维度。
2. Crisis 只有 Active/Inactive，不拥有独立 Severity。
3. M02 不重实现原版阵营、职业组成、装备、选择或出生流程。
4. M05 只消费 M01–M04.5 已发布事实，不重复计算上游状态。
5. Event Pack 负责执行，不能自行重算 D-LRC、Crisis、Population Tier、FDI 或资格。
6. 任何 provisional 行为都必须继续保持显式标记，不能写成已完成的正式规则。

M06 的详细边界、客户端命令和真人验证限制见 [O4 Panel](O4_PANEL.md)。

## 当前开放平衡问题

- [BALANCE-001：D-LRC 评估与当前场上局面略有不合理](../analysis/OPEN_BALANCE_ISSUES.md)：记录了“4 只主要 SCP 对约 6 名人类仍可能为 D-LRC L2”的实服证据。该问题目前是 `OPEN / PENDING BALANCE REVIEW`，不代表评估器存在已确认的算术错误。
