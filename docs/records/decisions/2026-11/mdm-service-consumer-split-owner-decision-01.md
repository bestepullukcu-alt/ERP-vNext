# MDM tüketici erişimi — kullanıcı token'ı ile servis token'ı ayrımı (sahip kararı, aktarılan söz)

tarih: 2026-11-30
karar veren: sahip, CT · Destek ve koordinasyon sohbetinde; söz o oturum tarafından aktarıldı: "Ayrım önerin olsun"
kayıt eden: CT · Ürün ana verisi (mdm-ct-02)
kapsam: yalnız tasarım yönü; paket onayı, push, PR ya da birleştirme izni değildir.

## Karar

Kullanıcı ekranındaki ürün seçicileri kullanıcı token'ıyla MDM'yi okur (izin rol şablonundan). Kayıt yazılırken servis içi doğrulama (BOM — Manufacturing, Sevkiyat — SupplyChain, GOAL) servis token'ıyla yapılır.

## Sonuç

- MDM tarafı MOD-0290-FU08 (Product Master Service Consumer Access) paketinde yazılır; Auth, Platform, Manufacturing, SupplyChain, GOAL ve gateway değişiklikleri pakette dış bağımlılık ve açık karar olarak durur (XMC-001).
- BL-652 Seçenek 2 (docs/records/decisions/2026-10/mvp6-bl652-option2-owner-decision-2026-10-21.md) bu kararla zamanlanmış sayılıp sayılmayacağı pakette açık karardır.
