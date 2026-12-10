import fs from "node:fs";
import { parseSFExt } from "./lobby_color.mjs";
import { parseUnityFS, extractNodes } from "./ufs.js";
import * as ttr from "./ttr3.js";

const rows = fs.readFileSync("/sdcard/umameta/out/manifest.jsonl", "utf8").trim().split("\n").map(JSON.parse)
  .filter(r => /^uianimation\/flash\//.test(r.n) && /pf_/.test(r.n));
const present = rows.filter(r => fs.existsSync("/sdcard/umameta/packs/full/" + r.h));
console.log("uianimation/flash pf_ 条目", rows.length, "已下载", present.length);
const pick = present.slice(0, 40);

let bundlesOk = 0, motions = 0, labels = 0, controls = 0;
let isStopHist = new Map(), examples = [], nextEmpty = 0, nextSelf = 0;
for (const r of pick) {
  let cab;
  try { cab = extractNodes(parseUnityFS(fs.readFileSync("/sdcard/umameta/packs/full/" + r.h)))[0].bytes; } catch { continue; }
  let sf;
  try { sf = parseSFExt(cab); } catch { continue; }
  let found = false;
  for (const o of sf.objs.filter(x => x.classID === 114)) {
    let v;
    try { v = ttr.read(new ttr.R(cab, sf.dataOffset + o.byteStart), o.tree); } catch { continue; }
    const mg = v?._motionParameterGroup;
    if (!mg || !Array.isArray(mg._motionParameterList)) continue;
    found = true;
    for (const m of mg._motionParameterList) {
      motions++;
      for (const l of (m._labelParamList || [])) {
        labels++;
        if (!l._nextLabel) nextEmpty++;
        if (l._nextLabel && l._nextLabel === l._name) nextSelf++;
        for (const c of (l._objectControlInfoParamList || [])) {
          controls++;
          const k = String(c._targetIsStop);
          isStopHist.set(k, (isStopHist.get(k) || 0) + 1);
          if (c._targetIsStop !== 0 && examples.length < 6)
            examples.push({ bundle: r.n.split("/").pop(), motion: m._id, label: l._name, ...c });
        }
      }
    }
  }
  if (found) bundlesOk++;
}
console.log(`扫描 bundle ${bundlesOk}/${pick.length}  motions=${motions} labels=${labels} controls=${controls}`);
console.log("nextLabel 为空:", nextEmpty, "自循环:", nextSelf);
console.log("_targetIsStop 分布:", [...isStopHist.entries()].map(([k,v])=>k+"×"+v).join("  ") || "(无)");
examples.forEach(e => console.log("  例:", JSON.stringify(e).slice(0, 260)));
