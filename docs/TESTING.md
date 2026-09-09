# Testing

## 测试层级

| 层级 | 能证明什么 | 不能单独证明什么 |
| --- | --- | --- |
| Logic / Unit Tests | 纯函数、契约、边界、去重和生命周期。 | EXILED 真实事件是否一定触发。 |
| Deterministic Simulation | 939 随机候选、权重、人口和长运行容器边界。 | 真人行为与服务器钩子。 |
| RuntimeHarness | 已加载插件内的 Runtime Adapter、Director、FDI 生产链路。 | 真人击杀、真实玩家选择和最终平衡。 |
| Isolated Server Runtime | DLL 加载、LocalAdmin/服务器日志、RuntimeHarness 命令和异常情况。 | RemoteAdmin 客户端体验和真人回合平衡。 |
| Live Player Validation | 真实客户端、真实玩家、真实 EXILED 事件钩子和视觉结果。 | 不能被自动化测试替代。 |

## 当前基线

这是当前 `main` 基线加本次工作树修正的测试基线，不是永久 API 合同：

- M01：3/3。
- M02：25/25。
- M03：43/43。
- M04：38/38（其中包含 WAR runtime 开关、Balance Telemetry 运行观察、成熟波次、写入开关和 JSON 安全测试）。
- FDI：35/35（包含首次存量去重、失败恢复、Recovery、资源边界、生命周期突发合并和管理员禁用测试）。
- M05：49/49（包含 Professional Commit 最新 Context 和成本失败回归）。
- M06：当前设计修正后 32/32，RuntimeHarness 另行验证。
- Total：当前修正后 225/225 PASS。
- Release Build：PASS，Warnings=0，Errors=0。
- Isolated Runtime：PASS。
- Live Player Validation：PENDING。

Balance Phase 2A 新增 Recovery 与 Telemetry 测试，覆盖静默窗口、Band、正向事件重置、危机/强敌/核毁 Gate、普通 Delta 互斥、回合清理、官方 Evaluation 只读采集、JSONL 隐私、控制字符转义、成熟波次记录和长运行有界性。Telemetry 只作为 observer，真人回合数据仍需单独验证。

M01 还包含 10,000 次 SCP 角色模拟：SCP-939 最多出现 2 次，其他 SCP 角色不重复；当前固定种子结果为 Double939Count=2017，Non939Duplicates=0，TotalScpPerRound 始终为 3。

## 常用命令

在仓库根目录执行：

```powershell
dotnet clean .\EmergencyEvents.csproj -c Release
dotnet clean .\RuntimeHarness\RuntimeHarness.csproj -c Release
dotnet clean .\Evaluation.Tests\Evaluation.Tests.csproj -c Release
dotnet restore .\EmergencyEvents.csproj
dotnet restore .\RuntimeHarness\RuntimeHarness.csproj
dotnet restore .\Evaluation.Tests\Evaluation.Tests.csproj
# 在当前 shell 中将 SL_REFERENCES 设置为本机 SCP:SL 的 Managed 引用目录
dotnet build .\EmergencyEvents.csproj -c Release
dotnet build .\RuntimeHarness\RuntimeHarness.csproj -c Release
dotnet build .\Evaluation.Tests\Evaluation.Tests.csproj -c Release
dotnet run --project .\Evaluation.Tests\Evaluation.Tests.csproj -c Release --no-build
```

构建需要真实的 SCP:SL Managed 引用；请在当前 shell 中将 `SL_REFERENCES` 指向本机的该目录。不要把 Clean 后缺少本地程序集误判为 Gameplay 回归。

## RA 命令

根命令注册为 `EmergencyEvents`，别名为 `ee`，执行通道是 RemoteAdmin，不是 LocalAdmin 游戏控制台。当前语法包括：

```text
ee status
ee health
ee modules
ee module <round|reinforcement|dlrc|crisis|disorder|fdi>
ee round state
ee wave state|current|last|previous|timers|cap|survival
ee wave history [count]
ee wave history <waveId> detail
ee dlrc state|evaluate|stage|breakdown|control|snapshot
ee dlrc stage full|raw
ee dlrc history [count]
ee crisis state|list|<tag>|check <tag>
ee disorder state|events|explain|history [count]
ee fdi state|events|explain|history [count]
ee o4 status
```

`ee test ...` 只用于受权限保护的 dry-run/验证入口，不能把测试命令当作正式 Event Pack。

LocalAdmin 出现 `Command ee does not exist!` 通常表示命令发到了错误通道；它不能证明 RemoteAdmin parser 失败。

## RuntimeHarness

当前已存在：

- `DIRECTOR_RUNTIME_PROBE`：验证 Scheduler/Context 解耦、显式周期、Event #2 DueAt、清理、低人口暂停、随机来源和生命周期边界。
- `FDI_RUNTIME_PROBE`：验证事件生产、06:31 存量去重、30 秒增量、079/SYS、WAR/END 去重、无效评估恢复、生命周期突发合并、长运行和清理。
- `o4_panel_runtime_probe`：验证已加载 M06 Hint adapter 的渲染字段、紧凑状态与零 Production Definitions。
- `o4_selection_runtime_probe`：验证动态加入、离开失效、禁止改票、平票交回 M05、无 O4 跳过、单候选直选、stale 绑定与取消清理。

RuntimeHarness 默认用于隔离验证，不代表真人 Gameplay。Probe 注入的是可控事实，不能证明真实 SCP 玩家击杀真实 MTF 时 EXILED death hook 一定会生成相同 DisorderEvent；同样不能证明真实客户端一定会看到 Hint 或能输入 `o4vote`。

## 新增测试要求

涉及新契约时，至少补充：

1. 正常输入和边界输入。
2. Invalid Evaluation、RoundId mismatch 和空事实的拒绝路径。
3. Round End、Restart、WaitingForPlayers、LOW_POPULATION_SUSPENDED 的清理。
4. 重复事件、重复 Commit、重复 Episode 响应和有界容器。
5. 真实 DLL 的隔离服加载与日志检查（若改动 Runtime Adapter）。

自动化结果、构建结果、RuntimeHarness 结果和真人验证必须分开报告，不得用自动化 PASS 声称真人 UI、输入 UX 或回合平衡已完成。
