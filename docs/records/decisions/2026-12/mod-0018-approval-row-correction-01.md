# Auth onay satırları — düzeltme kaydı 01

- **Kaynak:** CT · Auth (Yetki kulesi).
- **Söz:** «Evet, yaz» — sahibin bu sohbette doğrudan yazdığı sözdür (2026-12-02).
- **Kişi adı:** Yazılmaz; sahip = MOD-0018 sahibi.

## Ne oldu

PR #468 main'e birleşti (2026-12-02, `333e8841f`). Ardından `pack_approval.py check` main okumasıyla (sıkı) koşuldu. Dört pakette
sonuç "onay geçersiz" çıktı (çıkış 1):

| approvals.tsv satırı | Paket | Sürüm (sha256) | Özgün söz |
|---|---|---|---|
| 134 | MOD-0018-FU29 | `df0565f4…` | onayla · 2026-11-06 14:22 |
| 135 | MOD-0018-FU31 | `07db3711…` | onayla · 2026-11-16 11:25 |
| 136 | MOD-0033-FU03 | `ad07e820…` | onayla · 2026-11-30 16:44 |
| 137 | MOD-0018-FU32 | `26dbfecb…` | onayla · 2026-11-30 16:55 |

- **Engel metni (FU03):** "insan adımı yok: PR #468'yi açan satırın yazarı değil (açan gmg-erp = K3, satırın yazarı @k3)".
- **Neden:**
  - CT, `row --author` değerine hesap adı yerine kişi kodunu (`K3`) yazdı. Araç bu değeri reddetmedi. İnceleme satırı kişi kodu ister, onay satırı ise hesap adı ister.
  - Kişi kodu hesap adı olarak çözülemedi. Hesap adı olarak okunsa bile yazan, onaylayanla (GMG-ERP = K3) aynı kişi olurdu.
  - S-115 F-5'e göre PR'ı açan, satırın yazarı olmalıdır.
- **Çalışan emsal:** MOD-0360-FU01, approvals.tsv 93 ve 112. Yazan `bestepullukcu-alt`, onaylayan `GMG-ERP`. PR'ı yazan açar, başka bir kişi birleştirir.

## Düzeltme

- **Yeni satırlar:** Dört pakete append-only düzeltme satırı eklendi; eski satırlar silinmez ve değiştirilmez.
  - Paket sürümü aynıdır.
  - Onay kartı özeti aynıdır: `row --deferred` dört kartı da eski satırlarla birebir üretti.
  - Onaylayan (`GMG-ERP`) ve onay tarihi aynıdır.
  - Yazan `bestepullukcu-alt` olarak yazıldı.
  - Not hücresi özgün sözü taşır; sonuna düzeltmenin nedeni eklendi.
- **Emsal:** MDM `2c7301cd4` (aynı onay, düzeltme satırı).
- **İnsan adımı:**
  - Satırları taşıyan PR'ı `bestepullukcu-alt` açar.
  - PR'ı başka bir kişi birleştirir. Bu kişi listede yüksek risk = evet olmalıdır.
  - Ardından sıkı okuma yeniden koşulur.

## Kapsam

- Bu söz yalnız düzeltme satırlarını kapsar. Yeni bir onay, paket değişikliği ya da kod izni değildir.
- MOD-0018-FU31'in kodu #468 ile main'dedir; bu düzeltme o kodu değiştirmez.
- FU03 ve FU32 kodu, sıkı okuma geçene kadar dağıtılmaz.

## Araç önerisi

`row` komutu, `--author` ve `--approver` değerini onaylayıcı listesinde hesap adı olarak doğrulasın. HIGH riskte yazanla
onaylayanın aynı kişi olmasını da satır yazılırken reddetsin.

Bu kayıt commit'ten sonra değiştirilmez.
