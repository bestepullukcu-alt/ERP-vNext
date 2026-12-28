# AUTH-FU04-DL1 — kabul aracı dar düzeltmesi 01 (`scripts/acceptance_record.py`)

- **Söz:** Sahibin sözü CT · Destek ve koordinasyon üzerinden aktarıldı (2026-12-15), aynen: «Evet, aracı düzelt».
  - Soru: "Kabul aracı, açıklama cümlelerini madde saymayacak şekilde dar düzeltilsin mi?"
  - Seçenekler: "Evet, aracı düzelt" / "Paketi düzelt".
- **Kapsam:** Yalnız `parse_pack` içinde Acceptance Criteria bölümündeki madde olmayan satırlar için ret kuralı değişti. Paket
  değişmedi. Commit yalnız yerel dalda; push, PR ve birleştirme sahibin ayrı sözüyle olur.

## Sorun

MOD-0033-FU04 paketinin (b9612b35…, onaylı, donuk) §16 giriş paragrafında düz bir cümle var:

> AC-1…AC-11 and AC-15 belong to DL-1, AC-12…AC-14 to DL-2.

Eski kural, madde olmayan satırlarda `\bAC-\d` geçen her satırı "AC biçimine uymayan madde" saydı. Bu yüzden FU04 DL-1 kabul
kaydı ENGEL aldı. Kayıt içerik olarak doğruydu.

## Düzeltme

Madde olmayan bir satır yalnız ölçüt olabilecek biçimdeyse reddedilir:

- liste biçimindeyse: `-`, `*`, `+` ya da `1.` / `1)` ile başlıyorsa (eskisi gibi);
- işaretler (`*`, `_`, `` ` ``, `>`, boşluk) atıldıktan sonra AC kimliğiyle başlıyorsa;
- AC adlandıran bir tablo satırıysa;
- satırın herhangi bir yerinde `AC-<n> (zorunlu|isteğe bağlı)` ölçüt kalıbı geçiyorsa.

Yalnız AC kimliklerini anan düz cümle okunup geçilir.

## Kanıt

| # | Ne | Sonuç |
|---|---|---|
| 1 | Aracın kendi testi (`--self-test`). 5 yeni vaka: kalın AC satırı, düz cümleye gizlenmiş ölçüt, AC tablo satırı ve kutusuz `- AC-5` reddedilir; FU04 biçimindeki giriş cümlesi okunup geçilir | 192 / 192 geçti, çıkış 0 |
| 2 | Sabotaj: düzeltme bellek içinde geri alındı (dosyaya yazılmadı), kendi testi yeniden koşuldu | 191 / 192. Kalan tek vaka FU04 giriş cümlesi vakası, çıkış 1 |
| 3 | FU04 kabul kaydı (`kabul-01/KABUL.md`, sarkık commit üzerinde) düzeltilmiş araçla | «sonuç: ACCEPTED'e izin verir», çıkış 0 |
| 4 | Aynı kayıt, düzeltme geri alınmış araçla | ENGEL «AC biçimine uymayan madde var: 'green". AC-1…AC-11 and AC-15 belong to DL-1…'», çıkış 1 |
| 5 | Gerileme: gerçek FU04 paket metni (`7ae2f6380`), §16'ya tek bir satır eklenerek, aracın kendi `parse_pack` işleviyle | aşağıdaki tablo; hepsi beklendiği gibi |
| 6 | Önceki kabul kayıtları eski ve yeni kuralla yeniden denetlendi (çıkış ve çıktı tam karşılaştırıldı) | 5 kaydın 5'inde çıktı aynı |

**Gerileme 5:**

| Eklenen satır | Yeni kural reddeder mi | Beklenen |
|---|---|---|
| (hiçbiri, onaylı paket) | hayır | hayır |
| `AC-16 (zorunlu) — gizli ölçüt` | evet | evet |
| `Ayrıca AC-16 (zorunlu) — gizli ölçüt.` | evet | evet |
| `**AC-16** (zorunlu) — gizli ölçüt` | evet | evet |
| `- AC-16 (zorunlu) — kutusuz` | evet | evet |
| `\| AC-16 \| gizli ölçüt \|` | evet | evet |
| `- [ ] gizli madde` | evet | evet |
| `- [ ] AC-0 (zorunlu) — sıfır` | evet | evet |
| `Slices: AC-1…AC-11 are DL-1's; see AC-15 for the grep.` (denetim satırı) | hayır | hayır |

Her durumda okunan ölçütler AC-1…AC-15'tir (15 madde).

**Önceki kayıtlar 6:**

| WP | Kayıt | Eski kural | Yeni kural |
|---|---|---|---|
| AUTH-FU31-DL1 | `docs/records/audits/2026-11/mod-0018-fu31-dl1/kabul-01/KABUL.md@9a64f94f9` | çıkış 1 | çıkış 1, çıktı aynı |
| AUTH-FU31-DL2 | `docs/records/audits/2026-11/mod-0018-fu31-dl2/kabul-01/KABUL.md@df1a5b9e0` | çıkış 1 | çıkış 1, çıktı aynı |
| AUTH-FU03-DL1 | `docs/records/audits/2026-12/mod-0033-fu03-dl1/kabul-01/KABUL.md@0313ade7e` | çıkış 0 | çıkış 0, çıktı aynı |
| AUTH-FU32-DL0 | `docs/records/audits/2026-12/mod-0018-fu32-dl0/kabul-01/KABUL-04.md@b28c8a80a` | çıkış 0 | çıkış 0, çıktı aynı |
| AUTH-FU32-DL6A | `docs/records/audits/2026-12/mod-0018-fu32-dl6a/kabul-01/KABUL-02.md@21337ba90` | çıkış 0 | çıkış 0, çıktı aynı |

İki FU31 kaydının çıkış 1'i düzeltmeden öncedir ve düzeltmeyle ilgisizdir. Bu, kuyruk denetiminde bilinen iki FU31 hatasıyla aynı
durumdur.

## Sınır ve not

- **Kabul kaydı ölçüt kapsamını denetlemiyor (WP düzeyi):** Bir WP kaydının listesi, paketin her ölçütünü taşımak zorunda değildir;
  WP bir dilimdir. Bu yüzden FU04 listesinden AC-7 satırı silinmiş sarkık bir kayıt da «ACCEPTED'e izin verir» aldı. Bu, düzeltmeden
  önce de böyleydi; ölçüt kapsamı modül denetiminde (`zorunlu AC kapsamı eksik`) ölçülür. Düzeltmenin konusu değildir; ayrı bir
  iyileştirme sorusu olarak not edilir.
- **Yöntem:** Kanıt betikleri CT'nin geçici klasöründedir, depoya girmez. Sabotaj ve eski kural, aracın kaynağı bellek içinde
  değiştirilerek koşuldu; hiçbir dosyaya yazılmadı.

Bu kayıt commit'ten sonra değiştirilmez.
