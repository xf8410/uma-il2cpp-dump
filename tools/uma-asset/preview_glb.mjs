// 极简 CPU 预览：把 GLB 里的三角面按等轴测投影画成 PNG（用于几何自检）
import fs from "node:fs";
import zlib from "node:zlib";
import { encodePng } from "./compose_ui.mjs";

export function previewGlb(glbPath, outPath, W = 900, H = 700) {
  const b = fs.readFileSync(glbPath);
  const jl = b.readUInt32LE(12);
  const json = JSON.parse(b.toString("utf8", 20, 20 + jl));
  const binStart = 20 + jl + 8;
  const bin = b.subarray(binStart);
  const acc = (i) => {
    const a = json.accessors[i], v = json.bufferViews[a.bufferView];
    const off = (v.byteOffset || 0);
    const n = a.count * ({ SCALAR: 1, VEC2: 2, VEC3: 3 }[a.type]);
    if (a.componentType === 5126) return new Float32Array(bin.buffer, bin.byteOffset + off, n);
    if (a.componentType === 5125) return new Uint32Array(bin.buffer, bin.byteOffset + off, n);
    return new Uint16Array(bin.buffer, bin.byteOffset + off, n);
  };
  const tris = [];
  let mnx = 1e9, mny = 1e9, mnz = 1e9, mxx = -1e9, mxy = -1e9, mxz = -1e9;
  for (const mesh of json.meshes) for (const p of mesh.primitives) {
    const pos = acc(p.attributes.POSITION), idx = acc(p.indices);
    for (let i = 0; i < idx.length; i += 3) tris.push([idx[i], idx[i + 1], idx[i + 2], pos]);
    for (let i = 0; i < pos.length; i += 3) {
      mnx = Math.min(mnx, pos[i]); mxx = Math.max(mxx, pos[i]);
      mny = Math.min(mny, pos[i + 1]); mxy = Math.max(mxy, pos[i + 1]);
      mnz = Math.min(mnz, pos[i + 2]); mxz = Math.max(mxz, pos[i + 2]);
    }
  }
  const cx = (mnx + mxx) / 2, cz = (mnz + mxz) / 2;
  const scale = Math.min(W / (mxx - mnx + mxz - mnz), H / ((mxx - mnx + mxz - mnz) * 0.5 + (mxy - mny))) * 1.6;
  const iso = (x, y, z) => {
    const dx = x - cx, dz = z - cz;
    return [W / 2 + (dx - dz) * 0.9 * scale * 0.6, H * 0.62 + (dx + dz) * 0.45 * scale * 0.6 - y * scale * 0.9];
  };
  const img = Buffer.alloc(W * H * 4);
  for (let i = 0; i < W * H; i++) { img[i * 4] = 16; img[i * 4 + 1] = 16; img[i * 4 + 2] = 22; img[i * 4 + 3] = 255; }
  const z = new Float32Array(W * H).fill(-1e9);
  const tri = (p0, p1, p2, col) => {
    const minx = Math.max(0, Math.floor(Math.min(p0[0], p1[0], p2[0])));
    const maxx = Math.min(W - 1, Math.ceil(Math.max(p0[0], p1[0], p2[0])));
    const miny = Math.max(0, Math.floor(Math.min(p0[1], p1[1], p2[1])));
    const maxy = Math.min(H - 1, Math.ceil(Math.max(p0[1], p1[1], p2[1])));
    const d = (p1[1] - p2[1]) * (p0[0] - p2[0]) + (p2[0] - p1[0]) * (p0[1] - p2[1]);
    if (Math.abs(d) < 1e-9) return;
    for (let y = miny; y <= maxy; y++) for (let x = minx; x <= maxx; x++) {
      const a = ((p1[1] - p2[1]) * (x - p2[0]) + (p2[0] - p1[0]) * (y - p2[1])) / d;
      const bb = ((p2[1] - p0[1]) * (x - p2[0]) + (p0[0] - p2[0]) * (y - p2[1])) / d;
      const c = 1 - a - bb;
      if (a < 0 || bb < 0 || c < 0) continue;
      const dep = a * p0[2] + bb * p1[2] + c * p2[2];
      const o = y * W + x;
      if (dep > z[o]) {
        z[o] = dep;
        img[o * 4] = col[0]; img[o * 4 + 1] = col[1]; img[o * 4 + 2] = col[2]; img[o * 4 + 3] = 255;
      }
    }
  };
  for (const [i0, i1, i2, pos] of tris) {
    const a = [pos[i0 * 3], pos[i0 * 3 + 1], pos[i0 * 3 + 2]];
    const b2 = [pos[i1 * 3], pos[i1 * 3 + 1], pos[i1 * 3 + 2]];
    const c = [pos[i2 * 3], pos[i2 * 3 + 1], pos[i2 * 3 + 2]];
    const ux = b2[0] - a[0], uy = b2[1] - a[1], uz = b2[2] - a[2];
    const vx = c[0] - a[0], vy = c[1] - a[1], vz = c[2] - a[2];
    const nx = uy * vz - uz * vy, ny = uz * vx - ux * vz, nz = ux * vy - uy * vx;
    const len = Math.hypot(nx, ny, nz) || 1;
    const shade = 0.35 + 0.65 * Math.abs(ny / len);
    const col = [Math.round(120 * shade + 40), Math.round(150 * shade + 40), Math.round(190 * shade + 40)];
    const p0 = iso(a[0], a[1], a[2]), p1 = iso(b2[0], b2[1], b2[2]), p2 = iso(c[0], c[1], c[2]);
    tri([p0[0], p0[1], (a[0] + a[2]) - (a[1] * 2)], [p1[0], p1[1], (b2[0] + b2[2]) - (b2[1] * 2)], [p2[0], p2[1], (c[0] + c[2]) - (c[1] * 2)], col);
  }
  fs.writeFileSync(outPath, encodePng(W, H, img));
  return { tris: tris.length / 1, meshes: json.meshes.length, bbox: [mnx, mny, mnz, mxx, mxy, mxz] };
}
