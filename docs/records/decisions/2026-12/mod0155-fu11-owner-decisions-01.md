---
status: kayıt — OD-1…OD-12 CT önerileriyle karara bağlandı (2026-12-15); K-FC-4 ("UTC bugün" Faz G'de değişir) öne alındı (2026-12-15); OD-2 için Platform sahibinin XMC-001 izni verildi (2026-12-15), integration-agent görevi OD-2b ile kalktı (2026-12-16); OD-6b ve OD-9 değişikliği 2026-12-16, OD-7b 2026-12-25, OD-13 2026-12-26, `ready-for-dev` 2026-12-28 (aşağıdaki bölümler); bu belge yeni karar vermez, alınmış kararları kayda geçirir
decided: 2026-12-15
module: MOD-0155
work_package: MOD-0155-FU11 (CRM Business Clock (Tenant and Country Time Zone)) — taslak paket `execution/domains/commercial-suite/module-packs/MOD-0155-FU11-crm-business-clock.md`
decision_ids: OD-1…OD-12 (KARAR 2026-12-15, CT önerisi aynen); K-FC-4 öne alındı (2026-12-15); OD-2b, OD-6b, OD-9 değişikliği (2026-12-16); OD-7b (2026-12-25); OD-13 (2026-12-26)
parent_record: `docs/records/decisions/2026-12/crm-mobile-faz-c-owner-decisions-01.md` (K-FC-4, satır 35)
---

# MOD-0155-FU11 — CRM iş saati (kiracı ve ülke saat dilimi): sahip kararları (2026-12-15)

> **Karar sahibi:** commercial-suite sahibi (Beste). Kararlar CT oturumunda sohbetle verildi (kule sohbeti
> 780dee5f · CT · CRM); CT yazıya geçirdi.
> **Sınır:** Bu kayıt push, PR, birleştirme, kod ya da dağıtım izni değildir. Paket 2026-12-28'den beri `ready-for-dev`, `runtime_code_allowed: false`.
> Paket ayrı bağımsız inceleme (CT-APR-02), ayrı onay satırı (CT-APR-01) ve sahibin ayrı kod iznini ister.

## Kaynak — canlı bulgu (2026-12-15)

- AZ saha açılışı (kiracı GMG, Bakü UTC+4): CRM "bugün"ü her yerde UTC'den hesaplıyor; yerel 00:00–04:00 arasında sunucu
  bir önceki günde sanıyor — plan haftası durumu, ziyaret çalışma durumu (bugün / kaçırıldı / planlandı), rapor süresi,
  geçmiş gün denetimleri, yeniden planlama seçenekleri, QR denetimi, kanıt politikası ve hedefin "bu hafta" hesabı bir gün
  geride kalıyor (sahip teyidi, CT üzerinden iletildi).
- Taslak paket: `execution/domains/commercial-suite/module-packs/MOD-0155-FU11-crm-business-clock.md` (dal
  `docs/crm/mod0155-fu11-pack-01`, 4cf50759c); kod atıfları `origin/main` 2ddfd66aa'dan ölçüldü.
- Kimlik geçidi: `verify_module_id.py . --check-id MOD-0155-FU11 --name "CRM Business Clock" --parent MOD-0155` → çıkış 0
  (paket §0).

## Soru ve cevap (2026-12-15, kule sohbeti 780dee5f · CT · CRM)

CT, OD-1…OD-12'yi her birinde önerisiyle birlikte bir tablo hâlinde gösterdi ve sordu:

> «MOD-0155-FU11'deki 12 kararı (OD-1…OD-12) tablodaki önerilerle kabul ediyor musunuz, yoksa değiştirmek istediğiniz var
> mı?»

Sahibin (Beste) cevabı:

> «kararlar önerilerin gibi»

Bu yüzden OD-1…OD-12'nin her biri CT'nin tablodaki önerisiyle aynen karara bağlanmıştır; pakette "CT varsayılanı" diye
yazılı kurallar artık sahip kararıdır.

## Kararlar (2026-12-15, sahip; CT önerisi aynen)

| Kimlik | Konu | Seçilen | Sonuç | Pakette |
|---|---|---|---|---|
| OD-1 | Saat dilimi çözüm sırası | **A** — temsilcinin tüzel kişilik ülkesi (koltuk → tüzel kişilik → MDM ülkesi) → kiracı saat dilimi → UTC | Bölge düğümü halkası (B) yok; koltuğu ya da ülkesi bulunmayan temsilci kiracı saat dilimine, o da yoksa UTC'ye düşer | §3.2, AC-1, AC-2 |
| OD-2 | Kiracı saat diliminin okuma sözleşmesi | **A** — Platform'a tek salt-okur uç (token'daki kiracının saat dilimi; yol parametresinde kiracı kimliği yok) | Platform kodu ve Gateway rotası gerekir: Platform sahibinin XMC-001 izni + integration-agent rota görevi (aşağıda açık); paket riski HIGH | §3.2, §5, §7, §14, §15 — **geçersiz kısım, bkz. 2026-12-16 bölümü** |
| OD-3 | Token'sız arka plan (gecikme e-postası) taraması | **A** — tarama yalnız token istemeyen halkaları kullanır; OD-1 A ile bu UTC'dir | Bakü temsilcisinin gecikme e-postası en çok ofset kadar (4 saat) geç gider, asla erken değil; şema değişmez | §3.2, §4.3, AC-20 |
| OD-4 | Başkasının takvimine bakan yönetici | **A** — ziyaret başına kurallar ziyaretin kaynağının (temsilcinin) bölgesiyle, liste penceresi çağıranın bölgesiyle | Yöneticide koltuk okuma anahtarı yoksa zincir düşer (kiracı / UTC); 5xx yok | §3.2, AC-19 |
| OD-5 | Platform / MDM sorulamazsa | **A** — zincir bir sonraki halkaya düşer; okuma da yazma da bu yüzden hata vermez | Ekranda hata yok; geri düşüş `crm.business_clock.fallback` uyarısıyla günlüğe yazılır | §3.2, §8, AC-3 |
| OD-6 | Rapor teslim kilidi, yaz saati, dağıtım | **A** — yerel duvar saati (kilit her zaman yerel 00:00) | AZ'de kilit bugünkünden 4 saat erken düşer, dağıtım anında açık pencereler kısalır (kabul); dağıtım Bakü 04:00 sonrası — **dağıtım saati için bkz. OD-6b (2026-12-16)** | §3.3, AC-6, AC-17 |
| OD-7 | Yanıt alan adları ve kapsamı; ekranda bölge etiketi | **A** — `today` + `timeZone`, üç okuma ucu, etiket yok | Yeniden planlama seçenekleri ve planlı ziyaret ayrıntısı alan taşımaz; yeni kullanıcı metni yok | §3.4, §11.4, AC-22, AC-27 |
| OD-8 | Önbellek ve gecikme | **A** — yalnız istek kapsamlı önbellek; p95 artışı ölçülür | Eşik: çalışma alanı takviminde +300 ms; istekler arası önbellek yok | §3.1, §8 |
| OD-9 | GMG kiracı saat dilimi ayarı | **Platform operatörü, mevcut Platform › Kiracılar düzenleme formuyla**; betikle veri yaması yok | GMG = `Asia/Baku` (Windows ana makinede `Azerbaijan Standard Time`); yürütme maddesi (aşağıda) | §18 — **geçersiz kısım, bkz. 2026-12-16 bölümü** |
| OD-10 | Web "bugün"ü | **A** — çalışma alanı ve planlama ayrıntısı sunucunun `today`'ine geçer | `visit-workspace.js` ile `weeks.js` / `doctor-panel.js` / `details.js` DL-4'te | §11, AC-24, AC-25 |
| OD-11 | Başka modüllerin "bugün"ü (ön sipariş, fiyat, bölge hazırlığı, içerik) | **A** — FU11 onlara dokunmaz | Her biri saati kendi takip işinde tüketir (XMC-001 gerekmez) | §2, §4.2, §20 |
| OD-12 | MOD-0155-FU09 ile sıra | **A** — hangisi ikinci birleşirse saati o kullanır | FU11 önce birleşirse FU09 paketi güncellenir; FU09 önce birleşirse FU11 iki noktayı ekler | §7 |

