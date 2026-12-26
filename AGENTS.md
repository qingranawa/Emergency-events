# Agent 工作规范

## Git 提交身份

仅清然本人或获其明确授权、代表清然提交的维护者变更使用以下身份：

- Author 与 Committer Name：`清然`
- Author 与 Committer Email：`github@qingran.vip`
- GitHub Username：`qingranawa`（用于账户识别，不作为姓名）

优先遵循本机共享规范 `$HOME/.agents/git-workflow.md`。在已确认属于维护者的仓库中设置局部身份；提交前运行 `git var GIT_AUTHOR_IDENT` 和 `git var GIT_COMMITTER_IDENT`，核对两者均为 `清然 <github@qingran.vip>`；发现环境变量或局部配置覆盖时先修正实际来源。

遵守仓库现行签名、测试及保护规则。明确要求 OpenPGP/GPG 时使用该方式；仅在规则允许且实际验签时使用 SSH 签名。提交后核验作者、提交者、签名和真实 SHA，推送后核对 GitHub 的账户关联及签名结果。

其他贡献者、机器人和 GitHub 平台生成提交保留真实身份。不以身份统一为由重写历史、强制推送或修改旧标签、发行资产及许可证。
