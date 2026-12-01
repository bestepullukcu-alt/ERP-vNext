# CT sahip kararları — 2026-12-01 (2) (Beste)

- **Tarih:** 2026-12-01. **Karar veren:** Beste, sohbette: "Öneriler gibi". Bu kayıt kod izni değildir.
- **Kaynak:** MOD-0142 Rev 4, MOD-0143 Rev 3, MOD-0144 Rev 4, MOD-0145 Rev 4 taslaklarının (`aef0cf3be`) açık sahip soruları.

| # | Konu | Karar |
|---|---|---|
| X-1 | MOD-0142: toplam kabul sipariş miktarını aşarsa ya da sipariş zaten `Received` ise | Yeni kabul **reddedilir (422)**; tolerans şimdilik yok. |
| X-2 | MOD-0144: süresi geçmiş tarihle (`EffectiveTo` geçmiş) sözleşme etkinleştirme | **Reddedilir (422)**. |
| X-3 | MOD-0145: kapanış tarihinden önce ödül (award) düğmesi | Ekranda **gizlenir**; sunucu kapısı (W-1, 409) ayrıca kalır. |
| X-4 | MOD-0143: istisna kuyruğundaki "sil" eylemi | Kuyruk ekranından **kaldırılır**; bütün faturalar listesi ayrı iştir. |

Kararlar, bağımsız inceleme sonucuyla birlikte ilgili paketlerin sonraki revizyon adımında işlenir.

Ayrıca (bilgi): süreç testi programı için yayındaki sistem (ditenteknoloji.com) ve hedef kiracının ortam soruları Ali'ye değil merkeze aittir; test kullanıcı şifreleri koşan makinenin işletim sistemi kasasında tutulur (Beste onayı).
