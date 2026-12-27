---
status: kayıt — sahip kararları alındı (Beste, 2026-12-07, 2026-12-25 ve 2026-12-26); bu belge yeni karar vermez, alınmış kararları kayda geçirir
decided: 2026-12-07; 2026-12-25 (K-FU06-22, K-FU06-23); 2026-12-26 (K-FU06-24, K-FU06-25, K-FU06-26, K-FU06-27)
module: MOD-0162
work_packages: MOD-0162-FU06 (Saha temsilcisinin içerik dosyasına erişimi — DOC-2, DOC-1, DOC-6, DOC-3) — taslak paket
decision_ids: FU06-K1…FU06-K6 (kapalı); K-FU06-1…K-FU06-8 ve FU06-K7 kapsam eki (kapalı, ikinci tur); K-FU06-9, K-FU06-10 (kapalı, üçüncü tur); K-FU06-11…K-FU06-16 (kapalı, dördüncü tur — inceleme 57ac11ff sonrası); K-FU06-17, K-FU06-18 (kapalı, beşinci tur — inceleme 7286779b sonrası); K-FU06-19, K-FU06-20 (kapalı, altıncı tur — inceleme b477c9af sonrası) — hepsi 2026-12-07; K-FU06-22, K-FU06-23 (kapalı, yedinci tur — inceleme a19ce1a3 sonrası, 2026-12-25); K-FU06-24 (kapalı, sekizinci tur — inceleme 7e0fff89 sonrası, 2026-12-26); K-FU06-25, K-FU06-26 (kapalı, dokuzuncu tur — inceleme 2e763334 sonrası, 2026-12-26); K-FU06-27 (kapalı, onuncu tur — inceleme e1d9b91d sonrası, 2026-12-26)
---

# MOD-0162-FU06 — sahip kararları (2026-12-07, 2026-12-25, 2026-12-26)

> **Karar sahibi:** commercial-suite sahibi (Beste, K2). Bu pakette Platform tarafının onayı da Beste'dedir (FU06-K6).
> **Sınır:** Bu kayıt push, PR, birleştirme, kod ya da dağıtım izni değildir.

## Kaynaklar

- Mobil ekibin "Mobil Backend Beklentileri" belgesi (Claude Doc, rev 16, 2026-12-03), §3.7 DOC-1…DOC-8.
- CT karşılaştırması: `main` @ `84b0713e4` (2026-12-07). Ölçülen: `KnowledgeContentDto` yalnız `ContentAssetRef` ve
  `FileRef` (metin) taşıyor; dosyayı açmak geniş Platform izinleri istiyor
  (`platform.document-management.controlled-documents.view`, `.version.view`); CRM'in Platform'dan servis kimliğiyle
  kontrollü belge okuma yolu yok.
- İş planı: "Mobil Backend İş Planı — CRM" (Claude Doc `M5BBQEAkHp51r6vZNpxe5W`), Faz B.
- Kimlik: `verify_module_id.py . --check-id MOD-0162-FU06 --parent MOD-0162` → `OK` (2026-12-07, `b30aa12b2`).

## Kararlar

