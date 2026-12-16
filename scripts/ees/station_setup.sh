#!/bin/bash
# EES work station setup (bash 3.2, macOS). Run from the code repository copy this file lives in:
#
#     bash scripts/ees/station_setup.sh <station code> <record repository address> [--home <folder>]
#
# In order, one Turkish line per step: checks the code; stops when <home>/.config/ees/paths (or station.json) is
# already there; makes <home>/.config/ees/private, writes the three-line paths file, makes <home>/EES-exchange when
# missing; clones the record with scripts/ees/record_sync.py; writes <home>/.config/ees/station.json WITHOUT `start`
# (the keeper starts nothing until the team adds the start command after its measurement); prints how to start and
# stop the keeper. It deletes nothing, overwrites nothing, uses no sudo, downloads nothing but the clone, and does not
# touch shell settings files or launchd. --home is for a rehearsal only (default $HOME).
set -u
export LC_ALL=C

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

# (a) code
code_shape='^[A-Z]{1,3}-[0-9]{2,4}$'
if [[ ! "$code" =~ $code_shape ]]; then
  stop "istasyon kodu biçimi ^[A-Z]{1,3}-[0-9]{2,4}$ değil: hiçbir şey kurulmadı"
fi
say "1/6 · istasyon kodu uygun: $code"

# (b) already set up?
ees="$home/.config/ees"
if [ -e "$ees/paths" ] || [ -L "$ees/paths" ]; then
  stop "bu bilgisayarda düzen kurulu görünüyor ($shown_home/.config/ees/paths var): hiçbir şeye dokunulmadı"
fi
if [ -e "$ees/station.json" ] || [ -L "$ees/station.json" ]; then
  stop "bu bilgisayarda bekçi ayarı var ($shown_home/.config/ees/station.json): hiçbir şeye dokunulmadı"
fi
say "2/6 · düzen kurulu değil: kuruluyor"

# (c) private folder, paths file, exchange root
mkdir -p "$ees/private" || stop "$shown_home/.config/ees/private kurulamadı"
set -o noclobber
printf '%s\n' '~/.config/ees/records' '~/.config/ees/private' '~/EES-exchange' > "$ees/paths" \
  || stop "paths dosyası yazılamadı"
set +o noclobber
if [ ! -e "$home/EES-exchange" ]; then
  mkdir "$home/EES-exchange" || stop "$shown_home/EES-exchange kurulamadı"
fi
say "3/6 · $shown_home/.config/ees/private, paths (3 satır) ve $shown_home/EES-exchange hazır"

# (d) clone the record
python3 -B "$repo/scripts/ees/record_sync.py" clone --remote "$remote" --record "$ees/records"
status=$?
if [ "$status" -ne 0 ]; then
  stop "kayıt deposu kopyalanamadı (record_sync.py çıkış $status): kurulan paths dosyası yerinde kaldı, hiçbir şey silinmedi"
fi
say "4/6 · kayıt deposu $shown_home/.config/ees/records klasörüne kopyalandı"

# (e) station.json without `start`
python3 -B - "$ees/station.json" "$code" "$repo" "$home/.local/state/ees-station" <<'PY' || stop "station.json yazılamadı (var olanın üzerine yazılmaz)"
import json, sys
path, code, repo, state_dir = sys.argv[1:]
with open(path, "x", encoding="utf-8") as handle:      # "x": an existing file is never overwritten
    json.dump({"code": code, "repo": repo, "state_dir": state_dir}, handle, ensure_ascii=False, indent=2)
    handle.write("\n")
PY
say "5/6 · $shown_home/.config/ees/station.json yazıldı (code, repo, state_dir)"

# (f) how to start and stop
if [ "$home" = "${HOME:-}" ]; then config_option=""; else config_option=" --config <--home>/.config/ees/station.json"; fi
say "6/6 · bekçiyi başlatmak için kod deposu klasöründe: python3 -B scripts/ees/station.py watch$config_option"
say "Durdurmak için: $shown_home/.local/state/ees-station/stop dosyasını oluşturun (bekçi sonraki bakışta çıkar)."
say "Başlatma komutu henüz ayarlı değil: bekçi hiçbir şey başlatmaz"
exit 0
