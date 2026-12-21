# 2026-12-22：rt69（类型固定点收敛修复：原 3 个跳过方法全部反编译）

## 产物

- `recovery719/out/umamusume.runtime_skill_slice.rt69.cs`
- `recovery719/out/umamusume.runtime_skill_slice.rt69.dll`
- `recovery719/patches/cpp2il_local_changes.patch`
- `recovery719/workbench/tools/cpp2il_src_modified.tgz`、`cpp2il_bin_linux-x64.tgz`
- `recovery719/SHA256SUMS`

## 修复

- **根因**：`LocalVariables.PropagateMove` 的 `Move field, local` 分支对源本地变量调用 `SetTypeExact(storeSource, storeField.Field.FieldType)`。当一个 SSA local 的**定义**来自另一字段加载（如 `RaceReplayCheckInfoDaily::.ctor` 里的 `X8_v2 = response.CoinInfo`）随后又存入类型不同的字段时，两个方向会互相把 local 类型改来改去，`PropagateTypesOnce` 永远返回 `changed=true`，5000 次循环后整方法被跳过。
- **修复**：字段存储方向只对尚未确定类型的源 local 补 `SetTypeIfUnknown(storeSource, fieldType)`；已经由定义（字段加载/调用/Phi 等）确定的类型不被存储目标覆盖。字段加载方向仍用 `SetTypeExact`，保留“直接定义优先于先前猜测”的语义。
- 新增 `CPP2IL_TRACE_FIXPOINT=1` 诊断开关：输出前 12 轮与最后 5 轮各 pass 的 `f1..f10` 状态，并记录 `PropagateMove` 中会导致类型改写的 move（方法名、IL 索引、local 寄存器、旧/新类型、字段名与偏移），用于以后定位固定点退化。

## 验证结果

- **800 方法技能切片**（`CPP2IL_START_INDEX=112450 CPP2IL_COUNT=800`）：`successfully decompiled (773 / 773)`（rt68 为 `770 / 773`）；选中的 27 个技能相关类型反编译后 `NoteDecompilerIssue = 0`。
- 原先固定点不收敛的 3 个方法全部成功反编译：
  - `RaceReplayCheckInfoDaily::.ctor`（112996）：4 条 `NoteDecompilerIssue`（1 条 `Instruction EXT not yet implemented`、3 条 unmanaged memory load）；有 `(Gallop.RaceRewardData[])(object)coinInfo` 等字段类型映射 artifact。
  - `Gallop.RaceInfo::.ctor`（113207）：22 条 `NoteDecompilerIssue`（`EXT`/`ZIP2`、未登记 helper `0x46E5A50`/`0x4257A50`、unmanaged load 等）；有字段/寄存器类型 artifact。
  - `BuildParam::.ctor(RaceResultInfo, RaceType)`（113248）：`NoteDecompilerIssue = 0`，但从 `RaceResultInfo` 字段读取的静态类型与 `BuildParam` 目标字段不匹配（如 `(RaceHorseData[])(object)list`），属于后续 metadata/字段解析清理项。
- 原本成功方法质量同步改善：`umamusume.rt69.cs` 98,170 B（rt68：101,304 B）；选中 27 类型中 `//IL_` 告警 86 → 71、`.m_value` 7 → 3、`Unsafe.` 12 → 0；`SkillEffect::SetSpeed` 等原先的 `((MainModule*)(&num))->m_ParticleSystem` / `Unsafe.Write` artifact 消失，变为 `MainModule main = ps.get_main(); bool loop = main.get_loop(); main.m_ParticleSystem = ...`（仍保留部分自赋值）。
- `Gallop.Cryptographer` 10 方法切片回归：`10 / 10`，片段与 rt68 字节一致（无 `.m_value`，`Decode` 仍 1 条 unmanaged load）。
