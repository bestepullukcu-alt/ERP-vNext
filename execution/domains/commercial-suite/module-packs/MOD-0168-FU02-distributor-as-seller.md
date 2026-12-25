---
id: MOD-0168-FU02
name: Distributor As Seller
parent: MOD-0168
parent_name: Order Capture
siblings: MOD-0168-FU01 (Pre-Order Mobile Hardening) · MOD-0156-FU04 (Distributor Price Lists) · MOD-0156-FU03 (Destination Country In Discount Rules)
domain: commercial-suite
service: Diten.CrmService
frontend: frontend/Diten.Web (mevcut ön sipariş ekranlarına alan; yeni ekran yok — K-DS-5)
shell: tenant
golden_reference: compact
data_mode: server
screens: PreOrders (form + ayrıntı + onay + belge, mevcut) · PreOrderSettings (mevcut)
entity_base: EntityBase (yeni entity yok; `PreOrder` ve `PreOrderSettings`'e eklemeli alan)
status: draft
runtime_code_allowed: false
owner: module-pack-author
branch: feature/crm/mod-0168-fu02-distributor-as-seller
started: 2026-12-25
target: TBD (PR #577 + sahip kararları + CT-APR-02 + ready-for-dev + CT-APR-01 sonrası)
form_field_count: 1
decision_ids: [K-DF-3, K-DF-4, K-DS-1, K-DS-2, K-DS-3, K-DS-4, K-DS-5]
predecessor: MOD-0168 · MOD-0168-FU01 (PR #577)
consumers: mobil uygulamalar (Android, iOS) · Web · depo ve eczane (dış belge ve e-posta)
dependencies:
  - MOD-0168 + MOD-0168-FU01 (ön sipariş; PR #577 main'de olmalı)
  - MOD-0156-FU04 (distribütör fiyat listesi — DL-2 için onun DL-2 dilimi)
  - MOD-0149 (Account — distribütör, depo, üst hesap; salt okuma)
  - MOD-0150 (Account Relationship — `served-by`; salt okuma)
  - Platform bildirim kataloğu ve şablonları (yalnız DL-5; beyan edilmiş dokunuş, XMC-001)
---

# MOD-0168-FU02 — Siparişte satan taraf: distribütör

> **TASLAK — kod izni vermez.** Sıra: PR #577 main'de → sahip kararları (§18) → CT-APR-02 bağımsız inceleme →
> `ready-for-dev` sahip kararı → aynı SHA'ya CT-APR-01 onay satırı → kod.
>
> **Ne getirir:** eczaneye satan taraf distribütördür. Sipariş bunu kaydeder, fiyatı onun listesinden alır; depo belgesi ve
> e-posta satıcı, alıcı ve bizim şirketimizi doğru rollerle gösterir. Temsilci satan şirket seçmez; yalnız depoyu seçer.
>
> **Kod kanıtı:** `dosya:satır` atıfları `feature/crm/mod-0168-fu01-pre-order-mobile-hardening` 7d812f90b'den (PR #577,
> main'de değil) okundu, 2026-12-25. Ölçülmeyen yerde "ölçülmedi" yazar.

## 0. Kimlik Geçidi ve Ev Kararı

| Kontrol | Sonuç | Kanıt |
|---|---|---|
| `verify_module_id.py . --check-id MOD-0168-FU02 --name "Distributor As Seller" --parent MOD-0168` | çıkış 0, `OK  MOD-0168-FU02: proven against Blueprint/registry.` | b321fb4b6, 2026-12-25 |
| Numara boş mu | Araç bunu ölçmez. Ayrı bakıldı: paket klasöründe ve en yeni 120 dal / uzak ref'te bu numara yok; FU01 dolu; MOD-0168-FU03 başka bir iş için aday olarak anılıyor, kullanılmadı | `git ls-tree`, 2026-12-25 |
| Mükerrer | `--discover "distributor as seller"` → çıkış 0, eşleşme yok; rapor-sha256 `1cd6058a6b6db96d14ee95ab14de454574d60113822cacb86e1ebd7c027b1376` | 2026-12-25 |

**Ev kararı.** Siparişin tarafları ve belgesi MOD-0168'indir; liste MOD-0156-FU04'ündür. Ayrımın gerekçesi MOD-0156-FU04 §0'da.
Kayıt defteri satırı bu pakette yazılmadı; CT işidir.

## 1. Module Summary

**Amaç.** Ticari gerçek şudur: distribütör satar, eczane alır, distribütörün deposu teslim eder; biz tedarikçiyiz. Bugün
sipariş, belge ve fiyat bizim şirketimizi satan gösterir.

**Hedef kullanıcı.** Temsilci (mobil ve Web), onaylayan yönetici, depo, eczane.

**Bugün.** `PreOrder.Seller` şirketimizdir (`PreOrder.cs:85-97`); fiyat kipi depo seçilmeden şirketimizin listesinden belirlenir
(`PreOrderContext.cs:212`, `PreOrderCommandHandlers.cs:313`); belge başlığı şirketimizdir (`PreOrderDocumentRenderer.cs:67-78`).

**Kapsam içi:** siparişte distribütör kaydı; seçilen depoya göre fiyat; her siparişte başka depo seçebilme; belge ve e-postada
taraflar, irtibat ve dil.

**Kapsam dışı (adıyla):**

| Konu | Nerede |
|---|---|
| Distribütör fiyat listesinin girişi ve onayı | MOD-0156-FU04 |
| Varış ülkesine göre iskonto | MOD-0156-FU03 |
| Çok depolu tek ekran siparişi (RC-6) | ayrı iş; sipariş başına **tek depo** kalır |
| Sipariş yöneticisi onayı (RC-3) | ayrı iş; onaycı bugünkü gibi |
| Kural yoksa kapalı (RC-2) | dokunulmaz |
| Depo stoğu gösterimi / paylaşımı | ayrı iş; depo stoğu MOD-0173 değildir |
| Sipariş takibi (RC-7), gerçek satış (RC-8) | ayrı işler |
| Fatura | kapsam dışı; faturayı distribütör keser |

## 2. Ownership and Boundaries

| Bilgi | Sahip | Bu paket |
|---|---|---|
| Sipariş, taraf kayıtları, belge | MOD-0168 | değiştirir |
| Distribütör, depo, üst hesap | MOD-0149 | okur, siparişe o günkü değeri yazar |
| Fiyat listesi | MOD-0156 | değerlendirme arayüzüyle okur |
| E-posta şablonu, değişken kataloğu | Platform bildirim | DL-5'te beyan edilmiş dokunuş |

Temsilci satan şirketi, fiyatı ve para birimini **seçmez** (MOD-0168 §2.3 aynen).

## 3. Owned Objects

| Nesne | Değişiklik | Dilim |
|---|---|---|
| `PreOrder.Distributor` | yeni blok | DL-1 |
| `PreOrderParty` | `CountryCode` (depo ve eczane için) | DL-1 |
| `PreOrderDto` | `distributor`, taraflarda `countryCode` | DL-1 |
| `PreOrderSettings.PriceSource` | yeni ayar | DL-2 |
| `PreOrder.PriceSource` | gönderilen siparişin fiyat kaynağı | DL-2 |
| `GET context`, `POST preview` | isteğe bağlı `depotAccountId`; yanıtta `priceState` | DL-2 |
| Depo seçici | isteğe bağlı `scope=all`, kalemde `linked` | DL-3 |
| Belge ve e-posta | roller, irtibat, dil | DL-4, DL-5 |
| Web ekranları | alan ve metin | DL-6 |

Yeni komut, koleksiyon, uç, izin anahtarı: **yok**.

## 4. Entity Fields

### 4.1 Taraflar

| Blok | Bugün | Bu paketten sonra |
|---|---|---|
| `seller` | şirketimiz | **değişmez**: şirketimiz (tedarikçi). Numara ön eki, onay ve mobil istemciler buna bağlı |
| `distributor` (yeni) | — | satan taraf: `accountId`, `name`, `accountCode`, `address`, `countryCode` |
| `depot` | teslim eden | aynı + `countryCode` |
| `pharmacy` | alıcı | aynı + `countryCode` |

- **Neden `seller` yeniden kullanılmadı.** Alanın anlamını değiştirmek mobil için kırıcıdır ve eski siparişleri yanlış
  gösterir. Ekranda ve belgede "Satan" etiketi `distributor`'dan, "Tedarikçi" etiketi `seller`'dan gelir.
- **Distribütör nasıl bulunur** (K-DF-4 öneri a): seçilen deponun üst hesabı distribütör / toptancı türündeyse o; değilse deponun
  kendisi. Tek basamak çıkılır, zincir yürünmez. Bugün ayrı "depo" türü yoktur: depo zaten `distributor` ya da `wholesaler`
  hesabıdır (`PreOrderPorts.cs:104-116`).
- Taslakta depo değişince blok yeniden hesaplanır; gönderimde bir kez daha okunur ve sabitlenir. Kopyalama bugünkü değerle açar.
- `Distributor.AccountId` için sınıf eşlemesi (metin Guid) zorunlu (`DependencyInjection.cs:1527-1528` kalıbı).

### 4.2 Fiyat kaynağı

| `PriceSource` | Davranış |
|---|---|
| `own-list` (varsayılan) | bugünkü: şirketimizin listesi |
| `seller-list` | seçilen deponun, yoksa distribütörün listesi (MOD-0156-FU04 §4.3); şirketimizin listesine **düşülmez** |

- Ayar kiracı düzeyindedir (`PreOrderSettings`). Ayar kaydı olmayan kiracı `own-list` sayılır. Böylece bugünkü kiracılarda hiçbir
  fiyat değişmez.
- `priceState` (yanıtta, eklemeli): `in-force` · `none` (liste yok ya da süresi bitti) · `depot-required` (kaynak `seller-list` ve depo
  seçilmedi).
- `seller-list` ve depo yok: kip `quantity`; taslak kaydedilir; iskonto girilmişse bugünkü 400 `pre_order_discount_not_allowed`.
- `seller-list` ve liste yok: K-DF-3; öneri adet kipi, iskontosuz gönderilir.
- Gönderim (`PreOrderCommandHandlers.cs:443-477`) ve önizleme (`PreOrderQueryHandlers.cs:186-208`) aynı yardımcıdan hesap sırasını alır:
  depo, sonra distribütör.
- Ülkeye göre fiyat kademesi (`TierFor`): `seller-list` kaynağında deponun ülkesiyle, `own-list` kaynağında bugünkü gibi
  şirketimizin ülkesiyle aranır.
- MF ve iskonto kuralları şirketimizindir; distribütör listesinde de aynı uygulanır.
- Kur: `FxAsync` değişmez. Liste para birimi şirketimizin para biriminden farklıysa ve kur varsa yerel karşılık yazılır;
  kur yoksa sipariş yine alınır (`PreOrderContext.cs:268-284`).

### 4.3 Depo seçimi

- Bugün eczanenin `served-by` bağı varsa seçici **yalnız** bağlı depoları gösterir (`PreOrderPickerQueryHandlers.cs:101-103`,
  K-PO-1). İş ise her siparişte başka depo seçebilmeyi istiyor.
- Öneri (K-DS-2 a): `scope=all` ile bütün depolar gelir, bağlı olanlar `linked: true` taşır. Parametre yoksa bugünkü sonuç aynen.
- Seçici bir kolaylıktır; oluşturma bağlı olmayan depoyu bugün de kabul eder.
- Farklı ürünler farklı depolardan alınacaksa her depo için ayrı sipariş açılır (RC-6'ya kadar).

### 4.4 Numara, belge ve dil

| Konu | Kural |
|---|---|
| Sipariş numarası | değişmez: şirketimizin ön eki, `{ÖNEK}-ORD-000123` (`PreOrderCommandHandlers.cs:214-226`). Sipariş bizim kaydımızdır; distribütöre göre sayaç açılmaz, kilitli ön ek kuralı bozulmaz |
| Belge içeriği | satan: distribütör (ad, adres) ve depo · alıcı: eczane · tedarikçi: şirketimiz ve irtibat kişisi · tarih · ürünler |
| Vergi no, GLN | Account'ta yok; belge satırı boşsa basılmaz (bugünkü davranış) |
| Dil ve saat dilimi | K-DS-4; öneri alıcının ülkesi: depo nüshası ve depo e-postası deponun, eczane nüshası ve e-postası eczanenin ülkesiyle. Bugün hepsi şirketimizin ülkesiyle (`PreOrderDocuments.cs:109-110`, `:125`, `PreOrderNotifications.cs:201-202`) |
| Ülke bilinmiyor | bugünkü yedek dil |

### 4.5 Eski kayıtlar

| Kayıt | Nasıl okunur | Taşıma |
|---|---|---|
| `distributor` bloğu olmayan sipariş | blok `null`; belge, dil ve e-posta **bugünkü** kuralla üretilir | yok |
| eski taslak | açılıp kaydedilince ya da gönderilince blok dolar | yok |
| onayda bekleyen ya da iletilen sipariş | saklı fiyat ve parmak izi aynı; yeniden iletimde eski belge biçimi | yok |
| ayar kaydı | alan yoksa `own-list` | yok |

Tekrar anahtarı etkilenmez: `PreOrderInput` değişmez, `depotAccountId` zaten içindedir.

### 4.6 İndeks

Yeni indeks yok. Distribütöre göre sipariş süzgeci bu pakette istenmez (§20).

### 4.7 Mobil sözleşme değişiklikleri — kapalı tablo

| No | Değişiklik | Tür |
|---|---|---|
| M-1 | sipariş yanıtında `distributor`, taraflarda `countryCode`, `priceSource` | eklemeli |
| M-2 | `GET context?depotAccountId=` ve `POST preview` gövdesinde `depotAccountId` | isteğe bağlı girdi |
| M-3 | `context` ve `preview` yanıtında `priceState` | eklemeli |
| M-4 | depo seçicide `scope=all` ve `linked` | isteğe bağlı / eklemeli |
| M-5 | `seller-list` açık kiracıda `priceMode`, `currency` ve fiyatlar depo seçimine göre değişir | **davranış**; ayar açılmadan görünmez |

M-5 yüzünden ayar, mobil sürüm `depotAccountId` göndermeye başlamadan açılmamalıdır: göndermeyen istemci önizlemede fiyat görmez,
gönderimde ise sipariş listeden fiyatlanır.

## 5. Repo Scope

| Yol | Dilim |
|---|---|
| `services/Diten.CrmService/src/Diten.CrmService.Domain/Entities/Commercial/PreOrder.cs`, `PreOrderSettings.cs` | DL-1, DL-2 |
| `services/Diten.CrmService/src/Diten.CrmService.Persistence/DependencyInjection.cs` (eşleme) | DL-1 |
| `services/Diten.CrmService/src/Diten.CrmService.Application/Features/Commercial/PreOrders/` | DL-1…DL-4 |
| `services/Diten.CrmService/src/Diten.CrmService.Infrastructure/Commercial/PreOrderDocumentRenderer.cs`, `Resources/PreOrderDocument*.resx` | DL-4 |
| CRM API ön sipariş denetleyicisi (sorgu parametreleri) | DL-2, DL-3 |
| `services/Diten.Platform/src/Diten.Platform.Application/Features/Crm/SelfRegistration/CrmManifestProvider.cs`, `services/Diten.Platform/src/Diten.Platform.Infrastructure/Persistence/Configurations/NotificationTemplateSeed.PreOrders.cs`, aynı klasörde `NotificationTemplateSeed.cs` (yükseltme çiftleri) | DL-5 |
| `frontend/Diten.Web/Views/Commercial/PreOrders/`, `PreOrderSettings/`, ilgili JS, iki denetleyici, resx | DL-6 |
| `services/Diten.CrmService/tests/Diten.CrmService.Application.Tests/Commercial/PreOrders/` | hepsi |

## 6. Protected Paths

`Features/Commercial/Pricing/**` (MOD-0156), `Features/Account/**` (yalnız okuma), `gateway/**`, §5'teki üç dosya dışında
`services/Diten.Platform/**`, `_Layout.cshtml`, `.antigravity/**`.

## 7. Dependencies

| Bağımlılık | Dilim | Durum |
|---|---|---|
| PR #577 (MOD-0168-FU01) main'de | hepsi | birleşmedi (2026-12-25); aynı dosyalar değişiyor |
| MOD-0156-FU04 DL-2 | DL-2 | taslak |
| MOD-0156-FU02 (kur paketi) | DL-2 | yerel dal; aynı iki çağrı noktasını değiştirir, sonra birleşen ötekini alır |
| MOD-0156-FU03 DL-2 | yok | aynı iki çağrı noktası; sıra serbest |
| Depo hesabında e-posta, ülke, üst hesap verisi | canlıya çıkış | doluluk ölçülmedi |
| Denetim izi | — | var, yol b — engel yok |

## 8. Runtime Constraints

- CRM Service 5061; mobil ve Web Gateway (5000) üzerinden.
- Kiracı: depo, distribütör ve liste `TenantId` ile okunur; başka kiracının hesabı "yok" sayılır, başka kiracının siparişi 404.
- Fail-closed: hesap ya da ilişki okunamazsa 503 `pre_order_context_unavailable`; şirketimizin listesine sessizce düşülmez.
- Görev ayrılığı, imza kuralı, durum makinesi ve soft delete aynen.
- Dış e-postada CRM bağlantısı olmaz (aynen).

## 9. Layout & Shell Contract

`shell: tenant`. Değişen görünümler `Layout = "_LayoutTenantShell"` atamasını korur; belge ve onay bağlantısı görünümlerinin mevcut
`Layout` ataması değişmez. Yeni görünüm yok. UAS-001 aynen.

## 10. Backend File Convention

Ön sipariş özelliğinin düzeni korunur: `Commands/`, `Queries/`, `Handlers/CommandHandlers/`, `Handlers/QueryHandlers/`; yeni handler yok.
Handler ve doğrulayıcı adında `Command` / `Query` soneki yok. Durum değişikliği yalnız `PreOrderStateMachine`'de. `Response<T>` aynen.

## 11. Frontend File Contract

| Ekran | Değişiklik |
|---|---|
| `PreOrders/_Form.cshtml`, `form.js` | depo seçilince fiyat yeniden istenir; "Satan" satırı distribütör, "Tedarikçi" satırı şirketimiz; `priceState` metni |
| `PreOrders/Details.cshtml`, `Approve.cshtml`, `ApprovalLink.cshtml` | taraflar |
| `PreOrderSettings/Index.cshtml`, `settings.js` | fiyat kaynağı seçimi ve uyarısı |

Liste ekranı (`_DataTable.cshtml`) değişmez. Metinler 7 dil + nötr = 8 resx.

## 12. Validation Rules

| Alan | Kural | Yanıt |
|---|---|---|
| `depotAccountId` (context, preview) | yok ya da bu kiracının deposu | 400 `pre_order_depot_invalid` |
| `scope` (seçici) | yok ya da `all` | 400 `pre_order_picker_query_invalid` |
| `priceSource` (ayar) | `own-list` ya da `seller-list`; gövdede yoksa kayıtlı değer korunur | 400 `pre_order_settings_invalid` |
| depo (gönderim) | zorunlu, e-postası var | 400 / 422 (mevcut) |
| iskonto, fiyat listesi yokken | girilemez | 400 `pre_order_discount_not_allowed` (mevcut) |

## 13. Failure Path to Verify

| Yol | Beklenen |
|---|---|
| deponun üst hesabı yok | distribütör = depo |
| üst hesap başka tür (ör. kurumsal grup) ya da silinmiş | distribütör = depo |
| taslakta depo değişti | distribütör, kip ve para birimi yenilenir |
| gönderim anında liste süresi bitti | K-DF-3; öneri adet kipi; iskonto varsa 400 |
| onay beklerken yeni liste yayımlandı | saklı fiyat değişmez |
| ayar `own-list`'ten `seller-list`'e geçti, taslak açık | taslak gönderimde yeni kaynakla fiyatlanır; önizleme aynı sonucu verir |
| başka kiracının deposu | 400, varlığı belli edilmez |
| eski `expectedVersion` | 409 (mevcut) |
| yetkisiz | 403 |
| Platform eski sürümdeyken CRM yeni değişken gönderir | CRM DL-4'te yalnız bugün tanımlı değişkenleri kullanır; yenisi DL-5 canlıda olunca gönderilir |

## 14. Authorization Convention

Yeni izin anahtarı yok. Aktör `tenant_user`; PKS-001. `context`, `preview`, seçiciler: `commercial.pre-orders.create`; gönderim: `.submit`; belge: `.read`;
ayar: `commercial.pre-order-settings.update`.

## 15. Gateway / API Routing Decision

Gateway değişikliği **gereksiz**: `/api/commercial/pre-orders` ve `/api/commercial/pre-order-settings` rotaları `{everything}` ile var
(`ocelot.json:3629-3891`). Yeni uç yok; sorgu parametreleri aynen iletilir.

## 16. Acceptance Criteria

- [ ] AC-1 (zorunlu) — Deponun üst hesabı distribütörse sipariş onu, değilse deponun kendisini satan taraf olarak saklar (S-1).
- [ ] AC-2 (zorunlu) — `seller` bloğu, sipariş numarası ve ön ek değişmez (S-2).
- [ ] AC-3 (zorunlu) — Gönderimden sonra hesap adı ya da üst hesap değişse de siparişteki distribütör değişmez (S-3).
- [ ] AC-4 (zorunlu) — `distributor` bloğu olmayan eski sipariş okunur ve belgesi, dili, e-postası bugünküyle aynı çıkar (S-4).
- [ ] AC-5 (zorunlu) — Ayar `own-list` iken bağlam, önizleme ve gönderim sonuçları değişiklik öncesiyle aynıdır (S-5).
- [ ] AC-6 (zorunlu) — Ayar `seller-list` iken fiyat ve para birimi seçilen deponun, yoksa distribütörün listesinden gelir; şirketimizin listesi hiç kullanılmaz (S-6).
- [ ] AC-7 (zorunlu) — Aynı satırlar için önizleme ile gönderim aynı liste, fiyat ve bulguları verir (S-7).
- [ ] AC-8 (zorunlu) — Depo seçilmeden `priceState = depot-required` döner; taslak kaydedilir, gönderim 400 alır (S-8).
- [ ] AC-9 (zorunlu) — Liste yokken K-DF-3'te seçilen davranış uygulanır ve `priceState = none` döner (S-9).
- [ ] AC-10 (zorunlu) — Art arda iki siparişte aynı eczane için iki ayrı depo seçilebilir; her sipariş kendi listesinden fiyatlanır (S-10).
- [ ] AC-11 (zorunlu) — Seçici parametresiz çağrıda bugünkü sonucu, `scope=all` ile bütün depoları ve doğru `linked` değerini verir (S-11).
- [ ] AC-12 (zorunlu) — Depo belgesinde satan (distribütör ve depo), alıcı, tedarikçi şirketimiz, irtibat, tarih ve ürünler bulunur (S-12).
- [ ] AC-13 (zorunlu) — Depo nüshasının ve eczane nüshasının dili K-DS-4 kararına uyar; bilinmeyen ülkede yedek dil kullanılır (S-13).
- [ ] AC-14 (zorunlu) — Dış e-postada CRM bağlantısı yoktur; irtibat bilgisi yalnız K-DS-3'te seçilen kadardır (S-14).
- [ ] AC-15 (zorunlu) — Ayar değişikliği eski ve yeni değerle ayar geçmişine yazılır (S-15).
- [ ] AC-16 (zorunlu) — Başka kiracının deposu bağlamda, önizlemede ve siparişte kabul edilmez (gerçek Mongo ile) (S-16).
- [ ] AC-17 (zorunlu) — Yeni alanları göndermeyen eski istemcinin oluşturma, kopyalama ve gönderme istekleri `own-list` kiracıda aynen çalışır ve tekrar anahtarı aynı sonucu verir (S-17).
- [ ] AC-18 (zorunlu) — E-posta şablonları 7 dilde distribütörü satan olarak yazar; kiracının elle değiştirdiği şablon korunur (S-18).
- [ ] AC-19 (zorunlu) — Web formu depo değişince fiyatı yeniler; satan ve tedarikçi ayrı etiketle görünür; metinler 8 resx dosyasındadır (S-19).
- [ ] AC-20 (zorunlu) — Belge metinleri 7 dilde vardır; Arapça nüsha sağdan sola bozulmadan basılır (görsel kanıt) (S-20).

## 17. Test Expectations

| No | Sabotaj (üretim kodunda) | Kırmızıya dönen test |
|---|---|---|
| S-1 | Sabotaj: üst hesabı okuma | AC-1 |
| S-2 | Sabotaj: ön eki distribütörden al | AC-2 |
| S-3 | Sabotaj: yanıtı hesaptan yeniden oku | AC-3 |
| S-4 | Sabotaj: blok yokken yeni belge kuralını uygula | AC-4 |
| S-5 | Sabotaj: varsayılanı `seller-list` yap | AC-5 |
| S-6 | Sabotaj: liste yoksa şirketimizin listesine düş | AC-6 |
| S-7 | Sabotaj: önizlemede depoyu yok say | AC-7 |
| S-8 | Sabotaj: depo yokken `none` döndür | AC-8 |
| S-9 | Sabotaj: son eski listeyi kullan | AC-9 |
| S-10 | Sabotaj: ilk siparişin deposunu eczaneye sabitle | AC-10 |
| S-11 | Sabotaj: `linked` değerini hep `true` yap | AC-11 |
| S-12 | Sabotaj: belgede satan adını `seller`'dan al | AC-12 |
| S-13 | Sabotaj: eczane nüshasında depo ülkesini kullan | AC-13 |
| S-14 | Sabotaj: dış e-postaya CRM bağlantısı koy | AC-14 |
| S-15 | Sabotaj: ayar farkından `priceSource` satırını çıkar | AC-15 |
| S-16 | Sabotaj: depo okumasından kiracı denetimini çıkar | AC-16 |
| S-17 | Sabotaj: `PreOrderInput`'a dolu varsayılanlı alan ekle | AC-17 |
| S-18 | Sabotaj: tohumlamada değiştirilmiş şablonu ez | AC-18 |
| S-19 | Sabotaj: formda depo değişince önizleme çağrısını kaldır | AC-19 (Diten.Web.Tests) |
| S-20 | Sabotaj: Arapça belge resx dosyasından bir anahtarı sil | AC-20 (metin testi; sağdan sola görünüm ayrıca görsel kanıtla) |

Mevcut `PreOrder*Tests.cs` beklentileri `own-list` ile değişmeden yeşil kalır. Platform için bildirim kataloğu ve şablon testleri koşulur.

## 18. Ready-for-dev Checklist

- [x] Künye, düzen, doğrulama, hata yolu, yetki, Gateway, denetim bölümleri yazılı.
- [x] Tur gerekiyor mu: tur yok (UXH-001).
- [ ] PR #577 main'de; atıflar main'e karşı yeniden ölçüldü.
- [ ] Aşağıdaki açık kararlar sahipçe verildi.
- [ ] CT-APR-02 bağımsız inceleme.
- [ ] `ready-for-dev` sahip kararı ve aynı SHA'ya CT-APR-01 onay satırı.
- [ ] Kayıt defteri satırı (CT).

### Açık sahip kararları

K-DF-3 (liste yoksa) ve K-DF-4 (distribütör – depo bağı) MOD-0156-FU04 §18'de yazılıdır; burada DL-2'yi ve DL-1'i durdurur.

| No | Soru | Seçenekler ve sonucu | Öneri | Durdurduğu dilim |
|---|---|---|---|---|
| K-DS-1 | Distribütör listesiyle fiyatlama nasıl açılsın? | (a) kiracı ayarı, kapalı başlar: bugünkü fiyatlar değişmez, listeler hazır olunca açılır · (b) herkeste hemen: listesi girilmemiş kiracıda siparişler fiyatsız kalır · (c) distribütör listesi varsa o, yoksa bizim liste: bizim fiyat distribütörün fiyatı sanılır | (a) | DL-2 |
| K-DS-2 | Eczanenin bağlı depoları varken temsilci başka depo görebilsin mi? (K-PO-1 kararını genişletir) | (a) bütün depolar gelir, bağlı olanlar işaretli · (b) yalnız bağlılar: her yeni depo için önce bağ girilmeli · (c) bağ bilgisi kaldırılır: seçim zorlaşır | (a) | DL-3 |
| K-DS-3 | Belgede ve depo e-postasında şirketimizin irtibatı kim olsun? | (a) temsilcinin adı; yanıtlar bugünkü gibi temsilciye gider · (b) şirket ortak adresi: yeni ayar ister · (c) sipariş yöneticisi: RC-3 beklenir | (a); yalnız depo nüshası ve depo e-postasında. Bugünkü "dış e-postada kişi adı yok" kuralını depo için değiştirir | DL-4, DL-5 |
| K-DS-4 | Dış belge ve e-posta hangi dilde olsun? | (a) alıcının ülkesi: depo ve eczane kendi dilini okur · (b) şirketimizin ülkesi (bugün): ihracatta alıcı anlamayabilir · (c) hep İngilizce | (a) | DL-4 |
| K-DS-5 | Ekran için mockup gerekli mi? | (a) mevcut forma iki satır ve bir ayar, mockup yok · (b) önce mockup | (a) | DL-6 |

## 19. Implementation Notes

- **Plan satırı verilmedi.** Paket istenirken plan yetenek kimliği ve plan MVP'si iletilmedi; dilim tablosu bunu yazar.
- **MOD-0168-FU01 ile temas.** Aynı üç dosya (`PreOrderCommandHandlers.cs`, `PreOrderQueryHandlers.cs`, `PreOrderPickerQueryHandlers.cs`)
  değişir; bu yüzden PR #577 ön koşuldur. K-PO-1'in sonucu parametresiz çağrıda korunur, `scope=all` eklenir.
- **RC-3.** Onaycı seçimi ve onay görevi bu pakette değişmez. K-DS-3 (c) seçilirse RC-3 bu paketin önüne geçer.
- **RC-2.** "Liste yok" (K-DF-3) ile "kural yok" (RC-2) ayrı kapılardır. RC-2 açıldığında distribütör listeli siparişte de kural şartı
  aranır; bu paket bir ayrıcalık yazmaz.
- **RC-6.** Tek depo, tek distribütör, tek liste, tek para birimi siparişin temelidir. RC-6 tek ekrandan depo başına ayrı sipariş
  üretirse bu paket değişmez; tek siparişte çok depo isterse §4.1 ve §4.2 yeniden açılır.
- **Şablon tohumu.** Kodda değişen metin canlıya kendiliğinden gitmez: DL-5 eski ve yeni içeriği yükseltme çifti olarak yazar
  (`NotificationTemplateSeed.cs:67-110`). Elle değiştirilmiş şablon korunur; orada eski metin kalır ve elle güncellenir.
- Belgede bugün "faturayı depo keser" notu basılır (`PreOrderDocumentRenderer.cs:131`); DL-4 metni distribütöre göre gözden geçirir.

## 20. Follow-up Items

- Distribütöre göre sipariş süzgeci ve rapor. · Seçicide "yürürlükte listesi var" işareti. · Distribütörün vergi numarası ve GLN'si
  (Account alanı ister). · Distribütörün kendi sipariş numarasını kaydetme (RC-7 ile).

## 21. Audited Events

**Servisin denetim altyapısı bugün var mı?** Evet: `tests/architecture/audit-ledger/Diten.CrmService.md` `## İzler`,
`crm-merkezi-iletim`, yol b. Yeni komut yok; defter değişmez.

| Komut | Olay adı | Nesne (tür) | Yol | Değişen alanlar | İstisna |
|---|---|---|---|---|---|
| `CreatePreOrderCommand` | Create | PreOrder | b | + distribütör hesap kimliği (olay satırı) | — |
| `UpdatePreOrderCommand` | Update | PreOrder | b | + eski / yeni distribütör hesap kimliği | — |
| `CopyPreOrderCommand` | Create | PreOrder | b | + distribütör | — |
| `SubmitPreOrderCommand` | mevcut | PreOrder | b | + distribütör, fiyat kaynağı | — |
| `TransmitPreOrderCommand` | mevcut | PreOrder | b | değişmez (belge içeriği değişir) | — |
| `UpdatePreOrderSettingsCommand` | Update | PreOrderSettings | b | + `priceSource` eski / yeni | — |

E-posta adresi ve irtibat kişisi denetim kaydına yazılmaz.

## 22. Page Help (UXH-001)

| Sayfa kodu | Değişen metin |
|---|---|
| `COMPREORDERFORM` | depo seçimi fiyatı belirler; satan distribütördür |
| `COMPREORDERAPPROVE` | satan ve tedarikçi satırlarının anlamı |
| `PREORDERSETTINGS` | fiyat kaynağı ayarı ve açmadan önce yapılacaklar |

`Help.{KOD}.Step{n}` metinleri 7 dilde güncellenir; yeni sayfa ve yeni adım yok. Tur yok.

## Mobil notu

1. Depo seçilince `context` ve `preview` çağrılarına `depotAccountId` ekleyin; fiyat, para birimi ve kip depoya göre değişebilir.
2. `priceState = depot-required` ise "önce depo seçin", `none` ise "bu distribütörün fiyat listesi yok" gösterin.
3. Satan taraf için `distributor`, tedarikçi için `seller` alanını gösterin; `distributor` boşsa eski sipariştir.
4. Depo ararken `scope=all` ile bütün depolar gelir; `linked: true` olanları üstte gösterin.
5. Kırıcı değişiklik yok. Kiracıda `seller-list` ayarı ancak bu dört madde sizde yayımlandıktan sonra açılır.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Satan taraf: distribütör bloğu, taraf ülkeleri, eski kayıtlar (AC-1…AC-4, AC-16, AC-17) | Entity Fields, Failure Path to Verify, Acceptance Criteria, Test Expectations, Audited Events | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-2 | Fiyat kaynağı ayarı; bağlam, önizleme ve gönderim depoya göre fiyatlar (AC-5…AC-10, AC-15) | Entity Fields, Validation Rules, Failure Path to Verify, Acceptance Criteria, Test Expectations, Audited Events | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-3 | Depo seçicide bütün depolar — DL-1'den bağımsız (AC-11) | Entity Fields, Validation Rules, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-4 | Depo ve eczane belgesi, e-posta dili ve irtibat (AC-12…AC-14, AC-20) | Entity Fields, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-5 | Platform bildirim kataloğu ve 7 dil şablon metni (AC-18) | Repo Scope, Dependencies, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-6 | Web ekranları, ayar ve yardım metni (AC-19) | Layout & Shell Contract, Frontend File Contract, Page Help (UXH-001), Acceptance Criteria | CT-E2 | plan kimliği yok | plan satırı yok |

### Dilim tahmini ve bağımlılık

| Dilim | Beklediği | Boyut | Kod süresi (kod ajanı) |
|---|---|---|---|
| DL-1 | PR #577, K-DF-4 | orta (~9 dosya, ~500 satır) | ~1 saat |
| DL-2 | DL-1, MOD-0156-FU04 DL-2, K-DS-1, K-DF-3 | orta (~12 dosya, ~800 satır) | ~1–1,5 saat |
| DL-3 | PR #577, K-DS-2 | küçük (~5 dosya, ~200 satır) | ~30 dk |
| DL-4 | DL-1, K-DS-3, K-DS-4 | orta (~13 dosya, 7'si resx) | ~1 saat |
| DL-5 | DL-4, K-DS-3 | küçük (~4 dosya, 7 dil metin) | ~45 dk |
| DL-6 | DL-2, DL-3, K-DS-5 | orta (~20 dosya, çoğu resx) | ~1–1,5 saat |

Boyut kıyası: MOD-0168-FU01 DL-1 8 dosya / 696 satır, DL-3 14 dosya / 811 satır (`git show --shortstat`). Süre tahmindir, ölçüm
değildir; derleme ve test dahildir, inceleme, onay, ekran denemesi ve mobil iş dahil değildir.

## Handoff

- **Sahibe:** K-DF-4 bu paketin ilk dilimini durduran tek sorudur; K-DS-1, K-DF-3 fiyatı, K-DS-3 ve K-DS-4 belgeyi açar.
- **CT'ye:** PR #577 birleşince atıfların main'e karşı yeniden ölçümü; kayıt defteri satırı; CT-APR-02 incelemesi.
- **Mobil ekibe:** "Mobil notu" ve §4.7 kapalı tablo; ayar açılmadan önce sürüm teyidi.
- Bu paket kod, commit, push ya da dağıtım izni değildir.
