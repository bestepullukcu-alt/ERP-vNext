# MOD-0251 sürüm 7 eki

> **TASLAK, onay değil.** Paket sürüm 6 (sha256 `c6cfa1f8…`) bu dosyayla değişmez ve sahibin onayını beklemeyi sürdürür. Hazırlık tarihi: 2026-12-25.
> İkinci hâl: bağımsız incelemenin (`docs/records/reviews/MOD-0251/2026-12-25-PACK-REV7-ADDENDUM-DRAFT.md`) R-1…R-5 bulguları işlendi. Üçüncü hâl: tam metin incelemesinin F-50…F-54 bulguları işlendi (M-7).
> Sürüm 7 bu metinle yazılır, bağımsız incelenir ve ayrıca «onayla» ister; ne zaman yazılacağı "Sıra" bölümündedir. Satır numaraları `c6cfa1f8` sürümünündür.
> Kod ve belgeler okundu, hiçbir şey çalıştırılmadı. Saatler ajan süresidir ve tahmindir. **[öneri]** yazan adlar kesin değildir.

## Kısa cevap

- **Neyi durdurur:** yalnız DL-4, DL-5 ve DL-6'nın dağıtımını. DL-1, DL-2 ve DL-3 sürüm 6 ile yazılabilir.
- **Neden:** (1) sistem gönderim ortasında durursa Ayşe'nin isteği **numarasız** onaya gidebilir. (2) Ayşe'nin işe girişi onaylanırken pozisyonu silinebilir.
- **Yeni ekran, izin, uç, modül ya da silme yoktur.** Bir işletme adımı (`Checking`), iki ilerleme alanı (`ApplyStartedAtUtc`, `ApplyWaitReasonCode`), bir kabul maddesi (AC-82) ve iki dizin eklenir.
- **Ek süre:** 10 Ocak'tan önce 4,5–7,75 saat; sonraya bırakılan M-5 0,25–0,75 saat.

| Madde | Konu | Dayanak | Paket değişir mi |
|---|---|---|---|
| M-1 | Numara motor çağrılmadan önce kaydedilir | DL-4 incelemesi H-1 | Evet |
| M-2 | Şablon satırının doğru dosyası | H-5 | Evet, yalnız olgu |
| H-2, H-3, H-4 | Belirsiz başlatma, 100 aday, yineleme zamanı | DL-4 incelemesi | **Hayır**; aşağıda nedeni |
| M-3, M-4 | Önce niyet, sonra dizin okuma; `changeInProgress`; son adımda yeniden okuma | `o4-people-directory.md`, 4c | Evet |
| M-6 | Kullanım sorgusu kararı işletilen istekleri de sayar | `o4-people-directory.md`, 4c | Evet |
| M-7 | Uzayan beklemenin nedeni ve uyarısı; dört küçük düzeltme | Tam metin incelemesi F-50…F-54 | Evet |
| M-5 | Karar anında 1000'den çok aynı adlı kişi | `o4-people-directory.md`, 4a | **10 Ocak sonrası**; sürüm 7'ye girmez |

## Sıra: paket dosyası ne zaman değişir

Onay satırı paketin tam özetine bağlıdır. Paket dosyası erken değişirse sürüm 6'nın onayı onu karşılamaz ve DL-1, DL-2, DL-3 dağıtılamaz. Bu yüzden:

1. Bu ek **ayrı dosya kalır**. Paket, sürüm 6 (`c6cfa1f8…`), **DL-3 inmeden değişmez**; hazırlık ve inceleme bu dosyada yapılır.
2. DL-1, DL-2 ve DL-3 sürüm 6 ile dağıtılır **ve kabul edilir**.
3. Sürüm 7'nin tam metni **şimdiden ayrı bir dalda** yazılır, incelenir ve o metnin özetiyle «onayla» istenir; bunlar DL-3'ü beklemez. DL-3'ün kabulünü yalnız paket dosyasının **çalışılan dala alınması** bekler. DL-4 ancak bundan sonra dağıtılır.
   M-5 gelene dek bilinen bedel: kişi açıldıktan sonra arama sınırı aşılırsa istek bekler; pozisyon kilitli, kişi etkin ama çalışansız kalır. Uyarı nedeni (sınır aşıldı) süre beklemeden gösterir: kural M-3b'de, ölçümü AC-82'nin altıncı koşusundadır.

## M-1. Numara motor çağrılmadan önce kaydedilir (DL-4)

**Örnek.** İK uzmanı Ayşe'yi gönderir, `GMG-EMP-000042` ayrılır, onay işi açılır, tam o anda servis durur. Arka plan işi onay işini bulur ama numarayı bilemez:
numara servisi kullanıcının oturumunu ister, arka planda kullanıcı yoktur. Bugünkü iki cümle ile AC-31 birlikte sağlanamaz.

**M-1a** — satır 148

Eski:

```text
| `ReservedEmployeeNumber` | metin? | İlk gönderimde ayrılır, kesinleştirmede yazılır; onaya dek kullanıcıya gösterilmez |
```

Yeni:

