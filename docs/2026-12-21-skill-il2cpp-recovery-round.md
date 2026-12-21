# 2026-12-21 技能相关 IL2CPP 反推进展

本轮继续使用官方 719 `libil2cpp.so` + 合成 `global-metadata.dat`，以 Cpp2IL `dll_il_recovery` + csdecomp(ILSpy) 还原技能触发解析相关方法。

## 已修复的 Cpp2IL 根因（完整 diff 见 `recovery719/patches/cpp2il_local_changes.patch`）
1. `SsaSimplifier` 不再对 address-taken 结构体局部变量做 copy propagation，修复 `List<T>.Enumerator` 栈上结构体内存与临时返回缓冲被合并后 `_current` 错位。
2. `IlGenerator` 访问值类型局部字段改用 `ldloca`；值类型零初始化使用 `ldloca + initobj`；避免把结构体方法调用作用到副本。
3. `Simplifier` 禁止传播 address-taken 局部变量与 `FieldReference/MemoryOperand/ArrayAccess/ArrayLength/AddressOf` 快照，修复 `List.Add` 内联快路径索引/列表容量被重读问题。
4. `ArrayRecovery` 支持 `FieldReference` 作为数组索引快照、正确计算 `Int32Enum`/枚举元素大小、在恢复 ArrayLength/ArrayAccess 后回填目的局部类型。
5. `LocalVariables` 支持 Immediate/ArrayLength/ArrayAccess 类型推断，并按同一栈槽统一 SSA 版本类型，修复 `Enumerator<SkillTriggerTag>` 与 `int` 混用。
6. `MetadataResolver` 对共享泛型方法调用延迟到 hidden MethodInfo* 精确解析，正确得到 `List<SkillTriggerTag>` / `Enumerator<SkillTriggerTag>`；noreturn throw helper 不再错误转换为构造异常返回对象。
7. `GenericInstanceFieldLayout`、`MethodAnalysisContext` 配合完成栈结构体字段化与 ArrayRecovery 后类型传播。

## 切片验证结果（umamusume，START_INDEX=48 COUNT=1400）
- `CreateTriggerTagList(int)`：C# 语义正确，读取 `SkillData.Precondition1/Condition1/...Precondition3/Condition3`，六路 `CreateTriggerTagList` 后连续 `Enumerable.Union`，最后 `ToList`；异常/空数据分支返回空 `List<SkillTriggerTag>`。
- `CreateTriggerTagList(string)` 与 `CreateTriggerTagListForKeywordSet(string)`：恢复 `Split('@'/'&') -> CreateTriggerTagListForKeyword(Set) -> foreach -> Contains -> List.Add 内联快路径(items[size]=tag / AddWithResize) -> Dispose` 的完整控制流，类型为 `SkillTriggerTag`，可编译。
- 产物：`recovery719/out/umamusume.skill_slice.t22.cs`，合成 metadata：`recovery719/artifacts/uma719_global-metadata.dat`。

## 仍待解决
- `CreateTriggerTagListForKeyword`：`SkillTriggerBase` 静态字段（Class 0xB8 static_fields + 偏移）与 `Dictionary<string, TriggerCreateFunc>`、`TriggerCreateFunc.FuncGetTagList` 委托 `invoke_impl` 间接调用尚未恢复，C# 仍有 `Unmanaged memory load`/`Indirect call` 占位。
- `Parse2Context`/`Str2Operator`：`[LIT:...]` 字符串字面量缺失（合成 metadata 无 stringLiteral/stringLiteralData；旧 metadata 索引不匹配，运行时 `data_seg_20261208.bin` 本地缺失）。
- 全量 99 程序集 DLL/C# 尚未生成。

## 第二轮：静态触发表与委托调用恢复（t25）

继续在同一切片上补齐 `CreateTriggerTagListForKeyword`：

