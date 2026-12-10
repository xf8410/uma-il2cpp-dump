// TypeTree 驱动的对象读取（公共字符串表已解析为真名/真类型）
import fs from "node:fs";
const COMMON = new Map(Object.entries(JSON.parse(fs.readFileSync(new URL("./common_strings.json", import.meta.url), "utf8"))).map(([k, v]) => [Number(k), v]));

export function resolveName(node) {
  const n = node.name;
  if (typeof n === "string" && n.startsWith("#common:")) {
    const i = +n.slice(8);
    return COMMON.get(i) ?? ("#c" + i);
  }
  return n;
}
export function resolveType(node) {
  const t = node.type;
  if (typeof t === "string" && t.startsWith("#common:")) {
    const i = +t.slice(8);
    return COMMON.get(i) ?? ("#c" + i);
  }
  return t;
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
  f64() { const v = this.b.readDoubleLE(this.p); this.p += 8; return v; }
  str() { const n = this.i32(); const s = this.b.toString("utf8", this.p, this.p + n); this.p += n; this.a(4); return s; }
}

const INT = {
  "SInt8": (r) => r.i8(), "UInt8": (r) => r.u8(), "bool": (r) => r.u8() !== 0, "char": (r) => r.u8(),
  "short": (r) => r.i16(), "SInt16": (r) => r.i16(), "unsigned short": (r) => r.u16(), "UInt16": (r) => r.u16(),
  "int": (r) => r.i32(), "SInt32": (r) => r.i32(), "unsigned int": (r) => r.u32(), "UInt32": (r) => r.u32(),
  "long long": (r) => r.i64(), "SInt64": (r) => r.i64(), "unsigned long long": (r) => r.i64(), "UInt64": (r) => r.i64(),
  "float": (r) => r.f32(), "double": (r) => r.f64(),
};
// 常见 struct 快捷方式（避免逐字段）
const STRUCT_FAST = {
  "Vector2f": 8, "Vector3f": 12, "Vector4f": 16, "Quaternionf": 16,
  "Matrix4x4f": 64, "ColorRGBA": 4, "Gradient": -1,
};

export function read(r, node) {
  const t = resolveType(node);
  const kids = node.children || [];
  if (t === "string") return r.str();
  if (INT[t]) { const v = INT[t](r); if (node.metaFlag & 0x4000) r.a(4); return v; }
  if (t === "TypedData" || t === "TypelessData") {
    const n = r.i32(); const d = r.b.subarray(r.p, r.p + n); r.p += n; r.a(4); return d;
  }
  // 单子节点的 vector/Array 包装 → 直接读里面的数组
  if ((t === "vector" || t === "Array") && kids.length === 1) {
    return read(r, kids[0]);
  }
  // Array：children = [size(int), data]
  if (t === "Array" || (kids.length === 2 && resolveType(kids[0]) === "int" && resolveName(kids[0]) === "size")) {
    const n = read(r, kids[0]);
    const arr = [];
    for (let i = 0; i < n; i++) arr.push(read(r, kids[1]));
    if (node.metaFlag & 0x4000) r.a(4);
    return arr;
  }
  // 快捷 struct（无子节点但有 byteSize）
  if (kids.length === 0 && STRUCT_FAST[t] > 0) {
    const sz = STRUCT_FAST[t];
    const d = r.b.subarray(r.p, r.p + sz); r.p += sz;
    if (node.metaFlag & 0x4000) r.a(4);
    return { __raw: t, data: d };
  }
  if (kids.length === 0) {
    const bs = node.byteSize;
    if (bs === 1) return r.u8();
    if (bs === 2) return r.i16();
    if (bs === 4) return r.i32();
    if (bs === 8) return r.i64();
    if (bs > 0) { const d = r.b.subarray(r.p, r.p + bs); r.p += bs; return d; }
    return r.str();
  }
  const o = {};
  for (const c of kids) o[resolveName(c)] = read(r, c);
  return o;
}
