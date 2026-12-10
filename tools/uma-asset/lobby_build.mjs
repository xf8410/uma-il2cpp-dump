// 大厅整体装配：home10001 全部区块 + 角色，合并成一个 GLB
import fs from "node:fs";
import { decrypt, extractScene, meshToWorld, writeGlb } from "./scene_glb.mjs";

const MANIFEST = "/sdcard/umameta/out/manifest.jsonl";
const CDN = "https://prd-storage-game-umamusume.akamaized.net/dl/resources/iOS/assetbundles";
const rows = fs.readFileSync(MANIFEST, "utf8").trim().split("\n").map(JSON.parse);

async function fetchBundle(r) {
  const url = `${CDN}/${r.h.slice(0, 2)}/${r.h}`;
  const resp = await fetch(url, { headers: { "User-Agent": "UnityPlayer/2022.3.62f2" }, signal: AbortSignal.timeout(120000) });
  if (resp.status !== 200) throw new Error("HTTP " + resp.status);
  const raw = Buffer.from(await resp.arrayBuffer());
  if (raw.length !== r.l) throw new Error(`长度 ${raw.length} != ${r.l}`);
  return decrypt(raw, r.e);
}

export async function buildLobby(preds, outPath, opts = {}) {
  const parts = [];
  const report = [];
  for (const pred of preds) {
    const list = rows.filter(r => pred.re.test(r.n));
    for (const r of list) {
      let dec;
      try { dec = await fetchBundle(r); } catch (e) { report.push({ n: r.n, err: e.message }); continue; }
      if (dec.toString("latin1", 0, 7) !== "UnityFS") { report.push({ n: r.n, err: "not UnityFS" }); continue; }
      let sc;
      try { sc = extractScene(dec); } catch (e) { report.push({ n: r.n, err: e.message }); continue; }
      let ok = 0, skip = 0;
      for (const p of sc.parts) {
        try { parts.push({ ...meshToWorld(p.mesh, p.world, sc.stream), name: r.n.split("/").pop() + ":" + p.name }); ok++; }
        catch (e) { skip++; }
      }
      report.push({ n: r.n, parts: this === undefined ? ok : ok, skip });
    }
  }
  const glb = writeGlb(parts, outPath);
  let v = 0, t = 0;
  for (const p of parts) { v += p.n; t += p.idx.length / 3; }
  return { meshes: parts.length, verts: v, tris: t, glb, report };
}
