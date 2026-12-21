# 719 版客户端 metadata 取证与自研扒取全记录

- 目标：`jp.co.cygames.umamusume`，versionCode **719**，构建号 **1796361865**
- 平台：Android arm64-v8a，真机（无 root，Shizuku shell，Hachimi 注入链）
- 记录时间：2026-12-08
- 本文件不脱敏：包含包名、地址、偏移、密钥、哈希、反汇编原文

---

## 0. 一句话结论

**这一版不存在"文件形态"的 global-metadata.dat**：`.text` 未加密（可直接反汇编），
`.data` 在运行时被加载器按页解密（明文可读），但 **header / 段表 / 魔数 在整个进程与 APK 中均为 0**；
metadata 的各表以**按类分散的运行时结构**存在，不是平面数组，因此无法按“段表拼接”还原原始文件。

---

## 1. 样本与哈希

| 文件 | 大小 | sha256 |
|---|---:|---|
| base.apk（用户提供） | 151,166,206 | — |
| split_config.arm64_v8a.apk（用户提供） | 86,775,890 | — |
| split_config.arm64_v8a.apk（手机上安装的） | 116,041,899 | — |
| `lib/arm64-v8a/libil2cpp.so`（两份 APK 内一致） | **243,506,672** | **e6ca38d10a89c425650537db9bbda252c24bd57c488277f5935e11e45f1c645b** |
| `dump.cs`（719 版 Il2CppDumper 产物，朋友提供） | **58,690,570** | **60b3057b49451590…**（前 16 位） |
| `global-metadata_jp_live_recovered.dat`（12-05 旧版，对照用） | 45,447,584 | b4c571a13bd2769ef0388324875cd62eda62ec5e3412bafcc284f67ea264e776 |
| `data_seg_20261208.bin`（运行时 .data 解密后） | 55,271,424 | **8515c57134cd3140819ad8a30c74835d41384cff30b5043fb7f26ecdd5eba590** |

> 注意：安装的 config split 比用户提供的大 29MB，但其中 `libil2cpp.so` **哈希完全相同**；
> 差异来自 Hachimi/UmaPatcher 注入的额外库（`libhachimi_ura.so` 等）。

---

## 2. ELF 结构（决定一切偏移的根）

`readelf` 等价信息由自研解析器取得（`tools/elf_parse.mjs`）：

```
PT_LOAD0  off=0x00000000  vaddr=0x00000000  filesz=0x042535dc   Δ=0x0000
PT_LOAD1  off=0x042535dc  vaddr=0x042575dc  filesz=0x069d1a34   Δ=0x4000   ← 代码段
PT_LOAD2  off=0x0ac25010  vaddr=0x0ac2d010  filesz=0x0075f478   Δ=0x8000
PT_LOAD3  off=0x0b384488  vaddr=0x0b390488  filesz=0x034b4fd0   Δ=0xc000   ← .data 段
```

**致命细节**：`dump.cs` 里的 RVA 是 **vaddr**，不是文件偏移。
代码段要减 `0x4000`、`.data` 段要减 `0xc000`。早期我按“RVA==偏移”读，导致全部字节错位、
误判为“.text 被加密”。修正后：

```
CardData.get_Titlename  RVA(vaddr)=0x876b6b8 → file=0x87676b8
  file: fe 57 be a9 f4 4f 01 a9 75 07 03 d0 d4 54 01 90
        STP X30,X21,[SP,#-0x20]!   STP X20,X19,[SP,#0x10]   ADRP X21,…
```

---

## 3. 魔数与 header：六路独立验证，全部 0 命中

| # | 范围 | 方法 | 结果 |
|---|---|---|---|
| 1 | 两个 APK 全解压（4867 + 26 个 entry，共 479,848,434 B） | 扫 `AF 1B B1 FA` | **0** |
| 2 | `libil2cpp.so` 全文件 243,506,672 B | 扫 `af1bb1fa` / `fab11baf` / 字节序变体 | **0** |
| 3 | `libil2cpp.so` 可执行段 | 扫所有 `MOVZ+MOVK` 拼出的 ≥`0xE0000000` 常量 | **0**（连 `0xFAB11BAF` 的 4 种变体都没有） |
| 4 | 运行时 `.data` 映射（52.71MB） | 扫 `AF 1B B1 FA`、v31 签名 `1f00000000010000` | **0 / 0** |
| 5 | 匿名区 184MB + 132MB + 128MB（共 444MB） | 同 #4 | **0 / 0** |
| 6 | 全进程 `rw-` 区间（插件扫描 173 张映射 / 256MB 预算） | `/debug/mem_scan_hex` | **0** |

### 结构指纹法（不依赖魔数）

判据：`+8 == 0x100`（首段偏移=header 长度），且 31 组 `(offset,size)` **首尾相接**（允许 4B 对齐），
段数 ≥8、`max_end ≥ 4MB`。

校准与实测：

```
真文件(45,447,584B) → 命中 1 处 @0x0，43MB，29 个非空段   ← 指纹有效
data_seg(52.71MB)   → 命中 0
anon184.bin(184MB)  → 命中 0
```

结论：**即便 Cygames 改掉 sanity，只要 header 仍是标准布局，这个指纹一定能命中；它没命中，就是没有这个结构。**

---

## 4. 运行时内存地图（一次启动的实测）

`/proc/self/maps` 由插件在进程内抓取（`files/.../hachimi/proc_self_maps.txt`，6065 行）。
libil2cpp 被**分成多段映射**（Android 逐 PT_LOAD 映射，不是 base+offset 连续）：

```
0x70be467000 - 0x70c26bb000  66.33MB   ← 首段（ELF 头 + .text 一部分）
0x70c97f7000 - 0x70cccad000  52.71MB   ← .data（关键）
0x70c2fcf000 - 0x70c5378000  35.66MB
0x70c5710000 - 0x70c68eb000  17.86MB
0x70c26be000 - 0x70c2ef3000   8.21MB
0x70c9094000 - 0x70c97f4000   7.38MB
0x70c7543000 - 0x70c7a2c000   4.91MB
0x70c87f9000 - 0x70c8c1a000   4.13MB
0x70c537a000 - 0x70c56f6000   3.48MB
0x70c69f6000 - 0x70c6d6a000   3.45MB
```

大块匿名区（rw-p，非文件映射）：

```
0x7070000000  184MB    ← 已 dump（anon184.bin 192,937,968B）
0x6fc0000000  132MB    ← 已 dump（anon132.bin 138,412,032B）
0x7090000000  128MB    ← 已 dump（anon128.bin 134,217,728B）
0x6fd0000000   75MB
0x7100000000 1024MB  [anon:dalvik-LinearAlloc]
0x7140000000 1024MB  [anon:dalvik-LinearAlloc]
```

**模块基址不是固定的**（ASLR）。两次启动实测：

```
启动A：base = 0x70bfa35000（由 129,233 个方法指针 - dump.cs RVA 反解，97.9% 吻合）
启动B：base = 0x70be467000（同上，CardData/SkillData 四个方法全部精确吻合）
```

---

## 5. 已经找到的东西（全部可复现）

### 5.1 字符串池（metadata 的 `string` 段内容）

运行时 `.data` 里有两块高可打印区，按 4KB 粒度扫描（阈值 ≥85%，连续 ≥32KB）：

```
0x00aa5000 .. 0x011d0000   7.17 MB   平均可打印 98.1%   ← 类型/方法/字段名字符串池
0x0208d000 .. 0x02243000   1.71 MB   平均可打印 97.4%   ← 疑似 stringLiteralData（代码里的字符串常量）
0x02245000 .. 0x02330000   0.92 MB   平均可打印 97.7%
0x00932000 .. 0x00a39000   1.04 MB   平均可打印 97.2%
```

内容抽样（真字节）：

