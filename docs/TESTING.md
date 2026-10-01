# Testing

## 测试层级

| 层级 | 能证明什么 | 不能单独证明什么 |
| --- | --- | --- |
| Logic / Unit Tests | 纯函数、契约、边界、去重和生命周期。 | EXILED 真实事件是否一定触发。 |
| Deterministic Simulation | 939 随机候选、权重、人口和长运行容器边界。 | 真人行为与服务器钩子。 |
| RuntimeHarness | 已加载插件内的 Runtime Adapter、Director、FDI 生产链路。 | 真人击杀、真实玩家选择和最终平衡。 |
| Isolated Server Runtime | DLL 加载、LocalAdmin/服务器日志、RuntimeHarness 命令和异常情况。 | RemoteAdmin 客户端体验和真人回合平衡。 |
| Live Player Validation | 真实客户端、真实玩家、真实 EXILED 事件钩子和视觉结果。 | 不能被自动化测试替代。 |

## Phase 1/2 历史验证

- 自定义 console suite：`dotnet run --project Evaluation.Tests/Evaluation.Tests.csproj -c Release` 执行 277/277，Failed=0。
- `dotnet build Evaluation.Tests/Evaluation.Tests.csproj -c Release`：Build succeeded，0 warnings、0 errors。
- `dotnet test Evaluation.Tests/Evaluation.Tests.csproj -c Release`：项目没有 Test SDK/adapter，也未运行 VSTest；命令仅完成 restore，发现与执行均为 0。该结果不计作测试通过。
- 正式 `dotnet build EmergencyEvents.csproj -c Release`：Build FAILED，5 warnings、31 errors。报错为缺失本机服务端 Managed 引用后的 Unity/MEC 类型（包括 `UnityEngine.Vector3`、`MEC.CoroutineHandle`）；未取得可用于完整 build 的服务端目录。
- 正式 `dotnet build RuntimeHarness/RuntimeHarness.csproj -c Release`：Build FAILED，3 warnings、45 errors。缺失 `.test-server` 下的 `CommandSystem.Core.dll`、`Assembly-CSharp.dll`、`Exiled.API.dll`。
- 辅助检查：独立临时 typecheck 项目用官方 EXILED 9.14.2 / SCP:SL 14.2.7 publicized API 和临时 Unity/Mirror/MEC shim 编译完整插件源码，0 warnings、0 errors。以同一组临时 references 编译 EmergencyEvents 得到 1 个缺少 `Assembly-CSharp-firstpass` 的 warning、0 errors；RuntimeHarness shim-assisted build 为 0 warnings、0 errors。它们检查源码/API 签名，不替代完整 server-reference build。
- 官方 API：EXILED `9.14.2` NuGet 所带 publicized 游戏引用对应 SCP:SL `14.2.7`，可验证静态类型和调用链，不能替代完整服务端。
- Dedicated Server 下载尝试：Valve 官方 SteamCMD 包已下载到临时目录；其 `linux32/steamcmd` 是 32-bit ELF，当前内核没有原生 i386 执行支持。Docker Hub 匿名拉取 `ubuntu:22.04` 被限流；从官方 Debian snapshot 提取 loader 和 `qemu-user` 后，SteamCMD 更新成功，但在加载 Steam API 时 segfault，未执行匿名登录或服务器下载，也没有获得 server assemblies。
- Multi-939：真实 `ScpSpawner` 只对原版随机候选做去重；M07 使用的 `Player.Role.Set` → `PlayerRoleManager.ServerSetRole` 静态调用链没有 SCP Role 唯一性检查。2/3 人同时 Scp939 尚未在 dedicated server 运行时确认。
- Badge：viewer-local overhead `CustomInfo` 可用；EXILED 9.14.2 没有独立安全的 gameplay Player List 写入 API，不能覆盖 RankName/RankColor。
- Knockback：`Player.Hurt(..., Vector3 force, ...)` 写入 `DamageHandler.StartVelocity`，是单次 impulse，没有约 1.5 秒 duration 参数。
- Server / client smoke：未运行；本地没有 matching dedicated server 或客户端。
- Bright body transfer：候选检测与 8 秒重验证运行；安全原子身体/控制/背包交换 API 不存在，因此不提交 possession，也不消耗次数。
- Dr. Light door interaction speed 与 Global Player List Badge projection：分别没有 per-player interaction-rate modifier 和独立 badge surface API；源码保留可识别的限制日志。

## Phase 3 当前验证

Phase 3 验证结果：

