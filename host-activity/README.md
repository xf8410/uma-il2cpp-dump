# UmaHostActivityEx（B 方案：自己的 Activity + 官方 Unity 引擎）

只改 manifest 一行 + 追加一个 dex。`lib/`、`assets/`、包名、版本号一个字节不动。

## 三条禁止

1. **不要 `new UnityPlayer(this)`**。Unity 2022 的构造是 `UnityPlayer(Activity, IUnityPlayerLifecycleEvents)`，
   生命周期/输入/insets 全在 `UnityPlayerActivity` 里转发。自己 new = 黑屏 + 无输入。
   正确做法：`extends jp.co.cygames.umamusume_activity.UmamusumeActivity`，`super.onCreate()` 让官方自己建。
2. **不要 re-parent Unity 的 View 树**。`removeView` 会销毁 SurfaceView 的 Surface，掉 1~2 帧黑屏，
   而这两帧恰好会把人带进"按错补参"的死循环。用 `addContentView(rail, lp)` 同层叠加。
3. **不要改包名**。`/sdcard/Android/data/jp.co.cygames.umamusume/`、Firebase、插件规则目录全绑死在这个包名上。

## manifest 必留项（`build-host.sh` 里有断言）

`configChanges`（15 项）、`launchMode="singleTask"`、`screenOrientation="userPortrait"`、
`hardwareAccelerated="true"`、`exported="true"`。

## 必须加的一项：`android:usesCleartextTraffic="true"`

`targetSdk=36`，没有这个开关时连 `http://127.0.0.1:18765` 也会被 NetworkSecurityPolicy 拦掉：

```
java.io.IOException: Cleartext HTTP traffic to 127.0.0.1 not permitted
```

表现是侧栏五个按钮**全部**返回 `FAIL IOException: ...`，而人很容易把它读成"插件没加载"，
于是一路去查 hachimi，方向全错。脚本已把它写进 manifest，不需要手工加。

关于位置和取舍：属性加在 **`<application>`**（不是 `<activity>`）。理论上
`networkSecurityConfig` 只给 `127.0.0.1` 开影响面更小，但那份配置的 `<domain>` 对
**IP 字面量**的匹配在不同系统版本上表现不一致；这个包是测试包、游戏本身只走 HTTPS，
全局开不改变实际攻击面，所以选了确定生效的那一种。两个属性**不要同时存在**——
`networkSecurityConfig` 一旦存在就会覆盖 `usesCleartextTraffic`。

## 另外一处必须改：推送的启动目标

`OMOTENASHI_PUSH_LAUNCH_ACTIVITY` 这条 `<meta-data>` 里写死了官方类名。不改它，
从通知点进来就是"官方 Activity、没有侧栏"，会被当成 B 失败。脚本已一并改掉。

## 装之前先过四项（`build-host.sh` 第 8 步会自动跑）

| 项 | 判定 |
|---|---|
| dex 序号 | 原包 `classes{1,2,3}.dex`，新增的必须是 `classes4.dex`（脚本取 `max(idx)+1`，不写死） |
| `.so` 存储 | 官方与我们的包都是 `extractNativeLibs="true"`，所以 `.so` 被压缩**合法**；只有 `false` 时才强制 STORED+4K 对齐 |
| 启动 Activity | `launchable-activity` 必须是 `jp.co.cygames.umamusume_activity.UmaHostActivityEx`，且该节点带 `MAIN`+`LAUNCHER` |
| Unity 数据 | `assets/bin/Data/boot.config`（171 B）、`globalgamemanagers`（93,475,756 B）必须在 |

实测结果（本机）：

```
① base=[classes.dex, classes2.dex, classes3.dex]  ours=[…, classes4.dex]     ✓
② extractNativeLibs=true   libil2cpp=DEFLATED  243,506,672 B                 ✓
③ launchable-activity: name='jp.co.cygames.umamusume_activity.UmaHostActivityEx'                          ✓
④ boot.config + globalgamemanagers 在                                          ✓
```

## 构建

先设 SDK（脚本靠它找 build-tools 和 android.jar，不设会直接退出）：

```bash
export ANDROID_SDK_ROOT=$HOME/Android/Sdk      # 或用 --android-jar 指定
```

```bash
./build-host.sh --base base.apk --config split_config.arm64_v8a.apk \
                --keystore my.jks --alias key --storepass PASS \
                --hachimi libmain-arm64-v8a.so --plugin libhachimi_xxx.so \
                --out uma-host.apk
```

四步（build-host.sh，不走 apktool）：

1. 编译侧栏类（stub 只用于编译，不进 dex）。
2. 官方文件原样拷贝；只把清单里的启动类名按等长替换；按需替换 `libmain.so` 并放入插件。
3. 对齐 + 重新签名。
4. 与官方包逐文件比对自检：只有预期的几处可以不同，其余必须逐个相同。

旧的无 Hachimi 版流程见 `build-host-apktool.sh`（已不推荐：回包会重编译资源和二进制 XML）。

## 产物在哪

- 源码：本目录
- 二进制：仓库 Release `inject-v3.32.0-2`
  （`uma-host-test.apk`、`libhachimi_ura-3.32.0-inject.so`、源码 zip）
- 也可以本机自己跑一遍脚本，产物与 release 里的等价

## 装机前

```bash
adb pull /sdcard/Android/data/jp.co.cygames.umamusume/files   # uma_so / inject / gacha 都在里面
adb uninstall jp.co.cygames.umamusume                          # 签名不同，必须卸；卸载会删上面这块
adb install -r uma-host-test.apk
```

或者直接 `bash uma-diag.sh`：备份 → 卸载 → 安装 → 启动 → 抓日志 → 转 18765 端口 → 打判定表。

## 判读（每行都有依据，不靠猜）

| 现象 | 结论 |
|---|---|
| 有 FATAL / Activity 不在前台 | Activity 没起来，看 `AndroidRuntime` |
| 有 ANR in jp.co... | 主线程被卡（侧栏网络已走子线程，先查别处） |
| 引擎起来但首帧不来 | 资源/场景问题：`libmain` 找不到 `assets/bin/Data` |
| 首帧来了、侧栏在、点按钮有回包 | B 成立 |
| 点侧栏游戏也动 | 触摸穿透：rail 要 `setClickable(true)`，监听器返回 true，且**不要**设 `FLAG_NOT_TOUCHABLE` |
| 拖左缘不改宽 | 忘了 `rail.setLayoutParams(railLp)` |

## 侧栏现状

`URA` 标题（点一下收起/展开）、健康、注入、AI 开、AI 停、注入开；状态栏显示最近一次回包（截 240 字）。
两个参数名不一样，写错不会报错只会静默取反：`/api/ai/toggle?enabled=1`、`/api/inject/toggle?on=1`。
