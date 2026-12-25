# MOD-0230 vaka kabul formunda alınma ve farkına varma anları

**Kılavuz yazarı için iç kaynak notu.** Yeni vaka kabul taslağında **Alınma Anı (UTC)** (`ReceivedAtUtc`) ve **Farkına Varma Anı (UTC)** (`AwarenessAtUtc`) ayrı, zorunlu alanlardır [1–2]. Paket, farkına varma anını şirkette bir kişinin asgari bilgiyi ilk öğrendiği an olarak tanımlar [7]. Dolayısıyla bilgi bir çalışana daha önce ulaştıysa iki an farklı olabilir. Ekranda gösterilen Türkçe adlar kullanıldığında hangi anın kastedildiği açıktır.

**Yeni formda değer nasıl oluşur?** Kullanıcı alınma anını girdiğinde aynı değer farkına varma alanına yazılır. Kullanıcı farkına varma alanına kendisi müdahale etmediği sürece, alınma anında yaptığı sonraki değişiklikler de ikinci alana yansır. Kullanıcı farkına varma alanındaki değeri elle değiştirdiğinde izleme durur. Ardından alınma anını tekrar değiştirse bile ikinci alandaki kendi seçimi korunur. Bu davranış yeni taslağa özgüdür. Kod, mevcut bir taslak düzenlenirken bu iki alan arasındaki izlemeyi kurmadan döner [3]. Ekran testindeki adımlar ilk eşleşmeyi ve elle girilen daha erken değerin korunmasını gösterir [4].

**Hangi sıralama geçerlidir?** Servis, farkına varma anı alınma anından sonraysa farkına varma alanı için `AwarenessAfterReceived` hatası üretir. İki an eşitse veya farkına varma daha erkense bu karşılaştırma hata üretmez. Alanın boş olması ve desteklenmeyen bir değer içermesi ayrıca denetlenir [5]. Uygulama testinde, diğer alanları geçerli bir istekle eşit ve daha erken değerlerin aynen saklanması beklenir. Ayrı bir test, daha sonraki değer için ret bekler [6]. Bu beklentiler formu kullanan kişiye kayıt izni verildiğini göstermez.

**Kılavuzda açık bırakılacak karar.** Formun önerdiği varsayılan değer, hangi zaman damgasının güvenilir sayılacağını belirlemez. Bu konu farmakovijilans süreç sahibinin (QPPV) kararını bekler. Bildirim saatinin ve yasal son tarihin belirlenmesi MOD-0233 Reporting & Submissions kapsamındadır [7]. İki kutuda aynı değerin görünmesinden yasal sürenin başladığı veya hesaplandığı sonucu çıkarılamaz.

| Kaynak | Repo yolu ve satırları |
| --- | --- |
| [1] Türkçe etiketler | `frontend/Diten.Web/Resources/Views/Pharmacovigilance/CaseIntakeTriage/CaseIntakeTriageIndex.tr.resx` 47, 108 |
| [2] Formdaki iki zorunlu giriş | `frontend/Diten.Web/Views/Pharmacovigilance/CaseIntakeTriage/_Form.cshtml` 74–79 |
| [3] Yeni formdaki izleme | `frontend/Diten.Web/wwwroot/assets/js/Pharmacovigilance/CaseIntakeTriage/form.js` 57, 169–181 |
| [4] Elle seçimin korunması | `frontend/Diten.Web/tests/pvg-case-intake-triage-ui.test.js` 957–964 |
| [5] Servis doğrulaması | `services/Diten.PvgService/src/Diten.PvgService.Application/RegPvBase/PvgIntakeDraftValidator.cs` 265–277 |
| [6] Servis testindeki beklentiler | `services/Diten.PvgService/tests/Diten.PvgService.RegPvBase.Tests/PvgIntakeDraftApplicationServiceTests.Revision04.cs` 107–132 |
| [7] Alan tanımı ve sahiplik | `execution/domains/pharmacovigilance/module-packs/MOD-0230-case-intake-triage.md` 16, 929, 942, 1316, 3274–3275 |

**Kaynak sürümü** · `602187b35a9ba96f417d7be60afee7b33e911101`
**İnceleme sınırı** · Kod ve mevcut testler okundu. Test ve canlı ekran doğrulaması yapılmadı. Operasyonel kullanım kapalıdır.
**Tarih** · 2026-12-08 (Asia/Baku)
