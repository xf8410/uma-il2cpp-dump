#!/usr/bin/env bash
# 最小改动打包：不经过 apktool，官方文件逐个原样拷贝。
#
# 用法：
#   ./build-host.sh --base main.apk --config split_config.arm64_v8a.apk \
#      --keystore my.jks --alias key --storepass PASS \
#      [--hachimi libmain-arm64-v8a.so --plugin libhachimi_xxx.so] \
#      --out uma-host.apk
#
# 依赖：java(11+)、Android SDK build-tools（d8/zipalign/apksigner/aapt2）、android.jar
#
# 相对 apktool 版（已改名 build-host-apktool.sh）只做四件事，其余文件一个字节不动：
#   ① 清单：启动类名按"等长"原地替换（UTF-16 字符串池里只存了一条，活动名和推送入口共用）
#   ② libmain.so：官方原件改名 libmain_orig.so，Hachimi 加载器放到 libmain.so（--hachimi）
#   ③ 追加 classesN.dex（只有侧栏一个类）和 libhachimi_*.so 插件（Hachimi 按前缀自动加载）
#   ④ 对齐 + 重新签名
#
# 为什么不用 apktool：回包会把约 200 个二进制 XML 重新编译、把 resources.arsc 整个重建，
# 产物里"和官方一样"的文件就不再是原件，出了画面问题没法排除这个变量。
#
# 为什么不改清单加明文 HTTP 权限：那要往二进制清单里插新属性。侧栏改用原始套接字
# 和插件通信，系统的明文限制只管 HTTP 客户端，管不到套接字。
set -euo pipefail

BASE=""; CONFIG=""; KS=""; ALIAS=""; SP=""; OUT="uma-host.apk"
HACHIMI=""; PLUGINS=()
SDK="${ANDROID_SDK_ROOT:-${ANDROID_HOME:-}}"; ANDROID_JAR=""; D8=""; ZIPALIGN=""; APKSIGNER=""
OLD_CLASS="jp.co.cygames.umamusume_activity.UmamusumeActivity"
NEW_CLASS="jp.co.cygames.umamusume_activity.UmaHostActivityEx"   # 必须与 OLD_CLASS 等长（50）
HERE="$(cd "$(dirname "$0")" && pwd)"

