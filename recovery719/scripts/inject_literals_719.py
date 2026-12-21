#!/usr/bin/env python3
"""Inject decrypted stringLiteral table + stringLiteralData into synthetic 719 metadata.

Sections layout in the synthetic metadata is unchanged except section 0 and 1;
we append both blobs at EOF (4-byte aligned) and patch their (offset,size) pairs.
"""
import os, struct, shutil, sys

META = '/home/user/work/uma719_global-metadata.dat'
BAK = '/home/user/work/uma719_global-metadata.nolit.bak'
STRTAB = '/home/user/work/strlit_719_dec.bin'
LITDATA = '/home/user/work/literal_719_dec.bin'

def main():
    if not os.path.exists(BAK):
        shutil.copy2(META, BAK)
        print('backup ->', BAK)
    meta = bytearray(open(BAK, 'rb').read())
    magic, ver = struct.unpack_from('<Ii', meta, 0)
    assert magic == 0xFAB11BAF and ver == 31, (hex(magic), ver)
    tab = open(STRTAB, 'rb').read()
    lit = open(LITDATA, 'rb').read()
    # align section starts to 4
    while len(meta) % 4:
        meta.append(0)
    tab_off = len(meta); meta += tab
    while len(meta) % 4:
        meta.append(0)
    lit_off = len(meta); meta += lit
    # header: magic/version then pairs, each pair <ii
    struct.pack_into('<ii', meta, 8, tab_off, len(tab))
    struct.pack_into('<ii', meta, 16, lit_off, len(lit))
    open(META, 'wb').write(meta)
    print('wrote', META, len(meta), 'tab', tab_off, len(tab), 'lit', lit_off, len(lit))

if __name__ == '__main__':
    main()