# MOD-0232 — sözlük gerektirmeyen sözleşme testleri

> 2026-12-22: Bu adayın sonraki teknik hazırlığı [MOD-0232 hazırlık sonucu](../pvg-next-preparation-2026-12-22/MOD-0232-DL2-PREPARATION.md) içinde tamamlandı ve bağımsız belge kontrolü UYGUN geçti. Bu bağlantı normal READY/istem, paket onayı veya kod GO değildir; aşağıdaki tarihsel adayın sınırları korunur.

**ÖNERİ / NONDISPATCH / 2026-12-21.** Gelecek istem hazırlığıdır; normal prompt-Gate/READY adayı veya çalıştırma talimatı değildir. Önerilen iş paketi adı: “MOD-0232 sözlük gerektirmeyen sözleşme test eksiklerinin tamamlanması”. WP/kuyruk kimliği henüz yok; numara üretilmedi. Kapsanan öneri dilim: **MOD-0232 DL-2** — pack-içi yeni tabloya göre DL-1'den bağımsız, mevcut non-operational sözleşmelerin sözlük gerektirmeyen test eksikleri. DL-1 çekirdek kayıt sözleşme sınırı bu istemin kapsamı değildir; tüm pakete yetki yok. Bunlar yalnız pack-içi öneri dilimlerdir, kayıtlı kuyruk/WP kimliği değildir.

| Gelecek yürütme künyesi | Durum |
|---|---|
| Expected HEAD / code worktree / branch | TBD; kaynak pin commit'i gelecekteki Expected HEAD değildir |
| WP/kuyruk kaydı ve yürürlük / normal prompt gate / READY | Henüz yok / çalıştırılmadı |
| Paket sürümü / bağımsız inceleme / yetkili account / HIGH onayı | Pack SHA-256 63a574a4cdd8e37dfabff26ad5faccc48efecc144d511e6289d40af60c3d10f3; resmî UYGUN: docs/records/reviews/MOD-0232/2026-12-21-63a574a4-formal-02.md; ayrı HIGH UYGUN: docs/records/reviews/MOD-0232/2026-12-21-63a574a4-high-03.md. İnsan paket onayı, account ve dağıtım kapıları tamamlanmış sayılmaz |
| Draft model policy / istenen model-effort / mode kilidi | Gelecek normal süreçte TBD; fiilî bu yazar modeli/effort'u unknown/unmeasured |

Ali'nin «Evet, hepsini kabul» sözü M1-05 D1–D4, M1-04 ve M1-03 kaynak önerilerine aittir. Aşağıdaki yedi aile ayrı gap-list hazırlığından gelir; o sözle kabul edilmiş veya uygulamaya yetkilendirilmiş sayılmaz. Gap-list için bildirilen “UYGUN” sonucu yalnız listedir; bu isteme, pack'e veya koda taşınmaz. Kaynak: `pvg-moddra-contract-gap-20261221-08/author/revision-01/CONTRACT-TEST-GAPS.md`, SHA-256 `3f4270ac2c89873f9390913def1facb26a296e52b1f9622208715e173f81ad0f`; yanındaki SOURCE-PINS.json kaynak bağıdır.

## Gelecek yalnız-test allowlist önerisi

Yalnız mevcut iki dosya değişebilir; yeni dosya, proje/bağımlılık değişikliği yok:

- `services/Diten.PvgService/tests/Diten.PvgService.MeddraCoding.Tests/MeddraCodingContractTests.cs` (T1).
- `services/Diten.PvgService/tests/Diten.PvgService.MeddraCoding.Tests/MeddraCodingInMemoryServiceTests.cs` (T2).

Üretim kaynakları SALTOKUNUR: `services/Diten.PvgService/src/Diten.PvgService.Application/MeddraCoding/MeddraCodingApplicationContracts.cs` (A), aynı dizindeki `InMemoryMeddraCodingApplicationService.cs` (S), `services/Diten.PvgService/src/Diten.PvgService.Domain/MeddraCoding/MeddraCodingDomainContracts.cs` (D). Mevcut test csproj salt-okunur. Gerçek üretim guard/service dalını çağır; guard kopyası veya bekleneni döndüren mock kanıt değildir. Başka modül veya ortak kod değişikliği gerekirse CT'ye DUR bildir; bu allowlist genişlemez.

