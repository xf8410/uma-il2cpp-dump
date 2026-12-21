# 网络资料整理：IL2CPP 工具与路线

以下为编写技能时检索到的公开资料要点，按“先用什么、失败怎么退”组织。

## 标准工具链

- Il2CppDumper / Il2CppInspector 负责把 `libil2cpp.so` 与 `global-metadata.dat` 结合，导出 `dump.cs`、`DummyDll/`、`script.json`、`stringliteral.json`、IDA/Ghidra 脚本；DummyDll 只有类型/签名，不含真实方法体。
- 参考：https://gitee.com/bobu/Il2CppDumper ，https://trilwu.github.io/secskills/skills/reversing-unity-il2cpp.html
- Il2CppInspector 在 Dumper 失败时可作为替代，支持不同 Unity 版本范围并生成头文件/脚本。

## 加密或保护样本

- `global-metadata.dat` 魔数不对、均匀高熵、Dumper 报 protected：优先动态 dump 让程序自己解密，常见工具：
  - Zygisk-Il2CppDumper（Magisk 模块，绕过 metadata 加密）：https://github.com/Perfare/Zygisk-Il2CppDumper
  - PADumper + SoFixer 从 `/proc/<pid>/mem` dump so/metadata：https://24kblog.top/posts/557806528/
  - Frida 脚本读取 `Process.getModuleByName("libil2cpp.so")` 模块内存；注意端口/进程名反调试：https://oacia.dev/sec-2023/
  - frida-il2cpp-bridge 运行时不依赖 metadata 文件进行 dump/trace：https://www.npmjs.com/package/frida-il2cpp-bridge
- dump 后仍需修复 ELF/校验 SHA-256；Il2CppDumper 遇到版本误判时显式指定版本。

## 方法体与 ABI

- Unity 官方 IL2CPP 生成代码说明（C++ 是自由函数，实例方法首个参数是 `this` 指针）：https://blog.unity.com/technology/il2cpp-internals-a-tour-of-generated-code
- Android arm64-v8a ABI 为 AArch64；Android 18 号寄存器保留给 ShadowCallStack：https://developer.android.com/ndk/guides/abis
- 方法体恢复优先 Cpp2IL `dll_il_recovery` + csdecomp；ARM64 HFA/struct 返回、栈拷贝、隐藏返回缓冲区需要结合反汇编验证，不能只看 metadata 签名。

## 使用边界

- 不把社区主数据快照标注为客户端同版数据；不伪造方法体；不把 `NotImplementedException`/签名桩当作恢复结果。
- 需要版本身份、样本标签、客户端 versionCode、资源版本分别记录，未知就写未知。
