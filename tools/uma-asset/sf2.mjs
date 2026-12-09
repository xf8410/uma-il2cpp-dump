// SerializedFile v22 解析（本作实测布局）
// header(BE): metadataSize u64@16, fileSize u64@24, dataOffset u64@32
// metadata(LE): unityVersion cstr@48, targetPlatform i32, enableTypeTree u8, typeCount i32,
//               types[]（classID i32 + stripped u8 + scriptTypeIndex i16 + [scriptID16 if 114] + hash16）,
//               objectCount i32, objects[]（pathID u64 + byteStart u64 + byteSize u32 + typeID u32，24B）,
//               scriptCount i32, scripts[], externalsCount i32, externals[], refTypeCount i32, ...
export function parseSF(buf) {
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
    types.push({ classID, isStripped, scriptTypeIndex, scriptID, hash });
  }

  const objectCount = buf.readInt32LE(p); p += 4;
  const objects = [];
  for (let i = 0; i < objectCount; i++) {
    p = (p + 3) & ~3;
    const pathID = Number(buf.readBigUInt64LE(p));
    const byteStart = Number(buf.readBigUInt64LE(p + 8));
    const byteSize = buf.readUInt32LE(p + 16);
    const typeID = buf.readUInt32LE(p + 20);
    p += 24;
    objects.push({ pathID, byteStart, byteSize, typeID, classID: (types[typeID] || {}).classID ?? -1 });
  }
  return { version, metadataSize, fileSize, dataOffset, unityVersion, targetPlatform, enableTypeTree, types, objects, tableEnd: p };
}

export const CLASS_NAMES = {1:"GameObject",4:"Transform",21:"Material",23:"MeshRenderer",28:"Texture2D",33:"MeshFilter",43:"Mesh",48:"Shader",49:"TextAsset",74:"AnimationClip",83:"AudioClip",95:"Animator",114:"MonoBehaviour",115:"MonoScript",128:"Font",142:"AssetBundle",213:"Sprite",222:"SpriteAtlas",224:"RectTransform",212:"SpriteRenderer",225:"Canvas"};

export function objectBytes(sf, obj, buf) {
  const s = sf.dataOffset + obj.byteStart;
  return buf.subarray(s, s + obj.byteSize);
}
