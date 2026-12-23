<#
.SYNOPSIS
    破晓启动器公共接口清单（抽象接口目录）。
.DESCRIPTION
    本文件列出公开仓库提供的 9 个接口入口与调用契约；具体实现由私有维护仓库提供。
    本文件不包含任何后端实现、补丁、加载器或映射数据。
.PARAMETER Json
    以 JSON 输出接口清单。
#>
[CmdletBinding()]
param(
    [switch]$Json
)

$contracts = @(
    [pscustomobject]@{ File = 'Dawn_GameRoom.ps1'; Role = '主界面（启动/配装/远程联机）'; Entry = 'Dawn_GameRoom.cmd' },
    [pscustomobject]@{ File = 'Dawn_Launcher.ps1'; Role = '模式选择与开房/加入界面'; Entry = 'Dawn_Launcher.cmd' },
    [pscustomobject]@{ File = 'Dawn_GamePack.ps1'; Role = '接入游戏包本体'; Entry = 'Dawn_GamePack.cmd' },
    [pscustomobject]@{ File = 'play.ps1'; Role = '启动游戏 / 加入房间'; Entry = 'Play.cmd' },
    [pscustomobject]@{ File = 'host.ps1'; Role = '创建本机房间'; Entry = 'Host.cmd' },
    [pscustomobject]@{ File = 'setup.ps1'; Role = '首次安装 / 准备'; Entry = 'Setup.cmd' },
    [pscustomobject]@{ File = 'loadout_save.ps1'; Role = '配装存档备份 / 恢复'; Entry = '（内部调用）' },
    [pscustomobject]@{ File = 'collect_logs.ps1'; Role = '导出诊断日志'; Entry = '（界面按钮调用）' },
    [pscustomobject]@{ File = 'Dawn_Contracts.ps1'; Role = '本接口清单'; Entry = '（说明文件）' }
)

if ($Json) {
    $contracts | ConvertTo-Json -Depth 3
    return
}
$contracts | Format-Table -AutoSize
