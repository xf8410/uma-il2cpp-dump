# u3d —— 手机端 UnityFS(AssetBundle) 解析试验

纯 Node，无依赖，直接在手机上跑。

## 现状（2026-12-09 实测）

| 环节 | 状态 |
|---|---|
| UnityFS header 解析 | ✅ 用「u64 == 文件长度」做锚点，绕开 version 字符串终止方式的差异 |
| blocksInfo 解压（LZ4 block） | ✅ 65 → 91 字节，块表/节点表全部正确 |
| 数据块解压 | ❌ **238/238 样本全部失败** |

样本：`/sdcard/Download/umamusume/Android/assetbundles/{22,23,24,25,26,27,2A,2B,2C,2D,2E}/`（3773 个文件）

单个样本 `22/2222JYZFSRP4FKUMV5Q4XT5LKT2VOMTG`（2178 B）实测：

```
magic         UnityFS
format        8
unityVersion  2022.3.62f2
size          2178          （= 文件长度，锚点命中于偏移 30）
compInfoSize  65
uncompInfo    91
flags         0x243 = 0x200(对齐16) + 0x40(blocks+目录合并) + 0x03(LZ4HC)
headerEnd     50            → infoStart 64（对齐）
dataStart     144           → dataEnd 2178（正好文件末尾，无多余字节）
blocks        1 块：uSize 5728 / cSize 2034 / flags 3(LZ4HC)
nodes         1 个：CAB-185bfdb7c5172565a2bf0acdead8179a，5728 B
```

## 为什么判定是「内容保护」而不是解码器 bug

1. **同一个解码器**解 blocksInfo（也是 LZ4 block）**完全正确** → 解码器基本对；
2. 数据段前 ~149 字节能解出合理的 CAB 头（大量 0 + 字符串 `2022.3.62f2`），
   之后遇到 `offset=25170 > 已产出 149` 的非法回指 → 说明**压缩流在 149 字节后被改写**；
3. 放宽容错（offset 越界按 0 填充）只能产出 2793 字节（应为 5728）→ 流本身不完整/被变换；
4. 238 个样本**全部**在同一位置附近失败 → 不是个别文件损坏；
5. `flags` 里没有 `0x400`（Unity 官方加密位），说明加密是**游戏自己加的**，不是 Unity 的内置加密。

## 下一步（两条，按可行性）

### A. 从游戏内存抓「已解压」的 CAB（最直接）

游戏加载某个 bundle 后，内存里就是解压后的明文：

```bash
# 1) 搜 CAB 节点名（16 进制），节点名在 blocksInfo 里已读到
GET /debug/mem_scan_hex?hex=<"CAB-185bfdb7c5172565a2bf0acdead8179a" 的 hex>
# 2) 读那一段（节点 size = 5728）
GET /il2cpp/read_mem?addr=0x<命中地址>&size=5728
```

拿到明文后，与压缩块做差分 → 直接反推变换（如果是 XOR/流密码，就能逐字节求出 keystream）。

### B. 在 libil2cpp / libunity 里找解压函数

`metadataProtectionWork` 分支同样可能改了 AssetBundle 路径；用 Ghidra 从
`UnityFS`/`LZ4_decompress` 的调用点往下跟。

## 用法

```bash
cd ~/u3d
node probe.js "/sdcard/Download/umamusume/Android/assetbundles/22/2222JYZFSRP4FKUMV5Q4XT5LKT2VOMTG"
```
