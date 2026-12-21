import struct,collections,math,json,sys
import numpy as np
old=open('uma719_original_metadata.dat','rb').read()
names=["stringLiteral","stringLiteralData","string","events","properties","methods","parameterDefaultValues","fieldDefaultValues","fieldAndParameterDefaultValueData","fieldMarshaledSizes","parameters","fields","genericParameters","genericParameterConstraints","genericContainers","nestedTypes","interfaces","vtableMethods","interfaceOffsets","typeDefinitions","images","assemblies","fieldRefs"]
off={n:struct.unpack_from('<ii',old,8+8*i) for i,n in enumerate(names)}
so,sc=off['string']; s=old[so:so+sc]
cnt=np.bincount(np.frombuffer(s,dtype=np.uint8),minlength=256)+0.5
logp=np.log(cnt/cnt.sum())
idx=np.arange(256)
M=logp[idx[:,None]^idx[None,:]] # M[v,k]=logp[v^k]
b=np.fromfile('data_seg_719_disk.bin',dtype=np.uint8)
n=len(b)//4096
res=[]
for pg in range(n):
 d=b[pg*4096:(pg+1)*4096]
 keys=[]; scs=[]
 for r in range(4):
  col=d[r::4]
  h=np.bincount(col,minlength=256)
  sc=M@h
  k=int(sc.argmax()); keys.append(k); scs.append(sc[k]/len(col))
 res.append((pg,bytes(keys).hex(),sum(scs)/4))
open('page_string_keys.json','w').write(json.dumps(res))
# print runs where score > -1.2
runs=[]; inrun=False
for pg,k,sc in res:
 good=sc>-1.4
 if good and not inrun: start=pg;startk=k;inrun=True; prev=k
 if good: prev=k
 if not good and inrun:
  runs.append((start,pg-1));inrun=False
if inrun:runs.append((start,n-1))
print('runs > -1.4 score count',len(runs))
for a,c in runs[:80]:
 keys=collections.Counter(x[1] for x in res[a:c+1]).most_common(3)
 print(a,c,c-a+1,[(k,round(next(x[2] for x in res if x[1]==k),2)) for k,_ in keys])
