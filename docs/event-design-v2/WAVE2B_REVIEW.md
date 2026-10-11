# Phase 9 Wave 2B Review — Specialist MTF / GOI Missions

**状态：文档审查完成；5 张均为 DESIGN PROPOSAL。无 Owner Approval、真人盲测、Runtime 验收或实服验证。**
**基线：**审查前 `main` 位于 `feeb9d7`，相对 `origin/main` ahead 1；工作区干净。
**范围：**新增 5 张 v2 草案并更新本目录索引；正式 47 张事件卡、DD-01–07、Phase 8 研究档案、源码、测试和配置均不在本轮改动范围。

## 1. Wave 2B 候选与结论

| 正式 Event ID | 候选身份 / 主玩法 | v2 草案 | 文档结论 |
|---|---|---|---|
| `FOUNDATION_NU7_INFANTRY_ASSAULT` | Nu-7 Infantry：只有同轮、多区域武装占据事实成立时，夺回两区之间的真实通路 | [FOUNDATION_NU7_INFANTRY_ASSAULT](FOUNDATION_NU7_INFANTRY_ASSAULT.md) | `DESIGN BLOCKED`；区域占据 Provider、部署理由与任务规模未证 |
| `FOUNDATION_ALPHA1_COMMAND` | Alpha-1：在目标及其意义获批后，护送同一件真实 O5 Keycard 由自愿保管人带至 Surface | [FOUNDATION_ALPHA1_COMMAND](FOUNDATION_ALPHA1_COMMAND.md) | `DESIGN BLOCKED`；命令连续性意义、目标实例与授权缺失 |
| `GOI_GOC_ASSESSMENT` | GOC：对单一可见 SCP 做一次现场评估并传递可行动报告 | [GOI_GOC_ASSESSMENT](GOI_GOC_ASSESSMENT.md) | `DESIGN BLOCKED`；本局部署理由、接收方和报告后的实际决策影响缺失 |
| `GOI_CHAOS_SABOTAGE_CELL` | Chaos：使用一个可识别装置改变一扇指定真实 Door 的状态 | [GOI_CHAOS_SABOTAGE_CELL](GOI_CHAOS_SABOTAGE_CELL.md) | `DESIGN BLOCKED`；破坏目的、门的战略意义、设备与 Door Provider 未证 |
| `GOI_SERPENTS_HAND_RESCUE` | Serpent’s Hand：仅在目标主动同意时，协助一名可移动 SCP 使用现有路线撤离 | [GOI_SERPENTS_HAND_RESCUE](GOI_SERPENTS_HAND_RESCUE.md) | `RECONCEPT REQUIRED / DESIGN BLOCKED`；没有求援/被困事实、同意接口或关系契约 |

五个 ID 均来自正式事件目录，且此前没有对应 v2 Gameplay Design 草案。它们保留原正式 ID；本轮不修改或批准旧卡中的资格、人口、装备、关系、频率或结算字段。候选排序满足 Wave 2B 指定优先项，不构成下一波授权。

## 2. 逐卡设计审查

### Nu-7 Infantry

- 使命边界定为“多区失控后恢复通路”，以同时恢复两处有事实支持的区域来区分 E11 的局部现场响应；规模/火力本身不是差异。
- 旧卡的全局持械人数门槛和 Capture Marker 不再充当控制事实。目标只能来自本轮真实区域状态，不能随机生成占领点。
- 不重开 DD-01 暂停的 Nu-7 CBRN 独立事件；不影响 DD-03/06 中 D-Class 与 Winner/Round End 的边界。
- 关键审查问题：Site-02 是否会出现足以证明两区占据和普通响应不足的具体局势，以及该事实能否在部署前被可靠提供？目前没有证据，故不得部署。

### Alpha-1 Command

- 把旧卡中 O5 卡、GOI、Warhead 与拘束/授权语义收窄为“同一件已批准命令资产的自愿 custody 护送”。
- 持卡人不因持有该卡而被认定为 O5、指挥官或违规者；Alpha-1 不因此获得羁押、搜身、缴械、核弹控制或越级命令权限。
- 卡片实例身份、持有人/掉落变更、命令连续性价值、Surface 交接区和有限 TTL 均缺 Provider 或 Owner 决定。没有这些条件时不派遣。

### GOC Assessment

- 采用可直接观察的一名 SCP 和一次有时效的报告，去掉旧卡中重复的固定间隔扫描；评估本身不自动控制或驱逐 SCP。
- Phase 8 只支持 GOC 的人类保护、Veil/parathreat 等身份方向，不能推导本局人类风险、Foundation 关系、调查授权或 Site-02 部署习惯。
- 报告必须由已批准接收方据以改变一个真实后续决策，否则玩法只有收集信息、世界影响不足。接收方、授权事实、关系与结果契约仍缺。

