# 2026-12-22：rt70-rt80（Race 类型修补、向量 shuffle、helper alias、out 参数栈槽恢复）

## 产物

- `recovery719/artifacts/uma719_global-metadata.dat`（38,362,508 B，sha256 `27301d3f31d1db03d95b95e52629300c135f524a6e5a35b3fe3ab6edd7926e0e`）
- `recovery719/scripts/patch_719_race_metadata.py`（从 `pre_racefix` 基线可复现生成上述 metadata）
- `recovery719/out/umamusume.race_types.rt80.cs` / `.dll`（4 类型切片）
- `recovery719/patches/cpp2il_local_changes.patch`
- `recovery719/workbench/tools/cpp2il_src_modified.tgz`、`cpp2il_bin_linux-x64.tgz`
- `recovery719/SHA256SUMS`

## Cpp2IL 修复

- **向量 shuffle 恢复**：`NewArmV8InstructionSet` 识别 `EXT`/`ZIP2` 等序列并改为按字节 lane 重排的 move；对单个 `EXT` 且保持 64 位成对 lane 的 `q0` 载入/写回，生成两条 8 字节 move（`EXT #8` 的两字段交换不再留下 `VEC_EXT`）。
- **native helper alias**：`0x46E5A50` 识别为 `il2cpp_codegen_initialize_runtime_metadata_inline`，调用结果改写成 `Move result, handle`；`0x4257A50` 反汇编为 `cbz x0,+8; ret`，识别为空值检查并改写为 `Move result, value`。
- **metadata usage Phi 传播**：`ResolveMetadataUsages` 将同一 usage 的加载记录在 `usageLocals`，允许经 Phi 汇合后继续折叠 `[slotLocal]`；`Enumerable.Where<HorseData>` 的 hidden MethodInfo 参数因此可解析（`RaceInfo::InitPlayerHorse` 的 `Method not found @509CF20` 消失）。
- **数组元素兼容性检查折叠**：`ArrayStoreRecovery` 在数组元素类型为 `System.Object` 时接受任意值类型（包括 boxing 结果），折叠 `object[]` 的 `Il2CppClass` 检查。
- **out 参数栈槽恢复**：新增 `OutParameterRecovery`，把 `AddressOf(stack_slot)` 的所有 SSA 版本折叠到被寻址 local；`LocalVariables.RecoverStackStructFields` 在标量零初始化版本与同槽引用/数组版本并存时不再把后者改写成 `scalar.m_value`。`RaceInfo::CacheHorseFinishOrder` 的 4 个 `InitFinishInfo` out 数组现在正确呈现为 `finishOrders`/`finishTimes`/`finishTimeRawArray`/`finishDiffTimes` 并直接索引，`InitHorseIndexByFinishOrder` 的 out 数组也恢复。

## metadata 修补（`patch_719_race_metadata.py`）

- fields：28 个 RaceInfo 字段的 typeIndex 从同名的嵌套 helper/静态类（编码值 122397/92657/129703）改为真正的 `Race`（107421）/ `RaceInstance`（107453）。
- methods：21 个 RaceInfo 方法返回类型同样从 helper 索引改到 107421/107453。
- parameters：68 个 RaceInfo 参数类型改到 107421/107453；`RaceReplayCheckInfoDaily::.ctor` 第 2 参数从全局 `CommonResponse`（128738）改为嵌套的 `DailyRaceReplayCheckResponse.CommonResponse`（96424），恢复 `FirstClearRewardArray` / `DropRewardArray` / `WinRewardArray` / `PlusBonusRewards` / `RewardSummaryInfo` 字段读取。

## 验证

- 800 方法技能切片（`CPP2IL_START_INDEX=112450 CPP2IL_COUNT=800`）：`successfully decompiled (773 / 773)`。
- 4 类型切片（`RaceReplayCheckInfoDaily`、`RaceInfo`、`BuildParam`、`LoadRaceInfo`）：4/4 反编译成功，`NoteDecompilerIssue = 0`；`//IL_` 告警 51、`.m_value` 0、`VEC_` 0。
  - `RaceReplayCheckInfoDaily::.ctor`：0 issue，reward 数组字段齐全。
  - `RaceInfo::CacheHorseFinishOrder`：0 issue，out 参数恢复。
  - `RaceInfo::InitPlayerHorse`：0 issue，`Enumerable.Where(source, predicate)` 恢复。
- 27 个技能类型切片：27/27 成功，`NoteDecompilerIssue = 0`。
