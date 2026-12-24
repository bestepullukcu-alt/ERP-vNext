# Dört modülün ön koşul taslakları: kapanış incelemesi (25 Aralık 2026)

> İncelenen: `docs/roadmap/plans/four-modules-prereq-drafts/` altındaki sekiz dosya (özetler en altta). Önceki kayıt: `2026-12-25-prereq-drafts-review.md`.
> İnceleyen taslakları yazmadı. Yalnız kod, belge ve git okundu; derleme, test, servis ve depo betiği **koşulmadı**. Öneridir; onay ya da kod izni değildir.
> **[Ö]** ölçüldü (kodda, belgede ya da git'te görüldü), **[Ç]** çıkarım.

## Kısa cevap

| Dosya | Sonuç | Kalan |
|---|---|---|
| `o1-transfer-list.md` | **UYGUN** | — |
| `o2-o10-addenda.md` | **UYGUN** | — |
| `o3-service-pairs.md` | **UYGUN** | — |
| `o4-people-directory.md` | **KOŞULLU** | Y-1, Y-2 (yarışın iki açığı), Y-6 |
| `o5-o6-o9-small.md` | Ö-5, Ö-6, Ö-9 **UYGUN**, küçük ekle · E-5 **KOŞULLU** | Y-3, Y-8 |
| `o7-account-person-link.md` | **KOŞULLU** | Y-4, Y-5, Y-7 |
| `o8-p5-work-center-cards.md` | **UYGUN** | — |
| `owner-permissions-xmc001.md` | **KOŞULLU**; bölüm 5'teki dört düzeltmeden sonra gösterilebilir | Y-3, Y-9 |

- Altı yüksek bulgunun beşi kapandı. B-2'nin yolu doğru, ama iki açığı kaldı.
- Yanlış iddiaların hepsi düzeltildi.
- Ö-4c'de **yazar haklı**: yazdıktan sonra yeniden sormak yarışı kapatmaz.

## 1. Önceki bulgular

| Bulgu | Durum |
|---|---|
| B-1 atanan kullanıcı | **Kapandı.** `userId` dönüyor, iptaller dönmüyor, ileri tarihli atama dönüyor. E-posta gelmezse pozisyon dolu sayılıyor: güvenli yön |
| B-2 yarış | **Büyük ölçüde kapandı**; Y-1 ve Y-2 kaldı |
| B-3 MDM 404'ü | **Kapandı.** Yalnız kodu taşıyan 404 "şirket yok" sayılıyor; kabul 6 ve 7 ile sabotajı var |
| B-4 paket koşulu | **Kapandı.** Onaylı sürüm 6, ayrı izin ve izin kaydı birlikte isteniyor |
| B-5 dağıtım listesi | **Kapandı.** Kabul 2 sonucu gerçek açılış yoluyla ölçüyor; liste sayısı eksik (Y-8) |
| B-6 onay sözleri | **Büyük ölçüde kapandı.** Toplu yanıt kalktı, Ö-1 dörde bölündü; kalanlar bölüm 5'te |
| B-7, B-9…B-14 | **Kapandı** |
| B-8 giden istemci, süre, askı hâli | **Kapandı** |

| Yanlış ya da eksik iddia | Durum |
|---|---|
| "İzin'in anahtarları da böyle eklendi" | Çıkarıldı |
| Ö-9'un "testi" | "Yeni" diye düzeltildi |
| Çakışma listesi | Eksik dal eklendi; beş dal tek çakışma diye yazıldı |
| Ö-7 anılmıyordu | Ayrı dosya yazıldı |

## 2. Ö-4c: iki işaretli yol

**Hüküm: yazar haklı.** Yazdıktan sonra sormak çakışmayı yalnız **görür**; o anda iki yazma da olmuştur. Önceki incelemenin önerisi en az çareydi, çözüm değildi.
İki tarafın önce niyetini yazıp sonra ötekine bakması doğru kuraldır. Ama taslaktaki hâliyle iki sıra hâlâ ikisini birden geçirir.

**Y-1 (yüksek). Okuma sırası yazılmamış [Ç].**

1. İK servisi pozisyonu okur: açık.
2. Platform silmeyi yazar ve işareti **aynı işlemde** siler.
3. İK servisi işareti okur: yok. "Açık ve değişiklik yok" sonucuna varıp Ayşe'yi silinmiş pozisyona alır.

Platform İK'ya, İK niyetini yazmadan önce sormuş olabilir; o yüzden kimse kimseyi görmez.
→ 4a yanıtında **önce işaret, sonra kayıt** okunur; ya da ikisi tek anlık görüntüde okunur.
→ Aynı sorun İK'nın kullanım yanıtında da var: istek istihdama dönüşürken önce istihdam, sonra istek okunursa ikisi de görünmez. **Önce istekler, sonra istihdamlar** okunur ya da tek anlık görüntü kullanılır.
→ Okumalar birincil sunucudan yapılır. `OrganizationUnitRepository` bunu yapı belirteci için bugün yapıyor [Ö].

**Y-2 (yüksek). Süresi dolan işaretin İK'ya nasıl göründüğü yazılmamış [Ç].** Platform işlemi süreyi denetler, sonra kaydeder. Süre tam arada dolarsa İK işareti "yok" sayar, eski kaydı görür ve geçer; ardından Platform kaydeder.
→ `changeInProgress`, işaret **belgesi durduğu sürece** doğrudur; süresi dolmuş olsa da.
→ Süresi dolan işareti yalnız koşullu silme ya da devralma kaldırır. Platform'un son işlemi kendi işaretini siler ve "bir belge silindi" sonucunu şart koşar; belge gitmişse değişiklik geri alınır.
→ Süre için sayı yok. Öneri: 30 saniye; 3 saniyelik sorudan belirgin uzun, kullanıcı için kısa. Süre veri tabanı saatiyle ölçülür.
→ Süresi dolanı kim temizler, yazılmalı (sonraki istek ya da arka plan işi). Yoksa İK süresiz bekler.

**Sorulan üç durum**

| Soru | Yanıt |
|---|---|
| Platform yarıda çökerse | İşaret süresi dolana dek kalır. O sırada kayıt değiştirilemez (409), İK bekler. Veri bozulmaz. Y-2'deki temizlik kuralı gerekir |
| İK yarıda kalırsa | Niyet isteğin kendisindedir ve **süresi yoktur**; arka plan işi sürdürür. O bitene dek pozisyon korunur. Doğru yön; süre konmamalı |
| İki işaret birbirini kilitler mi | **Hayır.** Platform kullanım görünce işaretini siler ve vazgeçer; İK niyetini tutar ve yeniden dener. Bekleyen tek taraf İK'dır. Her Platform işlemi tek işaret alır, bu yüzden pozisyon ile birim arasında da çapraz bekleme olmaz |

**Küçükler.** Süren istek "1 çalışan kullanıyor" diye sayılırsa metin yanlış olur: "1 çalışan ya da süren işe giriş". `PositionRepository.cs` ve `OrganizationUnitRepository.cs` dosya listesinde yok; pozisyon yazımı bugün işlem içinde değil [Ö].
Eşzamanlı iki ad değişikliğinden biri artık 409 alır; bu da "davranış değişmez" sözünün istisnasıdır.
Çalışan paketi son adımda kural denetimini zaten yineliyor [Ö]; DL-5 metnine o denetimin dizini **yeniden okuduğu** yazılmalı.

**Eklenecek sabotaj:** okuma sırası ters çevrilir · süresi dolan işaret "yok" sayılır · son işlem silinen işaret sayısına bakmaz. Üçü de madde 20 ya da 21'i kırmalı. Saat 6–8,5 yeterli, üst uca yakın.

## 3. Ö-4a: tam ad ve 10 sayfa

- **Sessiz eksik sonuç yok.** 10 sayfa dolar ve `hasMore` hâlâ doğruysa sonuç "denetlenemedi"dir. Okunamayan sayfa da aynıdır.
- **Y-6 (orta). Bu sınırda istek kalıcı durur.** 1000'den çok aynı adlı kişide yeniden denemek sonucu değiştirmez. Olasılığı çok düşük; ama metin "geçici hata" dememeli, işletime bildirilmeli.
- Kabul yalnız 101 kişiyi ölçüyor. Eklenmeli: 1000 kişi geçer, 1001 kişi "denetlenemedi" olur; sınır yok sayılırsa test kırılır.
- Süre sayfa başına 3 saniye ve bir yinelemedir: en kötü durumda yaklaşık 60 saniye. Ekran için toplam süre konmalı (öneri 10 saniye).
- Sıra kişi kimliğine göre ve kimlik rastgele. Okuma sırasında eklenen kişi atlanabilir [Ç]. Karar anında arama yinelendiği için kabul edilebilir; sınır diye yazılsın.
- `HCM-EMP-DL3-v0.2.md` hâlâ `match` ve `after` göndermiyor ve `hasMore`'da duruyor [Ö]. Taslak bunu doğru söylüyor.

## 4. E-5 ve o7

### E-5: sahiplik ve kural izni

- **MOD-0286 sahipliği doğru, dayanağı değil.** Paket "list shell + factory" ve "Save View"ı standart başlıkları arasında sayıyor (147. satır; UIC-24) [Ö].
  Ama "kendi paketi dosyayı 'shared factory, XMC-001' diye anıyor" sözü **pakette bulunmadı** [Ö]. Paket ayrıca BL-440 liste fabrikası planını Control Tower'da bırakıyor.
  → Söz: "Standart MOD-0286'nın; dosya ortak bileşendir, XMC-001 §2 gereği her zaman sorulur; BL-440 planı CT'dedir."
- 68 sayfa betiği, `createList({ root })` emsali ve arama adının kaydedilmesi: **doğru** [Ö].
- **`.antigravity` izni gerekli, ama tek dosya yetmez. Y-3 (yüksek).** Aynı kural dört yerde daha yazılı [Ö]:

| Dosya | Ne diyor |
|---|---|
| `.antigravity/rules/frontend-js-standard.md:67` | Kayıt en az "filters + search + …" **içermelidir** |
| `.antigravity/workflows/quality-gate-datatable.md:41, :47` | Kabul listesi aramanın kaydedildiğini ve geri geldiğini sorar |
| `.antigravity/workflows/migrate-datatable-v2.md:39` | Kapsamda arama var |
| `.antigravity/agents/orchestrator.md:31` | Kaydet düğmesinin kuralı; satır okunup gerekirse uyarlanır |

  Yalnız 189. satır değişirse Çalışan listesi kendi kabul listesinde kalır. → En az ilk iki dosya E-5b'ye girer.

### o7: bekleyenlerle karşılaştırma

| Bekleyen | Uç | Sonuç |
|---|---|---|
| Çalışan DL-8: hesap arama, form ve profil | 1 | Var |
| DL-8: karar anında ve profilden bağlama; başka kişiye bağlıysa ret (AC-50, AC-51) | 2 | Var |
| DL-8: telafide yalnız kendi kurduğu bağı çözme (AC-75) | 3 | Var; `changedByThisKey` ve `linkOperationKey` bunu karşılıyor |
| DL-8: "hesabı var mı" ve konu kişi (K5) | 5 | Var |
| DL-9: `/me`, hesaptan kişiye | 4, tek kimlikle | Var |
| İzin DL-4 | DL-9 üzerinden; doğrudan uç istemez | Uyumlu |

- **Toplu okumalar en az veride:** 4 yalnız kimlik çifti, 5 bir de etkinlik bilgisi döndürür. Ad ve e-posta yok. Uygun.
- **Y-4 (yüksek). Sıra, takvimle çelişiyor.** o7 "Ö-7, sonra Ö-3'ün kalanı" diyor. Takvim (312. satır) "Ö-7, Ö-3 bitmeden başlamasın" diyor; Ö-3 kalanını 30 Aralık'a, Ö-7'yi 4 Ocak'a koyuyor [Ö].
  o7'nin sırası uygulanırsa Çalışan DL-4 ve DL-5 kimlik ekibini bekler. → Sıra: Ö-6, Ö-3'ün tamamı, Ö-7.
- **Y-5 (orta). Hesap araması adres listesine dönüşebilir.** Boş ya da tek harfli `query` için kural yok; uç ad ve e-posta döndürüyor. Var olan `contacts` ucunun notu adres listesinin toplu alınamamasını şart koşuyor [Ö].
  → En az 2 harf, boş sorgu 400; kabul maddesi ve sabotajı. Okuma uçlarında da yalnız adet günlüğe yazılır.
- **Orta.** Silinen hesabın bağı boşalacaksa `DeleteUserCommandHandler` ve silme yolu dosya listesine girmeli; bugün bağı bilmiyor [Ö]. Bu davranış için kabul maddesi de yok.
- **Y-7 (orta). Mesaj olduğu gibi gönderilmesin.** İki neden:
  1. Dosya yolunu veriyor, ama yerel bilgiye göre bu dal uzakta yok [Ö]; karşı taraf dosyayı açamaz. Dosya mesaja eklenir ya da izinle gönderilir.
  2. Son günü yazmıyor. "Hangi gün" yerine: "**En geç 4 Ocak**'ta ana dalda olması gerekiyor; yetişir mi?"
  Dördüncü soru da "Ö-6 ve Ö-3 önce girsin, uygun mu?" olmalı. Mesajın kalanı açık ve doğru.

## 5. Sahibin sözleri

| Söz | Tek karar mı | En az kapsam mı | Hüküm |
|---|---|---|---|
| Çalışan paketi sürüm 6 | Evet | Evet; özet doğru [Ö] | Gösterilebilir |
| Ö-5, Ö-6 | Evet | Evet | Gösterilebilir |
| Ö-9 | Evet | Evet | **Bir cümle ekle:** onaylama ve hassas bilgiyi görme izinleri yeni kiracının yöneticisine kendiliğinden gider; Ö-6'nın izni olmadan bir şey açmaz. "DL-2 satırları" yerine "dört yetki satırı" |
| Ö-1a | Evet | Evet; kesin commit yazılı | Gösterilebilir |
| Ö-1b | Evet | Evet | **Risk ve seçenek satırı ekle** (XMC-001 §1 biçimi); "yalnız yerel" yaz |
| Ö-1c | Evet | Evet | Gösterilebilir |
| O-12 | Evet; hazır metnin "Evet" yanıtıyla aynı [Ö] | Evet | Gösterilebilir |
| Ö-1d | Evet | Evet | Gösterilebilir, zamanı gelince |
| Ö-8 | Evet | **Eksik:** söz yeni başlığı ve 7 dili içermiyor; "yalnız … kapansın" onları dışarıda bırakır | Ekle: "Başlık kişi adı içermeden 7 dilde yazılsın." |
| E-5a | Evet | Evet | Gösterilebilir |
| E-5b | Evet | **Eksik:** tek dosya yetmez (Y-3) ve eklenecek cümle gösterilmiyor | **Gösterilmesin**; dosyalar ve cümlenin kendisi yazılsın |

Genel hüküm (Y-9): A bölümü, Ö-9 ve Ö-1b'deki küçük eklerden sonra gösterilebilir. B bölümünde Ö-8 ve E-5b düzeltilmeli.

E-5b için cümle önerisi: "İstisna: aranan metin kişi adı olabilen listede sayfa `savedView.persistSearch: false` yazar; arama kaydedilmez ve geri yüklenmez. Bu istisna sahip izniyle kullanılır."

## 6. Küçük

- **Y-8 (düşük).** `DataSeeder.cs`'te aynı denetimsiz yola giren **üçüncü** bir liste var: `Mod0251PlatformIntegrationGrantKeys`, varsayılan Admin'e yazar [Ö]. Önceki inceleme de bunu atladı.
  Kural "hiçbir dağıtım listesine" diye yazılsın; kabul 2 sonucu ölçtüğü için yeterli, sabotaja üçüncü liste eklensin.

## 7. Ölçülmeyenler

- Yarış sıraları metinden çıkarıldı; çalıştırılmadı.
- `--discover` raporları, saatler ve sır taraması yeniden koşulmadı. Uzak dal bilgisi yereldeki son hâldir.

## İncelenen özetler (sha256)

| Dosya | Özet |
|---|---|
| `o1-transfer-list.md` | `58103c825524c3bb38d0f8ce8a04cece5fca8689847fd7cdd2b5fdf834dd7edb` |
| `o2-o10-addenda.md` | `c0becb109b00e4a72bd99b203de04dbadd8930c367a563443a2b7461e2b65877` |
| `o3-service-pairs.md` | `b8f0353005a5917920557b2346822249f44f88c02b9fe305c339ed784298943f` |
| `o4-people-directory.md` | `836f3cec519cbf9c8f6188792d81db3d3b65f3194bc37ecd4e26d65ddd0fc8d1` |
| `o5-o6-o9-small.md` | `7363b883f5e48d8c48b53961a019e4738c9e9b218b9c384bf1859e46c865e136` |
| `o7-account-person-link.md` | `c9e82fcd5908f39d5c22f1029c4e5ded80061f295b210dae762c16101d685148` |
| `o8-p5-work-center-cards.md` | `efc23b6e12996d2fe2dfe30218bd8d92b1319cfaf6323b8951e5044e9c9190d8` |
| `owner-permissions-xmc001.md` | `9d0efae7bec3a3c1411e4cc818be9d38a86841ce843760f6d4855a0f05151680` |
