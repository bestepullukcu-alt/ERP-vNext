---
id: MOD-0149-FU03
name: CRM Account and Contact Change Proposals
parent: MOD-0149
parent_name: Customer 360 / Account Hierarchy
siblings: MOD-0149-FU01 (CRM Mobile API Envelope and Account Version) · MOD-0149-FU02 (CRM Account and Contact Row Visibility) · MOD-0168-FU01 (Pre-Order Mobile Hardening)
domain: commercial-suite
service: Diten.CrmService
frontend: frontend/Diten.Web (yalnız onaylayan ve tümünü okuyan için öneri listesi ve inceleme paneli — DL-5; ekran tasarımı mockup sorusuna bağlı, OD-7)
shell: tenant
golden_reference: slim (Web'de öneri oluşturma formu yok; tek form karar formudur — 3 alan, §11)
data_mode: server
entity_base: EntityBase (yeni `AccountContactProposal`; `Account`, `Contact`, `AccountContactLink` aynen)
status: draft
owner: module-pack-author
branch: feature/crm/mod-0149-fu03-account-contact-proposals
started: 2026-12-21
target: TBD (sahip kararı K-DCR-1'deki istenen tarih 2026-12-22; OD-1/2/3 ve A-6 yönü 2026-12-21 sahip kararıyla kapandı; A-6 2026-12-23'te Work Center sahibinin cevabıyla kapandı; OD-1 E-0 ölçümünü bekler)
form_field_count: 3
risk: "HIGH — (1) yetki: temsilcinin doğrudan yazamadığı ana kayda onaylanan öneri sistem eliyle yazılır; onaylayanın yanlış çözülmesi yetkisiz kişiye karar verdirir; (2) Platform'a yeni okuma (onaylayan zinciri, XMC-001) ve Auth kataloğuna yeni anahtarlar (XMC-001); (3) iş akışı olay yolunda çağıran token'ı yok — ana kayda yazım ve referans doğrulaması bağlamsız çalışmalı; (4) kişisel veri (hekim adı, telefon, e-posta) bekleyen öneride saklanır; (5) mobil sözleşme yeni."
decision_ids: [K-DCR-1]
predecessor: MOD-0149 (Account kayıt sistemi) · MOD-0150 (Contact, AccountContactLink) · MOD-0168 (ön sipariş onay deseni, WP-VW-W6) · WP-VW-W3 (CRM genel onay akışı `WorkflowApprovalFlow`)
consumers: mobil uygulamalar (Android, iOS — mobil ekip) · Work Center (MOD-0023 görevi, Work Center sahibinin alanı) · Web CRM (onaylayan / tümünü okuyan)
dependencies:
  - MOD-0149 (parent — Account; `CreateAccountCommand`, `UpdateAccountCommand` aynen kullanılır)
  - MOD-0150 (Contact ve AccountContactLink; `CreateContactCommand`, `UpdateContactCommand`, `LinkContactToAccountCommand`, `UpdateAccountContactLinkCommand` aynen kullanılır)
  - MOD-0149-FU02 (satır görünürlüğü — temsilci yalnız gördüğü kayda değişiklik önerir; FU02 yoksa bugünkü kiracı geneli okuma geçerlidir)
  - MOD-0023 (iş akışı örneği, onay görevi, karar; çalışma anı aday listesi `CandidatePrincipalIds`)
  - MOD-0288 / Platform organizasyon koltuğu (temsilcinin koltuğu, tüzel kişiliği, yönetici zinciri — yeni okuma OD-1, OD-2)
  - Platform bildirimleri (iç gönderim; yeni üç olay kodu, CRM manifesti)
  - Platform ortak kayıt kodu servisi MOD-0040-FU02 (öneri kodu, OD-3)
  - Diten.AuthService izin kataloğu (yeni dört anahtar, XMC-001 — OD-5)
  - Work Center (görev kartı; genel "karar kaynağında" kuralı §3.4.1, A-6 — XMC-001 izni 2026-12-23)
---

# MOD-0149-FU03 — Temsilcinin müşteri ve kişi önerisi, bölge yöneticisi onayı

> **TASLAK (draft).** Bu paket kod, commit, push, PR ya da dağıtım izni değildir. Kod yalnız paket `ready-for-dev`
> olduktan sonra yazılır: bağımsız inceleme (CT-APR-02, yazandan ayrı oturum), onay satırı (CT-APR-01; yüksek risk,
> paketi yazmamış biri) ve sahip kararı gerekir. ENGEL açık karar (OD-1 E-0 ölçümü) kapanmadan hiçbir dilim
> başlamaz.
>
> **Ne getirir:** Temsilci müşteri (kurum), kişi (hekim) ve müşteri–kişi bağı için yeni kayıt ya da var olan kayıtta
> değişiklik **önerir**. Öneri, temsilcinin kendi şirketindeki bölge yöneticisine (yoksa ülke yöneticisine, o da yoksa
> kiracının Admin'ine) Work Center görevi olarak gider. Onaylanınca değişiklik var olan komutlarla ana kayda yazılır;
> reddedilince temsilciye nedenle birlikte bildirim gider. Onaydan önce mükerrer denetimi yapılır.

## 0. Kimlik Geçidi ve Ev Kararı

- **Keşif (salt okuma, 2026-12-21, HEAD `7d120dd30` = origin/main):**
  `py -3 .antigravity/scripts/verify_module_id.py . --discover "account contact change proposal"` → çıkış 3 ("inceleme
  gerekli"): tek paket bulgusu `MOD-0149-FU02-crm-account-contact-row-visibility.md` (satır görünürlüğü; öneri ya da onay
  akışı içermez — mükerrer değil, komşu iş), tek ağ geçidi bulgusu `account` → 5057 (üretici–tüketici; çakışma değil).
  `--discover "rep proposal approval"` → çıkış 0, eşleşme yok.
- **Ön kontrol:** `py -3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0149-FU03 --name "CRM Account and
  Contact Change Proposals" --parent MOD-0149` → `OK  MOD-0149-FU03: proven against Blueprint/registry.` (çıkış 0).
- **Neden tek paket, neden MOD-0149 altında.** Üç hedef türü (müşteri, kişi, bağ) aynı öneri kaydını, aynı onaylayan
  kuralını, aynı iş akışı turunu ve aynı mükerrer denetimini kullanır; iki pakete bölmek onay altyapısını iki kez yazdırır.
  Ebeveyn MOD-0149'dur: Blueprint'te MOD-0149'un amacı "Customer master alignment; blocks duplicate customer truth"
  (Blueprint_Data, MOD-0149 "Delivery Outcome / Value") — yönetilen müşteri ana verisi ve mükerreri engelleme tam bu
  işin özüdür. Hesap ve kişiyi birlikte kapsayan iş için emsal MOD-0149-FU02'dir (o da kişi tarafını MOD-0150 nesnelerini
  okuyarak MOD-0149 altında taşır). MOD-0150'nin FU01…FU07 numaraları o paketin iç aşamalarıdır
  (`MOD-0150-contact-relationship-management.md` §14 "Implementation Sequencing"), ayrı paket kimliği değildir; oraya bağımsız bir FU açmak
  numara karışıklığı doğurur. Kişi ve bağ nesnelerinin sahibi MOD-0150 kalır: bu paket onları değiştirmez, yalnız var
  olan komutlarını çağırır.

## 1. Module Summary

**Amaç.** K-DCR-1'i (2026-12-17) koda dökmek: temsilci müşteri, kişi ve müşteri–kişi bağını doğrudan oluşturmaz ve
düzenlemez; önerir. Öneriyi temsilcinin bölge yöneticisi Work Center görevinden onaylar ya da reddeder ("her onay Work
Center'da olur").

**Hedef kullanıcı.** Saha temsilcisi (mobil; `CrmUser` rolü); onaylayan (bölge yöneticisi, ülke yöneticisi ya da kiracı
Admin'i); veri sorumlusu (tümünü okuma, isteğe bağlı).

**Sahip cevapları (2026-12-21, karar kaydı "Sahip cevapları"):**

| # | Karar | Bu paketteki karşılığı |
|---|---|---|
| A-1 | Onaylayan: temsilcinin kendi şirketindeki bölge yöneticisi; yoksa şirketin ülke yöneticisi; o da yoksa kiracı Admin'i | §3.3 onaylayan çözümü; tanıma kuralı OD-1, OD-2 |
| A-2 | Ret: temsilciye bildirim; ret nedeni zorunlu | §3.5 karar, §3.7 bildirim; yeniden gönderme §3.2 |
| A-3 | Onaydan önce mükerrer denetimi: var olan kayıt + bekleyen öneri | §3.6 |
| A-4 | Temsilci yeni kayıt ve var olan kayıtta değişiklik önerebilir (müşteri, kişi, bağ) | §4.2 alan listeleri |
| A-5 | K-CC-1 dönemi kayıtları geriye dönük incelenmez | §2 kapsam dışı |

**Kapasite özeti.**

| Madde | Bugün | Bu FU sonrası |
|---|---|---|
| Temsilci yeni hekim / kurum ekler | Anahtarlar 2026-12-18'de kaldırıldı; uç 403 döner (karar kaydı "Sonuçlar") | `POST api/crm/account-contact-proposals` öneri açar |
| Temsilci kayıtta değişiklik ister | Yapamaz | Alan bazında önce / sonra değerli değişiklik önerisi |
| Onay | Yok | MOD-0023 turu, Work Center görevi, onaylayan çözümü (A-1) |
| Ana kayda yazım | Ofis rolü doğrudan yazar (değişmez) | Onaylanan öneri var olan komutlarla yazılır |
| Mükerrer | Yalnız tam anahtar (dış referans, hesap kodu, bağ rolü) | Benzerlik denetimi + bekleyen öneri denetimi |

## 2. Ownership and Boundaries

**Kapsam içi (CRM):**

- `AccountContactProposal` kaydı, durumları, temsilcinin oluşturma / okuma / geri çekme uçları.
- Onaylayan çözümü (CRM tarafı) ve MOD-0023 turunun başlatılması; karar; olay ve okuma sırasında uzlaştırma.
- Onaylanan önerinin var olan MOD-0149 / MOD-0150 komutlarıyla ana kayda yazılması.
- Mükerrer denetimi (var olan kayıt ve bekleyen öneri).
- Temsilciye bildirim (onay, ret, uygulanamadı).
- Web: onaylayan / tümünü okuyan için öneri listesi ve inceleme paneli (DL-5).
- Mobil sözleşme (§ "Mobil sözleşme").

**Kapsam dışı (nereye gider):**

- Ofis / veri sorumlusu yazma uçları (`AccountController.cs:125-131`, `ContactController.cs:61-67`,
  `AccountContactController.cs:44-59`) — **değişmez**; ofis rolü doğrudan yazmaya devam eder.
- K-CC-1 döneminde temsilcinin eklediği kayıtların geriye dönük incelenmesi — yapılmaz (A-5).
- Bekleyen bir öneriye dayanan öneri (önce kurum önerisi, onaylanmadan aynı kuruma hekim önerisi) — takip işi (§20).
- Müşteri hiyerarşisi (üst kurum), logo / fotoğraf, dış referans, müşteri ilişkisi (`AccountRelationship`), kişi
  durumu ve silme önerisi — kapsam dışı; temsilci bunları önermez (§4.2).
- Web'de temsilcinin öneri oluşturması — takip işi (§20); bu pakette öneri mobil ya da API ile açılır.
- Work Center'da §3.4.1'deki genel kural dışında değişiklik; Work Center'a CRM'e özel kod (nesne türü adı dahil) girmez (A-6).
- MOD-0023 iş akışı motorunda §3.4.1'deki isteğe bağlı başlatma alanı dışında değişiklik — yok; var olan çalışma anı aday listesi kullanılır.
- Mobil uygulama kodu — mobil ekibin işi; bu paket sözleşmeyi verir.

**Sınır kuralları.**

- Bu paket MOD-0150'nin nesnelerinin şemasını değiştirmez; yalnız komutlarını çağırır.
- Onaylanan öneri ana kayda **temsilcinin yetkisiyle değil, öneri uygulayıcısının sistem yetkisiyle** yazılır; temsilciye
  `crm.contact.create` vb. geri verilmez (K-DCR-1).
- Yeni onay altyapısı icat edilmez: onaylayanın bulunması ön sipariş desenini (`PreOrderApprovalService.cs:53`,
  `PreOrderClients.cs:190`), tur / karar / sonuç CRM'in genel onay akışını (`WorkflowApprovalCore.cs:139-143`) izler.

## 3. Owned Objects

### 3.1 Öneri kaydı

`AccountContactProposal : EntityBase` — koleksiyon `crm_account_contact_proposals`. Bir öneri **tek bir hedefe** tek bir
işlemdir (§4.1 `Kind`). `IWorkflowApprovable` uygular (`WorkflowApprovable.cs`): `ReviewRounds`, `Decisions`, `Status`.

| Kind | Hedef | Uygulanınca çağrılan komut |
|---|---|---|
| `account.create` | yeni kurum | `CreateAccountCommand` (kod `ACC-YYYY-000000`, KALSIN) |
| `account.update` | var olan kurum | `UpdateAccountCommand` (`expectedVersion` ile) |
| `contact.create` | yeni hekim; isteğe bağlı aynı anda var olan bir kuruma bağ | `CreateContactCommand`, bağ varsa ardından `LinkContactToAccountCommand` |
| `contact.update` | var olan hekim | `UpdateContactCommand` |
| `account-contact.create` | var olan hekimi var olan kuruma bağlama | `LinkContactToAccountCommand` |
| `account-contact.update` | var olan bağ (rol, birincil, geçerlilik, bağı sonlandırma = `Status` / `ValidTo`) | `UpdateAccountContactLinkCommand` |

Bağ silme önerilmez: bağı sonlandırmak bir değişikliktir (`Status = inactive` ya da `ValidTo`); soft delete kuralı aynen.

### 3.2 Durumlar

| Durum | Anlamı | Kim / ne geçirir |
|---|---|---|
| `pending` | Onay bekliyor; MOD-0023 turu açık | Temsilci gönderir (`POST`) |
| `applied` | Onaylandı ve ana kayda yazıldı (`AppliedTargetId`, `AppliedTargetVersion` dolu) | Onaylayanın kararı + uygulayıcı |
| `apply_failed` | Onaylandı ama ana kayda yazılamadı (hedef o arada değişti, doğrulama ya da mükerrer reddi); neden kodu saklanır | Uygulayıcı |
| `rejected` | Reddedildi; neden zorunlu | Onaylayanın kararı |
| `withdrawn` | Temsilci karardan önce geri çekti | Temsilci |

- Taslak durumu yoktur: öneri gönderildiği anda `pending` olur (taslağı mobil cihaz tutar). Onaylayan çözülemezse ya da
  MOD-0023'e ulaşılamazsa **hiçbir şey yazılmaz** ve 503 döner (ön siparişin "çözülmeden bekleyen" yolu alınmaz; daha basit
  ve temsilci yeniden dener).
- `applied`, `apply_failed`, `rejected`, `withdrawn` son durumlardır. **Yeniden gönderme (A-2):** temsilci reddedilen ya da
  uygulanamayan öneriden yeni bir öneri açar (`PreviousProposalId` dolu); eski öneri değişmez (ön siparişte reddedilen
  siparişin kopyalanması gibi).
- Silme yoktur; öneri soft delete edilmez, son durumuyla kalır.

### 3.3 Onaylayan çözümü (A-1)

Sıra (temsilcinin **birincil koltuğundan**; `LineManagerResolver.cs:51-57` ilk etkin koltuğu, birincili önce alır):

1. **Bölge yöneticisi:** temsilcinin pozisyonundan `ReportsToPositionId` zinciri boyunca yukarı (`LineManagerResolver.cs:66-87`
  yürüyüşü, derinlik 32, döngüde durur), **temsilcinin tüzel kişiliğindeki** ve bölge yöneticisi olarak tanınan ilk
  pozisyonun etkin sahipleri (temsilci hariç). Tanıma kuralı **OD-1 (ENGEL)**.
2. **Ülke yöneticisi:** 1. adım kimseyi vermezse, temsilcinin tüzel kişiliğinin ülke yöneticisi pozisyonunun etkin sahipleri.
  Tanıma kuralı **OD-1 (ENGEL)**.
3. **Kiracı Admin'i:** 2. adım da kimseyi vermezse, kiracının Admin rolündeki kullanıcılar (temsilci hariç). Hangi rol
  **OD-4**.

- Bugün CRM'in kullandığı okuma (`GET api/platform/organization/seats/{userId}/line-managers`,
  `OrganizationSeatsController.cs:45`) yalnız **ilk dolu üst koltuğu** verir; tüzel kişilik süzgeci, pozisyon türü ve
  Admin basamağı yoktur. Platform `Position` kaydında pozisyon türü / rolü alanı yok (`Position.cs:5-27`: `Code`, `Name`,
  `JobTitle` serbest metin, `PositionType` yalnız istihdam türü). Bu yüzden üç basamağı Platform'da tek okumada veren yeni
  bir uç önerilir (**OD-2, ENGEL**): `GET api/platform/organization/seats/{userId}/proposal-approvers` →
  `{ level: area-manager | head-of-country | tenant-admin | none, positionId?, positionName?, legalEntityId?, approvers: [{ userId, displayName }] }`.
  Platform'da gereken parçalar zaten var: koltuk → organizasyon birimi → tüzel kişilik (`OrganizationUnit.cs:9`
  `LegalEntityId`), birimin yönetici pozisyonu (`OrganizationUnit.cs:34` `ManagerPositionId`), rol sahipleri
  (`AuthServiceApprovalRoleDirectory.cs`, Platform'un Auth rol dizini).
- CRM tarafı ön sipariş istemcisinin kalıbını alır (`PreOrderClients.cs:190-258`: Gateway, çağıranın token'ı, 3 sn bütçe,
  502/503/504'te bir yeniden deneme, hiç fırlatmaz). Çözüm sonucu öneriye yazılır (`Approval.Level`, `ApproverUserIds`,
  `ApproverPositionName`) ve MOD-0023'e çalışma anı adayı olarak gider (`ClaimReviewCore.cs:88-101`
  `CandidatePrincipalIds`).
