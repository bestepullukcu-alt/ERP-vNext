# MOD-0018-FU32 — sahip kararları 14

Bu bir ek kayıttır. 01…13 numaralı kayıtlar değiştirilmez.

- **Kaynak:** CT · Auth (Yetki kulesi).
- **Söz:** Sahip bu sohbette doğrudan yazmadı. Sözü CT · Destek ve koordinasyon sohbeti tırnak içinde aktardı (2026-12-03).
  Bu bir kapsam kararıdır, onay değildir.
- **Kişi adı:** Yazılmaz; sahip = MOD-0018 sahibi.
- **Paket sürümü:** rev 4 taslağı, sha256 `256feb68…` (commit `6afbe34e9`), onaysız.

## Kararlar

| # | Karar | Söz (aktarılan) | Nerede | Zaman |
|---|---|---|---|---|
| 16 | K-18 kapandı, seçenek (a). `WarehouseOperator` rol açıklaması düzeltilir. Yeni İngilizce metin "Confirms putaway and pick tasks and packs." olur. Aynı kesim yedi dilde yapılır. Bu, FU31 dondurmasına K-16'dan sonraki **ikinci ve son** dokunuştur. | «Evet, düzeltilsin» | CT · Destek sohbeti, aktarılan | 2026-12-03 |

## Soru nasıl soruldu

- **Soru:** "Depo çalışanı rolünün 'sevk adresini görmez' diyen açıklaması yedi dilde düzeltilsin mi?"
- **Sahibe söylenen:**
  - Bu, FU31'de küçük bir metin değişikliğidir.
  - Var olan kiracılarda saklı açıklama değişmez. Açıklama yalnız rol yaratılırken yazılır
    (`EntitlementPermissionSyncService.cs:1160-1161`).
- **Kaynak:** paket @`6afbe34e9`, :981.

## Değişikliğin sınırı

- **Değişen yerler:**
  - `SharedResource.{en,tr,fr,es,zh,ar,ru}.resx` içindeki `RoleDescription_WarehouseOperator`: yedi dilde aynı kesim. "…does not see the ship-to address." kısmı çıkar.
  - FU31 profilindeki açıklama dizesi (`PutawayPickingPackingEntitlementGrantProfile.cs:96`).
  - Bu metni sabitleyen FU31 guard testi; yalnız metnin kendisi değişir.
- **Değişmeyenler:**
  - FU31'in öteki dosyaları ve davranışı.
  - Var olan kiracıların saklı rol açıklaması.
  - Başka rollerin açıklamaları.
- **Çeviriler:** Yedi dilin metni l10n kuralıyla yazılır; kiracı modülü olduğu için yedi dil şarttır.
- **Sınırın kaynağı:** FU31'e dokunuş, kayıt 12 (K-16) ile bu kayıtla sınırlıdır. Başka bir FU31 değişikliği yeni bir sahip sözü
  ister.

## Sonuç

C-10'u engelleyen soru kalmadı. Sahipte açık kalanlar yalnız K-14 ve K-6. Bu ikisi yalnız DL-3 ve DL-4'ü engeller ve bu turda
sorulmadı.

Bu kayıt commit'ten sonra değiştirilmez.
