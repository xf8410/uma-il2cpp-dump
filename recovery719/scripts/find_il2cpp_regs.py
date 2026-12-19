import struct,numpy as np,sys
def analyze(path, verbose=True):
    b=open(path,'rb').read()
    e_phoff=struct.unpack_from('<Q',b,0x20)[0]; e_phentsize=struct.unpack_from('<H',b,0x36)[0]; e_phnum=struct.unpack_from('<H',b,0x38)[0]
    segs=[]
    for i in range(e_phnum):
        o=e_phoff+i*e_phentsize
        pt,pf,po,pv,pp,pfz,pm,pa=struct.unpack_from('<IIQQQQQQ',b,o)
        if pt==1: segs.append((po,pv,pfz,pm,pf))
    shoff=struct.unpack_from('<Q',b,0x28)[0]; shentsize=struct.unpack_from('<H',b,0x3a)[0]; shnum=struct.unpack_from('<H',b,0x3c)[0]; shstrndx=struct.unpack_from('<H',b,0x3e)[0]
    shstr_off=struct.unpack_from('<IIQQQQIIQQ',b,shoff+shstrndx*shentsize)[4]
    smap={}
    for i in range(shnum):
        o=shoff+i*shentsize
        name,typ,flags,addr,off,size,link,info,align,entsize=struct.unpack_from('<IIQQQQIIQQ',b,o)
        e=b.find(b'\0',shstr_off+name); nm=b[shstr_off+name:e].decode()
        smap[nm]=(addr,off,size)
    def va2off(va):
        for off,v,f,m,fl in segs:
            if v<=va<v+f: return off+(va-v)
        return None
    ra=smap['.rela.dyn']; n=ra[2]//24
    arr=np.frombuffer(b,dtype=np.dtype([('off','<u8'),('info','<u8'),('add','<i8')]),count=n,offset=ra[1])
    relo=arr[(arr['info']&0xffffffff)==0x403]
    relset=set(int(x) for x in relo['off'].tolist()); adddict=dict(zip(relo['off'].tolist(),relo['add'].tolist()))
    # metadata registration
    mrs=[]
    for sec in ('.data.rel.ro','.data'):
        if sec not in smap: continue
        va,off,size=smap[sec]
        q=np.frombuffer(b,dtype='<u8',count=size//8,offset=off); N=len(q)
        cand=np.arange(0,N-16)
        ok=(q[cand+0]>0)&(q[cand+0]<0x300000)&(q[cand+2]>0)&(q[cand+2]<0x500000)&(q[cand+4]>0)&(q[cand+4]<0x600000)&(q[cand+6]>0)&(q[cand+6]<0x2000000)&(q[cand+8]>1000)&(q[cand+8]<0x600000)&(q[cand+10]>10000)&(q[cand+10]<0x400000)&(q[cand+12]>10000)&(q[cand+12]<0x400000)&(q[cand+14]==0)&(q[cand+15]==0)
        for s in cand[ok]:
            v_=va+int(s)*8
            if all((v_+8*k) in relset for k in (1,3,5,7,9,11,13)):
                counts=[int(q[s+k]) for k in (0,2,4,6,8,10,12)]; ptrs=[adddict.get(v_+8*(k+1),0) for k in (0,2,4,6,8,10,12)]
                mrs.append((v_,counts,ptrs))
    # code registration via mscorlib string -> module struct -> array -> CR
    res={'meta_regs':mrs,'code_regs':[],'modules':None}
    hits=[]; pos=0
    while True:
        pos=b.find(b'mscorlib.dll\x00',pos)
        if pos<0: break
        for off,v,f,m,fl in segs:
            if off<=pos<off+f: hits.append(v+(pos-off)); break
        pos+=1
    strvas=set(hits)
    mod_locs=[]
    for i in range(n):
        r_off,r_info,r_add=struct.unpack_from('<QQq',b,ra[1]+i*24)
        if (r_info&0xffffffff)==0x403 and (r_add & 0xffffffffffffffff) in strvas:
            mod_locs.append((r_off,r_add & 0xffffffffffffffff))
    def rq(va):
        if va in adddict: return adddict[va]
        o=va2off(va)
        return struct.unpack_from('<Q',b,o)[0] if o is not None else None
    for mloc,_ in mod_locs:
        # find pointers to module struct
        arr_slots=[]
        for i in range(n):
            r_off,r_info,r_add=struct.unpack_from('<QQq',b,ra[1]+i*24)
            if (r_info&0xffffffff)==0x403 and (r_add & 0xffffffffffffffff)==mloc:
                arr_slots.append(r_off)
        for slot in arr_slots:
            # walk back/forward verifying qword relocated to a module struct with name ptr to valid ascii string
            def ok(entry):
                if entry not in adddict: return False
                mv=adddict[entry]; sp=rq(mv)
                if not sp: return False
                o=va2off(sp)
                if o is None: return False
                e=b.find(b'\0',o,o+120)
                if e<=o: return False
                try: nm=b[o:e].decode('ascii')
                except: return False
                return bool(nm) and all(32<=ord(c)<127 for c in nm)
            if not ok(slot): continue
            lo=slot
            while ok(lo-8): lo-=8
            hi=slot
            while ok(hi+8): hi+=8
            cnt=(hi-lo)//8+1
            names=[]
            for a in range(lo,hi+1,8):
                mv=adddict[a]; sp=rq(mv); o=va2off(sp); e=b.find(b'\0',o,o+120); names.append(b[o:e].decode('ascii','replace'))
            # find CR pointer to lo
            for i in range(n):
                r_off,r_info,r_add=struct.unpack_from('<QQq',b,ra[1]+i*24)
                if (r_info&0xffffffff)==0x403 and (r_add & 0xffffffffffffffff)==lo:
                    cr=r_off-0x80
                    if r_off>=0x80:
                        cc=rq(cr+0x78); cp=rq(cr+0x80)
                        # parse CR struct
                        fields=[(int(rq(cr+8*k) or 0),int(rq(cr+8*k+8) or 0)) for k in range(0,16,2)]
                        res['code_regs'].append((cr,fields)); res['modules']=(lo,hi,cnt,names)
    res['smap']=smap
    return res
if __name__=='__main__':
    for path in sys.argv[1:]:
        r=analyze(path)
        print('====',path)
        for va,counts,ptrs in r['meta_regs']:
            print(' MR @',hex(va),'counts',counts,[hex(x) for x in ptrs])
        if r['modules']:
            lo,hi,cnt,names=r['modules']; print(' modules',cnt,'@',hex(lo),'names head',names[:5],'tail',names[-5:])
        for cr,fields in r['code_regs']:
            print(' CR @',hex(cr),[(a,hex(b)) for a,b in fields])
