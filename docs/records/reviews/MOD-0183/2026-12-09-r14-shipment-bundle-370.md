# MOD-0183 r14 + SHIPMENT-BUNDLE 3.7.0 teklif/yama — bağımsız inceleme (CT-APR-02)

- **Tarih:** 2026-12-09. **İnceleyen:** bağımsız alt ajan, salt okunur; kaydı merkez CT, inceleyenin raporundan geçirdi.
- **Hedef (dal `docs/ct/shipment-bundle-370-proposal`):** teklif + yama `20ca2d4e3`, pack r14 `8c3d6b777`; taban `ae6820b15` (origin/main `a728bdab6` birleşmesi).
- **Karar:** CCC-110 (Beste 2026-12-09, yol (a)). Önceki inceleme (`2f6d541dc`): UYGUN DEĞİL — ENGEL-1, ORTA-1, üç DÜŞÜK.
- **Sonuç: KOŞULLU** → F-1, F-2, F-3 CT düzeltmesiyle kapandı (`11146b3e9`, `7560daae8`; CT farkı okudu). Kalan: F-4 (Ali teyidi).

## Bulgular

| # | Önem | Yer | Açıklama | Durum |
|---|---|---|---|---|
| F-1 | ORTA | Pack IR-17 | "3.6.0 gövdeleri bayt bayt aynı" ifadesi IR-22 ile çelişiyordu (müşterisiz sevkiyatta `null` üyesi gövdeden çıkıyor) | Kapandı: IR-17 ve 25.3.1 girişine istisna, §29 satırı |
| F-2 | DÜŞÜK | Teslim dilimleri DL-5 notu | IR-22 sayılmıyordu | Kapandı: "IR-16…IR-22" |
| F-3 | DÜŞÜK | Yama, paylaşılan `CorrelationId` parametre metni | Kökü yalnız `createShipment`'a bağlıyor; intake ikinci yol | Kabul; teklif §7 Q-7, 3.8.0'da düzeltilir |
| F-4 | ORTA (taşınan) | `approvals.tsv:118` (r12 onay bekliyor) ↔ `:161` (r13) | Ali teyidi (Q-6) | Açık — DL-5 READY'den önce kapanmalı |

## Ölçüldü ve tutan

- ENGEL-1 kapandı: `ShipmentProjection.cs:7-22,49` ignore koşulu olmadan `"customerRef": null` yazıyor; `WhenWritingNull` yalnız istek kaydı (`ShipmentModels.cs:20`) ve Returns (`ReturnModels.cs:9,17,20`). Teklif §1/§3/§4, yama changelog, `CustomerRef` açıklaması, r14 25.3.1 madde 3, IR-22, §29 ve CCC-110 tutarlı.
- SB-22'nin asıl sabitleyen satırı `:131` (sözleşme denetimi); `:130` yok üye ile `null`'ı ayırmıyor. r14 izni doğru (`:130` değişir, `:131` 3.7.0'a karşı çalışır). Repo Scope (`:168`) iki yolu da kapsıyor.
- Tüketiciler yokluğu "müşteri yok" okuyor: Inventory `ShipmentBundleHttpReader.cs:103`, `ReturnReferenceReader.cs:71-72`, Web Shipments `:534`, Returns `:471-473`.
- DÜŞÜK maddeler: korelasyon açıklaması R11-8 ile tutarlı; `plannedShipAt` örneği WMS-BUNDLE 1.1.0 `readyAt` ile birebir (`WarehouseShipmentMapper.cs:44-45`); 422 örneği `warehouseReferenceId` (`CreateShipmentValidator.cs:12`); replay notu doğru.
- Yama `git apply --check` 3.6.0 üzerinde geçti; sonuç LF sha `26ce3d3b…`; canlı sözleşme 3.6.0 `6024d3f0` değişmedi. Hata kodları 59 → 69 (+10 onaylı); `$ref` 85 hedef, hepsi çözülüyor.
- r14 yalnız front matter, 25.3.1, IR-22 + SB istisnası, §29'a dokundu; r13 satırları korunmuş.

## Hash'ler (LF)

- Teklif `ef9bb949dd663ec68a30a9c487edd9aaf1ec2f570b164c7c19907a8ba15bf1a7`
- Yama `e88e0f1b0e6dc9681f5be7de596c879815e269f77bc302b9ec363293a32fbb3b` (sonuç yaml `26ce3d3b…b406`)
- MOD-0183 r14 `5c7ece6adaba8f49b8f9ee201562cca2f5a0ca53de9e9376d9209bda7938717e`

## Kısmi inceleme

- Ölçülmedi (araç yok, PyPI'dan kurulmadı): örneklerin JSON Schema doğrulaması, yinelenen anahtar taraması, yaprak karşılaştırması, doğrulayıcı sabotajı. Servis testleri koşulmadı (DL-5'in işi).
- Intake operasyonunun 25.3 / §13.1 ile satır satır eşleşmesi, pack 25.3, §27, R11-8, 25.7 bu turda yeniden okunmadı.
