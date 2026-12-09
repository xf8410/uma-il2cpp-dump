import fs from "node:fs";
import { DB } from "./sqlite_reader.mjs";

const BASE = [0x53, 0x2B, 0x46, 0x31, 0xE4, 0xA7, 0xB9, 0x47, 0x3E, 0x7C, 0xFB];

function makeKeys(e) {
  const kb = Buffer.alloc(8);
  let v = BigInt.asUintN(64, e);
  for (let i = 0; i < 8; i++) { kb[i] = Number(v & 0xFFn); v >>= 8n; }
  const ks = Buffer.alloc(88);
  for (let i = 0; i < 11; i++) for (let j = 0; j < 8; j++) ks[j + i * 8] = BASE[i] ^ kb[j];
  return ks;
}
function decrypt(data, e) {
  const ks = makeKeys(e);
  const out = Buffer.from(data);
  for (let i = 256; i < out.length; i++) out[i] ^= ks[i % 88];
  return out;
}

const db = new DB(fs.readFileSync("/sdcard/umameta/meta_plain_release.db"));
const root = db.tableRoot("a");
const rows = [];
db.cells(root, (v) => {
  const [, n, , , l, , h, m, k, , , e] = v;
  if (typeof h === "string" && e && typeof e === "bigint") rows.push({ n, h, l: Number(l), k, e });
});
console.log("条目", rows.length);
fs.writeFileSync("/sdcard/umameta/out/manifest.jsonl", rows.map(r => JSON.stringify({ ...r, e: r.e.toString() })).join("\n"));

const target = rows.find(r => r.h === "LYXY27XQMSFONUPABC6NH5X4PHBOLCQD");
console.log("测试条目:", target && target.n, "e =", target && target.e.toString());
const url = `https://prd-storage-app-umamusume.akamaized.net/dl/resources/iOS/assetbundles/${target.h.slice(0, 2)}/${target.h}`;
const r = await fetch(url, { headers: { "User-Agent": "UnityPlayer/2022.3.62f2" } });
const raw = Buffer.from(await r.arrayBuffer());
console.log("下载:", r.status, raw.length, "B");
const dec = decrypt(raw, target.e);
console.log("解密后头 16B:", dec.subarray(0, 16).toString("hex"), JSON.stringify(dec.subarray(8, 16).toString("latin1")));
console.log("magic 正确?", dec.subarray(0, 7).toString("latin1") === "UnityFS");
fs.writeFileSync("/sdcard/umameta/out/dec_test.bin", dec);
