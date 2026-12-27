# MOD-0033-FU05 — karar kaydı 01 (2026-12-17)

**Sınıf:** CT kaydı — sahip sözünün aktarımı ve paket yazımı. Bu kayıt onay satırı değildir; kod izni vermez.

## Kaynak (aktarılan)

CT · Destek (local_e2c1e5bd-fc7f-4c4c-85c9-cc8461c04596), 2026-12-17, CT · Auth'a:

- Ali'ye sorulan, aynen: "G1 (Ek A) Platform mevcut MDM okuyucu listesine yalnız tüzel kişi adı için eklenir (Auth sahibi sözü — Ali)."
- Ali'nin cevabı, aynen: «Üçü de önerin gibi». Bu, 16 soruluk listenin üç sorusundan biriydi.
- Tüketici: MOD-0024-FU02 r15, karar 2 (commit d024b600d, `docs/records/decisions/2026-12/mod0024-fu02-owner-decisions-2026-12-17-01.md`). Bu tüketici bu dalda değil.
- İstenen satır: `ServiceIdentityTokenAudiencePolicy.IsAllowedPair` kapalı tablosuna `IsPair(serviceName, audience, PlatformServiceName, TrustedMdmReferenceConsumer)` ve `Diten.Platform` servis adı sabiti.
- CT · Destek'in ikinci mesajı (2026-12-17): "G1 için MOD-0033-FU05 paket taslağını yazdırın. Bu yalnız hazırlık, CT kararıdır; Ali'nin ayrı sözü gerekmez. Onay ve başlatma sözlerini Ali'den ben alırım."

## Kararlar

1. **Araç:** G1, yeni Auth eki MOD-0033-FU05 "Platform Legal Entity Name MDM Reference Client" ile yapılır. Tek dilim olacak. Emsal MOD-0033-FU04. MOD-0033-FU03 D-5'e göre istemci eklemek kendi onayı olan bir kod değişikliğidir. Bu yüzden G1 sözü yönü verir; paket onayının yerine geçmez.
2. **Kimlik ön kontrolü:** `verify_module_id.py . --check-id MOD-0033-FU05 --name "Platform Legal Entity Name MDM Reference Client" --parent MOD-0033` → OK, çıkış 0.
   - Keşif: `docs/records/audits/2026-12/mod-0033-fu05/DISCOVERY.txt` (çıkış 3, rapor-sha256 de85f331…).
   - Keşif aynı işi yapan bir paket bulmadı. MOD-0220 veriyi üreten taraftır.
3. **Sınır:** "Yalnız tüzel kişi adı" sınırını Auth koyamaz. Bu sınır MDM'nin istemci izin listesindedir ve MDM iç bağlantı işinin kabul ölçütüdür. O iş Ayrı MDM işidir (XMC-001).
4. **Çakışma:** MOD-0360-FU02 DL-1 işçisinin farkı (67 dosya) ServiceIdentityTokens klasörüne dokunmuyor. G1 yazıcı eklemediği için yazıcı envanterine ve denetim sayaçlarına da dokunmaz. Sıradan bağımsızdır.
5. **Sıra:** paket → bağımsız inceleme ve güvenlik incelemesi → sahibin «onayla» sözü ve CT-APR-01 satırı → istem → kapı → işçi. İşçi yalnız sahibin sözüyle başlar.

Bu kayıt commit'ten sonra değiştirilmez.
