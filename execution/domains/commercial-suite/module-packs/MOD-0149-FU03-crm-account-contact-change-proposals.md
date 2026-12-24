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
target: TBD (sahip kararı K-DCR-1'deki istenen tarih 2026-12-22; OD-1/2/3 ve A-6 yönü 2026-12-21 sahip kararıyla kapandı; A-6 2026-12-23'te Work Center sahibinin cevabıyla kapandı; inceleme turu 1 bulguları 2026-12-24'te işlendi)
form_field_count: 3
risk: "HIGH — (1) yetki: temsilcinin doğrudan yazamadığı ana kayda onaylanan öneri sistem eliyle yazılır; onaylayanın yanlış çözülmesi yetkisiz kişiye karar verdirir; (2) Platform'a yeni okuma (onaylayan zinciri, XMC-001) ve Auth kataloğuna yeni anahtarlar (XMC-001); (3) iş akışı olay yolunda çağıran token'ı yok — ana kayda yazım ve referans doğrulaması bağlamsız çalışmalı; (4) kişisel veri (hekim adı, telefon, e-posta) bekleyen öneride saklanır; (5) mobil sözleşme yeni."
decision_ids: [K-DCR-1]
predecessor: MOD-0149 (Account kayıt sistemi) · MOD-0150 (Contact, AccountContactLink) · MOD-0168 (ön sipariş onay deseni, WP-VW-W6) · WP-VW-W3 (CRM genel onay akışı `WorkflowApprovalFlow`)
consumers: mobil uygulamalar (Android, iOS — mobil ekip) · Work Center (MOD-0023 görevi, Work Center sahibinin alanı) · Web CRM (onaylayan / tümünü okuyan)
dependencies:
  - MOD-0149 (parent — Account; `CreateAccountCommand`, `UpdateAccountCommand` aynen kullanılır)
  - MOD-0150 (Contact ve AccountContactLink; `CreateContactCommand`, `UpdateContactCommand`, `LinkContactToAccountCommand`, `UpdateAccountContactLinkCommand` aynen kullanılır)
  - MOD-0149-FU02 (satır görünürlüğü — temsilci yalnız gördüğü kayda değişiklik önerir; kodu 2026-12-24'te main'e girdi, `b321fb4b6`)
  - MOD-0023 (iş akışı örneği, onay görevi, karar; çalışma anı aday listesi `CandidatePrincipalIds`)
  - MOD-0288 / Platform organizasyon koltuğu (temsilcinin koltuğu, tüzel kişiliği, yönetici zinciri — yeni okuma OD-1, OD-2)
  - Platform bildirimleri (iç gönderim; yeni üç olay kodu, CRM manifesti)
  - Platform ortak kayıt kodu servisi MOD-0040-FU02 (öneri kodu, OD-3)
  - Diten.AuthService izin kataloğu (yeni dört anahtar, XMC-001 — OD-5) ve rol kullanıcılarını okuyan iç uç (OD-12)
  - MOD-0023-FU06 (planlı; "yalnız kendi başlattığını iptal eder" kuralı — geri çekme hibesinin ön koşulu, §3.4.2)
  - Work Center (görev kartı; genel "karar kaynağında" kuralı §3.4.1, A-6 — XMC-001 izni 2026-12-23)
---

# MOD-0149-FU03 — Temsilcinin müşteri ve kişi önerisi, bölge yöneticisi onayı

> **TASLAK (draft).** Bu paket kod, commit, push, PR ya da dağıtım izni değildir. Kod yalnız paket `ready-for-dev`
> olduktan sonra yazılır: bağımsız inceleme (CT-APR-02, yazandan ayrı oturum), onay satırı (CT-APR-01; yüksek risk,
> paketi yazmamış biri) ve sahip kararı gerekir. E-0 canlı ölçümü (§17.3) DL-2 kodundan önce yapılır;
> DL-1 onu beklemez.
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
- Sonuçlanan önerilerdeki kişisel verinin süresi dolunca silinmesi (§3.11).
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

- Bu paket MOD-0149 ve MOD-0150 nesnelerinin şemasını değiştirmez; yalnız komutlarını çağırır. İki istisna eklemelidir ve
  ofis davranışını değiştirmez: üç yaratma handler'ı uygulayıcı bağlamında önceden üretilmiş kimliği kullanır (§3.5.2);
  mükerrer araması için ayrı bir türetilmiş anahtar koleksiyonu tutulur (§3.6).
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
| `submitting` | İç durum: öneri yazıldı, MOD-0023 turu henüz doğrulanmadı; hiçbir listede görünmez | Gönderim |
| `pending` | Onay bekliyor; MOD-0023 turu açık | Tur başlayınca |
| `applying` | İç durum: onaylandı, ana kayda yazılıyor; dışarıya `pending` + `applying: true` olarak döner | Uygulayıcı (§3.5.2 kapısı) |
| `applied` | Onaylandı ve ana kayda yazıldı (`AppliedTargetId`, kurumda `AppliedTargetVersion` dolu) | Uygulayıcı |
| `apply_failed` | Onaylandı ama ana kayda yazılamadı ya da onay geçersiz sayıldı; neden kodu saklanır | Uygulayıcı |
| `rejected` | Reddedildi; neden zorunlu | Onaylayanın kararı |
| `withdrawn` | Temsilci karardan önce geri çekti | Temsilci |
| `closed` | Tur CRM dışında kapandı; neden `proposal_round_cancelled` ya da `proposal_round_timed_out` | MOD-0023 sonucu |
| `not_sent` | İç son durum: tur kesin olarak başlatılamadı; listede görünmez, değerleri hemen silinir | Gönderim |

**MOD-0023 sonuçlarının eşlemesi (kapalı liste):**

| Sonuç | Öneri | Bildirim |
|---|---|---|
| `approved` | §3.5 kuralları: `applied` ya da `apply_failed` | `approved` / `applyfailed` |
| `rejected` | `rejected` | `rejected` |
| `cancelled`, öneride `WithdrawRequestedAt` dolu | `withdrawn` | yok |
| `cancelled`, `WithdrawRequestedAt` boş | `closed` / `proposal_round_cancelled` | `closed` |
| `timed-out` | `closed` / `proposal_round_timed_out` | `closed` |

- **Gönderim sırası.** Doğrulama ve onaylayan çözümü geçmeden hiçbir şey yazılmaz. Sonra öneri `submitting` yazılır, tur
  `idempotencyKey = öneri kimliği` ile başlatılır, öneri `pending` olur. Kesin ret (şablon yok, 4xx) → `not_sent`. Sonuç
  bilinmiyorsa (zaman aşımı, 5xx) öneri `submitting` kalır ve 503 döner. Temsilci aynı `clientRequestId` ile yeniden
  gönderince ya da listesini okuyunca başlatma aynı anahtarla yinelenir; MOD-0023 var olan turu verir. Böylece ne yetim tur
  ne ikinci öneri doğar.
- Taslak durumu yoktur (taslağı mobil cihaz tutar).
- `applied`, `apply_failed`, `rejected`, `withdrawn`, `closed`, `not_sent` son durumlardır. **Yeniden gönderme (A-2):**
  temsilci reddedilen, uygulanamayan ya da kapanan öneriden yeni bir öneri açar (`PreviousProposalId` dolu); eski öneri
  değişmez.
- Silme yoktur; öneri soft delete edilmez, son durumuyla kalır. Taşıdığı kişisel veri §3.11'e göre silinir.

### 3.3 Onaylayan çözümü (A-1)

Pozisyon türü aranmaz (OD-1, sahip kararı 2026-12-21). `Position` kaydında tür alanı yoktur (`Position.cs:5-27`); basamak
adı (`level`) yalnız hangi adımın sonuç verdiğini söyler. Platform okuması şu algoritmayı uygular:

1. **`area-manager`:** temsilcinin birincil etkin koltuğundan (`LineManagerResolver.cs:51-57`) `ReportsToPositionId`
   zinciri boyunca yukarı çıkılır (`:66-87`; derinlik 32, döngüde durur). **Temsilcinin tüzel kişiliğindeki**, etkin ve
   temsilci dışında en az bir etkin sahibi olan **ilk** pozisyonun etkin sahipleri adaydır. Boş, etkin olmayan ya da başka
   tüzel kişilikteki pozisyon atlanır, yürüyüş sürer.
2. **`head-of-country`:** 1. adım kimseyi vermezse tüzel kişiliğin etkin kök organizasyon birimlerinin yönetici
   pozisyonlarının (`OrganizationUnit.cs:34` `ManagerPositionId`) temsilci dışındaki etkin sahipleri adaydır. Birden çok
   kök birim varsa hepsinin yöneticileri birlikte aday olur.
3. **`tenant-admin`:** 2. adım da kimseyi vermezse kiracının `Admin` rolündeki etkin kullanıcıları, temsilci hariç (OD-4).
   Kaynak Auth'ta yeni bir iç okuma ucudur (**OD-12**): bugünkü rol dizini yalnız rol adını kimliğe çevirir ve tek
   kullanıcının rolünü sorar (`AuthServiceApprovalRoleDirectory.cs:29-106`), rolün kullanıcılarını listeleyen uç yoktur.

| Uç durum | Sonuç |
|---|---|
| Temsilcinin etkin koltuğu yok (tüzel kişilik bilinmiyor) | doğrudan 3. adım |
| Temsilci 2. adımdaki tek yönetici | 3. adım |
| Üç adım da kimseyi vermez | 409 `proposal_approver_not_found`; hiçbir şey yazılmaz |
| Platform ya da Auth cevap vermez | 503 `proposal_approver_unavailable`; hiçbir şey yazılmaz; sonraki basamağa **düşülmez** |

- Uç (OD-2): `GET api/platform/organization/seats/{userId}/proposal-approvers` →
  `{ level: area-manager | head-of-country | tenant-admin | none, positionId?, positionName?, legalEntityId?, approvers: [{ userId, displayName }] }`.
  Bugünkü `line-managers` okuması (`OrganizationSeatsController.cs:45`) tüzel kişilik süzgeci ve son iki basamağı taşımaz.
- **Auth iç ucu (OD-12):** `GET api/internal/roles/{roleName}/active-users?tenantId=` — servis kimliğiyle, tek kiracı, yalnız
  etkin ve silinmemiş kullanıcı, yalnız kimlik ve görünen ad (e-posta dönmez), en çok 50 satır. Yalnız Platform çağırır;
  Gateway'e açılmaz. Kesin yol ve kimlik doğrulama biçimi Auth'un bugünkü iç uçlarının kalıbıdır (`InternalRolesController.cs`).
- CRM tarafı ön sipariş istemcisinin kalıbını alır (`PreOrderClients.cs:190-258`: Gateway, çağıranın token'ı, 3 sn bütçe,
  502/503/504'te bir yeniden deneme, hiç fırlatmaz). Sonuç öneriye yazılır (`Approval.Level`, `ApproverUserIds`,
  `ApproverPositionName`) ve MOD-0023'e çalışma anı adayı olarak gider (`ClaimReviewCore.cs:88-101` `CandidatePrincipalIds`).
- **Birden çok bölgesi olan temsilci (A-1 son cümlesi):** onaylayan bölge atamasından değil organizasyon şemasından
  bulunur; birincil koltuk tek olduğu için küme tektir. Aynı pozisyonda birden çok sahip varsa hepsi aday olur, **ilk karar
  kazanır** (OD-6; ön sipariş kuralı, `PreOrderApprovalService.cs:13-18`).

### 3.4 İş akışı turu ve Work Center görevi

- Nesne türü `crm.account-contact-proposal`; şablon kodu ayardan (`Crm:AccountContactProposals:Workflow:TemplateCode`),
  varsayılan `CRM-ACCOUNT-CONTACT-PROPOSAL`. Şablonun ilk adımında kendi pozisyonu yoktur (aday çalışma anında gelir);
  ret yorumu şablonda zorunludur (Work Center gönderici yorumu taşır, `WorkflowApprovalWorkItemActionDispatcher.cs:100-103`).
  Şablon yoksa 409 `proposal_workflow_template_missing`. Şablonu kiracı yöneticisi açar (yapılandırma; §7).
- **Şablonun kendi adayı varsa** MOD-0023 çalışma anı adaylarını yok sayar (`StartWorkflowInstanceHandler.cs:136-138`) ve
  görev A-1 dışındaki birine düşer. Bu yüzden `DecisionSurface = source` başlatmasında ilk adımın kendi adayı varken çalışma
  anı adayı da gelirse Platform 409 `WORKFLOW_RUNTIME_CANDIDATES_IGNORED` döner, tur açılmaz; CRM bunu
  `proposal_workflow_template_invalid` olarak verir. Alanı göndermeyen başlatmalar bugünkü gibi çalışır.
- Tur, kayıt ve karar CRM'in genel onay akışıyla yürür (`WorkflowApprovalCore.cs:162-197` gönderim, `:249-253` karar):
  `WorkflowApprovalKind` listesine yeni tür eklenir; gönderime isteğe bağlı aday listesi eklenir (eklemeli değişiklik;
  var olan iki tür aynen — ön siparişin `ClaimWorkflowStartRequest` ekiyle aynı biçim).
- Görev kartı Work Center'da bugünkü yedek çözücüyle görünür: başlatıcının verdiği başlık / alt başlık / bağlantı
  (`SnapshotApprovalSourceResolver.cs:14-16` her nesne türünü yanıtlar; `WorkflowApprovalWorkItemProvider.cs:143-175`
  önce sahibi olan çözücüyü, yoksa yedeği kullanır). Başlık: `{tür etiketi} · {kurum ya da hekim adı}`; hekimin
  başka bilgisi (telefon, e-posta, uzmanlık, adres) başlığa, alt başlığa ya da fişlere yazılmaz (sahip kararı 2026-12-24).
  Alt başlık: temsilcinin adı, bağlantı `/CRM/AccountContactProposals?id={id}`, fişler: tüzel kişilik öneki, ülke.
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
  (`WorkAggregationModels.cs:141-142`). Mobil Work Center'ın bu değeri nasıl çizdiği ölçülmedi.
- **Web görev ayrıntısı bugün "Aç" çizmez (ölçüldü):** eylem listesi boşsa ekran bağlantıya gelmeden "sizde değil" kartını
  döner (`WorkCenterNext/app.js:2732-2737`; bağlantı dalı `:2762`), kaynak kartı da `deeplink` değerinde düğmeyi gizler
  (`:4982`); düğme yalnız liste satırındadır (`:1966-1970`). Kural genel olarak eklenir: çağıranda açık duran, eylemsiz ve
  bağlantısı olan `deeplink` görevinde ayrıntı ekranı kaynağı açan tek düğmeyi çizer. Kod nesne türü adı taşımaz. Bu dosya
  2026-12-23 izninde yoktu; Work Center sahibinin izni **OD-13**.
- **Sunucu:** `WorkflowApprovalWorkItemActionDispatcher` `source` olan görevde dört eylemin (`approve`, `reject`,
  `requestInfo`, `delegate`) hepsini MediatR'dan önce 409 `WORK_ITEM_DECISION_AT_SOURCE` ile reddeder; görev değişmez.
  Örnek okunamazsa eylem yine reddedilir (kapalı kalır).
- **Aynı görev:** CRM paneli kararı onaylayanın kendi token'ıyla MOD-0023'ün var olan onay / ret ucuna gönderir; ikinci
  görev açılmaz, Work Center'daki görev bu kararla kapanır.
- **Var olan akışlar:** alanı göndermeyen her başlatma bugünkü gibi satır içi kalır.

#### 3.4.2 Geri çekme

Genel akış turu MOD-0023 görev iptaliyle kapatır (`WorkflowApprovalCore.cs:200-247`); uç `platform.workflow.tasks.cancel`
ister (`WorkflowDefinitionsController.cs:278-279`) ve temsilcide bu anahtar yoktur.

- **Sahip kararı (2026-12-24):** ön siparişteki yol izlenir. Temsilciye bu anahtar, MOD-0023'te "yalnız kendi başlattığını
  iptal eder" kuralı (MOD-0023-FU06, planlı) canlıya girince verilir; daha önce verilmez, çünkü anahtar bugün başkasının
  görevini de iptal ettirir. Hibe yapılandırmadır, bu paketin kodu değildir.
- Sıra: `WithdrawRequestedAt` yazılır → iptal çağrılır → `withdrawn`. İptal başarısızsa işaret silinir, öneri `pending`
  kalır; sonuç bilinmiyorsa işaret kalır ve tur sonucu §3.2 eşlemesiyle belirler.
- Hata: 403 `proposal_withdraw_forbidden` (anahtar yok); 409 `proposal_withdraw_not_possible` (bekleyen adım yok ya da
  görev yükseltilmiş); 503 `proposal_workflow_unavailable`.
- Hibe gelene kadar mobil "Geri çek" düğmesini göstermez; onaylayanın reddi açık kalan tek yoldur.

### 3.5 Karar ve ana kayda uygulama

#### 3.5.1 Kim, nereden karar verir

- **Karar:** `approve` | `reject`. Ret nedeni zorunlu (400 `proposal_rejection_reason_required`; A-2). Temsilci kendi
  önerisine karar veremez (403 `proposal_self_decision`; `WorkflowApprovalCore.cs:249-253`). `pending` olmayan öneri 409
  `proposal_not_pending`.
- **Aday, öneride saklanan listedir.** Karar ucu ve sonuç yolu karar vereni `Approval.ApproverUserIds` ile karşılaştırır.
  Listede olmayan 403 `proposal_not_approver`. MOD-0023 görevi başkasına devredilebilir
  (`WorkflowTaskTransitionSupport.cs:381-501`); devralan listede değilse kararı geçmez, listede olup görevi devretmiş kişiyi
  de MOD-0023 reddeder (403 `proposal_not_approver`). Öneri `pending` kalır; tur iptal edilince `closed` olur.
- **Panel yolu (CRM ekranı ya da mobil karar ucu):** tek istekte kuru denetim (doğrulama, referans, mükerrer, hedef
  karşılaştırması; onaylayanın token'ıyla) → `DecisionIntents`'e kayıt → MOD-0023 kararı → uygulama.
- **Niyet, tur ve karar veren başınadır.** Herkes yalnız kendi satırını yazar. MOD-0023 kararı **kesin** reddederse o satır
  silinir; sonuç bilinmiyorsa (zaman aşımı, 5xx) kalır ve istek 503 döner. Birinin yazması ya da silmesi ötekinin satırına
  dokunmaz (alan bazında koşullu yazım).
- **Work Center kartından karar verilmez** (§3.4.1). Panel dışında açık kalan iki yol vardır: MOD-0023 karar ucu ve Web'deki
  genel görev ekranı (`WorkflowController.cs:94-100`, `Platform/Workflow/tasks.js:376-377`). Bu yollardan gelen sonuç:

| Sonuç | Öneri |
|---|---|
| Onay, eşleşen niyet var (aynı tur, aynı karar veren, `approve`) | uygulanır (yarıda kalan panel kararı) |
| Onay, niyet yok (OD-11) | `apply_failed` / `proposal_decided_outside_panel`; ana kayda yazılmaz |
| Onay, karar veren `ApproverUserIds` dışında ya da bilinmiyor | `apply_failed` / `proposal_decided_by_non_approver`; ana kayda yazılmaz |
| Ret, karar veren kim olursa olsun | `rejected` (ana kayda yazım yok) |

- **Panel dışı ret nedeni.** Tamamlanma olayı yorum taşımaz (`WorkflowInstanceCompletedV1.cs`) ve geçmiş ancak bir kullanıcı
  token'ıyla okunur (`WorkflowApprovalCore.cs:373-404`). Öneri `ReasonPending = true` ile `rejected` olur; bildirim hemen
  gider ve nedenin öneri ayrıntısında olduğunu söyler. İlk yetkili okuma nedeni MOD-0023 geçmişinden tamamlar; yorum boşsa
  "Neden yazılmadı" gösterilir.

#### 3.5.2 Tek uygulama noktası ve çift yazmaya karşı kapı

`AccountContactProposalApplier.ApplyAsync(...)` panel, olay ve uzlaştırma için tek yoldur. Sıra:

1. **Kapı:** `pending → applying` geçişi önerinin `Version`'ına koşullu tek yazımdır; aynı yazımda `ApplyStartedAt`, karar ve
   yaratma türlerinde önceden üretilen `PlannedTargetId` (ve bağ için `PlannedLinkId`) saklanır. Kapıyı kaybeden hiçbir komut
   çağırmaz (emsal: durum önce kaydedilir, `PreOrderApprovalService.cs:219`).
2. **Komut:** §3.1 tablosundaki komut MediatR ile, uygulayıcı bağlamında (§3.5.3) çağrılır. Yaratma handler'ları yeni kaydın
   kimliğini bağlamdaki `PlannedTargetId`'den alır, bağlam yoksa bugünkü gibi üretir. `_id` tekil olduğu için ikinci yaratma
   veritabanında reddedilir.
3. **Sonuç:** başarı → `applied`; **kesin** hata → `apply_failed` + kod (§3.5.5); **geçici** hata (503, zaman aşımı,
   veritabanına erişilemiyor) → `applying` kalır, son durum yazılmaz.

**Kurtarma.** `ApplyStartedAt` 2 dakikadan eskiyse olay, uzlaştırma ya da öneriyi okuyan ilk istek kapıyı `Version` koşuluyla
devralır:

| Tür | Devralınca |
|---|---|
| Yaratma | `PlannedTargetId` ile kayıt varsa `applied`; yoksa aynı kimlikle komut yeniden |
| Değişiklik | bugünkü değerler önerilen değerlere eşitse `applied`; önceki değerlere eşitse komut yeniden; ikisi de değilse `apply_failed` / `proposal_target_changed` |
| Hekim + bağ | önce hekim, sonra bağ aynı kuralla |

Tamamlanma olayının tekil kaydı uygulamadan önce yazılır (`ClaimWorkflowOutcomeConsumer.cs:97-103`), yani yarıda kalan olay
yeniden gelmez; kurtarma bu yüzden okumadaki uzlaştırmaya dayanır (temsilcinin ve onaylayanın listesi ile ayrıntı).

#### 3.5.3 Uygulayıcı bağlamı (F-1, F-2)

Uygulayıcı komutu kendi DI kapsamında, `ProposalApplyContext` ile çalıştırır. Bağlamı yalnız uygulayıcı kurar; HTTP gövdesi,
başlık ya da sorgudan kurulamaz (tür `internal`, denetleyiciler başvuramaz). Etkisi üç yerdedir:

- **Kiracı:** önerinin `TenantId`'si (`PreOrderTransmissionHostedService.cs:82-84` kalıbı).
- **Satır görünürlüğü (MOD-0149-FU02):** `UpdateAccountHandler`, `UpdateContactHandler` ve bağ handler'ları hedefi
  `IAccountVisibility` ile arar; onaylayan o kaydı görmüyorsa 404, kapsam okunamazsa 503 döner. Bağlam içinde
  `IAccountVisibility` sarmalayıcısı kiracının tümünü görünür verir. Görünürlük **gönderimde temsilciyle** denetlenmiştir.
  Bağlam yoksa FU02 kuralı aynen çalışır.
- **Referans doğrulaması:** bağlam içinde sarmalayıcı BRD'ye gitmeden "geçerli" döner; değerler karar anındaki kuru
  denetimde onaylayanın token'ıyla doğrulanmıştır (token olmayan olay yolunda BRD çağrısı yapılamaz,
  `GatewayReferenceDataValidator.cs:475-481`). `IReferenceMetadataReader` ve `IReferenceDataCatalogReader` aynı kayda tür
  dönüşümüyle bağlıdır (`Infrastructure/DependencyInjection.cs:273-280`); sarmalayıcı bu iki bağı bozmamalıdır.
  **Kabul edilen risk:** kuru denetim ile uygulama arasında (yarıda kalan kararda dakikalar) yayımdan kalkan bir değer yine
  yazılabilir; sonuç ofisin sonradan düzelteceği bir etikettir.

**Denetim aktörü.** Panel yolunda aktör karar verendir (kendi isteği). Olay ve uzlaştırma yolunda aktör `System`'dir; karar
veren önerinin `Decision` alanında durur. Uzlaştırmayı tetikleyen okuyucu aktör yazılmaz: `CrmCentralAuditScope` bağlam
"sistem" ise HTTP kullanıcısına bakmaz.

#### 3.5.4 Değişiklikte üzerine yazma koruması (F-4, F-13)

- Önerilen her alanın saklanan önceki değeri, **sürümden bağımsız olarak her uygulamada** hedefin bugünkü değeriyle
  karşılaştırılır; biri bile farklıysa `apply_failed` / `proposal_target_changed`. Önerilmeyen alandaki değişiklik uygulamayı
  engellemez.
- `TargetVersion` yalnız kurumda vardır: `UpdateAccountCommand` güncel sürümle (`expectedVersion`) çağrılır, araya giren
  yazım 409 verirse karşılaştırma bir kez yinelenir. Hekim ve bağda sürüm artmaz ve komutlarında sürüm alanı yoktur
  (`ContactRepository.cs:114-118`, `AccountContactLinkRepository.cs:112-116`). **Kalan risk:** hekim ve bağda karşılaştırma
  ile yazım arasındaki milisaniyelik aralık korunmaz; bugün ofis yazımlarında da böyledir. Sürüm eklemek takip işidir (§20).
- Güncelleme komutları bütün kaydı değiştirir; gönderilmeyen alan silinir (`UpdateContactHandler.cs:52-60`,
  `AccountContactCommandHandlers.cs:272`). Uygulayıcı komutu **güncel kayıt + önerilen alanlar** olarak kurar: fotoğraf,
  görünen ad, `Status`, `ReportsToContactId` ve öteki alanlar güncel kayıttan gelir. Görünen ad yalnız ad ya da soyad
  önerildiyse yeniden türetilir.

#### 3.5.5 Hata kodları

Kişi ve bağ komutları makine kodu üretmez (`CreateContactHandler.cs:39`, `AccountContactCommandHandlers.cs:127-180`) ve genel
akışın zarfı kod–mesaj sırasındadır (`WorkflowApprovalCore.cs:74`). Öneri katmanı her hatayı FU01 biçimine
(`errors: [mesaj, kod]`) kapalı bir tabloyla çevirir; yabancı kod dışarı sızmaz:

| Kaynak | Öneri kodu |
|---|---|
| Kurum komutunun kendi kodu | aynen |
| Kişi / bağ komutu 400 ya da kodsuz doğrulama | `proposal_target_validation_failed` (mesaj hedef komutunki) |
| Kişi / bağ komutu 404 | `proposal_target_not_found` |
| Kişi / bağ komutu 409 | `proposal_target_conflict` |
| Genel akış "yetkiniz yok" / "açık tur yok" / "ulaşılamıyor" | `proposal_not_approver` / `proposal_not_pending` / `proposal_workflow_unavailable` |
| Tabloda olmayan | `proposal_apply_error` (ayrıntı günlükte, değersiz) |

#### 3.5.6 Hekim oluştu, bağ kurulamadı

Kuru denetim bağı da dener; yine de bağ yazılamazsa öneri `apply_failed` / `proposal_link_failed` olur ve `AppliedTargetId`
oluşan hekimi gösterir. Temsilci bu öneriden yeniden gönderince (`PreviousProposalId`) sunucu türü `account-contact.create`
yapar ve hekimi `AppliedTargetId`'den alır: ikinci hekim yaratılmaz, mükerrer denetimi bu hekimi saymaz. Bağsız hekim
temsilciye görünmediği için bu tek durumda hekimin görünürlük denetimi yerine "kendi önceki önerimin sonucu" denetimi yapılır.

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
  `Doç.`); telefon yalnız rakam, ülke koduyla. Şehir `CityRefMatcher` ile eşlenir (`CityRef` iki sözlükle durur,
  `AccountRepository.cs:30-40`). Silinmiş kayıt sayılmaz.
