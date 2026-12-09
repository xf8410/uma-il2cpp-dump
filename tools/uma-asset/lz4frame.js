// 最小 LZ4 frame 解码（magic 0x184D2204），支持 block-independent
import { lz4BlockDecode } from "./lz4.js";
export function lz4FrameDecode(buf) {
  if (buf.readUInt32LE(0) !== 0x184D2204) throw new Error("not LZ4 frame");
  let p = 4;
  const flg = buf[p++]; const bd = buf[p++];
  const blockIndep = (flg & 0x20) !== 0;
  const hasChecksum = (flg & 0x10) !== 0;
  const contentSize = (flg & 0x08) !== 0;
  const blockMax = (bd >> 4) & 7;
  const maxSizes = [0, 64 * 1024, 256 * 1024, 1024 * 1024, 4 * 1024 * 1024];
  const maxBlock = maxSizes[blockMax] || 4 * 1024 * 1024;
  if (contentSize) p += 8;
  if (hasChecksum) p += 4;          // content checksum? 实际是 dictID 标志位
  p += 1;                            // header checksum
  const chunks = [];
  while (p + 4 <= buf.length) {
    const sz = buf.readUInt32LE(p); p += 4;
    const isLast = (sz & 0x80000000) !== 0;
    const n = sz & 0x7FFFFFFF;
    if (n === 0) break;
    const raw = buf.subarray(p, p + n); p += n;
    if (blockIndep) chunks.push(lz4BlockDecode(raw, maxBlock).out.subarray(0, 0)); // 占位
    // 统一用「解到恰好用完」的方式：先按 maxBlock 解，再截断
    const out = lz4BlockDecode(raw, maxBlock);
    chunks.push(out.out.subarray(0, out.produced));
    if (isLast) break;
  }
  return Buffer.concat(chunks);
}
