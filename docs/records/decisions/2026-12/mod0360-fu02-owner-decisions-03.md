# MOD-0360-FU02 — sahip kararları 03 (r7: döndürme sonrası hata telafisi dilimi)

Bu bir ek kayıttır. Kayıt 01 ve 02 değiştirilmez.

- **Kaynak:** CT · Auth (Yetki kulesi).
- **Söz:** Sahip bu sözü CT · Auth sohbetinde doğrudan yazmadı. CT · Destek ve koordinasyon sohbeti sözü tırnak içinde aktardı (2026-12-25).
- **Kişi adı:** Yazılmaz; sahip = MOD-0360 sahibi (paket künyesi `owner`).
- **Paket sürümü (karar anında):** r6, sha256 `0104ee597714083cb26e132a35ec0a7d52a8f56b4580c14ab73bb0d070f1050d`.
- **Neden soruldu:** PR #574'ün (DL-1, uç `9283c3e04`) ikinci onaylayanının güvenlik notu: `RefreshTokenCommandHandler.cs:282`
  eski anahtarı `rotated` yapar; ardından (`:288-331`) bir okuma ya da yazım hata verirse istek 500 döner, yeni anahtar istemciye
  ulaşmaz, eski anahtarla yeniden deneme `:87-92`'de hırsızlık sayılır ve kullanıcının bütün oturumları kapanır. CT · Auth kodu
  `9283c3e04`'te okuyarak doğruladı (çalıştırılmadı): `:306` `CreateAsync` ve koruma içindeki kullanıcı okuması BL-529'dan beri,
  `IssuedSessionGuard.cs:112` `FindBlockingAsync` ile ret dalındaki `:72` / `:79` / `:83` çağrıları FU02 DL-1 ile yeni hata noktalarıdır.

## Karar

| # | Karar | Söz (aktarılan) | Nerede | Zaman |
|---|---|---|---|---|
| 3 | MOD-0360-FU02 paketine r7 ile ayrı küçük bir dilim eklenir. Dilim CT · Auth'un A seçeneğidir: döndürmeden sonra (`:288-331`) hata çıkarsa telafi yapılır — eski anahtarın nedeni koşullu yazımla "hırsızlık değil" bir nedene çevrilir (ör. `rotation-incomplete`), yeni anahtar kapatılır, istek 503 döner, yeniden deneme 401 `AUTH_SESSION_ENDED` alır, öbür oturumlara dokunulmaz. B (döndürmeyi geri alma) ve C (yeniden kullanım payı) yok. Test ve sabotaj CT önerisindeki gibi; `:306` `CreateAsync` ve `IssuedSessionGuard.cs:83` `UpdateAsync` hata vektörleri dahil. | «Evet, dilim eklensin» | CT · Destek sohbeti (aktarılan) | 2026-12-25 |

## Soru nasıl soruldu (CT · Destek'in aktardığı biçimde)

- **Soru:** "Oturum kapatma düzeltmesi için FU02 paketine küçük bir dilim eklensin mi?"

## Kapsam sınırları (aktarılan)

- Sıra: (1) paketi `module-pack-author` yazar; (2) bağımsız inceleme (SOP §20.4); (3) HIGH onay isteği, onaylayan Beste.
- Kod yok. Dilimin kodu #574 main'e girdikten ve paket onaylandıktan sonra, canlıya geçişten önce yazılır.
- Commit yalnız yerel CT dalında; push ve PR yok.
- r7'ye bilgi notu (ikinci onaylayanın notu): canlıya geçerken bütün Auth örnekleri birlikte güncellenir ve Platform denetim iç
  anahtarı tanımlı olmalıdır.
- Bu söz paket onayı değildir; onay ayrı satırla (CT-APR-01) ve onaylayanın kendi sözüyle verilir.
