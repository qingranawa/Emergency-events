# Emergency Events

Emergency Events 是为 **SCP: Secret Laboratory** 与 EXILED 构建的服务端插件。项目按模块记录回合状态、增援事实、局势评估、危机与设施秩序，并为后续事件选择和角色能力提供运行时框架。

> **开发计划：下一次大规模集中开发将在 2027 年 1 月 19 日之后进行。**

## 当前实现

- **回合与局势模块（M01–M04.5）**：管理开局人口档位与编制，接入原版主要增援波次，计算 D-LRC、危机状态和 Facility Disorder Index（FDI）。
- **事件选择（M05–M06）**：包含声明式 Event Director 和 O4 投票面板框架。当前生产 `EventDefinition` 表为空，自动事件周期未接通，正式事件卡尚未注册为可运行事件。
- **角色能力（M07）**：实现开局角色变体、技能、Badge/HUD 与部分 SCP 增强；若干能力仍受游戏 API 限制或需要隔离服验证。

仓库中的 45 张正式事件卡属于设计规格。M08 Spawn Presentation 目前仅列入未来计划。开发状态、各模块的验证范围和待决事项以文档索引为准。

## 从这里开始

| 内容 | 文档 |
|---|---|
| 全部文档与权威来源索引 | [docs/README.md](docs/README.md) |
| 当前实现、架构、运行时契约与路线图 | [docs/current/README.md](docs/current/README.md) |
| M01–M07 模块技术规格 | [docs/current/modules/README.md](docs/current/modules/README.md) |
| 事件卡、批准决定与玩法设计规范 | [docs/events/README.md](docs/events/README.md) |
| 未来开发优先级、暂停事项及 M08 规划 | [docs/plans/README.md](docs/plans/README.md) |
| 测试命令与验证边界 | [docs/current/TESTING.md](docs/current/TESTING.md) |

发生冲突时，DD-01～07 决定已批准的设计边界；运行时契约说明模块承诺；当前源码与测试说明可验证的实现状态。设计文档、测试通过或模块状态标记都不能单独证明生产服验证完成。

## 构建与测试

插件项目目标为 **.NET Framework 4.8**、x64，并使用 EXILED 9.14.2。构建插件前，需让 `SL_REFERENCES` 指向与目标服务器版本匹配的 SCP:SL `Managed` 程序集目录：

```powershell
$env:SL_REFERENCES = "C:\path\to\SCPSL_Data\Managed"
dotnet build .\EmergencyEvents.csproj -c Release
```

纯逻辑测试项目目标为 .NET 8，可在不启动游戏服务器的情况下运行：

```powershell
dotnet run --project .\Evaluation.Tests\Evaluation.Tests.csproj -c Release
```

`Evaluation.Tests` 是自定义控制台测试套件，使用 `dotnet run` 执行。隔离服 RuntimeHarness、正式插件构建和客户端验证的要求见[测试与验证](docs/current/TESTING.md)。逻辑测试结果不等同于插件已在目标服务器加载，也不代替真人客户端验证。

## 仓库结构

| 路径 | 内容 |
|---|---|
| `RoundCore/`、`Reinforcement/` | 开局状态、人口档位、角色编制与原版增援接入 |
| `Evaluation/`、`Crisis/`、`Disorder/` | D-LRC、危机评估和设施秩序状态 |
| `Director/`、`O4/` | 事件候选选择与 O4 人类选择层 |
| `RoleVariants/` | 开局角色变体、技能、身份呈现与 SCP 增强 |
| `Runtime/`、`Plugin.cs` | 插件启动、模块协作和回合生命周期接线 |
| `Evaluation.Tests/` | 纯逻辑与策略测试 |
| `RuntimeHarness/` | 隔离服务器运行时探针 |
| `docs/` | 现行实现、事件设计、研究、计划与历史索引 |
