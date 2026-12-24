# mech_src：机制类反编译源码（514 类）

drive_mech.py 跑 Cpp2IL 8 簇切片后，由 fix_extract.py 修复双层目录 bug 再经 csdecomp 全量反编译、按命名空间.类名抽取的产物。

- 生成：2026-12-24
- 输入：719 libil2cpp.so（sha256 e6ca38d10a89c425650537db9bbda252c24bd57c488277f5935e11e45f1c645b）+ 合成 metadata v31
- 簇覆盖：StandaloneSimulator.*（RaceUtil/RacePhaseCalculator/CourseSlope/SkillDetail/RaceUtilMath 等）+ Gallop.RaceManager/HorseRaceInfo/RaceUtil/MasterRaceDatabase/HorseRaceAIBase/RaceModelController/SkillManager/CourseSetInfoShared + SkillTrigger/SkillCheck 类
- 每簇 csdecomp 反编译 32572 类型 failed: 0
- 统计见 mech_summary.json；原始跑批日志 drive_mech.log / fix_extract.log
- drive_mech.py 原版 bug：subprocess cwd=d 且 --output-to d（相对路径）→ DLL 落双层目录 out_m{k}/out_m{k}/，csdecomp 按单层路径找不到 dll 且异常被 DEVNULL 吞掉 → mech_src 空仓。fix_extract.py 不重跑 Cpp2IL，只补 csdecomp+抽取（覆盖写幂等）。
