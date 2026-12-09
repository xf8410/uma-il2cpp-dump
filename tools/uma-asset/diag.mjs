import fs from "node:fs";
import path from "node:path";
import { lz4BlockDecode } from "./lz4.js";

const root = "/sdcard/Download/umamusume/Android/assetbundles";
const files = [];
for (const d of fs.readdirSync(root).slice(0, 5)) {
  const p = path.join(root, d);
  let l = []; try { l = fs.readdirSync(p).slice(0, 8); } catch { continue; }
  for (const f of l) files.push(path.join(p, f));
}

function decodeTrace(blk, outSize) {
  const out = Buffer.alloc(outSize);
  let ip = 0, op = 0, steps = 0;
  while (ip < blk.length) {
    const tokStart = ip;
    const tok = blk[ip++];
    let lit = tok >> 4;
    if (lit === 15) { let x; do { x = blk[ip++]; lit += x; } while (x === 255); }
    if (op + lit > outSize) return { why: "lit-overflow", ip: tokStart, op, steps };
    blk.copy(out, op, ip, ip + lit); ip += lit; op += lit;
    if (ip >= blk.length) return { why: "end", ip, op, steps };
    const off = blk[ip] | (blk[ip + 1] << 8); ip += 2;
    let ml = tok & 15;
    if (ml === 15) { let x; do { x = blk[ip++]; ml += x; } while (x === 255); }
    ml += 4;
    if (off > op) return { why: "bad-offset", ip: tokStart, op, steps, off };
    for (let i = 0; i < ml; i++) out[op + i] = out[op - off + i];
    op += ml;
    if (op > outSize) return { why: "match-overflow", ip: tokStart, op, steps };
    steps++;
    if (steps > 2_000_000) return { why: "too-many", ip, op, steps };
  }
  return { why: "complete", ip, op, steps };
}

const rows = [];
for (const fp of files) {
  const b = fs.readFileSync(fp);
  let so = -1;
  for (let o = 20; o <= 96 && o + 8 <= b.length; o++) if (Number(b.readBigInt64BE(o)) === b.length) { so = o; break; }
  if (so < 0) continue;
  const compInfo = b.readUInt32BE(so + 8), uncompInfo = b.readUInt32BE(so + 12), flags = b.readUInt32BE(so + 16);
  const isA = (flags & 0x200) !== 0, hdr = so + 20;
  const infoStart = isA ? (hdr + 15) & ~15 : hdr;
  if ((flags & 0x3f) !== 2 && (flags & 0x3f) !== 3) continue;
  let info; try { info = lz4BlockDecode(b.subarray(infoStart, infoStart + compInfo), uncompInfo).out; } catch { continue; }
  let q = 16; const bc = info.readUInt32BE(q); q += 4;
  const blocks = [];
  for (let i = 0; i < bc; i++) { blocks.push({ u: info.readUInt32BE(q), c: info.readUInt32BE(q + 4), f: info.readUInt16BE(q + 8) }); q += 10; }
  let cur = isA ? (infoStart + compInfo + 15) & ~15 : infoStart + compInfo;
  const first = blocks[0];
  const blk = b.subarray(cur, cur + first.c);
  const r = decodeTrace(blk, first.u);
  rows.push({ name: path.basename(fp).slice(0, 10), len: b.length, blkLen: first.c, out: first.u, ...r });
}

console.log("文件\t压缩块长\t输出长\t失败原因\t失败时输入偏移\t已产出\t步数");
for (const r of rows) console.log(`${r.name}\t${r.blkLen}\t${r.out}\t${r.why}\t${r.ip}\t${r.op}\t${r.steps}`);
const bad = rows.filter(r => r.why === "bad-offset");
if (bad.length) {
  const ips = bad.map(r => r.ip).sort((a, b) => a - b);
  console.log(`\nbad-offset 的输入偏移范围: ${ips[0]} .. ${ips[ips.length - 1]}（中位数 ${ips[Math.floor(ips.length / 2)]}）`);
}
