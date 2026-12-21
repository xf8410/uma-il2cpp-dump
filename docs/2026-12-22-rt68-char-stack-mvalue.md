# 2026-12-22：rt68（Char 栈槽归一化 + 原始标量 m_value 折叠）

## 产物

- `recovery719/out/umamusume.runtime_skill_slice.rt68.cs`
- `recovery719/out/umamusume.runtime_skill_slice.rt68.dll`
- `recovery719/out/umamusume.cryptographer719.partial.cs`（含 Random 尾调用与 Encode/Decode 清理）
- `recovery719/patches/cpp2il_local_changes.patch`
- `recovery719/workbench/tools/cpp2il_src_modified.tgz`、`cpp2il_bin_linux-x64.tgz`
- `recovery719/SHA256SUMS`

## 本轮修复

1. **`IndirectJump` 尾调用**：`MetadataResolver.ResolveVirtualCalls` 处理 `System.Random.Next` 的虚表尾调用（`Mov` 到虚表槽 + `IndirectJump`），为尾调用重建 `virtualTailCallResult` 并补 `Return`；`Cryptographer.Random()` 恢复为 `return random.Next(1, 9);`。
2. **Char 地址栈槽类型归一化**：`LocalVariables.RecoverStackStructFields` 识别地址传入 `System.Char` 实例方法（`Char.ToString`）的 `stack_*` 槽位，把同槽全部 SSA 版本从误推断的 `Int32` 统一为 `System.Char`；修复 `Encode` 的 `((char*)(&num))->m_value/ToString()`、`Decode` 的 `value.m_value`。
3. **标量 m_value 字段折叠**：`LocalVariables.FoldPrimitiveValueFields` 在 `CopyCoalescer`/`StructCopyPropagation` 之后把标量栈槽（`int/float/char/double/...`）offset 0 的 `m_value` 字段读写折叠回本地变量本身，并消除 `Move x, x` 自拷贝；修正 `float value = Math.MasterInt2Float(...).m_value`、`instance.get_ElapsedTime().m_value` 一类残留。技能切片 `.m_value` 出现次数由 rt67 的 61 降到 7。
4. 保留 boxing thunk 别名 `0x46E5B74 -> il2cpp_value_box` 与 `IndirectCall/IndirectJump` 虚调用恢复；更新补丁/源码包/二进制包。

## 验证结果

- 800 方法技能切片（`CPP2IL_START_INDEX=112450 CPP2IL_COUNT=800`）：`successfully decompiled (770 / 773)`（rt66/rt67 为 `768 / 773`），选中的 27 个技能相关类型反编译后 `NoteDecompilerIssue = 0`。
- 本轮多恢复了 `SkillEffectPlayer.UpdateDelayPlay` 与 `RaceInfo.CacheHorseFinishOrder`（此前因类型固定点不收敛被跳过）；仍有 3 个跳过：`RaceReplayCheckInfoDaily::.ctor`、`Gallop.RaceInfo::.ctor`、`BuildParam::.ctor`。新恢复的 `UpdateDelayPlay` 仍有 float 栈槽 `m_value`/`((float*)(&value))` 残留，属于后续清理项。
- `Gallop.Cryptographer` 10 方法切片：`successfully decompiled (10 / 10)`，`Random()` 干净（`return random.Next(1, 9);`），`Encode` 完整恢复原始 nibble 混淆与 `GenerateIvString` 拼接，`Decode` 仍有 1 处 `NoteDecompilerIssue`（`Unmanaged memory load: [v266 @ X8_v14 (Il2CppClass<System.Char>)+E0]`）；片段中已无 `.m_value`、`char*` 栈字段化、`Method not found @46E5B74` 或 `IndirectJump` 残留。
- 注意：`SkillEffect::SetSpeed` 等个别方法的 `ParticleSystem/MainModule` 栈对象仍受既有 `RecoverStackStructFields` 基 local 选择与结构体字段恢复限制，rt68 与 rt67 在非 `.m_value` 处存在差异，不可当作完全等价源码；`GetPosition/GetRotation/OnStop` 的既有 artifact 仍保留。
