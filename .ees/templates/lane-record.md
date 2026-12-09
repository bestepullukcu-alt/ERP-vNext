# Şablon — takım kaydının girdi örnekleri

Kim kullanır: takım sohbeti. Biçim ve kurallar takım komutundadır ("Kayıt girdileri"): `takım: · <tür> · YYYY-AA-GG SS:DD ·
<metin>`, en çok 200 karakter, yalnız ekleme, yazmadan önce ölçme. Örnekler MOD-0220 içindir; FU01, G-02, G-03, kimlik ve
özet değerleri uydurmadır.

- `takım: · cevap · 2026-11-26 09:05 · "evet" · G-02'nin sözüyle`
- `takım: · durum · 2026-11-26 09:05 · sohbet açıldı, G-02 yazıyor (sahip: hayır), ek iş, ilk iş karşılaştırma tablosu`
- `takım: · durum · 2026-11-26 09:05 · sohbet açıldı (INBOX açtı, isteyen G-02), ek iş, ilk iş karşılaştırma tablosu` (INBOX açtıysa `cevap` yok)
- `takım: · soru · 2026-11-26 10:10 · paket yazarının 5 sorusu soruldu`
- `takım: · cevap · 2026-11-26 10:14 · S4: B (teknik ek) · G-02'nin sözüyle, kutuda`
- `takım: · soru · 2026-11-26 09:40 · kime: G-03 · Legal Entity silinince bağlı örgüt birimine ne olur?`
- `takım: · onay bekliyor · 2026-11-26 14:10 · MOD-0220-FU01 @ a1b2c3d, ön uygunluk 0 engel 2 not, riskli değil`
- `takım: · durum · 2026-11-26 14:31 · MOD-0220-FU01 @ a1b2c3d onaylandı; onaya bağlı kısmın özeti 3f2a…` (64 karakterin tamamı; 160 karakter)
- `takım: · durum · 2026-11-26 14:33 · künyeye status: ready-for-dev yazıldı, kayıtlı değişiklik b4c5d6e`
- `takım: · cevap · 2026-11-29 11:00 · süreç mühendisliği, sahibin yapıştırdığı: "Sonuç: UYGUN" · tamamı karar dosyasında`
- `takım: · bitti · 2026-11-27 16:20 · DL-1 teslime hazır: birleşik testler 48/48 yeşil, AC-1…AC-3 teste bağlı, kabulünüz bekleniyor`
- `takım: · istek · 2026-11-27 17:00 · takım kartı için öneri: <tek cümle> · karar düzenin sahibinin`
- `takım: · durum · 2026-11-27 16:40 · DL-1 ölçüm: 42 dk · 310 bin token · standart · 3 dokunuş · +412/−37 · denetim 2/2/0 · uyarı 1: toplam token`
- `takım: · durum · 2026-12-01 09:10 · devir alındı; G-02 yazıyor, DL-2 sürüyor`
- `takım: · kapandı · 2026-12-04 17:30 · MOD-0220 kapandı; son dilim 7c8d9e0; belgeler 6/6`
- `kanca: · bekliyor · 2026-11-27 14:10 · izin penceresi` — takım yazmaz: araç izin penceresinde ya da soru kutusunda bekleyince bekleme kancası
  ekler (`scripts/ees/wait_hook.py`). Durum satırıdır, karar ya da onay değildir; takımın sonraki girdisi beklemenin
  bittiğini gösterir.
