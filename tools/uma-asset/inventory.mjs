import fs from "node:fs";
import path from "node:path";
const root = "/sdcard/umameta/apkall/assets/bin/Data";
const files = fs.readdirSync(root);
const names = new Map();          // 名字 → 出现次数
let totalBytes = 0, ok = 0;
const prefixes = new Map();
for (const f of files) {
  const p = path.join(root, f);
  let b; try { b = fs.readFileSync(p); } catch { continue; }
  totalBytes += b.length;
  const s = b.toString("latin1");
  for (const m of s.matchAll(/[\x20-\x7e]{6,64}/g)) {
    const t = m[0];
    if (!/^[A-Za-z_][A-Za-z0-9_.\/\-]*$/.test(t)) continue;
    if (/^(http|\.\/|\.\.\/)/.test(t)) continue;
    names.set(t, (names.get(t) || 0) + 1);
  }
  ok++;
}
console.log(`扫描 ${ok} 个文件，共 ${(totalBytes / 1048576).toFixed(1)} MB`);
console.log(`唯一可读串：${names.size}`);

const byPrefix = new Map();
for (const [n, c] of names) {
  const p = n.split(/[_\-.]/)[0].slice(0, 6).toLowerCase();
  byPrefix.set(p, (byPrefix.get(p) || 0) + c);
}
const top = [...byPrefix.entries()].sort((a, b) => b[1] - a[1]).slice(0, 25);
console.log("\n按前缀聚合（前 25）:");
for (const [p, c] of top) console.log(`  ${p.padEnd(8)} ${c}`);

const pick = (re, n = 12) => [...names.keys()].filter(k => re.test(k)).slice(0, n);
console.log("\nutx_（UI 贴图）:", pick(/^utx_/).join(", "));
console.log("chr_（角色）:", pick(/^chr/i).join(", "));
console.log("bg_（背景）:", pick(/^bg/i).join(", "));
console.log("UI 动画相关:", pick(/Animation|Anim|Clip/i, 10).join(", "));
fs.writeFileSync("/sdcard/umameta/out/apk_asset_names.txt", [...names.keys()].sort().join("\n"));
console.log("\n全部名字已写: /sdcard/umameta/out/apk_asset_names.txt");
