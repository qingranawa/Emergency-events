# FOUNDATION_QRT — 独立事件价值审查

**状态：DESIGN REVIEW · INDEPENDENT EVENT DEFERRED (DD-07 APPROVED) · PROFILE NOT APPROVED · NOT RUNTIME READY · NOT PRODUCTION READY**
**Current Independent Event Value：NOT ESTABLISHED** · **Content Treatment：PENDING（independent card is Design Blocked）** · **Framework Strategy：SHARED（candidate response primitives only）** · **Deployment Frequency：PENDING**

本文件评估 QRT 是否需要独立 Event Identity。它不重写正式卡、不删除 FOUNDATION_QRT ID，不批准 Profile，也不改变 Phase 7 或 Phase 7.5 的正式审计结论。

## 1. 当前卡片与审查问题

正式卡把 QRT 描述为按当前指挥缺口快速补位：护住一扇门、帮助基金会人员或支援现场。它的独立流程基本在刷新后结束，没有与普通 Foundation response 不同的 Objective Loop、明确结果或可追踪的任务对象。[EVENT_DESIGN §5.8; EVENT_CONTENT_AUDIT §4.8; EVENT_AUDIT_QUALITY_REVIEW §4.3]

Phase 7.5 指出 MERGE_FRAMEWORK 不适合当作“相同玩法框架”的结论，因为 QRT 原卡没有成熟 Objective Loop 可合并；可共享的只是基础刷新、角色转换和失败恢复。该审查建议重新考虑卡片处置，但没有删除 QRT 或批准新身份。[EVENT_AUDIT_QUALITY_REVIEW §4.3]

本次需回答的不是“QRT 是否有用”，而是：当前仓库是否支持一张独立的 QRT 事件，它什么时候需要出现、为什么原版波次或 E11 不够、QRT 玩家会做什么，以及行动结果能否被观察。

## 2. 当前证据能够与不能够支持什么

