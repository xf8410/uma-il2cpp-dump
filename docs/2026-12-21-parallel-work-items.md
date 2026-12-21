# 可并行交给其他 AI 的慢任务清单（2026-12-21）

每个任务都可以独立排查；共同约束：不要提交伪源码/签名桩，不要覆盖 `recovery719/out/umamusume.runtime_skill_slice.rt54.cs` 和 `t48` 基线，所有结论写入单独 md 或 patch 并附证据。

## P0. MasterDB 定位、拼接与 `SkillData` 表解析（用户已提示仓库内有分卷）

- **目标**：在用户仓库（含分卷归档）定位 `master.mdb` 或等价 MasterData 包，按分片顺序拼接，校验总大小/哈希后解包，导出 `SkillData` 表。
- **背景**：`SkillTriggerCreatorSimulate.CreateTriggerTagList(int skillId)` 调用 `MasterDataManager.masterSkillData.Get(skillId)`，读取 `SkillData.Precondition1~3`、`Condition1~3`、`AbilityType11`、`FloatAbilityValue11` 等字段；当前 `/home/user/work` 只有 IL2CPP 代码和 metadata，没有 MasterData 表行。
- **输入线索**：用户仓库 `xf8410/*`、`uma-shiyanshi/*` 及分卷备份；文件名可能为 `master.mdb.part*`、`master_*.bin`、`*.zip.001` 等。拼接前先确认排序（文件名序号/清单）和分片大小规律（此前工作区有 30MB 分卷样本）。
- **验收**：
  - 写出分卷清单、拼接命令、SHA256 与解包后 `master.mdb` 大小；
  - 导出至少 `SkillData` 表（字段名/类型/行数）与 1 个可对照 `skillId` 的完整行（含 6 条条件字符串）；
  - 用 `Parse2Context` 手工验证该行的 `Precondition/Condition` 能解析成 `SkillTriggerTag`。
- **禁止**：猜测未验证的分片顺序；只解出文件名不写字段；把猜测的技能数值写成官方结论。

## P1. 接口分派慢路径：`@46C9C04` 与 `[Il2CppClass+0x12E/+0xB0]`（最高优先级）

- **现状**：rt54 的 73 个 issue 里，8 个 `Method not found @46C9C04`、约 38 个 `Il2CppClass<T>+12E/+B0` 慢路径读取，集中在 `UnCompress`（15）、`CreatePool`（13）、`Compress`（10）、`GetPosition`（7）。
- **2026-12-21 20:00 进展：已修复（rt56，36 issues）。`@46C9C04` 8→0，`UnCompress` 15→0、`Compress` 10→0、`CreatePool` 13→1；修复笔记见 `../../docs/2026-12-21-interface-dispatch-slowpath-fixed.md`。以下为当时问题记录。
- **已确认事实（2026-12-21 19:43 更新，见 `recovery719/workbench/` 最新日志）**：
  - `@46C9C04` 是接口 `GetInterfaceInvokeData` 慢路径 helper；
  - `Il2CppClassUsefulOffsets` 目前注释 `interfaceOffsets=0xB0`、`vtable=0x138`、`interface_offsets_count=0x12A`，但实际指令出现 `+0x12E`（版本布局/偏移是否差异未核实）；
  - `UnCompress` 形状：`[klass+12E]`、`[klass+B0]` 扫描循环、`Call 46C9C04(node, typeof(IDisposable), 0)`、后续 `[v514+8]`；
  - **最新 trace 更正**：6 个 `IDisposable.Dispose` 慢路径都被 `MatchLookup` 识别并改写为 `CallVoid IDisposable.Dispose ...`，不是“MatchLookup 要求 Phi 形状而匹配不到”。真正卡点是 `TryExciseLookup` 的 `merge phis not dead`（改写后的 `v517` 等 load 流入下游跨块 Phi）；
  - trace 中的 3 条 `targetLoad mismatch ([v184+348]/[v183+378]/[v279+3D8])` 是 `GZipStream.Read` / `MemoryStream.Write` / `MemoryStream.ToArray` 的直接虚表调用，不在接口慢路径上；
  - Cpp2IL `MetadataResolver` / `KeyFunctionRecovery` 把 `Call` 改成 `OpCode.Throw` 后没有断开 fallthrough 后继边，`MergeCallBlocks` 还会把后继 `Jump` 合并成 `Throw; Jump`，使 noreturn 路径继续传播寄存器/Phi，是 `merge phis not dead` 的候选根因。
- **目标文件/证据**：
  - `Cpp2IL.Core/Analysis/InterfaceDispatchRecovery.cs`
  - `test_dbg_unc/cpp.log`（UnCompress ISIL；已归档 `recovery719/workbench/logs/2026-12-21-uncompress.isil.log`）
  - `test_dbg_unc2/err.log`（最新 IDISP trace；已归档 `recovery719/workbench/logs/2026-12-21-uncompress.idisp-trace.err.log`）
  - `sel_rt_skill.txt`、`uma_method_map.tsv`（index 112728 `UnCompress`，112727 `Compress`，112655 `CreatePool`，附近 `GetPosition`；已归档 `recovery719/workbench/uma_method_map.tsv.gz`）
- **验收**：`@46C9C04` 8→0；`UnCompress` 15→尽量为 0；rt54 总 issue 数下降且无旧方法回归；给出对照 ISIL 说明。

## P2. `CreateDrawInMaskMaterials` / `ReceViewLegendReplay` / `UpdateDelayPlay` / `Sample` 字段与静态常量

