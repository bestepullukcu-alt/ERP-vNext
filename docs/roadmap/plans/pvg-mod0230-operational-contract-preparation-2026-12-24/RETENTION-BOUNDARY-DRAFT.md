# MOD-0230 · M103-RETENTION sınır hazırlığı

**TASLAK / NON-DISPATCH · 2026-12-28.** Kaynak ve kanıt sınırı haritasıdır; imzalı saklama politikası, kod GO veya operasyonel onay değildir. Tüketici **S = 6ff4349ca8d53f790b705c466da31b6621047316**; sağlayıcı **M = 202dde1d25d780e048ba95cc58358e9917341587**. Bu iki sürüm ortak koşu veya ExpectedHEAD oluşturmaz. Ham blob/hash/bayt/satır ve okuma kapsamları [SOURCE-PINS](../../../records/audits/2026-12/pvg-trace-retention-preparation-30/retention-author/SOURCE-PINS.json) içindir; bu yeni kayıt hedefi S/M’de yoktur, entegrasyon önerisidir.

## Kararın geçerli sınırı

[DOCM103](../pvg-owner-decisions-2026-12-21/M1-03-OPERATIONAL-APPROVALS.md):25 tarihsel karar taslağıdır; eski rev22 ve teslim durumları bugüne taşınmaz. [21 Aralık kabul kaydı](../../../records/decisions/2026-12/pvg-owner-decisions-approval-2026-12-21.md):14,26,33–38 yedi satırın imza/rol/bağımlılık yaklaşımını kabul eder. Gerçek enabler sahibi imzası, çalışan PVG adapter’i, E5, yeni HIGH onayı veya kod izni üretmez. Kişiler/delegeler TBD kalabilir; bu hazırlık yeni kişi/onay sorusu açmaz.

[P230](../../../../execution/domains/pharmacovigilance/module-packs/MOD-0230-case-intake-triage.md):11–38 revision23, ready-for-dev/build-open/approval-approved dar insan ACL kapsamını gösterir; runtime closed’dır. Archive/void slice1 dışında, delete/bulk-delete kapalıdır (:23,655–656,1361,3236–3238). Archive/void’un özel imzası bugünkü intake+triage+route kritik yoluna topluca geri eklenmez (:1361,2747,2759). Buna karşılık runtime paketindeki genel retention kararı (:2832), uygulanabilir audit saklama ve clinical case/evidence politika soruları arşiv yok diye kapanmaz. Bu iki kapsam birlikte korunur; paket burada değiştirilmez.

## Üç kayıt sınıfı ayrı kalır

| Sınır | Kaynakta görülen | Açık kalan kanıt/otorite |
|---|---|---|
| Merkezi audit | [FU03](../../../../execution/domains/platform-shared-services/module-packs/MOD-0021-FU03-central-audit-forwarder-extensions.md):605–610,653,740 ayrı uzun PV sınıfı ve kiracının yalnız uzatabilmesini öngörür. [Resolver](../../../../services/Diten.Platform/src/Diten.Platform.Application/Features/Audit/AuditRetentionPolicyResolver.cs):21–74 politikayı seçer; tercih yalnız izinliyse okunur ve min/max içine clamp edilir. | QPPV sayısal yıl kararı, üst sınır ve kaynak/sürüm bağlı politika; FU03 DL-6 AC-28 kabulü. Clamp hukuki onay veya tercih yazma API’sinin ret kanıtı değildir. |
| PV clinical case/intake | [PVG stored shape](../../../../services/Diten.PvgService/src/Diten.PvgService.Persistence/PvgIntakeDraftDocument.cs):18–25,83–97 tenant, status, IsDeleted/DeletedAt ve kim/zaman alanları taşır. [Store arayüzü](../../../../services/Diten.PvgService/src/Diten.PvgService.Application/RegPvBase/IPvgIntakeDraftStore.cs):5–36 add/replace/read/list/count sınırıdır. | Case kayıt sınıfı, kapsam, tetik tarihi, süre, hold koyma/kaldırma ve release otoritesi için owner mapping ve sürümlü imza. Soft-delete alanı ve lifecycle status saklama/hold uygulaması kanıtı değildir. |
| Evidence/içerik/link | P230:1336,1358 evidence-link otoritesini ve içerik kopyalamama sınırını ayırır; link varlığı içerik saklama kararını vermez. | Evidence içeriği/sürümü ile linkin saklama/hold bağı, issuer ve records/compliance sorumluluğu; case veya audit süresi otomatik aktarılmaz. |

