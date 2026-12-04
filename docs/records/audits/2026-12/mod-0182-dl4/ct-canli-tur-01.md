# MOD-0182 DL-4 / FIX-01 — CT canlı tur kaydı (zh ve ar etiket önizlemesi ve PDF)

- **Tarih:** 2026-12-04, 17:15–17:21 (Europe/Istanbul). **Yazan:** merkez CT (Beste adına). Bu kayıt push, PR ya da merge izni değildir.
- **Ortam:** geliştirme filosu. Ana kopya MVP-1 hattında `fc350594e` (DL-4 FIX-01 `ddf17b87a` dahil).
- **Yol:** Tarayıcı → Web 5001 (`LabelPrintsController`) → Gateway → Inventory.
- **Kullanıcı:** Beste giriş yaptı (Admin rolü). Şirket GMG. Geliştirme verisi.
- **Tur için yapılan ayarlar (Beste'nin açık isteğiyle, sohbette):**
  - Admin rolüne Rol İzinleri ekranından elle eklendi: `warehouse.barcode.label-prints.read`, `.label-prints.create`, `.label-templates.read`, `.label-templates.create`, `.label-templates.activate`. Önce Admin'de bu anahtarlar yoktu ve sayfa UAS-001'e uygun biçimde yalnız "erişim yetkiniz yok" gösterdi.
  - GMG'de hiç şablon yoktu. "CT Test Raf Etiketi" adıyla bir raf etiketi şablonu açıldı: 100×50, satırlar raf kodu, depo/bölge ve rol. Şablon kaydedilir kaydedilmez "Etkin" geldi.

## Sonuç

| Dil | İş | Önizleme | Kayıt (`job`) | Dosya |
|---|---|---|---|---|
| zh (`?culture=zh`) | GMG-LBL-000001, A-01-01-01 | Satırlar İngilizce ("Bin code", "Warehouse / zone"). Çince not: "PDF 中的文字以 English 绘制；所选语言为 中文。" | `language = zh`, `pdfLanguage = en`, `fileSize = 12324` | 200, `application/pdf`, `X-Content-Type-Options: nosniff`, `%PDF-1.7`, 12324 bayt |
| ar (`?culture=ar`, RTL) | GMG-LBL-000002, A-01-01-02 | Satırlar İngilizce (Bin code, Warehouse / zone, Role: Staging). Arapça not: "تُرسم كلمات ملف PDF باللغة English؛ اللغة المختارة هي العربية." | `language = ar`, `pdfLanguage = en`, `fileSize = 12992` | 200, `application/pdf`, `nosniff`, `%PDF-1.7`, 12992 bayt |

- **RR-1 seçenek B tuttu:** Önizleme ile PDF aynı dilde çiziliyor. Seçilen dil yazı tipinde yoksa ikisi de İngilizce çiziliyor ve sayfa bunu seçilen dilde söylüyor.
- **Dosya boyutu:** Kayıttaki `fileSize`, indirilen dosyanın boyutuyla eşit.
- **Kayıt kodu:** RCS-001 biçiminde (`GMG-LBL-00000n`).
- **Arapça yerleşim:** Sayfa sağdan sola çizildi.

**Canlı tur maddesi karşılandı.**

## Not (DL-4 kapsamı dışı, bilgi)

- Dil menüsünde "中文" seçeneğinin erişilebilir adı boş görünüyor; diğer dillerde ad var. Ortak üst çubuk; ayrıca bakılacak.
