# 719 本地还原环境（一键复现，供其他 AI 直接执行）

Linux x64。**不需要 .NET SDK、不需要编译**：用仓库里已构建好的 Cpp2IL 与 csdecomp，只装 .NET 10 运行时。
本仓公开，匿名即可下载；限流时可选 `GH_TOKEN`。

## 一键搭建

```bash
bash setup_local.sh            # 默认建到 ./uma719_env
source uma719_env/env.sh       # 导出 C2IL / CSDECOMP / SO / META / MAP / WORK
```

setup 做五件事：装 .NET 10 运行时 → 拉 5 个仓库资产 → 解压 → 校验 so 的 sha256 → 生成 env.sh。
资产：预编译 Cpp2IL（cpp2il_bin_linux-x64.tgz）、csdecomp、原始 libil2cpp（243,506,672 B，
sha256 e6ca38d1…f1c645b8）、合成 metadata v31（38,362,508 B）、方法索引（208,096 行）。

## 还原一个区间

```bash
bash recover.sh 112728 1 uncompress     # start_index count tag
```

内部命令（等价手写）：

```bash
env DOTNET_gcServer=0 CPP2IL_FILL_THREADS=4 CPP2IL_MAX_METHOD_BYTES=8000 \
  CPP2IL_ONLY_ASSEMBLIES=umamusume CPP2IL_START_INDEX=112728 CPP2IL_COUNT=1 CPP2IL_TRACE_IDISP=1 \
  dotnet "$C2IL" --force-binary-path "$SO" --force-metadata-path "$META" \
  --force-unity-version 2022.3.40 --output-as dll_il_recovery --output-to out --low-memory-mode
dotnet "$CSDECOMP" out/umamusume.dll out/cs        # 选择清单可省略，省略=反编译全部类型
```

## 批量还原机制类（比赛公式所在）

```bash
python3 mech_clusters.py     # 从索引算出 8 个簇 / 2,428 个方法 → mech_clusters.json
python3 drive_mech.py        # 逐簇还原+反编译+按 命名空间.类名 抽源码+统计 issue
```

覆盖：`StandaloneSimulator.*`（RaceUtil、RacePhaseCalculator、CourseSlope、SkillDetail、
RaceSimulateData、IHorseRaceAI 等）＋ Gallop.RaceManager / HorseRaceInfo / RaceUtil /
MasterRaceDatabase / HorseRaceAIBase / RaceModelController / SkillManager / CourseSetInfoShared。
产物：`mech_src/<命名空间.类名>.cs`、`mech_summary.json`（每簇成功数、跳过数、接口分派 excise ok /
merge phis not dead、issue 总数、按类 issue）。

## 环境变量速查

| 变量 | 作用 |
|---|---|
| CPP2IL_ONLY_ASSEMBLIES=umamusume | 只处理游戏程序集（208,096 方法） |
| CPP2IL_START_INDEX / CPP2IL_COUNT | 连续区间切片（索引见 map.tsv.gz，行号=index+1） |
| CPP2IL_CHUNK_INDEX / CPP2IL_CHUNK_SIZE | 按类型边界分块（全量并行用，CHUNK_SIZE=8000→26 块） |
| CPP2IL_SELECTED_TYPES_FILE | 分块模式下自动写出该块的选择清单（切片自身索引） |
| CPP2IL_MAX_METHOD_BYTES | 超过此字节数的方法跳过分析（默认 8000；-1 关闭上限） |
| CPP2IL_FILL_THREADS | 并行填充线程数 |
| CPP2IL_TRACE_IDISP=1 | 打印接口分派匹配/切除追踪（stderr） |
| CPP2IL_DUMP_ISIL=<方法名> | 导出该方法全阶段 ISIL |
| DOTNET_gcServer=0 | 工作站 GC，省内存 |

## 已验证结果（2026-12-21，本地）

- 预编译版含 `TerminateAtThrow`（Throw 断边＋删后继 Phi 操作数）。UnCompress（112728）单方法：
  `merge phis not dead` **0 条**（旧补丁版 6 条），`excise Dispose: ok` 3 条。
- 反编译出的 UnCompress 为干净正确的 gzip 解压 C#：MemoryStream→GZipStream(Decompress)→
  1024 缓冲循环 Read/Write→ToArray→finally 三个 `((IDisposable)x).Dispose()`→return。
  整个单方法 DLL 仅 1 个 NoteDecompilerIssue（旧版 UnCompress 自身就 10 个）。
- 残留瑕疵（非阻断）：一条重复的 `gZipStream..ctor` 调用、若干 `if (0 == 0)` 与
  `throw new OutOfMemoryException()` 注入检查残余。

## 坑（务必注意）

1. csdecomp 的选择清单若用**完整程序集**的 typedef 索引去反编译**切片 DLL**，会静默输出 0 个文件
   （日志只说 `Total types decompiled: 0`）。省略选择清单，或用分块模式自动生成的清单。
2. `.NET 10` 构建产物路径与旧版不同；定位 dll 用 `find … | grep -v /ref | head -1`，
   不要写死 `bin/Release/net10.0/`，也不要让 find 多匹配拼成多行参数。
3. shell 函数不能当作 `env` 的命令参数（`env VARS myfunc` 会报 not found）；要直接写可执行命令。
4. CI/脚本里 `cmd | tail` 会掩盖退出码，必须 `set -euo pipefail`。
5. 反编译输出带命名空间（`namespace Gallop` / `namespace StandaloneSimulator`），
   同名类（如两个 RaceUtil）必须按命名空间消歧，不能只按简单类名合并。

## 与仓库 CI 的关系

`.github/workflows/recovery719_full.yml` 在 GitHub Actions 上跑全量 26 块并行＋聚合 release；
本环境包是同一套输入的**本地单机版**，适合抢先跑机制类、做单方法调试与对照验证。两者产物口径一致。

---

内容由 AI 生成
