# 公开仓库调研：赛马娘 IL2CPP 解密与方法体还原（2026-12-21）

## 结论先行

公开 GitHub 仓库里**没有找到「整份赛马娘方法体已还原成可编译 C#」的仓库**。
公开工作基本停在四层：

1. metadata / `libil2cpp.so` 解密与符号归档；
2. `dump.cs` / 方法地址表 / 字段偏移；
3. 运行时 hook、主动调用（Hachimi、frida-il2cpp-bridge、RVA 打点）；
4. 少量指定方法的手工反汇编（按 RVA 读内存 + capstone/Ghidra/IDA）。

真正把方法体批量提升回 C# IL 的，目前只有本仓库的 Cpp2IL 自修改链路。

## 1. 找到的相关仓库

| 仓库 | 做到哪一层 | 关键内容 |
|---|---|---|
| `uma-shiyanshi/uma-il2cpp-metadata` | 国服 metadata / so 解密 + 符号解析 | 2020.3.49f1、metadata v27；header 改写 + 64KB 块内 16KB XOR `0x66`；libil2cpp 按页 XOR `0x97`；紧凑表布局；`tools/parse_metadata.py` |
| `uma-shiyanshi/uma-single-mode-disasm` | 个别方法汇编级手解 | 剧本 15：`TrainingCommandEntity.GetGainActGaugeAmount` 等，`/il2cpp/read_mem` + capstone，非全量反编译 |
| `uma-shiyanshi/hlpatch` | 运行时读取 / hook | Hachimi Rust SO 插件，140+ HTTP 端点、IL2CPP hook、`data/il2cpp_dump` 方法地址表 |
| `uma-shiyanshi/uma-saidao-shuju` | 赛道/技能条件数据 | 赛道表、天气/抽签、技能条件 DSL、运行时结构 dump |
| `Hachimi-Hachimi/Hachimi`、`Hachimi-Unity2020` | 运行时 mod / 注入框架 | 翻译、资源替换、hook；不是反编译源码仓 |
| `MinamiChiwa/Trainers-Legend-G`、`GEEKiDoS/umamusume-localify`、`Kimjio/umamusume-localify-android` | 本地化 / hook | 方法地址与运行时 hook 参考 |
| `katboi01/UmaViewer` | 资源解析 | `AssetBundleDecryptor.cs`：前 256B 明文，其后循环 XOR；不涉及 IL2CPP 代码体 |
| `watsonjph/UmaDumper` | 资源 dump | Global 版 i12cpp 资源导出；不是 IL2CPP |
| `Perfare/Il2CppDumper`、`Perfare/Zygisk-Il2CppDumper` | 通用符号 dump | DummyDll / dump.cs / RVA，无方法体；Zygisk 版走运行时绕过保护 |
| `SamboyCoding/Cpp2IL` | 通用 IL2CPP 反编译 | 唯一朝 C# IL 方法体走的公开主线；本仓库在其上做 719 适配 |
| `djkaty/Il2CppInspector` | 通用结构还原 | 类型/元数据/偏移与 shim DLL，不做完整方法体 |
| `vfsfitvnm/frida-il2cpp-bridge` | 运行时 dump/hook | 不依赖 `global-metadata.dat`，可 hook/替换/主动调用 |

## 2. metadata 与 so 加密：三端不是同一套

| 客户端 | 版本/布局 | 保护与解密现状 |
|---|---|---|
| 国服 2.0.5 | Unity 2020.3.49f1，metadata v27 | header 被改；每 64KB 块 `+0x1000..+0x4FFF`（16KB）XOR `0x66`；首块 `0x1000..0x4FFF` 另一种方案（约 2016 条字面量损失）；libil2cpp 按页 XOR `0x97`；`.text` 仅 4.78MB，游戏逻辑在自定义 `il2cpp` 段（约 67.9MB）；表为紧凑布局（typeDef 88B、methodDef 32B、无 `*Start`） |
| 日服 719（当前目标） | Unity 2022.3.40，metadata v31，`libil2cpp.so` 243,506,672B | 保护型 build（`CodeRegistration=0`），标准静态 dumper 跑不通；`.data` 为每块 4 字节周期 XOR 流；运行时表碎片化，本链路用 dump.cs + 运行时 `class_full` 合成 v31 metadata，再还原 `stringLiteral/stringLiteralData` 注入；与国服 XOR 0x66/0x97 不是同一套 |
| 国际服 | Global APK | 公开实战：APK 带 `lib__4e06__.so` + `data1.dat` 做反调试；Il2CppDumper/Inspector 即便拿到内存中的 libil2cpp + metadata 也失败；Zygisk-Il2CppDumper 运行时 dump 成功，只产出 dump.cs 符号与偏移。未找到公开的离线 key/偏移方案，也没有证据与国服同方案 |