- **SOURCE FACT：**仓库现有卡给 QRT 的项目身份是“快速补位、护门、协助人员”；这些职责目前没有独立于 E11 或普通 Foundation reinforcement 的触发事实。[EVENT_DESIGN §5.8; MISSION_IDENTITY.md QRT card]
- **RESEARCH BASIS：**Phase 8 的 [QRT 专项审查](../research/phase8/RARE_HIGH_CONCEPT.md#qrt-focused-review) 把快速支援列为候选问题，但没有证明玩家需要额外 QRT Objective；[Mission Identity 对照](../research/phase8/MTF_GOI_LORE.md) 与现有增援玩家资料也没有形成普遍结论。[P8-COMM-002/004; P8-SL-002]
- **IDENTITY LIMIT：**MISSION_IDENTITY 的 QRT 分数仍是仓库内 provisional 分析；原著职责与实际部署情境没有在本轮重新核实。
- **DESIGN INFERENCE：**“比常规波次快”只有在项目确实控制部署时机、并且存在一个正在恶化的现实缺口时才会改变局势。名称、装备或更短等待本身不能构成任务身份。
- **RUNTIME UNKNOWN：**当前没有 QRT 专属的实时缺口 Provider、独立调度契约或 ParticipantLease。M02 的正常 Primary Wave 选择和时序不得由本方案绕过。

因此，当前缺少支持独立事件的关键前提：具体触发事实、对比 E11 的独特任务行为和可验证世界结果。

## 3. 条件式 Gameplay Candidate

以下只用于比较方案，不代表 QRT 资格已经成立。

### Candidate Mission

**Situation：**基金会现场指挥报告一段仍在使用的设施通路当前被敌对力量压制，若不及时重新取得通行，另一个已经获批的 Foundation 响应会被迫中断或改道。

**Candidate Trigger：**同一 RoundId 内，一个有权限的 Foundation 指挥来源报告“哪一段真实通路正在受压、为何必须现在恢复”。目前没有确认该来源、权限或 Provider；不能让 Director 从角色计数、房门开闭或“需要快速支援”字样自行推断。

**Player Brief：**只给出被报告的局部入口/区域和支援原因，不提供实时敌人坐标。QRT 到场后沿原生通路观察、清除或绕开当前压制点，并报告该路线是否实际恢复通行。

**Primary Verb：**Secure。**Secondary Verbs：**Observe、Support。

**Counterplay：**敌对玩家重新占据走廊、从侧路施压、让最初的缺口报告失效，迫使 QRT 放弃或选择替代路径。若没有真实敌对压力，QRT 不应生成站点或自定义目标来填充时间。

**Result：**只把实际能否通行和原版参与者/门/交战状态作为结果；不赋予 QRT 独立胜利、不强迫参与者撤出、不改 Vanilla Winner。若缺口已自然解决，QRT 不执行空任务并回到原版行动。

**Design Limitation：**这个候选仍与 E11 的局部路线清扫相似。只有“已存在的、限时的现场指挥缺口”成为可靠且不同的资格事实，且任务不是仅仅把同一条 E11 路线行动改叫 QRT，才值得进一步设计。候选不能作为该 Provider 已存在的证据。

## 4. 三个方案比较

| 维度 | Option A — 独立轻量事件 | Option B — Foundation Response Profile | Option C — 暂缓当前独立事件 |
|---|---|---|---|
| 事件形态 | 独立选人/部署，围绕一个真实、紧急、局部的响应缺口执行短行动 | 某个已批准 Foundation 响应中的部署配置；不自行建立第二套任务或胜负 | 保留身份与 ID，不进入独立生产候选，等待真实触发和任务差异 |
| 为什么现在出现 | 必须有本局仍有效的现场缺口和时间敏感原因；当前未有 Provider | 宿主任务实际存在一个短时支援需求；宿主与需求关系尚未定义 | 当前证据不能说明现在需要 QRT；不制造补位理由 |
| 为什么原版 Primary Wave 不够 | 必须证明原版波次时序/选人无法满足这个具体缺口；目前没有 | Profile 只有在已批准宿主任务确有额外即时支援时才有意义 | 不宣称原版波次不够；不抢占正常选择 |
| 为什么不是 E11 | 必须有 QRT 特有触发或不同目标；现有“快、补位、护门”未形成边界 | Profile 的宿主任务而非 QRT 名字决定主要行为；QRT 身份可能只表现为部署时机 | 暂不宣称 QRT 与 E11 的玩法边界成立 |
| 玩家首要行动 | 到达具体受压通路，按现场战况恢复或放弃通行 | 执行宿主事件中一项明确的支援动作；当前没有已批准宿主/动作 | 加入普通 Foundation 回合行动，不生成额外 Objective |
| 及时改变局势 | 只有真实路线压力被缓解时成立 | 只影响宿主任务的实际行动结果 | 无额外局势改变；保留原版行为 |
| 简单增援是否足够 | 如果只要多一批枪手，则独立 Event 没有独立价值 | 如果只需快速补位，Profile 可能足够，但不代表已实现 | 当前不确定；不把一次刷新当成需要独立事件的证明 |
| SL Fit / Round Integration | 依赖原生走廊、Door、玩家战斗；独立抽 Spectator 与 M02 冲突高 | 可复用基础设施，但仍要证明宿主选择与 participant lease；不应控制原版 wave | 最保守；不增加原生 Round End 或 Respawn 影响 |
| Lore / Mission Identity | 需要有来源证据支撑 QRT 的任务范围；当前未建立 | 若只是速度或补员身份，可能仍与 E11 重叠；需要项目定义与后续研究 | 不做额外 lore 判断；保存资料待重新提出 |
| Counterplay / Gameplay Value | 有局部路线反制的可能；“击杀并护门”仍接近普通增援 | 玩法取决于宿主；不会自动使 QRT 身份清晰 | 无 QRT 专属玩法，但避免为了差异而添加虚构目标 |
| Complexity / Runtime | 最低流程可短，但需独立资格、参与者预约、结果和生命周期 | 共享执行框架的潜力较高；需 profile attach、host ownership 和 M02 边界 | 无新增运行时工作；今后重新进入需完整设计 |
| Live Validation | 需要测试缺口提示、实际到场、路线是否及时恢复、Spectator 影响 | 需在宿主任务验证 Profile 是否造成重复或双重预留 | 不进入实服任务测试；只可测试普通增援基线 |
| 主要风险 | 伪造“紧急缺口”、变成重命名的 E11、争抢 Spectator | Profile 被误当独立 Event 或生产配置；宿主资源/人员被重复预约 | 项目短期失去一个快速支援的玩法机会 |

## 5. 问题逐项回答

| 问题 | 当前回答 | 状态 |
|---|---|---|
| 为什么现在需要快速响应？ | 当前没有可验证的独立触发事实；“快速”是标签而非局势。条件式候选需要一个正在受压、且延迟会改变通路可用性的报告。 | DESIGN OPEN |
| 为什么普通 MTF Primary Wave 不够？ | 未证明不够。M02 对正常波次时机与 Spectator 选择有权威；QRT Event 不得绕过或抢先改写它。 | RUNTIME / DESIGN OPEN |
| 为什么不是 E11？ | 现有 QRT 文案的补位、护门、接应都能由 E11/普通 Foundation response 执行。当前答案不能通过 E11 Replacement Test。 | BOUNDARY PARTIAL |
| 哪个具体事实触发 QRT？ | 当前没有已实现 Provider。候选是由有权限的现场指挥报告一段正在受压且立即影响已批准响应的真实路线；来源、有效期与验证方式均未定。 | PENDING PROVIDER / OWNER |
| 玩家进入回合后第一件事是什么？ | 候选中确认被报告路线是否仍受压，再决定推进、绕行或放弃；当前没有可读简报契约。 | DESIGN PROPOSAL |
| QRT 行动怎样及时改变局势？ | 若实际冲突路线重新可通行，可以帮助既有 Foundation 行动；“一波人加入战斗”本身不算独立事件结果。 | DESIGN INFERENCE |
| 如果问题自然解决怎么办？ | 不执行空的守门任务；独立候选应中止/过期后让玩家继续原版回合，Profile 候选应回到宿主行动。不得自动成功或强制撤离。 | DESIGN PROPOSAL |
| 是否真正需要独立 Objective？ | 当前不需要且未证明。如果任务只是刷出并提供普通战斗，可能无需独立 Event Objective。 | NOT ESTABLISHED |
| 简单增援是否足够？ | 可能足够，但这属于是否需要事件参与者及其 M02 交接的设计/运行时判断，不是提高装备解决的问题。 | OPEN |
| 是否会抢占 Spectator / M02？ | 若额外从 Spectator 预约就存在明显风险；缺少 ParticipantLease 与 Primary Wave 原子边界。不能把“额外人数”解释成独立资源。 | RUNTIME BLOCKED |

## 6. 独立事件价值结论与推荐

### 结论

当前 FOUNDATION_QRT **没有证成独立 Event Identity 或独立 Objective 的必要性**。现卡能描述快速增援，但没有与普通 Foundation wave / E11 不同的真实触发事实、任务对象或独立世界结果。

### Previous Proposal（负责人决策前）

**原建议 Option C — 暂缓当前独立事件。**保留 FOUNDATION_QRT Event ID、组织身份和历史规格；若以后出现真实、可验证、对 E11 不等价的即时响应事实，可重新评估 Response Profile 或重新提出独立事件。该段保留为决策前提案记录。

### Approved Owner Decision — Option C — 2026-10-10

项目负责人已批准暂停当前独立事件设计。保留 `FOUNDATION_QRT` Event ID、QRT 单位身份和历史规格；不删除事件、不更改生产事件注册、不修改代码。Response Profile 仅作为未来候选方案，尚未批准；本决定也不批准 Rare Scenario 或新的独立事件。原 Phase 7 Verdict 保持原记录，不由本稿改写。

| 方案选择 | Owner | 状态 |
|---|---|---|
| 是否暂停当前独立 Event 设计 | PROJECT OWNER | APPROVED — Option C — 2026-10-10 |
| 是否批准 Response Profile | PROJECT OWNER | NOT APPROVED；仅为未来候选 |
| 是否已有可用的现场缺口 Provider | RUNTIME / DESIGN | NOT VERIFIED |
| 是否值得后续专项 lore/player research | PROJECT OWNER / RESEARCH | NEEDS EVIDENCE |
| 是否重新提出独立事件或新的 QRT mission identity | PROJECT OWNER | NOT PROPOSED AS APPROVED |

## 7. 对照 E11 与其他响应

- **E11：**在多重收容风险下承担有限的 Site emergency response；它可以继续原版作战，并不需要额外独立胜负。其职责基准是已研究的站点应急，不是普通巡逻。[P8-LORE-001]
- **QRT：**如果只是更快到场、补人、护一扇门，身份和行动都可被 E11 替换；在没有一个不同的现场触发事实前，它是待定部署配置，不是第三种已成立玩法。
- **Nu-7 Infantry：**正式事件卡描述设施级武装行动；Phase 8 对该单位的 Lore/玩家身份没有同等研究，因此此处只比较当前项目卡的任务规模，不判其原著准确性。把 QRT 限定为短时局部缺口也不会自动证明两者不同，仍需检查目标/结果事实。
- **Nu-7 CBRN：**按 DD-01 保留 Mission Profile，当前独立事件暂停；不得把 QRT Profile 类比为它已实现或据此重开 Nu-7 CBRN。
- **Beta-7：**专业响应以独立环境危害事实为中心；QRT 不能借 BIO Crisis、角色数或防护装备建立专业身份。

**边界结论：BOUNDARY PARTIAL。**QRT 的“快速支援”可以作为部署方式描述，但当前实际行动与 E11 / 普通 Foundation wave 高度可替换；需要一个真正不同的触发与局势结果才能改变判断。

## 8. Runtime 与验证缺口

1. 现场缺口的事实来源、权限、时间戳、目标实体与过期处理；不得由 Pack 计算 D-LRC、Crisis 或人口档。
2. 如果未来 profile 依附宿主 Event，必须定义 EventInstanceId 所有权、同一目标/房间冲突、生命周期与宿主完成后的参与者状态。
3. 若选择额外 Spectator，必须有 ParticipantLease，不改写 M02 Primary Wave、Influence、Token、Timer 或 Player Selection。
4. Director 的候选/开始重验证必须判定缺口是否仍存在；缺口已自然解决时应取消/过期而非自动成功。
5. 实服验证需要测候选者等待影响、到场时间、路线能否恢复、缺口提示能否理解、敌人重占路线后任务是否自然结案。
6. 没有具体 Provider 与任务机制前不应为 QRT 编写独立交互、特殊技能、额外装备或三阶段任务。

## 9. Legacy Difference

| 正式旧卡 | 本审查 | 边界 |
|---|---|---|
| 以“快速出现”解释价值；指挥者可能指定门/人员方向；Event 在刷新后结束。 | 认为补位本身不能证明独立事件价值；暂缓是推荐选项，Profile 只是条件式重开方向。 | 不覆盖旧卡、不删除 ID、不改变 Phase 7/7.5 Verdict、不批准 Profile attach。 |
| 旧卡可包含护门或人员协助。 | 只保留真实路线压力作为未验证候选，不新加 QRT 专属任务链。 | Foundation 人员/ D-Class 规则受 DD-03 等已批准边界约束；本稿不建立跨事件政策。 |
| 可能从 Spectator 选择人员并形成一批特殊增援。 | 明示与 M02 同池和参与者预约冲突是 Runtime blocker。 | 不调用 ForceWave，不改变原生选择/计时/阵营。 |

## 10. Design Change Log 与审核状态

| Change ID | 旧理解 | 新判断 | 依据 | 剩余风险 |
|---|---|---|---|---|
| QRT-V2-01 | “快速出现”本身可以支撑独立 Event Identity | 没有可验证触发或不同目标时，独立价值尚未成立 | EVENT_DESIGN §5.8; EVENT_CONTENT_AUDIT §4.8; P7.5 QRT 重分类说明; P8-CROSS_EVENT_FINDINGS F-08 | 可能存在未公开的目标服快速响应玩法证据 |
| QRT-V2-02 | 可以用护门、人员接应填补独立流程 | 这些行为当前可被 E11/普通 Foundation response 替换；不能硬加 Objective | [QRT focused review](../research/phase8/RARE_HIGH_CONCEPT.md#qrt-focused-review); MTF_GOI_LORE.md §Foundation QRT / §Identity Collision Review; P8-COMM-001/002/004; Design Inference | QRT 的已证实组织职责仍需研究 |
| QRT-V2-03 | Spawn-only 会自然对 M02 有益 | 额外候选者可能影响原版波次与 Spectator 等待，需要原子预留和失败回退 | SL-003; EVENT_DESIGN_DECISIONS ParticipantLease register | Runtime contract 不存在 |

| 审核项目 | 状态 | 说明 |
|---|---|---|
| 独立事件价值 | FAIL（当前证据下） | 没有不同触发事实、任务动作或独立必要性；不等于删除 Event ID。 |
| Profile 方向 | PARTIAL | 可以作为未来降低独立复杂度的方案；宿主、触发和 attach contract 未定义。 |
| E11 Replacement Test | YES — IDENTITY WEAK | 当前 QRT 行动描述可由 E11 替代。 |
| SL Fit | 暂定 3/5 | 若只使用真实 Door/Room/玩家冲突可成立；资格 Provider 和部署来源未知。 |
| Lore Fit | NOT RESEARCHED | 不以 QRT 名称推导原著职责。 |
| Gameplay Value / Novelty | 暂定 2/5 | 当前独立卡没有 Objective loop；候选 profile 也无玩家验证。 |
| Counterplay | PARTIAL | 条件式路线候选存在非击杀反制；当前正式卡未定义此流程。 |
| Research Gate | PARTIAL / NOT A CARD GATE | 本文只复用现有 Phase 8 档案，未进行 QRT 专项新研究。 |

**当前状态：DD-07 已批准暂停独立事件设计；独立候选保持 DESIGN BLOCKED。Response Profile 仅为未批准的未来候选。**没有真人可读性测试、服务器测试或新外部研究。
