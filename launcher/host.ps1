<#
.SYNOPSIS
    创建本机房间（主机服务端）——接口
.DESCRIPTION
    破晓启动器公共抽象接口：以指定模式、地图和端口启动本机房间服务。
    本文件只定义接口契约，不包含可运行实现；可运行实现由私有维护仓库提供，不在本公开仓库中。
.PARAMETER 说明
    -Port：UDP 端口；-BindIp：监听地址；-Map：地图标识；-Gametype：模式标识；-NoPause：结束时不等待回车
.NOTES
    接口版本：0.08.1（2026-12-24）
    实现位置：私有维护仓库（不随公开仓库分发）
    入口：Host.cmd / host.ps1
#>
[CmdletBinding()]
param(
    [int]$Port = 28962,
    [string]$BindIp = '0.0.0.0',
    [string]$Map = '',
    [string]$Gametype = '',
    [switch]$NoPause
)

throw '接口未实现：本文件是破晓启动器的公共抽象接口；可运行实现由私有仓库提供，不在公开仓库中。'
