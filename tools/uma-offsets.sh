#!/usr/bin/env bash
# 维护期间也能抓偏移：偏移来自类元数据，不读任何游戏数据。
#
#   bash tools/uma-offsets.sh                 # 取全部类的偏移并和 2.33.2 基线比对
#   bash tools/uma-offsets.sh --all Gallop.WorkSingleModeCharaData   # 打印某个类的全部字段
#   bash tools/uma-offsets.sh --save offsets.json                    # 顺便存档
#
# 前提：手机已装内置 Hachimi 的包并启动过（停在维护界面也行），usb 调试可用。
# 用到的是插件的 /il2cpp/type_detail?type=<全名>，它只走 il2cpp 的类元数据，
# 不需要登录，不需要 load/index 返回数据 —— 这正是 /il2cpp/field 抓不了的情况。
set -euo pipefail
PORT=18765
adb forward tcp:$PORT tcp:$PORT >/dev/null 2>&1 || { echo "adb forward 失败：手机连好了吗"; exit 1; }

python3 - "$@" <<'PY'
import json, sys, urllib.request, urllib.parse

PORT = 18765
CLASSES = [
    "Gallop.WorkDataManager", "Gallop.WorkSingleModeData", "Gallop.WorkSingleModeCharaData",
    "Gallop.WorkSingleModeHomeInfoData", "Gallop.WorkSingleModeScenarioFesta",
    "Gallop.WorkSingleModeScenarioFestaDataSet", "Gallop.WorkSingleModeAutoPlayData",
    "Gallop.WorkAutoPlayPlanRecordBase", "Gallop.AutoPlayTrainingCommandRecord",
    "Gallop.AutoPlayTrainingRecord", "Gallop.MasterDataManager", "Gallop.SkillData",
    "Gallop.SkillTips", "Gallop.EquipSupportCard", "Gallop.Evaluation",
]
# 2.33.2 基线（十进制，来自 新偏移抓取清单.md 与 lib.rs 的 ci_patch16 注释）
BASE = {
    ("WorkDataManager", "SingleMode"): 96, ("WorkDataManager", "AutoPlayData"): 584,
    ("WorkSingleModeData", "totalTurnNum"): 68, ("WorkSingleModeData", "Character"): 88,
    ("WorkSingleModeData", "HomeInfoData"): 112, ("WorkSingleModeData", "raceHistory"): 208,
    ("WorkSingleModeData", "EventChoiceRewardDict"): 440,
    ("WorkSingleModeScenarioFesta", "DataSet"): 16,
    ("WorkSingleModeScenarioFestaDataSet", ""): None,
    ("WorkSingleModeAutoPlayData", "currentPlanId"): 16,
    ("WorkAutoPlayPlanRecordBase", "planId"): 16,
    ("WorkAutoPlayPlanRecordBase", "modifyPreferenceSkillIdList"): 104,
    ("AutoPlayTrainingCommandRecord", "CommandId"): 32,
    ("AutoPlayTrainingRecord", "TrainingFailureRate"): 40,
    ("MasterDataManager", "masterSkillData"): 240,
    ("SkillData", "Rarity"): 20, ("SkillData", "GroupId"): 24,
    ("SkillTips", "GroupId"): 16, ("SkillTips", "Rarity"): 36, ("SkillTips", "Level"): 56,
    ("EquipSupportCard", "position"): 16, ("EquipSupportCard", "supportCardId"): 36,
    ("EquipSupportCard", "limitBreak"): 56,
    ("Evaluation", "partnerId"): 16, ("Evaluation", "bond"): 36, ("Evaluation", "IsOuting"): 56,
    ("Evaluation", "StoryStep"): 68,
    ("WorkSingleModeCharaData", "ScenarioFesta"): 0x4d0,
    ("WorkSingleModeCharaData", "_evaluationList"): 0x3f8,
    ("WorkSingleModeCharaData", "vital"): 0x198,
}

args = sys.argv[1:]
show_all = "--all" in args
save = args[args.index("--save") + 1] if "--save" in args else None

def get(url):
    with urllib.request.urlopen(url, timeout=20) as r:
        return json.loads(r.read().decode("utf-8", "replace"))

def fields_of(node, out):
    """type_detail 的 fields 可能是数组，也可能是序列化后的字符串；两种都收。"""
    if isinstance(node, str):
        try: fields_of(json.loads(node), out)
        except Exception: pass
    elif isinstance(node, list):
        for x in node: fields_of(x, out)
    elif isinstance(node, dict):
        name = node.get("name") or node.get("field") or node.get("Name")
        off = node.get("offset", node.get("Offset"))
        if name is not None and off is not None:
            out.append((str(name), int(off, 16) if isinstance(off, str) else int(off)))
        else:
            for v in node.values(): fields_of(v, out)

result, report = {}, []
for cls in CLASSES:
    short = cls.split(".")[-1]
    try:
        d = get(f"http://127.0.0.1:{PORT}/il2cpp/type_detail?type={urllib.parse.quote(cls)}")
    except Exception as e:
        report.append(f"{short:38s} 请求失败: {e}"); continue
    if not d.get("ok"):
        report.append(f"{short:38s} {d.get('error', d)}"); continue
    fl = []
    fields_of(d.get("fields"), fl)
    seen, uniq = set(), []
    for n, o in fl:
        if (n, o) not in seen: seen.add((n, o)); uniq.append((n, o))
    result[short] = uniq
    if show_all and short in args:
        for n, o in sorted(uniq, key=lambda x: x[1]): print(f"  {short}+0x{o:x} ({o:5d})  {n}")

print(f"{'类':34s} {'字段':32s} {'基线':>8s} {'当前':>8s}  判定")
moved = 0
for (c, field), base in BASE.items():
    fl = result.get(c)
    if fl is None: continue
    key = field.lower().lstrip("_")
    hit = [(n, o) for n, o in fl if key and key.lower() in n.lower().lstrip("_")]
    if not hit:
        print(f"{c:34s} {field or '(整组)':32s} {'—' if base is None else hex(base):>8} {'':>8}  NOT_FOUND（名字变了，用 --all 看全部字段）"); continue
    n, o = hit[0]
    if base is None:
        print(f"{c:34s} {field or '(整组)':32s} {'—':>8} {hex(o):>8}  INFO"); continue
    tag = "OK" if o == base else "MOVED"
    moved += tag == "MOVED"
    print(f"{c:34s} {field:32s} {hex(base):>8} {hex(o):>8}  {tag}")
if not result:
    print("\n一个类都没取到。先确认：curl http://127.0.0.1:%d/health" % PORT)
for r in report: print(r)
got = [c for c, fl in result.items() if fl]
print(f"\n共 {len(got)} 个类取到字段" + (f"，{len(result) - len(got)} 个类没有任何字段（名字可能变了）" if len(result) != len(got) else "") + f"；MOVED {moved} 处。" + (f" 已存 {save}" if save else ""))
if save:
    json.dump({c: [{"name": n, "offset": o, "hex": hex(o)} for n, o in fl] for c, fl in result.items()},
              open(save, "w"), ensure_ascii=False, indent=1)
PY
