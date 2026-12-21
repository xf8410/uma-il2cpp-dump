# 2026-12-21 719 合成 metadata / 字段路径修复与 rt60（技能运行时切片 15 issues）

本次提交把 719 官方 `libil2cpp.so` 的 C# 方法体恢复从 **rt56（36 issues）** 推到 **rt60（15 issues）**。
所有产物可复现，输入仍是：

- `libil2cpp.so` sha256 `e6ca38d10a89c425650537db9bbda252c24bd57c488277f5935e11e45f1c645b8`
- 合成 metadata `uma719_global-metadata.dat` sha256 `71186d416e405ef0b8fc77a6792446124e47cd49581cda5356baa5a12631bbec`（38,362,508 B）
- Cpp2IL 基线 `e57e5d5` + `recovery719/patches/cpp2il_local_changes.patch`

## 1. 合成 metadata：命名空间基类解析错误（rt58：36 → 20）

`uma719_lib.Types._lookup_td` 之前先用 `full_map[simpleName]` 找基类，导致
`Gallop.ReceViewLegendReplay : RaceViewReplay` 命中了**全局命名空间**里同名的 helper 类
`RaceViewReplay`（只有 3 个 static 字段），而不是 `Gallop.RaceViewReplay : RaceViewBase`。
基类字段全部找不到，产生 13 条 `ReceViewLegendReplay` 的
`[this+0x28]/+0xD0/[X8+0x184]/[+0x16C]` unmanaged load。

修复：

- `uma719_lib.py` 的 `_lookup_td`：`bias_ns` 非空且名字不含 `.` 时，先查 `bias_ns + "." + name`。
- 直接补丁现有完整 metadata 的 `typeDefinitions` section（88 B/row，`parentIndex` 在 row 偏移 16），
  修正 190 个 type 的 `parentIndex`；**没有重跑会丢掉注入段的 builder**（stringLiteral /
  fieldDefaultValues / vtableMethods / interfaceOffsets 全部保留）。
- 验证：`ReceViewLegendReplay.GetWarmingUpMotionStartTime` / `OnEndSecondCutIn` /
  `SetupSecondCutInSecondCameraViewport` / `ShowSecondCutInHorseUI` 四个方法反编译为清晰 C#
  （0 issue）；rt58 回到 20 issues；`RaceModelController+0x48C` 也同步消失。

## 2. Cpp2IL：隐藏 MethodInfo 被前序调用 clobber（CreatePool 0 issue）

`ResolveCallsViaMethodInfo` 的 fallback 以前会从栈上捡任意 `RuntimeMethodInfoAnalysisContext`。
`SkillEffectPool.CreatePool` 里 runtime helper `46E5B70`（`b 0x46D74D0`，Object.IsInst 类 helper）
因前一次 `List<EffectCacheMakeWork>.get_Item` 留下的 stale MethodInfo local，被误解析成
`List<EffectCacheMakeWork>.get_Item`，阻碍 `ArrayStoreRecovery`。

修复：`MetadataResolver.ResolveCallsViaMethodInfo` 增加 `IsClobberedByEarlierCall`：
同块检查定义与调用之间是否有 `Call/CallVoid/IndirectCall`；跨块检查定义块剩余指令、消费块调用前
指令，以及从定义块到消费块的 CFG 可达路径中间块是否有调用；若被覆盖则拒绝用该 MethodInfo 解析。
`SkillEffectPool.CreatePool` 单方法反编译 0 issue，`EffectCache[]` 数组存储检查正常折叠。

## 3. 方法级泛型参数名缺失（全量 old_gpnames 匹配 + metadata 类型补丁）

`GameObject.AddComponent<T>()` 在合成 metadata 里的返回类型是 `System.Object` 而不是 `T`：
`build_old_gpnames.py` 以前只为有 type generic block（`type_blocks_simple.pkl` 中 1,344 个泛型类型）
匹配旧 metadata，`UnityEngine.GameObject` 这类非泛型类型上的泛型方法没有进入 `method_gp`，
`build_719_metadata_v3.py` 的 `_method_gmap` 退化成默认名 `TM0`，`resolve_text('T')` 失败最终落到
`System.Object`。`SkillEffect.Initialize` 因此有 1 条 `EffectTransForm[]+40` unmanaged load。

修复：

- `scripts/build_old_gpnames.py`：对所有 55,579 个 dump type 匹配旧 metadata（按 `(ns,name)` +
  field/method 重叠打分，不要求有 type generic block）；method 按 name + param count 配对，
  优先同索引并记录已用重载。`method_gp` 332,620 条，非空 1,926 条；新增
  `(47819, 24) GameObject.AddComponent -> ['T']`，类型 `GameObject -> old ti 47320`。
- 新增 `scripts/patch_method_gp_metadata.py`：用修复后的 old_gpnames + 当前 `_lookup_td` 重新解析
  所有方法返回/参数类型，**只补丁**当前仍是 `System.Object`（忽略 attrs）且新解析不是
  `System.Object` 的槽位。结果：**412 个返回类型 + 632 个参数类型**被补回真实类型
  （`GameObject.AddComponent<T>` 返回 `T`: 68704 → 628(MVAR gid 2112)；也顺带修复
  `HorseData[]`、`TypeValue`、`System.Array.Empty<T>`、`ISendTask.Send<TRequestType>` 等）。
