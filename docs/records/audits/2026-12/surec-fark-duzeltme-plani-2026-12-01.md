# Süreç fark analizinden doğan düzeltme planı — 2026-12-01

- **Kaynak:** süreç testi oturumunun karar listesi (BLK-04 / BLK-07, 245 satır, sürüm 2, 2026-12-01; Beste'nin yerel klasörü, depoda değil) ve `ct-ye-gidecekler.md`. Satırlar yalnız K numarasıyla anılır; kaynak belge depoya alınmaz.
- **Seçim:** önerisi "mevcut modüle ekle", "yeni sayfa", "hata kaydı" ya da "bizimkini belgeye uydur" olan ve kabul edilen satırlar (47). Sahip kararının geçerli kaldığı K-015 geliştirme gerektirmez.
- **Durum:** plan; kod, commit ya da dağıtım izni değildir. Her madde kendi paketinin revizyonu, bağımsız incelemesi ve onay satırıyla başlar. Başka sahibin modülü XMC-001 ile sorulur.

## A. Zaten işte (yeni iş açılmaz)

| K | Konu | Taşıyıcı |
|---|---|---|
| K-090, K-158, K-159, K-225 | Mal kabul onaysız siparişe yazıyor, satır doğrulanmıyor, sipariş durumu güncellenmiyor | MOD-0142 Revizyon 5 (yazılıyor) |
| K-160 | Sipariş kapatma ve iptal | MOD-0141 sonraki revizyon |
| K-117, K-140 | Tedarikçi belge ekleme sessiz hata; yetki kapıları ve ham hata kodları | WP-PROC-COMMON-01 |
| K-128, K-141, K-145, K-152 | Uygunluk kontrolü, sabit USD, sahte WF- kimliği, talep onayı | MOD-0140 Rev 9.5, MOD-0141…0145 Revizyon 3/4 |
| K-157 | Mal kabul gerçek stoğa yazmıyor | MOD-0142-FU01 DL-1 (PR #467) |
| K-217, K-218, K-219 | S&OP rol imzası, görev ayrılığı, plan durumu | MOD-0190 r7 (WP-0190-SIGNOFF-SOD-01) |
| K-182, K-192 | Talep planlama yetki kaynağı ve yayın kapalı | MOD-0188 AC-D07 ortam açma kapısı |

## B. Yeni maddeler — düzeltme planına eklenen

### MVP-2 Satın alma (mevcut paket revizyonlarına eklenir)

| # | K | Ne yapılacak | Taşıyıcı | Etki | Öncelik |
|---|---|---|---|---|---|
| D-01 | K-156 | Siparişi oluşturan onaylayamaz; Reddet yolu (talepteki V-4 kuralının siparişe uygulanması) | MOD-0141 sonraki revizyon (K-160 ile birlikte) | küçük | orta |
| D-02 | K-136 | Sözleşme yalnız ödüllendirilmiş ve ödülü aynı tedarikçiye giden RFx'e bağlanır; aksi 422 | MOD-0144 sonraki revizyon | küçük | orta |
| D-03 | K-163 | Faturayı kaydeden kendi istisnasını çözemez (MOD-0023 bağı MOD-0140 DL-4 deseni hazır olunca) | MOD-0143 sonraki revizyon | orta | orta |
| D-04 | K-164 | Temiz ve tolerans içi eşleşmede "ödemeye hazır" işareti kendiliğinden yazılır | MOD-0143 sonraki revizyon | küçük | düşük |
| D-05 | K-119 | Tarama sonucuna gerekçeli şirket istisnası: komut + ilişki panelinde küçük form | MOD-0140 sonraki revizyon | küçük | düşük |
| D-06 | K-115 | Tedarikçi formunda çoklu iletişim satırı (birincil, fatura, kalite, lojistik) | MOD-0140 ekran dilimi | küçük | düşük |
| D-07 | K-093, K-230 | Karantinada "tedarikçiye iade" kararı → mal kabul ters kaydı / satın alma bağı | MOD-0142-FU01 DL-2 sonrası takip dilimi (MOD-0175 ↔ MOD-0142) | orta | orta |

### MVP-1 Stok

| # | K | Ne yapılacak | Taşıyıcı | Etki | Öncelik |
|---|---|---|---|---|---|
| D-08 | K-013 | Karantina detayında belge referansı ekleme (servis hazır, tek ekran) | MOD-0175 küçük iş paketi | küçük | orta |
| D-09 | K-061 | Geri çağırmada iade kaydına (MOD-0186) doğrudan bağ ve doğru kaynak etiketi (KR-H) | MOD-0177 küçük iş paketi | küçük | düşük |

### MVP-4 Planlama

| # | K | Ne yapılacak | Taşıyıcı | Etki | Öncelik |
|---|---|---|---|---|---|
| D-10 | K-185 | Talep karantina vakasını çözen komut yok; açık vakalı satır sonsuza dek kilitli (AC-D03 kapsamda) | MOD-0188 hata düzeltme dilimi | orta | yüksek |
| D-11 | K-183, K-184, K-186, K-193 | Talep planlama ekranları: dosya yükleme, parti inceleme, satır kabul (toplu), geçersiz kılma | MOD-0188 ekran dilimi (paket §11, iş paketi yok) | orta | orta |
| D-12 | K-201, K-106, K-229 | MRP'de BOM patlatma (MOD-0193 ucu hazır) | MOD-0189 yeni dilim (AC var, dilim tablosunda yok) | orta | orta |
| D-13 | K-092, K-228 | MRP öneri kaydı, onayı ve satın almaya (MOD-0141) devir | MOD-0189 yeni dilim; MOD-0141 sipariş satırları ön koşul | orta | orta |
| D-14 | K-210 | Emniyet stoğunda "hazırlayan onaylayamaz" kuralı rete de uygulanır | MOD-0191 küçük düzeltme | küçük | düşük |

### MVP-6 Lojistik, S&OP, tedarikçi

| # | K | Ne yapılacak | Taşıyıcı | Etki | Öncelik |
|---|---|---|---|---|---|
| D-15 | K-043 | Yük planı durum geçişleri için ekran düğmeleri (arka uç ve izin hazır) | MOD-0185 ekran kapsam revizyonu | orta | orta |
| D-16 | K-045, K-057 | Sevkiyata taşıyıcı / yük atama; hasar talebinde taşıyıcı seçimi bununla kendiliğinden açılır | MOD-0183 atama yüzeyi revizyonu | orta | orta |
| D-17 | K-168, K-169, K-170 | Tedarikçi karnesi ekranı; önce Gateway rotası (integration-agent) ve izin tanımı | MOD-0147 sonraki revizyon | orta | orta |
| D-18 | K-221 | Kapasite planlamaya Demand v2 alım dilimi (MOD-0190 DL-3'ün eşi) | MOD-0192 yeni dilim | orta | orta |
| D-19 | K-224 | Gerçek kapasite hesabı (yük / kapasite, sonlu ve sonsuz) | MOD-0192 yeni dilim — **sahip kararı gerekir** | orta | düşük |
| D-20 | K-175 | Tedarikçi portalının tedarikçi ekranı (7 dil) | MOD-0148 ayrı revizyon | büyük | düşük |

### Başka sahip (XMC-001)

| # | K | Konu | Sahip |
|---|---|---|---|
| D-21 | K-083 | Etkin kalemde kritik alan değişikliği onayı (FU04 paketinde "sonraki dilim") | Ali (MDM, MOD-0290-FU04) — bilgi |

## C. Önerilen sıra

1. Süren işler (A) — değişmez.
2. **D-10** (talep karantinası kilidi; tek hata, dört süreci etkileyen planlamanın önünde).
3. Satın alma revizyonlarına eklemeler **D-01…D-05** (zaten açık revizyon turlarına biner, ek inceleme turu açmaz).
4. **D-08**, **D-14** (küçük, bağımsız).
5. **D-15**, **D-16** (lojistik akışı uçtan uca açar; P-04 / P-05 süreç testleri için gerekli).
6. **D-11**, **D-12**, **D-13**, **D-18** (planlama zinciri; D-13 MOD-0141 sipariş satırlarından sonra).
7. **D-07**, **D-09**, **D-17**, **D-06**.
8. **D-19**, **D-20** (karar ve büyük kapsam).

## D. Ekler

| # | Kaynak | Ne yapılacak | Taşıyıcı | Etki | Öncelik |
|---|---|---|---|---|---|
| D-22 | Süreç testi ön koşulları (Beste, 2026-12-01) | Yayında çalışan kod sürümünü (commit) gösteren salt okunur uç ya da ekran; o zamana kadar sürüm kite elle yazılır | Platform (sahibi sorulur, XMC-001) | küçük | düşük |
| D-23 | Süreç testi tasarımı G-01…G-08 (Beste: "bunları biz ekleriz"; Platform bizim) | Sistemin kendini tanıtan salt okunur uçlar: kiracıda etkin modüller (G-01), sayfa ve eylem kataloğu (G-02), manifestte onay işareti + eksik manifest girdileri (G-03), kiracının yayımlanmış iş akışı tanımlarını okuması (G-04), referans küme değerlerini okuması (G-05), kayıt şeması (G-06), kiracı profili tür/ortam (G-08); G-07 = D-22 | Platform (MOD-0023, MOD-0048, modül kataloğu, Building Blocks manifest), modüller (G-03) | orta | orta |
| D-24 | Süreç testi tasarımı KT-11 (Beste: "ekstra yapalım") | Ara çözüm: onay kataloğu KOD modunda üretilip eklentiyle verilir; her girdi "sistemden doğrulanamadı" işaretli; G-03/G-04 gelince kaldırılır | süreç testi aracı (yeni oturum) | küçük | orta |
| D-25 | Canlı menü kontrolü (2026-12-01) | Kiracı kabuğunda "Satın Alma" başlığı iki kez: `_LayoutTenantShell.cshtml:331` elle yazılmış satın alma bölümü + dinamik menü; elle yazılan blok kaldırılır, tek kaynak dinamik menü | Web kabuğu (Beste onayı: "girsin") | küçük | orta |
| D-26 | Süreç testi tasarımı B-01 | Sayım farkı **retinde** görev ayrılığı (sayan/gönderen reddedemez) — onayda var, rette yok (`CycleCountDecisionRules.cs:63-64`, `RejectCountVarianceHandler.cs`) | MOD-0181 (MVP-5) | küçük | orta |
| D-27 | Beste 2026-12-01: "workflow kısmını bunları da destekleyecek şekilde düzeltmemiz gerek" | İş akışı motoru (MOD-0023) geliştirmesi: (a) rol bazlı onaycı ("rolündeki herkes" / ilk yanıtlayan), (b) talep edenin yöneticisi (organizasyon hiyerarşisinden), (c) tutar eşiği ve koşullu dal ("5.000 € üstüyse Finans"), (d) paralel onay ve n'de m. Önce paket / takip işi (FU) ve MOD kimliği keşfi (`verify_module_id.py`); açık PR #49 (MOD-0023-FU01 nesne geçiş kapısı) ile çakışma ölçülür | Platform (MOD-0023; bizim alanımız) | büyük | yüksek |
| D-28 | Süreç testi ilk ekran koşusu (yerel, GMG, 2026-12-01; P03-S07 adım 11 ve 13) | Son kullanma politikası kartındaki "Son değişiklik" ve değişiklik geçmişinin "Zaman · kim" sütununda kişi adı yerine "<kimlik kısa> · bilinmeyen kullanıcı" görünüyor; değişikliği yapan kullanıcının adı çözülmüyor (olası neden kullanıcı dizini araması; ölçülmedi) | MOD-0176 (MVP-1) | küçük | orta |
| D-29 | Süreç testi yetkisiz kullanıcı koşusu (yerel, 2026-12-01, gözlem) | Görev Merkezi'nde "İşlerim" düğmesinde 1 rozeti görünüyor ama liste "Tümü 0" (sayaç ile liste tutarsız) | Platform / Görev Merkezi (bizim) | küçük | düşük |
| D-30 | Aynı koşu (gözlem) | Tema panelinde "Tema Ozellestirici" Türkçe karaktersiz (çeviri metni) | Web kabuğu / ortak çeviri (sahibi ölçülecek) | küçük | düşük |
