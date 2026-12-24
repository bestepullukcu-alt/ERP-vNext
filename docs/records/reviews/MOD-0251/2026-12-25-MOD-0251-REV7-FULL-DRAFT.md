# MOD-0251 sürüm 7 tam metin taslağı — bağımsız inceleme

Model: claude-opus-5-6. Effort: verilemiyor. Oturum kimliği: verilemiyor. Yazar: CT · mg-ct-02 (oturum kimliği verilemiyor). Tarih: 2026-12-25.

hedef: execution/domains/human-capital-management/work-packs/hcm-employee/MOD-0251-REV7-FULL-DRAFT.md @ 4b467f21c7ac1148fb3d86209173183fcf59872b93fbcd21c2fb39b8d8a9f430

F-50 | ORTA | Karar işletilirken uzayan beklemenin kuralı yok. AC-45 (satır 600) "dizin uzun süre yanıtsızken sağlık uyarısı çıkar" bekliyor, ama Implementation Notes (satır 1071) uyarıyı yalnız `changeInProgress` alanı eksikse istiyor; Runtime Constraints 6 (satır 314-315) süresiz yineliyor. Kod DL-5'te yazılır, tek ölçü DL-6'dadır. M-5 ertelendiği için arama sınırı aşılınca pozisyon kilitli kalır ve kimse nedenini görmez. Düzeltme: aşağıdaki A bölümü | açık | paket yazarı | 2026-12-31
F-51 | DÜŞÜK | Dependencies Ö-4a satırı (233) `changeInProgress` alanını istemiyor; ek bunu paket dışında "koşul" olarak yazdı ve tam metne girmedi. Alan unutulursa DL-5'te her onay bekler. Düzeltme: B1 | açık | paket yazarı | 2026-12-31
F-52 | DÜŞÜK | Kullanım ucu (satır 550) ve AC-45 en erken başlangıcı döndürüyor, ama sayılan isteğin başlangıcının buna girip girmediği yazmıyor. Girmezse Platform pozisyonun başlangıcını Ayşe'nin işe girişinden sonraya alabilir ve HCM son okumasını yapmışsa bunu görmez. Düzeltme: B2 | açık | paket yazarı | 2026-12-31
F-53 | DÜŞÜK | "Dış çağrı yapan komutlar" tablosunun Apply satırı (1034) niyeti hâlâ yalnız Begin komutuna bağlıyor; `Checking` ondan önce yazılıyor. Madde sütununda AC-82 yok. Düzeltme: B3 ve B4 | açık | paket yazarı | 2026-12-31
F-54 | DÜŞÜK | Ready-for-dev Checklist'in son maddesi (satır 1017) sürüm 6'nın inceleme durumunu "bu sürümdedir ve yeniden bakılacak" diye anlatıyor; sürüm 7'de yanlış okunur. Düzeltme: sürüm 6'nın son kaydı (`2026-12-24-c6cfa1f8.md`) yazılsın, sürüm 7'nin incelemesi ayrı ve açık madde olsun | açık | paket yazarı | 2026-12-31

Sonuç: KOŞULLU

Bu bir **taslak** incelemesidir; onay değildir ve paket dosyasının özetine bağlı değildir. F-50 düzeltilince ve metin paket dosyasına alınınca yeni özet için kısa bir yenileme gerekir. "Onayla" sözü, düzeltilmiş metnin özetiyle istenmelidir.

## Ölçülenler

Salt okuma. Test, derleme ve servis koşulmadı; paket dosyası değişmedi. Satır numaraları taslağındır (baştaki üç uyarı satırı dahil).

- **Fark:** sürüm 6 dosyasına ekteki 23 değişiklik betikle uygulandı (19 değiştirme, 4 ekleme; M-5 hariç). Sonuç ile taslak yalnız **künye paragrafında** ayrılıyor; o paragraf farkı doğru özetliyor. Ekte olmayan başka değişiklik yok, M-5 metne sızmamış.
- **Özetler:** üç uyarı satırı çıkınca kalan metnin sha256'sı beyan edildiği gibi `db3a1d135f4126d63669a00a8759f6ddb4e23a3236df1aadfc04b082e801b5f0`. Künyedeki `6c7d37971` commit'inde paket gerçekten `c6cfa1f8…`.
- **Kabul maddeleri:** AC-1…AC-82, 82 madde; eksik ya da çift numara yok. Etiketler ile dilim tablosu bire bir. Dokuz dilim kapının kendi `slices()` işleviyle okunuyor. AC-31, AC-45 ve AC-82'nin üçünün de sabotaj satırı var.
- **Saatler:** DL-4 8,5–12,5, DL-5 9,25–14,75, DL-6 4,5–7; toplam **22,25–34,25**, künyeyle aynı. Değerler tahmindir.
- **Kiracı:** yeni iki dizin "hepsi `TenantId` ile başlar" cümlesinin altında; kullanım ucu servis kimliği ister, Gateway'e eklenmez, kullanıcı JWT'sini reddeder (AC-45). Yeni izin ya da kullanıcı ucu yok.
- **Kişi verisi:** kullanım yanıtı ad taşımaz. Numara motordan önce yazılıyor ama onaya dek gösterilmiyor. İlerleme işaretleri denetim satırı bırakmaz; bu, "Audited Events"teki kuralla uyumlu.

