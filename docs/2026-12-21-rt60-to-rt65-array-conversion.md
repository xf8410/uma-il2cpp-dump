# 719 IL2CPP 方法体恢复：rt60 → rt65（15 → 2 issues）

存档时间：2026-12-21。输入与 rt60 相同：原始 719 `libil2cpp.so`（sha256 `e6ca38d1...f1c645b8`）+ 合成 metadata（`71186d41...31bbec`）。本轮只修改 Cpp2IL 分析/提升代码，未重建 metadata。

## 结果

- 技能运行时切片（`CPP2IL_START_INDEX=112450 CPP2IL_COUNT=800`）`NoteDecompilerIssue`：**15 → 2**。
- 新产物：`recovery719/out/umamusume.runtime_skill_slice.rt65.cs`（88,765 B）与 `umamusume.runtime_skill_slice.rt65.dll`（15,104,000 B）。
- 剩余 2 条：
  1. `CourseLaneAnim.GetPosition` 内 `Method not found @8E0AB4C`。原始 ARM64 目标函数按参数/返回值确认是 `System.Numerics.Vector3.Lerp(Vector3, Vector3, float)`；该地址不在当前 `MethodsByAddress` 中（调用点没有 MethodInfo 可回退），需要补直接调用地址→方法的映射（例如从原生签名或 codegen module 方法指针表核对 `System.Numerics.dll` 方法索引）。
  2. `CourseLaneAnim.Sample` 的 `[this @ X0 (Gallop.CourseLaneAnim)+30]`。`Sample` 用 `ldp q1,q0,[x0,#0x20]; ldr x8,[x0,#0x40]` 把 40 B 的 `Key`（5 个引用字段）拷到栈上；`ldp q` 的 16 B SIMD 块不是单个字段，当前结构体复制清理有意未展开，后续需把这一对 16 B 拷贝识别成 `Key` 值类型临时量。

## 修复明细

### 1. 字段加载的精确类型不再被 phi 猜测污染
- 文件：`Cpp2IL.Core/Analysis/LocalVariables.cs`
- `PropagateMove` 遇到 `Move local, FieldReference`（或字段写回）时改为 `SetTypeExact`，而不是 `SetTypeIfUnknown`。
- 根因：`SkillEffectPool.CreateDrawInMaskMaterials` 的循环里物理寄存器 X23 复用了此前 `typeof(List<SetParamMaterial>)` 的 SSA 值，phi 先把这个 `Il2CppClass<List<...>>` 类型反向灌给 `_drawInMaskMaterialList` 的加载结果；字段加载真正的 `List<SetParamMaterial>` 类型反而因“已有类型”不生效。修复后 `[items+1C/+10/+18]` 正确落到 `List<T>` 的 `_version/_items/_size`，内联 `List.Add` 被 `InlinedListAddRecovery` 还原为 `drawInMaskMaterialList2.Add(...)`。

### 2. 数组恢复支持合并后的临时寄存器与负仿射下标
- 文件：`Cpp2IL.Core/Analysis/ArrayRecovery.cs`
- `EvaluateArrayLinear` 解析局部定义时，优先在当前块内从当前指令向前找最近一次定义，解决 CopyCoalescer 把多个不同 SSA 临时量（如 `SHIFTED` 元素移位）合并到同一局部后 `definitions[local] == null` 导致无法折叠的问题。
- 对于 `arr[len - 1]` 这类负偏移仿射地址（`len*4 - 4 + 0x20`），按欧几里得除法拆成 `constantIndex = -1, innerOffset = 0`，在访问前插入 `Subtract arrayIndex, index, 1`（或 `Add`）并把下标替换成调整后的临时量。
- 结果：`CreateDrawInMaskMaterials` 的 `componentsInChildren[num3]` 与 `drawInMaskMaterialList2.Add(item)` 恢复；`SkillEffectPool.FindInfo` 的 `instanceArray[index]` 与字段 `+0x18` 恢复。

