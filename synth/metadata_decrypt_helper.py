#!/usr/bin/env python3
"""
metadata解密辅助脚本骨架

功能：
1. 检查global-metadata.dat的magic number
2. 尝试常见XOR key解密
3. 搜索文件中的magic number位置（检测头部偏移）
4. 对比标准header结构

前置条件：无特殊依赖（标准库即可）

注意：这是骨架脚本，需根据赛马娘实际加密方式调整
"""

import struct
import sys
import os

# IL2CPP metadata magic numbers
MAGIC_STANDARD = 0xFAB11BAF  # little-endian: AF 1B B1 FA
MAGIC_REVERSED = 0xAFB11BAF  # 某些版本

def check_magic(filepath):
    """检查文件头magic number"""
    with open(filepath, 'rb') as f:
        header = f.read(4)
        magic = struct.unpack('<I', header)[0]
        return magic

def search_magic_in_file(filepath, target_magic=None):
    """在文件中搜索magic number出现的位置"""
    if target_magic is None:
        target_magic = MAGIC_STANDARD
    
    target_bytes = struct.pack('<I', target_magic)
    
    with open(filepath, 'rb') as f:
        data = f.read()
    
    positions = []
    pos = 0
    while True:
        pos = data.find(target_bytes, pos)
        if pos == -1:
            break
        positions.append(pos)
        pos += 1
    
    return positions

def try_xor_decrypt(filepath, key_byte, output_path):
    """尝试单字节XOR解密"""
    with open(filepath, 'rb') as f:
        data = f.read()
    
    decrypted = bytes([b ^ key_byte for b in data])
    
    # 检查解密后的magic
    magic = struct.unpack('<I', decrypted[:4])[0]
    if magic == MAGIC_STANDARD:
        with open(output_path, 'wb') as f:
            f.write(decrypted)
        return True, magic
    return False, magic

def try_xor_key_sequence(filepath, keys, output_path):
    """尝试多字节XOR密钥序列解密"""
    with open(filepath, 'rb') as f:
        data = f.read()
    
    decrypted = bytearray(len(data))
    key_len = len(keys)
    
    for i in range(len(data)):
        decrypted[i] = data[i] ^ keys[i % key_len]
    
    magic = struct.unpack('<I', bytes(decrypted[:4]))[0]
    if magic == MAGIC_STANDARD:
        with open(output_path, 'wb') as f:
            f.write(bytes(decrypted))
        return True, magic
    return False, magic

def try_strip_prefix(filepath, prefix_size, output_path):
    """尝试截掉前缀"""
    with open(filepath, 'rb') as f:
        data = f.read()
    
    if prefix_size >= len(data):
        return False, 0
    
    stripped = data[prefix_size:]
    magic = struct.unpack('<I', stripped[:4])[0]
    if magic == MAGIC_STANDARD:
        with open(output_path, 'wb') as f:
            f.write(stripped)
        return True, magic
    return False, magic

def analyze_header(filepath):
    """分析metadata header结构"""
    with open(filepath, 'rb') as f:
        data = f.read(256)
    
    if len(data) < 256:
        print(f"文件太小: {len(data)} bytes")
        return
    
    magic = struct.unpack('<I', data[0:4])[0]
    version = struct.unpack('<I', data[4:8])[0]
    
    print(f"Magic: 0x{magic:08X} (expected: 0x{MAGIC_STANDARD:08X})")
    print(f"Version: {version}")
    
    if magic == MAGIC_STANDARD:
        print("[+] Standard metadata header detected")
        # 解析标准header
        if version >= 24:
            # v24+ header layout
            strings_offset = struct.unpack('<I', data[8:12])[0]
            strings_size = struct.unpack('<I', data[12:16])[0]
            print(f"  Strings offset: 0x{strings_offset:X}, size: {strings_size}")
    else:
        print("[-] Non-standard header - encryption suspected")

def main():
    if len(sys.argv) < 2:
        print("用法: python metadata_decrypt_helper.py <global-metadata.dat> [output.dat]")
        print()
        print("功能：")
        print("  1. 检查magic number")
        print("  2. 搜索文件中的magic位置")
        print("  3. 尝试常见解密方式")
        sys.exit(1)
    
    filepath = sys.argv[1]
    output_path = sys.argv[2] if len(sys.argv) > 2 else filepath + ".decrypted"
    
    if not os.path.exists(filepath):
        print(f"[-] File not found: {filepath}")
        sys.exit(1)
    
    file_size = os.path.getsize(filepath)
    print(f"[*] File: {filepath} ({file_size} bytes)")
    print()
    
    # Step 1: 检查magic
    print("=== Step 1: Check Magic Number ===")
    magic = check_magic(filepath)
    print(f"  Header magic: 0x{magic:08X}")
    
    if magic == MAGIC_STANDARD:
        print("  [+] Standard magic - metadata appears unencrypted")
        analyze_header(filepath)
        return
    elif magic == MAGIC_REVERSED:
        print("  [+] Reversed magic - try byte-swapping first 4 bytes")
    
    # Step 2: 搜索magic位置
    print()
    print("=== Step 2: Search Magic in File ===")
    positions = search_magic_in_file(filepath)
    if positions:
        print(f"  [+] Found magic at offsets: {[hex(p) for p in positions[:10]]}")
        if positions[0] != 0:
            print(f"  → Header offset detected: {positions[0]} bytes prefix")
            success, _ = try_strip_prefix(filepath, positions[0], output_path)
            if success:
                print(f"  [+] Stripped prefix → {output_path}")
                return
    else:
        print("  [-] Standard magic not found in file")
        # 搜索reversed magic
        positions_rev = search_magic_in_file(filepath, MAGIC_REVERSED)
        if positions_rev:
            print(f"  [+] Found reversed magic at: {[hex(p) for p in positions_rev[:10]]}")
    
    # Step 3: 尝试单字节XOR
    print()
    print("=== Step 3: Try Single-byte XOR ===")
    # 计算可能的key
    target_first_byte = MAGIC_STANDARD & 0xFF  # 0xAF
    with open(filepath, 'rb') as f:
        actual_first_byte = f.read(1)[0]
    possible_key = actual_first_byte ^ target_first_byte
    print(f"  Possible XOR key (from first byte): 0x{possible_key:02X}")
    
    success, _ = try_xor_decrypt(filepath, possible_key, output_path)
    if success:
        print(f"  [+] XOR decrypt succeeded with key 0x{possible_key:02X} → {output_path}")
        return
    
    # 尝试0-255全范围
    print("  Trying all 256 single-byte keys...")
    for key in range(256):
        success, decrypted_magic = try_xor_decrypt(filepath, key, output_path)
        if success:
            print(f"  [+] Found valid key: 0x{key:02X} → {output_path}")
            return
    print("  [-] No single-byte XOR key found")
    
    # Step 4: 输出分析建议
    print()
    print("=== Analysis ===")
    print("  Auto-decryption failed. Possible scenarios:")
    print("  1. Multi-byte XOR key (need to reverse LoadMetaData in libil2cpp.so)")
    print("  2. AES encryption (need to find key in .rodata)")
    print("  3. Header member reordering (need custom parser)")
    print("  4. Runtime-only decryption (use fridump/Zygisk-Il2CppDumper)")
    print()
    print("  Recommended next steps:")
    print("  a) Use Frida to hook LoadMetaData() and dump decrypted content")
    print("  b) Use Zygisk-Il2CppDumper for runtime dump")
    print("  c) Analyze libil2cpp.so in Ghidra to find decryption routine")

if __name__ == "__main__":
    main()
