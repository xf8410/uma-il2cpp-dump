# -*- coding: utf-8 -*-
"""dump.cs + libil2cpp.so → L1 结构化 C#（全量方法，L0 注释保底）

用法:
  python3 lift_cs.py dump.cs libil2cpp.so outdir [--max-insn 512] [--only-rva]
产出:
  outdir/dump_l1_partNNN.cs     每 150 万行切一个文件
  outdir/lift_index.tsv         class<TAB>method<TAB>rva<TAB>insn<TAB>status
  outdir/lift_report.txt
"""
import os, re, struct, sys, io

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from a64 import decode

TYPE_RE = re.compile(r'^(?:public|internal|private|protected|sealed|abstract|static|partial|\s)*\b(class|struct|enum|interface)\s+([A-Za-z_<>0-9`.]+)')
FIELD_RE = re.compile(r'^\s*([A-Za-z_][\w.<>\[\],` ]*?)\s+([A-Za-z_][\w<>`]*)\s*(?:=[^;]*)?;\s*//\s*0x([0-9a-fA-F]+)')
RVA_RE = re.compile(r'^\s*//\s*RVA:\s*0x([0-9a-fA-F]+)')
METHOD_RE = re.compile(r'^(\s*)((?:public|internal|private|protected|static|virtual|override|sealed|abstract|extern|unsafe|new|\s)+)([\w.<>\[\],` ]+?)\s+([A-Za-z_.][\w<>`$]*)\s*\((.*?)\)\s*\{')
ARG_REGS = ["this", "arg1", "arg2", "arg3", "arg4", "arg5", "arg6", "arg7"]


def parse_dump(path):
    """返回 [(dll, ns, kind, name, fields{name:off}, methods[(rva,name,sig,static)])]"""
    classes = []
    dll = ns = ""
    depth = 0
    cur = None
    cur_depth = None
    pending_rva = None
    with open(path, "r", encoding="utf-8", errors="replace") as f:
        for line in f:
            if line.startswith("// Dll :"):
                dll = line.split(":", 1)[1].strip(); continue
            if line.startswith("// Namespace:"):
                ns = line.split(":", 1)[1].strip(); continue
            m = RVA_RE.match(line)
            if m:
                pending_rva = int(m.group(1), 16); continue
            t = TYPE_RE.match(line)
            if t and not line.lstrip().startswith("//") and "(" not in line:
                cur = {"dll": dll, "ns": ns, "kind": t.group(1), "name": t.group(2), "fields": {}, "methods": []}
                cur_depth = depth
                classes.append(cur)
            if cur is not None:
                fm = FIELD_RE.match(line)
                if fm:
                    cur["fields"][int(fm.group(3), 16)] = fm.group(2)
                else:
                    mm = METHOD_RE.match(line)
                    if mm and pending_rva is not None:
                        static = "static" in mm.group(2)
                        cur["methods"].append((pending_rva, mm.group(4), mm.group(3).strip(), static, mm.group(5)))
                        pending_rva = None
            for ch in line:
                if ch == "{":
                    depth += 1
                elif ch == "}":
                    depth -= 1
                    if cur is not None and depth <= cur_depth:
                        cur = None
            if not line.lstrip().startswith("//"):
                pending_rva = None
    return classes


class So:
    """把 ELF 虚拟地址(vaddr)换算成文件偏移再读——LOAD 段的 vaddr != off，不能直接用 RVA 当偏移。"""

    def __init__(self, path):
        self.f = open(path, "rb")
        self.size = os.path.getsize(path)
        self.segs = []
        hdr = self._read_raw(0, 64)
        phoff = struct.unpack_from("<Q", hdr, 0x20)[0]
        phentsize = struct.unpack_from("<H", hdr, 0x36)[0]
        phnum = struct.unpack_from("<H", hdr, 0x38)[0]
        for i in range(phnum):
            ph = self._read_raw(phoff + i * phentsize, phentsize)
            if struct.unpack_from("<I", ph, 0)[0] != 1:      # PT_LOAD
                continue
            off = struct.unpack_from("<Q", ph, 8)[0]
            vaddr = struct.unpack_from("<Q", ph, 16)[0]
            filesz = struct.unpack_from("<Q", ph, 32)[0]
            self.segs.append((vaddr, vaddr + filesz, off))
        self.segs.sort()

    def _read_raw(self, off, n):
        if off < 0 or off + n > self.size:
            return b""
        self.f.seek(off)
        return self.f.read(n)

    def to_file(self, va):
        for v0, v1, f0 in self.segs:
            if v0 <= va < v1:
                return va - v0 + f0
        return -1

    def read(self, va, n):
        fo = self.to_file(va)
        if fo < 0:
            return b""
        return self._read_raw(fo, n)


