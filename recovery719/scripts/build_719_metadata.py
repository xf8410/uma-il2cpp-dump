#!/usr/bin/env python3
import sys, os, re, struct, json, time, collections
sys.path.insert(0,'/home/user/work')
from uma719_lib import Types, Bin

DUMP1='/home/user/work/re/xf8410_uma-il2cpp-dump/data_cs/dump_cs_001.bin'
DUMP2='/home/user/work/re/xf8410_uma-il2cpp-dump/data_cs/dump_cs_002.bin'
OUT_META='/home/user/work/uma719_global-metadata.dat'
OUT_BIN='/home/user/work/uma719_patched.so'
REPORT='/home/user/work/uma719_metadata_report.txt'

MAGIC=0xFAB11BAF
VER=31
SECTIONS=["stringLiteral","stringLiteralData","string","events","properties","methods","parameterDefaultValues","fieldDefaultValues","fieldAndParameterDefaultValueData","fieldMarshaledSizes","parameters","fields","genericParameters","genericParameterConstraints","genericContainers","nestedTypes","interfaces","vtableMethods","interfaceOffsets","typeDefinitions","images","assemblies","fieldRefs","referencedAssemblies","attributeData","attributeDataRange","unresolvedIndirectCallParameterTypes","unresolvedIndirectCallParameterRanges","windowsRuntimeTypeNames","windowsRuntimeStrings","exportedTypeDefinitions"]
HEADER_LEN=8+8*len(SECTIONS)

class StrPool:
    def __init__(self):
        self.buf=bytearray(b'\x00'); self.idx={'':0}
    def add(self,s):
        s=s or ''
        if s in self.idx: return self.idx[s]
        off=len(self.buf); self.buf+=s.encode('utf-8','replace')+b'\x00'; self.idx[s]=off; return off

def split_top(s, sep=','):
    out=[]; d_ang=d_par=d_br=0; cur=''
    for ch in s:
        if ch=='<': d_ang+=1
        elif ch=='>': d_ang=max(0,d_ang-1)
        elif ch=='(': d_par+=1
        elif ch==')': d_par=max(0,d_par-1)
        elif ch=='[': d_br+=1
        elif ch==']': d_br=max(0,d_br-1)
        if ch==sep and d_ang==0 and d_par==0 and d_br==0:
            out.append(cur); cur=''
        else: cur+=ch
    if cur or out: out.append(cur)
    return out

def parse_type_block(blk):
    lines=blk.split(b'\n')
    dll=lines[0].strip().decode('utf-8','replace')
    ns=''; decl=None; decl_idx=None
    for idx,l in enumerate(lines[1:],start=1):
        s=l.decode('utf-8','replace').strip()
        if not s: continue
        if s.startswith('// Namespace:'):
            ns=s.split(':',1)[1].strip(); continue
        if s.startswith('//'): continue
        if s.startswith('['): continue
        if s.startswith('{') or s.startswith('}'): continue
        if re.search(r'\b(class|struct|interface|enum)\b',s):
            decl=s; decl_idx=idx; break
    if decl is None:
        return None
    m=re.search(r'\b(class|struct|interface|enum)\s+([^\s:]+)',decl)
    if not m:
        return None
    kind=m.group(1); name=m.group(2)
    # base/interface list after colon outside generics
    base_part=''
    colon=decl.find(':')
    if colon>=0:
        base_part=decl[colon+1:].strip()
    base_items=[x.strip() for x in split_top(base_part) if x.strip()]
    # modifiers before kind
    mods=decl[:m.start()].strip()
    fields=[]; methods=[]; section=None
    i=decl_idx+1
    while i < len(lines):
        s=lines[i].decode('utf-8','replace')
        st=s.strip()
        if st=='}': break
        if st.startswith('// Fields'): section='fields'; i+=1; continue
        if st.startswith('// Properties'): section='props'; i+=1; continue
        if st.startswith('// Events'): section='events'; i+=1; continue
        if st.startswith('// Methods'): section='methods'; i+=1; continue
        if st.startswith('// RVA:'):
            mr=re.search(r'RVA:\s*(0x[0-9a-fA-F]*)', st)
            rva=int(mr.group(1),16) if mr and len(mr.group(1))>2 else 0
            # next non-empty non-comment line is method decl
            j=i+1
            while j<len(lines) and (not lines[j].strip() or lines[j].decode('utf-8','replace').strip().startswith('//')):
                j+=1
            if j<len(lines):
                mline=lines[j].decode('utf-8','replace').strip()
                # parse method
                pm=parse_method(mline)
                if pm: pm['rva']=rva; methods.append(pm)
                i=j+1; continue
            i+=1; continue
        if section=='fields' and st and not st.startswith('//'):
            f=parse_field(st)
            if f: fields.append(f)
        i+=1
    return {'dll':dll,'ns':ns,'name':name,'kind':kind,'mods':mods,'bases':base_items,'fields':fields,'methods':methods,'decl':decl}

