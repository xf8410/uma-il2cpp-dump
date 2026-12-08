import fs from "node:fs";
const MEM = fs.readFileSync("/sdcard/umameta/dump/data_seg_20261208.bin");
const SO = fs.openSync("lib/arm64-v8a/libil2cpp.so", "r");
const FILE_BASE = 0xb384000;          // .data 映射起点对应的文件偏移
const PAGE = 4096, N = Math.floor(MEM.length / PAGE);
const disk = Buffer.alloc(PAGE);

const ent = (b, from, len) => {
  const c = new Float64Array(256);
  for (let i = 0; i < len; i++) c[b[from + i]]++;
  let e = 0; for (let i = 0; i < 256; i++) if (c[i]) { const p = c[i] / len; e -= p * Math.log2(p); } return e;
};
const pr = (b, from, len) => { let n = 0; for (let i = 0; i < len; i++) { const c = b[from + i]; if ((c >= 0x20 && c < 0x7f) || c === 0) n++; } return n / len; };

const picked = [];
for (let i = 0; i < N; i++) {
  fs.readSync(SO, disk, 0, PAGE, FILE_BASE + i * PAGE);
  const hm = ent(MEM, i * PAGE, PAGE), hf = ent(disk, 0, PAGE);
  const pm = pr(MEM, i * PAGE, PAGE), pf = pr(disk, 0, PAGE);
  if (pm > 0.85 && hf > 7.0 && pf < 0.6) picked.push(i);
}
console.log("候选页（内存明文 / 磁盘密文）:", picked.length, "共", N, "页");
console.log("前 8 个页号:", picked.slice(0, 8));

// 取第一个候选页，算 KS = C xor P，看结构
if (picked.length) {
  const pi = picked[0];
  fs.readSync(SO, disk, 0, PAGE, FILE_BASE + pi * PAGE);
  const ks = Buffer.alloc(PAGE);
  for (let i = 0; i < PAGE; i++) ks[i] = disk[i] ^ MEM[pi * PAGE + i];
  const uniq = new Set(ks).size;
  console.log(`\n页 ${pi}  (mem 偏移 0x${(pi * PAGE).toString(16)})`);
  console.log("  KS 唯一字节数:", uniq, "/256   (128 以下=简单结构；240以上=强加密)");
  console.log("  KS 前 32B:", ks.subarray(0, 32).toString("hex"));
  console.log("  C  前 32B:", disk.subarray(0, 32).toString("hex"));
  console.log("  P  前 32B:", MEM.subarray(pi * PAGE, pi * PAGE + 32).toString("hex"));
  // 检测周期：KS[i] == KS[i+p] 的比例
  for (const p of [4, 8, 16, 32, 64, 128, 256]) {
    let same = 0, tot = 0;
    for (let i = 0; i + p < PAGE; i++) { tot++; if (ks[i] === ks[i + p]) same++; }
    console.log(`  周期 ${p}: 相同率 ${(same / tot * 100).toFixed(1)}%`);
  }
  fs.writeFileSync("ks_page0.bin", ks);
}
