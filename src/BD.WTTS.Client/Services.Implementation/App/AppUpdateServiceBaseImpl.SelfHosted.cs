// -----------------------------------------------------------------------------
// 基于 Watt Toolkit（上游仓库 https://github.com/BeyondDimension/SteamTools ，GPL-3.0）修改
// 修改内容：新增「自建更新源」——不再依赖官方版本接口，改读自己的更新清单（update.json），
//          下载 zip → SHA256 校验 → 解压到缓存 → 退出后由脚本覆盖并重启。
// 本文件属本机自用分支，不对外分发。原始版权归 BeyondDimension 及 Watt Toolkit 贡献者所有。
// -----------------------------------------------------------------------------
using System.IO.Compression;
using System.Text.Json;
using static BD.WTTS.Services.IAppUpdateService;

namespace BD.WTTS.Services.Implementation;

public abstract partial class AppUpdateServiceBaseImpl
{
    /// <summary>
    /// 自建更新清单文件名，放在程序目录下即生效
    /// </summary>
    public const string SelfHostedManifestFileName = "update.json";

    /// <summary>
    /// 自建更新清单远程地址，留空则只读取程序目录下的本地清单
    /// <para>自用部署示例：https://你的域名/watt/update.json</para>
    /// </summary>
    public const string SelfHostedManifestUrl = "";

    /// <summary>
    /// 升级脚本文件名（放在缓存目录）
    /// </summary>
    const string SelfHostedUpgradeCmdName = "Phoenix Upgrade.cmd";

    sealed class SelfHostedManifest
    {
        public string? version { get; set; }
        public string? notes { get; set; }
        public string? url { get; set; }
        public string? sha256 { get; set; }
    }

    static readonly HttpClient selfHostedHttpClient = new()
    {
        Timeout = TimeSpan.FromMinutes(30),
    };

