// 基于 TypeTree 的读取：类型索引先用已知种子推断，未知时按 byteSize 猜
export const COMMON = new Map([
  [934, "int"], [161, "float"], [997, "Vector3"], [0, "AABB"],
  [840, "string"], [222, "int"], [81, "bool"], [49, "vector"],
  [106, "SubMesh"], [981, "vector"], [795, "int"], [427, "string"],
  [55, "Mesh"], [961, "Vector4"], [962, "Quaternion"],
]);

export function resolveType(node, seed) {
  const t = node.type;
  if (!t.startsWith("#common:")) return t;
  const idx = +t.slice(8);
  if (seed.has(idx)) return seed.get(idx);
  return "#c" + idx;
}

export class R {
  constructor(b, p) { this.b = b; this.p = p; }
  a(n = 4) { this.p = (this.p + n - 1) & ~(n - 1); }
  u8() { return this.b.readUInt8(this.p++); }
  i8() { return this.b.readInt8(this.p++); }
  i16() { const v = this.b.readInt16LE(this.p); this.p += 2; return v; }
  u16() { const v = this.b.readUInt16LE(this.p); this.p += 2; return v; }
  i32() { const v = this.b.readInt32LE(this.p); this.p += 4; return v; }
  u32() { const v = this.b.readUInt32LE(this.p); this.p += 4; return v; }
  i64() { const v = Number(this.b.readBigInt64LE(this.p)); this.p += 8; return v; }
  f32() { const v = this.b.readFloatLE(this.p); this.p += 4; return v; }
  str() { const n = this.i32(); const s = this.b.toString("utf8", this.p, this.p + n); this.p += n; this.a(4); return s; }
}

export function read(r, node, seed) {
  const t = resolveType(node, seed);
  const leaf = (node.children || []).length === 0;
  if (t === "string") return r.str();
  if (t === "bool" || t === "UInt8") return r.u8() !== 0;
  if (t === "SInt8" || t === "char") return r.i8();
  if (t === "int" || t === "SInt32") { const v = r.i32(); if (node.metaFlag & 0x4000) r.a(4); return v; }
  if (t === "uint" || t === "UInt32" || t === "unsigned int") { const v = r.u32(); if (node.metaFlag & 0x4000) r.a(4); return v; }
  if (t === "short" || t === "SInt16") return r.i16();
  if (t === "UInt16" || t === "unsigned short") return r.u16();
  if (t === "long" || t === "SInt64" || t === "UInt64") return r.i64();
  if (t === "float") { const v = r.f32(); if (node.metaFlag & 0x4000) r.a(4); return v; }
  if (t === "TypelessData") { const n = r.i32(); const d = r.b.subarray(r.p, r.p + n); r.p += n; r.a(4); return d; }

  // 无子节点、类型未知：按 byteSize 猜
  if (leaf) {
    const bs = node.byteSize;
    if (bs === 1) return r.u8();
    if (bs === 2) return r.i16();
    if (bs === 4) return r.i32();
    if (bs === 8) return r.i64();
    if (bs > 0) { const d = r.b.subarray(r.p, r.p + bs); r.p += bs; return d; }
    return r.str();  // -1 视作 string
  }

  // 数组：Vector/Array 包一层
  if (t.startsWith("vector") || t === "Array" || (node.children.length === 2 && node.children[0].name === "size")) {
    const sizeNode = node.children[0];
    const dataNode = node.children[1];
    const n = read(r, sizeNode, seed);
    const arr = [];
    for (let i = 0; i < n; i++) arr.push(read(r, dataNode, seed));
    if (node.metaFlag & 0x4000) r.a(4);
    return arr;
  }

  const o = {};
  for (const c of node.children) o[c.name] = read(r, c, seed);
  return o;
}
