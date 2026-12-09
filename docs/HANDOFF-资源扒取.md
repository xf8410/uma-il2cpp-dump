# 赛马娘（Uma Musume JP 2.33.5 / versionCode 719）资源扒取 · 交接文档

> 目的：任何模型/任何人拿到这份文档，能在**不重复踩坑**的前提下继续。
> 所有数字都是实机实测，不是推测；推测的地方我会标「待验证」。

---

## 0. 一句话现状

**格式已全部破解，只差一个 64 位整数（每个 bundle 的解密 key），它存在 manifest 的 sqlite3mc 数据库里。**

---

## 1. 目标

1. 全量导出游戏美术：3D 模型（Mesh）、骨骼、贴图（Texture2D/Sprite）、动画（AnimationClip）、音频（AudioClip）
2. 用自研客户端复用官方流程（不是重写渲染器）
3. 顺带解锁：manifest/master.mdb 的 sqlite3mc 读取

---

## 2. 已确认的事实（可复现）

### 2.1 环境

```
游戏包名 jp.co.cygames.umamusume   版本 2.33.5 / versionCode 719 / build 1796361865
Unity 2022.3.62f2   IL2CPP   arm64-v8a
libil2cpp.so 243,506,672 B  sha256 e6ca38d10a89c425650537db9bbda252c24bd57c488277f5935e11e45f1c645b
libunity.so  18,998,216 B
libmain.so   6,728 B（官方就是这么小）
```

### 2.2 资源分布在三处

| 位置 | 内容 | 状态 |
|---|---|---|
| APK `assets/bin/Data/*`（4,089 个文件，442MB） | **明文** SerializedFile；但实测只有 Mesh×1、Texture2D×35、Sprite×103 —— 基本是 UI 骨架（GameObject 480,964 / RectTransform 480,404 / SpriteAtlas 394,351 / MonoBehaviour 578,193） | 已能解析 |
| CDN `assetbundles/<2位>/<32位名>` | UnityFS + LZ4 + **XOR 加密**；样本 3,705 个，压缩 127.2MB，**解压后 574.9MB**，4,600 个 CAB 节点，最大 4.12MB | 卡在 key |
| 游戏私有 `files/meta`（manifest） | sqlite3mc 加密的清单，含每个 bundle 的 key | 卡在 sqlite3mc |

### 2.3 UnityFS 容器（已破解）

```
header（大端）
  0..7   "UnityFS\0"
  8      format u32 (本作 = 8)
  后面是 version / unityVersion 字符串（终止方式不标准，别靠它定位）
  ★ 可靠锚点：在 20..96 之间找 u64 == 文件长度，那就是 size 字段
     size 之后依次：compInfoSize u32, uncompInfoSize u32, flags u32, headerEnd = sizeOff+20
  flags 0x243 = 0x200(16字节对齐) + 0x40(blocks+目录合并) + 0x03(LZ4HC)；本作没有 0x400(官方加密位)
infoStart = align16(headerEnd)
info 用标准 LZ4 block 解压 → 得到 blocksInfo：
  16B hash | blockCount u32 | 每块 (uSize u32, cSize u32, flags u16) | nodeCount u32 |
  每个 node: offset i64, size i64, flags u32, path cstring
dataStart = align16(infoStart + compInfoSize)
```

**实测样本**（文件 2178 B）：
```
compInfo 65 → uncompInfo 91；1 块 uSize=5728 cSize=2034；1 节点 CAB-185bfdb7c5172565a2bf0acdead8179a
dataStart = 144，dataEnd = 2178（正好文件尾）
```

### 2.4 ★ bundle 的加密（决定性发现，来自 MarshmallowAndroid/UmamusumeExplorer 的 EncryptedAssetStream.cs）

```csharp
headerSize = 256;                                  // 前 256 字节明文
baseKeys   = { 53,2B,46,31,E4,A7,B9,47,3E,7C,FB }; // 11 字节
keys[j + i*8] = baseKeys[i] ^ keyBytes[j];         // keyBytes = 该 bundle 的 64 位 key（小端 8 字节）→ keys 共 88 字节
// 解密：位置 ≥ 256 才异或
buf[i] ^= keys[(pos + i) % 88];
```

**与我们实测完全吻合**：数据块起点 144，我们解 LZ4 到输入偏移 110~112 就崩 → 文件偏移 254~256 = 256 边界。
所以：**256 之前是明文（CAB 头能读出来），256 之后必须 XOR 才能继续。**

### 2.5 SerializedFile（本作非标准，实测）

