#!/usr/bin/env python3
"""Repair CrackProof-obfuscated IL2CPP methodDefinition tokens.

Algorithm reimplemented from notunixian/HtMetadataDecrypt (MIT):
  https://github.com/notunixian/HtMetadataDecrypt
Source tool was tested by its author on Umamusume: Pretty Derby (Steam, Global).

Scope / caveats:
  * This repairs the low 24 bits of MethodDefinition.token only; it does not
    decrypt XORed metadata bodies or string literals.
  * v31 MethodDefinition is 0x24 bytes with token at +0x18.
  * Key = CRC32(first 128 bytes of the input file).
  * JP client is noted by the original author as using "something special";
    719 original metadata is already sequential (0x06000001...) and does not
    need this pass.

Usage:
  python3 crackproof_token_repair.py --check global-metadata.dat
  python3 crackproof_token_repair.py global-metadata.dat repaired.dat
"""
from __future__ import annotations

import argparse
import struct
import sys
import zlib
from pathlib import Path

MAGIC = 0xFAB11BAF


def method_def_layout(version: int, data: bytes, header: tuple[int, ...]) -> tuple[int, int]:
    """Return (method_def_size, token_offset) for the observed metadata layout."""
    if version in (22, 23):
        return 0x38, 0x38 - 0x20
    if version == 24:
        if header[2] == 264:  # stringLiteralOffset == 264
            return 0x20, 0x20 - 0x0C
        # Matches HtMetadataDecrypt's heuristic for v24 layouts.
        methods_offset = header[12]
        if methods_offset + 8 <= len(data):
            peek = struct.unpack_from("<I", data, methods_offset + 0xC)[0]
            size = 0x34 if (peek & 0xFF000000) == 0 else 0x38
            return size, size - 0x20
        return 0x38, 0x38 - 0x20
    if 27 <= version < 31:
        return 0x20, 0x20 - 0x0C
    if version >= 31:
        return 0x24, 0x24 - 0x0C
    raise ValueError(f"unsupported metadata version: {version}")


def decrypt_method_token(token: int, seed: int, max_range: int, modifier: int) -> int:
    current = token & 0xFFFFFFFF
    for _ in range(5):
        if current & 1:
            current = (modifier - current) & 0xFFFFFFFF
        shifted = current >> 1
        if shifted >= max_range:
            shifted = (modifier - shifted) & 0xFFFFFFFF
        current = (shifted - seed) & 0xFFFFFFFF
    return current


def restore_tokens(data: bytes) -> tuple[bytearray, dict]:
    if len(data) < 128:
        raise ValueError("metadata file too small")
    sanity, version = struct.unpack_from("<iI", data, 0)
    if sanity & 0xFFFFFFFF != MAGIC:
        raise ValueError(f"bad metadata sanity 0x{sanity & 0xFFFFFFFF:08X}")
    header = struct.unpack_from("<14i", data, 0)
    methods_offset, methods_size = header[12], header[13]
    if methods_offset < 0 or methods_size < 0 or methods_offset + methods_size > len(data):
        raise ValueError("invalid methodsOffset/methodsSize")
    method_def_size, token_offset = method_def_layout(version, data, header)
    if methods_size % method_def_size:
        raise ValueError(f"methodsSize {methods_size} not divisible by {method_def_size:#x}")
    count = methods_size // method_def_size
    token_offsets = [methods_offset + i * method_def_size + token_offset for i in range(count)]
    tokens = [struct.unpack_from("<I", data, off)[0] for off in token_offsets]
    lows = [t & 0xFFFFFF for t in tokens]
    ascending = sum(1 for i in range(count - 1) if lows[i] < lows[i + 1])
    is_v2 = method_def_size in (0x20, 0x24) and version >= 27

    key = zlib.crc32(data[:128]) & 0xFFFFFFFF
    max_token = max(lows) if lows else 0
    version_adjustment = 1 if is_v2 else 0
    max_range = max_token - version_adjustment
    if max_range < 2 or (max_range >> 1) == 0:
        return bytearray(data), {
            "version": version, "method_def_size": method_def_size, "count": count,
            "key": key, "max_token": max_token, "changed": 0,
            "ascending": ascending, "already_sequential": True,
        }
    modifier = 2 * max_range - 1
    seed = (max_range >> 2) + (key % (max_range >> 1))

    out = bytearray(data)
    changed = 0
    for off, token in zip(token_offsets, tokens):
        if is_v2:
            masked = token & 0xFFFFFF
            if masked != max_token and masked >= version_adjustment:
                decrypted = (decrypt_method_token(masked - 1, seed, max_range, modifier) + 1) & 0xFFFFFF
                new = (token & 0xFF000000) | decrypted
                struct.pack_into("<I", out, off, new)
                changed += 1
        else:
            if token != max_token and token < 0x80000000:
                new = decrypt_method_token(token, seed, max_range, modifier)
                struct.pack_into("<I", out, off, new)
                changed += 1
    new_lows = [struct.unpack_from("<I", out, off)[0] & 0xFFFFFF for off in token_offsets]
    new_ascending = sum(1 for i in range(count - 1) if new_lows[i] < new_lows[i + 1])
    return out, {
        "version": version, "method_def_size": method_def_size, "count": count,
        "key": key, "max_token": max_token, "changed": changed,
        "ascending_before": ascending, "ascending_after": new_ascending,
        "already_sequential": ascending > count * 0.99,
    }


def main() -> int:
    ap = argparse.ArgumentParser(description=__doc__)
    ap.add_argument("input", type=Path)
    ap.add_argument("output", nargs="?", type=Path)
    ap.add_argument("--check", action="store_true", help="report token layout without writing")
    ap.add_argument("--force", action="store_true", help="apply transform even if tokens already look sequential")
    args = ap.parse_args()
    data = args.input.read_bytes()
    out, info = restore_tokens(data)
    for k, v in info.items():
        if isinstance(v, int) and k not in ("count", "method_def_size", "version", "max_token"):
            print(f"{k}: 0x{v:08X}" if k == "key" else f"{k}: {v}")
        else:
            print(f"{k}: {v}")
    if args.check:
        return 0
    if not args.output:
        ap.error("output path required unless --check")
    if info["already_sequential"] and not args.force:
        print("tokens already look sequential; refusing to corrupt them (use --force to override)", file=sys.stderr)
        return 2
    args.output.write_bytes(out)
    print(f"wrote {args.output} ({len(out)} bytes)")
    return 0


if __name__ == "__main__":
    sys.exit(main())
