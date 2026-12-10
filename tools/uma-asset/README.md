# uma-asset —— 赛马娘资源解析工具链（纯 Node，无第三方依赖）

本目录是**从零实现**的资源解析器，不依赖 UnityPy / AssetStudio。
实测目标：`jp.co.cygames.umamusume` JP 2.33.5（versionCode 719），Unity 2022.3.62f1/f2。

## 能力现状

| 环节 | 文件 | 状态 |
|---|---|---|
| UnityFS 容器解析（锚点法定位 size 字段） | `ufs.js` | ✅ 实测通过 |
| LZ4 block 解码 | `lz4.js` | ✅ 合成数据 round-trip 验证 |
| LZ4 frame 解码 | `lz4frame.js` | ✅ 根清单（77B）可解（需字典支持，见下） |
| bundle 解密（256 字节明文头 + 88 字节 keystream XOR） | `export_chara.mjs` / `decrypt_test.mjs` | ✅ 解密后 `UnityFS` 魔数出现 |
| SerializedFile v22（enableTypeTree=0，APK 内资源） | `sf2.mjs` | ✅ 4,003/4,087 文件、195.7 万对象 |
| SerializedFile v22（enableTypeTree=1，CDN bundle） | `sf3.mjs` | ✅ 265/265 对象合法 |
| TypeTree blob 解析（`hBBIIiii` + `Q`） | `typetree.js` | ✅ 树结构还原正确 |
| 字段读取（按 TypeTree 驱动） | `ttr2.js` | ⚠️ 部分可用，卡在公共字符串表 |
| meta 库（SQLite 明文）读取 | `sqlite_reader.mjs` | ✅ 368,181 行 / 333,879 条带 key |
| 批量下载+解密+解析一个角色 | `export_chara.mjs` | ✅ 21 个包全程跑通 |

## 关键格式结论（全部实机验证）

### 1. UnityFS 头部

version 字符串的终止方式不标准，**不要**靠它定位字段。可靠锚点：

```
在偏移 20..96 之间找 u64 == 文件长度 → 那 8 字节就是 size 字段
size 之后：compInfoSize u32 | uncompInfoSize u32 | flags u32 | headerEnd = sizeOff + 20
infoStart = align16(headerEnd)；flags & 0x200 表示 16 字节对齐
```

### 2. bundle 解密

```
前 256 字节明文；从第 256 字节起：
  BASE = [0x53,0x2B,0x46,0x31,0xE4,0xA7,0xB9,0x47,0x3E,0x7C,0xFB]   // 11 字节
  ks[j + i*8] = BASE[i] ^ keyBytes[j]        // keyBytes = 该 bundle 的 64 位 key（小端）
  data[i] ^= ks[i % 88]
```

### 3. SerializedFile v22（本作非标准）

```
header（大端）：8=version u32 | 16=metadataSize u64 | 24=fileSize u64 | 32=dataOffset u64
metadata（小端）：48=unityVersion cstr | targetPlatform i32 | enableTypeTree u8 | typeCount i32
  types[]：classID i32 | isStripped u8 | scriptTypeIndex i16 | [scriptID 16B 仅 classID==114] | oldTypeHash 16B
           enableTypeTree=1 时再跟 TypeTree blob（nodeCount i32 | strBufSize i32 | 节点 32B×N | 字符串缓冲）
           之后 v>=21 有 type_dependencies（i32 计数 + i32×N）
  objectCount i32
  objects[]：pathID u64 | byteStart u64 | byteSize u32 | typeID u32      ← 24 字节（非 Unity 原版 20）
  scriptTypes[] | externals[] | refTypes[] | userInformation
```

### 4. Texture2D 字段偏移（实测 2048×2048 样本）

```
+24 m_Width | +28 m_Height | +32 m_CompleteImageSize | +40 m_TextureFormat
+44 m_MipCount | +64 m_ImageCount | +68 m_TextureDimension
图像数据起点 = 对象起点 + (byteSize - m_CompleteImageSize)
```

### 5. CDN 路径

```
https://prd-storage-game-umamusume.akamaized.net/dl/resources/{平台}/assetbundles/{h[:2]}/{h}
{平台} = iOS | Android | Generic（大小写敏感，Android 首字母必须大写）
```

