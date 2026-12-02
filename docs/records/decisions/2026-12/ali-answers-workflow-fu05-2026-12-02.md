# Ali'nin cevapları — MOD-0023-FU05 (2026-12-02)

- **Kaynak:** Ali'nin Beste'ye mesajı (Beste sohbete aktardı, 2026-12-02), "main'den ölçüldü". XMC-001 soruları T-2, T-3, T-18, T-19.

| # | Konu | Ali'nin cevabı |
|---|---|---|
| X-1 (T-18) | MDM güvenilir tüketici bağı | Yasağa katılıyor, **kapsam genişler:** kalem etkinleştirmenin yanında GP, GSKU ve LSKU kimlik akışları da aynı sıkı kuralı kullanıyor (başlangıç görevi + tam durum değeri). FU05'te çok görevli tanımlar **MDM'nin bütün iş akışı şablonlarına** bağlanamaz. Gevşetme gerekirse ileride MDM'de ayrı iş. |
| X-2 (T-19) | TimeEntry / Tasks şablonları | Paralel ve rol adımlarının bu şablonlarda şimdilik **yasak** olması uygun; bugün her adımda tek görev açıldığı için mevcut kullanım etkilenmez. Kalıcı çözüm (örnek zaten iptalse geri çekmeyi başarı saymak) Ali'nin sonraki işlerinde. |
| X-3 (T-2, T-3) | (a) rol dizini ayrımı, (b) yönetici zinciri `:n` | **Onaylandı.** Auth'a yeni uç gerekmiyor: (a) Auth "rolde değil" ile hatayı zaten ayırıyor, yalnız Platform istemcisi değişir; (b) süreç içinde koltuk verisiyle çalışır. **Şart:** yöntemler varsayılan arayüz yöntemi ya da ayrı arayüz olarak eklenir; doğrudan soyut üye eklenirse mevcut test sahteleri derlenmez (`DocumentApprovalRouteTests` iki, `W5Fix2InternalDispatchMongoTests` bir). |
