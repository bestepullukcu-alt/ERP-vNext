# MOD-0018-FU32 — sahip kararları 12

Bu bir ek kayıttır. 01…11 numaralı kayıtlar değiştirilmez.

- **Kaynak:** CT · Auth (Yetki kulesi).
- **Söz:** Sahip sözünü bu sohbette doğrudan yazmadı. CT · Destek ve koordinasyon sohbeti sözü tırnak içinde aktardı (2026-12-03).
  Bu bir kapsam kararıdır, onay değildir.
- **Kişi adı:** Yazılmaz; sahip = MOD-0018 sahibi.
- **Paket sürümü:** rev 4 taslağı, sha256 `256feb68…` (commit `6afbe34e9`). Onaysızdır.

## Kararlar

| # | Karar | Söz (aktarılan) | Nerede | Zaman |
|---|---|---|---|---|
| 14 | K-16 kapandı, seçenek (a). Kayıt 01'in karar 1'indeki "FU31 donmuş kalır; bu iş FU31'e eklenmez" kuralına **tek bir istisna** açılır. İstisnanın kapsamı aşağıdaki "İstisnanın sınırı" bölümündedir. | «Evet, açılsın» | CT · Destek sohbeti, aktarılan | 2026-12-03 |

## Soru nasıl soruldu

- **Soru:** "3D ekran izni için dondurulmuş depo izin kurallarına tek bir istisna açılsın mı?"
- **Sahibe anlatılan kapsam:**
  - yalnız `warehouse.layout-view.read` için tek sabit;
  - `KnownKeys` 23 anahtardan 24 anahtara çıkar;
  - `ShippingPlanner` ve `WarehouseOperator` şablonlarına birer satır eklenir;
  - FU31'in öteki davranışı aynı kalır.
- **Kaynak:** paket @`6afbe34e9` :979 (K-16) ve :166, :323.

## İstisnanın sınırı

- **Kapsadığı tek dosya:** `PutawayPickingPackingEntitlementGrantProfile.cs`. Bu dosyada:
  - yeni sabit `warehouse.layout-view.read`;
  - bu sabit `KnownKeys`'e katılır;
  - `ShippingPlanner` ve `WarehouseOperator` şablonlarına birer satır eklenir.
- **WarehouseSupervisor:** Şablonu `KnownKeys`'in kendisidir, bu yüzden anahtarı kendiliğinden alır. Bu ek bir değişiklik
  değildir.
- **Testler:** FU31 testlerindeki "23 anahtar" sayı iddiaları 24'e döner. Bu, istisnanın doğrudan sonucudur; davranış
  değişikliği değildir.
- **Kapsamadığı:**
  - K-18'in rol açıklaması değişikliği ayrıca sorulur.
  - K-14 (sayım ve geri çağırma için FU31 yolu) ayrıca sorulur.
  - FU31'in başka hiçbir dosyasına ve davranışına dokunulmaz (AC-35).
- **DL-6'nın öteki kapıları geçerlidir:**
  - MOD-0178-FU02'nin onayı (PR #475);
  - Auth'taki bu değişiklik, FU02'nin manifest değişikliğinden önce main'e girer (AC-36);
  - rev 4'ün bağımsız incelemesi ve sahibin kendi «onayla» sözü.

## Sonuç

K-16 artık DL-6'yı engellemez. Sahipte açık kalanlar: K-17, K-18, K-14 ve K-6.

Bu kayıt commit'ten sonra değiştirilmez.