while [ $# -gt 0 ]; do
  case "$1" in
    --base) BASE="$2"; shift 2;;
    --config) CONFIG="$2"; shift 2;;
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
[ -n "$BASE" ] && [ -n "$CONFIG" ] && [ -n "$KS" ] || { echo "缺少必需参数（--base/--config/--keystore）"; exit 2; }
[ ${#OLD_CLASS} -eq ${#NEW_CLASS} ] || { echo "类名长度不等：${#OLD_CLASS} vs ${#NEW_CLASS}"; exit 2; }

if [ -z "$ANDROID_JAR" ]; then
  [ -z "$SDK" ] && { echo "未设置 ANDROID_SDK_ROOT / ANDROID_HOME，或用 --android-jar 指定"; exit 2; }
  BT="$(ls -d "$SDK"/build-tools/* 2>/dev/null | sort -V | tail -1)"
  ANDROID_JAR="$SDK/platforms/$(ls "$SDK/platforms" | sort -V | tail -1)/android.jar"
  D8="$BT/d8"; ZIPALIGN="$BT/zipalign"; APKSIGNER="$BT/apksigner"; AAPT2="$BT/aapt2"
else
  AAPT2="$(dirname "$D8")/aapt2"
fi
for f in "$ANDROID_JAR" "$D8" "$ZIPALIGN" "$APKSIGNER"; do
  [ -e "$f" ] || { echo "缺少工具: $f"; exit 2; }
done

WORK="$(mktemp -d)"; trap 'rm -rf "$WORK"' EXIT

echo "[1/4] 编译侧栏（stub 只用于 javac，不进 dex）"
SRC_NEW="$HERE/src/${NEW_CLASS//.//}.java"
mkdir -p "$WORK/classes"
javac -source 8 -target 8 -nowarn -encoding UTF-8 -cp "$ANDROID_JAR" -d "$WORK/classes" \
  $(find "$HERE/stub" -name '*.java') \
  "$SRC_NEW"
# stub 的产物不进 dex：只留侧栏类
mkdir -p "$WORK/dexsrc"
find "$WORK/classes" -name '*.class' -not -path '*/com/unity3d/*' -not -name 'UmamusumeActivity.class' \
  -not -path '*/com/unity3d/*' | while read -r f; do
    rel="${f#$WORK/classes/}"; mkdir -p "$WORK/dexsrc/$(dirname "$rel")"; cp "$f" "$WORK/dexsrc/$rel"
  done
rm -f "$WORK/dexsrc/jp/co/cygames/umamusume_activity/UmamusumeActivity.class"
mkdir -p "$WORK/out"
"$D8" --min-api 31 --output "$WORK/out" $(find "$WORK/dexsrc" -name '*.class')
echo "  dex 里的类: $(find "$WORK/dexsrc" -name '*.class' | sed "s#$WORK/dexsrc/##" | tr '\n' ' ')"

echo "[2/4] 组包（官方文件原样拷贝）"
HACHIMI="$HACHIMI" PLUGINS="${PLUGINS[*]:-}" python3 - "$BASE" "$CONFIG" "$WORK/out/classes.dex" "$WORK/packed.apk" \
  "$OLD_CLASS" "$NEW_CLASS" <<'PY'
import os, re, shutil, struct, sys, zipfile
base, config, dex, out, OLD, NEW = sys.argv[1:7]
hachimi = os.environ.get("HACHIMI") or ""
plugins = [p for p in os.environ.get("PLUGINS", "").split() if p]
assert len(OLD) == len(NEW)
SIG = re.compile(r"^META-INF/(MANIFEST\.MF|[^/]+\.(SF|RSA|DSA|EC))$")

def patch_manifest(b):
    """在 UTF-16 字符串池里把类名等长原地替换。只认短长度形式（本串 50 个单元）。"""
    off = 8
    ctype, _, _ = struct.unpack_from("<HHI", b, off)
    assert ctype == 0x0001, "清单第一个块不是字符串池"
    count, _, flags, start, _ = struct.unpack_from("<IIIII", b, off + 8)
    assert not flags & 0x100, "清单字符串池是 UTF-8，本脚本只处理 UTF-16"
    hits = 0
    for i in range(count):
        so = struct.unpack_from("<I", b, off + 8 + 20 + 4 * i)[0]
        p = off + start + so
        n = struct.unpack_from("<H", b, p)[0]
        assert not n & 0x8000, "出现长字符串长度形式，未处理"
        s = b[p + 2:p + 2 + 2 * n].decode("utf-16-le")
        if s == OLD:
            b[p + 2:p + 2 + 2 * n] = NEW.encode("utf-16-le")
            hits += 1
    assert hits == 1, "清单里目标类名出现 %d 次，预期 1 次" % hits
    return bytes(b)

# 合并后不再成立的拆分包属性
SPLIT_ATTRS = {"splitTypes", "requiredSplitTypes", "isSplitRequired"}

def strip_split_attrs(raw):
    """删掉清单上的拆分包属性。
    官方主包写着 requiredSplitTypes="base__abi"：必须和一个提供架构库的拆分包一起装。
    架构库并入主包后这条要求不再成立，留着会被系统按"缺少拆分包"拒绝安装。
    做法和 UmaPatcher-Edge 的合并一致：<manifest> 上的 splitTypes / requiredSplitTypes 删掉，
    出现 isSplitRequired 也删掉。只动属性表和两个长度字段，其余字节不变。"""
    b = bytearray(raw)
    off = 8
    ctype, _, ssize = struct.unpack_from("<HHI", b, off)
    assert ctype == 0x0001, "清单第一个块不是字符串池"
    count, _, flags, start, _ = struct.unpack_from("<IIIII", b, off + 8)
    assert not flags & 0x100, "清单字符串池是 UTF-8，本脚本只处理 UTF-16"
    def s(i):
        p = off + start + struct.unpack_from("<I", b, off + 8 + 20 + 4 * i)[0]
        n = struct.unpack_from("<H", b, p)[0]
        assert not n & 0x8000, "出现长字符串长度形式，未处理"
        return b[p + 2:p + 2 + 2 * n].decode("utf-16-le")
    p = off + ssize
    removed = []
    while p + 8 <= len(b):
        t, hs, sz = struct.unpack_from("<HHI", b, p)
        if t == 0x0102:                                     # 开始标签
            ext = p + hs
            _, name = struct.unpack_from("<II", b, ext)
            astart, asize, acount, idix, clix, stlix = struct.unpack_from("<HHHHHH", b, ext + 8)
            a0 = ext + astart
            el = s(name)
            keep, dropped = [], []
            for i in range(acount):
                a = a0 + i * asize
                aname = s(struct.unpack_from("<I", b, a + 4)[0])
                if aname in SPLIT_ATTRS and (el == "manifest" or aname == "isSplitRequired"):
                    dropped.append(i); removed.append("%s@%s" % (aname, el))
                else:
                    keep.append(bytes(b[a:a + asize]))
            if dropped:
                new = b"".join(keep)
                b[a0:a0 + len(new)] = new                   # 保留的属性前移
                end = p + sz
                del b[end - len(dropped) * asize:end]       # 挤掉末尾多出来的位置
                # id / class / style 的序号从 1 起，排在被删属性之后的各减 1
                shift = lambda v: max(0, v - sum(1 for d in dropped if d + 1 < v)) if v else 0
                struct.pack_into("<HHHH", b, ext + 12, acount - len(dropped), shift(idix), shift(clix), shift(stlix))
                struct.pack_into("<I", b, p + 4, sz - len(dropped) * asize)                      # 本块长度
                struct.pack_into("<I", b, 4, struct.unpack_from("<I", b, 4)[0] - len(dropped) * asize)   # 文件总长
        p += struct.unpack_from("<I", b, p + 4)[0]
    return bytes(b), removed

def copy(zin, info, zout, name=None):
    zi = zipfile.ZipInfo(name or info.filename, date_time=info.date_time)
    zi.compress_type = info.compress_type            # 保持官方的存储方式（压缩 / 不压缩）
    zi.external_attr = info.external_attr
    with zin.open(info) as src, zout.open(zi, "w") as dst:
        shutil.copyfileobj(src, dst, 1 << 20)

def add_file(zout, src, name):
    zi = zipfile.ZipInfo(name, date_time=(1981, 1, 1, 0, 0, 0)); zi.compress_type = zipfile.ZIP_DEFLATED
    with open(src, "rb") as f, zout.open(zi, "w") as dst: shutil.copyfileobj(f, dst, 1 << 20)
    print("  %s ← %s（%d B）" % (name, os.path.basename(src), os.path.getsize(src)))

zb = zipfile.ZipFile(base)
zs = zipfile.ZipFile(config)
base_names = set(zb.namelist())
split_rest = [i for i in zs.infolist() if i.filename.startswith(("lib/", "assets/")) and i.filename not in base_names]
done = set()
with zipfile.ZipFile(out, "w", allowZip64=True) as zout:
    for info in zb.infolist():
        n = info.filename
        if SIG.match(n):
            continue                                # 官方签名文件丢掉，由 apksigner 重新生成
        if n == "AndroidManifest.xml":
            data, dropped_attrs = strip_split_attrs(patch_manifest(bytearray(zb.read(n))))
            zi = zipfile.ZipInfo(n, date_time=info.date_time); zi.compress_type = info.compress_type
            zout.writestr(zi, data); done.add(n)
            print("  清单：%s → %s（等长替换，其余字节不动）" % (OLD, NEW))
            print("  清单：删掉拆分包属性 %s" % (dropped_attrs or "无"))
            assert dropped_attrs, "清单里没有找到要删的拆分包属性，官方清单结构可能变了"
            continue
        if n == "lib/arm64-v8a/libmain.so" and hachimi:
            copy(zb, info, zout, "lib/arm64-v8a/libmain_orig.so"); done.add("lib/arm64-v8a/libmain_orig.so")
            print("  官方 libmain.so → libmain_orig.so")
            continue
        copy(zb, info, zout); done.add(n)
    for info in split_rest:
        n = info.filename
        if n == "lib/arm64-v8a/libmain.so" and hachimi:
            copy(zs, info, zout, "lib/arm64-v8a/libmain_orig.so"); done.add("lib/arm64-v8a/libmain_orig.so")
            print("  官方 libmain.so → libmain_orig.so（来自分包）")
            continue
        copy(zs, info, zout); done.add(n)
    print("  分包并入 %d 个文件（lib/ 与 assets/）" % len(split_rest))
    if hachimi:
        add_file(zout, hachimi, "lib/arm64-v8a/libmain.so")
        for p in plugins:
            name = os.path.basename(p)
            if not name.startswith("libhachimi_"): name = "libhachimi_" + name
            if not name.endswith(".so"): name += ".so"
            add_file(zout, p, "lib/arm64-v8a/" + name)
    idx = {1} | {int(m.group(1) or 1) for n in done for m in [re.fullmatch(r"classes(\d*)\.dex", n)] if m}
    name = "classes%d.dex" % (max(idx) + 1)
    add_file(zout, dex, name)
    print("  新增 %s（原有 dex 序号 %s）" % (name, sorted(idx)))
PY

echo "[3/4] 对齐 + 签名"
"$ZIPALIGN" -p -f 4 "$WORK/packed.apk" "$WORK/aligned.apk"
"$APKSIGNER" sign --ks "$KS" --ks-key-alias "$ALIAS" --ks-pass "pass:$SP" --out "$OUT" "$WORK/aligned.apk"
"$APKSIGNER" verify --print-certs "$OUT" | head -3

echo "[4/4] 静态自检（和官方包逐文件比对）"
python3 - "$OUT" "$BASE" "$CONFIG" "$AAPT2" "$OLD_CLASS" "$NEW_CLASS" "${HACHIMI:+1}" <<'PY'
import re, subprocess, sys, zipfile
apk, base, config, aapt2, OLD, NEW, has_hachimi = sys.argv[1:8]
fail = []
SIG = re.compile(r"^META-INF/(MANIFEST\.MF|[^/]+\.(SF|RSA|DSA|EC))$")
def crcs(z): return {i.filename: (i.CRC, i.file_size) for i in z.infolist()}
ours = crcs(zipfile.ZipFile(apk))
off = {}
for src in (base, config):
    for n, v in crcs(zipfile.ZipFile(src)).items():
        off.setdefault(n, v)
allowed_add = {"lib/arm64-v8a/libmain_orig.so"}
allowed_add |= {n for n in ours if re.fullmatch(r"classes\d+\.dex", n) and n not in off}
allowed_add |= {n for n in ours if n.startswith("lib/arm64-v8a/libhachimi_") and n.endswith(".so")}
allowed_add |= {n for n in ours if SIG.match(n)}
added = sorted(set(ours) - set(off) - allowed_add)
# stamp-cert-sha256：Google Play 给官方证书盖的戳，apksigner 重新签名时会自己删掉（实测确认），
# 换了签名它本来也失效。签名清单同理，由 apksigner 重新生成。
STAMP = "stamp-cert-sha256"
removed = sorted(n for n in set(off) - set(ours) if not SIG.match(n) and n != STAMP)
changed = sorted(n for n in set(ours) & set(off) if ours[n] != off[n] and not SIG.match(n))
allowed_changed = {"AndroidManifest.xml"} | ({"lib/arm64-v8a/libmain.so"} if has_hachimi else set())
print("  ① 新增 %d 个、消失 %d 个、内容变化 %d 个" % (len(set(ours) - set(off)), len(set(off) - set(ours)), len(changed)))
print("     新增: %s" % sorted(set(ours) - set(off)))
print("     变化: %s" % changed)
if added: fail.append("出现了预期外的新增文件: %s" % added)
if removed: fail.append("官方文件丢失: %s" % removed)
if set(changed) - allowed_changed: fail.append("官方文件被改动: %s" % sorted(set(changed) - allowed_changed))

man = zipfile.ZipFile(apk).read("AndroidManifest.xml")
old_in = OLD.encode("utf-16-le") in man; new_in = NEW.encode("utf-16-le") in man
print("  ② 清单：新类名在=%s 旧类名在=%s" % (new_in, old_in))
if old_in or not new_in: fail.append("清单类名替换不完整")

def tree(p):
    return subprocess.run([aapt2, "dump", "xmltree", "--file", "AndroidManifest.xml", p],
                          capture_output=True, text=True).stdout.splitlines()
a, b = tree(base), tree(apk)
# 拆分包属性（splitTypes / requiredSplitTypes / isSplitRequired）是我们有意删掉的，比对时从官方清单里扣除
SPLIT_LINE = re.compile(r"res/android:(splitTypes|requiredSplitTypes|isSplitRequired)\(0x")
a = [x for x in a if not SPLIT_LINE.search(x)]
left = [x for x in b if SPLIT_LINE.search(x)]
same_len = len(a) == len(b)
diff = [(x, y) for x, y in zip(a, b) if x != y] if same_len else []
others = [(x, y) for x, y in diff if OLD not in x or NEW not in y]
print("  ③ 清单逐行比对：行数一致=%s，不同的行=%d，其中与类名无关的=%d，残留的拆分包属性=%d" % (same_len, len(diff), len(others), len(left)))
if not same_len or others: fail.append("清单出现了类名替换和删拆分包属性以外的变化")
if left: fail.append("清单里仍有拆分包属性: %s" % left)

badging = subprocess.run([aapt2, "dump", "badging", apk], capture_output=True, text=True).stdout
pkg = [l for l in badging.splitlines() if l.startswith("package:")]
launch = [l for l in badging.splitlines() if l.startswith("launchable-activity")]
enl = "extractNativeLibs(0x010104ea)=true" in "\n".join(tree(apk))
print("  ④ %s" % (pkg[0][:70] if pkg else "读不到 package"))
print("  ⑤ %s" % (launch[0][:90] if launch else "没有 launchable-activity"))
print("  ⑥ extractNativeLibs=%s" % enl)
if not launch or NEW.split(".")[-1] not in launch[0]: fail.append("启动 Activity 不是侧栏类")
if not enl: fail.append("extractNativeLibs 不是 true（压缩存放的 .so 会加载失败）")
names = set(zipfile.ZipFile(apk).namelist())
miss = [n for n in ("assets/bin/Data/boot.config", "assets/bin/Data/globalgamemanagers") if n not in names]
print("  ⑦ Unity 数据: %s" % ("在" if not miss else "缺 %s" % miss))
fail += ["缺 " + n for n in miss]

if fail:
    print("\n  ✗ 自检失败：")
    for f in fail: print("     -", f)
    sys.exit(1)
print("  ✓ 全过：除了预期的几处，其余文件与官方逐个相同")
PY

echo
echo "产物：$OUT"
echo "设备上已是同签名的测试包：adb install -r $OUT"
echo "设备上是官方包：签名不同必须先卸载；卸载前先备份"
echo "  adb pull /sdcard/Android/data/jp.co.cygames.umamusume/files ./files.bak"
echo "  adb uninstall jp.co.cygames.umamusume && adb install $OUT"
echo "一键装机+判读：bash tools/uma-diag.sh $OUT"
