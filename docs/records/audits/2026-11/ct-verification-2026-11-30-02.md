# CT doğrulama kaydı — 2026-11-30 (2)

Ölçen: CT oturumu (Beste adına). Bu kayıt yalnız ölçüleni yazar; canlı tur ayrıca kaydedilir.

## 1. MOD-0180 DL-5 — dalga KPI serileri + CSV, Dalga Performansı ekranı

- Geliştirici commit'leri `4adc749f9`, `25a4e12d2`, `38e523cb9` (taban `aa3ea53d3`), 68 dosya.
- CT ölçümü: kapsam (ocelot.json, `.antigravity/**`, Platform, Auth, `_Layout` diff'i boş); iki uç `[HasPermission]` (CSV ayrı izin); okuma şirket süzgeçli, sorguda kiracı / şirket adı 400; aralık en çok 92 gün.
- CT koşusu (süzgeçsiz, `38e523cb9`): Inventory **2701 yeşil / 0 kırmızı / 4 atlanan** (toplam 2705).
- CT'nin yeniden koşmadığı (geliştirici raporu): Gateway 390 / 390; Web.Tests 4990 (tabandaki aynı 25 kırmızı); vitest 5901 (tabandaki aynı 2 kırmızı); mimari 231 / 231; 10 / 10 sabotaj (gruplar hâlinde, süzgeçli).
- Hatta birleştirme: `352369f35` (`--no-ff`; ağaç `38e523cb9` ile aynı). Filo durdurularak yapıldı.
- Açık: canlı tur (375 px, `ar` RTL, izinsiz kullanıcı, CSV indirme, grafik). Web.Tests tabanındaki 24 `PvgCaseIntakeTriageWebTests` kırmızısı main'de aynı gün kontrol edilmedi.
- Sahip teyitleri: `ct-owner-decisions-2026-11-30-05.md` §3.

## 2. MOD-0142-FU01 DL-1 — GRN gerçek stok kaydı çekirdeği (PR #467)

- Dal `feature/mvp2/mod-0142-fu01-dl1`, taban origin/main `2cea20b67`; commit'ler `76ffcbdb7`, `c50ef130b`, `d8c1c44bb`, `ddf9d9dd1`; 52 dosya (50 Procurement, 2 mimari test).
- CT ölçümü: kapsam raporla aynı; iki yeni uç `[HasPermission]` (`procurement.grn.reverse`, `procurement.grn.create`); `Inventory:Mode` varsayılan `Http`, `Mock` yalnız `Testing` ortamında.
- CT koşusu (süzgeçsiz, `ddf9d9dd1`): Procurement Api.Tests **346 / 346**, atlanan 0.
- PR CI: 40 / 40 yeşil (2026-11-30).
- CT'nin yeniden koşmadığı (geliştirici raporu): mimari 231 / 231 (CI aynı takımı koşar); 55 / 55 sabotaj.
- Bilinen sınırlar: ters kayıt (`ReverseGrn`) eski zarfı gönderir, gerçek INVENTORY reddeder — DL-2'ye kadar canlıda çalışmaz; GRN-EVENT sözleşmesinde yeni alan / uçlar / kodlar yok (C-3 ayrı PR); C-5 rol ataması ve C-8 alarm bekliyor; sabotaj çıktıları geçici dizinde kaldı (kalıcı kanıt yok).
- CT kararı: kod kabul; birleştirme Ali / Beste onayıyla (merge commit). Canlı tur birleşmeden ve filo ayarından (`Inventory:ReferenceBaseUrl`) sonra.
