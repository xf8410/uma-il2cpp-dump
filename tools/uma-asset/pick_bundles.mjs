import fs from "node:fs";
import { DB } from "./sqlite_reader.mjs";
const db = new DB(fs.readFileSync("/sdcard/umameta/meta_plain_release.db"));
const root = db.tableRoot("a");
const rows = [];
db.cells(root, (v) => {
  const [, n, , , l, , h, m, k, , , e] = v;
  if (typeof h !== "string" || !e) return;
  rows.push({ n, h, l, k, e, m });
});
fs.writeFileSync("/sdcard/umameta/out/manifest_all.jsonl", rows.map(r => JSON.stringify(r)).join("\n"));
const small = rows.filter(r => r.l > 10000 && r.l < 400000 && r.k === 0).slice(0, 5);
const chara3d = rows.filter(r => /3d\/(chara|live)/i.test(r.n)).sort((a, b) => b.l - a.l).slice(0, 8);
console.log("总条目", rows.length);
console.log("\n小样本（用于验证解密）:");
small.forEach(r => console.log(`  ${r.h}  ${(r.l / 1024).toFixed(0)}KB  e=${r.e}  ${r.n}`));
console.log("\n3D 相关（按大小）:");
chara3d.forEach(r => console.log(`  ${(r.l / 1048576).toFixed(2)}MB  ${r.h}  e=${r.e}  ${r.n}`));
