// 从 pfb bundle 组装 GLB：Mesh + SkinnedMeshRenderer + 骨骼层级
import fs from "node:fs";
import { parseUnityFS, extractNodes } from "./ufs.js";
import { parseTypeTreeBlob } from "./typetree.js";
import * as ttr from "./ttr3.js";

const FMT = { 0: ["float", 4], 1: ["half", 2], 2: ["unorm8", 1], 3: ["snorm8", 1], 4: ["unorm16", 2], 5: ["snorm16", 2], 6: ["uint8", 1], 7: ["int8", 1], 8: ["uint16", 2], 9: ["int16", 2], 10: ["uint32", 4], 11: ["int32", 4] };

function parseSF(buf) {
  let p = 48;
  const e1 = buf.indexOf(0, p); p = e1 + 1;
  const plat = buf.readInt32LE(p); p += 4;
  const ett = buf.readUInt8(p) !== 0; p += 1;
  const tc = buf.readInt32LE(p); p += 4;
  const trees = [];
  for (let i = 0; i < tc; i++) {
    const cid = buf.readInt32LE(p); p += 4; p += 1 + 2;
    if (cid === 114) p += 16;
    p += 16;
    let tree = null;
    if (ett) { const r = parseTypeTreeBlob(buf, p); tree = r.tree; p = r.end; const dc = buf.readInt32LE(p); p += 4 + dc * 4; }
    trees.push({ cid, tree });
  }
  const oc = buf.readInt32LE(p); p += 4;
  const objs = [];
  for (let i = 0; i < oc; i++) {
    p = (p + 3) & ~3;
    const pathID = Number(buf.readBigUInt64LE(p));
    const byteStart = Number(buf.readBigUInt64LE(p + 8));
    const byteSize = buf.readUInt32LE(p + 16);
    const typeID = buf.readUInt32LE(p + 20);
    p += 24;
    objs.push({ pathID, byteStart, byteSize, typeID, classID: trees[typeID].cid, tree: trees[typeID].tree });
  }
  return { dataOffset: Number(buf.readBigUInt64BE(32)), objs, trees };
}

function readObj(buf, sf, o) { return ttr.read(new ttr.R(buf, sf.dataOffset + o.byteStart), o.tree); }