- 验证：`SkillEffect.Initialize` 反编译为 `gameObject.AddComponent<EffectParam>()` /
  `obj3.AddComponent<EffectTransForm>()`，rt59 从 **20 → 17 issues**。

## 4. Cpp2IL：嵌套值类型字段路径（rt60：17 → 15）

`SkillSEPlayer.UpdateDelayPlay` 的 `this+0x18` / `this+0x20` 是内嵌结构体
`_delayPlayInfo@0x10`（`DelayPlayInfo`：`DelayTime@0, CueName@8, IsEnable@16`）的成员；
旧 `ResolveFieldOffsets` 只在顶层类和基类字段中按精确偏移查，找不到内嵌结构体内部字段。

修复：

- `MetadataResolver.ResolveFieldOffsets` 在顶层字段找不到时，对 `memory.Width <= 8` 的访问调用
  `FindNestedFieldPath` 递归下降值类型字段（最多 10 层、带 visited 集防环），返回从外层到叶子的字段链。
- `FieldReference` 新增 `ParentChain`；`IlGenerator` 新增 `LoadFieldReceiverChain`：中间值为类型字段用
  `ldflda` 取地址（引用类型字段用 `ldfld`），最终 `ldfld/stfld` 落在真实内嵌存储上；
  Move 目标写入、`StoreToOperand` 两处同步使用链式 receiver。
- 验证：`UpdateDelayPlay` 恢复为 `_delayPlayInfo.IsEnable && ...` / `string cueName =
  _delayPlayInfo.CueName;` / `_delayPlayInfo.IsEnable = false;`，0 issue；rt60 只剩 **15 issues**。
  没有对 `Width > 8` 的 SIMD 结构体拷贝做这种单字段映射，避免把 16 字节块误当成单个字段。

## 5. 当前 rt60 剩余 15 issues

| 类/方法 | 数量 | 典型信息 |
|---|---:|---|
| `Gallop.SkillEffectPool.CreateDrawInMaskMaterials` | 6 | `[v183 @ X8_v14 (System.Int32)+20]`、`Il2CppClass<List<SetParamMaterial>>+1C/+10/+18`、`[v185]+18` |
| `Gallop.CourseLaneAnim.GetPosition` | 7 | `[v483/v488/v380/v452/v470/v379 +20]`、`Method not found @8E0AB4C` |
| `Gallop.CourseLaneAnim.Sample`（2 个重载） | 2 | `[this @ X0 (Gallop.CourseLaneAnim)+30]`（Key 结构体内嵌 40 B 的 16 B SIMD 复制块，受 `Width > 8` 门控未展开） |

## 6. 复现

```bash
cd /home/user/work
# 1) 重新生成完整 old_gpnames（~32s）
python3 scripts/build_old_gpnames.py          # 本地路径为 /home/user/work/build_old_gpnames.py
# 2) 补丁现有完整 metadata（不改注入段；先备份）
cp uma719_global-metadata.dat uma719_global-metadata.pre_gpfix.dat
python3 patch_method_gp_metadata.py --apply   # 412 returns + 632 params
# 3) 构建 Cpp2IL（基线 e57e5d5 + recovery719/patches/cpp2il_local_changes.patch）
cd tools/cpp2il_src && dotnet build Cpp2IL/Cpp2IL.csproj -c Release --nologo -v q
# 4) 跑 800 方法技能运行时切片（index 112450–113249）
cd /home/user/work && rm -rf test_out51 src_rt60 && mkdir test_out51
env DOTNET_ROOT=/home/user/.dotnet PATH=/home/user/.dotnet:$PATH DOTNET_gcServer=0 \
  CPP2IL_FILL_THREADS=1 CPP2IL_MAX_METHOD_BYTES=8000 CPP2IL_ONLY_ASSEMBLIES=umamusume \
  CPP2IL_START_INDEX=112450 CPP2IL_COUNT=800 \
  tools/cpp2il_src/Cpp2IL/bin/Release/net10.0/Cpp2IL \
  --force-binary-path re/android719/lib/arm64-v8a/libil2cpp.so \
  --force-metadata-path uma719_global-metadata.dat \
  --force-unity-version 2022.3.40 --output-as dll_il_recovery --output-to test_out51 --low-memory-mode
csdecomp test_out51/umamusume.dll src_rt60 sel_rt_skill.txt rt60
grep -c NoteDecompilerIssue src_rt60/umamusume.rt60.cs   # 15
```

产物已同步：`recovery719/artifacts/uma719_global-metadata.dat`、
`recovery719/out/umamusume.runtime_skill_slice.rt60.cs/.dll`、
`recovery719/scripts/{uma719_lib.py,build_old_gpnames.py,patch_method_gp_metadata.py}`、
`recovery719/patches/cpp2il_local_changes.patch`、`recovery719/workbench/tools/*.tgz`、
`recovery719/workbench/meta_intermediates.tgz`。