# CT sahip kararları — 2026-12-04 (03) (Beste + CT) — MOD-0185 r4 açık soruları

- **Tarih:** 2026-12-04. **Karar veren:** TT-1…TT-3 Beste, sohbette seçenekli yanıtlarla (AskUserQuestion); TT-4…TT-6 CT (SS-10: MVP-6 sözleşme kararları bu CT'de). Bu kayıt kod izni değildir.
- **Kaynak:** `execution/domains/supply-chain-execution/module-packs/MOD-0185-routing-load-planning.md` r4 (LF sha256 `ce534336…04de`, commit `ac259f6db`) §32.9, §32.11; `ct-owner-decisions-2026-12-04-02.md` SS-1…SS-11.

| # | Konu | Karar |
|---|---|---|
| TT-1 (O-185-13) | Gelecek `occurredAt` için saat kayması payı | **5 dakika.** Sunucu saatinden en çok 5 dakika ilerisi kabul edilir; daha ilerisi ekranda ve serviste reddedilir (400 `INVALID_REQUEST`). Pay P-5'in annex metnine yazılır. |
| TT-2 (O-185-14) | Sayfalı listede dışa aktarma | **DL-3'e girer.** Sunucu tarafı tüm kayıtları (geçerli arama ve sıralamayla) CSV olarak dışa aktarır; kiracı ve izin sınırı liste ile aynı. Yeni uç sözleşmeye (P-5) girer; Gateway rotası `integration-agent` işidir. |
| TT-3 (O-185-16) | Geçmişte kullanıcı adı için `auth.users.lookup` | **Rol şablonuna girer**; yönetici elle de atayabilir. Şablonun tamamı Ali'nin XMC-001 onayını bekler (SS-11, O-185-15). |
| TT-4 (O-185-4, CT) | P-5 sürüm sınıfı | **Küçük sürüm, gerekçeli istisna** (r4 §32.4 gerekçesi: eklemeler küçük sürüme uyar; iki yeni kısıtı gönderen üretim istemcisi yok; 3.6.0 istisnasının emsali). |
| TT-5 (O-185-5, CT) | P-5 numarası ve sıra | **3.9.0.** Sıra 3.6.0 (MOD-0186 DL-6) → 3.7.0 (MOD-0183 DL-5) → 3.8.0 (MOD-0187 + MOD-0185 DL-2) → 3.9.0 (MOD-0185 DL-3). Aynı hatta sözleşme isteyen sonraki iş bir sonraki boş numarayı alır. |
| TT-6 (§32.11, CT) | Rol şablonunun (RT) dilim yeri | DL-3 içinde **ayrı kapılı alt madde** kalır (r4 §32.11); DL-3 kabulü RT'yi beklemez. RT'nin iş notu ayrı yazılır ve yalnız Ali'nin onayından sonra açılır. |

**Sonuç:** TT-2 kapsamı değiştirdiği için paket **r4b** olur (dışa aktarma; TT-1 payı; TT-3 şablon içeriği; TT-4 / TT-5 kararları §32.4 ve §32.9'a). Ardından dar bir bağımsız inceleme (CT-APR-02) yapılır.
