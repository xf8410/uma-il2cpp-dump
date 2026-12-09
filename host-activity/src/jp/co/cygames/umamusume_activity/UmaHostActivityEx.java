package jp.co.cygames.umamusume_activity;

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
import java.io.OutputStream;
import java.net.InetSocketAddress;
import java.net.Socket;
import java.util.concurrent.ExecutorService;
import java.util.concurrent.Executors;

/**
 * 官方引擎 + 左侧栏。
 *
 * 类名固定 50 个字符：官方清单里原类名只存了一条 UTF-16 字符串，
 * 打包时按等长原地替换，清单其余字节一个不动。改名必须同步改打包脚本。
 *
 * 三条纪律（改之前先看）：
 *   1. 不 new UnityPlayer —— 继承官方 UmamusumeActivity，super.onCreate() 里官方自己建好；
 *   2. 不 re-parent Unity 的 View 树 —— SurfaceView 一 remove 就销毁 Surface，会掉 1~2 帧
 *      黑屏，很容易被误判成"接管失败"。
 *   3. 游戏让位只做"平移 + 等比缩小"，不改 View 的大小 —— Unity 的 View 仍是 content 的孩子，
 *      尺寸也不变。并排/覆盖两种布局靠同一个函数 applyLayout() 切换。
 *
 * 为什么不能把 Unity 的 View 裁窄：Hachimi 画它自己的界面时，点击位置按
 * "整个窗口的尺寸 ÷ 画面尺寸"换算（Hachimi-Edge 的 input_hook.rs，函数 get_ppp）。
 * 画面一旦被裁窄，这个比值就不是 1，点哪里都会偏到左上方，它的界面就点不中。
 * 让 View 保持整屏大小、只缩小显示，这个比值始终是 1，游戏和 Hachimi 的界面都能正常点。
 *
 * 布局（并排模式，竖屏时画面下方会空出一块）：
 *   ┌──────┬──────────────┐
 *   │ 侧栏 │ 官方游戏画面  │
 *   │      ├──────────────┤
 *   │      │    （空）     │
 *   └──────┴──────────────┘
 */
public class UmaHostActivityEx extends UmamusumeActivity {

    /** 侧栏默认宽度。竖屏时屏幕本来就窄，按 104dp 算约占四分之一屏宽。 */
    private static final int RAIL_OPEN_DP = 104;
    private static final int RAIL_MIN_DP = 56;
    private static final int RAIL_MAX_DP = 220;
    private static final int HANDLE_DP = 10;
    /** 侧栏宽度和布局模式的保存位置（下次启动沿用）。 */
    private static final String PREFS = "uma_host";
    /** 插件的桥端口（本机回环）。 */
    private static final int BRIDGE_PORT = 18765;

    private final ExecutorService io = Executors.newSingleThreadExecutor();

