# Ali'nin cevapları — MDM / Auth kapsam kararı ve tahmini tarihler (2026-11-30)

- **Kaynak:** Ali'nin Beste'ye iki mesajı (2026-11-30), Beste tarafından sohbete yapıştırıldı. Tarihler MDM ve Auth kulelerinin ölçümüdür; **kesin söz değil**.
- **İlgili kayıtlar:** `product-from-mdm-program-2026-11-30.md` (plan), `mvp3-int3-owner-decisions-01.md`, `ct-owner-decisions-2026-11-30-02.md`.

## 1. Kapsam kararı (Ali, MDM ve Auth sahibi) — "kullanıcı token'ı" kuralı

- **Kullanıcının ekranda ürün seçtiği yerler** (Envanter, Depo, Planlama, Emniyet stoğu ve Web seçicileri) **kullanıcı token'ıyla** devam eder; bu kullanıcılar `mdm.product-master.read` iznini **rol şablonundan** alır.
- **Kayıt yazılırken servisin arka planda yaptığı doğrulama** (Manufacturing BOM, Sevkiyat servis doğrulaması, GOAL) **Auth servis token'ıyla** yapılır.
- Sonuç: **seçiciler A-3'ü beklemez; A-1 onları açar.** Sıra: A-1 → A-2 → A-3 → A-4.

Planın kapı matrisine etkisi: PM-LIVE yeniden taşıma (MVP-1 / 5 / 6 seçicileri), Procurement ve BOM **seçicileri**, Planning birim doğrulaması, SafetyStock MDM bağlantısı → kapı yalnız **A-1**. Servis doğrulamaları (Manufacturing `Mode=Http`, Sevkiyat, Procurement Http doğrulayıcı) → **A-2 + A-3**.

## 2. Tahmini tarihler

| Madde | İş | Tahmin | Not |
|---|---|---|---|
| A-1 | `mdm.product-master.read` manifest beyanı | Modül PR'ı ~3 Aralık | Kod MOD-0290-FU06 DL-1'de yazıldı, yerel kabul edildi; **birleştirme Beste'de** |
| A-2 | PRODUCT-MASTER 1.1.0 FROZEN | ~4 Aralık | `itemKind`, `lifecycleStatus` (Deactivated / Retired), `refs` maxItems 200, 400 `BATCH_LIMIT_EXCEEDED` aynen kalır; dondurmadan önce 401 / 403 beyanı ve kiracı başlığı yokken dönen 400 biçimi düzeltilir |
| A-3 | MDM servis kimliği (Manufacturing, SupplyChain, GOAL, MOD-0140 DL-7 tek iş) | Auth paketi + kod Aralık ortası; MDM paketi onaya ~11 Aralık, kod onu izler | Taslak: tüketici başına istemci kaydı; MDM'yi hedefleyen tek ortak audience (adı Auth paketinde); MDM audience + izinli servis listesine bakar; kiracı token'daki `tenant_id`'den, tüzel kişi `X-Legal-Entity-Id` başlığından (MDM kiracıya aitliği doğrular); servis çağrısı doğrudan MDM'ye |
| A-4 (a)(b) | `stockable-items` GP- kodu; itemId → SKU ucu | BL-584 v1.2 paketiyle (X-03, X-05); tarih paketle | |
| A-4 (c) | Brand / Product (Model B) | Şimdilik tüketicilere açılmıyor | Beste B-2 kararıyla aynı |
| A-4 (d) | Dev / test ürün verisi runbook'u | MDM kulesi yazacak | |
| A-4 (e) | GTIN (MOD-0290-FU07 DL-1) | PR ~12 Aralık | MOD-0182 DL-5 kapısı |
| B | Kısa kod kilidi | MDM-0220-DL1 PR ~9 Aralık (**Beste'nin onay satırını bekliyor**); MOD-0220-FU01 DL-1 PR ~16 Aralık | "Kısa kodları değiştirmeyin" talimatı o zamana kadar geçerli |
| B | AC-76 depo rolleri (MOD-0018-FU31 DL-2) | PR ~2–3 Aralık | Kod bitti, CT kabulü 30.11'de başladı |
| B | Sayım rol şablonu (MOD-0018-FU32 DL-3) | Rol adları kesinleşince paket ~2 gün, onaydan sonra kod ~3 gün | **Beste'nin teyidi gerekir:** Sayan, Sayım sorumlusu, Onaylayıcı |
| B | MOD-0023 tedarikçi onboarding şablonu | Ali ayrıca dönecek | MOD-0140 DL-4 kapısı |
| C | DCP-011 D153 | PR #464 Ali tarafından merge edildi (2026-11-30) | |

## 3. Beste'den beklenenler (Ali'nin mesajlarından)

1. A-1 modül PR'ının birleştirilmesi (~3 Aralık).
2. MDM-0220-DL1 onay satırı.
3. Sayım rol adlarının teyidi (Sayan, Sayım sorumlusu, Onaylayıcı).
