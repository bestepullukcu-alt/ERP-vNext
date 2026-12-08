# CT sahip kararları — 2026-11-30 (3) (Beste)

- **Tarih:** 2026-11-30. **Karar veren:** Beste, sohbette: "hepsi önerin gibi". Bu kayıt kod izni değildir.

## 1. Sayım rol adları (MOD-0181; Ali'nin MOD-0018-FU32 DL-3 sorusu)

**Sayan**, **Sayım Sorumlusu**, **Fark Onaylayıcı** (üçüncüde "Fark" kalır; başka modüllerdeki onaylayıcı rolleriyle karışmasın). Ali'ye iletilir.

## 2. Demand v2 — inceleme r3 bulgularından doğan dört karar

| # | Konu | Karar |
|---|---|---|
| D-1 | MOD-0189: özet / satır sayısı uyuşmazlığı, bilinmeyen `definitionId`, çözülemeyen `warehouseId` | Üçü de **422**, her biri kendi koduyla (kod adları paket revizyonunda; doğrulama hatası ailesi). |
| D-2 | MOD-0189: `Completed` run'a kullanıcı iptali | **Hayır** — iptal edilemez, 409 (`RUN_STATE_CONFLICT`); yanlışsa yeni run. |
| D-3 | MOD-0190: imzalı planın kaynağı `Invalidated` olursa | **(a)** plan "kaynağı geçersiz" işaretlenir ve kullanılamaz; yeniden imza **yeni plan sürümü** açılarak yapılır; eski imzalar kayıtta kalır. |
| D-4 | MOD-0190: talep planını kim okur | `demand.plans.consume` **planlayıcıya ve imzalayan rollere** (Finance, Operations, Executive) verilir; yalnız izleyenler özet göremez, plan durumunu görür. |

İncelemenin diğer bulguları (dilim sırası döngüsü, MRP okuma ucu, CANONICAL-1 öneki, 3.1.0 yönlendirmesi vb.) CT tarafından r4'te kapatılır.

## 3. MVP-2 Satın alma — beş karar (kaynak: `mvp2-acceptance-gap-plan-2026-11-30.md`, `WP-0140-DL6-…`)

| # | Konu | Karar |
|---|---|---|
| P-1 | Bloke / beklemede tedarikçiyle işlem | **422 + ayrı hata kodu** ("tedarikçi işleme kapalı" anlamında); MOD-0140 Rev 9.4 + Ali onayı. |
| P-2 | `Inactive` tedarikçi | **Reddedilir** (aynı kural). |
| P-3 | MOD-0141 talep onayı ve güncelleme | **Yazılır** (paket revizyonu / iş paketi). |
| P-4 | MOD-0144 / MOD-0145 eksik durum geçişleri | **Şimdi** yazılır, ortak düzeltmelerden hemen sonra. |
| P-5 | MVP-2 işlerinin dalı | origin/main'den **kısa dal + ayrı PR** (MOD-0360-FU01 DL-2.0 deseni); push / PR her iş için bu kararla izinlidir, merge Ali / Beste onayıyla. |

MVP-2 sırası: (1) MOD-0142-FU01 DL-1; (2) MOD-0140 DL-6; (3) ortak düzeltmeler (yetki kapıları UAS-001, hata çevirileri, liste standardı, gerçek testler); (4) MOD-0141 talep onayı + güncelleme; (5) MOD-0144 / 0145 eksik durumlar. Ürün seçiciler A-1'den sonra.

## 4. Rapor zamanı

**(b)** — hemen yapılabilen düzeltmeler bitince gönderilir; yalnız doğrulanmış olanlar "tamam" yazılır. Satın alma raporda "geliştirme sürüyor" olarak yer alır.
