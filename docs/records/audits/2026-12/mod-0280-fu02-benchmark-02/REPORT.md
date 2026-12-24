# İzin prototipi — rakiplere göre eksikler, ikinci tarama (2026-12-24)

> Alt ajan raporudur; öneridir, sahip kararı değildir.

**Sonuç:** 10 Ocak için altı küçük ekleme öneriyorum (1–6). Bakiyeden düşen toplu izin "hemen sonra"ya kalabilir: yönetmelik toplu izni nisan başı–ekim sonu arasına koyuyor.

Prototip okundu, çalıştırılmadı. Satır no: `.tmp/prototip/izin.govde.html`. "Paket" = MOD-0280-FU02. Hiçbir proje dosyası değişmedi; geçici indirmeler oturumun scratchpad klasöründe.

## 1. Eksikler
Kaynaklar: **[F]** Frappe alan tanımları (JSON, birincil): https://github.com/frappe/hrms/tree/develop/hrms/hr/doctype · **[M-tür]** https://learn.microsoft.com/en-us/dynamics365/human-resources/hr-leave-and-absence-types · **[M-talep]** …/hr-employee-self-service-request-time-off · **[M-yön]** …/hr-configure-absence-manager · **[M-tak]** …/hr-employee-self-service-calendar · **[O-kul]** https://docs.oracle.com/en/cloud/saas/human-resources/fauam/use-absence-management.html · **[O-26B]** https://docs.oracle.com/en/cloud/saas/readiness/hcm/26b/amg-26b/26B-absence-mgmt-wn-f43863.htm · **[Y]** Yönetmelik: https://www.resmigazete.gov.tr/eskiler/2004/03/20040303.htm

