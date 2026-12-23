<#
.SYNOPSIS
    模式选择与开房/加入界面——接口
.DESCRIPTION
    破晓启动器公共抽象接口：读取通用模式目录（modes.json），提供模式选择、局域网开房与加入入口。
    本文件只定义接口契约，不包含可运行实现；可运行实现由私有维护仓库提供，不在本公开仓库中。
.PARAMETER 说明
    -SelfTest：校验模式目录与接口数据；-NoLaunch：只展示；-SmokeTest：界面绑定自检
.NOTES
    接口版本：0.08.1（2026-12-24）
    实现位置：私有维护仓库（不随公开仓库分发）
    入口：Dawn_Launcher.cmd；目录数据：modes.json（通用格式）
#>
[CmdletBinding()]
param(
    [switch]$SelfTest,
    [switch]$NoLaunch,
    [switch]$SmokeTest
)

throw '接口未实现：本文件是破晓启动器的公共抽象接口；可运行实现由私有仓库提供，不在公开仓库中。'
