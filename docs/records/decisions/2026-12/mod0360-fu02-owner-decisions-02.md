# MOD-0360-FU02 — sahip kararları 02 (DL-1 bekçi test listelerinin elle düzeltilmesi)

Bu bir ek kayıttır. Kayıt 01 değiştirilmez.

- **Kaynak:** CT · Auth (Yetki kulesi).
- **Söz:** Sahip bu sözü CT · Auth sohbetinde doğrudan yazmadı. CT · Destek ve koordinasyon sohbeti sözü tırnak içinde aktardı (2026-12-16).
- **Kişi adı:** Yazılmaz; sahip = MOD-0360 sahibi (paket künyesi `owner`).
- **Paket sürümü:** r6, sha256 `0104ee597714083cb26e132a35ec0a7d52a8f56b4580c14ab73bb0d070f1050d` (Bölüm 5 DL-1 Repo Scope bu test dosyasını yalnız sahip kararıyla açar).
- **Neden soruldu:** DL-1 prompt v1.0'ın bağımsız incelemesi (docs/records/reviews/AUTH-0360FU02-DL1/2026-12-16-e5b8c668.md, engelleyici bulgu 2).
  `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Operational/ProductIdentityEntitlementReconciliationCommandContractTests.cs`
  iki sabit tutar: Mongo'ya yazan çağrıların kapalı envanteri ve `AddPersistence` DI kayıtlarının parmak izi. Testin kendi metni sahip
  düzeltmesi olmadan yeniden üretmeyi yasaklar. DL-1 ikisini de kaçınılmaz olarak değiştirir.

## Karar

| # | Karar | Söz (aktarılan) | Nerede | Zaman |
|---|---|---|---|---|
| 2 | DL-1 işçisi iki bekçi listesini elle günceller: (a) `AddPersistence` parmak izi sabiti yeni değere — tek neden `Persistence/DependencyInjection.cs`'teki DL-1 kayıt satırları; (b) kapalı yazıcı envanterine DL-1'in yeni ve değişen yazar çağrıları satır satır, her biri gerekçeli. Liste yeniden üretilmez; eklenen ve çıkan satırların tam listesi işçi raporunda olur. Emsal FU01 S-8 / S-9 (`docs/records/decisions/2026-11/dc03-supplier-user-binding-owner-decisions-01.md:92-95`). | «Evet, güncellensin» | CT · Destek sohbeti, aktarılan | 2026-12-16 |

## Soru nasıl soruldu (CT · Destek'in aktardığı biçimde)

- **Soru:** "Bekçi test listeleri satır satır gerekçeyle güncellensin mi?"
- **Açıklama:** iki liste Mongo'ya yazan çağrılar ve servis kayıtlarının (DI) parmak izidir, ikisi de
  ProductIdentityEntitlementReconciliationCommandContractTests içindedir; işçi listeleri yeniden üretmez, her yeni satırı tek tek
  gerekçesiyle ekler ve tam listeyi rapora koyar; FU01'deki S-8 / S-9 ile aynıdır.

## Sınırlar

- Kapsam yalnız MOD-0360-FU02 DL-1'in yeni yazımları ve DI satırlarıdır. Söz DL-2, DL-3, DL-4 ya da başka bir iş için geçerli değildir.
- Bu kararın kapsamı dışında kalan bir envanter ya da parmak izi değişikliği gerekirse işçi durur.
- Bu kayıt işçi başlatma, push, PR ya da birleştirme izni değildir.

Bu kayıt commit'ten sonra değiştirilmez.
