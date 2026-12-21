#!/usr/bin/env python3
import struct, re, sys, shutil, os
META='/home/user/work/uma719_global-metadata.dat'
DUMP1='/home/user/work/re/xf8410_uma-il2cpp-dump/data_cs/dump_cs_001.bin'
DUMP2='/home/user/work/re/xf8410_uma-il2cpp-dump/data_cs/dump_cs_002.bin'

def enc_compressed_int(v):
    # Unity ReadCompressedInt32 inverse (zigzag).
    if v == -2**31:
        return b'\xff'
    u = ((-v - 1) << 1 | 1) if v < 0 else (v << 1)
    if u < 128:
        return bytes([u])
    if u < 0x4000:
        return bytes([0x80 | (u >> 8), u & 0xff])
    if u < 0x40000000:
        return bytes([0xC0 | (u >> 24), (u >> 16) & 0xff, (u >> 8) & 0xff, u & 0xff])
    return b'\xf0' + struct.pack('<I', u)

def parse_dump_enums():
    raw=(open(DUMP1,'rb').read()+open(DUMP2,'rb').read()).decode('utf8','replace')
    enums={}
    for m in re.finditer(r'public enum ([\w`<>]+)\s*\n\{(.*?)\n\}', raw, re.S):
        name, body = m.group(1), m.group(2)
        pre = raw[max(0,m.start()-300):m.start()]
        nsm = None
        for nm in re.finditer(r'// Namespace: ([^\n]*)', pre):
            nsm = nm.group(1).strip()
        ns = nsm or ''
        consts = {}
        for cm in re.finditer(r'public const [^\n;=]+?\s(\w+)\s*=\s*(-?\d+)\s*;', body):
            consts[cm.group(1)] = int(cm.group(2))
        enums.setdefault(name, []).append((ns, consts))
    return enums

def main():
    b=bytearray(open(META,'rb').read())
    sec=struct.unpack_from('<58I',b,8)
    def S(idx): return sec[2*idx],sec[2*idx+1]
    so,ss=S(2); sb=bytes(b[so:so+ss])
    def gs(i):
        e=sb.find(b'\0',i)
        return sb[i:e].decode('utf8','replace')
    to,ts=S(19); fo,fs=S(11)
    nt=ts//88; nf=fs//12
    enums=parse_dump_enums()
    print('dump enum names',len(enums))
    entries=[]; data=bytearray(); matched_types=0; matched_fields=0; missing=[]
    # avoid duplicating existing defaults
    existing_fd = set()
    fdo0,fds0 = S(7)
    if fds0:
        for i in range(fds0//12):
            fi,_,_=struct.unpack_from('<iii',b,fdo0+i*12); existing_fd.add(fi)
    for ti in range(nt):
        o=to+ti*88
        v=struct.unpack_from('<16I8H2I',b,o)
        if not ((v[24]>>1)&1):
            continue
        nm=gs(v[0]); ns=gs(v[1])
        cands=enums.get(nm)
        if not cands: continue
        pick=None
        for cns,c in cands:
            if cns==ns: pick=c; break
        if pick is None: pick=cands[0][1]
        ff=v[8]; fc=v[18]
        if fc<2: continue
        val_type_idx=struct.unpack_from('<III',b,fo+ff*12)[1]
        ok=False
        for k in range(1,fc):
            ni,ty,tok=struct.unpack_from('<III',b,fo+(ff+k)*12)
            fn=gs(ni)
            if fn not in pick:
                missing.append((nm,fn)); continue
            val = pick[fn]
            if val < -2**31 or val > 2**31-1:
                missing.append((nm, fn+'='+str(val))); continue
            gi=ff+k
            if gi in existing_fd: continue
            di=len(data)
            data += enc_compressed_int(val)
            entries.append((gi,val_type_idx,di))
            matched_fields+=1; ok=True
        if ok: matched_types+=1
    if not entries:
        print('no entries'); return
    print('matched enum types',matched_types,'fields',matched_fields,'entries',len(entries),'data bytes',len(data),'missing fields',len(missing))
    if missing[:10]: print('missing sample',missing[:10])
    # align data/table to 4 bytes
    def align4(x): return (x+3)&~3
    fd_off=align4(len(b)); b += b'\0'*(fd_off-len(b))
    fd_bytes=b''.join(struct.pack('<iii',*e) for e in entries)
    b += fd_bytes
    data_off=align4(len(b)); b += b'\0'*(data_off-len(b))
    b += data
    # header section 7 & 8 (offset at 8 + idx*8, size next)
    struct.pack_into('<II',b,8+7*8,fd_off,len(fd_bytes))
    struct.pack_into('<II',b,8+8*8,data_off,len(data))
    shutil.copyfile(META, META+'.pre_enum.bak')
    open(META,'wb').write(b)
    print('wrote',META,len(b),'fd@',hex(fd_off),len(fd_bytes),'data@',hex(data_off),len(data))

if __name__=='__main__': main()
