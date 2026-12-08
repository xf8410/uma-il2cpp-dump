# -*- coding: utf-8 -*-
"""L1 v2：在 lift_cs.py 的解析基础上，改进伪 C# 质量
  · 寄存器命名：x0→this / argN / vN（32 位写作 wN，但同源）
  · this 追踪：mov x19,x0 → x19 也是 this
  · ldr/str → this.<字段名> / vN
  · ldp/stp → pair(this+off) / pair(off,vA,vB)
  · bl → call 类::方法(v0,v1,…)（参数个数用 dump.cs 签名里的逗号数近似）
  · cbz/cbnz/b.cond 前跳 → if (…) { … } 结构化；后跳 → goto L_x
产物: out2/dump_l1v2_partNNN.cs + lift_index2.tsv + lift_report2.txt
"""
import os, re, struct, sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from a64 import decode
from lift_cs import parse_dump, So


def reg_name(r, is_this):
    if r == "x0" and is_this:
        return "this"
    if r in ("x0", "w0") and is_this:
        return "this"
    return r


def lift(so, rva, rva2info, fields, is_static, max_insn=512):
    code = so.read(rva, max_insn * 4)
    if not code:
        return ["        // (RVA 超出文件)"], 0, "no-code"
    # 别名表：寄存器 → 语义名
    alias = {}
    if not is_static:
        alias["x0"] = "this"
    branch_targets = set()
    for i in range(0, len(code) - 3, 4):
        w = struct.unpack_from("<I", code, i)[0]
        k, a = decode(w, rva + i)
        if "target" in a and k in ("cbz", "cbnz", "b.cond", "b", "tbz", "tbnz"):
            branch_targets.add(a["target"])

    out, n, depth = [], 0, 0
    emitted_labels = set()
    pend_if = []            # (target, indent)
    for i in range(0, len(code) - 3, 4):
        w = struct.unpack_from("<I", code, i)[0]
        va = rva + i
        k, a = decode(w, va)
        hexw = "%08x" % w
        n += 1
        # 先补标签 / 收 if
        while pend_if and "target" in a and va >= pend_if[-1][0]:
            p = pend_if.pop()
            out.append("    " * (depth - 1) + "}")
            depth -= 1
        if va in branch_targets:
            out.append(f"L_{va:x}:")
        ind = "    " * depth
        if k == "ret":
            out.append(f"{ind}return v0;  // {hexw}")
            break
        if k == "bl":
            tgt = a["target"]
            info = rva2info.get(tgt)
            name = f"{info[0]}({', '.join('v%d' % i for i in range(info[1]))})" if info else f"sub_{tgt:x}(v0, v1)"
            out.append(f"{ind}v0 = call {name};  // bl 0x{tgt:x} ({hexw})")
            continue
        if k in ("ldr", "ldrb", "ldrh", "ldrx"):
            rn, off, rt = a["rn"], a.get("off", 0), a["rt"]
            bits = a.get("bits", 64)
            base = alias.get(rn, rn)
            fn = fields.get(off) if base == "this" else None
            if fn:
                out.append(f"{ind}{rt.replace('x','v')} = this.{fn};  // load{bits} +0x{off:x} ({hexw})")
                alias[rt] = f"this.{fn}"
            else:
                out.append(f"{ind}{rt.replace('x','v').replace('w','v')} = load{bits}({base} + 0x{off:x});  // {hexw}")
            continue
        if k in ("str", "strb", "strh", "strx"):
            rn, off, rt = a["rn"], a.get("off", 0), a["rt"]
            bits = a.get("bits", 64)
            base = alias.get(rn, rn)
            fn = fields.get(off) if base == "this" else None
            val = alias.get(rt, rt.replace("x", "v").replace("w", "v"))
            if fn:
                out.append(f"{ind}this.{fn} = {val};  // store{bits} +0x{off:x} ({hexw})")
            else:
                out.append(f"{ind}store{bits}({base} + 0x{off:x}, {val});  // {hexw}")
            continue
        if k in ("ldpx", "ldp", "ldp-post", "ldp-pre", "ldpx-post", "ldpx-pre"):
            rn, off = a["rn"], a.get("off", 0)
            out.append(f"{ind}pair_load({alias.get(rn, rn)} + 0x{off:x}, {a['rt'].replace('x','v')}, {a['rt2'].replace('x','v')});  // {hexw}")
            continue
        if k in ("stpx", "stp", "stp-post", "stp-pre", "stpx-post", "stpx-pre"):
            rn, off = a["rn"], a.get("off", 0)
            out.append(f"{ind}pair_store({alias.get(rn, rn)} + 0x{off:x}, {a['rt'].replace('x','v')}, {a['rt2'].replace('x','v')});  // {hexw}")
            continue
        if k in ("add", "sub"):
            if "rd" in a:
                rn = a.get("rn", "")
                imm = a.get("imm", a.get("rm", ""))
                expr = f"({alias.get(rn, rn)} {'+' if k=='add' else '-'} {imm})"
                alias[a["rd"]] = expr
                out.append(f"{ind}{a['rd'].replace('x','v').replace('w','v')} = {expr};  // {hexw}")
            continue
        if k == "movz":
            alias[a["rd"]] = str(a["imm"])
            out.append(f"{ind}{a['rd'].replace('x','v').replace('w','v')} = {a['imm']};  // {hexw}")
            continue
        if k in ("cbz", "cbnz", "b.cond", "tbz", "tbnz"):
            tgt = a["target"]
            cond = "==" if k in ("cbz", "tbz") else "!="
            lhs = alias.get(a.get("rt", a.get("rn", "")), a.get("rt", a.get("rn", "")))
            if tgt > va:      # 前跳 → if
                out.append(f"{ind}if ({lhs} {cond} 0) {{  // {hexw}")
                pend_if.append((tgt, depth))
                depth += 1
            else:
                out.append(f"{ind}if ({lhs} {cond} 0) goto L_{tgt:x};  // {hexw}")
            continue
        if k == "b":
            tgt = a["target"]
            out.append(f"{ind}goto L_{tgt:x};  // {hexw}")
            continue
        if k in ("blr", "br"):
            out.append(f"{ind}v0 = call_indirect({alias.get(a['rn'], a['rn'])});  // {hexw}")
            continue
        if k == "adrp":
            alias[a["rd"]] = f"0x{a['target']:x}"
            out.append(f"{ind}{a['rd'].replace('x','v')} = 0x{a['target']:x};  // adrp {hexw}")
            continue
        out.append(f"{ind}// L0 {hexw}")
    while pend_if:
        pend_if.pop(); depth -= 1; out.append("    " * depth + "}")
    return out or ["        // (无指令)"], n, "ok"


