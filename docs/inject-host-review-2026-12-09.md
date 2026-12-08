# inject 规则修复 + host 包静态核对：复核意见（2026-12-09 00:35)

> 本机 `/sdcard` 下**没有** `libhachimi_ura-3.32.0-inject.so` 与 `uma-host-test.apk`（全盘搜过），
> 所以二进制层面无法代验；以下是**逻辑复核**与**你现在就该跑的四项静态检查**。

---

## 一、cleartext 诊断：判断正确，补两点

`targetSdk=36` + manifest 无 `usesCleartextTraffic` / `networkSecurityConfig`
→ Android 9+ 默认禁明文，**127.0.0.1 也在拦截范围内**，报错就是
`java.io.IOException: Cleartext HTTP traffic to 127.0.0.1 not permitted`。
把 `bridge down` 换成 `FAIL IOException: ...` 是对的——错误的可诊断性比错误本身更值钱。

补充：
1. 属性必须挂在 **`<application>`** 上，不是 `<activity>`；用
   `aapt2 dump xmltree --file AndroidManifest.xml uma-host-test.apk | grep -i cleartext`
   确认它落在 application 节点内。
2. 更小影响面的写法（可选）：`res/xml/network_security_config.xml` 只给
   `127.0.0.1` 开 `cleartextTrafficPermitted="true"`，`<application android:networkSecurityConfig="@xml/...">`。
   测试包全局开也行，但要注意别让 apktool 同时引入两个属性互相覆盖。

---

## 二、inject 两处修复：方向对，但会**引入新的漏命中**，必须一起补

### ① 后缀 → 等值：正确，但请把 normalize 做全

改成等值后，只要 normalize 少做一步，seed 出来的规则就会**全部不命中**（而且日志干净得看不出问题）。

`normalize()` 至少要做这四件事：

```text
1) 去 query：        /single_mode/load/index?x=1  → /single_mode/load/index
2) 去尾斜杠：        /tool/start/                  → /tool/start
3) 剥版本段：        /umamusume/2.33.5/tool/start  → /tool/start
4) 统一小写？        不要。官方路径大小写敏感，动它会出事
```

### ② 版本剥离：正则要收紧

只剥 **`/umamusume/` 之后的第一段**，且该段必须匹配 `^\d+(\.\d+){1,3}$`：

```python
VERSION_SEG = re.compile(r"^/umamusume/\d+(?:\.\d+){1,3}(?=/)")
path = VERSION_SEG.sub("/umamusume", path, count=1)
```

反例（现在的实现可能误伤）：
- `/umamusume/2/tool/start` —— `2` 是数字但只有一段，按 `{1,3}` 不剥 → 保留原样（可接受，但要明确）；
- 若用"任意数字段都剥"，`/single_mode/2/...` 这类路径会被削掉一段，等值匹配立刻失配。

### ③ 命中判定建议留一行审计日志

```
hit  exact=/single_mode/load/index  rule=/single_mode/load/index.json
miss exact=/single_mode/load/index  (rules=37)
```

`miss` 也打——否则下次"白屏"你又要从头猜。

---

## 三、host 包静态核对：三项已确认，四项**还要补验**

### 已确认（你的报告）

| 项 | 结果 |
|---|---|
| 官方 Activity 可继承 | `UmamusumeActivity` / `UnityPlayerActivity` 均 PUBLIC 非 final ✅ |
| assets 逐一相同 | 4103 / 4103 ✅ |
| dex 只含 `uma.host.HostActivity` + 9 lambda ✅ |
| 签名 | `CN=Uma Host Test`，v1/v2 通过 ✅ |

### 还要补验（任何一条不过，都会让"首帧不来"被误判成 Activity 问题）

**① 原包 dex 序号（高风险）**

```bash
unzip -l uma-host-test.apk | grep -E "classes[0-9]*\.dex"
```

- 若原包已有 `classes4.dex`，你的 `classes4.dex` 会**覆盖**它 → 官方某个 dex 消失 → 运行时 `ClassNotFoundException` → 黑屏。
- 正确做法：脚本里取现有最大序号 N，写成 `classes(N+1).dex`。

**② 原生库是否仍为 STORED + 4K 对齐（高风险）**

`apktool b` 会重新打包，容易把 `lib/arm64-v8a/*.so` 变成 **Deflated**。原包若 `extractNativeLibs=false`，
系统要求 `.so` 未压缩且页对齐，否则 `dlopen` 失败 → Unity 起不来（日志里是 `dlopen failed` 或干脆没日志）。

```bash
unzip -v uma-host-test.apk | grep "lib/arm64-v8a/libil2cpp.so"   # Method 必须是 Stored
aapt2 dump xmltree --file AndroidManifest.xml uma-host-test.apk | grep -i extractNativeLibs
```

若被压缩：用 `zip -0` 重新塞入，或 `apktool b` 前给 `--use-aapt2` 并显式 `-0 .so`，再 `zipalign -p 4`。

**③ manifest 里被替换的是"哪一个" activity（中风险）**

`AndroidManifest.xml` 里 `android:name="jp.co.cygames.umamusume_activity.UmamusumeActivity"`
可能出现多次（别名/深链）。只替换第一处，可能替换到**没有 MAIN/LAUNCHER intent-filter** 的那个 → 桌面点图标仍然进官方 Activity，你会看到"侧栏没出现"，误判成失败。

```bash
aapt2 dump xmltree --file AndroidManifest.xml uma-host-test.apk \
  | grep -n -B6 -A6 "uma.host.HostActivity"
```

确认 `uma.host.HostActivity` 这个节点里带 `android.intent.action.MAIN` + `LAUNCHER`。

**④ Unity 数据目录是否完整（中风险）**

```bash
unzip -l uma-host-test.apk | grep -E "assets/bin/Data/(boot.config|globalgamemanagers|Managed)"
```

Unity 2022 Android 必须有 `assets/bin/Data/boot.config` 与 `globalgamemanagers`；
这两个在 `base.apk` 里（不在 split_config），别在合并 lib 时弄丢。

---

## 四、`uma-diag.sh` 的三处增强（让"首帧"变成硬信号）

1. **前台确认**：
   ```bash
   adb shell dumpsys activity activities | grep -E "mResumedActivity|topResumedActivity"
   ```
   要看到 `uma.host.HostActivity`，不是 `AppLauncherActivity`。

2. **首帧的硬信号**（比 logcat 可靠）：
   ```bash
   adb shell dumpsys gfxinfo jp.co.cygames.umamusume | head -30
   ```
   有 `Total frames rendered: N`（N>0）才算真出帧。

3. **Unity 关键日志关键字**（只抓这些，不要三万字）：
   ```
   Unity   : GfxDevice|Renderer:|Vulkan|OpenGL|boot.config|globalgamemanagers|dlopen failed|Il2Cpp
   ```
   其中 `dlopen failed` / `boot.config` 命中 → 与 Activity 无关，是打包问题，直接回第 ① ② ④ 项。

---

## 五、结论

- cleartext：**修对了**，属性位置与影响面按第一节再确认一次；
- inject 匹配：**方向对**，但 normalize 少一步就全盘漏命中，按第二节补齐并留 `miss` 审计；
- host 包：静态四项里 **dex 序号**与 **.so 是否 STORED+对齐** 是能"让整次测试得出错误结论"的两个点，装之前必须验；
- 首帧判定改用 `dumpsys gfxinfo` 的帧数，别只看 logcat。
