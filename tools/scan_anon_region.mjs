import fs from "node:fs";
import http from "node:http";
const START = BigInt(process.argv[2]);
const SIZE = Number(process.argv[3]) << 20;   // MB
const OUT = process.argv[4];
const H = "127.0.0.1", P = 18765;
const get = (p, t = 120000) => new Promise((res) => {
  const q = http.get({ host: H, port: P, path: p, timeout: t }, (x) => { const c = []; x.on("data", (d) => c.push(d)); x.on("end", () => res(Buffer.concat(c))); });
  q.on("error", () => res(null)); q.on("timeout", () => { q.destroy(); res(null); });
});
const px = (t) => { const o = []; let p = 0;
  while (true) { const nl = t.indexOf("\n", p); if (nl < 0) break; const l = t.slice(p, nl); p = nl + 1;
    const i = l.indexOf(":  "); if (i < 0) continue; const j = l.indexOf("  |", i);
    const h = (j < 0 ? l.slice(i + 3) : l.slice(i + 3, j)).trim(); if (!h) continue;
    for (const x of h.split(/\s+/)) { const v = parseInt(x, 16); if (!Number.isNaN(v)) o.push(v); } }
  return Buffer.from(o); };

const BLK = 65536;
let carry = Buffer.alloc(0), carryOff = 0;
const stats = { printableMB: 0, totalMB: 0, gallop: 0, mscorlib: 0, tdefHits: [] };
const fd = OUT ? fs.openSync(OUT, "w") : null;
const t0 = Date.now();
for (let off = 0; off < SIZE; off += BLK) {
  const n = Math.min(BLK, SIZE - off);
  const txt = await get(`/il2cpp/read_mem?addr=0x${(START + BigInt(off)).toString(16)}&size=${n}`);
  let buf = Buffer.alloc(0);
  const ts = txt ? txt.toString("latin1") : "";
  if (ts && !ts.startsWith('{"error"')) {
    buf = px(ts);
    if (buf.length > n) buf = Buffer.from(buf.subarray(0, n));
    else if (buf.length < n) buf = Buffer.concat([buf, Buffer.alloc(n - buf.length)]);
  }
  if (fd) fs.writeSync(fd, buf, 0, buf.length, off);
  const chunk = Buffer.concat([carry, buf]);
  let pr = 0;
  for (const c of buf) if ((c >= 0x20 && c < 0x7f) || c === 0) pr++;
  stats.printableMB += pr / 1048576;
  stats.totalMB += buf.length / 1048576;
  stats.gallop += (buf.toString("latin1").match(/Gallop/g) || []).length;
  stats.mscorlib += (buf.toString("latin1").match(/mscorlib/g) || []).length;
  // 粗扫 typeDefinitions：88B 周期里 +84 的 token 高字节 == 0x02
  for (let i = 0; i + 88 * 8 <= chunk.length; i += 4) {
    let ok = 0;
    for (let r = 0; r < 8; r++) {
      const p = i + r * 88;
      if ((chunk.readUInt32LE(p + 84) >>> 24) === 0x02) ok++; else break;
    }
    if (ok === 8) { stats.tdefHits.push(carryOff - carry.length + i); if (stats.tdefHits.length > 5) break; }
  }
  carry = chunk.subarray(chunk.length - 176);
  carryOff = off + n;
  if (off % (32 << 20) < BLK) console.log(`  ..${(off / 1048576).toFixed(0)}/${SIZE}MB ${((Date.now() - t0) / 1000).toFixed(0)}s gallop=${stats.gallop}`);
}
if (fd) fs.closeSync(fd);
console.log(`段 0x${START.toString(16)} ${SIZE}MB 可打印率 ${(stats.printableMB / stats.totalMB * 100).toFixed(1)}%  Gallop=${stats.gallop} mscorlib=${stats.mscorlib}`);
console.log("typeDefinitions(粗判据) 命中:", stats.tdefHits.length, stats.tdefHits.slice(0, 5).map((o) => "0x" + o.toString(16)));
