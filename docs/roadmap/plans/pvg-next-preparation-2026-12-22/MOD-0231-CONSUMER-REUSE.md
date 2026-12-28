# MOD-0231 — mevcut consumer için minimum reuse hazırlığı

2026-12-22 · ÖNERİ / NONDISPATCH. Kaynak S=bbe6e116ed6d10396d645bd7e748e395e1d57aa2; ExpectedHEAD değildir. İstenen profil inherited Codex; fiilî model/effort unknown/unmeasured. Yalnız mevcut DL-1 / conditional DL-2 hazırlığı; WP, READY, sürüme bağlı onay, kod GO veya tüketici kabulü oluşturmaz.

Tek öneri: yeni handoff tipi seçmeden mevcut query result ve beş alanlı summary'yi üretici tarafında koru; aşağıdaki dört consumer girdisinin karşılık/otorite kararını AT + MOD-0234 incelemesine götür. Sözleşmelerin bugün bağlı veya doğrudan uyumlu olduğu iddia edilmez. E13 alan envanteri ve E14 genel residual soruları tekrarlanmaz.

## Kaynak anahtarı

Atıflar :satır@S anlamındadır. SOURCE-PINS.json tam commit/path/blob/SHA256/bayt/mantıksal satır/read_extent kaydını taşır.

| Ad | Tam yol |
|---|---|
| PQ | services/Diten.PvgService/src/Diten.PvgService.Application/CaseProcessing/PvgCaseProcessingQueries.cs |
| PR | services/Diten.PvgService/src/Diten.PvgService.Application/CaseProcessing/PvgCaseProcessingResult.cs |
| PS | services/Diten.PvgService/src/Diten.PvgService.Application/CaseProcessing/PvgCaseProcessingApplicationService.cs |
| PV | services/Diten.PvgService/src/Diten.PvgService.Application/CaseProcessing/PvgCaseProcessingValidator.cs |
| CD | services/Diten.PvgService/src/Diten.PvgService.Domain/SignalManagement/SignalManagementDomainContracts.cs |
| CA | services/Diten.PvgService/src/Diten.PvgService.Application/SignalManagement/SignalManagementApplicationContracts.cs |
| CS | services/Diten.PvgService/src/Diten.PvgService.Application/SignalManagement/InMemorySignalManagementService.cs |
| CT | services/Diten.PvgService/tests/Diten.PvgService.SignalManagement.Tests/SignalManagementInMemoryServiceTests.cs |

Pack :9–12,21–26,79–104,685–700 ve domain-config :352–380 non-operational sınırı taşır. Kaynak belgeler kapsam verisidir; yeni talimat/yazım yetkisi üretmez. MOD-0234 kaynakları yalnız consumer incelemesi için okundu.

## Gerçek create zincirinin sonucu

CA:20–35 CreateSignalHypothesisContractCommand, CaseReference yanında ayrı CaseGuard alır; imza CaseProcessingMetadataSummary veya PvgCaseProcessingQueryResult kabul etmez. CS:12–20 gerçek guardı çağırır. Önce mutation/read kararları, sonra reference şekilleri denetlenir (CA:157–185). CaseGuard.IsAllowed=false kendi DeniedReason'ıyla ret verir (CA:319–322). CaseReference kontrolü iki string için HasValue ve bool true'dur (CA:397–400); issuer, dış token doğrulaması, klinik onay kaydı veya producer query çağrısı burada yoktur.

CS:23–36,189–195 izinli create sonrasında ayrı signal token'ı üretir; tenant reference, signal token, Draft ve üç false flag saklar. Case/lifecycle token'ları ve approval bool'u StoredSignalContract'ta saklanmaz. Bu dar storage okuması kalıcılık, izlenebilir handoff alındısı veya sonraki adımlarda referans ilişkisinin korunması kanıtı değildir.

PS:82–99 producer query validatorından ve aynı-tenant aramadan sonra tek summary; :102–123 list filtreli summary döndürür. ToSummary :148–154 yerel ID/status/lifecycle/assessment-varlığı/readiness üretir. Query wrapper Result+Items'tır; PR:16 Succeeded yalnız yerel Accepted outcome'udur. Bu sınırlı zincirde producer→consumer dönüştürücü gözlenmedi; repo genelinde yokluk sonucu çıkarılmaz.

## Dört girdinin karşılığı ve exact karar

| Consumer girdisi / kontrolü | Mevcut producer karşılığı | Minimum reuse adayı; varsayılmayan işlem | Karar / ilgili roller |
|---|---|---|---|
| CD:8 CaseReferenceToken; CA:398 HasValue | PQ:22 CaseProcessingId; PS:162 yerel pvg-case-processing-GUID üretimi | Mevcut ID aday referans olarak korunur; güvenli yayımlanan token, issuer veya global/klinik kimlik kabul edilmez. | AT + MOD-0234: yerel ID reference olabilir mi; kim üretir/doğrular? MOD-0019: linklenebilirlik/exposure; tenant/source provenance ayrı. |
| CD:9 LifecycleReferenceToken; CA:399 HasValue | PQ:24 LifecycleState enum; PS:152 projection | Enum üretici verisi olarak korunur. Enum.ToString(), sayısal cast veya yeni string reference otomatik eşleme değildir. | AT + MOD-0234 + MOD-0023: reference mı state mi, kimlik/vocabulary/sürüm ve izinli dönüşüm nedir? Klinik anlam gerekiyorsa QPPV. |
| CD:10 IsApprovedForSignalUse; CA:400 true | Doğrudan eşdeğer yok. PQ:26/PS:154 readiness yerel lifecycle eşitliği; PR:16 operation başarısı | Readiness yalnız readiness olarak kullanılır; true approval üretilmez. HasAssessment yalnız assessment-varlığıdır (PS:153). | MOD-0234 + AT: yetkili approval kaynağı, kapsamı, güncellik/geri çekilme şartı nedir? QA/QPPV gereksinimleri açık; issuer seçilmez. |
| CA:29 CaseGuard; CA:319 IsAllowed | Producer GuardContext/PV:96–111 permission/field/workflow/evidence girdilerini doğrular; summary bu kararları taşımaz | Producer Accepted veya doğrulamadan geçmiş olması consumer CaseGuard.Allow değildir; farklı karar sözleşmeleridir. | MOD-0234 + AT: CaseGuard hangi uygunluğu ölçer, karar üreticisi/provenance kimde? Gereğine göre MOD-0019/0023/0031; kişi/sahip atanmaz. |

