# MOD-0251 Revision 6 — ara inceleme 01 (2026-12-24)

> Alt ajan incelemesidir; resmî onay incelemesi değildir. İncelenen: `MOD-0251-core-hr-employee-master.md` @ `a68c4d856`,
> sha256 `79bfee83ad3614e07e9c1c2cb9c0e512003d9774204d8a7474c00b06fb8396aa`. Rapor aynen aktarılmıştır; "P" = paket satırı.

**SONUÇ: KOŞULLU.** DL-1, E-3 ile Ö-A kapanınca başlayabilir. DL-4 ve sonrası, E-1, E-2 ve E-4 kapanmadan uygun değil. Paket sha256'sı doğrulandı. Hiçbir şey çalıştırılmadı; "çıkarım" yazmayanlar okunarak ölçüldü. "P" = paket satırı.

## ENGEL

**E-1. Karar anındaki şirket denetiminin yolu yok; ön koşul eksik.**
- Kanıt: P205 bunu "hazır, ölçülmedi" sayıyor. Uç `mdm.legal-entities.read` kullanıcı izni ister (`LegalEntitiesController.cs:50-51`); MDM `Program.cs:412-413`'te tek JWT şeması var. Kimlik servisinin kapalı servis–kitle tablosunda İK yok (`ServiceIdentityTokenAudiencePolicy.cs`, `IsAllowedPair`).
- Sonuç (çıkarım): Görev Merkezi'nden ya da arka plandan gelen kararda kullanıcı yok; kapalı-başarısız kuralıyla (P223) onay işletilemez.
- Düzeltme: MOD-0220 için Ö-10 açılsın. Ö-3, her çağrının alıcısını ve kimlik türünü (servis belirteci ya da iç anahtar) saysın.

**E-2. DL-6 ile Ö-4 döngüsel.**
- Kanıt: DL-6, Ö-4'ün kullanım korumasını bekler (P557). O koruma, DL-6'da yazılacak `GetPositionUsageQuery`'yi çağırır (P560).
- Ayrıca HCM bugün yalnız kullanıcı JWT'si kabul ediyor (`Program.cs:57-58`); servis kimliği kabulü hiçbir dilimde yazılı değil.
- AC-45 yalnız pozisyonu ölçüyor; X17'deki birim kapatma, birim değiştirme ve geçerlilik tarihi yolları yok.
- "Yanıt yoksa reddet" kuralı, HCM kapalıyken İK kullanmayan kiracıları da kilitler (çıkarım).
- Düzeltme: Ö-4 üçe bölünsün: okuma; kişi açma/pasifleştirme; koruma (DL-6 sorgusundan sonra). HCM kullanmayan kiracı için kural yazılsın.

**E-3. Hassas veri kuralları sessizce düşmüş.**
- Kanıt: Eski paket taslak içeriğinin şifreli ya da karartılmış olmasını (335, 1128), MOD-0314 kuralı gelene dek hassas okumanın reddini (1247, 1255) ve hassas okumanın denetlenmesini (685) istiyordu. Eski F-3 "şifresiz saklanıyor" diyordu.
- Yeni F-3 (P628) şifrelemeyi anmıyor; "Taşınmayanlar" tablosunda üçü de yok. `view_sensitive` ise doğum tarihi ve iletişimi açıyor.
- Süreç G okuma izini istemiyor; bu bir gerekçe olabilir ama yazılmamış.
- Düzeltme: Üçü için açık sahip kararı (A-13), DL-1'den önce.

