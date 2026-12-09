// UnityFS 解析（锚点法）：不依赖 version 字符串的终止方式，
// 用「u64 == 文件长度」定位 size 字段，随后 compInfo/uncompInfo/flags 依次读取。
import { lz4BlockDecode } from "./lz4.js";

export function parseUnityFS(buf) {
  if (buf.toString("latin1", 0, 7) !== "UnityFS") throw new Error("not UnityFS");
  const format = buf.readUInt32BE(8);
  // 锚点：在 20..96 之间找 u64 == buf.length
  let sizeOff = -1;
  for (let o = 20; o <= 96 && o + 8 <= buf.length; o++) {
    if (Number(buf.readBigInt64BE(o)) === buf.length) { sizeOff = o; break; }
  }
  if (sizeOff < 0) throw new Error("size 锚点未找到（可能不是 UnityFS 或长度不符）");
  const compInfoSize = buf.readUInt32BE(sizeOff + 8);
  const uncompInfoSize = buf.readUInt32BE(sizeOff + 12);
  const flags = buf.readUInt32BE(sizeOff + 16);
  const headerEnd = sizeOff + 20;

  // 头部字符串（只用于报告，容错）
  let ver = "", unityVer = "";
  try {
    const e1 = buf.indexOf(0, 12); ver = buf.toString("utf8", 12, e1);
    const e2 = buf.indexOf(0, e1 + 1); unityVer = buf.toString("utf8", e1 + 1, e2);
  } catch {}

  const isAlign16 = (flags & 0x200) !== 0;
  const compType = flags & 0x3f;
  const encFlag = (flags & 0x400) !== 0;

  const infoStart = isAlign16 ? (headerEnd + 15) & ~15 : headerEnd;
  const infoRaw = buf.subarray(infoStart, infoStart + compInfoSize);
  let info;
  if (compType === 0) info = Buffer.from(infoRaw);
  else if (compType === 2 || compType === 3) info = lz4BlockDecode(infoRaw, uncompInfoSize).out;
  else throw new Error("unsupported compType " + compType);

  let q = 16;                                  // 前 16B 是 hash
  const hash = info.subarray(0, 16);
  const blockCount = info.readUInt32BE(q); q += 4;
  const blocks = [];
  for (let i = 0; i < blockCount; i++) {
    const uSize = info.readUInt32BE(q); q += 4;
    const cSize = info.readUInt32BE(q); q += 4;
    const bFlags = info.readUInt16BE(q); q += 2;
    blocks.push({ uSize, cSize, flags: bFlags });
  }
  const nodeCount = info.readUInt32BE(q); q += 4;
  const nodes = [];
  for (let i = 0; i < nodeCount; i++) {
    const offset = Number(info.readBigInt64BE(q)); q += 8;
    const size = Number(info.readBigInt64BE(q)); q += 8;
    const nFlags = info.readUInt32BE(q); q += 4;
    const e = info.indexOf(0, q);
    const path = info.toString("utf8", q, e); q = e + 1;
    nodes.push({ offset, size, flags: nFlags, path });
  }

  const dataStart = isAlign16 ? (infoStart + compInfoSize + 15) & ~15 : infoStart + compInfoSize;
  const chunks = [];
  let cur = dataStart;
  for (const b of blocks) {
    const raw = buf.subarray(cur, cur + b.cSize); cur += b.cSize;
    const bComp = b.flags & 0x3f;
    if (bComp === 0) chunks.push(Buffer.from(raw));
    else if (bComp === 2 || bComp === 3) chunks.push(lz4BlockDecode(raw, b.uSize).out);
    else throw new Error("unsupported block comp " + bComp);
  }
  const data = Buffer.concat(chunks);

  return { format, ver, unityVer, sizeOff, headerEnd, compInfoSize, uncompInfoSize, flags, compType, encFlag,
           infoStart, dataStart, dataEnd: cur, blocks, nodes, data, hash };
}

export function extractNodes(u) {
  return u.nodes.map((n) => ({ path: n.path, bytes: u.data.subarray(n.offset, n.offset + n.size) }));
}
