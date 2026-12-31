# MOD-0286-FU06 sahip kararları — ek 01

Tarih: 2026-12-29. Ek, `pss-mod0286-fu06-owner-decisions-2026-12-29.md` kaydını tamamlar; o kaydı değiştirmez. Kaydı CT · Destek yazdı.

**1. Eksik kalan sahip kararı (O-5)**

| Tarih | Soru | Paket sahibinin sözü | Alan |
|---|---|---|---|
| 2026-12-28 | «Simgenin yazıya binmesi de bu küçük pakete eklensin mi?» | «Ekle.» | CT · 4Modul |

Kapsam: Form hatasından sonra simgeli Select2 alanlarındaki boşluk, tekli ve çoklu seçimde düzeltilecek (DL-2). Düzeltme yalnız `backbone-custom.css` ve onun testinde yapılır.

**2. Sayı düzeltmesi ("52 kullanım")**

O-8 sorusunda ve dosya izni sorusunda «52 çağrı» ve «Bugünkü 52 kullanım değişmez» yazıyordu. Bu sayı yanlıştı. CT · Destek, çağrıları yalnız `showConfirm(` biçimiyle saymıştı. Ürünün çoğu `window.showConfirm?.(` biçimini kullanıyor.

2026-12-29 tarihli ölçüm, `origin/main` üzerinde, `_GlobalConfirmation.cshtml` ve testler hariç: iki biçim birlikte 314 çağrı, 215 dosya.

Sahibin sözünün amacı, bugünkü kullanımların değişmemesidir. Paket bu sözü bugünkü bütün çağrılar olarak uygular: seçeneği kullanmayan hiçbir çağrının davranışı değişmez. Bu uygulama, sahibin sözünden daha koruyucudur.

Düzeltme sahibe bilgi olarak bildirilecek. Kararı değiştirmediği için sahibe yeniden karar sorusu sorulmaz.

**3. Kayıt notu**

Ana kayıt (`pss-mod0286-fu06-owner-decisions-2026-12-29.md`) ilk commit'inden sonra bir kez daha düzenlendi: 2026-12-29 tarihli dosya izni satırları ve "Sınır" bölümü eklendi. Kayıt henüz gönderilmemişti. Bu düzenleme kayıtların değiştirilmemesi kuralına aykırıdır. Burada açıkça bildirilir; bundan sonraki düzeltmeler ek kayıtla yapılır.
