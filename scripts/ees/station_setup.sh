#!/bin/bash
# EES work station setup (bash 3.2, macOS). Run from the code repository copy this file lives in:
#
#     bash scripts/ees/station_setup.sh <station code> <record repository address> [--home <folder>] [--claude <path>]
#
# In order, one Turkish line per step: checks the code; finds the Claude command line tool (--claude, else
# `command -v claude`, else <home>/.local/bin/claude) and screen (/usr/bin/screen, else `command -v screen`), each an
# absolute path to an executable regular file (or a link to one); a --claude that is not such a file stops the setup
# before anything is written; stops when <home>/.config/ees/paths or station.json is already there, and when records
# is there unless it is the leftover of a first clone that did not finish: a real folder (no link) that holds
# nothing but a real `.git` folder (no link) while paths and station.json are missing; then the same clone is tried
# again (the sync tool decides about the address; its refusal is passed on as it is); makes
# <home>/.config/ees, its private/ and <home>/EES-exchange when missing (mode 700; an existing folder keeps its
# mode; .config or .config/ees as a link stops the setup); clones the record with scripts/ees/record_sync.py; ONLY when the clone succeeded writes the three-line
# paths file, then <home>/.config/ees/station.json (mode 600) with code, repo, state_dir, record and, when both tools
# were found, `start`: screen -D -m -S {name} <claude> -n {name} --remote-control {name} --permission-mode default
# {prompt} (measured on the team's Mac: the starting process lives as long as the session). When a tool is missing
# `start` is not written and the keeper starts nothing. Prints how to start and stop the keeper and who may write to
# the record repository. It deletes nothing, overwrites nothing, uses no sudo, downloads nothing but the clone, never
# runs claude, and does not touch shell settings files or launchd. --home is for a rehearsal only (default $HOME).
set -u
export LC_ALL=C

LEFTOVER="Kurulum hiçbir şeyi silmez; yarım kalmış bir kurulumdan kalan klasörü başka bir ada siz taşıyın, sonra yeniden çalıştırın."
USAGE="kullanım: bash scripts/ees/station_setup.sh <istasyon kodu> <kayıt deposu adresi> [--home <klasör>] [--claude <mutlak yol>]"

