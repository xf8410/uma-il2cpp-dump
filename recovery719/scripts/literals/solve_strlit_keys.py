import numpy as np, struct, json, sys

b = np.fromfile('/home/user/work/data_seg_719_disk.bin', dtype=np.uint8)

def solve_page(pg, n=512):
    c = b[pg*4096:(pg+1)*4096].reshape(n, 8).astype(np.int64)
    pairs = min(n-1, 100)
    # extract byte arrays for each column
    col = [c[:, j] for j in range(8)]
    cand0 = [k for k in range(256) if all((((col[4][i+1]^k)-(col[4][i]^k))&255)==((col[0][i]^k)&255) for i in range(pairs))]
    out = []
    for k0 in cand0:
        len_lo = [(col[0][i]^k0)&255 for i in range(pairs)]
        off_lo = [(col[4][i]^k0)&255 for i in range(pairs)]
        off_lo2 = [(col[4][i+1]^k0)&255 for i in range(pairs)]
        cand1 = []
        for k1 in range(256):
            ok = True
            for i in range(pairs):
                l = len_lo[i] | (((col[1][i]^k1)&255)<<8)
                o = off_lo[i] | (((col[5][i]^k1)&255)<<8)
                o2 = off_lo2[i] | (((col[5][i+1]^k1)&255)<<8)
                if ((o2-o)&65535) != l:
                    ok=False; break
            if ok: cand1.append(k1)
        for k1 in cand1:
            cand2 = []
            for k2 in range(256):
                ok = True
                for i in range(pairs):
                    l = len_lo[i] | (((col[1][i]^k1)&255)<<8) | (((col[2][i]^k2)&255)<<16)
                    o = off_lo[i] | (((col[5][i]^k1)&255)<<8) | (((col[6][i]^k2)&255)<<16)
                    o2 = off_lo2[i] | (((col[5][i+1]^k1)&255)<<8) | (((col[6][i+1]^k2)&255)<<16)
                    if ((o2-o)&0xffffff) != l:
                        ok=False; break
                if ok: cand2.append(k2)
            for k2 in cand2:
                for k3 in range(256):
                    ok = True
                    for i in range(pairs):
                        l = len_lo[i] | (((col[1][i]^k1)&255)<<8) | (((col[2][i]^k2)&255)<<16) | (((col[3][i]^k3)&255)<<24)
                        o = off_lo[i] | (((col[5][i]^k1)&255)<<8) | (((col[6][i]^k2)&255)<<16) | (((col[7][i]^k3)&255)<<24)
                        o2 = off_lo2[i] | (((col[5][i+1]^k1)&255)<<8) | (((col[6][i+1]^k2)&255)<<16) | (((col[7][i+1]^k3)&255)<<24)
                        if ((o2-o)&0xffffffff) != l:
                            ok=False; break
                    if ok:
                        key=bytes([k0,k1,k2,k3])
                        p=bytes(b[pg*4096:(pg+1)*4096]^np.tile(np.frombuffer(key,dtype=np.uint8),1024))
                        vals=[struct.unpack_from('<II',p,i*8) for i in range(n)]
                        okc=sum(1 for i in range(n-1) if vals[i+1][1]-vals[i][1]==vals[i][0])
                        out.append({'key':key.hex(),'ok':okc,'first':vals[0],'last':vals[-1]})
    return out

if __name__ == '__main__':
    a=int(sys.argv[1]); z=int(sys.argv[2])
    res={}
    for pg in range(a,z):
        r=solve_page(pg)
        res[pg]=r
        print(pg, hex(pg*4096), r[:2], flush=True)
    json.dump(res, open('/home/user/work/tools/strlit_keys.json','w'))