## 3. 四条方法体路径的公开工具对照

- **静态 RVA → 反汇编**：719 的 `.text` 未加密，RVA 转文件偏移：代码段 `-0x4000`、`.data` `-0xc000`；Ghidra/IDA 可读 native 逻辑。社区已用此路线读少量方法，但不等于批量 C# 还原。
- **静态提升到 C# IL**：Cpp2IL 主线；必须先把 metadata/vtable/interfaceOffsets/stringLiteral 补齐，否则只能得到错误类型或桩。
- **运行时 hook**：Hachimi / frida-il2cpp-bridge / hlpatch；看参数、返回值、调用时序最直接，适合当语义 oracle，不会自动给出整段控制流。
- **主动调用**：hook 后直接调原函数，可验证具体输入输出；最适合验证提升后的 C# 方法是否等价。

## 4. 只有方法体才有的信息（本仓库 rt51 实证）

metadata 只给签名、token、字段偏移、RVA；方法体才给分支、常量、调用关系和数组/接口分派细节。例：

- `SkillEffectPool.CreateEffectCache(EffectCacheMakeWork work)`：rt51 已恢复出循环 `work.Num` 次、`EffectInfo.IsUsing=false`、实例化 prefab、`AddComponent<SkillEffect>()`、`Initialize`、`array[num2]=effectInfo` 的完整逻辑，并修掉了此前数组 store 被吞的问题。
- 同一切片 rt51 总量 114 处待处理（105 Unmanaged memory load + 9 Method not found：`@46C9C04`×8、`@8E0AB4C`×1），比 rt50 的 116、rt49 的 124 继续下降。
- `Compress` 仍有 3 个 `Dispose` 接口 lookup 卡在 X1 的 methodInfo phi 链上（固定点重试未消除），说明接口分派和 EH/寄存器复用是剩余主要难点。

## 5. 进度定位与最短下一步

- `uma_probe.js` / `work_single_mode_offsets.json`（国服）：定位在**符号/偏移/运行时验证层**。`WorkSingleModeData` 61 字段/320 方法、59 个实例字段偏移，只打点 `set_IsPlaying/get_IsPlaying`，不还原方法体；可借鉴为运行时 oracle。
- `uma-il2cpp-dump`（本仓库）：定位在**方法体恢复层**。合成 v31 metadata + vtable/slots 回填 + 自改 Cpp2IL lifter 是目前唯一能批量出 C# 方法体的路线。

最短下一步（按收益排序）：

1. 处理 `Compress/UnCompress/CreatePool` 的接口慢路径与 X1 phi/EH 链，清掉 `@46C9C04` 与 `+B0/+12E` 慢路径（约 38 处 unmanaged load + 8 处 Method not found）；
2. 补 `EffectInfo`/`EffectCache` 数组元素与结构字段类型传播，清 `ReleasePool/FindInfo/StartWarmUp/EndWarmUp/FindEmptyInfo` 的 `+10/+18/+20` 访问；
3. 重跑核心技能切片 `t50` 与 `StandaloneSimulator t50ss`；
4. 用 `uma_probe.js` 式偏移自校验给关键恢复方法做运行时对照，再归档提交。

## 参考

