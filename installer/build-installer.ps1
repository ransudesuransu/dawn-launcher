param(
    [string]$PackDir = 'D:\DawnLauncher',
    [string]$OutDir = 'D:\DawnBuild\installer',
    [string]$OutExe = ''
)
$ErrorActionPreference = 'Stop'
if ([string]::IsNullOrWhiteSpace($OutDir)) { $OutDir = $PSScriptRoot }
if (-not (Test-Path -LiteralPath $OutDir)) { New-Item -ItemType Directory -Path $OutDir -Force | Out-Null }
if ([string]::IsNullOrWhiteSpace($OutExe)) { $OutExe = Join-Path $OutDir '破晓启动器_一键安装.exe' }
$python = Join-Path $PackDir 'staging\client\python\python.exe'
if (-not (Test-Path -LiteralPath $python)) { $python = 'python' }
$cs = Join-Path $OutDir 'Installer.cs'
$ico = Join-Path $OutDir 'app.ico'
$payload = Join-Path $OutDir 'payload.zip'
$pyScript = Join-Path $OutDir 'build-payload.py'
$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$disclaimerSrc = Join-Path $PackDir '非官方声明与免责条款.txt'
$disclaimerRes = Join-Path $OutDir 'disclaimer.txt'

# Ensure UTF-8 BOM for PowerShell/C# sources that contain Chinese.
foreach ($f in @($cs, (Join-Path $PackDir 'Dawn_Launcher.ps1'), (Join-Path $PackDir 'Dawn_GamePack.ps1'))) {
    if (Test-Path -LiteralPath $f) {
        $bytes = [IO.File]::ReadAllBytes($f)
        if (-not ($bytes.Length -ge 3 -and $bytes[0] -eq 0xEF -and $bytes[1] -eq 0xBB -and $bytes[2] -eq 0xBF)) {
            $text = [System.IO.File]::ReadAllText($f, [System.Text.Encoding]::UTF8)
            [System.IO.File]::WriteAllText($f, $text, (New-Object System.Text.UTF8Encoding($true)))
        }
    }
}

if (-not (Test-Path -LiteralPath $csc)) { throw "找不到 csc.exe：$csc" }
if (-not (Test-Path -LiteralPath $cs)) { throw "找不到 Installer.cs：$cs" }
if (-not (Test-Path -LiteralPath $ico)) { throw "找不到 app.ico：$ico" }
if (-not (Test-Path -LiteralPath $disclaimerSrc)) { throw "找不到非官方声明与免责条款：$disclaimerSrc" }
Copy-Item -LiteralPath $disclaimerSrc -Destination $disclaimerRes -Force

& $python $pyScript $PackDir $payload
if ($LASTEXITCODE -ne 0) { throw "生成 payload.zip 失败（退出码 $LASTEXITCODE）" }

$cscArgs = @(
    '/nologo', '/target:winexe', '/platform:anycpu', '/optimize+', '/codepage:65001',
    ('/out:' + $OutExe),
    ('/win32icon:' + $ico),
    ('/resource:' + $payload + ',payload.zip'),
    ('/resource:' + $disclaimerRes + ',disclaimer.txt'),
    '/r:System.dll',
    '/r:System.Core.dll',
    '/r:System.Drawing.dll',
    '/r:System.Windows.Forms.dll',
    '/r:System.IO.Compression.dll',
    '/r:System.IO.Compression.FileSystem.dll',
    $cs
)
& $csc @cscArgs
if ($LASTEXITCODE -ne 0) { throw "csc 编译失败（退出码 $LASTEXITCODE）" }
Get-Item -LiteralPath $OutExe | Select-Object FullName, Length, LastWriteTime | Format-List
