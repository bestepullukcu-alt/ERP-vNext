# Şablon — kuleyi uyandırma notu

Kim kullanır: planlama sohbeti. Amaç: sahip "geçerli" dedikten sonra haberi kuleye kendisi taşımasın. Not yalnız haberdir: onay,
teyit ya da sahibin sözü değildir; kule teyidi sahibe yine kendisi sorar (kule komutu "Geçerlilik").

1. **Ne zaman.** `bitti` (geçerlilik) girdileri yazılınca, aynı turda. Açılışta da, ilk mesajdan önce: kendi kaydında
   (`lanes/plan.md`) `bitti · geçerli` girdisi olan bir belge için o kayıtta ne kulenin `teyit` girdisi (kule onu da bu dosyaya
   yazar: `kule: · teyit · …`) ne de `kule uyandırıldı` girdisi varsa.
2. **Kimi.** Bu deponun klasöründe açık duran (arşivde olmayan), adı tam `DTN-EES-CT` olan sohbet; `list_sessions` ile bulunur
   (`limit` 100). Tam bir tane olmalı: hiç yoksa ya da birden çoksa not gönderilmez.
3. **Nasıl.** `SendMessage` (alıcı: o sohbetin `local_…` kimliği) ya da `send_message`. Araç yoksa, izin verilmezse ya da not
   teslim edilmezse bir daha denenmez.
4. **Ne.** Tek satır; yalnız belge adı ve sürümü. Yorum, istek, karar ya da "sahip şunu dedi" yazılmaz:
   `plan: · uyandırma · <YYYY-AA-GG SS:DD> · geçerli girdisi yazıldı, teyit bekliyor: <mvp>/<ad> sürüm N, <mvp>/<ad> sürüm N · kaydı okuyun`
5. **Kayıt.** Not gittiyse `durum` girdisi: `kule uyandırıldı · <belgeler>`. Gitmediyse `durum` girdisi: `kule uyandırılamadı ·
   <neden>` ve sahibe tek cümle: "Kuleyi uyandıramadım; kule sohbetine kısa bir söz yazmanız yeterli."
6. **Sahibe.** Not gittiyse mesajda tek cümle: "Kuleyi uyandırdım; teyit sorusu kule sohbetinde sizi bekliyor."
7. **Sınır.** Oturum araçları yalnız bu not için kullanılır: başka sohbete mesaj gönderilmez, başka sohbetlerin yazışması okunmaz,
   aranmaz. Kuleden cevap beklenmez.