| # | Eksik | Kimde | Bizde | Öneri | Neden |
|---|---|---|---|---|---|
| 1 | Toplu **hak** girişi (çok kişi, aynı tür ve gün) | F: Leave Control Panel | Yok; tek tek (178) | 10 Ocak | İlk gün herkesin hakkı girilecek |
| 2 | "Hakkı girilmemiş çalışanlar" listesi | F: aynı panel yalnız hakkı olmayanları getirir | Yok | 10 Ocak | Unutulan kişi izin isteyemez |
| 3 | Hak formunda işe giriş tarihi | Y m.19–20; F: Joining Date | Yok | 10 Ocak | İK gün sayısını kıdeme bakmadan yazıyor |
| 4 | İK'nın kendi iznine/hakkına işlem yapmasını engelleme | F: kendi iznini onaylama yasağı ayarı (yalnız onay) | Yok (105, 117) | 10 Ocak | Derya kendi hakkını artırabiliyor, başlamış iznini iptal edebiliyor |
| 5 | İznim'de yıl seçimi | Rakipte doğrulanmadı; paket ucu yıl alıyor | Yok (196) | 10 Ocak | Gelecek yılın hakkı ve bekleyeni görünmez |
| 6 | Yol izni isteği | Y m.6, 8 (en çok 4 gün, ücretsiz) | Yok | 10 Ocak: ayrı tür; formda bağlı alan sonra | Yönetmelik istek formunda sayıyor |
| 7 | Bakiyeden düşen toplu izin | Bkz. §2 | Yok | Hemen sonra | İlk olası kullanım nisan |
| 8 | Çalışan adına giriş | M-yön, O-26B | Etiketli (28) | Hemen sonra, 7'den önce | Toplu iznin temeli |
| 9 | Bekleyeni başka onaycıya aktarma | M-yön: Delegate | Yalnız "vekil" etiketli (24) | Hemen sonra | Yönetici ayrılırsa talep kilitlenir |
| 10 | Ekip takvimi ve çakışma | M-tak | Etiketli (14, 154, 200) | Hemen sonra | Onaycının ilk sorusu |
| 11 | İK için şirket izin takvimi, "bugün kim izinli" | M-tak; Frappe [talep](https://docs.frappe.io/hr/leave-application) | Yok; yalnız tarih süzgeci | Hemen sonra | Günlük İK sorusu |
| 12 | Bakiye hareketleri dökümü | F: Leave Ledger raporu | Yalnız elle girişlerin geçmişi (231) | Hemen sonra | "Neden 9 gün kaldı?" yanıtsız |
| 13 | Yıllık izin kayıt belgesi çıktısı | Y m.20 (belge, defter veya kartoteks) | Yok; dışa aktarma kapalı | Hemen sonra; hukuk/İK'ya sorun | Kayıt tutma yükümlülüğü var |
| 14 | Çok günlük izinde yarım gün | F: Half Day Date | Yok (91) | Hemen sonra | 2,5 gün için iki talep gerekiyor |
| 15 | Aynı gün sabah + öğleden sonra iki ayrı izin | F (kodda yarım gün toplamı) | Engelli (95; paket 642) | Hemen sonra | İki yarım çakışma sayılıyor |
| 16 | Türde "hafta sonu/tatil de sayılsın" | M-tür, F | Yok | Hemen sonra | Takvim günüyle verilen izinler sayılamaz |
| 17 | Bakiyesiz türde yıllık tavan | F: dönem başına en çok | Yalnız tek talep sınırı (96) | Hemen sonra | 3 günlük evlilik izni ikinci kez istenebilir |
| 18 | Türde bekleme süresi | F: Allow After | Yok | Hemen sonra | Yeni giren her türü isteyebilir |
| 19 | Çoklu onay/ret | M-yön, O-26B | Yok | Hemen sonra | Yaz döneminde kolaylık |
| 20 | Yasak günler (gün, neden, istisna onaycı) | F: [Block List](https://docs.frappe.io/hr/leave-block-list) | Yok | Daha sonra | Yönetici reddedebiliyor |
| 21 | Neden kodu, açıklama, belge | M-talep, O-kul, F (belge hariç) | Belge etiketli (154); öbürleri bilerek yok | Serbest metin hiç; ötekiler sonra | Sağlık verisi riski |
| 22 | Devrin son kullanma tarihi | M-tür, F | Yok | Hukuk onayı olmadan hiç | Hak yakma riski |

Fazla çalışma karşılığı izin ve izni paraya çevirme (F) ile izin satma (M) bordro işidir; bu listeye almadım.

## 2. Toplu izin

**a) Bakiyeden düşmeyen kapanış:** Rakipler bunu takvimle çözer: Microsoft [Holidays and closures](https://learn.microsoft.com/en-us/dynamics365/human-resources/hr-leave-and-absence-working-time-calendar), Frappe Holiday List. Bizde MOD-0362 karşılıyor.

**b) Bakiyeden düşen:** Dört üründe de belgelenmiş hazır bir ekran **bulamadım**; bu, olmadığını kanıtlamaz.
- **Oracle:** Belgeli yol dosyayla yükleme ([HDL](https://docs.oracle.com/en/cloud/saas/human-resources/fahbo/guidelines-for-loading-absence-entry.html)); kayıt silinebilir. Bakiye denetimi yazmıyor.
- **SAP:** İçe aktarma ve toplu silme makaleleri var (yalnız arama özeti). Çakışan kayıt [hata veriyor](https://userapps.support.sap.com/sap/support/knowledge/en/3626137).
- **Microsoft:** Tek kişi adına giriş var; toplu giriş bulunamadı.
- **Frappe:** Toplu olan **hak** girişi. Hata veren kişi atlanır, gerisi yazılır, sonuç listelenir.
- **Gerçek ekran örneği (dört ürün dışı):** [Sage HRMS](https://help-hrms.na.sage.com/en-us/2017/web/Content/TimeOff/Processes/CreateAbsenceTransactions.htm). İşveren, birim ve kişi süzgeci; başlangıç, bitiş, neden, süre, açıklama. Toplu geri alma yazmıyor.

**Yönetmelik (m.10–11; hukuk görüşü değil):**
- Nisan başı–ekim sonu arasında işçilerin tümüne ya da bir kısmına uygulanabilir.
- İzin kurulu, herkesin aynı anda başladığı ve kişi başına bitişi gösteren çizelgeyi ilan eder.
- Hakkı doğmamış işçi kapsama alınabilir.
- Koruma, bakım, güvenlik gibi işler için yeterli sayıda işçi dışarıda tutulabilir.
- Bakiyesi **yetmeyen** için m.10'da kural görmedim.
- Okuduğum 2004 metnidir. 2017 değişikliği arama özetine göre yalnız m.6'yı etkiliyor; güncel birleşik metin doğrulanmadı.

**En yalın ekran: "Toplu izin gir" (İK, iki adım)**
1. **Bilgi:** ad, izin türü (yalnız bakiyeden düşen), başlangıç, bitiş, şirket, birim (isteğe bağlı), hariç tutulanlar ve nedeni.
2. **Önizleme:** çalışan no, ad, düşecek gün, kalan "önce → sonra", durum (Uygun / Bakiye yetmiyor / Hakkı yok / Çakışıyor / Onaycısız değil, İK girişi). Son düğme: "Uygun olan N kişiye gir". Ardından sonuç listesi ve "Toplu izni geri al".

| Zor durum | Önerim |
|---|---|
| Bakiye yetmiyor | Eksiye düşürme (paket yasaklıyor). Kişi atlanır, listede kalır; İK kararını verir |
| Yeni işe giren | Aynı liste. Hakkı önceden girmek mi, bakiyeden düşmeyen tür mü: hukuk/İK kararı |
| Zaten izinli | Atla ve göster; kısmi çakışmayı otomatik bölme |
| Geri alma | Yalnız bu partinin kayıtları, nedenle; elle iptal edilmiş olan yeniden iade edilmez |
| Aynı güne kapanış girilmiş | Uyar; gün sıfır sayılabilir. Sayacın kapanışı okuduğunu doğrulamadım |
| Onay | İK girişi doğrudan onaylı, çalışana haber gider. **Sahip kararı gerekir** |

**Büyüklük: orta** ("çalışan adına giriş" önce yapılırsa), tek başına **büyük**. Paket bugün talebi yalnız çalışanın kendi oturumundan açıyor. Yeni gerekenler: İK yazma yolu, yetki anahtarı, parti kaydı, kişi bazlı sonuç, toplu geri alma. Gün sayımı, bakiye ve çakışma kuralları yeniden kullanılabilir.

## 3. Prototipte yanlış ya da çelişkili
1. **Yanlış mesaj (224):** "Onaycıya ulaştığı doğrulanmadı" talebi iptal edilince "Onaycıya haber gitti" yazar; oysa kod haber göndermez (106).
2. **Ayrıntı çelişkisi (168–169):** Can'ın 14–18 Haziran izni "5 gün" görünür, altında 16 Haziran "sayılmayan gün" yazar. İade öncesi not gerekir.
3. **Ters yön yok (110):** Tatil kalkar ya da telafi günü eklenirse gün sayısı artar; liste yalnız azalanı gösterir.
4. **Devri düzelt (118) paketten farklı:** Paket düzeltmeyi iki yıl arasında gün taşıma sayar (534–540); prototip tek yılın sayısını değiştirir. Paketteki "devir düzeltmesi gerekiyor" işareti ekranda yok.
5. **Tür değişikliği (121, 189):** "Bakiyeden düşer", hak girilmiş türde "Hayır" yapılabiliyor; bakiye kartı ortada kalır. Hak varsa kilitlenmeli. Paket de bu değişikliği açık bırakıyor (816).
6. **Onaysız izin (101):** Taşınma izni yöneticiye haber gitmeden onaylanır. Bilgi haberi öneriyorum.
7. **Yıl aşan izin (83):** Prototip günü başlangıç yılından düşer, paket iki yıla böler. 2028 takvimi olmadığından bugün görünmez.

## 4. Ulaşamadıklarım
- **Oracle:** iki PDF kılavuz okunamadı; 7.000 kişilik toplu giriş tartışması açılmadı. Tür ayarı alanları kısmi.
- **SAP:** öğrenme sayfaları 404, makalelerin çoğu giriş istiyor, iş ortağı eklentisi 403. SAP satırları bu yüzden tabloda yok.
- **Türkiye:** mevzuat.gov.tr 404, Bakanlık PDF'i okunamadı, Logo yardım sitesi açılmadı. Yerli yazılımların toplu izin ekranı doğrulanmadı.
- Hiçbir rakip ekranı canlı görülmedi.