- **Arama anahtarları.** Kurum ve kişi koleksiyonlarında bu aramaya uygun indeks yoktur (CRM Persistence
  `DependencyInjection.cs:1604-1661`). Yeni türetilmiş koleksiyon `crm_duplicate_keys`: `{ TenantId, TargetType, TargetId,
  NameKey, CityKey, SpecialtyOrType, PhoneKey, EmailKey, Location, SourceUpdatedAt }`; indeksler `(TenantId, TargetType,
  NameKey)`, `(TenantId, TargetType, PhoneKey)`, `(TenantId, TargetType, EmailKey)`, tekil `(TenantId, TargetType, TargetId)`
  ve konum için `2dsphere`. Satırı kurum ve kişi depoları her ekleme, güncelleme ve silmede yazar (içe aktarma dahil);
  yazılamazsa asıl kayıt bozulmaz, onarım işi tamamlar. Var olan kayıtları tekrar koşulabilir, partili bir arka plan işi
  doldurur; doldurma bitmeden DL-4 canlıda açılmaz.
- **Süre ölçütü:** 45.000 kurum + 130.000 hekimlik kiracıda bir denetimin p95'i 500 ms altındadır.
- Aranan yerler: kiracının var olan kayıtları + kiracının `pending` / `applying` önerileri (A-3 "bekleyen başka öneri").
- **Temsilciye ne döner (sahip kararı, 2026-12-24):** yalnız genel uyarı — `duplicateSuspected: true`; sayı, ad, kod, şehir
  ya da kimlik dönmez, kayıt kendi bölgesinde olsa bile. Görmediği bir kaydın **yalnız** telefon ya da e-posta eşleşmesi
  uyarıyı da tetiklemez; bu eşleşme onaylayana gider. Böylece uç, bir telefonun başka bölgede kayıtlı olup olmadığını
  denemek için kullanılamaz. İki uçta (`POST /`, `POST /duplicate-check`) kullanıcı başına dakikada 30 istek sınırı vardır
  (429 `proposal_rate_limited`).
