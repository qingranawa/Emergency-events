# M07 身份呈现、生命周期与完整配置表

下表汇总 M07 的 shared HUD、Badge、运行时清理方式和 `RoleVariantConfig` 全部配置字段。默认值来自当前 C# 属性初始化器；生产服若已有配置，应逐字段核对服务器文件。

## 配置校验边界

`RoleVariantConfig` 没有统一的 `Validate()`/`Normalize()` 方法。除表中特别标出的 field-specific guard 外，数值由使用处、EXILED 或游戏 API 解释；极端、非有限或负值可能导致效果失败、持续时间无效或状态不生效。字段名称和默认值不能证明生产服已校验这些参数，也不能证明它们经过真人平衡。

## 总开关与角色开关

| 配置键 | 类型 | 默认值 | 意义与有效范围 |
|---|---|---:|---|
| `Enabled` | `bool` | `true` | 启用 M07 opening variant/abilities；本值本身没有范围 |
| `ValidationDiagnosticsEnabled` | `bool` | `false` | 是否记录有限的只读验证观测；应仅在测试服开 |
| `OpeningSecuritySplitEnabled` | `bool` | `true` | 是否执行 Guard/Chaos Infiltrator 开局 split |
| `ScpVariantSystemEnabled` | `bool` | `true` | 是否使用 M07 SCP roster/939 variants |
| `Scp93953Enabled` / `Scp93989Enabled` / `Scp939101Enabled` | `bool` | 全部 `true` | 分别启用相应 SCP-939 Variant |
| `Scp096EnhancementEnabled` / `Scp049EnhancementEnabled` / `Scp106EnhancementEnabled` | `bool` | 全部 `true` | 分别启用对应 SCP augmentation |
| `Scp079EnhancementEnabled` / `Scp173EnhancementEnabled` / `Scp0492EnhancementEnabled` | `bool` | 全部 `true` | 分别启用对应 SCP augmentation |
| `WorldEffectsEnabled` | `bool` | `true` | 是否允许注册 SCP-049 contamination WorldEffect |
| `Scp049RoomVisualEnabled` | `bool` | `true` | 是否尝试申请 SCP-049 房间颜色 lease；不控制伤害 WorldEffect |
| `DClassVariantsEnabled` | `bool` | `true` | 是否抽取特殊 D-Class |
| `DClassD9341Enabled` / `DClassD11424VeteranEnabled` / `DClassD7294Enabled` / `DClassD00341Enabled` | `bool` | 全部 `true` | 分别启用幸存者、老兵、音乐家、观察者 |
| `DClassD20384Enabled` / `DClassD11424LuckyEnabled` / `DClassD2179Enabled` / `DClassD217Enabled` | `bool` | 全部 `true` | 分别启用实验狂徒、倒霉幸运儿、灾难幸存者、感染载体 |
| `ScientistVariantsEnabled` | `bool` | `true` | 是否抽取特殊 Scientist |
| `DrBrightEnabled` / `DrClefEnabled` / `DrKondrakiEnabled` / `DrGearsEnabled` | `bool` | 全部 `true` | 分别启用四名 named doctor |
| `DrIcebergEnabled` / `DrLightEnabled` / `DrMaynardEnabled` | `bool` | 全部 `true` | 分别启用 Iceberg、Light 和 Maynard |
| `ResearchScp207Enabled` / `ResearchScp018Enabled` / `ResearchScp268Enabled` / `ResearchScp1853Enabled` | `bool` | 全部 `true` | 控制 Scientist/D-Class 研究物品池内容；配置为 true 不保证游戏 API 总能发放 |

## SCP 初始值与能力参数