1. **静态字段合成回退**：strip metadata 省略 `SkillTriggerBase` 的静态字段时，`Il2CppClass + 0xB8 -> static_fields` 之后的偏移访问不再退化为 `Unmanaged memory load`；按目的局部类型生成合成静态 `FieldReference`，`ContextToFieldDescriptor` 同步支持无 `FieldDefinition` 的 MemberReference 回退。
2. **泛型委托识别**：`IsDelegate` 沿泛型实例/基类型链识别 `System.Func`/`System.Action`，不再只依赖 `MulticastDelegate` 基类型。
3. **委托 Invoke 合成**：当泛型委托类型本身没有 `Invoke` 方法元数据时，按 `Func<arg...,result>` / `Action<arg...>` 合成 `Invoke` 方法描述；`ContextToMethodDescriptor` 支持无 `MethodDefinition` 的 MemberReference 回退。
4. **清理临时调试输出**：移除 `LocalVariables` 的 OmoteLog 分支调试和 `MetadataResolver` 的 hidden return buffer 调试日志。

当前 t25 目标方法已恢复为：

```csharp
private static List<SkillTriggerTag> CreateTriggerTagListForKeyword(string text)
{
    if (Parse2Context(text, out var _))
    {
        Dictionary<string, TriggerCreateFunc> static_ = global::SkillTriggerBase.static_8;
        if (static_.TryGetValue(null, out var value))
        {
            SkillTriggerBuildInfo skillTriggerBuildInfo = (SkillTriggerBuildInfo)new object();
            skillTriggerBuildInfo.op = (SkillTriggerOperator)0;
            Func<SkillTriggerBuildInfo, List<SkillTriggerTag>> funcGetTagList = value.FuncGetTagList;
            return funcGetTagList(skillTriggerBuildInfo);
        }
    }
    return new List<SkillTriggerTag>();
}
```

该方法内已无 `Unmanaged memory load` / `Indirect call` 占位；剩余打磨点是 `TryGetValue` 键、`SkillTriggerBuildInfo` 构造分配和 `op` 字段取值。

## 第三轮：TriggerContext 栈结构体字段、构造器与字典键（t30）

1. **值类型枚举大小回退**：strip metadata 缺少枚举底层字段时，`GenericInstanceFieldLayout.GetSizeAndAlignment` 回退到 `EnumUnderlyingType` 或 int32（4/4），使包含枚举字段的 `TriggerContext` 能算出 16 字节布局并触发栈结构体字段恢复。
2. **非泛型栈结构体字段恢复**：`RecoverStackStructFields` 不再只支持 `GenericInstanceTypeAnalysisContext`，支持普通值类型；允许 address-taken 栈槽（unversioned base）的 SSA 版本别名映射到结构体首字段，并把 `stack_-28` 等子槽映射到 `TriggerContext.Op`。
3. **默认构造器合成**：IL2CPP 把派生类默认构造内联为 `Object..ctor` 时，`IlGenerator` 的 `Newobj` 融合改为发射分配类型自身的 `.ctor` MemberReference，不再把 `SkillTriggerBuildInfo` 退化成 `new object()` 强转。
4. **关键字与操作符恢复**：`Parse2Context(text, out retContext)` 现在传入真实 `retContext`；`TryGetValue` 的键为 `retContext.Keyword`；`new SkillTriggerBuildInfo()` 后赋 `op = retContext.Op`，再调用 `value.FuncGetTagList(buildInfo)`。

t30 目标方法：

```csharp
private static List<SkillTriggerTag> CreateTriggerTagListForKeyword(string text)
{
    TriggerContext retContext = default;
    retContext.Keyword = null;
    retContext.Op = (SkillTriggerOperator)0;
    if (Parse2Context(text, out retContext))
    {
        Dictionary<string, TriggerCreateFunc> static_ = global::SkillTriggerBase.static_8;
        string keyword = retContext.Keyword;
        if (static_.TryGetValue(keyword, out var value))
        {
            SkillTriggerOperator op = retContext.Op;
            SkillTriggerBuildInfo skillTriggerBuildInfo = new SkillTriggerBuildInfo();
            skillTriggerBuildInfo.op = op;
            Func<SkillTriggerBuildInfo, List<SkillTriggerTag>> funcGetTagList = value.FuncGetTagList;
            return funcGetTagList(skillTriggerBuildInfo);
        }
    }
    return new List<SkillTriggerTag>();
}
```

剩余：`SkillTriggerBuildInfo.valueRh` 未赋值（原 ARM64 `str x20,[x19,#0x10]` 是 op+valueRh 的 8 字节整体复制，目前字段化后只恢复 `op`）；`Parse2Context` 内部 `retContext.Keyword/Op/ValueRh` 的写入仍因 `ref TriggerContext` 指针强制转换丢失，以及字面量 `[LIT:...]` 缺失。
