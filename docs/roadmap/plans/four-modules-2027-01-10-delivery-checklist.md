# Dört modül: teslim listesi (10 Ocak 2027)

> Çalışan, İzin, Toplantı, Zaman Çizelgesi. Hazırlayan: CT, 2026-12-24. Bu liste izin vermez: GitHub, ana dal, canlı
> sistem ve başka modül işleri ayrıca sahibin sözünü ister. Ayrıntı: `four-modules-2027-01-10-work-ledger.md`.

Bir satır, "Bitti sayılması için" sütunundaki şey **görülünce** işaretlenir; "kod yazıldı" yetmez.

## 1. Teslimden önce verilecek veri ve ayar

Bunlar eksikse ekranlar çalışsa bile insanlar kullanamaz.

| ✓ | İş | Kim | Bitti sayılması için |
|---|---|---|---|
| ☐ | Şirketler ve birimler girilmiş; her birim doğru şirkette | Organizasyon yöneticisi | Şirket başına birim listesi gözden geçirildi |
| ☐ | Herkesin ana pozisyonu var | İK | Pozisyonu olmayan etkin kişi sayısı 0, ya da istisnalar yazılı |
| ☐ | Her pozisyonun üst pozisyonu var; genel müdürler grup başkanına bağlı mı kararlaştırıldı | İK + sahip | Üstü boş pozisyonların listesi sahipçe onaylandı |
| ☐ | İzin onaycısı: her şirketin pozisyonu ve grup yedeği seçildi | İK | Ayar ekranında kırmızı uyarı yok |
| ☐ | En az iki İK yetkilisi var (kimse kendi hakkını giremez) | Sahip | İki kişinin rolü verildi |
| ☐ | İzin türleri girildi: birim, onay, tek talepte en çok gün | İK | Türler ekranında onaylı liste |
| ☐ | 2027 izin hakları ve geçen yıldan devirler girildi | İK | "Hakkı girilmemiş çalışan" uyarısı 0 |
| ☐ | 2027 çalışma takvimi: resmî tatil, şirket kapanışı, telafi günü | İK | Örnek bir haftanın izin günü sayısı elle hesapla aynı |
| ☐ | 4–6 toplantı türü girildi (sahip kararı bekliyor; 27 Ekim ölçümünde canlıda tür yoktu) | Sahip + CT | Yeni toplantı formunda tür seçilebiliyor |
| ☐ | Zaman Çizelgesi: kategoriler ve onay havuzu pozisyonu | İK | Yöneticisi olmayan bir kişinin çizelgesi onaya düşüyor |
| ☐ | Çalışanlar tek tek girildi (toplu aktarma yok) | İK | Çalışan sayısı İK listesiyle aynı |
| ☐ | E-posta gönderimi canlıda çalışıyor | CT + sahip | Deneme daveti gerçek kutuya geldi |

## 2. Kullanıcı ve yetki

| ✓ | İş | Kim | Bitti sayılması için |
|---|---|---|---|
| ☐ | Hesap, çalışan kaydına bağlanıyor | Kimlik tarafı (kabul etti, 2026-12-24; günü bekleniyor) | Yeni çalışanın hesabında kendi kaydı görünüyor |
| ☐ | İlk olarak İK yetkililerinin hesapları bağlandı | Kimlik tarafı + İK | İK, izin hakkı girebiliyor (bağsız hesap giremez) |
| ☐ | Çalışan rolü bağ kurulunca kendiliğinden geliyor, iş bitince geri alınıyor | Kimlik tarafı | Elle rol verilmeden izin isteyebiliyor; yalnız hesabı olan isteyemiyor |
| ☐ | Şirket dışı kullanıcı İznim menüsünü görmüyor | CT | Tedarikçi hesabıyla denendi |
| ☐ | İK, yönetici ve çalışan rolleri ayrı ayrı denendi | CT | Yetkisiz kullanıcı menüden de adresten de giremiyor |
| ☐ | Bir kiracı ötekinin verisini göremiyor | CT | Dört modülde de test geçti |

## 3. Modül modül: 10 Ocak'ta ne çalışacak

**Çalışan (MOD-0251)**
- ☐ Paket onaylandı (şimdi: taslak PR 576, ikinci kişinin onayı bekleniyor)
- ☐ Yeni çalışan formu, taslak, benzer kişi uyarısı
- ☐ Onaya gönderme, onay ve geri çevirme, geri çekme
- ☐ Onaydan sonra aktif çalışan ve çalışan numarası (`EMP`)
- ☐ Liste, profil, geçmiş
- ☐ İzin'in okuyacağı çalışan özeti

**İzin (MOD-0280-FU02)**
- ☐ Paket yazıldı, incelendi, onaylandı
- ☐ İznim: bakiye, tam ve yarım gün izin isteme, iptal
- ☐ Yönetici Görev Merkezi'nde onaylıyor ya da nedenle reddediyor
- ☐ İK: bütün talepler, izin hakları ve bakiyeler, toplu hak girişi, izin türleri, şirkete göre onaycı
- ☐ Tatil, kapanış ve telafi günü sayımı; sonradan değişen takvimde gün iadesi

