package uma.host;

import android.graphics.Color;
import android.graphics.drawable.GradientDrawable;
import android.os.Build;
import android.os.Bundle;
import android.util.TypedValue;
import android.view.Gravity;
import android.view.MotionEvent;
import android.view.View;
import android.view.ViewGroup;
import android.view.WindowInsets;
import android.widget.FrameLayout;
import android.widget.LinearLayout;
import android.widget.TextView;

import java.io.ByteArrayOutputStream;
import java.io.InputStream;
import java.net.HttpURLConnection;
import java.net.URL;
import java.util.concurrent.ExecutorService;
import java.util.concurrent.Executors;

/**
 * B 方案：自己的 Activity + 官方 Unity 引擎。
 *
 * 两条纪律（改之前先看）：
 *   1. 不 new UnityPlayer —— 继承官方 UmamusumeActivity，super.onCreate() 里官方自己建好；
 *   2. 不 re-parent Unity 的 View 树 —— SurfaceView 一 remove 就销毁 Surface，会掉 1~2 帧
 *      黑屏，很容易被误判成"接管失败"。用 addContentView 同层叠加。
 *
 * 结果：Unity 的 View 树一动没动，我们只是 content 这个 FrameLayout 里的第二个孩子。
 */
public class HostActivity extends jp.co.cygames.umamusume_activity.UmamusumeActivity {

    private static final int RAIL_MIN_DP = 56;
    private static final int RAIL_MAX_DP = 260;
    private static final int HANDLE_DP = 12;
    private static final String BRIDGE = "http://127.0.0.1:18765";

    private final ExecutorService io = Executors.newSingleThreadExecutor();

