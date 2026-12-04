# CT sahip kararları — 2026-12-04 (04) (Beste) — MOD-0143 DL-7 iş notu açık soruları

- **Tarih:** 2026-12-04. **Karar veren:** Beste, sohbette seçenekli yanıtlarla (AskUserQuestion). Bu kayıt kod izni değildir; kod iş notunun §0 kapılarıyla başlar (K-3: #486 main'de).
- **Kaynak:** `execution/domains/procurement/work-packs/WP-0143-DL7-segregation-of-duties-po-invoiceable.md` §6 (commit `c35b46c22`); paket `MOD-0143-invoice-capture-3-way-match.md` r8 (LF sha256 `b16dc0c3…`, `approvals.tsv:131`).

| # | Konu | Karar |
|---|---|---|
| UU-1 (WP §6 soru 3; paket §19 :384, AC-X10) | J-2 nedeniyle kırılan mevcut testler | **İzin.** `InvoiceMatchBackendTests` `:600` ve `:625` siparişi `Approved` olarak tohumlar (DL-6 AC-X5 kalıbı); testler silinmez, ölçtükleri davranış değişmez; yakalama işleyicisinin yapıcı çağrıları (`:57`, `:615`, `:642`) kullanıcı bağlamı için güncellenir. Her değişen test adı ve gerekçesi teslim raporuna yazılır. Paket metni değişmez (sha korunur); sapma bir sonraki paket revizyonunda kaydedilir. |
| UU-2 (soru 4; AC-X10) | Kuyruktaki çözme yolu | **Evet:** `INVOICE_SELF_RESOLUTION_FORBIDDEN` açıklayıcı metni hem Details sayfasında hem kuyruk listesindeki çözme yolunda (`index.js:146`) gösterilir; 403'te önce kod eşlemesine bakılır. Dosya paket kapsamında. |
| UU-3 (soru 2; L-2, H-3) | Başlangıç sayımı | **Ortak geliştirme veritabanında, salt okunur.** Ajan yalnız okuma sorgusu koşar, sayıları rapora yazar; sıfırdan farklı çıkarsa kayıtlara dokunmaz, Beste'ye sorar (soru 7 açık kalır). Bağlantı bilgisi yazdırılmaz ve commit edilmez. |

Açık kalanlar: soru 1 (#486 birleşmesi — Ali), soru 7 (sayım sıfırdan farklıysa akıbet — Beste, TBD), soru 8 (sipariş kilidi / yarış sınırı — Beste + MOD-0141 sahibi, TBD).
