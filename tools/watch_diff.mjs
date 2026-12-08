import http from "node:http";
import crypto from "node:crypto";
const H = "127.0.0.1", P = 18765;
const get = (path, t = 600000) => new Promise((res) => {
  const q = http.get({ host: H, port: P, path, timeout: t }, (x) => { const c = []; x.on("data", (d) => c.push(d)); x.on("end", () => res(Buffer.concat(c))); });
  q.on("error", () => res(null)); q.on("timeout", () => { q.destroy(); res(null); });
});
const px = (t) => { const o = []; let p = 0;
  while (true) { const nl = t.indexOf("\n", p); if (nl < 0) break; const l = t.slice(p, nl); p = nl + 1;
    const i = l.indexOf(":  "); if (i < 0) continue; const j = l.indexOf("  |", i);
    const h = (j < 0 ? l.slice(i + 3) : l.slice(i + 3, j)).trim(); if (!h) continue;
    for (const x of h.split(/\s+/)) { const v = parseInt(x, 16); if (!Number.isNaN(v)) o.push(v); } }
  return Buffer.from(o); };

// 定位 .data 段（用 meta_hint 的字符串指针所在段）
const hint = JSON.parse((await get("/debug/meta_hint?name=WorkSingleModeCharaData")).toString());
const np = BigInt(hint.name_ptr);
const maps = JSON.parse((await get("/debug/maps_list")).toString());
const rows = maps.maps.map((s) => { const c = s.split(" "); const [a, b] = c[0].split("-"); return { a: BigInt("0x" + a), e: BigInt("0x" + b), path: c.slice(1).join(" ") }; });
const seg = rows.find((r) => np >= r.a && np < r.e);
console.log("字符串指针", "0x" + np.toString(16), "→ 段 0x" + seg.a.toString(16) + "-0x" + seg.e.toString(16), "size", Number(seg.e - seg.a));
const START = seg.a, SIZE = Number(seg.e - seg.a), BLK = 65536;

async function hashBlocks(label) {
  const out = new Map();
  for (let off = 0; off < SIZE; off += BLK) {
    const txt = await get(`/il2cpp/read_mem?addr=0x${(START + BigInt(off)).toString(16)}&size=${Math.min(BLK, SIZE - off)}`);
    if (!txt) continue;
    const buf = px(txt.toString("latin1"));
    out.set(off, crypto.createHash("blake2b512").update(buf).digest().subarray(0, 8).toString("hex"));
  }
  console.log(`${label}: 已哈希 ${out.size} 块`);
  return out;
}

const base = await hashBlocks("baseline");
console.log("触发全量枚举…");
const t0 = Date.now();
await get("/il2cpp/dump_all_methods?letter=ALL");
console.log("枚举完成", ((Date.now() - t0) / 1000).toFixed(1) + "s");
await new Promise((r) => setTimeout(r, 1500));
const after = await hashBlocks("after");

let changed = [];
for (const [off, h] of after) if (base.get(off) !== h) changed.push(off);
console.log(`\n变化块: ${changed.length}/${after.size}`);
const spans = [];
for (const off of changed.sort((a, b) => a - b)) {
  const last = spans[spans.length - 1];
  if (last && off - last.end <= BLK) last.end = off; else spans.push({ start: off, end: off });
}
spans.slice(0, 30).forEach((s) => console.log(`   0x${s.start.toString(16)} .. 0x${(s.end + BLK).toString(16)}  ${(((s.end - s.start) / BLK + 1) * BLK / 1048576).toFixed(2)}MB`));
require("fs").writeFileSync("/sdcard/umameta/out/watch_diff_result.json", JSON.stringify({ seg: "0x" + START.toString(16), size: SIZE, blocks: after.size, changed: changed.length, spans }, null, 1));