- `dotnet build Evaluation.Tests/Evaluation.Tests.csproj -c Release`：Build succeeded，0 warnings、0 errors。
- `dotnet run --project Evaluation.Tests/Evaluation.Tests.csproj -c Release`：合并解决后 313/313，Failed=0。全量运行包含 Phase 1、Phase 2、Phase 3 自定义用例及关闭 M07 时的 M01 SCP 分配兼容策略。
- `dotnet test Evaluation.Tests/Evaluation.Tests.csproj -c Release --list-tests`：命令退出码为 0，但该 console 项目没有 `Microsoft.NET.Test.Sdk` 或 test adapter；没有启动 VSTest，发现 0、执行 0，不计作测试通过。
- 正式 `dotnet build EmergencyEvents.csproj -c Release`：BLOCKED，5 个 `MSB3245` 缺失引用 warning、40 个随之产生的 C# 类型错误。未解析引用为 `UnityEngine.CoreModule`、`UnityEngine.PhysicsModule`、`Mirror`、`MEC` 和 `Assembly-CSharp-firstpass`。
- 正式 `dotnet build RuntimeHarness/RuntimeHarness.csproj -c Release`：BLOCKED，3 个 `MSB3245` 缺失引用 warning、45 个随之产生的 C# 类型错误。`.test-server` 中没有 `CommandSystem.Core.dll`、`Assembly-CSharp.dll`、`Exiled.API.dll`。
- API shim 辅助编译：完整 EmergencyEvents 源码 Build succeeded，0 个 C# error，1 个 `Assembly-CSharp-firstpass` reference warning；RuntimeHarness 使用临时隔离引用编译通过，0 warnings、0 errors。临时 `.test-server` 链接已移除。此结果只检查源码和可见 API 签名，不替代正式 server-reference build。
- 没有 SCP:SL dedicated server 或客户端可供启动，本阶段未执行 server smoke test 或 live player validation。

Phase 3 自动化用例覆盖 SCP augmentation profile defaults、049 contamination cadence/faction filtering、173 door eligibility、WorldEffect registration/query/cleanse/expiry/round cleanup、visual lease ownership policy、Cleanse 不返还 cooldown、096 rage state、106 capability status、079 XP/AP policy、173 collateral/blink、049-2 coordination 和 succession。

当前代码路径包含真实 EXILED hooks，但没有本机 Dedicated Server 与客户端；因此 automatic tests 不等价于服务器 load 或 live smoke test。049-2 firearm 的客户端装备、shooting 与 reserve ammo refill 需在真实 server/client 验证。079 level-4 blackout capacity 只读限制和 106 当前角色无 stamina surface 以 capability status 报告。

`EmergencyEvents.csproj` 锁定 EXILED `ExMod.Exiled 9.14.2`；`SL_REFERENCES` 指向本机 SCP:SL Managed 路径，并显式引用 `MEC.dll`，项目不下载/提交 server DLL。Phase 2 M07 用例覆盖准确特殊配额、 unique pool fallback、Four Horsemen 与 Maynard 条件、Badge 面、faction override、来源 modifier、伤害类别、随机免伤、感染爆炸/刷新中毒、Bright unsupported transfer、Kondraki 上限和 Maynard safe mode。

Balance Phase 2A 新增 Recovery 与 Telemetry 测试，覆盖静默窗口、Band、正向事件重置、危机/强敌/核毁 Gate、普通 Delta 互斥、回合清理、官方 Evaluation 只读采集、JSONL 隐私、控制字符转义、成熟波次记录和长运行有界性。Telemetry 只作为 observer，真人回合数据仍需单独验证。

M07 的纯逻辑用例覆盖可注入随机源、三个不同 939 Variant 同局、重复 VariantId 拒绝、三个主动槽上限、Security 奇数 fallback、全部 939 Variant 关闭时的 vanilla fallback、939 被动时间/半径状态、Badge 两个显示面、既有 Security/Chaos 标题的 allied overhead policy、faction ally policy、HUD 片段优先级和 RoundId 冷却隔离。16–45 人的现有 Composition 行保持总人数，并且 Security opening pool 全部为偶数；当前表中没有奇数人口行。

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
ee module <round|reinforcement|dlrc|crisis|disorder|fdi|m07>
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
- `m07_runtime_probe`（别名 `m07_phase2_probe`、`m07_phase3_probe`）：读取生产 M07 runtime 的 RoundId、玩家 Variant/faction/badge/cooldown、SCP pool/roster、D-Class/Scientist 配额、Horseman/Maynard eligibility、Security split、A/B 电梯分配、SCP augmentation state、049 succession generation 和 active WorldEffect 实例。

RuntimeHarness 默认用于隔离验证，不代表真人 Gameplay。Probe 注入的是可控事实，不能证明真实 SCP 玩家击杀真实 MTF 时 EXILED death hook 一定会生成相同 DisorderEvent；同样不能证明真实客户端一定会看到 Hint 或能输入 `o4vote`。

## 新增测试要求

涉及新契约时，至少补充：

1. 正常输入和边界输入。
2. Invalid Evaluation、RoundId mismatch 和空事实的拒绝路径。
3. Round End、Restart、WaitingForPlayers、LOW_POPULATION_SUSPENDED 的清理。
4. 重复事件、重复 Commit、重复 Episode 响应和有界容器。
5. 真实 DLL 的隔离服加载与日志检查（若改动 Runtime Adapter）。

自动化结果、构建结果、RuntimeHarness 结果和真人验证必须分开报告，不得用自动化 PASS 声称真人 UI、输入 UX 或回合平衡已完成。
