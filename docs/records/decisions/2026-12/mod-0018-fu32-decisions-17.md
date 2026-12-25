# MOD-0018-FU32 — sahip kararları 17 (onay)

Bu bir ek kayıttır. 01…16 numaralı kayıtlar değiştirilmez.

- **Kaynak:** CT · Auth (Yetki kulesi).
- **Söz:** Sahip bu sözü bu sohbette doğrudan yazmadı. CT · Destek ve koordinasyon sohbeti sözü tırnak içinde aktardı (2026-12-03).
- **Kişi adı:** Yazılmaz; sahip = MOD-0018 sahibi (onaylayıcı listesinde GMG-ERP).
- **Paket sürümü:** rev 4.2, sha256 `43130db8b940bff25d7d57ca34378e89d193505acc7d0e08669025ebbb162e2a` (commit `ba78c58e8`).
- **Son inceleme:** `docs/records/reviews/MOD-0018-FU32/2026-12-03-43130db8.md`, sonuç UYGUN.

## Karar

| # | Karar | Söz (aktarılan) | Nerede | Zaman |
|---|---|---|---|---|
| 19 | MOD-0018-FU32 rev 4.2 (sha256 `43130db8…`) aşağıdaki dokuz kabul koşuluyla onaylanır. Paket donmuştur; künye dahil hiçbir alanı değişmez. | «Onayla» | CT · Destek sohbeti, aktarılan | 2026-12-03 |

## Soru nasıl soruldu

- **Soru:** "Sevk adresi ve 3D izinleri paketi (FU32, sha 43130db8) onaylansın mı?"
- **Sahibe ayrıca söylenen:** DL-0, Viewer'ın yetkisini daraltır, genişletmez.

## Kabul koşulları

Paket metni değişmez. Her koşul, belirtilen dilimin kabul kaydında ölçülür.

| # | Kaynak | Dilim | Koşul |
|---|---|---|---|
| 1 | 929fe4db F-2 | DL-6 | V-1'in (1) numaralı gerekçesi düzeltilmiş haliyle okunur: Viewer iki `inventory.*` anahtarını yeni kiracı şablonundan alır, Envanter hakkı aranmaz (`DefaultRolePermissionTemplate.cs:223-229`). |
| 2 | 929fe4db F-3 | DL-6 | FU02 anahtarı doğrudan `KnownKeys` başlatıcısına eklenir. Ayrı bir `Fu02Keys` kümesi açılmaz; `CoreKeys` ve `S3Keys` değişmez. |
| 3 | 929fe4db F-4 | — | Yayın kapısı yalnız canlı yayını bağlar (kayıt 15). AC-31'deki "her ortam" ifadesi "canlı" diye okunur. |
| 4 | 929fe4db F-5 | DL-6 | K-19 (a) seçilirse kayıt 08 karar 9, DL-6 (a) için daralır: hak olayı gelmeyen kiracıda 3D sayfası açılmaz. K-19 sorulurken bu sahibe söylenir. |
| 5 | 929fe4db F-6 | DL-1 | AC-34'teki depo dalı sabotajında "roller anahtarı alır" ifadesi DL-6 (a)'nın sırasına bağlıdır. DL-1, DL-6 (a)'dan önce girerse beklenen sonuç reddedilme ve kırmızı testtir. |
| 6 | 43130db8 F-1 | DL-0 | DL-0'ın iki liste satırı ve `DefaultRolePermissionTemplate.cs:176` yorumu, FU31'den doğan üretim koduna dokunur. Dayanağı kayıt 10 ve kayıt 11 karar 13'tür (Viewer dışlaması). Kayıt 14'teki sayım FU31 profili ve metni içindir. Değişiklik Viewer'ın yetkisini daraltır. |
| 7 | 43130db8 F-2 | DL-6 | DL-6 teslim kaydında `git diff -U0`, FU31 test dosyalarında yalnız şunları gösterir: beklenen değerler, iki yorum satırı ve durum seçimi. |
| 8 | 43130db8 F-3 | DL-6 / FU02 DL-1 | FU02'ye giden bildirim (2) şunu da söyler: `LayoutViewRead` sabiti düz metin olur ve `Implemented` liste gövdesinde yorum bulunmaz. Gerekçe: Auth testindeki ayrıştırıcı (`PutawayPickingPackingEntitlementGrantProfileTests.cs:67-84`). |
| 9 | 43130db8 F-4 | DL-0 | prompt_gate'in ENGEL durumları eksiksiz sayılır: alan yok ya da biçim hatası; dilim pakette yok; tablo yok ya da boş; whole_pack olmadan tüm dilimler ya da 'tamamı'. DL-0 tek WP olarak bu kapıdan geçer. |

## Onay yolu

- **Onay satırı:** `execution/approvals/approvals.tsv` dosyasına tek bir CT-APR-01 satırı eklenir. Satırı `pack_approval.py row` üretir. Yazan `bestepullukcu-alt`, onaylayan `GMG-ERP`.
- **Commit ve PR:** Satır commit'inin git yazarı Beste'dir; PR'ı da Beste açar. PR'ı GMG-ERP "Create a merge commit" ile birleştirir. Böylece satırı ekleyen ile birleştiren farklı olur.
- **DL-0:** Onay main'e girince DL-0, kendi WP'siyle ("Kapsanan dilim: DL-0"), main'den açılan kendi dalında ve kendi PR'ıyla gider.

Bu kayıt commit'ten sonra değiştirilmez.
