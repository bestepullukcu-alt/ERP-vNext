#!/bin/zsh
# MDM wave integration: MDM-0220-DL1 + MDM-FU07-DL1 merged on chore/ct/mdm-ct-02 — unfiltered Release suites.
# Usage: wave_full_suite.sh <out-dir>
set -u
OUT="$1"
cp "$0" "$OUT/full_suite.sh"
export DITEN_TEST_MONGOD=/opt/homebrew/bin/mongod
wait_load() {
  local i=0
  while :; do
    local l=$(sysctl -n vm.loadavg | awk '{print $2}')
    echo "yük $l $(date -u +%H:%M:%S)" >> "$OUT/load.txt"
    if awk -v l="$l" 'BEGIN{exit !(l<12)}'; then return 0; fi
    i=$((i+1)); [ $i -ge 30 ] && { echo "yük 30 dk 12 üstü" >> "$OUT/load.txt"; return 1; }
    sleep 60
  done
}
pgrep -lf mongod > "$OUT/mongod-before.txt" 2>&1
rc=0
wait_load || exit 4
dotnet build services/Diten.Platform/src/Diten.Platform.API -c Release > "$OUT/build-platform.log" 2>&1 || rc=1
for s in app api arch; do
  case $s in
    app)  P=services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/Diten.MdmService.Application.Tests.csproj ;;
    api)  P=services/Diten.MdmService/tests/Diten.MdmService.Api.Tests/Diten.MdmService.Api.Tests.csproj ;;
    arch) P=tests/architecture/TenantArchitecture.ArchitectureTests/TenantArchitecture.ArchitectureTests.csproj ;;
  esac
  wait_load || exit 4
  dotnet test "$P" -c Release --logger "trx;LogFileName=full-$s.trx" --results-directory "$OUT" > "$OUT/full-$s.log" 2>&1 || rc=1
done
python3 scripts/known_failures.py check "$OUT/full-arch.trx" --suite TenantArchitecture.ArchitectureTests > "$OUT/known-failures-arch.txt" 2>&1 || rc=1
pgrep -lf mongod > "$OUT/mongod-after.txt" 2>&1
exit $rc
