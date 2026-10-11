# M07 人类角色技能

当前源码包含 8 个 D-Class Variant 和 7 个 Scientist Variant。除另有说明，主动技能由 SSS 的 ActiveSlot1 触发，成功后才进入表列冷却；Alpha1 是 SSS 的初始按键设置，玩家可以自行修改。表中持续时间取自配置，不代表已通过实服验收。

## D-Class

| Variant / 初始生命 | 被动：触发、效果与限制 | 主动：触发、数值、资源 | 实现与验证 |
|---|---|---|---|
| `dclass.d9341.survivor` 幸存者 / 100 | 首次非强制清理致命伤害被阻止，清除 AHP 后保留 `D9341FatalHitRemainingHealth=1`；同次给 1.15 倍移动速度 5 秒。只触发一次。 | 紧急逃生：恢复最多 25 HP、速度 1.30 倍 8 秒；冷却 90 秒。 | `DClassVariantRuntimeService.HandleHurting/Activate`、`D9341SurvivalState`；伤害边界有纯逻辑测试。 |
| `dclass.d11424.veteran` 老兵 / 120 | 枪械子弹伤害降低 15%；只覆盖识别为 firearm 的伤害类别。 | 压制射击：激活 8 秒射击窗口，冷却 60 秒；窗口内开火时获 SCP-1853 与速度 1.15 倍，每次效果最长 5 秒，并限制在窗口结束后至多延续 5 秒。无弹药消耗。 | `DClassVariantRuntimeService.HandleHurting/HandleShooting`、`VeteranSuppressionState`；子弹分类和窗口策略有测试。 |
| `dclass.d7294.musician` 音乐家 / 100 | 常驻 M07 拥有的 SCP-1853 强度 1；若外部已有效果则保留原效果，不冒认所有权。 | 你滴，音乐家？：速度 1.25 倍 10 秒；若 M07 管理的 SCP-1853 仍可叠加则尝试增加一层，失败只保留移速。冷却 90 秒。 | `DClassVariantRuntimeService.Register/Tick/Activate`；effect lease 与 fallback 有测试。 |
| `dclass.d00341.observer` 观察者 / 80 | 每秒扫描 8 米内重要 Keycard/掉落物；找到时通过共享 HUD 提示“附近有门禁卡或重要掉落物”。 | 过载黑客：准星 raycast 3 米内目标门并强制打开；目标必须是可交互、非移动、非电梯门。对自身施加 Slowness 1，10 秒；冷却 75 秒。打不开则不扣冷却并释放效果。 | `DClassVariantRuntimeService.Tick/CanActivate/Activate`；地图 raycast 和真实门 API 需实服确认。 |
| `dclass.d20384.experimenter` 实验狂徒 / 90 | 使用 SCP-207 或抛出 SCP-018 后，30 秒内最多免除一次能被明确关联到该物品的负面伤害；当前只识别这两类具体路径，不把所有异常效果都说成免疫。 | 高风险试验：消耗 20 HP（使用前必须 >20），随机获得启用研究池中的 SCP-207/018/268/1853；背包满、池为空或加物失败则不扣 HP/不扣冷却。冷却 120 秒。 | `TrackNegativeEffectItem/IsIdentifiedItemNegativeEffect/Activate`；已有物品伤害归因边界测试，实服物品时序仍须验证。 |
| `dclass.d11424.lucky` 倒霉幸运儿 / 85 | 每次可处理的非强制伤害有 15% 概率完全阻止；无次数上限。 | 背水一搏：消耗 20 HP（生命必须 >20），输出伤害倍率 1.20，持续 15 秒；冷却 100 秒。 | `DClassVariantRuntimeService.HandleHurting/Activate`、`DClassAbilityPolicies`；随机概率与伤害边界有测试。 |
| `dclass.d2179.disaster-survivor` 灾难幸存者 / 110 | 原版 Warhead 进入活动倒数，或 `Cassie.IsSpeaking` 被观测到时，速度变为 1.10 倍。CASSIE 由每次能力 Tick 轮询，观测到播报时生成 0.5 秒窗口；不监听或生成专属广播。 | 绝境求生：恢复最多 15 HP，受到伤害乘数为 0.85，持续 10 秒；冷却 120 秒。 | `DisasterBoostState`、`DClassVariantRuntimeService.Tick/Activate`；播报轮询和 Warhead 状态需 live 验证。 |
| `dclass.d217.infection-carrier` 感染载体 / 95 | 死亡时在死亡位置对 5 米内所有其他存活连接玩家造成 500 爆炸伤害；爆炸实际击杀的同局人类才安排 0.1 秒后转成 049-2。死后效果依赖捕获到的死亡位置。 | 感染觉醒：冷却 90 秒，激活窗口 10 秒；窗口内成功命中的敌人附加每秒 2 HP、持续 5 秒的毒伤。主动本身没有额外血量消耗。 | `DClassVariantRuntimeService.HandleDied/HandleHurt/Tick/DetonateCarrier`；转换与中毒状态在纯逻辑测试，真实伤害/改职 Hook 需实服确认。 |

## Scientist