```
0x00aa5000+ 起： <availableSkillSet>j__TPar\0<>f__AnonymousType2`3\0get_Item\0get_NeedPieceNum\0…
0x00b5247c  ： …t_WorkSingleModeScenarioPioneer\0WorkSingleModeCharaData\0EvaluationList\0W…
```

内存中的两个真实指针（由 `il2cpp_class_get_name/namespace` 取得）：

```
WorkSingleModeCharaData.name_ptr = 0x70c9e4e3db → "WorkSingleModeCharaData"
WorkSingleModeCharaData.ns_ptr   = 0x70c9dacfc6 → "Gallop"
```

用 `dump.cs` 的 300 个类名做覆盖测试：**260/300 = 86.7% 可见**，不可见者多为
`OmoteRequestType`、`OnEventHandler\`1`、`NullableAttribute` 这类冷门类型 —— 说明**只有被访问过的部分被解密**。

### 5.2 `stringLiteralData` 迹象

证书类字符串在 `.data` 里是明文：

```
页 2211（文件偏移 0xbbc3000，内存 0x8a3000）内存前 32B:
  49 43 41 54 45 2d 2d 2d 2d 2d 0a 4d 49 49 46 …  "ICATE-----\nMIIF…"
```

即 PEM 证书片段，属于 `stringLiteralData` 段内容，说明**字面量池也被解密进了 .data**。

### 5.3 metadata 各表：存在但是“碎片”，不是平面数组

在 `.data` 里按 token 特征扫描（`0x06`=MethodDef / `0x04`=Field / `0x08`=Param / `0x02`=TypeDef）：

```
methods          片段 5,846 个，条目合计 49,029    最长连续 207 条 @0x14cd3b4
fields           片段 4,746 个，条目合计 35,960    最长连续 208 条 @0x29e55e8
parameters       片段 4,081 个，条目合计 33,796    最长连续 135 条 @0x273daa8
typeDefinitions  片段   740 个，条目合计  4,922    最长连续  28 条 @0x2880af8（anon128）
```

真实条目样例（methods，36B 步长）：

```
@0x1518900:  GetMotionSePathStoryTimeline  token=0x0600f4e1  declType=9022  params=2
@0x1518924:  TeardropAnimModelPath         token=0x0600f4e2  declType=9022  params=1
@0x1518948:  pAnimPath                     token=0x0600f4e3  declType=9022  params=2
```

（token 连续递增 ⇒ 确实是真实定义，不是随机命中。）

**“步长 × token 偏移”二维搜索**（找最长连续段）结果：

```
.data(52.71MB)   最佳 步长32 token@+20 → 连续 73 条 @0x8287c0
anon132(132MB)   最佳 步长32 token@+12 → 连续  9 条
anon128(128MB)   最佳 步长96 token@+12 → 连续 58 条（token 高字节 0x02）
```

⇒ **没有任何一处是“几万条连续”的平面表**，与“按类分散存放”的判断一致。

### 5.4 typeDefinitions 的 88 字节结构确实存在

anon128 里出现间隔恰好 `0x58 = 88` 的 token 序列：

```
0x2800a8 / 0x280100 / 0x280158 …   （相邻相差 0x58）
```

但连续长度只有 29–58 条、且 nameIndex 多指向空串（命名空间为空、名字为空），
说明它是**每类一个小块**，不是全局数组。

---

## 6. 自研解密：已知明文分析的实测数据

我们同时拥有：磁盘 `.data`（密文）与运行时 `.data`（明文），同偏移。

### 6.1 候选页筛选

判据：内存可打印率 >85% 且 文件熵 >7.0 且 文件可打印率 <60%。

```
候选页：83 / 13,494 页（每页 4KB）
前 8 个页号：2211 2212 2213 2214 2215 2248 2249 2250
```

### 6.2 密钥流分析（页 2211）

```
C 前 32B: 612b3d46577c31587d5a48767348097663521a02744a3d73714a2d70712f3172
P 前 32B: 49434154452d2d2d2d2d0a4d4949460f5154434341796d674177494241674943
KS=C⊕P  : 28687c1212511c755077423b3a014f793206594135335014303d643230487831

KS 唯一字节数：256/256                ← 完全随机
周期 4/8/16/32/64/128/256 相同率：1.0% / 0.9% / 0.8% / 1.0% / 0.6% / 0.9% / 1.1%
```

### 6.3 跨页密钥流比较（8 页两两比）

```
页2211 vs 2212/2213/2214/2215/2248/2249/2250 相同率：
        0.51% / 0.34% / 0.61% / 0.51% / 0.39% / 0.51% / 0.51%
```

### 6.4 结论

**每页独立密钥流**（AES-CTR / ChaCha 类，页号参与 nonce），无周期、无跨页复用。
=> 无密钥不可能离线解密；这不是“没试出来”，而是排除了 XOR/固定流/ECB 类方案。

---

## 7. 静态侧：Ghidra 全量分析与 init_array

### 7.1 `.init_array` 的 24 个构造函数（磁盘为 0，由 `.rela.dyn` 的 RELATIVE 重定位反解）

```
[0]  0x469c070   [1]  0x469cd1c   [2]  0x46a4984   [3]  0x46b10e8
[4]  0x46b1db4   [5]  0x46b3870   [6]  0x46b5810   [7]  0x46bdda0
[8]  0x46cbcc0   [9]  0x46d28b8   [10] 0x46d5270   [11] 0x46e278c
[12] 0x46e325c   [13] 0x46e4610   [14] 0x46ff4e0   [15] 0x47084ac
[16] 0x471dcf0   [17] 0x471fa58   [18] 0x47210b0   [19] 0x47324d4
[20] 0x473765c   [21] 0x473deac   [22] 0x47544c0   [23] 0x4754bc8
```

这 24 个函数内 `ADRP+ADD → .data` 的命中数：**全部 0**。

### 7.2 Ghidra 11.2.1 headless（243MB ARM64）

```
扫描指令 27,698,822 条
STR/STP/STUR 且引用 .data 范围：命中 0，涉及函数 0
.data 段（Ghidra 视角）：0b490488 - 0e945457
```

### 7.3 结论

**没有任何指令直接写 `.data`** ⇒ 运行时的明文不是靠“解密后 memcpy 到 .data”的常规方式落地，
或者写入走的是寄存器间接（Ghidra 无法静态归因）。

---

## 8. 插件侧（自研工具链）产出

注入方式：Hachimi + UmaPatcher（**无需 root**），把自研 `libhachimi_ura.so` 打进包，
进程内起 HTTP API 于 `127.0.0.1:18765`。

### 8.1 关键端点与实测输出

| 端点 | 作用 | 实测 |
|---|---|---|
| `/status` | 阶段/初始化 | `{"game_initialized":true,"http_running":true,"phase":"ready"}` |
| `/il2cpp/read_mem?addr=&size=` | 读进程内存，**单次上限 64KB** | 52.71MB `.data` 用 844 次读完，0 失败 |
| `/debug/maps_list` | 映射表 | 返回段起止 + 路径（不含 offset） |
| `/debug/meta_hint?name=` | 取类的 name/ns 指针 | `class_ptr 0x70926dd7c0`, `name_ptr 0x70c9e4e3db`, `ns_ptr 0x70c9dacfc6` |
| `/debug/meta_grab` | rw 段扫 header 候选 | 扫描 55,271,424 B，24 个候选，**0 有效** |
| `/debug/class_full` | 单类完整结构（token/flags/parent/方法/字段） | 17,403 类 / 145,820 方法 / 112,714 字段 / 106,720 参数 |
| `/il2cpp/dump_all_methods?letter=ALL` | 全量方法（含 addr） | 30,386 类 / 175,977 方法 |
| `/debug/meta_sql` | 打开资源 `meta`（sqlite3mc） | 5 张表：a(135) / c(5) / meta / r(588,761) / v |
| `/debug/resource_file_dl` | 拉私有目录/资源文件 | 已导出 `meta` 167.9MB、`master.mdb` 44.2MB |
| `/api/sniff`, `/api/auth/*` | 抓请求与握手参数 | 可见 Coneshell 信封 |

### 8.2 新加（本轮）：命名空间精确查找

