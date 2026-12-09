import fs from "node:fs";
import { parseUnityFS, extractNodes } from "./ufs.js";
const f = process.argv[2];
const buf = fs.readFileSync(f);
const u = parseUnityFS(buf);
console.log("file:", f, buf.length, "B");
console.log("format:", u.format, "| unity:", u.unityVer, u.unityRev, "| flags: 0x" + u.flags.toString(16), "| comp:", u.compType, "| enc:", u.encFlag);
console.log("headerEnd:", u.headerEnd, "infoStart:", u.infoStart, "dataStart:", u.dataStart, "dataEnd:", u.dataEnd, "fileLen:", buf.length);
console.log("blocks:", u.blocks.map(b => `${b.uSize}/${b.cSize}@${b.flags}`).join(", "));
console.log("nodes:", u.nodes.map(n => `${n.path} off=${n.offset} size=${n.size}`).join(" | "));
console.log("decompressed data:", u.data.length, "B");
for (const it of extractNodes(u)) {
  console.log("node", it.path, it.bytes.length, "B");
  console.log("  head:", it.bytes.subarray(0, 32).toString("hex"), JSON.stringify(it.bytes.subarray(0, 24).toString("latin1")));
}
