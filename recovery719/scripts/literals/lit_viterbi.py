import json, numpy as np, sys, time
b=np.fromfile('/home/user/work/data_seg_719_disk.bin',dtype=np.uint8)
cnt=np.array(json.load(open('/home/user/work/tools/lit_byte_cnt.json'))['cnt'])
jk=np.array(json.load(open('/home/user/work/tools/lit_jp_byte_cnt.json'))['cnt'])
Pa=cnt/cnt.sum(); Pj=jk/jk.sum(); P=0.7*Pa+0.3*Pj
logP=np.log(P.clip(1e-8)).astype(np.float32)
# candidate keys
keys_hex=['301b7831','29e3237a','5c0a3d3e','d0b8fc1f','d3d09cc9','7fd65fb1','a8bf5026','42ae7fa9','5ec8ae80','e982b254','a47203a3','ebab2241','1fe14913','3d5dc0b8',
 '4b9a0bd2','4e7e1dd2','4ef81dd2','53f83d54','2fa4ce77','5c0a233e','056fed1f','d6befa19','d0b8fc1c','d0befa19','d5d69ace','91d09cf3','1f2d49c1','e98815b8','f7950a71','f7970a72','f5950870']
keys=np.array([[int(h[i:i+2],16) for i in range(0,8,2)] for h in keys_hex],dtype=np.uint8) # K x 4
K=len(keys)
start=int(sys.argv[1],0) if len(sys.argv)>1 else 0x89a000
end=int(sys.argv[2],0) if len(sys.argv)>2 else 0xaa4000
pen=float(sys.argv[3]) if len(sys.argv)>3 else 250.0
N=end-start
print('K',K,'N',N,'pen',pen,flush=True)
# scores computed lazily per byte
dp=np.zeros(K,dtype=np.float32)
stay=np.zeros((N,K),dtype=np.bool_)
bestprev=np.zeros(N,dtype=np.uint8)
dec=bytearray(N)
t0=time.time()
for idx in range(N):
    pos=start+idx
    c=int(b[pos])
    ph=pos&3
    sc=logP[(c ^ keys[:, ph]).astype(np.int32)]
    best=dp.max()-pen
    bp=dp.argmax()
    bestprev[idx]=bp
    st=dp>=best
    stay[idx]=st
    dp=np.where(st,dp,best)+sc
    # record byte using eventual key later; store cipher byte
for idx in range(N): dec[idx]=int(b[start+idx])
# backtrack
state=int(dp.argmax())
keyseq=np.zeros(N,dtype=np.uint8)
switch_points=[]
for idx in range(N-1,-1,-1):
    keyseq[idx]=state
    if not stay[idx,state]:
        switch_points.append(idx)
        state=int(bestprev[idx])
switch_points.append(0)
switch_points=sorted(set(switch_points+[N]))
print('done DP time',round(time.time()-t0,1),'switches',len(switch_points)-1,flush=True)
# build plaintext using per-byte state key
out=bytearray(N)
for idx in range(N):
    out[idx]=int(b[start+idx]) ^ int(keys[keyseq[idx], (start+idx)&3])
open('/home/user/work/literal_719_dec.bin','wb').write(out)
segs=[]
for a,c in zip(switch_points[:-1],switch_points[1:]):
    segs.append((start+a,start+c,keys_hex[int(keyseq[a])]))
for a,c,k in segs:
    print(hex(a),hex(c),c-a,k,flush=True)
json.dump(segs,open('/home/user/work/tools/lit_viterbi_segments.json','w'))