    private LinearLayout rail;
    private FrameLayout.LayoutParams railLp;
    private TextView status;
    private int railWidthPx;
    private float downRawX;
    private int downWidth;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);

        railWidthPx = dp(RAIL_MIN_DP);
        railLp = new FrameLayout.LayoutParams(railWidthPx, ViewGroup.LayoutParams.MATCH_PARENT);
        railLp.gravity = Gravity.END;
        railLp.topMargin = statusBarHeight(); // 沉浸模式下为 0，非沉浸时避让状态栏

        rail = buildRail();
        addContentView(rail, railLp);          // ★ 同层叠加，不碰 Unity
        rail.post(() -> rail.bringToFront());  // 官方 AddSplashView 后加的 View 可能盖住它
    }

    @Override
    protected void onDestroy() {
        io.shutdownNow();
        super.onDestroy();
    }

    // ---------------------------------------------------------------- 侧栏

    private LinearLayout buildRail() {
        LinearLayout box = new LinearLayout(this);
        box.setOrientation(LinearLayout.VERTICAL);
        GradientDrawable bg = new GradientDrawable();
        bg.setColor(0xE60B1220);
        bg.setStroke(dp(1), 0x553A5A96);
        box.setBackground(bg);
        // 关键：自己吃掉触摸，别让事件穿透到下面的 Unity SurfaceView
        box.setClickable(true);
        box.setFocusable(false);

        // 左缘拖拽条：改宽度后必须重新 setLayoutParams，否则不会重排
        View handle = new View(this);
        GradientDrawable hb = new GradientDrawable();
        hb.setColor(0x66FFFFFF);
        handle.setBackground(hb);
        LinearLayout.LayoutParams hlp = new LinearLayout.LayoutParams(
                dp(HANDLE_DP), ViewGroup.LayoutParams.MATCH_PARENT);
        box.addView(handle, hlp);
        handle.setOnTouchListener((v, e) -> {
            switch (e.getActionMasked()) {
                case MotionEvent.ACTION_DOWN:
                    downRawX = e.getRawX();
                    downWidth = railWidthPx;
                    return true;
                case MotionEvent.ACTION_MOVE: {
                    int w = downWidth - (int) (e.getRawX() - downRawX);
                    w = Math.max(dp(RAIL_MIN_DP), Math.min(dp(RAIL_MAX_DP), w));
                    railWidthPx = w;
                    railLp.width = w;
                    rail.setLayoutParams(railLp);   // ← "拖不动"的根因就是漏了这句
                    return true;
                }
                default:
                    return false;
            }
        });

        TextView title = new TextView(this);
        title.setText("URA");
        title.setTextColor(Color.WHITE);
        title.setTextSize(TypedValue.COMPLEX_UNIT_SP, 11);
        title.setGravity(Gravity.CENTER);
        title.setPadding(0, dp(8), 0, dp(4));
        // 点标题 = 收起/展开，省得侧栏一直挡着画面
        title.setOnClickListener(v -> {
            railWidthPx = railWidthPx > dp(RAIL_MIN_DP) ? dp(RAIL_MIN_DP) : dp(140);
            railLp.width = railWidthPx;
            rail.setLayoutParams(railLp);
        });
        box.addView(title, wrap());

        box.addView(button("健康", v -> call("GET", "/health", null)));
        box.addView(button("注入", v -> call("GET", "/api/inject/status", null)));
        box.addView(button("AI 开", v -> call("GET", "/api/ai/toggle?enabled=1", null)));
        box.addView(button("AI 停", v -> call("GET", "/api/ai/toggle?enabled=0", null)));
        box.addView(button("注入开", v -> call("GET", "/api/inject/toggle?on=1", null)));

        status = new TextView(this);
        status.setText("点上面任意一个");
        status.setTextColor(0xFF8FB3FF);
        status.setTextSize(TypedValue.COMPLEX_UNIT_SP, 9);
        status.setPadding(dp(6), dp(8), dp(6), dp(6));
        box.addView(status, wrap());

        return box;
    }

    private TextView button(String label, View.OnClickListener onClick) {
        TextView b = new TextView(this);
        b.setText(label);
        b.setTextColor(Color.WHITE);
        b.setTextSize(TypedValue.COMPLEX_UNIT_SP, 10);
        b.setGravity(Gravity.CENTER);
        b.setPadding(0, dp(9), 0, dp(9));
        GradientDrawable bg = new GradientDrawable();
        bg.setColor(0x33FFFFFF);
        bg.setCornerRadius(dp(4));
        b.setBackground(bg);
        LinearLayout.LayoutParams lp = new LinearLayout.LayoutParams(
                ViewGroup.LayoutParams.MATCH_PARENT, ViewGroup.LayoutParams.WRAP_CONTENT);
        lp.setMargins(dp(4), dp(3), dp(4), dp(3));
        b.setLayoutParams(lp);
        b.setOnClickListener(onClick);
        return b;
    }

    private LinearLayout.LayoutParams wrap() {
        return new LinearLayout.LayoutParams(
                ViewGroup.LayoutParams.MATCH_PARENT, ViewGroup.LayoutParams.WRAP_CONTENT);
    }

    // ---------------------------------------------------------------- 桥

    /** 网络一律走子线程：主线程碰 HttpURLConnection 就是 ANR。 */
    private void call(String method, String path, String body) {
        setStatus("→ " + path);
        io.execute(() -> {
            String result;
            HttpURLConnection c = null;
            try {
                c = (HttpURLConnection) new URL(BRIDGE + path).openConnection();
                c.setRequestMethod(method);
                c.setConnectTimeout(600);
                c.setReadTimeout(1500);
                if (body != null) {
                    c.setDoOutput(true);
                    c.getOutputStream().write(body.getBytes("UTF-8"));
                }
                int code = c.getResponseCode();
                InputStream in = code >= 400 ? c.getErrorStream() : c.getInputStream();
                String text = in == null ? "" : readAll(in);
                result = code + " " + shorten(text, 240);
            } catch (Exception e) {
                // 这里必须把原因打全：targetSdk 36 下没有 usesCleartextTraffic 时，
                // 连 127.0.0.1 也会被 NetworkSecurityPolicy 拦掉，报的是
                // "Cleartext HTTP traffic to 127.0.0.1 not permitted"——
                // 如果只写 bridge down，会被误判成"插件没加载"。
                String msg = e.getMessage() == null ? "" : e.getMessage();
                result = "FAIL " + e.getClass().getSimpleName()
                        + (msg.isEmpty() ? "" : ": " + shorten(msg, 120));
            } finally {
                if (c != null) c.disconnect();
            }
            String finalResult = result;
            runOnUiThread(() -> setStatus(finalResult));
        });
    }

    private void setStatus(String s) {
        if (status != null) status.setText(s);
    }

    private static String readAll(InputStream in) throws Exception {
        ByteArrayOutputStream bos = new ByteArrayOutputStream();
        byte[] buf = new byte[2048];
        int n;
        while ((n = in.read(buf)) > 0) bos.write(buf, 0, n);
        in.close();
        return bos.toString("UTF-8");
    }

    private static String shorten(String s, int max) {
        s = s.replace('\n', ' ').trim();
        return s.length() <= max ? s : s.substring(0, max) + "…";
    }

    // ---------------------------------------------------------------- 尺寸

    private int statusBarHeight() {
        if (Build.VERSION.SDK_INT >= 30) {
            WindowInsets insets = getWindow().getDecorView().getRootWindowInsets();
            if (insets != null) return insets.getInsets(WindowInsets.Type.statusBars()).top;
        }
        int id = getResources().getIdentifier("status_bar_height", "dimen", "android");
        return id > 0 ? getResources().getDimensionPixelSize(id) : 0;
    }

    private int dp(int v) {
        return Math.round(v * getResources().getDisplayMetrics().density);
    }
}
