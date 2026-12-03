# CT sahip kararları — 2026-12-02 (2) (Beste) — Depo Görünümü (3D)

- **Tarih:** 2026-12-02. **Karar veren:** Beste, sohbette: "önerilerin gibi ekstradan yeni bir özellik gibi yapalım var olan işlerimizi bozmadan", "bu kapsam dışı olsun 4 ü ölçtür", "İlk sürümde düzeni yalnız koddan çıkarmayı öneriyorum … başlat", "onaylıyorum … bitmesini beklemeyelim başlatabiliriz". Bu kayıt kod izni değildir; kod yalnız onaylı paketle yazılır.
- **Kaynak:** CT fizibilite yanıtı (2026-12-02), ölçüm (Location varlığında koordinat, ölçü ve kapasite alanı yok; toplu göz kodu `{AISLE}-{RACK:00}-{LEVEL:00}-{POS:00}`, `LocationHierarchyRules.cs:15`), salt okunur tasarım notu (Plan alt ajanı, HEAD `dcb3685a1`), keşif `verify_module_id.py --discover "warehouse layout view 3D"` (rapor-sha256 `7be2f632…`; blueprint 0, registry 0, paket 0; gateway `warehouse` → 5067 = üretici servis, görev Q114 = Claims sayfa düzeni, ilgisiz).

| # | Konu | Karar |
|---|---|---|
| O-1 | Yapılacak mı, nerede | **Evet.** MVP-5 depo alanı; var olan işlere dokunmayan yeni, salt okunur özellik. MVP-1 hattının bitmesi **beklenmez** (paket hemen hazırlanır). |
| O-2 | Kimlik | **MOD-0178'in takip işi (FU)**; numara kimlik ön kontrolüyle verilir, uydurulmaz. |
| O-3 | Teknoloji | React yok. **Three.js** `wwwroot/assets/vendor/libs/three/` altına eklenir; yalnız 3D sahneyi kuran küçük dosya ESM + importmap ile yüklenir, ekranın kalanı standart IIFE `index.js`'te kalır (istisna pakete yazılır). Sürüm ve indirme anında ayrıca onay alınır; lisans (MIT) dosyası klasöre konur. |
| O-4 | Araç canlı konumu (RTLS/IoT) | **Kapsam dışı.** |
| O-5 | Düzen kaynağı | İlk sürümde **yalnız göz kodundan** çıkarılır; veri değişmez. Biçime uymayan gözler "yerleşimsiz" listesinde. Önekli kodlar katı kalır, yerleşimsiz sayısı belirgin gösterilir (ikinci depo riski bilinen sınır). |
| O-6 | Doluluk | Kapasite alanı yok → yüzde yok; yalnız boş / dolu / miktar. Bloke / kalite kontrol işareti ilk sürümde yok. |
| O-7 | İzin | Yeni anahtar **`warehouse.layout-view.read`** (MOD-0178 ad alanı; FU olduğu için alt ad alanı satırı gerekmez). |
| O-8 | Veri | Depo başına tek toplu, salt okunur yeni uç `/api/warehouse/...` (Envanter servisi; `/api/locations` sözleşmesine dokunulmaz, `ocelot.json` değişmez — paket dilimi başında ölçülür). Göz paneli var olan uçlarla. |
| O-9 | Teknik ayrıntılar (uç adı ve yanıt biçimi, tablo bileşeni, göz sayısı eşiği, koridor yüzü) | CT pakette önerir; paket incelemesinde kesinleşir. |
