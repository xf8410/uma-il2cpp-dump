import struct, json, os, re, collections
from functools import lru_cache

SO='/home/user/work/re/android719/lib/arm64-v8a/libil2cpp.so'
RELCACHE='/home/user/work/re/reloc719.json'
TYPESDUMP='/home/user/work/re/types_dump719.json'

class Bin:
    def __init__(self, path=SO):
        self.b=open(path,'rb').read()
        b=self.b
        e_phoff=struct.unpack_from('<Q',b,0x20)[0]; e_phentsize=struct.unpack_from('<H',b,0x36)[0]; e_phnum=struct.unpack_from('<H',b,0x38)[0]
        self.segs=[]
        for i in range(e_phnum):
            o=e_phoff+i*e_phentsize; pt,pf,po,pv,pp,pfz,pm,pa=struct.unpack_from('<IIQQQQQQ',b,o)
            if pt==1: self.segs.append((po,pv,pfz))
        if os.path.exists(RELCACHE):
            self.add={int(k):v for k,v in json.load(open(RELCACHE)).items()}
        else:
            shoff=struct.unpack_from('<Q',b,0x28)[0]; shentsize=struct.unpack_from('<H',b,0x3a)[0]; shnum=struct.unpack_from('<H',b,0x3c)[0]; shstrndx=struct.unpack_from('<H',b,0x3e)[0]
            shstr_off=struct.unpack_from('<IIQQQQIIQQ',b,shoff+shstrndx*shentsize)[4]; smap={}
            for i in range(shnum):
                o=shoff+i*shentsize; name,typ,flags,addr,off,size,link,info,align,entsize=struct.unpack_from('<IIQQQQIIQQ',b,o)
                e=b.find(b'\0',shstr_off+name); smap[b[shstr_off+name:e].decode()]=(addr,off,size)
            reloff=smap['.rela.dyn'][1]; n=smap['.rela.dyn'][2]//24; self.add={}
            for i in range(n):
                off,info,ad=struct.unpack_from('<QQq',b,reloff+i*24)
                if (info&0xffffffff)==0x403: self.add[off]=ad & 0xffffffffffffffff
            json.dump({str(k):v for k,v in self.add.items()},open(RELCACHE,'w'))
    def va2off(self,va):
        for off,v,f in self.segs:
            if v<=va<v+f: return off+va-v
        return None
    def rq(self,va):
        if va in self.add: return self.add[va]
        o=self.va2off(va)
        return struct.unpack_from('<Q',self.b,o)[0] if o is not None else 0
    def rd32(self,va):
        o=self.va2off(va)
        return struct.unpack_from('<I',self.b,o)[0] if o is not None else 0
    def rstr(self,va):
        o=self.va2off(va)
        if o is None: return ''
        e=self.b.find(b'\0',o,o+300)
        return self.b[o:e].decode('utf-8','replace')

TYPE_ENUM={1:'void',2:'bool',3:'char',4:'sbyte',5:'byte',6:'short',7:'ushort',8:'int',9:'uint',10:'long',11:'ulong',12:'float',13:'double',14:'string',15:'ptr',16:'byref',17:'valuetype',18:'class',19:'var',20:'array',21:'genericinst',22:'typedbyref',24:'intptr',25:'uintptr',27:'fnptr',28:'object',29:'szarray',30:'mvar',31:'cmod_reqd',32:'cmod_opt'}

PRIM_NAMES={1:'System.Void',2:'System.Boolean',3:'System.Char',4:'System.SByte',5:'System.Byte',6:'System.Int16',7:'System.UInt16',8:'System.Int32',9:'System.UInt32',10:'System.Int64',11:'System.UInt64',12:'System.Single',13:'System.Double',14:'System.String',22:'System.TypedReference',24:'System.IntPtr',25:'System.UIntPtr',28:'System.Object'}

