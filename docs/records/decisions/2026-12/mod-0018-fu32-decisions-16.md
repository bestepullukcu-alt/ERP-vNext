# MOD-0018-FU32 — sahip kararları 16

Bu bir ek kayıttır. 01…15 numaralı kayıtlar değiştirilmez. Kayıt 12 ve 14'teki FU31 dokunuş sınırını genişletir; o kayıtların kendisi değişmez.

- **Kaynak:** CT · Auth (Yetki kulesi).
- **Söz:** Sahip bu sözü bu sohbette doğrudan yazmadı. CT · Destek ve koordinasyon sohbeti sözü tırnak içinde aktardı (2026-12-03).
  Bu bir kapsam kararıdır, onay değildir.
- **Kişi adı:** Yazılmaz; sahip = MOD-0018 sahibi.
- **Paket sürümü:** rev 4.1 taslağı, sha256 `929fe4db…` (commit `5563c625a`), onaysız.

## Kararlar

| # | Karar | Söz (aktarılan) | Nerede | Zaman |
|---|---|---|---|---|
| 18 | FU32, FU31'in testlerinde yalnız kendi değişikliğinin gerektirdiği **beklenen değerleri** güncelleyebilir: anahtar kümeleri, rol listeleri ve sayılar. FU31'in üretim kodu ve davranışı bu kararla değişmez. FU02 (MOD-0178-FU02) Auth testine dokunmaz. Bu söz, kayıt 12'deki "sayı iddiaları" sınırını genişletir ve hem DL-0'ın hem DL-6'nın test güncellemelerini kapsar. Kayıt 14'teki "ikinci ve son dokunuş" sözü FU31 üretim kodu ve metni için geçerli kalır; bu karardaki test güncellemeleri o sayıma girmez. | «Evet, güncellesin» | CT · Destek sohbeti, aktarılan | 2026-12-03 |

## Soru nasıl soruldu

- **Soru:** "Auth paketi, depo kurallarının testlerinde yalnız kendi değişikliğinin gerektirdiği beklenen değerleri güncelleyebilsin mi?"
- **Sahibe söylenen:** FU31'in üretim kodu ve davranışı değişmez; FU02 Auth testine dokunmaz.

## Neden soruldu

Rev 4.1'in bağımsız incelemesinde iki bulgu bu soruya bağlandı (`docs/records/reviews/MOD-0018-FU32/2026-12-03-929fe4db.md`):

- **F-1 (ÖNEMLİ):** `PutawayPickingPackingPermissionOnboardingMongoTests.cs:257-273`, `ExpectedProduction(declared)` ve sabit sayıları iddia ediyor (`PutawayPickingPackingEntitlementGrantProfileTests.cs:54-61`). FU02 DL-1 anahtarı beyana koyunca bu test kırmızı olur.
- **F-7 (DÜŞÜK):** DL-0, FU31 test iddialarını değiştiriyor (`DefaultRolePermissionTemplateTests.cs:338`, `:368`, `:375`; `EntitlementPermissionSyncServiceTests.cs:3020`). Bu değişiklik, kayıt 14 harfiyen okunursa üçüncü bir dokunuş sayılırdı.

## Sonuç

- F-1 ve F-7 rev 4.2'de bu kayda dayanarak kapanır.
- **Tur sınırı (CT · Destek, 2026-12-03):** Rev 4.2 son metin sürümüdür. Dar incelemeden sonra yalnız KRİTİK bir bulgu yeni sürüm açar; öteki bulgular kabul koşulu olur ve paket donar.

Bu kayıt commit'ten sonra değiştirilmez.
