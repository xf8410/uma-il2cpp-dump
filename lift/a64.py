# -*- coding: utf-8 -*-
"""极简 AArch64 解码器：把 4 字节指令解成 (kind, dict)，覆盖 L1 提升够用子集。
未知指令返回 ("raw", {"hex":...})，不丢信息（L0 保底）。
"""

def _sext(v, bits):
    return v - (1 << bits) if v & (1 << (bits - 1)) else v


def _reg(i):
    return ("sp" if i == 31 else f"x{i}")


def _reg32(i):
    return ("wzr" if i == 31 else f"w{i}")


def decode(w, va):
    """w: 32bit int；va: 该指令地址（用于分支/ADR 计算）"""
    # RET
    if w == 0xD65F03C0:
        return ("ret", {})
    # NOP
    if w == 0xD503201F:
        return ("nop", {})
    # B / BL
    if (w & 0xFC000000) == 0x14000000:
        off = _sext(w & 0x3FFFFFF, 26) * 4
        return ("bl" if (w >> 31) & 1 else "b", {"target": va + off})
    # B.cond
    if (w & 0xFF000010) == 0x54000000:
        cond = w & 0xF
        off = _sext((w >> 5) & 0x7FFFF, 19) * 4
        return ("b.cond", {"cond": cond, "target": va + off})
    # CBZ / CBNZ
    if (w & 0x7E000000) == 0x34000000:
        sf = (w >> 31) & 1
        rt = w & 31
        off = _sext((w >> 5) & 0x7FFFF, 19) * 4
        return ("cbnz" if (w >> 24) & 1 else "cbz", {"rt": _reg(rt) if sf else _reg32(rt), "target": va + off})
    # TBZ / TBNZ
    if (w & 0x7E000000) == 0x36000000:
        rt = w & 31
        bit = ((w >> 31) & 1) << 5 | ((w >> 19) & 0x1F)
        off = _sext((w >> 5) & 0x3FFF, 14) * 4
        return ("tbnz" if (w >> 24) & 1 else "tbz", {"rt": f"x{rt}", "bit": bit, "target": va + off})
    # BR / BLR
    if (w & 0xFFFFFC1F) == 0xD61F0000:
        return ("br", {"rn": f"x{(w >> 5) & 31}"})
    if (w & 0xFFFFFC1F) == 0xD63F0000:
        return ("blr", {"rn": f"x{(w >> 5) & 31}"})
    # ADRP
    if (w & 0x9F000000) == 0x90000000:
        rd = w & 31
        immlo = (w >> 29) & 3
        immhi = (w >> 5) & 0x7FFFF
        imm = _sext((immhi << 2) | immlo, 21) << 12
        return ("adrp", {"rd": f"x{rd}", "target": (va & ~0xFFF) + imm})
    # ADD/SUB (imm, 64/32)
    if (w & 0x1F000000) == 0x11000000:
        sf = (w >> 31) & 1
        op = "sub" if (w >> 30) & 1 else "add"
        s = (w >> 29) & 1
        rn = (w >> 5) & 31
        rd = w & 31
        imm = (w >> 10) & 0xFFF
        if (w >> 22) & 1:
            imm <<= 12
        if s:
            op = "cmp" if op == "sub" else "cmn"
            return (op, {"rn": _reg(rn), "imm": imm})
        return (op, {"rd": _reg(rd) if sf else _reg32(rd), "rn": _reg(rn), "imm": imm})
    # ADD/SUB (shifted reg)
    if (w & 0x1F200000) == 0x0B000000:
        sf = (w >> 31) & 1
        op = "sub" if (w >> 30) & 1 else "add"
        s = (w >> 29) & 1
        rm = (w >> 16) & 31
        rn = (w >> 5) & 31
        rd = w & 31
        if s:
            return ("cmp" if op == "sub" else "cmn", {"rn": _reg(rn), "rm": _reg(rm)})
        return (op, {"rd": _reg(rd) if sf else _reg32(rd), "rn": _reg(rn), "rm": _reg(rm)})
    # MOVZ / MOVN / MOVK
    if (w & 0x1F800000) in (0x52800000, 0x12800000, 0x72800000):
        sf = (w >> 31) & 1
        opc = (w >> 29) & 3
        hw = (w >> 21) & 3
        imm16 = (w >> 5) & 0xFFFF
        rd = w & 31
        kind = {0: "movn", 2: "movz", 3: "movk"}.get(opc, "mov?")
        return (kind, {"rd": _reg(rd) if sf else _reg32(rd), "imm": imm16, "shift": hw * 16})
    # LDR/STR (unsigned offset) — 64/32/16/8
    if (w & 0x3B000000) == 0x39000000:
        size = (w >> 30) & 3
        is_load = (w >> 22) & 1
        rn = (w >> 5) & 31
        rt = w & 31
        off = ((w >> 10) & 0xFFF) << size
        bits = 8 << size
        reg = _reg(rt) if bits == 64 else _reg32(rt)
        op = ("ldr" if is_load else "str") + {8: "b", 16: "h", 32: "", 64: "x"}[bits]
        return (op, {"rt": reg, "rn": _reg(rn), "off": off, "bits": bits})
    # LDP/STP (signed offset, 64/32)
    if (w & 0x3A000000) == 0x28000000:
        opc = (w >> 30) & 3
        is_load = (w >> 22) & 1
        mode = (w >> 23) & 3
        rn = (w >> 5) & 31
        rt = w & 31
        rt2 = (w >> 10) & 31
        imm = _sext((w >> 15) & 0x7F, 7) * (8 if opc == 2 else 4)
        bits = 64 if opc == 2 else 32
        base = "ldp" if is_load else "stp"
        suffix = {0: "", 1: "post", 2: "off", 3: "pre"}[mode]
        op = base + ("x" if bits == 64 else "") + (("-" + suffix) if suffix else "")
        r1 = _reg(rt) if bits == 64 else _reg32(rt)
        r2 = _reg(rt2) if bits == 64 else _reg32(rt2)
        return (op, {"rt": r1, "rt2": r2, "rn": _reg(rn), "off": imm, "bits": bits})
    return ("raw", {"hex": f"{w:08x}"})