### 3. 原始标量值不再被误当作字段基址
- 文件：`Cpp2IL.Core/Analysis/LocalVariables.cs`
  - `PropagateIntegerResult` 对 `Add` 遇到引用/数组类型操作数时不再把结果推断为 `System.Int32`（数组 + 下标的地址计算不是整数）。
- 文件：`Cpp2IL.Core/Analysis/MetadataResolver.cs`
  - `ResolveFieldOffsets` 对 `System.Boolean/Byte/.../Double` 等原始标量局部不解析实例字段（避免 `[v69]` 这种指针解引用被解析成合成的 `System.Int32.m_value`，从而把数组地址留给 ArrayRecovery 处理）。
- 结果：`FindInfo` 中由 `EffectInfo[] + index<<3 + 0x20` 构成的元素访问恢复为数组索引，而不是 `Int32.m_value` + 负偏移。

### 4. ARM64 浮点↔整数转换保留为显式指令
- 文件：`Cpp2IL.Core/ISIL/OpCode.cs`、`Cpp2IL.Core/ISIL/Instruction.cs`、`Cpp2IL.Core/InstructionSets/NewArmV8InstructionSet.cs`、`Cpp2IL.Core/Analysis/LocalVariables.cs`、`Cpp2IL.Core/IlGenerator.cs`
- 新增 `OpCode.ConvertToInt` / `OpCode.ConvertToFloat`（operands: `dest, source, widthBytes`），并在 `Instruction.Destination` 与 `Instruction.Sources` 中登记，避免常量/copy 清理把转换目标当成普通局部错误替换。
- ARM64 lifter 不再把 `FCVTZS/FCVTZU/FCVT*/SCVTF/UCVTF/FCVT` 一律压成 `Move`；按目标寄存器 W/X/S/D 记录宽度。类型传播把 `ConvertToInt` 目标定为 `Int32/Int64`，`ConvertToFloat` 目标定为 `Single/Double`；IL 生成 `conv.i4/conv.i8/conv.r4/conv.r8`。
- 结果：`GetPosition`/`GetRotation` 开头的 `fcvtzs w?, s?` 还原为 `int num = (int)frame`，后面 `frame != +Infinity ? num : int.MinValue` 的循环边界/数组下标重新是 `Int32`，不会再产生 `System.Single` 下标或 F4/I4 混用下标；`GetRotation` 的 `ConvertToFloat` 目标不再被常量折叠成 `2139095040`。

## 验证

```bash
# 单方法：GetPosition
CPP2IL_START_INDEX=112733 CPP2IL_COUNT=1 ... --output-as dll_il_recovery --output-to dbg_pos3 --low-memory-mode
# 800 方法技能切片
CPP2IL_START_INDEX=112450 CPP2IL_COUNT=800 ... --output-to test_out65 --low-memory-mode
csdecomp test_out65/umamusume.dll src_rt65 sel_rt_skill.txt rt65
grep -n 'Cpp2ILHelpers.NoteDecompilerIssue("' src_rt65/umamusume.rt65.cs
```

当前 rt65 仍有以下**未计入 NoteDecompilerIssue 的 IL 质量警告**，需后续继续处理：
- `GetPosition` / `GetRotation` 的 `fcmp` 与 `+Infinity` 比较仍被提升为 `frame != 2.139095E+09f`（位模式常量未转成 `float.PositiveInfinity`）。
- `GetPosition` 的 `System.Numerics.Vector3` 隐藏返回缓冲区仍是 `nint` 地址 + `typeof(RaceUtilMath)` 默认分支，不是干净的 `new Vector3(...)` 直接返回。
- `GetRotation` 中 `Key.GetRotation` 调用与 `System.Numerics.Quaternion.Lerp` 参数仍混有 `UnityEngine.Quaternion` 与 `System.Numerics.Quaternion` 类型显示。