```
header（大端）：16: metadataSize u64, 24: fileSize u64, 32: dataOffset u64, 8: version u32 (=22)
metadata（小端）：
  48:  unityVersion cstring（"2022.3.62f2"）
  +0   targetPlatform i32 = 13 (Android)
  +4   enableTypeTree u8
  +5   typeCount i32
       types[]: classID i32 | isStripped u8 | scriptTypeIndex i16 | [scriptID 16B 仅 classID==114] | oldTypeHash 16B
  objectCount i32
  objects[]: pathID u64 | byteStart u64 | byteSize u32 | typeID u32      ★ 24 字节，不是 Unity 原版 20 字节
  scriptTypes[] … externals[]（含 "globalgamemanagers.assets" 等路径）
```

验证：4,003/4,087 个文件解析成功，1,957,572 个对象；`start+size` 严格串链（0→72→144→200→256→320…）。

### 2.6 Texture2D 字段偏移（实测于 "PreIn_tex" 2048×2048）

```
+16 m_ForcedFallbackFormat i32
+20 m_DownscaleFallback bool
+24 m_Width  i32
+28 m_Height i32
+32 m_CompleteImageSize i32      // 例：4,194,304 = 2048×2048
+40 m_TextureFormat i32          // 例：48
+44 m_MipCount i32
+64 m_ImageCount i32
+68 m_TextureDimension i32 (2=Tex2D)
+72.. m_TextureSettings: filter/aniso/mipBias/wrapU/wrapV
图像数据起点 = 对象起点 + (byteSize - m_CompleteImageSize)   // 该样本 = +128
```

---

## 3. 唯一卡点：manifest 里的 64 位 key

### 3.1 key 的存储结构（来自 UmamusumeExplorer 的 ManifestEntry.cs）

```csharp
[Table("a")]
class ManifestEntry {
  [Column("i")] int Id;
  [Column("n")] string Name;          // bundle 名
  [Column("h")] string HashName;      // 磁盘文件名（就是那 32 位串）
  [Column("l")] long Length;
  [Column("e")] long EncryptionKey;   // ★ 64 位 key
  ...
}
```

⇒ 按 `h == 文件名` 查 `e`，就拿到 key。

### 3.2 手上有的 manifest 副本（**注意：加密**）

```
/sdcard/umameta/meta_raw_20261207.bin      167,907,328 B   ← 原件（12-07 备份）
/sdcard/umameta/meta_plain_20261207.db     167,456,768 B   ← VACUUM 过，仍加密
```

sqlite3mc 参数（从插件源码 meta_sql.rs 抄的，**未经证实**）：

```
password = "m[e3c6c%Tq-sPSc8m47{5cp#74S)sC63"
cipher   = 3   (ChaCha20)
legacy   = 1
phs      = 24  (plaintext_header_size)
```

### 3.3 已经试过、失败的

| 尝试 | 结果 |
|---|---|
| 单字节 XOR 256 组（对 bundle 尾部） | 0 命中 |
| 位置 keystream（i&0xff / i>>1 / 0xff-i / i%16 / i*i） | 0 命中 |
| key 派生：文件名前8/后8、md5[0:8]、md5[8:16]、sha1、sha256、文件头 8B、文件 248..256、全0、全FF | 0 命中 |
| SQLCipher 首页解 magic：kdf_iter ∈ {1,4000,64000,256000} × phs ∈ {0,16,24,32}（PBKDF2-HMAC-SHA512 + ChaCha20，页 4096，iv 在尾 80 字节处） | 0 命中 |
| 游戏重装后让游戏自己下载 manifest | meta 停在 65,536 B 不再增长（维护期不下载） |

### 3.4 下一步该穷举的矩阵（建议）

```
cipher 编号      0..10（sqlite3mc 支持的 cipher 列表）
KDF              PBKDF2-HMAC-SHA1 / SHA256 / SHA512
kdf_iter         1 / 4000 / 64000 / 256000（以及 0 = 不设置）
page_size        1024 / 2048 / 4096 / 8192
phs              0 / 16 / 24 / 32
页布局           a) salt(16)+ct+iv(16)+hmac(64)
                 b) salt(16)+ct+iv(16)+hmac(sha1 20)（legacy）
                 c) ct+iv+hmac，salt 在别处
判定判据         解出的第 1 页是否以 "SQLite format 3\0" 开头（或 phs 之后出现）
```

一旦首页 magic 出现，就按该参数逐页解 → 用 sqlite3 的 b-tree 走查（或用 Node 写最小读表器）取 `a.h` 与 `a.e`。

---

## 4. 工具与命令（都在手机上，纯 Node）

```
~/u3d/ufs.js            UnityFS 解析（含 size 锚点法 + blocksInfo）
~/u3d/lz4.js            标准 LZ4 block 解码（已用合成数据 round-trip 验证）
~/u3d/sf2.mjs           SerializedFile 解析（24 字节对象表，4,003 文件验证）
~/u3d/probe.js          单文件探测
~/u3d/inventory.mjs     从 APK assets 抽名字盘点
~/u3d/diag.mjs          解码失败点批量统计
~/uma_meta/sqlcipher_probe.mjs   ChaCha20 + SQLCipher 首页探测
~/uma_meta/wire/cli2.mjs         官方 API 信封客户端（可设 host/prefix/proxy）
```

