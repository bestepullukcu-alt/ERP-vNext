# MDM-FU08-DL1 — kabul aracı dar düzeltmesi 01 (`scripts/acceptance_record.py`)

- **Söz:** Sahibin sözü (Ali, aracın sahibi) CT · Destek ve koordinasyon üzerinden aktarıldı (2026-12-21). Aynen: «Evet, araç düzelsin».
  - Soru: "Kabul kaydı aracı girintili alt maddeleri kabul edecek şekilde düzeltilsin mi?"
  - Emsal: `5d9c117d5`, AUTH-FU04-DL1, 2026-12-15.
- **Kapsam:**
  - Yalnız `parse_pack` içindeki Acceptance Criteria bölümünün madde ayrıştırması değişti, kendi test vakalarıyla birlikte.
  - Paket değişmedi. Başka kural gevşemedi.
  - Commit yalnız kule dalında. Push, PR ve birleştirme sahibin ayrı sözüyle olur.

## Sorun

MOD-0290-FU08 paketinde (`910a0f92…`, onaylı, donuk) §17'deki AC-8 maddesinin hemen altında, iki boşluk girintili dört alt madde var (paket:438–441). Altında bir de girintili düz cümle var (:442).

Eski kural madde olmayan her liste biçimli satırı "AC biçimine uymayan madde" saydı. Bu yüzden FU08 DL-1 kabul kaydı 01 (`bf6c962df`) ENGEL aldı. Doğrulayıcının ölçümü 20 zorunlu AC'nin hepsini geçti göstermişti.

## Düzeltme

Bir AC maddesinin hemen altındaki girintili liste satırı (`-`, `*`, `+`, `1.` ya da `1)`) o AC'nin alt maddesi sayılır. Koşullar:
- satır ham hâliyle en az iki boşlukla başlar;
- AC maddesiyle arasında boş satır ya da girintisiz satır yoktur (arada yalnız girintili satırlar olabilir).

Şunlar yine "uymayan madde" olarak reddedilir:
- girintili olup AC kimliği taşıyan satır (`\bAC-\d`);
- girintili onay kutulu satır (`- [ ] …`);
- ilk AC maddesinden önceki girintili satır;
- boş satırdan ya da girintisiz bir satırdan sonra gelen girintili satır;
- girintisiz her yabancı madde (eskisi gibi).

AC'nin ölçüt metni değişmedi: araç ölçüt metni olarak AC satırının kendisini okur.

## Kanıt

| # | Ne | Sonuç |
|---|---|---|
| 1 | Aracın kendi testi (`--self-test`): FU08 biçimi okunur. 5 sabotaj vakası reddedilir: girintili AC-99, girintili kutu, boş satırdan sonra, ilk AC'den önce, girintisiz satırdan sonra | 198 / 198 geçti (önce 192 / 192) |
| 2 | Sabotaj: düzeltme dalı `elif False` yapıldı, kendi testi yeniden koşuldu | 197 / 198. Kalan tek vaka FU08 biçimi vakası |
| 3 | FU08 kabul kaydı 01, düzeltme geri alınmış araçla | ENGEL «AC biçimine uymayan madde var: '- `POST .../validate` …'», çıkış 1 |
| 4 | Aynı kayıt, düzeltilmiş araçla | Paket artık okunuyor. Yeni ve ayrı bir bulgu: liste 01'in AC-8 hücresi alt maddeleri de taşıyor, paketin AC-8 satırıyla aynı değil. Çare: liste 02 ve kayıt 02 (`mdm-fu08-dl1-acceptance-02/`). Gevşeme yok |
| 5 | Gerçek FU08 paket metni, aracın kendi `parse_pack` işleviyle | onaylı metin: 23 AC, bulgu yok. Ek girintili `- AC-99 …`, ek girintili `- [ ] …`, ek girintisiz madde ve boş satırdan sonraki girintili madde: dördü de reddedildi |
| 6 | Gerileme: depodaki 225 paketin hepsi eski ve yeni `parse_pack` ile okundu (AC kümesi, metinler, bulgular, eski biçim bayrağı) | 222 / 225 birebir aynı. 3 değişen aşağıda; üçünde de AC kümesi ve AC metinleri aynı |

### Gerileme 6 — değişen 3 paket

| Paket | Önce | Şimdi | Neden |
|---|---|---|---|
| `master-data-management/…/MOD-0290-FU08-product-master-service-consumer-access.md` | ENGEL '- `POST .../validate` …' | bulgu yok (23 AC) | :438–441 AC-8'in hemen altında 2 boşluk girintili 4 alt madde; :442 girintili düz cümle. AC kimliği ve kutu yok. Hedef paket |
| `supply-chain-execution/…/MOD-0178-FU02-warehouse-view-3d.md` | ENGEL '- Bölge kapsamında (`scope` dolu) …' | bulgu yok (43 AC) | :757–758 AC-21'in hemen altında 2 boşluk girintili 2 alt madde: kapsam koşulunun ayrıntısı ve o AC'nin sabotajı ("Sabotaj **S-FU02-20:** …", sabotaj kimliği, AC değil). AC kimliği ve kutu yok |
| `supply-chain-execution/…/MOD-0182-barcode-rfid.md` | ENGEL '423. Her yanlış PIN …' | ENGEL '- [ ] AC-66 (zorunlu; **r9, F-4 — …' (64 AC) | Gevşeme yok; yalnız ilk bildirilen bulgu değişti. :1336 bir liste maddesi değil: AC-18'in sarılmış düz metni. Önceki satır "(v) kilitliyken doğru PIN →" ile biter, 423 HTTP durum kodudur. Yeni kural bunu AC-18'in girintili devamı sayar. Paketin girintisiz, biçimi bozuk AC-66 satırı eskisi gibi reddedilir |

**SCE için yan etki:** MOD-0178-FU02, önce aracın "uymayan madde" bulgusuyla ölçülemiyordu. Artık aracın `parse_pack` / `module-check` / liste denetimlerinde okunuyor. Bu, o paketin kabulü değildir. Kule SCE'ye ayrıca bildirim yapmadı (CT Destek kararı) ve SCE dosyasına dokunmadı. MOD-0182 için sonuç değişmedi (ENGEL).
