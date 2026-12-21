import sys,re,pickle,collections,time
sys.path.insert(0,'/home/user/work')
from uma719_lib import Types
T=Types()
PRIM_NORM={'System.Void':'Void','System.Boolean':'Bool','System.Char':'Char','System.SByte':'SByte','System.Byte':'Byte','System.Int16':'Int16','System.UInt16':'UInt16','System.Int32':'Int32','System.UInt32':'UInt32','System.Int64':'Int64','System.UInt64':'UInt64','System.Single':'Single','System.Double':'Double','System.String':'String','System.Object':'Object','System.IntPtr':'IntPtr','System.UIntPtr':'UIntPtr','System.TypedReference':'TypedReference'}
PRIM_ALIASES={'Boolean':'Bool','String':'String','Object':'Object'}
PRIM_BY_KIND={1:'Void',2:'Bool',3:'Char',4:'SByte',5:'Byte',6:'Int16',7:'UInt16',8:'Int32',9:'UInt32',10:'Int64',11:'UInt64',12:'Single',13:'Double',14:'String',28:'Object',22:'TypedReference',24:'IntPtr',25:'UIntPtr'}
def simple_td(gtd):
    s=T.td_full[gtd] if 0<=gtd<len(T.td_full) else '?'
    s=s.replace('+','.')
    s=s.split('.')[-1]
    s=re.sub(r'`\d+$','',s)
    return s
TD_NAME=[simple_td(g) for g in range(len(T.td_full))]
TD_FULL=[re.sub(r'`\d+(?=\.|$)', '', x) for x in T.td_full]
# dump type kind for vt checks (global gtd index same as T.type_meta)
_dump_kinds=None
def get_dump_kinds():
    global _dump_kinds
    if _dump_kinds is None:
        # types_summary includes kind per gtd dump order==binary type def index? should align
        ts=pickle.load(open('/home/user/work/types_summary.pkl','rb'))['types']
        _dump_kinds=[t['kind'] for t in ts]
    return _dump_kinds
KNOWN=set(TD_NAME)
# entries tree build
def entry_tree(i,depth=0,cache={}):
    if i in cache: return cache[i]
    if depth>20 or i<0 or i>=T.numTypes: return ('?',)
    k=T.kind[i]; d=T.dp[i]; bits=T.bits[i]
    byref=(bits>>29)&1
    if k in (17,18):
        gtd=d&0xffffffff
        res=('def', TD_NAME[gtd] if 0<=gtd<len(TD_NAME) else f'TD{gtd}', gtd, k==17)
    elif k in (19,30):
        res=('@', k, d)
    elif k==21:
        cls=d
        if not cls: res=('?',)
        else:
            bptr=T.bin.rq(cls); b_i=T.ptridx.get(bptr)
            if b_i is None: bname='?'; bgtd=-1; bvt=False
            else:
                bk=T.kind[b_i]; bd=T.dp[b_i]
                if bk in (17,18): bgtd=bd&0xffffffff; bname=TD_NAME[bgtd] if bgtd<len(TD_NAME) else '?'; bvt=(bk==17)
                else: bgtd=-1; bname='?'; bvt=False
            cip=T.bin.rq(cls+8); args=[]
            if cip:
                cnt=T.bin.rq(cip); arr=T.bin.rq(cip+8)
                for j in range(min(cnt,30)):
                    ap=T.bin.rq(arr+8*j); ai=T.ptridx.get(ap)
                    args.append(entry_tree(ai,depth+1,cache) if ai is not None else ('?',))
            res=('ginst', bname, bgtd, bvt, tuple(args))
    elif k==29:
        ei=T.ptridx.get(d)
        res=('szarr', entry_tree(ei,depth+1,cache) if ei is not None else ('?',))
    elif k==15:
        ei=T.ptridx.get(d)
        res=('ptr', entry_tree(ei,depth+1,cache) if ei is not None else ('?',))
    elif k==16:
        ei=T.ptridx.get(d)
        res=('byref', entry_tree(ei,depth+1,cache) if ei is not None else ('?',))
    elif k==20:
        try:
            b=T.bin; off=b.va2off(d); eptr=b.rq(d); ei=T.ptridx.get(eptr); rank=b.b[off+8] if off is not None else 1
            res=('array', rank, entry_tree(ei,depth+1,cache) if ei is not None else ('?',))
        except Exception: res=('?',)
    elif k in PRIM_BY_KIND:
        res=('prim', PRIM_BY_KIND[k])
    else:
        res=('prim', f'K{k}')
    if byref and k!=16:
        res=('byref',res)
    cache[i]=res
    return res