## K-FC-4'ün öne alınması

- **Önceki karar.** K-FC-4 (2026-12-07): «İptaldeki kuralın aynısı: planlanan gün bugünden (UTC) önceyse onay 409
  `visit_confirm_past_day`. UTC "bugün" konusu Faz G'de değişir»
  (`docs/records/decisions/2026-12/crm-mobile-faz-c-owner-decisions-01.md:35`).
- **Öne alma.** Sahip 2026-12-15'te, AZ saha açılışındaki canlı bulgudan sonra, CT'den bu paketi şimdi hazırlamasını istedi
  («tamam bunu hazırla»). Böylece "UTC bugün" konusunun MOD-0155 kısmı Faz G'den öne alındı ve MOD-0155-FU11 oldu.
- **Kapsam.** Öne alınan yalnız MOD-0155'in "bugün" ve rapor teslim süresi noktalarıdır (paket §4.1). Başka modüllerin
  "bugün"ü (ön sipariş, fiyat, bölge hazırlığı, içerik) Faz G / takip işlerinde kalır (OD-11 A).
- **K-FC-4 kuralına etkisi.** `visit_confirm_past_day` kuralının kendisi değişmez; yalnız "bugün"ü UTC değil temsilcinin
  iş saatidir. Kural MOD-0155-FU09'dadır (main'de kod yok); hangi paketin saati bağlayacağı OD-12 A ile belirlidir.

