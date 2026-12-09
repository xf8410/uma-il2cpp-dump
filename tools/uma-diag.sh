#!/usr/bin/env bash
# 装包 / 抓日志 / 判读，一条命令跑完。
#
#   bash uma-diag.sh                 # 用同目录的 uma-host-test.apk
#   bash uma-diag.sh path/to/x.apk   # 指定包
#
# 退出后看最后那张判定表：每行都是"是/否 + 依据"，不是猜。
set -u
HERE="$(cd "$(dirname "$0")" && pwd)"
APK="${1:-$HERE/uma-host-test.apk}"
PKG="jp.co.cygames.umamusume"
DATA="/sdcard/Android/data/$PKG"
STAMP="$(date +%Y%m%d-%H%M%S)"
OUT="$HERE/diag-$STAMP"
mkdir -p "$OUT"

say() { printf '\n\033[1;36m== %s\033[0m\n' "$*"; }
warn() { printf '\033[1;33m! %s\033[0m\n' "$*"; }

command -v adb >/dev/null || { echo "没有 adb，先装 platform-tools"; exit 1; }
[ -f "$APK" ] || { echo "找不到 $APK"; exit 1; }

say "0/6 设备"
adb devices | sed -n '2,$p' | grep -q "device$" || { echo "没有已授权设备"; adb devices; exit 1; }
adb shell getprop ro.product.cpu.abi

say "0.5/6 装之前先验包（四项，缺工具就跳过对应项）"
if [ -f "$APK" ]; then
  # ① dex 序号：有没有覆盖官方已有的 dex
  python3 - "$APK" <<'PY' 2>/dev/null || echo "  ① 跳过（需要 python3）"
import sys, zipfile, re
with zipfile.ZipFile(sys.argv[1]) as z:
    dex = sorted(n for n in z.namelist() if re.fullmatch(r"classes\d*\.dex", n))
print("  ① dex:", dex, "→ 尾号是新增的那个" if dex else "→ 没有 dex！")
PY
  # ② .so 压缩方式与 extractNativeLibs 是否自洽
  python3 - "$APK" <<'PY' 2>/dev/null || echo "  ② 跳过"
import sys, zipfile
with zipfile.ZipFile(sys.argv[1]) as z:
    try:
        i = z.getinfo("lib/arm64-v8a/libil2cpp.so")
        print("  ② libil2cpp:", "STORED" if i.compress_type == zipfile.ZIP_STORED else "DEFLATED",
              f"({i.file_size} B)")
    except KeyError:
        print("  ② libil2cpp: 缺失！")
PY
  if command -v aapt2 >/dev/null 2>&1 || [ -x /opt/android-sdk/build-tools/34.0.0/aapt2 ]; then
    AAPT2="$(command -v aapt2 || echo /opt/android-sdk/build-tools/34.0.0/aapt2)"
    M="$("$AAPT2" dump xmltree --file AndroidManifest.xml "$APK" 2>/dev/null)"
    echo "$M" | grep -q "extractNativeLibs(0x010104ea)=false" && echo "  ② extractNativeLibs=false → .so 必须 STORED" || echo "  ② extractNativeLibs=true → 压缩也没事，安装时解压"
    echo "  ③ $("$AAPT2" dump badging "$APK" 2>/dev/null | grep '^launchable-activity' | cut -c1-70)"
  else
    echo "  ②③ 跳过（没有 aapt2）"
  fi
  unzip -l "$APK" 2>/dev/null | grep -qE "assets/bin/Data/(boot\.config|globalgamemanagers)" \
    && echo "  ④ assets/bin/Data: 在" || echo "  ④ assets/bin/Data: 缺 boot.config/globalgamemanagers"
fi

say "1/6 备份 /sdcard/Android/data/$PKG"
# 卸载会连这块外部目录一起删：uma_so（插件）、inject（替换规则）、gacha 都在里面
if adb shell "[ -d $DATA ]" 2>/dev/null; then
  adb pull "$DATA" "$OUT/data-backup" >/dev/null 2>&1 \
    && echo "  已备份到 $OUT/data-backup" \
    || warn "备份失败（可能无权限），继续但请自行确认 uma_so/inject 有没有别处副本"
else
  echo "  设备上没有该目录，跳过"
fi

say "2/6 卸载旧包（签名不同，必须卸）"
adb uninstall "$PKG" 2>&1 | tail -1

say "3/6 安装"
adb install -r "$APK" 2>&1 | tail -2

say "4/6 清日志 + 启动"
adb logcat -c 2>/dev/null
adb shell am start -n "$PKG/jp.co.cygames.umamusume_activity.UmaHostActivityEx" >/dev/null 2>&1
echo "  等 25 秒让 Unity 起完…"
sleep 25

