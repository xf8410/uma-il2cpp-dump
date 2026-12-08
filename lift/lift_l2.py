# -*- coding: utf-8 -*-
"""L2：把方法体提升成**可编译**的 C#（unsafe + void* self）

与 v2 的区别：
  · 签名固定为 `internal static unsafe ulong Name(void* self, ulong a1..a6 = 0)`
  · load/store 变成真解引用：`*(ulong*)((byte*)self + 0x10)`
  · 未解析的调用走 `Stub.Call("类::方法", …)`（Shim 里返回 0）
  · 未知指令只留 `/* L0 xxxx */` 注释（不产生代码）
  · 标签/goto 保留（C# 原生支持），因此可编译
产物: out3/*.cs（按命名空间切）+ Shims.cs + lift_report3.txt
"""
import os, re, struct, sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from a64 import decode
from lift_cs import parse_dump, So

SZ = {8: "byte", 16: "ushort", 32: "uint", 64: "ulong"}
SZP = {8: "byte", 16: "ushort", 32: "uint", 64: "ulong"}


def lift(so, rva, rva2name, fields, is_static, max_insn=400):
    code = so.read(rva, max_insn * 4)
    if not code:
        return ["        /* RVA 超出文件 */"], 0, "no-code"
    alias = {"x0": "self"} if not is_static else {}
    targets = set()
    for i in range(0, len(code) - 3, 4):
        w = struct.unpack_from("<I", code, i)[0]
        k, a = decode(w, rva + i)
        if k in ("cbz", "cbnz", "b.cond", "b", "tbz", "tbnz") and "target" in a:
            targets.add(a["target"])
    out, n, depth, pends = [], 0, 0, []
    for i in range(0, len(code) - 3, 4):
        w = struct.unpack_from("<I", code, i)[0]
        va = rva + i
        k, a = decode(w, va)
        hx = "%08x" % w
        n += 1
        while pends and "target" in a and va >= pends[-1]:
            pends.pop(); depth -= 1; out.append("    " * depth + "}")
        if va in targets:
            out.append(f"L_{va:x}: ;")
        ind = "    " * depth
        rn = lambda r: alias.get(r, "self" if (r == "x0" and not is_static) else r.replace("x", "v").replace("w", "v"))
        if k == "ret":
            out.append(f"{ind}return v0;"); break
        if k == "bl":
            tgt = a["target"]; nm = rva2name.get(tgt)
            call = f'Stub.Call("{nm}")' if nm else f'Stub.Call("sub_{tgt:x}")'
            out.append(f"{ind}v0 = {call};"); continue
        if k in ("ldr", "ldrb", "ldrh", "ldrx"):
            bits = a.get("bits", 64); off = a.get("off", 0); base = rn(a["rn"]); rt = rn(a["rt"])
            ty = SZ.get(bits, "ulong")
            fn = fields.get(off) if base == "self" else None
            cm = f"  /* {fn} */" if fn else ""
            out.append(f"{ind}{rt} = *({ty}*)((byte*){base} + 0x{off:x});{cm}"); continue
        if k in ("str", "strb", "strh", "strx"):
            bits = a.get("bits", 64); off = a.get("off", 0); base = rn(a["rn"]); rt = rn(a["rt"])
            ty = SZ.get(bits, "ulong")
            fn = fields.get(off) if base == "self" else None
            cm = f"  /* {fn} */" if fn else ""
            out.append(f"{ind}*({ty}*)((byte*){base} + 0x{off:x}) = ({ty}){rt};{cm}"); continue
        if k.startswith("ldp") or k.startswith("stp"):
            off = a.get("off", 0); base = rn(a["rn"]); r1 = rn(a["rt"]); r2 = rn(a["rt2"])
            if k.startswith("ldp"):
                out.append(f"{ind}{r1} = *(ulong*)((byte*){base} + 0x{off:x}); {r2} = *(ulong*)((byte*){base} + 0x{off+8:x});")
            else:
                out.append(f"{ind}*(ulong*)((byte*){base} + 0x{off:x}) = {r1}; *(ulong*)((byte*){base} + 0x{off+8:x}) = {r2};")
            continue
        if k in ("add", "sub") and "rd" in a:
            r = rn(a["rd"]); imm = a.get("imm", "")
            op = "+" if k == "add" else "-"
            out.append(f"{ind}{r} = {rn(a.get('rn',''))} {op} {imm};")
            alias[a["rd"]] = r
            continue
        if k == "movz":
            r = rn(a["rd"]); out.append(f"{ind}{r} = {a['imm']};"); alias[a["rd"]] = r; continue
        if k in ("cbz", "cbnz", "b.cond", "tbz", "tbnz"):
            tgt = a["target"]; lhs = rn(a.get("rt", a.get("rn", "")))
            cond = "==" if k in ("cbz", "tbz") else "!="
            if tgt > va:
                out.append(f"{ind}if ({lhs} {cond} 0)"); out.append(f"{ind}{{"); pends.append(tgt); depth += 1
            else:
                out.append(f"{ind}if ({lhs} {cond} 0) goto L_{tgt:x};")
            continue
        if k == "b":
            out.append(f"{ind}goto L_{a['target']:x};"); continue
        if k in ("blr", "br"):
            out.append(f"{ind}v0 = Stub.Call(\"indirect\");"); continue
        if k == "adrp":
            r = rn(a["rd"]); out.append(f"{ind}{r} = 0x{a['target']:x};"); alias[a["rd"]] = f"0x{a['target']:x}"; continue
        out.append(f"{ind}/* L0 {hx} */")
    while pends:
        pends.pop(); depth -= 1; out.append("    " * depth + "}")
    return out or ["        /* 无指令 */"], n, "ok"


