---
name: umamusume-decrypt-toolkit
display_name: "赛马娘解密工具链"
description: "Cygames《赛马娘 Pretty Derby》相关加密/解密与资料恢复工具链。用于处理游戏网络包（Base64 + AES-256-CBC + msgpack）、master.mdb/meta SQLite 主数据、AssetBundle/ACB/AWB 资源、GameAssembly.dll/libil2cpp.so 保护与 IL2CPP 方法体恢复；当需要从 GitHub 选择赛马娘解密/解包/本地化/Hook 工具、判断某层是否加密、或在 xf8410/uma-il2cpp-dump 的 719 客户端项目中继续解密和归档时使用。"
---

# 赛马娘解密工具链

先分清楚要解的是哪一层：**网络协议 / 主数据 SQLite / AssetBundle 与音频 / IL2CPP 与保护**。不同层的工具不能混用；GitHub 仓库只作工具和证据来源，不替代对 719 样本的实测。

## 1. 判定层与首选仓库

详细仓库清单、星标/维护状态和 README 要点见 `references/cygames-github-repos.md`。

| 目标 | 首选 GitHub 仓库 | 备注 |
|---|---|---|
| 游戏 API 请求/响应解密 | `davinidae/umazing-musumengine` | TypeScript；Base64 blob、AES-256-CBC、msgpack；CLI `umazing decrypt all` / `encrypt build`；只处理网络包，不解 AssetBundle |
| 运行时 API 抓取/Hook | `Hachimi-Hachimi/Hachimi`、`Kimjio/umamusume-localify`、`Kimjio/umamusume-localify-android`、`MinamiChiwa/Trainers-Legend-G` | localify/Hachimi 是本地化与 Hook 客户端；可从 `Gallop.Cryptographer` 方法入手跟踪网络加解密 |
| master.mdb/meta 主数据 | `SimpleSandman/UmaMusumeLoadSqlData`、`SimpleSandman/UmaMusumeAPI`、`FabulousCupcake/umamusume-db-translate`（维护分支 `noccu/umamusume-db-translate`） | master.mdb 与 meta 是 SQLite；社区公开库多为历史/社区快照，不能标成 719 同版 |
| 资源浏览/导出 | `katboi01/UmaViewer`、`MarshmallowAndroid/UmamusumeExplorer`、`RazTools/Studio`（或用 AssetStudio） | AssetBundle 一般为 UnityFS；音频导出用 vgmstream/CRIWARE 支持 |
| 资源下载/批量提取 | `rockisch/umamusu-utils`、`SimpleSandman/UmaMusumeToolbox`、`endergreen12/umamusume-assets-extractor` | `umamusu-utils` 需要 `meta`（assets）与 `master.mdb`（data）；Toolbox 是 .NET GUI/CLI 封装 |
| 受保护 IL2CPP dump | `Perfare/Zygisk-Il2CppDumper`、`Perfare/Il2CppDumper`、`SamboyCoding/Cpp2IL` | Zygisk 可在运行时绕过 metadata 加密；方法体恢复用 Cpp2IL + csdecomp |

## 2. 网络协议解密（AES-256-CBC + msgpack）

1. 先抓包确认响应体格式：Base64 blob、长度前缀或 kv-stream；`umazing-musumengine` 的 heuristics 能处理多种 blob 格式。
2. 密钥/IV 来自客户端：`Gallop.Cryptographer.GenerateKeyString`、`GenerateIvString`、`Encode`、`Decode`、`ComputeHash`、`MakeMd5`；用 Hachimi/Frida 在运行时 Hook 这些方法可打印明文 key/iv/数据，不要硬编码猜测。
3. 解密后得到 msgpack；再用仓库 CLI 解密/回包：

```bash
npx umazing-musumengine --help
umazing decrypt all
umazing encrypt build
```

只对自有账号/授权样本使用；不要提交 key、token、session 或玩家数据到仓库。

## 3. master.mdb 与 meta（SQLite）