- **Birden çok bölgesi olan temsilci (A-1 son cümlesi):** onaylayan bölge atamasından değil organizasyon şemasından
  (koltuk zinciri) bulunur; temsilcinin birincil koltuğu tek olduğu için onaylayan kümesi tektir, kaç bölgede çalıştığı
  sonucu değiştirmez. Aynı pozisyonda birden çok sahip varsa hepsi aday olur, **ilk karar kazanır** (ön sipariş kuralı,
  `PreOrderApprovalService.cs:13-18`). Varsayılan bu; sahip farklı isterse **OD-6**.

### 3.4 İş akışı turu ve Work Center görevi

- Nesne türü `crm.account-contact-proposal`; şablon kodu ayardan (`Crm:AccountContactProposals:Workflow:TemplateCode`),
  varsayılan `CRM-ACCOUNT-CONTACT-PROPOSAL`. Şablonun ilk adımında kendi pozisyonu yoktur (aday çalışma anında gelir);
  ret yorumu şablonda zorunludur (Work Center gönderici yorumu taşır, `WorkflowApprovalWorkItemActionDispatcher.cs:100-103`).
  Şablon yoksa 409 `proposal_workflow_template_missing`. Şablonu kiracı yöneticisi açar (yapılandırma; §7).
- Tur, kayıt ve karar CRM'in genel onay akışıyla yürür (`WorkflowApprovalCore.cs:162-197` gönderim, `:249-253` karar):
  `WorkflowApprovalKind` listesine yeni tür eklenir; gönderime isteğe bağlı aday listesi eklenir (eklemeli değişiklik;
  var olan iki tür aynen — ön siparişin `ClaimWorkflowStartRequest` ekiyle aynı biçim).
