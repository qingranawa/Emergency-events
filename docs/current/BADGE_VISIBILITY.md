# Emergency Events — M07 Badge 可见性矩阵

由现有角色定义和 VariantBadgePolicy 生成；友方与敌方按目标实际阵营判定，Maynard 使用 SCP 覆盖阵营。玩家列表字段仅代表定义配置，并非客户端已验证能力。

| 身份 | 阵营 | 策略 | 本人 | 友方 | 敌方 | 玩家列表配置 |
|---|---|---|---|---|---|---|
| D-9341 · 幸存者 | ClassD | AlliesOnly | 显示 | 显示 | 隐藏 | False |
| D-11424 · 老兵 | ClassD | AlliesOnly | 显示 | 显示 | 隐藏 | False |
| D-7294 · 音乐家 | ClassD | AlliesOnly | 显示 | 显示 | 隐藏 | False |
| D-00341 · 观察者 | ClassD | AlliesOnly | 显示 | 显示 | 隐藏 | False |
| D-20384 · 实验狂徒 | ClassD | AlliesOnly | 显示 | 显示 | 隐藏 | False |
| D-11424 · 倒霉幸运儿 | ClassD | AlliesOnly | 显示 | 显示 | 隐藏 | False |
| D-2179 · 灾难幸存者 | ClassD | AlliesOnly | 显示 | 显示 | 隐藏 | False |
| D-217 · 感染载体 | ClassD | AlliesOnly | 显示 | 显示 | 隐藏 | False |
| Dr. Bright | Foundation | Global | 显示 | 显示 | 显示 | True |
| Dr. Clef | Foundation | Global | 显示 | 显示 | 显示 | True |
| Dr. Kondraki | Foundation | Global | 显示 | 显示 | 显示 | True |
| Dr. Gears | Foundation | Global | 显示 | 显示 | 显示 | True |
| Dr. Iceberg | Foundation | AlliesOnly | 显示 | 显示 | 隐藏 | False |
| Dr. Light | Foundation | AlliesOnly | 显示 | 显示 | 隐藏 | False |
| Dr. Maynard | Scp | Global | 显示 | 显示 | 显示 | True |
| 混沌渗透者 | Chaos | AlliesOnly | 显示 | 显示 | 隐藏 | False |
| SCP-939-53 | Scp | AlliesOnly | 显示 | 显示 | 隐藏 | False |
| SCP-939-89 | Scp | AlliesOnly | 显示 | 显示 | 隐藏 | False |
| SCP-939-101 | Scp | AlliesOnly | 显示 | 显示 | 隐藏 | False |
| 安保人员 | Foundation | AlliesOnly | 显示 | 显示 | 隐藏 | False |

## 隔离服验收

验证本人、同阵营、敌方及 Maynard 与 SCP；连接后重连、角色切换、死亡、回合结束；与其他插件同时修改 CustomInfo 和观察者投影。检查断线重连、ID 复用、同步失败、玩家列表和真实客户端恢复。
