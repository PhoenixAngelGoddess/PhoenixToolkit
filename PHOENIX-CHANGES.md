# Phoenix Toolkit 修改说明 / PHOENIX-CHANGES

相对上游 `BeyondDimension/SteamTools` `develop@1069bd39`（2026-12-20）的全部改动，逐文件列出。
每个被修改的源文件头部也都写有「基于 Watt Toolkit（上游地址，GPL-3.0）+ 修改内容 + 原始版权归上游」注释，
与本文件互为对照。

修改时间：2026 年 12 月。

---

## 一、Phoenix 自有新增（名称 / 图标 / 功能）——单独说明

### 1.1 名称与身份标识（Branding）

| 位置 | 上游值 | 本分支值 |
| --- | --- | --- |
| 产品显示名 `AssemblyInfo.Title` / `Product` | Watt Toolkit / Steam++ | `Phoenix Toolkit 凤凰工具箱` |
| 商标字段 `Trademark` | Steam++ | `Phoenix Toolkit` |
| 公司 `Company` | BeyondDimension | `Phoenix Studio` |
| `Copyright` | 上游版权行 | `©️ 2026 Phoenix Studio. 基于 Watt Toolkit（BeyondDimension，GPL-3.0）二次开发。`（保留上游版权说明） |
| `Description` | 上游描述 | 二次开发版说明 |
| 程序集名 | `BD.WTTS.Client.Avalonia.App` 产物 `Steam++.exe` | 产物 `PhoenixToolkit.exe` |
| 加速子进程程序集名 | `Steam++.Accelerator` | `PhoenixToolkit.Accelerator` |
| 窗口标题 | 取上游产品名 | 取 `AssemblyInfo.Product`，即中文品牌名 |
| 欢迎语（中/英资源） | 上游文案 | 中文品牌名文案 |
| 安装包 / 免安装包名 | — | `PhoenixToolkit-凤凰工具箱-1.0.0-安装包.exe` / `…-免安装.zip` |
| 安装目录 | — | `{autopf}\Phoenix Toolkit 凤凰工具箱` |

**未改动**：`Constants.HARDCODED_APP_NAME` 仍为 `"Steam++"`（上游源码注释明确标注此项不可修改，
影响配置目录与互操作），`APPLICATION_ID` 仍为 `net.steampp.app`。因此数据目录仍是
`%LOCALAPPDATA%\Steam++`，会与官方版共用，见 `KNOWN-ISSUES.md`。

### 1.2 图标

| 项 | 说明 |
| --- | --- |
| 凤凰图标源文件 | `assets/phoenix-source.png`（1536×1536，透明底，金橙渐变展翅凤凰），本项目自绘生成 |
| 生成脚本 | `assets/make_ico.py`（Pillow，输出 9 档尺寸 ico） |
| 覆盖文件 1 | `res/icons/app/v3/Icon.ico` |
| 覆盖文件 2 | `src/BD.WTTS.Client.Avalonia/UI/Assets/ApplicationIcon.ico` |
| 安装包图标 | `SetupIconFile` 指向同一凤凰 ico |
| 素材授权 | 凤凰图形为本项目原创，随本工程按 GPL-3.0 提供，不含第三方素材；未使用上游 Logo |

### 1.3 功能改动（用户可见）

1. **完全移除广告与推广位**：首页横幅广告、文章/资讯流、「不显示广告」设置项、「最新消息」区块全部下线，
   对应服务改为空实现（不再请求上游广告/资讯接口）。
2. **自建更新通道**：不再走上游更新服务，改为读程序目录 `update.json` 自建更新（版本比较 → 提示 →
   下载 → SHA256 校验 → 解压 staging → 生成升级脚本 → 退出覆盖并重启）。
3. **品牌化加速子进程**：网络加速模块的子进程可执行文件与插件内的文件名校验同步改为
   `PhoenixToolkit.Accelerator`，并随包提供自包含单文件版本，保证 7 个模块入口齐全。
4. **无 Steam 环境容错**：账号切换页在未安装 Steam 的机器上不再弹红色错误提示。
5. **版本号重置**：`Version2 = 1.0`、`VersionBuild = 0`（FileVersion 1.0.0.0）。

---

## 二、逐文件改动清单

### 广告 / 资讯清理

