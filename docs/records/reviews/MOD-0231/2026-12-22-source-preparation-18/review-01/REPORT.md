# MOD-0231 evidence comparison — independent preparation review 01

2026-12-22. **Hüküm: KOŞULLU.** Tek LOW kaynak-doğruluğu düzeltmesi aşağıdadır. Bu hüküm yalnız belge önhazırlığı içindir; formal/HIGH pack approval, normal prompt/dispatch review, ürün/test GO veya PASS değildir.

Requested profile: inherited Codex, override yok. Actual model/effort: unknown/unmeasured. Kaynak R=`C:/Users/epenc/.codex/worktrees/pvg-ct-handoff/ERP-vNext-git`, S=`4eb76a8de2eca2708c926ccec1cb44bad93a46c4`; S, ExpectedHEAD değildir. W cwd ve R değiştirilmeyen kaynaklardır.

## Donmuş girdi ve kaynak doğrulaması

Üç yazar belgesinin tam metni okundu. Ölçülen SHA256 değerleri görevdeki donmuş değerlerle eşleşti:

| Dosya | SHA256 |
|---|---|
| MOD-0231-EVIDENCE-SOURCE-COMPARISON.md | 171c3f2507f1aef12906dfd68dbd5569de64ec981f095c8be0822182f0dbd7bb |
| SOURCE-PINS.json | 8d00e1e5f1ee57f0165f58dd6a6328404d6de2d1e0efde3ab9effc188b706cf8 |
| REPORT.md | 631f71e858509ace4d545e1f5e7cf38738cbe597606693c6ff8bf9c6441380e9 |

SOURCE-PINS.json içindeki 22 kaynağın S:path Git ham bayt SHA256, blob, byte ve logical-line değerleri bağımsız salt-okunur okumayla eşleşti. Manifestin seçili read_extent aralıkları okundu: PACK, DOMAIN, EPACK, EDOMAIN; GUARD, VALIDATOR, SERVICE, HANDOFF, LIFECYCLE; ENTITY, MODELS, REQUESTS, HANDLERS, STATE, ACCESS, CONTROLLER, REPO, BASE, SCHEMA; DISCOVERY, INTEGRITY, DISPOSITION. Blobun tamamını hashlemek tam semantik denetim sayılmadı. AGENTS.md ve ilgili daima kuralları (multi-tenancy, security-jwt, git-safety, code-style, docs-organization, cross-module-change-consent) de okundu. İlk kural okumaları W'den yapıldı; R:S kaynak okumalarıyla tamamlandı. Bazı büyük birleşik araç çıktıları kesildi; ilgili doğrudan kaynak aralıkları daha küçük okumalarla tamamlandı.

Gelecek hedef `docs/roadmap/plans/pvg-next-preparation-2026-12-22/MOD-0231-EVIDENCE-SOURCE-COMPARISON.md` esas alınarak dokuz Markdown bağlantısının normalleştirilmiş hedefi S'de çözüldü. Önceki mapping/consumer/test-brief belgelerinin tüm içeriği yeniden denetlenmedi; bağlantı varlığı içerik kabulü değildir.

## Bulgu

**F-01 — LOW — toplu sorgu satır sayısı ifadesi tekilleştirmeyi atlıyor.**

- Path/line: `MOD-0231-EVIDENCE-SOURCE-COMPARISON.md:31` (gelecek repo hedefi yukarıdadır).
- İfade: `each requested object gets a row, possibly empty`.
- Actual source: S:`services/Diten.Platform/src/Diten.Platform.Application/Features/EvidenceLinking/EvidenceLinkingHandlers.cs:528–558`, blob `57eb44ac242c413ba54c24922e9da6d6ba992829`. `seen` HashSet'i normalize edilmiş Module/ObjectType/ObjectId/ObjectVersion birleşimini tekilleştirir (528–547); çıktı `objects.Select` üzerinden üretilir (553–558). Sayı üst sınırı ise tekilleştirmeden önce giriş sayısına uygulanır (516–525).
- Gerekçe: Aynı normalize edilmiş ObjectRef iki kez gönderilince iki çıktı satırı vaat edilmez. Belgeden gelecekte giriş sırası/sayısı bazında eşleme çıkarılması yanlış olur. Ana completeness/authority sonucunu değiştirmez.
- Dar fix: yalnız ilgili cümleyi `Bulk maximum 100 input entries; each distinct normalized requested ObjectRef gets one row, possibly empty; duplicate references coalesce.` biçiminde netleştirin. Yeni kod, adaptör veya test talebi yoktur.