## 已知未完成

1. **TypeTree 公共字符串表**：`#common:N` 需要 UnityPy 的 `UnityPy/resources/lzma.tpk`（LZMA 压缩，
   设备上无 xz/lzma，Node 无内置 LZMA）。缺它就解不出 `m_Name` / `m_VertexData` 等字段名。
   解决方式：从有 Python + UnityPy 的环境导出 `get_common_strings()` 为 JSON。
2. **LZ4 frame 字典**：根清单（77B）用 64KB 预置字典压缩，字典未知。
3. **贴图解码**：ASTC / ETC2 尚未实现。
4. **GLB 导出**：等 1 解决后才能读顶点/骨骼/权重。

## 用法

```bash
# 解析一个 UnityFS（明文）
node -e 'import("./ufs.js").then(m=>console.log(m.parseUnityFS(require("fs").readFileSync(process.argv[1]))))' file.bundle

# 下载+解密+解析一个角色（需要 manifest.jsonl，见 pick_bundles.mjs）
node export_chara.mjs 3d/chara/body/bdy1001_00

# 读 meta 明文库，生成 hash→key
node pick_bundles.mjs
```

---

## 更新（2026-12-10）：TypeTree → GLB 全线打通

### 公共字符串表

TypeTree 里 `#common:N` 是 Unity 的全局公共字符串（高位置 1 表示下标）。
UnityPy 的 `get_common_strings()` 只有 **114 条 / 2,385 字节**，够用：

```
427 = "m_Name"   840 = "string"   934 = "unsigned int"   161 = "float"
```

文件：`common_strings.json`（本目录），`ttr3.js` 直接读取。

### 实测：bdy1001_00（iOS，2022.3.62f1）

```
pfb_bdy1001_00      452KB  →  解压 1,176,603 B
  类型 9 条 → 对象表 265 条（24 字节条目，265/265 合法）
  GameObject 129 / Transform 129 / Mesh 1 / SkinnedMeshRenderer 1 / Avatar 1 / Animator 1
  M_Body：9,554 顶点 / 21,194 索引（=10,597 三角形，第 0 个 submesh 是描边 pass）
          14 个顶点通道，stride 100（9554×100=955,400，实测 955,408 = +8 对齐）
          BindPose 120 条 / SMR 骨骼 120 根
```

### 完整角色（body + head 合并）

```
M_Body    9,554 顶点  10,597 三角形  120 骨骼
M_Mayu       62          52         124
M_Face    1,330          48         124
M_Cheek      54          70         124
M_Hair    2,697       3,072         124
合计     13,697      13,839        244 骨骼     ← 骨骼数与参照实现一致
GLB      943,032 B
```

### 贴图格式

```
tex_bdy1001_00_base_wet     1024×1024  fmt=50  mips=1  467,856 B
tex_bdy1001_00_diff_wet     1024×1024  fmt=50  mips=1  467,856 B
tex_bdy1001_00_shad_c_wet   1024×1024  fmt=50  mips=1  467,856 B
tex_bdy1001_00_ctrl_wet     1024×1024  fmt=50  mips=1  467,856 B
tex_bdy1001_00_dirt          256×256   fmt=50  mips=1   29,584 B
tex_chr1001_00_cheek1        256×256   fmt=50  mips=1   29,584 B
```

`fmt=50` = **ASTC 6×6 LDR**。验证：`ceil(1024/6)=171 → 171²×16 = 467,856` ✓；`ceil(256/6)=43 → 43²×16 = 29,584` ✓。

⇒ 贴图解码需要 **ASTC LDR 解码器**（块模式/权重网格/分区），这是当前唯一未实现的部分。

### 已验证的完整流水线

```
manifest(h, e) → CDN(iOS) → XOR(256 头 + 88 keystream) → UnityFS → LZ4 → CAB
→ SerializedFile v22 → TypeTree blob → common_strings
→ Mesh(顶点通道/索引/BindPose) + SMR(骨骼) → 多 bundle 合并 → GLB
```

脚本：`glb_export.mjs`（单包）、`glb_multi.mjs`（多包合并，骨骼按 pathID 去重）。
