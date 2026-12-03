---
name: ees-live-check
description: "EES canlı deneme (yeni düzen): ekranı yerel geliştirme ortamında tarayıcıyla iki kiracı ve yetkisiz kullanıcıyla dener, sonucu ve ekran görüntüsünün yolunu verir. Yalnız kişi çağırır; takım sohbeti dosyayı yolundan okur."
disable-model-invocation: true
---

> **Üretilmiş kopya — elle düzenlemeyin.** Kaynak: `.ees/skills/live-check/SKILL.md` · kaynak özeti: `sha256:7bf0acd4db9d` · yeniden üret: `python3 scripts/ees/sync_adapters.py`

# Canlı deneme — ekranı tarayıcıda denemek (`ees-live-check`)

Komut satırı yok: dilimde ekran ya da uç nokta değiştiyse takım sohbeti bu dosyayı yolundan okur (`.ees/templates/lane-slices.md`
adım 4; takım kartı L23). Tarayıcıyı takım sohbeti sürer. Yalnız yerel geliştirme ortamı (Ç8); servislere ağ
geçidinden gidilir, port `AGENTS.md` §3'ten (Ç28).

## Önce
1. **Hangi sayfa:** paketin bu dilimde değişen her ekranı ve uç noktası (paketin dilim bölümünden).
2. **Süreç güncel mi:** çalışan uygulamanın son derlemeden sonra başladığını ölç; uygulamayı aynı anda tek iş çalıştırır (L11).
3. **Test hesabı:** yalnız örnek veri dosyasından (projenin seed, fixture ya da örnek ayar dosyası): iki kiracıdan birer
   kullanıcı ve izni olmayan bir kullanıcı. Hesap yoksa uydurulmaz, sahibe sorulur; değerler kayda yazılmaz (Ç9).

## Her sayfada
1. **Kiracı A görür:** A'nın kullanıcısıyla sayfa açılır, A'nın verisi görünür.
2. **Kiracı B 404:** B'nin kullanıcısı A'nın kaydına doğrudan adresle gidince 404 alır; B'nin listesinde A'nın verisi yoktur.
3. **Yetkisiz kullanıcı:** izni olmayan kullanıcıya sayfa iskeleti çizilmez (Ç28).
4. **Yeniden yükleme:** veri yazan akışta kaydet, sayfayı yeniden yükle: veri kalır.
5. **Konsol:** tarayıcı konsolundaki hatalar sayılır; varsa her biri adıyla yazılır.
6. **Yükleme iskeleti:** yetkili kullanıcıda veri gelene dek boş sayfa değil iskelet görünür.
7. **Ctrl+K:** sayfa komut paletinde bulunur.
8. **Dar ekran:** 375 px genişlikte yatay kaydırma yok.
9. **Dil değiştirme:** platform modülünde en ve tr; kiracı modülünde yedi dil, Arapçada sağdan sola.

## Sonuç
- Ekran görüntüsü depo dışındaki bir klasöre kaydedilir (ham kanıt depoya girmez, Ç21); görüntüde gerçek kişi ya da
  müşteri verisi olmaz.
- Sonuç ve ekran görüntüsünün yolu takım kaydına `durum` girdisiyle yazılır (200 karakter; sığmazsa sayfa başına bir
  girdi), örnek (uydurma):
  `takım: · durum · 2026-11-27 15:10 · canlı deneme MOD-0220 liste: A görür, B 404, yetkisiz iskelet yok, yenilemede kalır, konsol 0, yükleme iskeleti, Ctrl+K, 375 px, 7 dil · <klasör>/dl1-liste.png`
- Tutmayan madde de `durum`a yazılır.
