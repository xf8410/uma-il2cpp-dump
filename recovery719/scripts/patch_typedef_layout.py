# Restore default CLI struct layout flags lost by synthetic metadata builder.
import shutil, struct, sys
p='uma719_global-metadata.dat'
shutil.copyfile(p,p+'.pre_layout.bak')
b=bytearray(open(p,'rb').read())
sec=struct.unpack_from('<58I',b,8)
to,ts=sec[38],sec[39]
n=ts//88; fixed=0
for i in range(n):
    off=to+i*88
    flags=struct.unpack_from('<I',b,off+28)[0]
    bitfield=struct.unpack_from('<I',b,off+96-0)[0] if False else struct.unpack_from('<I',b,off+16*4+8*2)[0]
    if not (bitfield & 1): continue
    if (bitfield & 2): continue  # enums: leave original auto flags; ILSpy renders them cleanly
    newflags=flags
    if (flags & 0x18)==0: newflags |= 0x8  # SequentialLayout
    newbits=bitfield | (1<<10) | (1<<11)     # PackingSizeIsDefault | ClassSizeIsDefault
    if newflags!=flags or newbits!=bitfield:
        struct.pack_into('<I',b,off+28,newflags)
        struct.pack_into('<I',b,off+16*4+8*2,newbits)
        fixed+=1
open(p,'wb').write(b)
print('patched value types:',fixed)
