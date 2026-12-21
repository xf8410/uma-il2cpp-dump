# Cygames / 赛马娘 GitHub 仓库检索记录

检索方式：GitHub Search API（`umamusume decrypt`、`umamusume il2cpp`、`umamusume assetbundle`、`umamusume unpack`、`umamusume master.mdb`、`uma musume`、`umamusume`、`cygames`、`umamusume localify`、`umamusume asset`、`umamusume meta` 等），并读取仓库 README。星标/更新时间会变化，以访问时为准。

## 协议加解密

| 仓库 | 说明 |
|---|---|
| https://github.com/davinidae/umazing-musumengine | TypeScript CLI/库，解密/构造赛马娘 API 请求响应：Base64 blob + AES-256-CBC + msgpack；命令 `decrypt all` / `encrypt build`；README 说明其起自 UnknownCheats 用户 racsonaht 的初始工作。npm 包 `umazing-musumengine`。 |
| https://github.com/Hachimi-Hachimi/Hachimi | Rust 编写的赛马娘翻译/增强 mod，README 请求不要公开传播链接；可用作运行时 Hook 参考。 |
| https://github.com/Kimjio/umamusume-localify | Windows 版本地化/增强补丁，`version.dll` + `config.json` + `dicts` 放在 `umamusume.exe` 旁；README 列有 `enableConsole`、`enableLogger`、`dumpStaticEntries`、`maxFps`、`unlockSize`、`uiScale`、`replaceFont`、`autoFullscreen`、`dicts`。 |
| https://github.com/Kimjio/umamusume-localify-android | Android 移植；README 列有 JPN/KOR/TWN/ENG 不同包名和架构支持状态。 |
| https://github.com/GEEKiDoS/umamusume-localify | 原版 DMM Windows localify 实现。 |
| https://github.com/MinamiChiwa/Trainers-Legend-G | 赛马娘本地化插件「Trainers' Legend G」，社区常用 Hook/翻译参考。 |

## 主数据 / 数据库

| 仓库 | 说明 |
|---|---|
| https://github.com/SimpleSandman/UmaMusumeLoadSqlData | 把 DMM 版 `meta` 与 `master.mdb` 数据灌入 MySQL/MariaDB。 |
| https://github.com/SimpleSandman/UmaMusumeAPI | 基于 master.mdb/meta 的社区 REST API；README 注明 2025-10-29 已退休，托管服务关闭。 |
| https://github.com/SimpleSandman/UmaMusumeMetaMasterMDB | 公开存放 `meta` 与 `master.mdb`；README 注明 2025-10-29 退休；历史副本见 `SimpleSandman/UmaMusumeMasterMDB`。只能当社区快照。 |
| https://github.com/ChihyuenWang/Umamusume-MasterMDB | 跟踪管理 master.mdb 更新。 |
| https://github.com/FabulousCupcake/umamusume-db-translate | 用 sql.js 在浏览器中替换/master.mdb 的 `text_data`；仓库已归档，README 指向维护分支 https://github.com/noccu/umamusume-db-translate 。 |
| https://github.com/rockisch/umadump | 导出 veteran JSON 的社区工具；配合 `UmaDump-JSON-Viewer` 查看。 |
| https://github.com/Werseter/UmaDump-JSON-Viewer | 合并 master.mdb 与 umadump Veteran JSON 输出为可读 JSON。 |
| https://github.com/hker9527/umeta | Android 版 `meta` 文件仓库（无 README）。 |

## 资源解包 / 下载

| 仓库 | 说明 |
|---|---|
| https://github.com/katboi01/UmaViewer | Asset Viewer for Uma Musume（★900+，社区最常用资源浏览器之一）。 |
| https://github.com/MarshmallowAndroid/UmamusumeExplorer | GUI 资源浏览/导出；README 说明需要自有 DMM/Steam 安装；用 sqlite-net/SQLite3MultipleCiphers、vgmstream、AssetsTools.NET。 |
| https://github.com/rockisch/umamusu-utils | 资源与数据提取；`main.py assets dump/extract` 需要 `meta`，`data extract` 需要 `master.mdb`。 |
| https://github.com/SimpleSandman/UmaMusumeToolbox | `umamusu-utils` 的 .NET 实现，下载模型/视频等资源，再用 Asset Studio 解包；README 提示部分资源 403，可稍后重试。 |
| https://github.com/endergreen12/umamusume-assets-extractor | 给 `dat` 随机文件名恢复原名并复制。 |
| https://github.com/RazTools/Studio | 维护中的 AssetStudio 分支，可读取 UnityFS AssetBundle。 |

## IL2CPP / 保护与脱壳

| 仓库 | 说明 |
|---|---|
| https://github.com/Perfare/Zygisk-Il2CppDumper | ★3.3k+；Magisk/Zygisk 运行时 dump il2cpp，可绕过 metadata 加密/混淆；改 `game.h` 包名或用 Actions 构建，启动后 `dump.cs` 生成在 `/data/data/<包名>/files/`。 |
| https://github.com/Perfare/Il2CppDumper | 标准符号 dump：dump.cs / DummyDll / script.json / stringliteral.json。 |
| https://github.com/SamboyCoding/Cpp2IL | 方法体 IL 恢复；本项目用其 `dll_il_recovery` + csdecomp 还原真实方法体。 |
| https://github.com/bitw1ze/memdump | 社区提到的通用内存 dump 工具（使用前自行审查）。 |
| https://github.com/hieumuoingon/Umamusume-Pretty-Derby-decrypted-iOS-app-package | 非官方分享的解密 iOS 包，仅 1 star，无可验证来源说明，不能当作可信基线。 |

## 社区资料中的关键事实（需在 719 上复核）

- DMM/Windows 版游戏数据路径：`%USERPROFILE%\AppData\LocalLow\Cygames\umamusume\`，下含 `dat/`（资源）、`master/master.mdb`、`meta`（SQLite 索引）。
- PC 版 `GameAssembly.dll` 社区资料提到 CrackProof 压缩/保护（除 `.text` 外节压缩、`.bind` 段），静态 dump 失败时用 KsDumper/内存 dump；Android 用 Zygisk-Il2CppDumper 更常见。
- 旧版 AssetBundle 社区报告为未加密 UnityFS，可直接 AssetStudio；音频 ACB/AWB 可能加密，UmaMusumeToolbox 可解出 ACB/AWB，再用 vgmstream 解 HCA。
- 网络包社区资料：`Gallop.Cryptographer` 的 `GenerateIvString`、`GenerateKeyString`、`Encode`、`Decode`、`ComputeHash`、`MakeMd5`；载荷有 length-prefixed 与 kv-stream 两种启发式格式。来源：https://www.unknowncheats.me/forum/other-mmorpg-and-strategy/716977-umamusume-pretty-derby-global-server.html
