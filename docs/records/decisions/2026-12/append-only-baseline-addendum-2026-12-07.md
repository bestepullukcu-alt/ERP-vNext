# EES 2.14 eki — onay geçmişi başlangıç noktası f9fabc641'e (2026-12-07)

- **Karar:** CCC-22 (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-07-01.md`, b63b8c72e, Beste). Emsal: PR #424
  eki (854856e84, `HISTORY_BASELINE` 7e8aa77d8 → a1aba4066).
- **Değişiklik:** `scripts/pack_approval.py` `HISTORY_BASELINE` a1aba4066 → **f9fabc641** (MVP-1 hattı, 2026-12-03,
  MOD-0178-FU01 DL-3 B merge'ü); `BASELINE_REORDERS`'a aaf5214ee ve f9fabc641 eklendi. Koruma gevşetilmedi: f9fabc641'den
  sonraki her kırılma yine kırılmadır.
- **Neden:** MVP-1 hattının main'e PR'ı append-only zorunlu kontrolünde kırmızı. Ortak dalda geçmiş yeniden yazılmaz;
  istisna dosyası yalnız kayıp satırı affeder, sıra değişikliğini affetmez (#424 ile aynı durum).

## Ölçümler (origin/main fa6b5d517, hat ee02dfe11)

| Ölçüm | Sonuç |
|---|---|
| `history --ref ee02dfe11 --base origin/main` (eski baseline) | çıkış 1 — f9fabc641 (approvals.tsv), aaf5214ee (approvals.tsv + reviews.tsv); ayrıca 7af8b3000 yalnız GitHub bağlantı hatasıyla (geçici; main'de, iki merge'ün de atası) |
| İki merge'ün defterleri, ebeveynlerin en çok sayılı birleşimine karşı | kayıp 0, eklenen 0 — yalnız sıra (aaf5214ee: approvals 107, reviews 402 satır; f9fabc641: approvals 146, reviews 495 satır) |
| Soy | a1aba4066 < aaf5214ee < f9fabc641 < ee02dfe11; ikisini de kapsayan en erken commit f9fabc641'in kendisi |
| `git blame` (iki defter; f9fabc641, aaf5214ee ve ee02dfe11'de) | bu iki merge'e atfedilen satır 0 |
| Yeni dal, `pack_approval.py --self-test` | 294/294, çıkış 0 (EES 2.14 baseline vakaları dahil) |
| Yeni dal, `history --ref HEAD --base origin/main` | çıkış 0 |
| Simülasyon: ee02dfe11 + bu dal (yerel merge), `history --base origin/main` | çıkış 0 |
| Sabotaj: simülasyonda baseline eski değere | çıkış 1 (aynı iki merge); geri alındı, sha256 önce = sonra |
| Simülasyonda baseline sonrası sahte bir satır sırası değişikliği | çıkış 1, yalnız o commit |

`BASELINE_REORDERS` girişi bugün etkisizdir (blame 0 satır veriyor; bir commit kendi sürümünde kendine satır
atfetmiyorsa hiçbir torunda da atfedilmez); #424 emsaliyle tutarlılık ve ileride atfedilen satırın geçmemesi için eklendi.

## Açık risk

- Baseline hattın commit'idir; f9fabc641 bugün GitHub'da yok (uzak hat dalı 902383037, f9fabc641'i içermiyor). Commit
  yoksa araç tüm geçmişi okur; eski kırılmalar `--base` çıkarımıyla düşer, ama tüm geçmiş için GitHub'a çok daha fazla soru
  gider. Yerel ölçüm (baseline yok sayılarak, iki koşu): git kırılmalarının hepsi düştü, kalan 3 ve 1 satırın hepsi
  "GitHub'a sorulamadı — error connecting to api" (her koşuda başka commit) — yani yeşil ölçülemedi, gürültü GitHub
  bağlantısından. Öneri: ön PR'ın CI'ı koşmadan önce hat dalı (f9fabc641'i içeren) GitHub'a itilsin; `fetch-depth: 0`
  ile commit CI'da bulunur ve davranış yerelde ölçülenle aynı olur (yeşil).
- Hat PR'ı birleştirme commit'iyle (squash değil) alınmalı; squash, f9fabc641'i main geçmişine taşımaz.
- Hat main'i yeniden alırsa f9fabc641 yine atadır (soy değişmez); f9fabc641'den sonraki yeni bir sıra değişikliği yine kırmızıdır.
