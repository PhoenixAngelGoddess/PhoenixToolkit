# 依赖与版本清单 / DEPENDENCIES

本清单对应 Phoenix Toolkit 凤凰工具箱 1.0.0 的实际构建产物，可直接用于复现构建与合规核对。

## 一、构建工具链

| 组件 | 版本 |
| --- | --- |
| .NET SDK | 11.0.101（`global.json`: sdk 11.0.100, rollForward latestMajor） |
| 目标框架（桌面/插件） | net11.0-windows10.0.19041.0 |
| 目标框架（加速子进程） | net11.0 |
| 运行时标识 | win-x64（self-contained） |
| 安装包工具 | Inno Setup 6.x（ISCC.exe） |
| 压缩工具 | 7-Zip 25.x |
| 图标生成（可选） | Python 3 + Pillow |
| 上游提交 | BeyondDimension/SteamTools develop@1069bd393cddf68bbacba972937889b108891c50 |

## 二、Git 子模块（固定提交）

共 17 个，均由 `tools/fetch-submodules.ps1` 按下列提交拉取。

| 路径 | 固定提交 | 引用 | 上游地址 |
| --- | --- | --- | --- |
| `ref/ArchiSteamFarm` | `a768ec43a54ef886180925a1c4ca189026ffd348` | heads/v5.4.9.3 | https://github.com/BeyondDimension/ArchiSteamFarm |
| `ref/Avalonia.Image2` | `849409adb06b6c763f086a2a7fe5900ff95ff531` | 849409a | https://github.com/BeyondDimension/Avalonia.Image2 |
| `ref/Avalonia8` | `bcfee5cbfb466a66acfebd8e7bcc3b1185ff1ba6` | bcfee5c | https://github.com/BeyondDimension/Avalonia8 |
| `ref/Common` | `3b2176f08bd7d59f10004ff5ab0e961179eda7ff` | 3b2176f | https://github.com/BeyondDimension/Common |
| `ref/DirectoryPackages` | `49f70054f916e314a3596cccf73f93cac673e44f` | 49f7005 | https://github.com/BeyondDimension/DirectoryPackages |
| `ref/Facepunch.Steamworks` | `7abc7adbb9980766fd3b23c7aae17954d1d63740` | heads/master | https://github.com/BeyondDimension/Facepunch.Steamworks |
| `ref/Fusillade` | `e53e10aef3c73abd912a2a883d019e3bc3e0772d` | e53e10a | https://github.com/reactiveui/Fusillade |
| `ref/Gameloop.Vdf` | `8d35bad6c85ba99c5dd0f3dc8465d4a0782abaaa` | heads/master | https://github.com/BeyondDimension/Gameloop.Vdf |
| `ref/Steam4NET` | `3fd00847405b8585e723aa3722f6266814b267a7` | heads/master | https://github.com/BeyondDimension/Steam4NET |
| `ref/SteamAchievementManager` | `881a31e11038c00be858fa511d0cf52d3ac1305c` | 881a31e | https://github.com/BeyondDimension/SteamAchievementManager |
| `ref/SteamClient` | `b69cae13482a7b8b5167e610da7785aa7941d434` | b69cae1 | https://github.com/BeyondDimension/SteamClient |
| `ref/Titanium-Web-Proxy` | `3f9ffce64dd6737f9496358adfbca0a7486de6c1` | heads/develop | https://github.com/BeyondDimension/Titanium-Web-Proxy |
| `ref/WTTS.MicroServices.ClientSDK` | `2c28aa94060d443e2f195eb02749b8bd92c23bc8` | 2c28aa9 | https://github.com/BeyondDimension/WTTS.MicroServices.ClientSDK |
| `ref/WinAuth` | `8931657d26a2767e2f2fac44b0190a6516b36e8b` | 8931657 | https://github.com/BeyondDimension/WinAuth |
| `ref/appcenter-sdk-dotnet` | `470deef91278db75b1c55c03f2953527710b8464` | 470deef | https://github.com/BeyondDimension/appcenter-sdk-dotnet |
| `ref/dotnet-packaging` | `3f7bd3c61a00ce2c51f4f53f34d149b0ce5f8fdd` | 3f7bd3c | https://github.com/quamotion/dotnet-packaging |
| `ref/dotnetCampus.Ipc` | `63ba99c1271eb3a25740f8fb8be3ce6972add42e` | 63ba99c | https://github.com/BeyondDimension/dotnetCampus.Ipc |

