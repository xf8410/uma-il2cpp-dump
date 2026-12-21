# 2026-12-21 合并尾调用接口分派与死 phi 环清理（rt48）

## 结果

- `Gallop.ReceViewLegendReplay.ShowSecondCutInHorseUI` 的 32 处反编译问题降为 11 处，方法输出 300 行降为 73 行；剩余 11 处全部是 `Unmanaged memory load`（字段/静态常量），接口分派、`Indirect jump`、`Method not found @46C9C04` 均已清零。
- 该方法共恢复 8 处 `IRaceIntroHorseUI` 接口调用：`ShowHorseUI` ×2、`SetHorseUIAnchorX` ×4、`SetHorseUIBgWidth` ×2，全部查表区域均已切除。
- 运行时技能切片 `rt48`（27 类型）的 `NoteDecompilerIssue` 从 **200 处降为 154 处**（减少 46）：
  - `Unmanaged memory load`：162 → 125
  - `Method not found @46C9C04`：16 → 8
  - `Indirect call`：8（不变）
  - 其余浮点指令未实现 8 处、内部 helper 5 处。
- 核心技能切片 `t48` 与 `StandaloneSimulator t48ss` 复核回归，问题数与 t47/t47ss 一致（37 处，无回归）。

## 根因与修复（Cpp2IL 源码）

1. **LLVM 尾合并导致一个 `IndirectJump` 混入多个接口方法**：`ShowSecondCutInHorseUI` 中 `SetHorseUIAnchorX`（slot 4）与 `SetHorseUIBgWidth`（slot 5）签名相同 `(InstanceIndex, float)`，原生编译器把两条尾调用路径汇入同一个 `br x3` 尾声；Cpp2IL 的 ISIL 将其合并成一条 `IndirectJump`，目标寄存器是多个 `VirtualInvokeData::methodPtr` 载入结果的 phi，而各 lookup 分别解析到不同接口方法。旧实现只接受单个方法，日志报 merged lookups disagree，并留下两个 lookup 区域及慢路径 helper，继而阻塞同方法内 `ShowHorseUI` 的 phi 清理。
   - `MatchDispatch` 现在支持目标为 phi 的多 lookup 分派：若所有 lookup 解析为同一方法，按合并分派一次重写；若为 `IndirectJump` 且解析为不同方法，则按尾块的 phi 位置逐条前驱边拆分。
   - 拆分时把尾块 phi 按 `Block.Predecessors` 顺序替换为该前驱的 incoming 值，复制独立 `IndirectJump` 到各前驱（兼容显式 `Jump` 与 `BlockType.Fall` 隐式顺序流），移除原跳转并重写为直接 `CallVoid` + `Return`，删除共享尾块；之后逐个 lookup 重写、截断慢路径多余原始寄存器并切除查表区域。
2. **合并分派的 MethodInfo 也是 phi**：`RewriteDispatch` 原先只识别单个 `Move [invokeDataPhi+8]`，无法替换合并分派里跨 lookup 的 `[phi+8]` phi。新增 `IsMethodInfoLoadFromLookups` 递归校验 phi 的每个来源都是某个 lookup `invokeDataPhi+8` 的加载，再替换为 `RuntimeMethodInfoAnalysisContext`，使 methodInfo 加载及 phi 链可正常死亡。
3. **慢路径参数字截断覆盖到所有 lookup**：匹配/拆分后的每个 lookup 的 `46C9C04` 调用都截断为前 5 个参数，避免残留原始寄存器的值引用前一查表结果。
4. **死 phi 环无法被原来的零使用迭代清除**：`PruneDeadPhiChains` 原先只删除零使用 phi，遇到循环携带寄存器形成的纯 phi 闭环（每个 phi 仍被另一个死 phi 引用）时会一直阻塞 `MergePhisAreDead`。现改为从非 phi 使用反向标记活跃 phi，删除所有不可达的非活跃 phi（含闭环），并与 `DeadCodeEliminator` 迭代到固定点。
5. 调试日志统一由 `CPP2IL_TRACE_IDISP=1` 门控，默认无输出。

## 产物

- `recovery719/out/umamusume.runtime_skill_slice.rt48.cs`：运行时技能切片最新版本（126,101B）。
- `recovery719/out/umamusume.skill_slice.t48.cs`、`recovery719/out/umamusume.standalone_simulator.t48.cs`：核心技能切片与 StandaloneSimulator 最新版本。
- `recovery719/patches/cpp2il_local_changes.patch`：已更新到本轮，包含 `InterfaceDispatchRecovery.cs` 的合并尾分派、MethodInfo phi、死 phi 环清理修改。

## 仍待处理

- `rt48` 剩余 154 处问题：125 处未管理内存加载（字段/静态常量/数组等）、8 处 `Indirect call`、8 处 `Method not found @46C9C04`（对应查表区块因后续合成调用原始寄存器仍把 merge phi 判活而未能切除，接口调用本身已恢复）、8 处 FMAX/FABS/FMAXNM/FABD/UNIMPLEMENTED 指令未实现，以及 5 处内部 helper/其他未能解析的调用。
- 合成 metadata 的 methodDef.slot 仍全为 0，当前按接口声明顺序回退解析。
