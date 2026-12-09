# WP-0187-BRD-01 — CT kabul kaydı 01 (Hasar Talepleri neden kodu ve para birimi BRD listeleri + PICK-01 B-1/G-1)

- **Tarih:** 2026-12-09. **Yazan:** merkez CT (bağımsız kabul denetçisi, Beste adına). Bu kayıt push, PR ya da merge izni değildir.
- **İş notu:** `execution/domains/supply-chain-execution/work-packs/WP-0187-BRD-01-claims-reason-and-currency-from-brd.md`; kararlar CCC-4, CCC-8,
  CCC-40…CCC-47, CCC-108.
- **Dal:** `feature/sce/mod-0187-brd-01-claims-reason-currency`, taban `df43d35a8`. Commit'ler `75891280b` (§2.1–§2.6), `9c5277ddc` (§2.8).
- **Yöntem:** ayrık detached LF kopyalar (uç ve taban); ana checkout ve geliştirici worktree'sine dokunulmadı; kopyalar kaldırıldı.

## Sonuç: **KOŞULLU KABUL**

Kodda hata yok; geliştirici sayıları tuttu; kırmızılar tabanda aynı adlarla kırmızı; 8 bağımsız sabotaj kırmızı, bayt-eşit geri alındı.
Koşullar: (1) canlı tur 02; (2) B-1 için D-2 istisna kararı; (3) B-2 için kiracı açılış kararı.

## Kapsam

| Kontrol | Sonuç |
|---|---|
| `git diff --name-only df43d35a8..9c5277ddc` | 22 dosya, hepsi §3 içinde |
| K-1 paket sha'ları | MOD-0187 `18c65871…`, MOD-0048-FU01 `2914b46d…` |
| K-6 (taban) | 8 dosya iş notuyla aynı; `CrmReferenceSetReader.cs` `cd5380b3…` değişmedi |
| Dokunulmayanlar | servis kodu, sözleşme, `ocelot.json`, `.antigravity`, `_Layout`, İadeler, Platform ucu ve izinleri |
| Seed | 9 kod; en/tr §2.6 ile aynı; 54/54 `label_*` dolu |
| resx | 7 dilde 104 anahtar, yinelenen 0 |
| §2.2 / §2.3 / §2.4 / §2.8 / §6 | iş notuna uygun (izin → 401 → kiracı; iki set bağımsız; `new Option()`, `innerHTML` yok; Kaydet iki seçim + sevkiyat ister; B-1 `filterScope()`; G-1 capture Esc) |

## Testler (süzgeçsiz)

| Takım | Uç `9c5277ddc` | Taban `df43d35a8` (aynı gün, kırmızı sınıflar) |
|---|---|---|
| Web.Tests | 5605 / 25 / 0 | 25 kırmızı, adlar aynı (24 `PvgCaseIntakeTriageWebTests` tarayıcı, 1 `ReturnDetailsBehaviorTests`) |
| vitest | 6128 / 2 | aynı 2 (Windows yol) |
| Platform Application.Tests | 9979 / 20 | 20 kırmızı, adlar aynı (Mongo ortamı) |
| CRM | ölçülmedi (geliştirici 3547 / 0) | — |

## Sabotajlar (CT)

| # | Değişiklik | Kırmızı |
|---|---|---|
| S-B1 | süzgeç seçicisi `legalEntityScope`'a geri | T-B1 |
| S-G1 | capture Esc dinleyicisi kaldırıldı | T-G1, T-G1b |
| S-41 | `createReady`'den `referenceChosen()` çıkarıldı | vitest (c), (d) |
| S-42 | yüklenemeyen liste seçili sayıldı | vitest (d) |
| S-İZİN | `create-options` izin denetimi kapatıldı | `Create_options_needs_create_permission` ×3 |
| S-AKTİF | `isActive` süzgeci kaldırıldı | `Create_options_projects_code_and_label_only`, `Only_active_rows_…` |
| S-ZH | seed `label_zh` silindi | T-10, T-11 |
| S-CFG | `ConsumableSets` kod varsayılanından satır silindi | `The_shipped_configuration_and_the_code_default_list_the_same_sets`, T-12b |

Hepsinde çapa 1, sha önce = sonra.

## Bulgular

- **B-1 | DÜŞÜK (güvenlik) / ORTA (işletim) |** paylaşılan `CrmReferenceSetReader.cs` :85-114, :129-130 (bu işte değişmedi): consumable uç 2xx ya da 404
  `reference_set_not_published` dışında yanıt verirse eski yola `?scope_key=<JWT kiracısı>` ile düşer. Kiracı izolasyonu riski yok (değer
  doğrulanmış JWT'den; eski yol yönetici izni ister; Platform `TenantContext` ile süzer). D-2 "scope_key gönderilmez" metnine aykırı ve testte
  iddia yok. Süreç boyu yönlendirme hafızası (`CrmReferenceSetRouting.Shared`): Platform bir kez "tenant accessible değil" derse Web yeniden
  başlayana kadar yönetici olmayanlar listeyi göremez. **Öneri:** D-2 istisnası karar kaydına; "yalnız consumable" kipi ayrı iş (XMC-001);
  canlı turda Platform, Web'den önce başlatılır.
- **B-2 | ORTA (karar) |** seed yalnız Development'ta 97c5 kiracısına girer; öteki kiracılarda neden listesi `unavailable`, CCC-42 gereği Kaydet
  kapalı → Hasar Talebi oluşturulamaz. Üretim / başka kiracı öncesi set kiracı başına BRD ekranından açılmalı (takip maddesi).
- **B-3 | DÜŞÜK |** set `ok` ama aktif değer yoksa liste boş, uyarı yok, Kaydet sessizce kapalı.
- **B-4 | bilgi |** yinelenen kod kırpılarak ayıklanır, kod aynen gönderilir (D-1 ile tutarlı); `label_zh` / `label_ar` seçimi doğru.

## Geliştiricinin üç uygulama kararı — kabul

1. `create-options` iz başlığı yoksa yeni iz üretir (salt okuma; iz Platform'a gitmez). 2. Etiket boşsa kod gösterilir. 3. `isActive` alanı
olmayan satır atılır (fail-closed, D-4).

## Canlı tur 02 listesi

Platform önce (günlükte `supplychain-claims-reference.json`, `set_found=True`), sonra Web; yönetici olmayan `create` izinli kullanıcıda 9 neden
(tr, en, ar; ar'da kod LTR), para birimi `TRY — Turkish Lira`; kayıt gövdesinde `reasonCode` / `currency` kodları; BRD'de değer pasifleşince
yenilemede düşmesi; Platform kapalıyken uyarı + Kaydet kapalı + ağda `scope_key` isteği; 97c5 dışı kiracı; `create` izinsiz kullanıcı;
B-1 ve G-1 gerçek Select2'de; tur 01'den kalan üç madde.

## Ölçülmeyenler

CRM takımı; canlı Gateway / Platform yanıtı; gerçek Select2; iş notundaki 16 PS'nin tamamı (CT 8 bağımsız sabotaj koştu); taban takımlarının tamamı.
