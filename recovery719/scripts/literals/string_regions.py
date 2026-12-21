import json,numpy as np,collections
res=json.load(open('page_string_keys.json'))
b=np.fromfile('data_seg_719_disk.bin',dtype=np.uint8)
def istext_arr(p): return ((p==0)|((p>=32)&(p<127))|(p==9)|(p==10)|(p==13))
keys={}
good={}
for pg,kh,sc in res:
 d=b[pg*4096:(pg+1)*4096]; key=np.frombuffer(bytes.fromhex(kh),dtype=np.uint8)
 p=d^np.tile(key,1024)
 nul=(p==0).mean(); pr=((p>=32)&(p<127)).mean(); ctrl=((p>0)&(p<32)&((p!=9)&(p!=10)&(p!=13))).mean()
 al=((((p>=65)&(p<=90))|((p>=97)&(p<=122))|((p>=48)&(p<=57))|(p==95))).mean()
 if nul>0.002 and pr+nul>0.94 and ctrl<0.02 and pr>0.5 and al>0.45:
  good[pg]=kh; keys[pg]=key
# group consecutive good pages with same key, but allow missing gap pages? We'll form segments via anchor pages; keys map per page.
regions=[]
for pg in range(2725,4559):
 if pg in good:
  k=good[pg]
  if not regions or regions[-1]['key']!=k or pg>regions[-1]['endpg']+1:
   # if contiguous same key? handled
   regions.append({'startpg':pg,'endpg':pg,'key':k})
  else: regions[-1]['endpg']=pg
# but missing pages break; inspect gaps between regions; compute exact boundaries using prev/next keys
print('raw regions',len(regions))
out=[]
for i,r in enumerate(regions):
 start=r['startpg']*4096; end=(r['endpg']+1)*4096; k=bytes.fromhex(r['key'])
 # refine if next region starts after gap
 out.append([start,end,np.frombuffer(k,dtype=np.uint8)])
# refine boundaries between consecutive out
for i in range(len(out)-1):
 a=out[i]; c=out[i+1]
 ga=a[1]; gs=c[0]
 if ga==gs: continue
 # pages between ga..gs: try split using keys a[2], c[2]
 # load window from a_end - maybe
 d=b[ga:gs]
 p1=d^np.tile(a[2],len(d)//4+1)[:len(d)]
 p2=d^np.tile(c[2],len(d)//4+1)[:len(d)]
 t1=istext_arr(p1); t2=istext_arr(p2)
 pref=np.concatenate([[0],np.cumsum(~t1)]); suff=np.concatenate([np.cumsum((~t2)[::-1])[::-1],[0]])
 m=pref[:-1]+suff[:-1]
 s=int(np.argmin(m))
 # ensure boundary at ga+s
 out[i][1]=ga+s; out[i+1][0]=ga+s
for a,c,k in out:
 print(f"0x{a:x} 0x{c:x} len=0x{c-a:x} ({c-a}) key={bytes(k).hex()}")
