# Ö-5, Ö-6, Ö-9: üç küçük iş

> **TASLAK, onay değil.** Kod izni vermez. Hazırlık tarihi: 2026-12-25. Kod ve belgeler okundu, hiçbir şey çalıştırılmadı.
> Saatler ajan süresidir ve tahmindir. **[öneri]** yazan adlar kesin değildir.

## Paket mi, izin mi?

**Üçüne de başka modül izni (XMC-001) yeter; ayrı paket gerekmez.** Dayanak:

| Kural | Ne diyor | Sonuç |
|---|---|---|
| `AGENTS.md` §10 | "Yeni bir modül veya **büyük** bir feature'ın kodu module pack olmadan yazılamaz" | Üç iş de yeni modül ya da büyük özellik değil |
| XMC-001 §1 | Kapsam dışındaki modülde düzeltme gerekirse dur ve sor | İzin gerekir |
| XMC-001 §2 | Başka modülün üretim kodu, izin profili ve manifesti "başka modül"dür | Üçü de bu tanıma girer |
| XMC-001 §3 | Yalnız ekleme olan kayıt satırı, **iş metni izin veriyorsa** sorulmadan yapılabilir | Ö-9 buna yakın; ama yeni izin adı ekrana çıkacağı için yine sorulur |
| Emsal | İzin modülünün üç anahtarı pakete değil sahip iznine dayanarak eklendi (`5bdf42fa4`) | Ö-6 aynı yol |

"Büyük" sözünün sayısal sınırı kuralda yok; bu bir yorumdur. Ö-5 yeni bir **uç** açtığı için sınıra en yakın olandır, bu yüzden sahibe açıkça sorulur.

---

## Ö-5. Kiracının saat dilimi

**Ne ve neden.** Sunucu saati UTC'dir. İstanbul'da 5 Ocak 01:00 iken sunucuda hâlâ 4 Ocak'tır. İK servisi "bugün"ü kiracının saatine göre bilmezse
Ayşe'nin başlangıcını bir gün yanlış sayar.

**Ölçülen durum.** Saat dilimi `WorkingHoursProvider.ResolveTimeZone` içinde çözülüyor: kiracı ayarı, sonra kiracı varsayılanı, sonra UTC. Yöntem dışarı kapalı.
Aynı sınıf kiracıyı okuyamazsa **sessizce UTC** kullanıyor. İK servisi ise "okunamıyorsa işlem yapma" diyor. Yeni uç bu sessiz yolu **kullanmamalı**.

**Sözleşme** [öneri]: `GET /api/internal/tenants/{tenantId}/time-zone`, `X-Internal-Api-Key` ile. Emsal: `InternalTenantLoginSettingsController`.

- 200: `{ "tenantId": "…", "timeZoneId": "Europe/Istanbul", "source": "setting" }`; `source`: `setting`, `default` ya da `utc-fallback`.
- 401 anahtar yok ya da yanlış; 404 kiracı yok; 503 kiracı okunamadı.

**Dosyalar** (`services/Diten.Platform/src/`): yeni iç denetleyici; yeni sorgu ve işleyicisi; çözme kuralı küçük ortak bir sınıfa alınır ve `WorkingHoursProvider.cs`
onu çağırır (davranışı aynı kalır). Test dosyaları.

**Kiracı ve yetki.** Yalnız istenen kiracının saat dilimi döner; başka ayar dönmez. Gateway'e açılmaz. Yazma yok, denetim satırı gerekmez.

**Kabul.** (1) Ayar varsa ayar, yoksa varsayılan, o da yoksa UTC döner ve `source` doğrudur. (2) Bozuk ayar sıradakine düşer. (3) Kiracı okunamazsa 503; UTC dönmez.
(4) Anahtarsız istek 401. (5) Çalışma saati testleri değişmeden geçer.

**Sabotaj.** Okuma hatasında UTC döndürülür: 3 kırılır. Sıra ters çevrilir: 1 kırılır. Anahtar denetimi kaldırılır: 4 kırılır.

**Saat:** 0,5–1 (paketle aynı). **Bekleyen:** Çalışan DL-3, DL-4, DL-5, DL-6.

---

## Ö-6. Üç yeni çalışan izni

**Ne ve neden.** "Bütün şirketlerin çalışanlarını gör" yetkisi kimseye kendiliğinden verilmemeli. Örnek: kiracı yöneticisi Can, biri ona bilerek vermedikçe Ayşe'nin kaydını görmez.

| Anahtar | Ne açar |
|---|---|
| `mod0251.employee.read-tenant-wide` | Bütün şirketlerde çalışma |
| `mod0251.employee.cancel-any-draft` | Başkasının taslağını nedenle iptal |
| `mod0251.employee.link-account` | Çalışana hesap bağlama |

**Sözleşme.** Uç yok. Üç anahtar kataloğa kiracı kapsamıyla girer ve "yalnız elle verilir" listesine alınır. Hiçbir hazır role ve şablona yazılmaz.

**Dosyalar** (kök `services/Diten.AuthService/`, aksi yazılmadıkça)