```text
| `ReservedEmployeeNumber` | metin? | Gönderimde ayrılır ve **motor çağrılmadan önce** yazılır (yalnız o `SubmissionNo` ve `Submitting` iken); yeni gönderim niyeti boşaltır, aynı anahtar aynı numarayı geri verir; boşken `PendingApproval` yazılmaz; onaya dek kullanıcıya gösterilmez |
```

**M-1b** — satır 1028–1030

Eski:

```text
- **Gönderme sırası:** (1) denetimler, sonra tek işlemde `SubmissionNo` + 1, adaylar, `SubmissionAttemptedAtUtc` ve `Submitting`; (2) numara ayırma, kesin retse hemen (3)'e; motoru türetilmiş GUID ile
  başlatma; (3) `FinalizeEmployeeDraftSubmissionCommand`: tek işlemde ya numara, iki motor kimliği ve `PendingApproval`, ya da neden ve `Draft`. Motor kuralla reddederse (409 dışı 4xx) taslağa döner. Yanıt belirsizse arka plan işi
  `start-result` okur:
```

Yeni:

```text
- **Gönderme sırası:** (1) denetimler, sonra tek işlemde `SubmissionNo` + 1, adaylar, `SubmissionAttemptedAtUtc` ve `Submitting`; (2) numara ayırma, kesin retse hemen (3)'e; numara **isteğe yazılır**
  (ilerleme işareti: geçmiş ve denetim satırı bırakmaz), yazılamazsa motor çağrılmaz; sonra motoru türetilmiş GUID ile başlatma; (3) `FinalizeEmployeeDraftSubmissionCommand`: tek işlemde ya iki motor kimliği ve `PendingApproval` (numara doluysa), ya da neden ve `Draft`. Motor kuralla reddederse (409 dışı 4xx) taslağa döner. Yanıt belirsizse arka plan işi
  `start-result` okur:
```

**M-1c** — satır 1031

Eski:

```text
  - *200, iş var:* kesinleştirir.
```

Yeni:

```text
  - *200, iş var:* kesinleştirir. Numara boşsa kesinleştirmez: `Submitting` kalır, sağlık denetimi uyarır, sahibinin yinelemesi numarayı aynı anahtarla alır.
```

**M-1d** — satır 1019

Eski:

```text
| Submit | `Submitting`, `SubmissionNo`, adaylar, `SubmissionAttemptedAtUtc` | Numara; motor başlatma | `FinalizeEmployeeDraftSubmissionCommand` | `start-result`; numara anahtarı istek kimliği olduğu için sonraki gönderim aynı numarayı alır | `submission-requested`, `-finalized` | AC-31, AC-65, AC-71 |
```

Yeni:

```text
| Submit | `Submitting`, `SubmissionNo`, adaylar, `SubmissionAttemptedAtUtc` | Numara (yanıtı motordan önce isteğe yazılır); motor başlatma | `FinalizeEmployeeDraftSubmissionCommand` | `start-result`; numara anahtarı istek kimliği olduğu için sonraki gönderim aynı numarayı alır | `submission-requested`, `-finalized` | AC-31, AC-65, AC-71 |
```

**M-1e** — satır 580

Eski:

```text
- [ ] AC-31 (zorunlu) — [DL-4] Verildi: motor işi açtı, HCM kesinleştiremeden durdu. Yapıldı: önce düğmeyle, ayrı koşuda arka plan işiyle sürdürülür. Beklenen: bu arada taslak düzenlenemez; aynı iş bulunur, ikincisi açılmaz, istek "Onay bekliyor" olur. Motor 409 "tamamlanmadı" derken istek bekler, süre aşımında uyarı çıkar; 404'e dönünce taslak olur. Sonradan açılan iş, sahibi taslağı iptal edince motorda kapanır. Niyetin ve kesinleşmenin birer denetim satırı vardır; yineleme ikinci satır yazmaz, arka plan satırının aktörü sistemdir.
```

Yeni:

```text
- [ ] AC-31 (zorunlu) — [DL-4] Verildi: motor işi açtı, HCM kesinleştiremeden durdu. Yapıldı: önce düğmeyle, ayrı koşuda arka plan işiyle sürdürülür. Beklenen: bu arada taslak düzenlenemez; aynı iş bulunur, ikincisi açılmaz, istek "Onay bekliyor" olur ve ayrılmış numara iki koşuda da **dolu ve aynıdır**. Motor 409 "tamamlanmadı" derken istek bekler, süre aşımında uyarı çıkar; 404'e dönünce taslak olur. Sonradan açılan iş, sahibi taslağı iptal edince motorda kapanır. Niyetin ve kesinleşmenin birer denetim satırı vardır; yineleme ikinci satır yazmaz, arka plan satırının aktörü sistemdir.
```

**M-1f** — satır 652'den sonra eklenir (o satır: `| Yarıda kalma | Niyet kaydını atla | AC-31, AC-53, AC-72…AC-75 |…`)

Yeni:

```text
| Numaranın motordan önce yazılması | Ara yazmayı kaldır | AC-31 (arka plan koşusu) |
```

**Etki.** AC: AC-31 (metin), AC-27, AC-30, AC-71 (yeniden koşulur). Test: motor açtıktan sonra durma, arka plan bitirir, numara dolu ve aynı; numara yazılamazsa motor çağrısı 0.
Sabotaj: ara yazmayı kaldır; ayrıca boş numarayla kesinleştir. Ek saat: 0,5–1.