export function exportGLB(decBuf, outPath) {
  const node = extractNodes(parseUnityFS(decBuf))[0].bytes;
  const sf = parseSF(node);
  const meshObj = sf.objs.find(o => o.classID === 43);
  const smrObj = sf.objs.find(o => o.classID === 137);
  const mesh = readObj(node, sf, meshObj);
  const smr = readObj(node, sf, smrObj);

  // --- 顶点 ---
  const vd = mesh.m_VertexData;
  const count = vd.m_VertexCount;
  const chans = vd.m_Channels;
  const data = vd.m_DataSize;
  const streams = {};
  for (const c of chans) streams[c.stream] = Math.max(streams[c.stream] || 0, c.offset + c.dimension * (FMT[c.format] || FMT[0])[1]);
  const strides = streams;
  const streamBase = {};
  let acc = 0;
  const streamCount = Math.max(...Object.keys(strides).map(Number)) + 1;
  for (let s = 0; s < streamCount; s++) { streamBase[s] = acc; acc += (strides[s] || 0) * count; }

  const readChan = (ch) => {
    const [t, sz] = FMT[ch.format] || FMT[0];
    const base = streamBase[ch.stream] + ch.offset;
    const out = new Float32Array(count * ch.dimension);
    for (let i = 0; i < count; i++) {
      for (let d = 0; d < ch.dimension; d++) {
        const p = base + i * strides[ch.stream] + d * sz;
        let v;
        if (t === "float") v = data.readFloatLE(p);
        else if (t === "unorm8") v = data.readUInt8(p) / 255;
        else if (t === "snorm8") v = Math.max(data.readInt8(p) / 127, -1);
        else if (t === "unorm16") v = data.readUInt16LE(p) / 65535;
        else if (t === "snorm16") v = Math.max(data.readInt16LE(p) / 32767, -1);
        else if (t === "uint8") v = data.readUInt8(p);
        else if (t === "uint16") v = data.readUInt16LE(p);
        else if (t === "half") { v = 0; }
        else v = data.readUInt8(p);
        out[i * ch.dimension + d] = v;
      }
    }
    return out;
  };
  const byChan = {};
  for (const c of chans) byChan[c.dimension + ":" + c.format + ":" + c.stream] = c;
  // Unity 通道序号：0=Vertex 1=Normal 2=Tangent 3=Color 4+=UV，12=BlendWeight 13=BlendIndices
  const chanIdx = (i) => chans[i];
  const pos = readChan(chans[0]);
  const nrm = chans.length > 1 ? readChan(chans[1]) : null;
  const uv0 = chans.length > 4 ? readChan(chans[4]) : null;
  const cW = chans.length > 12 ? readChan(chans[12]) : null;
  const cI = chans.length > 13 ? readChan(chans[13]) : null;

  // --- 索引（取第 2 个 submesh，跳过描边 pass） ---
  const subs = mesh.m_SubMeshes;
  const sub = subs[1] || subs[0];
  const ibRaw = mesh.m_IndexBuffer;
  const ibBytes = Buffer.isBuffer(ibRaw) ? ibRaw : Buffer.from(Array.isArray(ibRaw) ? ibRaw : ibRaw?.data || []);
  const idx = [];
  const i16 = ibBytes.readUInt16LE ? true : false;
  for (let i = 0; i < sub.indexCount; i++) {
    const off = sub.firstByte + i * 2;
    idx.push(ibBytes.readUInt16LE(off));
  }

  // --- 骨骼 ---
  const pidOf = (p) => (typeof p === "number" ? p : (p?.m_PathID ?? p?.pathID ?? 0));
  const bones = smr.m_Bones.map(b => pidOf(b));
  const goName = new Map();
  const xform = new Map();
  for (const o of sf.objs) {
    if (o.classID === 1) { const g = readObj(node, sf, o); goName.set(o.pathID, g.m_Name); }
    if (o.classID === 4 || o.classID === 224) { const t = readObj(node, sf, o); xform.set(o.pathID, t); }
  }
  const boneName = bones.map(pid => {
    const t = xform.get(pid);
    return t ? (goName.get(pidOf(t.m_GameObject)) || ("bone_" + pid)) : ("bone_" + pid);
  });

  // --- 组装 GLB ---
  const buffers = [];
  const views = [];
  const accessors = [];
  let offset = 0;
  const push = (typedArr, componentType, type, extra = {}) => {
    const bytes = Buffer.from(typedArr.buffer, typedArr.byteOffset, typedArr.byteLength);
    const pad = (4 - (bytes.length % 4)) % 4;
    const buf = Buffer.concat([bytes, Buffer.alloc(pad)]);
    views.push({ buffer: 0, byteOffset: offset, byteLength: bytes.length, ...(extra.target ? { target: extra.target } : {}) });
    offset += buf.length;
    buffers.push(buf);
    const acc = { bufferView: views.length - 1, componentType, count: typedArr.length / (type === "SCALAR" ? 1 : type === "VEC2" ? 2 : type === "VEC3" ? 3 : 4), type };
    if (extra.minmax) {
      acc.min = extra.minmax[0]; acc.max = extra.minmax[1];
    }
    accessors.push(acc);
    return accessors.length - 1;
  };

  const pos3 = new Float32Array(count * 3); for (let i = 0; i < count * 3; i++) pos3[i] = pos[i];
  const min = [Infinity, Infinity, Infinity], max = [-Infinity, -Infinity, -Infinity];
  for (let i = 0; i < count; i++) for (let d = 0; d < 3; d++) {
    const v = pos3[i * 3 + d]; if (v < min[d]) min[d] = v; if (v > max[d]) max[d] = v;
  }
  const aPos = push(pos3, 5126, "VEC3", { target: 34962, minmax: [min, max] });
  const aNrm = nrm ? push(new Float32Array(nrm), 5126, "VEC3", { target: 34962 }) : null;
  const aUV = uv0 ? push(new Float32Array(uv0), 5126, "VEC2", { target: 34962 }) : null;
  let aJ = null, aW = null;
  if (cI && cW) {
    const j = new Uint16Array(count * 4), w = new Float32Array(count * 4);
    for (let i = 0; i < count; i++) for (let k = 0; k < 4; k++) {
      j[i * 4 + k] = Math.round(cI[i * 4 + k]);
      w[i * 4 + k] = cW[i * 4 + k];
    }
    aJ = push(j, 5123, "VEC4", { target: 34962 });
    aW = push(w, 5126, "VEC4", { target: 34962 });
  }
  const aIdx = push(new Uint16Array(idx), 5123, "SCALAR", { target: 34963 });

  const prim = { attributes: { POSITION: aPos }, indices: aIdx, mode: 4 };
  if (aNrm) prim.attributes.NORMAL = aNrm;
  if (aUV) prim.attributes.TEXCOORD_0 = aUV;
  if (aJ) { prim.attributes.JOINTS_0 = aJ; prim.attributes.WEIGHTS_0 = aW; }

  const nodes = [];
  const boneNodeIdx = [];
  for (let i = 0; i < bones.length; i++) {
    nodes.push({ name: boneName[i] });
    boneNodeIdx.push(nodes.length - 1);
  }
  // 层级：用 Transform 的 m_Father 连
  const pidToNode = new Map();
  bones.forEach((pid, i) => pidToNode.set(pid, boneNodeIdx[i]));
  bones.forEach((pid, i) => {
    const t = xform.get(pid);
    if (!t) return;
    const father = pidOf(t.m_Father);
    if (father && pidToNode.has(father)) nodes[pidToNode.get(father)].children = [...(nodes[pidToNode.get(father)].children || []), boneNodeIdx[i]];
    // 局部变换
    const lp = t.m_LocalPosition, lr = t.m_LocalRotation, ls = t.m_LocalScale;
    if (lp) nodes[boneNodeIdx[i]].translation = [lp.x, lp.y, lp.z];
    if (lr) nodes[boneNodeIdx[i]].rotation = [lr.x, lr.y, lr.z, lr.w];
    if (ls) nodes[boneNodeIdx[i]].scale = [ls.x, ls.y, ls.z];
  });
  const meshNode = nodes.length;
  nodes.push({ name: mesh.m_Name, mesh: 0, skin: 0 });

  // inverseBindMatrices（Unity 的 m_BindPose 已是 world→local，需转成列主序）
  const ibm = new Float32Array(bones.length * 16);
  for (let i = 0; i < bones.length; i++) {
    const bp = mesh.m_BindPose[i];
    let m;
    if (bp && bp.data) m = bp.data;
    else if (Array.isArray(bp)) { const b = Buffer.alloc(64); for (let k = 0; k < 16; k++) b.writeFloatLE(bp[k], k * 4); m = b; }
    else m = Buffer.alloc(64);
    for (let r = 0; r < 4; r++) for (let c = 0; c < 4; c++) ibm[i * 16 + c * 4 + r] = m.readFloatLE((r * 4 + c) * 4);
  }
  const aIbm = push(ibm, 5126, "MAT4");

  const gltf = {
    asset: { version: "2.0", generator: "uma-asset/glb_export" },
    scene: 0,
    scenes: [{ nodes: [meshNode] }],
    nodes,
    meshes: [{ name: mesh.m_Name, primitives: [prim] }],
    skins: [{ inverseBindMatrices: aIbm, joints: boneNodeIdx, skeleton: boneNodeIdx[0] }],
    accessors,
    bufferViews: views,
    buffers: [{ byteLength: offset }],
  };

  const bin = Buffer.concat(buffers);
  let json = Buffer.from(JSON.stringify(gltf), "utf8");
  json = Buffer.concat([json, Buffer.alloc((4 - (json.length % 4)) % 4, 0x20)]);
  const total = 12 + 8 + json.length + 8 + bin.length;
  const head = Buffer.alloc(12);
  head.writeUInt32LE(0x46546C67, 0); head.writeUInt32LE(2, 4); head.writeUInt32LE(total, 8);
  const jh = Buffer.alloc(8); jh.writeUInt32LE(json.length, 0); jh.writeUInt32LE(0x4E4F534A, 4);
  const bh = Buffer.alloc(8); bh.writeUInt32LE(bin.length, 0); bh.writeUInt32LE(0x004E4942, 4);
  fs.writeFileSync(outPath, Buffer.concat([head, jh, json, bh, bin]));
  return { verts: count, tris: idx.length / 3, bones: bones.length, bytes: total, name: mesh.m_Name };
}