say "5/6 抓日志"
adb logcat -d -v time > "$OUT/logcat.txt" 2>/dev/null
grep -c . "$OUT/logcat.txt" | sed 's/^/  行数: /'
# 只留能定性问题的关键字，别让人翻三万行
grep -E "FATAL EXCEPTION|AndroidRuntime|ANR in|dlopen failed|library .* not found|Unity *(GfxDevice|Renderer|Vulkan|OpenGL)|boot\.config|globalgamemanagers|Il2Cpp|UnsatisfiedLink" \
  "$OUT/logcat.txt" | tail -80 > "$OUT/logcat-key.txt"
echo "  关键日志: $OUT/logcat-key.txt"

# 首帧硬信号：不看 logcat 猜，直接问 SurfaceFlinger/GFX 到底画了几帧
gfx="$(adb shell dumpsys gfxinfo "$PKG" 2>/dev/null | grep -E "Total frames rendered|Janky frames" | head -2 | tr '\n' ' ')"
echo "  gfxinfo: ${gfx:-无（进程没起来，或 gfxinfo 取不到）}"

# 前台确认：要看到 jp.co.cygames.umamusume_activity.UmaHostActivityEx，不是 AppLauncherActivity
res="$(adb shell dumpsys activity activities 2>/dev/null | grep -E "mResumedActivity|topResumedActivity" | head -2 | tr '\n' ' ')"
echo "  前台: ${res:-未读到}"

say "6/6 桥（把设备 18765 转到本机）"
adb forward tcp:18765 tcp:18765 >/dev/null 2>&1
BR=""
for p in /health /status; do
  r="$(curl -sS -m 2 "http://127.0.0.1:18765$p" 2>&1 | head -c 200)"
  if [ -n "$r" ] && ! echo "$r" | grep -qi "refused\|failed"; then BR="$p -> $r"; break; fi
done

# ------------------------------------------------------------------ 判定
say "判定"

has() { grep -qiE "$1" "$OUT/logcat.txt"; }

row() { printf '  %-26s %s\n' "$1" "$2"; }

if adb shell pm path "$PKG" >/dev/null 2>&1; then
  row "装上了" "是"
else
  row "装上了" "否 ← 安装失败，看第 3 步输出"
fi

if adb shell dumpsys activity activities 2>/dev/null | grep -q "jp.co.cygames.umamusume_activity.UmaHostActivityEx"; then
  row "HostActivity 在前台" "是"
else
  row "HostActivity 在前台" "否 ← 点图标进的是官方 Activity，看下面第 ③ 项"
fi

if has "FATAL EXCEPTION"; then
  row "崩溃" "有 ← $(grep -m1 -A2 'FATAL EXCEPTION' "$OUT/logcat.txt" | tr '\n' ' ' | cut -c1-160)"
else
  row "崩溃" "无"
fi

if has "ANR in $PKG"; then
  row "ANR" "有 ← 主线程被卡（re-parent / 同步网络）"
else
  row "ANR" "无"
fi

if has "^.*Unity.*(Initialize engine|Loading player data|GfxDevice)"; then
  row "Unity 引擎起来" "是"
elif has "Unable to find|globalgamemanagers|boot.config|dlopen failed"; then
  row "Unity 引擎起来" "否 ← $(grep -m1 -E 'Unable to find|globalgamemanagers|boot.config|dlopen failed' "$OUT/logcat.txt" | cut -c1-160)"
else
  row "Unity 引擎起来" "看不出 ← 手动翻 logcat-key.txt"
fi

frames="$(echo "$gfx" | grep -oE 'Total frames rendered: [0-9]+' | grep -oE '[0-9]+' | head -1)"
if [ -n "$frames" ] && [ "$frames" -gt 0 ] 2>/dev/null; then
  row "首帧（gfxinfo）" "是，已渲染 $frames 帧"
elif [ -n "$frames" ]; then
  row "首帧（gfxinfo）" "否，0 帧 ← Activity 起来了但没画，看 dlopen failed / boot.config"
else
  row "首帧（gfxinfo）" "取不到 ← 进程没起来或系统不支持，回看 logcat-key.txt"
fi

if [ -n "$BR" ]; then
  row "插件桥 18765" "通 ← ${BR:0:120}"
else
  row "插件桥 18765" "不通 ← 正常：这个包里没带 hachimi；有装才通"
fi

cat <<'EOF'

  ── 怎么读 ──
  装上了 + 在前台 + 无崩溃 + 引擎起来 + 首帧显示
      → B 方案成立：官方引擎在自己的 Activity 里跑起来了。
  引擎起来但首帧不来
      → 资源/场景问题，不是 Activity 问题（官方 libmain 找不到 assets）。
  有 ANR
      → 主线程被卡；侧栏网络已走子线程，先看是不是别的东西。
  桥不通但其它都通
      → 只说明这个包没带 hachimi，不影响 B 的结论。
EOF

echo
echo "日志目录: $OUT"
