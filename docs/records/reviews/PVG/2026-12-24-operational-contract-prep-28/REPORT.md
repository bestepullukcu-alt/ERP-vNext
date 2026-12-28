# PVG RBAC / Workflow bağımsız belge incelemesi

**Sonuç: UYGUN.** Yalnız M103-RBAC teknik kaynak haritası ve M103-WORKFLOW r02 tüketim kanıt taslağı içindir. İmzalı sözleşme, resmî/HIGH onayı, runtime/E5 kabulü, READY, dispatch veya kod GO değildir. Operational NO-GO korunur.

İnceleyen `/root/pvg_contracts_review_28`, iki yazardan ayrıdır. İstenen model/effort inherited Codex, override yok; fiilî model/effort **unknown/unmeasured**. Kaynak R=`C:\Users\epenc\.codex\worktrees\pvg-ct-handoff\ERP-vNext-git`, immutable S=`6ff4349ca8d53f790b705c466da31b6621047316`. İnceleme etiketi 2026-12-24; sistem saati ölçümü iddiası yoktur.

## İncelenen son baytlar

| Ana taslak | Ham SHA-256 |
|---|---|
| RBAC | `1a748e8572acb0b5a8a46c110a0dc5886a7a72d7b9122d5a17a18171e02f3e5b` |
| Workflow r02 | `b5038c8c33e130d5ca71c909564dbb6cb99be632d9cfee302d19823ea53f9b44` |

Altı son artifact hash'i verilen değerlerle eşleşti. RBAC 31 ve workflow r02 40 kaynak satırı (55 ayrı Git yolu) `git show S:path` ham baytları ve `git rev-parse S:path` nesnesi üzerinden bağımsız ölçüldü; full commit/path/blob/raw SHA-256/bytes/UTF-8 satır alanları eşleşti. Çalışma ağacının CRLF baytları Git ham baytları yerine kullanılmadı. RBAC dış skill girdisinin hash/bayt/satır ölçümü de eşleşti. Ayrıntılı gerçek ölçümler FINDINGS.json içindedir; hash eşleşmesi aşağıdaki semantik incelemenin yerine kullanılmadı.

## Kaynakla karşılaştırılan iddialar

- Gerçek 21 Aralık kabul kaydı `docs/records/decisions/2026-12/pvg-owner-decisions-approval-2026-12-21.md:14,26,33,35–38` ile tarihsel M1-03 ayrıldı. Kabul yedi satırın imza/rol/bağımlılık yaklaşımıdır; source-owner imzası, QPPV klinik kabulü, çalışan adapter ve E5 değildir. İsim/delege TBD yeni toplu engel yapılmadı. MOD-0230 pack 1–55'te revision 23 ve ready-for-dev/build-open/approval-approved yalnız dar ACL kaynak geçişi kapsamıdır; operational gate closed kalır. Domain 352–409 ortak temelleri PVG içinde yeniden kurma yetkisi vermez.
- Beş gerçek permission key APP7–11 ve MVC25–29 ile eşleşir. API27–33 yedi RequireAuthorization route'u, APP666–699 permission portu ve MVC58–166,223–257 RequirePage/RequireJson ayrımı doğru kaydedilir. API149–164 options AC-34 istisnası ile MVC104–113 read kontrolü yeniden karara bağlanmaz.
- API614–694 tenant header / validated principal eşliği, subject/actor_type ve correlation biçim kontrolünü; MVC414–430 header/token üretim sınırını doğrular. HOST138–169 statik JWT yapılandırması canlı kabul sayılmaz. Permission request yalnız operation/key/tenant/actor/correlation taşır; actor-kind, grant/role/scope eksikliği yeni DTO/claim önerisine çevrilmez. APP458–558 tenant-scoped list/detail ve ayrı field gate gerçekleriyle sınırlı anlatım korunur; tüm-repo yokluk hükmü kurulmaz.
- Workflow APP266–455 gerçek sırayı doğru verir: tenant/context/permission → validation → tenant-scoped read → field → workflow → evidence → Mark* → versioned Replace → başarı/intent. Gate-before-write, gate-before-read olarak sunulmaz. Create/Update workflow çağırmaz; Update184–189 kendi editable-state kontrolünü taşır.
- APP312–320,408–416,582–607 ve workflow request 5–13: iki çağrıda queue null, helper ReasonText null; Route queue APP433'te sonradan entity'ye yazılır. Sekiz alanın uygulama kökeni ve request'te bulunmayan alanlar doğru ayrılır. APP560–623 field raw/free-text ve evidence reference/text null oluşunu gösterir; missing-field gözlemi sağlık free-text taşıma izni oluşturmaz.
- APP604–606 gerçek IsAllowed && IsSatisfied koşuludur; DenyAll false/false unavailable koduyla çalışır. HOST115–125 yalnız conditional non-production branch'tir. Exception mapping, pending/durable handoff, queue assignment/SLA, gate+store atomicity ve durable audit fail-closed kanıtı sağlanmış sayılmaz. Mongo56–134 tenant/ID/IsDeleted/version filtresi, memory29–76 optimistic replacement ile uyumludur. Audit intent başarıdan sonraki metadata'dır; merkezi audit teslimi değildir.

