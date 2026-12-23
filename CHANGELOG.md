# CHANGELOG

本项目（破晓启动器 / Dawn Launcher）自 0.08.0 起为**全新仓库、全新历史**；旧项目「星星之火启动器」
（0.01–0.07.6）的旧仓库、旧安装包与旧源码归档已全部删除，不再包含在本仓库历史中。

## 1.00.0-mock（2026-12-24）——开发中占位分支（非正式版本）

- 新增 `v1.00.0-mock` 分支：在 0.08.1 公共接口基础上加入 `mock/server-scripts/`，共 **1461 个随机生成的
  `.gsc` 服务端占位脚本**（带 `DAWN MOCK / NOT RUNNABLE` 标记，故意使用非法 GSC 语法，**不能真正运行**）。
- 公开分支不复制真实 `overlay319` 服务端脚本；对应测试包会把随机脚本混入现有 overlay 脚本。
- 公告明确：1.00.0-mock 为开发中的占位版本；目前放上来的脚本**不保证能用**；开发目标为 CODOL 3.6.21.13
  的 PvP/PvE 离线与局域网联机，**尚在开发中、未完成、未验证**。
- 致谢新增：不愿意公开昵称的先生/女士（提供 3.6.21.13 版本对应的服务端脚本；mock 随机脚本不是其提供）。
- 致歉声明仍置顶；本 mock 分支不改变致歉与整改承诺。

## 0.08.1（2026-12-24）——公共仓库分层与实现私有化

- **删除 `vendor/`**：公共仓库不再包含 r1xo-client / r1xo-server / r1xo-launcher 三个上游源码 zip（0.08.0 时约 14.5MB）。
- **补丁移至私有仓库**：三个修改 r1xo 的补丁与修改说明从公共仓库移除，由私有维护仓库保存。
- **加载器实现移至私有仓库**：封版、内容保护、内存加载与密钥处理实现从公共仓库移除；公共仓库只保留接口契约
  `loader/ILoader.cs` 与 `loader/README.md`。
- **`launcher/` 改为 9 个抽象接口**：`Dawn_Contracts.ps1`、`Dawn_GameRoom.ps1`、`Dawn_Launcher.ps1`、
  `Dawn_GamePack.ps1`、`play.ps1`、`host.ps1`、`setup.ps1`、`loadout_save.ps1`、`collect_logs.ps1`；
  可运行实现、接口适配与后端映射由私有仓库提供。
- **`modes.json` 改为通用目录**（schema 2）：只保留分类/名称/类型/状态/选项标签；移除后端模式/地图标识、
  随机池、来源与说明字段；后端映射由私有适配层持有。
- **发布构建脚本移至私有仓库**：公共 `build/` 只保留构建说明；发布包由私有构建流程生成。
- **补丁应用条件**：仅当本地已经存在 r1xo 0.9.0 源码时，才执行打补丁；公共仓库不分发源码、不自动打补丁。
- **0.08.1 发布包**：不再附带 r1xo 源码与补丁；包内 `modes.json` 使用通用版（运行期由私有实现映射）。
- **声明**：README 与 NOTICE 补充四项声明（非官方、与动视及腾讯无关联、不含游戏文件、版权归原权利人）。
- **公共历史清理**：0.08.1 以单提交历史重新发布；0.08.0 历史中包含的 `vendor/`、`patches/`、加载器实现与真实
  启动器实现不再保留在公开分支中（旧 0.08.0 包/归档/源码已停止分发）。
- 运行行为与 0.08.0 一致：11 类模式、F6 中文房间列表、本地配装存档、远程联机、游戏内公告、完全免费。
- 说明：游戏自带「开始游戏 → SERVERS」的 Scaleform 页面静态标签属于游戏 UI 资源，本次未改；F6 窗口已全中文。
  F6 跨机登记（蒲公英 IP）仍在验证，看不到房间时用控制台 `connect 房主IP:28971`。

## 0.08.0（2026-12-23）——全新重建

- **项目重建**：新名称「破晓启动器 / Dawn Launcher」、新仓库 `ransudesuransu/dawn-launcher`、全新 Git 历史；
  旧仓库 `ransudesuransu/starfire-launcher`（含全部历史/分支/标签/旧版源码归档）已删除，旧安装包 0.01–0.07.6
  已停止分发并从归档/NAS 删除。详见 [APOLOGY.md](APOLOGY.md)。
- **只基于 r1xo 0.9.0**：r1xo-client 0.9.0（GPL-3.0）、r1xo-server 0.9.0（AGPL-3.0-or-later；zm/zarena 为上游
  clean-room 实现）、r1xo-launcher 0.8.1（GPL-3.0-only）。当时仍附带源码归档，0.08.1 已移除。
- **模式目录重建**：`launcher/modes.json` 由 r1xo `local_auth/publisher319.py` + `publisher319_cn.py` 与游戏 3.19
  地图表 `mp_coMapList.csv` 重新生成；11 类：war(66)/dm(64)/dom(61)/sd(61)/conf(38)/cha(13)/borg(8)、
  zm(4)/zarena(2)/coop(15)/dmz(2)。不再使用旧地图/随机池数据与旧注释。
- **F6 房间列表汉化（沿用并验证）**：`r1xo-client 0.9.0` + 客户端汉化补丁重新构建（release 通道）；窗口标题、
  刷新/筛选/页签/列名、状态与提示、加入/取消/加入密码、右键菜单、地图/模式中文名。
- **身份清理**：全部脚本/安装器/构建脚本/文档去掉旧项目标识、旧封版标记与旧项目名；默认安装目录 `D:\DawnLauncher`；
  环境变量 `DAWN_ROOT`；入口 `Dawn_GameRoom` / `Dawn_Launcher` / `Dawn_GamePack` / `Dawn_ClassicLauncher`。
- **诊断日志**：`collect_logs.ps1` 只采集本启动器、r1xo 与游戏自身进程；不再采集余火进程。
- **上游补丁**：client F6 汉化；server hide-tag 降级修复；server `_zm_world.gsc` 增加 `precacheShader("white")`。
- **文档重写**：README、使用说明与问题反馈、模式验证、致歉声明、非官方声明与免责条款。
- 说明：游戏自带「开始游戏 → SERVERS」的 Scaleform 页面静态标签属于游戏 UI 资源，本次未改；F6 窗口已全中文。
  F6 跨机登记（蒲公英 IP）仍在验证，看不到房间时用控制台 `connect 房主IP:28971`。