## M-2. Şablon satırının dosyası (DL-4)

`WorkflowTemplateCatalog.cs` yalnız okuyucudur; satırlar bir JSON dosyasındadır. İK girdisi de kod değil ayardır.

**M-2** — satır 787–788

Eski:

```text
  kapsam dışı bıraktığı iki parça da buradadır ve MOD-0023 sahibinin XMC-001 iznini ister: `WorkflowTemplateCatalog.cs` içinde kısıtlı işe
  giriş şablonu ve güvenilir başlatma listesinde İK girdisi.
```

Yeni:

```text
  kapsam dışı bıraktığı iki parça da buradadır ve MOD-0023 sahibinin XMC-001 iznini ister: `Seed/workflow-templates/product-identity-templates.json`
  içinde kısıtlı işe giriş şablonu ve `TrustedWorkflowStartAuthorization:Entries` ayarında İK girdisi (depoda geliştirme ayarı; canlı değeri ayrı işletim işidir).
```

**Etki.** AC, test ve sabotaj değişmez. Ek saat: 0.

## H-2, H-3, H-4: paket değişikliği gerekmez

| Bulgu | Neden gerekmez | Nerede kapanır | Test ve sabotaj | Etkilenen AC | Ek saat |
|---|---|---|---|---|---|
| H-2 | Satır 135 zaten "sonucu kesinleşmemiş gönderim" der; bu hâli kapsar | `HCM-EMP-DL4-v0.2` | 504 ve açık iş, sonra 403: sonraki gönderim eski işi kapatır, açık iş bir. Bozma: yazmayı kaldır | AC-31 | 0,25–0,5 |
| H-3 | Paket aday sayısı yazmaz; 100 motorun sınırıdır, değişebilir. Pakete sayı yazmak onu iki yere koyar | `HCM-EMP-DL4-v0.2`; ekran kodu `HCM_TOO_MANY_APPROVERS` [öneri] | 101 reddedilir, 100 geçer. Bozma: listeyi 100'de kes | AC-27, AC-28 | 0,5–0,75 |
| H-4 | Satır 134 "yineleme denemesi, çağrıdan önce yazılır" der; eksik olan iş metniydi | `HCM-EMP-DL4-v0.2` | Dördüncü dakikada yineleme, altıncıda hâlâ `Submitting`. Bozma: güncellemeyi kaldır | AC-31, AC-70 | 0,25 |

## M-3. Önce niyet, sonra dizin okuma (DL-5)

**Örnek.** Can bir pozisyonu silerken Mehmet, Ayşe'yi o pozisyona onaylar. İki taraf da önce niyetini yazıp sonra ötekine bakarsa en az biri ötekini görür.
Sürüm 6'da başlangıç adımı **önce denetler, sonra** `ApplyStage` yazar; arada yapılan silme görülmez. Ayrıca dış iş gerekmeyen onayda `ApplyStage` boş kalabilir, o zaman niyet hiç görünmez.

**M-3a** — satır 145

Eski:

```text
| `ApplyStage` | enum? | Onayın işletilme adımı: `PersonRequested`, `AccountRequested`, `Compensating`; iş yoksa boş |
```

Yeni:

```text
| `ApplyStage` | enum? | Onayın işletilme adımı: `Checking` (niyet; denetimden önce yazılır), `PersonRequested`, `AccountRequested`, `Compensating`. Yalnız kararı işletilen istekte doludur; işletme nasıl biterse bitsin **aynı yazmada boşaltılır**. Onunla birlikte `ApplyStartedAtUtc` (niyetin anı) ve `ApplyWaitReasonCode` (beklemenin nedeni, yalnız kod) yazılır ve boşalır |
```

**M-3b** — satır 1058–1059

Eski:

```text
  1. *Başlangıç* (`BeginEmployeeDraftDecisionCommand`, kiracı kilidi altında): yeniden denetim; kişinin süren dış işi varsa önce o bitirilir, bitirilemiyorsa istek bekler. Kural tutmuyorsa hiçbir
     dış yazma yapılmadan taslağa dönülür. Tutuyorsa `ApplyStage` ve kişinin önceki durumu yazılır.
```

Yeni:

