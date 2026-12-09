// SerializedFile v22：支持 enableTypeTree=1（TypeTree blob）与 =0（无树）
import { parseTypeTreeBlob } from "./typetree.js";

export function parseSF3(buf, opts = {}) {
  const stride = opts.stride || 24;      // 对象表条目长度（本作实测 24）
  const version = buf.readUInt32BE(8);
  const metadataSize = Number(buf.readBigUInt64BE(16));
  const fileSize = Number(buf.readBigUInt64BE(24));
  const dataOffset = Number(buf.readBigUInt64BE(32));
  let p = 48;
  const e1 = buf.indexOf(0, p); const unityVersion = buf.toString("utf8", p, e1); p = e1 + 1;
  const targetPlatform = buf.readInt32LE(p); p += 4;
  const enableTypeTree = buf.readUInt8(p) !== 0; p += 1;
  const typeCount = buf.readInt32LE(p); p += 4;

  const types = [];
  for (let i = 0; i < typeCount; i++) {
    const classID = buf.readInt32LE(p); p += 4;
    const isStripped = buf.readUInt8(p) !== 0; p += 1;
    const scriptTypeIndex = buf.readInt16LE(p); p += 2;
    let scriptID = null;
    if (classID === 114) { scriptID = buf.subarray(p, p + 16).toString("hex"); p += 16; }
    const hash = buf.subarray(p, p + 16).toString("hex"); p += 16;
    let tree = null, treeNodes = 0;
    if (enableTypeTree) {
      const r = parseTypeTreeBlob(buf, p);
      tree = r.tree; treeNodes = r.nodeCount; p = r.end;
      // v>=21：type_dependencies（int 数组）
      const depCount = buf.readInt32LE(p); p += 4;
      const deps = [];
      for (let k = 0; k < depCount; k++) { deps.push(buf.readInt32LE(p)); p += 4; }
      types.push({ classID, isStripped, scriptTypeIndex, scriptID, hash, treeNodes, deps });
    } else {
      types.push({ classID, isStripped, scriptTypeIndex, scriptID, hash });
    }
  }
  const typesEnd = p;
  const objectCount = buf.readInt32LE(p); p += 4;
  const objects = [];
  for (let i = 0; i < objectCount; i++) {
    p = (p + 3) & ~3;
    const pathID = Number(buf.readBigUInt64LE(p));
    const byteStart = stride === 24 ? Number(buf.readBigUInt64LE(p + 8)) : buf.readInt32LE(p + 8);
    const byteSize = buf.readUInt32LE(p + (stride === 24 ? 16 : 12));
    const typeID = buf.readUInt32LE(p + (stride === 24 ? 20 : 16));
    p += stride;
    objects.push({ pathID, byteStart, byteSize, typeID, classID: (types[typeID] || {}).classID ?? -1 });
  }
  return { version, metadataSize, fileSize, dataOffset, unityVersion, targetPlatform, enableTypeTree, types, typesEnd, objectCount, objects, tableEnd: p };
}
