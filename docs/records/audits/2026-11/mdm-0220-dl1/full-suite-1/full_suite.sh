#!/bin/zsh
# MDM-0220-DL1 full-suite-1: the two MdmService test suites, unfiltered, Release, results in OUT. Exit != 0 if either is red.
ROOT=/Users/alitufanoglu/ERP-vNext/.claude/worktrees/mdm-0220-dl1-r2
OUT=docs/records/audits/2026-11/mdm-0220-dl1/full-suite-1
cd $ROOT || exit 2
cp "$0" $OUT/full_suite.sh  # the command itself, recorded with the evidence
export DITEN_TEST_MONGOD=/opt/homebrew/bin/mongod
gate() {
  for i in $(seq 1 31); do
    L=$(uptime | sed -E 's/.*load averages?: *([0-9.]+).*/\1/')
    echo "$(date -u +%FT%TZ) $1 · $(uptime)" >> $OUT/uptime.log
    if (( $(echo "$L <= 12" | bc) )); then return 0; fi
    sleep 60
  done
  echo "LOAD STUCK 30 min ($1)" >> $OUT/uptime.log; exit 4
}
ps -axo pid,lstart,command | grep -F mongod | grep -v grep > $OUT/mongod-before.txt
rc=0
gate app
dotnet test services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/Diten.MdmService.Application.Tests.csproj -c Release \
  --results-directory $OUT --logger "trx;LogFileName=mdm-app-full.trx" > $OUT/mdm-app-full.log 2>&1
a=$?; echo "app exit $a" | tee -a $OUT/exits.txt; [ $a -ne 0 ] && rc=1
gate api
dotnet test services/Diten.MdmService/tests/Diten.MdmService.Api.Tests/Diten.MdmService.Api.Tests.csproj -c Release \
  --results-directory $OUT --logger "trx;LogFileName=mdm-api-full.trx" > $OUT/mdm-api-full.log 2>&1
b=$?; echo "api exit $b" | tee -a $OUT/exits.txt; [ $b -ne 0 ] && rc=1
ps -axo pid,lstart,command | grep -F mongod | grep -v grep > $OUT/mongod-after.txt
exit $rc
