> Alt ajan araştırmasıdır (2026-12-24, depo `fcdd69a2c`); karar ya da onay değildir. Rapor aynen aktarılmıştır.

# İzin ve Devamsızlık (MOD-0280-FU02): fikir taraması ve boşluk analizi

**Sonuç:** Paketin bakiye ve onay kuralları güçlü; ekran içeriği eksik. İzin kodu yok: yalnız üç yetki anahtarı var (`ExplicitGrantOnlyPermissions.cs:94,100,106`). Prototipten önce kapanacak beş boşluk:
1. Açılış bakiyesi ve geçen yıldan devir girilemiyor.
2. "Onay havuzu"nu seçecek alan yok.
3. İK, bekleyen ya da başlamamış izni iptal edemiyor.
4. Ret nedeni ve onaycı adı ekranda yazmıyor.
5. Takvim tanımlı değilse hafta sonu izinden düşebilir.

`P` = izin paketi, `Ç` = Çalışan paketi (satır no). Kod okundu, çalıştırılmadı.

## 1. Karşılaştırma
Rakip: S=SAP, O=Oracle, M=Microsoft, F=Frappe, B=BambooHR. Yazmayan rakip "yok" değil, "doğrulanmadı" demektir.

| Konu | Rakipte | Paket | Kod | Öneri ve neden |
|---|---|---|---|---|
| Talep formu | S O M F B | Var; açıklama yok (P:620) | Yok | 10 Ocak; temel iş |
| Bakiye | S O M F B | Var (P:616) | Yok | 10 Ocak; "kaç günüm var" |
| Onay | S O M F B | Görev Merkezi kartı | Onay motoru ve kart altyapısı var | 10 Ocak; onaycıya kalan gün de gösterilsin |
| Takvim | S O M F B | Yok (P:1231) | Kişisel iş takvimi var, izin yok | Hemen sonra; önce kayıt gerekir |
| Tür ayarı | O M F | 7 alan (P:216) | Yok | 10 Ocak; "en çok gün" eklenmeli |
| Hak tanımı | S O M F | İK elle girer | Yok | 10 Ocak elle; kıdemle otomatik sonra |
| İptal | S O M F B | Var, tam gün | Motor iptali var | 10 Ocak; İK kapsamı genişlemeli |
| Değişiklik | M B | Yok; iptal edip yeniden iste | Yok | Sonra; iptal yeter |
| Yarım gün | S M F B | Yalnız tek günlük izin | Yarım tatil hesabı var | 10 Ocak; sık kullanılır |
| Belge | S O M | Bilerek yok (P:228) | Depo var, bağ yok | Sonra; sağlık verisi riski |
| Vekil | Doğrulanmadı | Sonraya (P:1230) | Tek onayı devretme var; süreli vekâlet yok | Hemen sonra; elle devir idare eder |
| Ekip çakışması | S | Yok; ekip görünümü kapalı | Yok | Hemen sonra; onaycının ilk sorusu |
| Başkası adına giriş | O M B | Yok | Yok | Hemen sonra; hesabı olmayan için |
| Devir | S O M F B | Var, sınırlı | Yok | Kural 10 Ocak; yıl sonu düğmesi sonra, ilk kez Ocak 2028'de gerekir |
| Eksi bakiye | O M F B | Yasak (P:246) | Yok | Gerekmez; yasak daha güvenli |
| Bildirim | F B | 4 olay var, **alıcı yazmıyor** (P:807) | Altyapı var | 10 Ocak; alıcı listesi yazılmalı |

## 2. Ekranlar ve alanlar
★ = pakette yok ya da ekranda gösterileceği yazmıyor; eklenmesini öneriyorum.

**A. İznim: üst kartlar** (tür başına): Hak, devreden, bekleyen, kullanılan, sonraki yıla geçen, kalan. Hak E'den, gerisi sistemden gelir.

**B. Yeni talep**

| Alan | Tür | Zorunlu | Nereden | Nerede görünür |
|---|---|---|---|---|
| İzin türü | Seçim | Evet | D'deki aktif türler | Liste, kart, e-posta |
| Başlangıç, bitiş | Tarih | Evet | Çalışan | Liste, kart, e-posta |
| Yarım gün (sabah / öğleden sonra) | Seçim | Tek günse | Çalışan | Liste, kart, e-posta |
| İş günü sayısı | Hesap | – | Çalışma takvimi | Form, liste, kart |
| Sayılmayan günler ve nedeni ★ | Bilgi | – | Takvim | Form, ayrıntı |
| "14 → 12" | Hesap | – | Bakiye | Form |
| Onaylayacak kişi ★ | Bilgi | – | Pozisyon zinciri | Form, ayrıntı |

