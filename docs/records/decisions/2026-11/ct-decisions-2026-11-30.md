# CT kararları ve sahip kararları — 2026-11-30

- **Tarih:** 2026-11-30. Bu kayıt kod, commit ya da dağıtım izni değildir.

## CT kararları (MVP-6 CT; dayanak `ct-owner-decisions-2026-11-27-02.md` madde 3 — Beste: C yolu ve ortak 3.8.0 "önerin gibi")

MOD-0187 r1 (`ef9dec61`) ve MOD-0185 r1 (`27ac8bca`) bağımsız incelemelerinin (2026-11-30, ikisi de KOŞULLU) bulguları için:

1. **Ortak SHIPMENT-BUNDLE 3.8.0 yaması tek teslimdir:** MOD-0187 DL-2 ve MOD-0185 DL-2 aynı iş paketinde, aynı PR'da iner; yama sahibi MOD-0187 DL-2, MOD-0185 DL-2 ikinci bölümdür. Yama ve `ContractErrorCodes.cs`'teki iki sabit silimi tek commit'tir (parite testi iki yönlü). Ön koşul sırası: DL-8 3.5.1 → MOD-0186 DL-6 3.6.0 → MOD-0183 intake 3.7.0 → 3.8.0.
2. **Nil UUID korelasyon** kök olarak kabul edilmez: kökü kuran create isteğinde 400 (eksik başlıkla aynı kod); okuma ve geçişte nil geçerli iz olarak kalır. Annex'ler yeni sürümlerinde tek kurala bağlanır.
3. **DL-2 öncesi kayıtlar** köklerini (sevkiyat kökü) korur; yeni korelasyonla geçiş ve replay için AC yazılır.
4. **BL-501:** merkezi denetim satırı isteğin iz korelasyonunu, modül denetimi kaydın kökünü taşır.

## Sahip kararları (Beste, sohbette)

5. **Ürün verisi:** bütün MVP'ler ürünü MDM kayıtlarından (Global SKU, Local SKU, Bitmiş Ürün, Item) alır; ekranlarda ürün alanı serbest metin değil seçicilidir (MVP-2 beş form, MVP-3 BOM dahil); MVP-1 / MVP-5 / MVP-6 sahte ürün servisi (4010) yerine MDM'den okur; MVP-4 emniyet stoğunun MDM bağlantısı kurulur. **Sıra:** önce MDM'deki üç eksik (Ali: `mdm.product-master.read` manifest beyanı, PRODUCT-MASTER 1.1.0 dondurma, MDM servis kimliği), sonra bu düzeltmeler ("bunlar düzeltildikten sonra düzeltelim"). Şimdilik yalnız plan ve iş paketi taslakları yazılır.
6. **Geliştirme sırası "başla":** (1) bekleyen dört kodun CT doğrulaması ve hatta alınması (WP-0018-FIX-01, satın alma manifestleri, MOD-0147 izin sertleştirmesi, P9C); (2) MOD-0360-FU01 DL-2.0; (3) MOD-0180 DL-5; (4) MOD-0142-FU01 DL-1; (5) MOD-0191 DL-2. MOD-0177-FU01 DL-3 geliştirmesi de başlatılır.
7. **DCP-011:** D150 sürümü defter kuralı gereği onaylanamadığından içerik aynı kalarak D153 sürümü yazılır (karar D153, `treasury-intake-owner-decisions-07.md`); dayanak 2026-11-27-02 madde 11.
