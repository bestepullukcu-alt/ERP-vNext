# CT sahip kararları — 2026-12-07 (01) (Beste) — UUID elle giriş alanlarının "ara ve listeden seç" seçicisine çevrilmesi

- **Tarih:** 2026-12-07.
- **Karar veren:** Beste, sohbette seçenekli yanıtla (AskUserQuestion). Bu kayıt push, PR ya da merge izni değildir.
- **Tetikleyen:** Beste'nin canlı ekran geri bildirimi: `/SupplyChain/Claims` "Yeni Talep" penceresi sevkiyatı UUID olarak elle istiyor ("Sevkiyatın UUID değerini girin"); kullanıcı için zor.
- **CT ölçümü (MVP-1 hattı `ee02dfe11`, `*.tr.resx`):** Aynı desen Hasar Talepleri (MOD-0187, sevkiyat), Yükler (MOD-0185, taşıyıcı + sevkiyatlar + liste süzgeci "Taşıyıcı Kimliği (UUID)"), Kapasite Planları (MOD-0192, plan), S&OP Planları (MOD-0190, plan + senaryo) ekranlarında var. Emsal çözüm: MOD-0186 İadeler uygun-sevkiyat seçicisi (paket r10 §35.3; Web `GET /SupplyChain/Returns/api/eligible-shipments` → `queryShipments` 3.5.0).
- **Paket engeli:** MOD-0187 paketi `shipmentId`'yi `{"type":"string","format":"uuid"}` tanımlar ve ":195 … paging/sorting/search … may [not] be invented" der; seçici paket kapsamı dışındadır.

