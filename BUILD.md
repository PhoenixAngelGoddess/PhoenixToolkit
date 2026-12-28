# 构建说明 / BUILD

本文件说明如何从源码构建 **Phoenix Toolkit 凤凰工具箱 1.0.0**（Windows x64 桌面版），
以及从哪里取得源码。构建路径与命令均为本版实际使用并验证过的。

## 一、源码获取

| 途径 | 地址 |
| --- | --- |
| 本分支源码仓库（公开托管） | https://github.com/PhoenixAngelGoddess/PhoenixToolkit |
| 本版源码压缩包（随发布包提供） | 发布包内 `PhoenixToolkit-1.0.0-源码.zip`，解压即完整对应源码 |
| 上游原始项目 | https://github.com/BeyondDimension/SteamTools （`develop@1069bd39`） |
| 二进制发布包 | 与本文件同目录的安装包 / 免安装包，校验值见 `发布说明.txt` |

依 GPLv3 §6，任何人拿到本软件的二进制包，都有权取得上述对应源码；如公开仓库地址尚未填写，
可直接使用随包附带的源码压缩包，或向维护者（Phoenix Studio）索取。

源码压缩包内容：本分支完整工作树（已排除 `bin/`、`obj/`、`.vs/`、`.git/` 与子模块工作树，约 33 MB）、
`LICENSE`、`NOTICE.md`、`PHOENIX-CHANGES.md`、`DEPENDENCIES.md`、`KNOWN-ISSUES.md`、
`tools/fetch-submodules.ps1`、`tools/submodules.txt`、`tools/installer/`（Inno 脚本与中文语言文件）、
`assets/`（凤凰图标源图与 ico 生成脚本）。

## 二、构建环境

| 组件 | 版本 / 说明 |
| --- | --- |
| 操作系统 | Windows 10 2004 (10.0.19041) 及以上 / Windows 11，x64 |
| .NET SDK | **11.0.101**（`global.json` 为 `sdk 11.0.100`，`rollForward: latestMajor`） |
| 目标框架 | `net11.0-windows10.0.19041.0`（桌面应用与插件）；加速子进程工程为 `net11.0` |
| 运行时标识 | `win-x64`，**必须 `--self-contained true`**（本机 apphost 框架依赖模式启动报 "You must install .NET"） |
| Git | 需要，用于拉取子模块 |
| Inno Setup | **6.x**（`ISCC.exe`），仅打安装包时需要 |
| 7-Zip | 任意近期版本，仅打免安装包时需要 |
| Python 3 + Pillow | 仅在重新生成图标时需要（`assets/make_ico.py`） |
| 内存 | 实测 4 GB 机器可完成 release 发布，但需按下方「低内存参数」执行 |

## 三、拉取源码与依赖

```powershell
git clone <本分支仓库URL> D:\watt-toolkit\src
cd D:\watt-toolkit\src
# 17 个依赖子模块（Avalonia8、ArchiSteamFarm、SteamClient、Titanium-Web-Proxy、
# dotnetCampus.Ipc、Common、WinAuth、SteamAchievementManager、WTTS.MicroServices.ClientSDK 等）
powershell -ExecutionPolicy Bypass -File .\tools\fetch-submodules.ps1
```

用**源码压缩包**（不含 `.git`）时，同一个脚本会自动切到「按 `tools/submodules.txt` 逐个克隆」模式，
清单里每行是 `路径|仓库地址|固定提交`，与 `DEPENDENCIES.md` 第二节一致。两种模式都会在结束时校验提交。

子模块固定提交见 `DEPENDENCIES.md`，脚本会按 `.gitmodules` 逐个 `--depth 1` 拉取并检出对应提交。
`NuGet.Config` 含 avalonia-nightly 的 Azure DevOps 源，还原时必须保留。

```powershell
$env:DOTNET_ROOT = 'D:\dotnet11'          # 按实际 SDK 安装位置调整
D:\dotnet11\dotnet.exe restore src\BD.WTTS.Client.Avalonia.App\BD.WTTS.Client.Avalonia.App.csproj
```

## 四、发布主程序（已验证命令）

