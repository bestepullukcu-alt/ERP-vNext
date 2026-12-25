# MOD-0251 sürüm 7 tam metin taslağı, ikinci hâl — bağımsız inceleme

Model: claude-opus-5-6. Effort: verilemiyor. Oturum kimliği: verilemiyor. Yazar: CT · mg-ct-02 (oturum kimliği verilemiyor). Tarih: 2026-12-25.

hedef: execution/domains/human-capital-management/work-packs/hcm-employee/MOD-0251-REV7-FULL-DRAFT.md @ 9a42a2aadf95ff3d9e6442f80ef6fbb0aac67931e2b722d1ebc82cf361f93397

F-50 | ORTA | Uzayan beklemenin kuralı ve iki ilerleme alanı metne girdi (satır 150, 1072); AC-82'nin altıncı koşusu (637) ve sabotajı (666) ölçüyor | kapandı | paket yazarı | 2026-12-31
F-51 | DÜŞÜK | Ö-4a satırı (233) `changeInProgress` alanını ilk günden istiyor | kapandı | paket yazarı | 2026-12-31
F-52 | DÜŞÜK | Kullanım ucunda (550) en erken başlangıca sayılan isteğin `PlannedStartDate` değeri de giriyor | kapandı | paket yazarı | 2026-12-31
F-53 | DÜŞÜK | Apply satırı (1035) önce `Checking` işaretini yazıyor ve AC-82'yi gösteriyor | kapandı | paket yazarı | 2026-12-31
F-54 | DÜŞÜK | Checklist'te sürüm 6'nın son kaydı (1017) ve sürüm 7'nin incelemesi (1018) ayrıldı; metin yazarındır, sürüm 6 kaydıyla uyumlu | kapandı | paket yazarı | 2026-12-31

Sonuç: UYGUN

Bu bir **taslak** incelemesidir, onay değildir. Üç uyarı satırı silinip metin paket dosyasına alınınca özet değişir; o özet için kısa bir yenileme gerekir.

## Ölçülenler

Kapsam: yalnız `4b467f21…` sürümünden fark ve F-50…F-54'ün kapanışı. Salt okuma; test, derleme ve servis koşulmadı. Paket dosyası (`c6cfa1f8…`) değişmedi.

- **Fark:** yalnız bulguların istediği yerler, künye, DL-5 saati ve özet satırı değişti; başka değişiklik yok. F-50…F-53 için önerilen dokuz metin parçası birebir ve birer kez geçiyor.
- **Ek ile uyum:** ek (`dbbf3147c32c354df2be139bdef04e6e0391037f9fdde975b43201cf7158e459`) sürüm 6'ya betikle uygulandı: 26 değişiklik (22 değiştirme, 4 ekleme), her eski metin beyan edilen satırda bir kez. Sonuç taslaktan yalnız künyede ayrılıyor.
- **Özet:** uyarı satırları çıkınca kalan metin beyan edildiği gibi `7df3bde9239b7add245c53c2d38fb8439e601c4ce9377b89e4b8823cc32583f0`.
- **Saatler doğru:** DL-4 8,5–12,5 + DL-5 9,5–15,25 + DL-6 4,5–7 = **22,5–34,75**. Ek 4,25–7,25 + 0,25–0,5 = **4,5–7,75**; M-5 ile 4,75–8,5. Değerler tahmindir.
- **Kişi verisi:** iki yeni alan zaman ve kod taşır; uyarı istek kimliği ve neden koduyla sınırlıdır.