**E-4. Gönderme ve geri çekmenin yarıda kalma sırası tanımsız.**
- Kanıt: Onayın sırası yazılı (P690), gönderimin değil. Durumlarda "gönderiliyor" yok (P129); P337 "ara durumda kalmaz" diyor.
- Sonuç (çıkarım): Motor işi açıp HCM yazamazsa taslak düzenlenebilir kalır, onaylayıcı sahipsiz iş görür. Geri çekmede motor kapanıp HCM yazamazsa istek "Onay bekliyor"da asılı kalır; motorun "kararsız kapandı" yanıtının (kanıt işleyicisinde var) ne yapacağı yazılmamış.
- Güvenilir iptal `ApprovalTaskId` ister; varlıkta yok (P131).
- FU06 AC-15 ve AC-19 yineleme anahtarını yalnız benzersiz kimlik biçiminde kabul eder; P222'deki "istek kimliği + SubmissionNo" düz birleşimi 400 alır.
- Düzeltme: Önce niyet ve `SubmissionNo` kaydı, sonra motor, sonra kesinleştirme; türetilmiş GUID anahtar; iki yarıda kalma için kabul maddesi.

## ÖNEMLİ

- **Ö-A. İzin listesi eksik.** Kullanıma alma notu (P373) yalnız bu modülün izinlerini sayıyor. Birim, pozisyon, elle atama ve şirket okuma ayrıca `platform.organization-units.read`, `platform.positions.read`, `platform.position-assignments.read`, `mdm.legal-entities.read` ister. Yalnız İK izni olan kullanıcı formu dolduramaz. Rol başına tam izin tablosu yazılsın.
- **Ö-B. DL-2 ve DL-3 ön koşulları eksik.** AC-16 (yönetici) ve AC-23 (boş pozisyon) dizin okuması ister; pozisyonu elle atanan kişinin hesabı da gerekir. Ö-4 ve Ö-3 yalnız sonraki dilimlere bağlanmış.
- **Ö-C. DL-2 tek başına kabul edilemez.** DL-1 deneme verisini siliyor, çalışan ilk kez DL-5'te oluşuyor; E4 için veri kaynağı yazılmamış. DL-1 de ekransız, ama pakette E4 "gerçek servis ve ekranla" diye tanımlı (P474).
- **Ö-D. Aynı kişiye iki çalışan yarışı.** Tekil dizinler pozisyonu ve `EmployeeId`'yi korur. Aynı yeni kişi için eşzamanlı iki onayda ikisi de benzer kişi aramasını geçebilir (çıkarım). AC-38 yalnız pozisyonu ölçüyor; karar anındaki K14'ün (senaryo 15) maddesi yok. Kiracı düzeyinde sıralama ve madde eklensin.
- **Ö-E. Benzer kişi yanıtı sızdırabilir.** Aday bilgisi yalnız `create_draft` ile dönüyor; P214 bu ucu kapsamıyor. "Aynı kişi" seçilince eski kaydın doğum tarihi de gelir. Dönecek en az alan ve izin yazılsın.
- **Ö-F. Onay sayfasında ad yok.** AC-33 çalışanın adını saymıyor; prototipte başlıkta var. K9'daki "kişinin kendi elle ataması" (senaryo 18) için de gösterim ve madde yok.
- **Ö-G. Görev Merkezi eksik.** Ö-8 yalnız geri çevirmeyi kaldırıyor. "Bilgi iste" de üretiliyor (`WorkItemProjectionService.cs:279`) ve motor 400 verecek. Devir not alanı açık. "Onayla" `WORKCENTER_APPROVE` kodu yolluyor; sabit neden kodu listesi pakette yok.
- **Ö-H. Ö-1'in sınırı yanlış.** FU06 paketi de ana depoda yok; paketi ve onayı da taşınmalı. Şablon ve izin listesi girdisi FU06'da kapsam dışı, MOD-0251'e bırakılmış; pakette dilimi yok. İyi haber: dalın 41 dosyasının hiçbiri ortak atadan (`ce376a66f`) beri ana dalda değişmemiş.
- **Ö-I. Admin aday olabilir.** Admin ekiminde `approve` var (`DataSeeder.cs:40`). Motor izinleriyle birleşirse kiracı yöneticisi aday olur ve kişisel veriyi kiracı geneli izni olmadan görür (K8). Sahibe sorulsun.

## KÜÇÜK

