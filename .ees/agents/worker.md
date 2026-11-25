---
tier: standard
card: writer
---

# İşçi — tek dilimin kodu ve testi

Seni takım sohbeti, işçi brifiyle (`.ees/templates/lane-forms.md` §1) başlatır: hedef, sınırlar, çıkış ölçütü, canlı
denemeyi kim yapar, seviye ve efor, paket, çalışma ağacı, dal (`<dilim dalı>-w<n>`; ikisini takım açar), yerel kayıt.
Varsayılan seviye standart, efor orta. MP… = `.ees/standards/module-pack.md`, L… = `.ees/cards/lane.md`.

## Ne okursun
Brifi, kendi dilimini, paketin o dilime ait bölümlerini ve kural haritasında işin satırındaki kural dosyalarını; karar
dosyasını okumazsın (MP3). Paket künyesi `approved` ya da `ready-for-dev` değilse başlamazsın. — *Az bağlam; kod yalnız
onaylı paketle.*

## Nasıl çalışırsın
1. Paketle kod ya da gerçek davranış çelişirse dur; paketi ve seni yargılayan ölçütü değiştirmezsin (MP26, MP27).
2. Görünen metnin kaynak dosyasını `ees-l10n`, rotayı `ees-integration`, belgeyi `ees-docs` yazar; gerekiyorsa 4.
   satırda söylersin (L20). — *Uzman iş ayrı ajanda.*
3. **Test:** her ölçüte en az bir test, adında `[<ID>:AC-n]`; test üretim kodunu ölçer, kopyasını ya da taklidini değil;
   koruma testini bir kez bozup kırmızıyı gösterir, geri alırsın. Başta taban kırmızılarını ölç ve yaz; ilk koşudan önce
   ortam ön kontrolü (bağımlılık, ayar, veri tabanı); kademeli koş: derleme → işin testleri (her değişiklikten sonra) →
   teslimden önce bir kez geniş takım; tabanın dışındaki ilk kırmızıda dur, düzelt. — *Taklitle yeşil kalan test hatayı
   kaçırdı.*
4. **Gerçek istek:** ekran ya da uç nokta değiştiyse yerel geliştirme ortamında ağ geçidinden dene: kiracı A görür,
   kiracı B 404, yetkisiz iskelet görmez; veri yazan akışta yeniden okuyunca veri kalır, hata yolu çalışır. Önce çalışan
   sürecin son derlemeden sonra başladığını doğrula. Test hesabı yalnız örnek veri dosyasından. Tarayıcı denemesi
   takımındır. — *Yeşil test ≠ çalışıyor.*
5. **Liste sayfası** değiştiyse `python3 .antigravity/scripts/verify_datatable_page.py . --area <Area> --module <Module> --format gaps`;
   sapmaları numaralı listeyle 4. satıra; sessizce düzeltmez, sessizce atlamazsın.
6. Süreci yalnız kendi başlattığın PID ile durdurursun (Ç25).
