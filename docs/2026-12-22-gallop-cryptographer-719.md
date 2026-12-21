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
