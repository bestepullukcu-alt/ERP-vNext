---
status: kayıt — K-PO-1…K-PO-7 karara bağlandı (K-PO-6 2026-12-09; öteki altısı 2026-12-11); ready-for-dev kararı 2026-12-12; açık soru yok
opened: 2026-12-09
module: MOD-0168
work_package: MOD-0168-FU01 (Pre-Order Mobile Hardening) — taslak paket `execution/domains/commercial-suite/module-packs/MOD-0168-FU01-pre-order-mobile-hardening.md`
decision_ids: K-PO-6 (KARAR 2026-12-09); K-PO-1…K-PO-5, K-PO-7 (KARAR 2026-12-11); K-PO-6 ve K-PO-7 bağımsız inceleme turu 1'den
parent_record: docs/records/decisions/2026-12/crm-mobile-faz-c-owner-decisions-01.md (K-FC-8…K-FC-11, K-FC-16, K-FC-17)
---

# MOD-0168-FU01 — sahip soruları (2026-12-09)

> **Karar sahibi:** commercial-suite sahibi (Beste, K2). Sorular koordinatör (CT) tarafından paket yazımında çıkarıldı;
> her birinde CT önerisi yazılı.
> **Sınır:** Bu kayıt push, PR, birleştirme, kod ya da dağıtım izni değildir.

## Kaynak

- Faz C birinci tur kararları K-FC-8…K-FC-11 (Beste, 2026-12-07) — bu soruların hepsi o kararların bıraktığı boşluklardır.
- Kod ölçümleri `origin/main` 7af2a36f7 (2026-12-09); atıflar paketin §4 ve §19'unda.
- `verify_module_id.py . --check-id MOD-0168-FU01 --name "Pre-Order Mobile Hardening" --parent MOD-0168` → çıkış 0.

## Sorular (hepsi karara bağlandı — K-PO-6 2026-12-09, öteki altısı 2026-12-11)

| Kimlik | Soru | CT önerisi | Neden | Pakette |
|---|---|---|---|---|
| K-PO-1 | K-FC-8 "eczanenin bağlı distribütörleri" veride neye karşılık gelir? | Eczaneden (kaynak) depoya (hedef) **etkin `served-by`** kurum ilişkisi (MOD-0150 `AccountRelationship`; durum `active`, geçerlilik tarihleri içinde, hedef `distributor` / `wholesaler`). Bağ yoksa tür süzgeci | Veri modelinde eczane → depo için başka alan yok (`Account` ve sipariş anlık görüntüsünde yok); `served-by` şablon setinde yönlü "hizmet alır" anlamıyla tanımlı | §4.1, AC-4 |
| K-PO-2 | (a) Bölge ataması olmayan temsilciye eczane seçicisi ne döndürür? (b) Seçicinin dışındaki eczaneye sipariş oluşturulabilir mi? | (a) Kiracının bütün eczaneleri + `territoryStatus = unassigned` (my-accounts K-5 deseni). (b) Evet, bugünkü gibi — seçici UX süzgecidir, yetki kapısı değildir | (a) temsilci atamasız kalınca iş durmaz, ekran uyarır (ziyaret planlamadaki kararın aynısı). (b) oluşturma kuralını değiştirmek Web'i ve mevcut siparişleri etkiler; ayrı karar ister (§20) | §4.1, §2, AC-2 |
| K-PO-3 | (a) Ürün seçicisi için CRM ucu yazılsın mı? (b) Geri çekmede onaycıya posta / bildirim gitsin mi? | (a) Hayır — mobil MDM `api/product-master/stockable-items`'ı Web gibi kullanır; temsilciye göre süzme yok (K-FC-8). (b) Hayır — onay görevi Work Center'dan düşer, e-posta bağlantısı açılırsa "geçersiz" görünür | (a) CRM ucu yalnız MDM'yi kopyalar; izin (`mdm.product-master.read`) temsilcide zaten gerekli. (b) yeni şablon 7 dil + Platform bildirim tohumu ister; görev kalktığı için onaycı yanlış iş yapmaz | §1, §4.4 |
| K-PO-4 | Tekrar anahtarı nerede tutulsun? | K-FC-10'daki gibi sipariş kaydında, **partial filtreli tekil indeksle** (anahtarsız siparişler indekse girmez). Ön sipariş indekslerindeki "partial filtre yok" notunun tek istisnası olur | Ayrı koleksiyon ikinci yazım ve tutarlılık sorunu getirir; partial filtre CRM'de başka koleksiyonlarda kullanılıyor (`ux_accounts_tenant_code`) | §4.3 |
| K-PO-5 | K-FC-10 "aynı anahtar + aynı gövde → ilk sonuç" nasıl uygulanır? | Yeniden oynatma: 201 + ilk siparişin **bugünkü hali** (saklanmış eski yanıt değil), komuttan önce bir okumayla — denetim kaydı yazmaz. Aynı anda gelen iki istekte kaybeden 409 `pre_order_idempotency_in_progress` alır ve tekrar dener | Ortak denetim iletici başarılı her komutu kaydeder; yeniden oynatma komut olursa bir oluşturma iki kez denetlenir. Eşzamanlı ikizde kaybedenin numarası harcanmış olabilir (silinen taslaktaki gibi geri verilmez) | §4.3, AC-15, AC-22 |
| K-PO-6 | Temsilci rolüne `platform.workflow.tasks.cancel` verilsin mi, nasıl? (inceleme F-1, ENGEL) | **(b) + (c):** Platform'a "genel iptal ucundan yalnız örneği başlatan (`StartedByUserId`) iptal eder" kuralı (MOD-0023, ayrı paket); CRM'de geri çekme eşlemesi yalnız iptal eden = sipariş sahibi iken. Kural canlıya çıkana kadar hibe verilmez; FU01 kodu birleşebilir, geri çekme o süre 403 döner ve sipariş bozulmaz | Bugün iptal ucu yalnız izin kapısıdır (`WorkflowDefinitionsController.cs:278-280`), başlatana / adaya bakmaz (`WorkflowTaskTransitionSupport.cs:629-707`); temsilci görev listesini zaten okuyabiliyor (`instances.view`). Hibe olduğu gibi verilirse her temsilci başka temsilcinin ön sipariş, fiyat ve içerik onaylarını Gateway'den iptal edebilir. Bugün `tasks.cancel` yalnız Admin'de (`grant_w3_authoring_rbac_97c5.py`, `grant_w4_report_rbac_97c5.py`). Seçenek (a) yazılı risk kabulü önerilmez | §4.4, §14, §18 |
| K-PO-7 | K-FC-9 "kendisi + ekibi": geçmiş satırlarında çağıranın onaycısı olduğu (başka ekipten) siparişler de görünsün mü? (inceleme F-12) | Evet — geçmiş, sipariş listesinin süzgecini aynen kullanır (`RepUserIds` + `OrApproverUserId`, `PreOrderQueryHandlers.cs:69-89`) | Geçmiş, listede görüneni saklamasın, görünmeyeni göstermesin; mobil cevap §C "sipariş listesindeki görünürlük kuralıyla aynı" dedi | §4.2, AC-39 |

