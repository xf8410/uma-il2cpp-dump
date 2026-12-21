#!/usr/bin/env python3
import sys, os, re, struct, json, time, pickle
sys.path.insert(0,'/home/user/work')
from uma719_lib import Types
from build_719_metadata import parse_type_block, DUMP1, DUMP2, SECTIONS, HEADER_LEN, MAGIC, VER

META='/home/user/work/uma719_global-metadata.dat'
t0=time.time()
T=Types(); T.build_name_map()
obj_ti=T.resolve('Object') or 40330
order_data=json.load(open('/home/user/work/type_order_v2.json'))
order_by_name={x['name']:x['order'] for x in order_data}
gblocks=pickle.load(open('/home/user/work/type_blocks_simple.pkl','rb'))['blocks']
gblock_by_g={b[0]:b for b in gblocks}
mbrec=pickle.load(open('/home/user/work/method_blocks.pkl','rb'))
mblocks=mbrec['methods']
S=pickle.load(open('/home/user/work/generics_state.pkl','rb')); md_ar=S['md_ar']
rt_sig=pickle.load(open('/home/user/work/rt_sig_results.pkl','rb'))
rt_names_t=rt_sig.get('type_names',{}); rt_names_m=rt_sig.get('method_names',{})
rt_mret=rt_sig.get('method_rets',{}); rt_mpar=rt_sig.get('method_params',{})
oldgp=pickle.load(open('/home/user/work/old_gpnames.pkl','rb'))
old_type_gp=oldgp.get('type_gp',{}); old_method_gp=oldgp.get('method_gp',{})
from rt_sig_lib import TREES as BIN_TREES
_by_tree_attrs={}
for _i,_tr in enumerate(BIN_TREES):
    _d=_by_tree_attrs.setdefault(_tr,{})
    _a=T.bits[_i]&0xffff
    if _a not in _d: _d[_a]=_i
def with_attrs(ti, attrs):
    if not isinstance(ti,int) or ti<0 or ti>=len(BIN_TREES): return ti
    attrs=int(attrs)&0xffff
    got=_by_tree_attrs.get(BIN_TREES[ti],{}).get(attrs)
    return ti if got is None else got
D=pickle.load(open('/home/user/work/dump_types.pkl','rb'))
# images in first-occurrence order same as builder
images=[]; img_idx={}
for t in D:
    dll=t['dll']
    if dll not in img_idx:
        img_idx[dll]=len(images); images.append({'name':dll,'types':[]})
    images[img_idx[dll]]['types'].append(t['gtd'])
# generic maps
def _type_gmap(g):
    blk=gblock_by_g.get(g)
    if not blk: return {}
    _,a,lo,hi=blk
    names=list(old_type_gp.get(g) or rt_names_t.get(g) or [])
    if len(names)!=a:
        names=['T'] if a==1 else [f'T{k}' for k in range(a)]
    return {nm:lo+k for k,nm in enumerate(names) if nm}
_type_gmaps={g:_type_gmap(g) for g in gblock_by_g}
def _method_gmap(md):
    blk=mblocks.get(md); gm=md_to_gmi.get(md)
    if not blk or not gm: return {}
    lo,hi=blk; a=md_ar.get(md,hi-lo+1)
    names=list(old_method_gp.get(gm) or rt_names_m.get(md) or [])
    if len(names)!=a:
        return {}
    return {nm:lo+k for k,nm in enumerate(names) if nm}
# md_to_gmi needs method order before map? build in image/type preorder
md_to_gmi={}; _seq=0
for im in images:
    for g in order_by_name[im['name']]:
        t=D[g]
        for mi in range(len(t['methods'])):
            md_to_gmi[_seq]=(g,mi); _seq+=1
print('methods',_seq,'time',round(time.time()-t0,1),flush=True)
# generic text helpers
rcache={}
_bare_generic={}
for _g,_t in enumerate(D):
    _blk=gblock_by_g.get(_g)
    if _blk and _blk[1]>0 and '`' not in _t['name']:
        _nm=_t['name']; _ar=_blk[1]
        if _nm not in _bare_generic or _ar<_bare_generic[_nm]: _bare_generic[_nm]=_ar