def key_tree(t):
    tag=t[0]
    if tag=='def': return ('def',t[1])
    if tag=='prim': return ('prim',t[1])
    if tag=='@': return ('@',)
    if tag=='ginst': return ('ginst',t[1],tuple(key_tree(x) for x in t[4]))
    if tag in ('szarr','ptr','byref'): return (tag,key_tree(t[1]))
    if tag=='array': return ('array',t[1],key_tree(t[2]))
    return t
print('building trees...',flush=True); _t0=time.time()
TREES=[entry_tree(i) for i in range(T.numTypes)]
SKEL=collections.defaultdict(list)
for i,tr in enumerate(TREES):
    SKEL[key_tree(tr)].append(i)
# dedupe same tree per skeleton (semantic tree exact incl gtd/vt/gid)
REPS={}
for k,v in SKEL.items():
    seen={}
    for i in v:
        tr=TREES[i]
        if tr not in seen: seen[tr]=i
    REPS[k]=[(i,tr) for tr,i in seen.items()]
print('trees built',len(SKEL),'unique reps',sum(len(v) for v in REPS.values()),'time',round(time.time()-_t0,1),flush=True)
# runtime parser
def parse_rt(s,depth=0):
    s=s.strip()
    if depth>30: return ('?',)
    if s.endswith('&'): return ('byref',parse_rt(s[:-1],depth+1))
    if s.endswith('*'): return ('ptr',parse_rt(s[:-1],depth+1))
    if s.endswith(']'):
        m=re.search(r'\[(,*)\]$',s)
        if m:
            rank=1+len(m.group(1)); inner=parse_rt(s[:m.start()],depth+1)
            return ('szarr',inner) if rank==1 else ('array',rank,inner)
    st=[]; match={}
    for idx,ch in enumerate(s):
        if ch=='<': st.append(idx)
        elif ch=='>' and st:
            o=st.pop(); match[o]=idx
    cand=None
    for o,cl in match.items():
        if cl==len(s)-1 and o>0: cand=o
    if cand is not None:
        base=s[:cand]
        inner=s[cand+1:-1]; args=[]; dep=0; cur=''
        for ch in inner:
            if ch=='<': dep+=1
            elif ch=='>': dep-=1
            if ch==',' and dep==0: args.append(cur); cur=''
            else: cur+=ch
        if cur: args.append(cur)
        bname=base.replace('+','.').split('.')[-1]; bname=re.sub(r'`\d+$','',bname)
        return ('ginst',bname,base,None,tuple(parse_rt(a,depth+1) for a in args))
    full=s.strip()
    if full in PRIM_NORM: return ('prim',PRIM_NORM[full])
    raw=full.replace('+','.').split('.')[-1]; raw=re.sub(r'`\d+$','',raw)
    if full in ('Void','Boolean','Char','SByte','Byte','Int16','UInt16','Int32','UInt32','Int64','UInt64','Single','Double','String','Object','IntPtr','UIntPtr'): return ('prim',raw)
    if raw in PRIM_NORM: return ('prim',PRIM_NORM[raw])
    # concrete known leaf vs generic param ambiguity
    if raw in KNOWN: return ('amb',raw,full)
    return ('var',raw,full)
def key_rt(t):
    tag=t[0]
    if tag in ('def','prim'): return (tag,t[1])
    if tag in ('@','var'): return ('@',)
    if tag=='amb':
        if '.' in t[2]: return ('def',t[1])
        return ('@',) # WAIT ambiguous no-dot needs both keys handled via expansion; we'll expand before key
    if tag=='ginst': return ('ginst',t[1],tuple(key_rt(x) for x in t[4]))
    if tag in ('szarr','ptr','byref'): return (tag,key_rt(t[1]))
    if tag=='array': return ('array',t[1],key_rt(t[2]))
    return t
print('loaded rt sig lib')
