# 2026-12-21 接口分派慢路径清理修复（Throw 终止边 + 调用冗余实参）

## 结果

- rt54（73 issues）→ rt56（36 issues），净减少 **37** 个 `NoteDecompilerIssue`。
- 接口慢路径 helper `Method not found @46C9C04`：**8 → 0**。
- `Gallop.CompressUtil::UnCompress`：**15 → 0**。
- `Gallop.CompressUtil::Compress`：**10 → 0**。
- `Gallop.SkillEffectPool::CreatePool`：**13 → 1**（仅剩 `Il2CppClass<EffectCache[]>+40` 字段问题）。
- `Test` 切片：773/773 方法成功反编译，无回归；rt56 源文件 98,931 B。

## 根因与修复（Cpp2IL 源码）

1. **`Call` 改 `Throw` 后未断开 CFG fallthrough 边**（`ISILControlFlowGraph.TerminateAtThrow`）
   - `MetadataResolver` / `KeyFunctionRecovery` 在 CFG/SSA 建立之后把 noreturn 调用改成 `OpCode.Throw`，但 block 仍保留原 fallthrough 后继；`MetadataResolver.ResolveAll` 末尾的 `MergeCallBlocks` 还会把后继 `Jump` 合并进该 block，产生 `Throw; Jump` 及虚假路径。
   - 修复：转换 Throw 时删除 throw 后不可达指令，断开所有后继边；若 SSA 已构建，则按 predecessor 索引同步移除后继块每个 `Phi` 的对应操作数。
   - 对 `UnCompress` 的效果：原先 6 个 `Dispose` 全部卡在 `excise Dispose: merge phis not dead`；修复后 3 个 `MergePhis` 直接清理，3 个 `excise Dispose: ok region=5`，`UnCompress` 源码变得完整（`using` dispose 链 + `return result`，无 unmanaged load / 无 `@46C9C04`）。

2. **接口分派活跃性分析未忽略冗余实参寄存器**（`InterfaceDispatchRecovery.GetMeaningfulOperandCount`）
   - `UsedLocals` 只对 `Immediate` 目标的 native 调用裁剪尾部寄存器，但对：
     - 已解析的 `MethodAnalysisContext` 调用（如 `List<...>.get_Item(x)` 的尾部 X2 旧 MethodInfo）；
     - `StringLiteral` key-function 调用（如 `Call "SzArrayNew", result, type, length, ...` 的尾部 X2/X3）
     仍把多余 raw register 当作真使用，导致 `PruneDeadPhiChains` 保留整条 X2 寄存器 Phi 链，`MergePhisAreDead` 在 `CreatePool` 的 3 个接口调用上失败。
   - 修复：按真实签名裁剪活跃性操作数：`MethodAnalysisContext` 按 `1 + (Call?1:0) + (!static?1:0) + Parameters.Count`；`SzArrayNew` 视为 4 个有效操作数（target/result/type/length）；`Immediate`/其他 key function 沿用各自上限。
   - 对 `CreatePool` 的效果：`GetHorseNumber` / `GetHorseInfo` / `get_SkillManager` 均 `excise ... ok region=5`，`@46C9C04` 归零。

## 关键日志与产物

- `recovery719/workbench/logs/2026-12-21-uncompress.idisp-trace-after-throwfix.err.log`：`excise Dispose: ok region=5` ×3
- `recovery719/workbench/logs/2026-12-21-createpool.idisp-trace-before.err.log` / `-after.err.log`
- `recovery719/out/umamusume.runtime_skill_slice.rt56.cs`（36 issues）
- `recovery719/out/umamusume.runtime_skill_slice.rt56.dll`
- `recovery719/patches/cpp2il_local_changes.patch`（已同步本轮修改）

## 剩余 36 issues 分布

| 方法 | 数量 | 主要形态 |
|---|---:|---|
| `ReceViewLegendReplay.ShowSecondCutInHorseUI` | 8 | `[this+0x28]` 未解析字段（`ReceViewLegendReplay` 类型字段元数据问题） |
| `SkillEffectPool.CreateDrawInMaskMaterials` | 7 | `Object+0x18` / `Int32+0x20` / `List<SetParamMaterial>+1C/+10/+18` / `+0x18` |
| `CourseLaneAnim.GetPosition` | 7 | `@8E0AB4C` + 5 个 `Int32+0x20` / X10-20 等（Key 数组/结构体路径） |
| `GetWarmingUpMotionStartTime` / `OnEndSecondCutIn` / `SetupSecondCutInSecondCameraViewport` | 2+2+2 | `ReceViewLegendReplay+0xD0` / `this+0x28` / `+0x16C` |
| `SkillSEPlayer.UpdateDelayPlay` | 2 | `[this+0x18/+0x20]` |
| `CourseLaneAnim.Sample` | 2 | `[this+0x30]` |
| `SkillEffectPool.Initialize` | 1 | `Il2CppClass<EffectTransForm[]>+0x40`（数组 Class 字段） |
| `SkillEffectPool.CreatePool` | 1 | `Il2CppClass<EffectCache[]>+0x40`（同上） |
| `SkillEffectPool.FindInfo` | 1 | `Int32+0x18` |
| `RaceModelController.UpdateProbeColor` | 1 | `RaceModelController+0x48C` |