| 文件 | 改动 |
| --- | --- |
| `src/BD.WTTS.Client/Services/Mvvm/Advertisement/AdvertiseService.cs` | 整文件改写为兼容壳：横幅/文章加载返回空集合，移除上游广告接口调用与缓存逻辑，保留接口签名以免调用方报错 |
| `src/BD.WTTS.Client/Services/Mvvm/NoticeService.cs` | `GetNewsAsync` 改为直接 `return Task.CompletedTask`，不再请求上游资讯 |
| `src/BD.WTTS.Client/UI/ViewModels/Pages/HomePageViewModel.cs` | `LoadBanners` / `LoadArticles` 空实现 |
| `src/BD.WTTS.Client.Avalonia/UI/Views/Pages/HomePage.axaml` | 首页横幅区文案替换；「最新消息」`DockPanel`/`Grid` 设 `IsVisible="False"` |
| `src/BD.WTTS.Client.Avalonia/UI/Views/Pages/Settings/Settings_UI.axaml` | 删除「不显示广告」设置块（已无广告） |

### 自建更新

| 文件 | 改动 |
| --- | --- |
| `src/BD.WTTS.Client/Services.Implementation/App/AppUpdateServiceBaseImpl.cs` | 类改为 `partial`，方法首行分流到自建实现 |
| `src/BD.WTTS.Client/Services.Implementation/App/AppUpdateServiceBaseImpl.SelfHosted.cs` **（新增）** | 自建更新全流程实现（update.json 解析、版本比对、下载、SHA256、staging 解压、生成 `Phoenix Upgrade.cmd`、退出覆盖重启） |

### 品牌与容错

| 文件 | 改动 |
| --- | --- |
| `src/AssemblyInfo.Constants.cs` | Title / Product / Trademark / Company / Copyright / Description / Version2 / VersionBuild |
| `src/BD.WTTS.Client.Avalonia.App/BD.WTTS.Client.Avalonia.App.csproj` | `AssemblyName` → `PhoenixToolkit` |
| `src/BD.WTTS.Client/Properties/InternalsVisibleTo.cs` | 追加 `PhoenixToolkit`（改名后内部可见性仍成立） |
| `src/BD.WTTS.Client/UI/ViewModels/Windows/Main/MainWindowViewModel.cs` | 窗口标题改为 `AssemblyInfo.Product` |
| `src/BD.WTTS.Client/Resources/Strings.resx`、`Strings.en.resx` | 欢迎语改为中文品牌名 |
| `src/BD.WTTS.Client.Avalonia/UI/Views/Pages/About/AboutPage.axaml` | 关于页增补二次开发 / 上游来源 / GPL-3.0 / 修改说明位置声明 |
| `src/BD.WTTS.Client.Plugins.Accelerator/Plugins/Plugin.cs` | 子进程文件名 `Steam++.{moduleName}` → `PhoenixToolkit.{moduleName}` |
| `src/BD.WTTS.Client.Plugins.Accelerator.ReverseProxy/BD.WTTS.Client.Plugins.Accelerator.ReverseProxy.csproj` | `AssemblyName` → `PhoenixToolkit.Accelerator` |
| `src/BD.WTTS.Client.Plugins.GameAccount/Models/PlatformAccount.cs` | `LoadUsers` 的 catch 去掉 `LogAndShowT`，未装 Steam 时不弹错误 |
| `res/icons/app/v3/Icon.ico` | 换凤凰图标（9 档） |
| `src/BD.WTTS.Client.Avalonia/UI/Assets/ApplicationIcon.ico` | 换凤凰图标（9 档） |

### 本次（开源发布准备）新增的仓库级文档

| 文件 | 说明 |
| --- | --- |
| `NOTICE.md` | 二次开发声明：上游信息、许可证、修改事实、商标与分发义务 |
| `PHOENIX-CHANGES.md` | 本文件 |
| `BUILD.md` | 构建说明与源码获取方式 |
| `DEPENDENCIES.md` | 工具链、NuGet 包、子模块固定提交 |
| `KNOWN-ISSUES.md` | 已知问题与限制 |
| `tools/fetch-submodules.ps1` | 拉取 17 个依赖子模块到固定提交的脚本 |

---

## 三、未改动的上游内容

- `LICENSE`：GPL-3.0 全文，原样保留，未改一字。
- 上游 `README.md`、`docs/`、CI 配置、`.gitmodules` 等：保持上游原样，仅新增上述文档文件。
- 所有第三方依赖与子模块：未修改其源码（仅在必要时以固定提交引用）。
