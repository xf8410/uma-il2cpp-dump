// 极简 SQLite 只读解析（够用来读 meta-plain.db 的 a 表）
export class DB {
  constructor(buf) {
    if (buf.toString("latin1", 0, 15) !== "SQLite format 3") throw new Error("not sqlite");
    this.buf = buf;
    this.pageSize = buf.readUInt16BE(16) || 65536;
    this.usable = this.pageSize - buf.readUInt8(20); // reserved
    this.encoding = buf.readUInt32BE(56) || 1;
  }
  page(n) { const s = (n - 1) * this.pageSize; return this.buf.subarray(s, s + this.pageSize); }

  varint(b, p) {
    let v = 0, i = 0;
    for (; i < 9; i++) {
      const c = b[p + i];
      if (i === 8) { v = (v << 8) | c; return [v >>> 0, p + 9]; }
      v = (v << 7) | (c & 0x7f);
      if (!(c & 0x80)) return [v, p + i + 1];
    }
    return [v, p + 9];
  }

  serialSize(t) {
    if (t === 0) return 0;
    if (t >= 1 && t <= 4) return t;
    if (t === 5) return 6;
    if (t === 6 || t === 7) return 8;
    if (t === 8 || t === 9) return 0;
    if (t >= 12) return (t - 12) >> 1;
    if (t === 10 || t === 11) return 0;
    return 0;
  }
  readSerial(b, p, t) {
    if (t === 8) return 0;
    if (t === 9) return 1;
    if (t <= 6) return Number(b.readBigInt64BE(p) - (t === 5 ? 0n : 0n)) ;
    return null;
  }
  value(b, p, t) {
    switch (t) {
      case 0: return null;
      case 1: return b.readInt8(p);
      case 2: return b.readInt16BE(p);
      case 3: { const v = (b[p] << 16) | (b[p + 1] << 8) | b[p + 2]; return v & 0x800000 ? v - 0x1000000 : v; }
      case 4: return b.readInt32BE(p);
      case 5: return b.readBigInt64BE(p);
      case 6: return b.readBigInt64BE(p);
      case 7: return b.readDoubleBE(p);
      case 8: return 0;
      case 9: return 1;
      default: {
        const n = (t - 12) >> 1;
        const isText = (t - 12) % 2 === 1;   // 奇数=TEXT，偶数=BLOB
        if (!isText) return "blob:" + b.subarray(p, p + n).toString("hex").slice(0, 32);
        return b.toString("utf8", p, p + n);
      }
    }
  }

  record(b, start, end) {
    let p = start;
    let [hdrLen, q] = this.varint(b, p);
    const types = [];
    while (q < start + hdrLen) { const [t, nq] = this.varint(b, q); types.push(t); q = nq; }
    let d = start + hdrLen;
    const vals = [];
    for (const t of types) { const sz = this.serialSize(t); vals.push(this.value(b, d, t)); d += sz; }
    return vals;
  }

  cells(pageNo, cb) {
    const b = this.page(pageNo);
    const hdr = pageNo === 1 ? 100 : 0;   // page1 有 100 字节 header
    const type = b[hdr];
    const nCell = b.readUInt16BE(hdr + 3);
    const cells = [];
    if (type === 0x0d) {
      for (let i = 0; i < nCell; i++) {
        const off = b.readUInt16BE(hdr + 8 + i * 2);
        if (off < 0 || off >= b.length) continue;
        let [plen, p] = this.varint(b, off);
        let [rowid, p2] = this.varint(b, p);
        if (p2 >= b.length) continue;
        try { cb(this.record(b, p2, off + plen), rowid); } catch (e) { this.skipped = (this.skipped||0)+1; }
      }
    } else if (type === 0x05) {
      for (let i = 0; i < nCell; i++) {
        const off = b.readUInt16BE(hdr + 12 + i * 2);
        const child = b.readUInt32BE(off);
        cells.push(child);
      }
      this.cells(b.readUInt32BE(hdr + 8), cb);
      for (const c of cells) this.cells(c, cb);
    }
  }

  tableRoot(name) {
    let root = null;
    this.cells(1, (v) => { if (v[0] === "table" && v[1] === name) root = v[3]; });
    return root;
  }
}