## Açık yürütme maddeleri (karar değil; sahiplik yazılı)

| Madde | Sahip | Durum |
|---|---|---|
| OD-2 A — Platform'a tek salt-okur kiracı saat dilimi ucu için Platform sahibinin XMC-001 izni (uç kapısı: mevcut bir okuma anahtarı mı, yalnız `[Authorize]` mı — izin cevabıyla kesinleşir) | Platform sahibi; isteği CT iletir | **İzin henüz verilmedi.** İzin gelmeden Platform koduna dokunulmaz (paket §6) — **kapandı / geçersiz (2026-12-16): izin verildi; rota görevi OD-2b ile kalktı; OD-9 değişti — GMG ayarı yapılmaz** |
| OD-2 A — yeni Platform ucu için Ocelot rotası | integration-agent | **Görev henüz açılmadı**; XMC-001 izninden sonra. Paket `ocelot.json`'a dokunmaz (§15) — **kapandı / geçersiz (2026-12-16): izin verildi; rota görevi OD-2b ile kalktı; OD-9 değişti — GMG ayarı yapılmaz** |
| OD-9 — GMG kiracısının saat dilimini Platform › Kiracılar düzenleme formundan `Asia/Baku` (Windows ana makinede `Azerbaijan Standard Time`) olarak ayarlamak | Platform operatörü | Yapılmadı; DL-1 dağıtımından önce. Betikle veri yaması yok — **kapandı / geçersiz (2026-12-16): izin verildi; rota görevi OD-2b ile kalktı; OD-9 değişti — GMG ayarı yapılmaz** |
| E-0 — salt-okur canlı ölçüm (paket §17.3: koltuk / MDM ülkesi doluluğu, rol anahtarları, GMG kiracı saat dilimi değeri, ana makine işletim sistemi) | CT ya da kiracı yöneticisi | **Henüz raporlanmadı**; sonuç sahibe raporlanır |

## Paket

- Taslak paket (2026-12-15): `execution/domains/commercial-suite/module-packs/MOD-0155-FU11-crm-business-clock.md` — OD
  tablosu, ilgili bölümler, §18 ve Handoff bu kayda göre güncellendi.
- Mobil not: `execution/domains/commercial-suite/work-packs/mobile/2026-12-15-business-clock/MOBILE-NOTE-MOD-0155-FU11-business-clock.md`
  (mobil ekibe henüz iletilmedi; iletim sahibin kararı).

## OD-2 — Platform sahibinin XMC-001 izni verildi (2026-12-15)

CT'nin sorusu (kule sohbeti 780dee5f · CT · CRM): «MOD-0155-FU11'deki Platform izni (XMC-001) için izni siz mi
veriyorsunuz, yoksa Ali Bey'e mi soralım?» Beste'nin cevabı: «Platform izni (XMC-001) ben veriyorum».

