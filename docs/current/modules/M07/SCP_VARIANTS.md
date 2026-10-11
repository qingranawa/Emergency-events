# M07 SCP 变体与增强

开局 SCP roster 先由 M01 决定数量，再从标准 SCP 与三种 SCP-939 Variant 的共享池中为槽位抽取；每个 VariantId `Unique=true`、`MaxPerRound=1`。SCP-049/079/096/106/173/049-2 augmentation 是标准 SCP 身上的 profile，不新增槽位。开启 `RoleVariants.Enabled=false` 时回到兼容 SCP 物种不重复策略。

## SCP-939 变体

| 身份 / 生命 | 独有能力触发和数值 | 主动技能 | 限制、实现、验证 |
|---|---|---|---|
| `scp939.53` / 2700 | 迅捷伏击：静止状态累积 ambush；下一次对敌人成功的 SCP-939 命中额外 +15% 伤害后消费状态。 | 隐秘潜伏 / Slot1：冷却 50 秒，持续 15 秒；同时获得 Fade 255 与 SCP-1344。 | `Scp93953AmbushState`、`Scp939PassiveAbilityService`、`Scp939ActiveAbilityService`。Fade/API 与效果接续仍需客户端验证。 |
| `scp939.89` / 3200 | 野性压制：成功 SCP-939 敌对命中后目标 Slowness 10%，持续 3 秒。 | 无独有主动技能。 | `Scp939PassiveAbilityService.HandleHurt`；减速使用状态效果，真实客户端速度与免疫目标需实服检查。 |
| `scp939.101` / 3000 | 残肢再生：脱离战斗 3 秒后，每 2 秒恢复 5 HP。恐惧散布：敌人进入 3 米范围时 Ensnared 1 持续 0.5 秒。群体协同：附近同 Zone 存活的其他 SCP-939 存在时移速×1.10、输出伤害×1.03。 | 残肢突袭 / Slot1：冷却 45 秒；沿镜头方向最多移动 4 米，遇到首个环境阻挡前停下；路径 0.75 米内每个敌人至多受 35 伤害并承受 `Player.Hurt` 1.5 force 击退。 | `Scp939PassiveAbilityService`、`Scp939ActiveAbilityService`、`Scp939101*State`；击退参数是一次性 impulse，不是持续时间。需真实服务器/客户端检查。 |

## 标准 SCP augmentation

| 角色 | 当前 profile 与数值 | 实现状态/风险 |
|---|---|---|
| SCP-096 | 初始 HP 3200；原版开始 Rage 时移速 +13%，CalmingDown 时释放 modifier。 | `ScpAugmentationRuntimeService.Handle096Enraging/CalmingDown`；modifier 策略有测试，实服移动状态需检查。 |
| SCP-049 | 初始 HP 3700；被动 SCP-1344；Slot1 “疫病弥漫”：冷却 90 秒、持续 45 秒、每秒 8 HP。污染当前地下 Room，敌对人类受伤，SCP-049/049-2 免疫；同一 Room 同时至多一个污染。 | `WorldEffectService` 管状态，WorldEffect tag 含 Biohazard/Contamination/RoomPersistent/Scp049/Cleanseable。Room 光色 tint 默认 RGB `(0.25,0.55,0.30)`，仅在可安全 lease 时尝试。未取得 room、目标 room 已污染、surface 等不可用情况拒绝技能且不消耗 cooldown。 |
| SCP-049-2 | 初始 HP 700；角色接入后获得 M07 所有权的 COM-15 和 30 发 Nato9 reserve，仅该武器射击 Hook 允许补充备用弹药，不可丢弃。污染激活时所有在线存活 049-2 获移速 +5%、输出伤害 +3%，持续 10 秒。 | `ScpAugmentationRuntimeService.TryGrantScp0492Sidearm/OnContaminationActivated/HandleShooting`；真实角色能否持枪、客户端弹药与射击补给尚需 server/client smoke。 |
| SCP-049 succession | 049 死亡时选当前存活、连接、SCP faction 的最高生命 049-2；平手按 PlayerId。候选在 0.1 秒 commit 延迟失效时最多再选一次。下一代继承起始 HP：第一代为配置的 049 HP，此后为前代起始 HP 的一半但至少 250 HP。 | `Scp049SuccessionState`、`Scp049SuccessionPolicy`、`ScpAugmentationRuntimeService.BeginSuccession`；与污染 WorldEffect 生命周期独立。真实 Role.Change 与连续转换仍需实服验证。 |
| SCP-106 | 初始 HP 3200，移速 +15%。配置中 `Scp106StaminaConsumptionReduction=0.05`，但当前 Scp106 角色没有可用通用 stamina drain surface，此子项 `BLOCKED`，不可写成已降低耐力消耗。 | `ScpAugmentationCatalog`、`ScpAugmentationRuntimeService`；现有测试会报告 capability，而不是模拟不存在的接口。 |
| SCP-079 | 开局等级设为 2；正向经验额外 +5；识别到的 Auxiliary Power 消耗乘 0.95；等级 5 指定区域能力成本乘 0.50。4 级房间 Blackout 的 AP 可降为 0，但原生次数上限只读，M07 不能移除。 | `ScpAugmentationRuntimeService.Handle079Experience/LevelChanged/Apply079Cost`；API 引用/能力边界静态检查，不等于 079 实服成本已验证。 |
| SCP-173 | 初始 HP 5000；眨眼冷却乘 0.70。一次正常 SCP-173 击杀完成后，对死亡位置 2 米内存活、敌对人类造成各自当前 HP 的 50% 伤害，每人每次至多一次，并用递归闩阻止连锁。原版允许可破坏且未毁坏门时使用原版门伤害流程加强撞门。 | `ScpAugmentationRuntimeService.Handle173Blinking/Handle173DamagingDoor/Handle173Collateral`；额外伤害依赖 Died Hook 和位置快照，门碰撞来源需真实事件验证。 |

