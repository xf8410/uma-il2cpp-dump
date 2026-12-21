# 719 IL2CPP 方法体还原方法（可复现流程）

本文记录当前把官方 719 `libil2cpp.so` + 合成 metadata 还原成 C# 方法体的完整方法。目标不是生成签名桩，而是让 Cpp2IL 从真实 ARM64 指令 lifting 出可读、可核对的控制流。

## 1. 输入与产物基线

### 输入

| 输入 | 说明 |
|---|---|
| `re/android719/lib/arm64-v8a/libil2cpp.so` | 243,506,672 B，sha256 `e6ca38d10a89c425650537db9bbda252c24bd57c488277f5935e11e45f1c645b8` |
| `uma719_original_metadata.dat` | v31，45,447,584 B，335,901 方法；用于对齐原始 vtable / interfaceOffsets / slot |
| `data_cs/dump_cs_001.bin` + `data_cs/dump_cs_002.bin` | 合并为 `dump.cs`（58,690,570 B），提供类型、字段、签名、常量文本 |
| 运行时类表与解析中间表 | `runtime_classes_full.pkl`、`runtime_to_gtd.pkl`、`dump_types.pkl`、`type_order_v2.json`、`type_blocks_simple.pkl`、`method_blocks.pkl`、`generics_state.pkl`、`rt_sig_results.pkl`、`old_gpnames.pkl`、`type_token_known.pkl` |
| `libil2cpp.so` 中的 `.data` 段 | 按 4 字节周期 XOR 流处理，相位按绝对文件偏移 mod 4 对齐；解出 53MB 明文池 |

### 当前产物

| 产物 | 说明 |
|---|---|
| `recovery719/artifacts/uma719_global-metadata.dat` | v31，38,362,508 B，sha256 `06822642cf6ce42d56ff2c2372235beb5254287b639b3cdcf75ba3a7541eb130` |
| metadata 规模 | 55,579 types / 342,270 methods / 265,728 fields / 306,270 params / 99 images |
| 字面量与默认值 | 49,963 条 stringLiteral（2,141,672 B data）、61,911 条 fieldDefaultValues |
| vtable / interfaceOffsets | 452,841 条 vtable entry、82,548 条 interfaceOffsets |
| `recovery719/out/umamusume.runtime_skill_slice.rt54.cs` | 运行时技能切片，rt54，73 个 `NoteDecompilerIssue` |
| `recovery719/out/umamusume.skill_slice.t48.cs` | 技能触发解析切片 t48 |
| `recovery719/out/umamusume.standalone_simulator.t48.cs` | StandaloneSimulator 切片 t48，273 个 issue |

注意：719 原始 metadata 的 method token 已顺序化，`synth/crackproof_token_repair.py` 只作为外部方案记录，不适用于 719。

## 2. 合成 metadata 流水线

脚本位于 `recovery719/scripts/`。脚本内绝对路径当前按 `/home/user/work/...` 写死；换环境时先统一替换成检出目录。

按顺序执行：

```bash
python3 recovery719/scripts/build_719_metadata_v3.py
python3 recovery719/scripts/inject_literals_719.py
python3 recovery719/scripts/inject_enum_defaults.py
python3 recovery719/scripts/inject_fields_defaults.py
python3 recovery719/scripts/patch_typedef_layout.py
python3 recovery719/scripts/restore_vtable_and_slots.py
```

各步作用：

1. `build_719_metadata_v3.py`：解析 `dump.cs`，结合 `uma719_lib.py` 的类型表、重定位表、运行时类表和泛型状态，生成 v31 synthetic metadata。
2. `inject_literals_719.py`：把 `strlit_719_dec.bin` 与 `literal_719_dec.bin` 追加到 metadata 尾部，并回填 `stringLiteral` / `stringLiteralData` 段头和长度。
3. `inject_enum_defaults.py`：从 `dump.cs` 恢复枚举常量到 `fieldDefaultValues`。
4. `inject_fields_defaults.py`：从 `dump.cs` 恢复非枚举字段默认值。
5. `patch_typedef_layout.py`：给非枚举值类型补 `SequentialLayout` 与默认 `PackingSize` / `ClassSize`，修复栈上结构体布局。
6. `restore_vtable_and_slots.py`：把原始 metadata 的 vtable、interfaceOffsets、typeDef vtableStart/Count 与 method slot 按类型/方法对齐映射回合成 metadata。

> 中间 pickle 是运行时 dump 与解析阶段的产物，仓库不重复保存几十 MB 的中间表；如需从零重建，先运行 `recovery719/scripts` 及之前的 `rt_match.py` / `rt_resolve_all.py` 链路并生成这些输入。仓库内已保存最终合成 metadata，可直接用于 Cpp2IL 反编译。

## 3. `.data` 与字符串字面量解密方法

核心结论：

- 719 的 `.data` 段不是随机密钥流，而是按任意字节边界切块的 **每块 4 字节周期 XOR 流**，相位按绝对文件偏移 mod 4 对齐；
- 先解出 53MB `.data` 明文池 `data_seg_719_disk.bin`；
- 再从池中定位 stringLiteral 表与数据段：`stringLiteral` 在文件偏移 `0x838288`，49,963 条 / 399,704 B；`stringLiteralData` 在 `0x899be0`，2,141,672 B；
- key 通过统计模型和结构约束联立求解，脚本在 `recovery719/scripts/literals/`：
  - `unigram_keys.py`：按页估计 4 字节 key 初值；
  - `string_regions.py` / `bigram_refine.py` / `segment_strings.py` / `refine_pool_segments.py`：划分连续明文区域并细化页边界；
  - `lit_recover_keys.py` / `lit_viterbi.py` / `solve_strlit_keys.py`：结合字节频率、bigram、表项自洽约束恢复字面量表 key；
  - 最终写出 `strlit_719_dec.bin`（391KB 级）与 `literal_719_dec.bin`（2.1MB 级），再由 `inject_literals_719.py` 注入 metadata。