METHOD_MODS={'public','private','protected','internal','static','virtual','abstract','override','sealed','new','extern','unsafe','readonly','volatile','final','async','partial','const','fixed','initonly'}
def strip_mods(s):
    toks=s.strip().split()
    k=0
    while k<len(toks) and toks[k] in METHOD_MODS: k+=1
    return ' '.join(toks[k:])

def parse_method(line):
    sig=line.strip()
    if sig.endswith('{ }'): sig=sig[:-3].rstrip()
    if not sig.endswith(')'): return None
    depth=0; op=None
    for j in range(len(sig)-1,-1,-1):
        ch=sig[j]
        if ch==')': depth+=1
        elif ch=='(':
            depth-=1
            if depth==0: op=j; break
    if op is None: return None
    params_str=sig[op+1:-1]
    pre=sig[:op].rstrip()
    # find name start: scan right-to-left until whitespace at angle depth 0
    ang=0; k=len(pre)-1; name_start=0
    while k>=0:
        ch=pre[k]
        if ch=='>': ang+=1
        elif ch=='<': ang=max(0,ang-1)
        elif ch.isspace() and ang==0:
            name_start=k+1; break
        k-=1
    else:
        name_start=0
    name=pre[name_start:].strip()
    ret_raw=pre[:name_start].strip()
    ret=strip_mods(ret_raw) if ret_raw else 'Void'
    # modifiers in pre
    mod_tokens=ret_raw.split()
    mods=[t for t in mod_tokens if t in METHOD_MODS]
    # params
    params=[]
    if params_str.strip():
        for part in split_top(params_str):
            p=part.strip()
            if not p: continue
            # capture ref/out/in/params tokens; preserve ref/out/in as byref marker + parameter attr
            ptoks=p.split()
            want_byref=False; pattr=0
            while ptoks and ptoks[0] in ('ref','out','in','params'):
                if ptoks[0] in ('ref','out','in'): want_byref=True
                if ptoks[0]=='out': pattr|=2
                elif ptoks[0]=='in': pattr|=1
                ptoks=ptoks[1:]
            if not ptoks: continue
            if len(ptoks)==1:
                ptype=ptoks[0]; pname=''
            else:
                pname=ptoks[-1]; ptype=' '.join(ptoks[:-1])
            if want_byref: ptype=ptype+'&'
            params.append((ptype,pname,pattr))
    return {'name':name,'ret':ret,'params':params,'mods':mods}

def parse_field(st):
    s=st
    # remove comment
    if '//' in s:
        s=s.split('//',1)[0].strip()
    s=s.rstrip(';').strip()
    # remove const/enum initializer
    if '=' in s:
        s=s.split('=',1)[0].strip()
    toks=s.split()
    if not toks: return None
    name=toks[-1]
    # type = tokens between modifiers and name
    k=0
    fmods=set()
    FIELD_MODS={'public','private','protected','internal','static','readonly','const','volatile','new','unsafe','fixed','enum','value__'}
    while k<len(toks)-1 and toks[k] in FIELD_MODS and toks[k]!='enum':
        fmods.add(toks[k]); k+=1
    typ=' '.join(toks[k:-1]).strip()
    if not typ: typ='Object'
    return {'name':name,'type':typ,'mods':fmods}

