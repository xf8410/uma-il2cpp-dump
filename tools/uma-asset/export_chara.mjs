import fs from "node:fs";
import { parseUnityFS, extractNodes } from "./ufs.js";
import { parseSF, CLASS_NAMES } from "./sf2.mjs";

const BASE = [0x53, 0x2B, 0x46, 0x31, 0xE4, 0xA7, 0xB9, 0x47, 0x3E, 0x7C, 0xFB];
function makeKeys(e) {
  const kb = Buffer.alloc(8); let v = BigInt.asUintN(64, BigInt(e));
  for (let i = 0; i < 8; i++) { kb[i] = Number(v & 0xFFn); v >>= 8n; }
  const ks = Buffer.alloc(88);
  for (let i = 0; i < 11; i++) for (let j = 0; j < 8; j++) ks[j + i * 8] = BASE[i] ^ kb[j];
  return ks;
}
function decrypt(data, e) {
  const ks = makeKeys(e); const out = Buffer.from(data);
  for (let i = 256; i < out.length; i++) out[i] ^= ks[i % 88];
  return out;
}

const rows = fs.readFileSync("/sdcard/umameta/out/manifest.jsonl", "utf8").trim().split("\n").map(JSON.parse);
const want = process.argv[2] || "3d/chara/body/bdy1001_00";
const targets = rows.filter(r => r.n.startsWith(want)).sort((a, b) => b.l - a.l);
console.log(`目标 ${targets.length} 个包，合计 ${(targets.reduce((s, r) => s + r.l, 0) / 1048576).toFixed(2)} MB\n`);

fs.mkdirSync("/sdcard/umameta/chara", { recursive: true });
const summary = [];
for (const r of targets) {
  const url = `https://prd-storage-game-umamusume.akamaized.net/dl/resources/iOS/assetbundles/${r.h.slice(0, 2)}/${r.h}`;
  let raw;
  try {
    const resp = await fetch(url, { headers: { "User-Agent": "UnityPlayer/2022.3.62f2" }, signal: AbortSignal.timeout(60000) });
    if (resp.status !== 200) { console.log(`✗ ${resp.status} ${r.n}`); continue; }
    raw = Buffer.from(await resp.arrayBuffer());
  } catch (e) { console.log("✗ 下载失败", r.n, e.message); continue; }
  const dec = decrypt(raw, r.e);
  if (dec.toString("latin1", 0, 7) !== "UnityFS") { console.log("✗ 解密后不是 UnityFS:", r.n); continue; }
  const u = parseUnityFS(dec);
  const nodes = extractNodes(u);
  let classes = {}; let objs = 0; let sfInfo = null;
  for (const nd of nodes) {
    try {
      const sf = parseSF(nd.data);
      sfInfo = { version: sf.version, unity: sf.unityVersion, objects: sf.objects.length };
      objs += sf.objects.length;
      for (const o of sf.objects) classes[o.classID] = (classes[o.classID] || 0) + 1;
    } catch (e) { }
  }
  const cls = Object.entries(classes).map(([k, v]) => (CLASS_NAMES[k] || ("class" + k)) + "×" + v).join(", ");
  console.log(`✓ ${(raw.length / 1024).toFixed(0).padStart(5)}KB  ${r.n.replace(want + "/", "")}  → 对象 ${objs}  [${cls}]`);
  summary.push({ n: r.n, h: r.h, size: raw.length, nodes: nodes.length, objs, classes });
  fs.writeFileSync(`/sdcard/umameta/chara/${r.h}.bundle`, dec);
}
fs.writeFileSync(`/sdcard/umameta/chara/_summary.json`, JSON.stringify(summary, null, 1));
console.log("\n完成，已存 /sdcard/umameta/chara/");
