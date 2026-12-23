<#
.SYNOPSIS
    接入游戏包本体——接口
.DESCRIPTION
    破晓启动器公共抽象接口：选择本地合法游戏目录或压缩包，校验版本并将游戏包接入启动器。
    本文件只定义接口契约，不包含可运行实现；可运行实现由私有维护仓库提供，不在本公开仓库中。
.PARAMETER 说明
    -Worker：内部工作进程模式；-Root：安装根目录；-SourceKind：Folder/Archive；-SourcePath；-Mode：Copy/Link/Extract；-Name；-ResultFile；-Replace；-NoOpenLauncher；-SmokeTest
.NOTES
    接口版本：0.08.1（2026-12-24）
    实现位置：私有维护仓库（不随公开仓库分发）
    入口：Dawn_GamePack.cmd；游戏文件由使用者自行提供，本仓库不包含游戏文件
#>
[CmdletBinding()]
param(
    [switch]$Worker,
    [string]$Root = '',
    [ValidateSet('Folder', 'Archive')]
    [string]$SourceKind = 'Folder',
    [string]$SourcePath = '',
    [ValidateSet('Copy', 'Link', 'Extract')]
    [string]$Mode = 'Copy',
    [string]$Name = '',
    [string]$ResultFile = '',
    [switch]$Replace,
    [switch]$NoOpenLauncher,
    [switch]$SmokeTest
)

throw '接口未实现：本文件是破晓启动器的公共抽象接口；可运行实现由私有仓库提供，不在公开仓库中。'
