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
import android.widget.ScrollView;
import android.widget.TextView;

import java.io.ByteArrayOutputStream;
import java.io.InputStream;
import java.net.HttpURLConnection;
import java.net.URL;
import java.util.concurrent.ExecutorService;
import java.util.concurrent.Executors;

/**
 * 官方引擎 + 左侧栏。
 *
 * 三条纪律（改之前先看）：
 *   1. 不 new UnityPlayer —— 继承官方 UmamusumeActivity，super.onCreate() 里官方自己建好；
 *   2. 不 re-parent Unity 的 View 树 —— SurfaceView 一 remove 就销毁 Surface，会掉 1~2 帧
 *      黑屏，很容易被误判成"接管失败"。
 *   3. 游戏让位只改 LayoutParams 的左边距 —— Unity 的 View 仍是 content 的孩子，
 *      只是变窄变矮。并排/覆盖两种布局靠同一个函数 applyLayout() 切换。
 *
 * 布局（并排模式）：
 *   ┌──────┬──────────────────────────┐
 *   │ 侧栏 │  官方游戏画面（自动留黑边） │
 *   └──────┴──────────────────────────┘
 */
public class HostActivity extends jp.co.cygames.umamusume_activity.UmamusumeActivity {

    private static final int RAIL_OPEN_DP = 150;
    private static final int RAIL_MIN_DP = 64;
    private static final int RAIL_MAX_DP = 300;
    private static final int HANDLE_DP = 10;
    private static final String BRIDGE = "http://127.0.0.1:18765";

    private final ExecutorService io = Executors.newSingleThreadExecutor();