def lift_method(so, rva, rva2name, fields, is_static, max_insn):
    code = so.read(rva, max_insn * 4)
    if not code:
        return ["        // (RVA 超出文件)"], 0, "no-code"
    regs = {}
    for i, r in enumerate(ARG_REGS):
        regs[f"x{i}"] = "this" if (i == 0 and not is_static) else (f"arg{i}" if not is_static else f"arg{i+1}")
    out = []
    n = 0
    for i in range(0, len(code) - 3, 4):
        w = struct.unpack_from("<I", code, i)[0]
        va = rva + i
        kind, a = decode(w, va)
        raw_hex = "%08x" % w
        n += 1
        if kind == "ret":
            out.append(f"        return;  // L0 {raw_hex}")
            break
        if kind in ("stp", "stpx", "ldp", "ldpx", "stp-post", "stp-pre", "ldp-post", "ldp-pre",
                    "stp-post", "ldp-post", "stp-pre", "ldp-pre"):
            pass
        if kind == "bl":
            tgt = a["target"]
            name = rva2name.get(tgt)
            out.append(f"        call {(name + '()') if name else ('sub_' + format(tgt, 'x') + '()')};  // bl 0x{tgt:x}")
            continue
        if kind in ("ldr", "ldrx", "ldrb", "ldrh"):
            rn, off, rt = a["rn"], a.get("off", 0), a["rt"]
            base = regs.get(rn, rn)
            fname = fields.get(off)
            if base == "this" and fname:
                out.append(f"        {rt} = load{ a.get('bits',64) }(this + 0x{off:x});  // {fname}")
            else:
                out.append(f"        {rt} = load{ a.get('bits',64) }({base} + 0x{off:x});")
            regs[rt] = f"*({base}+0x{off:x})"
            continue
        if kind in ("str", "strx", "strb", "strh"):
            rn, off, rt = a["rn"], a.get("off", 0), a["rt"]
            base = regs.get(rn, rn)
            fname = fields.get(off)
            val = regs.get(rt, rt)
            if base == "this" and fname:
                out.append(f"        store{ a.get('bits',64) }(this + 0x{off:x}, {val});  // {fname} = {val}")
            else:
                out.append(f"        store{ a.get('bits',64) }({base} + 0x{off:x}, {val});")
            continue
        if kind in ("add", "sub", "cmp", "cmn"):
            if "rd" in a:
                regs[a["rd"]] = f"({regs.get(a.get('rn', ''), a.get('rn', ''))} {'+' if kind=='add' else '-'} {a.get('imm', a.get('rm',''))})"
                out.append(f"        {a['rd']} = {regs[a['rd']]};")
            else:
                out.append(f"        if ({regs.get(a.get('rn',''), a.get('rn',''))} {'==' if kind=='cmp' else '!='} {a.get('imm', a.get('rm',''))}) {{}}")
            continue
        if kind in ("movz", "movn", "movk"):
            regs[a["rd"]] = f"{a['imm']}"
            out.append(f"        {a['rd']} = {a['imm']};")
            continue
        if kind == "cbz" or kind == "cbnz":
            out.append(f"        if ({regs.get(a['rt'], a['rt'])} {'==' if kind=='cbz' else '!='} 0) goto L_{a['target']:x};")
            continue
        if kind == "b":
            out.append(f"        goto L_{a['target']:x};")
            continue
        if kind == "b.cond":
            out.append(f"        if (cond{a['cond']}) goto L_{a['target']:x};")
            continue
        if kind == "adrp":
            regs[a["rd"]] = f"0x{a['target']:x}"
            out.append(f"        {a['rd']} = 0x{a['target']:x};  // adrp")
            continue
        if kind in ("blr", "br"):
            out.append(f"        call_indirect({regs.get(a['rn'], a['rn'])});")
            continue
        if kind == "ret":
            out.append("        return;")
            break
        # 其它：保留 L0（原始编码一定写出）
        out.append(f"        // L0 {raw_hex}")
    return out or ["        // (无指令)"], n, "ok"


