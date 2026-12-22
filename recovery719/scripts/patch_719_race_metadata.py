#!/usr/bin/env python3
"""Apply the 719 Race/RaceInstance + DailyRaceReplayCheckResponse metadata fixes.

Input is the pre-race-fix synthetic metadata (sha256 71186d41...bbec).
Output is the metadata used by rt70-rt80 (sha256 27301d3f...6e0e).

Fixes encoded as exact row overrides (row, new encoded type index):
  * fields: RaceInfo fields whose type index pointed at same-named nested helper types
    (`Race`/`RaceInstance`) are redirected to the real types (107421/107453).
  * methods: RaceInfo method return types fixed from the same helper indices.
  * parameters: RaceInfo parameters fixed, plus RaceReplayCheckInfoDaily::.ctor parameter 1
    redirected from the global `CommonResponse` to the nested
    `DailyRaceReplayCheckResponse.CommonResponse` (96424).
"""
import argparse
import hashlib
import struct

BASELINE_SHA256 = "71186d416e405ef0b8fc77a6792446124e47cd49581cda5356baa5a12631bbec"
EXPECTED_SHA256 = "27301d3f31d1db03d95b95e52629300c135f524a6e5a35b3fe3ab6edd7926e0e"

SECTIONS = [
    "stringLiteral", "stringLiteralData", "string", "events", "properties", "methods",
    "parameterDefaultValues", "fieldDefaultValues", "fieldAndParameterDefaultValueData",
    "fieldMarshaledSizes", "parameters", "fields", "genericParameters",
    "genericParameterConstraints", "genericContainers", "nestedTypes", "interfaces",
    "vtableMethods", "interfaceOffsets", "typeDefinitions", "images", "assemblies",
    "fieldRefs", "referencedAssemblies", "attributeData", "attributeDataRange",
    "unresolvedIndirectCallParameterTypes", "unresolvedIndirectCallParameterRanges",
    "windowsRuntimeTypeNames", "windowsRuntimeStrings", "exportedTypeDefinitions",
]

FIELD_TYPE_OVERRIDES = {
    38466: 107453,  # 129703 -> 107453
    41188: 107421,  # 122397 -> 107421
    41721: 107453,  # 129703 -> 107453
    41756: 107453,  # 129703 -> 107453
    54349: 107453,  # 129703 -> 107453
    54861: 107453,  # 129703 -> 107453
    62720: 107453,  # 129703 -> 107453
    62777: 107453,  # 129703 -> 107453
    73674: 107453,  # 129703 -> 107453
    73675: 107421,  # 92657 -> 107421
    80084: 107421,  # 92657 -> 107421
    80085: 107453,  # 129703 -> 107453
    80576: 107453,  # 129703 -> 107453
    81349: 107421,  # 92657 -> 107421
    89166: 107421,  # 92657 -> 107421
    89180: 107421,  # 92657 -> 107421
    89196: 107421,  # 92657 -> 107421
    92179: 107421,  # 92657 -> 107421
    92180: 107453,  # 129703 -> 107453
    93808: 107453,  # 129703 -> 107453
    93820: 107453,  # 129703 -> 107453
    95012: 107453,  # 129703 -> 107453
    95014: 107421,  # 92657 -> 107421
    95394: 107453,  # 129703 -> 107453
    95395: 107421,  # 92657 -> 107421
    96333: 107421,  # 92657 -> 107421
    114468: 107453,  # 129703 -> 107453
    129975: 107453,  # 129703 -> 107453
}

METHOD_RETURN_OVERRIDES = {
    52053: 107421,  # 122397 -> 107421
    53047: 107453,  # 129703 -> 107453
    53924: 107453,  # 129703 -> 107453
    64631: 107453,  # 129703 -> 107453
    90323: 107453,  # 129703 -> 107453
    90324: 107421,  # 92657 -> 107421
    93077: 107421,  # 92657 -> 107421
    100913: 107453,  # 129703 -> 107453
    100923: 107421,  # 92657 -> 107421
    101115: 107421,  # 92657 -> 107421
    101183: 107421,  # 92657 -> 107421
    108192: 107453,  # 129703 -> 107453
    108193: 107421,  # 92657 -> 107421
    113108: 107421,  # 92657 -> 107421
    113109: 107453,  # 129703 -> 107453
    118166: 107453,  # 129703 -> 107453
    118167: 107421,  # 92657 -> 107421
    118358: 107453,  # 129703 -> 107453
    170132: 107453,  # 129703 -> 107453
    170432: 107453,  # 129703 -> 107453
    170485: 107453,  # 129703 -> 107453
}