say() { printf '%s\n' "$1"; }
stop() { printf 'DUR · %s\n' "$1"; exit "${2:-1}"; }
# an absolute path to an executable regular file (-f and -x follow a link to one)
usable_tool() { case "$1" in /*) [ -f "$1" ] && [ -x "$1" ] ;; *) return 1 ;; esac; }

if [ "$#" -lt 2 ]; then
  stop "$USAGE" 2
fi
code=$1
remote=$2
shift 2
home=${HOME:-}
home_given=0
claude_given=""
claude_option=0
while [ "$#" -gt 0 ]; do
  case "$1" in
    --home)
      [ "$#" -ge 2 ] && [ -n "$2" ] || stop "$USAGE" 2
      home=$2; home_given=1; shift 2 ;;
    --claude)
      [ "$#" -ge 2 ] || stop "$USAGE" 2
      claude_given=$2; claude_option=1; shift 2 ;;
    *) stop "$USAGE" 2 ;;
  esac
done
case "$home" in
  /*) ;;
  *) stop "ev klasörü mutlak bir yol değil" 2 ;;
esac
[ -d "$home" ] || stop "ev klasörü yok" 2

here=$(dirname "$0")
repo=$(cd "$here/../.." && pwd -P) || stop "kod deposu klasörü bulunamadı" 2
# without --home every path under the home folder is printed with ~; with --home (a rehearsal) as <--home>/... and
# runnable paths stay absolute
if [ "$home_given" -eq 1 ]; then shown_home="<--home>"; else shown_home="~"; fi
shown_path() {
  if [ "$home_given" -eq 0 ]; then
    case "$1" in
      "$home"/*) printf '~/%s' "${1#"$home"/}"; return ;;
    esac
  fi
  printf '%s' "$1"
}

# 1. code
code_shape='^[A-Z]{1,3}-[0-9]{2,4}$'
if [[ ! "$code" =~ $code_shape ]]; then
  stop "istasyon kodu biçimi ^[A-Z]{1,3}-[0-9]{2,4}$ değil: hiçbir şey kurulmadı"
fi
say "1/7 · istasyon kodu uygun: $code"

# 2. tools; claude is never run here
claude=""
if [ "$claude_option" -eq 1 ]; then
  usable_tool "$claude_given" \
    || stop "Claude komut satırı aracı bulunamadı: --claude mutlak ve çalıştırılabilir bir dosya olmalı. Hiçbir şey yazılmadı."
  claude=$claude_given
else
  found=$(command -v claude 2>/dev/null || true)
  if usable_tool "$found"; then
    claude=$found
  elif usable_tool "$home/.local/bin/claude"; then
    claude="$home/.local/bin/claude"
  fi
fi
screen=""
if usable_tool /usr/bin/screen; then
  screen=/usr/bin/screen
else
  found=$(command -v screen 2>/dev/null || true)
  if usable_tool "$found"; then screen=$found; fi
fi
missing=""
[ -n "$claude" ] || missing="Claude komut satırı aracı (claude)"
if [ -z "$screen" ]; then
  if [ -n "$missing" ]; then missing="$missing ve screen"; else missing="screen"; fi
fi
if [ -n "$claude" ]; then claude_shown=$(shown_path "$claude"); else claude_shown="bulunamadı"; fi
say "2/7 · araçlar: claude $claude_shown · screen ${screen:-bulunamadı}"

# 3. already set up? (a link counts, an empty folder counts); .config and .config/ees are never followed as links
ees="$home/.config/ees"
if [ -L "$home/.config" ]; then
  stop "$shown_home/.config sembolik bağ: hiçbir şey yazılmadı"
fi
if [ -L "$ees" ]; then
  stop "$shown_home/.config/ees sembolik bağ: hiçbir şey yazılmadı"
fi
for name in paths station.json; do
  if [ -e "$ees/$name" ] || [ -L "$ees/$name" ]; then
    stop "bu bilgisayarda düzen kurulu görünüyor ($shown_home/.config/ees/$name var): hiçbir şeye dokunulmadı."
  fi
done
records="$ees/records"
if [ -e "$records" ] || [ -L "$records" ]; then
  # only the leftover of a first clone that did not finish is taken up again: a real folder holding a real .git only
  leftover_only=0
  if [ -d "$records" ] && [ ! -L "$records" ] && [ -d "$records/.git" ] && [ ! -L "$records/.git" ]; then
    shopt -s dotglob nullglob
    entries=("$records"/*)
    shopt -u dotglob nullglob
    if [ "${#entries[@]}" -eq 1 ] && [ "${entries[0]}" = "$records/.git" ]; then
      leftover_only=1
    fi
  fi
  if [ "$leftover_only" -ne 1 ]; then
    stop "bu bilgisayarda düzen kurulu görünüyor ($shown_home/.config/ees/records var): hiçbir şeye dokunulmadı. $LEFTOVER"
  fi
  say "3/7 · yarım kalmış kopya bulundu (yalnız .git): yeniden deneniyor"
else
  say "3/7 · düzen kurulu değil: kuruluyor"
fi

# 4. folders: the ones made here are 700; an existing folder keeps its mode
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
  mkdir -m 700 "$home/EES-exchange" || stop "$shown_home/EES-exchange kurulamadı"
fi
say "4/7 · $shown_home/.config/ees, private ve $shown_home/EES-exchange hazır"

# 5. clone the record; nothing else is written when it fails
python3 -B "$repo/scripts/ees/record_sync.py" clone --remote "$remote" --record "$ees/records"
status=$?
if [ "$status" -ne 0 ]; then
  stop "kayıt deposu kopyalanamadı (record_sync.py çıkış $status): paths ve station.json yazılmadı, hiçbir şey silinmedi. Erişim sorunuysa düzelince aynı komutu yeniden çalıştırın; adres değiştiyse ya da klasör doluysa kalan klasörü başka bir ada siz taşıyın."
fi
say "5/7 · kayıt deposu $shown_home/.config/ees/records klasörüne kopyalandı"

# 6. paths (three lines, exactly) and station.json (600; `start` only when both tools were found); neither overwrites
set -o noclobber
printf '%s\n' '~/.config/ees/records' '~/.config/ees/private' '~/EES-exchange' > "$ees/paths" \
  || stop "paths dosyası yazılamadı (var olanın üzerine yazılmaz)"
set +o noclobber
python3 -B - "$ees/station.json" "$code" "$repo" "$home/.local/state/ees-station" "$ees/records" "$screen" "$claude" <<'PY' || stop "station.json yazılamadı (var olanın üzerine yazılmaz)"
import json, os, sys
path, code, repo, state_dir, record, screen, claude = sys.argv[1:]
settings = {"code": code, "repo": repo, "state_dir": state_dir, "record": record}
if screen and claude:
    settings["start"] = [screen, "-D", "-m", "-S", "{name}", claude, "-n", "{name}", "--remote-control", "{name}",
                         "--permission-mode", "default", "{prompt}"]
fd = os.open(path, os.O_WRONLY | os.O_CREAT | os.O_EXCL | getattr(os, "O_NOFOLLOW", 0), 0o600)   # never overwrites
with os.fdopen(fd, "w", encoding="utf-8") as handle:
    json.dump(settings, handle, ensure_ascii=False, indent=2)
    handle.write("\n")
PY
if [ -z "$missing" ]; then fields="code, repo, state_dir, record, start"; else fields="code, repo, state_dir, record"; fi
say "6/7 · paths (3 satır) ve $shown_home/.config/ees/station.json ($fields; kip 600) yazıldı"

# 7. what the person does next
if [ "$home_given" -eq 1 ]; then config=$(printf '%q' "$ees/station.json"); else config="~/.config/ees/station.json"; fi
if command -v caffeinate >/dev/null 2>&1; then awake="caffeinate -i "; else awake=""; fi
STOP_LINE="Durdurmak için: $shown_home/.local/state/ees-station/stop dosyasını oluşturun (bekçi sonraki bakışta çıkar)."
TRUST="Kayıt deposuna yazabilen herkes bu istasyonda iş başlattırabilir: depoya yazma iznini yalnız sahibin ve istasyonun hesabına verin."
if [ -n "$claude" ]; then claude_line=$(shown_path "$claude"); else claude_line="claude"; fi
say "7/7 · kurulum bitti"
say "Bir kez yapın: kod deposu klasöründe $claude_line --remote-control kurulum-denemesi komutunu çalıştırın; klasöre güven ve uzaktan kumanda sorularına evet deyin, /exit ile çıkın (bu yapılmadan bekçinin açtığı oturum görünmeden takılır)."
say "Bekçiyi başlatmak için kod deposu klasöründe: ${awake}python3 -B scripts/ees/station.py watch --config $config"
say "$STOP_LINE"
say "Oturumlar elle izin kipinde açılır: sorular ve izin istekleri size (telefonunuzdaki ya da öbür bilgisayarınızdaki Claude) gelir; siz cevaplamadan iş ilerlemez."
say "$TRUST"
if [ -z "$missing" ]; then
  say "Başlatma komutu ayarlandı: bekçi, bu istasyonun koduna atanmış işi görünce bir oturum açar."
else
  say "$missing bulunamadı: bekçi hiçbir şey başlatmaz"
fi
exit 0