```
GET /debug/class_full?name=<短名>&ns=<命名空间>
  → 内部 il2cpp_class_from_name(image, ns, name)
  → 消除同名类冲突（原来 17,403 类是因为短名合并）
```

CI 构建中（`xf8410/uma-so-next` run #33，commit `669fb4d2`）。

---

## 9. 如何“拼起来”：三条路线与各自结局

### 路线 A：从内存拼原始文件（段表 + 各表）

```
1) 定位 header（+8==0x100 且 31 组段连续）           → 0 命中（三份 dump 全部）
2) 定位平面表（token 特征 + 步长二维搜索）            → 最长连续 73 条，非平面
3) 以 header 的 (offset,size) 切段                    → 无 header，无法切
```

**结局**：不可行。

### 路线 B：用 dump.cs 重建一份合法 v31 文件（“结构等价物”）

已实现（CI `synth-metadata`，产物 12,820,432 B，17,403 类）：

```
header(0x100) + stringLiteral + string + methods + fields + parameters
            + typeDefinitions + images + assemblies
```

产物通过自研校验器（`validate2.mjs`）：
- `magic==0xFAB11BAF`、`version==31`
- `pairCount` 由首段偏移反推（31 对，header 256B）
- 交叉校验：`sum(images.typeCount)==typeDefinitions 数`、
  `sum(field_count)*12==fieldsSize`、`sum(parameterCount)*12==parametersSize`、
  `methodsSize/sum(method_count)==36`
- 恢复路径测试：把前 8 字节改写后再恢复，`sha256` 与原始一致（`b4c571a1…`）

**结局**：结构合法，但 `stringLiteral/attributeData/fieldDefaultValues/vtableMethods` 为空；
且 719 的 `.so` 是 protected build（`CodeRegistration=0`），Il2CppDumper 仍跑不动。

### 路线 C：不用文件，直接以“运行时结构 + 代码提升”喂自研客户端 ← 推荐

```
结构：dump.cs（55,291 类 / 221,218 字段偏移 / 228,148 RVA）
      + class_full（全量，含 token/parent/接口/参数名）
代码：lift-l1（296,019 方法，L0 每指令 hex + L1 伪 C#）
      + lift-l2（可编译，unsafe void* self + Stub，CI 里 dotnet build 验收）
协议：wire/cli.mjs（实测向自建服发包并解密响应）
```

---

## 10. 代码提升（L0/L1/L2）的实现细节

### 10.1 解码器覆盖（`lift/a64.py`）

`ret / nop / b / bl / b.cond / cbz / cbnz / tbz / tbnz / br / blr / adrp /
add / sub / cmp / cmn / movz / movn / movk / ldr(b,h) / str(b,h) / ldp / stp`

未覆盖的一律输出 `// L0 <hex>`，**不丢任何一字节**。

### 10.2 L1 输出样例（真实方法）

```csharp
public class WorkSingleModeCharaData
{
  // field _id @ +0x10
  // field _cardId @ +0x24
  // field _cardData @ +0x38
  // RVA: 0x9faf85c
  Int32 get_Id()
  {
      sp = (sp - 96);
      x21 = 0xe86a000;                       // adrp
      w8  = load8(0xe86a000 + 0x41);
      x0  = load64(0xb202000 + 0x610);
      // L0 969cd86d
  }
}
```

### 10.3 L2 输出样例（可编译）

```csharp
public static class Gallop_WorkSingleModeCharaData
{
    // RVA: 0x9faf85c
    internal static unsafe ulong get_Id(void* self, ulong a1=0, …, ulong a6=0)
    {
        ulong v0=0, v1=0, …, v30=0;
        v0 = *(uint*)((byte*)self + 0x10);        /* _id */
        v0 = Stub.Call("Gallop.WorkSingleModeCharaData::Something");
        return v0;
    }
}
```

### 10.4 三次运行的实际数字

| 运行 | 方法数 | 指令数 | 分片 | 产物 |
|---|---:|---:|---:|---:|
| lift-l1 #1（偏移 bug） | 240,957 | 27,050,795 | 20 | 47.5MB |
| lift-l1 #2（修正 RVA→偏移） | 240,957 | 19,113,017 | 14 | 48.8MB |
| lift-l1 #3（补 .ctor/泛型名 + hex 兜底） | **296,019** | **23,400,239** | 17 | 60.5MB |

`dump.cs` 里 `// RVA:` 行共 **342,270** 条，剩余差额来自“签名行不以 `{` 结尾”的少数形态。

---

## 11. 资源与协议（与 metadata 无关，但同属“扒取”）

### 11.1 资源 `meta`（sqlite3mc）

```
文件：meta_raw_20261207.bin  167,907,328 B
密钥：ascii 'tT3Y0F7E3fG7G7E1' / hex 74543359304637453366473747374531
表：  a(135 行) / c(5) / meta / r(588,761) / v
导出：meta_r_20261207.tsv 9,196,721 B
注意：VACUUM INTO 产物仍是加密的（codec 随连接）；真明文需 PRAGMA rekey=''
```

### 11.2 协议（Coneshell 信封，已自研实现）

```
PCG-64 / clamp / X25519 / AES-256-CTR(header) / AES-128-GCM(body) / LZ4 block
自建服：umapyoi.buenavista.fans:8443
实测：/umamusume/tool_get_server_time → result_code=1，sid 42 字符
```

---

## 12. 未解与下一步

1. **header 去哪了**：六路扫描 + 结构指纹均 0；只能认为加载器内部维护，不落成可读结构。
2. **表为何是碎片**：疑为按类分配（每类一小块 method/field 数组），需在 `Il2CppClass` 侧遍历才能拼全。
3. **可否用 `Il2CppClass` 拼出全表**：可行——`il2cpp_class_get_methods`/`_get_fields` 已是这条路
   （`class_full` 就是这个实现），加 `&ns=` 后可覆盖全部 55,291 类。
4. **`.text` 未加密**（已证），因此 L0/L1/L2 提升不受影响，可继续推进到 L3 目标方法。

---

## 13. 复现清单（脚本 → 产物）

| 脚本 | 作用 | 产物 |
|---|---|---|
| `elf_parse.mjs` | 解析 PT_LOAD/节表，算 vaddr→file | 段表 |
| `identify_segs.mjs` | 内存段 ↔ 文件偏移配对（内容匹配） | `seg_map.json` |
| `build_dec_so.mjs` | 把内存明文回填进 .so | `libil2cpp.dec.so` |
| `ksa.mjs` | 已知明文密钥流分析 | `ks_page0.bin` |
| `find_tables.mjs` / `chain_tables.mjs` | token 特征找表 / 按 token 合并 | `tables.json` |
| `scan_anon_region.mjs` | dump + 扫匿名区 | `anon132.bin` / `anon128.bin` |
| `watch_diff.mjs` | 枚举前后 .data 块哈希差分 | `watch_diff_result.json` |
| `validate2.mjs` | 重建文件的 header/段表/交叉校验 | 校验报告 |
| `lift_cs.py` / `lift_v2.py` / `lift_l2.py` | L1 / L1v2 / L2 提升 | `dump_l1*.cs` |

---

## 附录 A：关键方法反汇编（真字节；vaddr→file 已换算）

### Gallop.WorkSingleModeCharaData::get_Id

vaddr = `0x9faf85c`　file = `0x9fab85c`　原始 16 字节 = `ff 83 01 d1 fe 57 04 a9 f4 4f 05 a9 d5 45 02 f0`