- **Gönderimde:** uyarı varsa ve `duplicateAcknowledged` yoksa 409 `proposal_duplicate_suspected`; temsilci not yazıp
  onaylayarak yeniden gönderir.
- **Onayda:** eşleşme varsa onaylayan `overrideDuplicates: true` ve gerekçe göndermeden onaylayamaz (409
  `proposal_duplicate_suspected`). Onaylayana bütün eşleşmeler ayrıntısıyla gösterilir (öneri bağlamı; ayrı okuma anahtarı
  gerekmez).
- Değişiklik önerisinde aynı hedefe ikinci bekleyen öneri açılmaz (409 `proposal_pending_exists`). Var olan önerinin kimliği
  yalnız öneri çağıranın kendisininse döner.

### 3.7 Bildirim

Platform iç gönderimi, ön sipariş kalıbı (`PreOrderNotifications.cs:15-36`: tiresiz olay kodu, tekil anahtar, CRM manifesti):

| Olay kodu | Ne zaman | Kime | Alanlar |
|---|---|---|---|
| `crm.accountcontactproposal.approved` | `applied` | temsilci | tür, hedef adı, onaylayanın adı |
| `crm.accountcontactproposal.rejected` | `rejected` | temsilci | tür, hedef adı, onaylayanın adı, ret nedeni |
| `crm.accountcontactproposal.applyfailed` | `apply_failed` | temsilci + karar veren | tür, hedef adı, neden kodu |
| `crm.accountcontactproposal.closed` | `closed` | temsilci | tür, hedef adı, neden kodu |

- Hekime ait tek bilgi adıdır; telefon, e-posta, adres ve öteki alan değerleri bildirime yazılmaz (sahip kararı 2026-12-24).
- Onaylayana ayrı e-posta gitmez; görevi Work Center'dadır (karar kaydı madde 3). Bildirim hatası akışı bozmaz.
- Mobil anlık bildirim (push) kanalı bugün yok; mobil "Önerilerim" listesini okur (**OD-9**).

### 3.8 Kayıt kodu (RCS-001)

- Onaylanınca açılan kurum kendi kodunu alır: `ACC-YYYY-000000`, KALSIN (`record-coding-standard.md:58`). Kişi ve bağın
  görünen kodu yok; değişmez.
- **Önerinin kendisi** (OD-3, kapandı 2026-12-21): görünen kod **var**, OTOMATİK, önek `DCR`, şirket öneki temsilcinin tüzel
  kişiliği, ortak servisten (MOD-0040-FU02). Bunun için Platform kataloğuna satır (`RecordCodeTypeCatalog.cs:20-41`), CRM
  için güvenilir tüketici bağı (`TrustedRecordCodeCredentialAuthenticator.cs:18-22` bugün yalnız Finance-Treasury ve MDM) ve
  RCS-001 §3 tablosuna satır gerekir (`.antigravity/**` — kullanıcı onayı). Kod servisi cevap vermezse gönderim 503 döner,
  hiçbir şey yazılmaz.

### 3.9 Uçlar

Taban `api/crm/account-contact-proposals` (yeni ağ geçidi rotası, §15).

| Uç | İzin | Ne yapar | Dilim |
|---|---|---|---|
| `POST /` | `crm.account-contact-proposal.create` | Öneri açar (gönderir); aynı `clientRequestId` aynı öneriyi verir | DL-1 (doğrulama, kayıt), DL-2 (tur) |
| `POST /duplicate-check` | `crm.account-contact-proposal.create` | Kuru mükerrer denetimi, hiçbir şey yazmaz | DL-4 |
| `GET /?scope=mine\|to-decide\|all&status=` | `crm.account-contact-proposal.read` (`all` için `read-all`) | Liste (sunucu tarafı sayfalı) | DL-1 |
| `GET /{id}` | `crm.account-contact-proposal.read` | Ayrıntı: alanlar, önce / sonra, durum, onaylayan, karar | DL-1 |
| `POST /{id}/withdraw` | `crm.account-contact-proposal.create` | Kendi `pending` önerisini geri çeker; MOD-0023 turu iptal (§3.4.2) | DL-2 |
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
için MOD-0023 görev anahtarları (onay / ret) taşıması gerekir. Geri çekme anahtarı §3.4.2'dedir.

