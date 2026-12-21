#!/usr/bin/env python3
"""Restore vtableMethods/interfaceOffsets/vtableStart+Count and methodDef.slot from
the original game metadata into the synthetic metadata, remapping method indices
through image/type/method sequence alignment."""
import struct, difflib, collections, os, sys
SECTIONS=["stringLiteral","stringLiteralData","string","events","properties","methods","parameterDefaultValues","fieldDefaultValues","fieldAndParameterDefaultValueData","fieldMarshaledSizes","parameters","fields","genericParameters","genericParameterConstraints","genericContainers","nestedTypes","interfaces","vtableMethods","interfaceOffsets","typeDefinitions","images","assemblies","fieldRefs","referencedAssemblies","attributeData","attributeDataRange","unresolvedIndirectCallParameterTypes","unresolvedIndirectCallParameterRanges","windowsRuntimeTypeNames","windowsRuntimeStrings","exportedTypeDefinitions"]

def parse(p):
    d=bytearray(open(p,'rb').read())
    off={n:struct.unpack_from('<ii',d,8+i*8) for i,n in enumerate(SECTIONS)}
    so,ss=off['string']; ssb=d[so:so+ss]
    def s(i):
        e=ssb.find(b'\0',i); return ssb[i:e].decode('utf-8','replace')
    mo=off['methods'][0]; n=off['methods'][1]//36; md=[]
    for i in range(n):
        v=struct.unpack_from('<7i4H',d,mo+i*36)
        md.append({'name':s(v[0]),'decl':v[1],'slot':v[9],'flags':v[7],'pc':v[10],'off':mo+i*36})
    to=off['typeDefinitions'][0]; nt=off['typeDefinitions'][1]//88; td=[]
    for i in range(nt):
        v=struct.unpack_from('<16i8H2I',d,to+i*88)
        td.append({'name':s(v[0]),'ns':s(v[1]),'fstart':v[8],'mstart':v[9],'istart':v[13],
                   'vstart':v[14],'iostart':v[15],'mcnt':v[16],'vcnt':v[21],'iocnt':v[23],
                   'off':to+i*88,'size':88})
    vo,vs=off['vtableMethods']; vt=struct.unpack_from('<%dI'%(vs//4),d,vo) if vs else ()
    io,isz=off['images']; im=[]
    for i in range(isz//40):
        v=struct.unpack_from('<10i',d,io+i*40)
        im.append({'name':s(v[0]),'tstart':v[2],'tcnt':v[3]})
    return d,off,md,td,vt,im

def main():
    orig_path='uma719_original_metadata.dat'
    syn_path='uma719_global-metadata.dat'
    od,oo,om,ot,ov,oi=parse(orig_path)
    sd,so,sm,st,sv,si=parse(syn_path)
    oimg={im['name']:im for im in oi}; simg={im['name']:im for im in si}
    type_map={}
    for nm in sorted(set(oimg)&set(simg)):
        a=oimg[nm]; b=simg[nm]
        otypes=list(range(a['tstart'],a['tstart']+a['tcnt']))
        stypes=list(range(b['tstart'],b['tstart']+b['tcnt']))
        by={}
        for si_ in stypes:
            by.setdefault((st[si_]['ns'],st[si_]['name']),[]).append(si_)
        used=collections.Counter()
        for oi_ in otypes:
            k=(ot[oi_]['ns'],ot[oi_]['name']); arr=by.get(k,[]); idx=used[k]
            if idx<len(arr):
                type_map[oi_]=arr[idx]; used[k]+=1
    method_map={}
    for oti,sti in type_map.items():
        a=ot[oti]; b=st[sti]
        oa=list(range(a['mstart'],a['mstart']+a['mcnt']))
        sa=list(range(b['mstart'],b['mstart']+b['mcnt']))
        smt=difflib.SequenceMatcher(None,[(om[i]['name'],om[i]['pc']) for i in oa],
                                     [(sm[i]['name'],sm[i]['pc']) for i in sa],autojunk=False)
        for blk in smt.get_matching_blocks():
            for j in range(blk.size): method_map[oa[blk.a+j]]=sa[blk.b+j]
    print('types mapped',len(type_map),'/',len(ot),'methods mapped',len(method_map),'/',len(om))
    # patch method slots
    slots=0
    for omi,smi in method_map.items():
        slot=om[omi]['slot']
        struct.pack_into('<H',sd,sm[smi]['off']+32,slot)
        if slot!=65535: slots+=1
    print('patched method slots (non-65535)',slots)
    # rebuild vtable section in synthetic type order
    new_vt=[]; vt_by_syn={}
    for oti,sti in type_map.items():
        t=ot[oti]; start=len(new_vt)
        for j in range(t['vcnt']):
            enc=ov[t['vstart']+j]
            typ=enc>>29
            if typ==3:
                idx=(enc&0x1fffffff)>>1
                mi=method_map.get(idx)
                enc=((3<<29)|(mi<<1)) if mi is not None else 1
            new_vt.append(enc & 0xffffffff)
        vt_by_syn[sti]=(start,t['vcnt'])
    # append vtable section aligned to 4
    data=bytearray(sd)
    while len(data)%4: data.append(0)
    vt_off=len(data); vt_bytes=struct.pack('<%dI'%len(new_vt),*new_vt); data+=vt_bytes
    # copy original interfaceOffsets section verbatim (Il2CppType index into same binary type table)
    while len(data)%4: data.append(0)
    ioff=oo['interfaceOffsets'][0]; iosize=oo['interfaceOffsets'][1]
    ioff_off=len(data); data+=od[ioff:ioff+iosize]
    # patch typedef vtable/interfaceOffsets fields
    for oti,sti in type_map.items():
        a=ot[oti]; b=st[sti]
        # vtableStart offset 14*4, interfaceOffsetsStart offset 15*4
        vs,vc=vt_by_syn[sti]
        struct.pack_into('<i',data,b['off']+14*4,vs)
        struct.pack_into('<H',data,b['off']+64+5*2,vc)
        # interfaceOffsetsStart/count
        if a['iostart']>=0:
            struct.pack_into('<i',data,b['off']+15*4,a['iostart'])
            struct.pack_into('<H',data,b['off']+64+7*2,a['iocnt'])
    # header section 17 vtableMethods, 18 interfaceOffsets
    struct.pack_into('<ii',data,8+17*8,vt_off,len(vt_bytes))
    struct.pack_into('<ii',data,8+18*8,ioff_off,iosize)
    open(syn_path,'wb').write(data)
    print('new metadata',len(data),'vtable entries',len(new_vt),'vtable bytes',len(vt_bytes),'interfaceOffsets',iosize,'@',vt_off,ioff_off)
if __name__=='__main__': main()