**C. Talep listesi ve ayrıntısı:** Tür, tarihler, yarım gün, gün, durum, gönderim tarihi ★, onaycı ★, karar tarihi ★, ret nedeni ★, iptal eden ve nedeni ★, "onay doğrulanmadı" etiketi. Düğmeler: iptal, yeniden gönder. İK sekmesinde ek olarak çalışan adı, numarası ★, şirket ★ ve süzgeçler.

**D. İzin türleri (İK)**

| Alan | Tür | Zorunlu | Nerede görünür |
|---|---|---|---|
| Kod | Metin, sonra değişmez | Evet | Tür listesi |
| Ad | Metin | Evet | Her yer |
| Kategori (yıllık, mazeret, ücretsiz, diğer) | Seçim | Evet | Tür listesi |
| Bakiyeden düşer | Evet/hayır | Evet | Liste, talep önizlemesi |
| Onay gerekir | Evet/hayır | Evet | Liste, talep formu ★ |
| Devir sınırı | Gün | Hayır | Liste, E |
| Tek talepte en çok gün ★ | Gün | Hayır | Liste, talep uyarısı |
| Aktif | Evet/hayır | Evet | Liste |

İK'nın yazdığı ad tek metindir; "7 dilde" görünmesi yalnız hazır türlerde mümkün. Hazır türleri kuran bir işlem ise pakette yok (P:221).

**E. İzin hakları (İK)**

| Alan | Zorunlu | Nereden | Nerede görünür |
|---|---|---|---|
| Çalışan | Evet | Çalışan listesi | Liste |
| Yıl, tür | Evet | İK; D | Liste, A |
| Hak günü | Evet | İK | Liste, A |
| Açılış devri ★ | Hayır | İK | Liste, A |
| Bekleyen, kullanılan, kalan ★ | – | Sistem | Liste |
| Devir düzeltmesi: gün, neden | İşlemde evet | İK | Liste; neden denetim kaydında |

**F. Görev Merkezi onay kartı:** İsteyen, tür, tarihler, yarım gün, gün, kalan bakiye ★. Onayla; reddet ve neden ★.

**G. İzin ayarları ★:** Onay havuzu pozisyonu.

**Ekranı olmayan veri:** Çalışan eşitleme kayıtları. Ucu var, sayfası yok (P:799). Ya D/E altına küçük bir liste konmalı ya da "yalnız destek" diye yazılmalı.

## 3. Ayşe örneği
Ayşe'nin 14 günü var. 22–26 Nisan 2027'yi ister (Perşembe–Pazartesi). 23 Nisan tatil, 24–25 hafta sonu; **2 gün** sayılır.

| Adım | Bekleyen | Kullanılan | Kalan |
|---|---|---|---|
| Gönderdi | 2 | 0 | 12 |
| Yönetici onayladı | 0 | 2 | 12 |
| 22 Nisan'dan önce iptal etti | 0 | 0 | 14 |

Reddedilseydi de 14'e dönerdi. 22 Nisan ve sonrasında yalnız İK, nedenle ve iznin tamamını iptal eder.

**Paket tam anlatıyor mu?** Hesabı evet. Anlatmadıkları:
- Onaylı iznin iptali yöneticiye sorulmaz; ona haber gideceği de yazmıyor. Oracle'da iptal onay bekler, SAP'de ayara bağlıdır.
- Erken dönüşte kısmi iade yok (P:1230).
- 2027 takvimi etkin değilse kod her günü iş günü sayar (`WorkingHoursProvider.cs:300,306`); Ayşe'den 5 gün düşebilir. Paket bu durumu yazmıyor. Önerim: gönderme dursun, "takvim tanımlı değil" desin.

## 4. Zor durumlar

| Durum | Paketin cevabı |
|---|---|
| Yöneticisi yok | Üst pozisyon, sonra havuz; kimse yoksa gönderilemez. **Havuzun nerede seçileceği yazmıyor** (P:189-190) |
| Kendi iznini onaylama | Engelli (P:717) |
| Yönetici izinde | Sonraya bırakılmış. Motorda tek işi devretme var; ekranda düğmesini doğrulamadım |
| Bakiye yetmiyor | Gönderilmez (P:643) |
| Geçmişe dönük | Yalnız kapanmış yıl engelli (P:534); başka sınır yazmıyor. Başlamış izin olduğu için onaydan sonra çalışan iptal edemez |
| Onaydan sonra tatil değişti | **Yazmıyor**; gün sayısı eski kalır |
| İşten ayrılma | Gönderirken aktiflik bakılır. Onaylı gelecek izin ve kalan gün için yazmıyor. İK yalnız başlamış izni iptal edebilir (P:651) |
| Tam hafta izinli | Ayrı işe bırakılmış (P:1228). Bugün boş hafta gönderilemez (`SubmitTimesheetWeekHandler.cs:108,126`) |

