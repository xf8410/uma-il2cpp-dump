import json,sys,numpy as np
sys.path.insert(0,'tools')
from bigram_refine import refine_page,logbig
b=np.fromfile('data_seg_719_disk.bin',dtype=np.uint8)
res={x[0]:x[1] for x in json.load(open('page_string_keys.json'))}
def qual(pg,key):
 d=b[pg*4096:(pg+1)*4096]
 p=d^np.tile(np.frombuffer(key,dtype=np.uint8),1024)
 pr=((p>=32)&(p<127)).mean(); nul=(p==0).mean(); ctrl=((p>0)&(p<32)&((p!=9)&(p!=10)&(p!=13))).mean()
 if pr+nul<0.95 or ctrl>0.01: return -99,pr+nul,0
 bs=float(logbig[p[:-1],p[1:]].mean())
 return bs,pr+nul,ctrl
def isgood(pg,key):
 bs,tn,ctrl=qual(pg,key)
 return bs>-4.6 and tn>0.96 and ctrl<0.006
def segment(a,bp):
 anchors={}
 cur=None
 pg=a
 while pg<=bp:
  if cur is not None and isgood(pg,cur):
   anchors[pg]=cur; pg+=1; continue
  # find next anchor at pg or following pages; refine candidates
  found=False
  for q in range(pg,min(pg+3,bp+1)):
   k0=bytes.fromhex(res[q]); k,sc=refine_page(b[q*4096:(q+1)*4096],k0)
   if isgood(q,k):
    # ensure not accidentally same cur if pg==q boundary and next page returns cur; that's a short anomaly page; leave gap
    cur=k; anchors[q]=k; pg=q+1; found=True; break
  if not found:
   pg+=1
 return anchors
if __name__=='__main__':
 a=int(sys.argv[1]) if len(sys.argv)>1 else 2725
 bp=int(sys.argv[2]) if len(sys.argv)>2 else 4558
 anchors=segment(a,bp)
 # build runs
 runs=[]
 for pg in range(a,bp+1):
  if pg not in anchors: continue
  k=anchors[pg]
  if runs and k==runs[-1][2] and pg==runs[-1][1]+1: runs[-1][1]=pg
  else: runs.append([pg,pg,k])
 print('anchors',len(anchors),'runs',len(runs))
 for s,e,k in runs: print(f'{s}-{e} 0x{s*4096:x}-0x{(e+1)*4096:x} {k.hex()}')
 # gaps summary
 gaps=[pg for pg in range(a,bp+1) if pg not in anchors]
 print('gap pages',len(gaps),gaps[:80])
 json.dump({str(k):v.hex() for k,v in anchors.items()},open(f'tools/anchors_{a}_{bp}.json','w'))