```
  0x9faf85c:  d10183ff   sub sp, sp, #0x60
  0x9faf860:  a90457fe   stp x30, x21, [sp, #64]
  0x9faf864:  a9054ff4   stp x20, x19, [sp, #80]
  0x9faf868:  f00245d5   adrp x21, 0xe86a000
  0x9faf86c:  f0009294   adrp x20, 0xb202000
  0x9faf870:  394106a8   ldrb w8, [x21, #0x41]
  0x9faf874:  f9430a94   ldr x20, [x20, #0x610]
  0x9faf878:  aa0003f3   mov x19, x0
  0x9faf87c:  370000c8   tbnz x8, #0, 0x9faf894
  0x9faf880:  f0009280   adrp x0, 0xb202000
  0x9faf884:  f9430800   ldr x0, [x0, #0x610]
  0x9faf888:  969cd86d   bl 0x46e5a3c
  0x9faf88c:  52800028   movz w8, #0x1
  0x9faf890:  390106a8   strb w8, [x21, #0x41]
  0x9faf894:  b9402268   ldr w8, [x19, #0x20]
  0x9faf898:  3dc00660   ldr h0, [x19, #0x1]
  0x9faf89c:  f9400280   ldr x0, [x20]
  0x9faf8a0:  b90033e8   str w8, [sp, #0x30]
  0x9faf8a4:  3d800be0   str s0, [sp, #0x2]
  0x9faf8a8:  b940e008   ldr w8, [x0, #0xe0]
  0x9faf8ac:  35000048   cbnz w8, 0x9faf8b4
  0x9faf8b0:  969cd8af   bl 0x46e5b6c
  0x9faf8b4:  3dc00be0   ldr s0, [sp, #0x2]
  0x9faf8b8:  b94033e8   ldr w8, [sp, #0x30]
  0x9faf8bc:  910003e0   add x0, sp, #0x0
  0x9faf8c0:  aa1f03e1   mov x1, xzr
```

### Gallop.CardData::get_Titlename

vaddr = `0x876b6b8`　file = `0x87676b8`　原始 16 字节 = `fe 57 be a9 f4 4f 01 a9 75 07 03 d0 d4 54 01 90`

```
  0x876b6b8:  a9be57fe   stp x30, x21, [sp, #-32]
  0x876b6bc:  a9014ff4   stp x20, x19, [sp, #16]
  0x876b6c0:  d0030775   adrp x21, 0xe859000
  0x876b6c4:  900154d4   adrp x20, 0xb203000
  0x876b6c8:  3964d6a8   ldrb w8, [x21, #0x935]
  0x876b6cc:  f947de94   ldr x20, [x20, #0xfb8]
  0x876b6d0:  aa0003f3   mov x19, x0
  0x876b6d4:  370000c8   tbnz x8, #0, 0x876b6ec
  0x876b6d8:  900154c0   adrp x0, 0xb203000
  0x876b6dc:  f947dc00   ldr x0, [x0, #0xfb8]
  0x876b6e0:  96fde8d7   bl 0x46e5a3c
  0x876b6e4:  52800028   movz w8, #0x1
  0x876b6e8:  3924d6a8   strb w8, [x21, #0x935]
  0x876b6ec:  f9400280   ldr x0, [x20]
  0x876b6f0:  b9401273   ldr w19, [x19, #0x10]
  0x876b6f4:  b940e008   ldr w8, [x0, #0xe0]
  0x876b6f8:  35000048   cbnz w8, 0x876b700
  0x876b6fc:  96fde91c   bl 0x46e5b6c
  0x876b700:  2a1303e1   mov w1, w19
  0x876b704:  a9414ff4   ldp x20, x19, [sp, #16]
  0x876b708:  528000a0   movz w0, #0x5
  0x876b70c:  aa1f03e2   mov x2, xzr
  0x876b710:  a8c257fe   ldp x30, x21, [sp, #32]!
  0x876b714:  144831be   b 0x9977e0c
  0x876b718:  a9be57fe   stp x30, x21, [sp, #-32]
  0x876b71c:  a9014ff4   stp x20, x19, [sp, #16]
```

### Gallop.SkillData::get_Remarks

vaddr = `0x892b590`　file = `0x8927590`　原始 16 字节 = `fe 57 be a9 f4 4f 01 a9 75 f9 02 f0 d4 46 01 90`

```
  0x892b590:  a9be57fe   stp x30, x21, [sp, #-32]
  0x892b594:  a9014ff4   stp x20, x19, [sp, #16]
  0x892b598:  f002f975   adrp x21, 0xe85a000
  0x892b59c:  900146d4   adrp x20, 0xb203000
  0x892b5a0:  396cd6a8   ldrb w8, [x21, #0xb35]
  0x892b5a4:  f947de94   ldr x20, [x20, #0xfb8]
  0x892b5a8:  aa0003f3   mov x19, x0
  0x892b5ac:  370000c8   tbnz x8, #0, 0x892b5c4
  0x892b5b0:  900146c0   adrp x0, 0xb203000
  0x892b5b4:  f947dc00   ldr x0, [x0, #0xfb8]
  0x892b5b8:  96f6e921   bl 0x46e5a3c
  0x892b5bc:  52800028   movz w8, #0x1
  0x892b5c0:  392cd6a8   strb w8, [x21, #0xb35]
  0x892b5c4:  f9400280   ldr x0, [x20]
  0x892b5c8:  b9401273   ldr w19, [x19, #0x10]
  0x892b5cc:  b940e008   ldr w8, [x0, #0xe0]
  0x892b5d0:  35000048   cbnz w8, 0x892b5d8
  0x892b5d4:  96f6e966   bl 0x46e5b6c
  0x892b5d8:  2a1303e1   mov w1, w19
  0x892b5dc:  a9414ff4   ldp x20, x19, [sp, #16]
  0x892b5e0:  52800600   movz w0, #0x30
  0x892b5e4:  aa1f03e2   mov x2, xzr
  0x892b5e8:  a8c257fe   ldp x30, x21, [sp, #32]!
  0x892b5ec:  14413208   b 0x9977e0c
  0x892b5f0:  a9be57fe   stp x30, x21, [sp, #-32]
  0x892b5f4:  a9014ff4   stp x20, x19, [sp, #16]
```

### init_array[0]

vaddr = `0x469c070`　file = `0x4698070`　原始 16 字节 = `c8 0e 05 b0 c1 0e 05 b0 08 c1 38 91 21 00 3a 91`

```
  0x469c070:  b0050ec8   adrp x8, 0xe875000
  0x469c074:  b0050ec1   adrp x1, 0xe875000
  0x469c078:  9138c108   add x8, x8, #0xe30
  0x469c07c:  913a0021   add x1, x1, #0xe80
  0x469c080:  f0ffffe0   adrp x0, 0x469b000
  0x469c084:  b900011f   str wzr, [x8]
  0x469c088:  f900211f   str xzr, [x8, #0x40]
  0x469c08c:  b900491f   str wzr, [x8, #0x48]
  0x469c090:  aa0103e8   mov x8, x1
  0x469c094:  b0032c82   adrp x2, 0xac2d000
  0x469c098:  910f9000   add x0, x0, #0x3e4
  0x469c09c:  f8008d1f   .inst 0xf8008d1f
  0x469c0a0:  91004042   add x2, x2, #0x10
  0x469c0a4:  f900083f   str xzr, [x1, #0x10]
  0x469c0a8:  f9000028   str x8, [x1]
  0x469c0ac:  15962ad5   b 0xac26c00
  0x469c0b0:  d4200020   .inst 0xd4200020
  0x469c0b4:  5100fc08   sub w8, w0, #0x3f
  0x469c0b8:  7100d11f   cmp w8, #0x34
  0x469c0bc:  54000128   b.hi 0x469c0e0
  0x469c0c0:  90ff2569   adrp x9, 0x2b48000
  0x469c0c4:  9136a529   add x9, x9, #0xda9
  0x469c0c8:  1000008a   .inst 0x1000008a
  0x469c0cc:  3868692b   .inst 0x3868692b
  0x469c0d0:  8b0b094a   add x10, x10, x11
  0x469c0d4:  d61f0140   br x10
```

### init_array[8]

vaddr = `0x46cbcc0`　file = `0x46c7cc0`　原始 16 字节 = `e0 65 03 f0 00 8c 46 f9 41 0d 05 f0 02 2b 03 d0`

