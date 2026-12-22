# 719 IL2CPP 工作区资源包（2026-12-21）

本目录是主恢复线（`vm`）在 2026-12-21 排查 P1 时使用的完整工作资源快照，供其他 AI 直接读取日志、复现构建和检查补丁，不必先自建 CI。

## 1. 最新单方法日志（P1 直接证据）

| 仓库路径 | 原始本地路径 | 说明 |
|---|---|---|
| `logs/2026-12-21-uncompress.isil.log` | `/home/user/work/test_dbg_unc/cpp.log` | `Gallop.CompressUtil::UnCompress`（index 112728）全阶段 ISIL：after-locals / after-resolve / after-types / before-coalesce / after-coalesce / before-array / after-array |
| `logs/2026-12-21-uncompress.idisp-trace.err.log` | `/home/user/work/test_dbg_unc2/err.log` | `CPP2IL_TRACE_IDISP=1` 对 `UnCompress` 的单方法 trace |
| `logs/2026-12-21-uncompress.idisp-trace.out.log` | `/home/user/work/test_dbg_unc2/out.log` | 上述运行 stdout，含 `100% of methods successfully decompiled (1 / 1)` |
| `logs/2026-12-21-debug-isil-logs.tar.gz` | `/home/user/work/test_dbg_*/*.log` | 其余小体积单方法调试日志打包（Key、Compress、SkillEffect、UpdateDelayPlay 等） |

### 最新 trace 结论（更正 P1 任务卡里的旧判断）

- `UnCompress` 的 6 个 `IDisposable.Dispose` 慢路径调用都被 `InterfaceDispatchRecovery.MatchLookup` 识别并改写成 `CallVoid IDisposable.Dispose ...`，**不是**旧结论里的“MatchLookup 要求 Phi 形状不满足导致匹配不到”。
- 真正卡点是 6 条 `[idisp] excise Dispose: merge phis not dead`：改写后仍保留 `[v514+8]` 加载（`v517` 等），它们流入后续跨块 Phi；`MergePhisAreDead` 不允许这种情况，所以查表区域未被切除，最终 rt54 仍标 `Method not found @46C9C04` 和 `[Il2CppClass+12E/+B0]` unmanaged memory load。
- trace 开头 3 条 `targetLoad mismatch ([v184+348] / [v183+378] / [v279+3D8])` 对应的是 `GZipStream.Read` / `MemoryStream.Write` / `MemoryStream.ToArray` 等**直接虚表调用**，不是接口慢路径；这些调用最终已正常呈现为 `gZipStream.Read` / `memoryStream2.Write` / `memoryStream2.ToArray`。
- 另外已在 Cpp2IL 源码发现：`MetadataResolver` / `KeyFunctionRecovery` 在 CFG 与 SSA 建立之后把 `Call` 改为 `OpCode.Throw`，但没有断开原 fallthrough 后继边；`MetadataResolver.ResolveAll` 末尾的 `MergeCallBlocks` 随后会把后继块里的 `Jump` 合并进 `Throw` 块，形成 `Throw; Jump`（日志中 010B/010D/010F/0110 一带可见）。这会让本应 noreturn 的路径继续传播寄存器与 Phi，是 `merge phis not dead` 的候选根因之一。修复方向：转 `Throw` 时同时摘除后继边（或在 SSA 前识别 throw helper），SSA 后修改时同步删后继 Phi 对应操作数，再重跑 `UnCompress` 与 rt54 切片。

## 2. 可复现输入与索引

| 仓库路径 | 说明 |
|---|---|
| `uma_method_map.tsv.gz` | 208,096 行方法索引压缩包（`index\tTypeName\tMethodName`，行号=index+1；`UnCompress=112728`、`Compress=112727`、`CreatePool=112655`） |
| `uma719_original_metadata.dat.gz` | 原始 metadata（45,447,584 B，v31，335,901 methods），解压后供重跑 metadata 合成流水线 |
| `data_seg_719_disk.bin.gz` | `.data` 解密池（53 MB） |
| `meta_intermediates.tgz` | 重建 metadata 用中间表（`old_gpnames.pkl` 已更新为全类型匹配版，332,620 条 method_gp）：`runtime_classes_full.pkl`、`runtime_to_gtd.pkl`、`dump_types.pkl`、`type_order_v2.json`、`type_blocks_simple.pkl`、`method_blocks.pkl`、`generics_state.pkl`、`rt_sig_results.pkl`、`old_gpnames.pkl`、`type_token_known.pkl`、`page_string_keys.json`、`strlit_719_dec.bin`、`literal_719_dec.bin` |
| `../artifacts/uma719_global-metadata.dat` | 已合成并修补的 v31 metadata（38,362,508 B，sha256 `27301d3f31d1db03d95b95e52629300c135f524a6e5a35b3fe3ab6edd7926e0e`；含 190 个命名空间基类 parentIndex、412 returns / 632 params 类型补丁，以及 `patch_719_race_metadata.py` 的 Race/RaceInstance 字段/方法/参数与 `DailyRaceReplayCheckResponse.CommonResponse` 参数修补） |
| `../artifacts/libil2cpp_original_719.so.gz` | 719 原始 `libil2cpp.so` 压缩包（解压后 243,506,672 B，sha256 `e6ca38d10a89c425650537db9bbda252c24bd57c488277f5935e11e45f1c645b8`） |
| `../out/umamusume.runtime_skill_slice.rt60.cs` | 上一版 rt60 技能切片源码（15 issues，详见 `docs/2026-12-21-metadata-nested-field-rt60.md`） |
| `../out/umamusume.runtime_skill_slice.rt60.dll` | rt60 切片生成的 .NET DLL（可用 ILSpy/csdecomp 直接反编译） |
| `../out/umamusume.runtime_skill_slice.rt65.cs` | 上一版 rt65 技能切片源码（2 issues，详见 `docs/2026-12-21-rt60-to-rt65-array-conversion.md`） |
| `../out/umamusume.runtime_skill_slice.rt65.dll` | rt65 切片生成的 .NET DLL |
| `../out/umamusume.runtime_skill_slice.rt66.cs` | 最新 rt66 技能切片源码（0 NoteDecompilerIssue，768/773 成功，详见 `docs/2026-12-22-rt66-hfa-alias.md`） |
| `../out/umamusume.runtime_skill_slice.rt66.dll` | rt66 切片生成的 .NET DLL |