| Variant / 初始生命 | 被动：触发、效果与限制 | 主动：槽位、效果、持续/冷却与资源 | 实现与验证 |
|---|---|---|---|
| `doctor.bright` Dr. Bright / 200 | 意识转移：死亡位置 15 米内选择人类候选并等待 8 秒重验。当前没有安全原子化身体、Role、物品和控制权交换 API；候选准备后报告不可用，不转移、不消耗额度。此技能为 `BLOCKED`，不是已完成重生机制。 | 异常研究 / Slot1：随机给一个启用研究物品，并把移速乘 0.90 持续 20 秒；冷却 120 秒。需要空闲背包和可用物品池。 | `ScientistVariantRuntimeService.PrepareBrightTransfer/Activate`；候选验证与 `PreparedButUnsupported` 有测试，转移功能 blocked。 |
| `doctor.clef` Dr. Clef / 200 | 危险直觉：敌对 SCP 进入 10 米视线内时，给本人 SCP-1344，效果 10 秒，按目标 contact cooldown 40 秒。 | 影遁 / Slot1：Fade 255 + 速度 1.15 倍 8 秒；冷却 90 秒。攻击、开枪、开门、用物品、投掷、丢弃或伤害门时解除。 | `ScientistVariantRuntimeService.UpdateProximity/NotifyPlayerAction/Activate`；Effect/动作释放有纯逻辑覆盖，视觉效果需客户端验证。 |
| `doctor.kondraki` Dr. Kondraki / 180 | 击杀敌对玩家恢复 10 HP，生命上限为该被动软上限 150 HP。 | 蝴蝶风暴 / Slot1：敌对玩家在 5 米内时施加视野干扰 6 秒；冷却 100 秒。没有目标时不创建目标效果。 | `ScientistVariantRuntimeService.HandleDied/Activate`；治疗上限与目标筛选有测试，效果客户端视觉需实服验证。 |
| `doctor.gears` Dr. Gears / 90 | 无独立被动。 | 机械重构 / Slot1：冷却 75 秒；尝试修复准星目标门，目标不可用时以 20 AHP 作为替代。无额外持续时间。 | `ScientistVariantRuntimeService.Activate` 与 `ResearchScpItemPool` 同模块；Door/Health API 的实服结果未在纯逻辑测试中证明。 |
| `scientist.iceberg` Dr. Iceberg / 95 | 冷静推理：敌对 SCP 进入 10 米视线后，本人获得 SCP-1344 5 秒；每目标 cooldown 60 秒。 | 冻结判断 / Slot1：持续 10 秒、速度 1.10 倍，并阻止 SCP-207 Cardiac Arrest 负面效果；冷却 80 秒。不是对所有伤害或效果免疫。 | `ScientistVariantRuntimeService.UpdateProximity/HandleReceivingEffect/Activate`；状态策略有覆盖，真实 Effect API 需服务器验证。 |
| `scientist.light` Dr. Light / 100 | 权威调度：10 米内同阵营队友获得 1.05 倍移动速度。设计中的开门速度子项受 EXILED 9.14.2 缺少 per-player interaction rate API 阻塞，当前并未施加。 | 紧急指令 / Slot1：存活同阵营对象获得输出伤害和移动速度 1.10 倍，持续 10 秒；冷却 120 秒。大声说话 / Slot2：尝试获取广播麦克风覆盖 30 秒；冷却 120 秒。该技能是 Intercom override 请求，不产生 CASSIE 文本。 | `ScientistVariantRuntimeService.UpdateLightAura/UpdateLightOrders/UpdateMicrophoneLeases`；Door speed 是 `BLOCKED` 子项，麦克风及客户端体验需实服确认。 |
| `scientist.maynard` Dr. Maynard / 75 | 危险研究：击杀敌对目标后最大生命和当前生命按目标角色增加，最高 300 HP；ClassD/Scientist +2，Guard/Tutorial +3，Private/Specialist/Rifleman/Conscript +5，Sergeant/Marauder +6，Captain/Repressor +8，其余 +0。 | 实验事件 / Slot1：传送至解析成功的收容间位置，安全模式 15 秒期间阻止对内/对外伤害；冷却 90 秒。研究成果 / Slot2：生命需 >20、背包有空位、池有物品；消耗 20 HP 得随机研究物品；冷却 60 秒。 | `ScientistVariantRuntimeService.HandleDied/Activate`、`MaynardMaxHealthPolicy`；出生阵营 override 与原版 winner 差异需明确，Teleport 安全候选测试不等于地图实服通过。 |

## 全局限制与验证

研究物品池由 `ResearchScp207Enabled`、`ResearchScp018Enabled`、`ResearchScp268Enabled`、`ResearchScp1853Enabled` 控制；抽取时从启用项均匀随机，若给物失败会从池中移除不可用项。所有技能都是独立角色能力，不依赖事件卡批准，也不让事件玩家绕过原版 Escape、核弹或胜负结算。

主要实现位于 [`DClassVariantRuntimeService.cs`](../../../../RoleVariants/Runtime/DClassVariantRuntimeService.cs)、[`ScientistVariantRuntimeService.cs`](../../../../RoleVariants/Runtime/ScientistVariantRuntimeService.cs)、[`DClassVariantCatalog.cs`](../../../../RoleVariants/Humans/DClassVariantCatalog.cs) 和 [`ScientistVariantCatalog.cs`](../../../../RoleVariants/Humans/ScientistVariantCatalog.cs)。相关用例见 `Evaluation.Tests/RoleVariantTests.cs`、`M07BatchBTests.cs` 和 `M07ValidationTests.cs`。目录描述、纯逻辑测试、shim-assisted typecheck 与实服结果属于不同验证层级，记录方式见[测试与验证](../../TESTING.md)。
