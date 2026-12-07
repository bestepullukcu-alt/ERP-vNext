#!/bin/zsh
# MDM-FU07-DL1 full-suite-1 — three suites, no filter, Release; TRX + log per suite into the out dir.
# Usage (repo root): zsh full_suite.sh <out-dir>
# Exit: 0 only when every suite's dotnet test exits 0 AND known_failures check (architecture suite) exits 0.
OUT=$1
[[ -n "$OUT" && -d "$OUT" ]] || { echo "out dir missing: $OUT"; exit 2; }
cp "$0" "$OUT/full_suite.sh"
export DITEN_TEST_MONGOD=/opt/homebrew/bin/mongod
ps -axo pid,lstart,command | grep -F mongod | grep -v grep | grep -v 'zsh -c' > "$OUT/mongod-before.txt"

gate() { # machine load rule: wait while 1-min load > 12; give up after 15 minutes
  for i in $(seq 1 16); do
    l=$(uptime | sed -E 's/.*load averages?: ([0-9.,]+).*/\1/' | tr ',' '.')
    echo "$(date -u +%FT%TZ) $1 yük 1dk $l (eşik 12)"
    (( $(echo "$l <= 12" | bc) )) && return 0
    [[ $i -lt 16 ]] && sleep 60
  done
  echo "YÜK KAPISI: 15 dakikada 12'nin altına inmedi ($1)"; return 4
}

rc=0
for pair in \
  "app services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/Diten.MdmService.Application.Tests.csproj" \
  "api services/Diten.MdmService/tests/Diten.MdmService.Api.Tests/Diten.MdmService.Api.Tests.csproj" \
  "arch tests/architecture/TenantArchitecture.ArchitectureTests/TenantArchitecture.ArchitectureTests.csproj"; do
  name=${pair%% *}; proj=${pair#* }
  gate "$name" || exit 4
  echo "== $name: dotnet test $proj -c Release (süzgeçsiz)"
  dotnet test "$proj" -c Release --logger "trx;LogFileName=$PWD/$OUT/full-$name.trx" > "$OUT/full-$name.log" 2>&1
  t=$?
  echo "$name dotnet çıkış $t"; tail -2 "$OUT/full-$name.log"
  [[ $t -ne 0 ]] && rc=1
done

python3 scripts/known_failures.py check "$OUT/full-arch.trx" --suite TenantArchitecture.ArchitectureTests > "$OUT/known-failures-arch.txt" 2>&1
k=$?
echo "known_failures arch çıkış $k"; cat "$OUT/known-failures-arch.txt"
[[ $k -ne 0 ]] && rc=1

ps -axo pid,lstart,command | grep -F mongod | grep -v grep | grep -v 'zsh -c' > "$OUT/mongod-after.txt"
echo "full_suite çıkış $rc"
exit $rc
