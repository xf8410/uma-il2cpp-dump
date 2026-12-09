#!/usr/bin/env bash
# 从官方 base.apk + split_config 一键产出 HostActivity 版 APK
#
# 用法：
#   ./build-host.sh --base base.apk --config split_config.arm64_v8a.apk \
#                   --apktool apktool.jar --keystore my.jks --alias key --storepass PASS \
#                   --out uma-host-test.apk
#
# 依赖：java(11+)、apktool.jar、Android SDK build-tools（d8/zipalign/apksigner）、android.jar
#
# 相对第一版改了四处（都是会让整次测试得出错误结论的地方）：
#   ① 第 5 步给 <application> 加 usesCleartextTraffic="true"
#      targetSdk 36 下不加，连 http://127.0.0.1:18765 都会被拦，
#      报 "Cleartext HTTP traffic to 127.0.0.1 not permitted"，
#      而侧栏只会显示 FAIL，很容易被误读成"插件没加载"。
#   ② 第 5 步把 OMOTENASHI_PUSH_LAUNCH_ACTIVITY 也指向 HostActivity
#      不改它，从通知点进来就是官方 Activity、没有侧栏。
#   ③ 第 7 步 dex 序号取 max(idx)+1，不再写死 classes4.dex
#      原包若已有 classes4.dex，写死就会覆盖掉官方的 dex → ClassNotFound → 黑屏。
#   ④ 第 9 步加静态自检：dex 序号 / .so 存储 vs extractNativeLibs / 启动入口 / Unity 数据
#      装之前先过这四项，别用装机去试错。
set -euo pipefail

BASE=""; CONFIG=""; APKTOOL=""; KS=""; ALIAS=""; SP=""; OUT="uma-host-test.apk"
SDK="${ANDROID_SDK_ROOT:-${ANDROID_HOME:-}}"; ANDROID_JAR=""; D8=""; ZIPALIGN=""; APKSIGNER=""
HACHIMI=""; PLUGINS=()      # ⑤ --hachimi 给了才注入；插件可给多个
HOST_CLASS="uma.host.HostActivity"
TARGET_ACTIVITY="jp.co.cygames.umamusume_activity.UmamusumeActivity"

while [ $# -gt 0 ]; do
  case "$1" in
    --base) BASE="$2"; shift 2;;
    --config) CONFIG="$2"; shift 2;;
    --apktool) APKTOOL="$2"; shift 2;;
    --keystore) KS="$2"; shift 2;;
    --alias) ALIAS="$2"; shift 2;;
    --storepass) SP="$2"; shift 2;;
    --out) OUT="$2"; shift 2;;
    --android-jar) ANDROID_JAR="$2"; shift 2;;
    --hachimi) HACHIMI="$2"; shift 2;;
    --plugin) PLUGINS+=("$2"); shift 2;;
    *) echo "未知参数 $1"; exit 2;;
  esac
done

[ -n "$BASE" ] && [ -n "$CONFIG" ] && [ -n "$APKTOOL" ] && [ -n "$KS" ] || {
  echo "缺少必需参数（--base/--config/--apktool/--keystore）"; exit 2; }

# 找 build-tools
if [ -z "$ANDROID_JAR" ]; then
  [ -z "$SDK" ] && { echo "未设置 ANDROID_SDK_ROOT / ANDROID_HOME，或用 --android-jar 指定"; exit 2; }
  BT="$(ls -d "$SDK"/build-tools/* 2>/dev/null | sort -V | tail -1)"
  [ -z "$BT" ] && { echo "在 $SDK 下找不到 build-tools"; exit 2; }
  ANDROID_JAR="$SDK/platforms/$(ls "$SDK/platforms" | sort -V | tail -1)/android.jar"
  D8="$BT/d8"; ZIPALIGN="$BT/zipalign"; APKSIGNER="$BT/apksigner"
  AAPT2="$BT/aapt2"
else
  AAPT2="$(dirname "$D8")/aapt2"