## Bulgu ve yerleştirme sınırı

**F-01 · DÜŞÜK · r02'de kapalı.** Workflow r01 Transition satırının genel “Mutasyonlarda ... allowlist yok” ifadesi Update184–189'u kapsar gibi okunabiliyordu. Yazara iletildi; r02 bunu “Triage/Route mutasyonlarında” diye daralttı. R01 korunur. R02'nin ana metin farkı yalnız bu daraltma ve açık future pin bağlantısıdır; REPORT ve pin manifestindeki r02 kayıtları aynı farkları açıklar. Açık engel yoktur.

RBAC ana taslağının 10 bağlantısı, workflow r02'nin 7 mevcut kaynak bağlantısı gelecekteki `docs/roadmap/plans/pvg-mod0230-operational-contract-preparation-2026-12-24/` dizininden S'deki gerçek hedeflere çözülür. Workflow sekizinci bağlantısı Root'un verdiği `docs/records/audits/2026-12/pvg-operational-contract-preparation-28/workflow-author/SOURCE-PINS.json` hedefidir; S'de yoktur, belgede de henüz entegre olmadığı açıkça yazılıdır. Root futuremap'i bu r02 SOURCE-PINS.json artifact'ını işaret eder; bu inceleme kopyalama/entegrasyon varlığı ölçmedi. RBAC yazar REPORT bağlantılarının main-doc dizinine göre yazıldığı yerleştirme sorunu Root tarafından yayın adayından çıkarılarak sınırlandı; donmuş REPORT dış kanıt olarak hash'iyle korunur, burada düzeltilmedi.

## Okuma ve koruma

AGENTS ve §6.1'deki daima altı kural; permission-key/data-scope/business-module-enforcement/unauthorized-surface ilgili bölümleri; pipeline ve audit §4–5; CT kart §0/§1.1/§7 ve SOP §17.1; read-only audit workflow'u okundu. Repo tracked yol envanterinde kök dışında ilgili ek AGENTS bulunmadı. Uzun birleşik ilk çıktılar kesildi; semantik dayanaklar dar numaralı okumalarla tekrar açıldı. Okunan mevcut kod APP, API, HOST, MVC, gerekli PermissionClaims helper'ı, dar port/validator/entity/store yüzeyidir.

**Kısmi inceleme:** tüm Auth/Platform/Blueprint veya 696 referans evreni ve canlı entegrasyon denetlenmedi. Ağ/API/GCM/credential/CLI-login/install/restore/build/test/runtime/mutant/gate/discovery veya Git mutation çalıştırılmadı; source/pack/approval/queue yazımı, push/PR/merge ve alt ajan yoktur. MOD-0231/0232 HIGH beklemesi, FU03 DL-3…6 ve Ali iznine bağlı DL-5, #568 birleşene kadar push/merge yasağı ve yetkili işler sonunda tek PR sınırı korunur. Yeni kişi/klinik politika/onay sorusu çıkarılmadı.

R başlangıç HEAD=S ve porcelain/unstaged/staged stat boştu; bitiş HEAD=S, dal `chore/ct/pvg-ct-01`, porcelain, tam diff, stat, staged tam diff/stat/names boş ölçüldü. R ve Wcwd'ye yazılmadı. Yalnız E28/review-01/REPORT.md ve FINDINGS.json üretildi. Tek öneri: bu iki donmuş taslağı mevcut M103 kaynak hazırlığı olarak Root yerleştirme planıyla koru; operasyonel sözleşme/imza/üretim tüketimi ve doğru seviyede bağımsız kabul kanıtı açık kalsın.
