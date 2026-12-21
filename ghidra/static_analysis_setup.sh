#!/bin/bash
# 赛马娘IL2CPP静态分析一键脚本骨架
# 
# 前置条件：
#   - Il2CppDumper (https://github.com/Perfare/Il2CppDumper/releases)
#   - Ghidra (https://ghidra-sre.org)
#   - libil2cpp.so 和 global-metadata.dat
#
# 注意：这是骨架脚本，需根据实际路径调整

set -e

SCRIPT_DIR="$(cd "$(dirname "$0")" && pwd)"
WORK_DIR="${SCRIPT_DIR}/analysis_workspace"
DUMPER_DIR="${SCRIPT_DIR}/tools/Il2CppDumper"
GHIDRA_DIR="${SCRIPT_DIR}/tools/ghidra"

# 输入文件路径（需修改为实际路径）
LIB_IL2CPP="${SCRIPT_DIR}/input/libil2cpp.so"
METADATA="${SCRIPT_DIR}/input/global-metadata.dat"

mkdir -p "${WORK_DIR}"

echo "=== Step 1: Il2CppDumper ==="
if [ -f "${DUMPER_DIR}/Il2CppDumper" ]; then
    cd "${WORK_DIR}"
    # 运行Il2CppDumper
    "${DUMPER_DIR}/Il2CppDumper" "${LIB_IL2CPP}" "${METADATA}" "${WORK_DIR}/dump_output"
    echo "[+] Dump complete. Output in ${WORK_DIR}/dump_output/"
    echo "    Files: dump.cs, script.json, ghidra.py, ida.py, il2cpp.h, stringliteral.json"
else
    echo "[-] Il2CppDumper not found at ${DUMPER_DIR}"
    echo "    Download from: https://github.com/Perfare/Il2CppDumper/releases"
    echo "    Place in: ${DUMPER_DIR}/"
fi

echo ""
echo "=== Step 2: 检查metadata是否加密 ==="
# 检查文件头magic number
MAGIC=$(xxd -l 4 -p "${METADATA}" 2>/dev/null || echo "unknown")
echo "    File header: ${MAGIC}"
if [ "${MAGIC}" = "fab11baf" ] || [ "${MAGIC}" = "afb11baf" ]; then
    echo "    [+] Metadata magic number OK (standard)"
else
    echo "    [!] Metadata magic number non-standard - may be encrypted!"
    echo "    建议："
    echo "      1. 使用Zygisk-Il2CppDumper运行时dump"
    echo "      2. 或用fridump从内存提取解密后的metadata"
    echo "      3. 或在libil2cpp.so中搜索LoadMetaData函数分析解密逻辑"
fi

echo ""
echo "=== Step 3: Ghidra批量分析 ==="
echo "    打开Ghidra并执行以下步骤："
echo "    1. File → New Project → Non-Shared Project"
echo "    2. File → Import File → ${LIB_IL2CPP}"
echo "    3. 选择正确的架构（ARM64/x86_64）"
echo "    4. 等待Auto Analysis完成"
echo "    5. File → Parse C Source → 添加 ${WORK_DIR}/dump_output/il2cpp.h"
echo "       Parse Options: -D_GHIDRA_"
echo "    6. Window → Script Manager → 添加 ${WORK_DIR}/dump_output/ 目录"
echo "    7. 运行 ghidra.py → 选择 script.json"
echo "    8. 等待函数重命名完成"
echo ""
echo "    定位目标方法："
echo "    - 在Symbol Filter中搜索 'WorkSingleModeData'"
echo "    - 或在Go to Address中输入 base + RVA"

echo ""
echo "=== Step 4: 搜索目标方法RVA ==="
if [ -f "${WORK_DIR}/dump_output/dump.cs" ]; then
    echo "    在dump.cs中搜索WorkSingleModeData相关方法："
    grep -n "WorkSingleModeData" "${WORK_DIR}/dump_output/dump.cs" | head -50 || echo "    未找到"
    echo ""
    echo "    在dump.cs中搜索Gallop命名空间关键类："
    grep -n "^public class\|^public static class\|^public sealed class" "${WORK_DIR}/dump_output/dump.cs" | grep -i "gallop\|work\|single\|mode\|training\|race" | head -30 || echo "    未找到"
else
    echo "    dump.cs not found. Run Il2CppDumper first."
fi

echo ""
echo "=== Done ==="
echo "下一步：在Ghidra中分析目标方法的native代码"
