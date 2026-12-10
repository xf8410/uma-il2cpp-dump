// 提取大厅材质贴图（.astc）+ 材质→网格映射
import fs from "node:fs";
import { decrypt } from "./scene_glb.mjs";
import { parseSFExt } from "./lobby_color.mjs";
import { parseUnityFS, extractNodes } from "./ufs.js";
import * as ttr from "./ttr3.js";
import { DB } from "/data/user/0/io.github.jackwener.dsh/files/home/uma_meta/sqlite_reader.mjs";

const CDN = "https://prd-storage-game-umamusume.akamaized.net/dl/resources/iOS/assetbundles";
const pid = (x) => (typeof x === "number" ? x : (x?.m_PathID ?? 0));
const fid = (x) => (typeof x === "number" ? 0 : (x?.m_FileID ?? 0));

const db = new DB(fs.readFileSync("/sdcard/umameta/meta_plain_release.db"));
const root = db.tableRoot("a");
const meta = new Map();
db.cells(root, v => {
  const n = v[1];
  if (typeof n === "string" && (/^3d\/env\/home\/home10001\//.test(n) || /materials\/mtl_env_home10001/.test(n))) meta.set(n, { d: v[2], h: v[6], e: v[11] });
});

const cache = new Map();
async function bundle(name) {
  if (cache.has(name)) return cache.get(name);
  const r = meta.get(name);
  if (!r) { cache.set(name, null); return null; }
  const resp = await fetch(`${CDN}/${r.h.slice(0, 2)}/${r.h}`, { headers: { "User-Agent": "UnityPlayer/2022.3.62f2" }, signal: AbortSignal.timeout(90000) });
  if (resp.status !== 200) { cache.set(name, null); return null; }
  const dec = decrypt(Buffer.from(await resp.arrayBuffer()), r.e);
  const nodes = extractNodes(parseUnityFS(dec));
  const cab = nodes[0].bytes;
  const sf = parseSFExt(cab);
  const v = { dec, nodes, cab, sf, stream: nodes.find(n => /\.resS$/.test(n.path)) };
  cache.set(name, v);
  return v;
}

export async function extractLobbyTextures(sceneName, outDir) {
  fs.mkdirSync(outDir, { recursive: true });
  const sc = await bundle(sceneName);
  const deps = (meta.get(sceneName).d || "").split(";").filter(Boolean);
  const cabToBundle = new Map();
  const matInfo = new Map();   // bundle#pathID -> {color, tex:{name,w,h,fmt,file}}
  const textures = new Map();  // texName -> {w,h,fmt,bytes}

  for (const dep of deps) {
    const b = await bundle(dep);
    if (!b) continue;
    cabToBundle.set(b.nodes[0].path.replace(/^.*\//, ""), dep);
    for (const o of b.sf.objs.filter(x => x.classID === 21)) {
      const m = ttr.read(new ttr.R(b.cab, b.sf.dataOffset + o.byteStart), o.tree);
      const cols = m.m_SavedProperties?.m_Colors || [];
      const c = (cols.find(x => x.first === "_Color") || cols.find(x => x.first === "_MulColor0") || {}).second || { r: 1, g: 1, b: 1, a: 1 };
      const mainTex = (m.m_SavedProperties?.m_TexEnvs || []).find(x => x.first === "_MainTex")?.second;
      let tex = null;
      const texPath = mainTex ? pid(mainTex.m_Texture) : 0;
      const texFile = mainTex ? fid(mainTex.m_Texture) : 0;
      let tb = b;
      if (texFile !== 0) {
        const cabName = (b.sf.externals[texFile - 1] || "").replace(/^.*\//, "");
        const depName = cabToBundle.get(cabName);
        if (depName) tb = await bundle(depName);
      }
      if (tb && texPath) {
        const to = tb.sf.objs.find(x => x.pathID === texPath && x.classID === 28);
        if (to) {
          const t = ttr.read(new ttr.R(tb.cab, tb.sf.dataOffset + to.byteStart), to.tree);
          let data = t["image data"];
          if (!Buffer.isBuffer(data) || data.length === 0) {
            const res = tb.nodes.find(n => /\.resS$/.test(n.path));
            if (res && t.m_StreamData?.size) data = res.bytes.subarray(t.m_StreamData.offset, t.m_StreamData.offset + t.m_StreamData.size);
          }
          if (Buffer.isBuffer(data) && data.length) {
            const key = t.m_Name;
            if (!textures.has(key)) {
              textures.set(key, { w: t.m_Width, h: t.m_Height, fmt: t.m_TextureFormat, bytes: data.length });
              fs.writeFileSync(`${outDir}/${key}.astc`, data);
              fs.writeFileSync(`${outDir}/${key}.json`, JSON.stringify({ w: t.m_Width, h: t.m_Height, fmt: t.m_TextureFormat, block: 6 }));
            }
            tex = { name: key, scale: mainTex.m_Scale, offset: mainTex.m_Offset };
          }
        }
      }
      matInfo.set(`${dep}#${o.pathID}`, { name: m.m_Name, color: c, tex });
    }
  }

  // 场景：renderer → material 名
  const rendererMat = {};
  for (const o of sc.sf.objs.filter(x => x.classID === 23)) {
    const r = ttr.read(new ttr.R(sc.cab, sc.sf.dataOffset + o.byteStart), o.tree);
    const go = pid(r.m_GameObject);
    const mpp = (r.m_Materials || [])[0];
    if (!mpp) continue;
    const f = fid(mpp), p2 = pid(mpp);
    const bname = f === 0 ? sceneName : cabToBundle.get((sc.sf.externals[f - 1] || "").replace(/^.*\//, ""));
    const info = matInfo.get(`${bname}#${p2}`);
    if (info) rendererMat[go] = info;
  }
  return { textures: [...textures.entries()].map(([k, v]) => ({ name: k, ...v })), rendererMat, matCount: matInfo.size };
}