| Ayrı değerlendirilmesi gereken aday aile | Üretim dalı ve no-dictionary fixture / beklenen sonuç |
|---|---|
| Context/actor yokluğu | T2; beş servis metodu, tenant/actor/type boş veya whitespace; read correlation 129. MissingServerTenantContext/MissingActorContext/InvalidCorrelationContext; ret, boş Records, gözlenebilir metadata/count korunur. |
| Guard bağlantısı | T2; propose/review'de her mutation guard tek tek ret; get/list permission/field çapraz hücreleri. Gerçek ret nedeni ve boş Records; Proposed metadata/count korunur. Denied propose için Draft hücresi de Draft/HasProposedTerm=false kalır. |
| Review önkoşulu | T2; proposal yokken Reviewed → InvalidRequest; Draft/false/count korunur. Mevcut theory'ye Proposed ve tanımsız enum hücreleri. |
| Varlık gizleme | T2; foreign review ve missing propose/review → aynı operasyon için NotFound ve aynı güvenli çıktı şekli; owner metadata/count korunur. HTTP 404 kanıtı sayılmaz. |
| Karışık tenant liste | T2; iki tenant birlikte kayıtlı, kendi pozitif kayıt assert'i, yabancı get NotFound, yalnız harf case'i farklı tenant çifti ve tr-TR hücresi; kültür finally restore. S'nin Ordinal karşılaştırması doğrudan ölçülür. |
| Eksik operand / token sınırı | T2 source case/lifecycle ve target whitespace → InvalidRequest; T1 her opaque token hücresinde boş/whitespace/tab, 128 pozitif, 129 ret; CODESET hücresi dahil. Mevcut dört negatif tekrar eklenmez. |
| Allowed çıktı sınırı | T2 beş public metot; gerçek dolu allowed sonuçlarda Metadata tam module/operation/result ve record tam CodingWorkItemReference/ReviewStatus/HasProposedTerm. Girişte gerçekten bulunan farklı sentetik canary'ler çıktıdan yok; üretilmiş work-item ID kalabilir. Serializer casing mantıksal üyelerden ayrılır. |

Fixture yalnız sentetik harf/token, opaque sürüm etiketi, tenant/actor/reference metadata ve boş/sınır operandlarıdır. Gerçek MedDRA terimi/kodu/hiyerarşisi/örnek değeri, lisanslı dosya, seed veya fixture kullanılmaz. Her senaryo ayrıntısı pinned gap-list matrisiyle karşılaştırılmalıdır. Önce mevcut assert'lerle çakışmayan en küçük hücreler seçilir.

Gözlenebilirlik yalnız StoredItemCount ile CodingWorkItemReference/ReviewStatus/HasProposedTerm'dir. Proposed opaque term/version/code/hierarchy bytes'ının değişmezliği bu public metadata ile kanıtlanamaz. Yeni API, reflection veya observability hook açılmaz. S bugün ProposedTerm'i günceller; append-only klinik recode veya immutable snapshot teslim etmiş gibi assert kurulmaz. 27 metot/114 Assert statik envanterdir; PASS, koşmuş vaka veya coverage oranı değildir. Injected guard kararı gerçek RBAC, audit delivery veya klinik kabul değildir.

## Gelecek doğrulama ve teslim önerisi

Yalnız normal yetki/istem kapıları tamamlanıp bağımsız işçi görevlendirildiğinde test projesinin hedefli çalıştırılması, ilgili mevcut üretim guard dalını kontrollü bozunca hedef assertion'ın kırıldığını ve üretim kaynağı eksiksiz geri geldikten sonra hedefli testlerin geçtiğini gösteren kanıt planlanır. Bu öneri bugün mutasyon/çalıştırma izni vermez; salt-okunur üretim allowlist'ine gelecekte açık yetki ve kontrollü ortam olmadan dokunulamaz. Başarısızlık ürün değişikliği gerektirirse CT'ye DUR; testi zayıflatma. Rapor exact diff, test komutu/exit, gerçek vaka sayısı ve koşmayanları ayırır; lisans/klinik/runtime E5 iddiası kurmaz.

Bu hazırlıkta test/kod yazılmadı veya koşturulmadı; ürün kodu, import/aktivasyon/rollback, runtime, API/host/DI, persistence/Mongo, UI/Gateway, export, partner/AI seçimi, approvals/reviews/queue yazımı ve Git push/PR/merge kapsam dışıdır. Eski rev23 Codex seçimi aktarılmadı; 21 Aralık ayrı insan seçimiyle bu paketin resmî ve HIGH incelemeleri Codex ile tamamlandı. İnsan paket onayı ve gelecek işin normal mode/account/istem/dağıtım kapıları tamamlanmadı. Pack revision-02'deki altı sütunlu dilim tablosu normal onay/inceleme kapısını atlatmaz. Bu taslak dağıtılamaz.
