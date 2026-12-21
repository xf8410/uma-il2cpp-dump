import json,numpy as np
cnt=np.array(json.load(open('tools/lit_byte_cnt.json'))['cnt']); P=np.log(cnt/cnt.sum())
b=np.fromfile('data_seg_719_disk.bin',dtype=np.uint8)
res={x[0]:x[1] for x in json.load(open('page_string_keys.json'))}
def bestkey(pg):
 d=b[pg*4096:(pg+1)*4096]; key=[]
 for r in range(4):
  counts=np.bincount(d[r::4],minlength=256)
  sc=np.array([(counts*P[np.arange(256)^k]).sum() for k in range(256)])
  key.append(int(sc.argmax()))
 return bytes(key)
def utfscore(d,key):
 p=bytes(d^np.tile(np.frombuffer(key,dtype=np.uint8),1024))
 best=-1
 for st in range(4):
  for en in range(4):
   try:
    s=p[st:4096-en if en else None].decode('utf-8')
    # printable+newline ratio
    c=sum(1 for ch in s if ch.isprintable() or ch in '\r\n\t')/max(1,len(s))
    if c>best: best=c
   except: pass
 return best
if __name__=='__main__':
 out={}
 for pg in range(2200,2724):
  k=bestkey(pg); sc=utfscore(b[pg*4096:(pg+1)*4096],k)
  out[pg]=(k.hex(),round(sc,3))
 # runs same key
 runs=[]
 for pg,(kh,sc) in out.items():
  if sc<0.7: continue
  if runs and kh==runs[-1][2] and pg==runs[-1][1]+1:
   runs[-1][1]=pg; runs[-1][3]=min(runs[-1][3],sc)
  else: runs.append([pg,pg,kh,sc])
 print('valid pages',sum(1 for v in out.values() if v[1]>=0.7),'runs',len(runs))
 for a,c,k,s in runs: print(f'{a}-{c} 0x{a*4096:x}-0x{(c+1)*4096:x} key={k} minsc={s}')
 print('bad pages',[(pg,out[pg]) for pg in out if out[pg][1]<0.7][:60])
 json.dump({str(k):v for k,v in out.items()},open('tools/lit_page_keys.json','w'))