- Görev kartı Work Center'da bugünkü yedek çözücüyle görünür: başlatıcının verdiği başlık / alt başlık / bağlantı
  (`SnapshotApprovalSourceResolver.cs:14-16` her nesne türünü yanıtlar; `WorkflowApprovalWorkItemProvider.cs:143-175`
  önce sahibi olan çözücüyü, yoksa yedeği kullanır). Başlık: `{tür etiketi} · {kurum ya da hekim adı}`, alt başlık:
  temsilcinin adı, bağlantı `/CRM/AccountContactProposals?id={id}`, fişler: tüzel kişilik öneki, ülke.
- Sonuç iki yoldan gelir: MOD-0023 tamamlanma olayı (`ClaimWorkflowOutcomeConsumer.cs:14-33` — nesne türüne göre yönlendirme;
  yeni tür eklenir) ve okuma sırasında uzlaştırma (`PreOrderApprovalService.cs:300-357` kalıbı; 120 sn'den eski açık tur).
  İkisi de **tek uygulama noktasına** gider (§3.5).

#### 3.4.1 Kartta yalnız "Aç" — genel kural (A-6)

Work Center sahibinin koşulları (2026-12-23): kural genel olur, Work Center'a CRM'e özel kod girmez; karttan onay ve ret
sunucuda da kapalıdır; CRM ekranındaki karar aynı onay görevini kapatır. Kodu bu paket yazar; paketi ve kodu Work Center
sahibi onaylar.

- **Bildirim:** iş akışını başlatan modül kararın yerini söyler. `StartWorkflowInstanceRequest`'e sona eklenen isteğe bağlı
  alan `DecisionSurface` (`inline` | `source`; boş = `inline`, bugünkü davranış) `WorkflowInstance` üzerinde saklanır.
  `source` için `DisplayContext.DeepLinkUrl` zorunludur (yoksa 400): açılacak yeri olmayan kart karar verilemez kalırdı.
- **Kart:** `source` olan görev `ActionDepth = deeplink` ile ve eylemsiz yansıtılır. Değer sözleşmede zaten vardır
  (`WorkAggregationModels.cs:141-142`); Web kartı bu değerde kaynağı açan düğmeyi çizer
  (`WorkCenterNext/app.js:4961-4982`). Mobil Work Center'ın bu değeri nasıl çizdiği ölçülmedi.
- **Sunucu:** `WorkflowApprovalWorkItemActionDispatcher` `source` olan görevde dört eylemin (`approve`, `reject`,
  `requestInfo`, `delegate`) hepsini MediatR'dan önce 409 `WORK_ITEM_DECISION_AT_SOURCE` ile reddeder; görev değişmez.
  Örnek okunamazsa eylem yine reddedilir (kapalı kalır).
- **Aynı görev:** CRM paneli kararı onaylayanın kendi token'ıyla MOD-0023'ün var olan onay / ret ucuna gönderir; ikinci
  görev açılmaz, Work Center'daki görev bu kararla kapanır.
- **Var olan akışlar:** alanı göndermeyen her başlatma bugünkü gibi satır içi kalır.

### 3.5 Karar ve ana kayda uygulama

- **Karar:** `approve` | `reject`. Ret nedeni zorunlu (400 `proposal_rejection_reason_required`; A-2). Temsilci kendi
  önerisine karar veremez (403 `proposal_self_decision`; genel akışın görevler ayrılığı kuralı, `WorkflowApprovalCore.cs:249-253`).
  Aday olmayan 403 `proposal_not_approver`. Karar verilmiş öneri 409 `proposal_not_pending`.
- **Tek uygulama noktası:** `AccountContactProposalApplier.ApplyAsync(tenantId, proposalId, decision, decidedBy, reason, channel)`
  — ön siparişin `ApplyDecisionAsync`'i gibi (`PreOrderApprovalService.cs:181-248`): öneri `pending` değilse hiçbir şey
  yapmaz; ilk karar kazanır.
- **Onay = uygulama:** uygulayıcı hedef komutu (§3.1 tablosu) MediatR ile gönderir; doğrulama, referans denetimi ve hesap
  kodu üretimi var olan handler'larda kalır (kopyalanmaz). Komut başarılıysa öneri `applied`, değilse `apply_failed` +
  komutun hata kodu.
- **Değişiklik önerisinde hedef değiştiyse:** öneri gönderilirken hedefin sürümü (`TargetVersion`) ve her alanın önceki
  değeri saklanır. Uygulama anında hedefin sürümü farklıysa, önerilen her alanın bugünkü değeri saklanan önceki değerle
  karşılaştırılır: biri bile farklıysa `apply_failed` / `proposal_target_changed` (sessizce üzerine yazılmaz); hiçbiri
  farklı değilse güncel sürümle uygulanır.
- **Bağlam sorunu (ölçüldü).** Var olan handler'lar kiracıyı ortamdan ister (`CreateAccountHandler.cs:39-43`), referans
  doğrulaması çağıranın `Authorization` başlığını BRD'ye iletir (`GatewayReferenceDataValidator.cs:81`, `:475-481` — HTTP
  bağlamı yoksa başlık gitmez). Kiracı, arka plan işindeki gibi kapsam açılıp verilir
  (`PreOrderTransmissionHostedService.cs:82-84`). Token sorunu karar kanalına göre çözülür:
  - **CRM ekranından / mobil karar ucundan** (onaylayanın token'ı var): önce kuru denetim (doğrulama + mükerrer + hedef
    sürümü), sonra MOD-0023 kararı, sonra uygulama — hepsi aynı istekte.
  - **Work Center kartından karar verilmez** (§3.4.1, A-6). Olay yolu (token yok) yalnız tamamlayıcıdır: CRM panelinde
    başlayan karar MOD-0023'e yazılıp CRM uygulaması yarıda kaldıysa sonucu bitirir. Bu yolda uygulayıcı kiracı kapsamı
    açar, BRD denetimini **atlar** (değerler kararın kuru denetiminde doğrulandı), CRM içi denetimleri (sürüm, mükerrer,
    bağ tekilliği) yapar.
  - **Panel dışından gelen onay uygulanmaz (OD-11, sahip kararı 2026-12-23).** CRM karar ucu, MOD-0023'ü çağırmadan önce
    `DecisionIntent`'i öneriye yazar. Onay sonucu eşleşen niyet (aynı tur, aynı karar veren, `approve`) olmadan gelirse
    aday MOD-0023 ucunu doğrudan çağırmıştır ve mükerrer listesini görmemiştir: ana kayda hiçbir şey yazılmaz, öneri
    `apply_failed` / `proposal_decided_outside_panel` olur, karar verene ve temsilciye bildirim gider, temsilci yeniden
    gönderir (§3.2). Kural olay yolunda ve uzlaştırmada aynıdır. Panel dışından gelen **ret** `rejected` olur; neden
    MOD-0023 yorumundan alınır (ana kayda yazım yoktur).

### 3.6 Mükerrer denetimi (A-3)

Kodda benzerlik denetimi **yok**; yalnız tam anahtar kuralları var: hesap kodu ve dış referans (`CreateAccountHandler.cs:72-84`),
kişi dış referansı (`CreateContactHandler.cs:62-64`), bağda (kurum, kişi, rol) tekilliği ve birincil kuralı
(`AccountContactCommandHandlers.cs:168-174`). Hesapta vergi numarası alanı yok (`Account.cs:8-42`). Bu yüzden kural
önerilir (**OD-8**, varsayılan aşağıdaki):

| Hedef | Eşleşme anahtarı (normalleştirilmiş) | Güçlü işaret |
|---|---|---|
| Kurum | `AccountName` + `CityRef` (+ `AccountType`) | aynı dış referans; 50 m içinde aynı türde kurum (konum varsa) |
| Hekim | `FirstName` + `LastName` + `Specialty`; bağ önerisinde aynı kurum, değilse aynı `CityRef` | aynı telefon ya da e-posta |
| Bağ | aynı (kurum, hekim, rol) etkin bağ | aynı kurum + rol için ikinci birincil |

- Normalleştirme: büyük-küçük harf ve Türkçe harf katlama (ASCII), boşluk sıkıştırma, unvan atma (`Dr.`, `Uzm.`, `Prof.`,
  `Doç.`). Silinmiş kayıt sayılmaz.
- Aranan yerler: kiracının var olan kayıtları + kiracının `pending` önerileri (A-3 "bekleyen başka öneri").
- **Gönderimde:** eşleşme varsa ve `duplicateAcknowledged` yoksa 409 `proposal_duplicate_suspected` + eşleşmeler;
  temsilci not yazıp onaylayarak yeniden gönderir. Temsilciye yalnız **görebildiği** kayıtlar ad / kod / şehir ile gösterilir
  (FU02 görünürlüğü); göremediği eşleşme yalnız sayı olarak döner.
- **Onayda:** eşleşme varsa onaylayan `overrideDuplicates: true` ve gerekçe göndermeden onaylayamaz (409
  `proposal_duplicate_suspected`). Onaylayana bütün eşleşmeler gösterilir (öneri bağlamı; ayrı okuma anahtarı gerekmez).
- Değişiklik önerisinde aynı hedefe ikinci bekleyen öneri açılmaz (409 `proposal_pending_exists` + var olan önerinin kimliği).

### 3.7 Bildirim

Platform iç gönderimi, ön sipariş kalıbı (`PreOrderNotifications.cs:15-36`: tiresiz olay kodu, tekil anahtar, CRM manifesti):

| Olay kodu | Ne zaman | Kime | Alanlar |
|---|---|---|---|
| `crm.accountcontactproposal.approved` | `applied` | temsilci | tür, hedef adı, onaylayanın adı |
| `crm.accountcontactproposal.rejected` | `rejected` | temsilci | tür, hedef adı, onaylayanın adı, ret nedeni |
| `crm.accountcontactproposal.applyfailed` | `apply_failed` | temsilci + karar veren | tür, hedef adı, neden kodu |

- Onaylayana ayrı e-posta gitmez; görevi Work Center'dadır (karar kaydı madde 3). Bildirim hatası akışı bozmaz.
- Mobil anlık bildirim (push) kanalı bugün yok; mobil "Önerilerim" listesini okur (**OD-9**).

### 3.8 Kayıt kodu (RCS-001)

