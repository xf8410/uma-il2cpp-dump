# 架构说法核查（2026-12-08）

目标不变：**自研客户端**（自研 App / UI / 决策 / 网络），引擎与资源复用官方。
本文只做一件事：把流传的 15 条说法逐条判定，依据分三类：
`【实测】`=本项目在真机上量到的事实；`【源码】`=直接读了对应仓库代码；`【未证】`=没人验证过，只是推测。

---

## 一、判定表

| # | 说法 | 判定 | 依据 |
|---|---|---|---|
| 1 | 把官方 `.so` + `assets` 塞进自己 App，调 Unity 初始化就能自动拼 UI、放模型 | **方向对，结论过简** | 【未证】没人跑通过；但原理成立：UI 来自 Prefab + C# 逻辑，引擎会自己实例化 |
| 2 | 官方底层库校验包名/签名，塞进第三方壳直接闪退 | **半对** | 签名已被事实绕过：Hachimi 重签包在你手机上正常跑（【实测】）。包名校验未见证据【未证】 |
| 3 | `global-metadata.dat` 是加密文件，密钥与算法在底层库，缺钥匙链就黑屏 | **机制说法错，结论方向对** | 【实测】719 版**没有文件形态**的 metadata：`.so`/APK/内存里 `AF1BB1FA` 全 0 命中；header 与段表不存在；字符串是**按需就地解密**（可打印区非法字节 6.89%，访问过的类名 100% 可读） |
| 4 | 资源按 AssetBundle Hash 路径隔离，不会互相覆盖，不需要重拼 | **正确** | 【实测】我们导出了资源目录册（`meta` 167.9MB，`r` 表 588,761 行），资源确实按 hash 分文件 |
| 5 | 换资源只需在加载前替换内存里的对象（纹理注入 / 改加载路径），源包不动 | **正确** | 工程上常规做法；我们已有 `resource_*` 系列端点在做资源侧读取 |
| 6 | Hook `Gallop.HttpHelper.CompressRequest` / `DecompressResponse` 可拿明文 MessagePack | **正确（但归属错了）** | 【源码】`TheCing/Trackside` `native/src/response_hook.rs` 开头就写：`the single Gallop.HttpHelper::DecompressResponse hook ... reads every decrypted + lz4-decompressed msgpack API response`。**UmaServer 并没有 hook 它** |
| 7 | 上面这套是 `DigitalAdeel/UmaServer` 实锤的 | **错误** | 【源码】`UmaServer/src/UmaInject/hook.cpp` 只 `MH_CreateHook` 了 **`curl_easy_setopt`**（DMM/PC 端，UnityPlayer RVA `0x1797fa0`），抓的是**网络层**，不是 C# 层 |
| 8 | `UmamusumeResponseAnalyzer` 用 Hachimi 拿明文后推到 `127.0.0.1` 给侧边栏 | **正确** | 【源码】仓库存在（★202），架构与描述一致 |
| 9 | `TheCing/Trackside` 证明 Rust+ImGui 单 DLL 注入可行 | **正确** | 【源码】仓库存在（★9），`native/` 里 Rust + `hudhook`（内含 MinHook / ImGui） |
| 10 | `BIOSHZRD/UmamusumePS` 提供 350+ endpoint schema | **仓库存在，数量未核** | 【源码】仓库存在（★0，`A private server for Umamusume`） |
| 11 | 育成数值由服务器算，客户端只能发指令 | **大体正确，例外明确** | 【实测】`single_mode/load` 的响应直接决定育成界面内容（你自己也观察到）；客户端仍做大量本地演算（`dump.cs` 里 SingleMode 系列类），但**结算以服务器为准** |
| 12 | 画质降级：`ScalableBufferManager.ResizeBuffers` / `QualitySettings.globalTextureMipmapLimit` / `Shader.globalMaximumLOD` | **正确** | Unity 2022.3 API 存在；【实测】本作是 **Unity 2022.3.62f2**，这些符号都在 `class_full` 导出里 |
| 13 | 签名由 LSPosed/CorePatch 处理 | **与"免 root"矛盾** | LSPosed 依赖 root/Magisk；你当前链路是 **免 root 重签**（UmaPatcher），不需要它 |
| 14 | 自写壳唯一好处是"干净"，代价是重写启动器 | **正确** | 与我们的结论一致 |
| 15 | 大模型选型：`DeepSeek-V4.1-Flash` / `Kimi K3.1-Pro` / `GLM-5.4` / `Claude Opus 5.5` | **版本号是编的** | 这些型号不存在，属幻觉产物，别按它排期 |

