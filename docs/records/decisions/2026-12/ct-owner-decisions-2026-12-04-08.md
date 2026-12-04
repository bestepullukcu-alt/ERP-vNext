# CT sahip kararları — 2026-12-04 (08) (Ali + Beste + CT) — rol şablonları (MOD-0185 RT, MOD-0147 RT), geçmişte kişi adı, F-7 sayfasız arama

- **Tarih:** 2026-12-04. **Karar veren:** YY-1…YY-3 için XMC-001 yazılı yanıtı Ali (GMG-ERP; Auth sahibi), Beste'nin sohbete aktardığı metin. YY-1 ve YY-4 teyitleri Beste, sohbette seçenekli yanıtla (AskUserQuestion). YY-6 CT (koordinatör). Bu kayıt kod izni değildir.
- **Kaynak:**
  - `execution/domains/supply-chain-execution/module-packs/MOD-0185-routing-load-planning.md` r4c (LF sha256 `a976e3eb…1111a`, commit `1bcdee53f`): §32.11 RT, LU-19, O-185-15.
  - `execution/domains/supply-chain-execution/module-packs/MOD-0147-supplier-performance-risk.md` D-17c: §22.14 RT.
  - SS-11 (`ct-owner-decisions-2026-12-04-02.md`), TT-3 (`-04-03.md`), WW-7 (`-04-06.md`).
  - r4c dar bakışı `docs/records/reviews/MOD-0185/2026-12-04-a976e3eb.md`, F-2.

| # | Konu | Karar |
|---|---|---|
| YY-1 (O-185-15; Ali + Beste) | MOD-0185 rol şablonu | Ali onayladı. Şablonu Auth kulesi kendi paketinde yazar, Ali onaylar; bizim taraf kod yazmaz. Sıra: Auth'taki iki mevcut işten sonra. Rol kodu İngilizce **`LoadPlanner`**, görünen ad **"Yük planlama"** (yerelleştirme kurallarına göre). İçerik: `supplychain.loads.read`, `supplychain.loads.create`, `supplychain.loads.transition`. `loads.create`'i Ali'nin ekibi önerdi, Beste teyit etti. Şablon, kiracı modülü aldığında uygulanır; mevcut kiracıları Auth kulesi ölçer. |
| YY-2 (Ali) | Şablon kapsamı kuralı | Şablon yalnız **modülün kendi izinlerini** verebilir. Başka modüllerin anahtarları şablona girmez, yönetici elle atar: `supplychain.carriers.read`, `supplychain.shipments.read`, `procurement.suppliers.read`, `mdm.legal-entities.read`, `auth.users.lookup`. Bu kural TT-3'ü geçersiz kılar: `auth.users.lookup` RT'den çıkar. |
| YY-3 (Ali + Beste) | Yük planı geçmişinde "kim" sütunu | Ali'ye göre `auth.users.lookup` yalnız kiracı yöneticisindedir; adı servis göstermeli. Beste'nin seçimi: işlemi yapanın görünen adı, durum değişikliği kaydedildiği anda `loads_audit` satırına **yazılır** ve geçmiş o adı gösterir. Auth'a çağrı yapılmaz, kullanıcıya ek izin gerekmez. Ad sonradan değişse de geçmişte işlem anındaki ad kalır. Bu işten önceki satırlarda ad yoktur; kısa kimlik gösterilir. LU-19'daki `display-label` çözümü düşer. |
| YY-4 (Ali; açık) | MOD-0147 "Tedarikçi değerlendirme" şablonu | Rol kodu **`SupplierEvaluator`**, görünen ad "Tedarikçi değerlendirme". Şablon kararını Ali ayrıca gönderecek; RT kapılı alt madde olarak kalır. Ön koşul: şablon yalnız manifestte tanımlı izni verebilir. `supplier-performance.*` izinleri `origin/main` manifestinde henüz yoktur; önce MOD-0147 DL-3 bunları manifestte tanımlar. Şablona yalnız modülün kendi anahtarları girer (YY-2). `mdm.legal-entities.read` ve `procurement.suppliers.read` elle atanır. |
| YY-5 (CT) | Ali'ye dönüş | Beste'nin onayıyla iletilecek metin: `loads.create` şablona girsin; kişi adını servis işlem anında kayda yazarak gösterecek, `auth.users.lookup` şablonda ve geçmiş için gerekmez. |
| YY-6 (CT, r4c F-7; dar bakış F-2) | Sayfasız ama `search`, `orderBy` ya da `orderDir` taşıyan `queryLoads` | Eski biçimi döndürür. `total` süzme ve arama sonrası sayıdır. `filteredTotal` dönmez. Sayfalı çağrıda `total` arama öncesidir, `filteredTotal` arama sonrasıdır (r4 kuralı). Bu iki anlam P-5 yamasında T-5 ve T-3'e açıkça yazılır (dar bakış F-1). |
| YY-7 (Ali; YY-4'ü kapatır) | İki şablonun onayı ve sırası | Ali **iki şablonu da onayladı**; ikisi de Auth kulesinin sırasında. Sıra: önce `LoadPlanner` ("Yük planlama"), sonra `SupplierEvaluator` ("Tedarikçi değerlendirme"); ikisi de Authtaki
mevcut
iki
işten
sonra.
ın ön koşulu: `supplier-performance.*` izinleri MOD-0147 manifestinde tanımlanmış olmalı (MOD-0147 DL-3). |