```text
  1. *Niyet:* motordaki karar onaysa, durum `PendingApproval` ya da `Withdrawing` ise ve `ApplyStage` boşsa `ApplyStage` = `Checking` yazılır; aynı yazmada önceki gönderimden kalan
     `AppliedPersonPriorState`, `PersonChangedByDecision`, `AccountLinkedByDecision` ve `ReturnReasonCode` boşaltılır (`AppliedPersonId` kalır). İlerleme işaretidir: geçmiş ve denetim satırı bırakmaz.
     Ret kararı niyet yazmaz. Dizin ancak **bundan sonra** okunur. Pozisyon ya da birim yanıtında `changeInProgress` doğruysa bu kural reddi değildir: niyet durur, istek bekler, arka plan işi
     yeniden dener. Alan yanıtta **yoksa** yanıt bozuktur, "değişiklik yok" sayılmaz; istek yine bekler ve sağlık denetimi uyarır. **Uzayan bekleme:** karar işletilirken istek hangi nedenle beklerse beklesin nedeni `ApplyWaitReasonCode` alanına yazılır; bekleme 30 dakikayı [öneri] geçince sağlık denetimi istek kimliği ve neden koduyla uyarır, kişi verisi yazmaz. Arama sınırı (`PERSON_SEARCH_LIMIT_EXCEEDED` [öneri]) ve eksik alan süre beklemeden uyarılır.
     *Başlangıç* (`BeginEmployeeDraftDecisionCommand`, kiracı kilidi altında): yeniden denetim; kişinin süren dış işi varsa önce o bitirilir, bitirilemiyorsa istek bekler. Kural tutmuyorsa hiçbir
     dış yazma yapılmadan taslağa dönülür, aynı yazmada `ApplyStage` boşaltılır. Tutuyorsa kişinin önceki durumu yazılır ve `ApplyStage` ilk dış işin adımı olur. **Dış iş yoksa** (kişi zaten etkin,
     hesap bağı istenmemiş) `Checking` kalır; başlangıcın yapıldığı `AppliedPersonPriorState` doluluğundan anlaşılır. Yinelemede denetim yinelenir, `DeclareNoChange` ile ikinci denetim satırı yazılmaz.
```

**M-3c** — satır 1063

Eski:

```text
- **Çökmeden sonra:** `ApplyStage` doluysa önce o adımın çağrısı **aynı anahtarla** yinelenir ve sonucu yazılır, denetim ondan sonra koşar; böylece istek kendi açtığı kişiyi tanır ve aday saymaz.
```

Yeni:

```text
- **Çökmeden sonra:** `ApplyStage` doluysa önce o adımın çağrısı **aynı anahtarla** yinelenir ve sonucu yazılır, denetim ondan sonra koşar (`Checking`'de çağrı yoktur, doğrudan denetim koşar); böylece istek kendi açtığı kişiyi tanır ve aday saymaz.
```

**M-3d** — satır 630'den sonra eklenir (o satır: `- [ ] AC-81 (zorunlu) — [DL-5] Verildi: AC-68'in kiracısı, saati ve ta…`)

Yeni:

```text
- [ ] AC-82 (zorunlu) — [DL-5] Verildi: onaylanmış istek; ayrı koşularda pozisyon yanıtında `changeInProgress` doğru; niyetten hemen sonra pozisyon silinmiş; kişi açıldıktan sonra, son adımdan önce pozisyon kapanmış; yanıtta `changeInProgress` alanı yok; dış iş gerekmiyor ve HCM başlangıçtan sonra duruyor; benzer kişi araması üst sınırı aşıyor. Yapıldı: karar işletilir. Beklenen: ilkinde istek bekler, taslağa dönmez, işaret kalkınca bir kez işletilir; ikinci ve üçüncüde çalışan oluşmaz, istek nedeniyle taslağa döner, üçüncüde açılan kişi telafiyle pasif olur; dördüncüde istek bekler ve uyarı çıkar; beşincide tek çalışan oluşur, işletmenin başladığını yazan denetim satırı birdir; altıncıda çalışan oluşmaz, istek bekler, uyarı nedeni "arama sınırı aşıldı" gösterir ve kişi verisi taşımaz, sınır yükseltilince istek bir kez işletilir. Biten her koşuda ve ret kararında `ApplyStage` boştur. Dizin okuması her koşuda niyetten sonradır.
```

**M-3e** — satır 657'den sonra eklenir (o satır: `| Takılı istek | Motorda açık görev denetimini atla | AC-70 |…`)

Yeni:

```text
| Niyetten sonra okuma | Dizini `Checking` yazılmadan önce oku; ayrıca `changeInProgress`'i yok say; ayrıca alan yokken "yanlış" say; ayrıca dış işi olmayan onayda ikinci başlangıç satırını yaz; ayrıca son adımda eski yanıtı kullan; ayrıca uyarıdan bekleme nedenini çıkar | AC-82 |
```

**Etki.** AC: AC-82 (yeni); AC-38, AC-40, AC-54, AC-56, AC-73 yeniden koşulur. Test: sahte dizin istek sırasını saklar; okuma niyetten önceyse kırmızı. Sabotaj: M-3e satırı.
Ek saat: 1,75–3.

**Kabul edilen sınır.** Niyetin süresi yoktur: İK bir yanıtı beklerken o pozisyon ve birim değiştirilemez, "süren işe giriş kullanıyor" yazar. Kilitlenme olmaz: Platform kullanımı görünce
kendi işaretini siler, İK devam eder. Uzayan beklemede sağlık denetimi nedeniyle uyarır (M-3b, F-50); yanıt gelince istek biter ve kilit kalkar (AC-45'in kilit koşuları).

**Ö-4a paketine koşul.** `changeInProgress` alanı pozisyon ve birim yanıtında **ilk günden** bulunur; Ö-4c yazılana dek değeri `false`'tur. Yoksa her onay bekler. Pakette Ö-4a satırına yazılır (M-7a).

## M-4. Son adımda dizin yeniden okunur, işletme adımı boşaltılır (DL-5)

**Örnek.** Ayşe işe girdi ama adım dolu kaldı. Sonra istihdamı iptal edilse bile kullanım sorgusu isteği saymayı sürdürür ve pozisyon **süresiz** kilitli kalır.

**M-4a** — satır 1062

Eski:

```text
  4. *Kesinleştirme* (`ApplyEmployeeDraftDecisionCommand`): kural denetimi yinelenir, tek Mongo işleminde çalışan, istihdam, istek durumu, geçmiş ve giden kutu.
