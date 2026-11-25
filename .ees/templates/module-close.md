# Şablon — modül kapanışı

Kim kullanır: takım sohbeti, modülün son diliminde (`.ees/skills/lane/SKILL.md` adım 9). `<…>` alanları doldurulur.
Örnekler Legal Entity (MOD-0220) içindir; kayıt kimlikleri ve sayılar uydurmadır.

## 1. Modül sonu belgeleri
| Belge | Yer | Kim yazar |
|---|---|---|
| Kullanıcı kılavuzu | `docs/guides/<modül>/index.html` | `ees-docs` |
| API anlatısı | `docs/reference/architecture/api/` | `ees-docs` |
| Servis README | `services/<servis>/README.md` | `ees-docs` |
| Mimari karar kaydı | `docs/records/decisions/<yyyy-mm>/` | `ees-docs` |
| Sürüm notu | `docs/records/releases/` | `ees-docs` |
| Mimari denetim raporu | `docs/records/audits/<yyyy-mm>/<ID>-architecture-audit.md` | metin: `ees-auditor` (`dilim` kipi, taban = modülün ilk diliminden önceki kayıt, bütün modül); dosyaya koyan: `ees-docs`, değiştirmeden |

- Belgeler sahibin dilindedir (varsayılan Türkçe); brif dil ekleyebilir.
- Ekranı olmayan modülde kılavuz yerine nedeniyle "ne görülür" notu yazılır.
- Kılavuzun ekran görüntüleri canlı denemeden gelir; son dilimde ekran değişmediyse kılavuz için ayrıca çekilir.
- Yazılmış kayıt değişmez; yenisi açılır.

## 2. Platform bağlantıları
| Satır | Sonuç | Kanıt yolu |
|---|---|---|
| Katalog kaydı | `var` · `gerekmez: <neden>` · `eksik` | `<yol>` |
| Alan | | |
| Sayfa ve eylem tanımları | | |
| Yetki anahtarları | | |
| Denetim kaydı | | |
| Bildirimler | | |
| Gezinme (Ctrl+K dahil) | | |
| Veri gizliliği (silmede kişisel veri) | | |
| Kiracı açılışındaki bağımlılık | | |
| Modülün kendini kaydetmesi | | |

Takım salt okunur ölçer; `gerekmez` gerekçesini takım yazar, kişi kabul mesajında görür. Tek `eksik` "teslime hazır"ı durdurur.

## 3. Kapanış adımları
1. Son dilimin olağan döngüsü, dilim adım 1–6 (takım komutu); adım 7–8'in yerini aşağıdaki 8–13 alır.
2. Bağlantı tablosu (§2).
3. Canlı kullanım listesi: sahibin gireceği veri ve iş soruları, tek satır; veriyi sahip girer, ajan hiçbir zaman. Takım paketten ve canlı denemeden çıkarır; emin değilse kişiye sorar.
4. Modül MVP'sinin son kapanan modülüyse ve planda ortak senaryo varsa senaryo canlı denemede koşulur; yoksa
   "planda senaryo yok" (MVP ve senaryo: kule kaydı ve MVP'nin `plan.md`'si).
5. Modül turu (ayrı QA takımı yok): takım canlı denemeyi (`.ees/skills/live-check/SKILL.md`) bu kez modülün bütün
   ekranlarında koşar ve sık işleri (paketin senaryoları) baştan sona dener; kanıt kayda; tutmayan madde bir düzeltme (Ç16), sonra yeniden.
6. Bütün modül denetimi (§1 son satır); bulgu çıkarsa bir düzeltme (Ç16), sonra yeniden.
7. Altı belge (§1).
8. "Teslime hazır": takım kartı L24, ayrıca altı belge var ve sıfır `eksik`.
9. Kişinin "Kabul" sözü.
10. Kapanış raporu (§4).
11. Kişinin "Kapat" sözü.
12. Takım `kapandı` yazar (`… · <ID> kapandı; son dilim <kayıt kimliği>; belgeler 6/6`); kule doğrular (kule komutu
    "Kapanmış hat").
13. Temizlik L12'ye göre, denetçinin geçici kopyaları dilim adım 8'deki gibi; uzak dallar kişinindir.

## 4. Kapanış raporu (tek mesaj)
```text
<Modül adı> (<ID>) kapanışa hazır · <n> dilim · <tarih>
Ne yapıldı: <iki üç cümle>
Dilimler: DL-1 <kayıt kimliği> · …
Ölçütler: <n>/<N> teste bağlı, yeşil
Belgeler: <altı yol>
Bağlantılar: <var> var · <gerekmez> gerekmez · <eksik> eksik
Açık kalanlar: <cevapsız soru, istek, ertelenen ve bedeli> | yok
Canlı kullanım için sizden: <veri ve iş soruları>
Ölçüm: <dilim satırlarının toplamı; araçtan, elle değil> (ölçülemeyen: bildirilmedi)
Öneri: <sık bulgu adayları; her biri kayda `istek`; listeye eklemek sahibin sözü> | yok
Sizden istenen: "Kapat"
```
Örnek: `Legal Entity (MOD-0220) kapanışa hazır · 3 dilim · 2026-12-04 · ölçütler 9/9 · belgeler 6/6 · bağlantılar 8 var, 2 gerekmez, 0 eksik`
