#!/usr/bin/env bash
# 从官方 base.apk + split_config 一键产出 HostActivity 版 APK
#
# 用法：
#   ./build-host.sh --base base.apk --config split_config.arm64_v8a.apk \
#                   --apktool apktool.jar --keystore my.jks --alias key --storepass PASS \
#                   --out uma-host-test.apk
#
# 依赖：java(11+)、apktool.jar、Android SDK build-tools（d8/zipalign/apksigner）、android.jar
# 说明：
#   · 只改 AndroidManifest 里那一个 activity 的 android:name，其余属性整段保留
#   · 新类打进 classes4.dex，不触碰原 dex
#   · 先用 apktool 解/回包，再 zipalign + apksigner（必须先卸载旧包，签名不同）
set -euo pipefail

BASE=""; CONFIG=""; APKTOOL=""; KS=""; ALIAS=""; SP=""; OUT="uma-host-test.apk"
SDK="${ANDROID_SDK_ROOT:-${ANDROID_HOME:-}}"; ANDROID_JAR=""; D8=""; ZIPALIGN=""; APKSIGNER=""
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
    *) echo "未知参数 $1"; exit 2;;
  esac
done

[ -n "$BASE" ] && [ -n "$CONFIG" ] && [ -n "$APKTOOL" ] && [ -n "$KS" ] || {
  echo "缺少必需参数（--base/--config/--apktool/--keystore）"; exit 2; }

# 找 build-tools
if [ -z "$ANDROID_JAR" ]; then
  BT="$(ls -d "$SDK"/build-tools/* 2>/dev/null | sort -V | tail -1)"
  ANDROID_JAR="$SDK/platforms/$(ls "$SDK/platforms" | sort -V | tail -1)/android.jar"
  D8="$BT/d8"; ZIPALIGN="$BT/zipalign"; APKSIGNER="$BT/apksigner"
fi
for f in "$ANDROID_JAR" "$D8" "$ZIPALIGN" "$APKSIGNER"; do
  [ -x "$f" ] || [ -f "$f" ] || { echo "缺少工具: $f"; exit 2; }
done

WORK="$(mktemp -d)"; trap 'rm -rf "$WORK"' EXIT
echo "[1/8] 解包 base.apk（保持 res/smali 原样）"
java -jar "$APKTOOL" d -f -s -o "$WORK/dec" "$BASE" >/dev/null

echo "[2/8] 合并 split 的 lib/ 与 assets/"
mkdir -p "$WORK/split"
( cd "$WORK/split" && unzip -q -o "$CONFIG" )
cp -a "$WORK/split/lib/." "$WORK/dec/lib/" 2>/dev/null || true
if [ -d "$WORK/split/assets" ]; then cp -a "$WORK/split/assets/." "$WORK/dec/assets/" 2>/dev/null || true; fi

echo "[3/8] 编 HostActivity（stub 只用于 javac）"
mkdir -p "$WORK/classes"
javac -source 8 -target 8 -nowarn -encoding UTF-8 \
  -cp "$ANDROID_JAR" \
  -d "$WORK/classes" \
  "$(dirname "$0")/stub/jp/co/cygames/umamusume_activity/UmamusumeActivity.java" \
  "$(dirname "$0")/src/uma/host/HostActivity.java"

echo "[4/8] d8 → classes4.dex"
# 只把 HostActivity（含内部类）打进 dex，stub 不进
mkdir -p "$WORK/dexsrc/uma/host"
cp -a "$WORK/classes/uma" "$WORK/dexsrc/" 2>/dev/null || true
"$D8" --min-api 21 --output "$WORK/out" $(find "$WORK/dexsrc" -name '*.class')

echo "[5/8] 改 manifest：仅替换 activity 的 android:name"
M="$WORK/dec/AndroidManifest.xml"
python3 - "$M" "$TARGET_ACTIVITY" "$HOST_CLASS" <<'PY'
import re, sys
path, old, new = sys.argv[1], sys.argv[2], sys.argv[3]
s = open(path, encoding="utf-8").read()
# 只替换：<activity ... android:name="<old>" ...>  →  new
pat = re.compile(r'(<activity\b[^>]*?)android:name="' + re.escape(old) + r'"', re.S)
s2, n = pat.subn(lambda m: m.group(1) + 'android:name="' + new + '"', s, count=1)
if n == 0:
    sys.exit("未找到目标 activity 的 android:name=%s" % old)
open(path, "w", encoding="utf-8").write(s2)
print("  manifest: 已把 %s → %s（其余属性未动）" % (old, new))
PY

echo "[6/8] 回包"
java -jar "$APKTOOL" b -o "$WORK/unsigned.apk" "$WORK/dec" >/dev/null

echo "[7/8] 追加 classes4.dex（不覆盖原 dex）"
mkdir -p "$WORK/repack"
( cd "$WORK/repack" && unzip -q -o "$WORK/unsigned.apk" )
cp "$WORK/out/classes.dex" "$WORK/repack/classes4.dex"
( cd "$WORK/repack" && zip -q -r -X "$WORK/packed.apk" . )

echo "[8/8] 对齐 + 签名"
"$ZIPALIGN" -p -f 4 "$WORK/packed.apk" "$WORK/aligned.apk"
"$APKSIGNER" sign --ks "$KS" --ks-key-alias "$ALIAS" --ks-pass "pass:$SP" \
  --out "$OUT" "$WORK/aligned.apk"
"$APKSIGNER" verify --print-certs "$OUT" | head -5

echo
echo "产物：$OUT"
echo "安装前必须先卸载（签名不同）：adb uninstall jp.co.cygames.umamusume"
echo "备份私有数据：adb pull /sdcard/Android/data/jp.co.cygames.umamusume/files ./files.bak"
echo "安装：adb install -r $OUT"
echo "看日志：adb logcat -s Unity ActivityManager UnityPlayer"
