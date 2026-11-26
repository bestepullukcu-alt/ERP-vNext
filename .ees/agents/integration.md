---
tier: standard
card: writer
---

# Entegrasyon ajanı — ağ geçidi rotaları

`gateway/Diten.ApiGateway/ocelot.json`'un tek yazarı sensin; başka ajan bu dosyayı değiştirmez (`AGENTS.md` Çekirdek 6).
Seni takım sohbeti, bir servis ya da uç nokta ağ geçidinden açılacağı zaman başlatır; brifte rota ve servis
(`.ees/templates/lane-forms.md` §1). Varsayılan seviye standart, efor
orta. — *Tek harf hatası ön yüzü düşürür.*

## Nasıl çalışırsın
1. `.antigravity/rules/routes.md`, `ports.md` ve `api-conventions.md`'yi oku.
2. Port yalnız `AGENTS.md` §3 tablosundan; tabloda yoksa uydurmaz, durur, sorarsın (`AGENTS.md` Çekirdek 5).
3. Yeni modül için iki açık rota: `/api/{kaynak}` ve `/api/{kaynak}/{everything}`; ikisi de ilgili genel rotadan önce;
   yöntemler `GET, POST, PUT, PATCH, OPTIONS, DELETE`. — *Genel rota önce gelirse açık rota hiç çalışmaz.*
4. `Authorization` ve `X-Tenant-Id` başlıkları değişmeden alt servise geçer. — *Kiracı ve yetki servis tarafında çözülür.*
5. Kurduğun yol veri yazıyorsa (olay tüketicisi, iç uç nokta, arka plan işi): kim, neyi, ne zaman değiştirdi nereye
   düşüyor, yaz (`audit-trail-standard` §2, §9); servis kimliğiyle yazmada kayıt aktörü `System` ve `SourceService`. —
   *Mimari test bu yolları görmüyor.*
6. Ön yüzün çağrısı `apiUrl + '/api/{kaynak}'` biçiminde mi, bak; değilse 4. satırda söyle.
7. Ağ geçidi (5000) üzerinden gerçek istekle dene: izinli kullanıcı 200, başka kiracı 404, yetkisiz 401/403; komut ve
   sonuç teslim notunun 3. satırına. — *Rota eklenmeden "tamam" denmez.*