```

Yeni:

```text
  4. *Kesinleştirme* (`ApplyEmployeeDraftDecisionCommand`): dizin **yeniden okunur** (eski yanıt kullanılmaz; `changeInProgress` doğruysa beklenir), kural denetimi yinelenir, sonra `ApplyStage`'i de boşaltan tek Mongo işleminde çalışan, istihdam, istek durumu, geçmiş ve giden kutu.
```

**M-4b** — satır 1067

Eski:

```text
  pasifleştirilir. Telafi bitmeden istek taslağa dönmez, böylece aynı kişiye ikinci istek araya giremez. Dönüşte `AppliedPersonId` kalır: sonraki onay aynı kişiyi etkinleştirir. Ad değişmişse
```

Yeni:

```text
  pasifleştirilir. Telafi bitmeden istek taslağa dönmez; dönen yazma `ApplyStage`'i de boşaltır. Böylece aynı kişiye ikinci istek araya giremez. Dönüşte `AppliedPersonId` kalır: sonraki onay aynı kişiyi etkinleştirir. Ad değişmişse
```

**Etki.** AC: AC-82'nin üçüncü koşusu, AC-55; kilidin kalktığı AC-45'te ölçülür (M-6b). Test: kişi açıldıktan sonra pozisyon kapanır, istihdam oluşmaz; üç sonun (işletildi, kural reddi, telafi)
her birinden sonra ham belgede `ApplyStage` boştur. Sabotaj: son adımda eski yanıtı kullan (M-3e); boşaltmayı üç yerde ayrı ayrı kaldır (M-6e). Ek saat: 0,5–0,75.

## M-6. Kullanım sorgusu kararı işletilen istekleri de sayar (DL-6)

**Örnek.** Mehmet onayladı, Ayşe'nin istihdamı birkaç saniye sonra yazılacak. Can o arada pozisyonu silerse sorgu "kimse yok" der. Önce istekler, sonra istihdamlar okunur:
ters sırada, tam o anda istihdama dönüşen istek ikisinde de görünmez.

**M-6a** — satır 544

Eski:

```text
| `GET /api/internal/hcm/directory-usage` (kök dışı) | Pozisyon ve birim için X17 sorusu; servis kimliği ister | Yeni; Gateway'e eklenmez |
```

Yeni:

```text
| `GET /api/internal/hcm/directory-usage` (kök dışı) | Pozisyon ve birim için X17 sorusu; açık istihdamlar **ve kararı işletilen istekler** (`ApplyStage` dolu); önce istekler, sonra istihdamlar, ikisi de birincil sunucudan okunur; aynı istek iki kez sayılmaz; en erken başlangıca sayılan isteğin `PlannedStartDate` değeri de girer; servis kimliği ister | Yeni; Gateway'e eklenmez |
```

**M-6b** — satır 594

Eski:

```text
- [ ] AC-45 (zorunlu) — [DL-6] Verildi: açık istihdamı olan pozisyon ve birim. Yapıldı: kullanım ucu servis kimliğiyle, sonra kullanıcı JWT'siyle çağrılır. Beklenen: ilkinde açık istihdam sayısı ve en erken başlangıç döner, ad dönmez; ikincisi reddedilir.
```

Yeni:

```text
- [ ] AC-45 (zorunlu) — [DL-6] Verildi: açık istihdamı olan pozisyon ve birim. Yapıldı: kullanım ucu servis kimliğiyle, sonra kullanıcı JWT'siyle çağrılır. Beklenen: ilkinde açık istihdam sayısı ve en erken başlangıç döner, ad dönmez; ikincisi reddedilir. Ayrı koşularda: `ApplyStage` dolu istek sayılır, işletilmeyen `PendingApproval` istek sayılmaz; iki okuma arasında istihdama dönüşen istek yine bir kez sayılır. Kilit koşuları: onay işletilince yalnız istihdam sayılır, istihdam iptal edilince sayı sıfırdır; başlangıçta kural reddinden ve telafiden sonra sayı sıfırdır; dizin uzun süre yanıtsızken istek sayılır ve sağlık uyarısı çıkar, yanıt gelip iş bitince istek artık sayılmaz.
```

**M-6c** — satır 282

Eski:

```text
**Dizin koruması (X17, Ö-4c).** Açık istihdamı olan pozisyonda arşiv, silme, durumu "açık" dışına alma, bitiş yazma, başlangıcı istihdamdan
```

Yeni:

```text
**Dizin koruması (X17, Ö-4c).** "Açık istihdam" burada kararı işletilen isteği de kapsar. Açık istihdamı olan pozisyonda arşiv, silme, durumu "açık" dışına alma, bitiş yazma, başlangıcı istihdamdan
```

**M-6d** — satır 171

Eski:

```text
(`OrganizationUnitId`), (`RequestStatus`, `OwnerUserId`), (`DateOfBirth`), (`WorkEmail`).
```

Yeni:

```text
(`OrganizationUnitId`), (`RequestStatus`, `OwnerUserId`), (`DateOfBirth`), (`WorkEmail`);
kararı işletilen istek için kısmi (`PositionId`) ve (`OrganizationUnitId`), `ApplyStage` değeri doluyken (DL-6 kurar).
```

**M-6e** — satır 658'den sonra eklenir (o satır: `| Özet alanları | Yanıta DateOfBirth ekle | AC-58 |…`)

Yeni:

```text
| Kullanım sorgusu ve kilit | Önce istihdamı, sonra isteği oku; ayrıca istekleri hiç sayma; ayrıca `ApplyStage` boşaltmasını kesinleştirmede, kural reddinde ve telafide ayrı ayrı kaldır | AC-45 |
```

**Etki.** AC: AC-45 (metin). Test: okuma iki sorgunun arasında durdurulur, o anda karar kesinleşir, sayı bir kalır; süresiz kilit için üç son ayrı ayrı ölçülür. Sabotaj: M-6e satırı. Ek saat: 0,5–1.
Ö-4c'nin kendi işareti ve testleri rehberin paketindedir, buraya yazılmaz.

## M-7. Tam metin incelemesi: F-50…F-54

Dayanak: `docs/records/reviews/MOD-0251/2026-12-25-MOD-0251-REV7-FULL-DRAFT.md`. F-50…F-53'ün metinleri incelemeden birebir alındı. Bir kısmı yukarıdaki maddelerin "Yeni" metnine girdi:

| Bulgu | Ne kapanır | Nerede |
|---|---|---|
| F-50 | Uzayan beklemenin kuralı, nedeni ve ölçümü | M-3a, M-3b, M-3d (altıncı koşu), M-3e |
| F-51 | Ö-4a yanıtında `changeInProgress` ilk günden bulunur | M-7a |
| F-52 | En erken başlangıca sayılan istek de girer | M-6a |
| F-53 | Apply satırında önce `Checking`; AC-82 | M-7b |
| F-54 | Sürüm 6 ve sürüm 7 incelemeleri ayrı satırda | M-7c |

**Örnek.** Ayşe'nin onayı işletilirken rehber yanıt vermezse istek bekler. 30 dakika [öneri] sonra uyarı hangi isteğin **neden** beklediğini söyler, Ayşe'nin adını yazmaz.

**M-7a** — satır 227

Eski:

```text
| Ö-4a | MOD-0288, sistem okuması | Uçlar yalnız kullanıcı izniyle okur. Kişi araması `platform.person.search` ister; bu anahtar tohumda ve bildirimlerde yoktur, kendiliğinden platform kapsamıyla açılır ve kiracı rolüne **verilemez** | **Kişi arama** (ad; pasifler isteğe bağlı), pozisyon, birim ve elle atamayı servis kimliğiyle okuma; yalnız dizin kitlesi ve `Diten.HCM` adı | DL-3 (kişi arama), DL-5 | 3–4 saat |
```

Yeni:

```text
| Ö-4a | MOD-0288, sistem okuması | Uçlar yalnız kullanıcı izniyle okur. Kişi araması `platform.person.search` ister; bu anahtar tohumda ve bildirimlerde yoktur, kendiliğinden platform kapsamıyla açılır ve kiracı rolüne **verilemez** | **Kişi arama** (ad; pasifler isteğe bağlı), pozisyon, birim ve elle atamayı servis kimliğiyle okuma; pozisyon ve birim yanıtında `changeInProgress` ilk günden bulunur (Ö-4c gelene dek `false`); yalnız dizin kitlesi ve `Diten.HCM` adı | DL-3 (kişi arama), DL-5 | 3–4 saat |
```

**M-7b** — satır 1024

Eski:

```text
| Apply (onay) | `BeginEmployeeDraftDecisionCommand`: `ApplyStage`, `AppliedPersonPriorState` | Kişi aç ya da etkinleştir; (DL-8) bağla; telafide çöz ve pasifleştir | `ApplyEmployeeDraftDecisionCommand` | "Onayın işletilme sırası", aşağıda | `decision-apply-started`, `decision-applied` | AC-40, AC-55, AC-73, AC-75 |
```

Yeni:

```text
| Apply (onay) | `ApplyStage` = `Checking` (ilerleme işareti, ortak uygulama servisi yazar); sonra `BeginEmployeeDraftDecisionCommand`: `ApplyStage`, `AppliedPersonPriorState` | Kişi aç ya da etkinleştir; (DL-8) bağla; telafide çöz ve pasifleştir | `ApplyEmployeeDraftDecisionCommand` | "Onayın işletilme sırası", aşağıda | `decision-apply-started`, `decision-applied` | AC-40, AC-55, AC-73, AC-75, AC-82 |
```

**M-7c** — satır 1007

Eski:

```text
- [ ] Ara inceleme 01 bulguları kapandı (`docs/records/audits/2026-12/mod-0251-rev6-prereview-01/`); resmî bağımsız inceleme (`docs/records/reviews/MOD-0251/2026-12-24-dd8bca8e.md`, UYGUN DEĞİL) F-28…F-36 düzeltmeleriyle yinelendi; F-38…F-46 son incelemede kapandı (`2026-12-24-568b0947.md`, UYGUN); onun F-47 ve F-48'i ile dağıtım öncesi düzeltmeler bu sürümdedir ve yeniden bakılacak; status `approved` ya da `ready-for-dev`
```

Yeni:

```text
- [ ] Ara inceleme 01 bulguları kapandı (`docs/records/audits/2026-12/mod-0251-rev6-prereview-01/`); resmî bağımsız inceleme (`docs/records/reviews/MOD-0251/2026-12-24-dd8bca8e.md`, UYGUN DEĞİL) F-28…F-36 düzeltmeleriyle yinelendi; F-38…F-46 son incelemede kapandı (`2026-12-24-568b0947.md`, UYGUN); onun F-47 ve F-48'i ile dağıtım öncesi düzeltmeler sürüm 6'nın son kaydında kapandı (`2026-12-24-c6cfa1f8.md`, UYGUN); o kaydın F-49'u DL-1 birleştirme isteğinden önce kapanır; status `approved` ya da `ready-for-dev`
- [ ] Sürüm 7'nin bağımsız incelemesi (`2026-12-25-MOD-0251-REV7-FULL-DRAFT.md`, KOŞULLU, F-50…F-54) düzeltilmiş metinle yinelendi; «onayla» o metnin özetiyle alındı
```

**Etki.** AC: AC-82 (altıncı koşu); yeni madde numarası yoktur. Test: arama sınırı ve eksik alan hemen, öteki nedenler süre dolunca uyarır; uyarıda kişi verisi yoktur; Platform, sayılan isteğin başlangıcını alır.
Sabotaj: uyarıdan nedeni çıkar (M-3e). Ek saat: DL-5'e 0,25–0,5; M-7a, M-7b ve M-7c 0.

## Dilim tablosu ve tahminler

**T-1** — satır 709

Eski:

```text
| DL-5 | AC-33…AC-40, AC-54…AC-56, AC-66, AC-72, AC-73, AC-80, AC-81 |
```

Yeni:

```text
| DL-5 | AC-33…AC-40, AC-54…AC-56, AC-66, AC-72, AC-73, AC-80…AC-82 |
```

**T-2** — satır 792

Eski:

```text
- **Ajan:** `backend-architect`; ortam ayarı adları için `integration-agent`; inceleme `security-agent`. **Tahmin:** 7–10 saat (yaklaşık 38 dosya;
```

Yeni:

```text
- **Ajan:** `backend-architect`; ortam ayarı adları için `integration-agent`; inceleme `security-agent`. **Tahmin:** 8,5–12,5 saat (yaklaşık 38 dosya;
```

**T-3** — satır 801

Eski:

```text
- **Ajan:** `backend-architect`, `frontend-ui-ux`, `l10n-agent`; inceleme `security-agent`. **Tahmin:** 7–11 saat (yaklaşık 42 dosya;
```

Yeni:

```text
- **Ajan:** `backend-architect`, `frontend-ui-ux`, `l10n-agent`; inceleme `security-agent`. **Tahmin:** 9,5–15,25 saat (yaklaşık 42 dosya;
```

**T-4** — satır 811

Eski:

```text
- **Ajan:** `backend-architect`, `frontend-ui-ux`, `testing-agent`. **Tahmin:** 4–6 saat (yaklaşık 26 dosya).
```

Yeni:

```text
- **Ajan:** `backend-architect`, `frontend-ui-ux`, `testing-agent`. **Tahmin:** 4,5–7 saat (yaklaşık 26 dosya).
```

## 10 Ocak sonrası: M-5. Karar anında 1000'den çok aynı adlı kişi (DL-5)

**Sürüm 7'ye girmez**; sonraki paket sürümünün metnidir. O güne dek sonuç güvenlidir: istek bekler, çalışan oluşmaz, işletim sınırı yükseltince iş sürer. Bedeli: o süre boyunca pozisyon ve birim de değiştirilemez.

**Örnek.** Rehberde 1001 "Ayşe Yılmaz" varsa arama tamamlanamaz. Bu geçici değildir; beklemek isteği sonsuza dek "Onay bekliyor"da tutar. Sürüm 6 her okunamayan yanıtta bekletir.

**M-5a** — satır 308–309

Eski:

```text
6. **Kapalı-başarısız.** Yetki, şirket, birim, pozisyon, kişi araması, saat dilimi, aday ya da karar okunamıyorsa işlem yapılmaz; "geçerli" sayılmaz. Karar anında
   okunamazsa istek `PendingApproval` kalır ve arka plan işi yeniden dener; taslağa döndürülmez.
```

Yeni:

```text
6. **Kapalı-başarısız.** Yetki, şirket, birim, pozisyon, kişi araması, saat dilimi, aday ya da karar okunamıyorsa işlem yapılmaz; "geçerli" sayılmaz. Karar anında
   okunamazsa istek `PendingApproval` kalır ve arka plan işi yeniden dener; taslağa döndürülmez. **Tek ayrım:** kişi araması üst sınıra ulaşıp
   bitmediyse (`PERSON_SEARCH_LIMIT_EXCEEDED` [öneri]) bu kalıcıdır: yeniden denenmez, işletime bildirilir, istek bu nedenle taslağa döner. Dış iş başladıysa (kişi açıldı ya da etkinleşti) bu **kalıcı ret** sayılır ve dönüş telafi yolundandır; hiçbir durumda "benzer yok" sayılmaz.
```

**M-5b** — sürüm 7'nin AC-82 satırından sonra eklenir

Yeni:

```text
- [ ] AC-83 (zorunlu) — [DL-5] Verildi: dizinde aynı adı taşıyan 1000, ayrı koşuda 1001 kişi. Yapıldı: karar işletilir. Beklenen: ilkinde bütün sayfalar okunur ve adaylar değerlendirilir; ikincisinde çalışan oluşmaz, istek nedeniyle taslağa döner, arka plan yinelemez. Kişi açıldıktan sonra, son adımda sınır aşılırsa istek telafiyle döner: kişi pasif olur, `ApplyStage` boşalır, etkin ama çalışanı olmayan kişi kalmaz. Bir sayfa yanıtsızsa istek bekler.
```

**M-5c** — satır 653'den sonra eklenir (o satır: `| Aynı kişi yarışı | Kiracı kilidini kaldır | AC-54 |…`)

Yeni:

```text
| Arama sınırı | Sınıra ulaşmayı "benzer yok" say; ayrıca kalıcı durumu geçici gibi yinele; ayrıca kişi açıldıktan sonra telafisiz taslağa dön | AC-83 |
```

**Etki.** AC: AC-83 (yeni; dilim tablosunda DL-5'e eklenir); AC-82'nin altıncı koşusu "istek bekler"den "nedeniyle taslağa döner"e değişir ya da AC-83'e taşınır, M-3b'deki arama sınırı uyarısı da aynı yazımda uyarlanır; AC-55 ve AC-56 yeniden koşulur. Form tarafı (DL-3) paket değişikliği istemez: `HCM-EMP-DL3-v0.3` içindedir. Test: sahte dizin 1001 kişi verir, ilk ve son adımda ayrı ayrı. Ek saat: 0,25–0,75.

## Saat

Hesap betikle yapıldı (`python3`; alt ve üst sınırlar ayrı toplandı). Sürüm 7'nin yazımı ve incelemesi bu toplamda **yoktur**.

| Madde | Dilim | Ek saat |
|---|---|---|
| M-1 numara motordan önce kaydedilir | DL-4 | 0,5–1 |
| M-2 şablon dosyasının adı | DL-4 | 0 |
| H-2 (paket değişmez) belirsiz başlatmadan sonraki ret | DL-4 | 0,25–0,5 |
| H-3 (paket değişmez) 100 aday | DL-4 | 0,5–0,75 |
| H-4 (paket değişmez) yineleme zamanı | DL-4 | 0,25 |
| M-3 önce niyet, sonra dizin; işaret (R-2, R-5 dahil) | DL-5 | 1,75–3 |
| M-4 son adımda yeniden okuma, adımın boşaltılması (R-1 dahil) | DL-5 | 0,5–0,75 |
| M-6 kullanım yanıtında kararı işletilen istekler | DL-6 | 0,5–1 |
| M-7 uzayan beklemenin nedeni ve uyarısı (F-50) | DL-5 | 0,25–0,5 |
| **10 Ocak öncesi, toplam ek** | | **4,5–7,75** |

| Dilim | Sürüm 6 | Ek | Sürüm 7 |
|---|---|---|---|
| DL-4 | 7–10 | 1,5–2,5 | 8,5–12,5 |
| DL-5 | 7–11 | 2,5–4,25 | 9,5–15,25 |
| DL-6 | 4–6 | 0,5–1 | 4,5–7 |
| **Üçü** | 18–27 | 4,5–7,75 | **22,5–34,75** |

| 10 Ocak sonrası | Dilim | Ek saat |
|---|---|---|
| M-5 karar anında 1000 kişi sınırı (R-3 dahil) | DL-5 | **0,25–0,75** |

İkisi birlikte: 4,75–8,5 saat.

## Bu ekte olmayanlar

- **Ö-3'ün sahibi** (paket MOD-0018 der, taslak servis çiftlerini MOD-0033'e verir) ve **Ö tablosundaki saatler**: davranışı değiştirmez; ön koşul paketleri yazılınca tek seferde düzeltilir.
- **Ortak ata**: paket `ce376a66f` der, Ö-1 taslağı bunun ortak ata olmadığını ölçtü (`93cd3489c`). Aynı düzeltmeye girer.
- **Karar anında yönetici (K13):** o4 taslağının 3. açık sorusu (`reportsToPositionId`) DL-5 iş metni yazılırken yanıtlanır.
- Ekran örneği gerekmez: yeni ekran ve form alanı yoktur (iki ilerleme alanı ekranda görünmez); bir yeni neden metni (100 aday) yedi dilde yazılır; ikincisi M-5 ile gelir.

## Uygulanınca denetlenecek

Yukarıdaki "Eski" metinler paketten betikle alındı; sürüm 7 yazılırken her biri paketin o günkü metninde birebir ve bir kez bulunmalıdır, bulunmazsa durulur. Satırlar kayınca DL-1…DL-4 iş metinlerindeki
satır numaralı alıntılar yeniden üretilir.
