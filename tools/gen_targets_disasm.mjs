import fs from "node:fs";
const buf = fs.readFileSync("lib/arm64-v8a/libil2cpp.so");
const segs = [[0, 0x0, 0x42535dc], [0x42575dc, 0x42535dc, 0x69d1a34], [0xac2d010, 0xac25010, 0x75f478], [0xb390488, 0xb384488, 0x34b4fd0]];
const toFile = (va) => { for (const [v, o, sz] of segs) if (va >= v && va < v + sz) return va - v + o; return -1; };
const se = (v, b) => (v & (1 << (b - 1)) ? v - (1 << b) : v);
const RX = (r, sp) => (r === 31 ? (sp ? "sp" : "xzr") : "x" + r);
const RW = (r, sp) => (r === 31 ? (sp ? "sp" : "wzr") : "w" + r);
const COND = ["eq","ne","cs","cc","mi","pl","vs","vc","hi","ls","ge","lt","gt","le","al","nv"];
function one(w, a) {
  if (w === 0xd65f03c0) return "ret";
  if (w === 0xd503201f) return "nop";
  if (((w & 0x7c000000) >>> 0) === 0x14000000) return `${(w >>> 31) ? "bl" : "b"} 0x${(a + se(w & 0x3ffffff, 26) * 4).toString(16)}`;
  if (((w & 0xff000010) >>> 0) === 0x54000000) return `b.${COND[w & 0xf]} 0x${(a + se((w >> 5) & 0x7ffff, 19) * 4).toString(16)}`;
  if (((w & 0x7e000000) >>> 0) === 0x34000000) { const rt = w & 31; return `${(w >> 24) & 1 ? "cbnz" : "cbz"} ${(w >>> 31) ? RX(rt) : RW(rt)}, 0x${(a + se((w >> 5) & 0x7ffff, 19) * 4).toString(16)}`; }
  if (((w & 0x7e000000) >>> 0) === 0x36000000) { const rt = w & 31, bit = (((w >>> 31) & 1) << 5) | ((w >> 19) & 0x1f); return `${(w >> 24) & 1 ? "tbnz" : "tbz"} ${RX(rt)}, #${bit}, 0x${(a + se((w >> 5) & 0x3fff, 14) * 4).toString(16)}`; }
  if (((w & 0xfffffc1f) >>> 0) === 0xd61f0000) return `br ${RX((w >> 5) & 31)}`;
  if (((w & 0xfffffc1f) >>> 0) === 0xd63f0000) return `blr ${RX((w >> 5) & 31)}`;
  if (((w & 0x9f000000) >>> 0) === 0x90000000) { const rd = w & 31, imm = se((((w >> 5) & 0x7ffff) << 2) | ((w >> 29) & 3), 21) << 12; return `adrp ${RX(rd)}, 0x${((a & ~0xfff) + imm).toString(16)}`; }
  if (((w & 0x1f000000) >>> 0) === 0x11000000) {
    const sf = w >>> 31, sub = (w >> 30) & 1, setf = (w >> 29) & 1, rn = (w >> 5) & 31, rd = w & 31;
    let imm = (w >> 10) & 0xfff; if ((w >> 22) & 1) imm <<= 12;
    const R = (r) => (sf ? (r === 31 ? "sp" : "x" + r) : (r === 31 ? "wzr" : "w" + r));
    return setf ? `${sub ? "cmp" : "cmn"} ${R(rn)}, #0x${imm.toString(16)}` : `${sub ? "sub" : "add"} ${R(rd)}, ${R(rn)}, #0x${imm.toString(16)}`;
  }
  if (((w & 0x1f200000) >>> 0) === 0x0b000000) { const sf = w >>> 31, sub = (w >> 30) & 1, rn = (w >> 5) & 31, rd = w & 31, rm = (w >> 16) & 31; const R = (r) => (sf ? RX(r) : RW(r)); return `${sub ? "sub" : "add"} ${R(rd)}, ${R(rn)}, ${R(rm)}`; }
  if (((w & 0x7fe0ffe0) >>> 0) === 0x2a0003e0) { const sf = w >>> 31, rd = w & 31, rm = (w >> 16) & 31; return `mov ${sf ? RX(rd) : RW(rd)}, ${sf ? RX(rm) : RW(rm)}`; }
  if (((w & 0x1f800000) >>> 0) === 0x52800000 || ((w & 0x1f800000) >>> 0) === 0x12800000 || ((w & 0x1f800000) >>> 0) === 0x72800000) { const sf = w >>> 31, opc = (w >> 29) & 3, hw = (w >> 21) & 3, imm = (w >> 5) & 0xffff, rd = w & 31; return `${["movn", "?", "movz", "movk"][opc]} ${sf ? RX(rd) : RW(rd)}, #0x${imm.toString(16)}${hw ? `, lsl #${hw * 16}` : ""}`; }
  if (((w & 0x3b000000) >>> 0) === 0x39000000) {
    const ld = (w >> 22) & 1, rt = w & 31, rn = (w >> 5) & 31;
    if ((w >>> 26) & 1) { const sz = (w >> 10) & 3, off = ((w >> 10) & 0xfff); return `${ld ? "ldr" : "str"} ${["b", "h", "s", "d"][sz]}${rt}, [${RX(rn, true)}, #0x${off.toString(16)}]`; }
    const size = (w >> 30) & 3, off = ((w >> 10) & 0xfff) << size, bits = 8 << size;
    return `${ld ? "ldr" : "str"}${bits === 8 ? "b" : bits === 16 ? "h" : ""} ${bits === 64 ? RX(rt) : RW(rt)}, [${RX(rn, true)}${off ? `, #0x${off.toString(16)}` : ""}]`;
  }
  if (((w & 0x3a000000) >>> 0) === 0x28000000) {
    const opc = (w >> 30) & 3, ld = (w >> 22) & 1, mode = (w >> 23) & 3, rn = (w >> 5) & 31, rt = w & 31, rt2 = (w >> 10) & 31;
    const imm = se((w >> 15) & 0x7f, 7) * (opc === 2 ? 8 : 4), R = (r) => (opc === 2 ? RX(r) : RW(r));
    const mem = mode === 0 ? `[${RX(rn, true)}], #${imm}` : mode === 1 ? `[${RX(rn, true)}, #${imm}]!` : `[${RX(rn, true)}, #${imm}]`;
    return `${ld ? "ldp" : "stp"} ${R(rt)}, ${R(rt2)}, ${mem}`;
  }
  if (((w & 0x1fe00000) >>> 0) === 0x1a800000) { const sf = w >>> 31, rd = w & 31, rn = (w >> 5) & 31, rm = (w >> 16) & 31, c = (w >> 12) & 0xf; const R = (r) => (sf ? RX(r) : RW(r)); return `csel ${R(rd)}, ${R(rn)}, ${R(rm)}, ${COND[c]}`; }
  if (((w & 0x7fe0ffe0) >>> 0) === 0x6b000000) { const rn = (w >> 5) & 31, rm = (w >> 16) & 31; return `cmp ${RX(rn)}, ${RX(rm)}`; }
  return null;
}
function dis(va, n) {
  const fo = toFile(va); if (fo < 0) return ["   ; 不在 LOAD 段"];
  const out = [];
  for (let i = 0; i < n; i++) {
    const o = fo + i * 4; if (o + 4 > buf.length) break;
    const w = buf.readUInt32LE(o), a = va + i * 4;
    const s = one(w, a);
    out.push(`  ${a.toString(16).padStart(9, "0")}  ${w.toString(16).padStart(8, "0")}  ${s ?? ".inst 0x" + w.toString(16)}`);
    if (s === "ret") break;
  }
  return out;
}

const names = fs.readFileSync("/sdcard/umameta/out/targets_slim_classes.txt", "utf8").trim().split("\n");
const dump = fs.readFileSync("/sdcard/Download/QQ/dump.cs", "utf8");
const lines = dump.split("\n");
// 建立类块索引
const idx = new Map();
for (let i = 0; i < lines.length; i++) {
  const m = lines[i].match(/^\s*(?:public|internal|private|protected)[\w\s]*?\b(?:class|struct|enum|interface)\s+([A-Za-z_][\w`]*)/);
  if (m && !idx.has(m[1])) idx.set(m[1], i);
}
let md = `# 附录 C：targets_slim 137 类的真实反汇编\n\n`;
md += `来源：\`dump.cs\` 的 RVA（vaddr）+ \`libil2cpp.so\`（sha256 \`e6ca38d1…\`），vaddr→file 按 PT_LOAD 换算（Δ=0x4000）。\n`;
md += `每个方法最多 12 条指令（遇 \`ret\` 提前结束）。\n\n---\n\n`;
let cnt = 0, methods = 0;
for (const full of names) {
  const short = full.split(".").pop();
  const at = idx.get(short);
  if (at === undefined) continue;
  // 取该类的块（到下一个顶层类型为止，粗略 4000 行）
  const blk = lines.slice(at, at + 6000);
  const ms = [];
  for (let i = 0; i < blk.length - 1 && ms.length < 5; i++) {
    const m = blk[i].match(/^\s*\/\/\s*RVA:\s*0x([0-9a-f]+)/);
    if (m) {
      const sig = (blk[i + 1] || "").trim();
      ms.push({ rva: parseInt(m[1], 16), sig });
    }
  }
  if (!ms.length) continue;
  md += `## ${full}\n\n`;
  for (const mm of ms) {
    md += `### \`${mm.sig.slice(0, 110)}\`\n\nRVA \`0x${mm.rva.toString(16)}\` → file \`0x${toFile(mm.rva).toString(16)}\`\n\n\`\`\`\n${dis(mm.rva, 12).join("\n")}\n\`\`\`\n\n`;
    methods++;
  }
  cnt++;
  if (cnt >= 40) break;      // 先做 40 个类，控制体积
}
fs.writeFileSync("/sdcard/umameta/out/appendix_c_disasm.md", md);
console.log("类", cnt, "方法", methods, "文件大小", (md.length / 1024).toFixed(0) + "KB");
