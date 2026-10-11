# FOUNDATION_ALPHA1_COMMAND — Alpha-1 指挥资产护送 v2

**Draft Status：CONDITIONAL GAMEPLAY CANDIDATE；DESIGN BLOCKED（目标意义与授权未批）**
**Content Treatment：REWORK（提案）｜Framework Strategy：SHARED custody / escort｜Deployment Frequency：PENDING**
**范围：**保留正式 Event ID；不重写正式卡。候选只讨论一件当前回合已存在的物理 O5 Keycard，不把持卡人称作 O5、指挥官或有罪人员。

## Part A — Gameplay Design

### 1. 事件前提与真实目标核对

Alpha-1 的页面级身份与 O5 直接命令安全有关。[P8-LORE-001；MTF_GOI_LORE.md] 这不等于 Site-02 本局自动存在可保护的 O5 人员、命令链故障或拘束权限。

| 目标 / 前提 | 分类 | 当前核对 |
|---|---|---|
| O5 Keycard 物品类型 | VANILLA STATE（物品类别）；具体当前回合实例未核实 | 真实背包/地面 Pickup 才算目标；不因地图或历史卡出现过这个词就假设它存在。 |
| 指定卡的同轮身份、当前持有人、掉落/易手位置 | PENDING PROVIDER | 现有 Round Snapshot/M05 不追踪单件 Pickup identity 与 custody。 |
| 该实体卡在项目设定中是命令连续性资产，且本局面临真实风险 | UNSUPPORTED PREMISE / OWNER DECISION REQUIRED | 普通高权限门卡不等于 O5 人员、合法命令或紧急授权。 |
| 玩家对目标卡的任务 Brief | CUSTOM OBJECT PROPOSAL（信息表现） | 仅在 Owner 选定实际现存卡实例并批准意义后，向参与 Alpha-1 显示来源、最近持有人和时间。 |

没有真实目标、命令安全事件提供者与项目授权就不派遣。不能生成 O5 卡、命令人员、违规者或“非法操作”标签来填空。

### 2. 独立使命与权限边界

**条件式使命：**保护一件已被负责人认定为本回合命令连续性资产的实际 O5 Keycard，并把同一物品护送至地表 Foundation 保管位置。任务对象是卡的 custody，不是卡持有人身份；持卡人拒绝同行即中止，不强制转阵营、拘束、搜身、缴械或处置。

Alpha-1 与 E11 的差异只在经批准的命令资产保护；与 NU-7 NWS 的差异是后者围绕核弹状态及其授权流程。任何 Door access、O5 Card 本身或 Alpha-1 名称都不授予小队最高指挥权。Alpha-1 不决定核弹是否合法，不越过既有 Foundation Faction Policy，不添加 D-Class 规则。

### 3. Spawn、简报、信息与第一分钟

**条件简报示例：**“已确认的命令资产：同轮 O5 Keycard（目标实例 ID）；最近记录位置/持有人及时间：…。目标是保护并随自愿保管人带到 Surface。卡片访问权限不等同于 holder 身份或对 Foundation 人员的处置授权。情报失效时以现场为准。”

出生位置候选为 MTF Surface，仍需地图验证。玩家第一分钟确认卡与自愿保管人是否仍在 Brief 位置，接触并口头询问是否接受护送。卡已移交、丢失或保管人拒绝时立刻报告“目标不成立”，不搜全图找同类型卡。

玩家知道任务对象、任务边界及最后观察时间；不知道为何命令链受威胁、对手意图或持卡人身份。这些未知必须来自获批 Provider，不由 Alpha-1 自己定罪。

### 4. 时间顺序 Gameplay Walkthrough

1. **接触：**Alpha-1 在可信的最后记录地点见到当前携卡 Foundation 玩家。两名队员可以分别观察已知的最近路线入口与 Surface 通道，其余成员陪同；所有人照常移动和作战。
2. **同意护送：**持卡人愿意同行，队员与其协商走一条真实可通行的路线；不要求交出卡，也不改变该玩家的门卡使用权。
3. **沿路转移：**队伍依门、楼梯、电梯实际状态前进。护卫观察追兵；通信员通过普通 Radio/语音告知路线变化。任务 HUD 的 last-known 只随 Provider 的真实 pickup/holder 更新，不追踪墙后敌人。
4. **反制分支：**对手攻击或夺走卡时，队伍能在看见卡的前提下抢回、护送持有人改道；若卡被藏匿或物品 identity 无法证明，停止搜索并记未解决。
5. **交接：**同一实例在 Foundation 持有人手中抵达已批准的 Surface handoff 区后，记为“保管抵达”。不会自动把持有人登记为 escaped，不判 Foundation 获胜。

### 5. 队友、反制与两种以上局势分支

