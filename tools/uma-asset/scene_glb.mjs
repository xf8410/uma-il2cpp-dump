// 场景 pfb → GLB（静态网格，按 Transform 层级求世界变换）
import fs from "node:fs";
import zlib from "node:zlib";
import { parseUnityFS, extractNodes } from "./ufs.js";
import { parseTypeTreeBlob } from "./typetree.js";
import * as ttr from "./ttr3.js";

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
const FMT = { 0: ["float", 4], 1: ["half", 2], 2: ["unorm8", 1], 3: ["snorm8", 1], 6: ["uint8", 1], 8: ["uint16", 2], 10: ["uint32", 4] };
function half2float(h) {
  const s = (h & 0x8000) ? -1 : 1, e = (h >> 10) & 0x1f, f = h & 0x3ff;
  if (e === 0) return s * f * Math.pow(2, -24);
  if (e === 31) return f ? NaN : s * Infinity;
  return s * (1 + f / 1024) * Math.pow(2, e - 15);
}

export function parseSF(buf) {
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
const pidOf = (x) => (typeof x === "number" ? x : (x?.m_PathID ?? 0));

function quatMat(q) { // 四元数 → 3x3
  const { x, y, z, w } = q;
  return [
    1 - 2 * (y * y + z * z), 2 * (x * y - z * w), 2 * (x * z + y * w),
    2 * (x * y + z * w), 1 - 2 * (x * x + z * z), 2 * (y * z - x * w),
    2 * (x * z - y * w), 2 * (y * z + x * w), 1 - 2 * (x * x + y * y),
  ];
}
function matMul(a, b) { // 4x4 行主序
  const o = new Array(16).fill(0);
  for (let r = 0; r < 4; r++) for (let c = 0; c < 4; c++) {
    let s = 0; for (let k = 0; k < 4; k++) s += a[r * 4 + k] * b[k * 4 + c];
    o[r * 4 + c] = s;
  }
  return o;
}
function trsMatrix(t, r, s) {
  const m = quatMat(r || { x: 0, y: 0, z: 0, w: 1 });
  const sx = s?.x ?? 1, sy = s?.y ?? 1, sz = s?.z ?? 1;
  return [
    m[0] * sx, m[1] * sy, m[2] * sz, t?.x ?? 0,
    m[3] * sx, m[4] * sy, m[5] * sz, t?.y ?? 0,
    m[6] * sx, m[7] * sy, m[8] * sz, t?.z ?? 0,
    0, 0, 0, 1,
  ];
}

export function extractScene(buf) {
  const cab = extractNodes(parseUnityFS(buf))[0].bytes;
  const sf = parseSF(cab);
  const read = (o) => ttr.read(new ttr.R(cab, sf.dataOffset + o.byteStart), o.tree);
  const meshes = new Map(), filters = new Map(), renderers = [], transforms = new Map(), gonames = new Map();
  for (const o of sf.objs) {
    if (o.classID === 43) meshes.set(o.pathID, read(o));
    else if (o.classID === 33) filters.set(o.pathID, read(o));
    else if (o.classID === 23) renderers.push({ pid: o.pathID, v: read(o) });
    else if (o.classID === 4 || o.classID === 224) transforms.set(o.pathID, read(o));
    else if (o.classID === 1) gonames.set(o.pathID, read(o).m_Name);
  }
  // 世界矩阵
  const world = new Map();
  const build = (pid, depth = 0) => {
    if (world.has(pid) || depth > 64) return world.get(pid) || null;
    const t = transforms.get(pid);
    if (!t) return null;
    const local = trsMatrix(t.m_LocalPosition, t.m_LocalRotation, t.m_LocalScale);
    const father = pidOf(t.m_Father);
    const pm = father && transforms.has(father) ? build(father, depth + 1) : null;
    const m = pm ? matMul(pm, local) : local;
    world.set(pid, m);
    return m;
  };
  const parts = [];
  for (const r of renderers) {
    const go = pidOf(r.v.m_GameObject);
    let tpid = null;
    for (const [pid, t] of transforms) if (pidOf(t.m_GameObject) === go) { tpid = pid; break; }
    const m = tpid ? build(tpid) : null;
    const mf = [...filters.values()].find(f => pidOf(f.m_GameObject) === go);
    if (!mf) continue;
    const mesh = meshes.get(pidOf(mf.m_Mesh));
    if (!mesh) continue;
    parts.push({ name: gonames.get(go) || ("go_" + go), mesh, world: m || trsMatrix({ x: 0, y: 0, z: 0 }, null, null) });
  }
  const streamNode = extractNodes(parseUnityFS(buf)).find(nd => /\.res$|\.resS$/.test(nd.path));
  return { parts, stream: streamNode ? streamNode.bytes : null, stats: { meshes: meshes.size, renderers: renderers.length, transforms: transforms.size } };
}

export function meshToWorld(mesh, world, streamBuf) {
  const vd = mesh.m_VertexData, n = vd.m_VertexCount, ch = vd.m_Channels;
  let data = vd.m_DataSize;
  if ((!Buffer.isBuffer(data) || data.length === 0) && mesh.m_StreamData && streamBuf) {
    data = streamBuf.subarray(mesh.m_StreamData.offset, mesh.m_StreamData.offset + mesh.m_StreamData.size);
  }
  if (!Buffer.isBuffer(data) || data.length === 0) throw new Error("mesh data missing");
  // 场景 Mesh 的通道表不可靠（实测出现 dimension=52 之类），改用「字节数/顶点数」直接得 stride
  const stride = Math.floor(data.length / n);
  const strides = { 0: stride };
  const base = { 0: 0 };
  const nn = Math.min(n, Math.floor(data.length / stride));
  const rd = (c) => {
    if (!c) return null;
    // 关键修复：m_Channels 的 dimension 要取低 4 位（实测出现 52 = 0x34，低 4 位为 4）
    c = { ...c, dimension: (c.dimension & 0x0F) };
    if (c.dimension < 1 || c.dimension > 4) return null;
    const [ft, sz] = FMT[c.format] || FMT[0];
    const out = new Float32Array(n * c.dimension), b0 = base[c.stream] + c.offset;
    for (let i = 0; i < nn; i++) for (let d = 0; d < c.dimension; d++) {
      const p = b0 + i * strides[c.stream] + d * sz;
      if (p + sz > data.length) { out[i * c.dimension + d] = 0; continue; }
      let val;
      if (ft === "float") val = data.readFloatLE(p);
      else if (ft === "half") val = half2float(data.readUInt16LE(p));
      else if (ft === "unorm8") val = data.readUInt8(p) / 255;
      else val = data.readUInt8(p);
      out[i * c.dimension + d] = val;
    }
    return out;
  };
  const pos = rd(ch[0]);
  if (!pos) throw new Error("no position channel");
  const nrm = ch.length > 1 ? rd(ch[1]) : null;
  const uv = ch.length > 4 ? rd(ch[4]) : null;
  const out = new Float32Array(n * 3);
  for (let i = 0; i < nn; i++) {
    const x = pos[i * 3], y = pos[i * 3 + 1], z = pos[i * 3 + 2];
    out[i * 3] = world[0] * x + world[1] * y + world[2] * z + world[3];
    out[i * 3 + 1] = world[4] * x + world[5] * y + world[6] * z + world[7];
    out[i * 3 + 2] = world[8] * x + world[9] * y + world[10] * z + world[11];
  }
  const subs = mesh.m_SubMeshes || [];
  const sub = subs[0];
  const raw = mesh.m_IndexBuffer;
  const ib = Buffer.isBuffer(raw) ? raw : Buffer.from(Array.isArray(raw) ? raw : (raw?.data || []));
  const cnt = Math.min(sub?.indexCount || 0, Math.max(0, Math.floor((ib.length - (sub?.firstByte || 0)) / 2)));
  const idx = new Uint32Array(cnt);
  for (let i = 0; i < cnt; i++) idx[i] = ib.readUInt16LE((sub.firstByte || 0) + i * 2);
  // 归一化法线（实测模长 0.81，非单位向量）
  if (nrm) for (let i = 0; i < nn; i++) {
    const x = nrm[i*3], y = nrm[i*3+1], z = nrm[i*3+2];
    const L = Math.hypot(x, y, z) || 1;
    nrm[i*3] = x / L; nrm[i*3+1] = y / L; nrm[i*3+2] = z / L;
  }
  // glTF/three.js 约定 v=0 在图片顶部；Unity 的 uv 原点在左下 → 翻一次
  if (uv && uv.length >= nn * 2) for (let i = 0; i < nn; i++) uv[i * 2 + 1] = 1 - uv[i * 2 + 1];
  return { pos: out, nrm, uv, idx, n: nn };
}

export function writeGlb(parts, outPath) {
  const buffers = [], views = [], accessors = [];
  let off = 0;
  const push = (arr, ct, type, target) => {
    const bytes = Buffer.from(arr.buffer, arr.byteOffset, arr.byteLength);
    const pad = (4 - bytes.length % 4) % 4;
    views.push({ buffer: 0, byteOffset: off, byteLength: bytes.length, target });
    off += bytes.length + pad;
    buffers.push(Buffer.concat([bytes, Buffer.alloc(pad)]));
    const comp = { SCALAR: 1, VEC2: 2, VEC3: 3 }[type];
    accessors.push({ bufferView: views.length - 1, componentType: ct, count: arr.length / comp, type });
    return accessors.length - 1;
  };
  const meshesG = [], nodes = [];
  for (const p of parts) {
    const prim = { attributes: { POSITION: push(p.pos, 5126, "VEC3", 34962) }, indices: push(p.idx, 5125, "SCALAR", 34963), mode: 4 };
    if (p.nrm) prim.attributes.NORMAL = push(p.nrm, 5126, "VEC3", 34962);
    if (p.uv) prim.attributes.TEXCOORD_0 = push(p.uv, 5126, "VEC2", 34962);
    meshesG.push({ name: p.name, primitives: [prim] });
    nodes.push({ name: p.name, mesh: meshesG.length - 1 });
  }
  const json = { asset: { version: "2.0", generator: "uma-asset/scene" }, scene: 0, scenes: [{ nodes: nodes.map((_, i) => i) }], nodes, meshes: meshesG, accessors, bufferViews: views, buffers: [{ byteLength: off }] };
  let jb = Buffer.from(JSON.stringify(json), "utf8");
  jb = Buffer.concat([jb, Buffer.alloc((4 - jb.length % 4) % 4, 0x20)]);
  const bin = Buffer.concat(buffers);
  const total = 12 + 8 + jb.length + 8 + bin.length;
  const h = Buffer.alloc(12); h.writeUInt32LE(0x46546c67, 0); h.writeUInt32LE(2, 4); h.writeUInt32LE(total, 8);
  const jh = Buffer.alloc(8); jh.writeUInt32LE(jb.length, 0); jh.writeUInt32LE(0x4e4f534a, 4);
  const bh = Buffer.alloc(8); bh.writeUInt32LE(bin.length, 0); bh.writeUInt32LE(0x004e4942, 4);
  fs.writeFileSync(outPath, Buffer.concat([h, jh, jb, bh, bin]));
  return { meshes: meshesG.length, bytes: total };
}