## 049 WorldEffect 生命周期

`Scp049ContaminationEffect` 以房间为作用范围，每个 Tick 最多推进一个 cadence；若调度延迟，不将错过的 tick 补成 burst。每个 Room 中的敌对人类每 tick 最多受一次 8 点伤害。effect 不绑定施法者存活周期，因此 owner death、role change 或 disconnect 不清掉房间污染。到 `ExpiresAt`、成功 `CleanseRequest`、M07 round end、插件 disable 或 unload 会停止 tick、释放 room visual lease、从 registry 注销实例并记录 cleanup reason。

Cleanse 需要合法同轮 `RoundId`、Room、非空 `SourceAbilityId` 和允许标签集合；服务按 active effect 的 scope 与 tags 相交选取，不要求调用方引用 `Scp049ContaminationEffect`。清理污染不会退还 049 ActiveSlot1 cooldown。当前没有生产 MTF/BIO/event Cleanse consumer 接线；Cleanse 是跨模块接口，不表示目标卡已经能净化。

## 配置与验证

`RoleVariantConfig` 中 SCP 技能所有字段、默认值与校验现状见[配置表](RUNTIME_AND_CONFIGURATION.md)。源码索引：[`ScpAugmentationCatalog.cs`](../../../../RoleVariants/Scps/ScpAugmentationCatalog.cs)、[`ScpAugmentationRuntimeService.cs`](../../../../RoleVariants/Runtime/ScpAugmentationRuntimeService.cs)、[`Scp939PassiveAbilityService.cs`](../../../../RoleVariants/Runtime/Scp939PassiveAbilityService.cs)、[`Scp939ActiveAbilityService.cs`](../../../../RoleVariants/Runtime/Scp939ActiveAbilityService.cs)、[`WorldEffectService.cs`](../../../../RoleVariants/WorldEffects/WorldEffectService.cs) 与 [`Scp049ContaminationEffect.cs`](../../../../RoleVariants/WorldEffects/Scp049ContaminationEffect.cs)。

测试见 `Evaluation.Tests/ScpAugmentationTests.cs`、`WorldEffectTests.cs`、`RoleVariantTests.cs` 和当前 `TESTING.md` 的 M07 实服清单。逻辑测试能覆盖状态机、唯一性、Cleanse 和失败路径；不能证明游戏实际会按预期生成三个 939、执行真实伤害、改 049-2 角色、补弹、恢复房间灯光或向玩家显示视觉效果。

历史方案曾讨论“短时污染”与施法预警；当前源码实现的是持续 45 秒、每秒造成 8 HP 伤害的房间 WorldEffect。引用旧方案时应注明其版本，现行数值以当前源码为准。