fi
for f in "$ANDROID_JAR" "$D8" "$ZIPALIGN" "$APKSIGNER"; do
  [ -x "$f" ] || [ -f "$f" ] || { echo "缺少工具: $f"; exit 2; }
done

WORK="$(mktemp -d)"; trap 'rm -rf "$WORK"' EXIT
echo "[1/9] 解包 base.apk（保持 res/smali 原样）"
java -jar "$APKTOOL" d -f -s -o "$WORK/dec" "$BASE" >/dev/null

echo "[2/9] 合并 split 的 lib/ 与 assets/"
mkdir -p "$WORK/split"
( cd "$WORK/split" && unzip -q -o "$CONFIG" )
cp -a "$WORK/split/lib/." "$WORK/dec/lib/" 2>/dev/null || true
if [ -d "$WORK/split/assets" ]; then cp -a "$WORK/split/assets/." "$WORK/dec/assets/" 2>/dev/null || true; fi

# ⑤ 注入 Hachimi（做法与 UmaPatcher-Edge 的 installModLib 完全一致）：
#   官方 libmain.so → libmain_orig.so      （Hachimi 的 JNI_OnLoad 会 dlopen 它）
#   Hachimi 的 libmain-arm64-v8a.so → libmain.so
#   插件 → lib/arm64-v8a/libhachimi_*.so    （Hachimi 按这个前缀自动扫描加载）
# 不给 --hachimi 就跳过，产物和以前一样是"纯外壳 + 官方引擎"。
OFFICIAL_LIBMAIN_SHA=""; HACHIMI_SHA=""
if [ -n "$HACHIMI" ]; then
  LIBDIR="$WORK/dec/lib/arm64-v8a"
  [ -f "$LIBDIR/libmain.so" ] || { echo "找不到 $LIBDIR/libmain.so"; exit 2; }
  [ -f "$HACHIMI" ] || { echo "找不到 Hachimi 加载器: $HACHIMI"; exit 2; }
  OFFICIAL_LIBMAIN_SHA="$(sha256sum "$LIBDIR/libmain.so" | cut -d' ' -f1)"
  mv "$LIBDIR/libmain.so" "$LIBDIR/libmain_orig.so"
  cp -f "$HACHIMI" "$LIBDIR/libmain.so"
  HACHIMI_SHA="$(sha256sum "$LIBDIR/libmain.so" | cut -d' ' -f1)"
  echo "$HACHIMI_SHA" > "$WORK/.hachimi_sha"
  echo "  Hachimi 加载器 → libmain.so ($(stat -c %s "$HACHIMI") B)"
  for p in "${PLUGINS[@]}"; do
    [ -f "$p" ] || { echo "找不到插件: $p"; exit 2; }
    name="$(basename "$p")"
    case "$name" in libhachimi_*.so) ;; *) name="libhachimi_$name";; esac
    case "$name" in *.so) ;; *) name="$name.so";; esac
    cp -f "$p" "$LIBDIR/$name"
    echo "  插件 → $name ($(stat -c %s "$p") B)"
  done
fi

echo "[3/9] 编 HostActivity（stub 只用于 javac，不进 dex）"
mkdir -p "$WORK/classes"
# stub 必须整目录一起编：有的 stub 直接 extends Activity，
# 有的 extends com.unity3d.player.UnityPlayerActivity —— 后者还需要 UnityPlayer 的 stub，
# 只编单个文件会报 "package com.unity3d.player does not exist"。
javac -source 8 -target 8 -nowarn -encoding UTF-8 \
  -cp "$ANDROID_JAR" \
  -d "$WORK/classes" \
  $(find "$(dirname "$0")/stub" -name '*.java') \
  "$(dirname "$0")/src/uma/host/HostActivity.java"

