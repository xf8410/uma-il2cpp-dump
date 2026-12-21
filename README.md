# uma-il2cpp-dump

用 GitHub Actions 跑 Il2CppDumper：719 build 的 `libil2cpp.so`（从公开分片仓库拼回 config.apk 后解出）+ 12-05 备份的 `global-metadata.dat`（v31，43.3MB）。

- `meta_001.bin` / `meta_002.bin`：metadata 的 32MB 切片
- workflow `il2cpp-dump`：拼 metadata → 拉分片仓库拼 config.apk → 解出 libil2cpp.so → 源码构建 Il2CppDumper → 跑 → 上传 `dump-out` artifact（out/ + dump.log）

## 方法体还原调研（2026-12-21）

各服 IL2CPP 的加密方案对比、方法体还原路径分级（metadata dump → 静态反汇编 → 运行时 hook）、以及 metadata 与方法体之间的信息落差。

- `docs/2026-12-21-il2cpp-method-body-recon.md` — 主报告
- `docs/2026-12-21-il2cpp-method-body-recon-evidence.md` — 证据块
- `inject/trace_work_single_mode.ts` — Frida 方法 trace 骨架
- `ghidra/static_analysis_setup.sh` — Ghidra 静态分析流程
- `synth/metadata_decrypt_helper.py` — metadata 解密辅助工具

## 719 技能方法体恢复方法与并行任务（2026-12-21）

- `docs/2026-12-21-il2cpp-recovery-method.md` — 从 `libil2cpp.so` + 合成 metadata 到 C# 方法体的完整方法、脚本顺序、Cpp2IL 补丁与验收边界
- `docs/2026-12-21-parallel-work-items.md` — 可交给其他 AI 并行排查的慢任务清单（接口慢路径、字段常量、触发器判定、MasterDB、全量扫描等）
- `docs/2026-12-21-client-version-identity.md` — 719 客户端版本身份表（已确认字段、未知项与 master.mdb 排查）
- `recovery719/` — 最新合成 metadata、脚本、Cpp2IL 完整补丁与 rt54/t48 技能切片
- `synth/crackproof_token_repair.py` — 外部 CrackProof method token 修复方案复现（719 已顺序化，不适用）