## 5. Sahibin kararları
1. **Açılış bakiyesi nasıl girilsin?** Ayşe'nin 2026'dan 5 günü kaldı; devir alanını yalnız sistem yazıyor. *Önerim: "açılış devri" alanı.*
2. **Yöneticisi olmayanı kim onaylasın?** Örnek: genel müdür. *Önerim: İzin ayarlarında seçilen bir İK pozisyonu.*
3. **İK başkası adına izin girebilsin mi?** Örnek: hesabı olmayan depo çalışanı. *Önerim: hemen sonra; kimin girdiği görünsün.*
4. **İK bekleyen ve başlamamış izni de iptal edebilsin mi?** Örnek: Ayşe ayrıldı, Mayıs izni duruyor. *Önerim: evet, nedenle, 10 Ocak'ta.*
5. **Geçmiş güne izin istenebilsin mi?** Örnek: dün gelmedi, bugün giriyor. *Önerim: son 30 gün, "geçmişe dönük" etiketiyle.*
6. **Çalışan ret nedenini görsün mü?** *Önerim: evet, kısa hazır listeden; serbest metne sağlık bilgisi yazılabilir.*
7. **Onaycı kalan günü görsün, iptalde haber alsın mı?** *Önerim: ikisi de evet.*
8. **Onaydan sonra o güne tatil ilan edilirse?** *Önerim: İK'ya "etkilenen izinler" listesi; günü İK iade etsin, otomatik değişmesin.*
9. **Mazeret izninde üst sınır olsun mu?** Örnek: evlilik 3 gün; bugün 30 gün istenebilir. *Önerim: türde "en çok gün".*
10. **Devir sınırı boşsa ne olsun?** Paket anlamını yazmıyor. *Önerim: sınırsız devir; yakma ancak hukuk onayıyla.*

**Ayrıca:** Türler ve Haklar ekranları, Blueprint düzeltmesi ya da sizin yazılı istisnanız olmadan başlayamaz (P:1021-1023). Blueprint'te bu iki sayfa yazmıyor; "Leave Request" yazıyor.

**Hukuk/İK'ya sorulacak (görüş değil, metin):**
- Kanun kıdeme göre en az 14/20/26 gün verir; tatil ve hafta tatilini izinden saymaz.
- Bölünen iznin bir bölümünün 10 günden kısa olmamasını ister. Paket bunu denetlemiyor.
- Kullanılmayan izin, işten çıkışta ücret olarak ödenir. Paketteki "fazlası yanar" kuralı (tasarım kararı D-3/7) hukukça doğrulanmamış.
- Cumartesinin sayılıp sayılmayacağını kaynaklarda net bulamadım.

## 6. Çelişkiler

| Konu | İzin paketi | Karşı kaynak |
|---|---|---|
| Hesap–kişi bağı | "Açık" (P:130, 1245) | Karar verildi: MOD-0360 (Ç:758) |
| Servis kimliği | "Yapılmadı, açık" (P:369, 1246) | Yolu seçildi: servis belirteci (Ç:843) |
| Çalışan okuma adresi | Eski v0.3 yolu (P:188) | Servis uçları iç yola taşındı (Ç:674, 681-684) |
| Ayrılış tarihi | Özet kaydında tutuluyor (P:282) | Bu sürümde hep boş (Ç:683); ileri tarihli ayrılış yakalanmaz |
| Çalışan listesi | Eşitlemeden (P:161) | O uç "isteğe bağlı" (Ç:675); yapılmazsa E'deki çalışan seçimi neyle dolacak yazmıyor |
| Onaycı kaynağı | Pozisyon ataması | Çalışan kaydından türemez, ayrıca elle girilir (Ç:685-686) |
| Havuz | "FU01 deseni" | O ayar Zaman Çizelgesi'nin (`ApproverResolver.cs`, `TimeAdminPoolPositionId`) |
| Dışa aktarma | Hiç yazmıyor | Karar: 10 Ocak'ta kapalı (defter, "Dışa ve içe aktarma"); ortak tabloda açıkça kapatılmalı |
| Hedef tarih | 15 Aralık 2026 (P:25) | 10 Ocak 2027 |
| Paketin geçerliliği | Hazır (P:21) | "Sözleşme sayılmaz, süreç yeniden yazılır" (HR-03:110-111); defter ise "paket düzeltmesi" diyor. Tek cümleyle netleşmeli |