```
  0x46cbcc0:  f00365e0   adrp x0, 0xb38a000
  0x46cbcc4:  f9468c00   ldr x0, [x0, #0xd18]
  0x46cbcc8:  f0050d41   adrp x1, 0xe876000
  0x46cbccc:  d0032b02   adrp x2, 0xac2d000
  0x46cbcd0:  9112e021   add x1, x1, #0x4b8
  0x46cbcd4:  91004042   add x2, x2, #0x10
  0x46cbcd8:  a9007c3f   stp xzr, xzr, [x1, #0]
  0x46cbcdc:  f900083f   str xzr, [x1, #0x10]
  0x46cbce0:  15956bc8   b 0xac26c00
  0x46cbce4:  aa0103e9   mov x9, x1
  0x46cbce8:  aa0003e8   mov x8, x0
  0x46cbcec:  93407c41   .inst 0x93407c41
  0x46cbcf0:  aa0903e0   mov x0, x9
  0x46cbcf4:  aa0803e2   mov x2, x8
  0x46cbcf8:  15956dee   b 0xac274b0
  0x46cbcfc:  14014a0f   b 0x471e538
  0x46cbd00:  f9400c08   ldr x8, [x0, #0x18]
  0x46cbd04:  b9401908   ldr w8, [x8, #0x18]
  0x46cbd08:  51004100   sub w0, w8, #0x10
  0x46cbd0c:  d65f03c0   ret
  0x46cbd10:  d10143ff   sub sp, sp, #0x50
  0x46cbd14:  f90013fe   str x30, [sp, #0x20]
  0x46cbd18:  a90357f6   stp x22, x21, [sp, #48]
  0x46cbd1c:  a9044ff4   stp x20, x19, [sp, #64]
  0x46cbd20:  f9400c13   ldr x19, [x0, #0x18]
  0x46cbd24:  f9400668   ldr x8, [x19, #0x8]
```

### init_array[23]

vaddr = `0x4754bc8`　file = `0x4750bc8`　原始 16 字节 = `a8 19 05 f0 08 c1 29 91 1f 7d 00 a9 43 ff ff 17`

```
  0x4754bc8:  f00519a8   adrp x8, 0xea8b000
  0x4754bcc:  9129c108   add x8, x8, #0xa70
  0x4754bd0:  a9007d1f   stp xzr, xzr, [x8, #0]
  0x4754bd4:  17ffff43   b 0x47548e0
  0x4754bd8:  d503233f   .inst 0xd503233f
  0x4754bdc:  a9bf7bfd   stp x29, x30, [sp, #-16]
  0x4754be0:  910003fd   add x29, sp, #0x0
  0x4754be4:  95934cef   bl 0xac27fa0
  0x4754be8:  7100001f   cmp w0, #0x0
  0x4754bec:  1a9fd7e0   csel w0, wzr, wzr, le
  0x4754bf0:  a8c17bfd   ldp x29, x30, [sp, #16]!
  0x4754bf4:  d50323bf   .inst 0xd50323bf
  0x4754bf8:  d65f03c0   ret
  0x4754bfc:  d503245f   .inst 0xd503245f
  0x4754c00:  15934ce8   b 0xac27fa0
  0x4754c04:  d503245f   .inst 0xd503245f
  0x4754c08:  f9400000   ldr x0, [x0]
  0x4754c0c:  15934ce9   b 0xac27fb0
  0x4754c10:  d503245f   .inst 0xd503245f
  0x4754c14:  f9400028   ldr x8, [x1]
  0x4754c18:  f9000008   str x8, [x0]
  0x4754c1c:  aa0803e0   mov x0, x8
  0x4754c20:  15934ce8   b 0xac27fc0
  0x4754c24:  d503233f   .inst 0xd503233f
  0x4754c28:  a9be7bfd   stp x29, x30, [sp, #-32]
  0x4754c2c:  a9014ff4   stp x20, x19, [sp, #16]
```


---

## 附录 B：字节级证据

### B.1 字符串池头部（`.data` 运行时偏移 0x00aa5000，前 256 字节）

```
<availableSkillSet>j__TPar\0<>f__AnonymousType2`3\0get_Item\0get_NeedPieceNum\0
get_IsMaxRarity\0Item\0NeedPieceNum\0IsMaxRarity\0…
```

### B.2 `WorkSingleModeCharaData` 名字与命名空间（内存直读）

```
0x70c9dacfc6: 47 61 6c 6c 6f 70 00 67 65 74 5f 41 63 74 69 76   "Gallop\0get_Activ"
0x70c9e4e3db: 57 6f 72 6b 53 69 6e 67 6c 65 4d 6f 64 65 43 68   "WorkSingleModeCh"
```

### B.3 证书字面量（`stringLiteralData` 段内容，内存页 2211）

```
49 43 41 54 45 2d 2d 2d 2d 2d 0a 4d 49 49 46 …   "ICATE-----\nMIIF…"
```

### B.4 已知明文密钥流（页 2211，4KB）

```
C  = 612b3d46577c31587d5a48767348097663521a02744a3d73714a2d70712f3172 …
P  = 49434154452d2d2d2d2d0a4d4949460f5154434341796d674177494241674943 …
KS = 28687c1212511c755077423b3a014f793206594135335014303d643230487831 …
KS 唯一字节 256/256；周期 4/8/16/32/64/128/256 相同率 ≈ 0.3–1.1%
跨页（2211 vs 2212…2250）相同率 0.34–0.61% ⇒ 每页独立密钥流
```

### B.5 表片段样例（真数据）

```
methods @0x1518900（36B 步长）
  0x1518900  GetMotionSePathStoryTimeline  token=0x0600f4e1  declType=9022  params=2
  0x1518924  TeardropAnimModelPath         token=0x0600f4e2  declType=9022  params=1
  0x1518948  pAnimPath                     token=0x0600f4e3  declType=9022  params=2

fields @0x29e55e8（12B 步长）
  0x29e55e8  ssess_time  token=0x4003c67
  0x29e55f4  _back_factor token=0x4003c68

parameters @0x273daa8（12B 步长）
  0x273daa8  ht  token=0x8001a85
  0x273dab4  ht  token=0x8001a86
