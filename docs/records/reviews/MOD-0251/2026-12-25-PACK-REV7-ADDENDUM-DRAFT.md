# MOD-0251 sürüm 7 eki — bağımsız inceleme

hedef: execution/domains/human-capital-management/work-packs/hcm-employee/PACK-REV7-ADDENDUM-DRAFT.md @ 12cabbf6fa7dd4227ddd2283ddc351dbea849ce70bbbe0c0f45e2241eadee14b
dayandığı paket: execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md @ c6cfa1f89a778a40b0c4976413a3b6b95604e83fc6f8f0770e54b3777c8bbc8d
yazar: CT · mg-ct-02 (oturum kimliği verilemiyor)
inceleyen: bağımsız alt ajan · claude-opus-5-6 (oturum kimliği verilemiyor)
tarih: 2026-12-25

# Sonuç

**KOŞULLU.** Ekin yönü ve tespitleri doğru. Uygulandığında pakette üç boşluk kalıyor (R-1, R-2, R-3); sürüm 7 yazılmadan önce ekte düzeltilmelidir. R-4 yazım değil sıra sorunudur
ve DL-3'ün dağıtımını durdurabilir. Bu kayıt onay değildir.

Yöntem: salt okuma. Ek, betikle geçici bir kopyaya uygulandı; paket dosyası değişmedi. Test ve servis koşulmadı.

## Ölçüm: eski ve yeni cümleler

- "Eski" metni olan 19 değişikliğin **19'u** sürüm 6'da birebir ve **bir kez** bulundu; satır numaraları beyanla aynı.
- Satır eklenen 6 yerin çapası da birer kez var. Yirmi beş değişiklik sırayla uygulanınca hepsi yerine oturdu.
- "Yeni" cümleler sürüm 6'da yoktur, beklenen budur.
- Aynı çapadan sonra iki ekleme olduğu için AC-83, AC-82'nin **önüne** düşüyor (sabotaj satırlarında da M-6e, M-3e'nin önünde). Yazarken sıra düzeltilmeli.

## Açık bulgular

### R-1 | ORTA | `ApplyStage` ne zaman boşalır

- Kanıt: M-6 kullanım sorgusunu "`ApplyStage` dolu" istekler üzerine kuruyor. Ek, boşaltmayı yalnız başlangıçtaki kural reddinde yazıyor. Kesinleştirmede ve telafi sonunda boşaltıldığı yazmıyor.
- Sonuç: dolu kalırsa onaylanmış ya da taslağa dönmüş istek pozisyonu ve birimi **süresiz** kilitler; istihdam iptal edilse bile.
- Düzeltme: M-4'e "aynı işlemde `ApplyStage` boşaltılır", telafi maddesine "taslağa dönen aynı yazmada boşaltılır". AC-45'e iki koşu: onaydan sonra yalnız istihdam sayılır; telafiden sonra sayı sıfırdır. Sabotaj: boşaltmayı kaldır.

### R-2 | ORTA | Dış iş gerekmeyen onayda adım belirsiz

- Kanıt: kişi dizinde zaten etkinse ve hesap bağı yoksa kişi adımı yoktur. M-3b "tutuyorsa `ApplyStage` ilerler" diyor, ama ilerleyeceği değer yok. `Checking`'de kalırsa çökmeden sonra
  başlangıç komutu yeniden koşar; `decision-apply-started` denetim satırı ikinci kez yazılabilir.
- Düzeltme: "Dış iş yoksa `Checking` kalır; başlangıcın yapıldığı `AppliedPersonPriorState` doluluğundan anlaşılır, yinelemede denetim yinelenir ama `DeclareNoChange` ile satır yazılmaz." AC-82'ye koşu eklenir.
  Bu alanın önceki gönderimden kalan değeri niyet yazılırken boşaltılmalıdır.
- `Checking`'in yazılma koşulu da yazılmalı: motorda karar onay, durum `PendingApproval` ya da `Withdrawing`, `ApplyStage` boş. Ret kararı niyet yazmaz.

### R-3 | ORTA | Kişi açıldıktan sonra gelen arama sınırı

- Kanıt: M-5a sınır aşılınca "istek taslağa döner" diyor. M-4 son adımda denetimi yineliyor; sınır orada aşılırsa kişi zaten açılmıştır. Doğrudan taslağa dönülürse dizinde etkin ama çalışanı olmayan kişi kalır.
- Düzeltme: "Dış iş başladıysa kalıcı ret sayılır ve telafi yolundan dönülür." AC-83'e bu koşu eklenir.

### R-4 | ORTA | Sürüm 7 dosyaya ne zaman yazılır