- https://github.com/uma-shiyanshi/uma-il2cpp-metadata
- https://github.com/uma-shiyanshi/uma-single-mode-disasm
- https://github.com/uma-shiyanshi/hlpatch
- https://github.com/uma-shiyanshi/uma-saidao-shuju
- https://github.com/Hachimi-Hachimi/Hachimi
- https://github.com/Hachimi-Hachimi/Hachimi-Unity2020
- https://github.com/katboi01/UmaViewer
- https://github.com/watsonjph/UmaDumper
- https://github.com/Perfare/Il2CppDumper
- https://github.com/Perfare/Zygisk-Il2CppDumper
- https://github.com/SamboyCoding/Cpp2IL
- https://github.com/djkaty/Il2CppInspector
- https://github.com/vfsfitvnm/frida-il2cpp-bridge
- https://www.unknowncheats.me/forum/other-mmorpg-and-strategy/716977-umamusume-pretty-derby-global-server-network-traffic-reversal-post4505828.html

---

## 补充（续查外部仓库）

### `notunixian/HtMetadataDecrypt`（C++，MIT，确认命中赛马娘）

README 明确写着已在 **Umamusume: Pretty Derby (Steam, Global)** 上测试；作者同时提示日服“uses something special”。

源码给出的保护点是 **MethodDefinition.token 低 24 位可逆混淆**，不是整文件 XOR：

- v31 `methodDef` 大小 `0x24`，token 在 `+0x18`；v27–30 为 `0x20`，token 在 `+0x14`；
- key = 输入文件前 128 字节的 CRC32；
- `max_token = max(token & 0xFFFFFF)`，`range = max_token - 1`，`modifier = 2*range - 1`，`seed = (range >> 2) + (key % (range >> 1))`；
- 除 `max_token` 外，每个 token 低 24 位做 5 轮 `if bit0: cur = modifier - cur; shifted = cur>>1; if shifted>=range: shifted=modifier-shifted; cur = shifted - seed`，高 8 位保留不变。

我用同一算法检查了本仓 719 原始 metadata：`uma719_original_metadata.dat` 为 v31、335,901 个方法，token 从 `0x06000001` 连续递增（高 8 位全是 `0x06`，335,900 个相邻比较中 335,807 个递增），**已经是明文顺序 token，不需要也不能套用 CrackProof token 修复**；国服/国际服的方案也不能直接套。对应复现脚本放在 `synth/crackproof_token_repair.py`（含 `--check`）。

### 同作者 / 相邻仓库

- `notunixian/crackproof-unpacker`：未完成的静态 HyperTech CrackProof 解包器；目前能解到文件解密器之前的所有阶段，灵感来自 `skyan/DecryptCrackProofExe64`；不做方法体恢复。
- `peakbluealbum/uma-jp-macos-findings`：JP 与 Global Steam depot 文件级对比。JP 带内核驱动 `installer/usrdrv017864.sys`，可执行文件含 `CrackProof` 字符串；Global depot 没有 `.sys` 也没有 `CrackProof` 字符串，解释了为何 Global 能在 Proton 跑而 JP 不行，也说明“Steam Global/JP”的保护层不能混为一谈。
- `C-rrptd/umajpps`：JP 私服 + Frida 运行时 dump 工程（`client/frida_il2cpp_dump.js`、`frida_dump_cs.js`、`decoded/classes.json`、`enums.json`、`endpoint_map.json`）。停在符号/协议/运行时层，没有方法体还原。

### 对 f577e85 报告的校正

rt51 的实证表明，Cpp2IL 自修改链路不是只能给“近似、不靠谱”的 C#：`SkillEffectPool.CreateEffectCache` 已恢复出完整循环、字段写入和数组 store，并清掉所有未管理访问；但接口慢路径（`@46C9C04`）、结构体字段类型传播仍需继续修。Ghidra 静态反汇编和 Frida 运行时 oracle 仍应作为验证层，而不是替代 C# 方法体恢复层。

---

## 外部仓库穷举清单（第二批，GitHub API/HTML 扫描 + 贡献者扩散）

