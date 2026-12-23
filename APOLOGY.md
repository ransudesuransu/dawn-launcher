# 致歉声明（关于旧项目使用余火工坊启动器相关内容）

**发布**：2026-12-23 ｜ **项目**：破晓启动器（Dawn Launcher）｜ **新仓库**：https://github.com/ransudesuransu/dawn-launcher
**涉及版本**：已停止分发并删除的旧项目「星星之火启动器」内测 0.01–0.07.6，及旧仓库 `ransudesuransu/starfire-launcher`

我们在此就旧项目（星星之火启动器）在未经授权的情况下使用、分发余火工坊（Ember Forge）启动器的脚本、模式/地图数据与相关内存破解/劫持思路一事，向余火工坊及其开发者、权利人，以及因此受到困扰的玩家，诚恳致歉。这是我们的错误，我们接受余火工坊 2026-12-23 函件中的全部批评，并已按函件要求完成整改。

## 一、余火工坊指出的问题，我们逐项确认

1. **r1xo 上游旧版本的余火 PVE 脚本**：我们重新比对确认，r1xo-server 0.8.0 的 `scripts/overlay319/zm`、`zarena`（181 个文件）包含来自余火工坊 PVE 脚本的内容（0.8.0 的 C 源码也写明其取自 Ember Forge 的 `native-scripts.zip`）。旧项目 0.01–0.07 曾随发布包分发这些脚本；旧仓库的旧版源码归档仍收录 r1xo-server 0.8.0 等源码。来函还提到 dev 20261221 快照；我们复核手头这份 dev 归档时发现它已与 0.9.0 clean-room 基本一致（521/542 文件一致，zm/zarena 全部带 clean-room 标记，无余火 PVE 文件），与来函描述有出入。无论归属如何，我们已将 0.8.0、dev 20261221、r1xo-client 0.8.0 的旧归档全部从新仓库/新安装包移除，不再分发；如余火工坊指的是另一份更早的 dev 快照，请提供，我们会立即复核。旧仓库现已整体删除，上述归档不再分发。

2. **旧仓库公开 Git 历史与旧发布包**：旧仓库的公开历史中包含与余火启动器交互、内存破解/劫持相关的旧脚本；旧发布包 0.01–0.07 曾包含 td、zhunt、survival aitype 等余火来源 overlay 脚本（共约 122 个文件）。旧仓库已整体删除（含全部历史提交、分支、标签与旧版源码归档），旧发布包已停止分发并从本机版本归档、NAS 等渠道删除。

3. **旧 `launcher/modes.json` 数据**：旧地图清单与随机池数据沿用了从余火启动器提取/整理的数据，并非独立制作；文件中还残留旧项目关于扩展地图的注释。0.08.0 的 `modes.json` 已改为只从 r1xo 0.9.0 自带 `publisher319` 数据与游戏 3.19 自带地图表重新生成，不再使用旧文件。

4. **旧项目标识与余火进程采集**：旧启动器的安装器、构建脚本、指南中残留旧项目标识与默认路径；诊断脚本 `collect_logs.ps1` 会采集余火相关进程信息。0.08.0 已全部改为新项目名与 `D:\DawnLauncher`；诊断脚本只采集本启动器、r1xo 与游戏自身进程。

5. 我们此前在 0.07.5 / 0.07.6 中只删除了部分脚本、调整了文案，没有彻底清除余火来源内容，也没有处理公开历史与数据来源；对此我们接受批评，并已在新项目中一并整改。

## 二、已完成的整改（2026-12-23 起；2026-12-24 补充 0.08.1）

