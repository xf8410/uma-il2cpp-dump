// 大厅上色：解析 MeshRenderer→Material（跨 bundle），取 _Color 写进 GLB 材质
import fs from "node:fs";
import { decrypt, parseSF as parseSFBase, writeGlb } from "./scene_glb.mjs";
import { parseTypeTreeBlob } from "./typetree.js";
import * as ttr from "./ttr3.js";

const MANIFEST = "/sdcard/umameta/out/manifest.jsonl";
const CDN = "https://prd-storage-game-umamusume.akamaized.net/dl/resources/iOS/assetbundles";
const rows = fs.readFileSync(MANIFEST, "utf8").trim().split("\n").map(JSON.parse);
const byName = new Map(rows.map(r => [r.n, r]));

export function parseSFExt(buf) {
  // 复用基础解析，再补 externals（assetPath cstr + guid16 + type i32）
  let p = 48; const e1 = buf.indexOf(0, p); p = e1 + 1; p += 4;
  const ett = buf.readUInt8(p) !== 0; p += 1;
  const tc = buf.readInt32LE(p); p += 4;
  const trees = [];
  for (let i = 0; i < tc; i++) {
    const cid = buf.readInt32LE(p); p += 4; p += 1 + 2; if (cid === 114) p += 16; p += 16;
    let tree = null;
    if (ett) { const r = parseTypeTreeBlob(buf, p); tree = r.tree; p = r.end; const dc = buf.readInt32LE(p); p += 4 + dc * 4; }
    trees.push({ cid, tree });
  }
  const oc = buf.readInt32LE(p); p += 4;
  const objs = [];
  for (let i = 0; i < oc; i++) {
    p = (p + 3) & ~3;
    const pathID = Number(buf.readBigInt64LE(p));
    const byteStart = Number(buf.readBigInt64LE(p + 8));
    const byteSize = buf.readUInt32LE(p + 16);
    const typeID = buf.readUInt32LE(p + 20);
    p += 24;
    objs.push({ pathID, byteStart, byteSize, typeID, classID: trees[typeID].cid, tree: trees[typeID].tree });
  }
  p = (p + 3) & ~3;
  const scriptCount = buf.readInt32LE(p); p += 4;
  for (let i = 0; i < scriptCount; i++) { p += 4; p = (p + 3) & ~3; p += 8; }
  const extCount = buf.readInt32LE(p); p += 4;
  const externals = [];
  for (let i = 0; i < extCount; i++) {
    // FileIdentifier: tempEmpty cstring | guid16 | type i32 | path cstring
    let e = buf.indexOf(0, p); p = e + 1;
    p += 16 + 4;
    e = buf.indexOf(0, p); const path = buf.toString("utf8", p, e); p = e + 1;
    externals.push(path);
  }
  return { dataOffset: Number(buf.readBigUInt64BE(32)), objs, externals };
}

async function fetchByName(name) {
  const r = byName.get(name);
  if (!r) return null;
  const resp = await fetch(`${CDN}/${r.h.slice(0, 2)}/${r.h}`, { headers: { "User-Agent": "UnityPlayer/2022.3.62f2" }, signal: AbortSignal.timeout(90000) });
  if (resp.status !== 200) return null;
  const buf = Buffer.from(await resp.arrayBuffer());
  return decrypt(buf, r.e);
}

export async function colorScene(sceneName, outPath) {
  const dec = await fetchByName(sceneName);
  if (!dec) throw new Error("scene not found");
  const { parseUnityFS, extractNodes } = await import("./ufs.js");
  const nodes = extractNodes(parseUnityFS(dec));
  const cab = nodes[0].bytes;
  const sf = parseSFExt(cab);
  const read = (o) => ttr.read(new ttr.R(cab, sf.dataOffset + o.byteStart), o.tree);

  // 载入外部依赖里的 Material
  const depCache = new Map();
  async function loadDep(fileID) {
    if (fileID === 0) return { objs: sf.objs, cab, read };
    const path = sf.externals[fileID - 1];
    if (!path) return null;
    const key = path;
    if (depCache.has(key)) return depCache.get(key);
    // externals 的 path 形如 "archive:/CAB-xxx/CAB-xxx"，需要按 CAB 名找回资源名
    const m = /archive:\/(.+)$/.exec(path);
    const cabName = m ? m[1] : path;
    // 在清单里找包含该 CAB 名的依赖：用场景 d 列不可得时，退化到 sourceresources 同名匹配
    let dep = null;
    for (const r of rows) {
      if (!/materials\/mtl_/.test(r.n)) continue;
      const base = r.n.split("/").pop();
      if (r.n.toLowerCase().includes(base.toLowerCase())) { /* noop */ }
    }
    depCache.set(key, null);
    return null;
  }

  // 先按材质名（来自清单 d 列）直接取，再按 index 顺序套到 renderer
  return { sf, cab, read, externals: sf.externals };
}
