# Beste — MOD-0231 ve MOD-0232 HIGH onay isteği

Durum: TASLAK / onay bekliyor; gönderim veya alınmış onay kaydı değildir. Kaynak commit: `f54b8fbbcc4194b59c8f88fac6aba4fde0df3b2d`. Aşağıdaki SHA-256 değerleri bu commit'teki ham Git paket baytlarına aittir.

Beste merhaba,

Aşağıdaki iki paket sürümü için HIGH onayını rica ediyorum. Her ikisinin aynı özetlere bağlı resmî ve bağımsız HIGH incelemeleri UYGUN; yazar kişi K5, onaylayacak kişi Beste/K2 olarak ayrı tutuluyor. AT rol etiketi değişmiyor.

1. `execution/domains/pharmacovigilance/module-packs/MOD-0231-case-processing.md`
   SHA-256: `b5a0eec6b9865b6c5175bed1a010196787ac7165ed4a402a6c2058a8a645c12c`
   Başlatılabilecek dar kapsam: Ali'nin 2026-12-23 kararıyla yalnız yeni `services/Diten.PvgService/tests/Diten.PvgService.CaseProcessing.Tests/PvgCaseProcessingHandoffBoundaryTests.cs`; sıfır yeni ürün tipi. Koşullu paket içi DL-3 producer-only test önerisi.
2. `execution/domains/pharmacovigilance/module-packs/MOD-0232-meddra-coding.md`
   SHA-256: `63a574a4cdd8e37dfabff26ad5faccc48efecc144d511e6289d40af60c3d10f3`
   Dar kapsam: yalnız mevcut `services/Diten.PvgService/tests/Diten.PvgService.MeddraCoding.Tests/MeddraCodingInMemoryServiceTests.cs`; ilk19/T2, 17 deny +2 allow plan hücresi. Diğer62 hücre ertelenmiş; mevcut correlation Fact ve diğer testler korunur.

Onay bu sürümler ve dar test kapsamları içindir. Operasyonel kullanım, yeni ürün tipi, sözlük içe aktarma veya geniş kapsam açılmaz; gerçek uygulama satırı/istem, normal kapılar ve CT kod GO tamamlanmadan kod başlamaz. Bu istem merge izni içermez.

Uygunsa şu cümleyle yanıtlayabilirsin (örnek yanıt; henüz verilmiş onay değildir):

> Beste olarak yukarıdaki tam yolları ve SHA-256 özetleri belirtilen iki paket sürümünü, belirtilen dar test kapsamlarıyla HIGH düzeyinde onaylıyorum.
