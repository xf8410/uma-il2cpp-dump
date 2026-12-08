# 官方 UI 自己走：响应替换层（libhachimi_ura 3.32.0-inject）

> 一句话：**官方客户端负责画界面、走流程，我们只在「解压后的响应体」这一个点上换数据。**
> 我们不再拼任何 UI。

---

## 1. 先回答你的问题：自写壳 还是 Hachimi 重签

**走 Hachimi 重签包。** 三条硬理由，不是偏好问题：

| 维度 | 自写壳（自己嵌 UnityPlayer） | Hachimi 重签包 |
|---|---|---|
| Unity 初始化 | 要自己喂 `globalgamemanagers`、`settings.json`、包名/签名校验，少一个路径就是黑屏无日志 | 官方 `libmain.so` 原样跑，初始化是官方的 |
| 热更 / CDN | 要自己实现 manifest 下载与缓存，否则卡加载页 | 官方自己的流程，一行不用管 |
| 资源定位 | 要自己保证 AssetBundle 依赖链完整 | 官方 `AssetBundle.LoadAsset` 自己查表、自己归位 |
| 原生 UI 叠加 | Unity 的 SurfaceView 会盖住你的 View，触摸分发要自己做 | 同进程，ImGui 面板直接画在最上层 |
| 现在能不能用 | 从零开始 | 你手机上已经装好、hook 已经通了 |

自己写壳唯一的好处是「干净」，代价是把官方启动器重写一遍。**你已经有一台能 hook 的官方客户端，这条路没有理由放弃。**

---

## 2. 之前跑偏在哪

`uma-app-kotlin` 用 WebView + 官方精灵图去**复刻**主页。复刻的是像素，不是流程：

- 官方主页背景是 **3D 场景 + 时间轴**（`home/camera/home_camera_layout*`、`ast_*_hometimeline_*`），贴图永远对不上；
- 官方主页的每个入口都是**数据驱动**的（`/home/index` 返回什么就渲染什么），我们手摆的按钮跟数据无关；
- 育成界面同理，指令列表、失败率、目标赛全部来自 `single_mode/load` 的响应。

所以正确的分工是：

```
官方客户端（官方引擎 + 官方 prefab + 官方 C#）  ← 负责 UI 与流程
        ↑ 只换这一层：解压后的响应体
我们的数据（规则文件 / 私服 / 抓包回放）
```

---

## 3. 这次的落点：`DecompressResponse`

官方协议栈：`WWWRequest.Post` → 网络 → `HttpHelper.DecompressResponse(byte[])` → C# 反序列化 → UI。

`DecompressResponse` 是**响应体回到 C# 的唯一出口**，`lib.rs` 早就挂了 hook（原本只用来抓包）。这次在它的返回值上加了一层替换：

```
原始响应字节 ──→ 命中规则？ ──是──→ 用本地 JSON 造 byte[] 顶回去
                    │
                    否
                    ↓
                 原样放行（一个字节都不动）
```

实现细节（`src/resp_inject.rs`）：

- **原地改写优先**：同一块 `byte[]`，只改头部 `0x18` 的长度、从 `0x20` 起覆盖数据 —— 零 GC 分配；
- **容量不够才新建**：`il2cpp_array_new(System.Byte, len)`（`libil2cpp.so` 里已确认导出该符号）；
- **数组构造在锁外**：替换决策在 `SNIFF_MUTEX` 内做完，`il2cpp_array_new` 放到锁外，避免 GC 时占着锁；
- **默认关闭**：没开开关、没有规则时，行为与原来完全一致。

---

## 4. 装上

产物：`libhachimi_ura-3.32.0-inject.so`（14,063,464 字节，sha256 `6f20d703…2d09d`）

```bash
# 1. 替换包内插件（名字按你包里的实际名来，通常是 libhachimi_ura.so）
unzip -o your-hachimi.apk lib/arm64-v8a/libhachimi_ura.so -d work
cp libhachimi_ura-3.32.0-inject.so work/lib/arm64-v8a/libhachimi_ura.so

# 2. 回包 + 对齐 + 签名（沿用你原来的 keystore，签名必须一致才能覆盖安装）
cd work && zip -r ../patched.apk lib
zipalign -p -f 4 ../patched.apk ../aligned.apk
apksigner sign --ks uma.jks --ks-key-alias uma --out ../uma-inject.apk ../aligned.apk

# 3. 安装
adb install -r uma-inject.apk
```

启动后桥在 `127.0.0.1:18765`，先确认插件活着：

```bash
curl -s http://127.0.0.1:18765/api/inject/status
# {"ok":true,"enabled":false,"rules_count":0,...,"pending":[]}
```

---

## 5. 用法：录一次，离线跑

规则文件放在游戏自己的外部目录，文件名就是端点：

```
/sdcard/Android/data/jp.co.cygames.umamusume/files/uma_so/inject/
    tool__start.json      → /tool/start
    load__index.json      → /load/index
    home__index.json      → /home/index
```

匹配用**路径后缀**，所以 `https://api.../umamusume/tool/start?k=v` 也能命中。

### 三步

| 步骤 | 命令 | 作用 |
|---|---|---|
| ① 录 | `curl -s http://127.0.0.1:18765/api/inject/seed` | 把本次进程抓到的响应按端点落成规则文件（只收 JSON 体） |
| ② 开 | `curl -s "http://127.0.0.1:18765/api/inject/toggle?on=1"` | 打开替换开关 |
| ③ 看缺口 | `curl -s http://127.0.0.1:18765/api/inject/status` | `pending` 列表 = 客户端要了、我们没给的端点 |

也可以手工灌一条：

```bash
curl -s -X POST "http://127.0.0.1:18765/api/inject/rule?path=/tool/start" \
     --data-binary @tool_start.json
```