    private FrameLayout content;
    private LinearLayout rail;
    private FrameLayout.LayoutParams railLp;
    private TextView status;
    private TextView layoutBtn;
    private int railWidthPx;
    /** true = 游戏让位到侧栏右边；false = 侧栏盖在游戏上。 */
    private boolean sideBySide = true;
    private float downRawX;
    private int downWidth;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);

        content = findViewById(android.R.id.content);
        railWidthPx = dp(RAIL_OPEN_DP);
        railLp = new FrameLayout.LayoutParams(railWidthPx, ViewGroup.LayoutParams.MATCH_PARENT);
        railLp.gravity = Gravity.START;
        railLp.topMargin = statusBarHeight();   // 沉浸模式下为 0，非沉浸时避让状态栏
        railLp.leftMargin = cutoutLeft();       // 横屏时刘海多在左侧，别把按钮压在刘海下

        rail = buildRail();
        addContentView(rail, railLp);
        applyLayout();
    }

    @Override
    protected void onDestroy() {
        io.shutdownNow();
        super.onDestroy();
    }

    /**
     * 官方会在启动中途 addContentView（开屏图等），新 View 默认铺满整屏、盖住侧栏。
     * 这里每次 content 变化都重新让位，并把侧栏提到最前。
     */
    @Override
    public void onContentChanged() {
        super.onContentChanged();
        if (content != null && rail != null) applyLayout();
    }

    // ---------------------------------------------------------------- 布局

    private void applyLayout() {
        if (rail == null || content == null) return;
        railLp.width = railWidthPx;
        rail.setLayoutParams(railLp);

        int inset = cutoutLeft() + (sideBySide ? railWidthPx : 0);
        for (int i = 0; i < content.getChildCount(); i++) {
            View v = content.getChildAt(i);
            if (v == rail) continue;
            ViewGroup.LayoutParams lp = v.getLayoutParams();
            if (!(lp instanceof FrameLayout.LayoutParams)) continue;
            FrameLayout.LayoutParams flp = (FrameLayout.LayoutParams) lp;
            if (flp.leftMargin == inset) continue;
            flp.leftMargin = inset;
            v.setLayoutParams(flp);
        }
        rail.bringToFront();
        if (layoutBtn != null) layoutBtn.setText(sideBySide ? "并排（点此改覆盖）" : "覆盖（点此改并排）");
    }

    // ---------------------------------------------------------------- 侧栏

    private LinearLayout buildRail() {
        LinearLayout box = new LinearLayout(this);      // 横向：[按钮列][拖拽条]
        box.setOrientation(LinearLayout.HORIZONTAL);
        GradientDrawable bg = new GradientDrawable();
        bg.setColor(0xE60B1220);
        bg.setStroke(dp(1), 0x553A5A96);
        box.setBackground(bg);
        // 关键：自己吃掉触摸，别让事件穿透到旁边的 Unity SurfaceView
        box.setClickable(true);
        box.setFocusable(false);

        LinearLayout col = new LinearLayout(this);     // 纵向按钮列，超出可滚动
        col.setOrientation(LinearLayout.VERTICAL);
        ScrollView scroll = new ScrollView(this);
        scroll.setVerticalScrollBarEnabled(false);
        scroll.addView(col);
        box.addView(scroll, new LinearLayout.LayoutParams(
                0, ViewGroup.LayoutParams.MATCH_PARENT, 1f));

        TextView title = new TextView(this);
        title.setText("侧栏（点标题收起/展开）");
        title.setTextColor(Color.WHITE);
        title.setTextSize(TypedValue.COMPLEX_UNIT_SP, 11);
        title.setGravity(Gravity.CENTER);
        title.setPadding(dp(4), dp(8), dp(4), dp(4));
        title.setOnClickListener(v -> {
            int target = railWidthPx > dp(RAIL_MIN_DP) ? dp(RAIL_MIN_DP) : dp(RAIL_OPEN_DP);
            railWidthPx = target;
            applyLayout();
        });
        col.addView(title, wrap());

        col.addView(button("一键完成任务", v -> call("POST", "/api/daily/run", "{}"), true));
        col.addView(button("任务完成情况", v -> call("GET", "/api/daily/status", null), false));

        col.addView(section("画面"));
        layoutBtn = button("", v -> {
            sideBySide = !sideBySide;
            applyLayout();
        }, false);
        col.addView(layoutBtn);

        col.addView(section("插件"));
        col.addView(button("AI 开", v -> call("GET", "/api/ai/toggle?enabled=1", null), false));
        col.addView(button("AI 停", v -> call("GET", "/api/ai/toggle?enabled=0", null), false));
        col.addView(button("注入开", v -> call("GET", "/api/inject/toggle?on=1", null), false));
        col.addView(button("注入关", v -> call("GET", "/api/inject/toggle?on=0", null), false));
        col.addView(button("注入状态", v -> call("GET", "/api/inject/status", null), false));
        col.addView(button("健康", v -> call("GET", "/health", null), false));

        status = new TextView(this);
        status.setText("点上面任意一个");
        status.setTextColor(0xFF8FB3FF);
        status.setTextSize(TypedValue.COMPLEX_UNIT_SP, 9);
        status.setPadding(dp(6), dp(8), dp(6), dp(6));
        col.addView(status, wrap());

        // 右缘拖拽条：侧栏在左，向右拖变宽。改宽度后必须走 applyLayout 让游戏跟着让位。
        View handle = new View(this);
        GradientDrawable hb = new GradientDrawable();
        hb.setColor(0x66FFFFFF);
        handle.setBackground(hb);
        box.addView(handle, new LinearLayout.LayoutParams(
                dp(HANDLE_DP), ViewGroup.LayoutParams.MATCH_PARENT));
        handle.setOnTouchListener((v, e) -> {
            switch (e.getActionMasked()) {
                case MotionEvent.ACTION_DOWN:
                    downRawX = e.getRawX();
                    downWidth = railWidthPx;
                    return true;
                case MotionEvent.ACTION_MOVE: {
                    int w = downWidth + (int) (e.getRawX() - downRawX);
                    railWidthPx = Math.max(dp(RAIL_MIN_DP), Math.min(dp(RAIL_MAX_DP), w));
                    applyLayout();
                    return true;
                }
                case MotionEvent.ACTION_UP:
                case MotionEvent.ACTION_CANCEL:
                    return true;
                default:
                    return false;
            }
        });
        return box;
    }

    private TextView section(String label) {
        TextView t = new TextView(this);
        t.setText(label);
        t.setTextColor(0xFFB9C6E8);
        t.setTextSize(TypedValue.COMPLEX_UNIT_SP, 9);
        t.setPadding(dp(6), dp(8), dp(6), dp(2));
        return t;
    }

    private TextView button(String label, View.OnClickListener onClick, boolean primary) {
        TextView b = new TextView(this);
        b.setText(label);
        b.setTextColor(primary ? 0xFF0B1220 : Color.WHITE);
        b.setTextSize(TypedValue.COMPLEX_UNIT_SP, 10);
        b.setGravity(Gravity.CENTER);
        b.setPadding(dp(4), dp(9), dp(4), dp(9));
        b.setSingleLine(false);
        GradientDrawable bg = new GradientDrawable();
        bg.setColor(primary ? 0xFFE8C56A : 0x33FFFFFF);
        bg.setCornerRadius(dp(4));
        b.setBackground(bg);
        LinearLayout.LayoutParams lp = new LinearLayout.LayoutParams(
                ViewGroup.LayoutParams.MATCH_PARENT, ViewGroup.LayoutParams.WRAP_CONTENT);
        lp.setMargins(dp(4), dp(3), dp(4), dp(3));
        b.setLayoutParams(lp);
        b.setOnClickListener(onClick);
        return b;
    }

    private TextView button(String label, View.OnClickListener onClick) {
        return button(label, onClick, false);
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
                c.setReadTimeout(30000);      // 一键任务要连续领多批，读超时给长一点
                if (body != null) {
                    c.setDoOutput(true);
                    c.setRequestProperty("Content-Type", "application/json");
                    c.getOutputStream().write(body.getBytes("UTF-8"));
                }
                int code = c.getResponseCode();
                InputStream in = code >= 400 ? c.getErrorStream() : c.getInputStream();
                String text = in == null ? "" : readAll(in);
                result = code + " " + shorten(text, 240);
            } catch (Exception e) {
                // 这里必须把原因打全：targetSdk 36 下没有 usesCleartextTraffic 时，
                // 连 127.0.0.1 也会被 NetworkSecurityPolicy 拦掉。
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

    private int cutoutLeft() {
        if (Build.VERSION.SDK_INT >= 30) {
            WindowInsets insets = getWindow().getDecorView().getRootWindowInsets();
            if (insets != null) return insets.getInsets(WindowInsets.Type.displayCutout()).left;
        }
        return 0;
    }

    private int dp(int v) {
        return Math.round(v * getResources().getDisplayMetrics().density);
    }
}
