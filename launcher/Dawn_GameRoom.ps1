<#
.SYNOPSIS
    破晓启动器（本地配装 / 游戏内房间 / 远程联机）——主界面接口
.DESCRIPTION
    破晓启动器公共抽象接口：主界面入口，负责本地启动、配装、远程联机与状态展示。
    本文件只定义接口契约，不包含可运行实现；可运行实现由私有维护仓库提供，不在本公开仓库中。
.PARAMETER 说明
    -SelfTest：只做本地自检；-SmokeTest：构造界面做冒烟测试；-NoLaunch：只展示界面
.NOTES
    接口版本：0.08.1（2026-12-24）
    实现位置：私有维护仓库（不随公开仓库分发）
    入口：Dawn_GameRoom.cmd / Dawn_GameRoom.ps1
#>
[CmdletBinding()]
param(
    [switch]$SelfTest,
    [switch]$SmokeTest,
    [switch]$NoLaunch
)

throw '接口未实现：本文件是破晓启动器的公共抽象接口；可运行实现由私有仓库提供，不在公开仓库中。'
