# Üç kritik paket taslağı: kapanış incelemesi (25 Aralık 2026)

> İncelenen: yalnız `a65657973` ile `4594524f7` arasındaki fark, dört dosya (özetler altta). Önceki kayıt: `2026-12-25-critical-pack-drafts-review.md`.
> İnceleyen taslakları yazmadı. Kod, belge ve git okundu; derleme, test, servis ve depo betiği **koşulmadı**. Öneridir; onay ya da kod izni değildir.

## Kısa cevap

**Dört dosya da UYGUN.** K-1…K-10 kapandı. İki küçük cümle düzeltmesi kaldı (E-1, E-2); ikisi de tasarımı değiştirmez. Onay dosya özetine bağlı olduğu için onaydan **önce** işlenmeleri iyi olur.

## K-3 daraltması doğru mu?

**Evet, kodda böyle (`WorkflowInstanceStartCoordinator.cs`, `GetTrustedWorkflowStartResultHandler.cs`).**

| Hâl | Kod | `start-result` |
|---|---|---|
| İlk çağrıda "onaylayacak kimse yok" | Kayıt ayrılmadan 400 döner (`:153-165`) | 404 |
| Yarım kalmış başlatmanın yinelenmesinde aynı ret | Kayıt bu nedenle kapatılır (`:313-331`) | Kalıcı 409 `WORKFLOW_START_NOT_COMPLETED` (`:49-63`; 404 yalnız kurtarmanın kapattığı kayıt içindir) |

Önceki kaydım bu ayrımı yazmamıştı; yazarın metni daha doğrudur.

**E-1, küçük:** 4.2 madde 2 "aynı anahtarla `start` **hep** 400 verir" diyor. Kapatılmış kayıt denetiminden (`:266`) önce olgu karşılaştırması gelir (`:240-255`). Şablonun yeni sürümü yayımlanmışsa yanıt 400 değil 409 olur; izin sonradan alınmışsa 403 olur. Öneri: "şablon sürümü ve izin değişmedikçe 400 verir". Çağıranın kendi süresiyle çıkma kuralı bu hâli zaten karşılar.

## Bulguların kapanışı

| Bulgu | Sonuç | Not |
|---|---|---|
| K-1 | Kapandı | Devir günlüğünün zorunlu olması doğru: kayıt kimliği gerçekten devrin yineleme anahtarından türer. Süre aşımı yükseltmesi de atama kaydını değiştirir (`RunWorkflowEscalationsHandler.cs:352`, `:376`), ama kısıtlı şablonda AC-10, AC-11 ve AC-28 bunu yasaklar; ek kural gerekmez |
| K-2 | Kapandı | Yeni şablon sürümü hâli de doğru |
| K-3 | Kapandı | E-1 |
| K-4 | Kapandı | Kalan 14 "Eski" cümlenin 14'ü de yazılan satırda |
| K-5 | Kapandı | İçteki boşluğun kendi sabotajı var |
| K-6 | Kapandı | 4 Ocak sınırı ve yedek yol yazıldı; onay dalı ana dalda değil, doğrulandı. Takvimin 437. satırı bu farkta değişmedi, takvim sahibince güncellenmeli |
| K-7 | Kapandı | Belirteç ucu bildirgeye değil kayıtlı kimliğe ve hakka bakıyor, doğrulandı. E-2 |
| K-8 | Kapandı | Eski cümle silindi |
| K-9 | Kapandı | Satır numaraları doğru |
| K-10 | Kapandı | AC-13 ve AC-37'ye sabotaj yazıldı |

**E-2, küçük:** MOD-0033 geri alma 4. adım "istek 403 alır" diyor. Yeni eklenen alıcı koddan kalkınca kayıtlı kimliğin alıcısı tanınmaz ve 403'e varmadan 409 dönebilir (`IssueServiceIdentityTokenHandler.cs:71-75`). Belirteç iki hâlde de verilmez. Öneri: "istek reddedilir (403 ya da 409)".

## Saat

Yeni toplamlar tutarlı: MOD-0033 3–5, MOD-0018 4–6, birlikte **7–11**. Plan hâlâ 6–9 yazıyor; güncellenmeli. Ö-1 12,5–20 kaldı.

## İncelenen dosyaların özetleri (sha256)

| Dosya | Özet |
|---|---|
| `o1-fu06-new-version-draft.md` | `c106590ea3614a859247d5b6920def4788301c119fa15c59a2fffe4214b79277` |
| `o3-pack-addendum-mod-0033.md` | `503d273ab7b89bc743f5335be2a08acb230afaa65fe680f445057007e548122a` |
| `o3-pack-addendum-mod-0018.md` | `b8c49ae97da3f77922fed346aaa9a69309b5072b533d75c4ec4cea2babd8d238` |
| `o3-service-pairs.md` | `b3f4616c95cbd30f9045dfa207d40d9b61ddecb3e61f2c3f4be10205a6cedaac` |
