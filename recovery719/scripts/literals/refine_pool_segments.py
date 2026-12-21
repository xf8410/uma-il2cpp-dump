import json,sys,numpy as np
sys.path.insert(0,'tools')
from bigram_refine import logbig
b=np.fromfile('data_seg_719_disk.bin',dtype=np.uint8)
def phase_tile(k,off,n):
 return np.tile(np.roll(np.frombuffer(k,dtype=np.uint8),-(off%4)),n//4+1)[:n]
anchors={int(k):bytes.fromhex(v) for k,v in json.load(open('tools/anchors_2725_4558.json')).items()}
a,bp=2725,4558
runs=[]
for pg in range(a,bp+1):
 if pg not in anchors: continue
 k=anchors[pg]
 if runs and k==runs[-1][2] and pg==runs[-1][1]+1: runs[-1][1]=pg
 else: runs.append([pg,pg,k])
segs=[]
for s,e,k in runs:
 segs.append([s*4096,(e+1)*4096,k])
# refine boundary between segment i and i+1: window from segs[i] end? need include last page? use anchor bounds
for i in range(len(segs)-1):
 L,R=segs[i],segs[i+1]
 lo=L[1]-4096  # start of last anchor page of L (could boundary inside it)
 hi=R[0]+4096  # end of first anchor page of R
 d=b[lo:hi]
 p1=d^phase_tile(L[2],lo,len(d))
 p2=d^phase_tile(R[2],lo,len(d))
 # bigram logprob arrays: prefix under p1 up to split i, suffix under p2 from split i
 s1=np.zeros(len(d)+1); s1[1]=logbig[p1[0],p1[0]] # meaningless first
 # compute pair contributions: for split i, pairs (j-1,j) with j<i => j=1..i-1
 v1=logbig[p1[:-1],p1[1:]]
 s1=np.concatenate([[0,0],np.cumsum(v1)]) # s1[i] = sum pairs j=0..i-2 = score of bytes[0:i] internal
 v2=logbig[p2[:-1],p2[1:]]
 # suffix score from byte i to end: pairs j=i..len-2
 cs=np.cumsum(v2[::-1])[::-1]
 s2=np.concatenate([cs,[0,0]]) # s2[i]=sum v2[i:]
 # boundaries must be at least within page: allow split [0..len] but ensure leave? Actually ensure seg start<split<end
 tot=s1[:len(d)+1]+s2[:len(d)+1]
 # penalize non ascii? bigram handles
 split=int(np.argmax(tot))
 # constraint split between anchor page starts? should already
 L[1]=lo+split; R[0]=lo+split
# print segs and check lengths
for s,e,k in segs:
 print(f'0x{s:x} 0x{e:x} len={e-s} key={k.hex()}')
# build decrypted pool
out=np.zeros(segs[-1][1]-segs[0][0],dtype=np.uint8)
for s,e,k in segs:
 n=e-s; out[s-segs[0][0]:e-segs[0][0]]=b[s:e]^phase_tile(k,s,n)
open('pool_719_dec.bin','wb').write(out.tobytes())
print('wrote pool_719_dec.bin',len(out),'range',hex(segs[0][0]),hex(segs[-1][1]))
# quality printable
p=np.frombuffer(out,dtype=np.uint8)
pr=((p>=32)&(p<127)).mean(); nul=(p==0).mean(); hi=(p>=128).mean(); ctrl=((p>0)&(p<32)&((p!=9)&(p!=10)&(p!=13))).mean()
print('pr',round(pr,4),'nul',round(nul,4),'hi',round(hi,4),'ctrl',round(ctrl,4))