- 旧 GitHub 仓库 `ransudesuransu/starfire-launcher` 已删除（含全部提交历史、分支、标签与旧版源码归档）。
- 旧版本安装包/发布包（0.01–0.07.6）已停止分发，并已从本机版本归档、NAS 等渠道删除；不再提供下载。
- 新项目「破晓启动器（Dawn Launcher）」：全新仓库 https://github.com/ransudesuransu/dawn-launcher ，全新 Git 历史，不含旧版源码归档，不含任何余火脚本、模式/地图数据或相关破解/劫持脚本。
- 新项目只基于 r1xo 0.9.0：r1xo-server 0.9.0 的 zm/zarena 为上游 2026-12-19 许可清理后的 clean-room 实现（见上游 `NOTICE.md`）；不再收录 r1xo-server 0.8.0 / dev 20261221 / r1xo-client 0.8.0。
- 新项目 `modes.json` 由 r1xo 0.9.0 的 `publisher319` 数据与游戏 3.19 地图表重新生成，不使用余火 playlist、模式映射或地图中文名表。
- 新启动器全部脚本、安装器、构建脚本、文档中不再有旧项目标识；默认安装目录为 `D:\DawnLauncher`。
- `collect_logs.ps1` 只采集 `codoMP_client_shipRetail.exe`、`codoMP_319.exe`、`r1xo.exe`、`破晓启动器.exe` 及本目录 `local_auth` 后端；不再采集余火相关进程。
- **0.08.1 分层**：公开仓库只保留 9 个抽象接口、通用 `modes.json`、加载器接口契约、安装器源码、许可证与文档；不再公开/分发 r1xo 源码归档、补丁、加载器（内容保护/内存加载）实现、可运行启动器实现与后端映射、发布构建脚本。上述实现与补丁由私有仓库维护。
- 补丁只在本地已经存在 r1xo 0.9.0 源码时应用；公开仓库不携带 r1xo 源码、不自动打补丁。
- 0.08.1 发布包不再附带 r1xo 源码归档与补丁。
- 0.08.1 公共仓库以单提交历史重新发布，0.08.0 历史中的 r1xo 源码归档、补丁、加载器实现与真实启动器实现不再保留在公开分支。

## 三、我们的承诺

- 不再使用、复制、分发余火工坊的脚本、模式/地图数据、界面文案或内存破解/劫持思路，也不基于余火启动器制作联机或启动逻辑。
- 不再以任何形式分发带旧项目标识或余火来源内容的安装包与脚本。
- 新项目与新仓库使用完全独立的名称「破晓启动器 / Dawn Launcher」与全新历史；后续只基于 r1xo 开源版本维护。
- 如余火工坊或权利人认为仍有应删除或更正之处，请通过新仓库 Issue 或原联系渠道告知，我们会立即核查处理。

## 四、声明（四项）

1. **非官方**：本项目是第三方非官方项目，不是《使命召唤OL》官方产品，未获官方授权、认可或支持。
2. **与动视及腾讯无关联**：本项目与 Activision Publishing, Inc.、腾讯公司及其关联公司无任何隶属、合作、授权、代理或赞助关系。
3. **不含游戏文件**：本项目不包含任何游戏文件；使用者需自行合法持有游戏文件。
4. **版权归原权利人**：《使命召唤OL》及相关游戏内容的版权归其原权利人所有；r1xo 组件的版权归其作者所有（详见 `licenses/`）。

- 本声明为本项目的单方面致歉与整改说明，不代表余火工坊的立场，也未获其事先认可。
- 本项目完全免费：不收费、不卖安装包、不设付费群或赞助门槛，也没有广告或内购。

## English summary

The old project "Starfire Launcher" (0.01–0.07.6) and its GitHub repository `ransudesuransu/starfire-launcher`
used and redistributed Ember Forge launcher content without authorization: PVE overlay scripts (in the old
r1xo-server 0.8.0 / dev 20261221 source archives and old packages), mode/map data, Ember-related scripts in the
public git history, and Ember process names in the diagnostic collector. We apologize to Ember Forge and the
affected players. We have **deleted the old GitHub repository** (all history, branches, tags and old source
archives), **removed all old packages (0.01–0.07.6) from distribution**, and rebuilt the project under a **new name
(Dawn Launcher)**, a **new repository** (https://github.com/ransudesuransu/dawn-launcher) and a **fresh git history**
using only the clean-room r1xo 0.9.0 sources. In 0.08.1 the public repository no longer distributes r1xo source
archives, patches, loader implementation, or runnable launcher implementation; those are maintained privately.
We will not use, redistribute or build upon Ember Forge content again.

— Dawn Launcher, 2026-12-24