| Kimlik | Soru | Karar | Tarih, sahip |
|---|---|---|---|
| FU06-K1 | Faz B kapsamı | DOC-2 (temsilcinin dosyayı CRM üzerinden açması), DOC-1 (katalog satırında dosya bilgisi), DOC-6 (liste süzgeçleri), DOC-3 (doktora gösterilebilir alanı) tek pakette. DOC-4 (Range / ETag) Platform'un kendi ucunda değil, yeni CRM indirme ucunda karşılanır. DOC-5 (küçük resim) kapsam dışı (iş planı Faz G) | 2026-12-07, Beste |
| FU06-K2 | Hangi belge sürümü sunulur? | **İçerikte kayıtlı sürüm** (`FileRef`'in işaret ettiği sürüm). Belgenin daha yeni bir onaylı sürümü olsa bile kayıtlı sürüm sunulur; gerekçe: MLR onayı o sürüme verildi | 2026-12-07, Beste (CT önerisi) |
| FU06-K3 | "Doktora gösterilebilir" nasıl belirlenir? | **İkisi de:** içerik sahibi elle işaretleyebilir; MLR onayı almış içerik de doktora gösterilebilir sayılabilir. Kesin kural (ör. elle işaret VEYA MLR onaylı yolun parçası olmak; elle "hayır" denebilir mi) pakette yazılır ve incelemede sahibe teyit ettirilir | 2026-12-07, Beste |
| FU06-K4 | Kim indirebilir? | `crm.knowledge.read` sahibi; yalnız yayımlanmış ve geçerlilik aralığındaki içeriğin dosyası. Temsilci QMS belgelerinin geneline erişemez; dosyaya yalnız CRM içeriği üzerinden ulaşılır | 2026-12-07, Beste (A05-3.1 rol tablosu) |
| FU06-K5 | Rol | `crm.knowledge.read` saha temsilcisi rolüne (canlıda `CrmUser`) verilir | 2026-12-07, Beste |
| FU06-K6 | Platform dilimini kim onaylar? | Beste ("platform tarafına ben bakıyorum"). Platform'a yalnız CRM'in servis kimliğiyle kontrollü belge sürümü okuduğu iç uç eklenir; kullanıcı tarafındaki uçlar değişmez (emsal: W6 PLT-W6-DOC) | 2026-12-07, Beste |

## Aynı gün verilen, bu paketi etkileyen öteki kararlar

- DOC-7 (açılma kaydı): şimdilik yok.
- DOC-8 (çevrimdışı saklama): en çok 30 gün; onayı biten materyal ilk eşitlemede silinir. Mobile yazılı kural olarak
  iletildi (`execution/domains/commercial-suite/work-packs/mobile/2026-12-07-mobile-backend-answers/`); kod işi yok.

## İkinci tur — paket taslağının açık kararları (2026-12-07, Beste: "hepsi önerin gibi")

Paket taslağı (`MOD-0162-FU06-field-rep-content-file-access.md`, ilk taslak sha `640ce2fa…`) yazılırken ölçülen:
`FileRef` yalnız **belge kimliği** tutuyor, sürüm tutmuyor (Web `KnowledgeController.cs:193` `Guid.TryParse`). Bu yüzden
FU06-K2 ("kayıtlı sürüm") içeriğe kayıt anında sabitlenen sürümle (`PinnedFile`) uygulanır; sabitleme yazarın kendi
yetkisiyle yapılır. Karar özü değişmez: MLR onayının verildiği sürüm sunulur.

| Kimlik | Soru | Karar |
|---|---|---|
| K-FU06-1 | Sürümü sabitlenmemiş, yayımdaki eski içerik | Kapalı-başarısız: katalogda `file: null`, indirmede 404 `knowledge_file_version_not_pinned`; yazar bir kez kaydedince sabitlenir; sabitlenmemiş içeriklerin salt-okunur listesi |
| K-FU06-2 | Platform iç ucu Range işlesin mi | Evet; CRM aralığı aktarır, belleğe almaz. Kullanıcı ucu değişmez |
| K-FU06-3 | Sabit sürümün QMS durumu değişirse | `Superseded` sunulmaya devam eder; arşivlenmiş sürüm, arşivli ya da silinmiş belge 404 |
| K-FU06-4 | "Doktora gösterilebilir" kesin kuralı | Üç değer `auto` / `yes` / `no`. `auto` → içerik, onaylı ve yayımlanmış (approved + released) bir KnowledgePath revizyonunun adımındaysa true. Elle `no` MLR'yi geçersiz kılar. İçerik türü sezgisi kullanılmaz. Yanıtta `hcpFacingSource` = manual / mlr / none |
| K-FU06-5 | MLR sonrası içeriğin dosyası değişirse | Revizyon adım anlık görüntüsüne dosya sürümü eklenir; eşleşmezse MLR'den gelen değer düşer (yeniden MLR gerekir) |
| K-FU06-6 | Platform'da ek daraltma | Yok (ilk sürüm); erişim kararı CRM içerik bağında |
| K-FU06-7 | Web listesine sütun / süzgeç | Eklenmez |
| K-FU06-8 | Sabit sürümü yeni sürüme taşıma | Formda "Kaydederken belgenin güncel sürümünü kullan" kutusu; yazar bilerek seçer |
| FU06-K7 | Kapsam eki: temsilci API'den taslak / incelemedeki içerikleri listeleyebiliyor (`KnowledgeContentQueryHandlers.cs:30`, liste durum süzmüyor) | FU06'ya eklenir: `crm.knowledge.manage` izni olmayan kullanıcıya katalog listesi ve ayrıntısı yalnız yayımlanmış (ve geçerlilik aralığındaki) içeriği döndürür. Paket §20'deki takip önerisi kapsama alınır |

## Üçüncü tur — FU06-K7'den doğan sorular (2026-12-07, Beste: "hepsi önerin gibi")

| Kimlik | Soru | Karar |
|---|---|---|
| K-FU06-9 | Görünürlük kuralının istisnası yalnız `crm.knowledge.manage` mi? (yol, claim ve kavram ekranları içerik listesini kullanıcının kendi token'ıyla okuyor) | Evet, **yalnız `crm.knowledge.manage`**. `crm.knowledge.path.manage`, `.path.publish`, `crm.claim.manage`, `crm.knowledge.concept.manage` istisna değildir. Gerekçe: yol adımı zaten yayımlanmış içerik ister; kapı tek anahtarda kalır, temsilci rolüne yanlışlıkla verilecek bir düzenleme anahtarı taslakları açmaz |
| K-FU06-10 | Yayından kalkan / arşivlenen içerik okuyucunun `updatedSince` yanıtında görünmez; mobil kaldırmayı nasıl öğrenir? | **Oturumun ilk eşitlemesi tam liste** (`updatedSince` olmadan); istemci listede olmayan yerel kopyaları siler. Sunucuda değişiklik yok; kaldırılan kimlik listesi ya da mezar taşı tutulmaz (görünmeyen kimlikler sızmasın). DOC-8 kuralıyla aynı; mobil nota yazılır |

## Dördüncü tur — inceleme 57ac11ff sonrası (2026-12-07, Beste: altı sorunun hepsinde öneri (a))

Kaynak: bağımsız inceleme `docs/records/reviews/MOD-0162-FU06/2026-12-07-57ac11ff.md` (F-1…F-6, ORTA ve DÜŞÜK). Kanıtlar
`origin/main` abfc43f0f'de yeniden ölçüldü. Sahip kararı koordinatör (CT) üzerinden iletildi.

| Kimlik | Soru (bulgu) | Karar |
|---|---|---|
| K-FU06-11 | Sabitleme yazarın yalnız görme hakkını mı, indirme hakkını da mı ispatlasın? (F-1: `GetVersionAsync` yalnız Katman 1 + Katman 2 View, indirme ayrıca Katman 2 `Download` ister — `ControlledDocumentService.cs:463-472`, `:573-581`) | **(a)** İndirme hakkı da ispatlanır: mevcut kullanıcı indirme ucu yazarın token'ıyla açılır, yalnız durum kodu okunur, gövde okunmaz; 403 → 400 `knowledge_file_download_not_permitted`. Platform değişikliği gerekmez (gerekseydi DL-1'e girerdi). S-12'ye görür-ama-indiremez çifti eklenir |
| K-FU06-12 | MLR eşleşmesi yolun durumuna bakar mı? (F-2: önceki yol `inactive` olur ama revizyonu `released` kalır; yol arşivi revizyona dokunmaz) | **(a)** Yalnız bugün yayımda (`published`, arşivsiz) olan yolun released revizyonu eşleşir. AC-17'ye pasif ve arşivli yol satırları eklenir |
| K-FU06-13 | Sayfalı tam eşitlemede sıra (F-3: değişebilen `max(CreatedAt, UpdatedAt)` sırası satır atlatır) | **(a)** Sayfalama sırası `CreatedAt` artan, sonra `Id` (değişmez alanlar); AC ve sabotaj eklenir |
| K-FU06-14 | `RequireTokenTenant` yerleşim kuralı (K-11) FU06 uçlarına genişlesin mi? (F-4: öznitelik yorumu ve yerleşim testi yalnız MOD-0149'u anıyor) | **(a)** Genişler: `AccountLookupApiTests.cs` (MOD-0149) DL-2 kapsamına yazılır, öznitelik yorumunun güncellenmesine izin verilir, öznitelik kodu değişmez; XMC-001 notu. MOD-0155-FU08'deki K-FU08-5 (a) ile aynı karar |
| K-FU06-15 | Türetilen `hcpFacing` değişikliği artımlı eşitlemede görünsün mü? (F-5: `updatedSince` yalnız içeriğin kendi zamanlarına bakıyor) | **(a)** `updatedSince` ölçütüne ilgili yol revizyonunun `ReleaseState.At`'i (yayın ve geri çekme anı) katılır; K-FU06-12 gereği ilgili yolun pasifleşme / arşiv anı da. AC ve sabotaj eklenir |
| K-FU06-16 | `versionId`'siz önizleme (F-6: liste küçük görseli ve yol formu güncel sürümü gösteriyor) | **(a)** Kabul edilir ve yazılır: ikisi yazar araçlarıdır, temsilciye her zaman sabitlenmiş sürüm sunulur; `index.js` ve `KnowledgePaths/form.js` değişmez |

## Beşinci tur — inceleme 7286779b sonrası (2026-12-07, Beste: iki sorunun ikisinde de öneri (a))

Kaynak: ikinci bağımsız inceleme `docs/records/reviews/MOD-0162-FU06/2026-12-07-7286779b.md` (F-2 ve F-4, DÜŞÜK; öteki
bulgular F-1, F-3, F-5, F-6, F-7 mekaniktir, karar gerektirmedi). Kanıtlar `origin/main` abfc43f0f'de ölçüldü, 971652cb7'de
ilgili yollarda fark yok. Sahip kararı koordinatör (CT) üzerinden iletildi.

| Kimlik | Soru (bulgu) | Karar |
|---|---|---|
| K-FU06-17 | Sayfalı tam eşitlemede dengeli değişim: bir satır görünmez olurken başka bir eski satır görünür hale gelirse (kendi `CreatedAt` yerine girer, sona eklenmez — `KnowledgeContent.cs:152-156`) `total` değişmez, sınırdaki satır atlanır ve istemci hâlâ görünür içeriğin yerel kopyasını silebilir (F-2) | **(a)** Sayfalı tam eşitlemeden sonra istemci her silme adayını tek `GET api/crm/knowledge/contents/{contentId}` ile teyit eder: 404 → yerel kopya silinir, 200 → korunur. Sunucu değişmez (tekil okuma görünmeyen içerik için zaten 404 döner, FU06-K7). Mobil sözleşme notuna (§11.4) ve AC-33'e yazılır |
| K-FU06-18 | K-FU06-9 gerekçesi geleceğe geçerli içeriği atlıyor: yol adımı ve gönderim yalnız yayımlanmış + arşivsiz ister, `EffectiveFrom`'a bakmaz (`KnowledgePathCommandHandlers.cs:75-88`, `KnowledgePathReviewSubmission.cs:57-60`, `KnowledgePathReleaseRules.cs:35-37`); `crm.knowledge.manage`'siz yol yazarı lansman öncesi içeriği seçicide (`KnowledgePathsController.Studio.cs:145`) ve MLR inceleme görünümünde (`KnowledgePathsController.Review.cs:393`) göremez (F-4) | **(a)** `crm.knowledge.manage`'siz `crm.knowledge.path.manage` ya da `crm.knowledge.path.publish` sahibi katalog listesi ve tekil okumada `published`, arşivsiz ve `EffectiveFrom`'u ileride olan içeriği de görür. Taslak, incelemede, onaylı, pasif, arşivli ve süresi geçmiş içerik yine görünmez; DOC-2 dosya uçları değişmez. K-FU06-9'u dar olarak genişletir (`crm.claim.manage`, `crm.knowledge.concept.manage` için K-FU06-9 aynen). Pakete AC ve sabotaj eklenir |

## Altıncı tur — inceleme b477c9af sonrası (2026-12-07, Beste: iki sorunun ikisinde de öneri (a))

Kaynak: üçüncü bağımsız inceleme `docs/records/reviews/MOD-0162-FU06/2026-12-07-b477c9af.md` (F-1 ORTA, F-3 DÜŞÜK; F-2 ve
F-4 mekaniktir, karar gerektirmedi — F-2 paketin §4.5 notunda ölçülen duruma göre, F-4 bu kaydın `decision_ids` başlığında
kapandı). Kanıtlar `origin/main` 108e6137e'de yeniden ölçüldü (incelemenin tabanı 971652cb7 ile aynı satırlar). Sahip kararı
koordinatör (CT) üzerinden iletildi.

| Kimlik | Soru (bulgu) | Karar |
|---|---|---|
| K-FU06-19 | K-FU06-18 orta katmanı MLR inceleyicisini dışarıda bırakıyor: inceleyici tasarım gereği yalnız `crm.knowledge.path.read` taşır (CRM `KnowledgePathsController.cs:195-197` "A reviewer needs only read here"; Web `KnowledgePathsController.Review.cs:363-365` `ReadPermission`); ileride geçerli içerikte inceleme görünümü başlık yerine kimlik gösterir (`Review.cs:393`), iddia önerisini atlar (`:699`), uyum satırını içeriksiz kurar (`:749`) (F-1) | **(a)** Orta katman (`published`, arşivsiz, süresi geçmemiş — ileride geçerli dahil; taslak / incelemede / onaylı / pasif / arşivli / süresi geçmiş yine görünmez) `crm.knowledge.path.manage` ve `.publish`'e ek olarak `crm.knowledge.path.read` sahibine de uygulanır. DOC-2 dosya uçları değişmez. Saha temsilcisi rolü yalnız `crm.knowledge.read` taşır (PR #508 `ROL-VE-TEST-KULLANICISI.md`) ve etkilenmez; kural: `crm.knowledge.path.read` saha temsilcisi rolüne asla verilmez — paketin §4.5'ine ve rol belgesine not olarak yazılır. Pakette §4.5, K-FU06-9 / K-FU06-18 satırları, AC-35 / AC-36 güncellenir, sabotaj eklenir |
| K-FU06-20 | Sayfalı tam eşitlemede atlanan sınır satırı istemcide hiç yoksa (ör. cihaz çevrimdışıyken yayımlanmış içerik) K-FU06-17 teyidi onu görmez ve sonraki `updatedSince` yanıtına da girmez (F-3) | **(a)** Kabul edilmiş risk, bir sonraki oturuma kadar sınırlı: satır bir sonraki oturumun tam eşitlemesinde gelir. Sunucu değişmez; sayfalı tam eşitlemeden sonra ek sayfasız doğrulama istenmez. Paketin §11.4'üne ve AC-33'e yazılır |

Teyit (Beste, 2026-12-07): K-FU06-19'un "temsilciye asla verilmez" kuralı `crm.knowledge.path.manage` ve `crm.knowledge.path.publish` için de geçerlidir (paket yazarının tamamlaması onaylandı). Rol belgesine satır eklendi (PR #508, 8993d858e).

## Yedinci tur — inceleme a19ce1a3 sonrası (Beste, 2026-12-25)

> Sahip iki öneriyi kabul etti; karar koordinatör (CT) üzerinden iletildi. Yukarıdaki kararları değiştirmez. Kaynak: `docs/records/reviews/MOD-0162-FU06/2026-12-25-a19ce1a3.md`
> (F-2, F-6). Kanıtlar `origin/main` b0b6c0e02'de ölçüldü. Seçeneklerin etkisi paketin §19.2'sindedir.

| Kimlik | Soru (bulgu) | Seçenekler | Öneri | Sahip kararı |
|---|---|---|---|---|
| K-FU06-22 | FU06'dan önceki MLR revizyonu dosyayı saklamıyor; belge ya da sürüm MLR'den sonra değiştiyse K-FU06-21'in yeniden kaydı yeni dosyayı sabitler ve içerik "MLR onaylı" görünür (F-2; FU06-K2 ve K-FU06-5 ile çelişir). Amaç: MLR onayından sonra dosya değişirse yeni dosya onaylı görünmesin | (a) eski revizyon yalnız `PinnedFile.UploadedAt` gönderim anından sonra değilse eşleşir — `FileRef` önceden yüklenmiş başka belgeye çevrilince amacı karşılamaz · (a+) (a) + `FileRef`'i FU06'dan sonra değişen içerik eşleşmez + FU06 canlıya çıkarken, toplu kayıttan önce, MLR'li eski içeriklerin belgesini yazar bir kez kontrol eder · (b) risk kabul edilir, yazar elle karşılaştırır · (c) eski revizyon hiç eşleşmez. Açık sınır: FU06'dan **önceki** `FileRef` değişimi izsizdir; (a+)'da onu yalnız yazar kontrolü (beyan) kapatır | (a+) | **(a+)** — «Dosya değişirse eski onay düşer; yeni MLR ya da elle teyit gerekir. Yanlış dosyayı düzeltmek de buna dahil.» (2026-12-25) |
| K-FU06-23 | Sabitlenen sürüm değişince (`RepinFileVersion`, `FileRef` aynı) çeviriler `needs_assessment` olsun mu? (F-6; bugün ölçüt yalnız metin alanlarına bakıyor — `KnowledgeContentCommandHandlers.cs:502-507`) | (a) olur; ilk sabitleme hariç · (b) kapsam dışı, takip | (a) | **(a)** — «Asıl dosya değişince çeviriler yeniden kontrol edilir.» (2026-12-25) |

Not (F-1): K-FU06-21'in (`crm-mobile-answers-2026-12-09-owner-decisions.md`) canlı kabul ölçümü pakette
`contentStatus=published&includeArchived=false&filePinned=false` sorgusuyla yazıldı; süzgeçsiz liste kaydedilemeyen arşivli
satır yüzünden boşalmayabilir. Kararın özü (yazar bir kez kaydeder) değişmez.

## Sekizinci tur — inceleme 7e0fff89 sonrası (Beste, 2026-12-26)

> Sahip öneriyi kabul etti; karar koordinatör (CT) üzerinden iletildi. Kaynak: `docs/records/reviews/MOD-0162-FU06/2026-12-26-7e0fff89.md` (F-8). Kanıtlar `origin/main`
> 5f2784028'de okundu. Öteki bulgular (F-7, F-9…F-14) var olan kararları netleştirir; paketin §18.2'sinde yerleri yazılıdır.

| Kimlik | Soru (bulgu) | Seçenekler | Öneri | Sahip kararı |
|---|---|---|---|---|
| K-FU06-24 | Video içeriğe adresle (`Url`) bağlanır; MLR'den sonra adres başka videoya çevrilirse içerik "MLR onaylı" kalıyor (F-8) | (a) `Url` değişimi de eski onayı düşürür; yeni MLR ya da elle teyit gerekir · (b) sınır adıyla kabul edilir | (a) | **(a)** — «düşsün» (soru: «Video adresi değişince eski MLR onayı düşsün mü?», 2026-12-26) |

## Dokuzuncu tur — inceleme 2e763334 sonrası (Beste, 2026-12-26)

> Sahip iki öneriyi kabul etti; karar koordinatör (CT) üzerinden iletildi. Kaynak: `docs/records/reviews/MOD-0162-FU06/2026-12-26-2e763334.md` (F-15, F-20). Kanıtlar
> `origin/main` 5f2784028'de okundu. Öteki bulgular (F-16…F-19) var olan kararları netleştirir; paketin §18.3'ünde yerleri yazılıdır.

| Kimlik | Soru (bulgu) | Seçenekler | Öneri | Sahip kararı |
|---|---|---|---|---|
| K-FU06-25 | Yazar içeriği elle "Doktora gösterilebilir = Evet" yaptı; sonra dosya, sabit sürüm ya da video adresi değişti. Elle verilmiş `yes` kalıyor: eski dosya için verilen teyit yeni dosya için de geçerli görünüyor (F-15) | (a) Update bunlardan birini değiştirirken aynı istekte `yes` açıkça gönderilmemişse saklı `yes` `auto` olur; form yazardan yeniden teyit ister · (b) sınır adıyla kabul edilir ve pakete yazılır | (a) | **(a)** — «soruların önerilerin gibi» (2026-12-26). `no` düşmez |
| K-FU06-26 | MLR'den sonra serbest metin `FileRef` değişirse ya da boşalırsa yeni revizyonda içerik "MLR onaylı" kalıyor; adım `FileRef`'i saklamıyor (F-20) | (a) adım `FileRef`'i de saklar ve `SameText` ile karşılaştırılır; değişince onay düşer · (b) serbest metin `FileRef` adıyla sınıra eklenir | (a) | **(a)** — «soruların önerilerin gibi» (2026-12-26) |

Not (K-FU06-22 ile ilişki): bu alanı taşımayan eski revizyonlarda davranış değişmez; `FileRef`'in FU06'dan sonraki değişimini
`FileRefChangedAt` izi düşürür. Not (F-16): canlı yazar kontrolü satır bazında yürür — içerik, kendi sonucu kayda geçmeden
kaydedilmez; K-FU06-22'nin "toplu kayıttan önce kontrol" koşulu her satır için aynen geçerlidir.

## Onuncu tur — inceleme e1d9b91d sonrası (Beste, 2026-12-26)

> Karar koordinatör (CT) üzerinden iletildi. Kaynak: `docs/records/reviews/MOD-0162-FU06/2026-12-26-e1d9b91d.md` (F-24). Öteki
> bulgular (F-21…F-23) var olan kararı netleştirir; paketin §18.4'ünde yerleri yazılıdır.

| Kimlik | Soru (bulgu) | Seçenekler | Öneri | Sahip kararı |
|---|---|---|---|---|
| K-FU06-27 | «Yazar formda "Evet, doktora gösterilebilir" derken başka biri aynı belgeye yeni sürüm yüklerse, "Evet" yazarın görmediği sürüme yazılır. Bunu bilinen sınır olarak yazalım mı, yoksa sistem engellesin mi?» (F-24) | (a) adıyla bilinen sınır olarak pakete yazılır · (b) sistem engeller: form gördüğü sürümün kimliğini gönderir, uyuşmazsa `yes` yazılmaz (kabaca bir komut alanı, bir ret kodu, yedi kod dosyası, yedi dil dosyası) | (a) | **(a)** — «bilinen sınır olarak yazalım» (2026-12-26) |

Not (K-FU06-27): sahibe sorulan örnek belgeye yeni sürüm yüklenmesidir. Paket aynı sınırın ikinci yolunu da adıyla yazar: form
açıkken başka bir yazar içeriğin sabit sürümünü taşırsa (F-24). Bu ek, inceleme bulgusundan gelir; sahibin sözü değildir.

Not (K-FU06-25, F-22): kural yalnız alan gönderilmezse ya da boşsa işler; açıkça gönderilen `yes`, `no` ve `auto` her zaman
yazılır, saklı `no` düşmez. Bu, kararın pakette netleşen okumasıdır; yeni karar değildir.

## Geliştirmeye hazır — inceleme ab1bc4cd (UYGUN) sonrası (Beste, 2026-12-28)

«İçerik dosyası paketini (FU06) "geliştirmeye hazır" durumuna geçireyim mi?» — **«geçir»**. Kod izni değildir; CT-APR-01 onay satırı
ve sahibin ayrı kod izni beklenir. Pakette kural, alan, dilim ve ölçüt değişmedi.