| 配置键 | 类型 | 默认值 | 意义；有效范围/实现边界 |
|---|---|---:|---|
| `Scp096InitialHealth` | `int` | `3200` | SCP-096 初始 HP |
| `Scp096RageMoveSpeedBonus` | `double` | `0.13` | 狂怒移速加成比例 |
| `Scp049InitialHealth` | `int` | `3700` | SCP-049 初始 HP 与 049 succession 第一代基值 |
| `Scp049ContaminationCooldownSeconds` | `double` | `90` | 疫病弥漫冷却秒数 |
| `Scp049ContaminationDurationSeconds` | `double` | `45` | 房间 WorldEffect 生命周期秒数 |
| `Scp049ContaminationTickIntervalSeconds` | `double` | `1` | 污染伤害 cadence 秒数 |
| `Scp049ContaminationDamage` | `double` | `8` | 每次污染 tick 的 HP 伤害 |
| `Scp049ContaminationLightRed` / `Scp049ContaminationLightGreen` / `Scp049ContaminationLightBlue` | `float` | `0.25` / `0.55` / `0.30` | 房间污染 tint RGB 分量；视觉 lease 不可用时跳过 tint |
| `Scp106InitialHealth` | `int` | `3200` | SCP-106 初始 HP |
| `Scp106MoveSpeedBonus` | `double` | `0.15` | 当前应用的移速加成 |
| `Scp106StaminaConsumptionReduction` | `double` | `0.05` | 配置中保留但当前角色/API 无可用 stamina drain surface，`BLOCKED`，未生效 |
| `Scp079InitialLevel` | `int` | `2` | 开局设置等级 |
| `Scp079AdditionalExperience` | `int` | `5` | 正向经验事件附加值 |
| `Scp079PowerConsumptionMultiplier` | `double` | `0.95` | 被识别辅助电力 cost 的乘数；适用能力由 Hook 明确限定 |
| `Scp079Level5AreaCostMultiplier` | `double` | `0.50` | 指定 Tier 5 区域能力 cost 乘数 |
| `Scp173InitialHealth` | `int` | `5000` | SCP-173 初始 HP |
| `Scp173BlinkCooldownMultiplier` | `double` | `0.70` | 原版 blink cooldown 乘数 |
| `Scp173CollateralRadiusMeters` | `double` | `2` | 正常致死攻击额外伤害半径 |
| `Scp173CollateralCurrentHealthFraction` | `double` | `0.50` | 额外伤害占目标当前 HP 的比例 |
| `Scp0492InitialHealth` | `int` | `700` | 转化后 049-2 augmentation HP |
| `Scp0492CoordinationMoveSpeedBonus` / `Scp0492CoordinationDamageBonus` | `double` | `0.05` / `0.03` | 污染激活联动移速/输出伤害增益 |
| `Scp0492CoordinationDurationSeconds` | `double` | `10` | 049-2 联动效果持续时间 |
| `Scp049SuccessionMinimumHealth` | `double` | `250` | 049 succession 非首代继承 HP 下限 |
| `Scp93953Health` / `Scp93989Health` / `Scp939101Health` | `int` | `2700` / `3200` / `3000` | 三个 939 Variant 初始 HP |
| `Scp93953StealthCooldownSeconds` / `Scp93953StealthDurationSeconds` | `double` | `50` / `15` | 939-53 隐秘潜伏 cooldown / duration |
| `Scp93953AmbushBonusFraction` | `double` | `0.15` | 静止伏击下一次有效命中的输出加成 |
| `Scp93989SlowFraction` / `Scp93989SlowDurationSeconds` | `double` | `0.10` / `3` | 939-89 命中减速比例 / 持续秒数 |
| `Scp939101DashCooldownSeconds` / `Scp939101DashDistanceMeters` | `double` | `45` / `4` | 939-101 突袭冷却秒数 / 最大距离 |
| `Scp939101DashDamage` / `Scp939101DashKnockbackForce` | `double` | `35` / `1.5` | 突袭每目标伤害 / `Player.Hurt` impulse force |
| `Scp939101RegenerationOutOfCombatSeconds` / `Scp939101RegenerationIntervalSeconds` / `Scp939101RegenerationHealthPerTick` | `double` | `3` / `2` / `5` | 脱战等待秒数 / 恢复间隔 / 每 tick HP |
| `Scp939101FearRadiusMeters` / `Scp939101FearDurationSeconds` | `double` | `3` / `0.5` | 恐惧范围 / Ensnared 秒数 |
| `Scp939101SynergyMovementMultiplier` / `Scp939101SynergyDamageMultiplier` | `double` | `1.10` / `1.03` | 同 Zone 其他存活 939 存在时乘入移动/输出伤害 |

## Human Variant 初始生命值

