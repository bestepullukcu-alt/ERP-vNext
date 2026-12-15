# MOD-0188 Q-6 — `warehouseId` UUID'ye çözülemeyen değer sayımı (2026-12-07)

- **Modül / dilim:** MOD-0188 Demand Planning, DL-3 (AC-D35; paket r4 §15 r3 (1)-(4), r4 (a)-(d)).
- **Kayıt yeri:** CCC-27 (`ct-owner-decisions-2026-12-07-01.md`). **Sayım ortamı kararı:** QQ-3 — geliştiricinin kendi test
  veritabanı; paylaşılan geliştirme verisiyle sayım **canlı turda** (bu kayıtta yapılmadı).
- **Kod tabanı:** dal `feature/sce/mod-0188-dl3-bound-run-producer`, taban `origin/main` `108e6137e`, sayım anındaki HEAD `dd88d7f49`.
- **Sayan:** MOD-0188 DL-3 geliştiricisi (Claude Code alt ajanı), 2026-12-07.

## Ortam (r4 (a))

| Alan | Değer |
|---|---|
| Ad | DL-3 geliştirici geçici test replica set'i (`rs-mod0188`) |
| Mongo adresi / port | `127.0.0.1:32188` (yalnız loopback; 27017–27021 kullanılmadı) |
| Sürüm | MongoDB Server 9.0, tek üyeli replica set, scratch dizin (iş sonunda durduruldu) |
| Veritabanları | `mod0188_tests`, `mod0188_delivery_tests`, `mod0188_restart_tests` (ayrıca boş: `mod0188_delivery_index_tests`, `mod0188_unsafe_outbox_index_tests`) |
| Paylaşılan mı | **Hayır** — yalnız bu geliştirici oturumu |
| Verinin kaynağı | **Yalnız test fixture'ı**: `Diten.PlanningService.Cycles.Tests` takımının (taban + geliştirme + sabotaj + son koşu) yazdığı kayıtlar |

**r4 (b) uyarısı:** Bu sayım yalnız testin kendi ürettiği fixture üzerindedir; paket r4 (b)'ye göre **tek başına ölçüm sayılmaz**
ve gerçek verideki biçimi kanıtlamaz. Paylaşılan geliştirme verisinin sayımı QQ-3 gereği canlı tura kalır.

## Sorgu (salt-okunur, yalnız adet)

UUID ölçütü: .NET `Guid.TryParse` biçimleri D / N / B / P (büyük-küçük harf duyarsız). Her koleksiyon için
`count_documents({"WarehouseId": {"$type": "string", "$not": <UUID regex>}})`; manifestte `SelectedSeries` öğeleri
`$unwind` + `$regexMatch` ile sayıldı. Hiçbir belge içeriği dışarı alınmadı, hiçbir veri düzeltilmedi.

## Sonuç — koleksiyon başına adet

| Veritabanı | Koleksiyon | Belge | `WarehouseId` taşıyan | UUID'ye çözülemeyen |
|---|---|---|---|---|
| `mod0188_tests` | `mod0188_accepted_history_rows` | 22 | 22 | **22** |
| `mod0188_tests` | `mod0188_published_revision_parts` | 1653 | 1653 | **1463** |
| `mod0188_tests` | `mod0188_published_revision_manifests` (seri kapsamı öğeleri) | 1304 (1671 öğe) | 1671 öğe | **1481 öğe** (1171 belge) |
| `mod0188_tests` | `mod0188_manual_draft_series` | 1880 | 1880 | **1690** |
| `mod0188_delivery_tests` | `mod0188_published_revision_parts` | 40 | 40 | **40** |
| `mod0188_delivery_tests` | `mod0188_published_revision_manifests` (öğe) | 40 (40 öğe) | 40 öğe | **40 öğe** |
| `mod0188_delivery_tests` | `mod0188_manual_draft_series` | 40 | 40 | **40** |
| `mod0188_restart_tests` | `mod0188_published_revision_parts` | 19 | 19 | 0 |
| `mod0188_restart_tests` | `mod0188_published_revision_manifests` (öğe) | 19 (19 öğe) | 19 öğe | 0 |
| `mod0188_restart_tests` | `mod0188_manual_draft_series` | 19 | 19 | 0 |

Toplam: sayılan ortamda UUID'ye çözülemeyen değer **sıfır değil** (fixture'lar `WH-1`, `wh-01` gibi metinler kullanır).

## Uygulanan kol (paket r3 (4), r4 (d))

**Sıfır olmayan kol — "metin kalır":** `demand-v2.openapi.yaml:102` (`warehouseId`, `minLength: 1`) ve yazım yolu **değişmedi**
(`git diff 108e6137e..HEAD -- services/Diten.PlanningService/contracts/drafts/demand-v2.openapi.yaml` boş). A-6 "metin kalır"
olarak kapalı; tüketici sınır kuralı (K-3) aynen geçerli: DL-3'ün bağlı okuyucusu (`BoundRunDemandReader`) bağın serisindeki
üretici metnini UUID'ye çözer, çözülemezse `InvalidWarehouseId` kapalı hatası verir (test
`BoundRun_NonUuidProducerWarehouse_FailsClosed`). Geçersiz değerlerin düzeltilmesi ayrı karardır. `format: uuid` kolu (S-9) bu
kayıtla kapalıdır.

**`digest` önce = sonra:** Özet hesabı (`PublishedSnapshotIntegrity.cs`) bu dilimde değişmedi (`git diff` boş). Sabit bir
anlık görüntünün özeti (`WH-1` ve büyük harfli UUID metni dahil) DL-3 öncesi kodla hesaplanıp sabitlendi:
`805C8D730CEBE27521A3F59DB4D7D458B0F190D415FFE193F70F680B721D2C06` (test `ProducerDigest_FixedSnapshot_IsPinned`); depo kimliğini
yeniden biçimlendiren sabotaj (S-8) bu testi ve `BoundRun_DigestUsesProducerBytesWithoutWarehouseReformatting` testini kırmızıya çevirdi.

## Açık

- Paylaşılan geliştirme verisinde sayım (ortam adı, adres/port, veritabanı, verinin kaynağı ile) — canlı tur (QQ-3). O sayım
  sıfır çıkarsa `format: uuid` kolunun açılması yeni bir karar ve bu kaydın eki ister; bu kayıt yalnız yukarıdaki ortam için geçerlidir.
