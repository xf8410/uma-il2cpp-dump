#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""从 /debug/class_full 导出的 JSONL 合成 il2cpp v31 的 global-metadata.dat。

输入: 每行一个 {"class","ns","token","flags","is_generic","parent","ifaces","nested","methods":[...],"fields":[...]}
输出: global-metadata.dat + synth_report.txt

注意（会在 report 里再写一遍）:
  · stringLiteral / attributeData / fieldDefaultValues / fieldMarshaledSizes 四个段为空
    （il2cpp API 不暴露，无法还原）
  · byvalTypeIndex / declaringTypeIndex / parentIndex / elementTypeIndex 用 -1 占位
    （我们没有 Il2CppType 表，只有类型名字符串）
  · vtable / interfaceOffsets / events / properties / genericContainers 为空段
所以这个文件“结构合法、能被工具打开”，但不是字节级原件。
"""
import json
import struct
import sys
import os

MAGIC = 0xFAB11BAF
VER = 31

# ---- 段顺序（v31 header: sanity, version, 然后 31 对 (offset,size)）----
SECTIONS = [
    "stringLiteral", "stringLiteralData", "string", "events", "properties", "methods",
    "parameterDefaultValues", "fieldDefaultValues", "fieldAndParameterDefaultValueData",
    "fieldMarshaledSizes", "parameters", "fields", "genericParameters",
    "genericParameterConstraints", "genericContainers", "nestedTypes", "interfaces",
    "vtableMethods", "interfaceOffsets", "typeDefinitions", "images", "assemblies",
    "fieldRefs", "referencedAssemblies", "attributeData", "attributeDataRange",
    "unresolvedIndirectCallParameterTypes", "unresolvedIndirectCallParameterRanges",
    "windowsRuntimeTypeNames", "windowsRuntimeStrings", "exportedTypeDefinitions",
]
HEADER_LEN = 8 + 8 * len(SECTIONS)


class StrPool:
    def __init__(self):
        self.buf = bytearray(b"\x00")
        self.idx = {"": 0}

    def add(self, s):
        s = s or ""
        if s in self.idx:
            return self.idx[s]
        off = len(self.buf)
        self.buf += s.encode("utf-8", "replace") + b"\x00"
        self.idx[s] = off
        return off


def load(path):
    rows = []
    with open(path, "r", encoding="utf-8") as f:
        for line in f:
            line = line.strip()
            if not line:
                continue
            rows.append(json.loads(line))
    return rows


def build(rows):
    pool = StrPool()
    types = []           # (td bytes later)
    methods = []
    params_ = []
    fields = []
    # 每个 image 一组类型；这里把所有类放进一个合成 image
    type_start = 0
    report = {"classes": 0, "methods": 0, "fields": 0, "params": 0, "skipped": 0}

    field_cursor = 0
    method_cursor = 0

    for c in rows:
        name = c.get("class") or ""
        ns = c.get("ns") or ""
        if not name:
            report["skipped"] += 1
            continue
        fl = c.get("fields") or []
        ml = c.get("methods") or []
        if not isinstance(fl, list):
            fl = []
        if not isinstance(ml, list):
            ml = []
        # fields
        fstart = field_cursor
        for f in fl:
            fields.append(struct.pack("<iii", pool.add(f.get("name")), 0xFFFFFFFF, 0))
            field_cursor += 1
        # methods (+ params)
        mstart = method_cursor
        for m in ml:
            ps = m.get("params") or []
            pstart = len(params_)
            for p in ps:
                params_.append(struct.pack("<iii", pool.add(p.get("name")), 0xFFFFFFFF, 0))
            methods.append(struct.pack(
                "<iiiiiiHHHH",
                pool.add(m.get("name")),
                0xFFFFFFFF,          # declaringType
                0xFFFFFFFF,          # returnType
                pstart,
                0xFFFFFFFF,          # genericContainerIndex
                int(m.get("token") or 0xFFFFFFFF),
                int(m.get("flags") or 0) & 0xFFFF,
                int(m.get("iflags") or 0) & 0xFFFF,
                0xFFFF,              # slot
                len(ps) & 0xFFFF,
            ))
            method_cursor += 1
        # type definition (v31 布局，未知索引一律 -1)
        types.append(struct.pack(
            "<iiiiiiiiiiiiiiiiHHHHHHHH II",
            pool.add(name), pool.add(ns),
            0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF,
            int(c.get("flags") or 0) & 0xFFFFFFFF,
            fstart, mstart, 0, 0, 0, 0, 0, 0,
            len(ml) & 0xFFFF, 0, len(fl) & 0xFFFF, 0, 0, 0,
            len(c.get("ifaces") or []), 0,
            0, int(c.get("token") or (0x02000000 | len(types))),
        ))
        report["classes"] += 1
        report["methods"] += len(ml)
        report["fields"] += len(fl)
        report["params"] += sum(len(m.get("params") or []) for m in ml)

    strings = bytes(pool.buf)
    type_blob = b"".join(types)
    method_blob = b"".join(methods)
    field_blob = b"".join(fields)
    param_blob = b"".join(params_)

    # image: 单个合成 image，覆盖全部类型
    img_name = pool.add("umamusume.dll")
    strings = bytes(pool.buf)  # image 名后要重取
    image = struct.pack("<iiiiiiiiii", img_name, 0xFFFFFFFF, 0, report["classes"],
                        0, 0, 0xFFFFFFFF, 0x00000001, 0, 0)
    image_blob = image
    asm_blob = struct.pack("<iIIiii", pool.add("umamusume"), 0, 0, 0, 0, 0)
    strings = bytes(pool.buf)

    blobs = {
        "string": strings,
        "methods": method_blob,
        "parameters": param_blob,
        "fields": field_blob,
        "typeDefinitions": type_blob,
        "images": image_blob,
        "assemblies": asm_blob,
    }
    out = bytearray(HEADER_LEN)
    pairs = []
    for name in SECTIONS:
        data = blobs.get(name, b"")
        off = len(out)
        out += data
        while len(out) % 4:
            out.append(0)
        pairs.append((off, len(data)))
    hdr = struct.pack("<Ii", MAGIC, VER) + b"".join(struct.pack("<ii", o, s) for o, s in pairs)
    out[0:HEADER_LEN] = hdr
    return bytes(out), report, pairs


def self_test():
    sample = [
        {"class": "Demo", "ns": "Gallop.Test", "token": 0x02000001, "flags": 1,
         "is_generic": False, "parent": "Object", "ifaces": [], "nested": [],
         "methods": [{"name": "get_Id", "token": 0x06000001, "flags": 6, "iflags": 0,
                      "static": False, "rva": "0x1000", "ret": "System.Int32",
                      "params": []}],
         "fields": [{"name": "_id", "offset": 16, "flags": 1, "type": "System.Int32"}]},
    ]
    data, rep, pairs = build(sample)
    open("global-metadata.dat", "wb").write(data)
    print("self-test ok: %d bytes, classes=%d methods=%d fields=%d" % (len(data), rep["classes"], rep["methods"], rep["fields"]))
    print("magic=%08x version=%d header=%d" % (MAGIC, VER, HEADER_LEN))


def main():
    if "--self-test" in sys.argv:
        self_test()
        return
    src = "class_full.jsonl"
    for a in sys.argv[1:]:
        if a.endswith(".jsonl") or a.endswith(".json"):
            src = a
    rows = load(src)
    data, rep, pairs = build(rows)
    open("global-metadata.dat", "wb").write(data)
    with open("synth_report.txt", "w", encoding="utf-8") as f:
        f.write("input: %s\n" % src)
        f.write("output bytes: %d\n" % len(data))
        f.write("classes=%d methods=%d fields=%d params=%d skipped=%d\n" % (
            rep["classes"], rep["methods"], rep["fields"], rep["params"], rep["skipped"]))
        f.write("\n空段(API 拿不到): stringLiteral / stringLiteralData / attributeData / "
                "attributeDataRange / fieldDefaultValues / fieldMarshaledSizes / "
                "events / properties / genericContainers / vtableMethods / interfaceOffsets\n")
        f.write("占位索引(-1): byvalTypeIndex / declaringTypeIndex / parentIndex / "
                "elementTypeIndex / genericContainerIndex / returnType / typeIndex\n")
        f.write("\nsections:\n")
        for (n, (o, s)) in zip(SECTIONS, pairs):
            f.write("  %-38s off=0x%08x size=%d\n" % (n, o, s))
    print("wrote global-metadata.dat (%d bytes) + synth_report.txt" % len(data))


if __name__ == "__main__":
    main()