    static async Task<SelfHostedManifest?> ReadSelfHostedManifestAsync()
    {
        try
        {
            string? json = null;

            var localPath = Path.Combine(IOPath.BaseDirectory, SelfHostedManifestFileName);
            if (File.Exists(localPath))
            {
                json = await File.ReadAllTextAsync(localPath);
            }
            else if (!string.IsNullOrWhiteSpace(SelfHostedManifestUrl))
            {
                json = await selfHostedHttpClient.GetStringAsync(SelfHostedManifestUrl);
            }

            if (string.IsNullOrWhiteSpace(json))
                return null;

            return System.Text.Json.JsonSerializer.Deserialize<SelfHostedManifest>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                ReadCommentHandling = JsonCommentHandling.Skip,
                AllowTrailingCommas = true,
            });
        }
        catch (Exception ex)
        {
            Log.Error(TAG, ex, "读取自建更新清单失败");
            return null;
        }
    }

    /// <summary>
    /// 自建更新源检查，返回 <see langword="true"/> 表示已由自建源处理，不再走官方版本接口
    /// </summary>
    protected async Task<bool> TryCheckSelfHostedUpdateAsync(bool showIsExistUpdateFalse)
    {
        var manifest = await ReadSelfHostedManifestAsync();

        if (manifest == null)
        {
            if (showIsExistUpdateFalse)
                toast.Show(ToastIcon.None, "自用版：未找到更新清单（程序目录下 update.json，或已配置的远程清单地址）");
            return true;
        }

        if (string.IsNullOrWhiteSpace(manifest.version) ||
            !Version.TryParse(manifest.version, out var newVersion) ||
            !Version.TryParse(AssemblyInfo.FileVersion, out var currentVersion))
        {
            if (showIsExistUpdateFalse)
                toast.Show(ToastIcon.Error, "自用版：更新清单里的版本号无效");
            return true;
        }

        if (newVersion <= currentVersion)
        {
            if (showIsExistUpdateFalse)
                toast.Show(ToastIcon.None, $"已是最新版本 {currentVersion}（自用源）");
            return true;
        }

        var notes = string.IsNullOrWhiteSpace(manifest.notes)
            ? string.Empty
            : string.Join(Environment.NewLine, manifest.notes!.Split(';'));

        var text = $"发现新版本 {newVersion}{Environment.NewLine}{Environment.NewLine}{notes}";
        MessageBox.Result choose = MessageBox.Result.Cancel;
        await MainThread2.InvokeOnMainThreadAsync(async () =>
        {
            choose = await MessageBox.ShowAsync(text, AssemblyInfo.Trademark, MessageBox.Button.OKCancel);
        });

        if (choose.IsOK())
        {
            await StartSelfHostedUpdateAsync(manifest, newVersion);
        }

        return true;
    }

    async Task StartSelfHostedUpdateAsync(SelfHostedManifest manifest, Version newVersion)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(manifest.url))
            {
                toast.Show(ToastIcon.Error, "自用版：更新清单缺少下载地址 url");
                return;
            }

            IsNotStartUpdateing = false;
            OnReport(0f, "准备下载更新包…");

            var packDir = GetPackCacheDirPath(true, out _);
            var zipPath = Path.Combine(packDir, $"phoenix-{newVersion}.zip");

            if (!File.Exists(zipPath))
            {
                using (var resp = await selfHostedHttpClient.GetAsync(manifest.url, HttpCompletionOption.ResponseHeadersRead))
                {
                    resp.EnsureSuccessStatusCode();
                    var total = resp.Content.Headers.ContentLength ?? 0;
                    using var input = await resp.Content.ReadAsStreamAsync();
                    using var output = new FileStream(zipPath, FileMode.Create, FileAccess.Write, FileShare.None);
                    var buffer = new byte[81920];
                    long readTotal = 0;
                    int read;
                    while ((read = await input.ReadAsync(buffer)) > 0)
                    {
                        await output.WriteAsync(buffer.AsMemory(0, read));
                        readTotal += read;
                        if (total > 0)
                            OnReport((float)Math.Round(readTotal * 100d / total / 2, 1));
                    }
                }
                OnReport(50f, "更新包下载完成");
            }

            if (!string.IsNullOrWhiteSpace(manifest.sha256))
            {
                using var fs = File.OpenRead(zipPath);
                var sha256 = Hashs.String.SHA256(fs);
                if (!string.Equals(sha256, manifest.sha256, StringComparison.OrdinalIgnoreCase))
                {
                    toast.Show(ToastIcon.Error, "更新包 SHA256 校验不通过，已停止升级（文件保留在缓存目录）");
                    OnReport(100f);
                    IsNotStartUpdateing = true;
                    return;
                }
            }

            OnReport(60f, "正在解压更新包…");

            var stageDir = Path.Combine(packDir, $"stage-{newVersion}");
            if (Directory.Exists(stageDir))
                Directory.Delete(stageDir, true);
            ZipFile.ExtractToDirectory(zipPath, stageDir, true);

            OnReport(85f, "准备重启升级…");

            var cmdPath = WriteSelfHostedUpgradeCmd(stageDir, zipPath);
            if (cmdPath == null)
            {
                toast.Show(ToastIcon.Error, "生成升级脚本失败，升级包已保留在缓存目录");
                OnReport(100f);
                IsNotStartUpdateing = true;
                return;
            }

            Process.Start(new ProcessStartInfo
            {
                FileName = cmdPath,
                UseShellExecute = true,
                WorkingDirectory = IOPath.CacheDirectory,
            });

            OnReport(100f, "即将重启完成升级…");
            application.Shutdown();
        }
        catch (Exception ex)
        {
            Log.Error(TAG, ex, "自建更新源升级失败");
            toast.Show(ToastIcon.Error, $"升级失败：{ex.Message}");
            OnReport(100f);
            IsNotStartUpdateing = true;
        }
    }

    /// <summary>
    /// 生成覆盖安装脚本：等待主进程退出 → 拷贝文件 → 清理 → 重启
    /// </summary>
    static string? WriteSelfHostedUpgradeCmd(string stageDir, string zipPath)
    {
        try
        {
            var processPath = Environment.ProcessPath;
            if (string.IsNullOrWhiteSpace(processPath))
                return null;

            var processName = Path.GetFileName(processPath);
            var cmdPath = Path.Combine(IOPath.CacheDirectory, SelfHostedUpgradeCmdName);

            var script = $"""
                chcp 65001 >nul
                @echo off
                set "SRC={stageDir}"
                set "DST={IOPath.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar)}"
                set "EXE={processPath}"
                set "ZIP={zipPath}"
                set /a WAIT=0
                :waitloop
                tasklist /fi "imagename eq {processName}" 2>nul | find /i "{processName}" >nul
                if not errorlevel 1 (
                  ping -n 2 127.0.0.1 >nul
                  set /a WAIT+=1
                  if %WAIT% LSS 120 goto waitloop
                )
                taskkill /im "{processName}" /f >nul 2>nul
                ping -n 2 127.0.0.1 >nul
                xcopy "%SRC%\*.*" "%DST%\" /y /c /h /r /s /q
                rmdir /s /q "%SRC%"
                del "%ZIP%" >nul 2>nul
                start "" "%EXE%"
                del "%~f0" >nul 2>nul
                """;

            File.WriteAllText(cmdPath, script, new UTF8Encoding(false));
            return cmdPath;
        }
        catch (Exception ex)
        {
            Log.Error(TAG, ex, "写入升级脚本失败");
            return null;
        }
    }
}
