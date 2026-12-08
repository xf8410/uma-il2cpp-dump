package uma.host;

import android.app.Activity;
import android.graphics.Color;
import android.os.Build;
import android.os.Bundle;
import android.view.Gravity;
import android.view.MotionEvent;
import android.view.View;
import android.view.ViewGroup;
import android.view.WindowInsets;
import android.widget.Button;
import android.widget.FrameLayout;
import android.widget.LinearLayout;
import android.widget.TextView;

/**
 * HostActivity —— 继承官方 Activity，在 Unity 视图之上叠加右侧窄轨。
 *
 * 设计要点（都是为了不踩坑）：
 *   1. 不 new UnityPlayer、不 re-parent Unity 的 View 树 → Surface 不会被重建，焦点不丢；
 *   2. 用 addContentView(...) 往 android.R.id.content（本身就是 FrameLayout）同层叠加；
 *   3. rail 自己吃掉触摸事件（OnTouchListener 返回 true），避免点按钮时游戏跟着动；
 *   4. 顶部留状态栏高度，避免被刘海/状态栏压住；
 *   5. 左缘 8dp 拖拽条，实时改 LayoutParams.width 再 setLayoutParams。
 *
 * 依赖：宿主 APK 内已有 jp.co.cygames.umamusume_activity.UmamusumeActivity（官方类）。
 * 编译时用 stub/ 下的同名空类骗过 javac，dex 里只打进 uma.host.HostActivity。
 */
public class HostActivity extends jp.co.cygames.umamusume_activity.UmamusumeActivity {

    private static final int RAIL_MIN_DP = 48;
    private static final int RAIL_MAX_DP = 420;
    private static final int RAIL_DEFAULT_DP = 56;
    private static final int HANDLE_DP = 10;

    private View rail;
    private FrameLayout.LayoutParams railLp;
    private int density;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);   // 官方初始化：UnityPlayer 在这里被创建，一行没动

        density = getResources().getDisplayMetrics().density;

        FrameLayout.LayoutParams lp = new FrameLayout.LayoutParams(
                dp(RAIL_DEFAULT_DP), ViewGroup.LayoutParams.MATCH_PARENT, Gravity.END);
        lp.topMargin = statusBarHeight();
        railLp = lp;

        rail = buildRail();
        // 关键：同层叠加，不 remove/add Unity 的 View
        addContentView(rail, lp);

        // splash 可能后加进来盖住 rail，确保 rail 在最上层
        rail.post(new Runnable() {
            @Override public void run() { rail.bringToFront(); }
        });
    }

    /** 右侧窄轨：拖拽条 + 一列按钮（示例）。 */
    private View buildRail() {
        LinearLayout root = new LinearLayout(this);
        root.setOrientation(LinearLayout.HORIZONTAL);
        root.setClickable(true);
        root.setFocusable(false);
        // 自己消费触摸，防止事件穿透到下面的 Unity SurfaceView
        root.setOnTouchListener(new View.OnTouchListener() {
            @Override public boolean onTouch(View v, MotionEvent e) { return true; }
        });

        // —— 左缘拖拽条 ——
        View handle = new View(this);
        handle.setBackgroundColor(0x66FFFFFF);
        LinearLayout.LayoutParams hlp = new LinearLayout.LayoutParams(dp(HANDLE_DP),
                ViewGroup.LayoutParams.MATCH_PARENT);
        root.addView(handle, hlp);
        handle.setOnTouchListener(new DragListener());

        // —— 面板本体 ——
        LinearLayout panel = new LinearLayout(this);
        panel.setOrientation(LinearLayout.VERTICAL);
        panel.setBackgroundColor(0xCC101014);
        panel.setPadding(dp(6), dp(8), dp(6), dp(8));
        LinearLayout.LayoutParams plp = new LinearLayout.LayoutParams(0,
                ViewGroup.LayoutParams.MATCH_PARENT, 1f);
        root.addView(panel, plp);

        TextView title = new TextView(this);
        title.setText("URA");
        title.setTextColor(Color.WHITE);
        title.setTextSize(11);
        panel.addView(title);

        panel.addView(makeButton("开始", new View.OnClickListener() {
            @Override public void onClick(View v) { /* TODO: 调插件 HTTP 接口 */ }
        }));
        panel.addView(makeButton("状态", new View.OnClickListener() {
            @Override public void onClick(View v) { /* TODO: /status */ }
        }));
        panel.addView(makeButton("收起", new View.OnClickListener() {
            @Override public void onClick(View v) { setRailWidth(dp(RAIL_MIN_DP)); }
        }));

        return root;
    }

    private Button makeButton(String text, View.OnClickListener l) {
        Button b = new Button(this);
        b.setText(text);
        b.setTextSize(11);
        b.setAllCaps(false);
        b.setOnClickListener(l);
        LinearLayout.LayoutParams lp = new LinearLayout.LayoutParams(
                ViewGroup.LayoutParams.MATCH_PARENT, dp(36));
        lp.topMargin = dp(6);
        b.setLayoutParams(lp);
        return b;
    }

    /** 左缘拖拽：向右拖变宽，向左拖变窄。 */
    private class DragListener implements View.OnTouchListener {
        private float downX;
        private int startWidth;

        @Override public boolean onTouch(View v, MotionEvent e) {
            switch (e.getActionMasked()) {
                case MotionEvent.ACTION_DOWN:
                    downX = e.getRawX();
                    startWidth = railLp.width;
                    return true;
                case MotionEvent.ACTION_MOVE: {
                    int dx = (int) (downX - e.getRawX());   // 往左拖 dx 为正 → 变宽
                    int w = clamp(startWidth + dx, dp(RAIL_MIN_DP), dp(RAIL_MAX_DP));
                    setRailWidth(w);
                    return true;
                }
                case MotionEvent.ACTION_UP:
                case MotionEvent.ACTION_CANCEL:
                    return true;
            }
            return false;
        }
    }

    private void setRailWidth(int px) {
        railLp.width = px;
        rail.setLayoutParams(railLp);   // ★ 必须重新 set，否则不生效
        rail.requestLayout();
    }

    private static int clamp(int v, int lo, int hi) { return v < lo ? lo : (v > hi ? hi : v); }

    private int dp(int v) { return (int) (v * density + 0.5f); }

    /** 状态栏高度：优先用 WindowInsets，取不到退回资源里查。 */
    private int statusBarHeight() {
        if (Build.VERSION.SDK_INT >= 23) {
            WindowInsets insets = getWindow().getDecorView().getRootWindowInsets();
            if (insets != null) {
                if (Build.VERSION.SDK_INT >= 30) {
                    return insets.getInsets(WindowInsets.Type.statusBars()).top;
                }
                return insets.getSystemWindowInsetTop();
            }
        }
        int id = getResources().getIdentifier("status_bar_height", "dimen", "android");
        return id > 0 ? getResources().getDimensionPixelSize(id) : dp(24);
    }
}
