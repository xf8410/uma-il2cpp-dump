// 多 bundle 合并导出：身体 + 头部（脸/眉/眼/头发）
import fs from "node:fs";
import { parseUnityFS, extractNodes } from "./ufs.js";
import { parseTypeTreeBlob } from "./typetree.js";
import * as ttr from "./ttr3.js";

const FMT = { 0: ["float", 4], 1: ["half", 2], 2: ["unorm8", 1], 3: ["snorm8", 1], 4: ["unorm16", 2], 5: ["snorm16", 2], 6: ["uint8", 1], 7: ["int8", 1], 8: ["uint16", 2], 9: ["int16", 2], 10: ["uint32", 4], 11: ["int32", 4] };
const BASE = [0x53, 0x2B, 0x46, 0x31, 0xE4, 0xA7, 0xB9, 0x47, 0x3E, 0x7C, 0xFB];

export function decrypt(data, e) {
  const kb = Buffer.alloc(8); let v = BigInt.asUintN(64, BigInt(e));
  for (let i = 0; i < 8; i++) { kb[i] = Number(v & 0xFFn); v >>= 8n; }
  const ks = Buffer.alloc(88);
  for (let i = 0; i < 11; i++) for (let j = 0; j < 8; j++) ks[j + i * 8] = BASE[i] ^ kb[j];
  const out = Buffer.from(data);
  for (let i = 256; i < out.length; i++) out[i] ^= ks[i % 88];
  return out;
}

function parseSF(buf) {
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
  return { dataOffset: Number(buf.readBigUInt64BE(32)), objs };
}
const readObj = (buf, sf, o) => ttr.read(new ttr.R(buf, sf.dataOffset + o.byteStart), o.tree);
const pidOf = (p) => (typeof p === "number" ? p : (p?.m_PathID ?? p?.pathID ?? 0));

function meshData(mesh) {
  const vd = mesh.m_VertexData, count = vd.m_VertexCount, chans = vd.m_Channels, data = vd.m_DataSize;
  const strides = {};
  for (const c of chans) strides[c.stream] = Math.max(strides[c.stream] || 0, c.offset + c.dimension * (FMT[c.format] || FMT[0])[1]);
  const base = {}; let acc = 0;
  for (let s = 0; s < Math.max(...Object.keys(strides).map(Number)) + 1; s++) { base[s] = acc; acc += (strides[s] || 0) * count; }
  const readChan = (ch) => {
    const [t, sz] = FMT[ch.format] || FMT[0];
    const b0 = base[ch.stream] + ch.offset, out = new Float32Array(count * ch.dimension);
    for (let i = 0; i < count; i++) for (let d = 0; d < ch.dimension; d++) {
      const p = b0 + i * strides[ch.stream] + d * sz;
      let v;
      if (t === "float") v = data.readFloatLE(p);
      else if (t === "unorm8") v = data.readUInt8(p) / 255;
      else if (t === "snorm8") v = Math.max(data.readInt8(p) / 127, -1);
      else if (t === "unorm16") v = data.readUInt16LE(p) / 65535;
      else if (t === "snorm16") v = Math.max(data.readInt16LE(p) / 32767, -1);
      else if (t === "uint16") v = data.readUInt16LE(p);
      else v = data.readUInt8(p);
      out[i * ch.dimension + d] = v;
    }
    return out;
  };
  const pos = readChan(chans[0]);
  const nrm = chans.length > 1 ? readChan(chans[1]) : null;
  const uv0 = chans.length > 4 ? readChan(chans[4]) : null;
  const w = chans.length > 12 ? readChan(chans[12]) : null;
  const j = chans.length > 13 ? readChan(chans[13]) : null;
  const subs = mesh.m_SubMeshes;
  const sub = subs[1] || subs[0];
  const ib = Buffer.isBuffer(mesh.m_IndexBuffer) ? mesh.m_IndexBuffer : Buffer.from(Array.isArray(mesh.m_IndexBuffer) ? mesh.m_IndexBuffer : mesh.m_IndexBuffer?.data || []);
  const idx = new Uint16Array(sub.indexCount);
  for (let i = 0; i < sub.indexCount; i++) idx[i] = ib.readUInt16LE(sub.firstByte + i * 2);
  return { count, pos, nrm, uv0, w, j, idx };
}