- `src/Diten.AuthService.Persistence/Seed/DataSeeder.cs` ve `src/Diten.AuthService.Domain/Authorization/ExplicitGrantOnlyPermissions.cs`
- `permission-scope-baseline.csv` (üç satır) ve listedeki sayıyı sabit yazan iki test: `SupplierPortalExplicitGrantPermissionTests.cs`, `AccountKindTests.cs`
- **Çalışan paketinde yazmayan parça:** rol ekranında iki yeni eylemin adı. `cancel-any-draft` ve `link-account` sözlükte yok (`read-tenant-wide` var).
  `role-assignments-label-ledger.test.js` bu yüzden kırılır. Eklenecek yer: `frontend/Diten.Web/Views/Governance/RoleAssignments/_IndexL10n.cshtml` ve 7 dil dosyası.

**Kiracı ve yetki.** Anahtar yalnız kiracı rolüne verilir. Modül açılışındaki toplu verme yolları bu listeyi atlar; bu, testle gösterilir.

**Kabul.** (1) Üç anahtar katalogda, kiracı kapsamında. (2) Yeni kiracıda ve modül yeniden açıldığında Admin üçünü de **almaz**.
(3) Yönetici elle verebilir, geri alabilir. (4) Rol ekranında üçü 7 dilde sözcükle görünür. (5) Var olan 14 anahtarın dağılımı aynıdır.

**Sabotaj.** Bir anahtar listeden çıkarılır: 2 kırılır. Bir dilden sözcük silinir: 4 kırılır.

**Çakışma.** MOD-0018-FU33 aynı dosyada sayıyı 15'ten 17'ye çıkarır; ana dalda değil, kodu yazılmamış. Bizimki 15'ten 18'e çıkarır.
Son sayı birleştirme anında ölçülür (18 ya da 20). Rol sözlüğüne Toplantı OC-01 de dokunur; ikisi aynı anda yazılmaz.

**Saat:** 1,5–2,5 (pakette 1–2; fark 7 dildeki iki ad). **Bekleyen:** Çalışan DL-2, DL-3, DL-8.

---

## Ö-9. Menü ve izin listesi

**Ne ve neden.** Rol ekranı bir modülün yetkilerini manifestinden okur. Bugün yalnız "görme" ve "taslak açma" yazılı; yönetici ötekileri orada bulamaz.

**Ölçülen durum.** `HcmEmployeeMasterManifestProvider.cs`: tek sayfa (`EMPLOYEE_MASTER`, `/HCM/Employees`, izin `view`) ve tek eylem (`CREATE_DRAFT`).
Liste ucu ise `search` ister; yalnız `view` taşıyan kişi menüyü görür ama liste açılmaz.

**Sözleşme** [öneri]. Her satır, onu kullanan dilimle birlikte eklenir. Ucu olmayan yetki ekranda gösterilmez.

| Eklenir | Kayıt | İzin (`mod0251.employee.` ile) |
|---|---|---|
| DL-2 | Sayfa izni | `view` yerine `search` |
| DL-2 | Profil sayfası, menüde görünmez | `view` |
| DL-2 | Eylemler | `view_sensitive`, `view_status_history`, `read-tenant-wide` |
| DL-3 | Eylem | `cancel-any-draft` |
| DL-4, DL-5 | Eylemler | `submit`, `approve` |
| DL-6, DL-8 | Eylemler | `change_status`, `link-account` |

**Dosya:** yalnız `services/Diten.Platform/src/Diten.Platform.Application/Features/HumanCapital/SelfRegistration/HcmEmployeeMasterManifestProvider.cs` ve testi. Menü adının 7 dili var.

**Kiracı ve yetki.** Modül lisanslı kalır (`IsBaseline: false`). **Ö-6 mutlaka önce girer;** yoksa yeni anahtarlar modül açılışında Admin'e verilir.

**Kabul.** (1) Manifestteki her izin bir uçta gerçekten kullanılır. (2) Yalnız `view` taşıyan kişi listeyi menüde görmez. (3) Modül hakkı olmayan kiracıda menü yoktur.
(4) Kayıttan sonra Admin üç yeni anahtarı almaz.

**Sabotaj.** Uçta olmayan bir anahtar manifeste yazılır: 1 kırılır. Ö-6 listesi boşaltılır: 4 kırılır.

**Saat:** 0,5–1 (paketle aynı); sonraki dilimlerin satırları kendi dilimlerinin saatindedir. **Bekleyen:** Çalışan DL-2.

---

## Kimlik ve keşif

- Yeni kimlik istenmez. Ö-5 için sonradan paket istenirse: **ID: ayrılacak**.
- `--discover "tenant time zone service read"`: çıkış 0, eşleşme yok. Rapor `731b7f9898f1…`
- `--discover "employee permission onboarding"`: çıkış 3, inceleme gerekli. MOD-0018-FU16…FU28 çıktı: başka modüllerin izin ekleme paketleri. Yani paketle yapma emsali de var;
  İzin'in paketsiz emsali daha yeni ve daha küçük iştir.

## Sahibe düşen onay

Üç izin metni `owner-permissions-xmc001.md` dosyasındadır; üçü tek yanıtla onaylanabilir.

## Açık sorular

1. Ö-5'in sahibi hangi modül olsun? **Öneri:** kiracı ayarları; alan orada tutuluyor. Çözme kodu MOD-0024'ün takvim işiyle geldiği için izin onu da anar.
2. Menü izni `view`'dan `search`'e geçsin mi? **Öneri:** evet. Yalnız `view` verilmiş roller menüyü kaybeder; o roller bugün listeyi zaten açamıyor.