Donmuş yazar belgeleri değiştirilmedi. Root bu bulguyu benimseyip dar belge revizyonunu ayrı pinle ele almalıdır; inceleme revize edilmemiş girdiye aittir.

## Kaynakla uyumlu kalan sonuçlar

Selected retrieval zincirinde tenant ve soft-delete filtresi BASE:22–27,75–79 ile REPO:25–85 tarafından destekleniyor; by-id aktiflik zorlamıyor, object/reverse sorgularının aktiflik/sürüm davranışları ayrılıyor. CONTROLLER:20,58–92 permission attribute kanıtıdır, ölçülmüş JWT/HTTP sonucu değildir. HANDLERS:628–646 koşullu belge-read kontrolünü yapar; object/by-id aynı access gate'i çağırmaz. Belge controller yorumunu gerçek çağrının yerine geçirmemiş, yabancı domain güvenliğinin tamamını kabul etmemiştir.

PVG VALIDATOR:111–126 caller bool portunun null/false kararını sabit nedenlere çevirir; 144–146 yalnız referans koleksiyonunun boşluğunu kontrol eder. HANDOFF:string koleksiyonu Platform Guid LinkId eşitliği veya sorgu entegrasyonu kanıtı değildir. SERVICE'in okunan metotları retrieval çağırmaz. Bu sınırlı kaynaklarda requirement catalog/version/issuer/pending üreticisi bulunmadığı sonucunun kapsamı açık tutulmuştur.

EPACK:45–50 ve ENTITY:15 tüketici completeness sınırını destekler. PACK:55–102,233,252,261–276 teknik/preparation rolü ile klinik/operasyonel onayı ayırır. Belge hiçbir kişiyi, katalog kimliğini veya klinik authority'yi kendisi atamamış; AT/MOD-0031/MOD-0234/QPPV görüşmesini açık karar olarak tutmuştur. MODEL DTO serbest metni ve GUID/version alanları otomatik safe payload sayılmamış; MOD-0019, audit, workflow ve clinical signoff sınırları açık kalmıştır.

## Kısmi inceleme ve yürütme sınırı

Actual product/test/build/restore/install/checker/scratch/runtime execution **0**. Discovery/preflight/check-report tekrar çalıştırılmadı. INTEGRITY'deki producer 3/check 0/696 refs Root'un kayıtlı delilidir; burada yalnız okundu. Blueprint XLSX açılmadı, 696 ref semantiği ve tüm pack scope'ları taranmadı. DocumentAccessEvaluator içi, alternatif DI/repository bağları, diğer Platform/CRM yüzeyleri, dirty/hidden/later-pushed/other-machine/unregistered işler denetlenmedi. Kod incelemesi klinik politika veya tüm audit/security kabulü üretmez.

Yalnız salt-okunur kaynak/metadata/hash/bağ hedefi okumaları yapıldı; repo/Git mutasyonu, ağ/dış mesaj, ürün veya yabancı-domain yazısı yok. Yazılan tek çıktılar bu sibling `review-01/REPORT.md` ve `review-01/FINDINGS.json` dosyalarıdır. İnsanların/delegelerin/QA/QPPV'nin TBD'leri, version-bound pack approval, registered WP/queue, ExpectedHEAD, ölçülmüş profil, normal dispatch kapıları ve ayrı Root code GO açık kalır.
