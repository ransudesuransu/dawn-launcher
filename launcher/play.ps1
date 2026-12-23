<#
.SYNOPSIS
    启动游戏 / 加入房间——接口
.DESCRIPTION
    破晓启动器公共抽象接口：启动本地游戏环境，按需加入房间或连接指定地址。
    本文件只定义接口契约，不包含可运行实现；可运行实现由私有维护仓库提供，不在本公开仓库中。
.PARAMETER 说明
    -NoPause：结束时不等待回车；-Connect：要加入的地址；-RoomMaster：房间列表地址；-LocalRoom：本地房间模式
.NOTES
    接口版本：0.08.1（2026-12-24）
    实现位置：私有维护仓库（不随公开仓库分发）
    入口：Play.cmd / play.ps1
#>
[CmdletBinding()]
param(
    [switch]$NoPause,
    [string]$Connect = '',
    [string]$RoomMaster = '',
    [switch]$LocalRoom
)

throw '接口未实现：本文件是破晓启动器的公共抽象接口；可运行实现由私有仓库提供，不在公开仓库中。'