| 局势 | 玩家处理 | 结果 |
|---|---|---|
| 持卡人同意并且物品仍被确认 | 陪同、压制真实来袭者、选择另一个原生可达路线 | 目标 custody 持续跟踪。 |
| 持卡人拒绝、离场或主动放弃任务 | Alpha-1 不强行抓人，退出本目标 | 任务 Aborted / Unresolved；持卡人继续原版身份。 |
| 对手夺卡或持卡人死亡掉落 | 只有当同一 Pickup 可直接看见/辨认时才可重新拾取；使用原生通路撤离 | 卡到达则完成；被毁/藏匿/身份丢失则失败，不凭 last-known 反复搜图。 |
| M02 Wave、Warhead 或 Round End 改变局势 | 按原版流程；若目标窗口已失效则关停 Escort 提示 | 不扣留任何人、不接管控制面板。 |

敌人可杀伤/分散护卫、夺卡、迫使走另一条门路；没有审问、羁押或“识别违法持卡者”的反制玩法。队友可以互换观察/护卫职责，玩家可自由继续战斗或撤出。

### 6. Outcome、异常生命周期与 Anti-Stall

- **成功：**同一物品实例被可信 Provider 记录为 Foundation 自愿保管人携至已批准 Surface handoff 区；只表示命令资产保护任务完成。
- **失败 / Aborted / Expired：**目标不存在、携卡人拒绝、目标已被毁/无法找回、参与者全失格、同轮变化或任务期限到期。未设置有限 TTL 前不能启用。
- **真实结果：**具体卡的物理位置和持有人改变；不等同于授权执行、指挥权移交、卡的复制/删除或原版逃脱。
- **死亡 / 换角 / 断线：**跟随真实 Pickup/持有人事实；不因角色变化判某人违法。无法确认同一卡时以未解决结案。
- **Anti-Stall：**拒绝即刻结束；掉落物无可确认身份、不可达或 TTL 到期即停止追踪；不追单人、不锁 Surface、不等到回合最后玩家。M05 没有 item predicate，因此当前禁止部署。

### 7. 身份、相似性与玩家流程十问

- **Primary Gameplay Verb：**Escort。**Secondary：**Secure、Recover。
- **Signature Mechanic：**围绕已批准的命令资产与自愿持有人，保护同一物理对象的 custody；不靠高层指挥权限制造玩法。
- **与 Alpha-4 / Delta-5：**可共享 Pickup identity、掉落、易手、handoff API；Alpha-4 追异常物流 provenance，Delta-5 截断 rival acquisition，Alpha-1 保护经批准的命令资产。若目标只变成任何高等级钥匙卡，身份失败。
- **SL Anchors：**VANILLA STATE：现存 O5 Keycard、玩家、Pickup、门、Surface；EXISTING EE FACT：M05 只有人口/危机等上游事实，不含单件 Pickup custody；PENDING PROVIDER：当前目标实例/保管关系；无新增 O5 人物。
- **Lore：**SOURCE-DERIVED：Alpha-1 与 O5 命令安全关联；PROJECT ADAPTATION：护送一个命令资产；UNSUPPORTED：Site-02 本局存在该资产保护授权或权限冲突。
- **暂定评分：**SL Fit 4；Lore Fit 4（身份方向）、Gameplay Value 3（仅目标成立）；Novelty 2–3；复杂度 STANDARD。未通过 Gate A。
- **Anti-Stall 风险：**MEDIUM；同物身份、载体拒绝和有限时限必须可结案。

| 玩家流程问题 | 状态 | 说明 |
|---|---|---|
| 为什么派 Alpha-1 | FAIL | 缺经批准的命令风险事实/授权。 |
| 第一行动明确吗 | PARTIAL | 先接触已识别持卡人；定位 Provider 不存在。 |
| 信息如何产生/过期 | PARTIAL | 要求时间戳与易手更新，尚无 Provider。 |
| 有具体动作吗 | PASS | 接触、护送、改道、目视抢拾、送至 Surface。 |
| 对手有非击杀反制吗 | PASS | 夺卡、藏匿、迫使改道。 |
| 分支改变任务吗 | PASS | 同意 / 拒绝；安全 / 遗失。 |
| Outcome 有真实影响吗 | PARTIAL | 物理 custody 有意义，但命令资产意义待批。 |
| 目标/人员异常有结案吗 | PARTIAL | 规则明确，item identity 与 lifecycle 未实现。 |
| 保持 Vanilla / M02 吗 | PASS | 不授予权力，不改 Winner/Wave。 |
| Anti-Stall 明确吗 | PARTIAL | 拒绝/失物可结束；TTL 仍待定。 |

## Part B — Runtime Mapping