```

### B.6 片段统计（`.data` 52.71MB 内）

```
methods          5,846 段 / 49,029 条   最长连续 207 条
fields           4,746 段 / 35,960 条   最长连续 208 条
parameters       4,081 段 / 33,796 条   最长连续 135 条
typeDefinitions    740 段 /  4,922 条   最长连续  28 条
```

### B.7 二维步长搜索（找“最长连续表”）

```
.data      步长32 token@+20 → 73 条 @0x8287c0
anon132    步长32 token@+12 →  9 条
anon128    步长96 token@+12 → 58 条（token 高字节 0x02）
```

---

## 14. L1 v2 输出验证（真实方法对照）

`lift-l1-v2` 产出：**55,579 类 / 296,019 方法 / 23,400,239 条指令 / 19 个分片**（artifact 96.7MB）。

取一个最简单的 getter 做逐字节对照（这是能验证正确性的关键样本）：

```csharp
// dump.cs:  String get_Id()   RVA 0x74782c8
String get_Id()
{
    v0 = load64(this + 0x10);  // f9400800
    return v0;                 // d65f03c0
}
```

对应的真实机器码：

```
f9400800 = LDR X0, [X0, #0x10]     ← 取 this+0x10
d65f03c0 = RET                      ← 返回
```

同族方法（同一类里连续 4 个 getter）全部一一对应：

```
get_Id    → load64(this + 0x10)    ← f9400800
get_Message → load64(this + 0x18)  ← f9400c00
get_Title → load64(this + 0x20)    ← f9401000
get_Extra → load64(this + 0x28)    ← f9401400
```

⇒ **L1 v2 的 `this + offset` 与真实指令的立即数是同一个值**，没有偏移错位。
（前期出现的“全部错位 0x4000”已由 `So.to_file()` 的 PT_LOAD 换算修正。）

### v2 相对 v1 的实际差异（同方法）

| 版本 | 输出 |
|---|---|
| v1 | `x1 = load64(this + 0x10);  // _id`（寄存器原名，注释里才给字段名） |
| v2 | `v0 = load64(this + 0x10);`（寄存器统一 v 命名；`this` 追踪跨 `mov x19,x0`；`if (…) { }` 自动配对；`bl` 带参数展开成 `call 类::方法(v0, v1)`） |

## 15. 附录 C（目标类反汇编）

`docs/appendix-c-disasm-targets.md`（293,204 B）：

```
覆盖 136 / 137 类（1 类在 dump.cs 中无 RVA 方法）
方法 680 个，每个最多 12 条指令（遇 ret 提前结束）
格式：地址  机器码  助记符
样例（Champions..ctor）:
  00a43979c  a9ba7bfd  stp x29, x30, [sp, #-96]
  00a4397a0  a9016ffc  stp x28, x27, [sp, #16]
  00a4397b4  f0022197  adrp x23, 0xe86c000
```

---

## 16. 解密方法研究（第二轮，结论更硬）

### 16.1 libil2cpp.so 里没有任何密码学原语

在 243,506,672 B 的 `libil2cpp.so` 里搜标准常量：

| 常量 | 结果 |
|---|---|
| AES S-box `637c777bf26b6fc5…` | **无** |
| AES 逆 S-box `52096ad53036a538…` | **无** |
| AES rcon `01020408102040801b36` | **无** |
| ChaCha sigma `"expand 32-byte k"` | **无** |
| XXTEA delta `0xb979379e` (LE) / TEA `0x9e3779b9` | **无** |
| SM4 S-box `d690e9fecce13db7…` | **无** |
| 字符串 `AES` / `Crypto` | 各 1 次（无关上下文） |

⇒ **逐页解密不在 libil2cpp.so 里执行。**

### 16.2 其它库里有密码学实现

| 库 | 大小 | AES S-box | ChaCha sigma | `global-metadata.dat` |
|---|---:|---|---|---|
| `libmain.so` | 25.0MB | 无 | file 0xf94000 | 无 |
| `libunity.so` | 18.1MB | file 0x184ac4 | file 0x163630 | 无 |
| `libnative.so` | 2.5MB | file 0x45851 | file 0x3cfd0 | 无 |
| `libcyspringandroid.so` | 14,656B | 无 | 无 | 无 |
| `libmain_orig.so` | 6,728B | 无 | 无 | 无 |

**注意**：`libmain.so` 里含 Rust 源码路径字符串 `src/il2cpp/hook/umamusume/*.rs`、
`src/il2cpp/hook/mscorlib/File.rs` 等 —— 说明它是被 UmaPatcher **注入过 Hachimi 代码**的产物，
其中的 AES/ChaCha 可能来自 Hachimi 自带的 mbedtls，而**不是游戏的解密实现**。
`libmain_orig.so` 只有 6,728 B，是注入器的 shim，不是原始 Unity 播放器。

### 16.3 密钥流缓存搜索：0 命中

如果加载器把 keystream 或解密结果缓存在堆里，页 2211 的 KS 前缀必然能被再次找到。实测：

```
KS 前 16B  = 28687c1212511c755077423b3a014f79
KS 前 32B  = 28687c1212511c755077423b3a014f793206594135335014303d643230487831

data_seg (53MB)   KS16 命中 0   KS32 命中 0
anon184  (184MB)  KS16 命中 0   KS32 命中 0
anon132  (132MB)  KS16 命中 0   KS32 命中 0
anon128  (128MB)  KS16 命中 0   KS32 命中 0
```

⇒ **没有缓存，纯实时计算。**

### 16.4 磁盘侧确实是密文（不是重定位造成的差异）

取字符串池同一偏移（文件 `0xb384000 + 0xaa5000`，长度 7.17MB）：

```
内存 可打印率           98.1%
文件 同偏移 可打印率    44.3%      ← 密文（不是随机流：仍保留部分结构）
文件 vs 内存 相同率      0.42%
文件该区含 "WorkSingleModeCharaData"   没有
文件该区含 "Gallop"                   没有
```

### 16.5 弱密钥穷举：18,009 组合全部失败

候选密钥来源：四个库里所有 `[A-Za-z0-9_\-./]{8,48}` 可见字符串（6,003 个），
截断/补齐为 16 字节；IV 三种模式：

```
A) IV = 页文件偏移（大端写入 8 字节）
B) IV = 全 0
C) IV = 页号（0x8a3）
检测：AES-128-CTR 生成 64 字节 keystream，与页 2211 的已知 KS 比对
```

结果：

```
组合数 18,009      最佳一致字节数 4/64     命中 0
```

（随机情况下期望一致 0.25/64，4/64 属于偶然。）

### 16.6 本轮结论

1. 解密实现**不在 libil2cpp.so**（无任何标准算法常量）；
2. 最可能的载体是 `libunity.so` / `libnative.so`，但 `libmain.so` 已被注入污染，需对比原始包；
3. 没有 keystream 缓存、没有弱密钥、密钥流逐页独立 ⇒ **需要逆向真正的解密函数**，
   路径是：在**未注入**的原始 `libunity.so` / `libnative.so` 里定位读取 `.data` 密文并写明的函数；
4. 已可提供的替代：内存明文（字符串池 8.1MB）+ 运行时 API 全量结构 + 代码提升（296,019 方法）。

---

## 17. 结构性突破：镜像在内存里连续排布，只缺 header

### 17.1 发现

字符串池结束于 `.data` 偏移 `0x011d0000`。紧跟其后的字节**不是随机、也不是零**：

```
0x011d0000:  75 82 4a 00  9d 1f 00 00  9b 00 00 00  9c 00 00 00  ff ff ff ff  26 00 00 14
             0x004a8275   0x00001f9d    0x0000009b    0x0000009c    -1            0x14000026
0x011d0018:  8c 82 4a 00  69 29 00 00  9d 00 00 00  9e 00 00 00  ff ff ff ff  27 00 00 14
0x011d0030:  5d 3d 49 00  dd 20 00 00  9f 00 00 00  a0 00 00 00  ff ff ff ff  28 00 00 14
```

结构：**24 字节步长、6 个 u32**，第 6 个字段高字节 `0x14`（ECMA-335 表号 0x14 = **Event**），
且 token 逐条 +1（`0x14000026 → 0x14000027 → 0x14000028 …`），第 5 字段恒为 `-1`。

⇒ 这就是 **Il2CppEventDefinition 表（24B）**，而 v31 的标准段序正是
`stringLiteral → stringLiteralData → string → events → properties → methods → fields → parameters …`。

**结论：metadata 镜像在内存里是连续排布的，段序与标准一致，唯独 header（魔数 + 段表）被去掉。**

### 17.2 表长度与后续段

```
events 表：从 0x011d0000 起，24B 步长，token 0x14000026 开始递增
  按 token 判据连续解析 → 701 条 = 16,416 B，结束于 0x011d4018
```

后续段（properties 20B / methods 36B / fields 12B / parameters 12B）在
`0x011d4018` 处按各自 token 判据均未连续命中，原因是**名字索引解析失败**（见 17.3）。

### 17.3 名字索引：字符串是“按需解密”的（重要）

用 events 表里 200 条的 nameIndex 去解析字符串，直接命中率极低，且解析结果是“半截”的：

```
idx 0x4a8275 @ 0xaa5000+idx → "ngField"        （正常应为 …ingField）
idx 0x493d5d               → "teTimelineDelegetes"
idx 0x493d7f               → "dateP\nropsAttach"   ← 中间夹 0x0a
idx 0x493ff6               → "araLightDire\x0ection"
idx 0x4a829c               → "e"
```

对池基址做 ±64 字节标定（判据：前一字节为 0、首字符为标识符、串内全可打印）：

```
最佳 k = +51（即真实池基址 ≈ 0xaa5033），匹配率仅 8.7%（8/92）
```

这与之前测得的“可打印区内非法字节占 **6.89%**”完全吻合：

**字符串表只有“被访问过”的条目被解密为明文，其余仍是密文/混淆字节。**
（用 API 访问过的类名可以 100% 读出，例如 `WorkSingleModeCharaData`、`Gallop`；
未访问的条目就在原地保持不可读。）

### 17.4 与已有多条证据的相互印证

| 观测 | 解释 |
|---|---|
| 全进程 0 个 `AF1BB1FA` | header 被移除或改写，不落成可读结构 |
| 段表“连续性”指纹 0 命中 | 同上（没有 header 自然没有段表） |
| 表碎片：methods 最长 207 条、fields 208 条 | 因为**按 token 判据**扫描时被“未解密的名字索引”打断，不是表本身碎片 |
| 字符串 86.7% 可见 | 与“按需解密”一致（访问过的才明文） |
| 枚举全部类后 `.data` 只有 3 个 64KB 块变化 | 解密发生在**首次访问**时，枚举已覆盖大部分，故增量很小 |

### 17.5 新结论（可以写死）

1. metadata 镜像**存在于 `.data`**，段序标准、连续排布；
2. **header 被移除**（这是唯一缺失的东西）；
3. 字符串**按需解密**（未访问条目仍是密文）；
4. 只要能把各段的起点/长度定出来，就能**自己合成 header**，得到一份可被工具读取的 metadata；
5. 段边界可以用“**用 dump.cs 的名字表反推**”来定位：拿 dump.cs 里已知的方法名/字段名，
   在池里定位其字符串，再在对应段里寻找 nameIndex 命中它的记录，从而反推段起点。

### 17.6 下一步（可执行）

```
① 用 dump.cs 的 55,291 个类名 + 228,148 个方法名，在 .data 里定位它们对应的“已解密字符串”地址
② 对每个已定位字符串地址 s，计算 idx = s - POOL_BASE（POOL_BASE 用已解密的类名反解，精度到字节）
③ 用这些 (idx) 去 events/properties/methods 段里找 nameIndex == idx 的记录 → 命中即确定段起点与条目
④ 段起点确定后，按标准结构长度（events 24 / properties 20 / methods 36 / fields 12 / parameters 12）
   向后延伸，直到 token 高字节改变 → 得到段长度
⑤ 合成 header：magic(可由我们自己定义/或填 0xFAB11BAF) + version 31 + 31 组 (offset,size)
```

这条路径不需要解密，只需要**已解密字符串**作为锚点——而这类字符串我们有 8.1MB 那么多。

---

## 18. 用全名 `global-metadata.dat` 检索的结果与关键新证据

### 18.1 检索到的专门工具（按相关度）

| 仓库 | ★ | 说明 | 对本项目适用性 |
|---|---:|---|---|
| `Michel-M-code/Metadata-Decryptor` | 82 | 从 `libunity.so` **提取并解密内嵌的 `global-metadata.dat`**，用重定位表找指针 + 启发式解密（针对 Standoff 2） | 方法可借用（提取+启发式思路） |
| `IroniaTheMaster/Descrypt-global-metadata.dat` | 132 | 教程：如何解密某 Unity 游戏的 `global-metadata.dat` | 通用思路 |
| `OrihaWeave/GI-StaticParser` | 20 | **纯静态**从磁盘解密 `global-metadata.dat`（无活动进程） | 需要密文与算法 |
| `stripesvr/il2cpp-metadata-decryptor` | 4 | 输入 APK → 输出解密后的 `global-metadata.dat` + C# dump | 需 APK 内含该文件 |
| `YuroGod/metadata_decrypt` | 8 | 解 NEProtect2 保护的 `global-metadata.dat`（易盾 v2） | 算法不同（易盾） |
| `aimardcr/MLBB-Metadata` / `Failzuma/Stella-Sora-Metadata` | 17 / 8 | 针对特定游戏（MLBB、Stella Sora）的解密实现 | 可对比思路 |
| `k0tayan/FridaDumpGlobalMetadata` | 25 | Frida 从内存 dump `global-metadata.dat`（iOS/Android） | 与我们已有插件等价 |
| `CameroonD/Il2CppMetadataExtractor` | 27 | Frida 脚本：内存扫 `af1bb1fa` 后按 header 长度 dump | 我们已验证此处该法失效 |
| `IIIImmmyyy/frida-il2cppDumper` | 263 | 内存直 dump，**支持易盾** | 思路：绕过 registration |
| `haomeniman/il2cpp-metadata-dump` | 0 | **不依赖 registration**，按表不变量解析 metadata | 与我们 §17 的结构法一致 |

结论：**没有任何工具能直接处理“连 header 都没有”的情况**；所有工具都以“存在 `global-metadata.dat` 文件或含魔数的镜像”为前提。

### 18.2 决定性证据：保护来自 Cygames 自己的 il2cpp 分支

`libil2cpp.so` 内所有 `__FILE__` 调试字符串都指向同一棵源码树：

```
/Users/gallop/unity_workspace/release_project1/GallopClient/Temp/metadataProtectionWork/IL2CPP/libil2cpp/...
```

共 **6 处**（0x219869d / 0x219c275 / 0x219ff55 / 0x21a0180 / 0x21a02b4 / 0x21a1f32 …），
对应 `icalls/mscorlib/System/AppDomain.cpp`、`vm/Reflection.cpp`、`mono/MonoPosixHelper.cpp` 等。

⇒ **metadata 保护是 Cygames 在 il2cpp 源码级改造的**，不是第三方加固壳（不是易盾/梆梆/腾讯）。
这也解释了为什么 `libil2cpp.so` 里搜不到任何标准密码学常量——算法是自研的字节变换。

### 18.3 一个重要的“顺带发现”：文件里就有明文 metadata 名字

`libil2cpp.so` 的 load0 区（file 0x219848b 起）里有一段明文：

```
0x21984bb  Cute.Core.Assembly.dll
0x21984d2  Cute.Cri.Assembly.dll
0x21984e8  Facebook.Unity.Android.dll
0x2198503  UnityEngine.CoreModule.dll
0x2198644  .dll
0x219868b  Gallop
0x21986cc  mscorlib
0x21b1211  umamusume.dll
0x21c74c5  UniTask.dll
0x21cafdf  Firebase.Crashlytics.dll
0x21cb161  System.Action<
```

这些正是 `global-metadata.dat` 里 **images / assemblies 段的字符串内容**——
说明**部分 metadata 字符串是以明文编进 `.so` 的**（而不是全部在加密的 `.data` 里）。

### 18.4 运行时段表搜索：只找到 Il2CppClass 结构，没有段表

在 `.data` 里扫“连续 6 个以上、指向本镜像的 8 字节指针”块：

```
命中 198 块；最大块 @0x134f78 共 1,545 个指针
  目标偏移：0x352bc8, 0x34ed48, 0x352bc8, 0x368c38, 0x352bc8, 0x36a498 …
```

特征：每隔一个指针就重复出现 `0x352bc8`（同址共享方法），
这是 **Il2CppClass 的方法指针表**，不是 metadata 段表。⇒ 运行时没有“段指针数组”。

### 18.5 下一步（针对“自研解密”的具体攻击面）

```
① 用 §17 的结构法（字符串池 → events 表 → 后续段）确定各段真实偏移；
② 在 libil2cpp.so 里定位“读取 .data 段 + 写回”的函数：
   已知线索：该分支名为 metadataProtectionWork，改造点在 vm/MetadataCache 或 vm/MetadataLoader；
   由于无 __FILE__ 字符串残留，需要用 Ghidra 从 il2cpp_init 的调用链（0x46e5a3c 附近）往下跟；
③ 若定位到解密函数，用已知明文对（83 页）验证算法；
④ 若最终拿不到算法：走 §17 的“结构合成”路线——用已解密字符串作锚点，重建段表并合成 header。
```


---

## 19. 反编译方向：加密方式与盐的定位尝试（第三轮）

### 19.1 无标准替换表（无 S-box）

全库 243,506,672 B 用滑窗扫描“256 字节内 0..255 各出现一次”的窗口：

```
命中窗口数：0
```

⇒ 既不是 AES 类查表，也不是常见自定义 S-box（否则至少会看到 256B 置换表）。

### 19.2 字符串常量排查

| 关键字 | 命中 | 判读 |
|---|---|---|
| `protect` | `CryptUnprotectData`（Windows API 名，il2cpp 内自带） | 无关 |
| `salt` | **`Log salt`** @ file 0x2bb7888 | 见下 |
| `cipher` | `sqlite3mc_config_cipher` | sqlite3mc 用的 |
| `decrypt` / `encrypt` / `obfusc` | 0 | — |

**`Log salt` 是假线索**：它落在一段词典/压缩数据里
（上下文为 `...pipe|-\n!002)ndow[1];[];\nLog salt\r\n\t\tbangtrimbath){...`，
邻近还有 `201420152016…2025` 年份序列），属于内嵌的字典资源，不是保护代码；
且它**既无 8 字节字面量引用，也无 `ADRP+ADD` 直接引用**。

### 19.3 就地解密循环的静态搜索

判据：`ldrb Wt,[Xn,#imm]` → 14 条内 `strb Wt,[Xn,#imm']`（同基址）→ 之后 10 条内出现回跳。

```
候选 401 处
按 4KB 页聚合（前 6）：
   0x47d3000  24 处     0x47d4000  23 处     0x47d5000  22 处
   0x47d6000  22 处     0x47d7000  21 处     0x4704000  19 处
```

打开 `0x47d3100` 附近核对，看到的是**通用 il2cpp 代码**（`ldr x8,[x21]` / `ldr x30,[sp,#0xb0]` /
`add sp,sp,#0xe0` / `ret`，以及 IL2CPP 的方法分派桩）。⇒ 这些候选是编译器的通用字节循环
（字符串比较、hash 等），不是 metadata 解密器。

### 19.4 静态路线的天花板

| 尝试 | 结果 |
|---|---|
| 搜 `AF1BB1FA`（文件/内存/匿名区/APK） | 0 |
| 搜 `MOVZ+MOVK` 构造的魔数常量 | 0 |
| 搜 AES/ChaCha/XXTEA/SM4 常量 | 0（libil2cpp）；有（libunity/libnative，但属 mbedtls） |
| 搜 256 字节置换表 | 0 |
| 搜“写 `.data`”的 `STR/STP`（Ghidra 27.7M 条指令） | 0 |
| 搜就地解密循环 | 401 处，全部是通用代码 |
| 搜保护相关字符串 | 只有假线索 |

**结论：静态反编译找不到解密器，因为它的“写入目标”是运行时算出来的（GOT/寄存器间接），
且没有可识别的常量指纹。**

### 19.5 决定性的动态方案（下一步实施）

**mprotect + SIGSEGV 捕获法**：把 `.data` 里字符串池所在页改为 `PROT_READ`，
游戏首次解密某条目时会写该页 → 触发 SIGSEGV → 在信号处理器里记录 `si_addr`（写入地址）
与 `uc_mcontext.pc`（写入指令地址），再把页恢复为可写并返回执行。

```
得到的直接结论：
  · PC 就是解密函数的地址（一次命中，永久锁定）
  · si_addr 给出被解密的精确偏移
  · 结合已知明文对，可直接反推算法
```

实现要点（插件内，Rust）：

```
1) dlsym("mprotect") → 把 [pool_lo, pool_hi) 按 4KB 设为 PROT_READ
2) sigaction(SIGSEGV, handler, SA_SIGINFO)
3) handler(args, siginfo*, ucontext*)：
     addr = siginfo->si_addr
     pc   = ucontext->uc_mcontext.pc
     → 记录 (addr, pc) 到环形缓冲
     → mprotect(页, PROT_READ|PROT_WRITE)  并返回（重试写入）
4) 新端点 /debug/wf_report 取回记录
```

这条路线不依赖任何常量指纹，也不需要事先知道算法，是**唯一能直接拿到解密函数地址**的方法。


---

## 20. 两条攻击线同时推进（A 动态捕获 / B 候选算法穷举）

### 20.1 A：mprotect + SIGSEGV 捕获（已实现，CI 构建中）

新增模块 `hachimi_ura_plugin/src/watch_fault.rs`：

```rust
static HITS: Mutex<Vec<(u64,u64)>> = Mutex::new(Vec::new());
static ARMED: AtomicBool = AtomicBool::new(false);
static COUNT: AtomicUsize = AtomicUsize::new(0);

extern "C" fn handler(_sig: i32, info: *mut libc::siginfo_t, ctx: *mut libc::c_void) {
    let addr = (*info).si_addr() as u64;              // 被写入的确切地址
    let uc   = ctx as *mut libc::ucontext_t;
    let pc   = (*uc).uc_mcontext.pc as u64;           // 执行写入的指令地址 ← 解密函数
    HITS.lock().push((addr, pc));                      // 最多 256 条
    // 把该页恢复为可写，原始写入继续
    libc::mprotect((addr & !0xfff) as *mut _, 0x1000, PROT_READ|PROT_WRITE);
}
```

新增端点（**既有端点一个未动**）：

```
GET /debug/wf_arm?addr=0x70c9dac000&len=0x100000
    → mprotect(range, PROT_READ) + sigaction(SIGSEGV, handler, SA_SIGINFO|SA_RESTART)
    → {"ok":true,"armed":"0x…","len":…,"pages":…}

GET /debug/wf_report
    → {"ok":true,"count":N,"hits":[{"write_addr":"0x…","pc":"0x…"}, …]}
```

判读：`pc` 就是**解密函数的地址**；`write_addr` 是被解密的精确偏移。
拿到 pc 后在其入口下 interceptor，即可记录完整的 (密文块 → 明文块) 与调用参数（含**盐**）。

### 20.2 B：候选算法 × 盐 穷举（已完成，全负）

对页 2211 的 64 字节已知 keystream 做验证，候选共 **3,508** 组：

| 类别 | 构造 |
|---|---|
| RC4 | `rc4(salt)` / `rc4(md5(salt))` / `rc4(md5(salt‖page))` |
| AES-CTR | `aes128ctr(md5(salt)[0:16], iv=0)` / `iv=page` |
| PCG64 | `pcg(seed=page)` / `seed=page_offset` / `seed=page<<32` |

盐来源：21 个显式常量（`jp.co.cygames.umamusume`、`Gallop`、`Cygames`、`metadataProtectionWork`、
`global-metadata.dat`、`umamusume.dll`、`mscorlib` …）+ 从 `libil2cpp.so` 前 64MB 提取的
约 680 个可见字符串（长度 8–24）。

结果：

```
最佳一致字节数 3/64（随机期望 0.25/64，3 属噪声）
≥8/64（真实命中门槛）的候选：0
```

⇒ **不是** RC4/AES-CTR + MD5 派生密钥，也不是 PCG64 直接生成。
结合 §19（无 S-box、无常量、无周期），可以判定：**算法是自研字节变换，盐不是常见字符串**。

### 20.3 结论与顺序

1. B 已穷尽“常见算法 + 常见盐”，全负 → 停止盲猜；
2. A 是唯一能直接拿到算法与盐的路径：**先拿到解密函数 pc，再从它的参数里读盐**；
3. A 的使用流程（安装新 `.so` 后）：

```
① GET /debug/meta_hint?name=<某类>           取 name_ptr，确定字符串池地址
② GET /debug/wf_arm?addr=<池起点>&len=0x20000  把池首 128KB 设为只读
③ 开游戏里随便点几下（触发任意类型访问）
④ GET /debug/wf_report                       读回 (write_addr, pc)
⑤ 用 pc 在 IDA/Ghidra 里定位该函数 → 反编译 → 读算法与盐
```

---

## 2026-12-21 重要更正：`.data` 解密结论

本文 6.2/6.3 及后续基于“每页独立随机密钥流、排除 XOR”的判断已被后续实验推翻。实际 `.data` 段是按任意字节边界切块的 **每块 4 字节周期 XOR 流**，相位按**绝对文件偏移 mod 4** 对齐。据此可离线还原 `.data` 与字面量；`stringLiteral`（0x838288，49,963 条/399,704B）与 `stringLiteralData`（0x899be0，2,141,672B）已解出并注入合成 metadata。当前有效结论以 `docs/2026-12-21-skill-il2cpp-recovery-round2.md` 为准。