```powershell
D:\dotnet11\dotnet.exe publish `
  src\BD.WTTS.Client.Avalonia.App\BD.WTTS.Client.Avalonia.App.csproj `
  -c Release -f net11.0-windows10.0.19041.0 -r win-x64 --self-contained true `
  -p:WttsDesktopTargetFrameworks=net11.0-windows10.0.19041.0 `
  -p:PublishReadyToRun=false -m:1 -nodeReuse:false --no-restore `
  -o D:\watt-toolkit\publish\PhoenixToolkit
```

要点（踩过的坑，照抄即可避开）：

1. **不要**把 `TargetFrameworks` 当全局属性传，只能用 `-p:WttsDesktopTargetFrameworks=…`，
   否则报 `NETSDK1005`。
2. Release + win RID 默认开启 `PublishReadyToRun`，在 4 GB 内存机器上必 OOM，
   必须 `-p:PublishReadyToRun=false`。
3. `-m:1 -nodeReuse:false` 限制并行编译，避免多进程同时吃内存。
4. 必须 `--self-contained true`，否则产物在本机启动失败。

## 五、发布 7 个插件（模块）

插件输出到 stage 的 `modules\{插件名}\` 下，运行时由主程序按
`{BaseDirectory}\modules\{插件名}\BD.WTTS.Client.Plugins.{插件名}.dll` 加载：

```powershell
$plugins = @('Accelerator','ArchiSteamFarmPlus','Authenticator','GameAccount','GameList','GameTools','SteamIdleCard')
foreach ($p in $plugins) {
  D:\dotnet11\dotnet.exe build "src\BD.WTTS.Client.Plugins.$p\BD.WTTS.Client.Plugins.$p.csproj" `
    -c Release -f net11.0-windows10.0.19041.0 `
    -p:WttsDesktopTargetFrameworks=net11.0-windows10.0.19041.0 `
    -m:1 -nodeReuse:false
}
```

### 加速子进程（关键，缺了「网络加速」入口会整条消失）

`Accelerator` 插件的 `HasValue` 会检查 `modules\Accelerator\PhoenixToolkit.Accelerator.exe` 是否存在，
不存在即判定插件无效、不产出菜单项。该子进程是独立工程：

```powershell
D:\dotnet11\dotnet.exe publish `
  src\BD.WTTS.Client.Plugins.Accelerator.ReverseProxy\BD.WTTS.Client.Plugins.Accelerator.ReverseProxy.csproj `
  -c Release -f net11.0 -r win-x64 --self-contained true `
  -p:PublishSingleFile=true -p:PublishReadyToRun=false -m:1 -nodeReuse:false `
  -o D:\watt-toolkit\publish\accel
```

注意：该工程目标框架是 `net11.0`（`net$(DotNet_Version)`），**不能**传
`WttsDesktopTargetFrameworks`，否则同样 `NETSDK1005`。产物放入
`modules\Accelerator\PhoenixToolkit.Accelerator.exe`（约 115.6 MB，自包含单文件）。

脚本工坊菜单在上游源码中即为注释状态，本版未启用，属正常现象。

## 六、组装 stage 与打包

1. 把主程序发布目录复制为 `Phoenix Toolkit 凤凰工具箱 1.0.0\`。
2. 把 7 个插件的 dll 复制到对应 `modules\<插件名>\`，加速子进程同上。
3. 放入 `update.json.example`（示例，不含真实更新源）、`开源信息\`（LICENSE、NOTICE、修改说明、
   依赖清单、已知问题、构建说明）。
4. 安装包：`ISCC.exe tools\installer\PhoenixToolkit-凤凰工具箱.iss`（脚本需 **UTF-8 带 BOM**，
   语言文件 `ChineseSimplified.isl` 同目录；脚本内 `SrcDir` 指向 stage 发布目录，按实际路径改）。
5. 免安装包：`7z.exe a -tzip ... "Phoenix Toolkit 凤凰工具箱 1.0.0\*"`。
6. 记录两个包的 SHA256 写入 `发布说明.txt`。

## 七、自建更新说明

程序启动时读取**程序目录**下的 `update.json`：无此文件则静默跳过（开发/便携使用正常）。
字段格式见随包 `update.json.example`。下载后校验 SHA256，解压到 staging，生成
`Phoenix Upgrade.cmd` 退出覆盖并重启。更新包必须是完整 stage 目录的压缩包。