def main():
    dump_path, so_path, outdir = sys.argv[1], sys.argv[2], sys.argv[3]
    max_insn = 512
    if "--max-insn" in sys.argv:
        max_insn = int(sys.argv[sys.argv.index("--max-insn") + 1])
    os.makedirs(outdir, exist_ok=True)

    classes = parse_dump(dump_path)
    # RVA → 名字索引
    rva2name = {}
    total_methods = 0
    for c in classes:
        for (rva, name, ret, static, ps) in c["methods"]:
            rva2name.setdefault(rva, f"{(c['ns'] + '.') if c['ns'] else ''}{c['name']}::{name}")
            total_methods += 1

    so = So(so_path)
    idx = open(os.path.join(outdir, "lift_index.tsv"), "w", encoding="utf-8")
    idx.write("class\tmethod\trva\tinsn\tstatus\n")
    part_no = 0
    lines_in_part = 0
    out = None
    MAX_LINES = 1_500_000

    def new_part():
        nonlocal out, part_no, lines_in_part
        if out:
            out.close()
        part_no += 1
        out = open(os.path.join(outdir, f"dump_l1_part{part_no:03d}.cs"), "w", encoding="utf-8")
        out.write(f"// dump_l1 part {part_no} — 由 dump.cs + libil2cpp.so 自动提升 (L1)\n\n")
        lines_in_part = 0

    new_part()
    stats = {"methods": 0, "lifted": 0, "nocode": 0, "insn": 0}
    for c in classes:
        ns = c["ns"]
        full = (ns + "." + c["name"]) if ns else c["name"]
        head = f"namespace {ns or '<global>'}\n{{\n  // {c['kind']} {full}  (dll={c['dll']})\n  public {c['kind']} {c['name']}\n  {{\n"
        if c["fields"] or c["methods"]:
            out.write(head); lines_in_part += head.count("\n")
        for off, fn in sorted(c["fields"].items()):
            out.write(f"    // field {fn} @ +0x{off:x}\n"); lines_in_part += 1
        for (rva, name, ret, static, ps) in c["methods"]:
            stats["methods"] += 1
            body, n, status = lift_method(so, rva, rva2name, c["fields"], static, max_insn)
            stats["insn"] += n
            if status == "ok":
                stats["lifted"] += 1
            else:
                stats["nocode"] += 1
            sig = f"{'static ' if static else ''}{ret} {name}({ps})"
            out.write(f"    // RVA: 0x{rva:x}\n    {sig}\n    {{\n")
            for b in body:
                out.write(b + "\n")
            out.write("    }\n")
            lines_in_part += len(body) + 4
            idx.write(f"{full}\t{name}\t0x{rva:x}\t{n}\t{status}\n")
            if lines_in_part > MAX_LINES:
                out.write("  }\n}\n")
                new_part()
        if c["fields"] or c["methods"]:
            out.write("  }\n}\n"); lines_in_part += 2
    if out:
        out.close()
    idx.close()
    with open(os.path.join(outdir, "lift_report.txt"), "w", encoding="utf-8") as f:
        f.write(f"classes={len(classes)}\nmethods={stats['methods']}\nlifted={stats['lifted']}\n"
                f"nocode={stats['nocode']}\ninstructions={stats['insn']}\nparts={part_no}\n")
    print("done", stats, "parts", part_no)


if __name__ == "__main__":
    main()
