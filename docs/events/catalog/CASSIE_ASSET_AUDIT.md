# Emergency Events — CASSIE 广播资产核查记录

原始核查日期：2026-10-11；当前目录状态更新：2026-11-08。本记录只核对文档内容完整性，不表示广播通过词库验证、事件已实现或服务器已验证。

整理前基准为 `b0b0360cb9ebb71805c474c13b68fb994ec66713`（`b0df3da^`）的 `docs/EVENT_DESIGN.md`。对照当前技术规格、[整理前归档](../../archive/event-design/EVENT_DESIGN_PRE_TIMELINE_20261011.md)、Git 历史和可用本地备份，原始 47 份事件专属广播均有记录。`CHAIN_UIU_BIOHYBRID_RAID` 已于 2026-11-08 按负责人要求从现行事件目录移除；其广播文本保留在本审计的历史小节。现行技术规格包含其余活动卡的广播；中文显示文本、语音词串与 `<color>`、`<link>`、`<split>` 格式控制符按原始资产记录。

本次恢复的是 Nu-7 CBRN 卡遗漏的 **NATO_A～NATO_Z 呼号映射表，共 26 条**。表格已按原稿逐行恢复到[呼号映射](EVENT_TECHNICAL_SPEC.md#foundation-nu7-cbrn-callsign-map)，`VoiceToken` 与 `DisplayCallsign` 的共通规则继续集中在技术规格 §2.2。人员入场广播的既有时机仍为角色与装备成功后播放一次，见技术规格 §7.1；系统广播保留各卡原有触发事实。未发现无法恢复的历史广播原文。

全部广播仍为 `CASSIE_VALIDATION_PENDING`。未执行目标服务器的 `cassiewords`。Nu-7 历史广播示例固定使用 ECHO / NATO_E，而启动字段随机选择 NATO_A～NATO_Z；原稿未指定动态替换绑定方式，此项仍待确认，未改写原文。暂停事件同样保留广播资产。

## 逐事件核查结果

下表的“完整保留”只指原始文本相同；部署资格、审批状态和词库可用性由各自权威规格决定。

| Event ID | 事件 | 核查结果 | 当前资源位置 |
|---|---|---|---|
| `GOI_FACILITY_ASSAULT` | GOC 攻击组核弹行动 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#GOI_FACILITY_ASSAULT) |
| `GOI_GOC_ASSESSMENT` | GOC 评估组侦察 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#GOI_GOC_ASSESSMENT) |
| `GOI_GOC_THAMATURGIC_STRIKE` | GOC 奇术攻击组 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#GOI_GOC_THAMATURGIC_STRIKE) |
| `GOI_UIU_INVESTIGATION` | FBI 特异事故处调查行动 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#GOI_UIU_INVESTIGATION) |
| `GOI_CHAOS_ALPHA_ASSAULT` | 混沌 Alpha 重型装备队 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#GOI_CHAOS_ALPHA_ASSAULT) |
| `GOI_CHAOS_SABOTAGE_CELL` | 混沌破坏小组 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#GOI_CHAOS_SABOTAGE_CELL) |
| `GOI_GRU_P_INTERVENTION` | GRU-P 介入行动 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#GOI_GRU_P_INTERVENTION) |
| `GOI_SCARLET_KING_RITUAL` | 猩红之子仪式 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#GOI_SCARLET_KING_RITUAL) |
| `GOI_SERPENTS_HAND_RESCUE` | 蛇之手救援行动 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#GOI_SERPENTS_HAND_RESCUE) |
| `GOI_GOC_BIO_RECOVERY` | GOC 生物样本回收 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#GOI_GOC_BIO_RECOVERY) |
| `CHAIN_UIU_BIOHYBRID_RAID` | UIU 生物混合体突袭 | 2026-11-08 已移出现行事件目录；仅保留广播历史 | [历史广播记录](#CHAIN_UIU_BIOHYBRID_RAID_HISTORY) |
| `FOUNDATION_NU7_CBRN` | NU-7“落锤” CBRN 代号作战小组 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#FOUNDATION_NU7_CBRN) |
| `FOUNDATION_ALPHA1_COMMAND` | Alpha-1“红右手”指挥安全行动 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#FOUNDATION_ALPHA1_COMMAND) |
| `FOUNDATION_BETA7_BIO` | Beta-7“疯帽商”生物危机响应 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#FOUNDATION_BETA7_BIO) |
| `FOUNDATION_ETA10_VISUAL` | ETA-10“非礼勿视”视觉危机响应 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#FOUNDATION_ETA10_VISUAL) |
| `FOUNDATION_ALPHA4_COURIER` | Alpha-4“Pony Express”异常物运输回收 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#FOUNDATION_ALPHA4_COURIER) |
| `FOUNDATION_DELTA5_SWEEP` | Delta-5“前线奔跑者”深度掩护回收 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#FOUNDATION_DELTA5_SWEEP) |
| `FOUNDATION_GAMMA5_AP5` | Gamma-5“红鲱鱼”AP-5 信息行动 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#FOUNDATION_GAMMA5_AP5) |
| `FOUNDATION_QRT` | 基金会快速反应部队 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#FOUNDATION_QRT) |
| `FOUNDATION_ALPHA9_SURFACE` | Alpha-9“最后的希望”人形异常协同 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#FOUNDATION_ALPHA9_SURFACE) |
| `FOUNDATION_TAU5_RECURSION` | Tau-5“轮回”复生行动 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#FOUNDATION_TAU5_RECURSION) |
| `FOUNDATION_E11_SWEEP` | Epsilon-11 常规清扫 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#FOUNDATION_E11_SWEEP) |
| `FOUNDATION_ZETA9_MOLE_RATS` | Zeta-9“鼹鼠”地下渗透 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#FOUNDATION_ZETA9_MOLE_RATS) |
| `FOUNDATION_PSI7_ENGINEERING` | Psi-7“Home Improvement”异常建筑处理 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#FOUNDATION_PSI7_ENGINEERING) |
| `FOUNDATION_SIGMA9_RECON` | Sigma-9“Valkyries”空中支援标定 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#FOUNDATION_SIGMA9_RECON) |
| `FOUNDATION_NU7_INFANTRY_ASSAULT` | NU-7 步兵连设施夺回 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#FOUNDATION_NU7_INFANTRY_ASSAULT) |
| `FOUNDATION_NU7_ENGINEER_RESPONSE` | NU-7 战斗工兵响应 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#FOUNDATION_NU7_ENGINEER_RESPONSE) |
| `FOUNDATION_NU7_NWS_SECURITY` | NU-7 核武器安全分支 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#FOUNDATION_NU7_NWS_SECURITY) |
| `FOUNDATION_MU4_CYBER_RESPONSE` | Mu-4“Debuggers”电子异常响应 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#FOUNDATION_MU4_CYBER_RESPONSE) |
| `FOUNDATION_KAPPA10_CYBER_ANOMALY` | Kappa-10“Skynet”网络异常处理 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#FOUNDATION_KAPPA10_CYBER_ANOMALY) |
| `FOUNDATION_LAMBDA5_REALITY_STABILIZATION` | Lambda-5“White Rabbits”现实稳定行动 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#FOUNDATION_LAMBDA5_REALITY_STABILIZATION) |
| `FOUNDATION_THETA90_TOPOLOGY` | Theta-90“Angle Grinders”拓扑异常处理 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#FOUNDATION_THETA90_TOPOLOGY) |
| `FOUNDATION_IOTA10_JURISDICTION` | Iota-10“Damn Feds”证据管辖移交 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#FOUNDATION_IOTA10_JURISDICTION) |
| `FOUNDATION_OMEGA1_ETHICS_REVIEW` | Omega-1“Law’s Left Hand”基金会伦理审查 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#FOUNDATION_OMEGA1_ETHICS_REVIEW) |
| `FOUNDATION_MU13_INCORPOREAL` | Mu-13“Ghostbusters”无形异常追踪 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#FOUNDATION_MU13_INCORPOREAL) |
| `FOUNDATION_BETA1_COUNTERINFILTRATION` | Beta-1“Cauterizers”反渗透行动 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#FOUNDATION_BETA1_COUNTERINFILTRATION) |
| `SYSTEM_ARI_DOOR_OVERRIDE` | ARI 远程门禁接管 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#SYSTEM_ARI_DOOR_OVERRIDE) |
| `SYSTEM_ARI_LIGHTS` | ARI 灯光与电力异常 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#SYSTEM_ARI_LIGHTS) |
| `SYSTEM_EMERGENCY_EVACUATION` | 设施紧急疏散协议 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#SYSTEM_EMERGENCY_EVACUATION) |
| `SYSTEM_079_FACILITY_TAKEOVER` | 系统级设施接管 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#SYSTEM_079_FACILITY_TAKEOVER) |
| `SYSTEM_DECONTAMINATION_OVERRIDE` | LCZ 净化协议提前启动 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#SYSTEM_DECONTAMINATION_OVERRIDE) |
| `SYSTEM_GENERATOR_CASCADE` | 应急发电机级联故障 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#SYSTEM_GENERATOR_CASCADE) |
| `SYSTEM_POCKET_RIFT` | 空间裂隙 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#SYSTEM_POCKET_RIFT) |
| `SYSTEM_MEMETIC_BROADCAST` | 认知危害广播 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#SYSTEM_MEMETIC_BROADCAST) |
| `SYSTEM_DEADMAN_SWITCH` | 核弹死手协议 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#SYSTEM_DEADMAN_SWITCH) |
| `CHAIN_RANDOM_CHAMBERS` | 随机房间行动 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#CHAIN_RANDOM_CHAMBERS) |
| `CHAIN_FACILITY_BLACKOUT` | 设施黑障扩散 | 原文完整保留，已迁移 | [专属广播](EVENT_TECHNICAL_SPEC.md#CHAIN_FACILITY_BLACKOUT) |

## 已移出目录事件的广播历史

<a id="CHAIN_UIU_BIOHYBRID_RAID_HISTORY"></a>

以下内容仅作为历史广播资产保留；`CHAIN_UIU_BIOHYBRID_RAID` 已从当前事件目录和技术规格移除，不可由此历史记录恢复为候选事件。

~~~text
<color=#FF7F50>联邦调查局特异事故处</color>已进入设施。<link=" Attention All Personnel . The F B I Anomaly Unit HasEntered "><split>检测到生物危害。<link=" Biological Hazard Detected "><split>立即报告异常位置。<link=" Immediately Report Anomaly Location ">
~~~