**Toplantı (MOD-0357)** — kapsam prototipten sonra sahipçe kesinleşir
- ☐ Yazma güvenliği (S28)
- ☐ Davet hataları: sonradan eklenene davet, postada doğru saat, eski kayıt dönerse uyarı
- ☐ Yalnız düzenleyen ve yetkili değiştirir; başkası düğmeyi görmez
- ☐ Saat değişince yeniden sorma (süre yetmezse ilk inen)
- ☐ "Google Meet'i aç" düğmesi; "Yer"deki bağlantı tıklanır
- ☐ Tutanak: ekrandakini yayımlama, boş tutanağı reddetme, yanlış kararı düzeltme
- ☐ Devam toplantısı önceki katılımcılarla açılır
- ☐ 4–6 toplantı türü elle girildi; Outlook ve Gmail'de davet denendi
- Yetişirse: kısa form ve gündem, madde notu, ayrı bağlantı alanı

**Zaman Çizelgesi (MOD-0280-FU01)** — temel sayfalar önceden teslim edildi; yeniden denenecek
- ☐ Haftalık giriş, sayaç, gönderme ve onay bugünkü sürümde denendi
- ☐ Kullanım kolaylığı düzeltmeleri kararlaştırıldı ve yapıldı
- ☐ Kategoriler kuruldu, yedek onaylayan pozisyonu seçildi, yetkiler rollere verildi
- ☐ Hatırlatma ve sayaç kapalı
- İzinli günün çizelgede görünmesi: öneri İzin canlıya çıktıktan hemen sonra (sahip kararı bekliyor)

## 4. Teslim gününün denemesi

Tek hikâye, gerçek ekranlarda, baştan sona:

1. ☐ İK, Ayşe'yi çalışan olarak girer; İK onaycısı onaylar.
2. ☐ Ayşe'nin hesabı bağlanır; İznim menüsü kendiliğinden gelir.
3. ☐ İK, Ayşe'nin 14 gün hakkını girer.
4. ☐ Ayşe, içinde tatil olan bir hafta için izin ister; sayı doğrudur.
5. ☐ Yöneticisi onaylar; bakiye düşer.
6. ☐ Ayşe izinliyken toplantıya çağrılır; düzenleyen uyarıyı görür (kapsama alınırsa).
7. ☐ Toplantı yapılır, tutanak yayımlanır, karardan görev doğar.
8. ☐ Ayşe görevde çalıştığı saati çizelgesine yazar; yöneticisi onaylar.
9. ☐ Yöneticisi olmayan genel müdürün izni şirketin onaycısına, yoksa grup yedeğine düşer.

## 5. Kalite ve güvenlik

- ☐ Her parça bağımsız incelendi; açık ağır bulgu yok
- ☐ Otomatik testler ve GitHub kontrolleri geçti
- ☐ 7 dilde metin tam: en, tr, fr, es, zh, ar, ru (Platform sayfalarında en, tr)
- ☐ Telefon, tablet ve bilgisayar genişliğinde denendi
- ☐ Kim ne yaptı kaydı dört modülde de tutuluyor
- ☐ Sayfa içi yardım ve kısa kullanım anlatımı hazır

## 6. Canlıya çıkmadan önce (her biri ayrı izin)

- ☐ Canlı veritabanı işlem desteği (çoğaltma kümesi) ölçüldü; yoksa Çalışan servisi canlıda açılmaz
- ☐ Canlıda eski taslak, çalışan ve yinelenen numara sayıldı
- ☐ Canlıda pozisyonu ya da üst pozisyonu eksik kişiler sayıldı
- ☐ Veritabanı diskinin şifreli olduğu doğrulandı (gerçek çalışan verisinden önce)
- ☐ Yedek alındı, geri dönüş adımı yazıldı ve denendi
- ☐ Çalışan'ın ilk üç parçası aynı yayında çıkıyor

## 7. Hukuk ve İK'ya sorulacaklar

- ☐ Yol izninin yıllık sınırı
- ☐ İptal edilen taslaktaki kişisel verinin saklama süresi
- ☐ Çalışan verisi için aydınlatma metni gerekip gerekmediği
- ☐ Zaman Çizelgesi'nde paketin "canlıdan önce onaylanmalı" dediği hukuk maddeleri

## 8. 10 Ocak'ta OLMAYACAKLAR (sunumda açıkça söylenir)

| Modül | Hemen sonra ya da ileride |
|---|---|
| Çalışan | Evrak, adres, acil durum kişisi, ücret, işten çıkış, zimmet, toplu aktarma |
| İzin | Saatlik izin, erken dönüş, İK'nın çalışan adına girişi, onayı aktarma, şirket izin takvimi; toplu izin |
| Toplantı | Sistemin Meet / Teams bağlantısı üretmesi, karşı tarafın dolu saatleri, uygun saat bulma, başka saat önerme, dış katılımcı kaydı, e-imza (öneri; prototipten sonra kesinleşir) |
| Hepsi | Excel ve PDF dışa aktarma (Çalışan ve İzin için karar; ötekiler ayrıca kararlaştırılır) |

## 9. Teslim paketi (yöneticiye verilecek)

- ☐ Tek sayfalık özet: ne çalışıyor, ne sonra gelecek
- ☐ Rol başına kısa kullanım kılavuzu: çalışan, yönetici, İK, toplantı düzenleyen
- ☐ 4. bölümdeki hikâyenin sunum akışı ve örnek verisi
- ☐ Bilinen sınırlar listesi
- ☐ Geçici dosyalar, prototipler ve deneme verisi temizlendi
- ☐ Çalışan'da takıldığımız yerlerin notu EES'e iletildi
