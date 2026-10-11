# 历史审计与设计记录

本目录保存已完成、但不再作为现行规范的审计文件。审计结论用于追踪当时的基线、方法与建议，不能自动改变正式卡、负责人决定或运行时契约。

## Phase 7 / 7.5

- [Phase 7 事件内容审计](phase7/EVENT_CONTENT_AUDIT.md)：对 47 张正式卡提出的内容审计建议；当时的结论按原文保留。
- [Phase 7.5 事件审计质量复核](phase7/EVENT_AUDIT_QUALITY_REVIEW.md)：对 Phase 7 报告进行独立复核；不改写 Phase 7 结论，也不代表负责人批准。

## 查阅顺序

1. 查询当前正式事件内容，请读 [EVENT_DESIGN.md](../events/catalog/EVENT_DESIGN.md)。
2. 查询已批准的设计方向，请读 [EVENT_DESIGN_DECISIONS.md](../events/catalog/EVENT_DESIGN_DECISIONS.md)。
3. 查询当前实现行为，请读[运行时契约](../current/RUNTIME_CONTRACTS.md)并核对源码。
4. 只有在追踪历史依据时，再读本目录的审计文件。

尚未确定是否废弃的研究、样板或提案不移入此处；它们按主题和 Phase 保留在 research/ 或 events/ 下，并在对应索引标明状态。