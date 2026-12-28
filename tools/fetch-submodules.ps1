# 拉取 17 个依赖子模块到固定提交。
# 两种模式：
#   1) 在 git 克隆里执行：按父仓库记录的提交 git submodule update --init --depth 1
#   2) 用源码压缩包（无 .git）：按 tools/submodules.txt 里的 path|url|commit 逐个 clone
# 用法：powershell -ExecutionPolicy Bypass -File .\tools\fetch-submodules.ps1
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
Push-Location $root
try {
    $manifest = Join-Path $PSScriptRoot 'submodules.txt'
    if (-not (Test-Path $manifest)) { throw "缺少 $manifest" }
    $rows = Get-Content $manifest | Where-Object { $_ -and -not $_.StartsWith('#') } | ForEach-Object {
        $p = $_.Split('|')
        [pscustomobject]@{ Path = $p[0].Trim(); Url = $p[1].Trim(); Commit = $p[2].Trim() }
    }
    Write-Host ("共 {0} 个子模块，开始处理…" -f $rows.Count)

    $isGitRepo = Test-Path (Join-Path $root '.git')
    if ($isGitRepo) {
        Write-Host '检测到 git 仓库，按父仓库记录拉取。'
        foreach ($r in $rows) {
            Write-Host ("→ {0} @ {1}" -f $r.Path, $r.Commit.Substring(0, 8))
            git submodule update --init --depth 1 --force -- $r.Path
            if ($LASTEXITCODE -ne 0) {
                git -C $r.Path fetch --depth 1 origin $r.Commit
                if ($LASTEXITCODE -ne 0) { throw ("拉取失败：{0}" -f $r.Path) }
            }
            git -C $r.Path checkout --force --quiet $r.Commit
            if ($LASTEXITCODE -ne 0) { throw ("检出失败：{0} -> {1}" -f $r.Path, $r.Commit) }
        }
    }
    else {
        Write-Host '未检测到 .git（源码压缩包模式），按 submodules.txt 逐个克隆。'
        foreach ($r in $rows) {
            Write-Host ("→ {0} @ {1}" -f $r.Path, $r.Commit.Substring(0, 8))
            if (Test-Path $r.Path) {
                Write-Host '   已存在，跳过克隆，仅校验提交。'
            }
            else {
                git clone --no-checkout --filter=blob:none --depth 1 $r.Url $r.Path
                if ($LASTEXITCODE -ne 0) { throw ("克隆失败：{0} <- {1}" -f $r.Path, $r.Url) }
                git -C $r.Path fetch --depth 1 origin $r.Commit
                if ($LASTEXITCODE -ne 0) { throw ("拉取指定提交失败：{0} -> {1}" -f $r.Path, $r.Commit) }
                git -C $r.Path checkout --force --quiet $r.Commit
                if ($LASTEXITCODE -ne 0) { throw ("检出失败：{0} -> {1}" -f $r.Path, $r.Commit) }
            }
        }
    }

    Write-Host '校验中…'
    if ($isGitRepo) {
        $bad = git submodule status | Where-Object { $_ -match '^[-+]' }
        if ($bad) { $bad | ForEach-Object { Write-Warning $_ }; exit 1 }
    }
    else {
        foreach ($r in $rows) {
            if (-not (Test-Path $r.Path)) { Write-Warning ("缺失：{0}" -f $r.Path); continue }
            $head = (git -C $r.Path rev-parse HEAD 2>$null)
            if ($head -ne $r.Commit) { Write-Warning ("提交不符：{0} 期望 {1} 实际 {2}" -f $r.Path, $r.Commit, $head) }
        }
    }
    Write-Host '全部子模块已就位。'
}
finally {
    Pop-Location
}
