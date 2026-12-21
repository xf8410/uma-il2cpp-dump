#!/usr/bin/env bash
# 719 IL2CPP 本地还原环境一键搭建（Linux x64，无需 SDK，只用预编译二进制 + .NET 10 运行时）
# 用法: bash setup_local.sh [工作目录]   默认 ./uma719_env
# 可选: GH_TOKEN=xxx（私有仓或限流时用；本仓公开，可不填）
set -euo pipefail
WORK="${1:-$PWD/uma719_env}"; REPO="xf8410/uma-il2cpp-dump"; REF="main"
mkdir -p "$WORK"; WORK="$(cd "$WORK" && pwd)"; cd "$WORK"
echo "[1/5] .NET 10 运行时"
if [ ! -x "$WORK/dotnet/dotnet" ]; then
  curl -sSL https://dot.net/v1/dotnet-install.sh -o dotnet-install.sh
  bash dotnet-install.sh --channel 10.0 --runtime dotnet --install-dir "$WORK/dotnet" >/dev/null
fi
export DOTNET_ROOT="$WORK/dotnet"; export PATH="$WORK/dotnet:$PATH"
dotnet --list-runtimes | head -1
fetch(){ local f="$1" out="$2"; [ -s "$out" ] && { echo "  已有 $out"; return; }
  if [ -n "${GH_TOKEN:-}" ]; then
    curl -fsSL -H "Authorization: token $GH_TOKEN" -H "Accept: application/vnd.github.raw" \
      "https://api.github.com/repos/$REPO/contents/$f?ref=$REF" -o "$out"
  else
    curl -fsSL -H "Accept: application/vnd.github.raw" \
      "https://api.github.com/repos/$REPO/contents/$f?ref=$REF" -o "$out" \
    || curl -fsSL "https://raw.githubusercontent.com/$REPO/$REF/$f" -o "$out"
  fi; echo "  下载 $out ($(wc -c <"$out") B)"; }
echo "[2/5] 拉取仓库资产"
fetch recovery719/workbench/tools/cpp2il_bin_linux-x64.tgz cpp2il_bin.tgz
fetch recovery719/workbench/tools/csdecomp_linux-x64.tgz   csdecomp.tgz
fetch recovery719/artifacts/libil2cpp_original_719.so.gz   so.gz
fetch recovery719/artifacts/uma719_global-metadata.dat     metadata.dat
fetch recovery719/workbench/uma_method_map.tsv.gz          map.tsv.gz
echo "[3/5] 解压"
mkdir -p c2bin csdecomp
tar -xzf cpp2il_bin.tgz -C c2bin
tar -xzf csdecomp.tgz   -C csdecomp
[ -f libil2cpp.so ] || gunzip -c so.gz > libil2cpp.so
echo "[4/5] 校验 so sha256"
echo "e6ca38d10a89c425650537db9bbda252c24bd57c488277f5935e11e45f1c645b8  libil2cpp.so" | sha256sum -c -
C2="$(find c2bin -name Cpp2IL.dll | grep -v '/ref' | head -1)"
CS="$(find csdecomp/bin -name csdecomp.dll | head -1)"
[ -n "$C2" ] && [ -n "$CS" ]
echo "[5/5] 完成"
cat > env.sh <<EOF
export DOTNET_ROOT="$WORK/dotnet"
export PATH="$WORK/dotnet:\$PATH"
export C2IL="$WORK/$C2"
export CSDECOMP="$WORK/$CS"
export SO="$WORK/libil2cpp.so"
export META="$WORK/metadata.dat"
export MAP="$WORK/map.tsv.gz"
export WORK="$WORK"
EOF
echo "后续命令前先: source $WORK/env.sh"
echo "Cpp2IL=$C2  csdecomp=$CS"
