package jp.co.cygames.umamusume_activity;

import android.app.Activity;
import android.os.Bundle;

/**
 * 仅用于 javac 编译期的占位类（官方类在 dex 里，编译期不需要真实现）。
 * 打包时不要把这个 stub 打进 dex —— build-host.sh 里 javac 只编 src/，d8 只输入 HostActivity.class。
 */
public class UmamusumeActivity extends Activity {
    @Override protected void onCreate(Bundle b) { super.onCreate(b); }
}