_bare_re=re.compile(r'(?<![A-Za-z0-9_.`])(?:'+'|'.join(re.escape(x) for x in sorted(_bare_generic,key=len,reverse=True))+r')(?![A-Za-z0-9_`])') if _bare_generic else None
def _expand_generic_refs(txt, gmap, gp_order):
    if not gp_order: return txt
    s=txt
    def repl_bt(m):
        token=m.group(1)
        if m.end()<len(s) and s[m.end()]=='<': return token
        try: ar=int(token.rsplit('`',1)[1])
        except Exception: return token
        if 0<ar<=len(gp_order): return token+'<'+','.join(f'T{g}' for g in gp_order[:ar])+'>'
        return token
    s=re.sub(r'([A-Za-z_][A-Za-z0-9_.]*`\d+)', repl_bt, s)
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
    if gp_order: s=_expand_generic_refs(s, gmap, gp_order)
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

# read metadata sections
data=bytearray(open(META,'rb').read())
secs={}
for i,nm in enumerate(SECTIONS):
    o,sz=struct.unpack_from('<ii',data,8+8*i)
    secs[nm]=(o,sz)
print('meta',len(data),'methods',secs['methods'],'params',secs['parameters'],flush=True)
mo,msz=secs['methods']; po,psz=secs['parameters']
obj_tree=BIN_TREES[obj_ti]
def tree_of(ti): return BIN_TREES[ti] if 0<=ti<len(BIN_TREES) else -1
changes_ret=[]; changes_par=[]; tm_methods=0; proper_methods=0
for md in range(min(_seq, msz//36)):
    g,mi=md_to_gmi[md]
    t=D[g]; m=t['methods'][mi]
    mgmap=_method_gmap(md)
    if md in mblocks and mgmap: proper_methods+=1
    tg=_type_gmaps.get(g,{})
    all_gmap=dict(tg); all_gmap.update(mgmap or _fallback()) if False else None
    if md in mblocks and not mgmap: tm_methods+=1
    all_gmap=dict(tg); all_gmap.update(mgmap)
    gp_order=list(tg.values())+list(mgmap.values())
    row_off=mo+md*36
    pstart=struct.unpack_from('<i',data,row_off+16)[0]
    pcount=struct.unpack_from('<H',data,row_off+34)[0]
    ret_cur=struct.unpack_from('<i',data,row_off+8)[0]
    # recompute ret if rt_mret missing
    if md not in rt_mret:
        new=resolve_text(m['ret'],t['ns'],all_gmap,gp_order)
        new=with_attrs(new,0)
        if new!=ret_cur and tree_of(ret_cur)==obj_tree and tree_of(new)!=obj_tree:
            changes_ret.append((md,g,mi,t['ns']+'.'+t['name'],m['name'],m['ret'],mgmap,ret_cur,new))
    # params
    for pi,pitem in enumerate(m['params']):
        idx=pstart+pi
        if idx>=psz//12: break
        if (md,pi) in rt_mpar: continue
        ptype,pname=pitem[0],pitem[1]; pattr=pitem[2] if len(pitem)>2 else 0
        new=resolve_text(ptype,t['ns'],all_gmap,gp_order)
        new=with_attrs(new,pattr)
        cur=struct.unpack_from('<i',data,po+idx*12+8)[0]
        if new!=cur and tree_of(cur)==obj_tree and tree_of(new)!=obj_tree:
            changes_par.append((md,g,mi,t['ns']+'.'+t['name'],m['name'],pi,pname,ptype,mgmap,cur,new))
print('generic methods',len(mblocks),'proper gmap',proper_methods,'still TM fallback',tm_methods,flush=True)
print('changes ret',len(changes_ret),'par',len(changes_par))
print('AddComponent in ret changes', [x[:9] for x in changes_ret if x[3]=='UnityEngine.GameObject' and x[4]=='AddComponent'])
print('sample ret changes')
for x in changes_ret[:30]: print(x)
print('sample par changes')
for x in changes_par[:30]: print(x)
if '--apply' in sys.argv:
    for x in changes_ret:
        md=x[0]; struct.pack_into('<i',data,mo+md*36+8,x[8])
    for x in changes_par:
        md=x[0]; pi=x[5]; row=mo+md*36
        pstart=struct.unpack_from('<i',data,row+16)[0]
        struct.pack_into('<i',data,po+(pstart+pi)*12+8,x[10])
    open(META,'wb').write(data)
    print('APPLIED')