| 映射 | 候选语义 / 状态 |
|---|---|
| Event ID / 旧 Header | FOUNDATION_ALPHA1_COMMAND 保留；旧 L4、GOI/Warhead OR 与装备不自动通过。 |
| Category / Source / Eligibility | 历史为 Support/Foundation；分类不在本稿批准。必须由 M05 使用真实上游条件 AND 已批准命令资产风险。不能把 WarheadUnlocked 或 GOI 本身当作命令链故障。 |
| Facts / Target Status | O5 Keycard 单件身份、来源、持有人、round scope、掉落/毁损、授权风险 Provider 均 PENDING_PROVIDER / OWNER DECISION REQUIRED。当前 Crisis tag 只有 AND、M05 没有 item predicate。 |
| M02 / Participants | Foundation 专业成员来源、同人多事件 Reservation、角色和死亡释放需 ParticipantLease；不得扩 M02 wave 或锁 Spectator。 |
| Relations / Permission | 默认按原版 Foundation/Faction Policy；不新增 hostile 关系、内部执法、拘束、搜查或改变好友规则。Authorizer 与卡片保护的 project premise 未定。 |
| Objective / Ownership | Event 对象是一个真实 Pickup instance；需要 ItemIdentity/Custody Provider。锁定 RoundId + EventInstanceId + 目标 identity，不复制/生成替代卡。 |
| Presentation | 向参与者展示来源、时间、last-known 与失效提示；需 Shared HUD owner。禁用全图追踪和公开标记所有玩家。 |
| Outcome / Cleanup | Objective、Lifecycle、Participant、Vanilla Outcome 四轴独立（DD-06）。清理只删本实例提示/reservation；不销毁、复位或伪造物品持有状态。 |
| Runtime / Live Blockers | Event Pack 尚未实现；Item identity/holder hooks、M05 Fact 条件、ParticipantLease、HUD、测试物品易手/隐藏/死亡掉落、Surface handoff 与实服测验均缺失。 |

## Content Treatment / Evidence / Decisions

- **Content Treatment：**REWORK 提案，不改 Phase 7 Verdict。**Framework Strategy：**SHARED custody/escort。**Deployment Frequency：**PENDING。
- **Source-derived：**P8-LORE-001 描述 Alpha-1 与 O5 高级命令/安全关联；这不是对现场玩家的权限授权。[Phase8 MTF_GOI_LORE.md]
- **Approved Decisions：**DD-06 Outcome 与 Vanilla Winner/Round End 分开；DD-03 仅限 E11，不被扩成通用 D-Class 政策。DD-01 / DD-02 / DD-04 / DD-05 / DD-07 原样不动。
- **Design Inference：**如果项目负责人正式承认一件现存 O5 卡可作为命令连续性资产，并提供本局风险事实，Escort 可将身份落到可携带物。此推论未获批，也不是 P8 研究事实。

## Legacy Difference

| 正式旧卡内容 | v2 提案 | 仍待解决 |
|---|---|---|
| 多个目标打包、核弹操作、人身拘束、自动敌对与关系覆盖 | 仅保留一件同轮真实 O5 Keycard 的条件式保护；不推定持卡人身份或权限 | 命令资产意义、同轮实例、授权和交接位置未批准 |

## Design Change Log

| Change ID | 调整 | 依据 | 剩余风险 |
|---|---|---|---|
| A1-01 | 将多个目标收窄为同轮单件真实物品 | Phase 9 inputs；历史卡 | ItemIdentity / Custody Provider 未实现 |
| A1-02 | 取消拘束、处置和权限推断 | P8-LORE-001；缺少 Owner Policy | 命令资产设定及任务授权未批 |
| A1-03 | 排除 Warhead 操作 | DD-06；RUNTIME_CONTRACTS | 不得将护送结果等同于命令权移交或 Winner |

## Research Gaps / Owner Decision Dependencies

1. **OWNER DECISION REQUIRED：**O5 Keycard 在本项目中是否是要保护的命令连续性资产；谁可授权任务和交接；不默认持卡人是 O5。
2. **PENDING PROVIDER：**当前回合是否存在同一物品实例、持有人、目标区域、有效期限与可核验的威胁事实。
3. **Faction Policy：**任何 Foundation 内部攻击、拘束、Badge 定罪均不在本稿，未来若提出必须重新批准。
4. **Research：**P8 只支持组织身份摘要；没有 Site-02 Alpha-1 玩家/任务先例、测试服接受度或安全行动证据。
5. **替代方向：**负责人若不认可 O5 卡的命令资产设定，保持 DESIGN BLOCKED，转为 Alpha-1 身份/Profile 研究候选；不改成随便护送 Scientist、普通钥匙卡或 Warhead 目标。
