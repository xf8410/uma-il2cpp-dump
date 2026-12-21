# 719 样本 ARM64 Cpp2IL 恢复清单

样本：日服 `jp.co.cygames.umamusume` Android arm64-v8a，versionName 2.33.5，versionCode 719，build 1796361865；原始 `libil2cpp.so` sha256 `e6ca38d10a89c425650537db9bbda252c24bd57c488277f5935e11e45f1c645b8`。`master.mdb` 同版未定位，社区 JP 2026-07-03 快照不能标为 719 同版。

## 关键命令

```bash
cd /home/user/work/tools/cpp2il_src
DOTNET_ROOT=/home/user/.dotnet PATH=/home/user/.dotnet:$PATH \
  dotnet build Cpp2IL/Cpp2IL.csproj -c Release --nologo -v q

DOTNET_gcServer=0 CPP2IL_FILL_THREADS=1 CPP2IL_ONLY_ASSEMBLIES=umamusume \
CPP2IL_START_INDEX=112733 CPP2IL_COUNT=1 CPP2IL_MAX_METHOD_BYTES=8000 \
Cpp2IL/bin/Release/net10.0/Cpp2IL \
  --force-binary-path <libil2cpp.so> --force-metadata-path <metadata.dat> \
  --force-unity-version 2022.3.40 --output-as dll_il_recovery \
  --output-to /tmp/out --low-memory-mode

DOTNET_ROOT=/home/user/.dotnet PATH=/home/user/.dotnet:$PATH \
  tools/csdecomp/bin/Release/net10.0/csdecomp /tmp/out/umamusume.dll /tmp/src
```

## 已定位根因

1. **ELF 文件偏移**：PT_LOAD1 `off=0x42535dc, vaddr=0x42575dc`，`.text` 实测 `file_offset = vaddr - 0x4000`；其他 LOAD 段 Δ不同，手工反汇编必须按程序头算。
2. **HFA 返回/参数**：`CourseLaneAnim.Sample` 调 `GetPosition/GetRotation` 返回 `Vector3/Quaternion`，走 `V0..V3`；`HfaArgumentRecovery` 在早期 DCE 前把 SIMD 参数组装成 `$hfaN` 临时结构体；`HfaReturnRecovery` 处理返回组件。
3. **大值类型按值传参**：40B `Key` 经调用方栈拷贝/AddressOf 传递，`PropagateFromCallParameters` 把 addressed local 设为值类型，并把非 ByRef 大值类型的 AddressOf 折回值 local。
4. **栈结构体整块拷贝**：`CollapseWholeStructStackCopies` 识别 16B 前导块 + 尾部字段写，删除重复尾写并赋值地址槽。
5. **嵌套字段宽度**：`MetadataResolver` 嵌套值结构字段解析宽度由 `<=8` 放宽到 `<=16`，消除 `SkillSEPlayer.OnStop` 两处 `Unmanaged memory load`（800 切片 issue 3→1）。
6. **零初始化栈槽与值类型接收者冲突**：`stack_-60` 先被 `Move ...,0` 定成 `Int32`，后经 `AddressOf` 传给 `Vector3..ctor`。`SetTypeForAddressedValueType` 允许标量类型被被寻址的值类型覆盖；`PropagatePhi` 在标量/结构体输入冲突时选非标量结构体；`RecoverStackStructFields` 统一同栈槽 SSA 类型。修复后 `GetPosition` 不再 5000 次不收敛。
7. **System.Numerics 与 UnityEngine 签名等价**：719 合成 metadata 中 `System.Numerics.Vector3::Lerp` 返回/参数原始索引指向 `UnityEngine.Vector3`，`Quaternion` 同类；`NormalizeSystemNumericsSignatures` 在 `ApplicationAnalysisContext` 初始化时把 `System.Numerics.*` 方法签名中同名 UnityEngine 类型归一化回声明类型。
8. **未登记调用地址**：`GetPosition` 末尾 `bl 0x8E0AB4C` 不在 `MethodsByAddress`；该地址函数为 `Vector3.Lerp` 克隆体（7 个 float HFA 参数，S0..S2 返回，分支公式 `a+(b-a)t`/`a(1-t)+bt`）。`NativeMethodAliasRecovery` 以 `CPP2IL_NATIVE_ALIASES` 可扩展方式别名到 `System.Numerics.Vector3::Lerp`。

## 当前状态

- 单方法 `GetPosition` 已能反编译输出：调用 `System.Numerics.Vector3.Lerp`，但仍有 `UnityEngine.Vector3 value/value2` 局部、`num11.m_value`、`RaceUtilMath.static_10/VECTOR3_ZERO`、重复字段写等 artifact；`GetRotation` 还有参数/声明类型混用与 `+Infinity` 比较警告；`OnStop` 仍有 cast/重复写问题。
- 800 技能切片在 alias 前（width<=16）为 1 issue；alias + 栈修复后需重跑完整切片作为新 rt 基线。
- 临时 `CPP2IL_TRACE_*` 日志提交前清理；同步 `recovery719/patches/cpp2il_local_changes.patch`、`cpp2il_src_modified.tgz`、`cpp2il_bin_linux-x64.tgz`、`SHA256SUMS`。
