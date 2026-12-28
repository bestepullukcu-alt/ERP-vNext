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
golden_reference: slim (Web'de öneri oluşturma formu yok; karar formu 5 alan, yönetici işlemi formu 2 alan, §11)
data_mode: server
entity_base: EntityBase (yeni `AccountContactProposal`; `Account`, `Contact`, `AccountContactLink` aynen)
status: ready-for-dev
runtime_code_allowed: false
owner: module-pack-author
branch: feature/crm/mod-0149-fu03-account-contact-proposals
started: 2026-12-21
target: TBD (bu sürümün CT-APR-02 incelemesi + CT-APR-01 onay satırı + sahibin kod izni sonrası; sahip kararı K-DCR-1'deki istenen tarih 2026-12-22; OD-1/2/3 ve A-6 yönü 2026-12-21 sahip kararıyla kapandı; A-6 2026-12-23'te Work Center sahibinin cevabıyla kapandı; inceleme turu 1 bulguları 2026-12-24'te, tur 2 bulguları 2026-12-25'te, tur 3 ve tur 4 bulguları 2026-12-26'da, tur 5…tur 8 bulguları 2026-12-28'de işlendi)
form_field_count: 7
risk: "HIGH — (1) yetki: temsilcinin doğrudan yazamadığı ana kayda onaylanan öneri sistem eliyle yazılır; onaylayanın yanlış çözülmesi yetkisiz kişiye karar verdirir; (2) Platform'a yeni okuma (onaylayan zinciri, XMC-001) ve Auth kataloğuna yeni anahtarlar (XMC-001); (3) iş akışı olay yolunda çağıran token'ı yok — ana kayda yazım ve referans doğrulaması bağlamsız çalışmalı; (4) kişisel veri (hekim adı, telefon, e-posta) bekleyen öneride saklanır; (5) mobil sözleşme yeni; (6) MOD-0023 okumaları bugün kiracıdaki her okuyucuya hekim adını ve ret nedenini verir — §3.4.3 okuma kapısı canlıya çıkış koşuludur."
decision_ids: [K-DCR-1]
predecessor: MOD-0149 (Account kayıt sistemi) · MOD-0150 (Contact, AccountContactLink) · MOD-0168 (ön sipariş onay deseni, WP-VW-W6) · WP-VW-W3 (CRM genel onay akışı `WorkflowApprovalFlow`)
consumers: mobil uygulamalar (Android, iOS — mobil ekip) · Work Center (MOD-0023 görevi, Work Center sahibinin alanı) · Web CRM (onaylayan / tümünü okuyan)
dependencies:
  - MOD-0149 (parent — Account; `CreateAccountCommand`, `UpdateAccountCommand` aynen kullanılır)
  - MOD-0150 (Contact ve AccountContactLink; `CreateContactCommand`, `UpdateContactCommand`, `LinkContactToAccountCommand`, `UpdateAccountContactLinkCommand` aynen kullanılır)
  - MOD-0149-FU02 (satır görünürlüğü — temsilci yalnız gördüğü kayda değişiklik önerir; kodu 2026-12-24'te main'e girdi, `b321fb4b6`)
  - MOD-0023 (iş akışı örneği, onay görevi, karar; çalışma anı aday listesi `CandidatePrincipalIds`)
  - MOD-0288 / Platform organizasyon koltuğu (temsilcinin koltuğu, tüzel kişiliği, yönetici zinciri — yeni okuma OD-1, OD-2)
  - Platform bildirimleri (iç gönderim; yeni dört olay kodu, CRM manifesti)
  - Platform ortak kayıt kodu servisi MOD-0040-FU02 (öneri kodu, OD-3)
  - Diten.AuthService izin kataloğu (yeni beş anahtar, XMC-001 — OD-5, OD-20) ve rol kullanıcılarını okuyan iç uç (OD-12)
  - MOD-0023 genel iptal ucunda "yalnız başlatan iptal eder" kuralı (planlı; paket numarası henüz ayrılmadı) — geri çekme hibesinin ön koşulu, §3.4.2
  - MOD-0023-FU06 (kısıtlı içerik; DL-6 ile aynı motor dosyalarını değiştirir — önce FU06'nın DL-1…DL-5 dilimleri girer, sahip kararı 2026-12-26, OD-21, §7)
  - Work Center (görev kartı; genel "karar kaynağında" kuralı §3.4.1, A-6 — XMC-001 izni 2026-12-23)
---

# MOD-0149-FU03 — Temsilcinin müşteri ve kişi önerisi, bölge yöneticisi onayı

> **`ready-for-dev` — onay satırı bekler; tek başına kod izni vermez.** Sıra: bu sürümün CT-APR-02 incelemesi → aynı SHA'ya
> CT-APR-01 onay satırı → sahibin ayrı kod izni → kod. `runtime_code_allowed: false` bunu söyler; onaydan sonra künye değişmez.
> Onaylayan paketi yazmamış biridir (yüksek risk). Bu paket commit, push, PR ya da dağıtım izni değildir. İlk onay yalnız DL-1 ve DL-6'yı açar; öteki dilimler §18.2'deki
> koşulları kapanınca yeni bir onay satırıyla açılır. E-0 canlı ölçümü (§17.3) DL-2 kodundan önce yapılır;
> DL-1 onu beklemez. MOD-0023 okuma kapısı (§3.4.3) canlıda ölçülmeden hiçbir öneri ucu canlıya çıkmaz.
>
> **Revizyon (2026-12-28):** künye `ready-for-dev` oldu (sahip kararı, Beste: «geçir»). Kural, alan, dilim ve ölçüt değişmedi.
> Önceki sürümün incelemesi UYGUN'dur (`docs/records/reviews/MOD-0149-FU03/2026-12-28-4ebff7fb.md`).
>
> **Kod atıfları:** satır numaraları `origin/main` `1a4a09d44` üzerinde ölçüldü (2026-12-28). `WorkflowApprovalCore.cs` hep
> CRM'deki dosyadır (MDM'de aynı adlı başka dosya vardır). Satır kayarsa adı yazılan üye esastır.
>
> **Ne getirir:** Temsilci müşteri (kurum), kişi (hekim) ve müşteri–kişi bağı için yeni kayıt ya da var olan kayıtta
> değişiklik **önerir**. Öneri, temsilcinin kendi şirketindeki bölge yöneticisine (yoksa ülke yöneticisine, o da yoksa
> kiracının Admin'ine) Work Center görevi olarak gider. Takılan öneriyi CRM yöneticisi kapatır ya da başka onaylayana yönlendirir. Onaylanınca değişiklik var olan komutlarla ana kayda yazılır;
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
Admin'i); CRM yöneticisi (takılan öneriyi kapatır ya da yönlendirir); veri sorumlusu (tümünü okuma, isteğe bağlı).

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
- Mükerrer denetimi (var olan kayıt ve bekleyen öneri); onaylayanın yeni hekim önerisini var olan hekime bağ olarak onaylaması.
- Takılan önerinin CRM yöneticisi tarafından kapatılması ya da yönlendirilmesi (§3.4.4).
- Sonuçlanan önerilerdeki kişisel verinin süresi dolunca silinmesi (§3.11).
- Temsilciye bildirim (onay, ret, uygulanamadı).
- Web: onaylayan / tümünü okuyan için öneri listesi ve inceleme paneli (DL-5).
- Mobil sözleşme (§ "Mobil sözleşme").

**Kapsam dışı (nereye gider):**

- Ofis / veri sorumlusu yazma uçları (`AccountController.cs:125-131`, `ContactController.cs:61-67`,
  `AccountContactController.cs:44-59`) — **değişmez**; ofis rolü doğrudan yazmaya devam eder.
- K-CC-1 döneminde temsilcinin eklediği kayıtların geriye dönük incelenmesi — yapılmaz (A-5).
- Bekleyen bir öneriye dayanan öneri (önce kurum önerisi, onaylanmadan aynı kuruma hekim önerisi) — takip işi (§20). Yeni
  hekim önerisi yalnız kayıtlı bir kuruma bağlanır (OD-22); kurum da yeniyse temsilci önce onun onayını bekler.
- Müşteri hiyerarşisi (üst kurum), logo / fotoğraf, dış referans, müşteri ilişkisi (`AccountRelationship`), kişi
  durumu ve silme önerisi — kapsam dışı; temsilci bunları önermez (§4.2).
- Web'de temsilcinin öneri oluşturması — takip işi (§20); bu pakette öneri mobil ya da API ile açılır.
- Work Center'da §3.4.1'deki genel kural dışında değişiklik; Work Center'a CRM'e özel kod (nesne türü adı dahil) girmez (A-6).
- MOD-0023 iş akışı motorunda §3.4.1'deki isteğe bağlı başlatma alanı, onun başlatma denetimleri ve §3.4.3 okuma kapısı dışında değişiklik — yok; var olan çalışma anı aday listesi kullanılır.
- Mobil uygulama kodu — mobil ekibin işi; bu paket sözleşmeyi verir.

**Sınır kuralları.**

- Bu paket MOD-0149 ve MOD-0150 nesnelerinin şemasını değiştirmez; yalnız komutlarını çağırır. İki istisna eklemelidir ve
  ofis davranışını değiştirmez: üç yaratma handler'ı uygulayıcı bağlamında önceden üretilmiş kimliği kullanır (§3.5.2);
  mükerrer araması için ayrı bir türetilmiş anahtar koleksiyonu tutulur (§3.6).
- Onaylanan öneri ana kayda **temsilcinin yetkisiyle değil, öneri uygulayıcısının sistem yetkisiyle** yazılır; temsilciye
  `crm.contact.create` vb. geri verilmez (K-DCR-1).
- Yeni onay altyapısı icat edilmez: onaylayanın bulunması ön sipariş desenini (`PreOrderApprovalService.ApproversOfAsync`,
  `PlatformPreOrderLineManagerReader`), tur / karar / sonuç CRM'in genel onay akışını (`WorkflowApprovalCore.cs:139-143`) izler.

## 3. Owned Objects

### 3.1 Öneri kaydı

`AccountContactProposal : EntityBase` — koleksiyon `crm_account_contact_proposals`. Bir öneri **tek bir hedefe** tek bir
işlemdir (§4.1 `Kind`). `IWorkflowApprovable` uygular (`WorkflowApprovable.cs`): `ReviewRounds`, `Decisions`, `Status`.

| Kind | Hedef | Uygulanınca çağrılan komut |
|---|---|---|
| `account.create` | yeni kurum | `CreateAccountCommand` (kod `ACC-YYYY-000000`, KALSIN) |
| `account.update` | var olan kurum | `UpdateAccountCommand` (`expectedVersion` ile) |
| `contact.create` | yeni hekim ve var olan bir kuruma bağı; kurum **zorunlu** (OD-22) | `CreateContactCommand`, ardından `LinkContactToAccountCommand` |
| `contact.update` | var olan hekim | `UpdateContactCommand` |
| `account-contact.create` | var olan hekimi var olan kuruma bağlama | `LinkContactToAccountCommand` |
| `account-contact.update` | var olan bağ (rol, birincil, geçerlilik, bağı sonlandırma = `Status` / `ValidTo`) | `UpdateAccountContactLinkCommand` |

**Yeni hekimde kurum zorunludur (OD-22, sahip kararı 2026-12-26).** Kuruma bağlı olmayan hekimi temsilci göremez
(MOD-0149-FU02, `AccountVisibility.CanSeeContactAsync`); kurumsuz öneri onaylansa bile temsilcinin işine yaramazdı. `Link` ya da
`Link.accountId` yoksa 400 `proposal_link_account_missing`. Kurum kayıtlı, silinmemiş, aynı kiracıda ve temsilciye görünür
olmalıdır; değilse 404 `proposal_target_not_found`. Onaylanmamış bir kurum önerisinin kimliği kurum değildir, o da 404 alır.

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
| `closed` | Kararsız kapandı; neden `proposal_round_cancelled`, `proposal_round_timed_out`, `proposal_start_unknown` ya da `proposal_closed_by_admin` | MOD-0023 sonucu, kurtarma işi (§3.5.2) ya da CRM yöneticisi (§3.4.4) |
| `not_sent` | İç son durum: tur kesin olarak başlatılamadı; listede görünmez, değerleri hemen silinir | Gönderim |

**MOD-0023 sonuçlarının eşlemesi (kapalı liste):**

| Sonuç | Öneri | Bildirim |
|---|---|---|
| `approved` | §3.5 kuralları: `applied` ya da `apply_failed` | `approved` / `applyfailed` |
| `rejected` | `rejected` | `rejected` |
| `cancelled`, öneride `WithdrawRequestedAt` dolu | `withdrawn` | yok |
| `cancelled`, `WithdrawRequestedAt` boş | `closed` / `proposal_round_cancelled` | `closed` |
| `timed-out` | `closed` / `proposal_round_timed_out` | `closed` |

- **Gönderim sırası.** Doğrulama ve onaylayan çözümü geçmeden hiçbir şey yazılmaz. Sonra öneri `submitting` yazılır (aday
  listesi ve şablon kodu öneride saklanır), yaratma türünde yeniden gönderimse zincir bir kez daha okunur (aşağıda), tur genel akışın anahtarıyla başlatılır
  (`crm.account-contact-proposal:{öneri kimliği}:r{tur no}`, `WorkflowApprovalCore.cs:48`), öneri `pending` olur.
- **İlk denemede** kesin ret (şablon yok, 4xx) → `not_sent`. Sonuç bilinmiyorsa (zaman aşımı, 5xx) öneri `submitting` kalır
  ve 503 döner.
- **Yineleme.** Temsilci aynı `clientRequestId` ile yeniden gönderince ya da listesini okuyunca başlatma aynı anahtarla,
  **saklanan** aday listesi ve şablonla yinelenir; onaylayan yeniden çözülmez, çünkü MOD-0023 aynı anahtarda farklı veri
  görürse 409 döner (`StartWorkflowInstanceHandler.cs:590-608`). Yinelemede 4xx gelirse önce `instances/by-objects` okunur:
  tur varsa öneri `pending` olur, okuma başarılı ve boşsa `not_sent`, okunamazsa `submitting` kalır (503).
  Yaratma türünde yeniden gönderimin **her** başlatma yinelemesi önce zinciri okur; süreç öneri yazıldıktan sonra düşmüşse de öneri
  hazır hekimsiz başlatılmaz.
- **Aday öneriyi açınca.** Kart açıkken öneri hâlâ `submitting` ise adayın kendi token'ıyla yapılan okuma turu bulur ve
  öneriyi `pending` yapar; "Aç" boşa çıkmaz.
- **`not_sent` ve aynı `clientRequestId`:** ilk kesin hata (`StartFailureCode`) aynen döner; yeni deneme yeni
  `clientRequestId` ister. `submitting` öneri 24 saat içinde çözülmezse §3.5.2 kurtarma işi kapatır.
- Taslak durumu yoktur (taslağı mobil cihaz tutar).
- `applied`, `apply_failed`, `rejected`, `withdrawn`, `closed`, `not_sent` son durumlardır; son duruma geçiş
  anı `ClosedAt`'e bir kez yazılır, sonra değişmez. **Yeniden gönderme (A-2):**
  temsilci reddedilen, uygulanamayan ya da kapanan öneriden **aynı türde** yeni bir öneri açar (`PreviousProposalId` dolu); eski
  öneri değişmez. Önceki öneri kendisinin değilse ya da görünmüyorsa (`submitting`, `not_sent`) 404 `proposal_not_found`; değerleri
  silinmişse 409 `proposal_redacted`; durumu `pending`, `applying`, `applied` ya da `withdrawn` ise veya türü (değişiklikte hedefi)
  farklıysa 409 `proposal_previous_not_resendable`. Denetim bu sırayla yapılır ve önceki hatanın nedenine bakmaz (§3.5.8).
  **Deneme zinciri:** ilk öneri ve ondan doğan bütün yeniden gönderimler aynı `ChainRootId`'yi taşır (§4.1). Temsilci zincirin eski
  bir halkasını da gösterebilir; ama yaratma türlerinde (`account.create`, `contact.create`) zincirde aynı anda tek açık öneri olur (409
  `proposal_pending_exists`) ve zincirde `applied` öneri varsa yeniden gönderilemez (409 `proposal_previous_not_resendable`).
  **Yaratma türlerinde zincir iki kez okunur** (öteki türlerde ikinci okuma da bu 409 da yoktur): gönderimin başında ve öneri `submitting` yazılıp `PendingKey` alındıktan sonra, tur başlamadan. Anahtar
  alındıktan sonra zincirde başka açık öneri kalamaz, bu yüzden ikinci okuma kesindir. O anda `applied` halka varsa öneri `not_sent`
  olur (`StartFailureCode` = `proposal_previous_not_resendable`, anahtar boşalır) ve yanıt 409 `proposal_previous_not_resendable`'dır; tur
  başlamaz. Oluşmuş hekim varsa `ResumeContactId` bu okumayla yazılır (§3.5.6). İkinci okuma yapılamazsa tur başlatılmaz, öneri
  `submitting` kalır ve 503 `proposal_workflow_unavailable` döner (temsilci için anlamı aynıdır: tur başlamadı, aynı `clientRequestId` ile
  yeniden dene); yineleme bu okumadan devam eder.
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
  `?levels=all` ilk sonuçta durmaz: zincirdeki bütün dolu pozisyonların, ülke yöneticisinin ve kiracı Admin'inin sahiplerini
  birlikte verir (yalnız yönlendirme listesi için, §3.4.4).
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
  anı adayı da gelirse Platform 409 `WORKFLOW_RUNTIME_CANDIDATES_IGNORED` döner, tur açılmaz.
- **Şablon tek adımlıdır.** İkinci adım olursa MOD-0023 ilk onayda başarı döner ama örnek açık kalır
  (`WorkflowTaskTransitionSupport.cs:196-198`, `:230-238`) ve ikinci adımın adayı A-1 dışındadır. `source` başlatmasında
  birden çok adım varsa Platform 409 `WORKFLOW_SOURCE_REQUIRES_SINGLE_STEP` döner, tur açılmaz. Adım e-imza istemez.
- CRM iki ret kodunu da `proposal_workflow_template_invalid` olarak verir. Alanı göndermeyen başlatmalar bugünkü gibi çalışır.
- Tur, kayıt ve karar CRM'in genel onay akışıyla yürür (`WorkflowApprovalFlow.SubmitAsync` gönderim, `DecideAsync` karar):
  `WorkflowApprovalKind` listesine yeni tür eklenir; gönderime isteğe bağlı aday listesi eklenir (eklemeli değişiklik;
  var olan iki tür aynen — ön siparişin `ClaimWorkflowStartRequest` ekiyle aynı biçim).
- Görev kartı Work Center'da bugünkü yedek çözücüyle görünür: başlatıcının verdiği başlık / alt başlık / bağlantı
  (`SnapshotApprovalSourceResolver.cs:14-16` her nesne türünü yanıtlar; `WorkflowApprovalWorkItemProvider.cs:143-175`
  önce sahibi olan çözücüyü, yoksa yedeği kullanır). Başlık: `{tür etiketi} · {kurum ya da hekim adı}`; onaylayan
  hangi hekim olduğunu görsün diye ad başlıkta kalır (sahip kararı 2026-12-25, OD-19), sızıntıyı §3.4.3 kapatır. Hekimin
  başka bilgisi (telefon, e-posta, uzmanlık, adres) başlığa, alt başlığa ya da fişlere yazılmaz (sahip kararı 2026-12-24).
  Alt başlık: temsilcinin adı, bağlantı `/CRM/AccountContactProposals?id={id}`, fişler: tüzel kişilik öneki, ülke.
- Sonuç iki yoldan gelir: MOD-0023 tamamlanma olayı (`ClaimWorkflowOutcomeConsumer.cs:14-33` — nesne türüne göre yönlendirme;
  yeni tür eklenir) ve okuma sırasında uzlaştırma (`PreOrderApprovalService.ReconcileAsync` kalıbı; 120 sn'den eski açık tur).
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
  döner (`WorkCenterNext/app.js`, `renderActionRail`), kaynak kartı da `deeplink` değerinde düğmeyi gizler
  (`renderSourceCard`); düğme yalnız liste satırındadır (`actionCluster`). Kural genel olarak eklenir: çağıranda açık duran, eylemsiz ve
  bağlantısı olan `deeplink` görevinde ayrıntı ekranı kaynağı açan tek düğmeyi çizer. Kod nesne türü adı taşımaz. Bu dosya
  2026-12-23 izninde yoktu; Work Center sahibinin izni **OD-13**.
- **Sunucu:** `WorkflowApprovalWorkItemActionDispatcher` `source` olan görevde dört eylemin (`approve`, `reject`,
  `requestInfo`, `delegate`) hepsini MediatR'dan önce 409 `WORK_ITEM_DECISION_AT_SOURCE` ile reddeder; görev değişmez.
  Örnek okunamazsa eylem yine reddedilir (kapalı kalır).
- **Aynı görev:** CRM paneli kararı onaylayanın kendi token'ıyla MOD-0023'ün var olan onay / ret ucuna gönderir; ikinci
  görev açılmaz, Work Center'daki görev bu kararla kapanır.
- **Var olan akışlar:** alanı göndermeyen her başlatma bugünkü gibi satır içi kalır.

#### 3.4.2 Geri çekme

Genel akış turu MOD-0023 görev iptaliyle kapatır (`WorkflowApprovalFlow.WithdrawAsync`); uç `platform.workflow.tasks.cancel`
ister (`WorkflowDefinitionsController.cs:278-279`) ve temsilcide bu anahtar yoktur.

- **Sahip kararı (2026-12-24):** ön siparişteki yol izlenir. Temsilciye bu anahtar, genel iptal ucunda yalnız başlatanın
  iptal edebilmesi kuralı canlıda ölçülünce verilir; daha önce verilmez, çünkü anahtar bugün başkasının görevini de iptal
  ettirir. Hibe yapılandırmadır, bu paketin kodu değildir.
- **Hibeden önceki koşul:** canlıda, anahtarı taşıyan bir test kullanıcısının başkasının başlattığı görevi iptal denemesi
  403 döner ve görev açık kalır (E-5, §17.3). Bir paketin canlıya çıkmış olması tek başına yetmez.
- **Kuralın paketi:** önerilen aday MOD-0023-FU07'dir, numara henüz ayrılmadı; yeni numara ayrılınca buraya eklenecek.
  MOD-0023-FU06 bu kural değildir: o numara kısıtlı içerik paketindedir (sahip kararı 2026-12-25) ve kısıtlı olmayan görevin
  genel iptaline başlatan kuralı koymaz.
- Sıra: `WithdrawRequestedAt` yazılır → iptal çağrılır → `withdrawn`. İptal başarısızsa işaret silinir, öneri `pending`
  kalır; sonuç bilinmiyorsa işaret kalır ve tur sonucu §3.2 eşlemesiyle belirler.
- Hata: 403 `proposal_withdraw_forbidden` (anahtar yok); 409 `proposal_withdraw_not_possible` (bekleyen adım yok ya da
  görev yükseltilmiş); 503 `proposal_workflow_unavailable`.
- Yönlendirilmiş turu (§3.4.4) temsilci başlatmadığı için geri çekemez: 409 `proposal_withdraw_not_possible`.
- Hibe gelene kadar mobil "Geri çek" düğmesini göstermez; açık kalan yollar onaylayanın reddi ve CRM yöneticisinin
  kapatmasıdır.

#### 3.4.3 MOD-0023 okuma kapısı — `source` örnekleri (OD-19)

**Ölçülen sızıntı.** `platform.workflow.instances.view` taşıyan herkes kiracının bütün örneklerini başlığıyla, bütün
görevlerini ve her örneğin yorumlarını okur (`GetWorkflowInstanceListHandler.cs:22-25`, `GetWorkflowTaskListHandler.cs:20-23`,
`GetWorkflowInstanceHistoryHandler.cs:51-123`, `WorkflowModels.cs:645-662`). Temsilci rolü bu anahtarı ön sipariş için taşır.

**Kural.** `DecisionSurface = source` olan örneği yalnız şu kişiler görür: başlatan (`StartedByUserId`); herhangi bir
görevinin güncel atama kaydında aday olan (`WorkflowTaskTransitionSupport.IsListedFor`); o örnekte işlem yapmış kişi (geçiş
kaydı); yetkili yönetici okuyucu = `platform.workflow.definitions.manage` (`IActorPermissionContext.Has`). Yönetici anahtarı
yeni değildir: iptal kuralı için de aynı anahtar seçildi (MOD-0168-FU01 karar kaydı, "yönetici yolu korunur" kararı, 2026-12-09) ve
kiracı rolüne verilemez. Öteki okuyucuya örnek **yoktur**. Kural tek yerdedir (`WorkflowInstanceReadGate`) ve nesne türü adı
taşımaz. `inline` örnekte kapı çalışmaz.

| Okuma yolu | Görmeyene |
|---|---|
| `GET instances`, `GET tasks` | satır yok |
| `GET instances/{id}`, `GET instances/{id}/history` | 404 `NOT_FOUND_NON_LEAKAGE` (yok olan örnekle aynı) |
| `GET instances/by-objects` | o nesne için boş liste (`includeDeleted` dahil) |
| E-imza konusu (`WorkflowTaskSignableSubjectProvider.cs:54-84` başlığı döner) | konu bulunamadı (daha önce atılmış imzadaki kopya: §3.11 kabul edilen risk) |

Ölçülüp dokunulmayan yollar: `tasks/mine` ve Work Center panosu yalnız adaya gösterir (`GetMyWorkflowTasksHandler.cs:64-70`,
`WorkflowApprovalWorkItemProvider.cs:408-419`); Work Center tekil okuması yalnız görev motoru görevidir
(`WorkItemsController.cs:137`); tamamlanma olayında başlık ve yorum yoktur; `transitions/evaluate` ad ve yorum
döndürmez, ama durum ve neden koduyla birlikte örnek, şablon ve açık görev kimliğini döner
(`EvaluateWorkflowTransitionGateHandler`); güvenilir tüketici uçları servisler arasıdır. MOD-0023 kendisi bildirim göndermez.

- **Ret nedeni** için ek kod yoktur: neden yalnız geçmişte durur ve geçmiş aynı kapıyla kapanır. Nedeni yalnız CRM'de tutmak
  seçilmedi; panel dışı reddin nedeni yine MOD-0023'te kalırdı ve kapı zaten gerekirdi.
- **Tüketiciler (ölçüldü).** CRM (claim, bilgi yolu, mevzuat metni, itiraz, fiyat, ön sipariş), MDM ve Inventory istemcileri,
  Web Claims geçmişi (`ClaimsController.V2.cs:280`) ve Web iş akışı konsolu bu okumaları kullanır; hiçbiri `DecisionSurface`
  göndermez, davranışları değişmez.
- **CRM uzlaştırması** çağıranın token'ıyla koşar (`GatewayClaimWorkflowClient.cs:304-321`). Temsilci başlatan, onaylayan aday
  olduğu için ikisi de turu görür. Üçüncü okuyucuda (`read-all`, CRM yöneticisi) cevap boştur. **Boş cevap "tur yok" demek
  değildir:** yalnız öneriyi gönderen temsilcinin yinelemesi boş cevaptan `not_sent` çıkarır (§3.2); öteki her okumada öneri
  olduğu gibi kalır, hata verilmez.
- **Yönlendirilmiş turu temsilci göremez:** onu yönlendiren kişi başlatmıştır (§3.4.4). Temsilcinin okuması o turda hiçbir şey
  değiştirmez; sonucu tamamlanma olayı, yeni onaylayanın ya da yönlendirenin okuması işler.
- **Canlıya çıkış koşulu:** bu kapı canlı Platform'da temsilci token'ıyla ölçülmeden (E-3) CRM öneri uçları canlıya çıkmaz.

#### 3.4.4 CRM yöneticisi: kapatma ve yönlendirme (OD-17)

Görev aday dışı birine devredilmiş, aday ayrılmış ya da kimse karar vermiyorsa öneri `pending` kalır ve aynı hedefe yeni
öneri açılamaz. Çıkış yolu `crm.account-contact-proposal.manage` anahtarıdır. İki işlem de yalnız `pending` öneride çalışır
(değilse 409 `proposal_not_pending`), neden ister (400 `proposal_admin_reason_required`) ve `AdminActions` satırı ile merkezi
denetim kaydı bırakır. Öneren kendi önerisinde bu işlemleri yapamaz ve yönlendirme adaylarını okuyamaz (403
`proposal_self_decision`), `manage` taşısa bile.

- **Kapat:** öneri `closed` / `proposal_closed_by_admin` olur, `PendingKey` boşalır, temsilciye `closed` bildirimi gider.
- **Yönlendir:** hedef kişi yalnız `GET /{id}/reassign-candidates` listesinden seçilir (Platform `levels=all`, §3.3). Listede
  temsilci (öneren) ve yönlendiren kişi yoktur; liste dışı kişi 409 `proposal_reassign_target_invalid`. Yönlendirenin
  dışlanması zorunludur: yeni turu o başlatır, MOD-0023 başlatana onay verdirmez. Sıra: yeni tur başlatılır (anahtar tur
  no, hedef ve yönlendireni taşır) → öneri `Version` koşuluyla tek yazımda yeni tura geçer (`Approval` yenilenir, eskisi
  `PreviousApprovals`'a, eski tur `proposal_reassigned` ile kapalı) → eski görev iptal edilmeye çalışılır. Başlatmanın sonucu
  bilinmiyorsa öneri değişmez, 503. Araya karar girdiyse 409 `proposal_not_pending`.
- **Kapanan turun sonucu öneriyi değiştirmez:** sonuç yalnız önerinin açık turuyla eşleşirse işlenir.
- **Artık görev.** CRM yöneticisi eski MOD-0023 görevini her zaman iptal edemez (genel iptal ucuna başlatan kuralı
  gelince iptal başlatana ya da `definitions.manage`'a kalır; yükseltilmiş görev iptal edilemez,
  `WorkflowTaskTransitionSupport.cs:679`). İptal edilemezse işlem yine başarılıdır. Kart açılınca panel "bu öneri kapandı /
  yönlendirildi" der ve tek düğme verir: `POST /{id}/dismiss-task` çağıranın bu öneriye ait, açık turda olmayan görevini
  MOD-0023'te kapatır; öneri değişmez.
  - **Eylem `reject`'tir**, çağıranın kendi token'ıyla. Onaylayanda `cancel` anahtarı yoktur (§3.10), adaylığı MOD-0023
    denetler. Neden kodu ve yorum aynı sabit değerdir: `CRM_ACCOUNT_CONTACT_PROPOSAL_TASK_DISMISSED`; kullanıcıdan metin
    alınmaz. Şablon ret yorumu istediği için yorum boş bırakılamaz. Bu ret kapanmış turun sonucudur, öneriyi değiştirmez.
  - **Hangi görevler:** önerinin `by-objects` turlarından açık tur dışındakiler, çağıranın görev listesiyle kesiştirilir.
    Yalnız öneride kayıtlı turlara bakılmaz; böylece §3.2'deki geç açılmış turun görevi ile yönlendirmede araya karar girince
    **sahipsiz kalan yeni turun** görevi de kapanır. Böyle bir görev yoksa 409 `proposal_not_pending`.

### 3.5 Karar ve ana kayda uygulama

#### 3.5.1 Kim, nereden karar verir

- **Karar:** `approve` | `reject`. Ret nedeni zorunlu (400 `proposal_rejection_reason_required`; A-2). Temsilci kendi
  önerisine karar veremez (403 `proposal_self_decision`; `WorkflowApprovalFlow.DecideAsync`). `pending` olmayan öneri 409
  `proposal_not_pending`.
- **Genel akışın "kendi kaydı" denetimi** `CreatedBy`, `UpdatedBy` ve turu gönderene bakar (`WorkflowApprovalCore.cs:79-82`).
  Bu yüzden öneride `UpdatedBy` **her zaman temsilcidir**; onaylayanın niyeti, uzlaştırma, yönetici işlemi ve uygulama bu
  alanı yazmaz. Kim ne yaptı bilgisi `DecisionIntents`, `Decision`, `AdminActions` ve denetim kaydındadır. Yoksa niyetini
  yazan onaylayan kendi kararını veremezdi.
- **Aday, öneride saklanan listedir.** Karar ucu ve sonuç yolu karar vereni `Approval.ApproverUserIds` ile karşılaştırır.
  Listede olmayan 403 `proposal_not_approver`. MOD-0023 görevi başkasına devredilebilir
  (`WorkflowTaskTransitionSupport.cs:381-501`); devralan listede değilse kararı geçmez, listede olup görevi devretmiş kişiyi
  de MOD-0023 reddeder (403 `proposal_not_approver`). Öneri `pending` kalır; çıkış yolu CRM yöneticisidir (§3.4.4).
- **Panel yolu (CRM ekranı ya da mobil karar ucu):** tek istekte kuru denetim (doğrulama, referans, mükerrer, hedef
  karşılaştırması; onaylayanın token'ıyla) → `DecisionIntents`'e kayıt → MOD-0023 kararı → uygulama.
- **Onayda MOD-0023'e yorum gönderilmez.** Temsilci turu başlattığı için geçmişini okur (§3.4.3). `approve` çağrısı yalnız sabit
  neden kodunu taşır; onaylayanın yazdığı metin, mükerrer gerekçesi ve bağlanan hekim yalnız CRM'de kalır. Ret nedeni bugünkü
  gibi gider.
- **Niyet, tur ve karar veren başınadır** ve kararın tamamını taşır: karar, ret nedeni, mükerrer gerekçesi, bağlanacak hekim
  (§3.5.7). Herkes yalnız kendi satırını yazar; birinin yazması ya da silmesi ötekinin satırına dokunmaz (alan bazında
  koşullu yazım). Her niyet yazımı ve silmesi `Version`'ı bir artırır; artırmasaydı aynı anda bütün kaydı yazan başka bir işlem
  niyeti sessizce ezerdi. Sonuç bilinmiyorsa (zaman aşımı, 5xx) satır kalır ve istek 503 döner.
- **"Açık görev yok" kesin ret değildir.** İlk çağrı işlenip cevabı kaybolduysa yineleme bu cevabı alır
  (`WorkflowApprovalFlow.DecideAsync`). Bu cevapta ve görev bulunamadığında önce turun sonucu okunur: karar çağıranınsa ve
  niyetle aynıysa uygulanır, 200 döner; tur başka kararla kapandıysa niyet silinir, 409 `proposal_not_pending`; sonuç
  okunamazsa niyet kalır, 503. Niyet yalnız 403 ya da 400 türü kesin rette ve bu kesinleşen durumda silinir.
- **Tur açık, ama çağıranın görevi yok.** Devir ve yükseltme atama kaydını yalnız yeni kişilerle değiştirir
  (`WorkflowTaskTransitionSupport.DelegateAsync`, `RunWorkflowEscalationsHandler`). Saklanan listede olup turda hiç işlem
  yapmamış öteki aday artık okuma kapısından geçemez; görev listesi ve `by-objects` ona boş gelir. Okuma **başarılı ve boşsa**
  bu kişi o turda karar vermemiştir, çünkü verseydi geçiş kaydı onu kapıdan geçirirdi: niyeti silinir, 403
  `proposal_not_approver` döner, öneri `pending` kalır. Okuma başarısızsa niyet kalır, 503.
- **Work Center kartından karar verilmez** (§3.4.1). Panel dışında açık kalan iki yol vardır: MOD-0023 karar ucu ve Web'deki
  genel görev ekranı (`WorkflowController.cs:94-100`, `Platform/Workflow/tasks.js:376-377`). Bu yollardan gelen sonuç:

| Sonuç | Öneri |
|---|---|
| Onay, eşleşen niyet var (aynı tur, aynı karar veren, `approve`) | uygulanır (yarıda kalan panel kararı) |
| Onay, niyet yok (OD-11) | `apply_failed` / `proposal_decided_outside_panel`; ana kayda yazılmaz |
| Onay, karar veren kesin biliniyor ve `ApproverUserIds` dışında | `apply_failed` / `proposal_decided_by_non_approver`; ana kayda yazılmaz |
| Onay, karar veren okunamadı (görev okuması ayrıdır ve düşebilir, `WorkflowApprovalReconciler.ReconcileAsync`) | öneri değişmez, sonraki okuma yeniden dener (`WorkflowApprovalOutcomeApplier.ApplyAsync`, `approver_unknown` kuralı) |
| Ret, karar veren kim olursa olsun | `rejected` (ana kayda yazım yok); eşleşen `reject` niyeti varsa neden ondan alınır |

- **Panel reddi ve olay sırası.** Olay panel isteğinden önce işlenebilir; neden niyet satırında durduğu için öneri ve bildirim
  nedeni yine taşır.
- **Panel dışı ret nedeni** (eşleşen niyet yok). Tamamlanma olayı yorum taşımaz (`WorkflowInstanceCompletedV1.cs`) ve
  geçmiş ancak bir kullanıcı token'ıyla okunur (`WorkflowApprovalFlow.FillReturnCommentsAsync`). Öneri `ReasonPending = true` ile `rejected` olur; bildirim hemen
  gider ve nedenin öneri ayrıntısında olduğunu söyler. İlk yetkili okuma nedeni MOD-0023 geçmişinden tamamlar; yorum boşsa
  "Neden yazılmadı" gösterilir.

#### 3.5.2 Tek uygulama noktası ve çift yazmaya karşı kapı

`AccountContactProposalApplier.ApplyAsync(...)` panel, olay ve uzlaştırma için tek yoldur. Sıra:

1. **Kapı:** `pending → applying` geçişi önerinin `Version`'ına koşullu tek yazımdır; aynı yazımda `ApplyStartedAt`, karar ve
   yaratma türlerinde önceden üretilen `PlannedTargetId` (ve bağ için `PlannedLinkId`) saklanır; silinmiş hazır hekimin
   `ResumeContactId`'si boşaltılır (§3.5.6). Kapıyı kaybeden hiçbir komut
   çağırmaz (emsal: durum önce kaydedilir, `PreOrderApprovalService.cs:219`). Kapıyı aynı turda **aynı kişinin aynı kararı**
   kazandıysa (olay öne geçti) panel 200 ve güncel öneriyi döner; başkasının kararıysa 409 `proposal_not_pending`.
   **Kayıp her zaman karar demek değildir:** başka bir onaylayanın niyet yazımı da `Version`'ı artırır. Kapıyı kaybeden öneriyi
   yeniden okur; öneri hâlâ aynı turda `pending` ise kapıyı güncel `Version` ile yeniden dener, toplam en çok üç kez. Üçü de
   kaybedilirse panel 503 `proposal_workflow_unavailable` döner ve niyet kalır; olay yolu günlüğe yazar, öneri `pending` kalır
   ve sonucu sonraki okumadaki uzlaştırma işler. Kapatma, yönlendirme ve geri çekme yazımları da aynı kuralla yeniden dener.
2. **Komut:** §3.1 tablosundaki komut MediatR ile, uygulayıcı bağlamında (§3.5.3) çağrılır. Yaratma handler'ları yeni kaydın
   kimliğini bağlamdaki `PlannedTargetId`'den alır, bağlam yoksa bugünkü gibi üretir. `_id` tekil olduğu için ikinci yaratma
   veritabanında reddedilir.
3. **Sonuç:** başarı → `applied`; **kesin** hata → `apply_failed` + kod (§3.5.5); **geçici** hata (503, zaman aşımı,
   veritabanına erişilemiyor) → `applying` kalır, son durum yazılmaz. Son durum yazımı da `Version` koşulludur.
4. **Yaratmada hata önce kayda sorulur.** Yaratma ya da bağ komutu **hangi hatayı** dönerse dönsün (`_id` tekilliği, etkin
   kopya 409'u, istisna) son durum yazılmadan `PlannedTargetId` / `PlannedLinkId` okunur; kayıt varsa sonuç başarıdır.
   Yavaş kalan ilk çalışan ile devralan yarışınca kaybeden böylece `apply_failed` yazmaz.
5. **Değerler gönderimde komutla aynı biçime getirilir** (kırpma, e-postayı küçük harfe çevirme, `UpdateContactHandler.cs:61-81`)
   ve öyle saklanır; her eşitlik karşılaştırmasında hedefin bugünkü değeri de aynı işlevden geçer. Yazılmış değişiklik bu
   yüzden "hedef değişti" görünmez.

**Kurtarma.** `ApplyStartedAt` 2 dakikadan eskiyse olay, uzlaştırma ya da öneriyi okuyan ilk istek kapıyı `Version` koşuluyla
devralır:

| Tür | Devralınca |
|---|---|
| Yaratma | `PlannedTargetId` ile kayıt varsa `applied`; yoksa aynı kimlikle komut yeniden |
| Değişiklik | bugünkü değerler önerilen değerlere eşitse `applied`; önceki değerlere eşitse komut yeniden; ikisi de değilse `apply_failed` / `proposal_target_changed` |
| Hekim + bağ | önce hekim, sonra bağ aynı kuralla; hekim oluşmuşsa kurum silinmiş olsa da bağ adımından sürer (§3.5.9) |
| Yalnız bağ: var olan hekime bağ (`link-existing`, §3.5.7) ve `ResumeContactId`'si kapı yazımından sonra hâlâ dolu yeniden gönderim (§3.5.6) | `PlannedLinkId` ile bağ varsa `applied`; yoksa yalnız bağ komutu aynı kimlikle yeniden; hekim yaratılmaz |

Tamamlanma olayının tekil kaydı uygulamadan önce yazılır (`ClaimWorkflowOutcomeConsumer.cs:97-103`), yani yarıda kalan olay
yeniden gelmez; kurtarma okumadaki uzlaştırmaya ve aşağıdaki işe dayanır.

**Kurtarma işi (kimse okumazsa).** `ProposalRecoveryHostedService` 5 dakikada bir koşar (emsal
`PreOrderTransmissionHostedService.cs:58-94`), token istemez, öneri başına ayrı kapsamda `RecoverAccountContactProposalCommand`
gönderir (kiracı kuralı aşağıda):

| Durum | İş ne yapar |
|---|---|
| `applying`, `ApplyStartedAt` 2 dakikadan eski | kapıyı devralır, yukarıdaki tabloyla tamamlar |
| `submitting`, 24 saatten eski | `closed` / `proposal_start_unknown`; `PendingKey` boşalır, temsilciye `closed` bildirimi gider; tur aslında açıldıysa görevi §3.4.4 artık görev yoluyla kapanır |

`pending` önerinin turunu iş okuyamaz (MOD-0023 okuması kullanıcı token'ı ister); orada olay, okuma ve CRM yöneticisi kalır.

**Üç arka plan işinin kiracı kuralı** (kurtarma, anahtar onarımı, silme). Listeleme adımı kiracılar arası koşar ve yalnız
`(TenantId, Id)` döndürür; başka alan okumaz. Yazan adım her kiracı için ayrı DI kapsamında, `TenantContext` o kiracıya
sabitlenmiş olarak koşar ve kendi sorgularını `TenantId` ile sınırlar (emsal `PreOrderTransmissionHostedService.cs:58-94`). Bir
parti tek kiracıya aittir. Kiracı sabitlenmezse merkezi denetim kaydı hiç yazılmaz, yanlış sabitlenirse kayıt yanlış kiracıya
gider (`CentralAuditRecorder.Begin`). Bir kiracıdaki hata ötekini durdurmaz.

#### 3.5.3 Uygulayıcı bağlamı (F-1, F-2)

Uygulayıcı komutu kendi DI kapsamında, `ProposalApplyContext` ile çalıştırır. Bağlamı yalnız uygulayıcı kurar; HTTP gövdesi,
başlık ya da sorgudan kurulamaz: `Api` ve `Infrastructure` yalnız okuma arayüzünü (`IProposalApplyScope`) görür, kuran tür
`Application` içinde `internal`'dır. Etkisi üç yerdedir:

- **Kiracı:** önerinin `TenantId`'si (`PreOrderTransmissionHostedService.cs:82-84` kalıbı).
- **Satır görünürlüğü (MOD-0149-FU02):** `UpdateAccountHandler`, `UpdateContactHandler` ve bağ handler'ları hedefi
  `IAccountVisibility` ile arar; onaylayan o kaydı görmüyorsa 404, kapsam okunamazsa 503 döner. Bağlam içinde
  `IAccountVisibility` sarmalayıcısı kiracının tümünü görünür verir. Görünürlük **gönderimde temsilciyle** denetlenmiştir.
  Bağlam yoksa FU02 kuralı aynen çalışır.
- **Referans doğrulaması:** bağlam içinde sarmalayıcı BRD'ye gitmeden "geçerli" döner; değerler karar anındaki kuru
  denetimde onaylayanın token'ıyla doğrulanmıştır (token olmayan olay yolunda BRD çağrısı yapılamaz,
  `GatewayReferenceDataValidator.cs:475-481`). `IReferenceMetadataReader` ve `IReferenceDataCatalogReader` aynı kayda tür
  dönüşümüyle bağlıdır (`Infrastructure/DependencyInjection.cs:274-279`); sarmalayıcı bu iki bağı bozmaz (AC-81).
  **Kabul edilen risk:** kuru denetim ile uygulama arasında (yarıda kalan kararda dakikalar) yayımdan kalkan bir değer yine
  yazılabilir; sonuç ofisin sonradan düzelteceği bir etikettir.

**Denetim aktörü.** Panel yolunda aktör karar verendir (kendi isteği). Olay ve uzlaştırma yolunda aktör `System`'dir; karar
veren önerinin `Decision` alanında durur. Denetim aktörü komut gövdesinden **önce** okunur (`CentralAuditRecorder.Begin`);
bu yüzden yalnız hedef komut değil, sonuç komutunun kendisi de (`ApplyAccountContactProposalOutcomeCommand`,
`RecoverAccountContactProposalCommand`) sistem bağlamı kurulmuş ayrı kapsamda gönderilir. `CrmCentralAuditScope` bağlam
"sistem" ise HTTP kullanıcısına bakmaz: uzlaştırmayı tetikleyen okuyucu ne hedefin ne önerinin kaydında aktör olur.

#### 3.5.4 Değişiklikte üzerine yazma koruması (F-4, F-13)

- Önerilen her alanın saklanan önceki değeri, **sürümden bağımsız olarak her uygulamada** hedefin bugünkü değeriyle
  karşılaştırılır; biri bile farklıysa `apply_failed` / `proposal_target_changed`. Önerilmeyen alandaki değişiklik uygulamayı
  engellemez.
- `TargetVersion` yalnız kurumda vardır: `UpdateAccountCommand` güncel sürümle (`expectedVersion`) çağrılır, araya giren
  yazım 409 verirse karşılaştırma bir kez yinelenir. Hekim ve bağda sürüm artmaz ve komutlarında sürüm alanı yoktur
  (`ContactRepository.cs:140-144`, `AccountContactLinkRepository.cs:112-116`). **Kalan risk:** hekim ve bağda karşılaştırma
  ile yazım arasındaki milisaniyelik aralık korunmaz; bugün ofis yazımlarında da böyledir. Sürüm eklemek takip işidir (§20).
- Güncelleme komutları bütün kaydı değiştirir; gönderilmeyen alan silinir (`UpdateContactHandler.cs:61-81`,
  `AccountContactCommandHandlers.cs:294`). Uygulayıcı komutu **güncel kayıt + önerilen alanlar** olarak kurar: fotoğraf,
  görünen ad, `Status`, `ReportsToContactId` ve öteki alanlar güncel kayıttan gelir. Görünen ad yalnız ad ya da soyad
  önerildiyse yeniden türetilir.

#### 3.5.5 Hata kodları

Kişi ve bağ komutları makine kodu üretmez (`CreateContactHandler.cs:39`, `AccountContactCommandHandlers.cs:127-192`) ve genel
akışın zarfı kod–mesaj sırasındadır (`WorkflowApprovalCore.cs:74`). Öneri katmanı her hatayı FU01 biçimine
(`errors: [mesaj, kod]`) kapalı bir tabloyla çevirir; yabancı kod dışarı sızmaz:

| Kaynak | Öneri kodu |
|---|---|
| Kurum komutunun kendi kodu (yalnız kurumda) | aynen |
| Kişi / bağ komutu 400 ya da kodsuz doğrulama | `proposal_target_validation_failed` (mesaj hedef komutunki) |
| Kişi / bağ komutu 404 | `proposal_target_not_found` |
| Kişi / bağ komutu 409 | `proposal_target_conflict` |
| Genel akış "yetkiniz yok" / "açık tur yok" / "ulaşılamıyor" | `proposal_not_approver` / `proposal_not_pending` / `proposal_workflow_unavailable` |
| Tabloda olmayan | `proposal_apply_error` (ayrıntı günlükte, değersiz) |

Bu kodlar gönderimde temsilciye, kararda onaylayana döner. `contact.create` onaylandıktan **sonra** çıkan uygulama hatasında
temsilci bu ayrımı görmez (§3.5.8).

#### 3.5.6 Hekim oluştu, bağ kurulamadı

Kuru denetim bağı da dener; yine de bağ yazılamazsa öneri `apply_failed` / `proposal_link_failed` olur ve `AppliedTargetId`
oluşan hekimi gösterir. İkisi de saklanan değerdir; temsilci §3.5.8'deki genel görünümü alır.

- Temsilci yeniden gönderince (`PreviousProposalId`) tür **`contact.create` kalır**. Sunucu zincirde oluşmuş hekimin kimliğini yeni
  önerinin `ResumeContactId` alanına yazar (kaynağı aşağıda); uygulayıcı bu alan doluysa hekim yaratmaz, yalnız bağı kurar. Alanı temsilci göndermez
  ve görmez. Önceki öneri temsilcinin kendisinin olmalıdır, değilse 404. Kurum burada da zorunludur (§3.1).
- Onaylayan "hekim önceki öneriden oluştu, yalnız bağ kurulacak" bilgisini ve gönderilen değerlerin o hekimden farkını görür.
  Hekimin alanları değişmez; temsilci farkı bağ kurulunca `contact.update` ile önerir (sahip kararı, 2026-12-26).
- **`ResumeContactId`'nin kaynağı deneme zinciridir**, temsilcinin gösterdiği tek öneri değil. Zincirin önerileri en yeniden eskiye
  okunur; her birinin değeri, saklanan kodu `proposal_link_failed` ise `AppliedTargetId`'si, değilse (ret, geri çekme, kapanma,
  `proposal_existing_link_failed` dahil başka hata) kendi `ResumeContactId`'sidir. İlk dolu değer alınır; hiçbiri dolu değilse alan boş
  kalır. Böylece P0 reddedilip P1'de hekim oluştuysa, temsilci yine P0'dan gönderse de aynı hekim kullanılır. Bütün yeniden
  gönderimler bu tek kuralı kullanır; temsilcinin yanıtı değişmez (§3.5.8). Değer gönderimin başındaki okumadan değil, öneri
  yazıldıktan sonraki ikinci okumadan saklanır (§3.2).
- O hekim bu arada silindiyse `ResumeContactId` boş kalır ve öneri olağan `contact.create` olarak işler. Kuru denetim bunu karar
  anında yeniden okur ve onaylayana "yeni hekim yaratılacak" der. **Öneri beklerken silindiyse** kapı yazımı (§3.5.2 adım 1)
  `ResumeContactId`'yi aynı yazımda boşaltır ve `PlannedTargetId` üretir; uygulayıcı, olay yolu ve kurtarma yalnız saklanan bu değere
  bakar, yani hepsi "yaratma" yolundan sürer.
- Onaylayan `linkToContactId` seçerse o hekim bağlanır, `ResumeContactId` kullanılmaz.
- Bağ yine yazılamazsa sonuç aynıdır ve `AppliedTargetId` yine o hekimdir.

#### 3.5.7 Yeni hekim önerisini var olan hekime bağ olarak onaylama (OD-18)

Hekim zaten kayıtlıysa ama temsilci onu görmüyorsa (bağsız ya da başka bölgede, `AccountVisibility.cs:334-342`) temsilci bağ
öneremez. Onaylayan bu durumda `contact.create` önerisini `linkToContactId` ile onaylar.

- Yalnız `contact.create` için ve yalnız sunucunun o anda yeniden bulduğu hekim eşleşmelerinden biriyle (değilse 400
  `proposal_link_target_invalid`). Kurum öneride her zaman vardır (OD-22), bu yüzden kararda ayrıca aranmaz.
- Uygulayıcı yalnız `LinkContactToAccountCommand` çağırır: yeni hekim yaratılmaz, var olan hekimin hiçbir alanı değişmez.
  Bağ kurulunca `AppliedTargetId` var olan hekimdir; `Decision.appliedAs = link-existing`. Bu seçim o hekim eşleşmesi için mükerrer
  gerekçesinin yerine geçer.
- **Ülke farkı nedeni.** Bağ komutu ülkeyi bağlanan hekimin kendi kaydından okur ve kurumunkinden farklıysa neden ister
  (`LinkContactToAccountHandler`, `CrossCountryPolicy.Evaluate`). Temsilcinin nedeni önerdiği ülkeye göredir ve boş olabilir. Bu
  yüzden karar gövdesinde isteğe bağlı `crossCountryReason` vardır: bağ kuran her kararda (bu bölüm, §3.5.6, beklerken ülkesi
  değişen kayıt) kullanılır, boşsa temsilcinin nedeni geçerlidir. İkisi de boş ve ülkeler farklıysa onaylayan 400
  `proposal_cross_country_reason_required` alır, öneri `pending` kalır.
- **Karar öncesinde sızıntı yok (OD-15 korunur):** temsilcinin gördüğü hiçbir yanıt hekimin kayıtlı olduğunu söylemez.
  Bağ kurulunca temsilci hekimi FU02 kuralıyla görür; bağ kurulmadıkça hiçbir şey öğrenmez.
- **Bağ yazılamazsa** (kesin hata) öneri `apply_failed` / `proposal_existing_link_failed` olur. §3.5.6'nın kodu
  (`proposal_link_failed`) kullanılmaz, çünkü burada öneriden doğan bir hekim yoktur. `AppliedTargetId` boş kalır; bu yüzden
  bu öneri yeni bir `ResumeContactId` doğurmaz. Yeniden gönderim §3.5.6 kuralını izler: zincirde oluşmuş hekim varsa
  korunur ve yalnız bağ kurulur, yoksa öneri olağan `contact.create` olarak işler. Bu kodu yalnız onaylayan ve
  `read-all` okuyucu görür (öneren hariç, §3.9.1).

#### 3.5.8 Uygulanamayan yeni hekim önerisi temsilciye hep aynı görünür

**Sahip kararı (2026-12-26):** öneri kayıtlı bir hekime denk gelip bağ kurulamadıysa temsilci "bu hekim zaten kayıtlı" bilgisini
öğrenmez. Yalnız o durumun kodunu gizlemek yetmez: kod ya da kimlik bir tek orada farklı olsaydı temsilci farktan anlardı. Bu
yüzden `apply_failed` olan her `contact.create` önerisi, **neden ne olursa olsun**, temsilciye aynı biçimde döner; bu genişliği de sahip
kabul etti (2026-12-26). Nedenler: hekim yaratılamadı; hekim oluştu, bağ kurulamadı; var olan hekime bağ kurulamadı; panel dışından
onay; aday olmayanın onayı. Temsilcinin görebildiği yerler ve kapanışı:

| Temsilcinin baktığı yer | Kural olmasaydı fark | Kapanış |
|---|---|---|
| Hata kodu (ayrıntı, liste) | nedene göre ayrı kod | hep `proposal_apply_error`, mesajsız |
| `applyfailed` bildirimi | neden kodu | temsilciye genel kod, karar verene gerçek kod; iki ayrı gönderim |
| Bildirimdeki ve listedeki hekim adı | kayıtlı hekimin adı farklı yazılmış olabilir | hep öneride yazılan ad |
| `appliedTargetId` | oluşan hekimde dolu, kayıtlı hekimde boş | yalnız `applied` öneride ve kayıt o anda temsilciye görünürse döner |
| `linkToContactId`, `appliedAs`, `duplicateOverrideReason`, onaylayanın `crossCountryReason`'ı, `resumeContactId`, `Planned*`, `decisions[].comment`, `decisionIntents`, `adminActions`, `reviewRounds` | yalnız bir yolda dolu ya da serbest metin | temsilci yanıt tipinde yoktur (izin listesi, §3.9) |
| `decision.reason` | onaylayan onayda metin yazmış olabilir | temsilciye yalnız rette döner |
| MOD-0023 geçmişi (temsilci başlatan olarak okur) | onay yorumu | onayda yorum gönderilmez (§3.5.1) |
| Yeniden gönderimin türü | `account-contact.create` / `contact.create` | hep `contact.create` (§3.5.6) |
| Yeniden gönderimin hatası | hazır hekimin bağ engeli yalnız bir yolda çıkar | gönderim yalnız olağan `contact.create` denetimini yapar; `ResumeContactId`'ye özgü engel karar anında onaylayana görünür |
| Aynı öneriden ikinci açık yeniden gönderim | bir yolda 409, ötekinde kabul | hepsinde 409 `proposal_pending_exists` (`PendingKey` zincirin kökü; zincirin başka halkasını göstermek sonucu değiştirmez) |
| Benzer kayıt uyarısı (gönderim ve `duplicate-check`) | temsilcinin önerisinden doğan bağsız hekim uyarıyı sonradan başlatır | bu hekim o temsilcinin uyarısında sayılmaz; onaylayan görür. Ayrıntı ve liste gönderimde saklanan uyarıyı verir (§4.1) |

- Panel dışı ve aday dışı onayın kodları da yeni hekimde genel koda çevrilir. O yollarda sızıntı yoktu; istisna, sahibin sözü "neden
  ne olursa olsun" dediği için kaldırıldı.
- Öteki beş türde temsilci gerçek kodu görür (panel dışı ve aday dışı onay dahil); onlarda var olan hekime bağlama yolu yoktur.
- Kapanmayan iki iz: işlem süresi (iki komut yerine bir komut; ayırt edilebilirliği ölçülmedi) ve gönderimdeki genel "benzer kayıt
  olabilir" uyarısı. Uyarı OD-15 ile zaten kabul edilmiştir ve karardan önce, sonuçtan bağımsız döner.

#### 3.5.9 Öneri beklerken ya da uygulanırken kayıt değişirse

Uygulayıcı kapıyı kazandıktan sonra, **hekimi yaratmadan önce** kurumu yeniden okur; silinmiş kurum için bağsız hekim açılmaz.
Aşağıdaki tablo kapalıdır; `—` o adımın o kayda bakmadığını söyler.

| Adım | Kurum silindi | Kurum temsilcinin bölgesinden çıktı | Bağlanacak hekim silindi | Hekim aynı kuruma aynı rolle bağlandı | Ülke farkı doğdu |
|---|---|---|---|---|---|
| Karar anı kuru denetimi (onaylayana döner, öneri `pending` kalır) | 404 `proposal_target_not_found`; onaylayan reddeder (AC-95) | engel değil; görünürlük gönderimde ölçüldü (§3.5.3) | seçilen hekimse 400 `proposal_link_target_invalid` (AC-78); hazır hekimse yeni hekim yaratılacağı söylenir (AC-97) | 409 `proposal_target_conflict` (AC-95) | 400 `proposal_cross_country_reason_required`; onaylayan neden yazar (AC-98, AC-99) |
| Kapıdan sonra kurumu okuma | `apply_failed` / `proposal_target_not_found`; hekim yaratılmaz (AC-95) | engel değil (AC-96) | — | — | — |
| Hekim yaratma | — | — | — | — | — |
| Bağ kurma | bağ düşer: §3.5.6 ya da §3.5.7 kodu | bağ kurulur, öneri `applied` (AC-96) | bağ düşer: §3.5.6 ya da §3.5.7 kodu (AC-20, AC-85) | bağ düşer, aynı kodlar; ikinci bağ oluşmaz | bağ düşer, aynı kodlar; yeniden gönderimde onaylayan neden yazar (AC-98) |
| Kurtarma (yarıda kalan) | önce `Planned*` okunur: bağ varsa `applied`; yalnız hekim varsa "Bağ kurma" satırından, hiçbiri yoksa ikinci satırdan devam (AC-95) | aynı | aynı | aynı | aynı |

- **Hekim oluştuysa kurum satırına dönülmez.** Hekim yazıldıktan sonra kurum silindiyse, araya geçici hata ya da süreç düşmesi girse
  de sonuç `apply_failed` / `proposal_link_failed`, `AppliedTargetId` o hekimdir (§3.5.6). `proposal_target_not_found` yalnız hekim hiç
  oluşmadıysa yazılır; yoksa yeniden gönderim ikinci hekimi açardı.
- **Bölgeden çıkan kurum:** bağ yine kurulur, çünkü öneri onaylandı ve ana kayıt doğrudur. Temsilci hekimi göremez ve yanıtında
  `appliedTargetId` dönmez; bunu yaratılan ve bağlanan hekimde aynı biçimde görür. Bölge atamasını düzeltmek ofis işidir.
- **Öteki beş tür:** hedef (kurum, hekim ya da bağ) silindiyse karar anında 404, uygulamada `apply_failed` / `proposal_target_not_found`;
  bölge değişikliği engel değildir; aynı bağ bu arada kurulduysa `proposal_target_conflict`; ülke farkı yukarıdaki gibidir.

### 3.6 Mükerrer denetimi (A-3)

Kodda benzerlik denetimi **yok**; yalnız tam anahtar kuralları var: hesap kodu ve dış referans (`CreateAccountHandler.cs:72-84`),
kişi dış referansı (`CreateContactHandler.cs:62-64`), bağda (kurum, kişi, rol) tekilliği ve birincil kuralı
(`AccountContactCommandHandlers.cs:177-186`). Hesapta vergi numarası alanı yok (`Account.cs:8-42`). Bu yüzden kural
önerilir (**OD-8**, varsayılan aşağıdaki):

| Hedef | Eşleşme anahtarı (normalleştirilmiş) | Güçlü işaret |
|---|---|---|
| Kurum | `AccountName` + `CityRef` (+ `AccountType`) | aynı dış referans; 50 m içinde aynı türde kurum (konum varsa) |
| Hekim | `FirstName` + `LastName` + `Specialty`; ayrıca aynı **şehir anahtarı** ya da önerideki kurumda etkin bağ | aynı telefon ya da e-posta |
| Bağ | aynı (kurum, hekim, rol) etkin bağ | aynı kurum + rol için ikinci birincil |

- Hekim araması önerideki kurumla sınırlanmaz; aynı şehirde de aranır (sahip kararı, 2026-12-26). Kurum artık her yeni hekim önerisinde bulunduğu için (OD-22) yalnız o kuruma bakmak,
  §3.5.7'nin konusu olan bağsız ya da başka kurumdaki hekimi hiç buldurmazdı.
- **Hekimin şehir anahtarı** kendi `CityRef`'idir; boşsa etkin bağlı kurumlarının şehirleridir (birden çok olabilir). Öneride şehir
  boşsa seçilen kurumun şehri kullanılır; bekleyen öneriler de aynı kuralla karşılaştırılır. Nedeni: toplu yükleme hekimin
  şehrini hiç yazmaz, eşlenemeyen uzmanlığı boş bırakır (`scripts/data-load/load_tr_contacts.py`). Yerel demo kiracıda 128.966 hekimin **hepsinde** `CityRef` boştur, 11.509'unda uzmanlık
  da boştur; hepsinin şehri bağlı kurumundan bulunur (ölçüm 2026-12-26, salt okuma; canlı kiracı ölçülmedi).
- **Zayıf eşleşme.** Ad eşleşip şehir ya da uzmanlık iki taraftan birinde **bilinmiyorsa** kayıt onaylayana "zayıf eşleşme"
  işaretiyle gösterilir. `linkToContactId` ile seçilebilir ve öteki eşleşmeler gibi onayda gerekçe ister. Temsilciye uyarı
  üretmez.
- **Farklı şehir ya da uzmanlık.** İkisi de biliniyor ve biri farklıysa kayıt **ad ve şehir yolundan** eşleşmez. Bu sınır yalnız o yol
  içindir. Öteki yollar ayrıca eşleşir: önerideki kurumda etkin bağ (ad ve uzmanlık aynı, şehre bakılmaz) ve aynı telefon ya da
  e-posta (ada, şehre ve uzmanlığa bakılmaz).
- **Maliyet ve üst sınır.** Ad, `(TenantId, TargetType, NameKey)` indeksiyle bulunur; şehir sorgu anında hesaplanır: aday hekimlerin
  kendi kayıtları (`_id`), bağları (`ix_account_contact_links_tenant_contact`), sonra kurumlar (`_id`). Kurum aramasında aday kurumların
  kendi kayıtları okunur (`_id`). Şehir anahtar satırına yazılmaz ve şemada alanı yoktur; yazılsaydı her bağ ve kurum değişikliği
  satırı bayatlatırdı. Aynı demo kiracıda en kalabalık ad anahtarı 72 hekim (sonraki 40), hekim başına p99 15.
  Üç okuma 2.000 örnekte p95 6-9 ms, en yavaş tek örnek 324 ms (iki koşu; ad adımı `DisplayName` indeksiyle temsil edildi,
  `crm_duplicate_keys` henüz yok). Ad adımı hekim kaydını da getirdiği için hekimi `_id` ile okuma ayrıca ölçülmedi; bütün zinciri AC-58
  ölçer. 5.000 örneğin 154'ünde zayıf eşleşme vardı, en çok 6 kayıt.
  Bir anahtarda en çok **200** aday okunur (ad, telefon ve e-posta ayrı ayrı); yalnız kurum adında sınır **500**'dür. Sınır aşılırsa denetim **eksik** sayılır: onaylayan
  `duplicateCheckIncomplete: true` görür ve gerekçe yazar. Demo hekimlerde telefon olmadığı için telefon anahtarı ölçülemedi.
  Kurum sınırının nedeni: demo kurumların kaynak dosyasında (43.374 kurum) en kalabalık iki ad 269 ve 225 kurumdur, aynı ad ve aynı
  şehirde en çok 35 (ölçüm 2026-12-28); 200 sınırında bu iki adda denetim hep eksik çıkardı.
- Normalleştirme: büyük-küçük harf ve Türkçe harf katlama (ASCII), boşluk sıkıştırma, unvan atma (`Dr.`, `Uzm.`, `Prof.`,
  `Doç.`); telefon yalnız rakam, ülke koduyla. Şehir `CityRefMatcher` ile eşlenir (`CityRef` iki sözlükle durur,
  `AccountRepository.cs:30-40`); kısa kod olan taraf girdi olur, ikisi de kısa kodsa katlanmış değerler karşılaştırılır. Silinmiş kayıt sayılmaz.
- **Arama anahtarları.** Kurum ve kişi koleksiyonlarında bu aramaya uygun indeks yoktur (CRM Persistence
  `DependencyInjection.cs`, `TryEnsureIndexes`). Yeni türetilmiş koleksiyon `crm_duplicate_keys`: `{ TenantId, TargetType, TargetId,
  NameKey, SpecialtyOrType, PhoneKey, EmailKey, Location, SourceUpdatedAt }`; indeksler `(TenantId, TargetType,
  NameKey)`, `(TenantId, TargetType, PhoneKey)`, `(TenantId, TargetType, EmailKey)`, tekil `(TenantId, TargetType, TargetId)`
  ve konum için `2dsphere`. Satırı kurum ve kişi depoları her ekleme, güncelleme ve silmede yazar (içe aktarma dahil);
  yazılamazsa asıl kayıt bozulmaz, kiracının "hazır" işareti düşer.
- **Onarım işi ve "hazır" işareti.** `DuplicateKeyRepairHostedService` iki tur koşar: 5 dakikada bir son 24 saatte değişen ve
  anahtarı eksik ya da eski kalan kayıtlar; gecede bir kiracının **bütün** kayıtları (doğrudan veritabanına yüklenen kayıt
  depodan geçmez, `AccountRepository.cs:320-321`). İlk dolumu da gece turu yapar; tekrar koşulabilir ve partilidir.
  `crm_duplicate_key_state` kiracı başına son tam turu tutar. Tam tur hiç bitmediyse, 48 saatten eskiyse ya da işaret
  düştüyse ya da yukarıdaki üst sınır aşıldıysa denetim **eksiktir**: onaylayana "denetim eksik" görünür (`duplicateCheckIncomplete: true`) ve eşleşme varmış gibi
  gerekçe istenir. Temsilciye bu bilgi dönmez.
- **Süre ölçütü:** 45.000 kurum + 130.000 hekimlik kiracıda bir denetimin p95'i 500 ms altındadır.
- Aranan yerler: kiracının var olan kayıtları + kiracının `pending` / `applying` önerileri (A-3 "bekleyen başka öneri").
- **Temsilciye ne döner (sahip kararı, 2026-12-24):** yalnız genel uyarı — `duplicateSuspected: true`; sayı, ad, kod, şehir
  ya da kimlik dönmez, kayıt kendi bölgesinde olsa bile. Görmediği bir kaydın **yalnız** telefon ya da e-posta eşleşmesi
  uyarıyı da tetiklemez; bu eşleşme onaylayana gider. Böylece uç, bir telefonun başka bölgede kayıtlı olup olmadığını
  denemek için kullanılamaz. Gönderimdeki uyarı öneride ayrı alanda saklanır (`DuplicateSuspected`, §4.1); ayrıntı ve liste onu
  verir. İki uçta (`POST /`, `POST /duplicate-check`) kullanıcı başına dakikada 30 istek sınırı vardır
  (429 `proposal_rate_limited`). CRM'de hazır istek sınırı yoktur; `Program.cs`'e eklenir.
- **Gönderimde:** temsilci uyarısı varsa (`DuplicateSuspected`; gizli ya da zayıf eşleşme saymaz) ve `duplicateAcknowledged` yoksa 409 `proposal_duplicate_suspected`; temsilci not yazıp
  onaylayarak yeniden gönderir.
- **Onayda:** eşleşme varsa ya da denetim eksikse onaylayan `overrideDuplicates: true` ve gerekçe göndermeden onaylayamaz (409
  `proposal_duplicate_suspected`). Onaylayana bütün eşleşmeler ayrıntısıyla gösterilir (öneri bağlamı; ayrı okuma anahtarı
  gerekmez). Listeyi yalnız açık turun saklanan adayı okur; öneren hiçbir anahtarla okuyamaz (§3.9.1).
- Değişiklik önerisinde aynı hedefe ikinci bekleyen öneri açılmaz (409 `proposal_pending_exists`). Var olan önerinin kimliği
  yalnız öneri çağıranın kendisininse döner.

### 3.7 Bildirim

Platform iç gönderimi, ön sipariş kalıbı (`PreOrderNotifications.cs:15-36`: tiresiz olay kodu, tekil anahtar, CRM manifesti):

| Olay kodu | Ne zaman | Kime | Alanlar |
|---|---|---|---|
| `crm.accountcontactproposal.approved` | `applied` | temsilci | tür, hedef adı, onaylayanın adı |
| `crm.accountcontactproposal.rejected` | `rejected` | temsilci | tür, hedef adı, onaylayanın adı, ret nedeni |
| `crm.accountcontactproposal.applyfailed` | `apply_failed` | temsilci + karar veren (ayrı gönderim) | tür, hedef adı, neden kodu (yeni hekimde temsilciye genel kod, §3.5.8) |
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
| `GET /{id}/duplicates` | `crm.account-contact-proposal.approve` | Açık turun adayına bütün eşleşmeler; önerene her zaman 403 (§3.9.1) | DL-4 |
| `POST /{id}/decision` | `crm.account-contact-proposal.approve` | `approve` / `reject` + neden; isteğe bağlı `linkToContactId` (§3.5.7, DL-4) ve `crossCountryReason`; uygular | DL-2 |
| `POST /{id}/dismiss-task` | `crm.account-contact-proposal.approve` | Kapanmış ya da yönlendirilmiş turun artık görevini kapatır (§3.4.4) | DL-2 |
| `POST /{id}/close` | `crm.account-contact-proposal.manage` | Takılan öneriyi nedenle kapatır (§3.4.4) | DL-2 |
| `GET /{id}/reassign-candidates` | `crm.account-contact-proposal.manage` | Yönlendirilebilecek kişiler | DL-2 |
| `POST /{id}/reassign` | `crm.account-contact-proposal.manage` | Başka onaylayana yönlendirir (§3.4.4) | DL-2 |

Okuma kuralı: temsilci yalnız kendi önerilerini görür; `to-decide` çağıranın aday olduğu açık turlardır
(MOD-0023 "benim görevlerim"). Ayrıntıyı temsilci, şimdiki ya da önceki turun onaylayanı, turunda açık görevi olan kişi ve
`read-all` taşıyan görür; ötekine ve başka kiracıya 404.

**İki görünüm.** Öneren kendi önerisini her zaman `AccountContactProposalRepDto` ile alır; `approve` ya da `read-all` taşıması bunu
değiştirmez. Bu, "temsilci hekimin kayıtlı olduğunu öğrenmez" kararının sonucudur (§3.5.8). Öteki okuyucular tam görünümü alır.
Ayrıntı, liste, gönderim ve geri çekme yanıtları aynı tipi kullanır. Tipin alanları **izin listesidir**; burada sayılmayan alan dönmez:

- `id`, `code`, `kind`, `status`, `applying`, `createdAt`, `closedAt`, `redactedAt`, `previousProposalId`, `clientRequestId`
- `targetName` (öneride yazılan ad; değişiklikte hedefin gönderim anındaki adı), `targetId`, `targetVersion`, `accountId`, `contactId`, `link`, `values`, `changes`, `note` (temsilcinin kendi gönderdikleri)
- `duplicateSuspected` (gönderimde saklanan uyarı, §4.1), `duplicateAcknowledged`
- `approval`: `level`, `positionName`, `approverNames`
- `decision`: `decision`, `byName`, `at`, `reason` (yalnız rette), `reasonPending`
- `applyFailureCode` (yeni hekimde genel kod), `closeReasonCode`, `appliedTargetId` (yalnız `applied` ve kayıt görünürse)

#### 3.9.1 Uç × rol

T: temsilci görünümü. Tam: tam görünüm. "Aday": açık turun saklanan listesindeki kişi. Eşleşme listesi (`DuplicateHits` ve
`/duplicates`) yalnız adaya döner; `read-all` okuyucu da görmez.

| Uç | Öneren | Öneren + `approve` | Öneren + `read-all` | Aday | Aday olmayan `approve` | `read-all` (öneren değil) | Başka kiracı | AC |
|---|---|---|---|---|---|---|---|---|
| `GET /{id}` | T | T | T | Tam + eşleşmeler | 404; önceki turun onaylayanı ya da açık görevi olan: Tam | Tam | 404 | AC-4, AC-5, AC-93 |
| `GET /?scope=mine` | T | T | T | yalnız kendi önerileri | yalnız kendi önerileri | yalnız kendi önerileri | boş | AC-5, AC-93 |
| `GET /?scope=to-decide` | kendi önerisi yok | kendi önerisi yok | kendi önerisi yok | Tam | satır yok | satır yok | boş | AC-93 |
| `GET /?scope=all` | 403 | 403 | hepsi; kendi satırları T | 403 | 403 | Tam | yalnız kendi kiracısı | AC-93 |
| `GET /{id}/duplicates` | 403 | 403 `proposal_self_decision` | 403 | liste | 404; öneriyi okuyabiliyorsa 403 `proposal_not_approver` | 403 | 404 | AC-94 |
| `POST /`, `POST /duplicate-check` | T; genel uyarı | aynı | aynı | `create` yoksa 403 | `create` yoksa 403 | `create` yoksa 403 | yalnız kendi kiracısında arar | AC-25, AC-27, AC-55 |
| `POST /{id}/decision` | 403 | 403 `proposal_self_decision` | 403 | Tam | 403 `proposal_not_approver` | 403 | 404 | AC-4, AC-17 |
| `POST /{id}/withdraw` | T | T | T | 404 | 404 | 404 | 404 | AC-8 |
| `POST /{id}/dismiss-task` | 403 | 409, görevi olamaz | 403 | artık görevi varsa `{ id, status }` | görevi yoksa 409 | 403 | 404 | AC-74 |
| `close`, `reassign`, `reassign-candidates` (`manage` ister) | 403 | 403 | 403; `manage` de varsa `proposal_self_decision` | 403 | 403 | `manage` yoksa 403 | 404 | AC-72 |
| `applyfailed` bildirimi | genel kod (yeni hekimde) | genel kod | genel kod | karar verene gerçek kod | yok | yok | yok | AC-88, AC-91 |
| MOD-0023 örneği ve geçmişi | başlığı ve sabit kodları görür, onay yorumu yoktur | aynı | aynı | görür | 404 (daha önce işlem yaptıysa görür) | 404 | 404 | AC-64, AC-90, AC-91 |

Kodu yazılmayan 403, anahtar eksikliğidir (`permission_denied`).

### 3.10 İzinler

| Anahtar | Kim | Not |
|---|---|---|
| `crm.account-contact-proposal.create` | temsilci (`CrmUser`) | öneri aç, geri çek |
| `crm.account-contact-proposal.read` | temsilci, onaylayan | kendi önerileri / kararı beklenenler |
| `crm.account-contact-proposal.approve` | bölge / ülke yöneticisi, Admin | karar (onay ve ret; ön siparişteki `commercial.pre-orders.approve` emsali) |
| `crm.account-contact-proposal.read-all` | veri sorumlusu, CRM yöneticisi | kiracının bütün önerileri; açık hibe, kendiliğinden verilmez |
| `crm.account-contact-proposal.manage` | CRM yöneticisi | takılan öneriyi kapat / yönlendir; açık hibe, kendiliğinden verilmez (OD-20) |

Kayıt yeri: Auth kataloğu (`DataSeeder.cs:521-523`, `:534`, `:546` satırlarının yanına, modül kodu `crm-account`; XMC-001
Auth sahibi izni — **OD-5**) ve Platform CRM manifesti (`CrmManifestProvider.cs:102-113` yanına yeni sayfa
`ACCOUNT_CONTACT_PROPOSALS`). Temsilcinin öneri açabilmesi için ayrıca MOD-0023 başlatma anahtarı gerekir
(`platform.workflow.instances.start`, temsilci rolünde zaten var — `ROL-VE-TEST-KULLANICISI.md` §1); onaylayanın karar
için üç MOD-0023 anahtarı gerekir: `platform.workflow.tasks.approve`, `platform.workflow.tasks.reject` ve görevini bulabilmesi
için `platform.workflow.instances.view` (`WorkflowDefinitionsController.cs:134-145`; yoksa her karar 503 olur). CRM
yöneticisine `manage` ile birlikte `read` + `read-all`, `platform.workflow.instances.start` + `.view` ve başkasının
koltuğunu okumak için `platform.organization-seats.read` verilir. Geri çekme anahtarı §3.4.2'dedir.

### 3.11 Kişisel verinin ömrü

- Sahip kararı 2026-12-24 (OD-16). Alan değerleri `ClosedAt`'ten **90 gün** sonra silinir ve `RedactedAt` yazılır. Süre
  `UpdatedAt`'e bağlı değildir: ret nedeninin sonradan tamamlanması süreyi uzatmaz. `not_sent` önerinin değerleri hemen silinir.

| Silinir | Kalır |
|---|---|
| `Values`, `Changes[].before/after`, `Link.crossCountryReason`, `Note`, `DuplicateHits`, hedefin adı, `duplicateOverrideReason` ve onaylayanın `crossCountryReason`'ı (karar ve niyet), `DecisionIntents[].reason`, `Decisions[].Comment`, `AdminActions[].reason` | kod, tür, durum, neden kodu, tarihler, hedef kimliği, değişen alanların **adları**, temsilci, karar veren, karar, `Decision.reason` (ret nedeni), yönetici işleminin kim / ne zaman / ne bilgisi |

- Yeni serbest metin alanı bu tabloya yazılmadan eklenmez. Ret nedeni alanına kişisel bilgi yazılmaması karar formunda söylenir.
- Günlük arka plan işi yapar (`RedactExpiredProposalsCommand`; tekrar koşulabilir, partili; her parti tek kiracıya aittir,
  §3.5.2 kiracı kuralı). Süre sabittir, kiracı ayarı
  değildir. Silinmiş öneriden yeniden gönderme yapılamaz (409 `proposal_redacted`).
- Work Center görev başlığı, MOD-0023 geçmişindeki ret nedeni ve gönderilmiş bildirimdeki hekim adı Platform'un kendi
  saklama kuralına tabidir; bu paket onları silmez, ilk ikisini kimin okuyacağını §3.4.3 sınırlar.
- **Kabul edilen risk — e-imza kaydındaki hekim adı (MOD-0022).** Sahip kararı 2026-12-26: şimdilik kabul edilir; kapatmak MOD-0022
  sahibiyle ayrı iştir ve bu paketin hiçbir dilimini bekletmez. Adım e-imza istemez, ama isteğe bağlı imzayı bu paket engellemez.
  Görevi görebilen biri onu imzalar ya da başkasından imza isterse, e-imza servisi kart başlığını kendi kaydında `SubjectDisplay`
  olarak kalıcı saklar (`SignSubjectCommandHandler`, `CreateESignatureRequestCommandHandler`); 90 gün kuralı bu kopyayı silmez.
  - Kapının kapattığı: tekil imza okuması ve konuya göre liste. İkisi de konuyu yeniden çözer, görmeyene 404 döner
    (`GetSignatureQueryHandler`, `ListSignaturesBySubjectQueryHandler`).
  - Açık kalan: imza araması ve dışa aktarma (`esign.signatures.export`; `SearchSignaturesQueryHandler`, `ExportHandlers`) ile imza
    talebini okuyan isteyen ve imzacı (`esign.requests.read`; `GetSignatureRequestQueryHandler`); imzayı geçersiz kılma ucu da
    konuyu yeniden çözmeden kaydı adıyla döndürür (`esign.signatures.invalidate`; `InvalidateESignatureCommandHandler`).
  - Yan etki: örneği görmeyen okuyucuda imza doğrulaması `SubjectUnresolvable` sonucunu verir.
  - Kapatma yolu ("bir `source` görevi e-imza konusu olamaz") MOD-0022 kodunda yeni davranış ister; bu pakette yapılmaz (§20).

## 4. Entity Fields

### 4.1 `AccountContactProposal`

| Alan | Tip | Zorunlu | Kural |
|---|---|---|---|
| `Code` | string | OD-3'e bağlı | OTOMATİK `DCR`, değişmez |
| `Kind` | string | evet | §3.1'deki altı değerden biri |
| `ClientRequestId` | Guid | evet | istemci üretir; aynı temsilci + aynı değer = aynı öneri |
| `TargetId` | Guid? | yalnız `*.update` için evet | değişecek kurumun, hekimin ya da **bağın** kimliği; aynı kiracıda, silinmemiş, temsilciye görünür. Yaratma türlerinde gönderilmez |
| `TargetVersion` | int? | yalnız `account.update` için evet | gönderim anındaki sürüm (§3.5.4) |
| `AccountId` / `ContactId` | Guid? | `account-contact.create` için evet | bağın iki ucu; ikisi de temsilciye görünür |
| `Link` | `{ accountId, roleCode, isPrimary, validFrom?, validTo?, crossCountryReason? }` (boş olabilir) | `contact.create` için evet; öteki türlerde gönderilmez | hekimle birlikte kurulacak bağ; `accountId` kayıtlı ve temsilciye görünür kurum (OD-22) |
| `PendingKey` | string? | sunucu | `submitting` / `pending` / `applying` iken dolu: `*.update` için hedef kimliği, `account-contact.create` için kurum + hekim + rol, `PreviousProposalId` taşıyan `account.create` ve `contact.create` için `ChainRootId` (§3.2, §3.5.8); son durumda boş |
| `Values` | sözlük (alan → değer) | `*.create` için evet | yalnız §4.2 izinli alanlar |
| `Changes` | liste `{ field, before, after }` | `*.update` için evet | yalnız §4.2 izinli alanlar; en az bir alan; `before` sunucu doldurur |
| `Note` | string? | hayır | ≤ 1000 karakter; temsilcinin açıklaması |
| `DuplicateAcknowledged` | bool | hayır | §3.6 |
| `DuplicateSuspected` | bool | sunucu | gönderimde temsilciye gösterilen genel uyarı; §3.6'nın temsilci kuralıyla hesaplanır, bir kez yazılır, sonra değişmez. `DuplicateHits`'ten **türetilmez**: o liste temsilciye gösterilmeyen eşleşmeleri de taşır. Temsilciye dönen `duplicateSuspected` budur |
| `DuplicateHits` | liste | sunucu | gönderim anındaki eşleşmeler (kimlik + tür + zayıf mı); yalnız açık turun adayına döner (§3.9.1) |
| `Status` | string | evet | §3.2 |
| `ProposedBy` | `{ userId, displayName }` | sunucu | token'dan |
| `LegalEntityId` | Guid? | sunucu | temsilcinin koltuğundan |
| `Approval` | `{ level, positionId, positionName, approverUserIds, templateCode, workflowInstanceId }` | sunucu | §3.3; tur başlatılmadan önce yazılır, yineleme bunu kullanır |
| `PreviousApprovals` | liste (aynı biçim) | sunucu | yönlendirilen turlar (§3.4.4) |
| `AdminActions` | liste `{ action, by, at, reason, toUserId? }`, işlem `close` ya da `reassign` | sunucu | §3.4.4 |
| `StartFailureCode` | string? | sunucu | `not_sent` önerinin ilk kesin hatası |
| `ReviewRounds`, `Decisions` | listeler | sunucu | `IWorkflowApprovable` |
| `DecisionIntents` | liste `{ decision, by, at, workflowInstanceId, reason, duplicateOverrideReason, linkToContactId, crossCountryReason }`; tur + karar veren başına tek satır | sunucu | CRM karar ucu MOD-0023'ten önce yazar; ne zaman silineceği §3.5.1 |
| `WithdrawRequestedAt` | tarih? | sunucu | §3.4.2 |
| `ApplyStartedAt`, `PlannedTargetId`, `PlannedLinkId` | | sunucu | uygulama kapısı (§3.5.2) |
| `Decision` | `{ decision, by, at, reason, reasonPending, channel, duplicateOverrideReason, crossCountryReason, appliedAs }` | sunucu | §3.5 |
| `ClosedAt` | tarih? | sunucu | son duruma geçiş anı; bir kez yazılır (§3.11) |
| `AppliedTargetId`, `AppliedTargetVersion` (yalnız kurum), `ApplyFailureCode` | | sunucu | §3.5; var olan hekime bağda `AppliedTargetId` yalnız bağ kurulunca dolar (§3.5.7); temsilciye ne döndüğü §3.5.8 |
| `RedactedAt` | tarih? | sunucu | §3.11 |
| `CreatedBy`, `UpdatedBy` | string | sunucu | `IWorkflowApprovable`; ikisi de her zaman temsilci (§3.5.1) |
| `PreviousProposalId` | Guid? | hayır | yeniden gönderme; kural §3.2 |
| `ChainRootId` | Guid | sunucu | deneme zincirinin ilk önerisi: `PreviousProposalId` yoksa kendi kimliği, varsa önceki önerinin `ChainRootId`'si; bir kez yazılır; temsilciye dönmez |
| `ResumeContactId` | Guid? | sunucu | zincirde oluşmuş bağsız hekim; doluysa yalnız bağ kurulur (§3.5.6); temsilciye dönmez |
| `TenantId`, `IsDeleted`, `DeletedAt`, `CreatedAt`, `UpdatedAt`, `Version` | | sunucu | `EntityBase` |

İndeksler: `(TenantId, ProposedBy.UserId, Status, CreatedAt)`; `(TenantId, Status, Kind)`;
**tekil kısmi** `(TenantId, PendingKey)` (`PendingKey` doluyken; bekleyen öneri tekilliği veritabanında korunur);
**tekil** `(TenantId, ProposedBy.UserId, ClientRequestId)`; `(TenantId, ChainRootId, CreatedAt)`; `(TenantId, Approval.WorkflowInstanceId)`; `(RedactedAt, ClosedAt)` (silme işi); `(Status, ApplyStartedAt)`; `(Status, CreatedAt)` (kurtarma işi). Son üçü kiracı taşımaz, çünkü yalnız arka plan işlerinin listeleme adımı kullanır (§3.5.2).

### 4.2 Önerilebilen alanlar (A-4)

| Hedef | Önerilebilir | Önerilemez (ofis işi) |
|---|---|---|
| Kurum | `AccountName`, `AccountType`, `AccountCategory`, `CountryRef`, `CityRef`, `DistrictRef`, `AddressLine`, `Latitude`, `Longitude`, `ResponsiblePersonName`, `ResponsiblePersonPhone`, `ResponsiblePersonEmail`, `Notes` | `AccountCode`, `Status`, `ParentAccountId`, logo, dış referans, öznitelikler |
| Hekim | `FirstName`, `LastName`, `ContactType`, `Gender`, `ProfessionalTitle`, `Specialty`, `Department`, `Phone`, `PhoneCountryCode`, `Email`, `CountryRef`, `CityRef`, `DistrictRef`, `AddressLine`, `PostalCode`, `PreferredLanguage`, `Notes` | `Status`, fotoğraf, dış referans |
| Bağ | `RoleCode`, `IsPrimary`, `Status` (yalnız `inactive`'e), `ValidFrom`, `ValidTo`, `Notes`, `CrossCountryReason` | `ReportsToContactId` |

- Yeni kurumda ve yeni hekimde `Status` sunucu tarafından kiracının varsayılan etkin değeriyle doldurulur; temsilci göndermez.
- Kurum ile hekimin ülkesi biliniyor ve farklıysa `CrossCountryReason` zorunludur
  (`AccountContactCommandHandlers.cs:166-173`); yoksa 400 `proposal_cross_country_reason_required`.
- Liste dışı alan 400 `proposal_field_not_allowed` (alan adıyla). Alan listesi sahip incelemesine açıktır (**OD-10**).

## 5. Repo Scope

- `services/Diten.CrmService/src/Diten.CrmService.Domain/Entities/AccountContactProposal.cs` (yeni)
- `services/Diten.CrmService/src/Diten.CrmService.Domain/Repositories/IAccountContactProposalRepository.cs` (yeni)
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/AccountContactProposal/**` (yeni; §10 düzeni)
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/Approvals/WorkflowApprovalCore.cs` (yeni tür + isteğe bağlı aday listesi; eklemeli)
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/ContentComposition/Claims/ClaimReviewCore.cs` (`ClaimWorkflowStartRequest`'e isteğe bağlı `DecisionSurface`) ve `services/Diten.CrmService/src/Diten.CrmService.Infrastructure/Workflow/GatewayClaimWorkflowClient.cs` (alanı taşıma)
- `services/Diten.CrmService/src/Diten.CrmService.Persistence/**` (öneri deposu, sınıf eşlemesi, indeksler, `crm_duplicate_keys`, `crm_duplicate_key_state`; kurum ve kişi depolarında anahtar yazımı)
- Üç yaratma handler'ında yalnız kimlik kaynağı: `CreateAccountHandler.cs`, `CreateContactHandler.cs`, `AccountContactCommandHandlers.cs` (§3.5.2)
- `services/Diten.CrmService/src/Diten.CrmService.Api/CentralAudit/CrmCentralAuditScope.cs` (uygulayıcı bağlamında `System`), CRM `DependencyInjection.cs` dosyaları (sarmalayıcılar, üç arka plan işi: kurtarma, anahtar onarımı, silme), `services/Diten.CrmService/src/Diten.CrmService.Api/Program.cs` (istek sınırı)
- `services/Diten.CrmService/src/Diten.CrmService.Infrastructure/**` (Platform onaylayan istemcisi, olay yönlendirmesi `ClaimWorkflowOutcomeConsumer.cs`, bildirim, kayıt kodu istemcisi OD-3)
- `services/Diten.CrmService/src/Diten.CrmService.Api/Controllers/CRM/AccountContactProposalController.cs` (yeni)
- `services/Diten.CrmService/tests/**` (yeni testler)
- Platform (OD-2 ve OD-5 izinleriyle): `services/Diten.Platform/src/Diten.Platform.Application/Features/OrganizationSeats/**` (onaylayan okuması), `services/Diten.Platform/src/Diten.Platform.API/Controllers/Platform/OrganizationSeatsController.cs`, `services/Diten.Platform/src/Diten.Platform.Application/Features/Crm/SelfRegistration/CrmManifestProvider.cs` (sayfa, eylemler, dört bildirim olayı ve şablonları), rol kullanıcılarını okuyan Auth istemcisi (`AuthServiceApprovalRoleDirectory.cs` yanında); OD-3 evetse `RecordCodeTypeCatalog.cs` ve güvenilir tüketici bağı.
- Work Center / MOD-0023 (A-6 izniyle, yalnız §3.4.1): `services/Diten.Platform/src/Diten.Platform.Application/Features/WorkAggregation/Providers/WorkflowApprovalWorkItemActionDispatcher.cs`, `.../WorkAggregation/Services/WorkItemProjectionService.cs`, `.../WorkAggregation/Dispatch/WorkItemActionDispatchModels.cs`, `.../Workflow/WorkflowModels.cs`, `.../Workflow/Validators/StartWorkflowInstanceValidator.cs`, `.../Workflow/Handlers/CommandHandlers/StartWorkflowInstanceHandler.cs`, `services/Diten.Platform/src/Diten.Platform.Domain/Entities/Workflow/WorkflowInstance.cs`, `services/Diten.Platform/tests/Diten.Platform.Application.Tests/**` (yeni testler).
- MOD-0023 okuma kapısı ve tek adım denetimi (§3.4.3, §3.4) — **XMC-001 beyanı:** Platform iş akışı Platform ekibinindir (bizim ekip); sahip kararı 2026-12-25 (OD-19). `services/Diten.Platform/src/Diten.Platform.Application/Features/Workflow/Services/WorkflowInstanceReadGate.cs` (yeni), `.../Workflow/Handlers/QueryHandlers/GetWorkflowInstanceListHandler.cs`, `GetWorkflowInstanceByIdHandler.cs`, `GetWorkflowInstanceHistoryHandler.cs`, `GetWorkflowInstancesByObjectsHandler.cs`, `GetWorkflowTaskListHandler.cs`, `.../Workflow/Handlers/CommandHandlers/StartWorkflowInstanceHandler.cs`, `.../ESignature/Providers/WorkflowTaskSignableSubjectProvider.cs` (MOD-0022, yalnız kapı çağrısı), `services/Diten.Platform/src/Diten.Platform.Domain/Repositories/IWorkflowRepositories.cs` ve `services/Diten.Platform/src/Diten.Platform.Infrastructure/Persistence/Repositories/WorkflowRepositories.cs` (`source` örneklerini toplu okuma), Platform `DependencyInjection.cs`, `services/Diten.Platform/tests/Diten.Platform.Application.Tests/Workflow/**`.
- Work Center Web (yalnız OD-13 izniyle): `frontend/Diten.Web/wwwroot/assets/js/WorkCenterNext/app.js` (§3.4.1 ayrıntı kuralı) ve testi.
- Auth, katalog (OD-5 izniyle dört satır, OD-20 izniyle beşinci satır `manage`; paket onayı bu dosyaları adıyla kapsar): `services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/DataSeeder.cs` (beş satır), `services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/ExplicitGrantOnlyPermissions.cs` (`read-all` ve `manage`; 17 → 19), `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Authorization/permission-scope-baseline.csv`, `.../Users/AccountKindTests.cs`, `.../Roles/SupplierPortalExplicitGrantPermissionTests.cs` (sayı ve anahtar adı).
- Auth, iç uç (yalnız OD-12 izniyle): `services/Diten.AuthService/src/Diten.AuthService.Api/Controllers/InternalRolesController.cs`, ona ait sorgu ve handler, testleri.
- Web (DL-5): `frontend/Diten.Web/Views/CRM/AccountContactProposals/**`, `frontend/Diten.Web/wwwroot/assets/js/CRM/AccountContactProposals/**`, ilgili denetleyici ve 7 dil kaynak dosyaları, kaynak anahtar eşitliği testi (`frontend/Diten.Web.Tests/**`).
- Ağ geçidi: `gateway/Diten.ApiGateway/ocelot.json` yalnız `integration-agent` görevi olarak (§15).

## 6. Protected Paths

- `.antigravity/**` (OD-3 evetse RCS-001 §3 satırı için ayrı kullanıcı onayı), `_Layout.cshtml`, Archive.
- `gateway/Diten.ApiGateway/ocelot.json` — yalnız `integration-agent`.
- Ofis yazma uçları ve handler'ları: `AccountController.cs`, `ContactController.cs`, `AccountContactController.cs` ve
  MOD-0149 / MOD-0150 komut handler'ları — ofis davranışı değişmez; yalnız §5'te adı geçen eklemeli kimlik kaynağı.
- Work Center ve MOD-0023 kodu (`Features/WorkAggregation/**`, `Features/Workflow/**`) — §5'te adı geçen dosyalar ile §3.4.1 ve §3.4.3 kapsamı dışında dokunulmaz.
- MDM, HCM ve öteki domain servisleri.

## 7. Dependencies

- MOD-0023 şablonu `CRM-ACCOUNT-CONTACT-PROPOSAL` kiracıda yayımlanmış olmalı (yapılandırma; canlıda kiracı yöneticisi açar).
- Platform onaylayan okuması (OD-2) ve organizasyon verisi: temsilcinin birincil koltuğu, yöneticilerin koltukları, tüzel
  kişiliğin kök biriminde yönetici pozisyonu. Canlıda bu verinin bugünkü hali ölçülmedi (§17.3 E-0).
- Auth katalog satırları ve hibe: temsilci, onaylayan ve CRM yöneticisi için tam liste §3.10'dadır.
- **Dağıtım sırası: önce Platform, sonra CRM.** `DecisionSurface` alanını tanımayan Platform karttan onaya izin verir ve okuma
  kapısını çalıştırmaz. Açık `source` örneği varken Platform eski sürüme alınmaz.
- MOD-0149-FU02 görünürlüğü (main'de) temsilcinin değişiklik önerebileceği kayıtları daraltır; uygulayıcı §3.5.3 ile çalışır.
- **Genel iptal ucunda yalnız başlatanın iptal edebilmesi kuralı** (planlı; numarası henüz ayrılmadı, §3.4.2): canlıda
  ölçülünce temsilciye iptal anahtarı verilebilir. Gecikmesi hiçbir dilimin kodunu durdurmaz; yönetici kapatması ona bağlı
  değildir (§3.4.4 artık görev).
- **MOD-0023-FU06 (kısıtlı içerik) ile ortak dosyalar.** İki paket de şu motor dosyalarını değiştirir:
  `GetWorkflowInstanceListHandler.cs`, `GetWorkflowInstanceByIdHandler.cs`, `GetWorkflowInstanceHistoryHandler.cs`,
  `GetWorkflowInstancesByObjectsHandler.cs`, `GetWorkflowTaskListHandler.cs`, `StartWorkflowInstanceHandler.cs`,
  `WorkflowModels.cs`, `IWorkflowRepositories.cs`, `WorkflowRepositories.cs`. Elle çözülen bir çakışma okuma kapısını bir
  yoldan sessizce düşürebilir. **Sıra (sahip kararı 2026-12-26, OD-21): önce MOD-0023-FU06, sonra DL-6.**
  FU06 gecikirse DL-6 bekler; DL-2 DL-6'ya dayandığı için DL-2 ve sonraki dilimler de bekler, DL-1 beklemez.
  - **Beklenen, FU06'nın bütünü değil, bu dosyaları değiştiren dilimleridir** (paketi
    `origin/docs/platform/mod-0023-fu06-restricted-content` dalında, `bb6687da0`, 2026-12-25; veri olarak okundu, main'de değil):

    | FU06 dilimi | Neden | Beklenir mi |
    |---|---|---|
    | DL-1, DL-2, DL-3 (birlikte taşınır) | beş okuma handler'ı, `WorkflowModels.cs`, iki depo dosyası | evet |
    | DL-4 (başlatma, güvenilir iptal, kurtarma) | `StartWorkflowInstanceHandler.cs`, `WorkflowModels.cs` | evet |
    | DL-5 (görev eylemleri, yükseltme) | `WorkflowModels.cs` | evet |
    | DL-7 (istenen izin), DL-8 (yalnız test) | ortak dosya yok | hayır; FU06'nın kendi sırasında DL-7 zaten DL-4'ten öncedir |
    | DL-6 (görev ekranları) | ortak dosya yok; kendi paketinde 11 Ocak 2027 sonrası önerilir | hayır |

    FU06 paketi değişirse liste DL-6 iş metni yazılmadan önce yeniden okunur.
  - DL-6, bu beş dilim main'e girdikten sonra S-69, S-70 ve S-71'i onun üzerinde koşar ve sonucu PR'a yazar.
- Auth iç okuma ucu (OD-12) ve beşinci Auth satırı (OD-20) izni gelmeden DL-2 başlamaz; Work Center ayrıntı düğmesi (OD-13) ayrı dilimdir (**DL-7**).
  DL-2 için DL-6 yeter: sunucu parçasıdır (kart eylemsiz, `source` başlatma, okuma kapısı). OD-13 gelmezse yalnız DL-7 bekler; DL-2…DL-5
  kodu sürer. Düğmesiz canlıya çıkılmaz: akış DL-7'yi bekler (OD-23, sahip kararı 2026-12-27).
  Düğmenin açtığı sayfa DL-5'tedir; bu yüzden canlıda DL-5 de aranır (OD-23'ün gereği, CT uygulaması).
- **Denetim altyapısı var:** `tests/architecture/audit-ledger/Diten.CrmService.md` `## İzler` satırı
  `crm-merkezi-iletim | b | işaret | ICentralAuditDeclaration` (`tests/architecture/audit-ledger/Diten.CrmService.md:18`). Engel yok.

## 8. Runtime Constraints

- CRM portu 5061; Web ve mobil ağ geçidinden (5000) gelir. Platform çağrıları ağ geçidinden, çağıranın token'ıyla.
- Her sorgu `TenantId` ile; başka kiracının önerisi 404 (üst veri sızmaz). Temsilciye başkasının önerisi 404. **Tek istisna**
  üç arka plan işinin (kurtarma, anahtar onarımı, silme) listeleme adımıdır: kiracılar arası okur, yalnız `(TenantId, Id)` döndürür,
  hiçbir şey yazmaz (§3.5.2).
- Soft delete kuralı aynen; öneri silinmez.
- Onaylayan okuması cevap vermezse gönderim 503 `proposal_approver_unavailable`, hiçbir şey yazılmaz. MOD-0023 cevap
  vermezse 503 `proposal_workflow_unavailable`; öneri görünmez `submitting` durumunda kalır ve yinelenebilir (§3.2). Okumada uzlaştırma hata verirse okuma bozulmaz (fail-open; ön sipariş kuralı).
- Öneri kişisel veri taşır (hekim adı, telefon, e-posta): denetim kaydına değer yazılmaz, yalnız nesne kimliği ve tür
  (AUD-001 §3; `CreateAccountCommand.cs` yorumu). Günlüğe kişisel veri yazılmaz. Saklama süresi §3.11.
- **DL-1'in üretim davranışı.** DL-2 gelene kadar onaylayan çözümü arayüzünün üretim kaydı `UnavailableProposalApproverResolver`'dır:
  her gönderim 503 `proposal_approver_unavailable` döner, ne öneri ne kod ne tur yazılır. Sahte uygulama yalnız test projesindedir.
  DL-2 bu kaydı gerçek çözücüyle değiştirir ve sınıfı siler; AC-86'nın testi o gün gerçek çözücünün kayıtlı olduğunu ölçer.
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
├── Commands/   SubmitAccountContactProposalCommand.cs · WithdrawAccountContactProposalCommand.cs · DecideAccountContactProposalCommand.cs · ApplyAccountContactProposalOutcomeCommand.cs · CloseAccountContactProposalCommand.cs · ReassignAccountContactProposalCommand.cs · DismissAccountContactProposalTaskCommand.cs · RecoverAccountContactProposalCommand.cs · RedactExpiredProposalsCommand.cs
├── Queries/    GetAccountContactProposalListQuery.cs · GetAccountContactProposalByIdQuery.cs · CheckAccountContactProposalDuplicatesQuery.cs · GetAccountContactProposalDuplicatesQuery.cs · GetAccountContactProposalReassignCandidatesQuery.cs
├── Handlers/
│   ├── CommandHandlers/  SubmitAccountContactProposalHandler.cs · WithdrawAccountContactProposalHandler.cs · DecideAccountContactProposalHandler.cs · ApplyAccountContactProposalOutcomeHandler.cs · CloseAccountContactProposalHandler.cs · ReassignAccountContactProposalHandler.cs · DismissAccountContactProposalTaskHandler.cs · RecoverAccountContactProposalHandler.cs · RedactExpiredProposalsHandler.cs
│   └── QueryHandlers/    GetAccountContactProposalListHandler.cs · GetAccountContactProposalByIdHandler.cs · CheckAccountContactProposalDuplicatesHandler.cs · GetAccountContactProposalDuplicatesHandler.cs · GetAccountContactProposalReassignCandidatesHandler.cs
├── Validators/ SubmitAccountContactProposalValidator.cs · DecideAccountContactProposalValidator.cs · CloseAccountContactProposalValidator.cs · ReassignAccountContactProposalValidator.cs
├── AccountContactProposalApplier.cs · IProposalApplyScope.cs · ProposalApplyContext.cs · AccountContactProposalErrorMap.cs · AccountContactProposalDuplicateFinder.cs · IProposalApproverResolver.cs · UnavailableProposalApproverResolver.cs (yalnız DL-1) · AccountContactProposalApproverResolver.cs
└── AccountContactProposalModels.cs
```

Toplu silme yok (öneri silinmez). Handler yalnız orkestrasyon yapar; kurallar uygulayıcı, mükerrer bulucu ve çözücüdedir
(handler-design).

## 11. Frontend File Contract

**Web (DL-5) — slim dosya seti.** Form alanı sayısı 7 (karar, ret nedeni, mükerrer gerekçesi, bağlanacak hekim, ülke farkı nedeni; yönetici
işleminde yeni onaylayan, neden) ≤ 8 → slim. Web'de öneri
oluşturma yok; `_CreateEditOffcanvas.cshtml` karar formunu taşır.

```text
Views/CRM/AccountContactProposals/
├── Index.cshtml (Layout = "_LayoutTenantShell") · _Filter.cshtml · _DataTable.cshtml (data-dt-standard="v2", sunucu tarafı)
├── _IndexL10n.cshtml · _CreateEditOffcanvas.cshtml (karar ve yönetici formu) · _DetailsQuickView.cshtml (önce / sonra, mükerrerler, durum geçmişi)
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
| `PreviousProposalId` | temsilcinin kendi önerisi; değerleri silinmemiş; durumu `rejected`, `apply_failed` ya da `closed`; tür (değişiklikte hedef) aynı; yaratma türünde zincirde `applied` öneri yok | 404 `proposal_not_found` / 409 `proposal_redacted` / 409 `proposal_previous_not_resendable` |
| Aynı hedefe ya da (yaratma türünde) aynı zincirden bekleyen öneri | yok | 409 `proposal_pending_exists` |
| Mükerrer | temsilci uyarısı (`DuplicateSuspected`, §4.1) varsa `DuplicateAcknowledged` | 409 `proposal_duplicate_suspected` |
| `Note` | ≤ 1000 | 400 |
| Karar `reason` | `reject` için zorunlu, ≤ 1000 | 400 `proposal_rejection_reason_required` |
| `overrideDuplicates` + gerekçe | eşleşmeli ya da denetimi eksik onayda zorunlu | 409 `proposal_duplicate_suspected` |
| `Link` (yalnız `contact.create`) | `Link` ve `Link.accountId` dolu (OD-22); yeniden gönderimde de | 400 `proposal_link_account_missing` |
| `Link.accountId` | kayıtlı kurum, silinmemiş, aynı kiracı, temsilciye görünür; bekleyen kurum önerisi değil | 404 `proposal_target_not_found` |
| `linkToContactId` | yalnız `contact.create`; sunucunun bulduğu hekim eşleşmesi (zayıf olan dahil) | 400 `proposal_link_target_invalid` |
| Karar `crossCountryReason` | bağ kuran kararda, karar anında ülkeler farklı ve temsilcinin nedeni boşsa dolu; ≤ 1000 | 400 `proposal_cross_country_reason_required` |
| Kapatma ve yönlendirme `reason` | zorunlu, ≤ 1000 | 400 `proposal_admin_reason_required` |
| Yönlendirme hedefi | aday listesinde; temsilci ve yönlendiren değil | 409 `proposal_reassign_target_invalid` |

## 13. Failure Path to Verify

| Senaryo | Beklenen |
|---|---|
| İzinsiz çağrı | 403, CRM zarfı `permission_denied` (MOD-0149-FU01) |
| Başka kiracının / başka temsilcinin önerisi | 404 |
| Onaylayan çözülemedi / Platform kapalı | 503 `proposal_approver_unavailable`, hiçbir şey yazılmaz |
| MOD-0023 kapalı | 503 `proposal_workflow_unavailable`; öneri görünmez `submitting`; aynı `clientRequestId` ile yineleme tek öneri ve tek tur verir |
| Öneri yazıldıktan sonra zincir okunamadı ya da süreç düştü (yaratma türünde yeniden gönderim) | tur başlamaz; okunamadıysa 503 `proposal_workflow_unavailable`; öneri görünmez `submitting`; yineleme önce zinciri okur, hazır hekim varsa onu taşır |
| Şablon yok / şablonun kendi adayı ya da ikinci adımı var | 409 `proposal_workflow_template_missing` / `proposal_workflow_template_invalid`; öneri görünmez `not_sent` |
| Onaylayan hiç yok | 409 `proposal_approver_not_found`, hiçbir şey yazılmaz |
| Panel ve olay aynı anda / komut bitti, durum yazılmadan süreç düştü | ana kayıt bir kez yazılır; kurtarma `applied` yapar (§3.5.2) |
| Kapı başka onaylayanın niyet yazımı yüzünden kaybedildi | öneri yeniden okunur, aynı turda `pending` ise en çok üç kez denenir (§3.5.2) |
| Var olan hekime bağ yazılamadı | `apply_failed` / `proposal_existing_link_failed` (onaylayan ve `read-all`); temsilci yalnız `proposal_apply_error` görür, olağan yeni hekim hatasından ayırt edemez (§3.5.8) |
| Kurum öneri beklerken silindi | karar anında 404 `proposal_target_not_found`, öneri `pending`; kapıdan sonra silindiyse `apply_failed` / `proposal_target_not_found`, hekim yaratılmaz; hekim oluştuktan sonra silindiyse `proposal_link_failed` (§3.5.9) |
| Kurum öneri beklerken temsilcinin bölgesinden çıktı | öneri uygulanır; temsilci hekimi görmez, yanıtında `appliedTargetId` yoktur |
| Bağlanacak hekimin ülkesi kurumunkinden farklı, neden yok | onaylayana 400 `proposal_cross_country_reason_required`; öneri `pending` |
| Önceki öneri bekliyor, uygulanmış, geri çekilmiş ya da başka türde | 409 `proposal_previous_not_resendable`; hiçbir şey yazılmaz |
| Öneren `approve` ya da `read-all` ile kendi önerisinin eşleşmelerine ya da gerçek hatasına bakar | eşleşme ucunda 403; ayrıntı ve listede temsilci görünümü (§3.9.1) |
| Bir anahtarda sınırdan çok aday (200; kurum adında 500) | onaylayan `duplicateCheckIncomplete: true` görür, gerekçesiz onaylayamaz |
| Yeni hekim önerisinde kurum yok / kurum görünmüyor ya da yalnız öneri | 400 `proposal_link_account_missing` / 404 `proposal_target_not_found`; hiçbir şey yazılmaz |
| Görev devredildi ya da yükseltildi, işlem yapmamış öteki aday karar verir | 403 `proposal_not_approver`; niyeti silinir, öneri `pending` |
| DL-2 kaydı yokken üretimde gönderim | 503 `proposal_approver_unavailable`, hiçbir şey yazılmaz |
| Uygulama sırasında geçici hata | `applying` kalır, sonra yeniden denenir; `apply_failed` olmaz |
| Tur CRM dışında iptal / zaman aşımı | `closed` + neden kodu; aynı hedefe yeni öneri açılabilir |
| Temsilcide iptal anahtarı yok / görev yükseltilmiş | 403 `proposal_withdraw_forbidden` / 409 `proposal_withdraw_not_possible`; öneri `pending` |
| İki onaylayan aynı anda karar | ilk kazanır; ikinci 409 `proposal_not_pending` |
| Onaylayanın kendi kararını olay önce uyguladı | 200 ve güncel öneri |
| MOD-0023 onayı işledi, cevap kayboldu, onaylayan yeniden bastı | tur sonucu okunur, karar uygulanır, 200 |
| Karar veren geçici olarak okunamadı | öneri değişmez, sonra yeniden denenir |
| Kimse okumuyor | `applying` 5 dakikalık işle tamamlanır; `submitting` 24 saatte `closed` |
| Aday ayrıldı / görev yanlış kişide | CRM yöneticisi kapatır ya da yönlendirir (§3.4.4) |
| Başka temsilci MOD-0023 okumasıyla öneriye bakmak ister | listede yok, tekilde 404 (§3.4.3) |
| Temsilci kendi önerisine karar | 403 `proposal_self_decision` |
| Hedef o arada değişti | `apply_failed` / `proposal_target_changed`; bildirim |
| Onaylanan yeni kurum o arada mükerrer oldu | `apply_failed` / hedef komutun kodu |
| Geri çekilen öneriye karar | 409 `proposal_not_pending` |
| Work Center eylem ucuna onay / ret / bilgi iste / devret | 409 `WORK_ITEM_DECISION_AT_SOURCE`; görev ve öneri değişmez |
| Olay yolunda sonuç (yarıda kalan karar) | uygulayıcı bağlamıyla uygular; token yokluğu ve onaylayanın bölge kapsamı 401 / 404 / 503'e dönüşmez |
| Karar veren kesin biliniyor ve saklanan aday listesinde değil (devredilmiş görev) | `apply_failed` / `proposal_decided_by_non_approver`; ana kayıt değişmez |
| Panel dışından onay (MOD-0023 ucu doğrudan) | `apply_failed` / `proposal_decided_outside_panel`; ana kayıt değişmez; bildirim |

## 14. Authorization Convention

- Biçim PKS-001: `crm.account-contact-proposal.{create|read|approve|read-all|manage}` (kiracı servisi, `crm.*` ad alanı).
- Aktör: temsilci, onaylayan, CRM yöneticisi (insan); uygulayıcı ve arka plan işleri (sistem). Denetim aktörü panel yolunda karar veren, olay ve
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
- [ ] AC-3 (zorunlu) — Hedef komutun doğrulayıcısının reddedeceği değer (ör. yayımlanmamış `AccountType`) gönderimde 400 döner; kurumda kod hedef komutunkidir, hekim ve bağda `proposal_target_validation_failed`'dir.
- [ ] AC-4 (zorunlu) — Başka kiracının hedefi ya da önerisi 404 döner; yanıtta hedefin adı ya da alanları yoktur.
- [ ] AC-5 (zorunlu) — Temsilci CRM uçlarında başka bir temsilcinin önerisini okuyamaz (404; MOD-0023 yolu AC-64); listesinde yalnız kendi önerileri vardır.
- [ ] AC-6 (zorunlu) — Değişiklik önerisinde `before` değerleri sunucu tarafından hedefin gönderim anındaki değerlerinden doldurulur; istemcinin gönderdiği `before` yok sayılır.
- [ ] AC-7 (zorunlu) — Aynı hedefe ikinci bekleyen değişiklik önerisi 409 `proposal_pending_exists` döner; var olan önerinin kimliği yalnız çağıranın kendi önerisiyse yanıttadır. Eşzamanlı iki gönderimden biri yazılır.
- [ ] AC-8 (zorunlu) — İptal anahtarı olan temsilci kendi `pending` önerisini geri çeker: durum `withdrawn`, MOD-0023 turu iptal; `withdrawn` öneriye karar 409 döner. Anahtarı olmayan 403 `proposal_withdraw_forbidden`, yükseltilmiş görevde 409 `proposal_withdraw_not_possible` alır ve öneri `pending` kalır. Başkasının önerisinde 404.
- [ ] AC-9 (zorunlu) — Öneri hiçbir uçtan silinemez; soft delete alanları hiçbir akışta `true` olmaz.
- [ ] AC-10 (zorunlu) — Aday, birincil koltuktan yukarı aynı tüzel kişilikte etkin sahibi olan ilk etkin pozisyonun sahipleridir (`level = area-manager`); boş, etkin olmayan ya da başka tüzel kişilikteki ara pozisyon atlanır.
- [ ] AC-11 (zorunlu) — Zincirde aynı tüzel kişilikte dolu pozisyon yoksa kök birim ya da birimlerin yönetici pozisyonlarının sahipleri aday olur (`level = head-of-country`); temsilci bu yöneticinin kendisiyse sonraki basamağa geçilir.
- [ ] AC-12 (zorunlu) — İkisi de yoksa ya da temsilcinin koltuğu yoksa kiracı `Admin` rolündeki etkin kullanıcılar aday olur (`level = tenant-admin`), temsilci hariç; kimse kalmazsa 409 `proposal_approver_not_found` ve hiçbir şey yazılmaz.
- [ ] AC-13 (zorunlu) — Platform onaylayan okuması ya da onun Auth okuması cevap vermezse gönderim 503 `proposal_approver_unavailable` döner; sonraki basamağa düşülmez, ne öneri ne MOD-0023 örneği yazılır.
- [ ] AC-14 (zorunlu) — MOD-0023 şablonu yoksa 409 `proposal_workflow_template_missing`, kapalıysa 503 `proposal_workflow_unavailable`; ikisinde de listede öneri görünmez.
- [ ] AC-15 (zorunlu) — Gönderilen öneri Work Center'da adayın görev listesinde başlık, alt başlık ve `/CRM/AccountContactProposals?id=` bağlantısıyla görünür.
- [ ] AC-16 (zorunlu) — Onaylayan `reject` kararını nedensiz gönderirse 400 `proposal_rejection_reason_required`; nedenle gönderirse öneri `rejected` olur ve neden kaydedilir.
- [ ] AC-17 (zorunlu) — Temsilci kendi önerisine karar veremez (403 `proposal_self_decision`); aday olmayan `approve` sahibi 403 `proposal_not_approver` alır.
- [ ] AC-18 (zorunlu) — Eşzamanlı iki panel kararından yalnız ilki uygulanır, ikincisi 409 `proposal_not_pending` alır; panel isteği ile tamamlanma olayı aynı anda gelirse de ana kayıt bir kez yazılır ve kararı kazanan onaylayan 200 ile güncel öneriyi alır.
- [ ] AC-19 (zorunlu) — `account.create` onaylanınca kurum `ACC-YYYY-000000` kodlu olarak oluşur, öneri `applied` olur ve `AppliedTargetId` kurumun kimliğidir.
- [ ] AC-20 (zorunlu) — `contact.create` bağlı önerisi onaylanınca hekim ve bağ birlikte oluşur; bağ yazılamazsa öneri `apply_failed` / `proposal_link_failed` olur ve saklanan `AppliedTargetId` oluşan hekimi gösterir (temsilcinin gördüğü: AC-88).
- [ ] AC-21 (zorunlu) — Her `*.update` türü onaylanınca yalnız önerilen alanlar değişir; hedefin kodu, durumu, hekimin fotoğrafı ve görünen adı, bağın `ReportsToContactId` alanı önerilmedikçe aynı kalır.
- [ ] AC-22 (zorunlu) — Önerilen bir alan gönderimden sonra değiştiyse onay `apply_failed` / `proposal_target_changed` üretir ve hedef değişmez; kural kurum, hekim ve bağ için ayrı ayrı ve sürümden bağımsız çalışır. Değişen alan önerilmemişse öneri uygulanır.
- [ ] AC-23 (zorunlu) — Olay yoluyla gelen sonuç (MOD-0023 tamamlanma olayı) ve okuma sırasında uzlaştırma aynı uygulama noktasından geçer; aynı sonuç iki kez gelirse ikinci etkisizdir.
- [ ] AC-24 (zorunlu) — Ret, onay, uygulanamadı ve kapandı durumlarında temsilciye bildirim gider; panel reddinin bildirimi, olay panel isteğinden önce işlense de nedeni taşır; panel dışı ret bildirimi nedeni beklemeden gider; bildirim hatası kararı geri almaz.
- [ ] AC-25 (zorunlu) — Gönderimde temsilci uyarısı (`DuplicateSuspected`, §4.1) varsa ve `duplicateAcknowledged` yoksa 409 `proposal_duplicate_suspected` döner; temsilciye giden hiçbir yanıtta eşleşmenin sayısı, adı, şehri ya da kimliği yoktur.
- [ ] AC-26 (zorunlu) — Eşleşmeli ya da denetimi eksik öneriyi onaylayan `overrideDuplicates` ve gerekçe göndermeden onaylayamaz; gerekçe karara yazılır.
- [ ] AC-27 (zorunlu) — `POST /duplicate-check` hiçbir kayıt yazmaz ve gönderimle aynı genel sonucu (`duplicateSuspected`) döner.
- [ ] AC-28 (zorunlu) — Bu paketin her yazma komutu başarıda merkezi denetim kaydı yazar (`ICentralAuditDeclaration`); kayıtta kişisel veri değeri yoktur. Her dilim kendi komutlarıyla kanıtlar.
- [ ] AC-29 (zorunlu) — Web listesi `Layout = "_LayoutTenantShell"` ile çizilir; `approve` ya da `read-all` olmayan kullanıcıya iskelet çizilmez ve yönlendirme olmaz.
- [ ] AC-30 (zorunlu) — Web listesi ve hızlı görünüm 7 dilde metin taşır; sayfa kaynak dosyalarının anahtar kümeleri 7 dilde eşittir (yeni test; `resx-check` yalnız SharedResource'u okur). Sayfa `?id=` ile açılınca o önerinin hızlı görünümü kendiliğinden açılır.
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
- [ ] AC-42 (zorunlu) — Uygulayıcı bağlamı HTTP gövdesi, başlık ya da sorgu ile kurulamaz; bağlamı uygulayıcıdan başka hiçbir üretim kodu kurmaz; `Api` ve `Infrastructure` yalnız okuma arayüzüne başvurur (mimari test).
- [ ] AC-43 (zorunlu) — Gerçek handler'larla, HTTP bağlamı ve kimlik olmadan altı tür de uygulanır; BRD'ye çağrı yapılmaz.
- [ ] AC-44 (zorunlu) — Komut başarılı olup durum yazılmadan süreç düşerse kurtarma öneriyi `applied` yapar; ikinci kurum, hekim ya da bağ oluşmaz ve `AppliedTargetId` ilk kaydı gösterir.
- [ ] AC-45 (zorunlu) — Uygulama sırasında geçici hata son durum üretmez: öneri `applying` kalır, sonraki denemede tamamlanır.
- [ ] AC-46 (zorunlu) — İki onaylayan yarışında birinin niyetinin yazılması ya da silinmesi ötekinin niyetini değiştirmez; sonucu bilinmeyen MOD-0023 çağrısında niyet kalır ve gelen onay uygulanır.
- [ ] AC-47 (zorunlu) — Saklanan aday listesinde olmayan birinin kararı (devredilmiş görev dahil) CRM ucunda 403 `proposal_not_approver` döner (karar ucu AC-17 ile); kesin bilinen böyle bir kişinin MOD-0023'ten gelen onayı `apply_failed` / `proposal_decided_by_non_approver` olur.
- [ ] AC-48 (zorunlu) — `source` başlatmasında şablonun ilk adımının kendi adayı varsa Platform 409 `WORKFLOW_RUNTIME_CANDIDATES_IGNORED` döner ve örnek yazmaz; alanı göndermeyen başlatma değişmez.
- [ ] AC-49 (zorunlu) — MOD-0023 `cancelled` ve `timed-out` sonuçları öneriyi `closed` yapar (neden kodu ayrı), `WithdrawRequestedAt` doluysa `withdrawn`; ardından aynı hedefe yeni öneri açılabilir.
- [ ] AC-50 (zorunlu) — Panel dışından gelen ret öneriyi `rejected` yapar; ilk yetkili okuma nedeni tamamlar, yorum boşsa ekranda neden yazılmadığı görünür.
- [ ] AC-51 (zorunlu) — §3.5.5 tablosundaki her kaynak hata kendi öneri koduyla saklanır ve FU01 biçiminde döner; tabloda olmayan hata `proposal_apply_error` olur. Onaylanmış `contact.create` hatasında temsilcinin gördüğü kod AC-88'dedir.
- [ ] AC-52 (zorunlu) — `proposal_link_failed` önerisinden yeniden gönderim onaylanınca önceki öneriden doğan hekime yalnız bağ kurulur; ikinci hekim oluşmaz ve hekimin alanları değişmez. Başkasının önerisinden yapılamaz (404). Aradaki deneme reddedilmiş olsa da üçüncü öneri aynı hekimi kullanır. P0 reddedilip ondan açılan P1'de hekim oluştuysa, yeniden P0'dan gönderilen öneri de aynı hekime bağ kurar. Zincirde açık öneri varken başka halkadan gönderim 409 `proposal_pending_exists`, zincirde `applied` öneri varken 409 `proposal_previous_not_resendable` alır (kurum ve hekim ayrı satır). Önceki halka, gönderimin başındaki okuma ile önerinin yazılması arasında `applied` olursa yanıt yine 409'dur ve tur başlamaz; o arada hekim oluşup bağı düşerse yeni öneri o hekimi taşır. Bu ikinci okuma başarısızsa ya da süreç ondan önce düşerse tur başlamaz ve yineleme aynı hekimi taşır. Değişiklik türünde zincirde `applied` öneri olması yeniden gönderimi engellemez.
- [ ] AC-53 (zorunlu) — Web görev ayrıntısı, çağıranda açık duran eylemsiz `deeplink` görevinde kaynağı açan tek düğmeyi çizer; `inline` görevlerin ekranı değişmez.
- [ ] AC-54 (zorunlu) — Olay, uzlaştırma ve kurtarma yolunda hem hedefin hem önerinin denetim kaydında aktör `System`'dir; öneriyi okuyan kişi ikisinde de yazılmaz. Panel yolunda aktör karar verendir.
- [ ] AC-55 (zorunlu) — Temsilcinin görmediği kaydın yalnız telefon ya da e-posta eşleşmesi temsilciye uyarı üretmez (gönderim, ayrıntı ve listede `duplicateSuspected: false`), onaylayanın listesinde görünür; dakikada 30 istekten sonrası 429 `proposal_rate_limited` döner.
- [ ] AC-56 (zorunlu) — `ClosedAt`'ten 90 gün sonra §3.11 tablosunun "Silinir" sütunundaki her alan boştur, "Kalır" sütunu durur; 89. günde hiçbir şey silinmez. Ret nedeninin 80. günde tamamlanması silme gününü değiştirmez.
- [ ] AC-57 (zorunlu) — Görev başlığı, alt başlığı ve fişleri hekimin adı dışında kişisel bilgi (telefon, e-posta, adres, uzmanlık) taşımaz.
- [ ] AC-58 (zorunlu) — 45.000 kurum ve 130.000 hekimlik veri kümesinde mükerrer denetiminin p95'i 500 ms altındadır; doldurma işi ikinci kez koşunca satır sayısı değişmez.
- [ ] AC-59 (zorunlu) — MOD-0023'ün cevabı kaybolursa aynı `clientRequestId` ile yineleme tek öneri ve tek tur verir; `submitting` ve `not_sent` öneriler hiçbir listede görünmez.
- [ ] AC-60 (zorunlu) — Kurum ve hekimin ülkeleri farklıysa `crossCountryReason` olmadan bağ önerisi 400 `proposal_cross_country_reason_required` döner; nedenle gönderim kabul edilir.
- [ ] AC-61 (zorunlu) — Auth iç ucu yalnız istenen kiracının, istenen roldeki etkin ve silinmemiş kullanıcılarını döner; servis kimliği olmayan çağrı reddedilir, yanıtta e-posta yoktur.
- [ ] AC-62 (zorunlu) — Altı tür için geçerli gövde doğrulamadan geçer ve doğru alanlarla saklanır; `TargetId`, `Link`, `AccountId`, `ContactId` kuralları tür başına §4.1'deki gibidir.
- [ ] AC-63 (zorunlu) — Niyetini yazan onaylayan aynı istekte ve 503 sonrası yinelemede kararını verebilir; `UpdatedBy` hiçbir yolda temsilciden başkası olmaz.
- [ ] AC-64 (zorunlu) — Başka temsilcinin `platform.workflow.instances.view` taşıyan token'ıyla `source` örneği `GET instances` ve `GET tasks` listelerinde yoktur, `instances/{id}` ve `/history` 404, `by-objects` boş, e-imza konusu "bulunamadı" döner. Başlatan, güncel aday, karar vermiş kişi ve `definitions.manage` taşıyan aynı yollarda örneği görür. `inline` örnekte her okuyucunun bugünkü cevabı aynıdır. E-imza servisinin önceden aldığı başlık kopyası bu ölçütün dışındadır (§3.11 kabul edilen risk).
- [ ] AC-65 (zorunlu) — CRM uzlaştırması, **yönlendirilmemiş** turda gönderen temsilcinin ve görevi kendisinde olan onaylayanın token'ıyla turu bulur ve sonucu işler. Yönlendirilmiş turda temsilcinin okuması boş cevap alır, öneri değişmez ve okuma 200 döner; sonucu yeni onaylayanın okuması işler. `read-all` okuyucuda MOD-0023 boş cevap verir, öneri değişmez ve okuma 200 döner.
- [ ] AC-66 (zorunlu) — MOD-0023 onayı işleyip cevabı kaybolursa aynı onaylayanın yinelemesi kararı uygular ve 200 döner; tur sonucu okunamazsa niyet kalır ve 503 döner.
- [ ] AC-67 (zorunlu) — Devralan ile yavaş kalan ilk çalışan birlikte bitirirse öneri `applied` olur, tek kayıt vardır ve hiçbiri `apply_failed` yazmaz (kurum, hekim, bağ). Büyük harfli e-posta içeren değişiklik kurtarmada `applied` olur.
- [ ] AC-68 (zorunlu) — Hiç okuma yapılmadan `applying` öneri kurtarma işiyle tamamlanır; 24 saatlik `submitting` öneri `closed` / `proposal_start_unknown` olur ve aynı hedefe yeni öneri açılabilir. İş kullanıcı token'ı kullanmaz.
- [ ] AC-69 (zorunlu) — Başlatma yinelemesi, onaylayanlar arada değişse de saklanan aday listesi ve şablonla yapılır. Yinelemede 4xx gelse bile açılmış tur bulunur ve öneri `pending` olur. Aday kartı açınca `submitting` öneri `pending` olur. `not_sent` öneride aynı `clientRequestId` ilk hatayı aynen verir.
- [ ] AC-70 (zorunlu) — Karar veren görev okuması düştüğünde onaylı sonuç öneriyi değiştirmez; sonraki okumada uygulanır.
- [ ] AC-71 (zorunlu) — `source` başlatmasında birden çok adımlı şablon 409 `WORKFLOW_SOURCE_REQUIRES_SINGLE_STEP` döner ve örnek yazılmaz; `inline` başlatma değişmez.
- [ ] AC-72 (zorunlu) — `manage` taşıyan kişi `pending` öneriyi nedenle kapatır: `closed` / `proposal_closed_by_admin`, `AdminActions` satırı ve denetim kaydı yazılır, aynı hedefe yeni öneri açılabilir. Nedensiz 400, anahtarsız 403; eski turun sonradan gelen onayı ana kayda yazmaz. Öneren `manage` taşısa da kendi önerisini kapatamaz, yönlendiremez ve yönlendirme adaylarını okuyamaz (403 `proposal_self_decision`).
- [ ] AC-73 (zorunlu) — Yönlendirme öneriyi yeni onaylayanın görevine taşır; eski onaylayan artık karar veremez, eski turun iptal ya da ret olayı öneriyi değiştirmez. Temsilci, yönlendiren ve liste dışı kişi hedef olamaz (409 `proposal_reassign_target_invalid`). Başlatmanın sonucu bilinmiyorsa öneri değişmez.
- [ ] AC-74 (zorunlu) — Kapanmış turun, yönlendirilmiş eski turun ve yönlendirmede araya karar girince sahipsiz kalan yeni turun açık görevi `dismiss-task` ile kapanır ve öneri değişmez. MOD-0023'e giden eylem sabit neden kodu ve sabit yorumlu `reject`'tir. Açık turun görevi bu uçla kapatılamaz. Böyle bir görevi olmayan çağıran 409 alır; yanıtta öneri alanı yoktur.
- [ ] AC-75 (zorunlu) — Kurum ve kişi eklenince, güncellenince ve silinince anahtar satırı aynı işlemde izler; satır yazılamazsa asıl kayıt yazılır ve "hazır" işareti düşer. Doğrudan veritabanına yüklenen kayıt gece turundan sonra bulunur. İki kiracıda koşan onarım işi her satırı kendi kiracısına yazar.
- [ ] AC-76 (zorunlu) — Tam tur bitmemiş, eskimiş ya da işareti düşmüş kiracıda onaylayan `duplicateCheckIncomplete: true` görür ve gerekçesiz onaylayamaz; temsilcinin yanıtında bu bilgi yoktur.
- [ ] AC-77 (zorunlu) — Panel reddinin olayı panel isteğinden önce işlenirse öneri `rejected` olur ve nedeni niyetten alır.
- [ ] AC-78 (zorunlu) — `contact.create` önerisi `linkToContactId` ile onaylanınca yeni hekim oluşmaz, var olan hekimin alanları değişmez, yalnız bağ kurulur ve `AppliedTargetId` var olan hekimdir; yarıda kalan böyle bir karar olay yoluyla ve kurtarma işiyle de aynı sonucu verir. Hekim eşleşmelerden biri değilse 400 `proposal_link_target_invalid`. Karardan önce temsilcinin hiçbir yanıtı kayıtlı hekimi belli etmez.
- [ ] AC-79 (zorunlu) — Farklı ülkedeki kurum ve hekim için nedenli bağ önerisi onaylanınca bağ, nedeniyle birlikte kurulur.
- [ ] AC-80 (zorunlu) — Bildirim alanları hekimin adı dışında kişisel bilgi taşımaz.
- [ ] AC-81 (zorunlu) — Referans sarmalayıcısı kayıtlıyken `IReferenceMetadataReader` ve `IReferenceDataCatalogReader` gerçek DI kaydından çözülür ve bugünkü cevabı verir.
- [ ] AC-82 (zorunlu) — İki kiracıda aynı anda süresi dolmuş öneri varken silme işi her kiracının değerlerini siler ve her kiracı için o kiracının `TenantId`'sini taşıyan ayrı denetim kaydı yazar; kurtarma işi de iki kiracının önerisini kendi kiracısında tamamlar. Listeleme adımı `(TenantId, Id)` dışında alan döndürmez.
- [ ] AC-83 (zorunlu) — Devredilen ya da yükseltilen görevde, saklanan listede olup hiç işlem yapmamış öteki adayın kararı 403 `proposal_not_approver` döner, niyeti silinir ve öneri `pending` kalır; aynı okuma başarısızsa niyet kalır ve 503 döner.
- [ ] AC-84 (zorunlu) — Öteki onaylayanın niyet yazımı kapıyla yarışınca onaylanan öneri yine uygulanır (panel ve olay yolu ayrı ayrı); hedef komut bir kez çağrılır ve hiçbir niyet satırı kaybolmaz.
- [ ] AC-85 (zorunlu) — `linkToContactId` ile onayda bağ yazılamazsa öneri `apply_failed` / `proposal_existing_link_failed` olarak saklanır, saklanan `AppliedTargetId` boştur ve kodu onaylayan ile `read-all` okuyucu görür. Zincirde oluşmuş hekim yoksa yeniden gönderilen önerinin `ResumeContactId`'si boştur ve öneri olağan `contact.create` gibi işler; varsa (§3.5.6) yeni öneriye geçer, yalnız o hekime bağ kurulur ve ikinci hekim oluşmaz.
- [ ] AC-86 (zorunlu) — DL-1'in üretim DI kaydıyla (testte sahte yokken) geçerli bir gönderim 503 `proposal_approver_unavailable` döner; öneri, kayıt kodu ve MOD-0023 örneği yazılmaz.
- [ ] AC-87 (zorunlu) — `link` ya da `link.accountId` taşımayan `contact.create` 400 `proposal_link_account_missing` döner. Kurum temsilciye görünmüyorsa, silinmişse, başka kiracıdaysa ya da verilen kimlik bekleyen bir kurum önerisininse 404 `proposal_target_not_found` döner. İki durumda da hiçbir şey yazılmaz.
- [ ] AC-88 (zorunlu) — `apply_failed` olan `contact.create` önerisinde (hekim yaratılamadı; hekim oluştu, bağ kurulamadı; panel dışı onay; aday olmayanın onayı) temsilcinin ayrıntı, liste ve bildirimindeki kod `proposal_apply_error`'dır ve yanıtında `appliedTargetId` yoktur. Aynı öneride onaylayan ve öneren olmayan `read-all` okuyucu saklanan kodu, karar veren bildiriminde gerçek kodu görür. Üçüncü hata yolu AC-91'dedir.
- [ ] AC-89 (zorunlu) — Uygulanamayan `contact.create` önerisinden yeniden gönderimin yanıtı, AC-88'deki dört nedenin hangisi olursa olsun aynıdır: tür `contact.create`'tir, `ResumeContactId`'ye özgü bağ engeli temsilciye dönmez ve aynı önceki öneriden ikinci açık gönderim 409 `proposal_pending_exists` alır.
- [ ] AC-90 (zorunlu) — `approve` kararında MOD-0023'e yorum gitmez; onaylayan metin yazmış olsa bile temsilcinin okuduğu tur geçmişinde yalnız sabit neden kodu vardır ve öneri yanıtında `decision.reason` yoktur.
- [ ] AC-91 (zorunlu) — Aynı kayıtlı hekim varken aynı gövdeyle açılan üç öneri (ikisinde onaylayan mükerrer gerekçesiyle yeni hekimi onaylar: hekim yaratılamadı; hekim oluştu, bağ kurulamadı. Üçüncüsünde var olan hekime bağ seçer, bağ kurulamadı) temsilcinin ayrıntı, liste, bildirim, tur geçmişi, `duplicate-check` ve yeniden gönderim yanıtlarında kimlik, öneri kodu ve zaman dışında alan alan aynıdır; aynı önceki öneriden ikinci açık gönderim üçünde de 409 alır ve onaylayanın mükerrer gerekçesi tur geçmişinde yoktur.
- [ ] AC-92 (zorunlu) — Önerideki kurumla bağı olmayan kayıtlı hekim, ad, uzmanlık ve şehir eşleşince onaylayanın listesinde görünür. Hekimin `CityRef`'i boşsa etkin bağlı kurumunun şehri, öneride şehir boşsa seçilen kurumun şehri kullanılır. Kendi şehri boş hekimin bağı başka şehirdeki kuruma geçince hekim hemen yeni şehirle bulunur, eski şehirle bulunmaz.
- [ ] AC-93 (zorunlu) — Öneren `approve` ya da `read-all` taşısa da kendi önerisini ayrıntıda, `mine` ve `all` listesinde `AccountContactProposalRepDto` ile alır; bu tipin (iç tipler dahil) alanları §3.9'daki izin listesine tam eşittir. `approve` taşıyan ama turda yeri olmayan kişi ayrıntıda 404 alır, `to-decide` listesinde satır görmez.
- [ ] AC-94 (zorunlu) — `GET /{id}/duplicates` yalnız açık turun saklanan adayına liste döner. Öneren `approve` ile 403 `proposal_self_decision`, turda yeri olmayan 404, önceki turun onaylayanı 403 `proposal_not_approver`, yalnız `read-all` taşıyan 403 alır; `read-all` okuyucunun ayrıntısında eşleşme listesi yoktur.
- [ ] AC-95 (zorunlu) — Öneri beklerken kurum silindiyse karar 404 `proposal_target_not_found`, hekim aynı kuruma aynı rolle bağlandıysa 409 `proposal_target_conflict` döner ve öneri `pending` kalır. Kurum kuru denetimden sonra silinirse öneri `apply_failed` / `proposal_target_not_found` olur ve hekim yaratılmaz. Hekim oluştuktan sonra, bağ yazılmadan süreç düşer ya da geçici hata çıkar ve kurum bu arada silinirse kurtarma `apply_failed` / `proposal_link_failed` yazar, `AppliedTargetId` o hekimdir ve başka kurumla yeniden gönderim ikinci hekim açmaz.
- [ ] AC-96 (zorunlu) — Kurum beklerken temsilcinin bölgesinden çıktıysa öneri uygulanır ve bağ kurulur; temsilcinin yanıtında `appliedTargetId` yoktur.
- [ ] AC-97 (zorunlu) — `previousProposalId` bekleyen, uygulanan, geri çekilen ya da başka türdeki öneriyi gösteriyorsa 409 `proposal_previous_not_resendable`, başkasının önerisini gösteriyorsa 404 döner ve hiçbir şey yazılmaz. Hazır hekim karardan önce silindiyse öneri olağan `contact.create` olarak uygulanır; hekim oluştuktan sonra süreç düşerse kurtarma o yeni hekimin bağından sürer ve `AppliedTargetId` yeni hekimdir.
- [ ] AC-98 (zorunlu) — Hazır hekimle yeniden gönderimde ya da ülkesi beklerken değişen kayıtta ülkeler farklı ve temsilcinin nedeni boşsa karar 400 `proposal_cross_country_reason_required` döner; onaylayanın `crossCountryReason`'ıyla bağ bu nedenle kurulur.
- [ ] AC-99 (zorunlu) — `linkToContactId` ile seçilen hekimin ülkesi kurumunkinden farklıysa onaylayanın `crossCountryReason`'ı bağa yazılır; nedensiz karar 400 alır ve öneri `pending` kalır.
- [ ] AC-100 (zorunlu) — Adı eşleşen ama şehri ya da uzmanlığı bilinmeyen kayıt onaylayana zayıf eşleşme olarak görünür, `linkToContactId` ile seçilebilir ve gerekçe ister; temsilciye gönderimde, ayrıntıda ve listede uyarı üretmez. İkisi de biliniyor ve biri farklıysa kayıt ad ve şehir yolundan eşleşmez; öteki yollar ayrıca çalışır: uzmanlığı farklı ama telefonu aynı hekim de, kendi şehri farklı ama önerideki kurumda etkin bağı olan aynı adlı ve uzmanlıklı hekim de listededir.
- [ ] AC-101 (zorunlu) — Bir ad, telefon ya da e-posta anahtarında 200'den, kurum adında 500'den çok aday varsa onaylayan `duplicateCheckIncomplete: true` görür ve gerekçesiz onaylayamaz; temsilcinin yanıtında bu bilgi yoktur. Aynı adlı 269 kurumda denetim tamdır.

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
| S-41 | Bağlamı bir denetleyicide kurmak ya da kurucuyu dışarı açmak | `Only_applier_creates_apply_context` | AC-42 |
| S-42 | Referans sarmalayıcısını kaldırmak | `Apply_without_identity_uses_real_handlers` | AC-43 |
| S-43 | Yaratma handler'ında `PlannedTargetId`'yi yok saymak | `Crash_after_create_does_not_duplicate` (kurum, hekim, bağ ayrı satır) | AC-44 |
| S-44 | Geçici hatada `apply_failed` yazmak | `Transient_failure_stays_applying` | AC-45 |
| S-45 | Niyetleri tek alana indirmek | `Second_approver_does_not_erase_first_intent` | AC-46 |
| S-46 | Sonucu bilinmeyen çağrıda niyeti silmek | `Unknown_outcome_keeps_intent` | AC-46 |
| S-47 | Karar ucunda aday listesi denetimini kaldırmak | `Non_approver_is_403` | AC-17 |
| S-48 | Karar ucunda kendi önerisi denetimini kaldırmak | `Self_decision_is_403` | AC-17 |
| S-49 | Sonuç yolunda aday listesi denetimini kaldırmak | `Delegated_approval_is_not_applied` | AC-47 |
| S-50 | Platform'da aday uyuşmazlığı denetimini kaldırmak | `Source_start_refuses_ignored_candidates` | AC-48 |
| S-51 | `timed-out` dalını kaldırmak | `Closed_rounds_close_proposal` (iki sonuç ayrı satır) | AC-49 |
| S-52 | Okumada neden tamamlamayı kaldırmak | `Outside_rejection_reason_is_completed_on_read` | AC-50 |
| S-53 | Hata tablosundan bir satırı silmek | `Every_source_error_maps_to_proposal_code` | AC-51 |
| S-54 | Yeniden gönderimde hekimi yeniden yaratmak | `Link_retry_reuses_contact` | AC-52 |
| S-55 | `app.js`'te eylemsiz `deeplink` dalını kaldırmak | `deeplink task without actions draws one open button` | AC-53 |
| S-56 | Uzlaştırmada aktörü HTTP'den almak ya da sonuç komutunu okuma kapsamında göndermek | `Reader_is_never_audit_actor` (hedef kaydı ve öneri kaydı ayrı satır) | AC-54 |
| S-57 | Görünmeyen telefon eşleşmesinde temsilciyi uyarmak ya da `duplicateSuspected`'i `DuplicateHits`'ten türetmek | `Hidden_phone_match_is_silent_for_rep` (gönderim, ayrıntı ve liste ayrı satır) | AC-55 |
| S-58 | İstek sınırını kaldırmak | `Duplicate_check_is_rate_limited` | AC-55 |
| S-59 | Silme işinden bir alanı çıkarmak | `Redaction_leaves_no_values` (§3.11 "Silinir" sütunundaki her alan ayrı satır) | AC-56 |
| S-60 | Görev başlığına telefon eklemek | `Work_item_carries_only_the_name` | AC-57 |
| S-61 | `PhoneKey` indeksini kaldırmak | `Duplicate_lookup_uses_index` (sorgu planı) | AC-58 |
| S-62 | Başlatmada her seferinde yeni anahtar üretmek | `Lost_start_reply_creates_one_round` | AC-59 |
| S-63 | Ülke farkı denetimini kaldırmak | `Cross_country_link_requires_reason` | AC-60 |
| S-64 | Auth iç ucunda kiracı ya da etkinlik süzgecini kaldırmak | `Role_users_are_tenant_scoped_and_active` (iki ayrı satır) | AC-61 |
| S-65 | Tür başına alan kuralını kaldırmak | `Each_kind_requires_its_own_target_fields` | AC-62 |
| S-66 | Çözücüde boş pozisyonda durmak | `Empty_seat_is_skipped` | AC-10 |
| S-67 | Tekil kısmi indeksi kaldırmak | `Two_parallel_submissions_write_one` | AC-7 |
| S-68 | Niyet yazımında `UpdatedBy`'ı onaylayan yapmak | `Approver_can_decide_after_writing_intent` | AC-63 |
| S-69 | Okuma kapısını bir yoldan kaldırmak | `Source_instance_is_hidden_from_other_reader` (altı yol ayrı satır; gerçek anahtarlı temsilci token'ı) | AC-64 |
| S-70 | Kapıyı `inline` örnekte de çalıştırmak | `Inline_instance_reads_are_unchanged` | AC-64 |
| S-71 | Kapıdan başlatanı ya da karar vermiş kişiyi çıkarmak | `Starter_and_decider_still_see_source_instance` (iki satır) | AC-64 |
| S-72 | Boş `by-objects` cevabını "tur yok" saymak | `Reconcile_by_outside_reader_changes_nothing` | AC-65 |
| S-73 | "Açık görev yok" cevabında niyeti silmek | `Retry_after_lost_reply_applies_own_decision` | AC-66 |
| S-74 | Yaratma hatasından sonra `PlannedTargetId` okumasını kaldırmak | `Losing_worker_never_reports_failure` (kurum, hekim, bağ ayrı satır) | AC-67 |
| S-75 | Karşılaştırmada ham değer kullanmak | `Upper_case_email_change_recovers_as_applied` | AC-67 |
| S-76 | Kurtarma işinden `applying` dalını kaldırmak | `Unread_applying_proposal_is_completed_by_job` | AC-68 |
| S-77 | Kurtarma işinden `submitting` süresini kaldırmak | `Expired_submitting_releases_target` | AC-68 |
| S-78 | Yinelemede onaylayanı yeniden çözmek | `Replay_uses_stored_candidates` | AC-69 |
| S-79 | Yinelemede 4xx'i doğrudan `not_sent` yapmak | `Refused_replay_keeps_opened_round` | AC-69 |
| S-80 | Aday okumasında `submitting` düzeltmesini kaldırmak | `Approver_open_promotes_submitting` | AC-69 |
| S-81 | Bilinmeyen karar vereni aday dışı saymak | `Unreadable_approver_defers_outcome` | AC-70 |
| S-82 | Tek adım denetimini kaldırmak | `Source_start_requires_single_step` | AC-71 |
| S-83 | Kapatma ucunda `manage` ya da neden denetimini kaldırmak | `Close_requires_manage_and_reason` (iki satır) | AC-72 |
| S-84 | Sonuç yolunda açık tur eşleşmesini kaldırmak | `Old_round_outcome_never_changes_proposal` (kapatma ve yönlendirme ayrı satır) | AC-72, AC-73 |
| S-85 | Yönlendirme hedefinden bir dışlamayı kaldırmak | `Reassign_refuses_rep_self_and_outsider` (üç satır) | AC-73 |
| S-86 | `dismiss-task`'ı açık turda da çalıştırmak | `Dismiss_clears_only_leftover_task` (kapanmış, yönlendirilmiş ve sahipsiz yeni tur ayrı satır) | AC-74 |
| S-87 | Depolardan birinin anahtar yazımını kaldırmak | `Duplicate_key_follows_every_write` (iki kayıt türü × ekleme, güncelleme, silme, yazım hatası) | AC-75 |
| S-88 | Gece turunu kaldırmak | `Raw_loaded_record_is_found_after_full_pass` | AC-75 |
| S-89 | "Hazır" işaretini yok saymak | `Incomplete_key_set_is_shown_to_approver` | AC-76 |
| S-90 | Ret nedenini niyete yazmamak | `Event_first_rejection_keeps_reason` | AC-77 |
| S-91 | `linkToContactId` varken hekim yaratmak | `Link_decision_creates_no_contact` (panel, olay ve kurtarma işi ayrı satır) | AC-78 |
| S-92 | Bağlanacak hekimde eşleşme denetimini kaldırmak | `Link_target_must_be_a_match` | AC-78 |
| S-93 | Temsilci yanıtına "kayıtlı hekim var" bilgisi koymak | `Rep_never_learns_existing_contact_before_decision` | AC-78 |
| S-94 | Uygulamada ülke farkı nedenini düşürmek | `Cross_country_link_is_created_with_reason` | AC-79 |
| S-95 | Bildirime telefon eklemek | `Notification_carries_only_the_name` | AC-80 |
| S-96 | Referans sarmalayıcısını okuyucu arayüzleri olmadan kaydetmek | `Reference_readers_resolve_with_wrapper` | AC-81 |
| S-97 | Olay öne geçince panele 409 dönmek | `Approver_whose_decision_won_gets_200` | AC-18 |
| S-98 | Silme süresini `UpdatedAt`'e bağlamak | `Late_reason_does_not_extend_retention` | AC-56 |
| S-99 | Silme komutunu bütün parti için ilk satırın kiracısında koşturmak | `Redaction_audits_each_tenant_separately` | AC-82 |
| S-100 | Kurtarma işinde kapsamı kiracıya sabitlemeyi kaldırmak | `Recovery_runs_in_each_tenant_scope` | AC-82 |
| S-101 | Onarım işinde kapsamı kiracıya sabitlemeyi kaldırmak | `Key_repair_writes_rows_per_tenant` | AC-75 |
| S-102 | Atama dışı kalan adayın boş tur cevabını "sonuç okunamadı" saymak | `Candidate_left_out_of_assignment_gets_403` (devir ve yükseltme ayrı satır) | AC-83 |
| S-103 | Yönlendirilmiş turda temsilcinin boş cevabını "tur yok" saymak | `Rep_read_after_reassign_changes_nothing` | AC-65 |
| S-104 | Kapı kaybında yeniden okuma ve denemeyi kaldırmak | `Intent_written_meanwhile_does_not_lose_the_approval` (panel ve olay ayrı satır) | AC-84 |
| S-105 | Niyet yazımında `Version` artışını kaldırmak | `Intent_survives_concurrent_full_write` | AC-84 |
| S-106 | Artık görevi yalnız öneride kayıtlı turlarda aramak | `Dismiss_clears_orphan_new_round` | AC-74 |
| S-107 | `dismiss-task` reddini yorumsuz göndermek | `Dismiss_rejects_with_fixed_comment` | AC-74 |
| S-108 | Bağ yazılamayınca `AppliedTargetId`'ye var olan hekimi yazmak | `Failed_existing_link_leaves_no_target_to_resume` | AC-85 |
| S-109 | Bu yolda `proposal_link_failed` kodunu saklamak | `Failed_existing_link_has_its_own_stored_code` | AC-85 |
| S-110 | Üretim kaydına boş aday listesi dönen bir çözücü koymak | `Slice_one_production_registration_refuses_submission` | AC-86 |
| S-111 | Yeni hekimde kurum zorunluluğunu kaldırmak | `New_contact_requires_institution` (`link` yok ve `accountId` boş ayrı satır) | AC-87 |
| S-112 | Önerideki kurumun varlık ve görünürlük denetimini kaldırmak | `New_contact_institution_must_be_visible_record` (görünmeyen, silinmiş, başka kiracı, bekleyen öneri kimliği ayrı satır) | AC-87 |
| S-113 | Temsilci görünümünde saklanan hata kodunu döndürmek | `Rep_sees_one_code_for_every_failed_new_contact` (AC-88'deki dört neden × ayrıntı, liste, bildirim) | AC-88 |
| S-114 | Temsilci yanıtına `apply_failed` iken `appliedTargetId` koymak | `Failed_new_contact_returns_no_target_id_to_rep` | AC-88 |
| S-115 | Genel kodu onaylayana ve `read-all` okuyucuya da döndürmek | `Approver_and_read_all_see_stored_failure` (ayrıntı ve karar veren bildirimi ayrı satır) | AC-88 |
| S-116 | Yeniden gönderimde türü `account-contact.create` yapmak | `Resubmission_keeps_new_contact_kind` | AC-89 |
| S-117 | `ResumeContactId`'nin bağ engelini gönderimde temsilciye döndürmek | `Resume_link_obstacle_is_shown_only_to_approver` | AC-89 |
| S-118 | Yeniden gönderimde `PendingKey`'i yalnız `ResumeContactId` doluyken yazmak | `Second_open_resubmission_is_refused_for_every_reason` | AC-89 |
| S-119 | Onay metnini MOD-0023 yorumuna koymak | `Approval_sends_no_comment_to_workflow` | AC-90 |
| S-120 | Temsilci yanıt tipine `appliedAs` ya da `linkToContactId` eklemek | `Failed_existing_link_is_indistinguishable_for_rep` (yanıtlar alan alan karşılaştırılır) | AC-91 |
| S-121 | Temsilcinin önerisinden doğan bağsız hekimi onun uyarısında saymak | `Own_unlinked_contact_does_not_change_rep_warning` (gönderim ve `duplicate-check` ayrı satır) | AC-91 |
| S-122 | Hekim aramasını önerideki kurumla sınırlamak | `Contact_match_is_not_limited_to_proposed_institution` | AC-92 |
| S-123 | `approve` taşıyan önerene tam görünüm döndürmek | `Proposer_with_approve_still_gets_rep_view` | AC-93 |
| S-124 | `read-all` taşıyan önerene kendi satırında tam görünüm döndürmek | `Proposer_with_read_all_still_gets_rep_view` (ayrıntı ve `all` ayrı satır) | AC-93 |
| S-125 | Temsilci yanıt tipine ya da iç tipine alan eklemek (ör. yönetici nedeni) | `Rep_view_type_equals_allow_list` (tip düzeyinde) | AC-93 |
| S-126 | Ayrıntıyı yalnız `approve` anahtarıyla açmak | `Approve_key_alone_opens_no_proposal` | AC-93 |
| S-127 | Eşleşme ucunda öneren denetimini kaldırmak | `Proposer_never_reads_matches` | AC-94 |
| S-128 | Eşleşme ucunda aday denetimini kaldırmak ya da listeyi `read-all` ayrıntısına koymak | `Matches_are_only_for_open_round_candidate` (üç rol ayrı satır) | AC-94 |
| S-129 | Yönetici uçlarında öneren denetimini kaldırmak | `Proposer_cannot_manage_own_proposal` (üç uç ayrı satır) | AC-72 |
| S-130 | Kapıdan sonra kurumu yeniden okumayı kaldırmak | `Deleted_institution_creates_no_contact` | AC-95 |
| S-131 | Kuru denetimde kurum ya da bağ okumasını atlamak | `Decision_dry_run_sees_changes_made_while_waiting` (iki satır) | AC-95 |
| S-132 | `appliedTargetId`'yi görünürlüğe bakmadan döndürmek | `Moved_institution_hides_target_id_from_rep` | AC-96 |
| S-133 | Önceki önerinin durum ve tür denetimini kaldırmak | `Only_ended_same_kind_proposal_can_be_resent` (dört satır) | AC-97 |
| S-134 | Karar anında hazır hekimin silinmiş olduğuna bakmamak; kapı yazımında `ResumeContactId`'yi boşaltmamak | `Deleted_resume_contact_falls_back_to_create` (panel kararı, olay yolu ve hekimden sonra düşen süreç ayrı satır) | AC-97 |
| S-135 | `ResumeContactId`'yi reddedilen ara öneriden devralmamak | `Third_try_after_rejection_reuses_contact` | AC-52 |
| S-136 | Onaylayanın ülke farkı nedenini uygulamada düşürmek | `Approver_country_reason_reaches_resumed_link` | AC-98 |
| S-137 | `linkToContactId` kararında ülke farkı nedenini yok saymak | `Approver_country_reason_reaches_existing_link` | AC-99 |
| S-138 | Hekimin şehrini yalnız kendi `CityRef`'inden almak | `Contact_without_city_matches_by_institution_city` | AC-92 |
| S-139 | Şehirsiz öneride seçilen kurumun şehrini kullanmamak | `Proposal_without_city_uses_chosen_institution_city` | AC-92 |
| S-140 | Bilinmeyen şehri ya da uzmanlığı "farklı" saymak | `Unknown_city_or_specialty_is_a_weak_match` (iki satır) | AC-100 |
| S-141 | Zayıf eşleşmede temsilciyi uyarmak ya da `duplicateSuspected`'i `DuplicateHits`'ten türetmek | `Weak_match_is_silent_for_rep` (gönderim, ayrıntı ve liste ayrı satır) | AC-100 |
| S-142 | Üst sınır aşılınca listeyi sessizce kesmek | `Candidate_cap_marks_check_incomplete` (201 ad adayı ve 501 kurum adı adayı ayrı satır) | AC-101 |
| S-143 | Mükerrer gerekçesini MOD-0023 yorumuna koymak | `Override_reason_never_reaches_workflow` | AC-91 |
| S-144 | Kurtarmada hekim oluşmuşken kurumu okuma adımına dönmek | `Deleted_institution_after_contact_creation_is_link_failure` (süreç düşmesi ve geçici hata ayrı satır) | AC-95 |
| S-145 | Var olan hekime bağ düşünce önerinin kendi `ResumeContactId`'sini yeni öneriye taşımamak | `Failed_existing_link_keeps_earlier_resume_contact` | AC-85 |
| S-146 | Farklı şehir ya da uzmanlıkta öteki eşleşme yollarını da kapatmak | `Phone_or_institution_link_still_matches` (telefon ve kurum bağı ayrı satır) | AC-100 |
| S-147 | Farklı şehri ya da uzmanlığı zayıf eşleşme saymak | `Different_city_or_specialty_is_no_name_match` (iki satır) | AC-100 |
| S-148 | Hekimin şehrini anahtar satırına yazıp oradan okumak | `Moved_link_is_matched_by_new_city` | AC-92 |
| S-149 | Geri çekmede sahiplik denetimini kaldırmak | `Withdraw_of_another_reps_proposal_is_404` | AC-8 |
| S-150 | `previousProposalId`'de sahiplik denetimini kaldırmak | `Previous_proposal_of_another_rep_is_404` | AC-97, AC-52 |
| S-151 | Hazır hekimde ya da ülkesi beklerken değişen kayıtta karar anındaki ülke farkı denetimini kaldırmak | `Decision_without_country_reason_stays_pending` (iki satır) | AC-98 |
| S-152 | `linkToContactId` kararında ülke farkı denetimini kaldırmak | `Existing_link_without_country_reason_stays_pending` | AC-99 |
| S-153 | Yalnız zayıf eşleşme varken gerekçe istememek | `Weak_match_requires_override_reason` | AC-100 |
| S-154 | Kurum adında sınırı 200'e indirmek | `Institution_name_with_269_candidates_is_complete` | AC-101 |
| S-155 | Sayfada `?id=` parametresini okumamak | `Proposal_link_opens_its_quick_view` | AC-30 |
| S-156 | `ResumeContactId`'yi zincir yerine yalnız gösterilen öneriden okumak | `Resend_from_older_attempt_reuses_chain_contact` (P0 reddedildi, P1'de hekim oluştu, P0'dan gönderim) | AC-52 |
| S-157 | `PendingKey`'e zincirin kökü yerine gösterilen önerinin kimliğini yazmak | `One_open_attempt_per_chain` (kurum ve hekim ayrı satır) | AC-52 |
| S-158 | Zincirde uygulanmış öneri olduğuna bakmamak | `Applied_chain_cannot_be_resent` (kurum ve hekim ayrı satır) | AC-52 |
| S-159 | Öneri yazıldıktan sonraki ikinci zincir okumasını silmek | `Chain_change_before_the_write_is_seen` (üç satır: araya `applied` girer → 409, tur yok — kurum ve hekim ayrı; araya `proposal_link_failed` girer → aynı hekim) | AC-52 |
| S-160 | AC-85 durumunda zincir yerine gösterilen önerinin alanını okumak | `Resend_after_existing_link_failure_reuses_chain_contact` (P1'de var olan hekime bağ düştü, P2'de hekim oluşup bağ düştü, P1'den gönderim → P2'nin hekimi) | AC-85 |
| S-161 | Zincir okunamayınca turu yine başlatmak; yinelemede zinciri okumadan başlatmak (iki ayrı koşu) | `Unread_chain_never_starts_a_round` (iki satır: okuma hatası → 503, yineleme aynı hekim; öneri yazıldıktan sonra düşen süreç → yineleme aynı hekim) | AC-52 |
| S-162 | İkinci okumayı ve 409'unu öteki türlere de uygulamak | `Applied_update_does_not_block_resend` | AC-52 |

### 17.2 Diğer testler

- Entegrasyon (Mongo): indeksler, eşzamanlı iki karar, olay + uzlaştırma ikilisi, iki çalışanlı devralma.
- MOD-0023 okumalarının var olan testleri (`WorkflowCrossServiceTests.cs`, `WorkflowRetentionReadMongoTests.cs`) bu pakette değiştirilmeden yeşil kalır.
- DL-6, MOD-0023-FU06'nın DL-1…DL-5 dilimleri main'e girdikten sonra S-69, S-70 ve S-71'i onun üzerinde koşar (§7, OD-21).
- Platform (OD-2): onaylayan okumasının üç basamağı, kiracı uyuşmazlığında kimse dönmemesi, başkasının koltuğu için
  `platform.organization-seats.read` kuralı (`OrganizationLineManagers.cs:30-49` emsali).
- Mimari: her uçta `[HasPermission]`; AUD-001 defterinde CRM `Debt` sayısı değişmez, yeni komutlar borca girmez.
- Web: `verify_datatable_page.py`, sayfa kaynaklarının 7 dilde anahtar eşitliği, sayfa yardımı defteri; ortak anahtar eklenirse `resx-check`.
- AC-58 veri kümesinde hekimlerin `CityRef`'i boştur ve en az bir ad anahtarında 72 hekim, bir kurum adında 269 kurum vardır (§3.6 ölçümleri).
- AC-58 veri kümesi üretilmiş (sentetik) kayıttır; gerçek hekim verisi teste konmaz.

### 17.3 Canlı E4 denetimi

- **E-0 (salt okuma; DL-2 kodundan önce, DL-1'i bekletmez):** canlı kiracıda temsilcilerin birincil koltuğu, yönetici zinciri, tüzel kişiliklerin
  kök birim yöneticisi ve Admin rol sahipleri sayılır; §3.3 algoritmasının her temsilci için hangi basamakta sonuç
  verdiği sahibe raporlanır.
- **E-1:** test temsilcisi hekim önerir → bölge yöneticisinin Work Center'ında görev → ret (neden) → temsilci bildirimi;
  yeniden gönder → onay → hekim CRM'de, öneri `applied`.
- **E-2:** onaylayanın bölge kapsamı dışındaki bir hekimde değişiklik önerisi onaylanır ve uygulanır (§3.5.3).
- **E-3 (canlıya çıkış koşulu):** Platform sürümü çıktıktan sonra, CRM öneri uçları açılmadan önce ikinci bir temsilci
  token'ıyla AC-64'ün yolları canlıda ölçülür. Biri bile sızdırırsa CRM çıkmaz. O anda canlıda hiç `source` örneği yoktur;
  boş liste tek başına kanıt sayılmaz. Canlıya test kaydı yazdığı için sahibin izniyle koşulur. Adımlar:
  1. **Hazırlık.** Kiracı yöneticisi tek adımlı, kendi adayı olmayan `TEST-SOURCE-GATE` şablonunu yayımlar. Üç test kullanıcısı:
     A (başlatan), B (aday), C (ikinci temsilci). C `platform.workflow.instances.view` ve `esign.signatures.sign` taşır; `definitions.manage`
     taşımaz.
  2. **Örnek.** A, MOD-0023 başlatma ucunu `DecisionSurface = source`, nesne türü `test.source-gate`, aday B ve uydurma başlıkla
     ("E-3 Test · Uydurma Hekim") çağırır. Gerçek hekim adı kullanılmaz. Kapı nesne türüne bakmadığı için sonuç CRM için de geçerlidir.
  3. **Karşı ölçüm.** A ve B, AC-64'ün bütün yollarında örneği ve başlığı görür (e-imza konusu, imza kaydı oluşturmayan `GET api/v1/esign/policy/effective` ucuyla
     okunur; A ve B'de de `esign.signatures.sign` bulunur). Görmezlerse ölçüm geçersizdir ve sonuç yazılmaz.
  4. **Ölçüm.** C aynı yolları okur: listelerde yok, tekilde ve geçmişte 404, `by-objects` boş, e-imza konusu "bulunamadı". 403
     görülürse C'nin anahtarı eksiktir, ölçüm geçersizdir.
  5. **Kapatma.** B görevi "E-3 ölçümü bitti" yorumuyla reddeder, C geçmişi bir kez daha okur (404), şablon kullanımdan kaldırılır.
     Adım yanıtları (token'sız) kanıt olarak saklanır.
- **E-4:** CRM yöneticisi bekleyen test önerisini yönlendirir, yeni onaylayan karar verir; ikinci öneriyi kapatır.
- **E-5 (hibe koşulu, canlıya çıkış koşulu değil):** genel iptal ucunun başlatan kuralı canlıya girince, `platform.workflow.tasks.cancel`
  taşıyan ama `definitions.manage` taşımayan test kullanıcısı başkasının başlattığı `inline` test görevini iptal etmeyi dener:
  403 döner ve görev açık kalır. Karşı ölçüm: kendi başlattığı görevi iptal edebilir. Bu ölçülmeden temsilci rolüne anahtar
  verilmez (§3.4.2).

## 18. Ready-for-dev Checklist

Onay satırı paket sürümüne verilir, dilime değil. Bu yüzden ilk onay satırının notuna **"yalnız DL-1 ve DL-6"** yazılır. Öteki
dilimler, §18.2'deki koşulu kapanınca notu o dilimi sayan yeni bir onay satırıyla açılır.

**Bu sınırı araç ölçmez.** `scripts/prompt_gate.py` yalnız dilimin tabloda olduğuna, `scripts/pack_approval.py` yalnız `whole_pack` işaretine
bakar; izni gelmemiş DL-2 iş metni bu iki denetimden geçer. Bu yüzden kule her iş metninden önce onay satırının notunu okur. §18.2'de bir
kutu işaretlenince paketin özeti değişir; yeni onay satırı yeni sürüme verilir. Aracın bunu denetlemesi ayrı iştir (§20).

### 18.1 İlk onay için (yalnız DL-1 ve DL-6)

- [x] OD-1, OD-2, OD-3 karara bağlandı; A-6 kapandı (yön: sahip kararı crm-dcr-od-01, 2026-12-21; uygulayıcı: Work Center sahibinin cevabı, 2026-12-23). OD-1 kuralı §3.3'te algoritma olarak yazılıdır.
- [x] OD-11 karara bağlandı (sahip kararı, 2026-12-23).
- [x] OD-17, OD-18, OD-19 karara bağlandı (sahip kararları, 2026-12-25).
- [x] OD-21 ve OD-22 karara bağlandı; uygulanamayan yeni hekim önerisinin temsilciye görünümü (§3.5.8) ve e-imza kaydındaki ad (§3.11) kararları yazıldı (sahip kararları, 2026-12-26).
- [ ] OD-5 (DL-1): Auth sahibinin dört katalog satırı için XMC-001 izni yazılı. Koşullu cevap alındı (2026-12-23): satırların adı ve kapsamı §3.10'da yazılıdır; izin, Auth sahibinin paketi onaylamasıyla geçerli olur. Dosyalar §5'te adıyla yazılıdır.
- [ ] Work Center sahibi paketi onayladı (DL-6; §3.4.1).
- [x] `status: ready-for-dev` — sahip kararı, 2026-12-28 (Beste: «geçir»). Kod izni ayrıdır; onay satırından sonra sahip verir, künyede `runtime_code_allowed: false` kalır.
- [ ] CT-APR-02 bağımsız inceleme UYGUN (önceki sürüm 4ebff7fb UYGUN; bu sürüm için yeniden).
- [ ] CT-APR-01 onay satırı (yüksek risk, yazandan farklı onaylayan); notu "yalnız DL-1 ve DL-6".
- [ ] `verify_module_id.py --check-id MOD-0149-FU03 --parent MOD-0149` yeniden 0; `pack_readiness.py` 0 ENGEL.

### 18.2 Dilim başlamadan önce

- [ ] DL-6: MOD-0023-FU06'nın DL-1…DL-5 dilimleri main'de (sıra kararı kapandı, OD-21; gecikirse DL-6 bekler; §7).
- [ ] DL-7: OD-13 izni yazılı (Web "Aç" düğmesi).
- [ ] DL-2: DL-6 kabul edildi (DL-7 beklenmez); OD-12 (Auth iç okuma ucu) ve OD-20 (Auth beşinci satır `manage`) izinleri yazılı; E-0 ölçümü sahibe raporlandı.
- [ ] DL-3 ve DL-4: ayrı izin yok; DL-2'ye dayandıkları için onun koşullarını beklerler.
- [ ] DL-5: Web ekranı için mockup sorusu soruldu ve cevabı yazıldı (OD-7).

### 18.3 Kod onayının koşulu olmayanlar

- [ ] E-3 canlı okuma kapısı ölçümü (canlıya çıkış koşulu).
- [ ] E-5 iptal ölçümü (temsilciye iptal anahtarı hibesinin koşulu).
- [ ] DL-7 ("Aç" düğmesi) canlıda (canlıya çıkış koşulu; OD-23, sahip kararı 2026-12-27). Kodu ve ilk onayı bekletmez.
- [ ] DL-5 (düğmenin açtığı sayfa) DL-7 ile birlikte canlıda (canlıya çıkış koşulu; OD-23'ün gereği, CT uygulaması). Kodu ve ilk onayı bekletmez.
- [ ] Mobil sözleşme mobil ekibe iletildi (iletim sahibin kararı).

### 18.4 İnceleme turu 4 kapanışı

Kayıt: `docs/records/reviews/MOD-0149-FU03/2026-12-26-8cbb4448.md` (KOŞULLU). Kapanışı bağımsız inceleme ölçer.

| Bulgu | Nerede kapandı | Ölçen |
|---|---|---|
| F-13 şehirsiz hekim bulunmuyor | §3.6 (şehir anahtarı, zayıf eşleşme, üst sınır) | AC-92, AC-100, AC-101 |
| F-14 öneren eşleşmeleri görebilir | §3.9, §3.9.1 | AC-93, AC-94, AC-72 |
| F-15 yanıt tipi yasak listesiyle tanımlı | §3.9 izin listesi | AC-93 |
| F-16 `PreviousProposalId` kuralı yok | §3.2, §3.5.6, §12 | AC-97, AC-52 |
| F-17 beklerken kurum silinir ya da bölgeden çıkar | §3.5.9, §13 | AC-95, AC-96 |
| F-18 ülke farkı nedeni verilemiyor | §3.5.7, §3.11, §4.1, §12 | AC-98, AC-99, AC-56 |
| F-19 DL-3 kanıtı DL-4'e muhtaç | üçüncü hata ve mükerrer gerekçesi AC-91'e (DL-4) taşındı | AC-88…AC-91 |
| F-20 dilim sınırını araç ölçmüyor | §18, §20 | belge kuralı |
| F-21 DL-6'nın başı ve sonu belirsiz | §7, DL-6 / DL-7 ayrımı, OD-23 | §18.2 |
| F-22 iki kod istisnası | istisna kaldırıldı, §3.5.8 | AC-88, AC-89 |
| F-23 e-imza açık listesi eksik | §3.11, §20 | kabul edilen risk |

### 18.5 İnceleme turu 5 kapanışı

Kayıt: `docs/records/reviews/MOD-0149-FU03/2026-12-28-e74e9fd1.md` (KOŞULLU). Kapanışı bağımsız inceleme ölçer.

| Bulgu | Nerede kapandı | Ölçen |
|---|---|---|
| F-24 temsilciye dönen uyarının kaynağı yazılmamış | §4.1 (`DuplicateSuspected`), §3.6, §3.5.8, §3.9 | AC-55, AC-100; S-57, S-141 |
| F-25 önceki denemeden doğan hekim iki köşede taşınmıyor | §3.5.9, §3.5.2, §3.5.6, §3.5.7, §13 | AC-95, AC-85; S-144, S-145 |
| F-26 eşleşmeme kuralı öteki yollarla çelişiyor | §3.6 | AC-100; S-146, S-147 |
| F-27 şehir anahtarı iki türlü yazılı | §3.6 (`CityKey` şemadan çıktı), §17.2 | AC-92, AC-58; S-148 |
| F-28 düğmenin açtığı sayfa canlıya çıkış koşulu değil | §7, §18.3, dağıtım kuralı, dilim tablosu, OD-23 (CT uygulaması) | §18.3 |
| F-29 kabul kollarını kıran sabotaj yok | §17.1, dilim tablosu | S-149…S-153 |

CT eki (bulgu dışı): kurum adında aday sınırı 500 (S-154) ve "Aç" bağlantısının doğru öneriyi açması (S-155).

### 18.6 İnceleme turu 6 kapanışı

Kayıt: `docs/records/reviews/MOD-0149-FU03/2026-12-28-b0c4aa82.md` (KOŞULLU, üç düşük). Kapanışı bağımsız inceleme ölçer.

| Bulgu | Nerede kapandı | Ölçen |
|---|---|---|
| F-30 eski öneriden yeniden gönderim hekimi taşımıyor | §3.2 (deneme zinciri), §3.5.6, §3.5.8, §4.1 (`ChainRootId`, `PendingKey`), §12 | AC-52; S-156…S-158 |
| F-31 beklerken silinen hazır hekimin kurtarması iki türlü yazılı | §3.5.6 (kapı yazımı alanı boşaltır), §3.5.2 | AC-97; S-134 |
| F-32 gönderimdeki 409'un koşulu iki türlü yazılı | §3.6, §12, AC-25 | AC-25; S-57, S-141 |

CT uygulaması (sahip kararı değil): zincirde tek açık öneri ve uygulanmış zincirin yeniden gönderilememesi, `account.create` için de geçerlidir;
gerekçe aynıdır, yoksa aynı kurum iki kez açılabilir.

### 18.7 İnceleme turu 7 kapanışı

Kayıt: `docs/records/reviews/MOD-0149-FU03/2026-12-28-7d6c7a57.md` (KOŞULLU, iki düşük). Kapanışı bağımsız inceleme ölçer.

| Bulgu | Nerede kapandı | Ölçen |
|---|---|---|
| F-33 AC-85 zincir kuralıyla çelişiyor | AC-85 | AC-85; S-160 |
| F-34 zincirin okunması ile önerinin yazılması arası korunmuyor | §3.2 (ikinci okuma), §3.5.6 | AC-52; S-159 |

### 18.8 İnceleme turu 8 kapanışı

Kayıt: `docs/records/reviews/MOD-0149-FU03/2026-12-28-7b9e276c.md` (KOŞULLU, üç düşük). Kapanışı bağımsız inceleme ölçer.

| Bulgu | Nerede kapandı | Ölçen |
|---|---|---|
| F-35 ikinci okumanın türü yazılı değil, kurum ayrı ölçülmüyor | §3.2 | AC-52; S-159 (kurum satırı), S-162 |
| F-36 okuma hatası ve yarıda düşen süreç eksik | §3.2 (Yineleme, 503 kodu), §13 | AC-52; S-161 |
| F-37 test satırı yanlış dilimde | S-156 bölündü, dilim tablosu | S-160 (DL-4) |

## 19. Implementation Notes

- **Ölçülen emsaller.** Onaylayan okuması ve aday listesi: ön sipariş (`PreOrderApprovalService.ApproversOfAsync` ve `Requirement`,
  `PreOrderClients.cs:190-258`). Tur / karar / görevler ayrılığı / Work Center yorumunun geçmişten okunması: CRM genel onay
  akışı (`WorkflowApprovalFlow`: `SubmitAsync`, `DecideAsync`, `FillReturnCommentsAsync`). Olay yönlendirmesi: `ClaimWorkflowOutcomeConsumer.cs:14-33`.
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
  sahip cevapları A-1…A-5, A-6 cevabı 2026-12-23, ek kararlar 2026-12-24, 2026-12-25, 2026-12-26 ve 2026-12-27).

## 20. Follow-up Items

- Bekleyen öneriye dayanan öneri (önce kurum, sonra o kuruma hekim) — takip paketi. O gelene kadar temsilci yeni kurumun
  onayını bekler, sonra hekimi önerir (OD-22).
- Web'de temsilcinin öneri açması — takip paketi.
- Mobil anlık bildirim (OD-9) — Platform bildirim kanalı gelince.
- Kişi ve bağ komutlarının denetim borcundan çıkarılması — AUD-001 ayrı işi.
- Hekim ve bağ kaydına sürüm ve koşullu yazım (§3.5.4 kalan risk) — MOD-0150 takip paketi.
- Temsilciye iptal anahtarı hibesi — genel iptal ucunda yalnız başlatanın iptal edebilmesi kuralı canlıda ölçülünce (E-5);
  kuralın paket numarası ayrılınca buraya eklenecek.
- Bir `source` görevinin e-imza konusu olamaması — sahip kararı 2026-12-26: risk şimdilik kabul (§3.11), kapatmak MOD-0022 sahibiyle
  ayrı iş (XMC-001). O iş §3.11'in açık kalan dört yerini (arama, dışa aktarma, imza talebi, geçersiz kılma) birlikte ele alır.
- Onay satırı notundaki dilim sınırını ("yalnız DL-1 ve DL-6") araçla denetlemek — `scripts/prompt_gate.py` ve
  `scripts/pack_approval.py` için ayrı iş (§18).
- Öteki onay türlerinin (claim, ön sipariş, fiyat) başlık ve yorumları bugünkü gibi kiracının bütün iş akışı okuyucularına
  açıktır; aynı kapıya alınmaları ayrı karardır.

## 21. Audited Events (Denetlenen Olaylar)

**Servisin denetim altyapısı bugün var mı?** Evet: `crm-merkezi-iletim | b | işaret | ICentralAuditDeclaration`
(`tests/architecture/audit-ledger/Diten.CrmService.md:18`).

| Komut | Olay adı | Nesne (tür) | Yol | İstisna sınıfı + gerekçe |
|---|---|---|---|---|
| `SubmitAccountContactProposalCommand` | Create | AccountContactProposal | b | — |
| `WithdrawAccountContactProposalCommand` | Cancel | AccountContactProposal | b | — |
| `DecideAccountContactProposalCommand` | Approve / Reject | AccountContactProposal (+ uygulanırsa hedef kimliği) | b | — |
| `ApplyAccountContactProposalOutcomeCommand` (sistem; olay ya da uzlaştırma) | Approve / Reject | AccountContactProposal | b | — ; aktör `System` (§3.5.3); karar veren önerinin `Decision` alanındadır |
| `CloseAccountContactProposalCommand` | Cancel | AccountContactProposal | b | — |
| `ReassignAccountContactProposalCommand` | Update | AccountContactProposal | b | — |
| `DismissAccountContactProposalTaskCommand` | Update | AccountContactProposal | b | — ; öneri değişmez, artık görevi kimin kapattığı yazılır |
| `RecoverAccountContactProposalCommand` (sistem; kurtarma işi) | Update | AccountContactProposal | b | — ; aktör `System` |
| `RedactExpiredProposalsCommand` (sistem; günlük iş) | Update | AccountContactProposal | b | — ; aktör `System`; komut kiracı başına koşar, her kiracının her partisi için kendi `TenantId`'siyle tek kayıt, yalnız sayı |

Anahtar onarım işi kayıt değiştirmez, yalnız türetilmiş arama anahtarı yazar; yazma komutu değildir. Kayıtta kişisel veri değeri yoktur; "ne değişti" ayrıntısı önerinin kendi `Changes` alanında durur. K2 sınıfı değil: kimlik,
rol / izin, kiracı durumu, GxP ya da özel nitelikli veri değişmez.

## Page Help (UXH-001)

Web listesi (DL-5) için sayfa yardımı defterine satır: ne işe yarar (temsilci önerilerini onaylama), kim görür (onaylayan,
tümünü okuyan), karar nasıl verilir (hızlı görünüm → karar formu; ret nedeni zorunlu), CRM yöneticisi takılan öneriyi nasıl kapatır ya da yönlendirir. Metin 7 dilde.

## Mobil sözleşme (mobil ekip)

**Uçlar** §3.9. Zarf MOD-0149-FU01 biçimi: `{ data, errors: [mesaj, kod], … }`; mobil makine kodunu okuyup kendi metnini
gösterir.

**Öneri açma gövdesi (örnek alanlar):**

```json
{ "kind": "contact.create", "values": { "firstName": "…", "lastName": "…", "specialty": "…", "cityRef": "…" },
  "link": { "accountId": "…", "roleCode": "…", "isPrimary": false },
  "note": "…", "duplicateAcknowledged": false, "previousProposalId": null, "clientRequestId": "…" }
```

`contact.create` için `link` ve `link.accountId` **zorunludur**; kurum temsilcinin gördüğü kayıtlı kurumlardan seçtirilir. Onay
bekleyen kurum önerisi seçilemez.

Değişiklik: `{ "kind": "account.update", "targetId": "…", "targetVersion": 7, "clientRequestId": "…", "changes": [{ "field": "addressLine", "after": "…" }] }`.
`targetVersion` yalnız `account.update` için gönderilir; hekim ve bağda yoktur. `clientRequestId` gönderim başına bir kez
üretilir, yanıt gelmezse ya da 503 gelirse **aynı değerle** yeniden gönderilir. Kesin hata (4xx) sonrası yeni gönderim yeni değer
ister. Karar gövdesi: `{ "decision": "approve", "reason": null, "overrideDuplicates": false, "duplicateOverrideReason": null, "linkToContactId": null, "crossCountryReason": null }`.

**Yanıt:** temsilcinin kendi önerisi için §3.9'daki izin listesi; başka alan dönmez. Eşleşme ayrıntısı temsilciye dönmez.

**Hata kodları:**

| HTTP | Kod | Mobilde |
|---|---|---|
| 400 | `proposal_kind_invalid`, `proposal_field_not_allowed`, `proposal_no_change`, `proposal_client_request_id_required`, `proposal_cross_country_reason_required`, `proposal_target_validation_failed`, `proposal_rejection_reason_required`, `proposal_admin_reason_required`, `proposal_link_account_missing`, `proposal_link_target_invalid`, kurum komutunun kendi kodları | alanı işaretle |
| 403 | `permission_denied`, `proposal_self_decision`, `proposal_not_approver`, `proposal_withdraw_forbidden` | düğmeyi gizle / bilgi ver |
| 404 | `proposal_not_found`, `proposal_target_not_found` | listeyi yenile |
| 409 | `proposal_pending_exists` (+ kendi önerisiyse `existingProposalId`), `proposal_target_version_conflict`, `proposal_target_conflict`, `proposal_duplicate_suspected`, `proposal_not_pending`, `proposal_withdraw_not_possible`, `proposal_redacted`, `proposal_previous_not_resendable`, `proposal_approver_not_found`, `proposal_workflow_template_missing`, `proposal_workflow_template_invalid`, `proposal_reassign_target_invalid` | "benzer kayıt olabilir" uyarısı göster, onay iste / kaydı yeniden oku / yöneticiye bildir |
| 429 | `proposal_rate_limited` | biraz sonra yeniden dene |
| 503 | `proposal_approver_unavailable`, `proposal_workflow_unavailable` | aynı `clientRequestId` ile yeniden dene; taslak cihazda kalır |

**Mobil davranışı:** öneri akışı gelene kadar ekleme / düzenleme düğmeleri gizli kalır (karar kaydı "Sonuçlar"); akış
gelince düğmeler "Öner" olarak, `crm.account-contact-proposal.create` taşıyan kullanıcıya görünür. Sonuç "Önerilerim"
listesinden okunur (OD-9). `applyFailureCode` ve `closed` nedenleri ayrıntıda döner: `proposal_target_changed`,
`proposal_decided_outside_panel`, `proposal_decided_by_non_approver`, `proposal_apply_error`, §3.5.5'teki öteki kodlar (yeni hekim
dışındaki türlerde),
`proposal_round_cancelled`, `proposal_round_timed_out`, `proposal_start_unknown`, `proposal_closed_by_admin`. "Geri çek" düğmesi §3.4.2 hibesi gelene kadar gizlidir.
Yeni hekim önerisi uygulanamadıysa temsilci, panel dışı ve aday dışı onay dahil, her durumda `proposal_apply_error` alır ve
`appliedTargetId` dönmez. Uygulanan öneride de `appliedTargetId` boş gelebilir (kayıt artık temsilciye görünmüyordur); mobil "Öneri
uygulanamadı, yeniden gönderebilirsiniz" der ve yeniden gönderimi yine `contact.create` olarak açar. `proposal_link_failed` ve
`proposal_existing_link_failed` yalnız karar ekranına (onaylayan) döner.

## Açık kararlar (OD)

| # | Soru | CT önerisi | Kim | ENGEL mi | Bekletilen dilim |
|---|---|---|---|---|---|
| OD-1 | Bölge yöneticisi ve ülke yöneticisi pozisyonu nasıl tanınır? Pozisyonda tür alanı yok (`Position.cs:5-27`) | (c) tür aranmaz: temsilcinin koltuğundan yukarı, aynı tüzel kişilikteki ilk dolu yönetici koltuğu = bölge yöneticisi; tüzel kişiliğin kök organizasyon biriminin yönetici pozisyonu = ülke yöneticisi. Seçenekler: (a) pozisyon kodu soneki (`TerritoryPositionPolicy.cs:18-27`) — RCS-001 otomatik `POS` koduyla bozulur; (b) Platform pozisyonuna rol türü alanı — MOD-0288 değişikliği | commercial-suite sahibi (E-0 ölçümüyle) | kapandı — sahip kararı crm-dcr-od-01 (2026-12-21): CT önerisi kabul; algoritma §3.3. E-0 ölçümü DL-2 kodundan önce | DL-2 |
| OD-2 | Üç basamaklı onaylayan okuması nerede ve kim yazar? | Platform'da yeni `seats/{userId}/proposal-approvers` okuması; Platform bizim ekibin, MOD-0288 alanı olduğu için XMC-001 sorusu | commercial-suite sahibi + Platform (MOD-0288) sahibi | kapandı — sahip kararı crm-dcr-od-01 (2026-12-21): CT önerisi kabul | DL-2 |
| OD-3 | Önerinin görünen kodu olsun mu? | Evet, OTOMATİK `DCR`, ortak servisten; RCS-001 §3 satırı `.antigravity` onayı ister | commercial-suite sahibi + kullanıcı (`.antigravity`) | kapandı — sahip kararı crm-dcr-od-01 (2026-12-21): CT önerisi kabul (`.antigravity` RCS-001 §3 satırı dahil; kod dilimiyle yazılır) | DL-1 |
| OD-4 | Son basamak hangi rol: `Admin` mı `TenantAdmin` mı? Canlıda ikisi de var | `Admin` (A-1 ifadesi) | commercial-suite sahibi | hayır | DL-2 |
| OD-5 | Auth kataloğuna dört satır (XMC-001) | MOD-0149-FU02'deki katalog izni kalıbı | Auth sahibi | hayır (yazılı izin ilk onaydan önce) | DL-1 |
| OD-6 | Aynı pozisyonda birden çok sahip: hepsi aday, ilk karar kazanır mı? | Evet (ön sipariş kuralı) | commercial-suite sahibi | hayır | DL-2 |
| OD-7 | Web listesi ve inceleme paneli için mockup | Sahibe sorulur; sorulmadan ekran yazılmaz | commercial-suite sahibi | hayır (DL-5'ten önce) | DL-5 |
| OD-8 | Mükerrer anahtarları ve eşik (§3.6) | §3.6 tablosu | commercial-suite sahibi | hayır | DL-4 |
| OD-9 | Mobil anlık bildirim | Şimdilik yok; mobil listeyi okur | commercial-suite sahibi + mobil ekip | hayır | DL-3 |
| OD-10 | Önerilebilen alan listesi (§4.2) | §4.2 tablosu | commercial-suite sahibi | hayır | DL-1 |
| OD-11 | Aday, CRM paneli yerine MOD-0023 onay ucunu doğrudan çağırırsa ne olsun? (kart kapalı, uç açık; mükerrer listesi görülmemiş olur) | Öneri uygulanmaz: `apply_failed` / `proposal_decided_outside_panel`, karar verene ve temsilciye bildirim; temsilci yeniden gönderir | commercial-suite sahibi | **kapandı** — sahip kararı 2026-12-23, öneri aynen | DL-2 |
| OD-12 | Auth'ta "roldeki etkin kullanıcılar" iç okuma ucu (Admin basamağı, §3.3) | Kiracıyla sınırlı, yalnız okuyan, yalnız kimlik ve ad; kodu commercial-suite yazar, Auth sahibi onaylar | Auth sahibi | hayır (izin bekleniyor; DL-2'den önce) | DL-2 |
| OD-13 | Work Center Web ayrıntı ekranında eylemsiz `deeplink` görevine "Aç" düğmesi (§3.4.1) | Genel kural, CRM'e özel kod yok; kodu commercial-suite yazar, Work Center sahibi onaylar | Work Center sahibi | hayır (izin bekleniyor; yalnız DL-7'den önce) | DL-7 |
| OD-14 | Temsilci geri çekerken iptal yetkisi | Ön sipariş yolu: anahtar, genel iptal ucunda yalnız başlatanın iptal edebilmesi kuralı canlıda ölçülünce verilir (§3.4.2) | commercial-suite sahibi | **kapandı** — sahip kararı 2026-12-24 | DL-2 |
| OD-15 | Temsilciye mükerrer yanıtı | Yalnız genel uyarı; ayrıntı onaylayana | commercial-suite sahibi | **kapandı** — sahip kararı 2026-12-24 | DL-4 |
| OD-16 | Sonuçlanan öneride kişisel veri | 90 gün sonra silinir; görev kartı ve bildirimde yalnız hekimin adı | commercial-suite sahibi | **kapandı** — sahip kararı 2026-12-24 | DL-3 |
| OD-17 | Takılan öneriyi kim, nasıl çözer? | CRM yöneticisi kapatır ya da başka onaylayana yönlendirir; ayrıntı §3.4.4 | commercial-suite sahibi | **kapandı** — sahip kararı 2026-12-25 | DL-2 |
| OD-18 | Hekim kayıtlı ama temsilci görmüyorsa | Onaylayan öneriyi var olan hekime bağ olarak onaylayabilir; temsilciye karardan önce sızmaz (§3.5.7) | commercial-suite sahibi | **kapandı** — sahip kararı 2026-12-25; bağ kurulamazsa da temsilci öğrenmez, sahip kararı 2026-12-26 (§3.5.8) | DL-4 |
| OD-19 | Hekim adı ve ret nedeni MOD-0023 okumalarından sızmasın | Ad başlıkta kalır; `source` örneklerin okuması başlatan, aday, karar vermiş kişi ve yetkili yöneticiyle sınırlanır (§3.4.3) | commercial-suite sahibi | **kapandı** — sahip kararı 2026-12-25 (adı başlıktan çıkarma önerisi reddedildi) | DL-6 |
| OD-20 | Auth kataloğuna beşinci satır: `crm.account-contact-proposal.manage` (OD-5 izni dört satır içindi) | Ekle; `read-all` gibi yalnız açık hibeyle verilir | Auth sahibi | hayır (yazılı izin DL-2'den önce) | DL-2 |
| OD-21 | DL-6 ile MOD-0023-FU06 aynı motor dosyalarını değiştirir; hangisi önce girer? (§7) | MOD-0023-FU06 önce, DL-6 sonra; beklenen parça FU06'nın DL-1…DL-5 dilimleri (§7); FU06 gecikirse DL-6 bekler; DL-6 S-69, S-70, S-71'i FU06'nın üzerinde koşar | Beste | **kapandı** — sahip kararı 2026-12-26 | DL-6 |
| OD-22 | Temsilci yeni hekim önerirken kurum seçmek zorunda olsun mu? | Evet: kurumsuz hekimi hiçbir temsilci görmez (MOD-0149-FU02). Kurum kayıtlı ve temsilciye görünür olmalı; yoksa 400 `proposal_link_account_missing` (§3.1) | commercial-suite sahibi | **kapandı** — sahip kararı 2026-12-26 | DL-1 |
| OD-23 | OD-13 izni gelmez ya da gecikirse akış, Web görev ayrıntısında "Aç" düğmesi olmadan canlıya çıksın mı? | Hayır: Web'de onaylayan kartı açar ama öneriye geçemez; ilke "her onay Work Center'da" işlemez. Kod beklemez, yalnız canlıya çıkış DL-7'yi bekler. OD-23'ün gereği (CT uygulaması): düğmenin açtığı sayfa DL-5'te olduğu için DL-7 ile birlikte DL-5 de canlıda olmalı | commercial-suite sahibi | **kapandı** — sahip kararı 2026-12-27 | DL-7 |
| A-6 | Kart nasıl davranır, Work Center tarafını kim yapar? | Kartta yalnız "Aç" | commercial-suite sahibi + Work Center sahibi | **kapandı** — yön: crm-dcr-od-01 (2026-12-21); uygulayıcı: kodu commercial-suite yazar, paketi ve kodu Work Center sahibi onaylar (2026-12-23, koşullar §3.4.1) | DL-6 |

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Çekirdek öneri kaydı — doğrulama, kayıt, okuma, izinler, kiracı, denetim, kayıt kodu; tur başlatma ve onaylayan çözümü arayüz arkasında, testte sahtesiyle; üretim kaydı DL-2'ye kadar 503 döner ve hiçbir şey yazmaz (§8); tek başına canlıya çıkmaz (AC-2…AC-7, AC-9, AC-28, AC-32, AC-33, AC-60, AC-62, AC-86, AC-87, AC-93; S-1…S-6, S-18, S-22, S-29, S-30, S-63, S-65, S-67, S-110…S-112, S-123…S-126) | Öneri kaydı, Durumlar, Uçlar, İzinler, Kayıt kodu (RCS-001), Entity Fields, Runtime Constraints, Validation Rules, Authorization Convention, Gateway / API Routing Decision, Audited Events (Denetlenen Olaylar), Mobil sözleşme (mobil ekip), Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-2 | Onaylayan çözümü, MOD-0023 turu, ret, geri çekme, yönetici kapatması ve yönlendirmesi — DL-1 ve DL-6'ya dayanır (AC-1, AC-8, AC-10…AC-17, AC-37, AC-49, AC-50, AC-57, AC-59, AC-61, AC-63, AC-65, AC-69, AC-72…AC-74, AC-77; S-7…S-10, S-20, S-21, S-23, S-24, S-35, S-47, S-48, S-51, S-52, S-60, S-62, S-64, S-66, S-68, S-72, S-78…S-80, S-83…S-86, S-90, S-103, S-106, S-107, S-129, S-149) | Onaylayan çözümü (A-1), İş akışı turu ve Work Center görevi, Karar ve ana kayda uygulama, Failure Path to Verify, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-3 | Onay, ana kayda uygulama, kurtarma, bildirim ve kişisel verinin silinmesi — DL-2'ye dayanır (AC-18…AC-24, AC-39…AC-47, AC-51, AC-52, AC-54, AC-56, AC-66…AC-68, AC-70, AC-79…AC-84, AC-88…AC-90, AC-95…AC-98; S-11…S-14, S-19, S-25, S-37…S-46, S-49, S-53, S-54, S-56, S-59, S-73…S-77, S-81, S-94…S-100, S-102, S-104, S-105, S-113…S-119, S-130…S-136, S-144, S-150, S-151, S-156…S-159, S-161, S-162) | Karar ve ana kayda uygulama, Bildirim, Kişisel verinin ömrü, Runtime Constraints, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-4 | Mükerrer denetimi ve var olan hekime bağ olarak onay — DL-2 ve DL-3'e dayanır (AC-25…AC-27, AC-55, AC-58, AC-75, AC-76, AC-78, AC-85, AC-91, AC-92, AC-94, AC-99…AC-101; S-15…S-17, S-57, S-58, S-61, S-87…S-89, S-91…S-93, S-101, S-108, S-109, S-120…S-122, S-127, S-128, S-137…S-143, S-145…S-148, S-152…S-154, S-160) | Mükerrer denetimi (A-3), Validation Rules, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-5 | Web listesi ve inceleme paneli, 7 dil, sayfa yardımı — DL-3'e dayanır; "Aç" düğmesinin açtığı sayfadır, canlıya çıkış DL-7 ile birlikte bunu da bekler (OD-23'ün gereği) (AC-29…AC-31; S-26…S-28, S-155) | Frontend File Contract, Layout & Shell Contract, Page Help (UXH-001), Acceptance Criteria | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-6 | Platform sunucu parçası: kart eylemsiz `deeplink`, `source` başlatma denetimleri ve MOD-0023 okuma kapısı — CRM koduna dayanmaz, MOD-0023-FU06'nın DL-1…DL-5 dilimleri main'e girdikten sonra başlar (OD-21, §7), DL-2'den önce yapılır ve canlıya CRM'den önce çıkar (AC-34…AC-36, AC-38, AC-48, AC-64, AC-71; S-31…S-34, S-36, S-50, S-69…S-71, S-82) | İş akışı turu ve Work Center görevi, Repo Scope, Failure Path to Verify, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-7 | Work Center Web görev ayrıntısında "Aç" düğmesi — DL-6'ya dayanır, OD-13 iznini bekler; öteki dilimlerin kodu bunu beklemez, canlıya çıkış bekler (OD-23) (AC-53; S-55) | İş akışı turu ve Work Center görevi, Repo Scope, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |

Dağıtım kuralı: önce DL-6 (Platform) canlıya çıkar ve E-3 temsilci token'ıyla ölçülür; sızıntı varsa
CRM çıkmaz. Sonra DL-1…DL-4 canlıya **birlikte** çıkar (DL-1 tek başına onaylayansız öneri biriktirir). Mobil "Öner"
düğmeleri ancak DL-1…DL-5 ve DL-7 canlıdayken açılır. AC-33 her dilimde yeşil kalır.
DL-7 canlıya çıkış koşuludur (OD-23, sahip kararı 2026-12-27): OD-13 izni gecikirse DL-1…DL-5'in kodu sürer, ama akış ve mobil "Öner"
düğmeleri DL-7 canlıya çıkana kadar açılmaz. **DL-7 ile birlikte DL-5 de canlıda olmalıdır** (OD-23'ün gereği, CT uygulaması): düğme
DL-5'teki sayfayı açar; o sayfa yoksa onaylayan Web'de yine öneriye geçemez. Bu yüzden OD-7 cevabı (mockup) da canlıya çıkıştan önce gerekir.
AC-28 ve AC-32 her dilimde o dilimin komut ve kodlarıyla yeniden kanıtlanır.

## Handoff

- Paket `ready-for-dev` (sahip kararı, 2026-12-28); önceki sürüm 4ebff7fb tur 9'da UYGUN. Sıradaki
  adım: bu sürümün CT-APR-02 incelemesi, sonra **yalnız DL-1 ve DL-6'yı** açan CT-APR-01 onay satırı (Work Center ve Auth sahibinin onayı
  dahil; §18.1). DL-1 ile DL-6 birbirini beklemez; DL-6 MOD-0023-FU06'nın DL-1…DL-5 dilimlerini (OD-21), DL-7 OD-13'ü bekler. DL-2
  DL-6, OD-12, OD-20 ve E-0'ı, DL-5 OD-7'yi bekler (§18.2).
- Canlıya çıkış hem DL-7'yi (OD-23) hem DL-5'i (OD-23'ün gereği, CT uygulaması) bekler; kod beklemez (§18.3).
- Hazırlıkta Golden Reference slim dosya seti şablon alındı (Web yalnız DL-5); backend düzeni Golden Reference ile aynı.
- Bu paket kod, commit, push ya da dağıtım izni değildir.