PARAMETER_TYPE_OVERRIDES = {
    38713: 107453,  # 129703 -> 107453
    41293: 107453,  # 129703 -> 107453
    41341: 107453,  # 129703 -> 107453
    41478: 107453,  # 129703 -> 107453
    41480: 107453,  # 129703 -> 107453
    41482: 107453,  # 129703 -> 107453
    41509: 107421,  # 122397 -> 107421
    41511: 107421,  # 122397 -> 107421
    41514: 107421,  # 122397 -> 107421
    41518: 107421,  # 122397 -> 107421
    41522: 107421,  # 122397 -> 107421
    41525: 107421,  # 122397 -> 107421
    41532: 107453,  # 129703 -> 107453
    41580: 107453,  # 129703 -> 107453
    49706: 107453,  # 129703 -> 107453
    49728: 107453,  # 129703 -> 107453
    49735: 107453,  # 129703 -> 107453
    49740: 107453,  # 129703 -> 107453
    49743: 107453,  # 129703 -> 107453
    49749: 107453,  # 129703 -> 107453
    49905: 107453,  # 129703 -> 107453
    67909: 107453,  # 129703 -> 107453
    68275: 107453,  # 129703 -> 107453
    68277: 107453,  # 129703 -> 107453
    68503: 107421,  # 92657 -> 107421
    68504: 107453,  # 129703 -> 107453
    68505: 107453,  # 129703 -> 107453
    68558: 107421,  # 92657 -> 107421
    68591: 107453,  # 129703 -> 107453
    68629: 107421,  # 92657 -> 107421
    68692: 107421,  # 92657 -> 107421
    69543: 107421,  # 92657 -> 107421
    70468: 107421,  # 92657 -> 107421
    73483: 107421,  # 92657 -> 107421
    73768: 107421,  # 92657 -> 107421
    73770: 107421,  # 92657 -> 107421
    73772: 107421,  # 92657 -> 107421
    73774: 107421,  # 92657 -> 107421
    73776: 107421,  # 92657 -> 107421
    73778: 107421,  # 92657 -> 107421
    73780: 107421,  # 92657 -> 107421
    73782: 107421,  # 92657 -> 107421
    73784: 107421,  # 92657 -> 107421
    73786: 107421,  # 92657 -> 107421
    73789: 107421,  # 92657 -> 107421
    73792: 107421,  # 92657 -> 107421
    74547: 107453,  # 129703 -> 107453
    74551: 107453,  # 129703 -> 107453
    74553: 107453,  # 129703 -> 107453
    74555: 107453,  # 129703 -> 107453
    75197: 107421,  # 92657 -> 107421
    75205: 107421,  # 92657 -> 107421
    77009: 107453,  # 129703 -> 107453
    77033: 96424,  # 128738 -> 96424
    77832: 107453,  # 129703 -> 107453
    77835: 107453,  # 129703 -> 107453
    77837: 107453,  # 129703 -> 107453
    77841: 107453,  # 129703 -> 107453
    77944: 107453,  # 129703 -> 107453
    77976: 107453,  # 129703 -> 107453
    77977: 107421,  # 92657 -> 107421
    77989: 107421,  # 92657 -> 107421
    78979: 107453,  # 129703 -> 107453
    79083: 107421,  # 92657 -> 107421
    96152: 107453,  # 129703 -> 107453
    100474: 107453,  # 129703 -> 107453
    100475: 107453,  # 129703 -> 107453
    111609: 107453,  # 129703 -> 107453
    111610: 107453,  # 129703 -> 107453
}


def main() -> None:
    ap = argparse.ArgumentParser()
    ap.add_argument("--input", default="/home/user/work/uma719_global-metadata.pre_racefix.dat")
    ap.add_argument("--output", default="/home/user/work/uma719_global-metadata.dat")
    args = ap.parse_args()

    data = bytearray(open(args.input, "rb").read())
    digest = hashlib.sha256(data).hexdigest()
    if digest != BASELINE_SHA256:
        raise SystemExit(f"unexpected input sha256: {digest}")

    header = struct.unpack_from("<Ii" + "ii" * len(SECTIONS), data, 0)
    offsets = {name: header[2 + 2 * i] for i, name in enumerate(SECTIONS)}

    def apply(section: str, row_size: int, field_offset: int, overrides: dict[int, int]) -> None:
        base = offsets[section]
        for row, new_value in overrides.items():
            struct.pack_into("<i", data, base + row * row_size + field_offset, new_value)

    apply("fields", 12, 4, FIELD_TYPE_OVERRIDES)
    apply("methods", 36, 8, METHOD_RETURN_OVERRIDES)
    apply("parameters", 12, 8, PARAMETER_TYPE_OVERRIDES)

    out_digest = hashlib.sha256(data).hexdigest()
    if out_digest != EXPECTED_SHA256:
        raise SystemExit(f"patched sha256 mismatch: {out_digest}")
    open(args.output, "wb").write(data)
    print(f"wrote {args.output}: {len(data)} B sha256={out_digest}")


if __name__ == "__main__":
    main()
