# MOD-0018-FU32 — sahip kararları 02

Bu bir ek kayıttır. 01 numaralı kayıt değiştirilmez.

- **Kaynak:** CT · Auth (Yetki kulesi).
- **Söz:** Sahibin bu sohbette doğrudan yazdığı sözdür. Destek oturumunun aktardığı "Evet, tek pakette" kararı bilgi olarak alındı; kayıt bu sohbetteki sözdür.
- **Kişi adı:** Yazılmaz; sahip = MOD-0018 sahibi.
- **Ölçüm tabanı:** `origin/main` `4ff797087` (2026-11-16 15:01). Ölçüm kural ve kaynak okumasıdır; canlı katalog ölçülmedi.

| # | Karar | Söz | Nerede | Zaman |
|---|---|---|---|---|
| 2 | Kapsam genişletildi: üç ek eşleme FU32'ye girer; paket tek kalır ve aşağıdaki beş dilime ayrılır. Sıra değişmez: önce FU31 kodu, sonra FU32 paketi. | "Öneriyi kabul et" | CT · Auth sohbeti, doğrudan | 2026-11-16 15:22 |

## Ölçüm (bugün kodda olan)

| Eşleme | Anahtar kodda | Hedef rol kodda | Dayanak |
|---|---|---|---|
| Sayım rol şablonu (MOD-0181 DL-4) | Var: `cycle-count.*` (`CycleCountPermissions.cs`), manifest `CYCLE-COUNTING` (`CycleCountingManifestProvider.cs:23`) | Yok: Sayan, Sayım sorumlusu, Onaylayıcı yalnız öneri (MOD-0181 §14) | MOD-0181 §14 rol önerisi |
| D-4 (MOD-0177-FU01) | Var: `crm.account.lookup-validation` CRM manifestinde (`CrmManifestProvider.cs:66`, ModuleCode `CRM`); `recall.*` anahtarları (`RecallPermissions.cs`), manifest `RECALL-READINESS` | Yok: geri çağırma rolleri Auth'ta açılmamış; MOD-0177 §14.3 beş rol önerir (ROLE1: yalnız yeni kiracılar) | MOD-0177-FU01 §7 D-4, §14 (AC-30 canlı geçiş kontrolü) |
| A-2 (MOD-0049-FU01 / MOD-0179) | Yok: `mdm.business-partners.*` ve `THIRD-PARTY-LOGISTICS` kodda yok | Tanımsız: MOD-0179 §14 "3PL Operatörü" adlı bir rol önermez | MOD-0049-FU01 X-10, A-2; MOD-0179 X-16, Q-13 |

## Kabul edilen kapsam (tek paket, beş dilim)

1. **DL-1, CRM anahtarları** — kayıt 01'deki gibi, değişmedi.
2. **DL-2, barkod anahtarları** — kayıt 01'deki gibi, değişmedi.
3. **DL-3, sayım rolleri.**
   - Üç rol: Sayan (`counts.read` + `counts.record`), Sayım sorumlusu (`counts.*` + `variances.read` + `variances.recount`), Onaylayıcı (`variances.*` + `settings.*` + `evidence.*`).
   - Koşul: yalnız CYCLE-COUNTING modül hakkı olan kiracılarda.
4. **DL-4, geri çağırma rolleri ve D-4.**
   - MOD-0177 §14.3'teki beş geri çağırma rolü, FU31 depo rolleriyle aynı yöntemle açılır.
   - `crm.account.lookup-validation`, kayıt ya da dışa aktarma anahtarı taşıyan dört role eklenir: Kalite · geri çağırma sorumlusu, Depo / stok operatörü, Ticari / müşteri hizmetleri, Kalite sistem yöneticisi. Yönetim · salt-okunur rolüne eklenmez.
   - Koşul: yalnız CRM modül hakkı da olan kiracılarda.
   - Kiracıların kendi tanımladığı rollere otomatik ekleme yapılmaz; eksik atamayı MOD-0177-FU01 AC-30 kontrolü yakalar.
5. **DL-5, 3PL iş ortağı okuma (A-2).**
   - Bekler: iş ortağı ve 3PL modülleri kodda olana ve MOD-0179 sahibi hedef rolü adlandırana kadar.

## Açık kalanlar

- **MOD-0177 sahibi:** beş geri çağırma rolü var olan kiracılarda da açılsın mı? (ROLE1 yalnız yeni kiracı der.)
- **MOD-0179 sahibi:** A-2'de `mdm.business-partners.read` hangi role gider?
- **MOD-0181 sahibi:** sayım rol adları kesin mi? (paket "rol adları öneri" der)
- **MOD-0182 sahibi:** Görüntüleyici'nin barkod okuma anahtarlarıyla okutan / sorumlu kullanıcı adını, cihaz listesini ve şirket ayarını görmesi kabul mü?
- **Tahmin:** paket yazımında ölçülür; bu kayıtta yok.
- **Henüz izin verilmeyenler:** Paket yazımı, commit ve push sahibin sözüyle yapılır. Bu kayıt paket yazma izni değildir.

Bu kayıt commit'ten sonra değiştirilmez.