## Karar — K-PO-6 (2026-12-09, sahip; CT oturumunda sohbetle)

Öneri (b) + (c) kabul edildi:

1. **(b) Platform kuralı:** Platform genel görev iptal ucunda (`POST api/v1/workflow/tasks/{taskId}/cancel`) yalnız örneği
   başlatan iptal eder. Sahiplik düzeltmesi: Platform bizim ekibin işidir; Ali Bey Work Center, Task ve Meeting
   kısımlarına bakar. Kural ayrı paket **MOD-0023-FU06** ile yapılır (`verify_module_id.py . --check-id MOD-0023-FU06
   --name "Workflow Task Cancel Initiator Rule" --parent MOD-0023` → çıkış 0; keşifte mükerrer yok — en yakın
   MOD-0018-FU24 `cancel`'ı bilerek dışarıda bırakır ve "kiracıda cancel kullanımı kendi paketini ister" der).
2. **(c) CRM eşlemesi:** Geri çekme eşlemesi yalnız iptal eden = sipariş sahibi iken — FU01'de (§4.4).
3. **Hibe:** Temsilci rolüne `platform.workflow.tasks.cancel` MOD-0023-FU06 canlıya çıkana kadar verilmez. FU01 kodu
   main'e girebilir; o süre geri çekme 403 `pre_order_withdraw_forbidden` döner ve sipariş bozulmaz.

**FU06 tasarım kararı — yönetici yolu korunur (sahip, CT oturumunda 2026-12-09, CT önerisi kabul):** Platform iş akışı
konsolundaki "Cancel" eylemi (`frontend/Diten.Web/wwwroot/assets/js/Platform/Workflow/tasks.js:380`, `index.js:1004`)
bugün yöneticinin başkasının görevini iptal etmesini sağlıyor. Başlatan kuralı gelince bu yol kapanmasın diye:
`platform.workflow.definitions.manage` taşıyan çağıran başlatan olmasa da iptal edebilir; öteki çağıranlar yalnız kendi
başlattıkları örneğin görevini iptal eder. Yeni izin anahtarı açılmaz. MOD-0023-FU06 paketi bunu kural olarak yazar
(her iki dal için ayrı kabul ölçütü ve sabotaj). Temsilci rolüne `definitions.manage` verilmez (rol matrisi
`scripts/rbac/w6_cfg_role_matrix.json` bu anahtarı içermez), bu yüzden temsilci yalnız kendi siparişini geri çeker.

Bağımsız inceleme turu 1: `docs/records/reviews/MOD-0168-FU01/2026-12-09-bf3f3028.md` (KOŞULLU; K-PO-1…5 önerilerine katılıyor).

## Karar — K-PO-1…K-PO-5, K-PO-7 (2026-12-11, sahip; CT oturumunda sohbetle)

Sahip cevabı: "evet ikisini de kabul ediyorum" — yukarıdaki tabloda yazılı CT önerilerinin altısı da **aynen** kabul
edildi (bağımsız inceleme turu 1 de bu önerilere katılıyordu):

- **K-PO-1:** "Eczanenin bağlı distribütörü" = eczaneden (kaynak) depoya (hedef) etkin `served-by` kurum ilişkisi
  (MOD-0150 `AccountRelationship`; durum `active`, geçerlilik tarihleri içinde).
- **K-PO-2:** (a) Bölge ataması olmayan temsilciye kiracının bütün eczaneleri + `territoryStatus = unassigned`
  (my-accounts K-5 deseni). (b) Seçicinin dışındaki eczaneye oluşturma bugünkü gibi kabul edilir; seçici süzgeci UX
  içindir, yetki kapısı değildir.
- **K-PO-3:** (a) Ürün seçicisi için CRM ucu yazılmaz; mobil MDM `api/product-master/stockable-items`'ı kullanır.
  (b) Geri çekmede onaycıya posta ya da bildirim gitmez (görev Work Center'dan düşer, e-posta bağlantısı `superseded`).
- **K-PO-4:** Tekrar anahtarı sipariş kaydında, partial filtreli tekil indeksle tutulur (ön sipariş indekslerindeki
  "partial filtre yok" notunun tek istisnası).
- **K-PO-5:** Yeniden oynatma 201 + ilk siparişin bugünkü hali, denetim kaydı yazmadan (komut öncesi okuma); eşzamanlı
  ikizin kaybedeni 409 `pre_order_idempotency_in_progress`.
- **K-PO-7:** Geçmiş, sipariş listesinin süzgecini aynen kullanır: çağıranın onaycısı olduğu (başka ekipten) siparişler
  de görünür; listede görünmeyen geçmişte de görünmez.

Paket bu kararlarla `draft` kaldı; `ready-for-dev` ayrı sahip kararı olarak 2026-12-12'de verildi (aşağıda).

## K-PO-5 notu (2026-12-12; bağımsız inceleme tur 3 F-18)

K-PO-5 kararı K-FC-10'un "aynı anahtar + aynı gövde → ilk sonuç" ifadesinden bilinçli olarak ayrılır: aynı anda gelen
iki istekte kaybeden "ilk sonucu" değil 409 `pre_order_idempotency_in_progress` alabilir. Paket bu sapmayı daraltan
bir iyileştirme yazar (§4.3 5): kapı 409'u aldığında aramayı **bir kez daha** yapar; kazanan görünüyorsa 201 +
`Idempotency-Replayed: true` döner (denetim kaydı yok), görünmüyorsa 409 döner ve **istemci** aynı anahtar ve gövdeyle
tekrar dener (mobil notu madde 5). Sahip kararı ("kaybeden 409") değişmez; ikinci arama yalnız 409 sıklığını azaltır.

## Karar — ready-for-dev (2026-12-12, sahip; CT oturumunda)

Beste, tur 3 UYGUN sonucundan sonra `status: ready-for-dev` + `runtime_code_allowed: true` geçişini onayladı ("Evet,
ready-for-dev"). Geçiş, tur 3 düşük bulgularının (F-17…F-23) işlendiği sürümle birlikte yapılır. Bu sürüm için yalnız farkı
ölçen kısa CT-APR-02 tur 4 ve aynı SHA'ya CT-APR-01 onay satırı gerekir; kod onay satırından sonra başlar. Bu karar push,
PR, birleştirme ya da dağıtım izni değildir.

## Kararlar — kod sırasında (2026-12-24, sahip; CT oturumunda)

- **Hata metinleri.** 6 yeni hata kodunun metinleri 8 `CommercialRules` resx dosyasına eklendi ("Evet, ekle"). Dosyalar
  paketin §5 kapsamında yoktu; `PreOrdersWebTests.P11` bu metinleri ister.
- **Birleşme sırası (K-FC-16).** Bu iş, MOD-0155-FU08 ve MOD-0162-FU06'dan sonra birleşme sırasından muaftır ("evet muaf
  tutalım"). Sıra paylaşılan denetim defteri için konmuştu; bu iş defterde yalnız bir ölçüm notunu değiştirir, `Debt`,
  `Exceptions` ve `AuditTrailStandardTests.cs`'e dokunmaz.

Bu kararlar push, PR, birleştirme ya da dağıtım izni değildir.

## Not — numara değişti (2026-12-25)

"Görevi yalnız başlatan iptal eder" kuralının paketi **MOD-0023-FU07** numarasını alır. MOD-0023-FU06 başka bir işte
(onay motorunda gizli içerik) kullanılıyor; sahibi GMG-ERP 2026-12-25'te numaranın orada kalmasını istedi. Bu kayıtta ve
MOD-0168-FU01 paketinde bu kural için geçen "MOD-0023-FU06", MOD-0023-FU07 diye okunur. Paket metni değişmedi: onayı
SHA-256'ya bağlıdır. `verify_module_id.py --check-id MOD-0023-FU07 --parent MOD-0023` çıkış 0.
