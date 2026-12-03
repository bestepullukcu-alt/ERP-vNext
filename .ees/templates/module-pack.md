---
id: MOD-<nnnn>[-FU<nn>]
name: <modülün adı>
domain: <alan klasör adı>
service: <servis>
shell: tenant | platform
golden_reference: slim | compact
status: draft
# bugünkü öteki alanlar aynen: data_mode, entity_base, owner (rol adı), branch, started, target, form_field_count, parent, adr …
pack_standard: short-v1
plan_row: <mvp>/plan · sürüm <N> · MUST|SHOULD|COULD
business_process: <mvp>/process-<ad> · sürüm <N> · adım <X-a>–<X-b>
conditional: []
---
> **Şablon notu (sil).** Kurallar: `.ees/standards/module-pack.md`. Başlıklar ve sıra değişmez; `<…>` alanları doldurulur,
> kullanılmayan satır silinir. Değer uydurulmaz: `plan satırı yok — <neden>`, `yok — teknik — <gerekçe>`, `yok — ek paket — <üst paket kimliği>`.
> Adım tek anahtar, aralık (`L-2–L-4`) ya da liste (`L-2, L-4`) olabilir. Süreç adımı
> taşımayan satır adım yerine `teknik` yazar. Tek belirsizlik işareti `[AÇIK SORU: …]`; her biri bölüm 7'de bir satırdır.
> Geçmiş ve kararlar `kararlar/<ID>-<kısa-ad>.karar.md`'ye gider. Adım taşımayan ölçütler en az bir `teknik` dilimde
> toplanır: karşı taraf beklenirken yalnız o dilimler başlar (MP36). Toplanamıyorsa dilim tablosunun altına düz satırla
> "Beklerken başlayabilecek dilim yok." yazılır (alıntı `>` olarak değil: bölüm 2–6'da alıntı reddedilir).

## 1. Ne ve neden
<Amaç, bir cümle.> Roller: <rol, rol>. <Servis sapması varsa bir cümle + adr.>
Karşıladığı adımlar, her biri paketin kendi sözüyle tek cümlede:
- <X-a>: <adımın bu paketteki karşılığı>
- <X-b>: <…>

## 2. Kapsam
- Kapsam: <…>
- Kapsam dışı: <…> → <ek paket | başka modül | gelecek MVP>

## 3. Bağlar
| Kaynak | Atıf | Giren | Girmeyen |
|---|---|---|---|
| Süreç | `<mvp>/process-<ad>` (sürüm künyede) · sınıf <…> | adımlar <X-a>–<X-b>; senaryolar <n, n>; kaydın sahibi modül: <…> | <adım> → <modül, ek paket ya da süreç sahibine soru> |
| Plan | `<mvp>/plan` · sürüm <N> · "<yetenek, tek cümle>" | <…> | <…> |
| Üst paket / var olan kod | <MOD-nnnn \| yol ya da yüzey adı> | <yeniden kullanılan> | <değişmeyen> |
| Ortak ön yüz parçası | <parçanın adı> | <nerede kullanılır> | <parçanın kendisi değişmez> |
| Başka modül | <MOD-nnnn> (<okur \| çağırır \| ekler>); sahip onayı: <bağlantı> | <yalnız okuma / ekleme> | <o modülün kodu; modüle özgü dokunmama sınırı> |

## 4. Sözleşme
Nesneler ve uç noktalar

| Nesne | Tür | Açıklama | Dilim |
|---|---|---|---|
| `<Ad>` | varlık / komut / sorgu / uç nokta / arka plan işi / dışa açık arayüz / sağlayıcı | <kısa açıklama> | DL-1 |

Alanlar

| Nesne.alan | Tip | Zorunlu | Kural | Dilim |
|---|---|---|---|---|
| `<Ad>.<alan>` | <tip> | evet / hayır | <biçim, aralık, benzersizlik> | DL-1 |

İşlemler

| Adım | İşlem (iş diliyle) | Kim (rol) | Uç nokta | İzin anahtarı | Dilim |
|---|---|---|---|---|---|
| <X-a> | <işlemin iş dilindeki adı> | <süreçteki rol> | `<METOT /yol>` | `<izin.anahtarı>` | DL-1 |
| teknik | <adımı olmayan işlem> | <rol ya da sistem> | `<METOT /yol>` | `<izin.anahtarı>` | DL-1 |

Denetlenen olaylar

| Komut | İşlem adı | Yol ya da istisna sınıfı + gerekçe | Dilim |
|---|---|---|---|
| <komut (kullanıcı "sistem" ise sistem)> | <işlem adı> | <a/b/c> | DL-1 |

## 5. Acceptance Criteria

- [ ] AC-1 (zorunlu) — <koşul> olduğunda sistem <gözlenebilir sonuç> · adım: <X-a> · dilim: DL-1 · test: <birim | entegrasyon | sözleşme | uçtan uca | görünüm | canlı tur>
- [ ] AC-2 (zorunlu) — <onay durağı> onayı olmadan <işlem> istendiğinde sistem reddeder · adım: <X-b> · dilim: DL-1 · test: entegrasyon
- [ ] AC-3 (zorunlu) — Senaryo <n>: <başlangıç> olduğunda sistem <beklenen son durum> · adım: <X-a>–<X-b> · dilim: DL-2 · test: uçtan uca

## 6. Teslim dilimleri

| dilim | ad | kapsadığı bölümler | süreç adımı | plan | ölçütler | neden çok ajan | bağımlı | kanıt |
|---|---|---|---|---|---|---|---|---|
| DL-1 | <çekirdek dilim adı> | Sözleşme, Acceptance Criteria | <X-a>–<X-b> ya da teknik | <MVP kimliği ya da plan satırı yok> | 1–2 | tek işçi | bağımsız | otomatik test |
| DL-2 | <dilim adı> | Acceptance Criteria | <X-a>–<X-b> | <MVP kimliği ya da plan satırı yok> | 3 | tek işçi | DL-1 | otomatik test |

## 7. Açık kararlar
| # | Karar | Kim | Hangi dilimi bekletir |
|---|---|---|---|
| 1 | [AÇIK SORU: <soru; seçenekler ve öneri>] | <rol> | <DL-n> |

> Koşullu bölümler (varsa, künyedeki `conditional:` sırasıyla): `## K-<ad>. <Ad>` — biçim ve sorular
> `.ees/standards/module-pack-conditional.md`. Yoksa bu not silinir.