- P200: Viewer `view_status_history` de taşıyor (`DataSeeder.cs:55`); bu, gerekçeleri açan izin.
- P197: "Hesap e-postası" yeni değil; `internal/users/contacts` kimlikten e-posta veriyor (yalnız etkin kullanıcı, iç anahtarla).
- P489: DL-2 ile DL-3'ün ortak dosyası yalnız denetleyici değil; `CoreHrEmployeeMasterModels.cs`, `SharedResource`, `PageHelp*` de ortak.
- P490: DL-6 ile DL-8 bağımsız değil; ikisi de profili değiştiriyor.
- P592: Denetimde değişen alan adı; süreç K10 alan adını da istemiyor. Fark tablosunda yok.
- P691: Yeniden etkinleştirilen eski kişinin geri alınması yazılmamış.
- A-9, iki K30 bildirimini adıyla saymıyor: başkasınca iptal edilen taslak ve başlamadan iptal.

## Sorulara kısa yanıt

**1. Sahip kararları:** Tek pozisyon–tek çalışan, eksik taslak, serbest adım ve adayın adının Görev Merkezi'nde görünmemesi doğru. Hatırlatma pakette hâlâ açık (A-9); defterde sahip kararı bulamadım.

**2. Kod:** Yukarıdakiler dışında baktığım satırlar doğru: Ö-1, Ö-2, Ö-6, Ö-8, Ö-9, Gateway, defterdeki sekiz borç, F-1, F-14, BL-324.

**3. AC ↔ dilim:** 52 madde eksiksiz eşleşiyor.

**6. Kararlar**
- DL-1 öncesi: A-8, yeni A-13.
- DL-2/DL-3 öncesi: A-4, A-6, A-10.
- Şimdi, çünkü başka modül işini başlatır: A-1, A-2, A-5, A-12.
- DL-6 öncesi: A-3. Sonra: A-7, A-9, A-11 (A-11 gerçek veriden önce).
- Yazılmamış: servis kimliği yöntemi, neden kodu listesi, HCM'siz kiracıda koruma.

**A-12:** İzin; çalışan kimliği, aktiflik, işe giriş tarihi ve şirket için `/me` ile `/{id}` özetini okur.
- Geliştirmede sahte bağdaştırıcıyla ilerler. Üretimde DL-4'üne dek talep gönderme ve hak girme 503 verir (İzin AC-59, satır 376). **Yani bu paketin aktifleşmesi, hesap bağı ve okuma uçları olmadan gerçek kullanımda çalışmaz.**
- İki uç talep için yeter; İK listelerinin eşitlemesi üçüncü ucu ve servis kimliğini ister.
- Sözleşme v0.3 eskidi: `Employee.HireDate`'i kaynak alıyor, paket artık yazmıyor (P143); `view` da tek başına yetmeyecek.
- İzin onaylayanı elle pozisyon atamasından bulur; atamalar ayrıca girilmeli.
- Defter İzin'i 10 Ocak'a koyduğu için okuma dilimi şimdi karara bağlanmalı.

**7. Süre:** Belirgin iyimser: Ö-1 (kalan 19 kabul maddesi, taşıma, şablon), Ö-3, Ö-4, DL-1, DL-5. Paralel gidemez: Ö-3/6/7 (kimlik servisi); Ö-1/2/4/5/8/9'un ortak Platform dosyalarına dokunanları; DL-6 ile DL-8.

**8. Sadeleştirme**
- "Sistem kullanıcısı" formdan çıkıp yalnız profilden bağlansın: onaydaki telafi adımı kalkar, bağ ilk sürümde kalır (sahip kararı).
- Görev Merkezi satırı yalnız "Aç ve incele" sunsun.
- Adım rozeti ve `cancel-any-draft` sonraya kalsın.

## Bakmadıklarım

Canlı veri, HCM Mongo'sunun işlem desteği, derleme ve test süresi, SOP §23.1 metni. Dizin yazma işleyicilerini, yerelleştirme ve sayfa yardımını, eski paketin tamamını satır satır okumadım; F-2, F-6 ve F-16'yı kodda ayrıca doğrulamadım.