| # | Konu | Karar |
|---|---|---|
| CCC-1 | Yetki yolu | **Karar kaydı + iş notu yeter** (AAA-2 / BBB-7 emsali, bilinçli istisna). Paket metinleri (0187, 0185, 0192, 0190) bir sonraki revizyonda hizalanır; o paketler için `pack_approval.py` bu değişiklikte istisnayı taşır ve PR açıklamasında belirtilir. Kapsam yalnız: UUID metin kutusunun, var olan okuma sözleşmeleri (ör. `queryShipments`, taşıyıcı/plan listeleri) üzerinden çalışan "ara ve listeden seç" seçicisine çevrilmesi, Web adaptörü, 7 dil metni ve testleri. Servis sözleşmesi değişmez; yeni servis ucu bu istisnaya girmez (gerekirse ayrı karar). |
| CCC-2 | Sıra | **MOD-0184 DL-3'ten hemen sonra** önce Hasar Talepleri (MOD-0187) seçicisi; Yükler MOD-0185 DL-3'e, Kapasite / S&OP MOD-0190 / MOD-0192 sıradaki işlerine ek olarak girer. |
| CCC-3 | Hasar Talebi "Kanıt Referansları" | **Şimdi metin, sonra dosya.** Bugün alan serbest metin (paket §631, §305: yalnız referans, yükleme yok, arama ucu yok). **Şimdi:** yardım metni ne yazılacağını örnekle söyler (tutanak no, CMR / irsaliye no, fotoğraf dosya adı), 7 dil; Hasar Talepleri seçici işine eklenir, sözleşme değişmez. **Sonra:** MOD-0262-FU01 belge deposu main'e girince ayrı işte "Dosya ekle" (referans = belge kimliği); o iş paket revizyonu ister, bu istisnaya girmez. |
| CCC-4 | Hasar Talebi "Neden Kodu" | **Ayarlanabilir liste; kaynak Business Reference Data (BRD).** Bugün serbest metin (paket §217, §628). Kullanıcı neden kodunu BRD'deki bir kod setinden açılır listeyle seçer; seçilen kod bugünkü `reasonCode` metniyle gider (sözleşme değişmez). Sayfanın çalışması için gereken set ve kodları merkez BRD'de oluşturur (yerel / geliştirme verisi; üretim verisine yazılmaz). BRD tüketim yolu (MOD-0048-FU01 sağlayıcı, `ConsumableSets` izin listesi) ayrı iş notunda ölçülür; o not seçici işinden ayrıdır, ardından gelir. Gerekirse paket revizyonu ayrı karar. |
| CCC-5 | MOD-0191 SafetyStock canlı tur | **Açılsın:** SafetyStock (5069) AGENTS.md §3 port tablosuna eklenir ve Gateway rotası açılır. §3 değişikliği AGENTS.md'de yapılıp `sync_adapters.py` ile üretilir; `ocelot.json` yalnız integration-agent ile. Ardından DL-2 canlı turu. |
| CCC-6 | MOD-0191 K1 eski Approved kayıt geçişi | **Şu an gerçek veri yok;** ilk açılış izlemesi gerekmez. Gerçek veri yüklenmeden önce yeniden sorulur. |
| CCC-7 | MOD-0191 küçük işler | **İkisi de açılsın:** (a) `MongoPolicyMutationStore.cs:107` `DateTime.UtcNow` → saat soyutlaması; (b) Read testlerinin `%TEMP%\mod0191-mongo-*` dizin kalıntısını temizleme. |
| CCC-8 | Hasar Talebi "Para Birimi" | **BRD para birimi setinden açılır liste.** Bugün serbest metin (sözleşme `^[A-Z]{3}$`, paket :295 ISO listesi uydurulmaz der). Seçilen kod bugünkü `currency` metniyle gider; sözleşme değişmez. CCC-4 ile aynı BRD iş notuna girer. |
| CCC-9 | MOD-0148 P4 Rol İzinleri grup adı | **7 dil satırı bu işe eklenir** (BBB-3 emsali, dar kapsam genişletme). |
| CCC-10 | MOD-0191 DL-1 test açığı tabanı | **DL-2 kodunun üzerine** yazılır; PR DL-2 main'e girince. |
| CCC-11 | MOD-0191 AC-S11 iki taraflı sözleşme testi | **İki taraf birden;** XMC-001 onayı: MOD-0189 test klasörüne yalnız bir yeni test dosyası, üretim kodu değişmez. |
| CCC-12 | Çalışma kopyası temizliği | 11 güvenli kopya ve eski `agent-ab383af9f6489d85a` (dal `feature/sce/mod0178-dl1-01b` kalır) silinir; dallar silinmez. P9C commit'leri `ct/keep-p9c-2026-12-07` etiketiyle korunur, `p9contract` kopyası kalır. |
| CCC-13 | Hasar Talebi hasar yeri | **Talep satırları eklenir (paket revizyonu):** ürün / paket, hasarlı adet, kısa açıklama. Sözleşme ve servis değişir; CCC-1 istisnasına girmez, paket revizyonu + bağımsız inceleme + onay satırı ister. Seçici (WP-0187-PICK-01) ve BRD işinden sonra. |
| CCC-14 | MOD-0033-FU04 onay satırı | **Push + PR açılır** (dal `docs/ct/mod-0033-fu04-row-01`, önce origin/main alınır; Ali merge commit ile birleştirir). |
| CCC-15 | WP-0187-PICK-01 açık soruları | S-1: dal **MVP-1 hattından** açılır, derleme ayrı detached çalışma kopyasında (BBB-8 emsali). S-2: **beş durum için ayrı `queryShipments` çağrısı** kabul, İadeler yolu izlenir. S-4: **liste süzgecindeki sevkiyat UUID kutusu da seçiciye** çevrilir (aynı iş). S-7: kullanılmayan eski anahtarlar (`ShipmentIdHelp`, `Resolve`, `ResolveFirst`) **silinir** (7 dil). S-5 (seçici satırında müşteri adı, XMC-001) **açık**. |
| CCC-16 | WP-0187-PICK-01 S-5 | **Seçici satırında müşteri adı görünür;** XMC-001 onayı: İadeler'in ad okuma parçası (`ReturnNames`) paylaşılır, davranışı değişmez. |
| CCC-17 | PM-LIVE-02 ikinci onaycı | Ürün kayıtlarını Work Center'da **Beste'nin belirlediği ikinci kullanıcı hesabı** onaylar (hesap adı sohbette; kayda e-posta yazılmaz). |
| CCC-18 | MVP-1 hattı → main zamanlaması | **Şimdi;** açık canlı turlar (MOD-0180 DL-5, MOD-0175 Q5-03, MOD-0177-FU01 kısmi) PR açıklamasında açık yazılır. Push/PR ayrıca sorulur. |
| CCC-19 | Hat PR'ı append-only kırmızısı | **Kırmızı kabul edilmez, çözülür.** (Yol CT önerisi olarak ayrıca sunulur; koruma gevşetilmez.) |
| CCC-20 | Onay satırı olmayan MOD-0175 Q5-03 ve MOD-0176 D-28 | **Karar kaydı yeter** (BBB-7 emsali); dayanak kayıtlar hat PR'ından önce belge PR'ıyla main'e girer. |
| CCC-21 | TENANT-SECRET-VAULT 1.0.0 DRAFT | **Hat PR'ından önce dondurulur** (CT). |
| CCC-22 | Append-only kırmızısının çözüm yolu | **Onaylandı:** hat PR'ından önce ayrı küçük PR — `scripts/pack_approval.py` `HISTORY_BASELINE` hattın ölçülen commit'ine ilerletilir, `f9fabc641` ve `aaf5214ee` (yalnız sıra değiştiren birleştirmeler) gerekiyorsa `BASELINE_REORDERS`'a eklenir, EES 2.14 eki gerekçesiyle yazılır (#424 emsali). Koruma gevşetilmez: baseline sonrası her kırılma yine kırılmadır. Push/PR ayrıca sorulur. |
| CCC-23 | PM-LIVE-02 yükleme yolu | Excel 20 üründen fazla → **Y-2: betik, yalnız MDM API üzerinden** (doğrudan Mongo yok; token'ı Beste verir; Excel depoya konmaz). |
| CCC-24 | Aktif Bitmiş Ürün (FG-) | **Gerekiyor.** Bugün API ile Aktif yapılamıyor (submit ucu yok); Ali'den MDM işi olarak sıraya alınması istenir. |
| CCC-25 | Ürün verisi eşlemesi | Ali'den gerçek veriler üzerinden "hangi bilgi hangi düzeye (GP / GSKU / LSKU / FG / Item) girer" örneği istenir; betik ve Excel sütunları bu örneğe göre kesinleşir. |
| CCC-26 | MOD-0188 DL-3 Karar 5 (seam'in üretim kaydı) | **Geçici "bağ yok" uygulaması** DL-3'te kaydedilir; gerçek bağ MOD-0189 DL-2'de yazılır. `Superseded` içerik yolu o zamana dek üretimde kapalı kalır. |
| CCC-27 | MOD-0188 DL-3 Karar 6 (Q-6 ölçüm kaydının yeri) | `docs/records/audits/2026-12/mod0188-q6-warehouseid-uuid-count-<tarih>.md` (denetim kayıtları klasörü). |
| CCC-28 | MOD-0188 DL-3 Karar 7 (Gateway negatif testi) | **İkisi birden:** geliştirici süreç içi HTTP host + `ocelot.json` rota ölçümü (yeni uç yok, `git diff` kanıtı); gerçek Gateway 5000 kolu canlı turda. Geliştirici filo başlatmaz. |
| CCC-29 | MOD-0188 DL-3 Karar 8 (r4 onay satırı notu) | **Onay satırına dokunulmaz** (append-only); eksik not cümlesi DL-3 kabul kaydına yazılır, r5e onay satırında doğru not yer alır. |
| CCC-30 | Devam talimatı (2026-12-07 akşam) | Hat → main (kayıtları main'e taşıma), MOD-0191 (5069 + rota, küçük işler, DL-1 test açıkları), MOD-0182 DL-3, MOD-0187 BRD, MOD-0190 DL-4 ve 3D (MOD-0178-FU02) DL-1 için **"devam"**. Belge işleri paralel; kod işleri tek kuyrukta sırayla. Push/PR her biri için ayrıca sorulur. |
| CCC-31 | WP-0187-PICK-01 kabul koşulu Ç-1 (zh terim) | **Düzeltilir** (PICK-01 dalında, `df43d35a8`: seçici metinleri 货运). ar/fr terim önerileri (Ç-2, Ç-3) bloklamaz. |
| CCC-32 | İadeler test açığı (PICK-01 kabulü S6 + CRM 404) | **Ayrı küçük iş açılır;** XMC-001 onayı: yalnız `SupplyChainReturnsControllerTests.cs` — CRM 404 durumu ve müşteri + konum okumalarının birlikte en çok 4 eşzamanlı çalıştığı. |
| CCC-33 | MOD-0182 DL-3 X-2 (depo görevleri okutma kuralı) | **Onay (a):** MOD-0178 yerleştirme / toplama onayı okutma oturumuna bağlanır; XMC-001: `PutawayPostingEngine.cs`'e isteğe bağlı bağlantı noktası dahil. Okutma zorunlu olmayan depoda akış değişmez. |
| CCC-34 | MOD-0182 DL-3 X-3 (sayım okutma kuralı) | **Onay:** MOD-0181 sayım girişi ve bulunan satır aynı kurala bağlanır (14 Kasım kararlarıyla aynı metin). |
| CCC-35 | MOD-0182 DL-3 X-14 (sözleşme ekleri) | **(a):** yeni hata kodları WMS ve sayım sözleşmelerinde "barkod modülünden ödünç" bölümüne; sözleşme testleri bu bölümü kabul edecek biçimde genişletilir. Dondurma dilimden önce ayrı commit (CT). |
| CCC-36 | MOD-0182 DL-3 sözleşme sürüm numarası | **(a):** önce donan sıradaki numarayı alır (WMS 1.4.0, sayım 1.3.0); ayrılmış işlerin metinleri sonra düzeltilir. |
| CCC-37 | MOD-0182 DL-3 Web kapsamı | **(a) + (b):** barkod ayar ekranına "okutma zorunlu depolar" seçimi; yerleştirme, toplama ve sayım ekranlarına "bu depoda okutma zorunlu" mesajı (7 dil; XMC-001 onayı 0178/0181 dosyaları için). |
| CCC-38 | MOD-0182 DL-3 sırası | **DL-3, DL-5'ten (GTIN) önce başlar;** DL-5 gelince ilgili test yeniden koşulur. |
| CCC-39 | MOD-0182 DL-3 X-5 | **Onay:** yeni okutma-bağlama koleksiyonu MOD-0173 "tek kayıt sistemi" mimari testindeki 0182 listesine eklenir. |
| CCC-40 | WP-0187-BRD-01 S-1 (onay yolu) | **(a)** Karar kaydı + iş notu yeter (CCC-1 emsali). XMC-001: merkez, Platform'daki BRD seed / okunabilir liste / katalog testi dosyalarına (WP P1–P4, T7) dokunmayı onaylar; yeni uç ya da izin yok. |
| CCC-41 | WP-0187-BRD-01 S-2 | Neden seçimi **ekranda zorunlu**; servis bugünkü gibi boşu kabul eder. |
| CCC-42 | WP-0187-BRD-01 S-3 | Liste yüklenemezse **uyarı, Kaydet kapalı**; serbest metin yok. |
| CCC-43 | WP-0187-BRD-01 S-4 | Para birimi listesi **BRD `currency-minor-units`** (165 ISO kodu, tek resmi liste). |
| CCC-44 | WP-0187-BRD-01 S-5 | Görünüm **"TRY — Turkish Lira"**; ad çevirisi sonra ayrı BRD işinde. |
| CCC-45 | WP-0187-BRD-01 S-6 | Neden seti `logistics-claim-reason` **önerilen 9 kodla olduğu gibi** (TEMPERATURE_EXCURSION dahil). |
| CCC-46 | WP-0187-BRD-01 S-7 | **PICK-01 dalında, PICK-01 canlı turu yazıldıktan sonra.** |
| CCC-47 | WP-0187-BRD-01 S-8 | Servis tarafı doğrulama **şimdi değil;** talep satırları paket revizyonuna (CCC-13) madde olarak yazılır. |
| CCC-48 | MOD-0191 `.antigravity` ekleri | **Onay:** `.antigravity/rules/ports.md`'ye 5069 satırı ve `.antigravity/AGENTS-REFERENCE.md`'deki "5069 boş kalır" notuna tarihli düzeltme (§4 korunan yol onayı). |
| CCC-49 | WP-MOD0191-PORT-ROUTE-01 dalı | `origin/main`'den kısa dal. |
| CCC-50 | MOD-0191 DL-2 canlı tur yolu | **(b):** Beste'nin vereceği kısa zaman diliminde Gateway, DL-2 + rotayı içeren ayrı kopyadan geçici çalıştırılır, turdan sonra geri alınır. Servis durdurma / başlatma anı ayrıca sorulur. |
| CCC-51 | MOD-0191 canlı tur hesapları | İki hesap (yapan + onaylayan), adları Beste sohbette verir; kayda e-posta yazılmaz. |
| CCC-52 | Eski SafetyStock test klasörleri (~7,3 GB) | SMALL-01 düzeltmesi ilk koşuda temizler (kanıt). |
| CCC-53 | WP-MOD0191-SMALL-01 dalı | DL-2 dalının üzerine (CCC-10 deseni). |
| CCC-54 | Kod kuyruğu sırası | MOD-0191 (PORT-ROUTE → SMALL-01 → DL1-TEST-GAPS) → MOD-0190 DL-4 → MOD-0187 BRD (PICK-01 canlı turundan sonra) → 3D DL-1. RTEST-01 (küçük, kapısız) bu sıranın önünde. |
| CCC-55 | MOD-0190 S&OP UUID seçicisi | DL-4'ün içinde değil; **ayrı iş notu, DL-4'ten hemen sonra.** |
| CCC-56 | 3D DL-1 dalı | MVP-1 hattından. |
| CCC-57 | 3D DL-1 sırası | MOD-0190 DL-4'ün arkasına; yayını FU32 Auth kodunu bekler (II-4). |
| CCC-58 | S&OP sözleşmesi C-1 küçük sürümü | CT yazar, Beste MOD-0190 ve MOD-0192 adına onaylar; DL-4 koduyla paralel. |
| CCC-59 | MOD-0178-FU02 r4b ve MOD-0190 r9e (yalnız künye) | **Hazırlanır, push edilir, iki PR açılır:** kısa bağımsız kontrol (CT-APR-02) + sürüme bağlı onay satırı (CT-APR-01; yazan `bestepullukcu-alt`, onaylayan `GMG-ERP`, HIGH); Ali paket metnini kontrol edip merge commit ile birleştirir. |
| CCC-60 | MOD-0190 HH-2 (beş imza anahtarı G7 listesine) | **Geri alındı (Ali / Auth kulesi önerisi):** `BaselineGrantRetraction.cs`'e dokunulmaz — geri alınacak sistem kaydı olmadığı için eklemenin etkisi yok. Görev ayrılığı (S-D2) S&OP servisindeki tekil dizinle sağlanır; ayrı Auth rol kuralı istenmez. Anahtar adları teyit edildi (paket satır 1047-1051): `supplychain.sandop-plans.sign-off.{demand-planning,supply-planning,finance,operations,executive}.record`. Paket metni sonraki içerik revizyonunda düzeltilir; WP-0190-SIGNOFF-SOD-01 Y-2 yayın kapısı bu kararla kapanır. |
| CCC-61 | PR #497 (MOD-0018-FU32 DL-0) | Beste birleştirdi (2026-12-07). |
| CCC-62 | MOD-0191 DL-2 canlı tur F-1 (431, başlık sınırı) | **(a):** tur kopyasına geçici tek satır yama (commit yok, tur sonunda geri alındı), turun kalanı ölçüldü; asıl düzeltme WP-MOD0191-SMALL-01 iş (c) olarak DL-2 dalında (tek satır + test + SM-S6). Kayıt `docs/records/audits/2026-12/mvp4-mod0191-dl2-01/ct-canli-tur-01.md`. |
| CCC-63 | MOD-0184 DL-3 push / PR | CT `origin/main`'i dala aldı (`22e89fdb9`, çakışmasız), SupplyChain 1066/0/1 ve vitest 5773/2 (bilinen taban) ölçtü, push etti, PR'ı CT açtı: #502. |
| CCC-64 | MOD-0184 Ek A canlı turu | MVP-1 hattı birleşmesinden sonra (süzgeç GMG → panel GMG ile açılır). |
| CCC-65 | MOD-0184 DL-3 geliştirici sayı farkı | Düzeltme istenmez; fark CT kabul kaydında not olarak kalır. CR-S3b geçerli sabotaj, CR-S3a tasarım davranışı. |
| CCC-66 | PR #501 approvals/reviews çakışması (Ali isteği) | CT çözdü: main satırları önce, MOD-0190 r9e satırları sonra (`5bd9bde5c`); main dosyası birebir önek (ölçüldü); push edildi. |
| CCC-67 | MOD-0191 SMALL-01 S-A (vstest kapanma süresi) | Ayrı küçük iş açılır, kuyruğun sonuna (acil değil; kalıntı son bir saatle sınırlı). |
| CCC-68 | WP-MOD0191-DL1-TEST-GAPS başlat | Beste: "başlat". Dal `feature/scp/mod-0191-dl1-test-gaps` SMALL-01 kabul edilen ucu `dac914c91`'den (CCC-10 + §7). |
| CCC-69 | WMS-COUNT-BUNDLE 1.3.0 sırası (MOD-0181 D-26 ↔ MOD-0182 DL-3 / CCC-36 çakışması) | **D-26 alır** (MOD-0181 paketi r9/9b değişmez). MOD-0182 DL-3'ün sayım tarafı **1.4.0** olur; WP-0182-DL3 metni buna göre düzelir. CCC-36'nın sayım sürümü bu satırla değişir (WMS 1.4.0 aynı). |
| CCC-70 | Kod kuyruğu yeni sıra (CCC-54'ün yerine) | DL1-TG (sürüyor) → **0181 DL-7** → **P4 portal manifesti** → 0190 DL-4 (#501 birleşince) → **0182 DL-3** → **0147 DL-3** → 0190 seçici → Hasar BRD → 3D DL-1. 0183 D-16 kararları ve paket revizyonu bitince eklenir. Kod işleri tek sırada. |
| CCC-71 | Belge işleri paralel | Başlat: sayım 1.3.0 + WMS 1.4.0 / sayım 1.4.0 sözleşme dondurma (CT), WP-0181-DL7, WP-0182-DL3 HAZIR, MOD-0183 D-16 sahip kararı taslağı, MOD-0147 DL-3 iş notu + Gateway rota iş notu, P4 iş notu CCC-9'a göre. CT zincirinde yerel commit; push/PR yok. |
| CCC-72 | Dal kuralı | **İş başına kısa dal** — `origin/main`'den ya da bağlı olduğu dalın ucundan. "Tek çalışma dalı" yalnız MVP-1 hattı için geçerli. |
| CCC-73 | PR #501 (MOD-0190 r9e onay satırı) ve #502 (MOD-0184 DL-3) | Beste: "Ali ikisini de main'e aldı". CT ölçümü 2026-12-07: **#501 MERGED** (12:27Z, `971652cb7`) — MOD-0190 DL-4'ün "#501 birleşince" kapısı kapandı. **#502 hâlâ OPEN** (birleşme kaydı yok) — Ali'ye soruldu. |
| CCC-74 | MOD-0183 D-16 yedi karar | **Hepsi CT önerisi gibi** (`mod0183-d16-shipment-carrier-load-assignment-owner-decision-01-DRAFT.md`): sevkiyatta tek taşıyıcı atama ucu (loadId yazılmaz), taşıyıcı doğrudan ya da yükten, değiştirme yalnız Draft/Planned, `supplychain.shipments.assign`, Sevkiyat Detay yan paneli (7 dil), SHIPMENT-BUNDLE 3.10.0, r12 satırına dokunulmaz (22 satırlık desen Ali'ye tek soru). Sırada CT paket r13 → bağımsız inceleme → onay satırı → DL-10. |
| CCC-75 | MOD-0191 DL1-TG sabotaj notları | **Notla kabul:** TG-S8 yedek koruma, sabotajla kanıtlanamaz; TG-S11b geçerli kanıt. Ek iş yok. |
| CCC-76 | MOD-0147 K-9 (DL-3'te dört var olan test) | **D-17f paket revizyonu** (F-1…F-3 ile birlikte); yeni inceleme + onay satırı. |
| CCC-77 | MOD-0148 P4 S-6 | **Evet:** `NavManifestL10nGuardTests`'e yalnız `supplier-portal` için tek `PagelessUntil` girdisi (XMC-001 onayı yalnız bu). |
| CCC-78 | WMS/COUNT dondurma dalının yolu | **CT önerisi gibi:** `docs/ct/wms-count-contract-freeze-01` (A `b0e7ea18e`, B `0b96f7b0c`) `--no-ff` ile MVP-1 hattına alındı → `584b66be2` (CT kabulü `b09ed4588`). WP-0181-DL7 G-1 ve WP-0182-DL3 G-8 hat tarafında kapalı; main'e hat birleştirmesiyle gider. |
| CCC-79 | Öneksiz `scanRef` (okutma zorunlu depo) | **CT önerisi gibi: 422 `BARCODE_SESSION_INVALID`** — değer gelmiş ama `scan-session:` öneki yok; `_REQUIRED` yalnız `scanRef` hiç yok/boşken. Ayar kapalı depoda öneksiz değer bugünkü gibi opak kalır (AC-41 değişmez). |
| CCC-80 | Kod kuyruğuna ekleme | Beste: **MOD-0188 DL-3**, **MOD-0185** (DL-2, DL-3; onay #490) ve **MOD-0192** (kalan dilim, CT ölçer) kuyruğa eklendi. Sıra CCC-70'in devamı; 0188 DL-3 hemen başlar (CCC-81). |
| CCC-81 | Eşzamanlı kod işi | Beste: **aynı anda en fazla iki kod işi** — farklı servislere dokunmaları şartıyla (aynı servis iki iş aynı anda yok; Platform ve Inventory test koşuları makinede tek tek). CCC-70'teki "tek sıra" bu kadar gevşer. Şimdi: 0181 DL-7 (Inventory) + 0188 DL-3 (Planning). |