---

## 二、被混淆的两件事（关键）

```
「自研客户端」              = App 壳 + UI + 决策 + 网络 + 数据解析        ← 全部可自研
「自己写渲染器/从零跑引擎」  = 重写 Unity 运行时                          ← 只有这一格需要换方案
```

文档把第二格判死刑后，顺手把第一格也判了死刑 —— 这是错误的。
第一格不但没死，而且**已经完成大半**（插件 74 个 `/debug/*` 端点、113 个端点总量、296,019 个方法的 L1 提升）。

---

## 三、A/B/C 三方案的准确状态

| 方案 | 渲染归属 | 真实状态 | 真实卡点 |
|---|---|---|---|
| **A. 注入官方进程**（当前主线） | 官方引擎 | **已跑通**（Hachimi 免 root） | 只剩"探针/UI 叠加"这类增量工作 |
| **B. 自研 App 加载官方 .so** | 官方引擎 | 未验证，但**可廉价验证** | 不是签名（已被重签绕过），而是：①Unity 启动参数（`globalgamemanagers`/`settings.json` 路径）②`libmain.so`→`libunity.so`→`libil2cpp.so` 的加载顺序与 JNI 绑定 ③包名被用于资源路径 |
| **C. 自研 Unity 工程加载官方 AssetBundle** | 自研引擎 | 未验证 | ①必须 **2022.3.62f2** 同版本 ②官方 Shader/管线（URP）必须一并带 ③大量资源在 CDN，不在包内 |

### B 的最小验证（成本最低，1 天内可判生死）

不要从零建 Android 工程。**在官方 APK 内部换 Activity**：

```
1) 解包官方 APK（base.apk + split_config.arm64_v8a.apk）
2) 保留包名 jp.co.cygames.umamusume、保留全部 lib/ 与 assets/
3) 把 AndroidManifest 里的主 Activity 换成自己的 HostActivity：
     · setContentView(FrameLayout)
     · 底层 addView(new UnityPlayer(this).getView())   ← 官方 UnityPlayer，不是自己写的引擎
     · 上层 addView(你的侧边栏 View, 透明背景)
4) 重签、安装、启动
```

- **成功** → B 路线成立，你拥有"自己的 Activity + 官方引擎"，且侧边栏是原生 View，触摸分发自己控；
- **黑屏** → 看 logcat 里 `Unity` 的首条错误（缺 `boot.config` / 找不到 `globalgamemanagers` / JNI 版本），按错误补参数；
- 这条测试**不碰签名校验**（重签本来就跑得通），所以能把"签名"这个伪障碍直接排除。

### C 的最小验证

```
1) 新建 Unity 2022.3.62f2 空工程（同版本，URP）
2) 塞一个官方 AssetBundle 进去，AssetBundle.LoadFromFile → LoadAsset<GameObject>
3) 能出模型/贴图 → C 的资源侧成立；再谈 Shader 兼容与 Addressables 依赖
```

---

## 四、结论

1. 目标是自研客户端 → **一个字都不用改**；
2. 唯一需要"换做法"的是渲染那一格，而它有 A/B/C 三条路，**A 已通、B 可廉价验证、C 只差版本对齐**；
3. 文档里所有"彻底放弃/幻想"应替换为"切换实现方式"；
4. 关于 metadata 的说法要按实测纠正：**不是加密文件，而是没有文件形态**（header/段表不存在，字符串按需解密）；
5. 关于 hook 归属要纠正：`DecompressResponse` 是 **Trackside** 的做法，`UmaServer` 是 **curl 层**；
6. 大模型型号是幻觉，别写进排期。
