// v22 TypeTree blob 解析（对应 UnityPy _get_blob_node_struct: "hBBIIiii" + "Q"）
export function parseTypeTreeBlob(buf, p, endianLE = true) {
  const rd16 = (o) => endianLE ? buf.readInt16LE(o) : buf.readInt16BE(o);
  const rdU8 = (o) => buf.readUInt8(o);
  const rdU32 = (o) => endianLE ? buf.readUInt32LE(o) : buf.readUInt32BE(o);
  const rdI32 = (o) => endianLE ? buf.readInt32LE(o) : buf.readInt32BE(o);
  const rdU64 = (o) => endianLE ? buf.readBigUInt64LE(o) : buf.readBigUInt64BE(o);

  const nodeCount = rdI32(p); p += 4;
  const strBufSize = rdI32(p); p += 4;
  const NODE = 32;
  const nodesStart = p;
  const strStart = p + nodeCount * NODE;
  const strBuf = buf.subarray(strStart, strStart + strBufSize);
  p = strStart + strBufSize;

  const readStr = (val) => {
    if ((val & 0x80000000) === 0) {
      const e = strBuf.indexOf(0, val);
      return strBuf.toString("utf8", val, e < 0 ? strBuf.length : e);
    }
    return "#common:" + (val & 0x7fffffff);
  };

  const flat = [];
  for (let i = 0; i < nodeCount; i++) {
    const o = nodesStart + i * NODE;
    flat.push({
      version: rd16(o), level: rdU8(o + 2), flags: rdU8(o + 3),
      type: readStr(rdU32(o + 4)), name: readStr(rdU32(o + 8)),
      byteSize: rdI32(o + 12), index: rdI32(o + 16), metaFlag: rdI32(o + 20),
      refHash: rdU64(o + 24),
    });
  }
  // 用 level 还原树
  const root = { children: [] };
  const stack = [root];
  for (const n of flat) {
    while (stack.length > n.level + 1) stack.pop();
    const parent = stack[stack.length - 1];
    const node = { ...n, children: [] };
    parent.children.push(node);
    stack.push(node);
  }
  return { nodeCount, strBufSize, end: p, tree: root.children[0] || root };
}