    private FrameLayout content;
    private LinearLayout rail;
    private FrameLayout.LayoutParams railLp;
    private TextView status;
    private TextView title;
    private TextView layoutBtn;
    private int railWidthPx;
    private int contentW, contentH;
    /** true = 画面缩小放进侧栏右边的方块；false = 侧栏盖在游戏上。 */
    private boolean sideBySide = true;
    private float downRawX;
    private int downWidth;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);

        content = findViewById(android.R.id.content);
        android.content.SharedPreferences prefs = getSharedPreferences(PREFS, MODE_PRIVATE);
        railWidthPx = Math.max(dp(RAIL_MIN_DP),
                Math.min(dp(RAIL_MAX_DP), dp(prefs.getInt("rail_dp", RAIL_OPEN_DP))));
        sideBySide = prefs.getBoolean("side_by_side", true);
        railLp = new FrameLayout.LayoutParams(railWidthPx, ViewGroup.LayoutParams.MATCH_PARENT);
        railLp.gravity = Gravity.START;
        railLp.topMargin = statusBarHeight();   // 沉浸模式下为 0，非沉浸时避让状态栏

        rail = buildRail();
        addContentView(rail, railLp);
        // 画面尺寸在第一次布局之后才有，之后转屏、分屏尺寸变了也要重算
        content.addOnLayoutChangeListener((v, l, t, r, b, ol, ot, or, ob) -> {
            if (r - l != contentW || b - t != contentH) applyLayout();
        });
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
        contentW = content.getWidth();
        contentH = content.getHeight();
        railLp.width = railWidthPx;
        railLp.leftMargin = cutoutInContent();   // 横屏时刘海多在左侧，别把按钮压在刘海下
        rail.setLayoutParams(railLp);

        int left = railLp.leftMargin + (sideBySide ? railWidthPx : 0);
        float scale = 1f;
        if (sideBySide && contentW > left) {
            // 等比缩小：缩小后的画面左缘在侧栏右侧，右缘正好贴到屏幕边
            scale = (contentW - left) / (float) contentW;
        }
        for (int i = 0; i < content.getChildCount(); i++) {
            View v = content.getChildAt(i);
            if (v == rail) continue;
            ViewGroup.LayoutParams lp = v.getLayoutParams();
            if (lp instanceof FrameLayout.LayoutParams) {
                FrameLayout.LayoutParams flp = (FrameLayout.LayoutParams) lp;
                if (flp.leftMargin != 0) {
                    flp.leftMargin = 0;
                    v.setLayoutParams(flp);
                }
            }
            v.setPivotX(0f);
            v.setPivotY(0f);
            v.setScaleX(scale);
            v.setScaleY(scale);
            v.setTranslationX(sideBySide ? left : 0f);
        }
        rail.bringToFront();
        if (layoutBtn != null) layoutBtn.setText(sideBySide ? "并排（点此改覆盖）" : "覆盖（点此改并排）");
        if (title != null) title.setText(railWidthPx <= dp(RAIL_MIN_DP) ? "展开侧栏" : "侧栏（点此收起）");
    }

    private void saveSettings() {
        getSharedPreferences(PREFS, MODE_PRIVATE).edit()
                .putInt("rail_dp", Math.round(railWidthPx / getResources().getDisplayMetrics().density))
                .putBoolean("side_by_side", sideBySide)
                .apply();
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

        title = new TextView(this);
        title.setText("侧栏（点此收起）");
        title.setTextColor(Color.WHITE);
        title.setTextSize(TypedValue.COMPLEX_UNIT_SP, 11);
        title.setGravity(Gravity.CENTER);
        title.setPadding(dp(4), dp(8), dp(4), dp(4));
        title.setOnClickListener(v -> {
            int target = railWidthPx > dp(RAIL_MIN_DP) ? dp(RAIL_MIN_DP) : dp(RAIL_OPEN_DP);
            railWidthPx = target;
            applyLayout();
            saveSettings();
        });
        col.addView(title, wrap());

        col.addView(button("一键完成任务", v -> call("POST", "/api/daily/run", "{}"), true));
        col.addView(button("任务完成情况", v -> call("GET", "/api/daily/status", null), false));

        col.addView(section("画面"));
        layoutBtn = button("", v -> {
            sideBySide = !sideBySide;
            applyLayout();
            saveSettings();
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
                    saveSettings();          // 拖动过程中只改布局，松手才存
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

    private LinearLayout.LayoutParams wrap() {
        return new LinearLayout.LayoutParams(
                ViewGroup.LayoutParams.MATCH_PARENT, ViewGroup.LayoutParams.WRAP_CONTENT);
    }

    // ---------------------------------------------------------------- 桥

    /**
     * 和插件的桥通信用原始套接字，不用 HttpURLConnection。
     * 原因：系统只拦 HTTP 客户端发出的明文请求（targetSdk 36 默认禁止），
     * 原始套接字不受这个限制，所以不需要改官方清单加权限。
     * 网络一律走子线程：主线程碰网络就是 ANR。
     */
    private void call(String method, String path, String body) {
        setStatus("→ " + path);
        io.execute(() -> {
            String result;
            Socket sock = null;
            try {
                sock = new Socket();
                sock.connect(new InetSocketAddress("127.0.0.1", BRIDGE_PORT), 600);
                sock.setSoTimeout(30000);          // 一键任务要连续领多批，读超时给长一点
                byte[] payload = body == null ? new byte[0] : body.getBytes("UTF-8");
                StringBuilder head = new StringBuilder();
                head.append(method).append(' ').append(path).append(" HTTP/1.1\r\n");
                head.append("Host: 127.0.0.1:").append(BRIDGE_PORT).append("\r\n");
                head.append("Connection: close\r\n");
                if (body != null) {
                    head.append("Content-Type: application/json\r\n");
                    head.append("Content-Length: ").append(payload.length).append("\r\n");
                }
                head.append("\r\n");
                OutputStream out = sock.getOutputStream();
                out.write(head.toString().getBytes("UTF-8"));
                out.write(payload);
                out.flush();
                result = parseResponse(readAll(sock.getInputStream()));
            } catch (Exception e) {
                String msg = e.getMessage() == null ? "" : e.getMessage();
                result = "FAIL " + e.getClass().getSimpleName()
                        + (msg.isEmpty() ? "" : ": " + shorten(msg, 120));
            } finally {
                if (sock != null) try { sock.close(); } catch (Exception ignore) { }
            }
            String finalResult = result;
            runOnUiThread(() -> setStatus(finalResult));
        });
    }

    /** 把 HTTP 响应拆成 "状态码 + 正文"；正文是分块编码时先还原。 */
    private static String parseResponse(byte[] raw) {
        String text;
        try { text = new String(raw, "UTF-8"); }
        catch (Exception e) { text = new String(raw); }
        int sep = text.indexOf("\r\n\r\n");
        if (sep < 0) return shorten(text, 240);
        String head = text.substring(0, sep);
        String body = text.substring(sep + 4);
        int lineEnd = head.indexOf('\n');
        String first = head.substring(0, lineEnd < 0 ? head.length() : lineEnd).trim();
        String[] parts = first.split(" ");
        String code = parts.length > 1 ? parts[1] : "?";
        if (head.toLowerCase().contains("transfer-encoding: chunked")) body = decodeChunked(body);
        return code + " " + shorten(body, 240);
    }

    private static String decodeChunked(String s) {
        StringBuilder out = new StringBuilder();
        int i = 0;
        while (i < s.length()) {
            int j = s.indexOf("\r\n", i);
            if (j < 0) break;
            int n;
            try { n = Integer.parseInt(s.substring(i, j).trim(), 16); }
            catch (NumberFormatException e) { break; }
            if (n == 0) break;
            int end = Math.min(j + 2 + n, s.length());
            out.append(s, j + 2, end);
            i = j + 2 + n + 2;
        }
        return out.toString();
    }

    private void setStatus(String s) {
        if (status != null) status.setText(s);
    }

    private static byte[] readAll(InputStream in) throws Exception {
        ByteArrayOutputStream bos = new ByteArrayOutputStream();
        byte[] buf = new byte[4096];
        int n;
        while ((n = in.read(buf)) > 0) bos.write(buf, 0, n);
        in.close();
        return bos.toByteArray();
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

    /**
     * 刘海在"内容区"里占了多少。系统如果已经把内容区整体挪到刘海右边，
     * 这里就是 0，不能再让一遍（否则侧栏和画面会多偏出去一截）。
     */
    private int cutoutInContent() {
        int[] loc = new int[2];
        if (content != null) content.getLocationInWindow(loc);
        return Math.max(0, cutoutLeft() - loc[0]);
    }

    private int dp(int v) {
        return Math.round(v * getResources().getDisplayMetrics().density);
    }
}