## 3. 工具（cwd 无关，压缩包可直接解压）

| 仓库路径 | 说明 |
|---|---|
| `tools/cpp2il_src_modified.tgz` | 当前打过本地补丁的 Cpp2IL 源码工作树（不含 `.git`/`TestFiles`/`bin`/`obj`；完整改动同时见 `../patches/cpp2il_local_changes.patch`，基线 `e57e5d5`） |
| `tools/cpp2il_bin_linux-x64.tgz` | 当前 Linux x64 已构建 Cpp2IL 输出（`bin/Release/net10.0`，需 .NET 运行时） |
| `tools/csdecomp_linux-x64.tgz` | `csdecomp` 反编译工具（需 .NET 运行时） |

本机（`vm`）现成环境路径：

- `.NET`: `/home/user/.dotnet/dotnet`
- Cpp2IL: `/home/user/work/tools/cpp2il_src/Cpp2IL/bin/Release/net10.0/Cpp2IL`
- csdecomp: `/home/user/work/tools/csdecomp/bin/Release/net10.0/csdecomp`
- 工作根目录: `/home/user/work`

单方法复现命令示例：

```bash
cd /home/user/work
rm -rf test_dbg_unc2 && mkdir -p test_dbg_unc2
timeout 180 env DOTNET_ROOT=/home/user/.dotnet PATH=/home/user/.dotnet:$PATH \
  DOTNET_gcServer=0 CPP2IL_FILL_THREADS=1 CPP2IL_MAX_METHOD_BYTES=8000 \
  CPP2IL_ONLY_ASSEMBLIES=umamusume CPP2IL_START_INDEX=112728 CPP2IL_COUNT=1 \
  CPP2IL_TRACE_IDISP=1 \
  tools/cpp2il_src/Cpp2IL/bin/Release/net10.0/Cpp2IL \
  --force-binary-path re/android719/lib/arm64-v8a/libil2cpp.so \
  --force-metadata-path uma719_global-metadata.dat \
  --force-unity-version 2022.3.40 \
  --output-as dll_il_recovery --output-to test_dbg_unc2 --low-memory-mode
```

DLL 反编译查看 `UnCompress`：

```bash
DOTNET_ROOT=/home/user/.dotnet PATH=/home/user/.dotnet:$PATH \
  tools/csdecomp/bin/Release/net10.0/csdecomp \
  recovery719/out/umamusume.runtime_skill_slice.rt54.dll \
  /tmp/src_rt54 sel_rt_skill.txt rt54
```

## 4. 边界说明

- 2026-12-21 20:00 更新：已加入 Throw 终止边修复后的 `UnCompress` trace（`logs/2026-12-21-uncompress.idisp-trace-after-throwfix.err.log`）与 `CreatePool` 修复前后 trace；`tools/` 下源码/二进制压缩包已同步到最新补丁。
- 2026-12-21 rt60 更新：`tools/` 下 Cpp2IL 源码/二进制压缩包同步到嵌套值类型字段路径修复版；metadata 与 `old_gpnames.pkl` 同步到命名空间基类 + 方法泛型返回/参数修复版；新产物 `out/umamusume.runtime_skill_slice.rt60.cs/.dll`（15 issues）。
- 2026-12-21 rt65 更新：`tools/` 下 Cpp2IL 源码/二进制压缩包同步到字段精确类型、ArrayRecovery 负仿射下标/多定义临时量、标量解引用保护、ARM64 `ConvertToInt/ConvertToFloat` 修复版；新产物 `out/umamusume.runtime_skill_slice.rt65.cs/.dll`（2 issues）。
- 2026-12-22 rt66 更新：`tools/` 同步 HFA 返回/参数、栈结构体整块拷贝、`NativeMethodAliasRecovery`、`System.Numerics` 签名归一化；新产物 `rt66.cs/.dll`（0 NoteDecompilerIssue，768/773 成功，5 个既有固定点跳过）。
- 原始 `uma719_patched.so.gz`、合成 metadata、补丁、脚本和切片源码仍在 `recovery719/artifacts`、`patches`、`scripts`、`out`。
- 本次未上传当时迭代产生的旧 metadata 备份（`*.bak` / `v1` / `v2` / `v3_old`）和多份 Cpp2IL 临时输出目录（每个约 23 MB）；它们可由上述输入重新生成，且不影响当前基线。
- 本目录中的日志和二进制压缩包用于复现/审查，不替代仓库中已有的最终源码文本。
