---
id: MOD-0168-FU01
name: Pre-Order Mobile Hardening
parent: MOD-0168
parent_name: Order Capture
siblings: MOD-0155-FU09 (Visit Mobile Contract Alignment) · MOD-0149-FU01 (CRM Mobile API Envelope and Account Version)
domain: commercial-suite
service: Diten.CrmService
frontend: frontend/Diten.Web (yalnız zaman çizelgesi etiketi — §11; yeni ekran yok)
shell: none
golden_reference: none (yeni ya da değişen ekran yok; iki seçici okuma ucu, bir yazma komutu, bir başlık kuralı, bir görünürlük düzeltmesi — Golden DataTable yüzeyi değil, `verify_datatable_page` gerekmez)
data_mode: n/a (liste ekranı yok)
entity_base: n/a (yeni entity yok; `PreOrder`'a eklemeli bir alt belge — §4.3)
status: ready-for-dev
runtime_code_allowed: true
owner: module-pack-author
branch: feature/crm/mod-0168-fu01-pre-order-mobile-hardening
started: 2026-12-09
target: TBD (sahip onayı + CT-APR-02 bağımsız inceleme + ready-for-dev geçişi sonrası; birleşme FU08 ve MOD-0162-FU06'dan sonra — K-FC-16)
form_field_count: 0
decision_ids: [K-FC-1, K-FC-8, K-FC-9, K-FC-10, K-FC-11, K-FC-16, K-FC-17, K-PO-1, K-PO-2, K-PO-3, K-PO-4, K-PO-5, K-PO-6, K-PO-7]
predecessor: MOD-0168 (WP-VW-W6 W6-BE-a / c1 / FIX-a…e — ön sipariş, onay, iletim, eczane geçmişi)
consumers: mobil uygulamalar (Android, iOS — Cihan'ın ekibi) · Web (yalnız yeni olay satırının etiketi; başka değişiklik görmez)
dependencies:
  - MOD-0168 (parent — ön sipariş kayıt sistemi; `status: ready-for-dev`, kod main'de)
  - MOD-0151 (Territory — temsilci ataması ve kurum kapsaması; salt okuma, mevcut `RepTerritoryCoverage` ve `AccountCurrentCoverageResolver`)
  - MOD-0150 (Account Relationship — eczane → depo bağı; salt okuma, mevcut `IAccountRelationshipRepository`)
  - MOD-0149 (Account — eczane ve depo kaydı; salt okuma)
  - MOD-0023 (Platform Workflow — açık onay görevinin iptali; mevcut `IClaimWorkflowClient.CancelTaskAsync`, çağıranın token'ıyla)
  - MOD-0290 (MDM product-master — ürün seçicisi; CRM değişikliği yok, mobil mevcut ucu kullanır — K-PO-3)
---

# MOD-0168-FU01 — Ön siparişin mobile hazırlanması

> **READY-FOR-DEV — kod, bu SHA'ya CT-APR-01 onay satırı yazılınca başlar.**
> `ready-for-dev` sahip kararı 2026-12-12'de verildi (karar kaydı). Sıra (üç yerde aynı: burası, §18, Handoff): CT-APR-02
> tur 1–3 (taslak sürümler; tur 3 UYGUN) → `ready-for-dev` sahip kararı → bu künyeli sürüm için yalnız farkı ölçen kısa
> CT-APR-02 tur 4 → aynı SHA'ya CT-APR-01 onay satırı → kod. Onay satırı yazılmadan `@orchestrator` bu paketle kod yazamaz.
>
> **Ne getirir (dört dilim + bir etiket dilimi, dört madde):** CRM mobil backend planının Faz C maddelerinden MOD-0168'e
> düşen dördü (K-FC-1): temsilciye göre süzülmüş eczane ve depo seçicileri (A05-2.3), eczane geçmişinin temsilcinin kendi
> ve ekibinin siparişlerinde açılması (A05-2.3b), oluşturma ve kopyalamada tekrar anahtarı `Idempotency-Key` (W6-1), onay
> bekleyen siparişin temsilci tarafından geri çekilmesi (W6-5).
>
> **Kaynak:** sahip kararları K-FC-1…K-FC-17 (Beste, 2026-12-07;
> `docs/records/decisions/2026-12/crm-mobile-faz-c-owner-decisions-01.md`). Bu FU K-FC-8, 9, 10 ve 11'in sahibidir;
> kapsamı K-FC-1 çizer, adı K-FC-17'dir. Paket yazımında ve bağımsız incelemede çıkan sorular (K-PO-1…K-PO-7; hepsi karara bağlandı, 2026-12-09 ve 2026-12-11) ayrı kayıtta:
> `docs/records/decisions/2026-12/mod0168-fu01-owner-decisions-01.md`. Mobil cevap belgeleri: `execution/domains/commercial-suite/work-packs/mobile/2026-12-07-mobile-backend-answers/`
> (`MOBILE-NOTE-W6-pre-order.md` AÇIK-1, AÇIK-5, AÇIK-12; `MOBILE-ANSWERS-2026-12-07.md` §C). Tüm kod atıfları
> `origin/main` 7af2a36f7'den ölçüldü (2026-12-09).
>
> **Ad notu (K-FC-17).** "MOD-0168-FU01" adı ilk kez `work-packs/mockups/visit-workspace/DESIGN-GAP-W6-2026-10-19.md:110`'da
> W6 eczane ön siparişinin planlanan paketi için geçti. O etiket kullanılmadı; yerini ana paket
> `MOD-0168-order-capture.md` aldı. Bu paket adı yeniden kullanır; eski notla ilgisi yoktur.

## 0. Kimlik Geçidi ve Ev Kararı

| Kontrol | Sonuç | Kanıt |
|---|---|---|
| `verify_module_id.py . --check-id MOD-0168-FU01 --name "Pre-Order Mobile Hardening" --parent MOD-0168` | çıkış 0, `OK  MOD-0168-FU01: proven against Blueprint/registry.` | 7af2a36f7, 2026-12-09 |
| Önceki kullanım | yalnız `DESIGN-GAP-W6-2026-10-19.md:110`'da ad olarak (K-FC-17); hiçbir dalda paket dosyası yok | `git ls-tree -r origin/main`, 2026-12-09 |
| Mükerrer | `verify_module_id.py . --discover "pre-order"` → "incelenen kaynaklarda eşleşme bulunamadı" (çıkış 0); Faz C araştırmasında MOD-0168 dışında ön sipariş paketi yok | 2026-12-09 |

**Ev kararı (K-FC-1).** Dört madde MOD-0168'in kayıt sisteminde: ön sipariş, durum makinesi, onay, eczane geçmişi
(`Features/Commercial/PreOrders/`). Ayrı FU, çünkü dördü de mobil sözleşmeyi değiştirir ve ayrı onay döngüsü ister; ana
paketi yeniden açmaz. MOD-0155 maddeleri (MOD-0155-FU09) ve MOD-0149 maddeleri (hesap sürümü K-FC-14, CRM 403 zarfı G8
K-FC-15 — MOD-0149-FU01) kardeş paketlerdedir ve bu paketin kapsamı DEĞİLDİR.

## 1. Module Summary

**Amaç.** Mobil uygulamanın ön sipariş akışında açık kalan dört noktayı (`MOBILE-NOTE-W6-pre-order.md` AÇIK-1, AÇIK-5,
AÇIK-12) sahip kararlarıyla kapatmak.

**Hedef kullanıcı.** Saha temsilcisi (mobil); yönetici ve onaycı yalnız etkilenen taraf olarak (geri çekilen görev
Work Center'dan kalkar; eczane geçmişi aynı görünür).

**Kapasite özeti.**

| Madde | Bugün | Bu FU sonrası | Karar |
|---|---|---|---|
| A05-2.3 eczane seçicisi | ön siparişe özel uç yok; mobil / Web kiracının bütün eczanelerini `api/crm/accounts?accountType=pharmacy` ile listeler | `GET api/commercial/pre-orders/pickers/pharmacies`: temsilcinin güncel bölge atamalarının kapsadığı eczaneler; ataması yoksa bütün eczaneler + `territoryStatus = unassigned` | K-FC-8, K-PO-2 |
| A05-2.3 depo seçicisi | aynı uç, `accountType=distributor` / `wholesaler` | `GET api/commercial/pre-orders/pickers/depots?pharmacyAccountId=`: eczanenin etkin `served-by` bağıyla bağlı depoları; bağ yoksa tür süzgeci (`source = linked` / `type`) | K-FC-8, K-PO-1 |
| A05-2.3 ürün seçicisi | MDM `GET api/product-master/stockable-items` | değişmez — mobil aynı ucu kullanır; CRM ucu yazılmaz | K-FC-8, K-PO-3 |
| A05-2.3b eczane geçmişi | yalnız `read-all` sahibi ya da siparişin onaycısı; temsilci kendi siparişinde bile 404 (`PreOrderQueryHandlers.cs:197`) | siparişi gören herkes (`Sees`); `read-all` ve siparişin onaycısı dışındakine satırlar liste görünürlüğüyle süzülür (kendisi + ekibi + onaycısı olduğu) | K-FC-9 |
| W6-1 tekrar anahtarı | yok — körlemesine tekrar ikinci taslak ve ikinci numara açar | `POST /` ve `POST /{id}/copy`'de isteğe bağlı `Idempotency-Key`; aynı anahtar + aynı gövde → ilk siparişin bugünkü hali 201; aynı anahtar + farklı gövde → 422 | K-FC-10, K-PO-4, K-PO-5 |
| W6-5 geri çekme | `pending_approval`'dan temsilci için çıkış yok (`PreOrderStateMachine.cs:28-43`) | `POST /{id}/withdraw`: yalnız sahibi; Platform onay görevi iptal edilir, sipariş `draft`'a döner, imza silinir, e-posta onay bağlantısı geçersizleşir | K-FC-11, K-PO-3 |

**Yeni kullanıcı metni.** Mobil uygulama kodun kendi metnini gösterir (`errors[]` içindeki mesaj geliştiricinindir —
mobil cevaplar soru 10). Web'de tek yeni görünür metin, geri çekilen siparişin zaman çizelgesindeki olay satırı
(`Ev_withdrawn`) — kiracı modülü kuralıyla 7 dilde (en, tr, fr, es, zh, ar, ru) + nötr resx (§11, AC-33).

## 2. Ownership and Boundaries

**Kapsam içi (CRM — Beste):**
- İki seçici okuma ucu ve sorguları (§3.1).
- Eczane geçmişi sorgusunun kapısı ve satır süzgeci (§3.2).
- Oluşturma ve kopyalamada tekrar anahtarı: başlık kuralı, siparişe eklemeli alt belge, tekil indeks (§3.3).
- Geri çekme: yeni yazma komutu, durum makinesi geçişi, olay türü, Platform görev iptali, sonuç eşlemesi (§3.4).
- Web zaman çizelgesinde yeni olayın etiketi (§11).

**Kapsam dışı (açıkça):**
- Oluşturma doğrulaması: seçicinin dışındaki eczane / depo oluşturmada bugünkü gibi kabul edilir (`PreOrderCommandHandlers.cs:35-41`, `:66-72`) — seçici süzgeci UX içindir, yetki kapısı değildir (K-PO-2).
- Web'e "geri çek" düğmesi ve Web eczane geçmişinin temsilciye açılması (Web vekili `HasAny(Approve, ReadAll)` ile kapalı kalır — `frontend/Diten.Web/Controllers/Commercial/PreOrdersController.cs:476-478`) → §20.
- MOD-0155 maddeleri (MOD-0155-FU09), MOD-0149 maddeleri (MOD-0149-FU01). FU01 testleri 403'ü yalnız durum koduyla okur (G8 gövdeyi değiştirebilir).
- Gateway / `ocelot.json` değişikliği — gerekmez (§15).
- MDM, Platform ve Auth kodu (XMC-001). Temsilci rolüne `platform.workflow.tasks.cancel` hibesi RBAC işidir, kod değil (K-FC-11; canlıda kiracı yöneticisi uygular — §18).
- `account-relationship-type` setine yeni değer eklemek (MOD-0048 / veri sahibi) — FU01 yalnız yayımlanmış `served-by` değerini okur.
- `.antigravity/**`, `_Layout.cshtml`, Archive, başka domain'ler.

**SoR sınırı.** Ön sipariş, onay ve eczane geçmişi CRM'de (MOD-0168) kalır. Bölge ataması MOD-0151'de, kurum ilişkisi
MOD-0150'de, kurum MOD-0149'da; FU01 yalnız okur. Onay görevi Platform'da (MOD-0023); FU01 yalnız mevcut iptal ucunu
çağıranın token'ıyla çağırır.

## 3. Owned Objects

### 3.1 Seçiciler

- Yeni sorgular: `GetPreOrderPharmacyPickerQuery(string? Search, int Page, int PageSize)` ve
  `GetPreOrderDepotPickerQuery(Guid? PharmacyAccountId, string? Search, int Page, int PageSize)` — okuma; denetim kaydı yok.
- Yeni uçlar `PreOrdersController`'da: `GET api/commercial/pre-orders/pickers/pharmacies`,
  `GET api/commercial/pre-orders/pickers/depots`; ikisi de `[HasPermission(PreOrderPermissions.Create)]` (bugünkü
  `context` ve `preview` uçlarının kapısı — `PreOrderControllers.cs:37-44`).
- Eczane kapsaması mevcut yardımcılarla: `RepTerritoryCoverage.CurrentAssignmentsAsync` / `CoveredNodesAsync`
  (`Features/VisitPlanning/MyAccounts/RepTerritoryCoverage.cs:16`, `:39`) + `AccountCurrentCoverageResolver.ResolveCoveredAccountIdsByNodesAsync`;
  kurum listesi `IAccountRepository.ListAsync` (tür + kapsam kümesi + arama + sayfa). Desen `GetMyAccountsQuery.cs`'in
  aynısıdır (K-5 dahil); kod kopyalanmaz, gerekirse ortak kapsam hesabı bir yardımcıya alınır.
- Depo bağı: `IAccountRelationshipRepository.ListByAccountAsync` (eczanenin ilişkileri) → §4.1 süzgeci.
- Yeni DTO'lar §4.1.

### 3.2 Eczane geçmişi

- `PreOrderQueryHandlers.Handle(GetPharmacyOrderHistoryQuery)` (`PreOrderQueryHandlers.cs:188-210`): `:197`'deki
  `!visibility.All && !visibility.IsApprover(order)` kapısı kalkar; kapı `LoadVisibleAsync` (`Sees`) olur.
- Satır süzgeci §4.2. Yeni uç, yeni DTO alanı ya da yeni izin YOK.

### 3.3 Tekrar anahtarı

- `PreOrder`'a eklemeli, null olabilen alt belge `PreOrderIdempotency` (§4.3) ve tekil indeks
  `ux_commercial_pre_orders_tenant_idempotency` (§4.3, K-PO-4). Alt belgenin sınıf eşlemesi öteki ön sipariş alt
  belgeleriyle aynı yerde ve kalıpta yazılır: `Map<PreOrderIdempotency>(map => map.GetMemberMap(i => i.UserId)
  .SetSerializer(stringGuid))` (`DependencyInjection.cs:1519-1575` kalıbı; `PreOrderRep.UserId` de string Guid). Böylece
  `Idempotency.UserId` indekste ve arama süzgecinde `Rep.UserId` ile aynı biçimde (string) durur (G-2, AC-45).
- Yeni okuma sorgusu `FindPreOrderIdempotentReplayQuery(string Endpoint, string Key, string Fingerprint)` — denetim kaydı
  yazmaz (K-PO-5 gerekçesi).
- `CreatePreOrderCommand` eklemeli `PreOrderIdempotencyStamp? Idempotency` (anahtar, uç, parmak izi) parametresi alır;
  `CopyPreOrderCommand` eklemeli `string? IdempotencyKey` alır ve iç `Create` çağrısına `Endpoint = copy` damgasını geçirir
  (§4.3 7). Denetim bildirimleri (`PreOrderCommands.cs:11-14`, `:54-58`) aynen.
- Yardımcı `PreOrderIdempotency` (anahtar biçimi, parmak izi) — Application katmanında, tek kopya.
- Yeni Application servisi `PreOrderIdempotencyGate` (MediatR komutu değil; denetim iletici dışı): biçim denetimi,
  yeniden oynatma okuması ve komutun gönderilmesi sırası tek yerde (§4.3). Controller yalnız başlığı okur, kapıyı çağırır
  ve sonucu 201 / `Idempotency-Replayed` başlığına çevirir.

### 3.4 Geri çekme

- Yeni yazma komutu `WithdrawPreOrderCommand(Guid Id, PreOrderVersionInput? Input)` — `ICentralAuditDeclaration`,
  `CrmCentralAudit.Lifecycle(PreOrderAudit.PreOrderEntity)` (§21).
- Yeni uç `POST api/commercial/pre-orders/{id}/withdraw` — `[HasPermission(PreOrderPermissions.Submit)]` (K-FC-11: yeni
  anahtar yok).
- `PreOrderStateMachine`: yeni eylem `Withdraw`, tek yeni geçiş `(pending_approval, withdraw) → draft`.
- `PreOrderEventTypes.Withdrawn = "withdrawn"`; `PreOrderApprovalChannels.Rep = "rep"` (olay yükü için).
- `PreOrderApprovalService`: geri çekmenin tek uygulayıcısı (`ApplyWithdrawalAsync`) ve `ApplyOutcomeAsync`'te
  geri çekme sebebinin eşlenmesi (§4.4).
- `PreOrderAbilities`'e eklemeli `Withdraw` (DTO `can.withdraw`).
- Yeni sabitler `PreOrderApprovalService.WithdrawnReason = ReasonPrefix + "_WITHDRAWN"` (= `COMMERCIAL_PRE_ORDER_WITHDRAWN`;
  önek `PreOrderPorts.cs:97`); hata kodları §12.

## 4. Entity Fields

### 4.1 Seçici yanıtları

**Eczane** — `GET api/commercial/pre-orders/pickers/pharmacies?search=&page=1&pageSize=25`

| Alan | Tür | Anlam |
|---|---|---|
| `territoryStatus` | `assigned` \| `unassigned` | `unassigned` = çağıranın güncel temsilci ataması yok → kiracının bütün eczaneleri (K-PO-2, K-5 deseni) |
| `items[]` | dizi | `accountId`, `name`, `accountCode`, `cityRef`, `districtRef` |
| `totalCount`, `page`, `pageSize` | sayı | sayfa bilgisi |

- Tür süzgeci: `PreOrderAccountTypes.Pharmacy` (`PreOrderPorts.cs:106`) — oluşturma kuralının aynısı; silinmiş kurum
  dönmez. Seçicinin döndürdüğü her eczane `POST /` doğrulamasından geçer (AC-3).
- Çağıran her zaman temsilcinin kendisidir; başkası adına sorgu parametresi YOK.
- Sıra: kurum adına göre artan (bugünkü `ListAsync` sırası).

**Depo** — `GET api/commercial/pre-orders/pickers/depots?pharmacyAccountId=&search=&page=1&pageSize=25`

| Alan | Tür | Anlam |
|---|---|---|
| `source` | `linked` \| `type` | `linked` = eczanenin bağlı depoları; `type` = bağ yok ya da `pharmacyAccountId` verilmedi → kiracının bütün depoları |
| `items[]` | dizi | `accountId`, `name`, `accountCode`, `accountType` (`distributor` \| `wholesaler`), `cityRef` |
| `totalCount`, `page`, `pageSize` | sayı | sayfa bilgisi |

- **Bağ kuralı (K-PO-1):** `AccountRelationship` satırı; `SourceAccountId = pharmacyAccountId`,
  `RelationshipType = "served-by"`, `Status = "active"`, `ValidFrom` boş ya da ≤ şimdi, `ValidTo` boş ya da > şimdi,
  silinmemiş; hedef kurum silinmemiş ve `PreOrderAccountTypes.IsDepot` (`PreOrderPorts.cs:107-111`). Yönü ters (depo →
  eczane) satır bağ sayılmaz (`served-by` yönlüdür — `mod-0150-required-reference-authoring-template.json`).
- En az bir bağlı depo → `source = linked`, yalnız onlar (arama ve sayfa bu küme üzerinde). Hiç yok → `source = type`.
- `pharmacyAccountId` verilip kiracının eczanesi değilse (yok, silinmiş, başka tür, başka kiracı) → 400
  `pre_order_pharmacy_invalid` (bugünkü kod — `PreOrderReasonCodes.cs`).

### 4.2 Eczane geçmişi satırları

| Çağıran | Uca giriş | Satırlar |
|---|---|---|
| `read-all` sahibi | 200 | bugünkü gibi: eczanenin son 6 ayda gönderilmiş bütün siparişleri, en çok 200, karar altındaki sipariş hariç (`PreOrderLimits`, `PreOrderReasonCodes.cs:58-59`; `PreOrderQueryHandlers.cs:202-209`) |
| siparişin onaycısı (`IsApprover`) | 200 | bugünkü gibi (aynı satırlar) |
| siparişi `Sees` ile gören öteki çağıran (sahibi, ekip lideri) | 200 (bugün 404) | yalnız sipariş listesinin göreceği satırlar: temsilcisi çağıran ya da ekibinden biri olan **veya** onaycıları arasında çağıran bulunan siparişler (`PreOrderFilter.RepUserIds` + `OrApproverUserId` — listenin süzgecinin aynısı, `PreOrderQueryHandlers.cs:69-89`) |
| siparişi görmeyen | 404 (aynen) | — |

- Süzgeç depo sorgusunda uygulanır (200 tavanından ÖNCE); aylık özet (`MonthsOf`) süzülmüş satırlardan hesaplanır
  (AC-11).
- DTO değişmez (`PreOrderPharmacyHistoryDto`).

### 4.3 Tekrar anahtarı kuralları

**Başlık.** `Idempotency-Key`, isteğe bağlı; yalnız `POST api/commercial/pre-orders` ve
`POST api/commercial/pre-orders/{id}/copy`. Öteki uçlarda okunmaz (yok sayılır).

**Biçim.** 1–128 karakter, `^[A-Za-z0-9._:-]+$` (UUID sığar). Aykırı → 400 `pre_order_idempotency_key_invalid`; hiçbir
şey yazılmaz, numara harcanmaz.

**Alt belge `PreOrder.Idempotency` (null olabilir):**

| # | Alan | Tür | Not |
|---|---|---|---|
| 1 | `Key` | string | başlığın değeri, olduğu gibi (büyük-küçük harf korunur) |
| 2 | `Endpoint` | `create` \| `copy` | anahtarın kapsamındaki uç (K-FC-10: kiracı + kullanıcı + uç) |
| 3 | `UserId` | Guid | çağıran (= `Rep.UserId`) |
| 4 | `Fingerprint` | string | `v1:` öneki + SHA-256 onaltılık; `create`: bağlanmış `PreOrderInput`'un sabit seçenekli `System.Text.Json` serileştirmesi (camelCase, girintisiz, kayıt sırası, **null alanlar yazılmaz**); `copy`: kaynak siparişin kimliği (`D` biçimi). Saklanan önek bugünkünden farklıysa (girdi modeli sürüm atladı) karşılaştırma yapılmaz, yeniden oynatma sayılır — dağıtım anındaki meşru tekrar 422 almaz (F-13) |

**Tekil indeks (K-PO-4).** `ux_commercial_pre_orders_tenant_idempotency` = (`TenantId`, `Idempotency.UserId`,
`Idempotency.Endpoint`, `Idempotency.Key`), `Unique = true`, `PartialFilterExpression` = `Idempotency.Key` alanı string
(anahtarsız siparişler indekse girmez). `DependencyInjection.cs:2437-2438`'deki (main 0bbb6eb33) "No partial filters" yorumu bu indeks için
güncellenir; öteki ön sipariş indeksleri değişmez.

**Akış (K-FC-10, K-PO-5):**
1. Başlık yok → bugünkü davranış, hiçbir fark yok (AC-21).
2. Başlık var, biçim bozuk → 400 `pre_order_idempotency_key_invalid`.
3. `PreOrderIdempotencyGate` önce `FindPreOrderIdempotentReplayQuery`'yi gönderir (kiracı + çağıran + uç + anahtar):
   - kayıt var, parmak izi aynı → **201**, o siparişin BUGÜNKÜ hali (çağıranın görünürlüğüyle DTO), yanıt başlığı
     `Idempotency-Replayed: true`. Komut çalışmaz, denetim kaydı yazılmaz, numara harcanmaz.
   - kayıt var, parmak izi farklı → **422** `pre_order_idempotency_key_reused`; hiçbir şey yazılmaz.
   - kayıt yok → 4.
4. Komut (`Create` / `Copy`) damgayla çalışır; yeni sipariş alt belgeyle birlikte TEK eklemede yazılır.
5. Eşzamanlı ikiz: iki istek 3'ü aynı anda geçerse ikincinin eklemesi tekil indekse çarpar → komut **409**
   `pre_order_idempotency_in_progress` döner (başarısız zarf → denetim kaydı yok). Bu istek bir sıra numarası harcamış
   olabilir (silinen taslakta olduğu gibi numara geri verilmez — `MOBILE-NOTE-W6-pre-order.md` §14). Kapı 409'u aldığında
   aramayı BİR KEZ daha yapar: kazanan görünüyorsa 201 + `Idempotency-Replayed: true` döner (K-PO-5 notu, karar kaydı
   2026-12-12: K-FC-10 "ilk sonuç"a daha yakın, denetim kaydı yok); görünmüyorsa 409. Mobil 409'da aynı anahtarla yeniden dener.
6. İlk istek 4xx / 5xx ile bittiyse hiçbir şey saklanmaz; aynı anahtarla tekrar sıfırdan çalışır.
7. Kopyalama oluşturmayı içeriden çağırır (`PreOrderCommandHandlers.cs:650-696`); damga (`Endpoint = copy`, parmak izi =
   kaynak kimliği) iç `Create`'e geçirilir ve alt belge iç EKLEMEDE yazılır. Kopyalamanın sonraki ikinci `SaveAsync`'i
   (`:685-695`) alt belgeye dokunmaz; tekil çarpışma yalnız eklemede olur (F-5). O ikinci kaydın sonucunun okunmaması
   bugünden kalan bir boşluktur; FU01 değiştirmez (§20).
8. Anahtarın ömrü siparişin ömrüdür (soft delete'te kayıt yerinde kalır); süre sınırı yok.

### 4.4 Geri çekme kuralları

**Kural sırası** (`POST {id}/withdraw`, gövde `{ "expectedVersion": n }` isteğe bağlı):

1. Kiracı yok → 400 (bugünkü kalıp).
2. `LoadVisibleAsync` → görünmüyor 404.
3. Sahibi değil (`IsOwner` yanlış — yönetici, onaycı, ekip lideri dahil) → 403 `pre_order_not_owner` (mevcut kod).
4. Durum `pending_approval` değil → 409 `pre_order_invalid_transition` (`PreOrderResults.Transition`, mevcut biçim).
5. `expectedVersion` verilmiş ve farklı → 409 `pre_order_stale_version` (mevcut).
6. Platform adımı:
   - `Approval.WorkflowInstanceId` yok (onaycısı çözülemeden bekleyen sipariş — `ApprovalRequirement.FallbackLevel = unresolved`) → Platform çağrılmaz, 7'ye geçilir.
   - Var → `GetTasksAsync([instanceId])`; okunamazsa 503 `pre_order_workflow_unavailable` (temsilcide
     `platform.workflow.instances.view` yoksa da okuma başarısızdır → 503; izin temsilci rolünde var —
     `scripts/rbac/w6_cfg_role_matrix.json`). Açık görev yoksa önce yarım kalmış geri çekme aranır (G-5): örneğin
     `ActionedBy`'ı dolu son görevi (`CompletedAt`'e göre — `ReconcileAsync`'in okuma kalıbı, `PreOrderApprovalService.cs:344-348`)
     durumu `Cancelled`, `ActionedBy` = `Rep.UserId` ve `ActionReasonCode` = `WithdrawnReason` ise önceki çağrının Platform
     iptali başarılı olmuş, CRM yazımı yarım kalmıştır → Platform yeniden çağrılmaz, 7'ye geçilir (sonuç 200 ya da 7a).
     Öyle değilse 409 `pre_order_already_decided` (karar az önce düşmüş olabilir). Açık görev `Escalated` durumundaysa Platform çağrılmaz → 409 `pre_order_withdraw_not_possible`
     (Platform'un genel iptal ucu yükseltilmiş görevi reddeder — `WorkflowTaskTransitionSupport.cs:668-677`; F-2). Açık görev → `CancelTaskAsync(taskId, _c.CallerText,
     WithdrawnReason, "{ObjectType}:{id}:{submissionNo}:withdraw")` — desen `WorkflowApprovalCore.WithdrawAsync`
     (`Features/Approvals/WorkflowApprovalCore.cs:199-246`). Aktör çağıranın kimliğidir (`PreOrderContext.CallerText`,
     `PreOrderContext.cs:99`; sahiplik 3'te denetlendiği için = `Rep.UserId`) — G-3.
   - Sonuç: `Ok` → 7; `Forbidden` → 403 `pre_order_withdraw_forbidden` (temsilcide `platform.workflow.tasks.cancel` yok —
     K-PO-6); `Unavailable` → 503 `pre_order_workflow_unavailable`; `NotFound` → 409 `pre_order_already_decided`;
     `Rejected` (Platform 409: görev açıkken reddedildi — yükseltme sonrası devir ya da geçici `WORKFLOW_START_NOT_COMPLETED`,
     `WorkflowTaskTransitionSupport.cs:984-989`) → 409 `pre_order_withdraw_not_possible` (kalıcı da geçici de olabilir; G-4).
     Bu durumlarda sipariş DEĞİŞMEZ.
7. `ApplyWithdrawalAsync` (tek uygulayıcı; `ApplyDecisionAsync`'in yarış döngüsüyle aynı yapı,
   `PreOrderApprovalService.cs:181-246`): durum hâlâ `pending_approval` ise `Withdraw` geçişi → `draft`; olay `withdrawn`
   (yük: `channel = rep`, `submissionNo`); imza varsa silinir ve `signature-cleared` olayı yazılır (`request-changes` ile
   aynı biçim, `PreOrderApprovalService.cs:211-217`; K-FC-11); kayıttan sonra `_links.SupersedeAsync` (e-posta onay
   bağlantısı `superseded` olur — K-FC-11). Yarış döngüsünün taze kopyasında, 6'da iptal edilmemiş bir
   `Approval.WorkflowInstanceId` varsa (onaycısı geç çözülen siparişte `ReconcileAsync` → `RequestAsync` turu arada
   düştü — `PreOrderApprovalService.cs:309-320`) döngü 6'ya geri döner ve o görevi de iptal eder; en çok iki tur, sonra
   409 `pre_order_stale_version` (F-4a, AC-37).
7a. `ApplyWithdrawalAsync` `false` dönerse (Platform olayı ya da uzlaştırma bu komuttan önce geri çekmeyi uyguladı)
   sipariş yeniden okunur: durum `draft` ve olaylarda bu `submissionNo`'ya ait bir `withdrawn` olayı varsa **200** + bugünkü hal
   (son olaya bakılmaz: imzalı siparişte `withdrawn`'dan sonra `signature-cleared` yazılır — G-1)
   (başarılı zarf → kullanıcının eylemi denetim kaydı bırakır); değilse 409 `pre_order_already_decided` (F-3, AC-36).
8. `Approval` alt belgesine DOKUNULMAZ (karar alanları boş kalır; Web'in onay satırı `draft`'ta zaten çizilmez —
   `preorders-ui.js:275-282`). Yeniden gönderim bugünkü gibi yeni `Approval` açar.
9. Bildirim: yok (K-PO-3). Onaycının Work Center görevi iptal edildiği için listeden düşer; e-posta bağlantısı açılırsa
   `superseded` gösterir (bugünkü bağlantı durumu kuralı, `PreOrderApprovalService.cs:360-379`).

**Sonuç eşlemesi (yarış ve uzlaştırma).** Platform iptal sonucunu olay ya da okuma-sırasında-uzlaştırma ile de bildirir
(`ApplyOutcomeAsync`, `ReconcileAsync`). Bugün `cancelled` her zaman `request-changes`'e eşlenir
(`PreOrderApprovalService.cs:284-288`) ve temsilciye "değişiklik istendi" postası gider. FU01'de: sonuç `cancelled`
(Platform iptali her zaman `cancelled` üretir — `WorkflowModels.cs:138,146`; `rejected` eşlenmez, F-11), sebep kodu
`WithdrawnReason` **ve** işlemi yapan (`ApplyOutcomeAsync`'in `completedBy` parametresi — `PreOrderApprovalService.cs:255-256`;
uzlaştırmada görevin `ActionedBy`'ı, `:349`) siparişin `Rep.UserId`'si ise `ApplyWithdrawalAsync` çalışır;
işlemi yapan başkasıysa bugünkü `request-changes` dalı aynen (K-PO-6 c — başkasının iptali geri çekme sayılmaz). Hangisi önce gelirse
sipariş bir kez `draft` olur, ikincisi `NoMatchingOpenRound` / `false` ile hiçbir şey yazmaz; "değişiklik istendi"
postası GİTMEZ (AC-28).

**Abilities.** `can.withdraw = durum pending_approval ∧ IsOwner ∧ HasPermission(submit)`. Platform hibesi burada
ölçülmez (Forbidden ancak çağrıda öğrenilir — §4.4 6).

### 4.5 Mobil sözleşme değişiklikleri — kapalı tablo

| # | Değişiklik | Tür |
|---|---|---|
| M-1 | `GET pickers/pharmacies` — yeni uç | eklemeli |
| M-2 | `GET pickers/depots` — yeni uç | eklemeli |
| M-3 | `GET {id}/pharmacy-history` sahibine ve ekip liderine 200 (bugün 404) | gevşeyen kural |
| M-4 | `Idempotency-Key` başlığı (create, copy); yeni yanıt başlığı `Idempotency-Replayed` | eklemeli |
| M-5 | yeni hata kodları: `pre_order_picker_query_invalid` (400), `pre_order_idempotency_key_invalid` (400), `pre_order_idempotency_key_reused` (422), `pre_order_idempotency_in_progress` (409), `pre_order_withdraw_forbidden` (403), `pre_order_withdraw_not_possible` (409) | eklemeli |
| M-6 | `POST {id}/withdraw` — yeni uç | eklemeli |
| M-7 | yeni olay türü `withdrawn` (zaman çizelgesi) | eklemeli kapalı değer |
| M-8 | DTO `can.withdraw` | eklemeli alan |

Başka DTO alanı, durum değeri ya da hata kodu değişmez (AC-34).

## 5. Repo Scope

**DL-1 — seçiciler**
- `services/Diten.CrmService/src/Diten.CrmService.Api/Controllers/Commercial/PreOrderControllers.cs` (iki GET eylemi).
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/Commercial/PreOrders/Queries/PreOrderQueries.cs` (iki sorgu) + yeni `Handlers/QueryHandlers/PreOrderPickerQueryHandlers.cs` + `PreOrderModels.cs` (yanıt DTO'ları) + `PreOrderReasonCodes.cs` (`pre_order_picker_query_invalid`).
- Gerekirse ortak kapsam yardımcısı: `services/Diten.CrmService/src/Diten.CrmService.Application/Features/VisitPlanning/MyAccounts/RepTerritoryCoverage.cs`'e yalnız eklemeli bir yöntem (`GetMyAccountsQuery` davranışı değişmez — AC-5).

**DL-2 — eczane geçmişi (DL-1'den bağımsız)**
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/Commercial/PreOrders/Handlers/QueryHandlers/PreOrderQueryHandlers.cs` (`:188-210`; liste süzgeci `:69-89` ortak yardımcıya alınabilir).

**DL-3 — tekrar anahtarı (DL-1'den bağımsız)**
- `services/Diten.CrmService/src/Diten.CrmService.Domain/Entities/Commercial/PreOrder.cs` (alt belge `PreOrderIdempotency` + alan).
- `services/Diten.CrmService/src/Diten.CrmService.Domain/Repositories/Commercial/IPreOrderRepositories.cs` + `services/Diten.CrmService/src/Diten.CrmService.Persistence/Repositories/Commercial/PreOrderRepositories.cs` (anahtarla bulma; tekil çarpışmanın ayırt edilmesi).
- `services/Diten.CrmService/src/Diten.CrmService.Persistence/DependencyInjection.cs` (`:1519-1575` — `PreOrderIdempotency` sınıf eşlemesi, `UserId` string Guid; `:2436-2454` — yeni indeks + yorum; G-2).
- `Features/Commercial/PreOrders/Commands/PreOrderCommands.cs` (iki komuta eklemeli parametre), `Handlers/CommandHandlers/PreOrderCommandHandlers.cs` (`Create` `:183-230`, `Copy` `:650-696`), yeni `PreOrderIdempotency.cs`, `Queries/PreOrderQueries.cs` + sorgu handler'ı, `PreOrderReasonCodes.cs`.
- Yeni `Features/Commercial/PreOrders/PreOrderIdempotencyGate.cs` (Application; §3.3).
- `PreOrderControllers.cs` (`Create` `:32-35`, `Copy` `:96-99` — başlık okuma, kapı çağrısı, yanıt başlığı).

**DL-4 — geri çekme (DL-1'den bağımsız)**
- `PreOrderControllers.cs` (bir POST eylemi), `Commands/PreOrderCommands.cs` (`WithdrawPreOrderCommand`), `PreOrderCommandHandlers.cs` (yeni handler), `PreOrderStateMachine.cs` (geçiş + `:7` yorumu), `PreOrderApprovalService.cs` (`ApplyWithdrawalAsync`, `ApplyOutcomeAsync` eşlemesi), `PreOrderContext.cs` (`Abilities`), `PreOrderModels.cs` (`can.withdraw`), `PreOrderReasonCodes.cs`, `services/Diten.CrmService/src/Diten.CrmService.Domain/Entities/Commercial/PreOrder.cs` (yalnız `PreOrderEventTypes.Withdrawn`, `PreOrderApprovalChannels.Rep`).
- `tests/architecture/audit-ledger/Diten.CrmService.md` — yalnız `:38` notundaki "MOD-0168 ön sipariş 12" sayısı (13) — borç ve istisna satırı yok (§21).

**DL-5 — Web zaman çizelgesi etiketi (DL-4'e bağlı)**
- `frontend/Diten.Web/wwwroot/assets/js/Commercial/PreOrders/preorders-core.js` (`EVENTS`'e `withdrawn` satırı, `:33-52`).
- `frontend/Diten.Web/Views/Commercial/PreOrders/PreOrdersIndex.cs` (`:28` anahtar listesine `Ev_withdrawn`).
- `frontend/Diten.Web/Resources/Views/Commercial/PreOrders/PreOrdersIndex{,.en,.tr,.fr,.es,.zh,.ar,.ru}.resx` (yalnız `Ev_withdrawn`).

**Testler**
- `services/Diten.CrmService/tests/Diten.CrmService.Application.Tests/Commercial/PreOrders/**` (§17). Değişen mevcut test iddiaları §17.2'de adıyla.
- `frontend/Diten.Web.Tests/**/PreOrdersWebTests.cs` — yalnız `:571` olay sayısı 18 → 19 (§17.2).

## 6. Protected Paths

- `.antigravity/**` (kullanıcı onayı).
- `gateway/Diten.ApiGateway/**/ocelot.json` (yalnız integration-agent; bu FU rota gerektirmez, §15).
- `services/Diten.Platform/**`, `services/Diten.AuthService/**`, `services/Diten.MdmService/**` (XMC-001) — FU01 yalnız mevcut uçları çağırır.
- `frontend/Diten.Web/**` — §5 DL-5'teki on dosyanın yalnız `withdrawn` / `Ev_withdrawn` satırları DIŞINDA (Web vekili, görünümler, öteki JS ve resx değişmez — AC-30).
- `Features/VisitPlanning/MyAccounts/GetMyAccountsQuery.cs` davranışı; `Features/AccountRelationship/**`; `Features/Territory/**`.
- MOD-0155 ve MOD-0149 dosyaları (kardeş paketler).
- `scripts/rbac/**` ve `scripts/tests/test_w6_cfg_scripts.py` — temsilci rol matrisine `platform.workflow.tasks.cancel`
  eklenmesi FU01 kapsamı DIŞINDA (F-7): K-PO-6 kararından sonra ayrı W6-CFG işi (sahibi: CT + kiracı yöneticisi, §18).
- `_Layout.cshtml`, Archive.
- MOD-0168'in öteki kuralları — §3'te adlandırılanlar DIŞINDA değişmez (fiyat, kural değerlendirme, imza, gönderim, karar, iptal, kopyalama sırası, iletim, belge, ayarlar).

## 7. Dependencies

| Bağımlılık | Ne için | Durum |
|---|---|---|
| `RepTerritoryCoverage` (`RepTerritoryCoverage.cs:16-58`), `AccountCurrentCoverageResolver` | eczane kapsaması | var (main) |
| `IAccountRepository.ListAsync` (tür + kapsam + arama + sayfa — `IAccountRepository.cs:37-46`) | seçici listeleri | var (main) |
| `IAccountRelationshipRepository.ListByAccountAsync` (`IAccountRelationshipRepository.cs:17`) | depo bağı | var (main) |
| `account-relationship-type` değeri `served-by` (yönlü), `account-relationship-status` değeri `active` | bağ kuralı | MOD-0150 şablon setinde var (`docs/records/audits/2026-08/mod-0150-required-reference-authoring-template.json`); kiracıda yayımlı değilse bağ bulunmaz → `source = type` (fail-safe, §8) |
| `PreOrderVisibility` / `IPreOrderTeamScope` (`PreOrderContext.cs:15-54`) | geçmiş süzgeci | var (main) |
| `IClaimWorkflowClient.GetTasksAsync` / `CancelTaskAsync` (`ClaimReviewCore.cs:141-144`; uygulama `GatewayClaimWorkflowClient.cs:171`) | geri çekme | var (main); çağıranın token'ıyla Gateway üzerinden; görev okuması `platform.workflow.instances.view` ister (temsilci rolünde var; yoksa 503) |
| Platform `POST api/v1/workflow/tasks/{taskId}/cancel` `[HasPermission("platform.workflow.tasks.cancel")]` (`WorkflowDefinitionsController.cs:278-280`) | geri çekme | var (main); temsilci rolüne hibe K-PO-6'ya bağlı (§18). Uç yalnız izin kapısıdır, başlatana / adaya bakmaz (`WorkflowTaskTransitionSupport.cs:629-707`) |
| MDM `GET api/product-master/stockable-items` (`ProductMasterController.cs:98-108`, sınıf kapısı `mdm.product-master.read` `:27-28`) | ürün seçicisi (mobil doğrudan) | var (main); temsilci rolünde zaten olmalı (oluşturma ve önizleme aynı izinle MDM'yi okur — `MOBILE-NOTE-W6-pre-order.md:103`) |
| CRM merkezi denetim iletici (`crm-merkezi-iletim`, yol b) | AUD-001 | var — `tests/architecture/audit-ledger/Diten.CrmService.md:18` |

## 8. Runtime Constraints

- **Port ve çağrı yolu.** CRM Service 5061 (`AGENTS.md` §3); mobil ve Web Gateway (5000) üzerinden. Platform'a çağrı
  Gateway üzerinden, çağıranın `Authorization` + `X-Tenant-Id` başlığıyla (`ClaimReviewCore.cs:126-130`) — servis kimliği
  ASLA (görev ayrılığı sessizce kapanır).
- **Kiracı.** Her okuma ve yazma kiracı kapsamlı. Seçiciler başka kiracının kurumunu ve ilişkisini döndürmez; tekrar
  anahtarı aramasında kiracı ilk anahtardır; başka kiracının siparişine geri çekme 404 (AC-6, AC-14, AC-20, AC-29).
- **Fail-closed.** Kapsam okunamazsa (bölge, ilişki deposu hatası) 503 `pre_order_context_unavailable` (mevcut kod) —
  boş ya da tüm-kiracı listesine düşülmez. Yayımlanmamış `served-by` bir hata değildir: bağ yok sayılır (`source = type`).
- **Görev iptali ile kayıt arası.** Platform iptali başarılı, CRM kaydı düşerse sipariş `pending_approval` kalır; sonraki
  okumada uzlaştırma (`ReconcileAsync`) iptali `WithdrawnReason` ile görür ve geri çekmeyi uygular (AC-28). Ters yön
  (CRM `draft`, Platform açık) oluşmaz: CRM, iptal `Ok` olmadan durumu değiştirmez.
- **`errors[]` sırası.** Ön sipariş uçlarında bugünkü sıra `[kod, mesaj]` (`PreOrderResults.Fail`, `PreOrderReasonCodes.cs:74`);
  yeni kodlar aynı yardımcıyla, aynı sırayla döner.
- **Soft delete.** Değişmez; FU01 silme yapmaz.

## 9. Layout & Shell Contract

- `shell: none`. Yeni ya da değişen Razor görünümü YOK; `Layout = "..."` ataması yazılacak görünüm yok. Mevcut ön
  sipariş görünümleri ve `Layout` atamaları değişmez; DL-5 yalnız bir JS sözlük satırı ve resx anahtarı ekler (AC-33).
- UAS-001 etkilenmez: ekran değişikliği yok.

## 10. Backend File Convention

Ön sipariş özelliğinin bugünkü düzeni korunur: komutlar `Commands/PreOrderCommands.cs`, sorgular
`Queries/PreOrderQueries.cs`, handler'lar `Handlers/CommandHandlers/PreOrderCommandHandlers.cs` ve
`Handlers/QueryHandlers/`; durum değişikliği YALNIZ `PreOrderStateMachine` (`PreOrderStateMachine.cs:5-8`, ana paket §10
"iki kopya yasak"). Yeni sınıflar yalnız §3'tekiler. `Response<T>` zarfı aynen.

## 11. Frontend File Contract

Web ekranı değişmez. Ölçülen etkiler:
- Web ön sipariş vekili `Idempotency-Key` iletmez → DL-3 Web'de tetiklenmez.
- Web eczane geçmişi vekili `HasAny(Approve, ReadAll)` ile kapalı (`PreOrdersController.cs:476-478`) → DL-2 Web'de görünmez.
- Web seçicileri bugünkü `api/crm/accounts` çağrılarını sürdürür (`MOBILE-NOTE-W6-pre-order.md` §15).
- Web `can.withdraw`'ı yok sayar (düğme yok — §20).
- **Tek görünür etki:** mobilden geri çekilen siparişi Web'de açan herkes zaman çizelgesinde `withdrawn` olayını görür.
  Bugün bilinmeyen tür `Ev_unknown`'a düşer (`preorders-core.js:171`). DL-5 `EVENTS`'e `'withdrawn': { icon: 'bx-undo',
  tone: 'warning' }` ve 8 resx dosyasına `Ev_withdrawn` ekler (tr "Temsilci onaydan geri çekti"; en "Withdrawn from
  approval by the rep"; öteki diller l10n-agent).

## 12. Validation Rules

| Girdi | Kural | Hata |
|---|---|---|
| seçici `page` | tam sayı ≥ 1 | 400 `pre_order_picker_query_invalid` |
| seçici `pageSize` | 1–100 (varsayılan 25) | 400 `pre_order_picker_query_invalid` (0 ve 101 dahil; kırpılmaz) |
| seçici `search` | kırpılır; boş = süzgeç yok | — |
| depo `pharmacyAccountId` | boş ya da kiracının silinmemiş `pharmacy` kurumu | 400 `pre_order_pharmacy_invalid` (mevcut) |
| `Idempotency-Key` | 1–128, `^[A-Za-z0-9._:-]+$` | 400 `pre_order_idempotency_key_invalid` |
| aynı anahtar, farklı parmak izi | — | 422 `pre_order_idempotency_key_reused` |
| eşzamanlı ikiz | — | 409 `pre_order_idempotency_in_progress` |
| `withdraw` sahiplik | `IsOwner` | 403 `pre_order_not_owner` (mevcut) |
| `withdraw` durum | `pending_approval` | 409 `pre_order_invalid_transition` (mevcut) |
| `withdraw` `expectedVersion` | verilmişse = `Version` | 409 `pre_order_stale_version` (mevcut) |
| `withdraw` Platform reddi | — | 403 `pre_order_withdraw_forbidden` |
| `withdraw` yükseltilmiş görev | — | 409 `pre_order_withdraw_not_possible` |

## 13. Failure Path to Verify

| Senaryo | Beklenen |
|---|---|
| Ataması olmayan temsilci eczane seçicisini açar | 200, `territoryStatus = unassigned`, kiracının bütün eczaneleri |
| Bölge deposu okunamıyor | 503 `pre_order_context_unavailable`; liste dönmez |
| Başka kiracının eczanesiyle depo seçicisi | 400 `pre_order_pharmacy_invalid` |
| Eczanenin `served-by` bağı `ended` / süresi dolmuş | bağ sayılmaz; başka bağ yoksa `source = type` |
| `served-by` bağının hedefi `hospital` türünde | bağ sayılmaz |
| Temsilci başkasının siparişinin geçmişini ister (ekibinde değil) | 404 |
| Temsilci kendi siparişinin geçmişini ister; eczanenin başka ekipten temsilcinin siparişi var | 200; o satır YOK, ay özetinde de sayılmaz |
| Aynı anahtar + aynı gövde ikinci kez | 201, ilk siparişin bugünkü hali, `Idempotency-Replayed: true`; ikinci sipariş ve ikinci denetim kaydı yok |
| Aynı anahtar başka kullanıcıdan | çakışma YOK — kapsam kullanıcıdır; yeni sipariş |
| Aynı anahtar kopyalama ucunda (oluşturmada kullanılmıştı) | çakışma YOK — kapsam uçtur |
| İlk istek 400 aldı, aynı anahtarla düzeltilmiş gövde | normal oluşturma (saklanan bir şey yoktu) |
| Platform kapalıyken geri çekme | 503; sipariş `pending_approval`, imza ve bağlantı yerinde |
| Temsilcide `platform.workflow.tasks.cancel` yok | 403 `pre_order_withdraw_forbidden`; sipariş değişmez |
| Onaycı tam o anda onayladı (görev kapandı) | 409 `pre_order_already_decided`; sipariş onayın sonucuna gider |
| Yönetici geri çekmeye çalışır | 403 `pre_order_not_owner` |
| `draft` sipariş geri çekilir | 409 `pre_order_invalid_transition` |
| Platform iptal olayı CRM kaydından ÖNCE gelir | sipariş bir kez `draft`, `withdrawn` olayı bir kez, "değişiklik istendi" postası yok; komut 200 döner ve denetim kaydı bırakır |
| Onay görevi yükseltilmiş (`Escalated`) | 409 `pre_order_withdraw_not_possible`; Platform iptali çağrılmaz; sipariş değişmez |
| Başka bir kullanıcı Gateway'den görevi `COMMERCIAL_PRE_ORDER_WITHDRAWN` sebebiyle iptal eder | geri çekme sayılmaz; bugünkü `request-changes` dalı |
| İlişki deposu okunamıyor (depo seçici) | 503 `pre_order_context_unavailable`; tür listesine düşülmez |

## 14. Authorization Convention

Hiçbir izin anahtarı eklenmez, kaldırılmaz, değişmez (K-FC-11: "yeni anahtar yok").

| Uç | Kapı | Kaynak |
|---|---|---|
| `GET api/commercial/pre-orders/pickers/pharmacies` | `[HasPermission("commercial.pre-orders.create")]` | yeni; `context` / `preview` ile aynı (`PreOrderControllers.cs:37-44`) |
| `GET api/commercial/pre-orders/pickers/depots` | `[HasPermission("commercial.pre-orders.create")]` | yeni |
| `GET api/commercial/pre-orders/{id}/pharmacy-history` | `[HasPermission("commercial.pre-orders.read")]` + `Sees` (değişen: `All ∨ IsApprover` şartı kalkar) | `PreOrderControllers.cs:124-126`, `PreOrderQueryHandlers.cs:197` |
| `POST api/commercial/pre-orders`, `POST …/{id}/copy` | `[HasPermission("commercial.pre-orders.create")]` (aynen) | `PreOrderControllers.cs:32-35`, `:96-99` |
| `POST api/commercial/pre-orders/{id}/withdraw` | `[HasPermission("commercial.pre-orders.submit")]` + sahiplik (403) | yeni |
| Platform görev iptali | `platform.workflow.tasks.cancel` — çağıranın kendi izni; CRM bunu ölçmez, Platform'un 403'ünü çevirir. **Risk (F-1):** bu izin genel uçta kiracıdaki her yükseltilmemiş açık görevi iptal ettirir; temsilciye hibe K-PO-6 kararına bağlı | `WorkflowDefinitionsController.cs:278-280` |

Aktör türü: kullanıcı (HTTP). Arka plan işi eklenmez; `ApplyOutcomeAsync` yolu bugünkü olay / uzlaştırma bağlamında
çalışır.

## 15. Gateway / API Routing Decision

Karar: Gateway değişikliği **gereksiz**. `/api/commercial/pre-orders/{everything}` rotası GET, PUT, POST, OPTIONS'ı CRM
5061'e iletir (`ocelot.json:3848-3862`); `pickers/*` ve `{id}/withdraw` bu kapsamdadır. Ocelot istek başlıklarını
olduğu gibi iletir; `Idempotency-Key` için ayar gerekmez (başlığın kapıya ulaşması ve `Idempotency-Replayed` yanıt başlığı AC-42'deki
controller testinde ölçülür).
`ocelot.json` değişmez.

## 16. Acceptance Criteria

**DL-1 — seçiciler**
- [ ] AC-1 (zorunlu) — Eczane seçicisi, ataması olan temsilciye yalnız atamasının kapsadığı `pharmacy` kurumlarını döndürür; kapsamdaki `hospital` ve kapsam dışındaki `pharmacy` dönmez; `territoryStatus = assigned` (S-1, S-2).
- [ ] AC-2 (zorunlu) — Ataması olmayan temsilciye kiracının bütün `pharmacy` kurumları + `territoryStatus = unassigned` (K-PO-2) (S-3).
- [ ] AC-3 (zorunlu) — Seçicinin döndürdüğü her eczane ve depo `POST api/commercial/pre-orders` doğrulamasından geçer; seçicinin kural kümesi oluşturma kuralının alt kümesidir (aynı tür sabitleri; silinmiş kurum yok) (S-4).
- [ ] AC-4 (zorunlu) — Depo seçicisi: eczanenin etkin `served-by` bağı olan iki deposu varken yalnız ikisi + `source = linked`; bağ `ended`, `ValidTo` geçmiş, yön ters, hedef `hospital` olan dört satır ayrı ayrı bağ sayılmaz; hiç bağ yoksa kiracının bütün `distributor` / `wholesaler` kurumları + `source = type` (S-5, S-6, S-7).
- [ ] AC-5 (zorunlu) — `GET api/crm/visit-plan/my-accounts` yanıtı değişmez (ortak yardımcıya alınan kapsam kodu sonrası mevcut `GetMyAccountsQuery` testleri yeşil) (S-8).
- [ ] AC-6 (zorunlu) — Kiracı: B kiracısının eczanesi, deposu ve ilişkisi A kiracısının seçicilerinde görünmez; A'nın seçicisine B'nin `pharmacyAccountId`'si 400 `pre_order_pharmacy_invalid` (S-9).
- [ ] AC-7 (zorunlu) — `pageSize` 0 ve 101, `page` 0 → 400 `pre_order_picker_query_invalid` (üç ayrı test); `pageSize` 100 → 200 (S-10).
- [ ] AC-8 (zorunlu) — Bölge deposu hata verince eczane seçicisi 503 `pre_order_context_unavailable`; tüm-kiracı listesine düşmez (S-11).
- [ ] AC-9 (zorunlu) — Yetki: `commercial.pre-orders.create` olmayan kullanıcıya iki seçici 403 (durum kodu); uçlarda öznitelik var (S-12).

**DL-2 — eczane geçmişi**
- [ ] AC-10 (zorunlu) — Temsilci kendi bekleyen siparişinin geçmişini açınca 200 (bugün 404); ekip lideri ekibindeki temsilcinin siparişinde 200; ekipte olmayan temsilci 404 (S-13, S-14).
- [ ] AC-11 (zorunlu) — Satır süzgeci: eczanenin üç gönderilmiş siparişi (çağıranın, ekibinden birinin, başka ekipten birinin) varken temsilci ilk ikisini görür; üçüncüsü satırlarda da aylık özette de YOK. Aynı istekte onaycı üçünü de görür (farklı-çift) (S-15).
- [ ] AC-12 (zorunlu) — Süzgeç 200 tavanından önce uygulanır: eczanede başka ekipten 200 + çağıranın 1 gönderilmiş siparişi varken çağıranın satırı döner (S-16).
- [ ] AC-13 (zorunlu) — `read-all` sahibi ve onaycı için satırlar bugünküyle aynı (mevcut `H1` ve `V3` satır iddiaları yeşil) (S-17).
- [ ] AC-14 (zorunlu) — Kiracı: B kiracısının siparişinin geçmişi A'daki `read-all` sahibine 404 (S-18).

**DL-3 — tekrar anahtarı**
- [ ] AC-15 (zorunlu) — Aynı anahtar + aynı gövde ikinci `POST /` → 201, ilk siparişin kimliği ve numarası, `Idempotency-Replayed: true`; depoda tek sipariş, sıra sayacı bir kez arttı, merkezi denetim kaydı bir tane (S-19, S-20).
- [ ] AC-16 (zorunlu) — Aynı anahtar + farklı gövde (tek satır miktarı farklı) → 422 `pre_order_idempotency_key_reused`; ikinci sipariş yok, sayaç artmadı (S-21).
- [ ] AC-17 (zorunlu) — Yeniden oynatma siparişin BUGÜNKÜ halini döndürür: ilk istekten sonra `PUT` ile not değiştirilmişse ikinci `POST /` yeni notu taşır (S-22).
- [ ] AC-18 (zorunlu) — Kopyalama: aynı anahtar + aynı kaynak → ilk kopya; aynı anahtar + başka kaynak → 422; oluşturmada kullanılmış anahtar kopyalamada çakışmaz (üç ayrı test) (S-23).
- [ ] AC-19 (zorunlu) — Kapsam kullanıcıdır: aynı anahtarı iki temsilci kullanınca iki sipariş açılır (S-24).
- [ ] AC-20 (zorunlu) — Kiracı: aynı kullanıcı kimliği ve anahtar iki kiracıda iki sipariş açar; A'daki yeniden oynatma B'nin siparişini döndürmez (S-25).
- [ ] AC-21 (zorunlu) — Başlıksız istek bugünküyle bit bit aynı (alt belge `null`, yanıt başlığı yok); biçim bozuk anahtar (boş, 129 karakter, boşluk içeren) 400 `pre_order_idempotency_key_invalid` ve sayaç artmaz (dört ayrı test) (S-26).
- [ ] AC-22 (zorunlu) — Eşzamanlı ikiz: iki istek aynı anahtarla aynı anda → biri 201, öteki 409 `pre_order_idempotency_in_progress` ya da (sıra ikinciyi yeniden oynatmaya düşürdüyse) 201 aynı kimlik; depoda tek sipariş, denetim kaydı tek (gerçek Mongo; tekil indeks testte de kurulur) (S-27).
- [ ] AC-23 (zorunlu) — İlk istek 400 (bilinmeyen SKU) aldıysa aynı anahtarla düzeltilmiş gövde 201 yeni sipariş (S-28).

**DL-4 — geri çekme**
- [ ] AC-24 (zorunlu) — Sahibi bekleyen siparişi geri çeker: 200, durum `draft`, olay `withdrawn` (yük `channel = rep`), imza silindi ve `signature-cleared` olayı yazıldı, Platform `CancelTaskAsync` bir kez doğru görevle ve `COMMERCIAL_PRE_ORDER_WITHDRAWN` sebebiyle çağrıldı, e-posta bağlantısı durumu `superseded` (S-29, S-30).
- [ ] AC-25 (zorunlu) — Onaycı, ekip lideri ve `read-all` sahibi geri çekemez: 403 `pre_order_not_owner`; Platform çağrılmaz (üç ayrı test) (S-31).
- [ ] AC-26 (zorunlu) — `draft`, `approved`, `rejected` siparişte 409 `pre_order_invalid_transition`; eski sürümle 409 `pre_order_stale_version` (S-32).
- [ ] AC-27 (zorunlu) — Platform `Forbidden` → 403 `pre_order_withdraw_forbidden`; `Unavailable` → 503; görev kapalı → 409 `pre_order_already_decided`; `Rejected` → 409 `pre_order_withdraw_not_possible`; dördünde de sipariş, imza ve bağlantı DEĞİŞMEDİ (S-33, S-34).
- [ ] AC-28 (zorunlu) — Sonuç eşlemesi: `ApplyOutcomeAsync(cancelled, reason = COMMERCIAL_PRE_ORDER_WITHDRAWN)` (işlemi yapan = `Rep.UserId`) bekleyen siparişi `withdrawn` ile `draft`'a alır ve `ChangesRequestedAsync` ÇAĞRILMAZ; aynı çağrı CRM geri çekmesinden sonra gelirse hiçbir şey yazmaz; sebebi başka olan `cancelled` ve işlemi yapanı başka kullanıcı olan aynı sebepli `cancelled` bugünkü gibi `request-changes` (dört ayrı test) (S-35, S-36, S-50).
- [ ] AC-29 (zorunlu) — Kiracı: B'nin siparişine A'dan geri çekme 404; Platform çağrılmaz (S-37).
- [ ] AC-30 (zorunlu) — Onaycısı çözülemeden bekleyen sipariş (`WorkflowInstanceId` yok) Platform çağrılmadan geri çekilir (S-38).
- [ ] AC-31 (zorunlu) — Durum makinesi: tek yeni geçiş `(pending_approval, withdraw) → draft`; öteki her `(durum, withdraw)` çifti hiçbir şey değiştirmez (`PreOrderStateMachineTests.T1` tablosuna eklenir); `can.withdraw` yalnız sahibine ve `pending_approval`'da `true` (S-39).
- [ ] AC-32 (zorunlu) — Merkezi denetim: başarılı geri çekme `LifecycleTransition` (`CrmCentralAudit.Lifecycle`, `CrmCentralAudit.cs:33`) / `PreOrder` / sipariş kimliğiyle bir kayıt; başarısız (403, 409, 503) kayıt bırakmaz (S-40).

**DL-5 ve ortak**
- [ ] AC-33 (zorunlu) — Web: `EVENTS.withdrawn` var; `Ev_withdrawn` 8 resx dosyasında dolu ve İngilizceyle aynı bırakılmamış (en hariç); `PreOrdersIndex.cs` anahtar listesinde; `frontend/Diten.Web/**` farkı yalnız bu satırlar (S-41).
- [ ] AC-34 (zorunlu) — Sözleşme: §4.5 kapalı tablosu dışında DTO alanı, durum değeri, olay türü ve hata kodu değişmez (DTO alan kümesi ve sabit kümeleri testle sabitlenir) (S-42).

**İnceleme turu 1 ekleri (CT-APR-02, 2026-12-09)**
- [ ] AC-35 (zorunlu) — Açık görev `Escalated` → 409 `pre_order_withdraw_not_possible`, `CancelTaskAsync` çağrılmaz, sipariş / imza / bağlantı değişmez (S-43).
- [ ] AC-36 (zorunlu) — Platform olayı geri çekmeyi komuttan önce uyguladı (`ApplyWithdrawalAsync` `false`): komut 200 + `draft` döner ve merkezi denetim kaydı bir tane — imzasız ve imzalı siparişte ayrı test (imzalıda son olay `signature-cleared`, G-1); sipariş başka sebeple `draft` olduysa (değişiklik istendi) 409 `pre_order_already_decided` (iki ayrı test); önceki gönderimde geri çekilmiş, yeniden gönderilmiş ve sonra değişiklik istenmiş siparişte (olaylarda yalnız ESKİ `submissionNo`'ya ait `withdrawn` var) 409 `pre_order_already_decided` (üçüncü test) (S-44, S-53).
- [ ] AC-37 (zorunlu) — Onaycısı geç çözülen sipariş: geri çekme 6'yı geçtikten sonra `RequestAsync` turu kayda düşer → döngü yeni görevi de iptal eder; sonunda açık görev kalmaz (`CancelTaskAsync` iki kez, iki ayrı görevle) (S-45).
- [ ] AC-38 (zorunlu) — Kopyalama eşzamanlı ikizi: aynı anahtar + aynı kaynakla iki kopyalama → depoda tek kopya ve kaybeden 409 ya da 201 aynı kimlik; anahtarsız ikinci kopya kalmaz (gerçek Mongo) (S-46).
- [ ] AC-39 (zorunlu) — Süzülen ekip lideri, başka ekipten temsilcinin onaycısı olduğu siparişini geçmişte görür; onaycısı olmadığı aynı ekipteki siparişi görmez (K-PO-7) (S-47).
- [ ] AC-40 (zorunlu) — İndeksler kurulduktan sonra aynı kullanıcı için iki anahtarsız sipariş eklenir (gerçek Mongo; partial filtre) (S-27).
- [ ] AC-41 (zorunlu) — İlişki deposu hata verince depo seçicisi 503 `pre_order_context_unavailable`; `source = type` listesine düşülmez (S-48).
- [ ] AC-42 (zorunlu) — Controller: yeniden oynatma sonucu 201 + `Idempotency-Replayed: true`; yeni sipariş 201 ve başlık yok; bozuk anahtar 400 ve `IMediator.Send` çağrılmaz; yeniden oynatmada komut gönderilmez (controller testi, sahte `IMediator`) (S-19, S-20, S-26).
- [ ] AC-43 (zorunlu) — Parmak izi: null alan içeren ve içermeyen eşdeğer gövde aynı izi üretir; `v0:` önekli saklanmış iz karşılaştırılmadan yeniden oynatma sayılır (S-49).
- [ ] AC-44 (zorunlu) — Yarım kalan geri çekmenin tekrarı (G-5): Platform iptali `Ok` döndükten sonra CRM yazımı düşmüş sipariş (durum hâlâ `pending_approval`, açık görev yok, son görev `Cancelled` / `ActionedBy` = sahip / `ActionReasonCode` = `WithdrawnReason`) aynı istekle tekrar geri çekilince Platform iptali yeniden çağrılmaz ve 200 + `draft` döner; son görev başkasının iptali ya da kararıysa 409 `pre_order_already_decided` (iki ayrı test) (S-51).
- [ ] AC-45 (zorunlu) — Mongo gidiş-dönüş (G-2): `Idempotency`'li sipariş kaydedilip okununca alanlar aynen gelir ve ham belgede `Idempotency.UserId` string (`D` biçimi) saklanır; anahtarla arama bu biçimle eşleşir ve tekil indeks iki aynı anahtarlı eklemeden ikincisini reddeder (`PreOrderStructureAndMongoTests` kalıbı). Ek olarak mongod gerektirmeyen bir test: kayıtlı sınıf eşlemesiyle `ToBsonDocument()` çıktısında `Idempotency.UserId` string (`D` biçimi) (S-52).

## 17. Test Expectations

### 17.1 Sabotaj → onu yakalayan test

Yeni test dosyaları (hepsi `services/Diten.CrmService/tests/Diten.CrmService.Application.Tests/Commercial/PreOrders/`):
`PreOrderFu01PickerTests.cs`, `PreOrderFu01HistoryTests.cs`, `PreOrderFu01IdempotencyTests.cs` (gerçek Mongo parçası
dahil), `PreOrderFu01WithdrawTests.cs`; Web için `frontend/Diten.Web.Tests` altında mevcut ön sipariş l10n testi
genişletilir.

| # | Sabotaj | Yakalayan |
|---|---|---|
| S-1 | eczane seçicisinde kapsam kümesi verilmez | AC-1 (kapsam dışı eczane döner) |
| S-2 | tür süzgeci düşer | AC-1 (hastane döner) |
| S-3 | atamasız temsilciye boş liste | AC-2 |
| S-4 | seçici `IsDeleted` süzgecini atlar | AC-3 |
| S-5 | `Status` denetlenmez | AC-4 (`ended` bağ sayılır) |
| S-6 | geçerlilik tarihi denetlenmez | AC-4 |
| S-7 | yön denetlenmez (hedef = eczane satırı da alınır) | AC-4 |
| S-8 | ortak yardımcıya alınırken `my-accounts` K-5 dalı bozulur | AC-5 |
| S-9 | ilişki sorgusunda `TenantId` düşer | AC-6 |
| S-10 | `pageSize` kırpılır | AC-7 |
| S-11 | kapsam hatası yutulup tüm kiracı döner | AC-8 |
| S-12 | `[HasPermission]` silinir | AC-9 |
| S-13 | `:197` kapısı yerinde kalır | AC-10 |
| S-14 | kapı tamamen kalkar (görmeyen de 200) | AC-10 (yabancı 404 değil) |
| S-15 | temsilciye süzgeçsiz satırlar | AC-11 |
| S-16 | süzgeç tavandan sonra uygulanır | AC-12 |
| S-17 | onaycıya da süzgeç uygulanır | AC-13 |
| S-18 | geçmiş sorgusunda kiracı düşer | AC-14 |
| S-19 | yeniden oynatma komutu yeniden çalıştırır | AC-15 (iki sipariş / iki denetim kaydı), AC-42 |
| S-20 | yeniden oynatma 200 döner / başlık yazılmaz | AC-42 (controller), AC-15 |
| S-21 | parmak izi karşılaştırılmaz | AC-16 |
| S-22 | ilk yanıtın kopyası saklanıp döndürülür | AC-17 |
| S-23 | kapsamda uç yok | AC-18 |
| S-24 | kapsamda kullanıcı yok | AC-19 |
| S-25 | aramada kiracı yok | AC-20 |
| S-26 | anahtar biçimi denetlenmez | AC-21, AC-42 |
| S-27 | tekil indeks kurulmaz / partial filtre unutulur (anahtarsız ikinci sipariş çarpar) | AC-22 (indeks yok), AC-40 (partial filtre yok) |
| S-28 | başarısız istekte anahtar saklanır | AC-23 |
| S-29 | geri çekme imzayı silmez | AC-24 |
| S-30 | bağlantı geçersizleştirilmez | AC-24 |
| S-31 | sahiplik yerine `IsManagerOf` kabul edilir | AC-25 |
| S-32 | durum denetimi düşer | AC-26 |
| S-33 | Platform reddinde sipariş yine `draft` olur | AC-27 |
| S-34 | `Forbidden` 503'e eşlenir | AC-27 |
| S-35 | `ApplyOutcomeAsync` sebep kodunu yok sayar | AC-28 (posta gider) |
| S-36 | ikinci uygulama olay yazar | AC-28 |
| S-37 | geri çekmede kiracı denetimi düşer | AC-29 |
| S-38 | `WorkflowInstanceId` yokken Platform çağrılır / 409 | AC-30 |
| S-39 | `(approved, withdraw)` geçişi eklenir | AC-31 |
| S-40 | komut `ICentralAuditDeclaration` taşımaz | AC-32 |
| S-41 | bir dilde `Ev_withdrawn` eksik | AC-33 |
| S-42 | DTO'ya plan dışı alan eklenir | AC-34 |
| S-43 | yükseltilmiş görevde de iptal çağrılır / 409 `already_decided`'e eşlenir | AC-35 |
| S-44 | `ApplyWithdrawalAsync` `false` başarısız zarfa düşer | AC-36 (200 ve denetim kaydı beklenir) |
| S-45 | taze kopyadaki yeni `WorkflowInstanceId` yok sayılır | AC-37 (açık görev kalır) |
| S-46 | damga iç eklemede değil ikinci `SaveAsync`'te yazılır | AC-38 (anahtarsız ikinci kopya) |
| S-47 | süzgeçten `OrApproverUserId` düşer | AC-39 |
| S-48 | ilişki hatası yutulup `source = type` döner | AC-41 |
| S-49 | null alanlar parmak izine yazılır / önek karşılaştırması yok | AC-43 |
| S-50 | `ActionedBy` denetlenmez (başkasının iptali geri çekme sayılır) | AC-28 (dördüncü test) |
| S-51 | Açık görev yokken yarım kalmış geri çekmeyi aramamak (doğrudan `already_decided`) ya da `ActionedBy` / sebep kodunu denetlemeden 7'ye geçmek | AC-44 (iki test: sahibin yarım iptali 200, başkasının iptali 409) |
| S-52 | `PreOrderIdempotency` eşlemesini yazmamak (`UserId` ikili Guid saklanır) | AC-45 (ham belgede string beklenir; arama eşleşmez → kırmızı; mongod'suz `ToBsonDocument` testi de kırmızı) |
| S-53 | 7a'da `submissionNo` koşulunu atlamak (herhangi bir `withdrawn` olayı 200 sayılır) | AC-36 (üçüncü test 409 bekler) |

### 17.2 Değişen mevcut testler ve diğer testler

- **Mevcut iddialar bilerek değişir.** Eczane geçmişi (K-FC-9): `PreOrderApprovalTests.V3_the_pharmacy_history_is_for_the_order_s_approver_or_read_all_and_counts_only_submitted_orders`
  (`PreOrderApprovalTests.cs:211-223`) — `forRep` 404 → 200 ve satırları süzülmüş; test adı yeni kurala göre değişir.
  `W6FixdHistoryAndApproverTests.H3_the_history_is_still_only_for_the_approver_or_read_all` (`W6FixdHistoryAndApproverTests.cs:87-94`)
  — `Rep` 404 → 200; `Stranger` 404 aynen; `Ops` 6 ay aynen; test adı değişir.
  Geri çekme (K-FC-11; inceleme F-6):
  - `PreOrderStateMachineTests.T2` (`PreOrderStateMachineTests.cs:70`) — "taslağa tek yol `RequestChanges`" iddiası
    `(pending_approval, request-changes)` + `(pending_approval, withdraw)` olur.
  - `PreOrderStructureAndMongoTests.S1` (`PreOrderStructureAndMongoTests.cs:44`) — uç sayısı 20 → 23 (iki seçici + geri
    çekme); her yeni eylemin tek §14 anahtarı taşıması aynı testle ölçülür.
  - `PreOrdersWebTests` (`frontend/Diten.Web.Tests`, `PreOrdersWebTests.cs:571`) — olay türü sayısı 18 → 19.
  - `PreOrderStateMachine.cs:7` "the only way back" yorumu güncellenir (kod yorumu; test değil).
  Bunların dışında mevcut test iddiası değişmez; uygulayıcı başka kırılan iddia bulursa durur ve CT'ye bildirir.
- `PreOrderStateMachineTests` (`:20-60`): `Actions` dizisine ve `Allowed` tablosuna `withdraw` eklenir (AC-31).
- Mevcut testler yeşil kalır: `PreOrderFlowTests`, `PreOrderApprovalTests` (V3 dışında), `W6FixeCancellationAndHistoryTests`,
  `PreOrderStructureAndMongoTests` (S1 sayısı dışında), `PreOrderRetryMongoTests`, `GetMyAccountsQuery` testleri, `CrmCentralAuditF8bTests`.
- Saat her testte `TimeProvider` ile sabitlenir; Mongo parçaları bugünkü test sunucusunda.
- **Gerçek Mongo kanıtı (inceleme tur 3 F-23).** Mongo testleri `CRM_TEST_MONGO_URI` yoksa ya da 27017'yi gösteriyorsa
  sessizce geçer (`PreOrderStructureAndMongoTests.cs:125-126`) ve main'de bu değişkeni ayarlayan CI ya da betik yok. Bu
  yüzden CT-E2 kanıtı şunu içerir: AC-22, AC-38, AC-40 ve AC-45 değişken AYARLI ve 27017 DIŞI bir portta koşulmuş
  (komut ve çıktı); S-27, S-46 ve S-52 sabotaj kanıtı da o koşuda kırmızı. S-52'nin mongod'suz `ToBsonDocument` testi
  (AC-45) ayrıca her koşuda çalışır.
- Build 0 hata; mimari testler (`AuditTrailStandardTests`) yeşil, CRM `Debt` ve `Exceptions` değişmez (§21).

## 18. Ready-for-dev Checklist

- [x] Golden Reference: ekran yok (`golden_reference: none`); backend düzeni mevcut klasörlerde (§10).
- [x] Frontmatter zorunlu alanları dolu; `status: ready-for-dev`, `runtime_code_allowed: true` (sahip kararı 2026-12-12), `decision_ids`.
- [x] Layout & Shell Contract: görünüm değişmez; DL-5 yalnız sözlük + resx (AC-33).
- [x] Validation Rules, Failure Path, Authorization, Gateway kararı yazılı.
- [x] Audited Events tablosu yeni ve dokunulan yazma komutlarını içerir (§21).
- [x] Sayfa yardım metni (UXH-001): yeni sayfa yok → gerekmez.
- [x] **K-PO-1 — KARAR (sahip, 2026-12-11; CT önerisi kabul):** "eczanenin bağlı distribütörü" = eczaneden (kaynak) depoya (hedef) etkin `served-by` ilişkisi mi? Öneri: evet. §4.1, AC-4.
- [x] **K-PO-2 — KARAR (sahip, 2026-12-11; CT önerisi kabul):** ataması olmayan temsilciye bütün eczaneler + `unassigned` (my-accounts K-5 deseni) ve seçici dışı eczane oluşturmada bugünkü gibi kabul mü? Öneri: ikisine de evet. §4.1, §2, AC-2.
- [x] **K-PO-3 — KARAR (sahip, 2026-12-11; CT önerisi kabul):** (a) ürün seçicisi için CRM ucu yazılmaz, mobil MDM `stockable-items`'ı kullanır; (b) geri çekmede onaycıya posta ya da bildirim gitmez (görev Work Center'dan düşer, bağlantı `superseded`). Öneri: ikisine de evet. §1, §4.4.
- [x] **K-PO-4 — KARAR (sahip, 2026-12-11; CT önerisi kabul):** tekrar anahtarı K-FC-10'daki gibi sipariş kaydında, partial filtreli tekil indeksle (ön sipariş indekslerindeki "partial filtre yok" notunun tek istisnası). Öneri: evet. §4.3.
- [x] **K-PO-5 — KARAR (sahip, 2026-12-11; CT önerisi kabul):** yeniden oynatma 201 + bugünkü hal, denetim kaydı yazmadan (komut öncesi okuma); eşzamanlı ikizin kaybedeni 409 `pre_order_idempotency_in_progress` (K-FC-10'un "ilk sonuç" ifadesinden bilinçli sapma: kapı bir kez daha arar, görünmezse istemci aynı anahtarla dener — sapma ve kapının ikinci araması karar kaydında K-PO-5 notu, 2026-12-12). Öneri: evet. §4.3, AC-15, AC-22.
- [x] **K-PO-6 — KARAR (sahip, CT oturumunda 2026-12-09; F-1 ENGEL kapandı):** (b) + (c). (b) Platform genel iptal ucuna "yalnız örneği başlatan (`StartedByUserId`) iptal eder" kuralı — ayrı paket **MOD-0023-FU06** (Platform bizim ekibin; `verify_module_id --check-id MOD-0023-FU06` çıkış 0). (c) CRM'de geri çekme eşlemesi yalnız iptal eden = `Rep.UserId` iken — FU01'de (§4.4). Temsilci rolüne `platform.workflow.tasks.cancel` FU06 canlıya çıkana kadar VERİLMEZ; FU01 kodu main'e girebilir, o süre geri çekme 403 `pre_order_withdraw_forbidden` döner, sipariş bozulmaz.
- [x] **K-PO-7 — KARAR (sahip, 2026-12-11; CT önerisi kabul; F-12):** K-FC-9 "kendisi + ekibi" geçmişte sipariş listesinin süzgeciyle uygulanır; yani çağıranın onaycısı olduğu (başka ekipten) siparişler de satırlarda görünür. Öneri: evet — geçmiş, listede görüneni saklamasın, görünmeyeni göstermesin. §4.2, AC-39.
- [ ] CT-APR-02 bağımsız inceleme — tur 1 KOŞULLU (2026-12-09; `docs/records/reviews/MOD-0168-FU01/2026-12-09-bf3f3028.md`; F-1…F-16 işlendi, F-1 K-PO-6 kararıyla kapandı). Tur 2 / 2b KOŞULLU (2026-12-09; `docs/records/reviews/MOD-0168-FU01/2026-12-09-4198d6c9.md`; G-1…G-7 ve H-1 işlendi, §19). Tur 3 UYGUN (2026-12-12; `docs/records/reviews/MOD-0168-FU01/2026-12-12-1d144325.md`; taslak sürüm 1d144325'e bağlı; düşük bulgular F-17…F-23 bu sürümde işlendi, §19).
- [x] `status: ready-for-dev` + `runtime_code_allowed: true` sahip kararı (Beste, 2026-12-12; karar kaydı).
- [ ] CT-APR-02 tur 4 — bu künyeli sürüm için yalnız tur 3'ten bu yana farkı ölçen kısa inceleme (tur 3 SHA'ya bağlı olduğu ve künye değişimi muaf olmadığı için gerekir — F-17).
- [ ] CT-APR-01 onay satırı tur 4'ün ölçtüğü AYNI SHA'ya. Kod bundan sonra başlar.

**Dış bağımlılıklar (FU01 kodu değil):**

| Bağımlılık | Sahip | Ne zaman |
|---|---|---|
| Temsilci rolüne `platform.workflow.tasks.cancel` (K-FC-11) | K-PO-6 (karar: FU06 sonrası); ardından ayrı W6-CFG işi: `scripts/rbac/w6_cfg_role_matrix.json` + `scripts/tests/test_w6_cfg_scripts.py:84`, `:128` + canlı hibe betiği + `ROL-VE-TEST-KULLANICISI.md` satırı (F-7) | MOD-0023-FU06 canlıya çıktıktan SONRA; o güne kadar uç 403 döner, sipariş bozulmaz. Yerel E4: geri çekme `Admin` rolündeki test temsilcisiyle ölçülür |
| Platform "genel uçtan yalnız başlatan iptal eder" kuralı (K-PO-6 b) | MOD-0023-FU06 — Platform ekibi (biz); ayrı paket, FU01'den bağımsız birleşir | hibeden önce. Onaycısı geç çözülen siparişte de örneği sahip başlatır: uzlaştırmadaki başlatma yalnız sahip okurken çalışır (`PreOrderApprovalService.cs:309`, `visibility.IsOwner`), bu yüzden başlatan kuralı geri çekmeyi engellemez (G-6) |
| Kiracıda `served-by` değerinin yayımı ve eczane → depo ilişkilerinin girilmesi | veri sahibi (MOD-0048 / MOD-0150) | yokken depo seçicisi `source = type` döner (bugünkü davranışın eşdeğeri) |
| Temsilci rolünde `mdm.product-master.read` | kiracı yöneticisi | bugün de gerekli (oluşturma / önizleme) |
| Birleşme sırası (K-FC-16) | Beste | MOD-0155-FU08 ve MOD-0162-FU06'dan sonra. FU01 defterin `## Bilinen borç` listesine ve `AuditTrailStandardTests.cs:65`'e DOKUNMAZ (yeni komut yol b'de); çakışma yalnız `Diten.CrmService.md:38` notundaki sayıda olabilir |
| G8 (CRM 403 gövdesi) | MOD-0149-FU01 | bağımsız: FU01 testleri 403'ü durum koduyla okur |

## 19. Implementation Notes / Decisions

- **Kilitli sahip kararları (Beste, 2026-12-07; `docs/records/decisions/2026-12/crm-mobile-faz-c-owner-decisions-01.md`):**

  | Kimlik | Karar (özet) | Pakette |
  |---|---|---|
  | K-FC-1 | üç paket; FU01 kapsamı dört madde | §0, §2 |
  | K-FC-8 | eczane: temsilcinin bölge kurumları (`scope=mine`); depo: bağlı distribütörler, yoksa tür; ürün: aktif SKU, süzme yok | §3.1, §4.1, AC-1…AC-9 |
  | K-FC-9 | geçmiş satırları `read-all` ve onaycı dışında `Sees` ile (kendisi + ekibi) | §3.2, §4.2, AC-10…AC-14 |
  | K-FC-10 | `Idempotency-Key` isteğe bağlı; kiracı + kullanıcı + uç; sipariş kaydında tekil indeks; aynı gövde → ilk sonuç, farklı → 422 | §3.3, §4.3, AC-15…AC-23 |
  | K-FC-11 | yalnız sahibi, `submit` izniyle; Platform `tasks.cancel` hibesi RBAC; bağlantı geçersiz; imza silinir; denetimli yeni komut | §3.4, §4.4, AC-24…AC-32 |
  | K-FC-16 | birleşme FU08 ve FU06'dan sonra | §18 |
  | K-FC-17 | ad yeniden kullanılır, eski etiket notu | başlık notu |

- **Kararın doldurduğu boşluklar (K-PO-1…5 ile karara bağlandı, 2026-12-11):**
  - K-FC-8 "bağlı distribütör" için veri modelinde tek aday `AccountRelationship` (`served-by`, yönlü "hizmet alır").
    Başka bir eczane → depo alanı yok (`Account`'ta, `PreOrderParty`'de yok — `PreOrderCommandHandlers.cs:74-80`).
  - K-FC-9 "kendisi + ekibi" ifadesi, sipariş listesinin süzgeci olarak uygulanır (onaycısı olduğu siparişler de listede
    görünür; geçmiş listede görünmeyeni göstermesin, listede görüneni saklamasın — mobil cevap §C "sipariş listesindeki
    görünürlük kuralıyla aynı").
  - K-FC-10 "ilk sonuç": saklanan bir yanıt kopyası değil, ilk siparişin bugünkü hali (yanıt saklamak imza / belge
    alanlarını eskitir). Yeniden oynatma denetim kaydı yazmaz; ortak iletici başarılı her komutu yazdığı için yeniden
    oynatma komuttan ÖNCE bir okumayla yapılır (`CentralAuditBehavior.cs:3-13`).
  - K-FC-11 "imza değişiklik iste ile aynı biçimde silinir": `ApplyDecisionAsync`'in imza dalı (`:211-217`) aynen.
    Geri çekme bir onay kararı değildir; `Approval` alanlarına yazılmaz (§4.4 8).
- **Neden mevcut `WorkflowApprovalCore.WithdrawAsync` doğrudan kullanılmıyor.** O çekirdek `IWorkflowApprovable` kayıtlar
  (bilgi içeriği, düzenleyici metin) için yazıldı ve durumu kendi uygulayıcısı üzerinden `ClaimReviewOutcomes.Cancelled`
  ile değiştirir; ön sipariş `IWorkflowApprovable` değildir ve tek durum kaynağı `PreOrderStateMachine`'dir (ana paket
  §10). Desen (görevleri oku → açık görev → `CancelTaskAsync` → sonucu eşle) aynen alınır, kod ortaklaştırılmaz.
- **K-PO-1 dayanağı.** K-W13 W6 notu: ön sipariş depoyu "eczane↔depo kurum ilişkisinden seçer"
  (`execution/domains/commercial-suite/work-packs/ROADMAP-visit-workspace.md:62`).
- **İnceleme turu 1 (2026-12-09) işlenişi:** F-2 → `pre_order_withdraw_not_possible` + AC-35; F-3 → §4.4 7a + AC-36;
  F-4a → döngü Platform adımına döner + AC-37, F-4b → §20 borç; F-5 → damga iç eklemede + AC-38; F-6 → §17.2;
  F-7 → §6 + §18 (W6-CFG ayrı iş); F-8 → `PreOrderIdempotencyGate` + AC-42; F-9 → M-5; F-10 → sebep kodu öneki;
  F-11 → yalnız `cancelled`; F-12 → K-PO-7 + AC-39; F-13 → null yazılmaz + `v1:` öneki + AC-43; F-14 → AC-40;
  F-15 → atıflar; F-16 → AC-41. F-1 → K-PO-6 (sahip kararı).
- **İnceleme turu 2 / 2b (2026-12-09) işlenişi** (`docs/records/reviews/MOD-0168-FU01/2026-12-09-4198d6c9.md`; her bulgu
  kodda yeniden ölçüldü): G-1 → §4.4 7a "olaylarda `withdrawn` var" + AC-36 imzalı test; G-2 → §3.3 sınıf eşlemesi + DL-3
  dosya satırı + AC-45, S-52; G-3 → §4.4 6 aktör `_c.CallerText`; G-4 → §4.4 6 `Rejected` notu + Mobil notu madde 6;
  G-5 → §4.4 6 yarım kalmış geri çekme + AC-44, S-51; G-6 → §18 dış bağımlılık notu düzeltildi (uzlaştırmadaki başlatma
  yalnız sahipte); G-7 → AC-32 `LifecycleTransition`, §4.3 parmak izi tekrarı; H-1 → §18 ve Handoff durum satırları.
- **İnceleme turu 3 (2026-12-12) işlenişi** (`docs/records/reviews/MOD-0168-FU01/2026-12-12-1d144325.md`, UYGUN; inceleyenin
  J-1…J-7'si araç biçimi için F-17…F-23 yazıldı): F-17 → sıra başlık bandı, §18 ve Handoff'ta aynı; künye bu sürümde
  `ready-for-dev`, tur 4 yalnız farkı ölçer, onay satırı o SHA'ya; F-18 → karar kaydına K-PO-5 notu + §18 K-PO-5 parantezi +
  §4.3 5 atfı; F-19 → başlık notu, §19 başlığı ve karar kaydı bölüm başlığı "karara bağlandı"; F-20 → Mobil notu madde 4
  onaycı siparişleri; F-21 → AC-28 S-50, S-20 AC-15, AC-27 "dördünde de", §21 `LifecycleTransition`, `:2437-2438`;
  F-22 → AC-36 üçüncü test + S-53; F-23 → §17.2 gerçek Mongo kanıtı şartı + AC-45 mongod'suz `ToBsonDocument` testi.
- **Neden geçmişte yeni izin yok.** Satır süzgeci liste görünürlüğüyle aynı olduğu için temsilci geçmişte, sipariş
  listesinden zaten göremediği hiçbir şeyi görmez.

## 20. Follow-up Items

- Web ön sipariş ayrıntısına "Onaydan geri çek" düğmesi (`can.withdraw`) — Web tablette de kullanılıyor; ayrı küçük iş,
  mockup sorusu ile (yeni düğme).
- Web eczane geçmişinin temsilciye açılması (vekil kapısı `HasAny(Approve, ReadAll)`) — mobil davranışla hizalama.
- Seçici dışı eczaneye sipariş: ileride "yalnız kapsamdaki eczane" kuralı istenirse oluşturma doğrulaması işi (K-PO-2).
- Tekrar anahtarının diğer yazma uçlarına (submit, signature) genişletilmesi — mobil isterse.
- **Borç (F-4b, bugünden):** geri çekme ya da başka bir yazım `RequestAsync`'ten önce düşerse `RequestAsync` yalnız
  bağlantıyı siler (`PreOrderApprovalService.cs:116-121`), başlattığı Platform örneği açık kalır. Ayrı küçük iş:
  yarışı kaybeden tur kendi örneğini iptal etsin.
- **Borç (F-5, bugünden):** `Copy`'nin ikinci `SaveAsync` sonucu okunmuyor (`PreOrderCommandHandlers.cs:685-695`).
- Platform genel iptal ucunun başlatan kuralı (K-PO-6 b) — MOD-0023-FU06 (Platform ekibi).

## 21. Audited Events (Denetlenen Olaylar)

**Servisin denetim altyapısı bugün var mı?** Evet: `tests/architecture/audit-ledger/Diten.CrmService.md` `## İzler`
tablosunda `crm-merkezi-iletim | b | işaret | ICentralAuditDeclaration` (`:18`). Ön siparişin 12 komutu bu izde
(`:38`). Engel yok.

| Komut | Olay adı | Nesne (tür) | Yol | Önceki/sonraki ya da değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| `WithdrawPreOrderCommand` (YENİ) | LifecycleTransition | PreOrder | b | kimlik (komutun `Id`'si); durum `pending_approval → draft`; imza silindiyse olay satırında içerik kimliği + imzalayan adı (görüntü asla) | — |
| `CreatePreOrderCommand` (mevcut; anahtar parametresi) | Create | PreOrder | b | değişmez; yeniden oynatma komutu çalıştırmaz → kayıt yok (AC-15) | — |
| `CopyPreOrderCommand` (mevcut; anahtar parametresi) | Create | PreOrder | b | değişmez | — |

**Okumalar.** Seçiciler, eczane geçmişi ve yeniden oynatma okumadır; kayıt yazmaz.

**Sonuç eşlemesi.** `ApplyOutcomeAsync` / `ReconcileAsync` yolunun geri çekme dalı bugünkü sonuç uygulamasının
bağlamında çalışır (olay tüketicisi ya da okuma); bugünkü `request-changes` dalı ile aynı denetim durumundadır — FU01
yeni bir sessiz yazım yolu açmaz, var olanı yeniden kullanır. Asıl kullanıcı eylemi (`withdraw` ucu) her zaman
`WithdrawPreOrderCommand` kaydını bırakır.

**K2 sınıfı değil.** Ön sipariş kimlik, rol / izin, kiracı durumu, GxP kaydı ya da KVKK özel nitelikli veri değiştirmez
(emsal K-AUD-2, `CrmCentralAudit.cs:13-18`). Kayda yazılmayanlar: bağlantı belirteci, imza görüntüsü, e-posta adresleri,
tekrar anahtarının değeri (`PreOrderCommands.cs:8-9` kuralı + anahtar).

**Defter ve test etkisi.** `## Bilinen borç` ve `## İstisnalar` değişmez; `AuditTrailStandardTests.cs:65` CRM `Debt` ve
`Exceptions` değişmez. Yalnız `Diten.CrmService.md:38` notundaki sayı 12 → 13 (bilgi notu).

## Mobil notu (mobil ekip — Cihan)

> CRM'den mobil ekibe; FU01 main'e girdiğinde ve canlıya çıktığında geçerli olur. O güne kadar `MOBILE-NOTE-W6-pre-order.md`
> geçerlidir.

1. **Eczane seçici (A05-2.3).** `GET api/commercial/pre-orders/pickers/pharmacies?search=&page=1&pageSize=25`. Temsilcinin
   bölgesindeki eczaneler gelir. `territoryStatus = "unassigned"` ise temsilcinin bölge ataması yoktur ve kiracının bütün
   eczaneleri gelir — ekranda "bölge atanmamış" uyarısı gösterin. `pageSize` 1–100; aralık dışı
   `400 pre_order_picker_query_invalid`.
2. **Depo seçici.** `GET api/commercial/pre-orders/pickers/depots?pharmacyAccountId={eczane}&search=&page=1&pageSize=25`.
   `source = "linked"`: eczanenin bağlı depoları; `source = "type"`: bağ tanımlı değil, bütün depolar. Eczane seçilmeden de
   çağrılabilir (`source = "type"`).
3. **Ürün seçici.** Değişmedi: MDM `GET api/product-master/stockable-items?status=Active&page=1&pageSize=25&q=` (Web ile
   aynı, `MOBILE-NOTE-W6-pre-order.md` §15).
4. **Eczane geçmişi (A05-2.3b).** `GET api/commercial/pre-orders/{id}/pharmacy-history` artık temsilcinin kendi
   siparişlerinde açık; satırlarda sizin ve ekibinizin siparişleri ile onaycısı olduğunuz siparişler gelir (sipariş
   listesindeki kural — K-PO-7; ekip liderinde başka ekipten satır görmek normaldir). Gizlediğiniz bölümü açabilirsiniz.
5. **Tekrar anahtarı (W6-1).** Taslak oluştururken (`POST /`) ve kopyalarken (`POST /{id}/copy`) her yeni işlem için bir
   UUID üretip `Idempotency-Key` başlığında gönderin; ağ hatasında AYNI anahtar ve AYNI gövdeyle tekrar edin. Cevap:
   - `201` + `Idempotency-Replayed: true` → sipariş zaten açılmıştı, gelen kayıt odur (ikinci taslak açılmaz);
   - `409 pre_order_idempotency_in_progress` → ilk istek hâlâ işleniyor, birkaç saniye sonra aynı anahtarla tekrar edin
     (kopyalamada da aynı);
   - `422 pre_order_idempotency_key_reused` → anahtarı başka içerikle kullandınız, yeni anahtar üretin;
   - `400 pre_order_idempotency_key_invalid` → 1–128 karakter, harf / rakam / `. _ : -`.
   Kullanıcı gövdeyi değiştirdiyse (satır ekledi) bu YENİ bir işlemdir: yeni anahtar. Nadir eşzamanlı durumda sipariş
   numarasında bir boşluk oluşabilir; normaldir.
6. **Geri çekme (W6-5).** Onay bekleyen siparişi sahibi `POST api/commercial/pre-orders/{id}/withdraw`
   (`{ "expectedVersion": n }`) ile geri çeker; sipariş taslağa döner, **eczacı imzası silinir** (yeniden imza gerekir),
   yöneticinin onay görevi kalkar. `can.withdraw` alanı düğmeyi ne zaman göstereceğinizi söyler. Hatalar:
   `403 pre_order_not_owner` (sizin değil), `403 pre_order_withdraw_forbidden` (rolünüzde iş akışı iptal izni eksik —
   yöneticinize bildirin), `409 pre_order_already_decided` (yönetici az önce karar verdi — siparişi yenileyin),
   `409 pre_order_withdraw_not_possible` (şu an geri çekilemiyor: onay yükseltilmiş ya da onay turu henüz tam başlamamış
   olabilir — siparişi yenileyip birkaç dakika sonra tekrar deneyin; sürerse yöneticinize başvurun),
   `409 pre_order_invalid_transition` (artık beklemede değil), `503` (tekrar deneyin). Geri çekme izni kiracınızda
   henüz açılmamış olabilir (K-PO-6); o zaman düğmeyi gösterseniz de 403 gelir.
7. **Zaman çizelgesi.** Yeni olay türü `withdrawn`. Tanımadığınız olay türünü genel satır olarak gösterin.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Seçiciler — eczane (bölge kapsamı, K-5) ve depo (`served-by` bağı, tür yedeği) (AC-1…AC-9, AC-41; S-1…S-12, S-48) | Seçiciler, Seçici yanıtları, Validation Rules, Failure Path to Verify, Authorization Convention, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-2 | Eczane geçmişi — DL-1'den bağımsız; kapı ve satır süzgeci, iki mevcut testin bilinçli değişimi (AC-10…AC-14, AC-39; S-13…S-18, S-47) | Eczane geçmişi, Eczane geçmişi satırları, Authorization Convention, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-3 | Tekrar anahtarı — DL-1'den bağımsız; alt belge, tekil indeks, yeniden oynatma okuması, eşzamanlı ikiz (AC-15…AC-23, AC-38, AC-40, AC-42, AC-43, AC-45; S-19…S-28, S-46, S-49, S-52) | Tekrar anahtarı, Tekrar anahtarı kuralları, Validation Rules, Failure Path to Verify, Acceptance Criteria, Test Expectations, Audited Events (Denetlenen Olaylar) | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-4 | Geri çekme — DL-1'den bağımsız; komut, geçiş, Platform iptali, sonuç eşlemesi, denetim (AC-24…AC-32, AC-34…AC-37, AC-44; S-29…S-40, S-42…S-45, S-50, S-51, S-53) | Geri çekme, Geri çekme kuralları, Mobil sözleşme değişiklikleri — kapalı tablo, Validation Rules, Failure Path to Verify, Authorization Convention, Acceptance Criteria, Test Expectations, Audited Events (Denetlenen Olaylar) | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-5 | Web zaman çizelgesi etiketi — DL-4'e bağlı; `EVENTS.withdrawn` + `Ev_withdrawn` 8 resx (AC-33; S-41) | Frontend File Contract, Acceptance Criteria | CT-E2 | plan kimliği yok | plan satırı yok |

## Handoff

- **Sıradaki adım:** CT-APR-02 tur 1–3 tamam (tur 3 UYGUN, F-17…F-23 bu sürümde işlendi) → `ready-for-dev` sahip kararı
  verildi (2026-12-12) → bu sürüm için kısa CT-APR-02 tur 4 (yazandan ayrı oturum; yalnız fark) → aynı SHA'ya CT-APR-01
  onay satırı → kod.
- **Beste'ye:** K-PO-1…K-PO-7 karara bağlandı (K-PO-6 2026-12-09; öteki altısı 2026-12-11, CT önerileri aynen).
- **Platform (biz):** MOD-0023-FU06 paketi — genel iptal ucuna başlatan kuralı (K-PO-6 b). Work Center / Task / Meeting
  (Ali Bey) bu uca dokunmuyor; ölçülen tek arayüz çağıranı Platform iş akışı konsolu (`Platform/Workflow/tasks.js:380`).
- **Kiracı yöneticisine (bilgi):** temsilci rolüne `platform.workflow.tasks.cancel` YALNIZ K-PO-6 sonrası; eczane → depo `served-by` ilişkileri.
- **Mobil ekibe:** "Mobil notu" bölümü; §4.5 kapalı tablo.
- **Birleşme sırası:** FU08 → MOD-0162-FU06 → (MOD-0155-FU09 ile sırası serbest) → FU01 (K-FC-16; §18).
- Bu paket kod, commit, push ya da dağıtım izni değildir.
