# 719 客户端版本身份表（按模板填写）

- 填写日期：2026-12-21
- 原则：只写能从仓库文档、APK manifest 或实际文件取证的字段；不能确认的一律写「未知」，不拿其他服务器/其他版本的数据充数。

| 字段 | 填写值 | 证据/备注 |
|---|---|---|
| 服务器 | 日服（JP） | 包名 `jp.co.cygames.umamusume`；`docs/2026-12-08-metadata-forensics.md` §1、`docs/HANDOFF-资源扒取.md` |
| 平台 | Android / arm64-v8a | `re/config_719.apk` manifest：`split=config.arm64_v8a`、`splitTypes=base__abi`；`libil2cpp.so` 243,506,672 B，SHA-256 `e6ca38d10a89c425650537db9bbda252c24bd57c488277f5935e11e45f1c645b8` |
| 客户端 versionName | 2.33.5 | 仓库实机文档（`HANDOFF-资源扒取.md`、`net-egress-and-official-probe-2026-12-09.md` 记录 `dumpsys package → versionName` 确认）；本地 `config_719.apk` 是 split config 包，manifest 本身不含 versionName |
| 客户端 versionCode / build 号 | 719 / 1796361865 | versionCode 719 由 `re/config_719.apk` 的 AndroidManifest 直接读出；build 1796361865 见 `docs/2026-12-08-metadata-forensics.md` §1、`docs/HANDOFF-资源扒取.md` §2.1 |
| master.mdb 文件大小 | 未知（719 同版文件尚未定位） | 见下方「master.mdb 排查」 |
| master.mdb SHA-256 | 未知（719 同版文件尚未定位） | 见下方「master.mdb 排查」 |
| master.mdb 提取日期时间（含时区） | 未知（719 同版文件尚未定位） | 见下方「master.mdb 排查」 |
| 719 的含义 | 客户端 versionCode 719，同时是样本标签（`recovery719/`、`libil2cpp_original_719.so` 等的命名来源） | `re/config_719.apk` manifest + 仓库命名；不是资源版本 |
| 目标赛道 | 未知（未确认） | 模板中的 `course_id=10602，东京草地1600m，9人` 只是模板示例，用户未确认本次目标赛道 |

## master.mdb 排查结果（2026-12-21）

### 1. 找到的 JP master.mdb 候选（尚不能证明是 719 同版）

- 位置：`uma-shiyanshi/uma-data` 仓库根目录 `master.mdb`
- 大小：**43,413,504 B**
- SHA-256：**`b387ffd16d0ee2c28ed9a1711049a3635c204fc72b652f616e7a199c698c51f0`**
- 文件头：`SQLite format 3\0`，共 **619 张表**
- 入库记录：commit `7956dfbaf6`，`2026-07-03T21:28:24Z`，提交说明 `add master.mdb`
- 数据内容：日文 `text_data`，`skill_data` **2,099 行**；同仓 `mdb_tables/skill_data.json` 共 2,099 行（commit `2e9bb48146`，2026-07-06）
- 结论：这是一个 2026-07 的 JP master.mdb 快照，但仓库里没有它的客户端 versionName/versionCode 绑定证据，**不能当作 719 同版主数据来填表**；作为社区快照可用于搭解析器骨架，产出必须标注为「2026-07-03 快照」，不能声称对应日服 2.33.5/719。

### 2. 排除项

- `uma-cn-archive/data/master.mdb.lz4`：国服（B 站）`com.bilibili.umamusume` 2.0.5 / versionCode 11220 的数据，不能填日服 719；此前看到的明文 `master.mdb` 45,879,296 B 即属这一路。
- `xf8410/uma-ps` release `v0.5-offline` 的 `meta-plain.db`（161,832,960 B）：是 meta 资源清单数据库，不是 master.mdb。
- `explore/phone-archives-20261207/arch_part_adr..aeb`（11 × 30 MiB）：文件内容呈高熵数据，仓内无分卷清单/索引/拼接文档，未见 `SQLite format 3` 头，不能确认是 master.mdb 分卷。
- 当前工作区扫描未发现其他 `master.mdb` 实体；`docs/2026-12-08-metadata-forensics.md` 第 294 行记录的 `/debug/resource_file_dl` 导出 `master.mdb 44.2MB` 仍只是文档线索，未在工作区找到对应文件与哈希。

### 3. 要补齐 719 同版行还需要

- 719 安装/私服环境导出的 `master.mdb` 原件，或分卷原件 + 顺序清单（给出每卷 SHA-256/大小/顺序）。
- 同时提供导出时间（含时区）和来源版本证明（`dumpsys package` 或游戏内版本页截图，需含 versionName 2.33.5 / versionCode 719）。
- 拿到后按 `SQLite format 3` 头、表数量、`skill_data` 行数、总大小与 SHA-256 校验并拼接。