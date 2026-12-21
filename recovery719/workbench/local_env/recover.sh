#!/usr/bin/env bash
# 还原一个方法区间并反编译统计。用法: source env.sh 后
#   bash recover.sh <start_index> <count> <tag>
# 例: bash recover.sh 112728 1 uncompress
set -euo pipefail
: "${C2IL:?先 source env.sh}"; : "${CSDECOMP:?}"; : "${SO:?}"; : "${META:?}"; : "${WORK:?}"
S="$1"; N="$2"; TAG="$3"; D="$WORK/out_$TAG"; mkdir -p "$D"; cd "$D"
env DOTNET_gcServer=0 CPP2IL_FILL_THREADS="${THREADS:-4}" CPP2IL_MAX_METHOD_BYTES="${MAXBYTES:-8000}" \
  CPP2IL_ONLY_ASSEMBLIES=umamusume CPP2IL_START_INDEX="$S" CPP2IL_COUNT="$N" CPP2IL_TRACE_IDISP=1 \
  dotnet "$C2IL" --force-binary-path "$SO" --force-metadata-path "$META" \
  --force-unity-version 2022.3.40 --output-as dll_il_recovery --output-to "$D" --low-memory-mode > cpp.log 2>&1 || true
echo "== 进度/成功 =="; grep -a '\[Progress\].*successful=' cpp.log | tail -1
echo "== 接口分派 =="; echo "excise ok: $(grep -ac 'excise .*: ok' cpp.log)  merge phis not dead: $(grep -ac 'merge phis not dead' cpp.log)"
echo "== 跳过 =="; echo "SkipMethod: $(grep -ac '\[SkipMethod\]' cpp.log)  too big: $(grep -ac 'is too big' cpp.log)"
DLL="$(find "$D" -name umamusume.dll | head -1)"
dotnet "$CSDECOMP" "$DLL" "$D/cs" > csdecomp.log 2>&1 || true
CSFILE="$D/cs/umamusume.cs"
echo "== 反编译 issue 总数 =="; grep -c 'NoteDecompilerIssue' "$CSFILE" || true
echo "产物: $DLL  $CSFILE"
