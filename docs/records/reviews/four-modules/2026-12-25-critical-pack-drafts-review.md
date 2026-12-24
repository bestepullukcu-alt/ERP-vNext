# Üç kritik paket taslağının bağımsız incelemesi (25 Aralık 2026)

> İncelenen: `docs/roadmap/plans/four-modules-prereq-drafts/` altındaki üç yeni taslak ile iki dosyanın değişen yerleri (HEAD `a65657973`; özetler en altta).
> İnceleyen taslakları yazmadı. Yalnız kod, belge ve git okundu; derleme, test, servis ve depo betiği **koşulmadı**. Öneridir; onay ya da kod izni değildir.
> **[Ö]** okuyarak ölçüldü, **[Ç]** çıkarım.

## Kısa cevap

| Dosya | Sonuç | Onaydan önce |
|---|---|---|
| `o1-fu06-new-version-draft.md` | **KOŞULLU** | K-1…K-5 |
| `o3-pack-addendum-mod-0033.md` | **KOŞULLU** (hafif) | K-6, K-7 |
| `o3-pack-addendum-mod-0018.md` | **UYGUN** | küçük ekler: K-9, K-10 |
| `o1-transfer-list.md` (fark) | **UYGUN** | — |
| `o3-service-pairs.md` (fark) | **UYGUN**, bir cümle kaldı | K-8 |

- Koşulların hepsi metin düzeltmesidir. Tasarımı değiştiren bulgu yok.
- İki büyük iddia doğru çıktı: dördüncü çift önce girerse FU05'in onayı düşer; devredilmiş işte `start-result` 409 verir.
- FU06 düzeltilmeden onaylanırsa yeni sürüm gerekir: onay dosyanın özetine bağlıdır.

## 1. Çift sırası ve FU05

- **İddia doğru [Ö].** FU05'in AC-2'si `Diten.Platform` ile MDM dışındaki bütün alıcıların reddini ister. Platform → HCM çifti önce girerse bu ölçüt geçemez, metin değişir, onay düşer.
- **İlk üç çift FU05'i bozmaz [Ö].** FU05 listesini koddaki tablodan türetir. Yalnız kendi sabotaj sayısı 26'dan 28'e çıkar.
- **Çalışan DL-4 ve DL-5 zamanında beslenir [Ö].** İkinci ve üçüncü çifti kullanırlar; FU05'i beklemezler.
- **Ö-4c için pay yok (K-6).** Ö-4c 6 Ocak'tadır; önünde FU05'in kodu, incelemesi, birleşmesi ve dördüncü çift vardır. "5 Ocak akşamı" bunların hepsini bir geceye sıkıştırır [Ç]. Takvimde FU05 ayrı bir iş satırı olarak görülmedi.
- **Takvim eski sırayı anlatıyor (K-6).** Takvim "Ö-3'ün dört çifti 30 Aralık'ta biter" diyor (satır 437). Yeni sırada 30 Aralık'ta yalnız üç çift biter; Ö-3'ün tamamını bekleyen Ö-7 de buna bağlıdır.

## 2. Devredilmiş iş ve İK taslağının kilitlenmesi

**Sorun kodda gerçek [Ö, koşulmadı].** Devir, görevin atama kaydını yenisiyle değiştirir (`WorkflowTaskTransitionSupport.cs:515`). `start-result` ise ilk kayıtla eşitlik ister (`GetTrustedWorkflowStartResultHandler.cs:85`). Yanıt kalıcı olarak 409 `WORKFLOW_START_RECOVERY_CONFLICT` olur.

**Etkisi sınırlı [Ö].** Güvenilir iptal ve karar kanıtı atama kaydına bakmaz. Devredilen işin kararı okunur; takılan yalnız "iş açıldı mı" sorusudur.

**Düzeltme güvenli yöndedir;** aşağıdakiler yazılırsa:

| No | Eksik | Eklenecek |
|---|---|---|
| **K-1** | "Devir işleminin yazdığı kayıt" tanımsız | `ResolverSource == "delegate_request"`; aynı iş, görev ve kiracı; tercihen eşleşen devir günlüğü. Yalnız 85. satırdaki eşitlik gevşer, ilk kayıt, günlük, gönderen ve istemci denetimleri kalır |
| **K-1** | Yanıttaki atama kaydı kimliği yazılmamış | **İlk** kaydın kimliği döner. Şablonun kısıtlı olup olmadığı okunamazsa 200 verilmez |
| **K-2** | `start` aynı anahtarla yinelenirse de, iş devredilmiş ya da kapanmışsa 409 döner (`WorkflowInstanceStartCoordinator.cs`, `MatchesTask` ve durum denetimi) | 4.2 madde 1'e: "Yinelemede gelen 409 da 'iş açılmadı' demek değildir; `start-result` sorulur." Çalışan DL-4 istemi 409'u zaten belirsiz sayıyor |
| **K-3** | "Onaylayacak kimse yok" diye kapanan başlatma **hep** 409 `WORKFLOW_START_NOT_COMPLETED` verir. Paket metni yalnız "henüz tamamlanmamış" diyor | Kalıcı hâl 4.2 madde 2'ye yazılır. Yoksa çağıran sonsuza dek bekler |

## 3. Taşıma ve eski/yeni cümleler

