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

## M07 Live Validation Checklist

本批自动化：462/462（原有 432 + 新增 30）；正式插件与 RuntimeHarness 构建因真实 server refs 缺失仍 BLOCKED，运行适配层与 Unity Physics 未由纯逻辑项目编译/执行。L01：FIXED STATICALLY；L02/L03：NEEDS LIVE TEST。

本节针对 `80cde26`、`d2f99be` 后的首次真实服务器验证。纯逻辑测试通过不能替代游戏客户端或正式 server-reference build。将每个场景分别记录为 PASS / FAIL / NOT RUN，附插件提交、SCP:SL/EXILED 版本、RoundId、玩家 ID、命令输出与客户端截图；NOT RUN 不算 PASS。

### 测试服与只读 probe

- 使用隔离的真实 SCP:SL Dedicated Server，EXILED **9.14.2** 及其匹配游戏版本；先以实际 Managed 引用构建并确认插件、RuntimeHarness 均无加载异常。不要把纯逻辑测试 DLL 当插件装入。
- 至少三个真实客户端：目标、自身/同阵营观察者、敌方观察者。SSS 多玩家和 reconnect 必须使用不同会话；多 939、波次测试可分回合进行。
- 仅测试服启用 `RoleVariants.ValidationDiagnosticsEnabled: true`（YAML 使用服务器实际生成的对应字段），并启用插件 `Debug` 以收集事件日志。默认关闭。安装现有 RuntimeHarness DLL；命令在服务器 **GameConsole/LocalAdmin** 执行，正式 `ee` RA 命令没有新增玩法入口。

```text
m07_runtime_probe
m07_validation_probe
m07_validation_probe <targetPlayerId>
m07_validation_probe <poisonTargetId> <d217SourceId>
ee wave history <waveId> detail
```

前三种 probe 输出 RoundId、active、Variant/augmentation、主动槽与 CD；指定玩家还输出 HUD 阶段/owner/channel/priority、最近 publish/ShowHint 时间及短文本哈希、Badge 每 viewer 的期望与服务端投影、movement/modifier/effect lease。Effect 包含 source、强度、expiry、实际效果状态、M07 写入记录和外部状态观测；这些 ownership 字段是可观测状态，不是跨插件所有权证明。Poison 查询只读 remaining ticks/next tick/source/base damage，不施加伤害。输出包含最多 16 个 WorldEffect、最近 8 个 wave；不是完整内部 Dictionary dump。

SSS 只保留每玩家最近的 received press edge（真实 setting ID、slot、时间）和 activation result/reason。按住/释放不会刷日志。Badge `ProjectedByM07` 表示服务端调用成功，`ClientReceipt=Unverified` 明确不证明客户端已显示；`RankUntouchedByM07=true` 只说明 M07 未写 Rank，不判断其他插件是否修改 Rank。HUD 时间同样是成功调用 ShowHint 的服务端时间。

事件日志：`M07ProbeDeathPosition` 对照 Dying 捕获位置与 Died 当前位置；`M07Probe173DoorDamage` 仅记录 attacker 为 173 的既有事件，位于 M07 原有 damage boost **之前**，包含门类型/血量、伤害、来源与双方位置；`MaynardTeleportProbe` 记录 room center、候选/解析点、地面距离、overlap、room 归属，以及 0.1 秒后的实际位置。零条 173 门日志不能单独证明 producer 永不存在，须记录动作、门种类和测试次数。

完成后恢复诊断开关为 false，卸载 RuntimeHarness 并重载插件；检查 SSS、Hint、Badge、effects 无残留。诊断无强制角色、技能或 WorldEffect 创建命令。场景准备使用测试服已有管理员工具，不能改 production code 绕过玩法。

### A · SSS 输入与生命周期

- [ ] 分别分配有 1 主动槽、有 2 主动槽、无主动槽的角色。中文 Header/名称/说明正确，只出现需要的槽。
- [ ] 客户端改绑按键，received ID 与 stable slot 对应；按一次触发一次、按住不连发、释放后再按可触发。两个玩家同 Slot1 互不串输入。
- [ ] Role change 更新槽位；reconnect 保持 stable ID；插件 reload 不产生重复设置。HUD 使用槽位标签，不把 SuggestedKey 声称为真实绑定。

### B · Badge（至少三客户端）

- [ ] 普通特殊角色：self、同阵营可见头顶称号，敌方不可见；probe 的 expected、projected string、CustomInfo flag 与实际截图一致。
- [ ] Late join 能看到既有目标；viewer/target role change、Maynard 阵营覆盖与 cleanup 后可见性和原始 CustomInfo/mask 恢复。
- [ ] Bright 与 Maynard Global overhead 对所有 viewer 可见；staff/server Rank 实测未改变。Player List gameplay Badge 仍是 API blocker，不计入验收。

### C · HUD

- [ ] T+0 detailed；前 8 秒 CD/状态持续变化；约 T+8 compact 无空窗。
- [ ] Active 成功/失败立即更新，CD 完成显示“就绪”；持续状态开始、主动解除、自然结束均及时反映。
- [ ] O4 fragment 同时存在时仍合成；观察 flicker、超过 Hint duration 的空窗、其他模块提示覆盖后是否恢复。保存 last publish/ShowHint 时间对照录像。

### D · D-Class 与死亡位置

