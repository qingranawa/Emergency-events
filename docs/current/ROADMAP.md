# 路线图

以下事项仍处于 `PENDING DESIGN` 或 `DEFERRED BY DESIGN`，尚未成为已实现规则。最终策略须按正式规格变更确定。

## 待定设计（PENDING DESIGN）

1. D-LRC population-tier reachability。
2. Small 主要 Wave failure volatility。
3. Foundation=0 时的 Collapse semantics。
4. FDI Order Recovery（MODEL D 已实现；默认参数仍需真人数据校准）。
5. Low Population Debounce。
6. Director Cadence。
7. 事件 Intensity、ExclusiveGroup 和 overlap rules。
8. GOI Alignment 与正式 runtime source。
9. Crisis Episode Resolve Debounce。
10. Formal 事件包 的事件内容、执行器和生产配置。

### D-LRC 平衡

当前阈值用于验证逻辑和接口，尚未完成平衡校准。后续需核对各人口档位的可达性、L3/L4/L5 分布、小型主波带来的波动，以及 Foundation=0 时 Collapse 的含义。

开放记录 [BALANCE-001](OPEN_BALANCE_ISSUES.md) 跟进一项实服观察：“4 只主要 SCP 对约 6 名人类时，等级仍可能停留在 L2。”这表示评分语义需要复核，尚不能据此认定计算有误。负责人确定规则前，阈值保持现状。

### FDI 秩序恢复

FDI 采用增量结算，并已加入可配置的 MODEL D 被动恢复。恢复参数仍需真人数据校准；这项调整不改变 D-LRC 阈值和评分公式。

### 低人口防抖

当前按单次运行时观察判断低人口。人数低于最低值后，本局会不可逆暂停；恢复人数后的防抖时长仍待设计。

### 调度器周期

M05 Scheduler 与 M03 30 秒 PERIODIC 独立。正式 Director Cadence 尚未确定，当前默认不自动创建生产事件周期。

### GOI 阵营关系

GOI Detector 会读取 `HostileThirdPartyActive`、第三方战斗人数、D-LRC FinalLevel 和 Foundation 劣势；正式的 GOI runtime provider 仍处于 `INTERFACE READY / PROVISIONAL`。GOI Crisis 激活本身不会让 GOI 来源事件自动取得资格。

## 事件设计与阵容审查

47 张正式卡及其实现前置见[事件文档索引](../events/README.md)。这些卡片属于设计资料，尚未注册为事件包，也不表示已达到 Runtime Ready、Production Ready 或通过实服验证。未来方向、优先级、暂停事项和 M08 预留计划集中列在[未来开发计划](../plans/README.md)；本路线图记录当前实现中的设计决策和技术缺口。DD-01～07 以[负责人决定记录](../events/catalog/EVENT_DESIGN_DECISIONS.md)为准。

## M06 O4 面板

M06 已实现核心面板和二选一选择层，包含动态 Spectator/Overwatch 资格、单 Hint、客户端 `o4vote` 输入、M05 shortlist/TIE/NO_O4 边界、有界会话和生命周期清理。它没有 GUI/canvas、正式事件包，也不控制事件执行器。

仍需真人验证客户端 Hint 的位置和刷新体验、命令可达性、观察者断线或复活时的投票资格变化、动态加入时的角色转换、票数显示、VoteDuration/HintDuration，以及实服日志中的选择和跳过流程。VoteDuration 默认 20 秒、Refresh 默认 1 秒、Hint 默认 1.3 秒，三项目前都属 provisional。M06 禁用、低人口暂停或运行时不可用时，M05 的 `HasO4Selector=false` 仍是合法状态；没有合格 O4 时，O4-required SUPPORT 会跳过当前支援机会。

## 设计变更规则

任何未来变更都必须同步更新架构、API、运行时契约、测试和本路线图，并明确区分现行实现与 provisional 方案。事件包、M06 和平衡调整不能通过文档先行伪装成已完成能力。
