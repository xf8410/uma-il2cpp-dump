# HostActivity（B 方案）—— 继承官方 Activity + 右侧窄轨

## 它做什么

官方 `UmamusumeActivity` 只有 5 个方法（`onCreate / AddSplashView / RemoveSplashView /
onRequestPermissionsResult / <init>`），`onCreate` 就三件事：`super.onCreate` → `AddSplashView()` →
`mUnityPlayer.setSystemUiVisibility(0x1706)`。manifest 里 `<application>` 没有 `android:name`，
没有藏在 Application 里的初始化。

所以最省的做法是**继承它**，让 `super.onCreate` 把 Unity 跑起来，我们只往
`android.R.id.content`（本身就是 `FrameLayout`）**同层叠加**一个右侧 rail：

```java
public class HostActivity extends jp.co.cygames.umamusume_activity.UmamusumeActivity {
    protected void onCreate(Bundle b) {
        super.onCreate(b);
        addContentView(rail, lp);     // ★ 不 re-parent
    }
}
```

## 三条不要做

1. **不要 `new UnityPlayer(this)`** —— Unity 2022 的构造是
   `UnityPlayer(Activity, IUnityPlayerLifecycleEvents)`，而生命周期/输入/insets 全在
   `UnityPlayerActivity` 里转发；自己 new = 黑屏 + 无输入。
2. **不要 re-parent Unity 的 View 树** —— `removeView`+`addView` 会让底层 Surface 销毁重建，
   中间 1–2 帧黑屏是**正常现象**，很容易被误判成失败。
3. **不要改包名** —— `/sdcard/Android/data/jp.co.cygames.umamusume/`、
   `/sdcard/Android/media/.../hachimi/`、Firebase、插件规则目录全绑死在这个包名上。

## manifest 必须原样保留的属性

`configChanges`（16 项）、`launchMode=singleTask`、`screenOrientation=userPortrait`、
`hardwareAccelerated`、`theme=UnityThemeSelector`、`exported`。
本脚本只替换 `android:name` 一处，其余不动。

## 用法

```bash
./build-host.sh \
  --base base.apk \
  --config split_config.arm64_v8a.apk \
  --apktool apktool.jar \
  --keystore my.jks --alias key --storepass PASS \
  --out uma-host-test.apk
```

装之前先备份，再卸载（签名不同）：

```bash
adb pull /sdcard/Android/data/jp.co.cygames.umamusume/files ./files.bak
adb uninstall jp.co.cygames.umamusume
adb install -r uma-host-test.apk
adb logcat -s Unity ActivityManager UnityPlayer
```

## 判读顺序

| 现象 | 含义 |
|---|---|
| `Unity` 首条错误 | 缺 `boot.config` / 找不到 `globalgamemanagers` / JNI 版本不符 |
| `ANR in jp.co...` | 主线程被卡（多半是 re-parent 或 rail 里做了重活） |
| splash 出现但标题页不来 | Unity 起来了，Scene 没加载（资源/路径问题） |
| 全黑且无 splash | Activity 没起来 → 看 ActivityManager 的 crash 行 |
| rail 在但游戏跟着动 | 触摸穿透 → 检查 rail 的 `clickable/focusable` 与 `OnTouchListener` |
| 拖左缘改不动宽 | 忘了 `rail.setLayoutParams(lp)` 后再 `requestLayout()` |

## 为什么优先考虑 ImGui

如果侧边栏只是**数据面板 + 按钮 + 滑条**，插件里的 Hachimi `gui_show_window` 直接在进程内画 ImGui，
**完全不用改 Activity、不用重签、每次换版本零成本**。
只有需要 `RecyclerView` / `WebView` / 系统控件这类原生重 UI 时，才值得走本目录的 B 方案。
