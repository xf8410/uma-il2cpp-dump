---
name: il2cpp-reverse-recovery
display_name: "IL2CPP 还原解密"
description: "Unity IL2CPP 样本的运行时解密、元数据/符号恢复、Cpp2IL 方法体反编译与 ARM64 伪影修复。用于处理 APK/IPA 中的 libil2cpp.so、global-metadata.dat、UnityFramework，或出现 metadata 加密/魔数不对、Il2CppDumper 报版本或保护错误、Cpp2IL 反编译失败、ARM64 struct/HFA(Vector3/Quaternion) 返回与参数错误、Type and field resolution not settling、切片 issue 统计、recovery719/赛马娘 719 客户端方法体恢复等任务。"
---

# IL2CPP 还原解密

先固定样本身份，再决定路线：**静态符号恢复 → 动态内存 dump（被保护时）→ Cpp2IL 方法体恢复与 ARM64 修复 → 单方法/切片回归**。不要跳过身份记录，也不要拿另一版本/社区快照冒充当前客户端。

## 1. 固定版本身份与输入校验

记录并落盘：

- 包名、平台/ABI、客户端 `versionName`、`versionCode`/build、split APK 名称。
- `libil2cpp.so` 与 `global-metadata.dat` 的路径、大小、SHA-256、提取时间；若为合成 metadata，标明“合成”和基线计数。
- Unity 版本、metadata 版本（可从 header/字符串或工具输出读）、样本标签与版本号的关系。
- 未知字段写“未知”。不要假设样本标签等于服务器版本、资源版本或主数据版本。

```bash
sha256sum libil2cpp.so global-metadata.dat
file libil2cpp.so
strings -n 8 libil2cpp.so | grep -m3 -E '20[0-9]{2}\.[0-9]+\.[0-9]+'
xxd -l 32 global-metadata.dat
```

## 2. 先跑标准静态工具

常规 IL2CPP 样本先提取 APK 内 `lib/<abi>/libil2cpp.so` 和 `assets/bin/Data/Managed/Metadata/global-metadata.dat`，用 **Il2CppDumper** 或 **Il2CppInspector** 生成 `dump.cs`、`DummyDll/`、`script.json`、`stringliteral.json`、IDA/Ghidra 脚本。遇到版本识别错误，显式指定 Il2Cpp 版本；遇到 `This file may be protected` / metadata header 非法 / 高熵，不要硬猜版本。

## 3. metadata 或 so 加密时的动态路线

静态工具拒绝或 header 魔数错误时，优先让游戏自身解密后从运行进程取：

1. **Zygisk-Il2CppDumper**（root/Magisk）：运行时 dump 解密后的 metadata/il2cpp 数据。
2. **PADumper / Frida / `/proc/<pid>/mem` 内存 dump**：定位模块基址与大小，dump 后再修复 ELF；注意反调试、Frida 端口/进程名检测。
3. **frida-il2cpp-bridge**：不依赖 metadata 文件，可运行时 dump 类型、方法、调用与 trace。

拿到 dump 后回到第 2 步，重新校验大小、magic 与 SHA-256；仍无法用时再考虑静态还原解密算法，成本通常更高。

## 4. 方法体恢复：Cpp2IL + csdecomp

标准 dumper 的 `DummyDll` 只有签名/字段，没有方法体。要还原真实方法体，使用 Cpp2IL（`dll_il_recovery` 或 IL 输出）+ csdecomp/ILSpy；不要用签名桩、`NotImplementedException`、旧 `il2csharp` 或来源不明的 `jp_decompiled.zip` 充当结果。

在 `xf8410/uma-il2cpp-dump` 仓库里可直接用已封装环境：

```bash
cd recovery719/workbench/local_env
bash setup_local.sh
source uma719_env/env.sh
bash recover.sh 112728 1 uncompress
python3 mech_clusters.py && python3 drive_mech.py
```

单方法/切片调用前确认 `CPP2IL_START_INDEX`、`CPP2IL_COUNT`、`CPP2IL_ONLY_ASSEMBLIES`、`CPP2IL_MAX_METHOD_BYTES` 与强制二进制/metadata 路径；反编译后统计 `NoteDecompilerIssue` 并人工检查关键方法语义，不只看 0 issue。

## 5. ARM64 Cpp2IL 常见根因与修复顺序

详细案例与修改点见 `references/arm64-cpp2il-pitfalls.md`。

1. **地址映射先验证**：手工读 ELF 指令必须用程序头算 `file_offset = vaddr - p_vaddr + p_offset`，不要套固定偏移；一个样本实测 `.text` 为 `vaddr - 0x4000`，但不同 LOAD 段差值不同。
2. **未登记函数地址**：`Method not found @ADDR` 先查 `MethodsByAddress` 邻近函数，再反汇编目标确认语义；像克隆的 `Vector3.Lerp` 可用别名表恢复，禁止凭地址猜名字。
3. **HFA 返回/参数**：`Vector3`/`Quaternion` 等 4 float 聚合体按 ARM64 HFA ABI 走 `S0..S3` / `V0..V3`；需要 HFA return recovery 与 argument recovery，且要在早期 DCE 之前保护组件寄存器 move。
4. **栈上结构体 zero-init**：栈槽先被 `0` 定成 `Int32`、后又作为 `AddressOf` 传给值类型构造器时，允许被寻址的值类型覆盖标量原始类型；phi 汇合优先非标量结构体类型；同一栈槽的 SSA 版本统一类型后再做字段化。
5. **嵌套字段宽度**：`memory.Width <= 16`（16B SIMD 块）可解析嵌套值类型字段，避免 `Unmanaged memory load`。
6. **签名类型等价**：若 metadata 把 `System.Numerics.Vector3/Quaternion` 方法的返回/参数指向 `UnityEngine.Vector3/Quaternion`，在应用初始化时按同名同布局归一化回声明类型，避免 `$hfa` 临时类型冲突。
7. **类型固定点不收敛**：用 `CPP2IL_TRACE_RESOLVE=1` 找反复 `SetTypeExact` 的局部变量，修来源（栈槽/phi/字段写），不要只提高循环上限。

## 6. 验收与交付

- 单方法：`GetPosition` 等能反编译且类型/调用语义正确；记录 issue 与剩余 artifact（如错误 `m_value`、重复字段写、`RaceUtilMath.static_10`）。
- 切片：800 方法技能切片统计 `grep -c NoteDecompilerIssue`，对比上一版 rt 产物。
- 落盘：源码改动、patch、tarball、`SHA256SUMS`、说明文档同步到仓库；清理临时 `CPP2IL_TRACE_*` 打印后再提交。
- 结论区分：metadata 签名、反编译方法体、手工反汇编证据、社区快照主数据，不混写。

## 参考文件

- `references/web-playbook.md`：网络资料整理（工具选择、加密样本动态 dump、官方 Unity IL2CPP 说明）。
- `references/arm64-cpp2il-pitfalls.md`：719 样本实操修复与命令。
