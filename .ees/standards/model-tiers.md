# Model seviyeleri ve araç eşlemesi

Kural (çekirdek Ç30, kule T30/T31): model seçimi araca değil **seviyeye** bağlıdır; iş türüne, riske ve token maliyetine
göre seviye seçilir, her araç seviyeyi kendi modeline ve eforuna eşler. Bu dosya yalnız eşlemeyi tutar; fiyat ya da model
değişince yalnız bu dosya ve üreticideki eşleme tablosu değişir, kartlar değişmez.

## 1. Üç seviye

| Seviye | Ne için | Örnek işler |
|---|---|---|
| **Üst** | Yanlışı herkesi durdurabilecek ya da güvenliği bozabilecek iş; uzun, belirsiz, çok adımlı akıl yürütme | modül paketi; onay akışı, komut freni, birleştirmeyi durduran kontrol; yüksek etkili kör denetim; kule karar hazırlığı |
| **Standart** | Varsayılan yazma ve denetim | işçi kodu ve testi; olağan kör denetim; belge ajanı; iş analizi taslağı; hat koordinasyonu; modül araştırması; çeviri dosyası yazımı (düşük efor) |
| **Hafif** | Kuralı belli, çıktısı araçla doğrulanan, çok tekrarlanan iş | çeviri denetimi (`resx-check`); dosya ve yol tarama; özet satırı; biçim düzeltme |

Çeviri dosyası yazımı hafif seviyeye bırakılmaz: Çince, Arapça ve Rusça yazımı en hafif modele verilmez (5. başlık
kararı B5; envanter bulgusu, olay ölçülmedi; maliyeti ilk denemede ölçüm aracının "Alt ajanlar" tablosundan okunur). Çevirinin kontrolü hafif kalır.

### Ajanların varsayılanı (5. başlık, karar B5)

Tanımdaki seviye varsayılandır; brif başka seviye diyorsa başlatan sohbet çağrıda modeli verir (B4).

| Ajan | Seviye | Efor |
|---|---|---|
| `ees-analyst` | standart | orta |
| `ees-pack-author` | üst | yüksek |
| `ees-auditor` | standart (riskli pakette üst, MP33) | yüksek |
| `ees-worker` | standart | orta |
| `ees-security-auditor` | üst | yüksek |
| `ees-l10n` | standart | düşük |
| `ees-integration` | standart | orta |
| `ees-docs` | standart | orta |

`ees-auditor` ve `ees-l10n`'un eforu seviyenin eşlemedeki eforundan farklıdır; üreticinin eşleme tablosu seviye başına tek
efor taşıdığı için bu ikisinin kaynağı `tier` yazmaz, model ve efor `adapters.json`'daki hedefte açıkça yazılır
(`sonnet` · `high`, `sonnet` · `low`).

## 2. Seçim ve yükseltme

1. En ucuz yeterli seviyeden başla; iş tablodaki bir örneğe benzemiyorsa standart.
2. Yüksek riskte (kule kartının risk kuralı, T30) doğrudan bir üst seviye.
3. Bir kalite hatasından sonra tek düzeltme hakkı bir üst seviyede kullanılır; ikinci başarısızlık kişiye gider, üçüncü
   seviyeye değil (çekirdek Ç16).
4. Geçici hata seviye değiştirmez; en çok 2 otomatik deneme (Ç15).
5. Araç destekliyorsa önce eforu artırmayı dene; aynı modelde yüksek efor çoğu zaman bir üst modelden ucuzdur (araç
   belgesinin önerisi; bizim işlerimizde **ölçülmedi**).
6. Seviye ve efor kulenin önerisidir, kararı geliştirici verir; neden yazması gerekmez, en pahalı seviye için bile onay
   gerekmez (kule T31).

## 3. Araç eşlemesi

### Claude (Claude Code)

| Seviye | Model | Efor | Not |
|---|---|---|---|
| Üst | Opus 5.5 | `high` (gerekirse `xhigh`) | Varsayılan efor `medium`; açıkça yazılmalı |
| Üst+ (öneri: yalnız üst seviye bir kez başarısız olursa; seçim geliştiricinindir, onay gerekmez) | Fable 5.2 | `high` | En yetenekli ve en pahalı; varsayılan değil |
| Standart | Sonnet 5.5 | `medium`–`high` | Kodlama ve çok adımlı araç işinde `medium` ile başla |
| Hafif | Haiku 5.5 | `low`–`medium` | |

Model adları bu oturumun ortam bilgisinden (2026-11-16). Göreli fiyat sırası Haiku < Sonnet < Opus < Fable; tasarım notundaki
liste fiyatları (12 Kasım) burada tekrar edilmedi, **yeniden doğrulanmalı**. Claude Code alt ajan tanımı bugün
`model: sonnet | opus | haiku | inherit` ve `effort:` alanlarını kullanıyor (ölçüldü: üretim listesi, bugün `.ees/adapters.json`); Fable
için takma ad **doğrulanmalı**. Claude Code abonelikle ödendiği için tablo göreli maliyet içindir.

### Codex — **doğrulanmalı**

| Seviye | Model | Efor |
|---|---|---|
| Üst | doğrulanmalı (Codex'in en yetenekli kodlama modeli) | doğrulanmalı (`model_reasoning_effort` alanı ve değerleri) |
| Standart | doğrulanmalı | doğrulanmalı |
| Hafif | doğrulanmalı | doğrulanmalı |

Bugünkü `.codex/agents/*.toml` dosyalarında model alanı yok (ölçüldü, 12 Kasım). Codex'in kimlik ve fatura düzeni (API
anahtarı mı, abonelik mi) açık sahip kararıdır.

### Gemini — **doğrulanmalı**; bugün onaylı araç listesinde değil

| Seviye | Model | Not |
|---|---|---|
| Üst | doğrulanmalı | |
| Standart | doğrulanmalı | |
| Hafif | doğrulanmalı | |

Yeni araç EES sahibinin önerisi ve Karar Kurulu onayıyla eklenir (rehber §5, çekirdek Ç9). Antigravity'nin hangi modeli
çalıştırdığı da **doğrulanmalı**.

## 4. Eşleme nerede durur

- Kaynak dosyanın başlığı yalnız `tier: top | standard | light` ve `card` alanlarını yazar; ajan tanımları `.ees/agents/`'ta
  (5. başlık). Seviyenin eforundan farklı eforlu ajan `tier` yazmaz (§1, ajanların varsayılanı).
- Üreticinin girdi dosyasında araç başına `tier_map`: seviye → (model, efor). Üretici kopyaya aracın kendi alanını yazar.
- Seçilen ve gerçekten kullanılan seviye, model ve efor çalıştırma kaydına girer (çalıştırma kaydı şablonu henüz yeniden kurulmadı).

## 5. Maliyet nasıl izlenir

| Ne | Nereden | Kim |
|---|---|---|
| İş başına token, süre, seviye, model, efor | çalıştırma kaydı | araç |

Ölçüt istek başına değil **tamamlanan iş başına** maliyettir: iki tur tekrar eden ucuz seviye pahalıdır. Başlangıç tabanı
(12 Kasım ölçümü): işçi 95–155 bin token, yeni kule ~150 bin token okuyordu.
