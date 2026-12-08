import fs from "node:fs";
const b = fs.readFileSync("/sdcard/umameta/dump/data_seg_20261208.bin");
const N = b.length;
const POOL = 0xaa5000, POOL_SIZE = 0x11d0000 - 0xaa5000;
const str = (idx) => { if (idx < 0 || idx >= POOL_SIZE) return null; const s = POOL + idx, e = b.indexOf(0, s); if (e < 0 || e - s > 400) return null; for (let i = s; i < e; i++) { const c = b[i]; if (c < 0x20 || c >= 0x7f) return null; } return b.slice(s, e).toString("latin1"); };

function extent(off, stride, ok, cap = 400000) {
  let n = 0;
  while (off + (n + 1) * stride <= N && n < cap) { if (!ok(off + n * stride, n)) break; n++; }
  return n;
}
// methods：36B，token@24 = 0x06
const mOk = (p) => {
  const ni = b.readUInt32LE(p), tok = b.readUInt32LE(p + 24);
  return (tok >>> 24) === 0x06 && str(ni) !== null && b.readInt32LE(p + 4) >= 0;
};
// fields：12B，token@8 = 0x04
const fOk = (p) => {
  const ni = b.readUInt32LE(p), tok = b.readUInt32LE(p + 8);
  return (tok >>> 24) === 0x04 && str(ni) !== null;
};
// parameters：12B，token@4 = 0x08
const pOk = (p) => {
  const ni = b.readUInt32LE(p), tok = b.readUInt32LE(p + 4);
  return (tok >>> 24) === 0x08 && str(ni) !== null;
};
// typeDefinitions：88B，token@84 = 0x02
const tOk = (p) => {
  const ni = b.readUInt32LE(p), nsi = b.readUInt32LE(p + 4), tok = b.readUInt32LE(p + 84);
  return (tok >>> 24) === 0x02 && str(ni) !== null && (nsi === 0 || str(nsi) !== null);
};
// images：40B，nameIndex→*.dll
const iOk = (p) => {
  const ni = b.readUInt32LE(p), tc = b.readInt32LE(p + 12);
  const s = str(ni);
  return s !== null && s.endsWith(".dll") && tc > 0 && tc < 200000;
};

const scan = (stride, ok, minRun = 64) => {
  const hits = [];
  for (let o = 0; o + stride * minRun < N; o += 4) {
    let n = 0;
    while (n < minRun) { if (!ok(o + n * stride)) break; n++; }
    if (n >= minRun) { const full = extent(o, stride, ok); hits.push({ o, n: full }); o += full * stride - 4; }
  }
  return hits;
};

const res = {};
for (const [name, stride, ok, min] of [["methods", 36, mOk, 64], ["fields", 12, fOk, 64], ["parameters", 12, pOk, 64], ["typeDefinitions", 88, tOk, 32], ["images", 40, iOk, 8]]) {
  const h = scan(stride, ok, min);
  res[name] = h;
  console.log(`${name.padEnd(16)} 命中 ${h.length} 段` + (h.length ? `，最大 @0x${h.sort((a,b)=>b.n-a.n)[0].o.toString(16)} 共 ${h.sort((a,b)=>b.n-a.n)[0].n} 条` : ""));
  h.slice(0, 3).forEach((x) => console.log(`    @0x${x.o.toString(16)}  ${x.n} 条`));
}
fs.writeFileSync("tables.json", JSON.stringify(res));
// 抽样
for (const [name, stride, ok] of [["methods", 36, mOk], ["typeDefinitions", 88, tOk], ["fields", 12, fOk], ["parameters", 12, pOk]]) {
  const h = (res[name] || []).sort((a, b) => b.n - a.n)[0];
  if (!h) continue;
  console.log(`\n== ${name} @0x${h.o.toString(16)} 前 3 条:`);
  for (let i = 0; i < 3; i++) {
    const p = h.o + i * stride;
    if (name === "methods") console.log(`   ${str(x => 0, 0)}`.length ? `   ${str(b.readUInt32LE(p))}  token=0x${b.readUInt32LE(p + 24).toString(16)}  paramCount=${b.readUInt16LE(p + 34)} declType=${b.readInt32LE(p + 4)}` : "");
    if (name === "typeDefinitions") console.log(`   ns=${str(b.readUInt32LE(p + 4))} name=${str(b.readUInt32LE(p))} token=0x${b.readUInt32LE(p + 84).toString(16)} mcount=${b.readUInt16LE(p + 64)} fcount=${b.readUInt16LE(p + 68)}`);
    if (name === "fields") console.log(`   ${str(b.readUInt32LE(p))}  token=0x${b.readUInt32LE(p + 8).toString(16)}`);
    if (name === "parameters") console.log(`   ${str(b.readUInt32LE(p))}  token=0x${b.readUInt32LE(p + 4).toString(16)}`);
  }
}