**Takvim riski:** İzin gerçek veriyle ancak Çalışan DL-6, DL-8 ve DL-9 bitince çalışır (Ç:665-668). O güne dek gösterim sahte çalışanla olur.

## 7. Ölçemediklerim ve kaynaklar
- **Rakip ekranlarını canlı görmedim.** SAP ve BambooHR yardım sayfaları açılmadı; bu iki sütun yalnız arama özetine dayanır. Oracle'ın başkası adına giriş, geri çekme ve eksi bakiye bilgisi de öyle. Tam okuduklarım: Microsoft, Frappe talep ve tür sayfaları, Oracle'ın iki sayfası.
- Güncel kanun PDF'i okunamadı. 2003 metnini, 2016 değişikliğini ve Bakanlık SSS'sini okudum. Mazeret günleri (Ek Madde 2) arama özetinden. SSS özeti 10 gün kuralını "her bölüm" diye verdi; değişiklik metni "bir bölümü" diyor.
- 2027 takviminin sistemde etkin olup olmadığını ve ekran davranışlarını ölçmedim.

**SAP:** [talep](https://help.sap.com/docs/successfactors-employee-central/using-time-management-in-sap-successfactors/requesting-time-off) · [yarım gün](https://userapps.support.sap.com/sap/support/knowledge/en/2803973) · [iptal](https://userapps.support.sap.com/sap/support/knowledge/en/3315014) · [devir](https://help.sap.com/docs/SAP_SUCCESSFACTORS_EMPLOYEE_CENTRAL/68de09dff990417b9f0acf6ccc13a14d/a36e29314ffb4fe8ad16143bb330edb5.html)
**Oracle:** [özellikler](https://docs.oracle.com/en/cloud/saas/human-resources/faqah/use-the-absences-features.html) · [kullanım](https://docs.oracle.com/en/cloud/saas/human-resources/fauam/use-absence-management.html) · [kurulum: eksi bakiye, devir](https://docs.oracle.com/en/cloud/saas/human-resources/faiam/implementing-absence-management.pdf) · [kullanım PDF: başkası adına, geri çekme](https://docs.oracle.com/en/cloud/saas/human-resources/fauam/using-absence-management.pdf)
**Microsoft:** [talep](https://learn.microsoft.com/en-us/dynamics365/human-resources/hr-employee-self-service-request-time-off) · [türler](https://learn.microsoft.com/en-us/dynamics365/human-resources/hr-leave-and-absence-types) · [planlar](https://learn.microsoft.com/en-us/dynamics365/human-resources/hr-leave-and-absence-plans) · [ayarlar: yarım gün, başkası adına](https://learn.microsoft.com/en-us/dynamics365/human-resources/hr-leave-and-absence-parameters) · [onay](https://learn.microsoft.com/en-us/dynamics365/human-resources/hr-employee-self-service-manage-requests) · [takvim](https://learn.microsoft.com/en-us/dynamics365/human-resources/hr-employee-self-service-calendar)
**Frappe:** [talep](https://docs.frappe.io/hr/leave-application) · [tür](https://docs.frappe.io/hr/leave-type) · [hak](https://docs.frappe.io/hr/leave-allocation)
**BambooHR:** [talep](https://help.bamboohr.com/s/article/640810) · [değiştirme, iptal](https://help.bamboohr.com/s/article/532543) · [başkası adına](https://documentation.bamboohr.com/reference/create-time-off-request)
**4857:** [2003 metni](https://resmigazete.gov.tr/eskiler/2003/06/20030610.htm) · [2016 değişikliği](https://www.resmigazete.gov.tr/eskiler/2016/04/20160426-11.htm) · [Ek Madde 2, 2015](https://www.resmigazete.gov.tr/eskiler/2015/04/20150423-3.htm) · [Bakanlık SSS](https://www.csgb.gov.tr/sikca-sorulan-sorular/calisma-genel-mudurlugu/%C4%B1s-kanunu/)

Depoda hiçbir dosya değişmedi, git'e yazılmadı. Web aracı, kanun PDF'inin bir kopyasını kendiliğinden oturumun araç klasörüne kaydetti; açmadım.