def main():
    dump_path, so_path, outdir = sys.argv[1], sys.argv[2], sys.argv[3]
    os.makedirs(outdir, exist_ok=True)
    classes = parse_dump(dump_path)
    # RVA → (名字, 期望参数个数)
    rva2info = {}
    total = 0
    for c in classes:
        for (rva, name, ret, static, ps) in c["methods"]:
            argc = 0 if not ps.strip() else ps.count(",") + 1
            rva2info.setdefault(rva, (f"{(c['ns'] + '.') if c['ns'] else ''}{c['name']}::{name}", argc))
            total += 1
    so = So(so_path)
    idx = open(os.path.join(outdir, "lift_index2.tsv"), "w", encoding="utf-8")
    idx.write("class\tmethod\trva\tinsn\tstatus\n")
    part, lines = 0, 0
    fh = None
    MAX = 1_500_000

    def newpart():
        nonlocal fh, part, lines
        if fh: fh.close()
        part += 1
        fh = open(os.path.join(outdir, f"dump_l1v2_part{part:03d}.cs"), "w", encoding="utf-8")
        fh.write(f"// L1 v2 part {part}\n\n")
        lines = 0

    newpart()
    st = {"m": 0, "ok": 0, "nocode": 0, "insn": 0}
    for c in classes:
        ns = c["ns"]; full = (ns + "." + c["name"]) if ns else c["name"]
        if c["fields"] or c["methods"]:
            fh.write(f"namespace {ns or '<global>'}\n{{\n  // {c['kind']} {full} (dll={c['dll']})\n  public {c['kind']} {c['name']}\n  {{\n")
            lines += 5
        for off, fn in sorted(c["fields"].items()):
            fh.write(f"    // field {fn} @ +0x{off:x}\n"); lines += 1
        for (rva, name, ret, static, ps) in c["methods"]:
            st["m"] += 1
            body, n, status = lift(so, rva, rva2info, c["fields"], static)
            st["insn"] += n
            st["ok" if status == "ok" else "nocode"] += 1
            fh.write(f"    // RVA: 0x{rva:x}\n    {'static ' if static else ''}{ret} {name}({ps})\n    {{\n")
            for b in body: fh.write(b + "\n")
            fh.write("    }\n")
            lines += len(body) + 4
            idx.write(f"{full}\t{name}\t0x{rva:x}\t{n}\t{status}\n")
            if lines > MAX:
                fh.write("  }\n}\n"); newpart()
        if c["fields"] or c["methods"]:
            fh.write("  }\n}\n"); lines += 2
    if fh: fh.close()
    idx.close()
    open(os.path.join(outdir, "lift_report2.txt"), "w").write(
        f"classes={len(classes)}\nmethods={st['m']}\nlifted={st['ok']}\nnocode={st['nocode']}\n"
        f"instructions={st['insn']}\nparts={part}\nrva_index={len(rva2info)}\n")
    print("done", st, "parts", part)


if __name__ == "__main__":
    main()
