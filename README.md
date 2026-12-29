# Penumbra-CN

适用于《最终幻想 XIV》国服的 Penumbra 简体中文版，基于 [xivdev/Penumbra 1.7.2.1](https://github.com/xivdev/Penumbra/tree/1.7.2.1)，面向 Dalamud API 15。保留上游的模组管理、配置格式、命令和 IPC。正式版请从 [Endfish 插件源](https://github.com/endfish/DalamudPlugins) 安装。切换前请先备份配置并停用原版、其他汉化版和开发版。

## 切换到开发版

1. 先备份已有的 Penumbra 配置。在卫月插件列表停用当前 Penumbra，保留安装文件和配置。
2. 在 `/xlsettings` 中将构建出的 `Penumbra.dll` 完整路径添加为开发插件，随后在 `/xlplugins` 的开发插件列表启用。
3. 用 `/penumbra` 打开窗口，确认标题为 Penumbra-CN，模组根目录、分类、合集和角色分配与原来一致。若目录为空或要求重新初始化，先停用开发版，检查配置路径。
4. 切回时先停用开发版，再启用原插件。两个版本共用配置和模组目录，在任一版本中保存的设置或修改的文件都会保留。

同时只能启用一个 Penumbra 实例。程序集、`Name` 和 `InternalName` 均保留为 `Penumbra`，以便卫月找到原有配置，也让依赖此名称的插件继续识别它。

## 联动

Brio-CN 通过标准的 `ChangedItemTooltip` 和 `ChangedItemClicked` 事件读取装备，通过 Glamourer 为选中的角色换装。启用这两个插件的相关联动选项后，在 Brio-CN 选中角色，再用鼠标中键单击 Penumbra 的受影响装备。戒指默认戴在右手，按住 Shift 再点中键则戴在左手。

## 本地构建

需要支持 .NET 10 的 SDK、FlatSharp 编译器使用的 .NET 9 运行时，以及国服 Dalamud API 15 开发引用。将 `DALAMUD_HOME` 指向含有 `Dalamud.dll` 的目录。在仓库根目录运行以下 PowerShell 命令。

```powershell
git -c url.https://github.com/.insteadOf=git@github.com: submodule update --init --recursive
dotnet build Penumbra/Penumbra.csproj -c Debug -p:Platform=x64 -p:DalamudLibPath="$env:DALAMUD_HOME/"
```

开发插件入口为构建输出目录中的 `Penumbra/bin/Debug/Penumbra.dll`。需要另设固定开发路径时，请一并复制输出目录的全部依赖。

## 本地化

- `Cn/zh-CN` 按程序集和源文件组织词条。每条记录包含原始字面量、译文、预期出现次数，必要时附上从零开始的出现序号。
- `Cn/Localizer` 在构建时用 Roslyn 检查字面量、插值表达式、占位符和控件标识符，在 `obj` 中生成中文源码。上游改动导致词条无法匹配时，构建会指出需要复核的位置。同步后还需检查新增文案。
- `Cn/GameData` 处理国服角色名、服务器识别及动态显示文本。上游子模块保留原始提交。命令参数、路径、格式标记、外部插件及模组作者提供的名称和描述按原文保留。

感谢 [Penumbra 上游开发者](https://github.com/xivdev/Penumbra) 和各依赖项目的贡献。部分中文译文参考并沿用自 [MeowZWR/Penumbra-CN](https://github.com/MeowZWR/Penumbra-CN/tree/42eff2d0ff7f2abd387e326e90eff430db409c67)，其余文案以当前上游源码为准进行翻译和校订。
