# 当前规范与实现参考

**状态：**现行文档入口。实现以当前源码和测试为准；规范性运行时规则以运行时契约为准。

## 权威文档

| 文档 | 职责 |
|---|---|
| [Badge 可见性矩阵](BADGE_VISIBILITY.md) | 角色 Badge 策略及隔离服验收场景。 |
| [Hint 渲染样例](HINT_RENDER_SAMPLES.md) | 由展示代码生成的 M07 与 O4 样例。 |
| [M01–M07 模块技术文档](modules/README.md) | 按模块查找源码行为、配置、调用链、失败处理、清理和验证边界；M07 细节另有专题拆分。 |
| [RUNTIME_CONTRACTS.md](RUNTIME_CONTRACTS.md) | 规定模块状态所有权、运行时契约、边界、失败处理与清理语义。 |
| [ARCHITECTURE.md](ARCHITECTURE.md) | 说明系统总览、模块关系与主要数据流；细节以运行时契约为准。 |
| [API_REFERENCE.md](API_REFERENCE.md) | 记录当前公开类型、接口、字段与 API 使用边界。 |
| [TESTING.md](TESTING.md) | 说明验证层级、命令及每种验证能证明和不能证明的内容。 |

## 现行运营与待决事项

| 文档 | 状态与边界 |
|---|---|
| [O4_PANEL.md](O4_PANEL.md) | 说明 M06 已有实现；详细运行时事实仍以运行时契约和源码为准。 |
| [BALANCE_TELEMETRY.md](BALANCE_TELEMETRY.md) | 记录已实现的遥测格式与用途；数据收集不等于平衡验证已经完成。 |
| [OPEN_BALANCE_ISSUES.md](OPEN_BALANCE_ISSUES.md) | 汇总待审平衡问题及事件设计、地点歧义；不表示已确认存在代码缺陷。 |
| [ROADMAP.md](ROADMAP.md) | 记录 Pending Design / Deferred by Design；不代表已批准策略，也不补齐未定契约。 |

未来模块、待批准方向和开发优先级的统一入口见[未来开发计划](../plans/README.md)；本路线图继续记录现行实现中的待决设计与技术缺口。

M01–M07 的模块边界与 M08 的预留状态，以当前运行时契约、架构文档和源码为准。本索引不复制模块状态表，避免形成第二份容易过期的权威清单。
