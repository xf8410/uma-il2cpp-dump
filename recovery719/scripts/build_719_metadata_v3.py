#!/usr/bin/env python3
import sys, os, re, struct, json, time, collections, pickle
sys.path.insert(0,'/home/user/work')
from uma719_lib import Types, Bin
from build_719_metadata import parse_type_block, StrPool, split_top, DUMP1, DUMP2, SECTIONS, HEADER_LEN, MAGIC, VER
OUT_META='/home/user/work/uma719_global-metadata.dat'
OUT_BIN='/home/user/work/uma719_patched.so'
REPORT='/home/user/work/uma719_metadata_report.txt'

def build():
    t_start=time.time()
    print('load Types...',flush=True)
    T=Types(); nm=T.build_name_map()
    order_data=json.load(open('/home/user/work/type_order_v2.json'))
    order_by_name={x['name']:x['order'] for x in order_data}
    gblocks=pickle.load(open('/home/user/work/type_blocks_simple.pkl','rb'))['blocks'] # (g,a,lo,hi)
    mbrec=pickle.load(open('/home/user/work/method_blocks.pkl','rb'))
    mblocks=mbrec['methods'] # md -> (lo,hi)
    S=pickle.load(open('/home/user/work/generics_state.pkl','rb'))
    rt_sig=pickle.load(open('/home/user/work/rt_sig_results.pkl','rb'))
    rt_names_t=rt_sig.get('type_names',{}); rt_names_m=rt_sig.get('method_names',{})
    _oldgp=pickle.load(open('/home/user/work/old_gpnames.pkl','rb'))
    old_type_gp=_oldgp.get('type_gp',{}); old_method_gp=_oldgp.get('method_gp',{})
    rt_field=rt_sig.get('field_types',{}); rt_mret=rt_sig.get('method_rets',{}); rt_mpar=rt_sig.get('method_params',{})
    # Restore Il2CppType.attrs (field/parameter attributes live in low 16 bits of the binary Il2CppType entry).
    from rt_sig_lib import TREES as BIN_TREES
    _by_tree_attrs={}
    for _i,_tr in enumerate(BIN_TREES):
        _d=_by_tree_attrs.setdefault(_tr,{})
        _a=T.bits[_i]&0xffff
        if _a not in _d: _d[_a]=_i
    _attr_stat={'ok':0,'miss':0}
    def with_attrs(ti, attrs):
        if not isinstance(ti,int) or ti<0 or ti>=len(BIN_TREES):
            _attr_stat['miss']+=1; return ti
        attrs=int(attrs)&0xffff
        got=_by_tree_attrs.get(BIN_TREES[ti],{}).get(attrs)
        if got is None:
            _attr_stat['miss']+=1; return ti
        _attr_stat['ok']+=1; return got
    # runtime flags keyed by dump (gtd, field-index), matching build's field indexing
    _R=pickle.load(open('/home/user/work/runtime_classes_full.pkl','rb'))
    _R2G=pickle.load(open('/home/user/work/runtime_to_gtd.pkl','rb'))
    _DT=pickle.load(open('/home/user/work/dump_types.pkl','rb'))
    _rt_field_flags={}
    for _ri,_rx in enumerate(_R):
        _g=_R2G.get(_ri)
        if _g is None or _g>=len(_DT) or _DT[_g]['name']!=_rx['name']: continue
        _df=_DT[_g]['fields']; _rf=_rx['fields']
        if len(_df)==len(_rf) and all(a['name']==b[0] for a,b in zip(_df,_rf)):
            for _fi,_fd in enumerate(_rf): _rt_field_flags[(_g,_fi)]=_fd[3]
        else:
            _dmap={a['name']:_fi for _fi,a in enumerate(_df)}
            for _fd in _rf:
                if _fd[0] in _dmap: _rt_field_flags[(_g,_dmap[_fd[0]])]=_fd[3]
    def _mods_to_field_flags(mods):
        mm=set(mods); fl=0
        if 'public' in mm: fl|=6
        elif 'protected' in mm: fl|=4
        elif 'internal' in mm: fl|=3
        else: fl|=1
        if 'const' in mm: fl|=0x8050
        else:
            if 'static' in mm: fl|=0x10
            if 'readonly' in mm: fl|=0x20
        return fl
    md_ar=S['md_ar']
    tok_known=pickle.load(open('/home/user/work/type_token_known.pkl','rb'))
    maxgp=max(max(hi for _,_,lo,hi in gblocks), max(hi for lo,hi in mblocks.values()))+1
    print('loaded binary types',T.numTypes,'maxgp',maxgp,'gblocks',len(gblocks),'mblocks',len(mblocks),'time',round(time.time()-t_start,1),flush=True)
    obj_ti=T.resolve('Object') or 40330
    raw=open(DUMP1,'rb').read()+open(DUMP2,'rb').read()
    p=raw.find(b'// Dll : '); raw=raw[p:]
    parts=raw.split(b'// Dll : ')
    types=[]
    for bi,blk in enumerate(parts[1:]):
        tb=parse_type_block(blk)
        if tb is None:
            print('BAD BLOCK',bi,blk[:100]); continue
        tb['gtd']=len(types)
        types.append(tb)
    print('parsed types',len(types),'fields',sum(len(t['fields']) for t in types),'methods',sum(len(t['methods']) for t in types),flush=True)
    images=[]; img_idx={}
    for t in types:
        dll=t['dll']
        if dll not in img_idx:
            img_idx[dll]=len(images); images.append({'name':dll,'types':[],'firstType':len(types) if False else 0})
        images[img_idx[dll]]['types'].append(t['gtd'])
    # firstType cumulative
    cur=0
    for im in images:
        im['firstType']=cur; cur+=len(im['types'])
    # binary modules
    binmods={}
    for i in range(99):
        mp=T.bin.rq(0xB469DB8+8*i); nmv=T.bin.rstr(T.bin.rq(mp)); cnt=T.bin.rq(mp+8); pts=T.bin.rq(mp+16)
        binmods[nmv]=(cnt,pts,mp)
    print('images',len(images),'mods',len(binmods),flush=True)
    rcache={}
    _bare_generic={}
    _gblock_by_g={b[0]:b for b in gblocks}
    for _g,_t in enumerate(types):
        _blk=_gblock_by_g.get(_g)
        if _blk and _blk[1]>0 and '`' not in _t['name']:
            _nm=_t['name']; _ar=_blk[1]
            if _nm not in _bare_generic or _ar<_bare_generic[_nm]: _bare_generic[_nm]=_ar
    _bare_re=re.compile(r'(?<![A-Za-z0-9_.`])(?:'+'|'.join(re.escape(x) for x in sorted(_bare_generic,key=len,reverse=True))+r')(?![A-Za-z0-9_`])') if _bare_generic else None
    def _expand_generic_refs(txt, gmap, gp_order):
        if not gp_order: return txt
        s=txt
        # Explicit backtick generic definition references without type args: List`1 -> List`1<Tgid>
        def repl_bt(m):
            token=m.group(1)
            if m.end()<len(s) and s[m.end()]=='<': return token
            try: ar=int(token.rsplit('`',1)[1])
            except Exception: return token
            if 0<ar<=len(gp_order): return token+'<'+','.join(f'T{g}' for g in gp_order[:ar])+'>'
            return token
        s=re.sub(r'([A-Za-z_][A-Za-z0-9_.]*`\d+)', repl_bt, s)
        # Nested generic types (Enumerator etc) are emitted without backtick/type args.
        if _bare_re is not None:
            def repl_bare(m):
                token=m.group(0)
                if m.end()<len(s) and s[m.end()]=='<': return token
                ar=_bare_generic.get(token,0)
                if 0<ar<=len(gp_order): return token+'<'+','.join(f'T{g}' for g in gp_order[:ar])+'>'
                return token
            s=_bare_re.sub(repl_bare, s)
        return s
    def _apply_gp_text(txt, gmap, gp_order=None):
        s=txt
        if gmap:
            for nm,gid in sorted(gmap.items(), key=lambda kv:-len(kv[0])):
                pat=r'(?<![A-Za-z0-9_`])'+re.escape(nm)+r'(?![A-Za-z0-9_])'
                s=re.sub(pat, f'T{gid}', s)
        if gp_order:
            s=_expand_generic_refs(s, gmap, gp_order)
        return s
    def resolve_text(txt,bias_ns,gmap=None,gp_order=None):
        key=(txt, tuple(sorted(gmap.items())) if gmap else None, tuple(gp_order) if gp_order else None)
        if key in rcache: return rcache[key]
        attempt=_apply_gp_text(txt,gmap,gp_order) if (gmap or gp_order) else txt
        try: ti=T.resolve(attempt,bias_ns)
        except Exception: ti=None
        if (ti is None or ti<0 or ti>=T.numTypes) and attempt!=txt:
            try: ti=T.resolve(txt,bias_ns)
            except Exception: ti=None
        if ti is None or ti<0 or ti>=T.numTypes: ti=obj_ti
        rcache[key]=ti; return ti
    # generic container arrays
    gp_blob=[]; gc_blob=[]
    gtd_to_ci={}; md_to_ci={}
    ci=0
    for g,a,lo,hi in sorted(gblocks):
        assert hi-lo+1==a,(g,a,lo,hi)
        gtd_to_ci[g]=ci
        gc_blob.append(struct.pack('<iiii',g,a,0,lo))
        ci+=1
    for md in sorted(mblocks):
        lo,hi=mblocks[md]; a=md_ar[md]
        assert hi-lo+1==a,(md,lo,hi,a)
        md_to_ci[md]=ci
        gc_blob.append(struct.pack('<iiii',md,a,1,lo))
        ci+=1
    print('generic containers',len(gc_blob),'types',len(gtd_to_ci),'methods',len(md_to_ci),flush=True)
    # map global method-def index -> (dump type g, method mi), same ordering used below
    md_to_gmi={}; _seq=0
    for _im in images:
        for _g in order_by_name[_im['name']]:
            _t=types[_g]
            for _mi in range(len(_t['methods'])):
                md_to_gmi[_seq]=(_g,_mi); _seq+=1
    def _type_gmap(g):
        blk=[b for b in gblocks if b[0]==g]
        if not blk: return {}
        _,a,lo,hi=blk[0]
        names=list(old_type_gp.get(g) or rt_names_t.get(g) or [])
        if len(names)!=a:
            if a==1: names=['T']
            else: names=[f'T{k}' for k in range(a)]
        return {nm:lo+k for k,nm in enumerate(names) if nm}
    _type_gmaps={g:_type_gmap(g) for g,_,_,_ in gblocks}
    def _method_gmap(md_global):
        blk=mblocks.get(md_global); gm=md_to_gmi.get(md_global)
        if not blk or not gm: return {}
        lo,hi=blk; a=md_ar.get(md_global,hi-lo+1)
        names=list(old_method_gp.get(gm) or rt_names_m.get(md_global) or [])
        if len(names)!=a:
            names=[f'TM{k}' for k in range(a)]
        out={}
        for k,nm in enumerate(names): out[nm]=lo+k
        return out
    _method_gmaps={md:_method_gmap(md) for md in mblocks}
    # generic parameter rows at global ID index
    pool=StrPool()  # created before gp names so string offsets valid after finalize
    gp_rows=[None]*maxgp
    def fill_gp(start,arity,owner_ci,names=None):
        for k in range(arity):
            gid=start+k
            if gp_rows[gid] is not None: raise Exception(f'dup gp {gid}')
            nm=None
            if names and k < len(names) and names[k]: nm=names[k]
            if not nm: nm=f'T{k}'
            gp_rows[gid]=struct.pack('<iiHHHH',owner_ci,pool.add(nm),0,0,k,0)
    for g,a,lo,hi in sorted(gblocks):
        _nm=old_type_gp.get(g) or rt_names_t.get(g)
        fill_gp(lo,a,gtd_to_ci[g],_nm)
    for md in sorted(mblocks):
        lo,hi=mblocks[md]
        _gm=md_to_gmi.get(md)
        _nm=(old_method_gp.get(_gm) if _gm else None) or rt_names_m.get(md)
        fill_gp(lo,md_ar[md],md_to_ci[md],_nm)
    missing_gp=[i for i,x in enumerate(gp_rows) if x is None]
    if missing_gp: print('WARN unassigned gp rows',len(missing_gp),missing_gp[:10])
    # assign dummy owner0 for missing? shouldn't
    for i in missing_gp: gp_rows[i]=struct.pack('<iiHHHH',0,pool.add(f'U{i}'),0,0,0,0)
    gp_blob=b''.join(gp_rows)
    # precompute fields in GI order
    td_kind={i:t['kind'] for i,t in enumerate(types)}
    def _find_def(ns_,name_):
        for ii,tt in enumerate(types):
            if tt['ns']==ns_ and tt['name']==name_: return ii
        return -1
    enum_ti=T.def_to_ti.get(_find_def('System','Enum'),obj_ti)
    valuetype_ti=T.def_to_ti.get(_find_def('System','ValueType'),obj_ti)
    fields_blob=[]; params_blob=[]; methods_blob=[]; types_blob=[]; ifaces_blob=[]
    field_cursor=0; field_tok=1; iface_cursor=0; method_cursor=0
    fstart_arr={}
    for ti,t in enumerate(types):
        fstart_arr[ti]=field_cursor
        for fi,f in enumerate(t['fields']):
            fti=rt_field.get((ti,fi))
            if fti is None: fti=resolve_text(f['type'],t['ns'],_type_gmaps.get(ti),list(_type_gmaps.get(ti,{}).values()))
            ffl=_rt_field_flags.get((ti,fi))
            if ffl is None: ffl=_mods_to_field_flags(f.get('mods',set()))
            fti=with_attrs(fti,ffl)
            fields_blob.append(struct.pack('<iiI',pool.add(f['name']),fti,field_tok)); field_tok+=1; field_cursor+=1
    # methods in true image/type preorder order
    mstart_arr={}; mtok_arr={}; image_method_base={}; gm_to_md={}
    total_methods=sum(len(t['methods']) for t in types)
    method_mismatch_md=[]; generic_method_at=0
    for im in images:
        dll=im['name']; order=order_by_name[dll]
        # verify order has all method-bearing types once
        om=set(order)
        miss=[g for g in im['types'] if len(types[g]['methods'])>0 and g not in om]
        if miss: print('WARN order missing method types',dll,len(miss),miss[:5])
        image_method_base[dll]=method_cursor
        local_seq=0
        cnt_bin=binmods[dll][0]
        for g in order:
            t=types[g]; mc=len(t['methods'])
            if mc==0: continue
            mstart_arr[g]=method_cursor
            for mi,m in enumerate(t['methods']):
                md_global=method_cursor
                gm_to_md[(g,mi)]=md_global
                pstart=len(params_blob)
                _all_gmap=dict(_type_gmaps.get(g,{})); _all_gmap.update(_method_gmaps.get(md_global,{}))
                _all_gp_order=list(_type_gmaps.get(g,{}).values())+list(_method_gmaps.get(md_global,{}).values())
                for pi,pitem in enumerate(m['params']):
                    ptype,pname=pitem[0],pitem[1]; pattr=pitem[2] if len(pitem)>2 else 0
                    pti=rt_mpar.get((md_global,pi))
                    if pti is None: pti=resolve_text(ptype,t['ns'],_all_gmap,_all_gp_order)
                    pti=with_attrs(pti,pattr)
                    params_blob.append(struct.pack('<iIi',pool.add(pname),pattr,pti))
                local_seq+=1
                gci=-1
                if md_global in md_to_ci:
                    gci=md_to_ci[md_global]; generic_method_at+=1
                    # sanity: block len matches md_ar
                    if md_ar[md_global]!=mblocks[md_global][1]-mblocks[md_global][0]+1:
                        method_mismatch_md.append(md_global)
                # flags
                fl=0; mm=set(m['mods'])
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
                if m['name'] in ('.ctor','.cctor'): fl|=0x0800|0x1000
                elif m['name'].startswith(('get_','set_','add_','remove_')): fl|=0x0800
                reti=rt_mret.get(md_global)
                if reti is None: reti=resolve_text(m['ret'],t['ns'],_all_gmap,_all_gp_order)
                reti=with_attrs(reti,0)
                tok=0x06000000 | (local_seq & 0xFFFFFF)
                methods_blob.append(struct.pack('<iiiiiiiHHHH',pool.add(m['name']),g,reti,0,pstart,gci,tok,fl,0,0,len(m['params'])&0xFFFF))
                mtok_arr[(g,mi)]=tok
                method_cursor+=1
        if local_seq!=cnt_bin:
            print('WARN image method count mismatch',dll,local_seq,cnt_bin)
    print('methods built',method_cursor,'total expected',total_methods,'generic_method_at',generic_method_at,'expected generic md',len(md_to_ci),'mismatch',len(method_mismatch_md),'attrs',_attr_stat,flush=True)
    # types defs GI order
    for ti,t in enumerate(types):
        ns=t['ns']; name=t['name']; kind=t['kind']; mods=t['mods']
        fstart=fstart_arr[ti]; mstart=mstart_arr.get(ti,0)
        if len(t['methods'])==0: mstart=method_cursor # or 0? firstMethod for zero-method irrelevant; use 0? safer approximate current cursor? Cpp2IL iterate MethodCount0; use 0 maybe; keep field needs valid start
        if len(t['fields'])==0: pass
        byval=T.def_to_ti.get(ti)
        if byval is None: byval=obj_ti
        parent=-1; iface_tis=[]
        for bitem in t['bases']:
            try: pti=T.resolve(bitem,ns) if bitem else None
            except Exception: pti=None
            if pti is None: continue
            k=T.kind[pti] if 0<=pti<T.numTypes else 0
            kd=None
            if k in (17,18):
                d=T.dp[pti]&0xffffffff; kd=td_kind.get(d)
            elif k in (21,):
                kd='class'
            if kd in ('class','struct','enum') and parent==-1 and kind!='interface': parent=pti
            else: iface_tis.append(pti)
        if parent==-1 and kind=='enum': parent=enum_ti
        elif parent==-1 and kind=='struct': parent=valuetype_ti
        elif parent==-1 and kind=='class' and not (ns=='System' and name in ('Object','ValueType','Enum')): parent=obj_ti
        istart=-1; icount=0
        if iface_tis:
            istart=iface_cursor
            for pti in iface_tis:
                ifaces_blob.append(struct.pack('<i',pti)); iface_cursor+=1; icount+=1
        flags=0
        if 'public' in mods.split(): flags|=1
        if 'sealed' in mods.split(): flags|=0x100
        if 'abstract' in mods.split() or 'static' in mods.split() or kind=='interface': flags|=0x80
        if kind=='interface': flags|=0x20
        if kind=='enum': flags|=0x100
        bitfield=(1 if kind in ('struct','enum') else 0)|(2 if kind=='enum' else 0)
        gci=gtd_to_ci.get(ti,-1)
        row=tok_known.get(ti)
        tok=(0x02000000|(row&0xFFFFFF)) if row else (0x7F000000|(ti&0xFFFFFF))
        types_blob.append(struct.pack('<iiiiiiiiiiiiiiiiHHHHHHHHII',
            pool.add(name),pool.add(ns),byval,tok if False else -1,parent,-1,gci,
            flags,fstart,mstart,-1,-1,-1,istart,-1,-1,
            len(t['methods'])&0xFFFF,0,len(t['fields'])&0xFFFF,0,0,0,icount,0,
            bitfield,tok))
    # images + assemblies
    images_blob=[]; asm_blob=[]
    for im_i,im in enumerate(images):
        images_blob.append(struct.pack('<iiiiiiiiii',pool.add(im['name']),im_i,im['firstType'],len(im['types']),-1,0,-1,0,0,0))
        aname=im['name'][:-4] if im['name'].endswith('.dll') else im['name']
        asm_blob.append(struct.pack('<iiiiiiiiiiiiiiQ',im_i,0,-1,0,pool.add(aname),pool.add(''),-1,0x8004,0,0,0,0,0,0,0))
    strings=bytes(pool.buf)
    blobs={'string':strings,'methods':b''.join(methods_blob),'parameters':b''.join(params_blob),'fields':b''.join(fields_blob),'genericParameters':gp_blob,'genericContainers':b''.join(gc_blob),'interfaces':b''.join(ifaces_blob),'typeDefinitions':b''.join(types_blob),'images':b''.join(images_blob),'assemblies':b''.join(asm_blob)}
    out=bytearray(HEADER_LEN); pairs=[]
    for nmsec in SECTIONS:
        data=blobs.get(nmsec,b'')
        if len(data)==0: pairs.append((None,0))
        else:
            off=len(out); out+=data
            while len(out)%4: out.append(0)
            pairs.append((off,len(data)))
    zp=len(out); out+=b'\x00'*512
    pairs=[(zp if o is None else o,sz) for o,sz in pairs]
    hdr=struct.pack('<Ii',MAGIC,VER)+b''.join(struct.pack('<ii',o,sz) for o,sz in pairs)
    out[:HEADER_LEN]=hdr
    open(OUT_META,'wb').write(out)
    print('wrote',OUT_META,len(out),flush=True)
    # NOTE: do NOT patch binary method pointers now; original libil2cpp.so is source of truth for Cpp2IL method pointers.
    rep={'types':len(types),'methods':len(methods_blob),'fields':len(fields_blob),'params':len(params_blob),'images':len(images),'sections':dict(zip(SECTIONS,pairs)),'maxgp':maxgp,'gcontainers':len(gc_blob),'gtype_containers':len(gtd_to_ci),'gmethod_containers':len(md_to_ci),'generic_method_at':generic_method_at}
    json.dump(rep,open(REPORT,'w'),indent=1)
    print('done time',round(time.time()-t_start,1))
if __name__=='__main__': build()