| 配置键 | 类型 | 默认值 | 意义 |
|---|---|---:|---|
| `DClassD9341Health` / `DClassVeteranHealth` / `DClassMusicianHealth` / `DClassObserverHealth` | `int` | `100` / `120` / `100` / `80` | D-9341、Veteran、Musician、Observer 初始 HP |
| `DClassExperimenterHealth` / `DClassLuckyHealth` / `DClassDisasterSurvivorHealth` / `DClassInfectionCarrierHealth` | `int` | `90` / `85` / `110` / `95` | 对应 D-Class Variant 初始 HP |
| `DrBrightHealth` / `DrClefHealth` / `DrKondrakiHealth` / `DrGearsHealth` | `int` | `200` / `200` / `180` / `90` | 四名 named doctor 初始 HP |
| `DrIcebergHealth` / `DrLightHealth` / `DrMaynardHealth` | `int` | `95` / `100` / `75` | 三名 Scientist Specialist/Alignment 初始 HP |

## D-Class 技能参数

| 配置键 | 类型 | 默认值 | 含义 |
|---|---|---:|---|
| `D9341SaveSpeedDurationSeconds` / `D9341SaveSpeedMultiplier` / `D9341FatalHitRemainingHealth` | `double` | `5` / `1.15` / `1` | 首次致命伤保命后的移速时长/乘数与保留 HP |
| `D9341EscapeHeal` / `D9341EscapeSpeedDurationSeconds` / `D9341EscapeSpeedMultiplier` | `double` | `25` / `8` / `1.30` | 紧急逃生治疗量、移速时长/乘数 |
| `VeteranBulletReductionFraction` | `double` | `0.15` | 枪械子弹伤害减免比例；纯逻辑策略夹在 0–1 |
| `VeteranSuppressionWindowSeconds` / `VeteranSuppressionFireEffectSeconds` / `VeteranSuppressionSpeedMultiplier` | `double` | `8` / `5` / `1.15` | 老兵主动射击窗口、每段射击效果时长、移速乘数 |
| `MusicianSpeedMultiplier` / `MusicianSpeedDurationSeconds` | `double` | `1.25` / `10` | 音乐家主动移速乘数与时长 |
| `ObserverDetectionRadiusMeters` / `ObserverDoorRangeMeters` / `ObserverHackSlowSeconds` | `double` | `8` / `3` / `10` | 观察者拾取提示范围、开门目标范围、自身减速时长 |
| `ExperimenterHealthCost` / `ExperimenterNegativeEffectWindowSeconds` | `int` / `double` | `20` / `30` | 实验狂徒主动 HP 成本、物品负面效果识别窗口 |
| `LuckyImmunityChance` / `LuckyHealthCost` / `LuckyDamageMultiplier` / `LuckyDurationSeconds` | `double` / `int` / `double` / `double` | `0.15` / `20` / `1.20` / `15` | 幸运免伤概率、主动 HP 成本、输出倍率和持续时长；概率策略夹在 0–1 |
| `DisasterPassiveSpeedMultiplier` | `double` | `1.10` | CASSIE/Warhead 被动移速乘数 |
| `DisasterEscapeHeal` / `DisasterEscapeDurationSeconds` / `DisasterEscapeDamageReduction` | `double` | `15` / `10` / `0.15` | 绝境求生治疗量、减伤持续时长与减伤比例 |
| `InfectionExplosionDamage` / `InfectionExplosionRadiusMeters` | `double` | `500` / `5` | 感染载体死亡爆炸伤害和范围 |
| `InfectionPoisonDamagePerSecond` / `InfectionPoisonDurationSeconds` / `InfectionAwakeningDurationSeconds` | `double` | `2` / `5` / `10` | 中毒伤害速率/持续时间和主动命中窗口 |

## Scientist 技能参数

