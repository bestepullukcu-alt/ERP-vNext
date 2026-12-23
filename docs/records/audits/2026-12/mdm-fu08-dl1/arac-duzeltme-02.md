# Ek-yazımlı defter araçları — dar düzeltme 02 (`scripts/merge_append_only.py`, `scripts/pack_approval.py history`)

- **Söz:** Sahibin sözü (Ali, aracın sahibi) CT · Destek ve koordinasyon üzerinden aktarıldı (2026-12-21). Aynen: «Evet, düzelt».
  - Soru: "Kayıt birleştirme ve kontrol araçları düzeltilsin mi?"
  - Emsal: `5d8b4dae5` (araç düzeltmesi 01, aynı dizin).
- **Kapsam:**
  - Birleştirme sürücüsü satır sonu baytını korur.
  - `history --base`, ortak tabandaki satırları bayt olarak karşılaştırır.
  - Gerçek defterlere (`approvals.tsv`, `reviews.tsv`, `append-only-exceptions.tsv`) dokunulmadı.
  - Commit yalnız kule dalında. Push, PR ve birleştirme sahibin ayrı sözüyle olur.

## Sorun

MDM kule dalının `origin/main`'i alan birleştirmesi `9cb72b4fa`, `reviews.tsv`'yi ek-yazımlı sürücüden geçirdi. Sürücü (`_lines`, eski satır 31) `\r\n`'yi `\n`'ye çevirip dosyayı öyle yazdı. Main'de CRLF ile biten 8 satırın baytı değişti (satır 519, 522–525, 547–549). Bu, ek-yazım kuralının ihlalidir.

`history --base origin/main` bunu görmedi, çünkü satırları `content_lines` ile `\r` atarak karşılaştırıyordu. Hatayı push'tan önce CT Destek yakaladı. Dal `1e8099d02` ile düzeltildi.

## Düzeltme

**1. Sürücü (`merge_append_only.py`):**
- Satırlar kendi baytıyla okunur ve yazılır; CRLF satır CRLF kalır.
- Karşılaştırma (önek denetimi, iki tarafta aynı yeni satır) satır sonu `\r`'si atılarak yapılır (`_key`).
- Yalnız `\r` farkı olan eski satır reddedilmez. Önekte kalan tarafın baytı yazılır; main alınırken bu main'in baytıdır.
- `\r` dışındaki her fark eskisi gibi reddedilir.

**2. Geçmiş denetimi (`pack_approval.py`, `history --base`):** yeni `byte_prefix_problems` eklendi. `merge-base(base, ref)`'teki dolu satırlar, `ref`'te aynı sırayla ve bayt olarak önek olmalı. Yalnız `\r` farkı da bozulmadır: çıkış 1 olur, ileti "yalnız satır sonu \r farkı" der.
- **Neden yalnız iki uçta?** İlk denemede commit-commit yürüyüş de bayta çevrildi. Bu, main'in kendi geçmişinde 6 commit'i (9 dosya–commit çifti) kırmızıya çevirdi: `d3ddd2b09`, `a14d1ad2d`, `78bae99eb`, `74479092e`, `2236ce75d`, `cb6f57568`. Bunlar geçmişte CR değiştirmiş. Sonuç olarak `history` ve `check` her yerde kırmızı olurdu. Düzeltilmiş dal `1e8099d02` de hep kırmızı kalırdı, çünkü bozan commit geçmişte duruyor.
- Bu yüzden yürüyüş eskisi gibi kaldı (`content_lines`, `\r`'siz). Bayt kuralı yalnız `--base` verilince iki uç arasında uygulanır. Bu, Destek'in yazdığı ölçüttür: base'deki her satır HEAD'de bayt olarak aynı.
- `--base` verilmeyen okumalar (`check`, `ci-main`) değişmedi.

## Kanıt

| # | Ne | Sonuç |
|---|---|---|
| a | Bugünkü vakanın yeniden üretimi: gerçek `reviews.tsv` taban `b33340d11`, bizim `6e30e96db`, main `de4e93f3b`; sürücünün `merge` işlevi | Eski sürücü `9cb72b4fa`'daki dosyayı bayt bayt üretir (CR 0, main öneki değil). Yeni sürücü `1e8099d02`'deki dosyayı bayt bayt üretir: main bayt öneki, CR 8 = 8, 549 + 1 satır, kayıp ya da çoğalma yok |
| a2 | Sürücünün kendi testi, git ile uçtan uca CRLF vakası dahil (main CRLF satırları + LF ekleyen dal) | 15 / 15 geçti (önce 8 / 8). Yeni vakalar: `\r` korunur, main'in CRLF satırları bayt olarak kalır, yalnız CR farkı ret değil, CR dışı fark ret, CR farkıyla aynı satır bir kez, git ile CRLF önek ve tam sonuç |
| b | Gerçek depo, `history --base origin/main` | `9cb72b4fa` → çıkış 1 «reviews.tsv … ortak taban de4e93f3b39c'nin satırları bayt olarak korunmamış (ilk fark: 519. dolu satır — yalnız satır sonu \r farkı)». `1e8099d02` → çıkış 0. HEAD → çıkış 0 |
| b2 | `history --ref origin/main` (base yok) | çıkış 0: main'in kendi geçmişi yeşil kaldı |
| c | `pack_approval.py --self-test` | 305 / 305 geçti, çıkış 0. 3 yeni vaka: taban CRLF satırı dokunulmadan LF ekleme → temiz; tabandaki satır yalnız `\r`'sini kaybeder → kırmızı ve "\r farkı" adlı; aynı dal `\r` geri konunca → temiz |
| d1 | Sabotaj: sürücüde `replace("\r\n", "\n")` geri kondu (bellek içinde) | Test kırmızı: «CRLF satır \r'sini korur: ['a', 'b'] != ['a\r', 'b']» |
| d2 | Sabotaj: sürücüde `_key` bayt karşılaştırmasına çevrildi | Test kırmızı: «yalnız CR farkı ret değil, main baytı kalır: None != …» |
| d3 | Sabotaj: `history`'deki bayt karşılaştırması kaldırıldı (`byte_prefix_problems` boş döner, bellek içinde) | 304 / 305, çıkış 1. Kırmızı olan tek vaka: «sabotage MDM-FU08: a base row loses only its \r … -> history --base red» |

## Sınır

- Bayt kuralı yalnız `history --base` okumasındadır. Main'e doğrudan giden (PR'sız) bir CR değişikliğini `--base`'siz okumalar yakalamaz; bu, eski davranışla aynıdır.
- Main'in geçmişindeki 6 commit'teki CR değişikliği yeniden yargılanmadı. Hangi satırları değiştirdikleri ölçülmedi.
- Boş satırlar eskisi gibi sayılmaz.
