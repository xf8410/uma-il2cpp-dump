# 2026-12-21 IL2CPP 技能反推进展（第二轮）

## 核心修复（均已落地 Cpp2IL 源码并 Release 构建通过）

1. `Instruction.IsConstantValue` 修正：`FieldReference` 不再被误判为常量，`Destination` 为空的问题解决，恢复 `SkillTriggerBuildInfo..ctor` 的 `op = context.Op; valueRh = context.ValueRh`、`Parse2Context` 的 `retContext = default`。
2. `StructCopyCleanup` + `StructCopyPropagation`：清除 ARM64 24B 结构体 SIMD 尾部拷贝，并合并 `enumerator2 = enumerator` 冗余副本；建表方法现为单一 `Enumerator<SkillTriggerTag> enumerator`。
3. `InlinedListAddRecovery` 增强：List<T>.Add 内联区识别；同时修复 `DeadCodeEliminator` 与 `SsaSimplifier` 过早删除 `methodof(List<T>.Add)` 令牌导致大方法（如 `SkillBase.SetupDetail`）无法恢复 `list.Add(...)` 的问题。
4. `InjectedCheckRemover` 支持 Throw 跳板/不可达尾指令/多层 Not，清除注入 NRE/IndexOutOfRange 分支。
5. `UInt32MaskCleanup`：删除 32 位 int 上的 `& 0xFFFFFFFF` 截断，消除循环计数 `(int)(num & 0xFFFFFFFFL)` 残留。
6. metadata 注入：`inject_enum_defaults.py` / `inject_fields_defaults.py`（61,911 条字段默认值/枚举常量）与 `patch_typedef_layout.py`（3002 个非枚举值类型恢复 `SequentialLayout`、默认 PackingSize/ClassSize；`TriggerContext` 输出为普通 struct）。
7. `CPP2IL_INDEX_MAP` 可导出 umamusume 程序集 208,096 个方法体顺序索引，供按方法切片定位（`CPP2IL_START_INDEX=112450` 命中 `Gallop.SkillBase` 等运行时技能类）。

## 本轮产物

- `recovery719/out/umamusume.skill_slice.t45.cs`：核心技能触发表/解析/建表切片（`SkillTriggerCreatorSimulate` 中 `Parse2Context`、`Str2Operator`、`CreateTriggerTagList` 三个重载、`ForKeywordSet`、`ForKeyword`、`SkillTriggerBuildInfo..ctor`、`SkillTriggerNull`、枚举与常量）干净可读。
- `recovery719/out/umamusume.standalone_simulator.t45.cs`：`StandaloneSimulator` 命名空间 297 个类型、1,054 个方法（约 390KB），含所有 `SkillTrigger*` 条件类、`SkillTriggerCreatorSimulate`、`SkillDetail`、`RacePhaseCalculator`、`RaceUtil` 等。
- `recovery719/out/umamusume.runtime_skill_slice.rt45.cs`：`Gallop.SkillBase / SkillManager / SkillManagerReplay / SkillEffect / SkillEffectPlayer / SkillEffectPool / SkillSEPlayer` 等运行时技能类（约 307KB），`SkillBase` 与 `SkillManager` 方法体已恢复，`SetupDetail` 的 List.Add 已折叠。
- `recovery719/patches/cpp2il_local_changes.patch`：本轮全部 Cpp2IL 源码修改（29 个既有文件 + 5 个新增分析 pass）。
- `recovery719/artifacts/uma719_global-metadata.dat`：含 49,963 条 stringLiteral、2,141,672B stringLiteralData、61,911 条默认值、类型布局修复的最新合成 metadata。

## 已知未完成 / 下一步

- `Gallop.SkillBase.SetupDetail` 仍存在接口类型转换的元数据使用未解析：`if (skillDetail is ISkillDetail)` 一类的类型判定被降为 `Il2CppClass<ISkillDetail>+0x12E/+0xB0` 原始内存读取（252 处 NoteDecompilerIssue），导致后续分支未还原为接口调用。下一步需要解析 metadata usage 的 `Il2CppType` 运行时判定（`il2cpp_codegen_is_assignable_from` / class hierarchy）模式。
- `runtime_skill_slice` 其余 4 处内联 `AddWithResize` 未识别；StandaloneSimulator 中部分数组/静态字段访问仍有 `Unmanaged memory load`。
- 99 个程序集全量方法体尚未生成；当前按 umamusume 方法索引切片验证。
- `BuildStub` 的默认布局修复是直接 patch 合成 metadata 的 typeDef flags/bitfield；重建 metadata 后需按顺序重跑字面量、枚举/字段默认值、类型布局注入脚本。

> 后续（2026-12-21 第三轮）：`SkillBase.SetupDetail` 的内联接口分派模式已恢复，252 处 NoteDecompilerIssue 清零，详见 `docs/2026-12-21-interface-dispatch-recovery.md`。
