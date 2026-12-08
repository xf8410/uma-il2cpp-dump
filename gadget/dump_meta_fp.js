/*
 * 独立验证用 Frida 脚本（gadget 注入，无 root）
 * 目标：不依赖魔数，按「段表连续」指纹在 rw- 区找 il2cpp metadata header，找到就 dump。
 * 用法（gadget 加载本脚本）：见 gadget.config.json / 说明
 */
'use strict';

const OUT_DIR = '/data/user/0/jp.co.cygames.umamusume/files/gadget_out';
const MAGIC = [0xaf, 0x1b, 0xb1, 0xfa];

function log(s) { console.log('[fp] ' + s); }

function be32(p) { return p.readU32(); }

// 校验候选 header：+8 必须是 0x100，且 31 组 (offset,size) 首尾相接
function validateHeader(addr, avail) {
    try {
        if (avail < 0x100) return null;
        const first = addr.add(8).readS32();
        if (first !== 0x100) return null;
        let cur = 0x100, maxEnd = 0x100, nonEmpty = 0;
        for (let i = 0; i < 31; i++) {
            const o = addr.add(8 + i * 8).readS32();
            const s = addr.add(12 + i * 8).readS32();
            if (s < 0 || s > 32 * 1024 * 1024) return null;
            if (s > 0) {
                if (o < cur || o - cur > 8) return null;      // 必须首尾相接（允许 4B 对齐）
                cur = o + s; maxEnd = cur; nonEmpty++;
                if (maxEnd > 64 * 1024 * 1024) return null;
            }
        }
        if (nonEmpty < 8 || maxEnd < 4 * 1024 * 1024) return null;
        if (avail < maxEnd) return null;
        return { maxEnd, nonEmpty };
    } catch (e) { return null; }
}

function dumpAt(addr, size, tag) {
    try {
        const data = addr.readByteArray(size);
        const path = OUT_DIR + '/global-metadata.' + tag + '.dat';
        const f = new File(path, 'wb');
        f.write(data); f.flush(); f.close();
        log('dumped ' + size + ' bytes → ' + path);
        const head = new Uint8Array(addr.readByteArray(16));
        log('head16 = ' + Array.from(head).map(b => b.toString(16).padStart(2, '0')).join(' '));
    } catch (e) { log('dump failed: ' + e); }
}

let done = false;
function scanAll() {
    if (done) return;
    const ranges = Process.enumerateRanges('rw-');
    log('rw- ranges: ' + ranges.length);
    for (const r of ranges) {
        if (r.size < 0x10000) continue;
        // 两段式：先找 0x100 这个 4 字节（LE: 00 01 00 00），命中后再结构校验
        try {
            Memory.scan(r.base, r.size, '00 01 00 00', {
                onMatch(address) {
                    const cand = address.sub(8);              // 对应 header+8
                    if (cand.compare(r.base) < 0) return;
                    const v = validateHeader(cand, r.base.add(r.size).sub(cand).toInt32());
                    if (!v) return;
                    const magicOk = cand.readByteArray(4) &&
                        new Uint8Array(cand.readByteArray(4)).every((b, i) => b === MAGIC[i]);
                    log('HIT header @' + cand + '  magic_ok=' + magicOk +
                        '  maxEnd=' + v.maxEnd + '  sections=' + v.nonEmpty);
                    dumpAt(cand, v.maxEnd, magicOk ? 'magic' : 'nofmagic');
                    done = true;
                    return 'stop';
                },
                onComplete() { }
            });
        } catch (e) { }
        if (done) return;
    }
    log('本轮未命中');
}

// 1) 盯 open/openat，看是否真的去开 global-metadata.dat
['open', 'openat', 'fopen'].forEach(function (n) {
    const p = Module.findExportByName(null, n);
    if (!p) return;
    try {
        Interceptor.attach(p, {
            onEnter(args) {
                try {
                    const s = (n === 'openat' ? args[1] : args[0]).readCString();
                    if (s && /metadata|global-metadata/i.test(s)) log(n + '("' + s + '")');
                } catch (e) { }
            }
        });
    } catch (e) { }
});

// 2) 等 il2cpp_init 之后开始扫；再兜底定时扫
const init = Module.findExportByName(null, 'il2cpp_init');
if (init) {
    log('hook il2cpp_init @' + init);
    Interceptor.attach(init, { onLeave() { setTimeout(scanAll, 1500); setTimeout(scanAll, 6000); } });
} else {
    log('无 il2cpp_init 导出，直接定时扫');
}
setTimeout(scanAll, 4000);
setInterval(function () { if (!done) scanAll(); }, 15000);