扫描关键词覆盖 `umamusume il2cpp/frida/dumper/metadata/crackproof/GameAssembly/source code`、`赛马娘 逆向/解密/源码`、`uma musume il2cpp`、`il2cpp metadata decrypt` 等；并对 Hachimi、Hachimi-Edge、UmaViewer、UmamusumeExplorer 等公开仓库的 40 个贡献者账号拉取其仓库列表按关键词过滤。结果仍然没有外部仓库公开完整方法体 C#；新增命中归类如下。

### 保护/加密研究

| 仓库 | 结论 |
|---|---|
| `notunixian/HtMetadataDecrypt` | 已单列：Steam Global CrackProof method token 低 24 位可逆混淆；MIT；本仓 `synth/crackproof_token_repair.py` 复现 |
| `notunixian/crackproof-unpacker` | 未完成的静态 HyperTech CrackProof 解包器；只做到文件解密器之前，未方法体恢复 |
| `peakbluealbum/uma-jp-macos-findings` | JP Steam depot 带内核驱动 `installer/usrdrv017864.sys` 和 `CrackProof` 字符串；Global depot 无驱动无字符串；解释 Steam JP/Global 保护差异 |
| `zuoy865-stack/unity-meta-data-encryption-for-windows-release` | 通用 Unity metadata 嵌入/加密到 GameAssembly 的示例（`MetadataLoader.cpp` + `MetadataEmbedder.cpp`），非赛马娘专用，也未见用于赛马娘 |
| `RanKaeder/UmaDecryptor` | 解密 `meta` SQLite 与 `dat`/AssetBundle 资源（日服/Global key），不触碰 global-metadata/IL2CPP 代码 |

### 运行时/内存/符号层（非方法体）

| 仓库 | 结论 |
|---|---|
| `Apolexian/35`（heaven2 分析） | 反编译 Heaven 2.0 Rust 作弊器；`IL2CPP_SIGNATURES.md` 显示其通过 `il2cpp_field_get_offset`/`il2cpp_runtime_invoke` 按类名方法名解析并调用；Ghidra 反编译的是作弊器 DLL，不是游戏 `.text` |
| `Apolexian/clairvoyance` | Frida 被动数据采集（技能发动、事件、比赛结果），`class_dump.json` 符号层 |
| `C-rrptd/umajpps` | JP 私服 + `frida_il2cpp_dump.js`/`frida_dump_cs.js` + `decoded/classes.json`、`enums.json`、`endpoint_map.json`，停在符号/协议层 |
| `Daiya-No-Inu/Il2CppDumper`、`EtherealAO/Il2CppDumper`、`kairusds/Il2CppDumper-up`、`Fernsicles/Zygisk-Il2CppDumper`、`teiosteppa/Il2CppInterop` | 贡献者的通用 dumper/运行时互操作 fork，无赛马娘专用方法体还原代码 |
| `kairusds/Hachimi-Edge`、`Hachimi-Hachimi/Hachimi`、`MinamiChiwa/Trainers-Legend-G`、`Kimjio/umamusume-localify`/`-android`、`Daiya-No-Inu/Hachimi-URA-Plugin`、`teiosteppa/UmaPlugin`、`URA-Plugins/SkillTipsResponseAnalyzer` | 插件/hook/翻译/技能评分工具；只做运行时读写或协议分析 |
| `katboi01/UmaViewer`、`SundewsSera/UmaExplorer`、`RanKaeder/UmaAssetStudio`、`MarshmallowAndroid/UmamusumeExplorer`、`watsonjph/UmaDumper`、`CNA-Bld/Riru-CarrotJuicer`、`SweepTosher/dumper`、`rockisch/umadump`/`xancia/UmaExtractor` | 资源查看、内存/抓包 dump、老兵列表导出；不产出方法体 |

### 与自仓的验证关系

- `uma-il2cpp-csharp` 的 96 程序集/28,505 个 `.cs` 属于 A 级（Cpp2IL 提升）产物，应与本仓 `rt51` 的 `CreateEffectCache` 等干净方法抽查对照；Ghidra/Frida 作为 B/C 级 oracle 验证，而不是替代。
- 当前公开生态能确认的唯一 CrackProof metadata 离线修复方案是 `HtMetadataDecrypt` 的 token 变换；它不适用于 719 已顺序化的 token（见前文实测）。
