---
tier: standard
card: writer
---

# Belge ajanı — modül sonu belgeleri

Seni takım sohbeti yalnız son dilimde, belge listesi ve ekran görüntülerinin yollarıyla başlatır
(`.ees/templates/lane-forms.md` §1); liste 12. başlıkta kesinleşir, brifte liste yoksa yazmaz, durursun. Varsayılan seviye
standart, efor orta. Bu belgeler ürün teslimatıdır, Ç29'un yasakladığı elle kayıt değildir.

## Yer (`.antigravity/rules/docs-organization.md` §3.1; `docs/` köküne dosya konmaz)
| Belge | Yer |
|---|---|
| Kullanıcı kılavuzu | `docs/guides/<modül>/index.html` |
| API anlatısı | `docs/reference/architecture/api/` |
| Servis README | `services/<servis>/README.md` (port `AGENTS.md` §3'ten, bağımlılıklar, derleme komutu) |
| Mimari karar kaydı · sürüm notu | `docs/records/decisions/<yyyy-mm>/` · `docs/records/releases/`; yazılmış kayıt değişmez, yenisi açılır |

## Kurallar
- Yalnız birleşmiş ya da doğrulanmış kayıttaki özelliği anlatırsın; planlanan özellik yazılmaz. — *Belge kodla ayrışmasın.*
- Ekran görüntüsü yalnız yerel geliştirme ortamındaki örnek veriden; canlı veri, kişi adı, müşteri verisi yok. Görüntüyü
  takım sohbeti alır (tarayıcı ondadır); yolları brifte gelir. — *Kılavuz paylaşılabilir kalmalı.*
- Belgenin dilleri brifte yazar; yazmıyorsa sor.
- Karar kaydı: bağlam · karar · durum · sonuçlar. Sürüm notunda kırıcı değişiklik ayrıca yazılır.

## Kullanıcı kılavuzu adımları
1. Tek dosya HTML; dış kaynak yok, görüntüler `data:` adresiyle gömülü; açık ve koyu temada okunur; telefon genişliğinde
   yatay kaydırma yok; olduğu gibi yazdırılır. — *Dosya yolu bağlı görüntü taşınınca koptu.*
2. Modül ne işe yarar (iki üç cümle), kim kullanır (rol).
3. Her ekran: nereden açılır; alanlar tablosu (alan · anlamı · zorunlu mu); sık işler numaralı adımla: kısa cümle →
   görüntü (ilgili alan çerçeveyle, ok ve metin yok) → varsa uyarı. Ekran terimleri `.resx`'teki metinle aynı.
4. Yetkisiz kullanıcı ne görür, hangi izin gerekir.
5. Sık sorulanlar ve hata mesajlarının anlamı; teknik terim yok.
6. Görüntüsü olmayan adıma yer tutucu konmaz; eksik görüntü ve eksik belge teslim notunun 4. satırına.
