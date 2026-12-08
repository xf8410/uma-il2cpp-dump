import fs from "node:fs";
import http from "node:http";
const H = "127.0.0.1", P = 18765;
const get = (p, t = 300000) => new Promise((res) => {
  const q = http.get({ host: H, port: P, path: p, timeout: t }, (x) => { const c = []; x.on("data", (d) => c.push(d)); x.on("end", () => res(Buffer.concat(c))); });
  q.on("error", () => res(null)); q.on("timeout", () => { q.destroy(); res(null); });
});
const px = (t) => { const o = []; let p = 0;
  while (true) { const nl = t.indexOf("\n", p); if (nl < 0) break; const l = t.slice(p, nl); p = nl + 1;
    const i = l.indexOf(":  "); if (i < 0) continue; const j = l.indexOf("  |", i);
    const h = (j < 0 ? l.slice(i + 3) : l.slice(i + 3, j)).trim(); if (!h) continue;
    for (const x of h.split(/\s+/)) { const v = parseInt(x, 16); if (!Number.isNaN(v)) o.push(v); } }
  return Buffer.from(o); };

const SO = fs.readFileSync("lib/arm64-v8a/libil2cpp.so");
const segs = JSON.parse(fs.readFileSync("so_segs.json", "utf8"));
const table = [];
for (const s of segs) {
  const txt = await get(`/il2cpp/read_mem?addr=0x${BigInt(s.a).toString(16)}&size=256`);
  if (!txt) continue;
  const head = px(txt.toString("latin1")).subarray(0, 64);
  if (head.length < 64) continue;
  const off = SO.indexOf(head);
  table.push({ mem: s.a, size: s.e - s.a, file_off: off });
}
table.sort((a, b) => b.size - a.size);
console.log("映射段 → 文件偏移:");
for (const t of table) {
  console.log(`  0x${t.mem.toString(16)}  ${(t.size / 1048576).toFixed(2)}MB  → file 0x${t.file_off.toString(16)}  ${t.file_off < 0 ? "(未匹配)" : ""}`);
}
fs.writeFileSync("seg_map.json", JSON.stringify(table));