- `master.mdb` 是主数据 SQLite，常用表：`skill_data`、`text_data`、`support_card_data`、`single_mode_skill_need_point`、`race_track_data`，以及技能进化相关表。
- `meta` 是资源索引 SQLite：`a` 表里的 `n` 名称、`g/m` 类型、`h` 资源路径/hash；游戏 `dat/` 文件按 hash 前缀分目录存放。
- 用 sqlitebrowser 或 `sqlite3` 查看；需要灌库时使用 `UmaMusumeLoadSqlData`；需要翻译补丁时参考 `umamusume-db-translate`（替换 `text_data`，仅适用于允许修改的安装，不应当作版本证据）。
- 记录文件大小、SHA-256、提取时间、客户端 versionName/versionCode；未知就写“未知”。社区快照必须明确标注“社区快照/非 719 同版”。

## 4. AssetBundle、音频与资源

- `dat/` 下无扩展名文件通常是 UnityFS（AssetBundle），用 AssetStudio/RazTools Studio 或 `UmaViewer`、`UmamusumeExplorer` 浏览导出。
- 部分音频不是明文：`UmaMusumeToolbox` 会按 `master.mdb`/`meta` 下载并解出 ACB/AWB；再由 vgmstream 解 HCA。配置里写清 `MasterDbFilepath`、`MetaDbFilepath`、`UserSavedLocation`。
- `umamusu-utils` 示例：

```bash
uv run main.py assets dump --kind supportcard skill
uv run main.py assets extract --kind supportcard skill
uv run main.py data extract --kind skill
```

- AssetBundle 是否加密随版本/区域可能变化：先看文件头是否为 `UnityFS`，不要仅凭旧帖断定当前 719 未加密。

## 5. IL2CPP / GameAssembly.dll / libil2cpp.so

1. PC/DMM 版 `GameAssembly.dll` 与 Android `libil2cpp.so` 可能带保护/压缩（社区资料提到 CrackProof、`.bind` 段、运行时解压）；静态 dump 失败时走运行时 dump。
2. Android：用 `Perfare/Zygisk-Il2CppDumper`（Magisk + Zygisk + 改包名）在启动后从 `/data/data/<包名>/files/` 取 dump；PC：社区用 KsDumper/内存 dump 后再喂 Il2CppDumper（注意蓝屏/杀软误报风险，只在隔离环境操作）。
3. 标准符号恢复：`Perfare/Il2CppDumper` 或 `Il2CppInspector` 生成 `dump.cs`、`DummyDll`、`script.json`、`stringliteral.json`。
4. 真实方法体恢复：Cpp2IL + csdecomp；本仓库 719 客户端继续用 `recovery719/workbench/local_env/` 的 `setup_local.sh`、`recover.sh`、`mech_clusters.py`、`drive_mech.py`。ARM64/HFA/类型固定点问题按同名技能 `il2cpp-reverse-recovery` 的清单处理。
5. 不把 `hieumuoingon/Umamusume-Pretty-Derby-decrypted-iOS-app-package` 这类非官方重打包 iOS 包当作可信输入；如使用先校验来源、签名与 SHA-256。

## 6. 719 项目边界（继续解密时必守）

- 719 = 日服 `jp.co.cygames.umamusume` Android arm64-v8a 客户端 versionCode，versionName 2.33.5，build 1796361865；不是资源版本。
- 原始 `libil2cpp.so` SHA-256 `e6ca38d10a89c425650537db9bbda252c24bd57c488277f5935e11e45f1c645b8`；合成 metadata 大小 38,362,508 B。
- 同版 `master.mdb` 仍未定位；任何下载的 master.mdb 只能标社区快照。
- 产出归档到 `xf8410/uma-il2cpp-dump`，解码结论与签名/方法体/静态反汇编证据分开写；清理 `CPP2IL_TRACE_*` 临时打印后再提交。

## 参考文件

- `references/cygames-github-repos.md`：GitHub 搜索到的仓库表、README 要点与筛选结论。