### 端点表

| 端点 | 方法 | 说明 |
|---|---|---|
| `/api/inject/status` | GET | 开关、规则数、命中/未命中、pending 缺口（开机阶段也可用） |
| `/api/inject/reload` | GET | 重扫规则目录 |
| `/api/inject/toggle?on=1` | GET | 开/关（`on=0` 关） |
| `/api/inject/seed` | GET | 抓包环 → 规则文件 |
| `/api/inject/rule?path=...` | POST | 写一条规则并热载 |
| `/api/inject/pending/clear` | GET | 清空缺口列表 |

---

## 6. 边界（必须知道的三件事）

1. **只换 body，不换头**。`sid`、`result_code`、`data_headers` 这些字段是客户端解析层要用的，规则里的 JSON 必须自带且正确，否则会在反序列化阶段报错，UI 不会往前走。
2. **维护期的 `/tool/start` 是入口**。客户端第一件事就是拿它判维护/版本，这条不给对，后面全走不到。
3. **默认关闭**。不开开关时，这个 so 的行为和 3.32.0 原版一致，不影响正常游玩。

---

## 7. 下一步（等你点头）

| 选项 | 内容 | 什么时候做 |
|---|---|---|
| A | **维护结束后 seed 一次**，把 `/tool/start`、`/load/index`、`/home/index` 的真实响应存成规则，先让离线主页稳定出来 | 官方开服当天，10 分钟 |
| B | **字段级最小补齐**：不整包回放，只构造每个端点必需的最小 JSON（体积小、可控、能改数值） | seed 之后，需要对照 dump |
| C | **接 `single_mode/*`**：育成流程 22 条端点，走 `uma-protocol-port` 那套边界 | 主页稳了之后 |

我的建议顺序是 **A → C**：先让官方 UI 自己走到主页（验证替换链路），再谈育成。

---

## 附：对 `lib.rs` 的四处改动

```rust
// 1) 模块声明
mod resp_inject;                       // 放在 mod auth_capture; 之前

// 2) 初始化装载（hachimi_init_v3 里，start_http_server() 之后）
let _ = resp_inject::reload();         // /tool/start 早于任何人工操作，必须启动即装

// 3) 解压 hook 返回值（decompress_response_hook_handler）
//    在 SNIFF_MUTEX 块内取 URL 并决策，锁外 apply
if let Some(body) = replacement { out = resp_inject::apply(decompressed, &body); }

// 4) 路由 + 开机白名单
//    BOOT_SAFE_EXACT 里加 /api/inject/{status,reload,toggle,rule,seed,pending/clear}
```

源码：`resp_inject.rs`（本目录，402 行）。

---

## v2 修正（2026-12-09）：匹配改成等值 + 剥版本段 + 尾斜杠

第一版用「路径后缀」匹配，有两个会静默出错的地方，都已改掉：

**① 后缀匹配会串端点。** 规则 `/load/index` 会把 `/single_mode/load/index` 一起顶掉——
两者后缀完全相同。后果是主页能进、点进育成就白屏，而日志上写的是 `resp_inject: hit /load/index`，
看起来"命中正常"。现在只做**等值**匹配。

**② 规则文件名里不能带版本号。** 官方端点都挂在 `/umamusume/<版本>/` 下，
`seed` 落盘时会写成 `umamusume__2.33.5__tool__start.json`，换一次包（2.33.6）全部失效。
现在 `normalize()` 和 `path_from_filename()` 都调用 `strip_version()`：

```
/umamusume/2.33.5/tool/start              → /tool/start
/umamusume/2.33.5/single_mode/load/index  → /single_mode/load/index
/umamusume/tool/start                     → 原样（"tool" 不是数字，不剥）
umamusume__2.33.5__tool__start.json       → 规则 /tool/start
```

规则文件名从此只写业务路径：`tool__start.json`、`single_mode__load__index.json`。

**③ 尾斜杠必须归一。** 等值匹配下 `/tool/start/` 与 `/tool/start` 是两个端点，
少这一步的表现是"规则明明在、就是不命中"，而且日志干净得看不出问题。

**④ 版本段只认四种形状**（`2` / `2.33` / `2.33.5` / `2.33.5.1`，且必须是纯数字段）：
用"全是数字和点"判会把 `/umamusume/2024/...` 这种业务路径也剥掉。

`normalize()` 现在的完整顺序（少任何一步都会静默漏命中）：

```
去 scheme+host → 去 ?query → 去 #fragment → 去尾斜杠 → 剥 /umamusume/<版本>
```

| 输入 | 输出 |
|---|---|
| `/umamusume/2.33.5/tool/start?x=1` | `/tool/start` |
| `/umamusume/2.33.5/tool/start/` | `/tool/start` |
| `/umamusume/2.33.5/single_mode/Load/Index` | `/single_mode/Load/Index`（大小写不动） |
| `/umamusume/2024/tool/start` | 原样（`2024` 不带点，不算版本） |
| `/umamusume/tool/start` | 原样（`tool` 不是数字） |

**⑤ 命中与未命中都留审计日志**，下次白屏不用从头猜：

```
resp_inject: hit exact=/tool/start rule=/tool/start bytes=4211
resp_inject: hit-but-off exact=/tool/start rule=/tool/start
resp_inject: miss exact=/load/index (rules=37)
```

miss 只在**首次**见到该路径时打一行（`record_pending` 返回是否新增），不刷屏。

| 项 | 值 |
|---|---|
| 产物 | `libhachimi_ura-3.32.0-inject.so`，14,065,032 B，sha256 `50114454f994beed…` |
| 源码 | `resp_inject.rs`，470 行 |
| 编译 | NDK 27.2 + Rust 1.93.0，`--target aarch64-linux-android --features matsuri` |