export function exportMulti(bundles, outPath) {
  const parts = [];          // { meshName, meshData, bones:[pid], bindpose }
  const xforms = new Map();  // pid → {pos,rot,scale,father}
  const names = new Map();   // pid → name

  for (const { buf } of bundles) {
    const cab = extractNodes(parseUnityFS(buf))[0].bytes;
    const sf = parseSF(cab);
    for (const o of sf.objs) {
      if (o.classID === 1) names.set(o.pathID, readObj(cab, sf, o).m_Name);
      if (o.classID === 4 || o.classID === 224) {
        const t = readObj(cab, sf, o);
        xforms.set(o.pathID, { pos: t.m_LocalPosition, rot: t.m_LocalRotation, sca: t.m_LocalScale, father: pidOf(t.m_Father), go: pidOf(t.m_GameObject) });
      }
    }
    const meshes = sf.objs.filter(o => o.classID === 43);
    for (const so of sf.objs.filter(o => o.classID === 137)) {
      const smr = readObj(cab, sf, so);
      const mp = sf.objs.find(o => o.pathID === pidOf(smr.m_Mesh));
      if (!mp) continue;
      const mesh = readObj(cab, sf, mp);
      const md = meshData(mesh);
      const bones = (smr.m_Bones || []).map(pidOf);
      // bindpose 对齐到 bones 数量
      const bp = (mesh.m_BindPose || []).slice(0, bones.length);
      parts.push({ name: mesh.m_Name, md, bones, bp, go: pidOf(smr.m_GameObject) });
    }
  }

  // 节点：所有骨骼 + 网格节点
  const nodes = [], nodeOfPid = new Map();
  const allPids = new Set();
  for (const p of parts) for (const b of p.bones) allPids.add(b);
  for (const pid of allPids) {
    const x = xforms.get(pid);
    const n = { name: names.get(x?.go) || ("bone_" + (pid < 0 ? "n" + (-pid) : pid)) };
    if (x?.pos) n.translation = [x.pos.x, x.pos.y, x.pos.z];
    if (x?.rot) n.rotation = [x.rot.x, x.rot.y, x.rot.z, x.rot.w];
    if (x?.sca) n.scale = [x.sca.x, x.sca.y, x.sca.z];
    nodeOfPid.set(pid, nodes.length);
    nodes.push(n);
  }
  for (const pid of allPids) {
    const x = xforms.get(pid);
    if (!x) continue;
    if (x.father && nodeOfPid.has(x.father)) {
      const par = nodes[nodeOfPid.get(x.father)];
      (par.children ||= []).push(nodeOfPid.get(pid));
    }
  }

  const buffers = [], views = [], accessors = [];
  let off = 0;
  const pushAcc = (arr, compType, type, target) => {
    const bytes = Buffer.from(arr.buffer, arr.byteOffset, arr.byteLength);
    const pad = (4 - (bytes.length % 4)) % 4;
    views.push({ buffer: 0, byteOffset: off, byteLength: bytes.length, target });
    off += bytes.length + pad;
    buffers.push(Buffer.concat([bytes, Buffer.alloc(pad)]));
    let min, max;
    if (type === "VEC3" && compType === 5126) {
      const n = arr.length / 3; min = [Infinity, Infinity, Infinity]; max = [-Infinity, -Infinity, -Infinity];
      for (let i = 0; i < n; i++) for (let d = 0; d < 3; d++) { const v = arr[i * 3 + d]; if (v < min[d]) min[d] = v; if (v > max[d]) max[d] = v; }
    }
    const a = { bufferView: views.length - 1, componentType: compType, count: arr.length / ({ SCALAR: 1, VEC2: 2, VEC3: 3, VEC4: 4, MAT4: 16 }[type]), type };
    if (min) { a.min = min; a.max = max; }
    accessors.push(a);
    return accessors.length - 1;
  };

  const meshesG = [], skinsG = [], meshNodes = [];
  for (const p of parts) {
    const md = p.md;
    const prim = { attributes: {}, indices: pushAcc(md.idx, 5123, "SCALAR", 34963), mode: 4 };
    prim.attributes.POSITION = pushAcc(md.pos, 5126, "VEC3", 34962);
    if (md.nrm) prim.attributes.NORMAL = pushAcc(md.nrm, 5126, "VEC3", 34962);
    if (md.uv0) prim.attributes.TEXCOORD_0 = pushAcc(md.uv0, 5126, "VEC2", 34962);
    if (md.w && md.j) {
      const jj = new Uint16Array(md.count * 4), ww = new Float32Array(md.count * 4);
      for (let i = 0; i < md.count * 4; i++) { jj[i] = Math.round(md.j[i]); ww[i] = md.w[i]; }
      prim.attributes.JOINTS_0 = pushAcc(jj, 5123, "VEC4", 34962);
      prim.attributes.WEIGHTS_0 = pushAcc(ww, 5126, "VEC4", 34962);
    }
    meshesG.push({ name: p.name, primitives: [prim] });

    const ibm = new Float32Array(p.bones.length * 16);
    for (let i = 0; i < p.bones.length; i++) {
      const e = p.bp[i];
      let m = Buffer.alloc(64);
      if (e?.data) m = e.data;
      else if (Array.isArray(e)) { for (let k = 0; k < 16; k++) m.writeFloatLE(e[k], k * 4); }
      for (let r = 0; r < 4; r++) for (let c = 0; c < 4; c++) ibm[i * 16 + c * 4 + r] = m.readFloatLE((r * 4 + c) * 4);
    }
    const joints = p.bones.map(b => nodeOfPid.get(b));
    skinsG.push({ inverseBindMatrices: pushAcc(ibm, 5126, "MAT4"), joints });
    meshNodes.push(nodes.length);
    nodes.push({ name: p.name, mesh: meshesG.length - 1, skin: skinsG.length - 1 });
  }

  const gltf = {
    asset: { version: "2.0", generator: "uma-asset/glb_multi" },
    scene: 0, scenes: [{ nodes: meshNodes }], nodes, meshes: meshesG, skins: skinsG,
    accessors, bufferViews: views, buffers: [{ byteLength: off }],
  };
  const bin = Buffer.concat(buffers);
  let json = Buffer.from(JSON.stringify(gltf), "utf8");
  json = Buffer.concat([json, Buffer.alloc((4 - (json.length % 4)) % 4, 0x20)]);
  const total = 12 + 8 + json.length + 8 + bin.length;
  const head = Buffer.alloc(12); head.writeUInt32LE(0x46546C67, 0); head.writeUInt32LE(2, 4); head.writeUInt32LE(total, 8);
  const jh = Buffer.alloc(8); jh.writeUInt32LE(json.length, 0); jh.writeUInt32LE(0x4E4F534A, 4);
  const bh = Buffer.alloc(8); bh.writeUInt32LE(bin.length, 0); bh.writeUInt32LE(0x004E4942, 4);
  fs.writeFileSync(outPath, Buffer.concat([head, jh, json, bh, bin]));
  return {
    parts: parts.map(p => ({ name: p.name, verts: p.md.count, tris: p.md.idx.length / 3, bones: p.bones.length })),
    totalVerts: parts.reduce((s, p) => s + p.md.count, 0),
    totalTris: parts.reduce((s, p) => s + p.md.idx.length / 3, 0),
    bones: allPids.size, bytes: total,
  };
}