> 这些脚本按 `/home/user/work` 路径书写，复现前需改输入/输出路径。

## 4. Cpp2IL 补丁与构建

补丁：`recovery719/patches/cpp2il_local_changes.patch`

- 目标基线：Cpp2IL commit `e57e5d5`（`Bump NUnit.Analyzers from 4.14.0 to 4.15.0 (#617)`）
- 当前补丁规模：39 个文件，3,246 insertions / 238 deletions
- 已做 `git apply --check` 验证（在干净基线 worktree 上可应用）
- 关键新增/修改的恢复 pass：
  - `ArrayRecovery.cs` / `ArrayStoreRecovery.cs`：数组访问恢复、结构体数组元素子字段物化（`arrayElement.x/y/z/w`）、byte-offset induction 与 logical index 配对、biased index 修正、ArrayRecovery↔ResolveTypesAndFields 固定点；
  - `NewArmV8InstructionSet.cs`：PC-relative / ADRP literal 浮点常量加载折叠；ARM64 lifter 修补；
  - `InterfaceDispatchRecovery.cs`：合并尾调用的多接口分派恢复；
  - `InlinedConstructorRecovery.cs` / `InlinedListAddRecovery.cs` / `StructCopyCleanup.cs` / `StructCopyPropagation.cs` / `UInt32MaskCleanup.cs` 等：内联构造、List.Add、结构体 SIMD 尾拷贝、冗余 `& 0xFFFFFFFF` 清理；
  - `MetadataResolver.cs`、`LocalVariables.cs`、`GenericInstanceFieldLayout.cs`、`MethodAnalysisContext.cs` 等：共享泛型方法延迟解析、结构体字段化、类型传播与固定点。
- 构建与运行：

```bash
cd Cpp2IL_SOURCE
git apply /path/to/recovery719/patches/cpp2il_local_changes.patch
DOTNET_ROOT=/home/user/.dotnet PATH=/home/user/.dotnet:$PATH \
  dotnet build Cpp2IL/Cpp2IL.csproj -c Release --nologo -v q

DOTNET_ROOT=/home/user/.dotnet PATH=/home/user/.dotnet:$PATH \
  Cpp2IL --force-binary-path /path/to/libil2cpp.so \
         --force-metadata-path /path/to/uma719_global-metadata.dat \
         --force-unity-version 2022.3.40 \
         --output-as dll_il_recovery \
         --output-to test_outXX \
         --low-memory-mode
```

- 技能运行时切片：

```bash
DOTNET_ROOT=/home/user/.dotnet PATH=/home/user/.dotnet:$PATH \
DOTNET_gcServer=0 CPP2IL_FILL_THREADS=1 CPP2IL_MAX_METHOD_BYTES=8000 \
CPP2IL_ONLY_ASSEMBLIES=umamusume \
CPP2IL_START_INDEX=112450 CPP2IL_COUNT=800 \
tools/cpp2il_src/Cpp2IL/bin/Release/net10.0/Cpp2IL \
  --force-binary-path re/android719/lib/arm64-v8a/libil2cpp.so \
  --force-metadata-path uma719_global-metadata.dat \
  --force-unity-version 2022.3.40 \
  --output-as dll_il_recovery --output-to test_outXX --low-memory-mode
```

- 反编译：

```bash
DOTNET_ROOT=/home/user/.dotnet PATH=/home/user/.dotnet:$PATH \
  tools/csdecomp/bin/Release/net10.0/csdecomp \
  test_outXX/umamusume.dll src_rtXX sel_rt_skill.txt rtXX
```

## 5. Issue 驱动循环（实际工作方式）

1. 选定切片/方法索引（`uma_method_map.tsv`，208,096 个 umamusume 方法顺序索引）。
2. 跑 Cpp2IL 生成 DLL，再用 `csdecomp`（ILSpy）反编译到 `src_rtXX/umamusume.rtXX.cs`。
3. 统计 `NoteDecompilerIssue` 并按方法分类；单方法排查时用 `CPP2IL_DUMP_ISIL=<MethodName>` 输出 ISIL。
4. 在 Cpp2IL 中修根因（不要手工改 C# 输出），重新 build 并跑同一 slice，对比 issue 数和旧方法回归。
5. 当前基线：rt54 剩余 73 个 issue（64 个 `Unmanaged memory load` + 8 个 `Method not found @46C9C04` + 1 个 `Method not found @8E0AB4C`）。`Key.get_Rotation` / `GetRotation` 已清零，`SkillBase.SetupDetail`、`SkillTriggerCreatorSimulate` 解析链路已恢复。

## 6. 验收边界

- `NoteDecompilerIssue` 清零是必要但不充分条件：仍需人工检查 ILSpy 输出是否出现 `Unsafe.AsPointer(ref this)`、错误的 `System.Numerics.Quaternion` 数组类型、错误的空赋值等 artifact。
- 不得用签名桩、`NotImplementedException`、旧 `il2csharp` / `jp_decompiled.zip` 冒充当前方法体。
- 语句级核对优先使用 ISIL → C# 对照；有争议时再用 Ghidra / Frida / 运行时 dump 做 oracle。
- 完整复现需要原始 719 `libil2cpp.so`、`dump.cs` 与运行时 dump 中间表；仓库保存的合成 metadata 可直接作为 Cpp2IL 输入。