### 3.11 Kişisel verinin ömrü (sahip kararı, 2026-12-24)

- Son duruma geçen öneride (`applied`, `apply_failed`, `rejected`, `withdrawn`, `closed`) alan değerleri **90 gün** sonra
  silinir: `Values`, `Changes[].before/after`, `Link` serbest metinleri, `Note`, `DuplicateHits` ve hedefin adı. `not_sent`
  önerinin değerleri hemen silinir. `RedactedAt` yazılır.
- Kalan: kod, tür, durum, tarihler, hedef kimliği, değişen alanların **adları**, temsilci, karar veren, karar ve ret nedeni.
  Ret nedeni alanına kişisel bilgi yazılmaması karar formunda söylenir.
- Günlük arka plan işi yapar (`RedactExpiredProposalsCommand`; tekrar koşulabilir, partili). Süre sabittir, kiracı ayarı
  değildir. Silinmiş öneriden yeniden gönderme yapılamaz (409 `proposal_redacted`).
- Work Center görev başlığı ve gönderilmiş bildirimdeki hekim adı Platform'un kendi saklama kuralına tabidir; bu paket onu
  silmez.

## 4. Entity Fields

### 4.1 `AccountContactProposal`

| Alan | Tip | Zorunlu | Kural |
|---|---|---|---|
| `Code` | string | OD-3'e bağlı | OTOMATİK `DCR`, değişmez |
| `Kind` | string | evet | §3.1'deki altı değerden biri |
| `ClientRequestId` | Guid | evet | istemci üretir; aynı temsilci + aynı değer = aynı öneri |
| `TargetId` | Guid? | yalnız `*.update` için evet | değişecek kurumun, hekimin ya da **bağın** kimliği; aynı kiracıda, silinmemiş, temsilciye görünür. Yaratma türlerinde gönderilmez |
| `TargetVersion` | int? | yalnız `account.update` için evet | gönderim anındaki sürüm (§3.5.4) |
| `AccountId` / `ContactId` | Guid? | `account-contact.create` için evet | bağın iki ucu; ikisi de temsilciye görünür (tek istisna §3.5.6) |
| `Link` | `{ accountId, roleCode, isPrimary, validFrom?, validTo?, crossCountryReason? }`? | yalnız `contact.create`, isteğe bağlı | hekimle birlikte kurulacak bağ |
| `PendingKey` | string? | sunucu | `submitting` / `pending` / `applying` iken dolu: `*.update` için hedef kimliği, `account-contact.create` için kurum + hekim + rol; son durumda boş |
| `Values` | sözlük (alan → değer) | `*.create` için evet | yalnız §4.2 izinli alanlar |
| `Changes` | liste `{ field, before, after }` | `*.update` için evet | yalnız §4.2 izinli alanlar; en az bir alan; `before` sunucu doldurur |
| `Note` | string? | hayır | ≤ 1000 karakter; temsilcinin açıklaması |
| `DuplicateAcknowledged` | bool | hayır | §3.6 |
| `DuplicateHits` | liste | sunucu | gönderim anındaki eşleşmeler (kimlik + tür); yalnız onaylayana döner |
| `Status` | string | evet | §3.2 |
| `ProposedBy` | `{ userId, displayName }` | sunucu | token'dan |
| `LegalEntityId` | Guid? | sunucu | temsilcinin koltuğundan |
| `Approval` | `{ level, positionId, positionName, approverUserIds, workflowInstanceId }` | sunucu | §3.3 |
| `ReviewRounds`, `Decisions` | listeler | sunucu | `IWorkflowApprovable` |
| `DecisionIntents` | liste `{ decision, by, at, workflowInstanceId, duplicateOverrideReason }`; tur + karar veren başına tek satır | sunucu | CRM karar ucu MOD-0023'ten önce yazar; yalnız kesin rette kendi satırı silinir (§3.5.1) |
| `WithdrawRequestedAt` | tarih? | sunucu | §3.4.2 |
| `ApplyStartedAt`, `PlannedTargetId`, `PlannedLinkId` | | sunucu | uygulama kapısı (§3.5.2) |
| `Decision` | `{ decision, by, at, reason, reasonPending, channel, duplicateOverrideReason }` | sunucu | §3.5 |
| `AppliedTargetId`, `AppliedTargetVersion` (yalnız kurum), `ApplyFailureCode` | | sunucu | §3.5 |
| `RedactedAt` | tarih? | sunucu | §3.11 |
| `CreatedBy`, `UpdatedBy` | string | sunucu | `IWorkflowApprovable`; `CreatedBy` temsilci, `UpdatedBy` son yazan |
| `PreviousProposalId` | Guid? | hayır | yeniden gönderme |
| `TenantId`, `IsDeleted`, `DeletedAt`, `CreatedAt`, `UpdatedAt`, `Version` | | sunucu | `EntityBase` |

İndeksler: `(TenantId, ProposedBy.UserId, Status, CreatedAt)`; `(TenantId, Status, Kind)`;
**tekil kısmi** `(TenantId, PendingKey)` (`PendingKey` doluyken; bekleyen öneri tekilliği veritabanında korunur);
**tekil** `(TenantId, ProposedBy.UserId, ClientRequestId)`; `(TenantId, Approval.WorkflowInstanceId)`; `(RedactedAt, Status, UpdatedAt)`.

### 4.2 Önerilebilen alanlar (A-4)

