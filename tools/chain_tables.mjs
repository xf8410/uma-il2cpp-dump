import fs from "node:fs";
const b = fs.readFileSync("/sdcard/umameta/dump/data_seg_20261208.bin");
const N = b.length;
const POOL = 0xaa5000, POOLMAX = 16 * 1024 * 1024;   // 放宽：允许索引超出 7.17MB 的可打印区
const str = (idx) => { if (idx < 0 || idx >= POOLMAX) return null; const s = POOL + idx; if (s >= N) return null; const e = b.indexOf(0, s); if (e < 0 || e - s > 400) return null; for (let i = s; i < e; i++) { const c = b[i]; if (c < 0x20 || c >= 0x7f) return null; } return b.slice(s, e).toString("latin1"); };

function runs(stride, ok, min = 4) {
  const out = [];
  for (let o = 0; o + stride * min < N; o += 4) {
    let n = 0;
    while (o + (n + 1) * stride <= N && ok(o + n * stride)) n++;
    if (n >= min) { out.push({ o, n }); o += n * stride - 4; }
  }
  return out;
}
const mOk = (p) => (b.readUInt32LE(p + 24) >>> 24) === 0x06 && str(b.readUInt32LE(p)) !== null;
const fOk = (p) => (b.readUInt32LE(p + 8) >>> 24) === 0x04 && str(b.readUInt32LE(p)) !== null;
const pOk = (p) => (b.readUInt32LE(p + 4) >>> 24) === 0x08 && str(b.readUInt32LE(p)) !== null;
const tOk = (p) => {
  const tok = b.readUInt32LE(p + 84), ni = b.readUInt32LE(p), nsi = b.readUInt32LE(p + 4);
  if ((tok >>> 24) !== 0x02) return false;
  if (str(ni) === null) return false;
  if (nsi !== 0 && nsi !== 0xFFFFFFFF && str(nsi) === null) return false;
  return true;
};

for (const [name, stride, ok] of [["methods", 36, mOk], ["fields", 12, fOk], ["parameters", 12, pOk], ["typeDefinitions", 88, tOk]]) {
  const rs = runs(stride, ok, 4);
  const items = rs.map((r) => {
    const firstTok = b.readUInt32LE(r.o + (name === "methods" ? 24 : name === "fields" ? 8 : name === "parameters" ? 4 : 84));
    const lastTok = b.readUInt32LE(r.o + (r.n - 1) * stride + (name === "methods" ? 24 : name === "fields" ? 8 : name === "parameters" ? 4 : 84));
    return { ...r, firstTok, lastTok, idx: Math.min(firstTok & 0xFFFFFF, lastTok & 0xFFFFFF) };
  }).sort((a, c) => a.firstTok - c.firstTok);
  // 按 token 连续性合并
  const merged = [];
  for (const it of items) {
    const last = merged[merged.length - 1];
    if (last && ((last.lastTok & 0xFFFFFF) + 1 === (it.firstTok & 0xFFFFFF))) { last.n += it.n; last.lastTok = it.lastTok; last.segments = (last.segments || 1) + 1; }
    else merged.push({ ...it, segments: 1 });
  }
  merged.sort((a, c) => c.n - a.n);
  const total = items.reduce((s, x) => s + x.n, 0);
  console.log(`${name.padEnd(16)} 片段 ${rs.length}，条目合计 ${total}；按 token 合并后 ${merged.length} 组，最大 ${merged[0] ? merged[0].n : 0} 条（${merged[0] ? merged[0].segments : 0} 段拼接）`);
}
