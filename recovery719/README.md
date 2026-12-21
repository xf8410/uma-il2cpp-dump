# 719 IL2CPP 源码反推 · 云端资料存档

存档时间：2026-12-19（UTC+8），最后更新：2026-12-21（rt54）。本目录归档 719 版本 `libil2cpp.so` 真实 C# 方法体反推线的合成元数据、构建脚本、Cpp2IL 本地补丁和最新技能切片。

完整方法流程见 [`../docs/2026-12-21-il2cpp-recovery-method.md`](../docs/2026-12-21-il2cpp-recovery-method.md)，可并行分派任务见 [`../docs/2026-12-21-parallel-work-items.md`](../docs/2026-12-21-parallel-work-items.md)。

## 数据基线

- 二进制：`719 libil2cpp.so`（243,506,672 B，sha256 `e6ca38d10a89c425650537db9bbda252c24bd57c488277f5935e11e45f1c645b8`）
- 元数据来源：`data_cs/dump_cs_001.bin` + `data_cs/dump_cs_002.bin` 合并的 `dump.cs`（58,690,570 B）+ 运行时类表/解析中间表
- 规模：99 个 image，55,579 个 typeDef，342,270 个 methodDef，306,270 个 parameter，265,728 个 field
- 注册表（手动）：`Il2CppCodeRegistration @ 0xAC2D080`，`Il2CppMetadataRegistration @ 0xAF87C10`

## 本目录内容

- `artifacts/uma719_global-metadata.dat`：最新合成 Unity 2022.3 / IL2CPP metadata v31.1（38,362,508 B，含 49,963 条 stringLiteral、61,911 条默认值、vtable/interfaceOffsets 回填）
- `artifacts/uma719_metadata_report.final.json`：最终 metadata 统计与 SHA256
- `artifacts/uma719_patched.so.gz`：旧版打过方法指针表的 `libil2cpp.so` 存档（当前 Cpp2IL 反编译直接使用原始 `libil2cpp.so`）
- `artifacts/uma719_metadata_report.txt`：旧版构建报告（阶段产物）
- `artifacts/cpp_719_run_latest.log`：早期 Cpp2IL 运行日志
- `scripts/build_719_metadata.py`：v1 解析库/辅助函数（`build_719_metadata_v3.py` 依赖它）
- `scripts/build_719_metadata_v3.py`：最新合成 metadata 构建脚本
- `scripts/uma719_lib.py`：ELF / relocation / 类型表解析库
- `scripts/rt_sig_lib.py`：运行时签名匹配辅助库
- `scripts/find_il2cpp_regs.py`：ELF 注册表扫描
- `scripts/inject_literals_719.py`：注入解出的 stringLiteral / stringLiteralData
- `scripts/inject_enum_defaults.py` / `scripts/inject_fields_defaults.py`：注入枚举与字段默认值
- `scripts/patch_typedef_layout.py`：值类型 SequentialLayout / 默认 PackingSize / ClassSize 修复
- `scripts/restore_vtable_and_slots.py`：从原始 metadata 恢复 vtable / interfaceOffsets / slot
- `scripts/literals/`：`.data` 页 key 估计、字符表分段、stringLiteral 键恢复脚本
- `patches/cpp2il_local_changes.patch`：Cpp2IL 完整本地改动（39 文件，已通过干净基线 `git apply --check`）
- `patches/StrippedCodeRegSupportPlugin.cs`：插件源文件副本（patch 中已包含修改）
- `out/umamusume.runtime_skill_slice.rt54.cs`：上一版技能运行时切片（73 issues，基线对照）
- `out/umamusume.runtime_skill_slice.rt56.cs`：最新技能运行时切片（36 issues；`@46C9C04` 8→0，`UnCompress`/`Compress` 清零）
- `out/umamusume.runtime_skill_slice.rt56.dll`：rt56 切片生成的 .NET DLL
- `out/umamusume.skill_slice.t48.cs`：技能触发解析切片 t48
- `out/umamusume.standalone_simulator.t48.cs`：StandaloneSimulator 切片 t48
- `workbench/`：2026-12-21 主恢复线工作资源快照（UnCompress 全阶段 ISIL、IDISP trace、方法索引、原始 metadata/`.data`/中间表、补丁源码与已构建工具 tarball、环境与复现命令）
- `artifacts/libil2cpp_original_719.so.gz`：719 原始 `libil2cpp.so` 压缩包（sha256 `e6ca38d1...`）
- `out/umamusume.runtime_skill_slice.rt54.dll`：rt54 切片生成的 .NET DLL