def build():
    t_start=time.time()
    T=Types(); nm=T.build_name_map()
    maxgp=0
    for _i in range(T.numTypes):
        if T.kind[_i] in (19,30): maxgp=max(maxgp,T.dp[_i]+1)
    print('loaded binary types',T.numTypes,'names',len(nm),'maxgp',maxgp,'time',round(time.time()-t_start,1),flush=True)
    # object fallback type index
    obj_ti=T.resolve('Object') or 40330
    # read dump
    raw=open(DUMP1,'rb').read()+open(DUMP2,'rb').read()
    p=raw.find(b'// Dll : ')
    raw=raw[p:]
    parts=raw.split(b'// Dll : ')
    print('blocks',len(parts)-1,flush=True)
    types=[]
    for bi,blk in enumerate(parts[1:]):
        tb=parse_type_block(blk)
        if tb is None:
            print('BAD BLOCK',bi,blk[:100]); continue
        types.append(tb)
    print('parsed types',len(types),'fields',sum(len(t['fields']) for t in types),'methods',sum(len(t['methods']) for t in types),flush=True)
    # image order and local method indices
    images=[]; img_idx={}
    for t in types:
        dll=t['dll']
        if dll not in img_idx:
            img_idx[dll]=len(images); images.append({'name':dll,'types':[]})
        images[img_idx[dll]]['types'].append(t)
    # check methods per image vs binary module counts
    binmods={}
    for i in range(99):
        mp=T.bin.rq(0xB469DB8+8*i); nmv=T.bin.rstr(T.bin.rq(mp)); cnt=T.bin.rq(mp+8); pts=T.bin.rq(mp+16)
        binmods[nmv]=(cnt,pts,mp)
    mism=[]
    for im in images:
        mc=len(im['types']); mcount=sum(len(t['methods']) for t in im['types'])
        bc=binmods.get(im['name'],(0,0,0))[0]
        if bc!=mcount: mism.append((im['name'],bc,mcount))
    print('images',len(images),'method count mism',len(mism),mism[:5],flush=True)
    # resolve cache
    rcache={}
    def resolve_text(txt,bias_ns):
        key=txt
        if key in rcache: return rcache[key]
        try: ti=T.resolve(txt,bias_ns)
        except Exception: ti=None
        if ti is None or ti<0 or ti>=T.numTypes: ti=obj_ti
        rcache[key]=ti; return ti
    # offset arrays + string pool
    pool=StrPool()
    fields_blob=[]; methods_blob=[]; params_blob=[]; types_blob=[]; ifaces_blob=[]
    field_cursor=0; method_cursor=0; iface_cursor=0
    field_tok=1; method_tok=1
    # local method seq per image; patch map image->list rva
    img_local={}
    for im in images: im['firstType']=len(im.get('types',[])) # placeholder
    type_index_map={}
    # assign global type indices by dump order
    gtd=0
    for im in images:
        im['firstType']=gtd
        for t in im['types']:
            t['gtd']=gtd; gtd+=1
    # parent map td->kind
    td_kind={i:t['kind'] for i,t in enumerate(types)}
    obj_td_ti=obj_ti
    def _find_def(ns_, name_):
        for ii, tt in enumerate(types):
            if tt['ns'] == ns_ and tt['name'] == name_: return ii
        return -1
    enum_ti = T.def_to_ti.get(_find_def('System', 'Enum'), obj_ti)
    valuetype_ti = T.def_to_ti.get(_find_def('System', 'ValueType'), obj_ti)
    for ti,t in enumerate(types):
        ns=t['ns']; name=t['name']; kind=t['kind']; mods=t['mods']
        # method local seq & patch list
        im=images[img_idx[t['dll']]]
        rvalist=im.setdefault('rvas',[])
        # fields
        fstart=field_cursor
        for f in t['fields']:
            fti=resolve_text(f['type'],ns)
            fields_blob.append(struct.pack('<iiI',pool.add(f['name']),fti,field_tok)); field_tok+=1; field_cursor+=1
        # methods
        mstart=method_cursor
        for m in t['methods']:
            pstart=len(params_blob)
            for pitem in m['params']:
                ptype,pname = pitem[0], pitem[1]
                pattr = pitem[2] if len(pitem)>2 else 0
                pti=resolve_text(ptype,ns)
                params_blob.append(struct.pack('<iIi',pool.add(pname),pattr,pti))
            # local method token
            local_idx=len(rvalist)+1
            rvalist.append(m.get('rva',0))
            # flags
            fl=0
            mm=set(m['mods'])
            if 'public' in mm: fl|=6
            elif 'private' in mm: fl|=1
            elif 'protected' in mm: fl|=4
            elif 'internal' in mm: fl|=3
            else: fl|=6
            if 'static' in mm: fl|=0x10
            if 'virtual' in mm: fl|=0x40
            if 'abstract' in mm: fl|=0x400
            if 'sealed' in mm: fl|=0x20
            if 'override' in mm: fl|=0x40
            if 'extern' in mm: fl|=0x2000
            if m['name'] in ('.ctor', '.cctor'):
                fl |= 0x0800 | 0x1000
            elif m['name'].startswith('get_') or m['name'].startswith('set_') or m['name'].startswith('add_') or m['name'].startswith('remove_'):
                fl |= 0x0800
            reti=resolve_text(m['ret'],ns)
            gci=0 if method_cursor==0 else -1
            methods_blob.append(struct.pack('<iiiiiiiHHHH',pool.add(m['name']),ti,reti,0,pstart,gci,0x06000000|(local_idx & 0xFFFFFF),fl,0,0,len(m['params']) & 0xFFFF))
            method_cursor+=1
        # type def
        # byval type index
        byval=T.def_to_ti.get(ti)
        if byval is None: byval=obj_ti
        # parent + interfaces
        parent=-1; iface_tis=[]
        for bitem in t['bases']:
            try: pti=T.resolve(bitem,ns) if bitem else None
            except Exception: pti=None
            if pti is None: continue
            k=T.kind[pti] if 0<=pti<T.numTypes else 0
            kd=None
            if k in (17,18):
                d=T.dp[pti] & 0xffffffff
                kd=td_kind.get(d)
            elif k in (21,):
                # genericinst: use base typeDef kind unknown; treat as class
                kd='class'
            if kd in ('class','struct','enum') and parent==-1 and kind!='interface':
                parent=pti
            else:
                iface_tis.append(pti)
        if parent==-1 and kind=='enum':
            parent=enum_ti
        elif parent==-1 and kind=='struct':
            parent=valuetype_ti
        elif parent==-1 and kind=='class' and not (ns=='System' and name in ('Object','ValueType','Enum')):
            parent=obj_ti
        istart=-1; icount=0
        if iface_tis:
            istart=iface_cursor
            for pti in iface_tis:
                ifaces_blob.append(struct.pack('<i',pti)); iface_cursor+=1; icount+=1
        # flags
        flags=0
        if 'public' in mods.split(): flags|=1
        if 'sealed' in mods.split(): flags|=0x100
        if 'abstract' in mods.split() or 'static' in mods.split() or kind=='interface': flags|=0x80
        if kind=='interface': flags|=0x20
        if kind=='enum': flags|=0x100
        bitfield=(1 if kind in ('struct','enum') else 0) | (2 if kind=='enum' else 0)
        types_blob.append(struct.pack('<iiiiiiiiiiiiiiiiHHHHHHHHII',
            pool.add(name),pool.add(ns),byval,-1,parent,-1,-1,
            flags,fstart,mstart,-1,-1,-1,istart,-1,-1,
            len(t['methods'])&0xFFFF,0,len(t['fields'])&0xFFFF,0,0,0,icount,0,
            bitfield,0x02000001+ti))
    print('built blobs: types',len(types_blob),'methods',len(methods_blob),'fields',len(fields_blob),'params',len(params_blob),'ifaces',len(ifaces_blob),'time',round(time.time()-t_start,1),flush=True)
    # images + assemblies
    images_blob=[]; asm_blob=[]
    for im_i,im in enumerate(images):
        images_blob.append(struct.pack('<iiiiiiiiii',pool.add(im['name']),im_i,im['firstType'],len(im['types']),-1,0,-1,0,0,0))
        # assembly struct: imageIndex, token, refStart, refCount, name(4), culture(4), publicKey(4), hash_alg(4), hash_len(4), flags(4), major..revision(16), publicKeyToken(8)
        aname=im['name']
        if aname.endswith('.dll'): aname=aname[:-4]
        asm_blob.append(struct.pack('<iiiiiiiiiiiiiiQ',im_i,0,-1,0,pool.add(aname),pool.add(''),-1,0x8004,0,0,0,0,0,0,0))
    # generic parameters section: allocate max index+1, all owned by synthetic container 0 (method 0)
    gp_blob=[]
    for i in range(maxgp):
        gp_blob.append(struct.pack('<iiHHHH',0,pool.add(f'T{i}'),0,0,i&0xFFFF,0))
    gc_blob=[struct.pack('<iiii',0,maxgp,1,0)] if maxgp>0 else []
    # finalize strings after all pool.add (image/asm/gp names!)
    strings=bytes(pool.buf)
    blobs={
        'string':strings,
        'methods':b''.join(methods_blob),
        'parameters':b''.join(params_blob),
        'fields':b''.join(fields_blob),
        'genericParameters':b''.join(gp_blob),
        'genericContainers':b''.join(gc_blob),
        'interfaces':b''.join(ifaces_blob),
        'typeDefinitions':b''.join(types_blob),
        'images':b''.join(images_blob),
        'assemblies':b''.join(asm_blob),
    }
    # build header+blobs
    out=bytearray(HEADER_LEN); pairs=[]
    for nmsec in SECTIONS:
        data=blobs.get(nmsec,b'')
        if len(data)==0:
            pairs.append((None,0))
        else:
            off=len(out); out+=data
            while len(out)%4: out.append(0)
            pairs.append((off,len(data)))
    zp=len(out); out+=b'\x00'*512
    pairs=[(zp if o is None else o,sz) for o,sz in pairs]
    hdr=struct.pack('<Ii',MAGIC,VER)+b''.join(struct.pack('<ii',o,sz) for o,sz in pairs)
    out[:HEADER_LEN]=hdr
    open(OUT_META,'wb').write(out)
    print('wrote',OUT_META,len(out),'bytes',flush=True)
    # patch binary method pointer arrays
    bb=bytearray(open(T.bin.b and '/home/user/work/re/android719/lib/arm64-v8a/libil2cpp.so','rb').read())
    patched=0; zero=0; badrange=0
    for im in images:
        cnt,pts,mp=binmods[im['name']]
        rvas=im['rvas']
        if len(rvas)!=cnt:
            print('WARN rva count mismatch',im['name'],len(rvas),cnt); continue
        o=T.bin.va2off(pts)
        if o is None:
            print('WARN pts unmapped',im['name'],hex(pts)); continue
        for j,rva in enumerate(rvas):
            struct.pack_into('<Q',bb,o+8*j,rva)
            patched+=1
            if rva==0: zero+=1
    open(OUT_BIN,'wb').write(bb)
    print('patched binary',OUT_BIN,'slots',patched,'zero',zero,flush=True)
    # report
    rep={'types':len(types),'methods':len(methods_blob),'fields':len(fields_blob),'params':len(params_blob),'images':len(images),'sections':dict(zip(SECTIONS,pairs)),'resolve_cache':len(rcache),'resolve_fail_placeholder':sum(1 for v in rcache.values() if v==obj_ti),'maxgp':maxgp}
    json.dump(rep,open(REPORT,'w'),indent=1)
    print('done time',round(time.time()-t_start,1))

if __name__=='__main__':
    build()
