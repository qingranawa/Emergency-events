# M07 — Role Variants

M07 消费 M01 已锁定的开局槽位，分配具体身份，并为已列明角色提供技能、Badge、HUD 与回合内状态。它不改变总人数、不接管中途原版增援、不注册 M05 事件，也不替代原版 winner 计算。

**状态：`PARTIAL`。** 开局变体分配、主动技能运行时、SCP augmentation、HUD/Badge 策略、WorldEffect 和多数纯逻辑测试已存在；不同能力仍受真实客户端/服务端 API 限制。Bright 身体转移、Dr. Light 开门速度和玩家 List gameplay Badge 为 API 阻塞项；多 939、部分武器及视觉效果仍待隔离服/live 验证。

## 分配与身份

M01 建立 RoundId、SCP 总槽位、Security Opening Pool、D-Class/Scientist 槽位和锁定玩家 ID。M07 只在开局分配回调使用这些槽位。若分配过程中某玩家离线，槽位不由 late join 替代。禁用 `RoleVariants.Enabled` 时，M01 使用兼容 SCP 策略：SCP-939 最多两只，其他 SCP 物种最多一只；启用 M07 后三种 939 Variant 独立计数，各自至多一只，可以同局出现。

Security Pool 按一对一分成原版 `FacilityGuard` 和真正 Chaos 阵营 `ChaosConscript` 的 `chaos.infiltrator`；奇数余数留作 vanilla Guard，但当前 16–45 人组成行的 pool 全为偶数。两队收到 M01 对应的共同初始物品，Foundation Security 额外获得 Radio，并可按配置传送到相反的 HCZ Elevator A/B。变体徽标会优先于通用开局标题显示。

D-Class 与 Scientist 按锁定角色槽位分配特殊变体；0–10 槽位的特殊人数表为 `0,1,1,2,3,3,4,5,6,6,7`；大于 10 时按 70% 四舍五入（`AwayFromZero`），至少留一个 vanilla 槽。每个 VariantId 全局唯一且每局至多一个。Scientist 首先可分配至多一位 named doctor；若开局 SCP roster 含 079 且 Scientist 特殊配额至少为 2，必须纳入 Maynard。

Maynard 的 EXILED BaseRole 仍为 Scientist；M07 将 `FactionIdentity` 覆盖为 SCP，用于 M07 Badge、敌友判定和能力选敌。SCP:SL 原生 `Role.Team`、原生友伤与原版 round winner 统计仍按 Scientist/Foundation。Maynard 若找不到可用 HCZ-079 房间，会记录 fallback 并保留 Vanilla Scientist，而非假装已分配变体。

标准 SCP-049、079、096、106、173 和回合中转化产生的 049-2 通过 role-change/开局 hook 挂载增强 profile，不重新参与 M01 的 SCP roster 抽取。详见[人类角色技能](M07/HUMAN_VARIANTS.md)与[SCP 变体与增强](M07/SCP_VARIANTS.md)。

## 主动技能输入与通用运行时

`AbilityRuntime` 是 ActiveSlot1–3 的统一入口。SSS `KeybindSetting` 为玩家设置按键；当前构造默认键依次为 Alpha1、Alpha2、Alpha3，但玩家可在客户端更改。触发顺序是检查当前 RoundId/Variant、槽位能力、冷却、能力专属 `CanActivate`，再调用实际行为；只有实际行为成功才写入 cooldown。缺能力、条件不符或执行失败均不扣冷却。

目前所有启用的主动技能使用 Slot1；Dr. Light 的 Loud Speech 和 Maynard 的 Research Results 使用 Slot2。没有 M07 正式运行能力使用 Slot3，但公共 runtime 支持最多三个。绑定、冷却、角色身份与持续效果状态按 player ID 和 RoundId 隔离；身份变化、死亡、断线、下一局和插件卸载释放相应 player-owned 资源。玩家的 SSS binding 和 default key 不在服务器 `Config` 中配置。

## 身份呈现与效果所有权

`SharedPlayerHudService` 汇合 M07 的身份、技能冷却、持续效果、目标提示与 M06 的 O4 panel，再使用一个共享 Hint 渲染通道。HUD 的优先级和时段管理在 `SharedHudComposer`；M07 不能各自覆盖 O4 Hint。

M07 身份 Hint 由 `AbilityHudPresentation` 统一排版：阵营/身份标签、加大角色名、角色短定位、被动特性、主动技能槽与冷却/持续状态。人类特殊个体、SCP 增强体、SCP-939 变异个体和 Maynard 使用各自颜色与短标识；动态效果继续读取原运行时状态提供者，技能拒绝与角色专属提醒采用醒目警示样式。M07 身份片段固定使用 priority 30，技能警告使用 priority 80，M06.O4 仍使用 priority 20。EXILED Hint 没有经验证的锚点/偏移接口，因此不承诺固定屏幕区域；共享合成器仍按片段优先级输出一条 Hint。

`VariantBadgeService` 以 viewer-local `CustomInfo` 显示头顶身份，不修改全局 `RankName`、`RankColor`。Visibility、头顶显示和玩家 List 显示由 Badge Model 分开表达；EXILED 9.14.2 未提供安全的独立 gameplay Player List badge 写入面，因此 `ShowInPlayerList=true` 目前只是声明，实际玩家列表呈现是 `BLOCKED`。

Movement/伤害/状态效果通过 source lease 挂载，以来源释放而非粗暴重置全局值。`RoomVisualLeaseService` 记录污染光色写入前后的值；只有房间当前光色仍等于 M07 所写 tint 时才恢复，避免覆盖别的系统改色。049 污染是房间 WorldEffect：owner 死亡、改职或断线不清理；时间到、成功 Cleanse、回合结束、管理员禁用或插件卸载才清理。调用方 Cleanse 使用 room、allowed tags、source ability 和 reason，不依赖具体污染 effect 类型。

## 配置、接口与测试

`RoleVariantConfig` 有角色开关、初始生命值与技能值；完整字段、默认值和校验边界集中列在[身份呈现、生命周期与配置](M07/RUNTIME_AND_CONFIGURATION.md)，技能数值和类/方法定位列在两份能力参考中。模块级调用链与限制见 [`RoleVariantRuntimeManager.cs`](../../../RoleVariants/Runtime/RoleVariantRuntimeManager.cs)、[`RoleVariantConfig.cs`](../../../RoleVariants/RoleVariantConfig.cs)、[`Plugin.cs`](../../../Plugin.cs)。

纯逻辑用例包括 `RoleVariantTests.cs`、`ScpAugmentationTests.cs`、`WorldEffectTests.cs`、`M07BatchBTests.cs`、`M07ValidationTests.cs` 与 `M07RepairTests.cs`。近期历史测试结果、shim-assisted typecheck 与实服缺口详见[测试与验证](../TESTING.md)；本次是否成功重新运行以本轮记录为准。纯逻辑测试不证明 EXILED Hook 在实际服务器触发，也不证明客户端确实看见 Hint/Badge/物品。

测试字段、历史设计和暂定 API 方案不能写成已交付能力。DD-01～07 仍以决策登记为准；Eta-10、V2 新增 MTF 和 47 张事件卡的扩展也不属于 M07 当前范围。