| 配置键 | 类型 | 默认值 | 含义与边界 |
|---|---|---:|---|
| `BrightTransferRadiusMeters` / `BrightTransferDelaySeconds` / `BrightResearchSlowMultiplier` | `double` | `15` / `8` / `0.90` | Bright 候选搜索半径、死亡后等待、研究主动减速乘数；转移仍被安全 body swap API 阻塞 |
| `ClefDetectionRadiusMeters` / `ClefPassiveCooldownSeconds` / `ClefPassiveEffectDurationSeconds` / `ClefStealthMultiplier` | `double` | `10` / `40` / `10` / `1.15` | Clef 危险直觉范围/cooldown/effect 与主动隐身移速乘数 |
| `KondrakiHealingCeiling` / `KondrakiKillHealAmount` / `KondrakiButterflyRadiusMeters` | `double` | `150` / `10` / `5` | Kondraki 击杀恢复软上限/恢复 HP、Butterfly Storm 半径 |
| `GearsFallbackAhp` | `double` | `20` | Gears 不能修门时发放的 AHP |
| `IcebergDetectionRadiusMeters` / `IcebergPassiveCooldownSeconds` / `IcebergPassiveEffectDurationSeconds` / `IcebergJudgmentSpeedMultiplier` | `double` | `10` / `60` / `5` / `1.10` | Iceberg 被动范围/cooldown/effect、主动速度乘数 |
| `ScientistDoorTargetRangeMeters` | `double` | `3` | Scientist 主动寻找目标门的 raycast range |
| `LightAuraRadiusMeters` / `LightAuraMovementMultiplier` | `double` | `10` / `1.05` | Light 被动队友范围与移动乘数；门交互速度没有对应 API |
| `LightEmergencyDamageMultiplier` / `LightEmergencySpeedMultiplier` | `double` | `1.10` / `1.10` | 紧急指令的输出伤害/移动乘数 |
| `MaynardHealthCeiling` / `MaynardSafeModeDurationSeconds` / `MaynardResearchHealthCost` | `int` / `double` / `int` | `300` / `15` / `20` | Maynard 最大 HP 上限、安全模式时长和研究成本 |

## 所有权及实现映射

| 资源 | owner / 清理方式 | 实现入口 |
|---|---|---|
| 主动技能 cooldown | `PlayerVariantState` + RoundId；身份变化/死亡/断线/回合清理 | `AbilityRuntime`、`AbilityBindingService` |
| M07 movement/伤害 modifier | per-player + `SourceId` lease；释放自身 source | `M07ModifierLeaseService`、`M07MovementModifierService` |
| 状态效果 | per-player + 来源 key；仅释放 M07 owned effect | `M07OwnedEffectService`、`RequiredAbilityEffects` |
| HUD 片段 | SharedPlayerHudService 按 owner/channel 合并；目标状态失效或回合清理时删片段 | `SharedPlayerHudService`、`SharedHudComposer` |
| Viewer-local Badge | 按 viewer-target 保存之前 CustomInfo/InfoArea，清理时尝试恢复 | `VariantBadgeService`、`BadgeProjectionSnapshot` |
| Room tint | WorldEffect instance 拥有 `RoomVisualLease`；只在写入值仍匹配时恢复 | `RoomVisualLeaseService`、`RoomVisualLeasePolicy` |
| WorldEffect | RoundId + InstanceId；TTL、Cleanse 或 EndRound 清除 | `WorldEffectService`、`Scp049ContaminationEffect` |
| 研究物品池 | 模块 runtime；失败/不可用 item 从池移除，回合不跨局保留 | `ResearchScpItemPool` |

EXILED 9.14.2/SCP:SL 14.2.7 下已确认的限制包括：无安全原子玩家身体/控制/物品交换 API（Bright transfer blocked）；无 per-player Scientist 开门速度 API（Light aura 只生效移速）；无独立 gameplay 玩家 List badge 写入面（不能覆盖 staff `RankName/RankColor`）；SCP-106 当前无通用耐力消耗接口；079 四级 Blackout 次数上限只读；173/939 击退向量为一次性初速度 impulse。接口引用静态核对不替代实服版本验证。

源码位置见 [`RoleVariantRuntimeManager.cs`](../../../../RoleVariants/Runtime/RoleVariantRuntimeManager.cs)、[`AbilityRuntime.cs`](../../../../RoleVariants/Abilities/AbilityRuntime.cs)、[`AbilityBindingService.cs`](../../../../RoleVariants/Runtime/AbilityBindingService.cs)、[`SharedPlayerHudService.cs`](../../../../RoleVariants/Runtime/SharedPlayerHudService.cs)、[`VariantBadgeService.cs`](../../../../RoleVariants/Runtime/VariantBadgeService.cs)、[`WorldEffectService.cs`](../../../../RoleVariants/WorldEffects/WorldEffectService.cs) 及 [M07 API 参考](../../API_REFERENCE.md#M07-SCP-augmentation-与-WorldEffect)。