Kapsam: paketin OD-2 A kararındaki tek salt-okur Platform ucu (token'daki kiracının saat dilimi) ve bunun için
integration-agent'ın açacağı Gateway rotası. Platform'da bunun dışında bir değişiklik yapılmaz. Kod, paket onaylanıp
`ready-for-dev` olduktan sonra yazılır. Uç kapısı (mevcut bir okuma anahtarı mı, yalnız `[Authorize]` mı) inceleme
sırasında paket metninde kesinleşir.

## OD-2b ve OD-9 değişikliği (2026-12-16)

CT'nin soruları (kule sohbeti 780dee5f · CT · CRM): «Platform'a gelecek tek salt-okunur uç nereye konulsun? Yeni yol
(`api/platform/tenant-context/time-zone`, iki ara katman listesine birer satır ve Ocelot rotası) mı, mevcut tenant-security
grubu (Gateway değişmez) mu?» ve «OD-9 (GMG kiracısının saat dilimini Asia/Baku yapmak) şimdi mi yapılsın? Bu ayar
Platform'da bütün GMG kullanıcılarının görev, zaman çizelgesi ve iş takvimi saatlerini de belirliyor.»

Beste'nin (Platform sahibi) cevapları:

1. **OD-2b:** «tenant-security altına». Uç `GET api/platform/tenant-security/time-zone`; kapı yalnız sınıfın
   `[Authorize]`'ı, yeni izin anahtarı yok. Gateway ve `ocelot.json` değişmez; integration-agent görevi kalkar. OD-2'deki
   XMC-001 izninin kapsamı (tek salt-okur uç) aynıdır.
2. **OD-9 değişti:** «bu yapılamaz GMG tr de bir kiracı AZ ise onun tüzel kişiliği AZ GMGnin ayarını bozmamalı». GMG
   kiracı saat dilimi değiştirilmez. AZ kullanıcıları saati AZ tüzel kişiliğinden alır (çözüm zincirinin 1. halkası);
   koltuk bağı eksik AZ temsilcisi GMG kiracı saat dilimine düşer. Bu yüzden E-0 (a) (AZ temsilcilerinin birincil
   koltuğu AZ tüzel kişiliğinde mi) dağıtım kapısıdır.

## OD-6b — yerel gece yarısı bütün ülkeler için (2026-12-16; inceleme 300b7b55 F-4)

CT'nin sorusu (kule sohbeti 780dee5f · CT · CRM): «TR temsilcilerinde rapor kilidinin yerel gece yarısına çekilmesini
(bugünkünden 3 saat erken) kabul edip pakete böyle yazayım mı?» Beste'nin cevabı: «sadece tr için değil uz ua by ge tm kz
es polonya hepsi için olması gerek».

Karar: yerel gece yarısı kuralı (OD-1 A, OD-6 A) temsilcisi olan bütün ülkeler için geçerlidir; kilidin ülkenin UTC farkı
kadar erken düşmesi (TR ve BY 3, AZ ve GE 4, UZ, TM ve KZ 5, UA 2/3, ES ve PL 1/2 saat) kabul edildi. Bu ülkelerin hepsi
`CountryTimeZones` tablosunda zaten var; yeni kod gerekmez. Sonuçlar: E-0 (a) her ülke için ölçülür ve her ülke için dağıtım
kapısıdır; dağıtım penceresi Bakü 04:00 sonrası yerine 00:00–19:00 UTC'dir.

> Not (CT, 2026-12-17, paket inceleme tur 3 F-23): 00:00–19:00 UTC, §19 tablo değerleriyle hesaplanmış penceredir. Paketteki
> kural 00:00 – (24 − E-0 (e)'de canlı ana makinede ölçülen en büyük ülke farkı) UTC'dir; ölçüm tablodan farklı çıkarsa
> (ör. KZ +6) pencere kısalır ve sahibe sorulur. Sahibin kararı değişmedi.

## OD-7b — iki form yerel günü kullanır (2026-12-25; inceleme c04b7c2a F-26)

Soru: UTC gününü kullanan iki Web formu "bugün"ü nereden alsın (seçenekler: paket OD tablosu, OD-7b)? Sahip (Beste) öneriyi
(A) kabul etti; karar koordinatör (CT) üzerinden iletildi: «Ziyaret oluşturma ve kanıt istisnası formları yerel günü kullanır.»

## OD-13 — durağın koordinatı (2026-12-26)

Kaynak ihtiyaç (mobil ekip): haftalık plan ve ajanda cevaplarında durağın koordinatı yok; rota için müşteri kayıtlarını tek tek
okuyorlar. CT'nin sorusu: «Durağın koordinatı haftalık plana ve ajandaya eklensin mi?» CT'nin önerisi: «Evet, MOD-0155-FU11'e
eklerim». Beste'nin cevabı (aynı turda sorulan yedi karar için): «yedi karar da önerin gibi».

Karar: durağın koordinatı haftalık plan ve ajanda cevaplarına eklenir; iş MOD-0155-FU11'de yapılır. Paketin adı ve kimliği değişmez.

Pakette nasıl işlendi (CT uygulaması, sahip sözü değil; paket §3.6): `latitude` / `longitude` iki takvim satırının sonuna eklenir
(`visit-workspace/calendar`, `visit-report/calendar`); değer ziyaretin kendi kurumundandır, yoksa ikisi de `null`; görünürlük aynı
satırdaki kurum adının kuralıdır; ayrı küçük dilim DL-5, saat dilimlerini ve E-0 kapısını beklemez.

## `ready-for-dev` kararı (2026-12-28; inceleme 2acc5b42 F-59)

CT'nin sorusu: «Müşteri/hekim önerisi, FU10 ve FU11 paketlerini "geliştirmeye hazır" durumuna geçireyim mi?» Beste'nin cevabı:
«geçir».

Karar: MOD-0155-FU11 paketi `ready-for-dev` olur. Bu karar kod izni değildir. Sıra: bu sürümün incelemesi, onay satırı, E-0 canlı
sayımları, sahibin ayrı kod izni, kod. Kod izni verildiğinde bu kayda ayrı bölüm olarak yazılır; künyedeki `runtime_code_allowed`
alanı izin yerine geçmez.