## 三、NuGet 包（139 个，主程序实际解析结果）

下列为 `src/BD.WTTS.Client.Avalonia.App` 还原后 `project.assets.json` 中解析出的全部包（含传递依赖），即实际进入产物的依赖集合。
集中版本管理文件：`src/Directory.Packages.props` → `ref/DirectoryPackages/Directory.Packages.props`（356 条 `PackageVersion`，其中部分未被桌面版引用）。

| # | 包 | 版本 |
| --- | --- | --- |
| 1 | `7-Zip.NativeAssets.Win32` | 25.1.0 |
| 2 | `AngleSharp` | 1.11.2 |
| 3 | `AutoMapper` | 16.3.0 |
| 4 | `Avalonia` | 12.2.2 |
| 5 | `Avalonia.Angle.Windows.Natives` | 2.1.27548.20260419 |
| 6 | `Avalonia.AvaloniaEdit` | 12.0.0 |
| 7 | `Avalonia.BuildServices` | 12.0.0 |
| 8 | `Avalonia.Controls.ColorPicker` | 12.2.2 |
| 9 | `Avalonia.Controls.DataGrid` | 12.1.2 |
| 10 | `Avalonia.Controls.ItemsRepeater` | 12.0.0 |
| 11 | `Avalonia.HarfBuzz` | 12.2.2 |
| 12 | `Avalonia.Remote.Protocol` | 12.2.2 |
| 13 | `Avalonia.Skia` | 12.2.2 |
| 14 | `Avalonia.Win32` | 12.2.2 |
| 15 | `AvaloniaUI.DiagnosticsSupport` | 2.2.3 |
| 16 | `BD.Common.BirthDate` | 1.25.10122.11624 |
| 17 | `BD.Common.ModelValidator` | 1.25.10122.11624 |
| 18 | `BD.Common.PhoneNumber` | 1.25.10122.11624 |
| 19 | `Crc32.NET` | 2.1.0 |
| 20 | `DTLS` | 0.5.1 |
| 21 | `DynamicData` | 9.5.0 |
| 22 | `Fleck` | 1.2.0 |
| 23 | `FluentAvaloniaUI` | 3.1.0 |
| 24 | `fusillade` | 8.0.0 |
| 25 | `gfoidl.Base64` | 2.0.0 |
| 26 | `Google.Protobuf` | 3.37.1 |
| 27 | `HarfBuzzSharp` | 15.0.0.100 |
| 28 | `HarfBuzzSharp.NativeAssets.Linux` | 8.3.1.3 |
| 29 | `HarfBuzzSharp.NativeAssets.WebAssembly` | 8.3.1.3 |
| 30 | `HarfBuzzSharp.NativeAssets.Win32` | 15.0.0.100 |
| 31 | `MemoryPack` | 1.22.0 |
| 32 | `MemoryPack.Core` | 1.22.0 |
| 33 | `MemoryPack.Generator` | 1.22.0 |
| 34 | `MessagePack` | 3.1.12 |
| 35 | `MessagePack.Annotations` | 3.1.12 |
| 36 | `MessagePackAnalyzer` | 3.1.12 |
| 37 | `MicroCom.Runtime` | 0.11.7 |
| 38 | `Microsoft.Extensions.Configuration` | 11.0.1 |
| 39 | `Microsoft.Extensions.Configuration.Binder` | 11.0.1 |
| 40 | `Microsoft.Extensions.DependencyInjection` | 11.0.1 |
| 41 | `Microsoft.Extensions.FileProviders.Physical` | 11.0.1 |
| 42 | `Microsoft.Extensions.FileSystemGlobbing` | 11.0.1 |
| 43 | `Microsoft.Extensions.Logging` | 11.0.1 |
| 44 | `Microsoft.Extensions.Logging.Configuration` | 11.0.1 |
| 45 | `Microsoft.Extensions.Logging.Console` | 11.0.1 |
| 46 | `Microsoft.Extensions.Options.ConfigurationExtensions` | 11.0.1 |
| 47 | `Microsoft.IdentityModel.Abstractions` | 8.14.0 |
| 48 | `Microsoft.IdentityModel.JsonWebTokens` | 8.14.0 |
| 49 | `Microsoft.IdentityModel.Logging` | 8.14.0 |
| 50 | `Microsoft.IdentityModel.Tokens` | 8.14.0 |
| 51 | `Microsoft.IO.RecyclableMemoryStream` | 4.0.1 |
| 52 | `Microsoft.NET.ILLink.Tasks` | 11.0.1 |
| 53 | `Microsoft.NET.StringTools` | 17.11.4 |
| 54 | `Microsoft.Toolkit.Uwp.Notifications` | 7.1.3 |
| 55 | `Microsoft.VisualStudio.Threading.Only` | 17.14.15 |
| 56 | `Microsoft.VisualStudio.Validation` | 17.8.8 |
| 57 | `Microsoft.Win32.SystemEvents` | 11.0.1 |
| 58 | `Net.Codecrete.QrCodeGenerator` | 3.2.1 |
| 59 | `Newtonsoft.Json` | 13.0.4 |
| 60 | `Nito.AsyncEx.Coordination` | 5.1.2 |
| 61 | `Nito.AsyncEx.Tasks` | 5.1.2 |
| 62 | `Nito.Collections.Deque` | 1.1.1 |
| 63 | `Nito.Comparers` | 6.2.2 |
| 64 | `Nito.Comparers.Core` | 6.2.2 |
| 65 | `Nito.Comparers.Linq` | 6.2.2 |
| 66 | `Nito.Disposables` | 2.2.1 |
| 67 | `NLog` | 6.2.2 |
| 68 | `NLog.Extensions.Logging` | 6.3.0 |
| 69 | `OperatingSystem2` | 3.0.0 |
| 70 | `PInvoke.AdvApi32` | 0.7.124 |
| 71 | `PInvoke.IPHlpApi` | 0.7.124 |
| 72 | `PInvoke.Kernel32` | 0.7.124 |
| 73 | `PInvoke.User32` | 0.7.124 |
| 74 | `PInvoke.Windows.Core` | 0.7.124 |
| 75 | `PInvoke.Windows.ShellScalingApi` | 0.7.124 |
| 76 | `Pipelines.Extensions` | 1.1.0 |
| 77 | `Polly` | 8.9.1 |
| 78 | `Polly.Core` | 8.9.1 |
| 79 | `Portable.BouncyCastle` | 1.9.0 |
| 80 | `protobuf-net` | 3.4.30 |
| 81 | `protobuf-net.Core` | 3.4.30 |
| 82 | `Punchclock` | 8.0.0 |
| 83 | `ReactiveUI.Avalonia.Reactive` | 12.1.9 |
| 84 | `ReactiveUI.Binding.Avalonia.Reactive` | 12.2.0 |
| 85 | `ReactiveUI.Binding.Reactive` | 12.2.0 |
| 86 | `ReactiveUI.Core` | 28.1.0 |
| 87 | `ReactiveUI.Disposables` | 11.1.0 |
| 88 | `ReactiveUI.Primitives` | 10.4.0 |
| 89 | `ReactiveUI.Primitives.Avalonia.Reactive` | 11.1.0 |
| 90 | `ReactiveUI.Primitives.Core` | 11.1.0 |
| 91 | `ReactiveUI.Primitives.Reactive` | 11.1.0 |
| 92 | `ReactiveUI.Reactive` | 28.1.0 |
| 93 | `SharpZipLib` | 1.4.2 |
| 94 | `SkiaSharp` | 4.159.0 |
| 95 | `SkiaSharp.NativeAssets.Linux` | 3.119.4 |
| 96 | `SkiaSharp.NativeAssets.WebAssembly` | 3.119.4 |
| 97 | `SkiaSharp.NativeAssets.Win32` | 4.159.0 |
| 98 | `Socks5` | 1.1.0 |
| 99 | `SourceGear.sqlite3` | 3.53.3 |
| 100 | `Splat` | 22.1.0 |
| 101 | `Splat.Builder` | 22.1.0 |
| 102 | `Splat.Core` | 22.1.0 |
| 103 | `Splat.Logging` | 22.1.0 |
| 104 | `sqlite-net-pcl` | 1.11.285 |
| 105 | `SQLitePCLRaw.bundle_green` | 2.1.11 |
| 106 | `SQLitePCLRaw.core` | 3.0.3 |
| 107 | `SQLitePCLRaw.lib.e_sqlite3` | 3.53.3 |
| 108 | `SQLitePCLRaw.provider.e_sqlite3` | 3.0.3 |
| 109 | `Squid-Box.SevenZipSharp.Lite` | 1.6.3.25 |
| 110 | `SteamKit2` | 3.5.0 |
| 111 | `Stun.Net` | 10.0.10 |
| 112 | `System.CodeDom` | 11.0.1 |
| 113 | `System.CommandLine` | 3.0.1 |
| 114 | `System.Composition` | 11.0.1 |
| 115 | `System.Composition.AttributedModel` | 11.0.1 |
| 116 | `System.Composition.Convention` | 11.0.1 |
| 117 | `System.Composition.Hosting` | 11.0.1 |
| 118 | `System.Composition.Runtime` | 11.0.1 |
| 119 | `System.Composition.TypedParts` | 11.0.1 |
| 120 | `System.Configuration.ConfigurationManager` | 4.5.0 |
| 121 | `System.Drawing.Common` | 11.0.1 |
| 122 | `System.IO.Hashing` | 11.0.1 |
| 123 | `System.Management` | 11.0.1 |
| 124 | `System.Reactive` | 7.0.0 |
| 125 | `System.Security.Cryptography.ProtectedData` | 11.0.1 |
| 126 | `System.Security.Permissions` | 4.5.0 |
| 127 | `TinyPinyin.Net` | 1.0.2 |
| 128 | `Validation` | 2.4.15 |
| 129 | `Vanara.Core` | 5.0.8 |
| 130 | `Vanara.PInvoke.Cryptography` | 5.0.8 |
| 131 | `Vanara.PInvoke.Kernel32` | 5.0.8 |
| 132 | `Vanara.PInvoke.Security` | 5.0.8 |
| 133 | `Vanara.PInvoke.WinHTTP` | 5.0.8 |
| 134 | `Vanara.PInvoke.Ws2_32` | 5.0.8 |
| 135 | `Xaml.Behaviors.Interactions.Draggable` | 12.2.0 |
| 136 | `Xaml.Behaviors.Interactions.Responsive` | 12.2.0 |
| 137 | `Xaml.Behaviors.Interactivity` | 12.2.0 |
| 138 | `ZstdSharp.Port` | 0.8.8 |
| 139 | `ZXing.Net` | 0.16.11 |

## 四、复核方式

```powershell
git -C <源码目录> submodule status          # 子模块提交是否与上表一致
Get-Content .\src\BD.WTTS.Client.Avalonia.App\obj\project.assets.json | ConvertFrom-Json  # 还原后的包集合
```

各包的许可证以包内 `LICENSE` / `.nuspec` 为准；上游项目的 GPL-3.0 全文见根目录 `LICENSE`。
