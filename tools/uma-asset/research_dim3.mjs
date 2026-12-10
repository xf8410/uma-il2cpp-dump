import fs from "node:fs";
import { decrypt, parseSF } from "./scene_glb.mjs";
import { parseUnityFS, extractNodes } from "./ufs.js";
import { parseSFExt } from "./lobby_color.mjs";
import * as ttr from "./ttr3.js";

const FMTZ = {0:4,1:2,2:1,3:1,6:1,7:1,8:2,9:2,10:4,11:4};
const rows = fs.readFileSync("/sdcard/umameta/out/manifest.jsonl", "utf8").trim().split("\n").map(JSON.parse);
const CDN = "https://prd-storage-game-umamusume.akamaized.net/dl/resources/iOS/assetbundles";
const targets = [
  "pfb_env_home10001_main000_000", "pfb_env_home10001_main011_000", "pfb_env_home10001_main009_000"
].map(nm => rows.find(x => x.n.endsWith("/" + nm)));

let meshes = 0, closureOk = 0, closureBad = 0, badExamples = [];
const dimByFmt = new Map();
for (const r of targets) {
  const raw = Buffer.from(await (await fetch(`${CDN}/${r.h.slice(0,2)}/${r.h}`, { headers: { "User-Agent": "UnityPlayer/2022.3.62f2" }, signal: AbortSignal.timeout(90000) })).arrayBuffer());
  const cab = extractNodes(parseUnityFS(decrypt(raw, r.e)))[0].bytes;
  const sf = parseSF(cab);
  for (const o of sf.objs.filter(x => x.classID === 43)) {
    const mesh = ttr.read(new ttr.R(cab, sf.dataOffset + o.byteStart), o.tree);
    const chans = mesh.m_VertexData?.m_Channels || [];
    meshes++;
    for (const c of chans) {
      const k = `${c.format}/${c.dimension}`;
      dimByFmt.set(k, (dimByFmt.get(k) || 0) + 1);
    }
    // offset 闭合：按 stream 分组、按 offset 排序， masked dim 算出的结束应等于下一通道 offset
    const byStream = new Map();
    chans.forEach((c, i) => { if (c.dimension !== 0) { if (!byStream.has(c.stream)) byStream.set(c.stream, []); byStream.get(c.stream).push({ ...c, i }); } });
    let meshOk = true;
    for (const [, list] of byStream) {
      list.sort((a, b) => a.offset - b.offset);
      for (let i = 0; i + 1 < list.length; i++) {
        const cur = list[i], nxt = list[i + 1];
        const end = cur.offset + (cur.dimension & 0xF) * (FMTZ[cur.format] ?? 4);
        if (end !== nxt.offset) { meshOk = false; if (badExamples.length < 4) badExamples.push(`${mesh.m_Name} ch${cur.i} end=${end} nextOff=${nxt.offset}`); break; }
      }
      if (!meshOk) break;
    }
    if (meshOk) closureOk++; else closureBad++;
  }
}
console.log(`网格 ${meshes}  offset闭合(用 &0xF) ${closureOk}  不闭合 ${closureBad}`);
if (badExamples.length) console.log("反例:", badExamples.join(" | "));
console.log("\nfmt/dimRaw 分布:", [...dimByFmt.entries()].sort((a,b)=>b[1]-a[1]).map(([k,v])=>k+"×"+v).join("  "));
// 对照：不用 mask 时的闭合数