- Kanıt: onay satırı paketin **tam sha256'sına** bağlıdır. Plan sürüm 7'nin 27-28 Aralık'ta yazılmasını, 31 Aralık'ta sahibe sunulmasını, DL-3'ün 29-30 Aralık'ta yazılmasını istiyor.
  Paket dosyası CT dalında sürüm 7'ye çevrilirse sürüm 6'nın onayı o dosyayı karşılamaz; DL-3 (geç kalırsa DL-2) dağıtımı 31 Aralık'a kadar durur.
- Düzeltme: sürüm 7 metni DL-3 dağıtılana dek ayrı dalda ya da ek dosyada kalır; paket dosyası ancak DL-3'ün kapısı geçtikten sonra değişir. DL-3 kabulünün hangi sürümle ölçüleceği de yazılır.

### R-5 | DÜŞÜK | `changeInProgress` alanı yoksa

- Ö-4c en son yazılır. Alan Ö-4a yanıtında baştan bulunmalı, bulunmuyorsa "yanlış" değil bozuk yanıt sayılmalıdır; yoksa koruma sessizce kapalı kalır.

## `Checking` yarıda kalırsa

Bu adımda dış yazma yoktur, bu yüzden veri bozulmaz ve telafi gerekmez. Arka plan işi isteği `Checking` ile bulur, dizini yeniden okur ve denetimi baştan koşar. O ana kadar pozisyon ve birim
değiştirilemez; Platform kendi işaretini sildiği için iki taraf birbirini kilitlemez. Dizin uzun süre yanıtsızsa istek de kilit de sürer: ekte kabul edilen sınırdır, sağlık uyarısı vardır.
Karar verilmiş olduğundan süreç sahibi de iptal edemez. Eksik olan yalnız R-2'dir.

## Sürüm 6'daki sıra hatası

**Tespit doğru.** Satır 1058-1059 önce "yeniden denetim", sonra "tutuyorsa `ApplyStage` yazılır" der; kullanım sorgusu da (544, 594) yalnız açık istihdamı sayar. İki taraf ötekini görmeden geçebilir.
Yalnız sırayı düzeltmek yetmez, M-6 da gerekir; ikisi birlikte doğrudur.

**DL-1…DL-3'ün içeriğini etkilemez.** Değişen satırlar DL-4, DL-5 ve DL-6'nındır; M-5a ortak kural 6'ya yalnız karar anı için ekleme yapar; hiçbir DL-1…DL-3 maddesi değişmez, üç iş metni bu alanların
davranışını yazmaz. Sürüm 6 onaylanabilir. Tek etki R-4'teki sıradır.

## Gereklilik ve 10 Ocak

| Madde | Gerekli mi | 10 Ocak'tan sonraya kalır mı |
|---|---|---|
| M-1 | Evet; numarasız çalışan ya da takılı onay üretir | Hayır |
| M-2 | Olgu düzeltmesi, saati yok | Aynı sürüme girsin |
| M-3, M-6 | Evet, **Ö-4c ile birlikte**. Ayrı ayrı yarar sağlamaz | Ancak Ö-4c de kalırsa. Plan Ö-4c'yi ilk aktif çalışandan önce istiyor, o hâlde hayır |
| M-4 | Evet; Ö-4c olmasa da kapanan pozisyona girişi azaltır | Hayır; küçük ve DL-5'in içinde |
| M-5 | Doğru ama çok seyrek: aynı tam adla 1000'den çok kişi gerekir | **Evet.** O güne dek sonuç güvenlidir: istek bekler, çalışan oluşmaz. Kazanç 0,25-0,5 saat |

M-3, M-4 ve M-6 sonradan eklenirse DL-5 ve DL-6 yeniden test edilir; bu yüzden şimdi yazılmaları daha ucuzdur.

## Saat

Toplam doğru: alt sınırlar 4,0, üst sınırlar 7,0; dilim tablosu da tutuyor. Saatler tahmindir, ölçülmedi. İçinde 1-1,5 saat (H-2, H-3, H-4) sürüm 7'den bağımsızdır ve her durumda harcanır.
R-1…R-3 yaklaşık 0,5-1 saat ekler (tahmin); üst uca yakın plan yapılmalı. Sürüm 7'nin yazımı ve incelemesi toplamda yoktur, ek bunu söylüyor.

## H-2, H-3, H-4

Üçü de paket değişmeden kapanır; dayanak satır 134 ve 135 ölçüldü, 100 sınırının pakete yazılmaması doğrudur. Ayrıntı DL-4 v0.2 kaydındadır.
