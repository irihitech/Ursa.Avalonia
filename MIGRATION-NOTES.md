# Ursa.Avalonia 12.2 迁移记录

## Static token migration

Semi.Avalonia 12.2.0-beta1 在 `Semi.Avalonia` 命名空间公开了 `SemiTokens` 和 `HighContrastTokens` 两个常量类。NuGet 包内的 IL 共定义 513 个字符串常量。举例来说，`SemiTokens.Red3` 的值仍是 `"SemiRed3"`，`HighContrastTokens.ColorWindowText` 的值仍是 `"SemiColorWindowText"`。使用 `xmlns:semi="using:Semi.Avalonia"` 后，AXAML 编译器可以检查成员名。

| 用途 | 旧写法 | 12.2.0-beta1 写法 |
| --- | --- | --- |
| Semi 定义 L1 时使用的字典键 | `x:Key="SemiRed3"` | `x:Key="{x:Static semi:SemiTokens.Red3}"` |
| Ursa 的 L2 别名 | `ResourceKey="SemiRed3"` | `ResourceKey="{x:Static semi:SemiTokens.Red3}"` |
| 高对比度别名 | `ResourceKey="SemiColorWindowText"` | `ResourceKey="{x:Static semi:HighContrastTokens.ColorWindowText}"` |
| 渐变色标 | `{StaticResource SemiRed4Color}` | `{StaticResource {x:Static semi:SemiTokens.Red4Color}}` |

`x:Static` 提供查找键。外层的 `StaticResource` 和 `DynamicResource` 各自保留原有查找行为。控件用 `{DynamicResource AvatarRedBackground}` 订阅语义资源时，切换主题仍会从新主题字典取值。外部应用按原字符串覆盖资源的方式继续有效。

本步骤迁移了 84 个 AXAML 文件中的 688 处引用，涉及 141 个不同常量。每个成员及字符串值都与目标包 `lib/net10.0/Semi.Avalonia.dll` 核对。图标几何仍使用包内公开的字符串资源键。NuGet 清单给出的源码提交是 `4cdff0223638e814ff82da770643e5f96ea3ce0d`，与 `v12.2.0-beta1` 标签一致。

Desktop Demo 在 Light、Dark、Aquatic、Desert、Dusk 和 NightSky 下共读出 15,746 个资源查询结果。迁移前后逐项比较，全部相同。完整构建零错误，201 个单元测试和 935 个无界面测试通过。

## Doc Discrepancies

从目标包 README 的 Online Demo 链接进入的站点，其 `llms.txt` 和 token 清单均标注 12.1.0.2。清单展示字符串资源键，目标包另有可编译检查的静态成员。技能文档记录的 Eureka 版本也早于目标包。迁移以还原后的 DLL 为准。[站点版本声明](https://irihitech.github.io/Semi.Avalonia/llms.txt) · [站点 token 清单](https://irihitech.github.io/Semi.Avalonia/skills/semi-avalonia/reference/tokens.md)
