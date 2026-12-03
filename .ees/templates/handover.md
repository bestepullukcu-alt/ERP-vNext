# Teslim listesi ve zip — dışarı gidecek dosyalar

Planlama sohbeti (`.ees/skills/plan/SKILL.md` "Notlar ve teslim") ve takım sohbeti (MP38) aynı çağrıyı koşar; komut
çalıştırılmadan hemen önce bu dosya okunur. Hiçbir şey gönderilmez: dosyayı kişi taşır.

Dışarı gidecek ek, eksik notu ya da itiraz için sohbet, kişinin söylediği teslim klasöründe teslim listesini (ad, boyut,
SHA-256) ve zip'i hazırlar; tek dosyayı kişi taşır. Giden dosyalar önce o klasöre kopyalanır; orada aynı adda dosya
varsa kopyalanmaz, sahibe söylenir (`[ -e '<klasör>/<ad>' ] && echo ZATEN || cp '<yol>' '<klasör>/'`). Sonra tek çağrıda:
```bash
( set -o pipefail; cd '<teslim klasörü>' || exit 1; L=handover-list-YYYY-AA-GG.tsv; Z=handover-YYYY-AA-GG.zip
  [ -e "$L" ] || [ -e "$Z" ] && { echo "VAR $L $Z"; exit 1; }
  R=$(for f in '<dosya 1>' '<dosya 2>'; do h=$(shasum -a 256 -- "$f" | cut -c1-64); s=$(wc -c < "$f"); case "$f" in (*[*?[\\]*) h=;; esac
    [ ${#h} = 64 ] && [ -n "$s" ] && printf '%s\t%s\t%s\n' "$f" $((s)) "$h" || echo "TUTMUYOR $f"; done)
  case "$R" in *TUTMUYOR*) echo "$R"; exit 1;; esac; printf '%s\n' "$R" > "$L"; cut -f1 "$L" | zip -q "$Z" -@; zip -q "$Z" "$L"
  bad() { mv "$Z" "$Z.TUTMUYOR"; mv "$L" "$L.TUTMUYOR"; echo "TUTMUYOR $1"; exit 1; }
  while IFS=$'\t' read -r f s h; do g=$(unzip -p "$Z" "\\$f" | shasum -a 256 | cut -c1-64) && [ "$g" = "$h" ] && [ $(($(unzip -p "$Z" "\\$f" | wc -c))) = "$s" ] || bad "$f"; done < "$L"
  unzip -p "$Z" "$L" | cmp -s - "$L" || bad "$L"; unzip -l "$Z" )
```
`VAR`: o adda liste ya da zip daha önce kurulmuş; üstüne yazılmaz, ada sıra eklenir (`-2`). `TUTMUYOR`: dosya klasörde
yok, adında `*`, `?`, `[` ya da `\` var, özeti ya da boyutu hesaplanamadı ya da zip'in içi (ad, boyut, özet) listeyle aynı
değil; teslim yapılmaz, sahibe söylenir (kurulmuş liste ve zip `.TUTMUYOR` adını alır).
