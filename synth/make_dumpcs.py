#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""把 /debug/class_full 的 JSONL 渲染成 dump.cs（不依赖 Il2CppDumper）。

用法: python3 make_dumpcs.py class_full.jsonl [--ns-filter Gallop] > dump.cs
"""
import json
import sys

PRIMS = {
    "System.Void": "void", "System.Boolean": "bool", "System.Char": "char",
    "System.SByte": "sbyte", "System.Byte": "byte", "System.Int16": "short",
    "System.UInt16": "ushort", "System.Int32": "int", "System.UInt32": "uint",
    "System.Int64": "long", "System.UInt64": "ulong", "System.Single": "float",
    "System.Double": "double", "System.String": "string", "System.Object": "object",
}


def t(name):
    if not name:
        return "object"
    n = PRIMS.get(name, name)
    return n.replace("/", ".").replace("+", ".")


def load(path):
    out = []
    with open(path, "r", encoding="utf-8") as f:
        for line in f:
            line = line.strip()
            if line:
                out.append(json.loads(line))
    return out


def main():
    args = [a for a in sys.argv[1:]]
    ns_filter = None
    if "--ns-filter" in args:
        i = args.index("--ns-filter")
        ns_filter = args[i + 1]
        del args[i:i + 2]
    src = args[0] if args else "class_full.jsonl"
    rows = load(src)
    if ns_filter:
        rows = [r for r in rows if (r.get("ns") or "").startswith(ns_filter)]
    rows.sort(key=lambda r: ((r.get("ns") or ""), r.get("class") or ""))

    w = sys.stdout
    w.write("// generated from /debug/class_full dump — 719 build\n")
    w.write("// classes=%d\n\n" % len(rows))
    cur_ns = None
    for r in rows:
        ns = r.get("ns") or ""
        if ns != cur_ns:
            if cur_ns is not None:
                w.write("}\n\n")
            w.write("namespace %s\n{\n" % (ns or "<global>"))
            cur_ns = ns
        base = r.get("parent") or ""
        ifaces = r.get("ifaces") or []
        head = "    public class %s%s%s" % (
            r.get("class"),
            (" : " + t(base)) if base else "",
            (", " + ", ".join(t(i) for i in ifaces)) if ifaces else "",
        )
        w.write("    // token=0x%08x flags=0x%x generic=%s\n" % (
            int(r.get("token") or 0), int(r.get("flags") or 0), r.get("is_generic")))
        w.write(head + "\n    {\n")
        for f in r.get("fields") or []:
            w.write("        public %s %s; // +0x%x\n" % (
                t(f.get("type")), f.get("name"), int(f.get("offset") or 0)))
        for m in r.get("methods") or []:
            ps = ", ".join("%s %s" % (t(p.get("type")), p.get("name") or "arg")
                           for p in (m.get("params") or []))
            w.write("        %s%s %s(%s) // rva=0x%x token=0x%08x\n" % (
                "static " if m.get("static") else "",
                t(m.get("ret")), m.get("name"), ps,
                int(str(m.get("rva") or "0"), 0) if isinstance(m.get("rva"), str) else int(m.get("rva") or 0),
                int(m.get("token") or 0)))
            w.write("        {\n            throw new NotImplementedException();\n        }\n")
        w.write("    }\n")
    if cur_ns is not None:
        w.write("}\n")


if __name__ == "__main__":
    main()
