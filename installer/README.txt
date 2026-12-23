破晓启动器 一键安装器源码（GPL-3.0；见 ..\licenses\GPL-3.0.txt；内测 0.08.1）

Installer.cs：WinForms 一键安装器；内嵌 payload.zip（由主包文件生成）和免责声明文本。
build-installer.ps1：用 .NET Framework csc 重新生成 payload.zip 并编译安装器。
build-payload.py：把主包目录打成安装器载荷（不含 Game、运行时配置和日志）。
安装包内已附《致歉声明.txt》《非官方声明与免责条款.txt》与 GPL-3.0 许可；本项目完全免费。
app.ico：安装器图标（从上游启动器组件提取）。

构建命令：powershell -NoProfile -ExecutionPolicy Bypass -File build-installer.ps1 -PackDir <主包目录> -OutDir <输出目录>
默认：-PackDir D:\DawnLauncher -OutDir D:\DawnBuild\installer -OutExe D:\DawnBuild\installer\破晓启动器_一键安装_内测0.08.1.exe
说明：安装器默认安装目录为 D:\DawnLauncher；支持 --silent、--no-shortcuts、--install-dir=<目录>。