echo "[4/9] d8 → classes.dex"
# 只把 HostActivity（含内部类）打进 dex，stub 不进
mkdir -p "$WORK/dexsrc/uma/host" "$WORK/out"
cp -a "$WORK/classes/uma" "$WORK/dexsrc/" 2>/dev/null || true
"$D8" --min-api 31 --output "$WORK/out" $(find "$WORK/dexsrc" -name '*.class')

echo "[5/9] 改 manifest：启动类 + 明文 HTTP + 推送入口"
M="$WORK/dec/AndroidManifest.xml"
python3 - "$M" "$TARGET_ACTIVITY" "$HOST_CLASS" <<'PY'
import re, sys
path, old, new = sys.argv[1], sys.argv[2], sys.argv[3]
s = open(path, encoding='utf-8').read()

# 只替换：<activity ... android:name="<old>" ...>  →  new
pat = re.compile(r'(<activity\b[^>]*?)android:name="' + re.escape(old) + r'"', re.S)
s, n = pat.subn(lambda m: m.group(1) + 'android:name="' + new + '"', s, count=1)
if n == 0:
    sys.exit("未找到目标 activity 的 android:name=%s" % old)

# ① 明文 HTTP：加在 <application> 上（不是 <activity>）
if 'usesCleartextTraffic' not in s:
    i = s.index('<application ')
    s = (s[:i] + '<application android:usesCleartextTraffic="true" '
         + s[i + len('<application '):])

# ② 推送点击目标
push_old = ('android:name="OMOTENASHI_PUSH_LAUNCH_ACTIVITY" android:value="'
            + old + '"')
if push_old in s:
    s = s.replace(
        push_old,
        'android:name="OMOTENASHI_PUSH_LAUNCH_ACTIVITY" android:value="' + new + '"',
        1)
    print("  manifest: 推送入口 → %s" % new)

open(path, 'w', encoding='utf-8').write(s)

# 自检：这几项少一个就是旋转重启 / 黑屏 / 状态栏错位
act = re.search(r'<activity[^>]*' + re.escape(new) + r'[^>]*>', s).group(0)
for need in ('configChanges=', 'launchMode="singleTask"',
             'screenOrientation="userPortrait"',
             'hardwareAccelerated="true"', 'exported="true"'):
    assert need in act, "activity 属性丢了：%s" % need
print("  manifest: %s → %s；activity 属性 5 项齐全" % (old, new))
PY

echo "[6/9] 回包"
java -jar "$APKTOOL" b -o "$WORK/unsigned.apk" "$WORK/dec" >/dev/null

echo "[7/9] 追加新 dex（序号取 max+1，不覆盖官方已有 dex）"
mkdir -p "$WORK/repack"
( cd "$WORK/repack" && unzip -q -o "$WORK/unsigned.apk" )
python3 - "$WORK/repack" "$WORK/out/classes.dex" <<'PY'
import os, re, shutil, sys
rep, dex = sys.argv[1], sys.argv[2]
# classes.dex 记作 1，classes2.dex 记作 2 …
idx = {1}
for n in os.listdir(rep):
    m = re.fullmatch(r'classes(\d*)\.dex', n)
    if m:
        idx.add(int(m.group(1) or 1))
name = "classes%d.dex" % (max(idx) + 1)
shutil.copyfile(dex, os.path.join(rep, name))
print("  新增 %s（原有 %s）" % (name, sorted(idx)))
PY
( cd "$WORK/repack" && zip -q -r -X "$WORK/packed.apk" . )

echo "[8/9] 对齐 + 签名"
"$ZIPALIGN" -p -f 4 "$WORK/packed.apk" "$WORK/aligned.apk"
"$APKSIGNER" sign --ks "$KS" --ks-key-alias "$ALIAS" --ks-pass "pass:$SP" \
  --out "$OUT" "$WORK/aligned.apk"
"$APKSIGNER" verify --print-certs "$OUT" | head -5

