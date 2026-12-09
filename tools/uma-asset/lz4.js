// 标准 LZ4 block 解码（raw block，无长度前缀）。UnityFS 的 LZ4 / LZ4HC 都是这个格式。
export function lz4BlockDecode(src, outSize) {
  const out = Buffer.alloc(outSize);
  let ip = 0, op = 0;
  while (ip < src.length) {
    const token = src[ip++];
    let litLen = token >> 4;
    if (litLen === 15) {
      let b;
      do { b = src[ip++]; litLen += b; } while (b === 255);
    }
    if (litLen > 0) {
      if (ip + litLen > src.length || op + litLen > outSize) throw new Error(`literal overflow ip=${ip} op=${op} len=${litLen}`);
      src.copy(out, op, ip, ip + litLen);
      ip += litLen; op += litLen;
    }
    if (ip >= src.length) break;              // 末尾：最后一段只有字面量
    if (ip + 2 > src.length) throw new Error("truncated offset");
    const offset = src[ip] | (src[ip + 1] << 8); ip += 2;
    if (offset === 0) throw new Error("zero offset");
    let matchLen = token & 15;
    if (matchLen === 15) {
      let b;
      do { b = src[ip++]; matchLen += b; } while (b === 255);
    }
    matchLen += 4;
    if (offset > op) throw new Error(`bad offset ${offset} > produced ${op}`);
    if (op + matchLen > outSize) throw new Error(`match overflow op=${op} len=${matchLen} out=${outSize}`);
    let from = op - offset;
    for (let i = 0; i < matchLen; i++) out[op + i] = out[from + i];
    op += matchLen;
  }
  return { out, produced: op };
}
