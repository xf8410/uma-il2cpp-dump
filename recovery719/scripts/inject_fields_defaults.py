#!/usr/bin/env python3
# Inject missing numeric/char/string constants from dump.cs into synthetic metadata fieldDefaultValues.
import struct,re,shutil,ast,math
META='/home/user/work/uma719_global-metadata.dat'
D1='/home/user/work/re/xf8410_uma-il2cpp-dump/data_cs/dump_cs_001.bin'
D2='/home/user/work/re/xf8410_uma-il2cpp-dump/data_cs/dump_cs_002.bin'

def enc_int(v):
    if v == -2**31: return b'\xff'
    u = ((-v - 1) << 1 | 1) if v < 0 else (v << 1)
    if u < 128: return bytes([u])
    if u < 0x4000: return bytes([0x80 | (u >> 8), u & 0xff])
    if u < 0x40000000: return bytes([0xC0 | (u >> 24), (u >> 16) & 0xff, (u >> 8) & 0xff, u & 0xff])
    return b'\xf0' + struct.pack('<I', u & 0xffffffff)

def enc_uint(v):
    if v < 128: return bytes([v])
    if v < 0x4000: return bytes([0x80 | (v >> 8), v & 0xff])
    if v < 0x40000000: return bytes([0xC0 | (v >> 24), (v >> 16) & 0xff, (v >> 8) & 0xff, v & 0xff])
    return b'\xf0' + struct.pack('<I', v & 0xffffffff)

def parse_dump_types():
    raw=(open(D1,'rb').read()+open(D2,'rb').read()).decode('utf8','replace')
    chunks=raw.split('\n// Dll : ')
    out={}
    for ch in chunks[1:]:
        nsm=re.search(r'\n// Namespace: ([^\n]*)',ch)
        ns=(nsm.group(1).strip() if nsm else '')
        tm=re.search(r'\n(?:public |private |internal )?(?:static |sealed |abstract |unsafe )*(?:class|struct|enum) ([\w`<>]+)',ch)
        if not tm: continue
        name=tm.group(1)
        # body fields before // Properties / // Methods
        body=ch.split('// Properties',1)[0]
        consts={}
        for m in re.finditer(r'const\s+([\w`<>\[\],.]+)\s+(\w+)\s*=\s*([^;]+);',body):
            ty,fn,val=m.group(1),m.group(2),m.group(3).strip()
            consts[fn]=(ty,val)
        out.setdefault((ns,name),[]).extend([consts])
    return out

def parse_value(ty,val):
    ty=ty.split('.')[-1]
    if val in ('null','default'): return None
    try:
        if ty=='Boolean': return ('raw', bytes([1 if val.lower()=='true' else 0]))
        if ty=='Char':
            v=int(val,0) if not val.startswith("'") else ord(ast.literal_eval(val))
            return ('raw', struct.pack('<H',v & 0xffff))
        if ty=='SByte': return ('raw', struct.pack('<b',int(val,0)))
        if ty=='Byte': return ('raw', struct.pack('<B',int(val,0)))
        if ty=='Int16': return ('raw', struct.pack('<h',int(val,0)))
        if ty=='UInt16': return ('raw', struct.pack('<H',int(val,0)))
        if ty=='Int32':
            v=int(val,0); return ('raw',enc_int(v))
        if ty=='UInt32':
            v=int(val,0); return ('raw',enc_uint(v))
        if ty=='Int64': return ('raw', struct.pack('<q',int(val,0)))
        if ty=='UInt64': return ('raw', struct.pack('<Q',int(val,0)))
        if ty=='Single':
            s=val.rstrip('fF'); v=float(s); return ('raw', struct.pack('<f',v))
        if ty=='Double': return ('raw', struct.pack('<d',float(val.rstrip('dD'))))
        if ty=='String':
            if not (val.startswith('"') and val.endswith('"')): return None
            s=ast.literal_eval(val).encode('utf8'); return ('raw',enc_int(len(s))+s)
    except Exception:
        return None
    return None

def main():
    b=bytearray(open(META,'rb').read())
    sec=struct.unpack_from('<58I',b,8)
    def S(i): return sec[2*i],sec[2*i+1]
    so,ss=S(2); sb=bytes(b[so:so+ss])
    def gs(i):
        e=sb.find(b'\0',i); return sb[i:e].decode('utf8','replace')
    to,ts=S(19); fo,fs=S(11); fdo,fds=S(7)
    dump=parse_dump_types()
    existing=set()
    if fds:
        for i in range(fds//12):
            fi,_,_=struct.unpack_from('<iii',b,fdo+i*12); existing.add(fi)
    # load current data blob
    dato,dats=S(8); data=bytearray(b[dato:dato+dats]) if dats else bytearray()
    entries=[]
    if fds:
        for i in range(fds//12): entries.append(struct.unpack_from('<iii',b,fdo+i*12))
    added=0; cands=0; missing=[]
    for ti in range(ts//88):
        o=to+ti*88; v=struct.unpack_from('<16I8H2I',b,o)
        nm=gs(v[0]); ns=gs(v[1])
        dl=dump.get((ns,nm))
        if not dl: continue
        consts=dl[0]
        if not consts: continue
        ff=v[8]; fc=v[18]
        for k in range(fc):
            gi=ff+k
            if gi in existing: continue
            ni,ty,tok=struct.unpack_from('<III',b,fo+gi*12)
            fn=gs(ni)
            if fn not in consts: continue
            cty,cval=consts[fn]
            pv=parse_value(cty,cval)
            if pv is None: continue
            cands+=1
            di=len(data); data += pv[1]
            entries.append((gi,ty,di)); existing.add(gi); added+=1
    print('added const defaults',added,'of candidates',cands)
    if not added: return
    def align4(x): return (x+3)&~3
    fd_off=align4(len(b)); b += b'\0'*(fd_off-len(b))
    fd_bytes=b''.join(struct.pack('<iii',*e) for e in entries); b+=fd_bytes
    data_off=align4(len(b)); b += b'\0'*(data_off-len(b)); b+=data
    struct.pack_into('<II',b,8+7*8,fd_off,len(fd_bytes))
    struct.pack_into('<II',b,8+8*8,data_off,len(data))
    shutil.copyfile(META,META+'.pre_fields.bak')
    open(META,'wb').write(b)
    print('wrote',len(b),'fd',len(entries),'data',len(data))
if __name__=='__main__': main()