class Types:
    def __init__(self, binobj=None, types_meta=None):
        self.bin=binobj or Bin()
        if types_meta is None:
            types_meta=json.load(open(TYPESDUMP))
        self.type_meta=types_meta # list [dll,ns,name,kind]
        b=self.bin
        MR=0xAF87C10
        self.tlist=b.rq(MR+8*7); self.numTypes=b.rq(MR+8*6)
        self.ptrs=[b.rq(self.tlist+8*i) for i in range(self.numTypes)]
        self.ptridx={p:i for i,p in enumerate(self.ptrs)}
        self.dp=[0]*self.numTypes; self.bits=[0]*self.numTypes; self.kind=[0]*self.numTypes; self.attrs=[0]*self.numTypes
        for i,p in enumerate(self.ptrs):
            self.dp[i]=b.rq(p); self.bits[i]=b.rd32(p+8); self.kind[i]=(self.bits[i]>>16)&0xff; self.attrs[i]=self.bits[i]&0xffff
        # map typeDefIndex -> typeIndex (class/valuetype entries)
        self.def_to_ti={}
        for i,k in enumerate(self.kind):
            if k in (17,18) and ((self.bits[i]>>29)&1)==0:
                td=self.dp[i] & 0xffffffff
                if td not in self.def_to_ti: self.def_to_ti[td]=i
        # primitive type kind -> first non-byref typeIndex (bit29 is byref in v27.2+ layout)
        self.prim_ti={}
        for i,k in enumerate(self.kind):
            if k in PRIM_NAMES and k not in self.prim_ti and ((self.bits[i]>>29)&1)==0: self.prim_ti[k]=i
        # map primitive typedefs (System.Int32 etc) to primitive ti
        prim_by_name={'System.Void':1,'System.Boolean':2,'System.Char':3,'System.SByte':4,'System.Byte':5,'System.Int16':6,'System.UInt16':7,'System.Int32':8,'System.UInt32':9,'System.Int64':10,'System.UInt64':11,'System.Single':12,'System.Double':13,'System.String':14,'System.TypedReference':22,'System.IntPtr':24,'System.UIntPtr':25,'System.Object':28}
        for td,(dll,ns,name,kind) in enumerate(self.type_meta):
            full=ns+'.'+name if ns else name
            if full in prim_by_name and td not in self.def_to_ti:
                k=prim_by_name[full]
                if k in self.prim_ti: self.def_to_ti[td]=self.prim_ti[k]
        self.prim_by_name=prim_by_name
        self._cache={}
        self._namecache={}
        self._busy=set()
        # build typeDef full names
        self.td_full=[]
        for dll,ns,name,kind in self.type_meta:
            self.td_full.append((ns+'.'+name) if ns else name)
        self.simple_map=collections.defaultdict(list)
        self.full_map=collections.defaultdict(list)
        for td,(dll,ns,name,kind) in enumerate(self.type_meta):
            if kind=='interface': continue
            full=self.td_full[td]
            self.full_map[full].append(td); self.simple_map[name].append(td)
            name_s=re.sub(r'`\d+$','',name)
            if name_s!=name: self.simple_map.setdefault(name_s,[]).append(td)
            full_s=re.sub(r'`\d+$','',full)
            if full_s!=full: self.full_map.setdefault(full_s,[]).append(td)
    def type_name_raw(self,i):
        return self._decode(i)
    def _decode(self,i,depth=0):
        if i in self._cache: return self._cache[i]
        if depth>12: return '?'
        if i in self._busy: return '?'
        self._busy.add(i)
        try:
            k=self.kind[i]; d=self.dp[i]; res=None
            if k in PRIM_NAMES:
                res=PRIM_NAMES[k]
            elif k in (17,18):
                td=d & 0xffffffff
                res=self.td_full[td] if td < len(self.td_full) else f'TD{td}'
            elif k in (19,30):
                res=f'T{d}'
            elif k==29: # szarray
                ei=self.ptridx.get(d)
                res=(self._decode(ei,depth+1) if ei is not None else '?')+'[]'
            elif k==15: # ptr
                ei=self.ptridx.get(d)
                res=(self._decode(ei,depth+1) if ei is not None else '?')+'*'
            elif k==16: # byref
                ei=self.ptridx.get(d)
                res=(self._decode(ei,depth+1) if ei is not None else '?')+'&'
            elif k==20: # array
                # Il2CppArrayType at d
                etype=self.bin.rq(d) if d else 0
                ei=self.ptridx.get(etype)
                base=self._decode(ei,depth+1) if ei is not None else '?'
                rank=self.bin.b[self.bin.va2off(d)+8] if self.bin.va2off(d) is not None else 1
                res=base+'['+(','*(max(1,rank)-1))+']'
            elif k==21: # genericinst: data -> Il2CppGenericClass
                cls=d
                if not cls: res='?'
                else:
                    base_ty_ptr=self.bin.rq(cls) # V27TypePointer
                    class_inst_ptr=self.bin.rq(cls+8)
                    base_i=self.ptridx.get(base_ty_ptr)
                    base=self._decode(base_i,depth+1) if base_i is not None else '?'
                    base=re.sub(r'`\d+$','',base)
                    # strip arity suffix after name segment
                    base=re.sub(r'`\d+(?=\.|$)', '', base)
                    args=[]
                    if class_inst_ptr:
                        cnt=self.bin.rq(class_inst_ptr); arr=self.bin.rq(class_inst_ptr+8)
                        for j in range(min(cnt,16)):
                            ap=self.bin.rq(arr+8*j); ai=self.ptridx.get(ap)
                            args.append(self._decode(ai,depth+1) if ai is not None else '?')
                    res=base+'<'+','.join(args)+'>' if args else base
            else:
                res=f'{TYPE_ENUM.get(k,k)}'
            self._cache[i]=res
            return res
        finally:
            self._busy.discard(i)
    def build_name_map(self):
        if self._namecache: return self._namecache
        # decode all types into name -> type index (prefer smaller index, prefer non-generic-def?? first)
        for i in range(self.numTypes):
            nm=self._decode(i)
            if nm not in self._namecache: self._namecache[nm]=i
        return self._namecache
    def norm(self,s):
        # normalize dump type text
        s=s.strip()
        # remove generic parameter weirdness / tuple? leave
        # spaces around commas/angles
        s=re.sub(r'\s+',' ',s)
        s=re.sub(r'\s*,\s*',',',s)
        # map primitives short aliases to full
        alias={'Void':'System.Void','Boolean':'System.Boolean','Char':'System.Char','SByte':'System.SByte','Byte':'System.Byte','Int16':'System.Int16','UInt16':'System.UInt16','Int32':'System.Int32','UInt32':'System.UInt32','Int64':'System.Int64','UInt64':'System.UInt64','Single':'System.Single','Double':'System.Double','String':'System.String','Object':'System.Object','IntPtr':'System.IntPtr','UIntPtr':'System.UIntPtr'}
        # replace tokens not part of dotted names
        def repl(m):
            w=m.group(0)
            return alias.get(w,w)
        s=re.sub(r'(?<![A-Za-z0-9_.`])[A-Za-z_][A-Za-z0-9_]*(?![A-Za-z0-9_`])',repl,s)
        # handles generic arity? no
        return s
    def resolve(self,text,bias_ns=None):
        nm=self.build_name_map()
        s=text.strip()
        want_byref=bool(re.search(r'\b(ref|out|in)\b', s))
        # remove calling-convention keywords
        s=re.sub(r'\b(ref|out|in|params)\s+', '', s)
        s=self.norm(s)
        # handle suffix chains (binary has no explicit byref type entries; drop &)
        suffix=[]
        while True:
            if s.endswith('[]'): suffix.insert(0,'[]'); s=s[:-2]
            elif s.endswith('*'): suffix.insert(0,'*'); s=s[:-1]
            elif s.endswith('&'): suffix.insert(0,'&'); s=s[:-1]
            else: break
        ti=self._resolve_core(s,bias_ns,nm,depth=0)
        if ti is None: return None
        if want_byref:
            ti=self._byref(ti) or ti
        for suf in suffix:
            if suf=='&':
                # byref flag: try find type entry same data with Byref bit (bit29) set, else keep base
                ti=self._byref(ti) or ti
            elif suf=='[]': ti=self._wrap(ti,29)
            elif suf=='*': ti=self._wrap(ti,15)
            if ti is None: return None
        return ti
    def _byref(self,ti):
        if ti is None: return None
        # search entry with same dp and byref bit (bit 29) and same kind; prefer attrs==0
        target_dp=self.dp[ti]; k=self.kind[ti]
        fallback=None
        for i in range(self.numTypes):
            if self.kind[i]==k and self.dp[i]==target_dp and ((self.bits[i]>>29)&1):
                if (self.bits[i]&0xffff)==0: return i
                if fallback is None: fallback=i
        return fallback
    def _resolve_core(self,s,bias_ns,nm,depth=0):
        if depth>8: return None
        s=s.strip()
        if '<' in s and s.endswith('>'):
            p=s.index('<'); base=s[:p]; inner=s[p+1:-1]
            args=[]; d=0; cur=''
            for ch in inner:
                if ch=='<': d+=1
                elif ch=='>': d-=1
                if ch==',' and d==0: args.append(cur); cur=''
                else: cur+=ch
            if cur: args.append(cur)
            # resolve base to full name
            base_td=self._lookup_td(base,bias_ns)
            if base_td is None: return None
            base_full=re.sub(r'`\d+','',self.td_full[base_td])
            arg_names=[]
            for a in args:
                ati=self.resolve(a,bias_ns)
                if ati is None: return None
                arg_names.append(self._decode(ati))
            cand=base_full+'<'+','.join(arg_names)+'>'
            if cand in nm: return nm[cand]
            # try alternative ordering of base full
            for k,v in nm.items():
                if k.startswith(base_full+'<') and k.count(',')==len(args)-1:
                    # compare normalized simple names? skip
                    pass
            return None
        # simple/dotted
        td=self._lookup_td(s,bias_ns)
        if td is not None:
            ti=self.def_to_ti.get(td)
            if ti is not None: return ti
            # maybe primitive typeDef missing mapping? mapped already
        # direct name in decoded names
        if s in nm: return nm[s]
        return None
    def _lookup_td(self,name,bias_ns=None):
        # Prefer a type in the referencing namespace before an exact global-namespace match.
        # e.g. Gallop.ReceViewLegendReplay : RaceViewReplay must resolve to Gallop.RaceViewReplay,
        # not the unrelated global-namespace RaceViewReplay helper class.
        if bias_ns and '.' not in name:
            qualified=bias_ns+'.'+name
            if qualified in self.full_map: return self.full_map[qualified][0]
        # exact full
        if name in self.full_map: return self.full_map[name][0]
        # dotted ending with name: match namespace.name
        if '.' in name:
            for td,full in enumerate(self.td_full):
                if full.endswith('.'+name) or full==name:
                    return td
            # maybe last part simple
            last=name.split('.')[-1]
            if last in self.simple_map: return self.simple_map[last][0]
        # Interfaces are omitted from simple_map (the shortcut assumes value types/classes only);
        # fall back to scanning full names so IEnumerator`1 / IEnumerable`1 resolve.
        interface_match=None
        for td,full in enumerate(self.td_full):
            if full==name or full.endswith('.'+name):
                if not bias_ns or self.type_meta[td][1]==bias_ns:
                    return td
                if interface_match is None: interface_match=td
        if interface_match is not None:
            return interface_match
        cands=self.simple_map.get(name)
        if not cands:
            # maybe name includes namespace? strip generic arity
            name2=re.sub(r'`\d+$','',name)
            cands=self.simple_map.get(name2)
        if cands:
            if bias_ns:
                for td in cands:
                    if self.type_meta[td][1]==bias_ns: return td
            # prefer non-compiler names with existing ti
            for td in cands:
                if td in self.def_to_ti: return td
            return cands[0]
        return None
    def _wrap(self,base_ti,k):
        if base_ti is None: return None
        targetptr=self.ptrs[base_ti]
        for i,kk in enumerate(self.kind):
            if kk==k and self.dp[i]==targetptr and ((self.bits[i]>>29)&1)==0: return i
        return None
    def find_wrapper(self, base_ti, orig_text):
        # try build [] / * / & / [] wrappers from type table by pointer match
        orig=orig_text.strip()
        cur=base_ti
        # parse suffix combos from right, e.g. T[]*, T[][]
        suffix=[]
        s=orig
        while True:
            if s.endswith('[]'): suffix.append(29); s=s[:-2]
            elif s.endswith('*'): suffix.append(15); s=s[:-1]
            elif s.endswith('&'): suffix.append(16); s=s[:-1]
            else: break
        targetptr=self.ptrs[cur]
        for k in reversed(suffix):
            found=None
            for i,kk in enumerate(self.kind):
                if kk==k and self.dp[i]==targetptr and ((self.bits[i]>>29)&1)==0:
                    found=i; break
            if found is None: break
            cur=found; targetptr=self.ptrs[cur]
        return cur
