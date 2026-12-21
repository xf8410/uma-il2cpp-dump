import struct,math,json,sys
import numpy as np
old=open('uma719_original_metadata.dat','rb').read()
names=["stringLiteral","stringLiteralData","string","events","properties","methods","parameterDefaultValues","fieldDefaultValues","fieldAndParameterDefaultValueData","fieldMarshaledSizes","parameters","fields","genericParameters","genericParameterConstraints","genericContainers","nestedTypes","interfaces","vtableMethods","interfaceOffsets","typeDefinitions","images","assemblies","fieldRefs"]
off={n:struct.unpack_from('<ii',old,8+8*i) for i,n in enumerate(names)}
segs=[]
for n in ['string','stringLiteralData']:
 o,c=off[n]; segs.append(np.frombuffer(old[o:o+c],dtype=np.uint8))
s=np.concatenate(segs)
# byte bigram counts
big=np.zeros((256,256),dtype=np.float64)
np.add.at(big,(s[:-1],s[1:]),1)
big+=0.1
logbig=np.log(big/big.sum(axis=1,keepdims=True))
# precompute transition scores for pair of bytes given xor keys a,b: sum over pairs count[(x,y)] * logbig[x^a,y^b]
# For a page, collect pair histogram H[x,y] for positions i even? Actually all adjacent pairs; if key repeats 4, pair i,i+1 residues (r,r+1). Build H_r for each starting residue r mod4.
def refine_page(d,init_key):
 best_key=list(init_key)
 # H[r][x,y] for positions i with i%4=r, pair (d[i],d[i+1])
 H=[]
 for r in range(4):
  xs=d[r:-1:4]; ys=d[r+1::4]
  m=min(len(xs),len(ys)); H.append((xs[:m],ys[:m]))
 def pairscore(r,a,b):
  xs,ys=H[r]
  # sum logbig[x^a, y^b]
  # vectorized lookup
  return logbig[xs^a, ys^b].sum()
 # coordinate ascent
 for it in range(6):
  changed=False
  for r in range(4):
   rp=(r+3)%4  # pair starting previous residue ends at r
   best=-1e18; bk=best_key[r]
   for k in range(256):
    sc=0.0
    # pair where this residue is first
    sc+=pairscore(r,k,best_key[(r+1)%4])
    # pair where this residue is second: pair starts at rp with key rp
    xs,ys=H[rp]
    sc+=logbig[xs^best_key[rp], ys^k].sum()
    if sc>best: best=sc;bk=k
   if bk!=best_key[r]: best_key[r]=bk;changed=True
  if not changed: break
 return bytes(best_key),best
if __name__=='__main__':
 b=np.fromfile('data_seg_719_disk.bin',dtype=np.uint8)
 for off,k0 in [(0xaac000,'3d5dc0b8'),(0xc67000,'2c0915ff'),(0xc85000,'0a2f15ff'),(0xfd2000,'142f3f08'),(0xed8000,'be72a544')]:
  d=b[off:off+4096]
  k,sc=refine_page(d,bytes.fromhex(k0))
  p=d^np.tile(np.frombuffer(k,dtype=np.uint8),1024)
  print(hex(off),k0,'->',k.hex(),'score',round(sc,1),repr(bytes(p[:50])))