### Chaos Sabotage Cell

- 玩法围绕一个真实安装物件和一扇有明确设施作用的 Door 状态变化，不再使用 Generator、Intercom 或多个并行目标充当破坏感。
- 设备不得由草案自动创建；目标 Door 必须来自本局真实地图状态及获批 Provider。成功结果是该门实际改变状态，不回滚原版设施快照，也不指定阵营胜者。
- 仍缺设备生命周期、安装/中断、Door 写入与并发资源 owner 契约；Phase 8 支持“Chaos 可有破坏行动”这一概念方向，不证明此卡在 Site-02 的部署理由。

### Serpent’s Hand Rescue

- 旧卡 SCP 与物品双路径、固定 Wormhole 和默认阵营关系均移除，改为单一有 agency 的移动目标、明确 opt-in 和原生路线。
- 沉默不能当同意；玩家不能凭阵营标签断定 Hand 与 Foundation、SCP 或 Chaos 的关系。Surface 抵达不等于 SCP:SL 原生 Escape 或阵营获胜。
- 当前连“需要救援”的本局事实、同意/撤销信号、目标身份保持方式、Tutorial/Participant 生命周期和 Round End 行为都未建立。若项目不批准该前提，应暂停独立使命，不以物品或传送门补齐。

## 3. Foundation 与 GOI 玩法差异

| 维度 | Foundation：Nu-7 / Alpha-1 | GOI：GOC / Chaos / Serpent’s Hand |
|---|---|---|
| 派遣依据 | Foundation 已确认的站点任务事实或获批命令资产风险；不能把单位身份当成部署事实 | 组织自身目标与项目批准的本局事实；不能从 GOI 标签推导敌我关系或授权 |
| 玩家主行为 | Nu-7 恢复多区通路；Alpha-1 自愿保护同一命令资产 | GOC 观察并形成一次可行动评估；Chaos 改变单门状态；Hand 在同意前提下协助撤离 |
| 对世界的影响 | 区域通路或物品 custody 状态的真实变化 | 被接收方采用的信息、真实门状态、目标的真实移动；不得由 Event 自行制造设施目标 |
| 共同限制 | 不新增通用阵营/权限规则，不挪用 M02，不改变 Vanilla Winner/Round End；结果和参与者状态分离 | 同左；另需明确自定义 GOI participant 的入场、关系与离场契约 |

共用 Spawn、Brief、HUD、Participant 与生命周期框架只复用基础服务，不合并任务身份。任何候选若移除所属组织名字仍是同一个玩法，就没有证明独立使命价值。

## 4. 与既有 v2 草案的关系及共享框架

- **E11：**局部加入 Foundation 现场战斗；Nu-7 只有在多区域、同轮控制事实成立并需要恢复通路时才可独立。若做不到，应转成未来已批准任务的 Mission Profile 或暂停。
- **Beta-7：**以仍有效的房间环境危害为目标；GOC 不是通用“扫描 SCP”，必须把一次观察交给有权且会采取行动的接收方。
- **Alpha-4：**已有载荷 custody 候选；Alpha-1 仍需不同且获批的命令资产意义，不能只把普通 escort 换成 Alpha-1 装备。
- **Delta-5：**同样面临 rival intent / custody Provider 缺失；Chaos 方案改成对真实 Door 的设施破坏，仍需证明真实目标与战略用途。
- **Eta-10：**面向 096/173 的视觉响应分支；GOC Assessment 不得复制 SCP 特种响应，只做基于人类风险的单次现场评估。
- **旧 Serpent’s Hand：**已有物件搬运与虚构 Wormhole 风险；本稿删除这些动作，换成受援者主动同意的移动任务，但同意机制和任务本身仍未验证。
- **共享框架候选：**EventInstance 生命周期、一次性 Brief/report、有限 TTL、participant reservation、明确资源 owner、目标过期/死亡/断线结案。它们是框架需求，不代表当前已实现，也不允许跨事件混用任务对象。

## 5. 十问文档自检汇总

| 草案 | PASS | PARTIAL | FAIL | 解释边界 |
|---|---:|---:|---:|---|
| Nu-7 Infantry | 5 | 4 | 1 | 作者对文档流程的检查；不是读者测试或实服结果 |
| Alpha-1 Command | 4 | 5 | 1 | 同上 |
| GOC Assessment | 4 | 5 | 1 | 同上 |
| Chaos Sabotage Cell | 4 | 5 | 1 | 同上 |
| Serpent’s Hand Rescue | 3 | 5 | 2 | 同上 |
| **合计** | **20** | **24** | **6** | 50 个回答；不得解释为 Gate 通过 |

