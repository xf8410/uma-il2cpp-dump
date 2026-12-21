import struct,pickle,collections,sys,json
b=open('/home/user/work/uma719_original_metadata.dat','rb').read()
names=["stringLiteral","stringLiteralData","string","events","properties","methods","parameterDefaultValues","fieldDefaultValues","fieldAndParameterDefaultValueData","fieldMarshaledSizes","parameters","fields","genericParameters","genericParameterConstraints","genericContainers","nestedTypes","interfaces","vtableMethods","interfaceOffsets","typeDefinitions","images","assemblies","fieldRefs"]
off={n:struct.unpack_from('<ii',b,8+8*i) for i,n in enumerate(names)}
so=off['string'][0]
def gs(i):
 p=so+i; e=b.find(b'\0',p); return b[p:e].decode('utf8','replace')
po=off['genericParameters'][0]; co=off['genericContainers'][0]; to=off['typeDefinitions'][0]; tcnt=off['typeDefinitions'][1]//88
GC=[struct.unpack_from('<iiii',b,co+i*16) for i in range(off['genericContainers'][1]//16)]
def gc_names(gci):
 if gci<0 or gci>=len(GC): return None
 own,cnt,ism,st=GC[gci]
 if cnt<=0 or cnt>64 or st<0 or st+cnt>off['genericParameters'][1]//16: return None
 rows=[]
 for j in range(cnt):
  r=struct.unpack_from('<iiHHHH',b,po+(st+j)*16)
  rows.append((r[4],gs(r[1])))
 return [x[1] for x in sorted(rows,key=lambda z:z[0])]
# old types
O=[]
for ti in range(tcnt):
 base=to+ti*88
 nameIdx,nsIdx=struct.unpack_from('<ii',b,base)
 # gci at offset 24
 gci=struct.unpack_from('<i',b,base+24)[0]
 H=struct.unpack_from('<8H',b,base+64)
 nested_start=nested_start=struct.unpack_from('<i',b,base+48)[0]
 nested_count=H[4]
 gp=gc_names(gci) if gci>=0 else None
 O.append({'ti':ti,'name':gs(nameIdx),'ns':gs(nsIdx),'gp':gp,'fields':None,'nested':(nested_start,nested_count),'outer':None})
# nested map
nso=off['nestedTypes'][0]; nsc=off['nestedTypes'][1]//4
for ti,t in enumerate(O):
 st,c=t['nested']
 if st>=0 and c>0 and st+c<=nsc:
  for j in range(c):
   child=struct.unpack_from('<i',b,nso+(st+j)*4)[0]
   if 0<=child<len(O): O[child]['outer']=ti
for t in O:
 if t['outer'] is not None:
  o=t['outer']; chain=[]; cur=o
  while cur is not None and len(chain)<16:
   chain.append(O[cur]['name']); cur=O[cur]['outer']
  t['full']=('.'.join([O[o]['ns']] if O[o]['ns'] else [])+'.'+'.'.join(reversed(chain))+'/'+t['name']).strip('.')
 else:
  t['full']=((t['ns']+'.') if t['ns'] else '')+t['name']
# old fields names (fields table layout? inspect first; fields count)
# fields likely 12 bytes? 3142836/?? 261903 ->12
fo=off['fields'][0]; fcnt=off['fields'][1]
FSZ=fcnt//sum(1 for _ in []) if False else None
# derive size from known old field counts? old metadata 261903 fields => 3142836/261903=12
fsz=12
# firstFieldIdx is int index at base+32? row ints: 0 name,1 ns,2 byval,3 decl,4 parent,5 elem,6 gci,7 flags,8 firstField,9 firstMethod,...
old_fields=[]
for ti,t in enumerate(O):
 first=struct.unpack_from('<i',b,to+ti*88+32)[0]
 cnt=struct.unpack_from('<H',b,to+ti*88+72)[0]
 arr=[]
 if 0<=first< fcnt//fsz and cnt<10000:
  for fi in range(first,min(first+cnt,fcnt//fsz)):
   nidx=struct.unpack_from('<i',b,fo+fi*fsz)[0]
   arr.append(gs(nidx))
 t['fields']=arr
# old methods
mo=off['methods'][0]; mcnt=off['methods'][1]//36
old_methods_by_type=collections.defaultdict(list)
for mi in range(mcnt):
 nameIdx,decl,ret,rtok,pstart,gci,token,fl,iflg,slot,pcount=struct.unpack_from('<6iI4H',b,mo+mi*36)
 gp=gc_names(gci) if gci>=0 else None
 old_methods_by_type[decl].append((gs(nameIdx),pcount,gp))
# load current dump/type blocks
sys.path.insert(0,'/home/user/work')
D=pickle.load(open('/home/user/work/dump_types.pkl','rb'))
gb=pickle.load(open('/home/user/work/type_blocks_simple.pkl','rb'))['blocks']
GM={g:(a,lo,hi) for g,a,lo,hi in gb}
bykey=collections.defaultdict(list)
for o in O: bykey[(o['ns'],o['name'])].append(o)
type_gp={}; method_gp={}; type_oldti={}
miss=[]
for g,t in enumerate(D):
 block=GM.get(g)
 a,lo,hi=block if block else (0,0,0)
 cands=[o for o in bykey.get((t['ns'],t['name']),[]) if (a==0 or (o['gp'] is not None and len(o['gp'])==a))]
 if not cands:
  miss.append((g,t['ns'],t['name'],a)); continue
 def score(o):
  fs=set(o['fields'] or []); ds=set(f['name'] for f in t['fields'])
  # method names overlap
  ms=[x[0] for x in old_methods_by_type.get(o['ti'],[])]; dm=[m['name'] for m in t['methods']]
  ov=sum(1 for x in dm if x in ms)
  return (len(fs&ds)*3 + ov*2, -abs(len(fs)-len(ds)), -abs(len(ms)-len(dm))), o['ti']
 cands.sort(key=score,reverse=True)
 o=cands[0]
 type_oldti[g]=o['ti']; type_gp[g]=o['gp'] or []
 # match methods
 om=old_methods_by_type.get(o['ti'],[])
 used=set()
 for mi,m in enumerate(t['methods']):
  dm=[(j,x) for j,x in enumerate(om) if x[0]==m['name'] and x[1]==len(m['params'])]
  if not dm: continue
  pick=None
  if mi<len(om) and om[mi][0]==m['name'] and om[mi][1]==len(m['params']): pick=(mi,om[mi])
  else:
   for j,x in dm:
    if j not in used: pick=(j,x); break
  if pick is None: pick=dm[0]
  used.add(pick[0])
  method_gp[(g,mi)]=pick[1][2]
pickle.dump({'type_gp':type_gp,'method_gp':method_gp,'miss':miss,'type_oldti':type_oldti},open('/home/user/work/old_gpnames.pkl','wb'))
print('types matched',len(type_gp),'miss',len(miss),miss[:20])
# test
for g in [42765,42766,26730]:
 print(g,D[g]['name'],type_gp.get(g))
