<#
.SYNOPSIS
    首次安装/接入准备——接口
.DESCRIPTION
    破晓启动器公共抽象接口：校验本地游戏目录、写入基础配置并准备启动环境。
    本文件只定义接口契约，不包含可运行实现；可运行实现由私有维护仓库提供，不在本公开仓库中。
.PARAMETER 说明
    -GameDir：游戏目录；-Name：玩家名；-NoPause：结束时不等待回车
.NOTES
    接口版本：0.08.1（2026-12-24）
    实现位置：私有维护仓库（不随公开仓库分发）
    入口：Setup.cmd / setup.ps1
#>
[CmdletBinding()]
param(
    [string]$GameDir = '',
    [string]$Name = '',
    [switch]$NoPause
)

throw '接口未实现：本文件是破晓启动器的公共抽象接口；可运行实现由私有仓库提供，不在公开仓库中。'
