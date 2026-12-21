# 2026-12-22：719 样本 Gallop.Cryptographer 方法体初步恢复

对 `uma_method_map.tsv` 中 `Gallop.Cryptographer`（方法索引 172438–172446）单独跑 10 方法切片：`successfully decompiled (10 / 10)`；把 32,572 个类型全部反编译后截出 `Cryptographer` 类，见 `recovery719/out/umamusume.cryptographer719.partial.cs`。

## 已能确认的算法骨架

- `MakeMd5(input)`：`MD5(input + "r!I@mt8e5i=")`，UTF-8，输出小写 hex（输出片段里 `MD5CryptoServiceProvider` 与 `ComputeHash` 可读，`m_value` 为指针栈字段化残留）。
- `ComputeHash(data)`：`SHA1CryptoServiceProvider` + UTF-8，输出小写 hex。
- `GenerateKeyString()`：循环 32 次取 `cRandom.Next(0, 65535)`，按 hex 拼接；转 ASCII 字节后 `Convert.ToBase64String`，取前 32 字符。
- `GenerateIvString()`：循环 32 次调用 `Random()`（类内静态方法）拼字符串，长度上限 32；该函数内部依赖 IL2CPP `System.Random` 运行时的未托管字段/间接跳转，当前方法体未完全恢复。
- `Encode(string)` / `Decode(string)`：自定义十六进制 nibble 混淆。`Encode` 对每个字符输出 4 个随机 hex 半字节 + `(char)(value+10)`，末尾拼 `GenerateIvString()`；`Decode` 取前 4 字符 hex 为目标长度，再每 4 字符取第 4 个字符减 10 还原。
- `Random()` 与多个 `string.Format`/插值辅助调用仍有 `Unmanaged memory load` 与 `Method not found @46E5B74`（该地址是 IL2CPP 运行时 thunk：`b 0x46D7220`，负责托管对象分配/初始化），以及 `m_value`/`char*` 栈字段化残留。

## 结论与边界

- 这是 719 `libil2cpp.so` 的真实方法体反推片段，不是完整可编译源文件；`Encode/Decode/MakeMd5/ComputeHash` 的结构可读，但 `Random()`、字符串插值辅助调用仍需继续修 Cpp2IL 的运行时 thunk/栈结构体恢复。
- 网络协议层（AES-256-CBC + msgpack）的会话 key/iv 由客户端 `GenerateKeyString/GenerateIvString` 生成并用 `Gallop.Cryptographer` 的 Encode/Decode 包装；不要把该片段直接当作已验证的收包格式实现。

## 追加：运行时 boxing thunk 恢复

`Cryptographer.GenerateIvString/GenerateKeyString/Encode` 中反复出现的 `Method not found @46E5B74` 已定位为 IL2CPP 运行时 boxing thunk（`0x46E5B74: b 0x46D7220`，调用形态 `Call result, typeof(T), &value`），但该地址没有出现在 `KeyFunctionAddresses` 导出映射里。已在 `NativeMethodAliasRecovery` 增加 `CPP2IL_KEY_FUNCTION_ALIASES` 与内置映射 `0x46E5B74 -> il2cpp_value_box`，`MetadataResolver.ResolveCalls` 在解析 key function 前先做 thunk 别名转换；复用 `KeyFunctionRecovery.RewriteBox` 后：

- `GenerateIvString` 里的 `int num3 = Random(); object arg = num2; string text2 = $"{arg}";` 已恢复为显式装箱（不再是 `object arg = default` + `Method not found`）。
- `GenerateKeyString` / `Encode` 中的 `$"{arg:x}"` / `$"{arg:x4}"` / `$"{arg,1:x}"` 的全部 boxing 调用均已恢复，`Cryptographer` 片段不再有 `Method not found @46E5B74`。
- `Cryptographer.Random()` 仍有 `System.Random` 未托管内存加载/间接跳转，`Decode` 的 `char` 栈字段化仍有 1 处 `Unmanaged memory load`，以及 `m_value` 自赋值残留；`Encode/Decode/MakeMd5/ComputeHash/GenerateKeyString` 已可读。
- 800 方法技能切片回归：`768 / 773` 成功，`NoteDecompilerIssue = 0`，与 rt66 源码逐字节一致；5 个既有固定点跳过方法不变。

## 追加：Random() 尾调用恢复与 Char 栈槽/标量 m_value 清理

- `Cryptographer.Random()` 的 `System.Random.Next(1, 9)` 是虚表槽 `IndirectJump` 尾调用；`MetadataResolver.ResolveVirtualCalls` 已扩展处理 `IndirectJump`（尾调用时重建 `virtualTailCallResult` 并追加 `Return`），`Random()` 现输出 `Random random = cRandom; return random.Next(1, 9);`（无 `IndirectCall/IndirectJump` 残留）。
- `Encode/Decode` 的 `char` 栈槽被 `RecoverStackStructFields` 误按 `Int32.m_value` 处理：新增规则在 `RecoverStackStructFields` 中识别“地址传入值类型实例方法 `this` 的栈槽”（当前针对 `System.Char`，如 `Char.ToString(ref char)`），将同栈槽所有 SSA 版本统一为 `System.Char`。
- `LocalVariables.FoldPrimitiveValueFields` 在 `CopyCoalescer + StructCopyPropagation` 之后运行：把标量栈槽上 offset 0 的 `int/float/char.m_value` 字段读写折叠回该本地变量本身，并删除 `Move x, x` 自拷贝；`Cryptographer` 片段 `m_value` 残留从多处降到 0，`Encode` 恢复为 `char c2 = (char)(num6 + 10); c = c2; string text3 = c.ToString();`。
- 最新切片：`CPP2IL_START_INDEX=172438 CPP2IL_COUNT=10`，`successfully decompiled (10 / 10)`；`Decode` 仍保留 1 处 `Unmanaged memory load: [v266 @ X8_v14 (Il2CppClass<System.Char>)+E0]`，其余 `Random/GenerateIvString/GenerateKeyString/Encode` 无 `NoteDecompilerIssue`，片段内已无 `Method not found @46E5B74`、`m_value` 或 `char*` 栈字段化残留。
- 最新 `recovery719/out/umamusume.cryptographer719.partial.cs` 已更新为本轮输出（6,149 B，284 行）。
