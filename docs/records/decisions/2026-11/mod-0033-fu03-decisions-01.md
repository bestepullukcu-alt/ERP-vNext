# MOD-0033-FU03 — sahip kararları 01

- **Kaynak:** CT · Auth (Yetki kulesi).
- **Söz:** Sahibin bu sohbette doğrudan yazdığı sözdür. Destek oturumunun aktardığı istek bilgi olarak alındı; kayıt bu sohbetteki sözdür.
- **Kişi adı:** Yazılmaz; sahip = MOD-0018 sahibi.
- **Ölçüm tabanı:** `origin/main` `2cea20b67` (2026-11-30).

## Kimlik ön kontrolü (DCP-002, fail-closed)

- **Kimlik kontrolü:** `verify_module_id.py . --check-id MOD-0033-FU03 --name "Service Identity Reference Read Audience" --parent MOD-0033` sonucu `OK MOD-0033-FU03: proven against Blueprint/registry`.
- **Keşif:** `verify_module_id.py . --discover "service identity token audience MDM reference read client"`, çıkış 3.
  - Rapor: `docs/records/audits/2026-11/mod-0033-fu03/DISCOVERY.txt`, `rapor-sha256 fb7ec49e…`.
- **Bulgular ve kararları:** Hiçbiri mükerrer iş değil.

  | Bulgu | Karar |
  |---|---|
  | Kayıt defteri ve paket bulgusu MOD-0033-FU02 | Üst iş ve önkoşul. FU03 onun devamıdır. |
  | MDM-041 paketi | Hedef alan (okunan referans verisi); üretici–tüketici ilişkisi. |
  | Gateway `mdm` 5059 | Hedef servis; üretici–tüketici ilişkisi. |
  | Yedi görev bulgusu (MVP-6 kuyruğu Q255/Q257/R-04/Q327/Q477/Q482, MDM-FU06-DL1) | Kelime eşleşmesi; servis kimliği audience'ıyla ilgisiz. |

## Kararlar

| # | Karar | Söz | Nerede | Zaman |
|---|---|---|---|---|
| 1 | A seçeneği kabul edildi. MDM referans okuması için hedefi adlandıran yeni bir ortak audience açılır (ad pakette önerilir, ör. `MDM_REFERENCE_READ`). Aynı pakette izinli istemci listesi tanımlanır: Manufacturing, SupplyChain, GOAL. MOD-0140 DL-7 (BL-652 Option 2, Procurement → MDM) aynı karar altında değerlendirilir. `TRUSTED_REFERENCE_DATA_CONSUMER` yeniden kullanılmaz, çünkü bugün MDM'nin kendisini istemci olarak bağlıyor. | "Evet, A ile başla" | CT · Auth sohbeti, doğrudan | 2026-11-30, 13:53 ölçümünden hemen önce |
| 2 | Paket yazımı başlar: bir module-pack-author alt ajanı yazar (opus, effort high). Yazmayan ayrı bir alt ajan ipucusuz ve salt okunur denetler (opus, effort high). | Aynı söz | Aynı | Aynı |

## Bugün kodda olan (ölçüm)

`services/Diten.AuthService/src/Diten.AuthService.Application/Features/ServiceIdentityTokens/ServiceIdentityTokenAudiencePolicy.cs`, `IsAllowedPair`, yalnız istemci `Diten.MDM` için üç audience kabul eder:
- `TRUSTED_AUDIT_SOURCE_INGEST`
- `TRUSTED_WORKFLOW_CONSUMER`
- `TRUSTED_REFERENCE_DATA_CONSUMER`

## Açık kalanlar

- **MOD-0033 sahipliği:** MOD-0033-FU02'nin künyesi `review` durumunda ve approvals.tsv'de onay satırı yok. FU03'ün MOD-0033 sahipliği pakette açık soru olarak yazılır.
- **MDM tarafı:** Yeni audience'ı MDM'nin kabul etmesi gerekirse bu başka modüle dokunmaktır (XMC-001). Önce MDM sahibine sorulur.
- **Henüz izin verilmeyenler:** Paket onayı yalnız sahibin «onayla» sözüyle verilir. Kod, commit dışı adımlar, push ve PR bu kayıtla izinli değildir.

Bu kayıt commit'ten sonra değiştirilmez.
