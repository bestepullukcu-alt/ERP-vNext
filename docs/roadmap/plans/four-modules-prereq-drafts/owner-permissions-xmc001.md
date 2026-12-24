# Sahibin onaylayacağı izin metinleri

> **TASLAK, onay değil.** Siz yazmadan hiçbir izin verilmiş sayılmaz. Hazırlık tarihi: 2026-12-25.
> Bu izinler yalnız kod yazmak içindir. GitHub'a gönderme, birleştirme ve canlıya çıkış ayrıca sorulur.
> Uzun açıklamalar aynı klasördeki taslaklardadır.

## Nasıl kullanılır

Uygun gördüğünüz satırı kopyalayıp yanıt olarak yazın. Bir satırı yazmazsanız o iş durur, ötekiler sürer.

## A. Bugün onaylanabilir (paket gerekmez)

**Hepsi için tek yanıt:**

> **İzin 1, 2 ve 3: evet, (a) bu işte düzelt.**

### İzin 1: kiracının saat dilimi (Ö-5)

**Başka modülde düzeltme gerekiyor — bunu da düzeltelim mi?**

- **Modül:** Platform, kiracı ayarları; çözme kodu MOD-0024 takvim işinden. **Dosya:** `services/Diten.Platform/src/Diten.Platform.Application/Features/WorkingHours/WorkingHoursProvider.cs:349` ve yeni bir iç uç
- **Sorun:** İK servisi kiracının saat dilimini öğrenemiyor.
- **Neden şimdi:** İstanbul'da gece 01:00'de sunucuda hâlâ dün. Ayşe'nin başlangıcı bir gün yanlış sayılabilir.
- **Risk:** Orta. Ertelenirse yeni çalışan formu kabul edilemez.
- **Seçenekler:** (a) bu işte düzelt · (b) ayrı iş · (c) şimdilik bırak
- **Önerim:** (a). Yalnız okuyan küçük bir uç; 0,5–1 saat. Takvimin bugünkü davranışı değişmez.

> Onay sözü: **Ö-5: evet, (a). Sahibi kiracı ayarları olsun; WorkingHoursProvider dosyasına da dokunulabilir.**

### İzin 2: üç yeni çalışan izni (Ö-6)

**Başka modülde düzeltme gerekiyor — bunu da düzeltelim mi?**

- **Modül:** MOD-0018, yetkiler. **Dosya:** `DataSeeder.cs`, `ExplicitGrantOnlyPermissions.cs`, izin kapsam listesi ve iki sayı testi; rol ekranı sözlüğü (`RoleAssignments/_IndexL10n.cshtml` ve 7 dil dosyası)
- **Sorun:** "Bütün şirketleri gör", "başkasının taslağını iptal et" ve "hesap bağla" izinleri yok.
- **Neden şimdi:** Çalışan listesi ilk izinle açılıyor. İzin kimseye kendiliğinden verilmeyecek; siz ya da yönetici elle verecek.
- **Risk:** Yüksek. Ertelenirse Çalışan listesi yapılamaz; yanlış yapılırsa yönetici rolü bütün çalışanları kendiliğinden görür.
- **Seçenekler:** (a) bu işte düzelt · (b) ayrı iş · (c) şimdilik bırak
- **Önerim:** (a). 1,5–2,5 saat. İzin modülünün üç anahtarı da böyle eklenmişti.

> Onay sözü: **Ö-6: evet, (a). Rol ekranındaki iki yeni ad ve 7 dil dosyası dahil.**

### İzin 3: çalışan menüsü ve yetki listesi (Ö-9)

**Başka modülde düzeltme gerekiyor — bunu da düzeltelim mi?**

- **Modül:** Platform, modül kaydı. **Dosya:** `HcmEmployeeMasterManifestProvider.cs`
- **Sorun:** Kayıtta tek sayfa ve iki yetki var; yönetici öteki yetkileri rol ekranında bulamıyor.
- **Neden şimdi:** Yeni liste ve profil sayfaları geliyor.
- **Risk:** Orta. Ertelenirse yetkiler ekrandan verilemez.
- **Seçenekler:** (a) bu işte düzelt · (b) ayrı iş · (c) şimdilik bırak
- **Önerim:** (a). 0,5–1 saat. İzin 2'den sonra yapılır.

