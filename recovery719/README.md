# 719 IL2CPP 源码反推 · 云端资料存档

存档时间：2026-12-19（UTC+8）。本目录归档 719 版本 `libil2cpp.so` 真实 C# 方法体反推线的合成元数据、二进制补丁产物、构建脚本和 Cpp2IL 本地改动。

## 数据基线

- 二进制：`719 libil2cpp.so`（243,506,672 B，sha256 `e6ca38d10a89c425650537db9bbda252c24bd57c488277f5935e11e45f1c645b`）
- 元数据来源：`data_cs/dump_cs_001.bin` + `data_cs/dump_cs_002.bin` 合并的 `dump.cs`（58,690,570 B）
- 规模：99 个 image / CodeGen module，55,579 个 typeDef，342,270 个 methodDef，306,270 个 parameter，265,728 个 field
- 注册表（手动）：`Il2CppCodeRegistration @ 0xAC2D080`，`Il2CppMetadataRegistration @ 0xAF87C10`

## 本目录内容

- `artifacts/uma719_global-metadata.dat`：合成的 Unity 2022.3 / IL2CPP metadata v31.1（31,285,472 B）
- `artifacts/uma719_patched.so.gz`：打过方法指针表的 `libil2cpp.so`（gzip，解压后 243,506,672 B）
- `artifacts/uma719_metadata_report.txt`：构建报告
- `artifacts/cpp_719_run_latest.log`：最新 Cpp2IL 运行日志（已进入 `dll_il_recovery`，尚有泛型参数数量不匹配导致的单方法失败与超时）
- `scripts/uma719_lib.py`：ELF / relocation / 146,895 项类型表解析库
- `scripts/build_719_metadata.py`：解析 dump.cs → 生成合成 metadata → patch ELF 方法指针
- `scripts/find_il2cpp_regs.py`：ELF 注册表扫描
- `patches/cpp2il_local_changes.patch`：Cpp2IL 本地改动（ELF 手动 registration 插件 + GenericInstantiation 越界保护）
- `patches/StrippedCodeRegSupportPlugin.cs`：插件源文件副本

## 复现步骤

```bash
# 1. 解压二进制
gunzip -k artifacts/uma719_patched.so.gz
# 2. 把 build_719_metadata.py 内的输入路径指到 719 libil2cpp.so 与 dump.cs 后重建（约 18s）
python3 scripts/build_719_metadata.py

# 3. 对 Cpp2IL dev 应用 patches/cpp2il_local_changes.patch 并构建
cd Cpp2IL 源码目录
git apply /path/to/patches/cpp2il_local_changes.patch
DOTNET_ROOT=/home/user/.dotnet PATH=/home/user/.dotnet:$PATH dotnet build Cpp2IL/Cpp2IL.csproj -c Release
# 把 Cpp2IL.Plugin.StrippedCodeRegSupport 的 dll 复制到运行目录的 Plugins/

# 4. 运行（工作目录需能找到 Plugins/）
DOTNET_ROOT=/home/user/.dotnet PATH=/home/user/.dotnet:$PATH \
  Cpp2IL --force-binary-path uma719_patched.so \
         --force-metadata-path uma719_global-metadata.dat \
         --force-unity-version 2022.3.40 \
         --output-as dll_il_recovery --output-to cpp_719_out \
         --low-memory-mode --verbose
```

## 当前状态与已知问题

- 合成 metadata 已能被 Cpp2IL 完整读入并完成 99 个程序集初始化；`ApplicationAnalysisContext` 成功建立。
- 已进入 `AsmResolverDllOutputFormatIlRecovery` 的方法体填充阶段。
- 当前合成 metadata 的泛型容器/泛型参数仍为近似构造（所有旧泛型参数挂在 method 0 的合成容器 0 上；type/method 的 `genericContainerIndex` 多为 -1），导致部分泛型调用在生成 IL 时抛 `Expected 0 type arguments but N were given`；同时全量 342,270 个方法体生成在 280s 内未跑完。
- `cpp_719_out/` 尚无最终 dll 输出。下一步应为每个泛型类型/泛型方法构造匹配的 generic container，并去掉方法指针表的 0 槽/补齐 concrete generic methods，然后延长运行时间至完成。