| Hedef | Önerilebilir | Önerilemez (ofis işi) |
|---|---|---|
| Kurum | `AccountName`, `AccountType`, `AccountCategory`, `CountryRef`, `CityRef`, `DistrictRef`, `AddressLine`, `Latitude`, `Longitude`, `ResponsiblePersonName`, `ResponsiblePersonPhone`, `ResponsiblePersonEmail`, `Notes` | `AccountCode`, `Status`, `ParentAccountId`, logo, dış referans, öznitelikler |
| Hekim | `FirstName`, `LastName`, `ContactType`, `Gender`, `ProfessionalTitle`, `Specialty`, `Department`, `Phone`, `PhoneCountryCode`, `Email`, `CountryRef`, `CityRef`, `DistrictRef`, `AddressLine`, `PostalCode`, `PreferredLanguage`, `Notes` | `Status`, fotoğraf, dış referans |
| Bağ | `RoleCode`, `IsPrimary`, `Status` (yalnız `inactive`'e), `ValidFrom`, `ValidTo`, `Notes`, `CrossCountryReason` | `ReportsToContactId` |

- Yeni kurumda ve yeni hekimde `Status` sunucu tarafından kiracının varsayılan etkin değeriyle doldurulur; temsilci göndermez.
- Kurum ile hekimin ülkesi biliniyor ve farklıysa `CrossCountryReason` zorunludur
  (`AccountContactCommandHandlers.cs:155-162`); yoksa 400 `proposal_cross_country_reason_required`.
- Liste dışı alan 400 `proposal_field_not_allowed` (alan adıyla). Alan listesi sahip incelemesine açıktır (**OD-10**).

## 5. Repo Scope

- `services/Diten.CrmService/src/Diten.CrmService.Domain/Entities/AccountContactProposal.cs` (yeni)
- `services/Diten.CrmService/src/Diten.CrmService.Domain/Repositories/IAccountContactProposalRepository.cs` (yeni)
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/AccountContactProposal/**` (yeni; §10 düzeni)
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/Approvals/WorkflowApprovalCore.cs` (yeni tür + isteğe bağlı aday listesi; eklemeli)
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/ContentComposition/Claims/ClaimReviewCore.cs` (`ClaimWorkflowStartRequest`'e isteğe bağlı `DecisionSurface`) ve `services/Diten.CrmService/src/Diten.CrmService.Infrastructure/Workflow/GatewayClaimWorkflowClient.cs` (alanı taşıma)
- `services/Diten.CrmService/src/Diten.CrmService.Persistence/**` (öneri deposu, sınıf eşlemesi, indeksler, `crm_duplicate_keys`; kurum ve kişi depolarında anahtar yazımı)
- Üç yaratma handler'ında yalnız kimlik kaynağı: `CreateAccountHandler.cs`, `CreateContactHandler.cs`, `AccountContactCommandHandlers.cs` (§3.5.2)
- `services/Diten.CrmService/src/Diten.CrmService.Api/CentralAudit/CrmCentralAuditScope.cs` (uygulayıcı bağlamında `System`), CRM `DependencyInjection.cs` dosyaları (sarmalayıcılar, arka plan işleri)
- `services/Diten.CrmService/src/Diten.CrmService.Infrastructure/**` (Platform onaylayan istemcisi, olay yönlendirmesi `ClaimWorkflowOutcomeConsumer.cs`, bildirim, kayıt kodu istemcisi OD-3)
- `services/Diten.CrmService/src/Diten.CrmService.Api/Controllers/CRM/AccountContactProposalController.cs` (yeni)
- `services/Diten.CrmService/tests/**` (yeni testler)
- Platform (OD-2 ve OD-5 izinleriyle): `services/Diten.Platform/src/Diten.Platform.Application/Features/OrganizationSeats/**` (onaylayan okuması), `services/Diten.Platform/src/Diten.Platform.API/Controllers/Platform/OrganizationSeatsController.cs`, `services/Diten.Platform/src/Diten.Platform.Application/Features/Crm/SelfRegistration/CrmManifestProvider.cs` (sayfa, eylemler, dört bildirim olayı ve şablonları), rol kullanıcılarını okuyan Auth istemcisi (`AuthServiceApprovalRoleDirectory.cs` yanında); OD-3 evetse `RecordCodeTypeCatalog.cs` ve güvenilir tüketici bağı.
- Work Center / MOD-0023 (A-6 izniyle, yalnız §3.4.1): `services/Diten.Platform/src/Diten.Platform.Application/Features/WorkAggregation/Providers/WorkflowApprovalWorkItemActionDispatcher.cs`, `.../WorkAggregation/Services/WorkItemProjectionService.cs`, `.../WorkAggregation/Dispatch/WorkItemActionDispatchModels.cs`, `.../Workflow/WorkflowModels.cs`, `.../Workflow/Validators/StartWorkflowInstanceValidator.cs`, `.../Workflow/Handlers/CommandHandlers/StartWorkflowInstanceHandler.cs`, `services/Diten.Platform/src/Diten.Platform.Domain/Entities/Workflow/WorkflowInstance.cs`, `services/Diten.Platform/tests/Diten.Platform.Application.Tests/**` (yeni testler).
- Work Center Web (yalnız OD-13 izniyle): `frontend/Diten.Web/wwwroot/assets/js/WorkCenterNext/app.js` (§3.4.1 ayrıntı kuralı) ve testi.
- Auth, katalog (OD-5 izniyle; paket onayı bu dosyaları adıyla kapsar): `services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/DataSeeder.cs` (dört satır), `services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/ExplicitGrantOnlyPermissions.cs` (`read-all`; 17 → 18), `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Authorization/permission-scope-baseline.csv`, `.../Users/AccountKindTests.cs`, `.../Roles/SupplierPortalExplicitGrantPermissionTests.cs` (sayı ve anahtar adı).
- Auth, iç uç (yalnız OD-12 izniyle): `services/Diten.AuthService/src/Diten.AuthService.Api/Controllers/InternalRolesController.cs`, ona ait sorgu ve handler, testleri.
- Web (DL-5): `frontend/Diten.Web/Views/CRM/AccountContactProposals/**`, `frontend/Diten.Web/wwwroot/assets/js/CRM/AccountContactProposals/**`, ilgili denetleyici ve 7 dil kaynak dosyaları, kaynak anahtar eşitliği testi (`frontend/Diten.Web.Tests/**`).
- Ağ geçidi: `gateway/Diten.ApiGateway/ocelot.json` yalnız `integration-agent` görevi olarak (§15).

## 6. Protected Paths

- `.antigravity/**` (OD-3 evetse RCS-001 §3 satırı için ayrı kullanıcı onayı), `_Layout.cshtml`, Archive.
- `gateway/Diten.ApiGateway/ocelot.json` — yalnız `integration-agent`.
- Ofis yazma uçları ve handler'ları: `AccountController.cs`, `ContactController.cs`, `AccountContactController.cs` ve
  MOD-0149 / MOD-0150 komut handler'ları — ofis davranışı değişmez; yalnız §5'te adı geçen eklemeli kimlik kaynağı.
- Work Center ve MOD-0023 kodu (`Features/WorkAggregation/**`, `Features/Workflow/**`) — §5'te adı geçen dosyalar ve §3.4.1 kapsamı dışında dokunulmaz.
- MDM, HCM ve öteki domain servisleri.

## 7. Dependencies

- MOD-0023 şablonu `CRM-ACCOUNT-CONTACT-PROPOSAL` kiracıda yayımlanmış olmalı (yapılandırma; canlıda kiracı yöneticisi açar).
- Platform onaylayan okuması (OD-2) ve organizasyon verisi: temsilcinin birincil koltuğu, yöneticilerin koltukları, tüzel
  kişiliğin kök biriminde yönetici pozisyonu. Canlıda bu verinin bugünkü hali ölçülmedi (§17.3 E-0).
- Auth katalog satırları ve hibe (temsilciye `create` + `read`; onaylayana `read` + `approve` + MOD-0023 görev anahtarları).
- MOD-0149-FU02 görünürlüğü (main'de) temsilcinin değişiklik önerebileceği kayıtları daraltır; uygulayıcı §3.5.3 ile çalışır.
- MOD-0023-FU06 (planlı): temsilciye iptal anahtarının verilebilmesi (§3.4.2). Gecikmesi hiçbir dilimin kodunu durdurmaz.
- Auth iç okuma ucu (OD-12) gelmeden DL-2 tamamlanamaz; Work Center ayrıntı düğmesi (OD-13) DL-2'nin kapanışı için gerekir.
- **Denetim altyapısı var:** `tests/architecture/audit-ledger/Diten.CrmService.md` `## İzler` satırı
  `crm-merkezi-iletim | b | işaret | ICentralAuditDeclaration` (`tests/architecture/audit-ledger/Diten.CrmService.md:18`). Engel yok.

## 8. Runtime Constraints

- CRM portu 5061; Web ve mobil ağ geçidinden (5000) gelir. Platform çağrıları ağ geçidinden, çağıranın token'ıyla.
- Her sorgu `TenantId` ile; başka kiracının önerisi 404 (üst veri sızmaz). Temsilciye başkasının önerisi 404.
- Soft delete kuralı aynen; öneri silinmez.
- Onaylayan okuması cevap vermezse gönderim 503 `proposal_approver_unavailable`, hiçbir şey yazılmaz. MOD-0023 cevap
  vermezse 503 `proposal_workflow_unavailable`; öneri görünmez `submitting` durumunda kalır ve yinelenebilir (§3.2). Okumada uzlaştırma hata verirse okuma bozulmaz (fail-open; ön sipariş kuralı).
- Öneri kişisel veri taşır (hekim adı, telefon, e-posta): denetim kaydına değer yazılmaz, yalnız nesne kimliği ve tür
  (AUD-001 §3; `CreateAccountCommand.cs` yorumu). Günlüğe kişisel veri yazılmaz. Saklama süresi §3.11.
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
├── Commands/   SubmitAccountContactProposalCommand.cs · WithdrawAccountContactProposalCommand.cs · DecideAccountContactProposalCommand.cs · ApplyAccountContactProposalOutcomeCommand.cs · RedactExpiredProposalsCommand.cs
├── Queries/    GetAccountContactProposalListQuery.cs · GetAccountContactProposalByIdQuery.cs · CheckAccountContactProposalDuplicatesQuery.cs · GetAccountContactProposalDuplicatesQuery.cs
├── Handlers/
│   ├── CommandHandlers/  SubmitAccountContactProposalHandler.cs · WithdrawAccountContactProposalHandler.cs · DecideAccountContactProposalHandler.cs · ApplyAccountContactProposalOutcomeHandler.cs · RedactExpiredProposalsHandler.cs
│   └── QueryHandlers/    GetAccountContactProposalListHandler.cs · GetAccountContactProposalByIdHandler.cs · CheckAccountContactProposalDuplicatesHandler.cs · GetAccountContactProposalDuplicatesHandler.cs
├── Validators/ SubmitAccountContactProposalValidator.cs · DecideAccountContactProposalValidator.cs
├── AccountContactProposalApplier.cs · ProposalApplyContext.cs · AccountContactProposalErrorMap.cs · AccountContactProposalDuplicateFinder.cs · AccountContactProposalApproverResolver.cs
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
| `TargetVersion` (yalnız `account.update`) | gönderimde bugünkü sürüme eşit | 409 `proposal_target_version_conflict` |
| `ClientRequestId` | dolu Guid | 400 `proposal_client_request_id_required` |
| `CrossCountryReason` | ülkeler biliniyor ve farklıysa dolu | 400 `proposal_cross_country_reason_required` |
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
| MOD-0023 kapalı | 503 `proposal_workflow_unavailable`; öneri görünmez `submitting`; aynı `clientRequestId` ile yineleme tek öneri ve tek tur verir |
| Şablon yok / şablonun kendi adayı var | 409 `proposal_workflow_template_missing` / `proposal_workflow_template_invalid`; öneri görünmez `not_sent` |
| Onaylayan hiç yok | 409 `proposal_approver_not_found`, hiçbir şey yazılmaz |
| Panel ve olay aynı anda / komut bitti, durum yazılmadan süreç düştü | ana kayıt bir kez yazılır; kurtarma `applied` yapar (§3.5.2) |
| Uygulama sırasında geçici hata | `applying` kalır, sonra yeniden denenir; `apply_failed` olmaz |
| Tur CRM dışında iptal / zaman aşımı | `closed` + neden kodu; aynı hedefe yeni öneri açılabilir |
| Temsilcide iptal anahtarı yok / görev yükseltilmiş | 403 `proposal_withdraw_forbidden` / 409 `proposal_withdraw_not_possible`; öneri `pending` |
| İki onaylayan aynı anda karar | ilk kazanır; ikinci 409 `proposal_not_pending` |
| Temsilci kendi önerisine karar | 403 `proposal_self_decision` |
| Hedef o arada değişti | `apply_failed` / `proposal_target_changed`; bildirim |
| Onaylanan yeni kurum o arada mükerrer oldu | `apply_failed` / hedef komutun kodu |
| Geri çekilen öneriye karar | 409 `proposal_not_pending` |
| Work Center eylem ucuna onay / ret / bilgi iste / devret | 409 `WORK_ITEM_DECISION_AT_SOURCE`; görev ve öneri değişmez |
| Olay yolunda sonuç (yarıda kalan karar) | uygulayıcı bağlamıyla uygular; token yokluğu ve onaylayanın bölge kapsamı 401 / 404 / 503'e dönüşmez |
| Karar veren saklanan aday listesinde değil (devredilmiş görev) | `apply_failed` / `proposal_decided_by_non_approver`; ana kayıt değişmez |
| Panel dışından onay (MOD-0023 ucu doğrudan) | `apply_failed` / `proposal_decided_outside_panel`; ana kayıt değişmez; bildirim |

## 14. Authorization Convention

- Biçim PKS-001: `crm.account-contact-proposal.{create|read|approve|read-all}` (kiracı servisi, `crm.*` ad alanı).
- Aktör: temsilci (insan), onaylayan (insan), uygulayıcı (sistem). Denetim aktörü panel yolunda karar veren, olay ve
  uzlaştırma yolunda `System`'dir (§3.5.3); kanal `crm` / `mobile` / `workflow` (sonuncusu panel dışı karar).
- Her uçta `[HasPermission]`. `approve` anahtarı tek başına karar yetkisi vermez: çağıran öneride saklanan aday listesinde olmalıdır (§3.5.1).

## 15. Gateway / API Routing Decision

Yeni rota gerekli: `/api/crm/account-contact-proposals` ve `/api/crm/account-contact-proposals/{everything}` → CRM (5061),
bugünkü CRM rotalarının kalıbıyla (`ocelot.json`'da `/api/crm/accounts` ve `/{everything}` çifti). Görev `integration-agent`'a
verilir; bu paket `ocelot.json`'a dokunmaz. Platform onaylayan okuması için de ayrı rota gerekir:
`/api/platform/organization/seats/{userId}/proposal-approvers`. Bugün yalnız `{userId}`, `{userId}/line-managers` ve `lookup`
rotaları vardır (`ocelot.json:236-276`); aynı `integration-agent` görevine eklenir. Auth iç ucu (OD-12) Gateway'e açılmaz.

## 16. Acceptance Criteria

- [ ] AC-1 (zorunlu) — Temsilci `crm.account-contact-proposal.create` ile altı türden her biri için öneri açar; yanıt 201, `status = pending`, `approval.level` dolu.
- [ ] AC-2 (zorunlu) — §4.2 dışındaki bir alan içeren öneri 400 `proposal_field_not_allowed` döner ve kayıt yazılmaz.
- [ ] AC-3 (zorunlu) — Hedef komutun doğrulayıcısının reddedeceği değer (ör. yayımlanmamış `AccountType`) gönderimde 400 döner; kod hedef komutunkiyle aynıdır.
- [ ] AC-4 (zorunlu) — Başka kiracının hedefi ya da önerisi 404 döner; yanıtta hedefin adı ya da alanları yoktur.
- [ ] AC-5 (zorunlu) — Temsilci başka bir temsilcinin önerisini okuyamaz (404); listesinde yalnız kendi önerileri vardır.
- [ ] AC-6 (zorunlu) — Değişiklik önerisinde `before` değerleri sunucu tarafından hedefin gönderim anındaki değerlerinden doldurulur; istemcinin gönderdiği `before` yok sayılır.
- [ ] AC-7 (zorunlu) — Aynı hedefe ikinci bekleyen değişiklik önerisi 409 `proposal_pending_exists` döner; var olan önerinin kimliği yalnız çağıranın kendi önerisiyse yanıttadır. Eşzamanlı iki gönderimden biri yazılır.
- [ ] AC-8 (zorunlu) — İptal anahtarı olan temsilci kendi `pending` önerisini geri çeker: durum `withdrawn`, MOD-0023 turu iptal; `withdrawn` öneriye karar 409 döner. Anahtarı olmayan 403 `proposal_withdraw_forbidden`, yükseltilmiş görevde 409 `proposal_withdraw_not_possible` alır ve öneri `pending` kalır.
- [ ] AC-9 (zorunlu) — Öneri hiçbir uçtan silinemez; soft delete alanları hiçbir akışta `true` olmaz.
- [ ] AC-10 (zorunlu) — Aday, birincil koltuktan yukarı aynı tüzel kişilikte etkin sahibi olan ilk etkin pozisyonun sahipleridir (`level = area-manager`); boş, etkin olmayan ya da başka tüzel kişilikteki ara pozisyon atlanır.
- [ ] AC-11 (zorunlu) — Zincirde aynı tüzel kişilikte dolu pozisyon yoksa kök birim ya da birimlerin yönetici pozisyonlarının sahipleri aday olur (`level = head-of-country`); temsilci bu yöneticinin kendisiyse sonraki basamağa geçilir.
- [ ] AC-12 (zorunlu) — İkisi de yoksa ya da temsilcinin koltuğu yoksa kiracı `Admin` rolündeki etkin kullanıcılar aday olur (`level = tenant-admin`), temsilci hariç; kimse kalmazsa 409 `proposal_approver_not_found` ve hiçbir şey yazılmaz.
- [ ] AC-13 (zorunlu) — Platform onaylayan okuması ya da onun Auth okuması cevap vermezse gönderim 503 `proposal_approver_unavailable` döner; sonraki basamağa düşülmez, ne öneri ne MOD-0023 örneği yazılır.
- [ ] AC-14 (zorunlu) — MOD-0023 şablonu yoksa 409 `proposal_workflow_template_missing`, kapalıysa 503 `proposal_workflow_unavailable`; ikisinde de listede öneri görünmez.
- [ ] AC-15 (zorunlu) — Gönderilen öneri Work Center'da adayın görev listesinde başlık, alt başlık ve `/CRM/AccountContactProposals?id=` bağlantısıyla görünür.
- [ ] AC-16 (zorunlu) — Onaylayan `reject` kararını nedensiz gönderirse 400 `proposal_rejection_reason_required`; nedenle gönderirse öneri `rejected` olur ve neden kaydedilir.
- [ ] AC-17 (zorunlu) — Temsilci kendi önerisine karar veremez (403 `proposal_self_decision`); aday olmayan `approve` sahibi 403 `proposal_not_approver` alır.
- [ ] AC-18 (zorunlu) — Eşzamanlı iki panel kararından yalnız ilki uygulanır, ikincisi 409 `proposal_not_pending` alır; panel isteği ile tamamlanma olayı aynı anda gelirse de ana kayıt bir kez yazılır.
- [ ] AC-19 (zorunlu) — `account.create` onaylanınca kurum `ACC-YYYY-000000` kodlu olarak oluşur, öneri `applied` olur ve `AppliedTargetId` kurumun kimliğidir.
- [ ] AC-20 (zorunlu) — `contact.create` bağlı önerisi onaylanınca hekim ve bağ birlikte oluşur; bağ yazılamazsa öneri `apply_failed` / `proposal_link_failed` olur ve `AppliedTargetId` oluşan hekimi gösterir.
- [ ] AC-21 (zorunlu) — Her `*.update` türü onaylanınca yalnız önerilen alanlar değişir; hedefin kodu, durumu, hekimin fotoğrafı ve görünen adı, bağın `ReportsToContactId` alanı önerilmedikçe aynı kalır.
- [ ] AC-22 (zorunlu) — Önerilen bir alan gönderimden sonra değiştiyse onay `apply_failed` / `proposal_target_changed` üretir ve hedef değişmez; kural kurum, hekim ve bağ için ayrı ayrı ve sürümden bağımsız çalışır. Değişen alan önerilmemişse öneri uygulanır.
- [ ] AC-23 (zorunlu) — Olay yoluyla gelen sonuç (MOD-0023 tamamlanma olayı) ve okuma sırasında uzlaştırma aynı uygulama noktasından geçer; aynı sonuç iki kez gelirse ikinci etkisizdir.
- [ ] AC-24 (zorunlu) — Ret, onay, uygulanamadı ve kapandı durumlarında temsilciye bildirim gider; panel reddinin bildirimi nedeni taşır; bildirim hatası kararı geri almaz.
- [ ] AC-25 (zorunlu) — Gönderimde eşleşme varsa ve `duplicateAcknowledged` yoksa 409 `proposal_duplicate_suspected` döner; temsilciye giden hiçbir yanıtta eşleşmenin sayısı, adı, şehri ya da kimliği yoktur.
- [ ] AC-26 (zorunlu) — Eşleşmeli öneriyi onaylayan `overrideDuplicates` ve gerekçe göndermeden onaylayamaz; gerekçe karara yazılır.
- [ ] AC-27 (zorunlu) — `POST /duplicate-check` hiçbir kayıt yazmaz ve gönderimle aynı genel sonucu (`duplicateSuspected`) döner.
- [ ] AC-28 (zorunlu) — Bu paketin her yazma komutu başarıda merkezi denetim kaydı yazar (`ICentralAuditDeclaration`); kayıtta kişisel veri değeri yoktur. Her dilim kendi komutlarıyla kanıtlar.
- [ ] AC-29 (zorunlu) — Web listesi `Layout = "_LayoutTenantShell"` ile çizilir; `approve` ya da `read-all` olmayan kullanıcıya iskelet çizilmez ve yönlendirme olmaz.
- [ ] AC-30 (zorunlu) — Web listesi ve hızlı görünüm 7 dilde metin taşır; sayfa kaynak dosyalarının anahtar kümeleri 7 dilde eşittir (yeni test; `resx-check` yalnız SharedResource'u okur).
- [ ] AC-31 (zorunlu) — `verify_datatable_page.py` Web listesi için sapma vermez.
- [ ] AC-32 (zorunlu) — Mobil sözleşmedeki her hata kodu CRM zarfının `errors` dizisinde makine kodu olarak döner (MOD-0149-FU01 biçimi).
- [ ] AC-33 (isteğe bağlı) — Ofis yazma uçlarının (`crm.account.create` vb.) davranışı değişmez; var olan testleri yeşil kalır.
- [ ] AC-34 (zorunlu) — `DecisionSurface = source` ile başlayan görev kartta `actionDepth = deeplink`, eylemsiz ve bağlantılı görünür; alanı göndermeyen başlatmada kart bugünkü eylemleriyle aynı kalır.
- [ ] AC-35 (zorunlu) — `source` görevine Work Center eylem ucundan gelen dört eylemin her biri 409 `WORK_ITEM_DECISION_AT_SOURCE` döner; onay görevi ve öneri değişmez; örnek okunamazsa da reddedilir.
- [ ] AC-36 (zorunlu) — `source` + boş `DeepLinkUrl` başlatması 400 döner, örnek yazılmaz.
- [ ] AC-37 (zorunlu) — CRM panelindeki onay ve ret aynı MOD-0023 görevini kapatır; ikinci görev oluşmaz.
- [ ] AC-38 (zorunlu) — Work Center ve MOD-0023 üretim kodunda `crm.account-contact-proposal` ya da başka bir CRM nesne türü adı geçmez.
- [ ] AC-39 (zorunlu) — Eşleşen niyet olmadan gelen onay (olay yolu ve uzlaştırma ayrı ayrı) ana kayda yazmaz; öneri `apply_failed` / `proposal_decided_outside_panel` olur, karar verene ve temsilciye bildirim gider.
- [ ] AC-40 (zorunlu) — Panelde başlayıp yarıda kalan onay, niyet eşleştiği için olay yoluyla ve uzlaştırmayla uygulanır.
- [ ] AC-41 (zorunlu) — Onaylayan hedefi FU02 kapsamında görmese ve MDM ülke okuması kapalı olsa da onay altı türde uygulanır; aynı kullanıcı ofis güncelleme ucunda bugünkü 404 / 503'ü almaya devam eder.
- [ ] AC-42 (zorunlu) — Uygulayıcı bağlamı HTTP gövdesi, başlık ya da sorgu ile kurulamaz; bağlamı uygulayıcıdan başka hiçbir üretim kodu kurmaz (mimari test).
- [ ] AC-43 (zorunlu) — Gerçek handler'larla, HTTP bağlamı ve kimlik olmadan altı tür de uygulanır; BRD'ye çağrı yapılmaz.
- [ ] AC-44 (zorunlu) — Komut başarılı olup durum yazılmadan süreç düşerse kurtarma öneriyi `applied` yapar; ikinci kurum, hekim ya da bağ oluşmaz ve `AppliedTargetId` ilk kaydı gösterir.
- [ ] AC-45 (zorunlu) — Uygulama sırasında geçici hata son durum üretmez: öneri `applying` kalır, sonraki denemede tamamlanır.
- [ ] AC-46 (zorunlu) — İki onaylayan yarışında birinin niyetinin yazılması ya da silinmesi ötekinin niyetini değiştirmez; sonucu bilinmeyen MOD-0023 çağrısında niyet kalır ve gelen onay uygulanır.
- [ ] AC-47 (zorunlu) — Saklanan aday listesinde olmayan birinin kararı (devredilmiş görev dahil) CRM ucunda 403 `proposal_not_approver` döner; MOD-0023'ten gelen onayı `apply_failed` / `proposal_decided_by_non_approver` olur.
- [ ] AC-48 (zorunlu) — `source` başlatmasında şablonun ilk adımının kendi adayı varsa Platform 409 `WORKFLOW_RUNTIME_CANDIDATES_IGNORED` döner ve örnek yazmaz; alanı göndermeyen başlatma değişmez.
- [ ] AC-49 (zorunlu) — MOD-0023 `cancelled` ve `timed-out` sonuçları öneriyi `closed` yapar (neden kodu ayrı), `WithdrawRequestedAt` doluysa `withdrawn`; ardından aynı hedefe yeni öneri açılabilir.
- [ ] AC-50 (zorunlu) — Panel dışından gelen ret öneriyi `rejected` yapar ve bildirim hemen gider; ilk yetkili okuma nedeni tamamlar, yorum boşsa ekranda neden yazılmadığı görünür.
- [ ] AC-51 (zorunlu) — §3.5.5 tablosundaki her kaynak hata kendi öneri koduyla FU01 biçiminde döner; tabloda olmayan hata `proposal_apply_error` olur.
- [ ] AC-52 (zorunlu) — `proposal_link_failed` önerisinden yeniden gönderim var olan hekime yalnız bağ kurar; ikinci hekim oluşmaz. Başkasının önerisinden yapılamaz (404).
- [ ] AC-53 (zorunlu) — Web görev ayrıntısı, çağıranda açık duran eylemsiz `deeplink` görevinde kaynağı açan tek düğmeyi çizer; `inline` görevlerin ekranı değişmez.
- [ ] AC-54 (zorunlu) — Olay ve uzlaştırma yolunda denetim aktörü `System`'dir; öneriyi okuyan kişi aktör olarak yazılmaz. Panel yolunda aktör karar verendir.
- [ ] AC-55 (zorunlu) — Temsilcinin görmediği kaydın yalnız telefon ya da e-posta eşleşmesi temsilciye uyarı üretmez, onaylayanın listesinde görünür; dakikada 30 istekten sonrası 429 `proposal_rate_limited` döner.
- [ ] AC-56 (zorunlu) — Son duruma geçişten 90 gün sonra öneride alan değeri, not, hedef adı ve eşleşme kalmaz; tür, durum, tarihler, alan adları, karar ve ret nedeni kalır. 89. günde hiçbir şey silinmez.
- [ ] AC-57 (zorunlu) — Görev başlığı, alt başlığı, fişleri ve bildirim alanları hekimin adı dışında kişisel bilgi (telefon, e-posta, adres, uzmanlık) taşımaz.
- [ ] AC-58 (zorunlu) — 45.000 kurum ve 130.000 hekimlik veri kümesinde mükerrer denetiminin p95'i 500 ms altındadır; doldurma işi ikinci kez koşunca satır sayısı değişmez.
- [ ] AC-59 (zorunlu) — MOD-0023'ün cevabı kaybolursa aynı `clientRequestId` ile yineleme tek öneri ve tek tur verir; `submitting` ve `not_sent` öneriler hiçbir listede görünmez.
- [ ] AC-60 (zorunlu) — Kurum ve hekimin ülkeleri farklıysa `crossCountryReason` olmadan bağ önerisi 400 `proposal_cross_country_reason_required` döner; nedenle bağ kurulur.
- [ ] AC-61 (zorunlu) — Auth iç ucu yalnız istenen kiracının, istenen roldeki etkin ve silinmemiş kullanıcılarını döner; servis kimliği olmayan çağrı reddedilir, yanıtta e-posta yoktur.
- [ ] AC-62 (zorunlu) — Altı tür için geçerli gövde doğrulamadan geçer ve doğru alanlarla saklanır; `TargetId`, `Link`, `AccountId`, `ContactId` kuralları tür başına §4.1'deki gibidir.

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
| S-8 | Aday listesinden temsilciyi dışlamamak | `Rep_is_never_own_approver` | AC-12 |
| S-9 | Platform hatasında boş aday listesiyle devam etmek | `Platform_down_writes_nothing` | AC-13 |
| S-10 | Ret nedeni denetimini kaldırmak | `Reject_without_reason_is_400` | AC-16 |
| S-11 | Kapıdaki `Version` koşulunu kaldırmak | `Panel_and_event_apply_once`, `Concurrent_panel_decisions_apply_once` | AC-18, AC-23 |
| S-12 | Önceki değer karşılaştırmasını atlamak | `Changed_target_field_fails_apply` (kurum, hekim, bağ ayrı satır) | AC-22 |
| S-13 | Öneri dışı alanları komuta boş göndermek | `Update_keeps_unproposed_fields` (fotoğraf, görünen ad, `ReportsToContactId` ayrı satır) | AC-21 |
| S-14 | Bildirim hatasını yukarı fırlatmak | `Notifier_failure_keeps_decision` | AC-24 |
| S-15 | Temsilci yanıtına eşleşme listesi ya da sayısı koymak | `Rep_response_carries_only_generic_warning` | AC-25 |
| S-16 | Onayda mükerrer gerekçesini istememek | `Duplicate_override_requires_reason` | AC-26 |
| S-17 | `duplicate-check`'te kayıt yazmak | `Duplicate_check_writes_nothing` | AC-27 |
| S-18 | Bir komuttan `ICentralAuditDeclaration`'ı kaldırmak | `Proposal_commands_are_audited` (+ AUD-001 mimari testi) | AC-28 |
| S-19 | Bağ yazımı hatasını yutmak | `Contact_with_link_failure_is_apply_failed` | AC-20 |
| S-20 | Geri çekmede MOD-0023 iptalini atlamak | `Withdraw_cancels_round` | AC-8 |
| S-21 | Türlerden birinin gönderim dalını kaldırmak | `Submit_accepts_each_kind` (altı tür için ayrı satır) | AC-1 |
| S-22 | Depoya `IsDeleted = true` yazan bir yol eklemek | `Proposal_is_never_soft_deleted` | AC-9 |
| S-23 | Şablon yokken öneriyi `pending` yazmak | `Missing_template_shows_no_proposal` | AC-14 |
| S-24 | Başlatma isteğinden bağlantıyı (`DeepLinkUrl`) çıkarmak | `Work_item_carries_title_and_link` | AC-15 |
| S-25 | `account.create` uygulamasında `AccountCode` göndermek | `Approved_account_gets_acc_code` | AC-19 |
| S-26 | Sayfada izin denetimini kaldırmak | `Proposals_page_without_permission_draws_no_shell` | AC-29 |
| S-27 | Bir dilde sayfa kaynağı anahtarını silmek | `Proposal_page_resources_have_equal_keys` | AC-30 |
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
| S-39 | Görünürlük sarmalayıcısını kaldırmak | `Apply_works_when_approver_cannot_see_target` | AC-41 |
| S-40 | Görünürlük sarmalayıcısını bağlam olmadan da açmak | `Office_update_still_honours_row_visibility` | AC-41 |
| S-41 | Bağlamı bir denetleyicide kurmak | `Only_applier_creates_apply_context` | AC-42 |
| S-42 | Referans sarmalayıcısını kaldırmak | `Apply_without_identity_uses_real_handlers` | AC-43 |
| S-43 | Yaratma handler'ında `PlannedTargetId`'yi yok saymak | `Crash_after_create_does_not_duplicate` (kurum, hekim, bağ ayrı satır) | AC-44 |
| S-44 | Geçici hatada `apply_failed` yazmak | `Transient_failure_stays_applying` | AC-45 |
| S-45 | Niyetleri tek alana indirmek | `Second_approver_does_not_erase_first_intent` | AC-46 |
| S-46 | Sonucu bilinmeyen çağrıda niyeti silmek | `Unknown_outcome_keeps_intent` | AC-46 |
| S-47 | Karar ucunda aday listesi denetimini kaldırmak | `Non_approver_is_403` | AC-17, AC-47 |
| S-48 | Karar ucunda kendi önerisi denetimini kaldırmak | `Self_decision_is_403` | AC-17 |
| S-49 | Sonuç yolunda aday listesi denetimini kaldırmak | `Delegated_approval_is_not_applied` | AC-47 |
| S-50 | Platform'da aday uyuşmazlığı denetimini kaldırmak | `Source_start_refuses_ignored_candidates` | AC-48 |
| S-51 | `timed-out` dalını kaldırmak | `Closed_rounds_close_proposal` (iki sonuç ayrı satır) | AC-49 |
| S-52 | Okumada neden tamamlamayı kaldırmak | `Outside_rejection_reason_is_completed_on_read` | AC-50 |
| S-53 | Hata tablosundan bir satırı silmek | `Every_source_error_maps_to_proposal_code` | AC-51 |
| S-54 | Yeniden gönderimde hekimi yeniden yaratmak | `Link_retry_reuses_contact` | AC-52 |
| S-55 | `app.js`'te eylemsiz `deeplink` dalını kaldırmak | `deeplink task without actions draws one open button` | AC-53 |
| S-56 | Uzlaştırmada aktörü HTTP'den almak | `Reader_is_never_audit_actor` | AC-54 |
| S-57 | Görünmeyen telefon eşleşmesinde temsilciyi uyarmak | `Hidden_phone_match_is_silent_for_rep` | AC-55 |
| S-58 | İstek sınırını kaldırmak | `Duplicate_check_is_rate_limited` | AC-55 |
| S-59 | Silme işinden `Changes` değerlerini çıkarmak | `Redaction_leaves_no_values` | AC-56 |
| S-60 | Görev başlığına telefon eklemek | `Work_item_and_notification_carry_only_the_name` | AC-57 |
| S-61 | `PhoneKey` indeksini kaldırmak | `Duplicate_lookup_uses_index` (sorgu planı) | AC-58 |
| S-62 | Başlatmada her seferinde yeni anahtar üretmek | `Lost_start_reply_creates_one_round` | AC-59 |
| S-63 | Ülke farkı denetimini kaldırmak | `Cross_country_link_requires_reason` | AC-60 |
| S-64 | Auth iç ucunda kiracı ya da etkinlik süzgecini kaldırmak | `Role_users_are_tenant_scoped_and_active` (iki ayrı satır) | AC-61 |
| S-65 | Tür başına alan kuralını kaldırmak | `Each_kind_requires_its_own_target_fields` | AC-62 |
| S-66 | Çözücüde boş pozisyonda durmak | `Empty_seat_is_skipped` | AC-10 |
| S-67 | Tekil kısmi indeksi kaldırmak | `Two_parallel_submissions_write_one` | AC-7 |

### 17.2 Diğer testler

- Entegrasyon (Mongo): indeksler, eşzamanlı iki karar, olay + uzlaştırma ikilisi.
- Platform (OD-2): onaylayan okumasının üç basamağı, kiracı uyuşmazlığında kimse dönmemesi, başkasının koltuğu için
  `platform.organization-seats.read` kuralı (`OrganizationLineManagers.cs:30-49` emsali).
- Mimari: her uçta `[HasPermission]`; AUD-001 defterinde CRM `Debt` sayısı değişmez, yeni komutlar borca girmez.
- Web: `verify_datatable_page.py`, sayfa kaynaklarının 7 dilde anahtar eşitliği, sayfa yardımı defteri; ortak anahtar eklenirse `resx-check`.
- AC-58 veri kümesi üretilmiş (sentetik) kayıttır; gerçek hekim verisi teste konmaz.

### 17.3 Canlı E4 denetimi

- **E-0 (salt okuma; DL-2 kodundan önce, DL-1'i bekletmez):** canlı kiracıda temsilcilerin birincil koltuğu, yönetici zinciri, tüzel kişiliklerin
  kök birim yöneticisi ve Admin rol sahipleri sayılır; §3.3 algoritmasının her temsilci için hangi basamakta sonuç
  verdiği sahibe raporlanır.
- **E-1:** test temsilcisi hekim önerir → bölge yöneticisinin Work Center'ında görev → ret (neden) → temsilci bildirimi;
  yeniden gönder → onay → hekim CRM'de, öneri `applied`.
- **E-2:** onaylayanın bölge kapsamı dışındaki bir hekimde değişiklik önerisi onaylanır ve uygulanır (§3.5.3).

## 18. Ready-for-dev Checklist

- [x] OD-1, OD-2, OD-3 karara bağlandı; A-6 kapandı (yön: sahip kararı crm-dcr-od-01, 2026-12-21; uygulayıcı: Work Center sahibinin cevabı, 2026-12-23). OD-1 kuralı §3.3'te algoritma olarak yazılıdır.
- [ ] OD-5: Auth sahibinin katalog satırları için XMC-001 izni yazılı. Koşullu cevap alındı (2026-12-23): satırların adı ve kapsamı §3.10'da yazılıdır; izin, Auth sahibinin paketi onaylamasıyla geçerli olur. Dosyalar §5'te adıyla yazılıdır.
- [ ] OD-12 (Auth iç okuma ucu) ve OD-13 (Work Center ayrıntı ekranı) izinleri yazılı.
- [x] OD-11 karara bağlandı (sahip kararı, 2026-12-23).
- [ ] Work Center sahibi paketi onayladı (§3.4.1).
- [ ] E-0 ölçümü sahibe raporlandı (yalnız DL-2'nin ön koşulu).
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
- Hekim ve bağ kaydına sürüm ve koşullu yazım (§3.5.4 kalan risk) — MOD-0150 takip paketi.
- Temsilciye iptal anahtarı hibesi — MOD-0023-FU06 canlıya girince.

## 21. Audited Events (Denetlenen Olaylar)

**Servisin denetim altyapısı bugün var mı?** Evet: `crm-merkezi-iletim | b | işaret | ICentralAuditDeclaration`
(`tests/architecture/audit-ledger/Diten.CrmService.md:18`).

| Komut | Olay adı | Nesne (tür) | Yol | İstisna sınıfı + gerekçe |
|---|---|---|---|---|
| `SubmitAccountContactProposalCommand` | Create | AccountContactProposal | b | — |
| `WithdrawAccountContactProposalCommand` | Cancel | AccountContactProposal | b | — |
| `DecideAccountContactProposalCommand` | Approve / Reject | AccountContactProposal (+ uygulanırsa hedef kimliği) | b | — |
| `ApplyAccountContactProposalOutcomeCommand` (sistem; olay ya da uzlaştırma) | Approve / Reject | AccountContactProposal | b | — ; aktör `System` (§3.5.3); karar veren önerinin `Decision` alanındadır |
| `RedactExpiredProposalsCommand` (sistem; günlük iş) | Update | AccountContactProposal | b | — ; aktör `System`; parti başına tek kayıt, yalnız sayı |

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
  "note": "…", "duplicateAcknowledged": false, "previousProposalId": null, "clientRequestId": "…" }
```

Değişiklik: `{ "kind": "account.update", "targetId": "…", "targetVersion": 7, "clientRequestId": "…", "changes": [{ "field": "addressLine", "after": "…" }] }`.
`targetVersion` yalnız `account.update` için gönderilir; hekim ve bağda yoktur. `clientRequestId` gönderim başına bir kez
üretilir, yanıt gelmezse **aynı değerle** yeniden gönderilir.

**Yanıt:** `{ id, code?, kind, status, applying, approval: { level, positionName }, duplicateSuspected }`. Eşleşme ayrıntısı
temsilciye dönmez.

**Hata kodları:**

| HTTP | Kod | Mobilde |
|---|---|---|
| 400 | `proposal_kind_invalid`, `proposal_field_not_allowed`, `proposal_no_change`, `proposal_client_request_id_required`, `proposal_cross_country_reason_required`, `proposal_target_validation_failed`, kurum komutunun kendi kodları | alanı işaretle |
| 403 | `permission_denied`, `proposal_self_decision`, `proposal_not_approver`, `proposal_withdraw_forbidden` | düğmeyi gizle / bilgi ver |
| 404 | `proposal_not_found`, `proposal_target_not_found` | listeyi yenile |
| 409 | `proposal_pending_exists` (+ kendi önerisiyse `existingProposalId`), `proposal_target_version_conflict`, `proposal_target_conflict`, `proposal_duplicate_suspected`, `proposal_not_pending`, `proposal_withdraw_not_possible`, `proposal_redacted`, `proposal_approver_not_found`, `proposal_workflow_template_missing`, `proposal_workflow_template_invalid` | "benzer kayıt olabilir" uyarısı göster, onay iste / kaydı yeniden oku / yöneticiye bildir |
| 429 | `proposal_rate_limited` | biraz sonra yeniden dene |
| 503 | `proposal_approver_unavailable`, `proposal_workflow_unavailable` | aynı `clientRequestId` ile yeniden dene; taslak cihazda kalır |

**Mobil davranışı:** öneri akışı gelene kadar ekleme / düzenleme düğmeleri gizli kalır (karar kaydı "Sonuçlar"); akış
gelince düğmeler "Öner" olarak, `crm.account-contact-proposal.create` taşıyan kullanıcıya görünür. Sonuç "Önerilerim"
listesinden okunur (OD-9). `applyFailureCode` ve `closed` nedenleri ayrıntıda döner: `proposal_target_changed`,
`proposal_decided_outside_panel`, `proposal_decided_by_non_approver`, `proposal_link_failed`, `proposal_apply_error`,
`proposal_round_cancelled`, `proposal_round_timed_out`. "Geri çek" düğmesi §3.4.2 hibesi gelene kadar gizlidir.

## Açık kararlar (OD)

| # | Soru | CT önerisi | Kim | ENGEL mi | Bekletilen dilim |
|---|---|---|---|---|---|
| OD-1 | Bölge yöneticisi ve ülke yöneticisi pozisyonu nasıl tanınır? Pozisyonda tür alanı yok (`Position.cs:5-27`) | (c) tür aranmaz: temsilcinin koltuğundan yukarı, aynı tüzel kişilikteki ilk dolu yönetici koltuğu = bölge yöneticisi; tüzel kişiliğin kök organizasyon biriminin yönetici pozisyonu = ülke yöneticisi. Seçenekler: (a) pozisyon kodu soneki (`TerritoryPositionPolicy.cs:18-27`) — RCS-001 otomatik `POS` koduyla bozulur; (b) Platform pozisyonuna rol türü alanı — MOD-0288 değişikliği | commercial-suite sahibi (E-0 ölçümüyle) | kapandı — sahip kararı crm-dcr-od-01 (2026-12-21): CT önerisi kabul; algoritma §3.3. E-0 ölçümü DL-2 kodundan önce | DL-2 |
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
| OD-12 | Auth'ta "roldeki etkin kullanıcılar" iç okuma ucu (Admin basamağı, §3.3) | Kiracıyla sınırlı, yalnız okuyan, yalnız kimlik ve ad; kodu commercial-suite yazar, Auth sahibi onaylar | Auth sahibi | hayır (izin DL-2'den önce; soru 2026-12-24'te hazırlandı) | DL-2 |
| OD-13 | Work Center Web ayrıntı ekranında eylemsiz `deeplink` görevine "Aç" düğmesi (§3.4.1) | Genel kural, CRM'e özel kod yok; kodu commercial-suite yazar, Work Center sahibi onaylar | Work Center sahibi | hayır (izin DL-2'den önce; soru 2026-12-24'te hazırlandı) | DL-2 |
| OD-14 | Temsilci geri çekerken iptal yetkisi | Ön sipariş yolu: anahtar "yalnız kendi başlattığını iptal eder" kuralıyla verilir | commercial-suite sahibi | **kapandı** — sahip kararı 2026-12-24 | DL-2 |
| OD-15 | Temsilciye mükerrer yanıtı | Yalnız genel uyarı; ayrıntı onaylayana | commercial-suite sahibi | **kapandı** — sahip kararı 2026-12-24 | DL-4 |
| OD-16 | Sonuçlanan öneride kişisel veri | 90 gün sonra silinir; görev kartı ve bildirimde yalnız hekimin adı | commercial-suite sahibi | **kapandı** — sahip kararı 2026-12-24 | DL-3 |
| A-6 | Kart nasıl davranır, Work Center tarafını kim yapar? | Kartta yalnız "Aç" | commercial-suite sahibi + Work Center sahibi | **kapandı** — yön: crm-dcr-od-01 (2026-12-21); uygulayıcı: kodu commercial-suite yazar, paketi ve kodu Work Center sahibi onaylar (2026-12-23, koşullar §3.4.1) | DL-2 |

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Çekirdek öneri kaydı — doğrulama, kayıt, okuma, izinler, kiracı, denetim, kayıt kodu; tur başlatma ve onaylayan çözümü arayüz arkasında, testte sahtesiyle; tek başına canlıya çıkmaz (AC-2…AC-7, AC-9, AC-28, AC-32, AC-33, AC-60, AC-62; S-1…S-6, S-18, S-22, S-29, S-30, S-63, S-65, S-67) | Öneri kaydı, Durumlar, Uçlar, İzinler, Kayıt kodu (RCS-001), Entity Fields, Validation Rules, Authorization Convention, Gateway / API Routing Decision, Audited Events (Denetlenen Olaylar), Mobil sözleşme (mobil ekip), Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-2 | Onaylayan çözümü, MOD-0023 turu, Work Center görevi, ret ve geri çekme — DL-1'e dayanır (AC-1, AC-8, AC-10…AC-17, AC-34…AC-38, AC-48, AC-49, AC-50, AC-53, AC-57, AC-59, AC-61; S-7…S-10, S-20, S-21, S-23, S-24, S-31…S-36, S-47, S-48, S-50…S-52, S-55, S-60, S-62, S-64, S-66) | Onaylayan çözümü (A-1), İş akışı turu ve Work Center görevi, Karar ve ana kayda uygulama, Failure Path to Verify, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-3 | Onay, ana kayda uygulama, kurtarma, bildirim ve kişisel verinin silinmesi — DL-2'ye dayanır (AC-18…AC-24, AC-39…AC-47, AC-51, AC-52, AC-54, AC-56; S-11…S-14, S-19, S-25, S-37…S-46, S-49, S-53, S-54, S-56, S-59) | Karar ve ana kayda uygulama, Bildirim, Kişisel verinin ömrü (sahip kararı, 2026-12-24), Runtime Constraints, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-4 | Mükerrer denetimi — DL-2 ve DL-3'e dayanır (AC-25…AC-27, AC-55, AC-58; S-15…S-17, S-57, S-58, S-61) | Mükerrer denetimi (A-3), Validation Rules, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-5 | Web listesi ve inceleme paneli, 7 dil, sayfa yardımı — DL-3'e dayanır (AC-29…AC-31; S-26…S-28) | Frontend File Contract, Layout & Shell Contract, Page Help (UXH-001), Acceptance Criteria | CT-E2 | plan kimliği yok | plan satırı yok |

Dağıtım kuralı: DL-1…DL-4 canlıya **birlikte** çıkar (DL-1 tek başına onaylayansız öneri biriktirir). Mobil "Öner"
düğmeleri ancak DL-1…DL-4 canlıdayken açılır. DL-5 Web'de karar panelini getirir; kart yalnız "Aç" verdiği için
onaylayan Web kullanıyorsa DL-5 de aynı dağıtımda çıkar. DL-5 olmadan karar yalnız mobil karar ucundan verilebilir. AC-33 her dilimde yeşil kalır.
AC-28 ve AC-32 her dilimde o dilimin komut ve kodlarıyla yeniden kanıtlanır.

## Handoff

- Paket `draft`. İnceleme turu 1 (`docs/records/reviews/MOD-0149-FU03/2026-12-24-72e29583.md`, UYGUN DEĞİL, 25 bulgu)
  bu sürümde işlendi; sahip kararları OD-14, OD-15, OD-16 kapandı. Sıradaki adım: OD-12 ve OD-13 izinleri, CT-APR-02
  inceleme turu 2, sonra CT-APR-01 onay satırı (Work Center ve Auth sahibinin onayı dahil). E-0 yalnız DL-2'yi bekletir.
- Hazırlıkta Golden Reference slim dosya seti şablon alındı (Web yalnız DL-5); backend düzeni Golden Reference ile aynı.
- Bu paket kod, commit, push ya da dağıtım izni değildir.