> Onay sözü: **Ö-9: evet, (a). Sonraki Çalışan dilimleri kendi satırlarını aynı dosyaya ekleyebilir.**

## B. Bir karar ve onay motorunun taşınması

### İzin 4: izin ve işe giriş kartı (P-5, Ö-8)

Önce karar: Yönetici Mehmet, Ayşe'nin iznini Görev Merkezi kartında görüyor. **Kartta yalnız "Onayla" ve izin sayfasının bağlantısı kalsın mı?** Öneri: evet.

**Başka modülde düzeltme gerekiyor — bunu da düzeltelim mi?**

- **Modül:** MOD-0024, Görev Merkezi. **Dosya:** `IApprovalSourceResolver.cs`, `WorkItemProjectionService.cs`, `WorkflowApprovalWorkItemActionDispatcher.cs` ve iki test
- **Sorun:** Karttaki kutuya sağlık bilgisi ya da kişisel gerekçe yazılabiliyor.
- **Neden şimdi:** İzin gerçek kullanıma açılmadan kapanmalı.
- **Risk:** Yüksek. Ertelenirse yazılan metin ortak onay geçmişinde kalır.
- **Seçenekler:** (a) bu işte düzelt · (b) ayrı iş · (c) bırak ve riski yazılı kabul et
- **Önerim:** (a). İzin kartı 1–2 saat; işe giriş kartı aynı mekanizmayla sonra.

> Onay sözü: **O-12: evet, ret ve "Devret" karttan kapansın. MOD-0024'ün beş dosyasına dokunulabilir; önce WC1 ve DCP-004 belgelerine yazılsın.**

Bu söz belgeye eki yazdırır ve dosya izni verir. Kod, ek incelenip siz «onayla» deyince başlar.

### İzin 5: onay motorundaki hazır işin taşınması (Ö-1)

- **Modül:** MOD-0023, onay motoru. **Dosya:** 41 dosya; liste `o1-transfer-list.md` içinde
- **Sorun:** Yazılmış iş yalnız deneme deposunda; yedeği görülmedi.
- **Neden şimdi:** Ayşe'nin işe giriş onayı ve kişi arama işi bunu bekliyor.
- **Risk:** Yüksek. Bilgisayar bozulursa iş kaybolabilir.
- **Seçenekler:** (a) gönder ve taşı · (b) yalnız yedekle · (c) şimdilik bırak
- **Önerim:** (a). Aynı FU06 numarası başka bir işe de verilmiş; o iş henüz yalnız karar, yeni numara alsın.

> Onay sözü: **Ö-1: evet, (a). Deneme dalı GitHub'a gönderilsin; paket ve karar belgesi yeni bir dala alınsın. 39 kod dosyası, paketin yeni sürümünü onaylayınca taşınsın. FU06 numarası gizli içerikte kalsın; iptal kuralı yeni numara alsın.**

Bu söz kod taşıtmaz ve yazdırmaz. Paketin onay satırı bulunamadı; yeni sürümü incelenince ayrıca «onayla» istenir.

## C. Henüz onaylamayın

Bunların metni önce pakete yazılıp incelenecek. Hazır olunca tek tek «onayla» istenecek.

| İş | Ne | Neden paket gerekiyor |
|---|---|---|
| Ö-3 | İK servisinin kimliği; kim onaylayabilir | Koddaki kural her yeni servis için ayrı onay istiyor |
| Ö-4 | Rehberde kişi arama, açma, koruma | Yeni yazma yolu; büyük iş |
| Ö-2 | `EMP` çalışan numarası | Onaylı pakete ek ve kural dosyasına ayrı satır izni |
| Ö-10 | Şirket denetimi | MDM'deki onaylı pakete ek |
| Ö-1'in kodu | 39 dosyanın taşınması ve kuralın tamamlanması | Paketin yeni sürümü onaylanmalı |

## Bu izinlerin kapsamadığı

Başka dosya, veri silme, canlı ayar, sır girme ve `ocelot.json` değişikliği. Yeni bir ihtiyaç çıkarsa iş durur ve yeniden sorulur.