- Onaylanınca açılan kurum kendi kodunu alır: `ACC-YYYY-000000`, KALSIN (`record-coding-standard.md:58`). Kişi ve bağın
  görünen kodu yok; değişmez.
- **Önerinin kendisi** (OD-3, ENGEL): CT önerisi görünen kod **evet**, OTOMATİK, önek `DCR`, şirket öneki temsilcinin tüzel
  kişiliği, ortak servisten (MOD-0040-FU02). Bunun için Platform kataloğuna satır (`RecordCodeTypeCatalog.cs:20-41`), CRM
  için güvenilir tüketici bağı (`TrustedRecordCodeCredentialAuthenticator.cs:18-22` bugün yalnız Finance-Treasury ve MDM) ve
  RCS-001 §3 tablosuna satır gerekir (`.antigravity/**` — kullanıcı onayı). Kod yoksa öneri Work Center ve listede kimlikle
  değil başlıkla anılır.

### 3.9 Uçlar

Taban `api/crm/account-contact-proposals` (yeni ağ geçidi rotası, §15).

| Uç | İzin | Ne yapar | Dilim |
|---|---|---|---|
| `POST /` | `crm.account-contact-proposal.create` | Öneri açar (gönderir) | DL-1 |
| `POST /duplicate-check` | `crm.account-contact-proposal.create` | Kuru mükerrer denetimi, hiçbir şey yazmaz | DL-4 |
| `GET /?scope=mine\|to-decide\|all&status=` | `crm.account-contact-proposal.read` (`all` için `read-all`) | Liste (sunucu tarafı sayfalı) | DL-1 |
| `GET /{id}` | `crm.account-contact-proposal.read` | Ayrıntı: alanlar, önce / sonra, durum, onaylayan, karar | DL-1 |
| `POST /{id}/withdraw` | `crm.account-contact-proposal.create` | Kendi `pending` önerisini geri çeker; MOD-0023 turu iptal | DL-1 |
| `GET /{id}/duplicates` | `crm.account-contact-proposal.approve` | Onaylayana bütün eşleşmeler | DL-4 |
| `POST /{id}/decision` | `crm.account-contact-proposal.approve` | `approve` / `reject` + neden; uygular | DL-2 |

Okuma kuralı: temsilci yalnız kendi önerilerini görür; `to-decide` çağıranın aday olduğu açık turlardır
(MOD-0023 "benim görevlerim"); başkasının önerisi ve başka kiracınınki 404.

### 3.10 İzinler

| Anahtar | Kim | Not |
|---|---|---|
| `crm.account-contact-proposal.create` | temsilci (`CrmUser`) | öneri aç, geri çek |
| `crm.account-contact-proposal.read` | temsilci, onaylayan | kendi önerileri / kararı beklenenler |
| `crm.account-contact-proposal.approve` | bölge / ülke yöneticisi, Admin | karar (onay ve ret; ön siparişteki `commercial.pre-orders.approve` emsali) |
| `crm.account-contact-proposal.read-all` | veri sorumlusu | kiracının bütün önerileri; açık hibe, kendiliğinden verilmez |

Kayıt yeri: Auth kataloğu (`DataSeeder.cs:521-523`, `:534`, `:546` satırlarının yanına, modül kodu `crm-account`; XMC-001
Auth sahibi izni — **OD-5**) ve Platform CRM manifesti (`CrmManifestProvider.cs:102-113` yanına yeni sayfa
`ACCOUNT_CONTACT_PROPOSALS`). Temsilcinin öneri açabilmesi için ayrıca MOD-0023 başlatma anahtarı gerekir
(`platform.workflow.instances.start`, temsilci rolünde zaten var — `ROL-VE-TEST-KULLANICISI.md` §1); onaylayanın karar
için MOD-0023 görev anahtarları (onay / ret) taşıması gerekir.

## 4. Entity Fields

### 4.1 `AccountContactProposal`

| Alan | Tip | Zorunlu | Kural |
|---|---|---|---|
| `Code` | string | OD-3'e bağlı | OTOMATİK `DCR`, değişmez |
| `Kind` | string | evet | §3.1'deki altı değerden biri |
| `TargetId` | Guid? | `*.update`, `account-contact.create` için evet | hedef aynı kiracıda, silinmemiş, temsilciye görünür |
| `TargetVersion` | int? | `*.update` için evet | gönderim anındaki sürüm |
| `AccountId` / `ContactId` | Guid? | bağ türlerinde evet | bağın iki ucu |
| `Values` | sözlük (alan → değer) | `*.create` için evet | yalnız §4.2 izinli alanlar |
| `Changes` | liste `{ field, before, after }` | `*.update` için evet | yalnız §4.2 izinli alanlar; en az bir alan; `before` sunucu doldurur |
| `Note` | string? | hayır | ≤ 1000 karakter; temsilcinin açıklaması |
| `DuplicateAcknowledged` | bool | hayır | §3.6 |
| `DuplicateHits` | liste | sunucu | gönderim anındaki eşleşmeler (kimlik + tür) |
| `Status` | string | evet | §3.2 |
| `ProposedBy` | `{ userId, displayName }` | sunucu | token'dan |
| `LegalEntityId` | Guid? | sunucu | temsilcinin koltuğundan |
| `Approval` | `{ level, positionId, positionName, approverUserIds, workflowInstanceId }` | sunucu | §3.3 |
| `ReviewRounds`, `Decisions` | listeler | sunucu | `IWorkflowApprovable` |
| `DecisionIntent` | `{ decision, by, at, workflowInstanceId, duplicateOverrideReason }`? | sunucu | CRM karar ucu MOD-0023'ten önce yazar; MOD-0023 reddederse temizlenir (§3.5) |
| `Decision` | `{ decision, by, at, reason, channel, duplicateOverrideReason }` | sunucu | §3.5 |
| `AppliedTargetId`, `AppliedTargetVersion`, `ApplyFailureCode` | | sunucu | §3.5 |
| `PreviousProposalId` | Guid? | hayır | yeniden gönderme |
| `TenantId`, `IsDeleted`, `DeletedAt`, `CreatedAt`, `UpdatedAt`, `Version` | | sunucu | `EntityBase` |

İndeksler: `(TenantId, ProposedBy.UserId, Status, CreatedAt)`; `(TenantId, Status, Kind)`;
`(TenantId, TargetId, Status)` (bekleyen öneri tekilliği); `(TenantId, Approval.WorkflowInstanceId)`.

### 4.2 Önerilebilen alanlar (A-4)