- **Taşıma listesi tam [Ö].** 41 dosya: 39 kod ve test, 2 belge. Adların hepsi taslakta var. Değişen 32 dosya `origin/main` `b321fb4b6` ile aynı, 9 yeni dosya orada yok.
- **15 "Eski" cümlenin 15'i de yazılan satırda harfi harfine duruyor [Ö].** Kaynak paketin özeti (`697a2af0…`) ve 228 satırı doğru.
- Yeni dilim tablosu AC-1…AC-46'yı boşluksuz ve tekrarsız kapsar.
- **K-4, çelişki:** 12 numaralı değişiklik "100'den çok aday"ı AC-15'e ekliyor. AC-15 **alan adıyla** 400 ister; kod ise yalnız genel `WORKFLOW_TRUSTED_START_INVALID` kodunu verir. Bölüm 5 de "Kod değişmez" diyor. Öneri: 12'yi çıkarın, AC-43 yeter.
- **K-5:** İzin adında boşluk yasak deniyor. Var olan denetim (`IsExact`) yalnız baştaki ve sondaki boşluğu yakalar. Ayrı denetim yazılsın, AC-42 **içte** boşluğu da ölçsün.
- Küçük: DL-4 ve DL-5'in kapsamı dosya adı yerine "…işleyicileri" diyor; adlar yazılsın.

## 4. Güvenlik

| Konu | Sonuç |
|---|---|
| En az yetki | Çiftler kapalı listededir; her istemci tek alıcıya gider. MOD-0018 ucu yalnız kimlik döndürür; yeni izin ve yazma yok **[Ö]** |
| Kiracı | MOD-0018 ucunda altı hâlin 404 gövdesi aynıdır. Ortak iç anahtar ve çağıranın yazdığı kiracı, bilinen sınır olarak açıkça yazılı **[Ö]** |
| Bütün kiracıları okuma | `RolePermissionRepository.cs:28` ve `:37` gerçekten her kiracının satırını yüklüyor; yeni uçta kullanılmaması doğru **[Ö]** |
| Oturumla eşitlik | Yeni kural oturum açmadaki izin hesabıyla aynı yolu izliyor **[Ö]** |
| Anahtar değişimi | FU02 Bölüm E'ye bağlı; anında iptal yok, taslak bunu söylüyor **[Ö]** |
| **K-7**, geri alma | Bildirgeyi ayardan çıkarmak kayıtlı kimliği ve kiracı hakkını **kapatmaz**: `ServiceClientRegistryReconciler.cs` yalnız bildirilenleri gezer **[Ö]**. Kod geri alınana dek eski sır belirteç alabilir **[Ç]**. Metne bu ara dönem ve hakkın açıkça kapatılması yazılsın |
| **K-9**, PPM izinleri | Kiracının modül hakkı okunamazsa PPM izinleri sessizce düşer; "bilinmiyor", "kimse yok" gibi görünür. İK izinleri etkilenmez. Bilinen sınır olarak yazılsın |

**K-8:** `o3-service-pairs.md:35` hâlâ "önce hangisi hazırsa o girer" diyor. Yeni "dördüncü çift FU05'ten sonra" kuralıyla çelişir; silinsin.

## 5. Kabul ölçütleri ve sabotaj

- Sabotajı olmayan iki ölçüt var: MOD-0018 AC-13 (**K-10**) ve FU06 AC-37. İkisine de birer tane yazılsın.
- AC-44'e üç ölçüm eklenmeli: yanıt ilk atama kaydının kimliğini taşır; yanlış `ResolverSource` 409 alır; devirden sonra yinelenen `start` 409 verir ama `start-result` 200 döner.
- MOD-0033'te DL-1 ve DL-2 tek commit olursa AC-2 ve AC-3 dilim başına ölçülemez; metin bunu söylesin.
- AC-36, DL-7'de kısıtlı başlatma ister; DL-1…DL-3 tabanında çalışıp çalışmadığı doğrulanmadı.

## 6. Saatler

Taslaklardaki toplamlar doğru. Sağdaki sütun inceleyenin tahminidir, ölçüm değildir [Ç]; inceleme beklemesi içinde değildir.

| İş | Taslak | Tahminim | Neden |
|---|---|---|---|
| MOD-0033 | 2,5–4 | 3–5 | FU05 tek başına 3–6 saat yazıyor |
| MOD-0018 | 3,5–5 | 4–6 | Gerçek veritabanı, oturumla eşitlik, tek tek sabotaj |
| Ö-1 | 12,5–20 | Kabul edilebilir | Üst yarıya yakın beklenmeli |

## Sahibe sorulacaklar

1. FU05'in kodu en geç **4 Ocak** akşamı girsin mi? Öneri: evet. Yetişmezse taslağın 2.3'ündeki yeni FU05 metni yedek olarak hazır tutulur.
2. Devredilmiş iş düzeltmesi FU06'nın bu sürümüne girsin mi? Öneri: evet, K-1…K-3 yazılınca. Hayır denirse İK şablonunda devir kapatılmalıdır.

## Ölçülmeyenler

Derleme, testler, sabotajlar, canlı servis ve `verify_module_id.py`. Gateway'de `/internal` rotası bulunmadığı kısmen denetlendi; `ocelot.json` tam okunmadı.

## İncelenen dosyaların özetleri (sha256)

| Dosya | Özet |
|---|---|
| `o3-pack-addendum-mod-0033.md` | `835f604b0b8ed55f0a4abc7b6c93af353df43654096c33bab5fc211f7f07d435` |
| `o3-pack-addendum-mod-0018.md` | `59ccb8cc93f09568ce6ad84a5ecb1c5e1e369af9dbd5cca5744772270a283653` |
| `o1-fu06-new-version-draft.md` | `5932f9acb7d47d0363b12e216a8e791ebbb3b143e73d70a0430454876edf3f9a` |
| `o3-service-pairs.md` | `437412592cd85504da5f51920dee87536aca3350da6cb6258d6f6a1c6537f725` |
| `o1-transfer-list.md` | `9b894f2e9324174ed7f79dc7b4aa67daa6ec842d0a7aeddc8b638c7bd151d41c` |