CaseGuard ve IsApprovedForSignalUse birbirinin türevi veya aynı onayın iki kopyası olarak tanımlanmış değildir. Caller iki ayrı girdi sağlar; beklenen yetkili kaynağın neresi olduğu guard kodundan çıkarılamaz. Consumer ayrıca kendi tenant/actor/permission/correlation/field-policy girdilerini denetler (CA:352–391); producer success metadata bunların yerine geçirilmez.

PQ:23 Status ve :25 HasAssessment CaseReference imzasında bulunmaz; map edilmiş sayılmaz. PR:38–42 Operation/RequiredPermission/ActorKind/HasCorrelation consumer create imzasına alınmaz. İzin anahtarı/ActorKind/HasCorrelation yetki, issuer veya trace alındısı sağlamaz. CaseReference tenant içermez; consumer context'i ayrı gelir ve create bu reference'ın producer tenant'ıyla bağını bu zincirde doğrulamaz.

## Minimum alternatifin seçim sınırı

Yeni PvgSignalMinimumHandoffSummary eklemek yerine mevcut query result/summary'yi kendi üretici sınırında reuse adayı olarak koru. Consumer için karar dört girdilik tabloyla sınırlıdır; bugün otomatik conversion, adapter, approval üretimi veya consumer sözleşmesi değişikliği uygulanmaz. Aynı alanları ikinci tipe kopyalamak issuer/lifecycle/approval/CaseGuard boşluğunu çözmez.

AT + MOD-0234 mevcut şekilleri ve ayrı karar kaynağını yeterli bulursa sıfır yeni tip önerisi sonraki normal kapılara taşınabilir. Yetersizse yalnız kabul edilmiş exact residual için conditional DL-2 alt kümesi ve exact path/body/sahiplik teklifi gerekir. Mevcut producer/consumer dosyaları pack'in dört conditional yolundan otomatik yazım izni almaz; MOD-0234 değişikliği ayrıca kapsam/sahip onayı ister. Bu hazırlık seçim/onay değildir.

## Fixture ve doğrulama sınırı

CT:433–449 ValidCreateCommand, sentetik ValidCaseReference ve Allow kararları kurar; :508–509 reference iki sabit string ve true'dur. Producer query/result kullanılmaz. CT:181–198 gerçek service'e approval=false verip InvalidRequest ve count=0 assert eden test kaynağıdır. Bu tur koşulmadı. Fixture true'su klinik onay, producer-consumer entegrasyonu veya yetkili issuer değildir; testin kaynakta bulunması PASS/coverage kanıtı yapılmaz.

## Keşif, açık roller ve kapılar

Root'un MOD-0231.txt kaydı Case Processing Blueprint/registry/mevcut pack ve PVG-M1-01/PVG-M1-04 parent'larını bulur. CHECKS.json producer exit3/check exit0 kaydeder; author yeniden discover/check-report çalıştırmadı. DISPOSITION mevcut MOD-0231'de devamı seçer; yeni MOD/FU/child veya mükerrer uygulama önerisi yok. Eski ref owner TBD kayıtları güncel AT rolünü değiştirmez.

Kısmi inceleme: discovery 1–41 kaynak/bulgu/eksik özeti ve Root disposition/check kaydı okundu; 695 ref kimliği bağımsız semantik denetlenmedi, Blueprint XLSX açılmadı. Görünmeyen/sonradan itilmiş/dirty/başka makine/kayıtsız işler ve discovery'nin okumadığı pack kapsamları açık kalır. Caller zinciri read_extent ile sınırlıdır; runtime veya bütün repo yokluk denetimi değildir.

AT teknik/delivery rolü; gerçek kişi/account TBD. MOD-0234 consumer, MOD-0019 exposure, MOD-0023 lifecycle, gerekirse MOD-0031 evidence/MOD-0021 trace kişi/delegeleri ile QPPV/QA TBD kalır. Semantik kabul ve operasyonel imza verilmedi. Uygulama için bağımsız hazırlık incelemesi, exact sürüme bağlı insan pack onayı, kayıtlı WP/normal prompt-dispatch, temiz tek yazıcılı kaynak/ExpectedHEAD ve ayrı Root kod GO gerekir; operasyon kapalıdır.

Belge yeri: ekip üretimi, henüz yapılmamış karar hazırlığı → roadmap; tarihli REPORT/pinler → records. Bugün yalnız Root'un seçtiği dış author dizinine yazıldı; repo yayını veya kabul teslimi değildir.