## 复现步骤（简版）

```bash
# 1. 合成 metadata（按顺序；脚本内路径按当前环境调整）
python3 scripts/build_719_metadata_v3.py
python3 scripts/inject_literals_719.py
python3 scripts/inject_enum_defaults.py
python3 scripts/inject_fields_defaults.py
python3 scripts/patch_typedef_layout.py
python3 scripts/restore_vtable_and_slots.py

# 2. 对 Cpp2IL 基线 e57e5d5 应用完整补丁并构建
cd /path/to/Cpp2IL
git apply /path/to/recovery719/patches/cpp2il_local_changes.patch
DOTNET_ROOT=/home/user/.dotnet PATH=/home/user/.dotnet:$PATH \
  dotnet build Cpp2IL/Cpp2IL.csproj -c Release --nologo -v q

# 3. 跑技能运行时切片（800 方法，index 112450–113249）
DOTNET_ROOT=/home/user/.dotnet PATH=/home/user/.dotnet:$PATH \
DOTNET_gcServer=0 CPP2IL_FILL_THREADS=1 CPP2IL_MAX_METHOD_BYTES=8000 \
CPP2IL_ONLY_ASSEMBLIES=umamusume CPP2IL_START_INDEX=112450 CPP2IL_COUNT=800 \
Cpp2IL/bin/Release/net10.0/Cpp2IL \
  --force-binary-path /path/to/libil2cpp.so \
  --force-metadata-path /path/to/uma719_global-metadata.dat \
  --force-unity-version 2022.3.40 \
  --output-as dll_il_recovery --output-to test_outXX --low-memory-mode

# 4. 反编译
DOTNET_ROOT=/home/user/.dotnet PATH=/home/user/.dotnet:$PATH \
  csdecomp test_outXX/umamusume.dll src_rtXX sel_rt_skill.txt rtXX
```

## 当前状态

- 最新技能运行时切片 rt56：36 个 `NoteDecompilerIssue`（rt54 是 73）；`@46C9C04` 接口慢路径 helper 已清零，`UnCompress` 15→0、`Compress` 10→0、`CreatePool` 13→1。
- `Key.get_Rotation` / `Key.GetRotation` 已清零；`SkillTriggerCreatorSimulate` 的 `Parse2Context` / `Str2Operator` / `CreateTriggerTagList` 已恢复。
- 本轮修复：`TerminateAtThrow` 断开 noreturn 调用的 fallthrough 边并同步裁剪后继 Phi；`InterfaceDispatchRecovery` 的活跃性分析按真实签名裁剪冗余实参寄存器（详见 `../docs/2026-12-21-interface-dispatch-slowpath-fixed.md`）。
- 主要剩余：P2 字段/数组 Class 偏移（`ReceViewLegendReplay+0x28/+0xD0`、`CreateDrawInMaskMaterials`、`EffectCache[]/EffectTransForm[]+0x40`、`Int32+0x20`）、`GetPosition`（`@8E0AB4C` + Key 结构体路径）、StandaloneSimulator 触发器判定（273 issue）、以及 `Key` 的 ABI 展示 artifact。
- 全量 99 程序集方法体尚未生成；当前用 `umamusume` 方法索引切片逐块推进。