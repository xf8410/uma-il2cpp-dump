# 2026-12-21 恢复内联接口分派（GetInterfaceInvokeData / ISkillDetail）

## 结果

`Gallop.SkillBase.SetupDetail` 中由 IL2CPP 内联的 `GetInterfaceInvokeData` 全部恢复为 `ISkillDetail` 接口方法调用：

- 该方法的 `NoteDecompilerIssue` 从 **252 处降为 0**，非注释代码从 1835 行降为 130 行。
- 共恢复 **42 处**接口调用：`set_IsDebuff / get_IsDebuff`、`set_Category / get_Category`、`set_IconCategory`、`set_SkillEffectName`、`set_ActivateEffectName`、`set_MainCueName`、`set_ActivateCueName`（对应 3 个技能详情分支）。
- 其余 200 处 `NoteDecompilerIssue` 位于运行时技能切片中的其他方法，不属于这一模式。

## 根因与修复（Cpp2IL 源码）

1. **ARM64 扩展+移位寄存器的 lifting 缺失**：`add x8, x8, w9, sxtw #4` 由 Disarm 解码为 `FinalOpExtendType=SXTW`、`FinalOpShiftType=NONE`、`Op3Imm=4`。`NewArmV8InstructionSet` 只检查 `FinalOpShiftType`，把 `<<4` 丢掉，导致算出的 vtable 地址缺少 `*16`。现对 `FinalOpExtendType != NONE && Op3Imm > 0` 生成 `ShiftLeft`。
2. **慢路径实参形态与类型包装**：常量传播后 `Call helper, dest, obj, typeof(ISkillDetail), 13, ...` 直接携带 `typeof` 和立即数槽号，不再是局部变量。`ResolveTypeOperand`/`ResolveImmediateOperand` 支持两种形态；同时 `typeof(I)` 为 `RuntimeClassTypeAnalysisContext`（`Il2CppClass*` 包装），递归解包到 `RepresentedType` 后再做 `IsInterface` 与接口槽解析。
3. **vtable 地址表达式重新结合**：2022.3 ARM64 生成 `(klass + ((offset + slot) << 4)) + 0x138`，旧匹配器只认 `klass + (shifted + 0x138)`。`MatchVTableEntryChain` 改为按 Add/ShiftLeft/Move 树遍历，允许两种结合顺序，并仍要求对象→klass 加载、vtable 偏移 0x138、`<<4`、slot 加法与 `[interfaceOffsets]` 内存加载。
4. **合成 metadata 方法 slot 为 0**：从 dump 重建 metadata 时所有 methodDef.slot 写成了 0，`ResolveInterfaceSlot` 查不到方法。增加安全回退：仅当接口的全部方法 slot 均为 0 且 slot 在方法数范围内时，按接口声明顺序取第 slot 个方法（`ISkillDetail` 的 18 个方法与 slot 0..17 一致）。后续可从原始 metadata 回填真实 slot。
5. **多接口调用的 SSA 死 phi 链**：SetupDetail 连续调用多次接口，上一次调用 VirtualInvokeData.methodInfo 寄存器会流经 SSA phi 进入下一次调用的冗余原始参数槽。现在 `InterfaceDispatchRecovery.Run` 分两阶段：先重写方法内全部分派（`RemapRawArguments` 丢弃冗余参数），再 `PruneDeadPhiChains` 迭代清理零使用 phi，最后尝试切除查表区域并做 DCE。

## 产物

- `recovery719/out/umamusume.runtime_skill_slice.rt46.cs`：`SkillBase.SetupDetail` 完整干净版本（147KB，含 SkillBase/SkillManager/SkillEffect 等）。
- `recovery719/out/umamusume.skill_slice.t47.cs`、`recovery719/out/umamusume.standalone_simulator.t47.cs`：更新后的核心技能切片与 StandaloneSimulator 全量输出。
- `recovery719/patches/cpp2il_local_changes.patch`：包含本轮 `NewArmV8InstructionSet.cs` 与 `InterfaceDispatchRecovery.cs` 修复。

## 仍待处理

- ~~`SetupDetail` 中 `ProcessDetail1/2/3` 传入的编译器生成 lambda（`<>c.<SetupDetail>b__16_0..2`）方法体位于嵌套闭包类型、当前切片未包含其方法体，反编译输出为空 lambda。~~ 后续已通过原始 SO 反汇编确认这三个 lambda 原生就是 `ret` 空函数，不是缺失方法体。
- 回填原始 metadata 的 methodDef.slot 可移除接口槽回退逻辑并提高其他虚调用解析准确度。