常用命令：

```bash
# 1) 探测某个 bundle 的容器结构
node ~/u3d/probe.js "/sdcard/Download/umamusume/Android/assetbundles/22/2222JYZFSRP4FKUMV5Q4XT5LKT2VOMTG"

# 2) 盘点 APK assets
node ~/u3d/inventory.mjs

# 3) 全量统计 APK 对象类型
node ~/u3d/sf2.mjs   # 或直接跑内联脚本，见 git 记录

# 4) SQLCipher 首页 magic 穷举
node ~/uma_meta/sqlcipher_probe.mjs
```

---

## 5. 文件清单（手机上的位置）

```
/sdcard/umameta/apkall/assets/                    442 MB   4,089 个明文 SerializedFile
/sdcard/umameta/meta_raw_20261207.bin             160 MB   manifest 原件（加密）
/sdcard/umameta/meta_plain_20261207.db            160 MB   manifest VACUUM 副本（加密）
/sdcard/umameta/meta_r_20261207.tsv               8.7 MB   导出的 r 表 588,761 行（f/t/d 三列）
/sdcard/umameta/dump/data_seg_20261208.bin         53 MB   运行时 .data
/sdcard/umameta/dump/class_full.jsonl              40 MB   17,403 类
/sdcard/umameta/dump/methods_ALL.json              20 MB   145,820 方法
/sdcard/umameta/anon{128,132,184}.bin             444 MB   匿名区 dump
/sdcard/umameta/libil2cpp.dec.so                  232 MB   回填运行时代码的 .so
/sdcard/Download/umamusume/Android/assetbundles/  186 MB   3,705 个 CDN bundle（加密）
/sdcard/Download/QQ/dump.cs                        59 MB   719 版 Il2CppDumper 输出
```

仓库：`xf8410/uma-il2cpp-dump`（公开），文档在 `docs/`，工具在 `u3d/`、`tools/`。

---

## 6. 关键坑（别人一定会踩，先写在这）

1. **UnityFS 的 size 字段不能靠字符串定位**：version 串的终止方式不标准，要用「u64 == 文件长度」做锚点。
2. **SerializedFile 对象表是 24 字节不是 20 字节**（本作改造过），按官方解会得到垃圾。
3. **256 字节边界**：bundle 前 256 字节永远明文，之后才 XOR；所以「能解出 CAB 头」不代表「没加密」。
4. **`metadataProtectionWork`**：`libil2cpp.so` 里所有 `__FILE__` 都带这个路径，说明 Cygames 在源码级改过 il2cpp —— metadata 没有文件形态（内存里也没有 header/魔数），别再去扫 `AF1BB1FA`。
5. **官方 API 403/504 判读**：CN 出口 → 403（Akamai geo-block）；JP 出口 → 504（维护期源站不可用）。**504 不能用来判断信封对错**。
6. **卸载会清 app 私有目录**（含 manifest）。备份只覆盖 `/sdcard`，`/data/user/0/...` 丢了就是丢了。
7. **别在 `/sdcard` 上 `pm install`**：system_server 读不到 fuse 路径，要先 `cp` 到 `/data/local/tmp/`。

---

## 7. 建议的推进顺序

```
① 穷举 sqlite3mc 参数（见 3.4）→ 解出 manifest → 查 a 表拿 key
② 用 key 解一个 bundle（推荐 2222JYZFSRP4FKUMV5Q4XT5LKT2VOMTG，5728 B），验证能解出完整 CAB
③ 批量解 3,705 个 → 用 u3d/sf2.mjs 列对象 → 统计哪些含 Mesh/Texture
④ 写导出器：Mesh→OBJ/FBX（含 bindpose+权重）、Texture2D→PNG（ASTC/ETC2 解码）、AnimationClip→关键帧
⑤ 若这批 bundle 里模型少，就按 manifest 继续从 CDN 下 3D 模型包（通常 5–20MB/个）
```

---

## 8. 可以直接粘给别的模型的 prompt 模板

```
我在做赛马娘（JP 2.33.5）的资源扒取，格式已全部破解，只差 manifest 里每个 bundle 的 64 位 XOR key。
现状与全部实测数据见 HANDOFF.md（我会贴给你）。
请帮我做第 ① 步：穷举 sqlite3mc 的加密参数，让 /sdcard/umameta/meta_raw_20261207.bin 的第 1 页解出 "SQLite format 3\0"。

约束：
- 纯 Node（手机上跑，没有 python/编译环境）
- 已知：ChaCha20 实现和 PBKDF2 框架已写好（sqlcipher_probe.mjs），你只需要扩展参数矩阵
- 判据必须硬：首页 magic 命中才算成功，不要用「看起来像」判断
- 每试完一组参数输出一行结果，别静默
```
