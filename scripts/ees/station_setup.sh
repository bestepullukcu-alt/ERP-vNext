#!/bin/bash
# EES work station setup (bash 3.2, macOS). Run from the code repository copy this file lives in:
#
#     bash scripts/ees/station_setup.sh <station code> <record repository address> [--home <folder>]
#
# In order, one Turkish line per step: checks the code; stops when <home>/.config/ees/paths, station.json or records
# is already there; makes <home>/.config/ees and its private/ (mode 700; an existing folder keeps its mode) and
# <home>/EES-exchange when missing; clones the record with scripts/ees/record_sync.py; ONLY when the clone succeeded
# writes the three-line paths file, then <home>/.config/ees/station.json (mode 600) with code, repo, state_dir and
# record but WITHOUT `start` (the keeper starts nothing until the team adds the start command after its measurement);
# prints how to start and stop the keeper and who may write to the record repository. It deletes nothing, overwrites
# nothing, uses no sudo, downloads nothing but the clone, and does not touch shell settings files or launchd.
# --home is for a rehearsal only (default $HOME).
set -u
export LC_ALL=C

LEFTOVER="Kurulum hiçbir şeyi silmez; yarım kalmış bir kurulumdan kalan klasörü başka bir ada siz taşıyın, sonra yeniden çalıştırın."

say() { printf '%s\n' "$1"; }
stop() { printf 'DUR · %s\n' "$1"; exit "${2:-1}"; }

if [ "$#" -lt 2 ]; then
  stop "kullanım: bash scripts/ees/station_setup.sh <istasyon kodu> <kayıt deposu adresi> [--home <klasör>]" 2
fi
code=$1
remote=$2
shift 2
home=${HOME:-}
if [ "$#" -gt 0 ]; then
  if [ "$#" -eq 2 ] && [ "$1" = "--home" ] && [ -n "$2" ]; then
    home=$2
  else
    stop "kullanım: yalnız --home <klasör> eklenebilir" 2
  fi
fi
case "$home" in
  /*) ;;
  *) stop "ev klasörü mutlak bir yol değil" 2 ;;
esac
[ -d "$home" ] || stop "ev klasörü yok" 2

here=$(dirname "$0")
repo=$(cd "$here/../.." && pwd -P) || stop "kod deposu klasörü bulunamadı" 2
if [ "$home" = "${HOME:-}" ]; then shown_home="~"; else shown_home="<--home>"; fi

# 1. code
code_shape='^[A-Z]{1,3}-[0-9]{2,4}$'
if [[ ! "$code" =~ $code_shape ]]; then
  stop "istasyon kodu biçimi ^[A-Z]{1,3}-[0-9]{2,4}$ değil: hiçbir şey kurulmadı"
fi
say "1/6 · istasyon kodu uygun: $code"

# 2. already set up? (a link counts, an empty folder counts)
ees="$home/.config/ees"
for name in paths station.json records; do
  if [ -e "$ees/$name" ] || [ -L "$ees/$name" ]; then
    stop "bu bilgisayarda düzen kurulu görünüyor ($shown_home/.config/ees/$name var): hiçbir şeye dokunulmadı. $LEFTOVER"
  fi
done
say "2/6 · düzen kurulu değil: kuruluyor"

# 3. folders: the ones made here are 700; an existing folder keeps its mode
if [ ! -d "$home/.config" ]; then
  mkdir -m 700 "$home/.config" || stop "$shown_home/.config kurulamadı"
fi
if [ ! -d "$ees" ]; then
  mkdir -m 700 "$ees" || stop "$shown_home/.config/ees kurulamadı"
fi
if [ ! -d "$ees/private" ]; then
  mkdir -m 700 "$ees/private" || stop "$shown_home/.config/ees/private kurulamadı"
fi
if [ ! -e "$home/EES-exchange" ]; then
  mkdir "$home/EES-exchange" || stop "$shown_home/EES-exchange kurulamadı"
fi
say "3/6 · $shown_home/.config/ees, private ve $shown_home/EES-exchange hazır"

# 4. clone the record; nothing else is written when it fails
python3 -B "$repo/scripts/ees/record_sync.py" clone --remote "$remote" --record "$ees/records"
status=$?
if [ "$status" -ne 0 ]; then
  stop "kayıt deposu kopyalanamadı (record_sync.py çıkış $status): paths ve station.json yazılmadı. $LEFTOVER"
fi
say "4/6 · kayıt deposu $shown_home/.config/ees/records klasörüne kopyalandı"

# 5. paths (three lines, exactly) and station.json (600, no `start`); neither overwrites
set -o noclobber
printf '%s\n' '~/.config/ees/records' '~/.config/ees/private' '~/EES-exchange' > "$ees/paths" \
  || stop "paths dosyası yazılamadı (var olanın üzerine yazılmaz)"
set +o noclobber
python3 -B - "$ees/station.json" "$code" "$repo" "$home/.local/state/ees-station" "$ees/records" <<'PY' || stop "station.json yazılamadı (var olanın üzerine yazılmaz)"
import json, os, sys
path, code, repo, state_dir, record = sys.argv[1:]
fd = os.open(path, os.O_WRONLY | os.O_CREAT | os.O_EXCL | getattr(os, "O_NOFOLLOW", 0), 0o600)   # never overwrites
with os.fdopen(fd, "w", encoding="utf-8") as handle:
    json.dump({"code": code, "repo": repo, "state_dir": state_dir, "record": record}, handle, ensure_ascii=False,
              indent=2)
    handle.write("\n")
PY
say "5/6 · paths (3 satır) ve $shown_home/.config/ees/station.json (code, repo, state_dir, record; kip 600) yazıldı"

# 6. how to start and stop; who may write to the record
say "6/6 · bekçiyi başlatmak için kod deposu klasöründe: python3 -B scripts/ees/station.py watch --config $(printf '%q' "$ees/station.json")"
say "Durdurmak için: $shown_home/.local/state/ees-station/stop dosyasını oluşturun (bekçi sonraki bakışta çıkar)."
say "Kayıt deposuna yazabilen herkes bu istasyonda iş başlattırabilir: depoya yazma iznini yalnız sahibin ve istasyonun hesabına verin."
say "Başlatma komutu henüz ayarlı değil: bekçi hiçbir şey başlatmaz"
exit 0