重复的 `FAIL` 集中在派遣理由、核心本局事实与目标/授权；`PARTIAL` 集中在未实现的 Provider、生命周期、结果接收方和 TTL。每张卡的逐题答案保留在卡内。Phase 6 读者可读性问题和实服行为均未验证。

## 6. 核心阻塞与 Owner 决策

| 决策项 | 需要明确的 Owner 决定 / 证据 | 未解决时的处理 |
|---|---|---|
| Nu-7 派遣事实 | 是否批准“同轮两区武装 GOI 占据并切断通路”为独立任务前提；区域定义、证据时效、人数/规模、TTL 谁负责 | 不部署；考虑共享未来已批准任务的 Area Control Profile |
| Alpha-1 目标意义 | O5 Keycard 是否在项目设定中为可保护命令连续性资产；授权方、当前实例、持有人同意与交接点 | 不部署；不赋予 Alpha-1 权力或拘束权限 |
| GOC 派遣和报告 | 本局人类风险由谁确认、GOC 谁授权；报告接收方、可行动信息及其改变的世界/任务决策 | 不部署；不重复扫描或只堆收集目标 |
| Chaos 破坏目标 | 哪一类真实 Door 的状态变化有被认可的目的；设备由谁提供/持有；安装与状态所有权由谁提供 | 不部署；不触碰 Generator/Warhead，也不生成目标物件 |
| Serpent’s Hand 前提 | 是否接受玩家主动求援/明确同意的 SCP 撤出作为独立任务；如何处理撤销同意、目标身份、关系和 Tutorial 生命周期 | 保持 `RECONCEPT REQUIRED`；不把沉默、阵营或原生逃脱规则当作同意/授权 |
| 共用 Runtime 能力 | M05 附加 Round Fact/谓词、participant reservation、关系、资源 ownership、Outcome/Lifecycle 分离及有限 TTL 的负责人/契约 | 所有依赖这些能力的卡片继续阻塞；不得在草案中声称已实现 |

## 7. 研究、Round Facts 与 Runtime 差距

- **Round Facts 缺口：**区域级持械 GOI 占据；单件 O5 Keycard 的同轮 provenance/custody；经授权的人类风险及报告接收链；Chaos 的特定破坏目的和目标门资格；SCP 求援/被困/撤销同意信号。M05 当前上下文没有这些事实。
- **Runtime 缺口：**当前 M05 eligibility 不支持这些目标谓词；`RequiredCrisisTags` 是 AND 关系，不能把位置、门或物品事实伪装成 Crisis tag。还缺自定义 GOI participant/source、原子 participant 与 M02 reservation、目标实例身份、Door/区域/item 资源 owner、HUD 来源/失效、有限 Event TTL 与实例 cleanup。
- **生命周期/结果边界：**本轮延续 DD-06，Objective outcome、Event lifecycle、参与者后续状态与 Vanilla Winner/Round End 分离；不能强制结局、自动授权逃脱、拖延 M02 或回滚真实游戏进程。
- **实服验证：**五卡均未做地图出生点/路线验证、并发与 Round End 压力、低人数/目标失效流程、M02 竞争、可读性盲测或线上测试。文件中的 walkthrough 都是条件式设计叙述。
- **研究约束：**Phase 8 材料支持单位/组织身份的一般方向，不提供上述 Site-02 本局事实。推论均作为设计提案标注；没有新增或改写研究档案。

## 8. 建议后续顺序

Wave 2B 本身没有为 Wave 2C 授权。若负责人继续推进，建议先让 Owner / Runtime 对 GOC 报告链和人类风险事实做可行性决策，再判断 Chaos 的 Door 目标/资源所有权；Nu-7 需先证明跨区派遣事实，Alpha-1 需先批命令资产意义。Serpent’s Hand 应先决定是否保留独立使命概念和 opt-in 合约。若这些前置事实无法取得，应停在设计研究，不开始下一批独立卡片。

## 9. 范围与目录状态

- v2 目录从既有 6 张事件专属 Gameplay Design 草案扩至 11 张（6 + 本轮 5）。`FOUNDATION_QRT_REVIEW` 是审查/暂停记录，不计作第七张玩法草案。
- 新增文件仅为本 Review 及上表五张卡；索引更新应仅反映 Wave 2B。正式 47 张卡、DD-01–07、研究档案、源码、测试和配置保持未修改。
- 本 Review 不批准任何生产资格、部署频率、权限关系、M05 条件、胜负规则或下一波范围；合入后仍不代表 Owner 接受提案。