[Seed](../../../../services/Diten.Platform/src/Diten.Platform.Infrastructure/Persistence/Configurations/AuditRetentionPolicySeed.cs):15–54 genel seçenekleri kategoriye aktarır; [policy validation](../../../../services/Diten.Platform/src/Diten.Platform.Domain/Entities/Audit/AuditEventRetentionPolicy.cs):20–54 teknik tutarlılığı sınar. Genel varsayılan veya clamp PVG için onaylı yıl değildir. AUD-001:123–131 append/read değişmezlik kuralını ve **2 Ekim tarihli** uygulama gözlemini ayırır; o eski “TTL/iş yok” gözlemi bugünün kapsamlı runtime sonucu değildir. PVG audit intent (:5–12, pinlerde AUDITINTENT) de kalıcı merkezi append kanıtı değildir.

## Sahiplik ve sağlayıcı değişimi

K-14’ün ayrı uzun sınıf/yalnız uzatma kararları yeniden açılmaz. [8 Aralık aktarımını kaydeden DRAFT-02](../pvg-mod0230-audit-event-v1-2026-12-08/DRAFT-02.md):82 ve 21 Aralık kabulü:34 sayısal audit yılını seçen rolü **QPPV** olarak korur; **yıl TBD**. FU03:653,740’daki eski QA+ruhsat sahibi belirleme notu güncel QPPV sahipliğinin yerine okunmaz; tarihli doğrulanmamış mevzuat notu süre seçimine çevrilmez.

| Rol | Durum |
|---|---|
| QPPV klinik/yıl karar rolü | Kişi/delege ve sayısal karar TBD |
| QA, ruhsat sorumlusu, Hukuk | Gerekli ortak düzenleyici/lisans gözden geçirme ve imza eşlemesi TBD |
| Compliance/legal-hold/records-retention | Case/evidence hold, release ve retention sahibi TBD |
| Audit-owner Ali | Teknik audit uygulama uyumu; klinik/legal-hold otoritesi yerine geçmez |

S→M’de FU03 pack, resolver/policy/seed ve audit kuyruğu aynı baytlardır. M’de yeni DL-1/2 kabul-02 ve DL-3 kabul-02/DL-4 kabul-01 kayıtları vardır: kayıtları sırasıyla E2/E4/E4/E4 accepted/WP Done der; bu görev koşuları yeniden ölçmedi. Audit kuyruğu yalnız DL-1 ACCEPTED ve DL-2 INTEGRATION_READY taşır. Seçili KABUL envanterinde DL-5/6 kaydı görülmedi; tüm ref/ledger keşfi yapılmadı. Bunlar PVG tüketimi, DL-6 yıl kararı veya Ali’nin ayrı PVG kod izni sayılmaz. 21 Aralık:35 ve FU03:872–876’daki kalan bağımlılıklar korunur.

**Tek ilk kapsam önerisi:** Mevcut M103-RETENTION kaydını audit/case/evidence, rol, tetik, hold/release, kaynak sürümü ve gerekli kabul kanıtı matrisi olarak olgunlaştır; sayı veya uygulama üretme. Yeni indeks/FU/pack/kimlik, TTL/cleanup/delete işi ve politika yoktur. Kısmi inceleme: tam Blueprint/ref/Platform/runtime/ledger ve discovery yok; hukuki/klinik uygunluk değerlendirilmedi. Normal sahip imzaları, bağımsız kabul ve operasyonel kapılar ayrıca gerekir; DenyAll ve mobil NO-GO değişmez.