- **现状**：rt54 中 `ShowSecondCutInHorseUI` 8、`CreateDrawInMaskMaterials` 7、`ReceViewLegendReplay` 相关 11、`UpdateDelayPlay` 2、`Sample` 2，另有 `SetupSecondCutInSecondCameraViewport`、`OnEndSecondCutIn`、`GetWarmingUpMotionStartTime` 各 2。
- **已确认形态**：
  - `[v170 Object+18]`、`[v183 Int32+20]`、`[v185+18]`、`[v160 Int32+18]`；
  - `[Il2CppClass<List<SetParamMaterial>>+1C/+10/+18]`；
  - `[this ReceViewLegendReplay+28/+D0]`；
  - `[RaceModelController+48C]`、`[SkillSEPlayer+18/+20]`、`[CourseLaneAnim+30]`；
  - 静态地址 `[21D3388/21D3748/21D3BE0/21D3A7C/21D322C]` 中一部分是浮点常量，已折叠一部分，剩余需区分常量与静态字段。
- **目标文件**：`MetadataResolver.cs`、`LocalVariables.cs`、`NewArmV8InstructionSet.cs`、`GenericInstanceFieldLayout.cs`、`ContextToFieldDescriptor.cs`。
- **验收**：每个方法 issue 清零或明确归因；新增偏移有 metadata/结构体布局依据，不得硬编码魔数绕过。

## P3. StandaloneSimulator 触发器判定实现（273 个 issue）

- **现状**：`recovery719/out/umamusume.standalone_simulator.t48.cs` 有 273 个 `NoteDecompilerIssue`；不少触发器类目前只恢复了 `GetTag()` / `GetTagList()`，例如 `SkillTriggerCourseDistance`、`SkillTriggerSlopeRandom`、`SkillTriggerGroundCondition` 等仍为空壳或缺判定方法。
- **目标**：从 `uma_method_map.tsv` / metadata 找出这些触发器的真实判定方法（`Check` / `IsEnable` / `Evaluate` 等命名以元数据为准），把距离、相位、弯道、直线、终盘、坡道等判定恢复成可读 C#；同时记录 `SkillTriggerTag` 与 `SkillTriggerPhase*` 的计算关系。
- **证据/输入**：`src_all_ss48/umamusume.t48ss.cs`、`recovery719/out/umamusume.skill_slice.t48.cs`、`t48` 切片方法列表。
- **验收**：补齐至少 6 个核心触发器判定方法并给出输出 diff；不能只是恢复 `GetTag` 或添加空方法。

## P4. `Key.get_Rotation` / `Key.GetRotation` 的类型与结构体返回 ABI artifact

- **现状**：这两个方法的 `NoteDecompilerIssue` 已清零（rt53 80 → rt54 73），但源码仍有：
  - `new System.Numerics.Quaternion[num]` 强转 `UnityEngine.Quaternion[]`；
  - `quaternion.X = quaternion.X`；
  - `num2++; rotationTmp3[num2] = (UnityEngine.Quaternion)0;`；
  - `GetRotation` 返回 `(UnityEngine.Quaternion)(&quaternion2)` / `Unsafe.AsPointer(ref this)`。
- **目标**：查明是 metadata 类型解析、结构体返回 hidden buffer、还是 ILSpy 展示 artifact；修正类型/返回 ABI 后让源码达到可编译级。
- **输入**：`src_rt54/umamusume.rt54.cs`（Key 附近）、`test_dbg_kr3/cpp.log`、`test_dbg_kr4/cpp.log`、`uma_method_map.tsv` index 112729/112731。
- **验收**：无 `System.Numerics.Quaternion` 误类型；无 `Unsafe.AsPointer(ref this)` 作为值类型返回；issue 数不回升。

## P5. 全量 umamusume 方法体扫描与 issue 模式统计（低风险、适合批量后台）

- **目标**：按 `CPP2IL_INDEX_MAP` 把 208,096 个 umamusume 方法切成多个 index block（例如每块 2,000–5,000），并行跑 `CPP2IL_ONLY_ASSEMBLIES=umamusume` + 低内存模式，收集每块的 `NoteDecompilerIssue` 数量、类型分布、失败方法名，汇总出全量 issue 热区。
- **注意**：不要覆盖现有 `test_out45/`、`src_rt54/` 与仓库 out 文件；每块使用独立输出目录和独立日志；CPU 允许时限制并发避免 OOM。
- **验收**：产出 CSV/JSON：block、method index、method name、issue kind、count；给出全量 top 20 问题模式与建议优先级，供主恢复线排期。
- **价值**：当前只对 800 方法技能切片和两个 t48 切片做了统计，全量 208,096 方法的热区仍未量化。

## 任务分派建议

| 任务 | 是否适合并行 | 依赖 | 交付物 |
|---|---|---|---|
| P0 MasterDB | 是 | 用户仓库访问权限 | `skills_masterdata_report.md` + `SkillData` JSON/CSV |
| P1 接口慢路径 | 是（主恢复线） | Cpp2IL 源码与 rt54 日志 | `recovery719/patches` 增量 patch + 对比日志 |
| P2 字段常量 | 是 | rt54 日志 | 独立小 patch / issue 归因表 |
| P3 触发器判定 | 是 | metadata + 方法索引 | `standalone_trigger_report.md` + patch |
| P4 Key ABI | 是 | 单方法 ISIL | 单方法对比报告/patch |
| P5 全量扫描 | 是（CPU 密集） | Cpp2IL Release | 全量 issue 统计 JSON/CSV |