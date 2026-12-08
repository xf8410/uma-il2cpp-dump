import fs from "node:fs";
const buf = fs.readFileSync("../lib/arm64-v8a/libil2cpp.so");
const segs = [[0, 0x0, 0x42535dc], [0x42575dc, 0x42535dc, 0x69d1a34], [0xac2d010, 0xac25010, 0x75f478], [0xb390488, 0xb384488, 0x34b4fd0]];
const toFile = (va) => { for (const [v, o, sz] of segs) if (va >= v && va < v + sz) return va - v + o; return -1; };
const se = (v, bits) => (v & (1 << (bits - 1)) ? v - (1 << bits) : v);
// 寄存器名：31 在“基址/栈指针”语境写作 sp；目标寄存器写作 xzr/wzr
const RX = (r, sp = false) => (r === 31 ? (sp ? "sp" : "xzr") : "x" + r);
const RW = (r, sp = false) => (r === 31 ? (sp ? "sp" : "wzr") : "w" + r);
const COND = ["eq","ne","cs","cc","mi","pl","vs","vc","hi","ls","ge","lt","gt","le","al","nv"];

function dis(va, count) {
  const fo = toFile(va); if (fo < 0) return [`; 0x${va.toString(16)} 不在 LOAD 段`];
  const out = [];
  for (let i = 0; i < count; i++) {
    const o = fo + i * 4; if (o + 4 > buf.length) break;
    const w = buf.readUInt32LE(o), a = va + i * 4;
    const hex = w.toString(16).padStart(8, "0");
    let s = null;
    if (w === 0xd65f03c0) s = "ret";
    else if (w === 0xd503201f) s = "nop";
    else if (w === 0xd63f0100) s = "blr x8";
    else if (((w & 0x7c000000) >>> 0) === 0x14000000) { s = `${(w >>> 31) ? "bl" : "b"} 0x${(a + se(w & 0x3ffffff, 26) * 4).toString(16)}`; }
    else if (((w & 0xff000010) >>> 0) === 0x54000000) { s = `b.${COND[w & 0xf]} 0x${(a + se((w >> 5) & 0x7ffff, 19) * 4).toString(16)}`; }
    else if (((w & 0x7e000000) >>> 0) === 0x34000000) { const rt = w & 31; s = `${(w >> 24) & 1 ? "cbnz" : "cbz"} ${(w >>> 31) ? RX(rt) : RW(rt)}, 0x${(a + se((w >> 5) & 0x7ffff, 19) * 4).toString(16)}`; }
    else if (((w & 0x7e000000) >>> 0) === 0x36000000) { const rt = w & 31, bit = (((w >>> 31) & 1) << 5) | ((w >> 19) & 0x1f); s = `${(w >> 24) & 1 ? "tbnz" : "tbz"} ${RX(rt)}, #${bit}, 0x${(a + se((w >> 5) & 0x3fff, 14) * 4).toString(16)}`; }
    else if (((w & 0xfffffc1f) >>> 0) === 0xd61f0000) s = `br ${RX((w >> 5) & 31)}`;
    else if (((w & 0xfffffc1f) >>> 0) === 0xd63f0000) s = `blr ${RX((w >> 5) & 31)}`;
    else if (((w & 0x9f000000) >>> 0) === 0x90000000) { const rd = w & 31, imm = se((((w >> 5) & 0x7ffff) << 2) | ((w >> 29) & 3), 21) << 12; s = `adrp ${RX(rd)}, 0x${((a & ~0xfff) + imm).toString(16)}`; }
    // ADD/SUB imm (含 cmp/cmn)
    else if (((w & 0x1f000000) >>> 0) === 0x11000000) {
      const sf = w >>> 31, sub = (w >> 30) & 1, setf = (w >> 29) & 1, rn = (w >> 5) & 31, rd = w & 31;
      let imm = (w >> 10) & 0xfff; if ((w >> 22) & 1) imm <<= 12;
      const R = (r, isDst) => (sf ? (r === 31 ? "sp" : "x" + r) : (r === 31 ? "wzr" : "w" + r));
      s = setf ? `${sub ? "cmp" : "cmn"} ${R(rn, 0)}, #0x${imm.toString(16)}`
        : `${sub ? "sub" : "add"} ${R(rd, 1)}, ${R(rn, 0)}, #0x${imm.toString(16)}`;
    }
    // ADD/SUB shifted reg
    else if (((w & 0x1f200000) >>> 0) === 0x0b000000) {
      const sf = w >>> 31, sub = (w >> 30) & 1, rn = (w >> 5) & 31, rd = w & 31, rm = (w >> 16) & 31;
      const R = (r, d) => (sf ? RX(r, !d) : RW(r, !d));
      s = `${sub ? "sub" : "add"} ${R(rd, 1)}, ${R(rn, 0)}, ${R(rm, 0)}`;
    }
    // MOV alias (ORR Xd, XZR, Xm)
    else if (((w & 0x7fe0ffe0) >>> 0) === 0x2a0003e0) { const sf = w >>> 31, rd = w & 31, rm = (w >> 16) & 31; s = `mov ${sf ? RX(rd) : RW(rd)}, ${sf ? RX(rm) : RW(rm)}`; }
    else if (((w & 0x1f800000) >>> 0) === 0x52800000 || ((w & 0x1f800000) >>> 0) === 0x12800000 || ((w & 0x1f800000) >>> 0) === 0x72800000) {
      const sf = w >>> 31, opc = (w >> 29) & 3, hw = (w >> 21) & 3, imm = (w >> 5) & 0xffff, rd = w & 31;
      s = `${["movn", "?", "movz", "movk"][opc]} ${sf ? RX(rd) : RW(rd)}, #0x${imm.toString(16)}${hw ? `, lsl #${hw * 16}` : ""}`;
    }
    // SIMD ldr/str（bit26=1）——先拦掉
    else if (((w & 0x3b000000) >>> 0) === 0x39000000 && ((w >>> 26) & 1)) { const rt=w & 31, rn=(w>>5)&31, off=(((w>>10)&0xfff)) << ((w>>30)&3); const sz=(w>>10)&3; s = `${(w>>22)&1?"ldr":"str"} ${["b","h","s","d"][sz]}${rt}, [${RX(rn,true)}, #0x${off.toString(16)}]`; }
    // LDR/STR unsigned offset
    else if (((w & 0x3b000000) >>> 0) === 0x39000000) {
      const size = (w >> 30) & 3, ld = (w >> 22) & 1, rt = w & 31, rn = (w >> 5) & 31, off = ((w >> 10) & 0xfff) << size;
      const bits = 8 << size;
      s = `${ld ? "ldr" : "str"}${bits === 8 ? "b" : bits === 16 ? "h" : ""} ${bits === 64 ? RX(rt) : RW(rt)}, [${RX(rn, true)}${off ? `, #0x${off.toString(16)}` : ""}]`;
    }
    // LDP/STP (含 post/pre-index)
    else if (((w & 0x3a000000) >>> 0) === 0x28000000) {
      const opc = (w >> 30) & 3, ld = (w >> 22) & 1, mode = (w >> 23) & 3, rn = (w >> 5) & 31, rt = w & 31, rt2 = (w >> 10) & 31;
      const imm = se((w >> 15) & 0x7f, 7) * (opc === 2 ? 8 : 4);
      const R = (r) => (opc === 2 ? RX(r) : RW(r));
      const mem = mode === 0 ? `[${RX(rn, true)}], #${imm}` : mode === 1 ? `[${RX(rn, true)}, #${imm}]!` : `[${RX(rn, true)}, #${imm}]`;
      s = `${ld ? "ldp" : "stp"} ${R(rt)}, ${R(rt2)}, ${mem}`;
    }
    // CSEL
    else if (((w & 0x1fe00000) >>> 0) === 0x1a800000) {
      const sf = w >>> 31, rd = w & 31, rn = (w >> 5) & 31, rm = (w >> 16) & 31, cond = (w >> 12) & 0xf;
      const R = (r) => (sf ? RX(r) : RW(r));
      s = `csel ${R(rd)}, ${R(rn)}, ${R(rm)}, ${COND[cond]}`;
    }
    out.push(`  0x${a.toString(16)}:  ${hex}   ${s ?? ".inst 0x" + hex}`);
  }
  return out;
}

const targets = [
  ["Gallop.WorkSingleModeCharaData::get_Id", 0x9faf85c],
  ["Gallop.CardData::get_Titlename", 0x876b6b8],
  ["Gallop.SkillData::get_Remarks", 0x892b590],
  ["init_array[0]", 0x469c070],
  ["init_array[8]", 0x46cbcc0],
  ["init_array[23]", 0x4754bc8],
];
let md = "\n---\n\n## 附录 A：关键方法反汇编（真字节；vaddr→file 已换算）\n\n";
for (const [nm, va] of targets) {
  const fo = toFile(va);
  md += `### ${nm}\n\nvaddr = \`0x${va.toString(16)}\`　file = \`0x${fo.toString(16)}\`　原始 16 字节 = \`${[...buf.subarray(fo, fo + 16)].map(b => b.toString(16).padStart(2, "0")).join(" ")}\`\n\n\`\`\`\n${dis(va, 26).join("\n")}\n\`\`\`\n\n`;
}
fs.writeFileSync("appendix_a.md", md);
console.log("ok", md.length);
