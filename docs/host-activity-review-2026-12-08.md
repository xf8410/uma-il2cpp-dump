# HostActivity 方案复核（2026-12-08 夜）

## 一、能对上的硬数字（说明这份 APK 用的是同一套底包）

| 项 | 你报的数 | 本机实测（`/data/app/.../lib/arm64`） | 结论 |
|---|---|---|---|
| `libil2cpp.so` | 243,506,672 B | **243,506,672 B** | ✅ 一致 |
| `libunity.so` | 18,998,216 B | **18,998,216 B** | ✅ 一致 |
| 包名/版本 | `jp.co.cygames.umamusume` 2.33.5 (719) | 同 | ✅ 一致 |
| metadata | APK 内无 `global-metadata.dat`、`.so` 带 `metadataProtectionWork` | 同一结论（我们全盘 0 命中魔数、header 不存在、字符串按需解密） | ✅ 一致 |

> 说明：APK 本体在别的机器上，本机 `/sdcard` 下没有 `uma-host-test.apk`（我搜过全盘），所以**二进制层面我无法代你验证**；以下是对**做法**的复核。

---

## 二、你的三条修正：两条完全正确，一条可以更省

### ① `new UnityPlayer(this)` → 黑屏：**完全正确**

Unity 2022 的 `UnityPlayer` 构造是 `UnityPlayer(Activity, IUnityPlayerLifecycleEvents)`，
而 `UnityPlayerActivity` 内部还把 `onPause/onResume/onWindowFocusChanged/dispatchKeyEvent/onConfigurationChanged/onNewIntent`
全部转发给 `mUnityPlayer`。自己 new = 这些全丢 = 黑屏 + 无输入。

补一个盲点：**Activity 薄 ≠ 启动路径简单**。`super.onCreate` 里那一条 `mUnityPlayer = new UnityPlayer(this, this)`
背后是 `libmain.so`→`libunity.so`→`libil2cpp.so` 的加载与 `globalgamemanagers` 读取，
所以「5 个方法」只证明**没有额外 SDK 初始化**，不证明引擎初始化无坑。

### ② manifest 属性整段保留：**完全正确**

必须原样保留：`configChanges`（16 项）、`launchMode=singleTask`、`screenOrientation=userPortrait`、
`hardwareAccelerated`、`theme=UnityThemeSelector`、`exported`。少一项就是旋转重启 / 黑屏 / 状态栏错位。

### ③ re-parent：**能做，但没必要，而且有一个你没列的风险**

`SurfaceView` 一旦 `removeView` 再 `addView`，**底层 Surface 会被销毁并重建**——
中间 1–2 帧的黑屏是**正常现象**，不是失败信号。这会让你误判成"re-parent 失败"，从而进入"按错补参"的死循环。

更稳的写法：**不 re-parent，直接同层叠加**。`android.R.id.content` 本身就是 `FrameLayout`：

```java
public class HostActivity extends jp.co.cygames.umamusume_activity.UmamusumeActivity {
    private View rail;
    @Override protected void onCreate(Bundle b) {
        super.onCreate(b);                       // 官方初始化，一行没动
        FrameLayout.LayoutParams lp = new FrameLayout.LayoutParams(
                dp(56), ViewGroup.LayoutParams.MATCH_PARENT, Gravity.END);
        lp.topMargin = insetsTop();              // 状态栏避让
        rail = buildRail();
        addContentView(rail, lp);                // ★ 不 re-parent：Unity 的 SurfaceView 一动没动
    }
}
```

好处：
- **不触碰 Unity 的 View 树** → 焦点、Surface、insets 全部保持原样；
- 不穿透：rail 自己的 `OnTouchListener` 返回 `true`，且**不要**设 `FLAG_NOT_TOUCHABLE`；
- 要拖宽：在 rail 左缘加 8dp 拖拽条，`onTouch` 里直接改 `lp.width` 再 `rail.setLayoutParams(lp)`；
- splash 层级：`AddSplashView` 往 content 里塞的 View 可能盖住 rail，必要时 `rail.bringToFront()`。

如果坚持 re-parent，顺序必须是：`removeView` → `root.addView(unity)` → `root.addView(rail)` → `mUnityPlayer.requestFocus()` → `rail.bringToFront()`。

---

## 三、你补的两条，我确认并再加一条

| 你的说法 | 判定 | 补充 |
|---|---|---|
| 包名不能改（数据路径/插件规则目录绑死） | ✅ | 还有 `/sdcard/Android/media/jp.co.cygames.umamusume/hachimi/`、Firebase、我们所有端点里写死的路径 |
| 深链会拉起没 rail 的官方 Activity | ✅ | 若 `AppLauncherActivity` 只是转发器，直接改它的 target 指向 HostActivity 即可，不用再包一层 |
| （未提）卸载安装会丢数据 | — | 签名变了必须先 `adb uninstall`；**app 私有目录会清空**，`/sdcard/Android/data/.../files` 也会被删。装之前先把 `uma_so/`、`inject/`、`gacha/` 等目录备份出来 |

---

## 四、决策关键：你的侧边栏用什么技术栈

| 方案 | 需要改 Activity/manifest | 风险 | 适用 |
|---|---|---|---|
| **ImGui（Hachimi `gui_show_window`）** | ❌ 完全不用 | 最低（插件已在进程内） | 表格/按钮/滑条这类面板，**你 90% 的侧边栏需求都能覆盖** |
| ContentProvider + `ActivityLifecycleCallbacks`（dock-inject） | 只加一个 provider 声明 | 低 | 想用原生 View 又不想动 Activity |
| **HostActivity 继承（B）** | 改 manifest 一行 | 中 | 需要 RecyclerView / WebView / 系统控件这类重 UI |

结论：**先问一句"侧边栏里要放什么控件"**。
- 如果只是数据面板 + 若干按钮 → 走 ImGui，**今天就能出效果**，零重签风险；
- 如果非要原生控件（列表滚动、输入法、WebView 内嵌页面）→ 才值得上 B；
- B 的价值是"确定性高、调试路径短"，代价是每次换版本都要重打包签名。

---

## 五、装上之后按这个顺序判读（每步都有明确信号）

```
1) adb logcat -s Unity ActivityManager UnityPlayer
   · "Unity" 首条错误 → 直接定位（缺 boot.config / 找不到 globalgamemanagers / JNI 版本不符）
   · 有 "ANR in jp.co.cygames.umamusume" → re-parent 把主线程卡住了

2) 看首帧：splash 出现 → 消失 → 标题页
   · splash 出现但标题页不来 → Unity 起来了但 Scene 没加载（资源/路径问题）
   · 全黑无 splash → Activity 没起来或被 crash 掉（看 ActivityManager）

3) rail 在右侧、点它游戏不动
   · 游戏跟着动 → 触摸事件穿透，检查 rail 的 clickable/focusable 与 LayoutParams

4) 拖左缘改宽度
   · 改不动 → lp 用的是 MATCH_PARENT 常量而非新宽（要 `lp.width=w; rail.setLayoutParams(lp)`）
```

---

## 六、模型选型那段

同意删除。`DeepSeek-V4.1-Flash` / `Kimi K3.1-Pro` / `GLM-5.4` / `Claude Opus 5.5` 这些型号不存在，
属于幻觉产物，写进排期只会误导。