- [ ] D-9341 普通致命伤保命/速度；Veteran firearm reduction；Musician 1853；Observer 物品提示/合法门；Lucky 免伤；D-2179 CASSIE/Warhead 状态。
- [ ] D-217 一次有效命中：T+1…T+5 各一次，默认基础伤害 2×5；排除其他 damage modifiers 后核对生命值。查询 remaining ticks；第二次普通命中重新获得未来五次，不自刷新、不叠加。两来源、目标死亡/变角色/断线及 round cleanup 分别验证。保留现有来源角色 cleanup 取消 DOT 语义。
- [ ] D-217 在已标记坐标死亡，附近 5m 内外各放目标；爆炸中心与 Dying 捕获点一致，爆炸致死人类转换 049-2。不要用 Spectator 位置判半径。

### E · Scientists / Maynard 安全传送

- [ ] Clef/Iceberg 隔实体墙/关门不触发；先进入 10m 再恢复 LOS、或留在范围内等待 ICD 完成，均触发；第三人阻挡、离开再进入单独验证。
- [ ] Clef 的开枪、攻击、门交互、使用/投掷/丢弃物品、破坏门解除影遁且 HUD 立即消失；移动、转头、被攻击不作为主动动作。
- [ ] Bright 死亡点 15m 候选搜索正确；8 秒后只重验目标状态。只验候选与 PreparedButUnsupported，不验或伪造 possession。
- [ ] Maynard 对实际选中的 containment room 逐个积累验证：脚下有地面、站起/蹲下不嵌墙、头部空间足够、可移动并离开该点、未落入封闭模型或非进入区域；核对解析点与 0.1 秒实际点。物理检查不证明地图可达性。
- [ ] 无 ground/capsule、overlap、无门口接近路径或无安全候选时，激活拒绝、无 CD、无 Fade/safe-mode 残留；不接受危险 center fallback。有限候选全部失败属于待实测地图覆盖问题，不能删除校验来使技能“成功”。
- [ ] Maynard safe mode incoming/outgoing 规则与结束 cleanup；Light 广播麦实际 voice route。

### F · 939 与效果共存

- [ ] 53：静止 3s 后下一击 +15%；隐秘潜伏 Fade +1344 持续 15s，结束/角色清理正确。
- [ ] 89：Slowness 3s，重复命中刷新而不叠加；预存更强/更长 Slowness 不被结束 cleanup 删除。
- [ ] 101：regen、首次进入 fear、离开再进入、same-zone synergy、dash 单次 impulse；多 939 coexist。
- [ ] 对 Fade/1344/Slowness/Ensnared 分别验证预存外部效果提前结束时 M07 补回；外部效果延长/变强/同值重施加后 cleanup 不误删；两个 M07 source 一个结束后另一个仍有效。使用测试服已有管理工具或明确的测试插件准备外部来源，不新增 production cheat。

### G · Standard SCP 与 173 door producer

- [ ] 096 rage speed；049 1344、污染 room/light/damage、owner death 后污染保持、cleanse、round cleanup。
- [ ] 106 只测速度；079 Lv2、XP/AP、Lv4/Lv5；不要求 nonexistent stamina 或 capacity removal。
- [ ] 173 blink；正常 snap 后以 **victim Dying 坐标** 为中心测 2m collateral，确认非 snap/二次伤害不错误递归。
- [ ] 173 对闭合可破坏门分别普通移动接触、blink 接触；probe 是否出现原版 DamagingDoor 且 attacker=173，记录 DoorDamageType/伤害/血量。未证明前不要求新增撞门机制。
- [ ] 049-2 COM-15 ownership、不可丢弃、ammo replenish、coordination、049 死亡 succession 各代 HP。

### H · M02 wave-life 回归

- [ ] 真实 MTF wave 成员 A 死亡→D-217 转049-2，旧 wave `Eliminated=true`、`CurrentSurvivor=false`。
- [ ] A 下一波重生 MTF：旧 wave 仍 eliminated，新 wave 有独立成员 life；同波 Private→Sergeant promotion 仍 survivor。
- [ ] 核对 M03 reinforcement failure、CON 使用修正 survivor fact；049-2 仍进入 BIO 当前数量，不因旧 wave fact 被排除。

### I · Round lifecycle

- [ ] Round Start/End、WaitingForPlayers、低人口 suspend、disable/reload 分别检查 SSS、Badge、HUD、modifier/effect、WorldEffect、wave history 与诊断数据清理。
- [ ] 恢复关闭诊断并卸载 harness 后，正式玩法仍正常，无诊断周期日志或 stale callback。

### L01–L03 的静态证据与实测边界

EXILED 9.14.2 官方源码：

- [DyingAndDied patch](https://github.com/ExMod-Team/EXILED/blob/v9.14.2/EXILED/Exiled.Events/Patches/Events/Player/DyingAndDied.cs)：Dying 在 KillPlayer 的开头，取消则直接返回；Died 在方法尾部。M07 捕获 pending death，消费一次，TTL 3 秒；不依赖 Died 时的当前 Position。
- [DamagingDoor patch](https://github.com/ExMod-Team/EXILED/blob/v9.14.2/EXILED/Exiled.Events/Patches/Events/Player/DamagingDoor.cs)：入口是 BreakableDoor.ServerDamage，不能单凭 patch 证明 173 碰撞 producer；本批没有新增 producer、polling 或 Harmony patch。
- [Player.Teleport](https://github.com/ExMod-Team/EXILED/blob/v9.14.2/EXILED/Exiled.API/Features/Player.cs) / [Room](https://github.com/ExMod-Team/EXILED/blob/v9.14.2/EXILED/Exiled.API/Features/Room.cs)：Room.Position 是 transform position，Teleport 的房间入口不做地面/capsule 安全检查。本批优先最多 4 个房间门口向内候选，再最多 9 个确定性 room-local 候选；以 6m downward ray、地面坡度/真实 capsule/room 归属及到房间门前的无阻挡 capsule approach 作为门禁，不用随机危险 fallback；不能静态证明每个 containment 地图布局可达。
