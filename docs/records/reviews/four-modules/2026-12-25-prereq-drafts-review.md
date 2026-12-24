# Dört modülün ön koşul taslakları: bağımsız inceleme (25 Aralık 2026)

> İncelenen: `docs/roadmap/plans/four-modules-prereq-drafts/` altındaki yedi dosya (özetler en altta). İnceleyen taslakları yazmadı.
> Yalnız kod, belge ve git geçmişi okundu. Servis, derleme, test ve depo betiği **koşulmadı**. Öneridir; onay ya da kod izni değildir.
> **[Ö]** ölçüldü (kodda ya da git'te görüldü), **[Ç]** çıkarım.

## Kısa cevap

| Dosya | Sonuç | Önce düzeltilecek |
|---|---|---|
| `o1-transfer-list.md` (Ö-1) | **KOŞULLU** | B-9, B-10 |
| `o2-o10-addenda.md` | Ö-2 **UYGUN**, küçük eklerle · Ö-10 **KOŞULLU** | B-3 |
| `o3-service-pairs.md` | **KOŞULLU**, hafif | B-12, B-13 |
| `o4-people-directory.md` | **KOŞULLU**, en çok iş burada | B-1, B-2, B-7, B-8 |
| `o5-o6-o9-small.md` | **KOŞULLU** | B-4, B-5, B-11 |
| `o8-p5-work-center-cards.md` | **KOŞULLU**, hafif | B-14 |
| `owner-permissions-xmc001.md` | **UYGUN DEĞİL**: bu hâliyle sahibe gösterilmesin | B-4, B-5, B-6 |

- Ölçüme dayanan iddiaların çoğu doğru. Yanlış ya da eksik olanlar bölüm 1'de.
- En ağır üç açık: rehber yanıtında atanan kullanıcı yok; MDM'nin "kapalı" hâli "şirket yok" gibi okunuyor; sahibin onay sözleri metinde anlatılmayan işleri de açıyor.
- Ö-7 (hesap–kişi bağı) hiçbir taslakta anılmıyor. İş defterine göre kimlik tarafı üstlendi, ama sözleşmesi yok. Klasöre tek satır not gerekir: Çalışan DL-8 ve DL-9 onu bekliyor.

## 1. İddiaların denetimi

| İddia | Sonuç |
|---|---|
| 41 dosya: 9 yeni, 32 değişen, +3397 / −79 | **Doğru** [Ö]. Listede eksik dosya adı yok |
| 32 dosya ana dalda `ce376a66f`'deki hâliyle aynı; 9 yeni dosya ana dalda yok | **Doğru** [Ö]: `origin/main` `b321fb4b6` ve bu dalın ucu için 32/32 |
| `ce376a66f` ana dalın atası değil; ortak ata `93cd3489c`, arada 116 commit | **Doğru** [Ö]. Çalışan paketinin "ortak ata" sözü git geçmişi için yanlış |
| Deneme commit'ini içeren uzak dal görülmedi | **Doğru** [Ö]: yerel bilgiye göre; ağ kullanılmadı |
| A-17: motor izne gövdeden önce bakıyor | **Doğru** [Ö]: `TrustedWorkflowConsumerRequestExecutor.cs:293-300`, gövde sonra okunuyor |
| DL-4 ve DL-5 toplam 19 madde | **Doğru** [Ö]: 8 + 11 |
| Çakışan dallar | **Eksik** [Ö]. `origin/feature/pss/mod-0023-fu01-global-object-transition-gate-support` da `WorkflowModels.cs`'yi değiştiriyor (son commit 2026-08-07). "Okunmadı" denen dört tedarik zinciri dalında dosya `wms-ct-01`'dekiyle **birebir aynı**: beş ayrı çakışma değil, tek çakışma |
| Çift tablosunun sahibi MOD-0033 | **Doğru** [Ö]: koddaki kural ve FU02, FU03, FU04 paketleri. Çalışan ve İzin paketindeki "MOD-0018" düzeltilmeli |
| 7 çift; HCM ve Platform yok; FU05 birleşmemiş, 9 test dosyası sayıyor | **Doğru** [Ö] |
| MOD-0290-FU08 ucu dalda hazır, ana dalda yok | **Doğru** [Ö]: `feature/mdm/mdm-fu08-dl1-r1`, son commit 2026-12-21. Dal **yalnız yerelde** görünüyor; uzak kopyası bulunmadı. Taslak bunu yazmıyor |
| FU08 izin listesinde İK yok; ad ve istemci kimliği birlikte denetleniyor | **Doğru** [Ö] |
| WC1 paketinin onay satırı yok | **Doğru** [Ö]: `approvals.tsv`'de yok |
| "İzin modülünün üç anahtarı da böyle eklenmişti" | **Yanıltıcı** [Ö]. `5bdf42fa4` yalnız kapalı listeyi ve iki testi değiştirdi. Sahip izni (`hcm-leave-xmc001-authservice-consent-01.md`) başlangıç verisini **açıkça dışarıda bıraktı** ve İzin paketinin onaylı sürümüne bağlandı |
| "Üçüne de XMC-001 yeter; paket gerekmez" | **Dayanağı eksik**; bkz. B-4 |
| Ö-9 dosyası "ve testi" | **Yanlış** [Ö]: bu manifestin testi yok; yeni yazılacak |

## 2. Bulgular

### Yüksek

**B-1. Rehber, pozisyona kimin atandığını söylemiyor (Ö-4a).** Yanıtta "pozisyon, atama türü, başlangıç, bitiş" var; atanan kullanıcı yok.
Çalışan paketi K9: pozisyonda **başkasının** elle ataması varsa dolu sayılır, atanan hesabın e-postası Ayşe'nin iş e-postasıyla aynıysa boş sayılır.
Kullanıcı kimliği olmadan karar anında bu ayrım yapılamaz. Alan kayıtta var (`PositionAssignment.UserId`).
→ Yanıta `userId` ve `isCancelled` eklenir (ya da iptaller hiç dönmez, bu yazılır). `onDate` tek gün sorar; K9 "o tarihte ve sonrasında" diyor. İleri tarihli atama da dönmeli.

**B-2. Kullanım korumasında yarış var (Ö-4c).** Platform "kullanan var mı?" diye sorar, "yok" yanıtını alır, sonra yazar. Arada İK Ayşe'yi o pozisyona alırsa ikisi de geçer.
Taslak bunu ne çözüyor ne bilinen sınır olarak yazıyor.
→ En az: yazmadan sonra yeniden sorulur, kullanım çıkarsa uyarı kaydı düşer; ya da sınır pakette sahibe açıkça yazılır. Kabul maddesi eklenir.

**B-3. MDM'nin 404'ü iki ayrı şey demek (Ö-10).** Taslak 404'ü "şirket yok, istek taslağa döner" diye okuyor. FU08 AC-11'e göre alıcı **kapalıyken** de 404 gelebilir (rota yok, `X-Tenant-Id` başlığı gönderilmişse).
Yani MDM geri alınırsa bekleyen işe girişler sessizce taslağa döner. Çalışan paketinin 6. çalışma kuralı tersini ister: okunamıyorsa istek "Onay bekliyor" kalır.
→ İK servisi yalnız MDM'nin kendi zarfını taşıyan 404'ü "şirket yok" sayar; zarfsız 404 ve başlıksız 400 "bilinmiyor" sayılır. Kabul maddesi: alıcı kapalıyken karar bekler.

**B-4. "Paket gerekmez" ayrımı yazılı çalışma kuralıyla çelişiyor (Ö-5, Ö-6, Ö-9).** Taslak `AGENTS.md` §10 ve XMC-001'e bakmış.
`control-tower-operating-card.md` §7c/2'ye bakmamış: başka sahibin modülünde ek (izin anahtarı, okuma alanı) için **önce paket önerisi, inceleme ve onay, sonra kod**. İzin'in emsali de bunu kendi paketinin onaylı sürümüyle karşıladı.
Yeni ayrı paket gerekmez; bu doğru. Ama üç iş onaylı bir paket sürümünde **yazılı olmalı**. Çalışan paketi bunları zaten yazıyor; bugünkü özeti (`c6cfa1f8…`) için onay satırı yok [Ö].
→ Doğru cümle: "Ayrı paket gerekmez; sahibin izni **ve** Çalışan paketinin onaylı sürümü gerekir." İzin metninin A başlığı buna göre değişir.

**B-5. Yeni izinler yönetici rolüne kendiliğinden gidebilir (Ö-6).** `DataSeeder.cs` içindeki `Mod0251AdminGrantKeys` listesi varsayılan kiracının Admin rolüne doğrudan izin yazar.
Bu yol "yalnız elle verilir" listesine **bakmıyor** (`AssignModuleGrantsAsync`) [Ö]. 14 anahtar bu listede durduğu için yeni üçü de yanlışlıkla oraya eklenebilir.
Taslağın "toplu verme yolları bu listeyi atlar" sözü bu yol için geçerli değil; kabul maddesi de yalnız yeni kiracıyı ve modül açılışını ölçüyor.
→ "Üç anahtar yalnız kataloğa girer, iki dağıtım listesine girmez" yazılır. Kabul: servis açılışından sonra varsayılan kiracının Admin'i üçünü de taşımaz. Sabotaj: anahtar dağıtım listesine eklenir, test kırılır.

**B-6. Sahibin onay sözleri, okuduğundan fazlasını açıyor (`owner-permissions`).**

| Söz | Söylenmeyen |
|---|---|
| Ö-9 | Menü izni `view`'dan `search`'e geçiyor; yalnız "görme" verilmiş kişi menüyü kaybeder. Ayrıca "sonraki dilimler kendi satırlarını ekleyebilir" süresiz ve listesiz bir izindir |
| O-12 | "Devret karttan kapansın" tür belirtmiyor; işe girişte Devret **kalıyor**. Tek yönetici birkaç gün yoksa talebin onu bekleyeceği de yazmıyor (hazır metin bunu söylüyor) |
| Ö-1 | Tek sözde dört karar: gönderme, belge alma, FU06 numarası, öteki işin yeni numarası. Son ikisi ön sipariş ekibinin kaydını ve paketini değiştirir; dosyalarda yok |
| Baş not | "GitHub'a gönderme ayrıca sorulur" diyor, İzin 5 göndermeyi istiyor. Deponun herkese açık olduğu yazılmıyor (işletim kartı §7b üstü) |
| Tek yanıt | "1, 2 ve 3: evet (a)" sözü, ayrı sözlerdeki sınırları (sahip, dil dosyaları) taşımıyor |

→ Bölüm 4'teki metinler önerilir.

### Orta

**B-7. İşlem anahtarının kapsamı eksik (Ö-4b).** "Farklı içerik 409" kabulde yalnız farklı adla ölçülüyor. Anahtar kaydı **işlem türünü ve kişi kimliğini** de tutmalı: aynı anahtarla başka kişiyi kapatma isteği 409 almalı.
`Deprecated` ve `Deleted` durumundaki kişinin etkinleştirilmesi de tanımsız; öneri: 409. Aynı durumdaki kişide (zaten etkin) `changedByThisKey: false` döneceği yazılmalı; telafi buna dayanıyor.

**B-8. Ö-4c'nin eksik parçaları.**
- Platform bugün başka servise **servis belirteci almıyor**; belirteç isteyen istemci yalnız MDM'de var [Ö]. Yeni istemci, ayar ve kapalı-başarısız davranış dosya listesinde ve saatte yok.
- Zaman aşımı yok. Yanıtsız İK servisi her pozisyon kaydını bekletir. Öneri: 3 saniye, sonra 503.
- Korunan alan değişmiyorsa İK'ya sorulmamalı. Madde 13 kaydı ölçüyor, çağrının yapılmadığını ölçmüyor.
- Modül hakkı **geçici** askıdaysa koruma kalkar, çalışanlar durur. Paket kalıcı kaldırma için bunu kabul etmiş; askı hâli yazılmalı.
- Yazma yolları tarandı: altı işleyici doğru. `PUT {id}/reporting-lines` aynı işleyiciye gider ama durum, tarih ve şirketi depodan okur; koruma dışında kalması doğru, listede adı geçmeli. Birimin başlangıcını ileri alma iki belgede de yok; sorulmalı.

**B-9. A-17'nin 4. kuralının yeri yok (Ö-1).** "Dolu girdi yalnız kısıtlı şablonda geçer" denetimi şablonu okumayı gerektirir. İzin politikası yalnız kodu ve kimliği görür; şablon `WorkflowInstanceStartCoordinator`'da okunur.
Bu dosya, başlatma komutu ve gönderenin izinlerini işleyiciye taşıyan model "ek dosyalar"da yok. 1,5–2 saat iyimser; öneri 2–3.
Ayrıca "izin alınınca 403" ancak **yeni belirteçle** doğrudur; denetim JWT'ye bakar. Madde bunu yazmalı.

**B-10. Taşıma öncesi iki güvenlik adımı eksik (Ö-1).** Dal, depo herkese açıkken gönderilecek: e-posta, sır ve kişi adı taraması ile sahip sözünde kesin commit kimliği (`e604ddb08`) yazılmalı.
Geri alma da yazılmalı: 39 dosya tek commit olduğu için geri alınabilir; kısıtlı şablon **kurulduktan sonra** geri alma güvenli değildir, çünkü eski kod işareti tanımaz ve metni kabul eder [Ç].

**B-11. Saat dilimi "ayar" gibi görünen UTC dönebilir (Ö-5).** `TenantSettings.Timezone` varsayılanı `"UTC"` [Ö]. Hiç ayarlanmamış eski kayıtta uç `source: "setting"`, `UTC` der; kiracı varsayılanı İstanbul olsa bile ona düşmez.
Takvimle aynı davranış olduğu için sıra değişmemeli. → Bilinen sınır yazılır; gerçek kullanımdan önce kiracının değeri gözle doğrulanır. Askıdaki ve silinmiş kiracının yanıtı da tanımlanmalı.

**B-12. Zaman aşımı hiçbir sözleşmede yok (Ö-3 B, Ö-4, Ö-5, Ö-10).** Çalışan paketi her dış çağrı yanıtsız kalırsa beklemeyi ister (AC-56); İzin paketi 3 saniye ve tek yineleme yazar. Her uç için süre, yineleme sayısı ve "yanıt yok" sonucu aynı tabloda olmalı.

**B-13. Onaylayıcı uçları (Ö-3 B).** İstek ve yanıt Çalışan paketinin dört izniyle uyuşuyor. Eksikler:
- Ortak iç anahtar bütün servislerde aynı; ele geçen anahtar herhangi bir kiracıda "kim onaylayabilir" listesini verir. Bu bilinen sınır yazılmalı, uçta adet ve sonuç günlüğü (kimlik listesi değil) tutulmalı.
- "Girişteki kuralla aynı" sözünün karşılığı `TenantEffectivePermissionResolver`; dosya listesinde yok. Üç depoyu elle birleştirmek ikinci kural olur.

**B-14. Görev Merkezi metin kapısında açık (Ö-8, P-5).** `SignatureId` de serbest metindir ve "Onayla" ile motora gider [Ö]; reddedilen alanlar arasında yok. FU06 AC-21 onu da reddediyor. Listeye eklenmeli.
Dağıtıcı görevi ve örneği okuyacaksa kurucusu değişir: `WorkItemsForEveryTenantUserHttpTests.cs` de derlenmez, yani altıncı dosya olabilir. XMC-001 §3 bunu "uzlaştırma" sayar; raporda adı yazılmalı.

### Düşük

- **Ö-2:** hata tablosunda 401, 403 `RECORD_CODE_TENANT_NOT_ACTIVE`, 413, 422 ve `AUDIT_RECORD_UNAVAILABLE` yok. Çalışan paketi 422'yi "taslağa döner" sayıyor. Yeni tür eklemek dondurulmuş sözleşmeyi değiştirmez (§13); bu doğru.
- **Ö-2:** İK'nın `ConsumerService` değeri yazılmamış; adı baştan sabitlenmeli (öteki ikisinin kalıbıyla).
- **Ö-4a:** `hasMore` için sayfa yok; 100'den çok eşleşmede istek kalıcı bekler. Tam ad eşleşmesi seçeneği bunu kapatır. "ayse" ile "Ayşe" eşlemesi için ad alanı, dizin ve eski kayıtların doldurulması dosya listesine girmeli.
- **Ö-4a:** yönetici (K13) karar anında servis kimliğiyle hesaplanacaksa `reportsToPositionId` gerekir; Çalışan yazarına sorulmalı.
- **Ö-9:** `approve` ve `view_sensitive` manifestten geçince yeni kiracının Admin'ine kendiliğinden gider [Ç]. Kiracı geneli kapısı onu tutar; Ö-6'nın önce girmesi bu yüzden şarttır. Taslak sırayı doğru koymuş.

## 3. Sözleşme, kural, sabotaj ve saat özeti

| İş | Pakete uyum | Yol | Sabotaj | Saat (ajan) |
|---|---|---|---|---|
| Ö-1 | Uyumlu | FU06'ya yeni sürüm ve onay: doğru | Dördü üretim kodunu ölçer; 4. kural için koordinatör testi eklenmeli | 12–19 (taslak 11,5–18) |
| Ö-2 | Uyumlu | Ek ve onay, `.antigravity` için ayrı söz: doğru | Yeterli | 1,5–2,5 uygun |
| Ö-3 | Uyumlu; 5. çift İzin'i karşılar | İki ek: doğru | "Bilinmeyen anahtar 422" ve iç anahtar için sabotaj yok | 6–9 uygun; 5. çift +0,5–1 |
| Ö-4a | **Eksik alan** (B-1) | Tek ek paket: doğru | Türkçe harf, `hasMore` ve atanan kullanıcı için sabotaj yok | 4–6 |
| Ö-4b | Uyumlu; kapsam eksik (B-7) | Doğru | Denetim satırı ve işlem bütünlüğü için sabotaj yok | 3,5–5,5 uygun |
| Ö-4c | 11 yol paketle birebir | Doğru | On bir yolun her biri ayrı kırılmalı; şimdi yalnız `DELETE` | **5–7** (taslak 3–4) |
| Ö-5 | Uyumlu | B-4 | Yeterli | 1–1,5 |
| Ö-6 | Uyumlu | B-4 | Dağıtım listesi sabotajı eksik (B-5) | 1,5–2,5 uygun |
| Ö-8, P-5 | Uyumlu; işaret yerine türe bakma gerekçesi sağlam | WC1 ve DCP-004'e ek: doğru | Yeterli; `SignatureId` eklenmeli | 2,5–5 uygun |
| Ö-9 | Uyumlu | B-4 | Yeterli; test dosyası yeni | 1–1,5 |
| Ö-10 | **404 ayrımı eksik** (B-3) | FU08'e ek: doğru; MOD-0220'ye ikinci kapı açılmamalı | "Kapalı alıcı" sabotajı eksik | 0,5–1,5, FU08 birleşirse |

Benim saatlerim de tahmindir. Kiracı izolasyonu taslaklarda doğru yönde: kiracı belirteçten gelir, başka kiracının kaydı 404 ya da listede yoktur.
İç anahtarlı uçlarda (Ö-3 B, Ö-5) kiracı çağırandan gelir; bugünkü emsaller de böyledir.
Kişi adı adreste ve günlükte yok (Ö-4a gövdede gönderiyor): uygun.

## 4. Sahibe gösterilecek metin için öneri

Baş nota: "İzin 5 dışında hiçbir söz GitHub'a gönderme içermez." Toplu yanıt kaldırılır; her izin kendi sözüyle verilir.

| İzin | Önerilen onay sözü |
|---|---|
| Ö-5 | «Ö-5: evet. Yalnız kiracının saat dilimini okuyan bir iç uç, `WorkingHoursProvider` içindeki kuralın ortak sınıfa alınması ve testleri.» |
| Ö-6 | «Ö-6: evet. Üç izin kataloğa girer, hiçbir role kendiliğinden verilmez. Rol ekranına iki ad, 7 dilde.» |
| Ö-9 | «Ö-9: evet. Menü artık "arama" iznine bakar; yalnız "görme" izni olan kişi menüyü görmez. Yalnız DL-2 satırları; sonrakiler ayrıca sorulur.» |
| O-12 | «O-12: evet. Yalnız **izin** kartında ret, bilgi iste, devret ve not kapansın. Tek yönetici yoksa talep onu bekler. İşe giriş kartında Devret kalsın.» |
| Ö-1 a | «Deneme dalı `e604ddb08` GitHub'a yedeklensin; önce sır ve e-posta taraması yapılsın.» |
| Ö-1 b | «Paket ve karar belgesi yeni dala alınsın.» |
| Ö-1 c | «FU06 numarası gizli içerikte kalsın; ön sipariş ekibine haber verilsin, onların belgeleri ayrıca sorulsun.» |

Dosya listelerine eklenecekler: Ö-5'te yeni denetleyici, sorgu, işleyici, ortak sınıf ve testler; Ö-6'da yeni bir "elle verilir" testi; Ö-9'da yeni manifest testi.

## 5. Ölçülmeyenler

- Derleme, test, taşıma denemesi ve `--discover` raporları yeniden koşulmadı; çıkış kodları taslağın beyanıdır.
- Deneme kiracısının grup öneki, saat dilimi ve pozisyon atamaları ölçülmedi.
- `origin` bilgisi yereldeki son hâldir; uzak depo sorgulanmadı.

## İncelenen özetler (sha256)

| Dosya | Özet |
|---|---|
| `o1-transfer-list.md` | `d8d22f50789ae64e318ec89b87ff5a01a16f6f46dbdaaa24e60d88bd9f2c483c` |
| `o2-o10-addenda.md` | `09d7379d49b6833e96a04ec9855ca38595dd60e085ecfbe27e841bebdbc72acd` |
| `o3-service-pairs.md` | `c991a7d1451f3b1d63dfaf8b38b4fca61bd364192bbdac5a0ebcf701751f7e1f` |
| `o4-people-directory.md` | `55878c059297934715be0966c57a85ddb7b1851146d3e00909fac5479975ba9e` |
| `o5-o6-o9-small.md` | `d27455301ad357ffa2ea789c4f482f97913dca83e0e35bdf5b0a81ae2ad56e2e` |
| `o8-p5-work-center-cards.md` | `992e2e1e5644d985b00c7a6a78a963c51b2ca4078a4544dff511c49c50b5b343` |
| `owner-permissions-xmc001.md` | `40a70faad6d0f19ebbf3f3a39522f03030c2011dec89af5b4770d2e7d66448cc` |