def main():
    dump_path, so_path, outdir = sys.argv[1], sys.argv[2], sys.argv[3]
    os.makedirs(outdir, exist_ok=True)
    classes = parse_dump(dump_path)
    rva2name = {}
    for c in classes:
        for (rva, name, ret, static, ps) in c["methods"]:
            rva2name.setdefault(rva, f"{(c['ns'] + '.') if c['ns'] else ''}{c['name']}::{name}")
    so = So(so_path)

    with open(os.path.join(outdir, "Shims.cs"), "w", encoding="utf-8") as f:
        f.write("""// 自动生成的 Shim：让 L2 输出可直接 dotnet build
namespace Uma.L2
{
    public static class Stub
    {
        public static ulong Call(string name, params ulong[] args) => 0;
    }
}
""")

    cur_ns = None
    fh = None
    part, lines = 0, 0
    idx = open(os.path.join(outdir, "lift_index3.tsv"), "w", encoding="utf-8")
    idx.write("class\tmethod\trva\tinsn\tstatus\n")

    def open_ns(ns):
        nonlocal fh, part, lines
        close_ns()
        part += 1
        fh = open(os.path.join(outdir, f"ns{part:03d}.cs"), "w", encoding="utf-8")
        fh.write("using System;\nusing Uma.L2;\n\nnamespace Uma.L2.Generated\n{\n")
        lines = 5

    def close_ns():
        nonlocal fh
        if fh:
            fh.write("}\n"); fh.close(); fh = None

    open_ns(None)
    st = {"m": 0, "ok": 0, "no": 0, "insn": 0}
    for c in classes:
        ns = c["ns"]
        if ns != cur_ns:
            cur_ns = ns
        full = (ns + "." + c["name"]) if ns else c["name"]
        cname = re.sub(r"[^\w]", "_", full)
        for (rva, name, ret, static, ps) in c["methods"]:
            st["m"] += 1
            body, n, status = lift(so, rva, rva2name, c["fields"], static)
            st["insn"] += n
            st["ok" if status == "ok" else "no"] += 1
            mname = re.sub(r"[^\w]", "_", name)
            fh.write(f"    public static class {cname}\n    {{\n")
            fh.write(f"        // RVA: 0x{rva:x}  {full}::{name}({ps})\n")
            fh.write(f"        internal static unsafe ulong {mname}(void* self, ulong a1 = 0, ulong a2 = 0, ulong a3 = 0, ulong a4 = 0, ulong a5 = 0, ulong a6 = 0)\n        {{\n")
            fh.write("            ulong v0 = 0, v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0;\n")
            fh.write("            ulong v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0, v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0;\n")
            fh.write("            ulong v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0, v27 = 0, v28 = 0, v29 = 0, v30 = 0;\n")
            for b in body: fh.write(b + "\n")
            fh.write("            return v0;\n        }\n    }\n")
            lines += len(body) + 12
            idx.write(f"{full}\t{name}\t0x{rva:x}\t{n}\t{status}\n")
            if lines > 400000:
                close_ns(); open_ns(ns)
    close_ns()
    idx.close()
    open(os.path.join(outdir, "lift_report3.txt"), "w").write(
        f"classes={len(classes)}\nmethods={st['m']}\nlifted={st['ok']}\nnocode={st['no']}\ninstructions={st['insn']}\nparts={part}\n")
    print("done", st, "parts", part)


if __name__ == "__main__":
    main()
