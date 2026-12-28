; Phoenix Toolkit 凤凰工具箱 —— 安装包脚本（二次开发版，按 GPL-3.0 对外发布）
; 上游：Watt Toolkit / SteamTools（https://github.com/BeyondDimension/SteamTools ，GPL-3.0）
; 本脚本属于 Phoenix Studio 的二次开发产物，随源码以 GPL-3.0 提供。

#define MyAppName "Phoenix Toolkit 凤凰工具箱"
#define MyAppVersion "1.0.0.0"
#define MyAppExe "PhoenixToolkit.exe"
#define SrcDir "D:\watt-toolkit\publish\PhoenixToolkit"

[Setup]
AppId={{B7A4E1C2-5D3F-4A88-9E21-6C0F3B7D4A15}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppVerName={#MyAppName} {#MyAppVersion}（二次开发版）
AppPublisher=Phoenix Studio
; 发布者与支持网址指向本分支源码仓库（GPLv3 §6 源码获取方式）
AppPublisherURL=https://github.com/PhoenixAngelGoddess/PhoenixToolkit
AppSupportURL=https://github.com/PhoenixAngelGoddess/PhoenixToolkit
AppCopyright=©️ 2026 Phoenix Studio. 基于 Watt Toolkit（BeyondDimension，GPL-3.0）二次开发。
DefaultDirName={autopf}\Phoenix Toolkit 凤凰工具箱
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
OutputDir=D:\watt-toolkit\发布
OutputBaseFilename=PhoenixToolkit-凤凰工具箱-1.0.0-安装包
SetupIconFile=D:\watt-toolkit\assets\phoenix.ico
UninstallDisplayIcon={app}\{#MyAppExe}
UninstallDisplayName={#MyAppName}
InfoBeforeFile={#SrcDir}\开源信息\00-先读我.txt
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog
ShowLanguageDialog=no
SetupLogging=yes
CloseApplications=no

[Languages]
Name: "chinesesimplified"; MessagesFile: "ChineseSimplified.isl"

[Tasks]
Name: "desktopicon"; Description: "创建桌面快捷方式"; GroupDescription: "附加任务："; Flags: checkedonce

[Files]
Source: "{#SrcDir}\*"; DestDir: "{app}"; Excludes: "update.json,update.json.example"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "{#SrcDir}\update.json.example"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{autoprograms}\{#MyAppName}"; Filename: "{app}\{#MyAppExe}"; WorkingDir: "{app}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExe}"; WorkingDir: "{app}"; Tasks: desktopicon

[Run]
; 安装完直接拉起（不再询问、不勾选），方便即时使用
Filename: "{app}\{#MyAppExe}"; Flags: nowait shellexec skipifsilent

[UninstallDelete]
; 只清理安装目录内本程序自己生成的内容，不碰实体数据目录（%LOCALAPPDATA%\Steam++ 与 %LOCALAPPDATA%\PhoenixToolkit）
Type: filesandordirs; Name: "{app}\UpgradePackages"
Type: filesandordirs; Name: "{app}\logs"