echo "[9/9] 静态自检（装之前先过这一关）"
python3 - "$OUT" "$BASE" "$AAPT2" "$OFFICIAL_LIBMAIN_SHA" <<'PY'
import sys, zipfile, subprocess, hashlib
apk, base, aapt2, official_libmain = sys.argv[1], sys.argv[2], sys.argv[3], sys.argv[4]
def sha(z, n):
    return hashlib.sha256(z.read(n)).hexdigest()
fail = []

def run(*a):
    return subprocess.run([aapt2, *a], capture_output=True, text=True).stdout

with zipfile.ZipFile(apk) as z:
    ours = sorted(n for n in z.namelist() if n.endswith('.dex'))
    names = set(z.namelist())
with zipfile.ZipFile(base) as z:
    theirs = sorted(n for n in z.namelist() if n.endswith('.dex'))
print("  ① dex base=%s ours=%s" % (theirs, ours))
if not set(theirs).issubset(set(ours)) or len(ours) != len(theirs) + 1:
    fail.append("dex 序号覆盖了原包已有的一个")

man = run("dump", "xmltree", "--file", "AndroidManifest.xml", apk)
enl = "extractNativeLibs(0x010104ea)=true" in man
with zipfile.ZipFile(apk) as z:
    stored = z.getinfo("lib/arm64-v8a/libil2cpp.so").compress_type == zipfile.ZIP_STORED
print("  ② extractNativeLibs=%s  libil2cpp stored=%s" % (enl, stored))
if not enl and not stored:
    fail.append("extractNativeLibs=false 但 .so 被压缩了（会 dlopen failed）")

launch = [l for l in run("dump", "badging", apk).splitlines()
          if l.startswith("launchable-activity")]
print("  ③ %s" % (launch[0][:80] if launch else "没有 launchable-activity"))
if not launch or "uma.host.HostActivity" not in launch[0]:
    fail.append("启动 Activity 不是 HostActivity")

miss = [n for n in ("assets/bin/Data/boot.config", "assets/bin/Data/globalgamemanagers")
        if n not in names]
print("  ④ boot.config/globalgamemanagers: %s" % ("在" if not miss else "缺 %s" % miss))
fail += ["缺 " + n for n in miss]

if fail:
    print("\n  ✗ 自检失败：")
    for f in fail:
        print("     -", f)
    sys.exit(1)
if official_libmain:
    # ⑤ 注入了 Hachimi：libmain.so 必须是加载器、官方的必须在 libmain_orig.so、插件前缀要对
    with zipfile.ZipFile(apk) as z:
        names = set(z.namelist())
        cur = sha(z, "lib/arm64-v8a/libmain.so")
        orig_ok = "lib/arm64-v8a/libmain_orig.so" in z.namelist() and sha(z, "lib/arm64-v8a/libmain_orig.so") == official_libmain
    plugs = sorted(n.split("/")[-1] for n in names if n.startswith("lib/arm64-v8a/libhachimi_") and n.endswith(".so"))
    print("  ⑤ libmain.so ≠ 官方=%s  libmain_orig.so=官方原件 %s  插件=%s" % (cur != official_libmain, "✓" if orig_ok else "✗", plugs))
    if cur == official_libmain: fail.append("libmain.so 还是官方的，Hachimi 没注入")
    if not orig_ok: fail.append("libmain_orig.so 缺失或不是官方原件")
    if not plugs: fail.append("没有 libhachimi_*.so 插件，桥不会启动")
else:
    print("  ⑤ 未注入 Hachimi（纯外壳包）")

if fail:
    print("\n  ✗ 自检失败：")
    for f in fail:
        print("     -", f)
    sys.exit(1)
print("  ✓ 全过")
PY

echo
echo "产物：$OUT"
echo "安装前必须先卸载（签名不同）：adb uninstall jp.co.cygames.umamusume"
echo "备份私有数据：adb pull /sdcard/Android/data/jp.co.cygames.umamusume/files ./files.bak"
echo "安装：adb install -r $OUT"
echo "一键装机+判读：bash tools/uma-diag.sh $OUT"