| Hedef | Önerilebilir | Önerilemez (ofis işi) |
|---|---|---|
| Kurum | `AccountName`, `AccountType`, `AccountCategory`, `CountryRef`, `CityRef`, `DistrictRef`, `AddressLine`, `Latitude`, `Longitude`, `ResponsiblePersonName`, `ResponsiblePersonPhone`, `ResponsiblePersonEmail`, `Notes` | `AccountCode`, `Status`, `ParentAccountId`, logo, dış referans, öznitelikler |
| Hekim | `FirstName`, `LastName`, `ContactType`, `Gender`, `ProfessionalTitle`, `Specialty`, `Department`, `Phone`, `PhoneCountryCode`, `Email`, `CountryRef`, `CityRef`, `DistrictRef`, `AddressLine`, `PostalCode`, `PreferredLanguage`, `Notes` | `Status`, fotoğraf, dış referans |
| Bağ | `RoleCode`, `IsPrimary`, `Status` (yalnız `inactive`'e), `ValidFrom`, `ValidTo`, `Notes` | `ReportsToContactId`, `CrossCountryReason` |

- Yeni kurumda `Status` sunucu tarafından kiracının varsayılan etkin değeriyle doldurulur; temsilci göndermez.
- Liste dışı alan 400 `proposal_field_not_allowed` (alan adıyla). Alan listesi sahip incelemesine açıktır (**OD-10**).

## 5. Repo Scope

- `services/Diten.CrmService/src/Diten.CrmService.Domain/Entities/AccountContactProposal.cs` (yeni)
- `services/Diten.CrmService/src/Diten.CrmService.Domain/Repositories/IAccountContactProposalRepository.cs` (yeni)
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/AccountContactProposal/**` (yeni; §10 düzeni)
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/Approvals/WorkflowApprovalCore.cs` (yeni tür + isteğe bağlı aday listesi; eklemeli)
- `services/Diten.CrmService/src/Diten.CrmService.Infrastructure/**` (depo, Platform onaylayan istemcisi, olay yönlendirmesi `ClaimWorkflowOutcomeConsumer.cs`, bildirim, kayıt kodu istemcisi OD-3)
- `services/Diten.CrmService/src/Diten.CrmService.Api/Controllers/CRM/AccountContactProposalController.cs` (yeni)
- `services/Diten.CrmService/tests/**` (yeni testler)
- Platform (OD-2 ve OD-5 izinleriyle): `services/Diten.Platform/src/Diten.Platform.Application/Features/OrganizationSeats/**` (onaylayan okuması), `services/Diten.Platform/src/Diten.Platform.API/Controllers/Platform/OrganizationSeatsController.cs`, `services/Diten.Platform/src/Diten.Platform.Application/Features/Crm/SelfRegistration/CrmManifestProvider.cs` (sayfa, eylemler, üç bildirim olayı ve şablonları); OD-3 evetse `RecordCodeTypeCatalog.cs` ve güvenilir tüketici bağı.
- Work Center / MOD-0023 (A-6 izniyle, yalnız §3.4.1): `services/Diten.Platform/src/Diten.Platform.Application/Features/WorkAggregation/Providers/WorkflowApprovalWorkItemActionDispatcher.cs`, `.../WorkAggregation/Services/WorkItemProjectionService.cs`, `.../WorkAggregation/Dispatch/WorkItemActionDispatchModels.cs`, `.../Workflow/WorkflowModels.cs`, `.../Workflow/Validators/StartWorkflowInstanceValidator.cs`, `.../Workflow/Handlers/CommandHandlers/StartWorkflowInstanceHandler.cs`, `services/Diten.Platform/src/Diten.Platform.Domain/Entities/Workflow/WorkflowInstance.cs`, `services/Diten.Platform/tests/Diten.Platform.Application.Tests/**` (yeni testler).
- Auth (OD-5 izniyle): `services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/DataSeeder.cs` dört satır.
- Web (DL-5): `frontend/Diten.Web/Views/CRM/AccountContactProposals/**`, `frontend/Diten.Web/wwwroot/assets/js/CRM/AccountContactProposals/**`, ilgili denetleyici ve 7 dil kaynak dosyaları.
- Ağ geçidi: `gateway/Diten.ApiGateway/ocelot.json` yalnız `integration-agent` görevi olarak (§15).

## 6. Protected Paths

- `.antigravity/**` (OD-3 evetse RCS-001 §3 satırı için ayrı kullanıcı onayı), `_Layout.cshtml`, Archive.
- `gateway/Diten.ApiGateway/ocelot.json` — yalnız `integration-agent`.
- Ofis yazma uçları ve handler'ları: `AccountController.cs`, `ContactController.cs`, `AccountContactController.cs` ve
  MOD-0149 / MOD-0150 komut handler'ları — davranış değişmez (yalnız çağrılır).
- Work Center ve MOD-0023 kodu (`Features/WorkAggregation/**`, `Features/Workflow/**`) — §5'te adı geçen dosyalar ve §3.4.1 kapsamı dışında dokunulmaz.
- MDM, HCM ve öteki domain servisleri.

## 7. Dependencies

- MOD-0023 şablonu `CRM-ACCOUNT-CONTACT-PROPOSAL` kiracıda yayımlanmış olmalı (yapılandırma; canlıda kiracı yöneticisi açar).
- Platform onaylayan okuması (OD-2) ve organizasyon verisi: temsilcinin birincil koltuğu, yöneticilerin koltukları, tüzel
  kişiliğin kök biriminde yönetici pozisyonu. Canlıda bu verinin bugünkü hali ölçülmedi (§17.3 E-0).
- Auth katalog satırları ve hibe (temsilciye `create` + `read`; onaylayana `read` + `approve` + MOD-0023 görev anahtarları).
- MOD-0149-FU02 görünürlüğü varsa temsilcinin değişiklik önerebileceği kayıtları daraltır; yoksa bugünkü okuma geçerlidir.
- **Denetim altyapısı var:** `tests/architecture/audit-ledger/Diten.CrmService.md` `## İzler` satırı
  `crm-merkezi-iletim | b | işaret | ICentralAuditDeclaration` (`tests/architecture/audit-ledger/Diten.CrmService.md:18`). Engel yok.

## 8. Runtime Constraints

- CRM portu 5061; Web ve mobil ağ geçidinden (5000) gelir. Platform çağrıları ağ geçidinden, çağıranın token'ıyla.
- Her sorgu `TenantId` ile; başka kiracının önerisi 404 (üst veri sızmaz). Temsilciye başkasının önerisi 404.
- Soft delete kuralı aynen; öneri silinmez.
- Platform / MOD-0023 cevap vermezse gönderim 503 (`proposal_approver_unavailable` / `proposal_workflow_unavailable`),
  hiçbir şey yazılmaz. Okumada uzlaştırma hata verirse okuma bozulmaz (fail-open; ön sipariş kuralı).
- Öneri kişisel veri taşır (hekim adı, telefon, e-posta): denetim kaydına değer yazılmaz, yalnız nesne kimliği ve tür
  (AUD-001 §3; `CreateAccountCommand.cs` yorumu). Günlüğe kişisel veri yazılmaz.
- GlobalEntity kullanılmaz.

## 9. Layout & Shell Contract

- `shell: tenant`. Web sayfası `Views/CRM/AccountContactProposals/Index.cshtml` içinde `Layout = "_LayoutTenantShell"` açıkça
  yazılır (CRM ekranlarının bugünkü layout'u: `frontend/Diten.Web/Views/CRM/Accounts/Index.cshtml:8` ve
  `frontend/Diten.Web/Views/CRM/Contacts/Index.cshtml:8`). Kabul: AC-29.
- Yetkisiz kullanıcıya sayfa iskeleti çizilmez, yönlendirme yapılmaz (UAS-001).

## 10. Backend File Convention

Golden Reference birebir:

```text
Features/AccountContactProposal/
├── Commands/   SubmitAccountContactProposalCommand.cs · WithdrawAccountContactProposalCommand.cs · DecideAccountContactProposalCommand.cs · ApplyAccountContactProposalOutcomeCommand.cs
├── Queries/    GetAccountContactProposalListQuery.cs · GetAccountContactProposalByIdQuery.cs · CheckAccountContactProposalDuplicatesQuery.cs · GetAccountContactProposalDuplicatesQuery.cs
├── Handlers/
│   ├── CommandHandlers/  SubmitAccountContactProposalHandler.cs · WithdrawAccountContactProposalHandler.cs · DecideAccountContactProposalHandler.cs · ApplyAccountContactProposalOutcomeHandler.cs
│   └── QueryHandlers/    GetAccountContactProposalListHandler.cs · GetAccountContactProposalByIdHandler.cs · CheckAccountContactProposalDuplicatesHandler.cs · GetAccountContactProposalDuplicatesHandler.cs
├── Validators/ SubmitAccountContactProposalValidator.cs · DecideAccountContactProposalValidator.cs
├── AccountContactProposalApplier.cs · AccountContactProposalDuplicateFinder.cs · AccountContactProposalApproverResolver.cs
└── AccountContactProposalModels.cs
```

Toplu silme yok (öneri silinmez). Handler yalnız orkestrasyon yapar; kurallar uygulayıcı, mükerrer bulucu ve çözücüdedir
(handler-design).

## 11. Frontend File Contract

**Web (DL-5) — slim dosya seti.** Form alanı sayısı 3 (karar, ret nedeni, mükerrer gerekçesi) ≤ 8 → slim. Web'de öneri
oluşturma yok; `_CreateEditOffcanvas.cshtml` karar formunu taşır.

```text
Views/CRM/AccountContactProposals/
├── Index.cshtml (Layout = "_LayoutTenantShell") · _Filter.cshtml · _DataTable.cshtml (data-dt-standard="v2", sunucu tarafı)
├── _IndexL10n.cshtml · _CreateEditOffcanvas.cshtml (karar formu) · _DetailsQuickView.cshtml (önce / sonra, mükerrerler, durum geçmişi)
└── AccountContactProposalsIndex.cs
wwwroot/assets/js/CRM/AccountContactProposals/  index.js · index.l10n.js
```

- Ekran tasarımı **mockup sorusuna bağlıdır** (OD-7): yeni Web sayfası paketlenmeden önce sahibe mockup isteyip
  istemediği sorulur. Bu paket ekranı tasarlamaz; yalnız dosya setini ve davranışı sabitler.
- Work Center bağlantısı `?id={id}` ile açılınca ilgili önerinin hızlı görünümü açılır (W3 emsali:
  `WorkflowApprovalCore.cs:42-44`).
- Liste ekranına dokunulduğunda `verify_datatable_page.py . --area CRM --module AccountContactProposals --format gaps`
  koşturulur (BL-440).
- Kiracı modülü: bütün görünen metinler 7 dilde (en, tr, fr, es, zh, ar, ru); bildirim şablonları da 7 dilde.
- Mobil ekran mobil ekibin işidir; sözleşme "Mobil sözleşme" bölümündedir.

## 12. Validation Rules

| Alan / kural | Kural | Hata |
|---|---|---|
| `Kind` | altı değerden biri | 400 `proposal_kind_invalid` |
| `Values` / `Changes` | yalnız §4.2 alanları | 400 `proposal_field_not_allowed` |
| `Changes` | en az bir alan; `after` ≠ bugünkü değer | 400 `proposal_no_change` |
| Hedef alan değerleri | hedef komutun kendi doğrulayıcısı ve referans denetimi (kuru çalıştırma, temsilcinin token'ıyla) | 400 + hedef komutun kodu |
| `TargetId` | var, silinmemiş, aynı kiracı, temsilciye görünür | 404 `proposal_target_not_found` |
| `TargetVersion` | gönderimde bugünkü sürüme eşit | 409 `proposal_target_version_conflict` |
| Aynı hedefe bekleyen öneri | yok | 409 `proposal_pending_exists` |
| Mükerrer | eşleşme varsa `DuplicateAcknowledged` | 409 `proposal_duplicate_suspected` |
| `Note` | ≤ 1000 | 400 |
| Karar `reason` | `reject` için zorunlu, ≤ 1000 | 400 `proposal_rejection_reason_required` |
| `overrideDuplicates` + gerekçe | eşleşmeli onayda zorunlu | 409 `proposal_duplicate_suspected` |

## 13. Failure Path to Verify

| Senaryo | Beklenen |
|---|---|
| İzinsiz çağrı | 403, CRM zarfı `permission_denied` (MOD-0149-FU01) |
| Başka kiracının / başka temsilcinin önerisi | 404 |
| Onaylayan çözülemedi / Platform kapalı | 503 `proposal_approver_unavailable`, hiçbir şey yazılmaz |
| MOD-0023 kapalı / şablon yok | 503 `proposal_workflow_unavailable` / 409 `proposal_workflow_template_missing`, hiçbir şey yazılmaz |
| İki onaylayan aynı anda karar | ilk kazanır; ikinci 409 `proposal_not_pending` |
| Temsilci kendi önerisine karar | 403 `proposal_self_decision` |
| Hedef o arada değişti | `apply_failed` / `proposal_target_changed`; bildirim |
| Onaylanan yeni kurum o arada mükerrer oldu | `apply_failed` / hedef komutun kodu |
| Geri çekilen öneriye karar | 409 `proposal_not_pending` |
| Work Center eylem ucuna onay / ret / bilgi iste / devret | 409 `WORK_ITEM_DECISION_AT_SOURCE`; görev ve öneri değişmez |
| Olay yolunda sonuç (yarıda kalan karar) | uygulayıcı kiracı kapsamıyla uygular; token yokluğu 401 / 503'e dönüşmez |
| Panel dışından onay (MOD-0023 ucu doğrudan) | `apply_failed` / `proposal_decided_outside_panel`; ana kayıt değişmez; bildirim |

## 14. Authorization Convention

- Biçim PKS-001: `crm.account-contact-proposal.{create|read|approve|read-all}` (kiracı servisi, `crm.*` ad alanı).
- Aktör: temsilci (insan), onaylayan (insan), uygulayıcı (sistem — karar verenin adına; denetim kaydında aktör karar veren,
  kanal `crm` / `mobile` / `workflow` — sonuncusu panel dışı karar).
- Her uçta `[HasPermission]`. `approve` anahtarı tek başına karar yetkisi vermez: çağıran o turun adayı olmalıdır.

## 15. Gateway / API Routing Decision

Yeni rota gerekli: `/api/crm/account-contact-proposals` ve `/api/crm/account-contact-proposals/{everything}` → CRM (5061),
bugünkü CRM rotalarının kalıbıyla (`ocelot.json`'da `/api/crm/accounts` ve `/{everything}` çifti). Görev `integration-agent`'a
verilir; bu paket `ocelot.json`'a dokunmaz. Platform onaylayan okuması bugünkü
`/api/platform/organization/seats/{everything}` rotasının altında kalırsa yeni rota gerekmez (DL-2'de ölçülür).

## 16. Acceptance Criteria

- [ ] AC-1 (zorunlu) — Temsilci `crm.account-contact-proposal.create` ile altı türden her biri için öneri açar; yanıt 201, `status = pending`, `approval.level` dolu.
- [ ] AC-2 (zorunlu) — §4.2 dışındaki bir alan içeren öneri 400 `proposal_field_not_allowed` döner ve kayıt yazılmaz.
- [ ] AC-3 (zorunlu) — Hedef komutun doğrulayıcısının reddedeceği değer (ör. yayımlanmamış `AccountType`) gönderimde 400 döner; kod hedef komutunkiyle aynıdır.
- [ ] AC-4 (zorunlu) — Başka kiracının hedefi ya da önerisi 404 döner; yanıtta hedefin adı ya da alanları yoktur.
- [ ] AC-5 (zorunlu) — Temsilci başka bir temsilcinin önerisini okuyamaz (404); listesinde yalnız kendi önerileri vardır.
- [ ] AC-6 (zorunlu) — Değişiklik önerisinde `before` değerleri sunucu tarafından hedefin gönderim anındaki değerlerinden doldurulur; istemcinin gönderdiği `before` yok sayılır.
- [ ] AC-7 (zorunlu) — Aynı hedefe ikinci bekleyen değişiklik önerisi 409 `proposal_pending_exists` ve var olan önerinin kimliğiyle döner.
- [ ] AC-8 (zorunlu) — Temsilci kendi `pending` önerisini geri çeker; durum `withdrawn`, MOD-0023 turu iptal edilir; `withdrawn` öneriye karar 409 döner.
- [ ] AC-9 (zorunlu) — Öneri hiçbir uçtan silinemez; soft delete alanları hiçbir akışta `true` olmaz.
- [ ] AC-10 (zorunlu) — Temsilcinin bölge yöneticisi aynı tüzel kişilikte ve dolu ise yalnız onun sahipleri aday olur (`level = area-manager`).
- [ ] AC-11 (zorunlu) — Bölge yöneticisi yoksa (boş ya da başka tüzel kişilikte) ülke yöneticisinin sahipleri aday olur (`level = head-of-country`).
- [ ] AC-12 (zorunlu) — İkisi de yoksa kiracı Admin rolündeki kullanıcılar aday olur (`level = tenant-admin`); temsilci Admin ise aday listesinde yoktur.
- [ ] AC-13 (zorunlu) — Platform onaylayan okuması cevap vermezse gönderim 503 `proposal_approver_unavailable` döner ve ne öneri ne MOD-0023 örneği yazılır.
- [ ] AC-14 (zorunlu) — MOD-0023 şablonu yoksa 409 `proposal_workflow_template_missing`, MOD-0023 kapalıysa 503; ikisinde de öneri yazılmaz.
- [ ] AC-15 (zorunlu) — Gönderilen öneri Work Center'da adayın görev listesinde başlık, alt başlık ve `/CRM/AccountContactProposals?id=` bağlantısıyla görünür.
- [ ] AC-16 (zorunlu) — Onaylayan `reject` kararını nedensiz gönderirse 400 `proposal_rejection_reason_required`; nedenle gönderirse öneri `rejected` olur ve neden kaydedilir.
- [ ] AC-17 (zorunlu) — Temsilci kendi önerisine karar veremez (403 `proposal_self_decision`); aday olmayan `approve` sahibi 403 `proposal_not_approver` alır.
- [ ] AC-18 (zorunlu) — İki eşzamanlı karardan yalnız ilki uygulanır; ikincisi 409 `proposal_not_pending` alır ve ana kayıt bir kez yazılır.
- [ ] AC-19 (zorunlu) — `account.create` onaylanınca kurum `ACC-YYYY-000000` kodlu olarak oluşur, öneri `applied` olur ve `AppliedTargetId` kurumun kimliğidir.
- [ ] AC-20 (zorunlu) — `contact.create` bağlı önerisi onaylanınca hekim ve bağ birlikte oluşur; bağ yazılamazsa öneri `apply_failed` olur ve oluşan hekim kaydı neden koduyla raporlanır.
- [ ] AC-21 (zorunlu) — Her `*.update` türü onaylanınca yalnız önerilen alanlar değişir; öteki alanlar ve hedefin kodu değişmez.
- [ ] AC-22 (zorunlu) — Hedefin önerilen bir alanı gönderimden sonra değiştiyse onay `apply_failed` / `proposal_target_changed` üretir ve hedef değişmez; değişen alan önerilmemişse öneri güncel sürümle uygulanır.
- [ ] AC-23 (zorunlu) — Olay yoluyla gelen sonuç (MOD-0023 tamamlanma olayı) ve okuma sırasında uzlaştırma aynı uygulama noktasından geçer; aynı sonuç iki kez gelirse ikinci etkisizdir.
- [ ] AC-24 (zorunlu) — Ret, onay ve uygulanamadı durumlarında temsilciye bildirim gider; ret bildirimi nedeni taşır; bildirim hatası kararı geri almaz.
- [ ] AC-25 (zorunlu) — Gönderimde var olan kayıtla ya da bekleyen öneriyle eşleşme varsa ve `duplicateAcknowledged` yoksa 409 `proposal_duplicate_suspected` eşleşmelerle döner; temsilciye görmediği kaydın adı dönmez.
- [ ] AC-26 (zorunlu) — Eşleşmeli öneriyi onaylayan `overrideDuplicates` ve gerekçe göndermeden onaylayamaz; gerekçe karara yazılır.
- [ ] AC-27 (zorunlu) — `POST /duplicate-check` hiçbir kayıt yazmaz ve gönderimle aynı eşleşmeleri döner.
- [ ] AC-28 (zorunlu) — Dört yazma komutunun her biri başarıda merkezi denetim kaydı yazar (`ICentralAuditDeclaration`); kayıtta kişisel veri değeri yoktur.
- [ ] AC-29 (zorunlu) — Web listesi `Layout = "_LayoutTenantShell"` ile çizilir; `approve` ya da `read-all` olmayan kullanıcıya iskelet çizilmez ve yönlendirme olmaz.
- [ ] AC-30 (zorunlu) — Web listesi ve hızlı görünüm 7 dilde metin taşır; eksik anahtar yoktur (`resx-check`).
- [ ] AC-31 (zorunlu) — `verify_datatable_page.py` Web listesi için sapma vermez.
- [ ] AC-32 (zorunlu) — Mobil sözleşmedeki her hata kodu CRM zarfının `errors` dizisinde makine kodu olarak döner (MOD-0149-FU01 biçimi).
- [ ] AC-33 (isteğe bağlı) — Ofis yazma uçlarının (`crm.account.create` vb.) davranışı değişmez; var olan testleri yeşil kalır.
- [ ] AC-34 (zorunlu) — `DecisionSurface = source` ile başlayan görev kartta `actionDepth = deeplink`, eylemsiz ve bağlantılı görünür; alanı göndermeyen başlatmada kart bugünkü eylemleriyle aynı kalır.
- [ ] AC-35 (zorunlu) — `source` görevine Work Center eylem ucundan gelen dört eylemin her biri 409 `WORK_ITEM_DECISION_AT_SOURCE` döner; onay görevi ve öneri değişmez; örnek okunamazsa da reddedilir.
- [ ] AC-36 (zorunlu) — `source` + boş `DeepLinkUrl` başlatması 400 döner, örnek yazılmaz.
- [ ] AC-37 (zorunlu) — CRM panelindeki onay ve ret aynı MOD-0023 görevini kapatır; ikinci görev oluşmaz.
- [ ] AC-38 (zorunlu) — Work Center ve MOD-0023 üretim kodunda `crm.account-contact-proposal` ya da başka bir CRM nesne türü adı geçmez.
- [ ] AC-39 (zorunlu) — `DecisionIntent` olmadan gelen onay (olay yolu ve uzlaştırma ayrı ayrı) ana kayda yazmaz; öneri `apply_failed` / `proposal_decided_outside_panel` olur, karar verene ve temsilciye bildirim gider.
- [ ] AC-40 (zorunlu) — Panelde başlayıp yarıda kalan onay, niyet eşleştiği için olay yoluyla uygulanır; panel dışından gelen ret `rejected` olur ve nedeni taşır.

## 17. Test Expectations

### 17.1 Sabotaj → onu yakalayan test

| # | Sabotaj (üretim kodunda) | Kırmızıya dönen test | AC |
|---|---|---|---|
| S-1 | İzinli alan listesine `AccountCode` eklemek | `Submit_rejects_field_outside_allow_list` | AC-2 |
| S-2 | Kuru doğrulamayı atlamak | `Submit_runs_target_validator` | AC-3 |
| S-3 | Depo sorgusundan `TenantId` süzgecini kaldırmak | `Foreign_tenant_proposal_is_404` | AC-4 |
| S-4 | Listede `ProposedBy` süzgecini kaldırmak | `Rep_sees_only_own_proposals` | AC-5 |
| S-5 | İstemcinin `before` değerini kabul etmek | `Before_values_come_from_server` | AC-6 |
| S-6 | Bekleyen öneri tekilliğini kaldırmak | `Second_pending_change_is_409` | AC-7 |
| S-7 | Tüzel kişilik süzgecini çözücüden kaldırmak | `Area_manager_in_other_legal_entity_is_skipped` | AC-10, AC-11 |
| S-8 | Admin basamağında temsilciyi dışlamamak | `Rep_is_never_own_approver` | AC-12, AC-17 |
| S-9 | Platform hatasında boş aday listesiyle devam etmek | `Platform_down_writes_nothing` | AC-13 |
| S-10 | Ret nedeni denetimini kaldırmak | `Reject_without_reason_is_400` | AC-16 |
| S-11 | Uygulama noktasındaki `pending` denetimini kaldırmak | `Concurrent_decisions_apply_once` | AC-18, AC-23 |
| S-12 | Sürüm farkında alan karşılaştırmasını atlamak | `Changed_target_field_fails_apply` | AC-22 |
| S-13 | Güncelleme uygulamasında bütün alanları göndermek | `Update_touches_only_proposed_fields` | AC-21 |
| S-14 | Bildirim hatasını yukarı fırlatmak | `Notifier_failure_keeps_decision` | AC-24 |
| S-15 | Mükerrer yanıtında görünürlük süzgecini kaldırmak | `Rep_sees_no_name_of_invisible_duplicate` | AC-25 |
| S-16 | Onayda mükerrer gerekçesini istememek | `Duplicate_override_requires_reason` | AC-26 |
| S-17 | `duplicate-check`'te kayıt yazmak | `Duplicate_check_writes_nothing` | AC-27 |
| S-18 | Bir komuttan `ICentralAuditDeclaration`'ı kaldırmak | `Proposal_commands_are_audited` (+ AUD-001 mimari testi) | AC-28 |
| S-19 | Bağ yazımı hatasını yutmak | `Contact_with_link_failure_is_apply_failed` | AC-20 |
| S-20 | Geri çekmede MOD-0023 iptalini atlamak | `Withdraw_cancels_round` | AC-8 |
| S-21 | Türlerden birinin gönderim dalını kaldırmak | `Submit_accepts_each_kind` (altı tür için ayrı satır) | AC-1 |
| S-22 | Depoya `IsDeleted = true` yazan bir yol eklemek | `Proposal_is_never_soft_deleted` | AC-9 |
| S-23 | Şablon yokken öneriyi yine de yazmak | `Missing_template_writes_nothing` | AC-14 |
| S-24 | Başlatma isteğinden bağlantıyı (`DeepLinkUrl`) çıkarmak | `Work_item_carries_title_and_link` | AC-15 |
| S-25 | `account.create` uygulamasında `AccountCode` göndermek | `Approved_account_gets_acc_code` | AC-19 |
| S-26 | Sayfada izin denetimini kaldırmak | `Proposals_page_without_permission_draws_no_shell` | AC-29 |
| S-27 | Bir dilde kaynak anahtarını silmek | `resx-check` (7 dil) | AC-30 |
| S-28 | `_DataTable.cshtml`'den `data-dt-standard="v2"`'yi silmek | `verify_datatable_page.py` | AC-31 |
| S-29 | Bir hatada makine kodunu zarfa koymamak | `Every_error_carries_machine_code` | AC-32 |
| S-30 | Ofis `POST api/crm/contacts` izin anahtarını değiştirmek | var olan `ContactController` izin testleri | AC-33 |
| S-31 | Yansıtmada `source` dalını kaldırmak | `Source_decision_card_has_only_open` | AC-34 |
| S-32 | Göndericideki `source` reddini kaldırmak | `Card_actions_are_refused_for_source_decision` (dört eylem ayrı satır) | AC-35 |
| S-33 | Örnek okunamayınca eylemi geçirmek | `Unreadable_instance_refuses_card_action` | AC-35 |
| S-34 | Bağlantı zorunluluğunu kaldırmak | `Source_decision_requires_deep_link` | AC-36 |
| S-35 | Karar ucunda MOD-0023 çağrısını atlamak | `Panel_decision_closes_the_same_task` | AC-37 |
| S-36 | Kurala CRM nesne türü adı yazmak | `Work_center_rule_names_no_crm_object_type` | AC-38 |
| S-37 | Niyet denetimini kaldırmak | `Approval_outside_panel_is_not_applied` (olay ve uzlaştırma ayrı satır) | AC-39 |
| S-38 | Niyet eşleşse de olay yolunda uygulamamak | `Interrupted_panel_approval_is_completed` | AC-40 |

### 17.2 Diğer testler

- Entegrasyon (Mongo): indeksler, eşzamanlı iki karar, olay + uzlaştırma ikilisi.
- Platform (OD-2): onaylayan okumasının üç basamağı, kiracı uyuşmazlığında kimse dönmemesi, başkasının koltuğu için
  `platform.organization-seats.read` kuralı (`OrganizationLineManagers.cs:30-49` emsali).
- Mimari: her uçta `[HasPermission]`; AUD-001 defterinde CRM `Debt` sayısı değişmez, yeni komutlar borca girmez.
- Web: `verify_datatable_page.py`, `resx-check`, sayfa yardımı defteri.

### 17.3 Canlı E4 denetimi

- **E-0 (salt okuma, DL-2'den önce):** canlı kiracıda temsilcilerin birincil koltuğu, yönetici zinciri, tüzel kişiliklerin
  kök birim yöneticisi ve Admin rol sahipleri sayılır; OD-1 önerisinin canlı organizasyon şemasında bölge yöneticisini
  bulup bulmadığı sahibe raporlanır.
- **E-1:** test temsilcisi hekim önerir → bölge yöneticisinin Work Center'ında görev → ret (neden) → temsilci bildirimi;
  yeniden gönder → onay → hekim CRM'de, öneri `applied`.

## 18. Ready-for-dev Checklist

- [x] OD-1, OD-2, OD-3 karara bağlandı; A-6 kapandı (yön: sahip kararı crm-dcr-od-01, 2026-12-21; uygulayıcı: Work Center sahibinin cevabı, 2026-12-23). Kalan: OD-1 için E-0 canlı ölçümü.
- [ ] OD-5: Auth sahibinin katalog satırları için XMC-001 izni yazılı. Koşullu cevap alındı (2026-12-23): satırların adı ve kapsamı §3.10'da yazılıdır; izin, Auth sahibinin paketi onaylamasıyla geçerli olur.
- [x] OD-11 karara bağlandı (sahip kararı, 2026-12-23).
- [ ] Work Center sahibi paketi onayladı (§3.4.1).
- [ ] E-0 ölçümü sahibe raporlandı.
- [ ] Web ekranı için mockup sorusu soruldu ve cevabı yazıldı (OD-7).
- [ ] CT-APR-02 bağımsız inceleme UYGUN; CT-APR-01 onay satırı (yüksek risk, yazandan farklı onaylayan).
- [ ] `verify_module_id.py --check-id MOD-0149-FU03 --parent MOD-0149` yeniden 0; `pack_readiness.py` 0 ENGEL.
- [ ] Mobil sözleşme mobil ekibe iletildi (iletim sahibin kararı).

## 19. Implementation Notes

- **Ölçülen emsaller.** Onaylayan okuması ve aday listesi: ön sipariş (`PreOrderApprovalService.cs:53-66`,
  `PreOrderClients.cs:190-258`). Tur / karar / görevler ayrılığı / Work Center yorumunun geçmişten okunması: CRM genel onay
  akışı (`WorkflowApprovalCore.cs:139-143`, `:249-253`, `:373-375`). Olay yönlendirmesi: `ClaimWorkflowOutcomeConsumer.cs:14-33`.
- **Bölge yöneticisi kodu.** CRM'de pozisyon kodundan rol tanıyan tek yer bölge modülünün geçici kuralıdır
  (`TerritoryPositionPolicy.cs:18-27`: `area-manager`, `hoc` anahtarları; kod `tr-area-manager` gibi sonekle eşleşir).
  RCS-001'e göre pozisyon kodu OTOMATİK `POS` olacak (`record-coding-standard.md` §3, "Pozisyon (kadro)" satırı); otomatik
  kod rol anlamı taşımaz. Bu yüzden onaylayan tanıması pozisyon koduna dayandırılmaz (OD-1).
- **Denetim borcu.** Uygulanan kişi ve bağ komutları bugün defterin `## Bilinen borç` bölümündedir
  (`tests/architecture/audit-ledger/Diten.CrmService.md:117`, `:158`, `:183`, `:197`); çağrıldıklarında merkezi kayıt yazmazlar. Önerinin karar ve uygulama
  komutu kendi kaydını yazar (nesne = hedef); borç satırları bu pakette değişmez.
- **Plan.** Plan satırı bu pakete verilmedi (plan dosyası depoda değil): dilim tablosunda `plan kimliği yok` /
  `plan satırı yok`.
- **Kaynak karar:** `docs/records/decisions/2026-12/crm-rep-account-contact-proposal-approval-decision-01.md` (K-DCR-1,
  sahip cevapları A-1…A-5, A-6 cevabı 2026-12-23).

## 20. Follow-up Items

- Bekleyen öneriye dayanan öneri (önce kurum, sonra o kuruma hekim) — takip paketi.
- Web'de temsilcinin öneri açması — takip paketi.
- Mobil anlık bildirim (OD-9) — Platform bildirim kanalı gelince.
- Kişi ve bağ komutlarının denetim borcundan çıkarılması — AUD-001 ayrı işi.
- Pozisyonda rol türü alanı (OD-1 seçenek b seçilirse) — MOD-0288 takip paketi.

## 21. Audited Events (Denetlenen Olaylar)

**Servisin denetim altyapısı bugün var mı?** Evet: `crm-merkezi-iletim | b | işaret | ICentralAuditDeclaration`
(`tests/architecture/audit-ledger/Diten.CrmService.md:18`).

| Komut | Olay adı | Nesne (tür) | Yol | İstisna sınıfı + gerekçe |
|---|---|---|---|---|
| `SubmitAccountContactProposalCommand` | Create | AccountContactProposal | b | — |
| `WithdrawAccountContactProposalCommand` | Cancel | AccountContactProposal | b | — |
| `DecideAccountContactProposalCommand` | Approve / Reject | AccountContactProposal (+ uygulanırsa hedef kimliği) | b | — |
| `ApplyAccountContactProposalOutcomeCommand` (sistem; olay ya da uzlaştırma) | Approve / Reject | AccountContactProposal | b | — ; aktör karar veren, yoksa `System` (ön sipariş arka plan işi kalıbı, defter 2026-11-13 notu) |

Kayıtta kişisel veri değeri yoktur; "ne değişti" ayrıntısı önerinin kendi `Changes` alanında durur. K2 sınıfı değil: kimlik,
rol / izin, kiracı durumu, GxP ya da özel nitelikli veri değişmez.

## Page Help (UXH-001)

Web listesi (DL-5) için sayfa yardımı defterine satır: ne işe yarar (temsilci önerilerini onaylama), kim görür (onaylayan,
tümünü okuyan), karar nasıl verilir (hızlı görünüm → karar formu; ret nedeni zorunlu). Metin 7 dilde.

## Mobil sözleşme (mobil ekip)

**Uçlar** §3.9. Zarf MOD-0149-FU01 biçimi: `{ data, errors: [mesaj, kod], … }`; mobil makine kodunu okuyup kendi metnini
gösterir.

**Öneri açma gövdesi (örnek alanlar):**

```json
{ "kind": "contact.create", "values": { "firstName": "…", "lastName": "…", "specialty": "…", "cityRef": "…" },
  "link": { "accountId": "…", "roleCode": "…", "isPrimary": false },
  "note": "…", "duplicateAcknowledged": false, "previousProposalId": null }
```

Değişiklik: `{ "kind": "account.update", "targetId": "…", "targetVersion": 7, "changes": [{ "field": "addressLine", "after": "…" }] }`.

**Yanıt:** `{ id, code?, kind, status, approval: { level, positionName }, duplicates: [{ type, id?, name?, city? }], duplicateHiddenCount }`.

**Hata kodları:**

| HTTP | Kod | Mobilde |
|---|---|---|
| 400 | `proposal_kind_invalid`, `proposal_field_not_allowed`, `proposal_no_change`, hedef komutun doğrulama kodları | alanı işaretle |
| 403 | `permission_denied`, `proposal_self_decision`, `proposal_not_approver` | düğmeyi gizle / bilgi ver |
| 404 | `proposal_not_found`, `proposal_target_not_found` | listeyi yenile |
| 409 | `proposal_pending_exists` (+ `existingProposalId`), `proposal_target_version_conflict`, `proposal_duplicate_suspected` (+ eşleşmeler), `proposal_not_pending`, `proposal_workflow_template_missing` | eşleşmeleri göster, onay iste / kaydı yeniden oku |
| 503 | `proposal_approver_unavailable`, `proposal_workflow_unavailable` | daha sonra yeniden dene; taslak cihazda kalır |

**Mobil davranışı:** öneri akışı gelene kadar ekleme / düzenleme düğmeleri gizli kalır (karar kaydı "Sonuçlar"); akış
gelince düğmeler "Öner" olarak, `crm.account-contact-proposal.create` taşıyan kullanıcıya görünür. Sonuç "Önerilerim"
listesinden okunur (OD-9).

## Açık kararlar (OD)

| # | Soru | CT önerisi | Kim | ENGEL mi | Bekletilen dilim |
|---|---|---|---|---|---|
| OD-1 | Bölge yöneticisi ve ülke yöneticisi pozisyonu nasıl tanınır? Pozisyonda tür alanı yok (`Position.cs:5-27`) | (c) tür aranmaz: temsilcinin koltuğundan yukarı, aynı tüzel kişilikteki ilk dolu yönetici koltuğu = bölge yöneticisi; tüzel kişiliğin kök organizasyon biriminin yönetici pozisyonu = ülke yöneticisi. Seçenekler: (a) pozisyon kodu soneki (`TerritoryPositionPolicy.cs:18-27`) — RCS-001 otomatik `POS` koduyla bozulur; (b) Platform pozisyonuna rol türü alanı — MOD-0288 değişikliği | commercial-suite sahibi (E-0 ölçümüyle) | kapandı — sahip kararı crm-dcr-od-01 (2026-12-21): CT önerisi kabul — E-0 canlı salt-okuma ölçümü kod öncesi yine yapılır | DL-2 |
| OD-2 | Üç basamaklı onaylayan okuması nerede ve kim yazar? | Platform'da yeni `seats/{userId}/proposal-approvers` okuması; Platform bizim ekibin, MOD-0288 alanı olduğu için XMC-001 sorusu | commercial-suite sahibi + Platform (MOD-0288) sahibi | kapandı — sahip kararı crm-dcr-od-01 (2026-12-21): CT önerisi kabul | DL-2 |
| OD-3 | Önerinin görünen kodu olsun mu? | Evet, OTOMATİK `DCR`, ortak servisten; RCS-001 §3 satırı `.antigravity` onayı ister | commercial-suite sahibi + kullanıcı (`.antigravity`) | kapandı — sahip kararı crm-dcr-od-01 (2026-12-21): CT önerisi kabul (`.antigravity` RCS-001 §3 satırı dahil; kod dilimiyle yazılır) | DL-1 |
| OD-4 | Son basamak hangi rol: `Admin` mı `TenantAdmin` mı? Canlıda ikisi de var | `Admin` (A-1 ifadesi) | commercial-suite sahibi | hayır | DL-2 |
| OD-5 | Auth kataloğuna dört satır (XMC-001) | MOD-0149-FU02'deki katalog izni kalıbı | Auth sahibi | hayır (yazılı izin ready-for-dev'den önce) | DL-1 |
| OD-6 | Aynı pozisyonda birden çok sahip: hepsi aday, ilk karar kazanır mı? | Evet (ön sipariş kuralı) | commercial-suite sahibi | hayır | DL-2 |
| OD-7 | Web listesi ve inceleme paneli için mockup | Sahibe sorulur; sorulmadan ekran yazılmaz | commercial-suite sahibi | hayır | DL-5 |
| OD-8 | Mükerrer anahtarları ve eşik (§3.6) | §3.6 tablosu | commercial-suite sahibi | hayır | DL-4 |
| OD-9 | Mobil anlık bildirim | Şimdilik yok; mobil listeyi okur | commercial-suite sahibi + mobil ekip | hayır | DL-3 |
| OD-10 | Önerilebilen alan listesi (§4.2) | §4.2 tablosu | commercial-suite sahibi | hayır | DL-1 |
| OD-11 | Aday, CRM paneli yerine MOD-0023 onay ucunu doğrudan çağırırsa ne olsun? (kart kapalı, uç açık; mükerrer listesi görülmemiş olur) | Öneri uygulanmaz: `apply_failed` / `proposal_decided_outside_panel`, karar verene ve temsilciye bildirim; temsilci yeniden gönderir | commercial-suite sahibi | **kapandı** — sahip kararı 2026-12-23, öneri aynen | DL-2 |
| A-6 | Kart nasıl davranır, Work Center tarafını kim yapar? | Kartta yalnız "Aç" | commercial-suite sahibi + Work Center sahibi | **kapandı** — yön: crm-dcr-od-01 (2026-12-21); uygulayıcı: kodu commercial-suite yazar, paketi ve kodu Work Center sahibi onaylar (2026-12-23, koşullar §3.4.1) | DL-2 |

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Çekirdek öneri kaydı — aç, oku, geri çek, izinler, kiracı, denetim, kayıt kodu (AC-1…AC-9, AC-28, AC-32; S-1…S-6, S-18, S-20) | Öneri kaydı, Durumlar, Uçlar, İzinler, Kayıt kodu (RCS-001), Entity Fields, Validation Rules, Authorization Convention, Gateway / API Routing Decision, Audited Events (Denetlenen Olaylar), Mobil sözleşme (mobil ekip), Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-2 | Onaylayan çözümü, MOD-0023 turu, Work Center görevi ve karar — DL-1'e dayanır (AC-10…AC-18, AC-34…AC-40; S-7…S-11, S-31…S-38) | Onaylayan çözümü (A-1), İş akışı turu ve Work Center görevi, Karar ve ana kayda uygulama, Failure Path to Verify, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-3 | Ana kayda uygulama ve bildirim — DL-2'ye dayanır (AC-19…AC-24; S-12…S-14, S-19) | Karar ve ana kayda uygulama, Bildirim, Runtime Constraints, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-4 | Mükerrer denetimi — DL-1'e dayanır (AC-25…AC-27; S-15…S-17) | Mükerrer denetimi (A-3), Validation Rules, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-5 | Web listesi ve inceleme paneli, 7 dil, sayfa yardımı — DL-2'ye dayanır (AC-29…AC-31) | Frontend File Contract, Layout & Shell Contract, Page Help (UXH-001), Acceptance Criteria | CT-E2 | plan kimliği yok | plan satırı yok |

Dağıtım kuralı: DL-1…DL-4 canlıya **birlikte** çıkar (DL-1 tek başına onaylayansız öneri biriktirir). Mobil "Öner"
düğmeleri ancak DL-1…DL-4 canlıdayken açılır. DL-5 Web'de karar panelini getirir; kart yalnız "Aç" verdiği için
onaylayan Web kullanıyorsa DL-5 de aynı dağıtımda çıkar. DL-5 olmadan karar yalnız mobil karar ucundan verilebilir. AC-33 her dilimde yeşil kalır.

## Handoff

- Paket `draft`. OD-1, OD-2, OD-3, A-6 ve OD-11 kapandı. Sıradaki adım: E-0 canlı ölçümü (salt okuma) ile birlikte
  CT-APR-02 bağımsız inceleme ve CT-APR-01 onay satırı (Work Center ve Auth sahibinin onayı dahil).
- Hazırlıkta Golden Reference slim dosya seti şablon alındı (Web yalnız DL-5); backend düzeni Golden Reference ile aynı.
- Bu paket kod, commit, push ya da dağıtım izni değildir.
