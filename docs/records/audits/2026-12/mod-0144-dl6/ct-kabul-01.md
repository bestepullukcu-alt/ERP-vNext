# MOD-0144 DL-6 — CT kabul kaydı 01 (sözleşme durumları)

- **Tarih:** 2026-12-09. **Yazan:** merkez CT (bağımsız kabul denetçisi, Beste adına). Bu kayıt push, PR ya da merge izni değildir.
- **Dal:** `feature/procurement/mod-0144-dl6-states`, taban `adcdf19c6`. Commit'ler: `4b49fd314` (servis, testler, ledger, Debt 24→20),
  `6c69859a5` (`contracting.openapi.yaml` 1.2.0→1.3.0 + 1.2.0 fixture), `719f274ed` (CT turu 1 düzeltmeleri), `5da69996a` (Y-1).
- **Yöntem:** geliştirici raporuna güvenilmedi; her tur ayrık detached LF kopyada ölçüldü (`wt-0144-ct`, `ct2`, `ct3`; hepsi kaldırıldı).
  Ana checkout'a ve geliştirici worktree'sine dokunulmadı.

## Sonuç: **KABUL**

## Tur 1 (`6c69859a5`) — KOŞULLU

- **F-1 ORTA:** denetim kaydı ile iş yazımının aynı Mongo işleminde olduğunu sabitleyen test yoktu (`ContractingRepository.UpdateAsync`
  `ReplaceOneAsync(s,…)` → `ReplaceOneAsync(…)` sabotajı yeşil kaldı).
- **F-2:** AC-17 dışında değişen mevcut testler. **F-3:** Debt tarihçe yorumu. **F-4:** `ContractingDl6HostTests` gerçek `UtcNow`.

## Tur 2 (`719f274ed`) — KOŞULLU

- F-1 kapandı: Create ve Submit için outbox benzersiz indeks deseniyle (GRN AC24) iki davranış testi + statik koruma. Sabotaj (a) UpdateAsync
  `ReplaceOneAsync(s,` → Guard + Submit kırmızı; (b) CreateAsync `InsertOneAsync(s,` → Guard + Create kırmızı.
- F-2 gerekçeleri pack r8 ile tutuyor: `SeedRfx` Awarded/Sup1 (D-02, J-4), `Activate_from_in_review` gerçek submit (AC-2),
  `ContractingContract120Tests` donmuş 1.2.0 kopyası (sha `c53deb59…` = `adcdf19c6` yaml; AC-13). AC-17 "iki test" metninin dışındaki bu üç
  değişiklik teslim notunda adıyla yazıldı.
- F-3 kapandı (yalnız yorum). F-4 kapandı: sabit gün 12-10'a kayınca 2 test kırmızı — enjekte saat host'a ulaşıyor.
- **Y-1 ORTA (yeni):** `Concurrent_withdraw_and_activate…` kararsız (tam koşuda iki 200; withdraw önce biterse Draft→Active geçerli).
  Procurement 852/1, mimari 232/0.

## Tur 3 (`5da69996a`) — KABUL

- Diff yalnız iki test dosyası; üretim kodu değişmedi (`ContractingRepository.cs` sha `f4671771…`).
- Yeni host testi `Concurrent_transitions_from_the_same_state_write_once_the_loser_is_409` (iki withdraw / iki activate): her sıralamada bir 200
  + bir 409, Version 1, tek denetim kaydı. Yeni `ContractingRepositoryRaceTests`: gerçek repo + Mongo, eski sürümle yazım false; başka şirket
  doğru sürümle de yazamaz.
- Yeni / değişen testler 10 tekrar: 10/10 yeşil.

| Koşu | Geçen | Başarısız | Atlanan |
|---|---|---|---|
| Procurement Api.Tests (süzgeçsiz) | 855 | 0 | 0 |
| TenantArchitecture.ArchitectureTests | 232 | 0 | 0 |

| # | Sabotaj | Sonuç | sha önce = sonra |
|---|---|---|---|
| Y1 | `UpdateAsync` sürüm süzgeci → `Filter.Empty` | 3 kırmızı, her koşuda | evet |
| G1b | Withdraw durum kapısı gevşetildi | 10 kırmızı (DL-6 host + backend) | evet |
| G2 | Activate durum kapısı gevşetildi | 2 kırmızı | evet |

- **N-1 DÜŞÜK (şart değil):** host yarış testinde istekler bu makinede hep çakışıyor; XML yorumundaki "ardışık olan durum kapısında kaybeder"
  yolu gözlenmedi. Kapı başka testlerle deterministik korunuyor (G1b, G2). İstenirse yorum düzeltilir.

## Ölçülmeyenler

- Web, vitest, CI koşusu. Repo testindeki "başka şirket" iddiası için ayrı sabotaj yapılmadı.
- Açık noktalar (CT görüşüyle değişmedi): tekrar kuralları, `procurement-contracts`, fixture `-text` özniteliği (ayrı küçük iş).
- RFx kuralına uymayan mevcut Draft sözleşmelerin sayısı canlı veride ölçülmedi (canlı tur).
