---
date: 2026-12-23
modules: [MOD-0231, MOD-0232]
status: scope-selected-approver-designated
source_commit: f54b8fbbcc4194b59c8f88fac6aba4fde0df3b2d
human_high_approval_received: false
implementation_authorized: false
---

# Ali'nin dar kapsam kararı ve HIGH onaylayıcı seçimi

Kaynak: kullanıcının bu CT sohbetine ilettiği Ali mesajı, 2026-12-23. Doğrudan kararlar:

- “AT bir rol etiketi; kişiye bağlı değil.” AT için kişi ataması aranmaz; paket owner:AT korunur.
- “MOD-0231 dar kapsam: Ali seçiyor — önerdiğin kapsam (yalnız yeni test dosyası, sıfır yeni ürün tipi) uygun. Bu Ali'nin kararıdır, 2026-12-23.” Seçim mevcut koşullu DL-3 producer-only önerisi ve tek `services/Diten.PvgService/tests/Diten.PvgService.CaseProcessing.Tests/PvgCaseProcessingHandoffBoundaryTests.cs` yolu içindir; tüketici kabulü veya yeni ürün tipi izni çıkarılmaz.
- “MOD-0231 ve MOD-0232 HIGH onayı: Beste verecek (paketlerin yazarı değil, listede HIGH yetkili). Paketlerin tam yolunu ve sha256 özetini içeren kısa onay isteğini Beste'ye kendin hazırla; Beste'nin onay cümlesi gelince satırı sen yaz.”

Beste'nin belirlenmesi henüz Beste'nin onayı değildir. Onay defterine satır eklenmedi; mevcut resmî/HIGH UYGUN incelemeler insan imzasının yerine geçirilmez. AT adına kişi veya GitHub hesabı türetilmez. Liste kaydı K2 için Bestepul/bestepullukcu-alt HIGH=evet, yazar kaydı K5/ElikPenco HIGH=hayırdır; farklı kişi ayrımı korunur. Normal onay satırında gerçek yazar/PR açan ve onaylayan hesabı ayrıca bağlanacaktır.

| Paket tam yolu | Ham Git SHA-256 @f54b8fbbcc4194b59c8f88fac6aba4fde0df3b2d |
|---|---|
| execution/domains/pharmacovigilance/module-packs/MOD-0231-case-processing.md | b5a0eec6b9865b6c5175bed1a010196787ac7165ed4a402a6c2058a8a645c12c |
| execution/domains/pharmacovigilance/module-packs/MOD-0232-meddra-coding.md | 63a574a4cdd8e37dfabff26ad5faccc48efecc144d511e6289d40af60c3d10f3 |

Beste'ye sunulacak istek docs/roadmap/plans/pvg-next-preparation-2026-12-22/BESTE-HIGH-APPROVAL-REQUEST.md dosyasında hazırlanır. Onay cümlesi geldiğinde kaynak sürümünün değişmediği doğrulanır; normal araçla HIGH satırı oluşturulur ve kapılar çalıştırılır. Bu kayıt kod, çalıştırma, operasyon, merge veya başka domain izni değildir. Kullanıcının kendi CT dalına kalıcı normal push izni ayrı ve geçerlidir; bu küçük kayıt çalışmasında yeni push zorunlu değildir.