## A. F-50 için önerilen metin: gerekli

Cevap: cümle **gereklidir**. Sürüm 7'de sınır aşılınca istek bekler; `o4-people-directory.md` de "uyarı nedeni gösterir" diyor, ama pakette bunu isteyen kural ve ölçen koşu yok. Yeni madde numarası gerekmez, AC-82'ye altıncı koşu yeter; AC-83 M-5'e ayrılmış kalır.
Her eski parça taslakta **bir kez** geçiyor. Sırasıyla: Entity Fields, Onayın işletilme sırası, AC-82 (iki parça), sabotaj satırı.

1. Eski:

```text
işletme nasıl biterse bitsin **aynı yazmada boşaltılır**
```

Yeni:

```text
işletme nasıl biterse bitsin **aynı yazmada boşaltılır**. Onunla birlikte `ApplyStartedAtUtc` (niyetin anı) ve `ApplyWaitReasonCode` (beklemenin nedeni, yalnız kod) yazılır ve boşalır
```

2. Eski:

```text
yanıt bozuktur, "değişiklik yok" sayılmaz; istek yine bekler ve sağlık denetimi uyarır.
```

Yeni:

```text
yanıt bozuktur, "değişiklik yok" sayılmaz; istek yine bekler ve sağlık denetimi uyarır. **Uzayan bekleme:** karar işletilirken istek hangi nedenle beklerse beklesin nedeni `ApplyWaitReasonCode` alanına yazılır; bekleme 30 dakikayı [öneri] geçince sağlık denetimi istek kimliği ve neden koduyla uyarır, kişi verisi yazmaz. Arama sınırı (`PERSON_SEARCH_LIMIT_EXCEEDED` [öneri]) ve eksik alan süre beklemeden uyarılır.
```

3. Eski:

```text
yanıtta `changeInProgress` alanı yok; dış iş gerekmiyor ve HCM başlangıçtan sonra duruyor. Yapıldı: karar işletilir.
```

Yeni:

```text
yanıtta `changeInProgress` alanı yok; dış iş gerekmiyor ve HCM başlangıçtan sonra duruyor; benzer kişi araması üst sınırı aşıyor. Yapıldı: karar işletilir.
```

4. Eski:

```text
işletmenin başladığını yazan denetim satırı birdir. Ret kararında `ApplyStage` boş kalır.
```

Yeni:

```text
işletmenin başladığını yazan denetim satırı birdir; altıncıda çalışan oluşmaz, istek bekler, uyarı nedeni "arama sınırı aşıldı" gösterir ve kişi verisi taşımaz, sınır yükseltilince istek bir kez işletilir. Biten her koşuda ve ret kararında `ApplyStage` boştur.
```

5. Eski:

```text
ayrıca son adımda eski yanıtı kullan
```

Yeni:

```text
ayrıca son adımda eski yanıtı kullan; ayrıca uyarıdan bekleme nedenini çıkar
```

Dördüncü değişiklik F-50'nin yanında bir ölçüm boşluğunu da kapatır: `ApplyStage`'in boşaldığı bugün yalnız DL-6'da ölçülüyor, oysa kodu DL-5 yazar.

- **Ek saat (tahmin):** DL-5'e 0,25–0,5. O zaman DL-5 9,5–15,25, toplam 22,5–34,75 olur; künye ve DL-5 satırı birlikte değişmelidir.
- **M-5 gelince:** AC-82'nin altıncı koşusu "istek bekler"den "taslağa döner"e değişir ya da AC-83'e taşınır. Ekin M-5 bölümü bunu yazmalıdır.
- Sınır bir işletim ayarıdır; ekin "Sıra" bölümündeki cümle bu kurala bağlansın.

## B. Küçük bulgular için önerilen metin

Sırasıyla Ö-4a satırı, kullanım ucu satırı ve Apply satırının iki hücresi.

1. Eski:

```text
pozisyon, birim ve elle atamayı servis kimliğiyle okuma; yalnız dizin kitlesi ve `Diten.HCM` adı
```

Yeni:

```text
pozisyon, birim ve elle atamayı servis kimliğiyle okuma; pozisyon ve birim yanıtında `changeInProgress` ilk günden bulunur (Ö-4c gelene dek `false`); yalnız dizin kitlesi ve `Diten.HCM` adı
```

2. Eski:

```text
aynı istek iki kez sayılmaz; servis kimliği ister
```

Yeni:

```text
aynı istek iki kez sayılmaz; en erken başlangıca sayılan isteğin `PlannedStartDate` değeri de girer; servis kimliği ister
```

3. Eski:

```text
`BeginEmployeeDraftDecisionCommand`: `ApplyStage`, `AppliedPersonPriorState`
```

Yeni:

```text
`ApplyStage` = `Checking` (ilerleme işareti, ortak uygulama servisi yazar); sonra `BeginEmployeeDraftDecisionCommand`: `ApplyStage`, `AppliedPersonPriorState`
```

4. Eski:

```text
AC-40, AC-55, AC-73, AC-75
```

Yeni:

```text
AC-40, AC-55, AC-73, AC-75, AC-82
```
