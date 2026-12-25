# WP-0144-0145-STATES-01 — MOD-0144 / MOD-0145 eksik durumlar: `InReview`, `Expired`, sabit "USD"; `Evaluating`, `evaluationScore`, `RfxAwarded`

> **TASLAK — başlama kapısı KAPALI** (Bölüm 3). Ölçüm sonucu: altı konunun **durumları ve gerekleri iki paketin kapsamında**, ama üçü
> pakette olmayan bir yazma yüzeyi ya da kural değişikliği ister (teklif puanını yazan komut / uç / izin; sözleşmeyi incelemeye
> gönderen uç; para birimi kuralı). Bu yüzden iş iki paketin **dar revizyonu** ile başlar (Bölüm 4 — taslak, paketlere yazılmadı).
> Kod, commit ya da dağıtım izni değildir. Yeni MOD kimliği açılmadı.
>
> **Karar notu (2026-11-30).** Bölüm 4 taslakları MOD-0144 ve MOD-0145 Revizyon 2 olarak paketlere yazıldı ve sahip kararları
> R-1…R-6 (`docs/records/decisions/2026-11/ct-owner-decisions-2026-11-30-05.md` §2) ile CT kararlarına göre yerinde tamamlandı; çakışmada **paket kazanır**. Bu belgede yalnız kararlarla
> çelişen satırlar düzeltildi. Kısaca: (R-1) `procurement.sourcing.evaluate` → Satın Alma Yöneticisi rolü; Auth rol şablonu
> güncellemesi Ali'nin işidir, bu iş Auth dosyasına dokunmaz (rolün koddaki adı Ali'den teyit edilir). (R-5) davranışı değişen
> `CreateContract`, `UpdateContract`, `ActivateContract`, `TerminateContract` (DL-1) ve `AwardRfxEvent` (DL-2) denetime bağlanır.
> CT kararları: her yeni uçta hata önceliği 403 → 404 → 409 → 422; iki sözleşme 1.1.0 → 1.2.0; `createRfxEvent` 404 yanıtı
> sözleşmeye eklemeli yazılır; bu belgedeki R-1…R-12 satır numaraları taslağın kendi numaralarıdır, sahip kararlarıyla karıştırılmaz.
>
> **Karar notu — paket Revizyon 3 (2026-11-30).** MOD-0145 Revizyon 2 bağımsız incelemeden geçemedi (KOŞULLU; `docs/records/reviews/MOD-0145/2026-11-30-3b364e9f.md`), MOD-0144 Revizyon 2 incelenmedi; ikisi de onaylanmadı ve Revizyon 3 olarak yeniden yazıldı (`docs/records/decisions/2026-11/ct-owner-decisions-2026-11-30-06.md`). Çakışmada **paket kazanır**; bu belgede yalnız çelişen satırlar düzeltildi: (**V-3**) teklif puanı yalnız kapanış tarihi geçmişse ya da kapanış tarihi yoksa yazılabilir, aksi 409 (R-8, AC-7); (**V-8**) sözleşme etkinleştirmedeki sahte `WF-` kimliği kalkar (DL-1; AC-17); (F-1) pipeline doğrulayıcısı hata bulursa 400 döner — `RecordBidEvaluation` için doğrulayıcı dosyası **yazılmaz**, para birimi kuralı doğrulayıcılara eklenmez; kurallar handler'da uygulanır ve 422 döner (DL-1, DL-2); (F-4) `RfxAwardedEvent` şeması sözleşme 1.2.0'a yazılmaz (R-11). Bu belgede yazılı olmayan Revizyon 3 kuralları — anahtarsız puan / gönderim 422, tekrar koruma alanları, tek işlem ölçümü ve başarısızlık yolu, puanın `procurement.sourcing.read` ile okunması (V-6), liste dışa aktarma ucu (V-2), `CreateRfxEvent` / `SubmitBid` denetimi (V-9) — için paketler okunur.
>
> **Karar notu — Revizyon 4 (2026-12-01).** Sahip kararları W-1, W-4, W-5 (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-01-01.md` §1) MOD-0144 Revizyon 4 ve MOD-0145 Revizyon 4 olarak paketlere yazıldı (ikisi de onaysız). Çakışmada **paket kazanır**; bu belgede yalnız kararlarla çelişen satırlar düzeltildi: (**W-4**) süre dolumunda incelemenin ilk iki kuralı sahip kararıdır — `Expired` okuma anında türetilir; gün sınırı UTC, `EffectiveTo` günü dahil (R-2); "süresi geçmiş tarihle etkinleştirme 422" kuralı karar dışında kaldı ve **kalktı** (R-2, AC-4); (**W-5**) `Expired` sözleşme **feshedilebilir** — "`Expired` sonlandırma 409" kalktı, S6 ters çevrildi (R-2, AC-4, S6) — ve `InReview` sözleşme **`Draft`'a geri çekilebilir**: yeni komut `WithdrawContract`, uç `POST /api/contracts/{contractId}/withdraw` (izin `procurement.contracts.update`; ad ve yol CT önerisi) DL-1'e, "Taslağa geri çek" düğmesi DL-3'e girer (R-1, Bölüm 5, AC-1, AC-12, AC-14); `TerminateContract`'ın davranışı bugünkü koda göre değişmez ama CT önerisiyle DL-1'de yine işaretlenir (borçtan çıkan satır sayısı aynı); (**W-1**) RFx ödülü (award) yalnız kapanış tarihi geçtikten sonra ya da kapanış tarihi yoksa verilir, aksi 409 `INVALID_STATE` — `AwardRfxEventHandler` DL-2'de bu kapıyı da alır (R-9, AC-9); sözleşme sürüm numaraları birleşme sırasına göredir (MOD-0144 Revizyon 4, F-3). Bu belgede yazılı olmayan Revizyon 4 ayrıntıları (tekrar alanı `WithdrawIdempotencyKey`, hata önceliği, sabotaj S22–S29 / S22–S23) için paketler okunur.
> **Karar notu — Revizyon 5 (2026-12-01).** Sahip kararları X-2 ve X-3 (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-01-02.md`) MOD-0144 Revizyon 5 ve MOD-0145 Revizyon 5 olarak paketlere yazıldı (ikisi de onaysız). Çakışmada **paket kazanır**; bu belgede yalnız kararlarla çelişen satırlar düzeltildi: (**X-2**) `EffectiveTo` değeri geçmiş sözleşmenin etkinleştirilmesi **422** ile reddedilir — Revizyon 4'te kalkan kural sahip kararıyla geri gelir; gün sınırı W-4'ün kuralıdır (UTC, `EffectiveTo` günü dahil); kod adı `CONTRACT_EFFECTIVE_TO_PAST` (CT önerisi); kural durum kapısından sonra gelir; DL-1'de servis, DL-3'te 7 dil metni (R-2, AC-4); (**X-3**) kapanış tarihi gelmemiş RFx'te Details sayfasındaki "Ödüllendir" düğmesi ve penceresi çizilmez, yerinde 7 dil açıklama (Karar notu — Revizyon 6: **sahip kararı Q-6**; önce CT önerisiydi); sunucunun 409 kapısı (W-1) kalır — DL-3'ün Web kapsamına girer (MOD-0145 §11, §16). Ölçütler, sıra ve sabotajlar (MOD-0144 S27, S30…S35, SC-9…SC-11; MOD-0145 S24…S27) için paketler okunur.
> **Karar notu — Revizyon 6 (2026-12-01).** MOD-0144 Revizyon 6 ve MOD-0145 Revizyon 6 olarak paketlere yazıldı (ikisi de onaysız). Girdi: bağımsız incelemeler `docs/records/reviews/MOD-0144/2026-12-01-9c187651.md` (KOŞULLU) ve `docs/records/reviews/MOD-0145/2026-12-01-ebc42171.md` (UYGUN), sahip kararları **Q-5**, **Q-6** (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-01-05.md`) ve düzeltme planı **D-02** (`docs/records/audits/2026-12/surec-fark-duzeltme-plani-2026-12-01.md`). Çakışmada **paket kazanır**; bu belgede yalnız çelişen satır düzeltildi: (**Q-5**) geçmiş tarihli etkinleştirmenin ayrı kodu, 7 dil açıklaması ve Etkinleştir düğmesinin gizlenmemesi sahip kararıdır — kod adı `CONTRACT_EFFECTIVE_TO_PAST` CT önerisi olarak kalır; (**Q-6**) kapanıştan önce gizlenen "Ödüllendir" düğmesinin yerinde 7 dil açıklama sahip kararıdır (yukarıdaki Revizyon 5 notunda düzeltildi); (**D-02**) sözleşme yalnız durumu `Awarded` olan ve ödülü sözleşmenin tedarikçisine giden RFx'e bağlanabilir, aksi 422 `CONTRACT_RFX_NOT_AWARDED_TO_SUPPLIER` (ad ve sıra CT önerisi) — bu işin **DL-1**'ine (MOD-0144 DL-6; `CreateContractHandler` / `UpdateContractHandler`, para birimi kuralıyla aynı PR) ve 7 dil metni **DL-3**'üne (MOD-0144 DL-7) düşer; komutlar DL-1'de zaten işaretlenir, AC-12'deki defter sayısı değişmez. Ölçütler ve sabotajlar (MOD-0144 S36…S41; MOD-0145 SC-9…SC-12) için paketler okunur. MOD-0144'ün X-2 ile çelişen eski metinleri (inceleme F-1) yalnız paket içindedir; bu belgenin Revizyon 5 notu X-2'yi zaten doğru yazar.
> **Karar notu — Revizyon 7 (2026-12-01).** MOD-0144 Revizyon 7 ve MOD-0145 Revizyon 7 olarak paketlere yazıldı (ikisi de onaysız). Girdi: incelemeler `docs/records/reviews/MOD-0144/2026-12-01-73de80d2.md` (KOŞULLU), `docs/records/reviews/MOD-0145/2026-12-01-d2679bd9.md` (UYGUN) ve `docs/records/reviews/MOD-0145/2026-11-30-61c3af98.md` (açık F-2…F-7), sahip kararı **H-7** (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-01-07.md`). Çakışmada **paket kazanır**; bu belgede yalnız çelişen satırlar düzeltildi: (**H-7**; bu işin **DL-2**'si = MOD-0145 DL-6, Web metni **DL-3** = MOD-0145 DL-7) teklif puanına sürüm koşulu — puan ucu `If-Match` (teklifin `version`'ı) ister; eski sürüm ya da eşzamanlı ikinci yazan 409 `CONCURRENCY_CONFLICT` (ad CT önerisi), hiçbir şey yazılmaz; teklif yanıtına `version` eklenir — R-8 ve AC-8'deki "puan değiştirilebilir" buna göre işaretlendi; sözleşme sürüm numarası sabit değildir — dilim başında `origin/main` + bir küçük sürüm (MOD-0145 Revizyon 3 incelemesi F-4; CT önerisi) — R-11, DL-2 dosya satırı ve AC-13'teki "1.2.0" buna göre işaretlendi; `evaluation` ucunda gövdesiz istek 422 döner, 400 değil (CT önerisi). MOD-0144 Revizyon 7 kural değiştirmez (yalnız metin düzeltmesi ve ortak denetim defteri listesi). Ölçütler ve sabotajlar (MOD-0145 AC-H7, S28…S36, SC-13) için paket okunur.
>
> **Karar notu — Revizyon 8 (2026-12-01).** MOD-0144 Revizyon 8 ve MOD-0145 Revizyon 8 olarak paketlere yazıldı (ikisi de onaysız). Girdi: incelemeler `docs/records/reviews/MOD-0144/2026-12-01-78cc44b7.md` (KOŞULLU) ve `docs/records/reviews/MOD-0145/2026-12-01-49a40cc8.md` (UYGUN), sahip kararı **J-4** (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-01-08.md`), yeni taban `origin/main` `5d4b97957`. Çakışmada **paket kazanır**; bu belgede çelişen satır yoktur (AC-4 ile X-2'nin çelişkisi paketin §3, §8, §13 ve AC-4'ündeydi; bu belgenin AC-4 satırı Revizyon 5 notuyla zaten işaretli). Bu işin dilimlerine düşen ekler: (**J-4**; DL-1 = MOD-0144 DL-6) `Closed` (ödülsüz) RFx'e sözleşme bağlamanın reddi artık sahip kararıdır — kural değişmez (yalnız `Awarded` ve ödülü aynı tedarikçiye giden RFx); (DL-2 = MOD-0145 DL-6; CT önerisi) yeni teklifin sürümü 0'dır ve `If-Match: 0` geçerlidir; ilk puan işleminde önce teklif, sonra RFx durumu sürüm koşullu yazılır — aynı teklife eşzamanlı iki ilk puanda kaybeden 409 `CONCURRENCY_CONFLICT`, farklı tekliflerde 409 `INVALID_STATE`. Ölçütler ve sabotajlar (MOD-0144 S42, MOD-0145 AC-H7, S37, S38) için paket okunur. Denetim defteri ölçümü `5d4b97957`'de 27'dir; bu işin DL-1'i dört, DL-2'si bir satır düşer (paket §5 ortak liste).
> **Karar notu — Revizyon 9 (2026-12-01).** MOD-0145 Revizyon 9 olarak pakete yazıldı (onaysız); MOD-0144 Revizyon 8 değişmedi (inceleme `docs/records/reviews/MOD-0144/2026-12-01-65a47d93.md` UYGUN, bulgusuz). Girdi: inceleme `docs/records/reviews/MOD-0145/2026-12-01-d6e98148.md` (UYGUN, F-1 DÜŞÜK). Çakışmada **paket kazanır**; bu belgede çelişen satır yoktur. Bu işin dilimine düşen ek (CT önerisi; DL-3'ün Sourcing kısmı = MOD-0145 DL-7): hiç puanlanmamış teklifte (`version` 0) puan formunun `0`'ı boş saymadan gönderdiği (vitest) ve Web puan proxy'sinin Gateway'e giden istekte `If-Match: 0` yazdığı (Web proxy testi) ölçülür; sabotajlar S39, S40. Ölçüt için paket AC-H7 okunur. Sahip kararları L-1, L-2 bu işi etkilemez. Ortak denetim defteri paragrafı değişmedi.

## 1. Künye

| Alan | Değer |
|---|---|
| Kimlik | WP-0144-0145-STATES-01 (çalışma adı). Gap planındaki `WP-0144-LIFECYCLE-01` ve `WP-0145-LIFECYCLE-01` önerilerinin tek iş paketi |
| Modüller | MOD-0144 Contracting & Clause Library; MOD-0145 Sourcing (RFQ/RFP) — procurement, `Diten.ProcurementService`, kiracı modülü, 7 dil |
| Kimlik ön kontrolü | `verify_module_id.py . --check-id MOD-0144 --name "Contracting & Clause Library"` ve `--check-id MOD-0145 --name "Sourcing (RFQ/RFP)"` → ikisi `OK … proven against Blueprint/registry`, çıkış 0 (2026-11-30) |
| Paketler | `execution/domains/procurement/module-packs/MOD-0144-contracting-clause-library.md`, `MOD-0145-sourcing-rfq-rfp.md` — ikisi `ready-for-dev`; `pack_approval.py check … --ref origin/main`: "eski onay geçerli", çıkış 0 (2026-11-30). Metin değişince yeni inceleme + onay satırı gerekir |
| Sahip kararı | `docs/records/decisions/2026-11/ct-owner-decisions-2026-11-30-03.md` §3 **P-4** ("MOD-0144 / MOD-0145 eksik durum geçişleri: şimdi yazılır, ortak düzeltmelerden hemen sonra"), MVP-2 sırası madde (5); P-5 dal kuralı. P-4, MOD-0144 §19'daki OD-4 sorusunu ("Contracting MVP-2 içinde mi") bu iş için "içinde" olarak kapatır. Ölçüm: `docs/records/audits/2026-11/mvp2-acceptance-gap-plan-2026-11-30.md` §4.4, §4.5, §6 |
| Sahip / CT | merkezi ekip geliştirici oturumu (MVP-2 sahibi Beste) / MVP-2 CT. Revizyonların onaylayanı: öneri Ali (`GMG-ERP`); yazar CT |
| Ölçüm tabanı | `origin/main` `2cea20b67` (2026-11-30); manifestler için hat dalı `aa3ea53d3`. Kod okundu; build ve test koşulmadı |
| Durum | **draft** |

## 2. Kapsam ölçümü

Kök: `services/Diten.ProcurementService/src/Diten.ProcurementService.Application/Features/`.

### 2.1 MOD-0144 Contracting

| Konu | Pakette yazan | Sözleşme (`contracting.openapi.yaml` 1.1.0, FROZEN) | Kod | Yargı |
|---|---|---|---|---|
| `InReview` | Yaşam döngüsü kapsamda (§1 `:23`, §4 `:46`); §16 madde 3 `:144` "Draft→InReview→Active→Expired/Terminated izlenebilir"; ASSUMPTION-0144-02 `:176`: "`InReview` = onaya gönderme (update/submit) … additive-safe modellenir". **§3'te komut ve uç yok** (`:32`, `:35`); ayrı izin yok | Enum'da var (`:158`); gönderme işlemi yok (`:19-151`) | Yazan kod yok; yalnız okunur (`ActivateContractHandler.cs:41`). Web'de etiket ve süzgeç var (`Views/Procurement/Contracts/Details.cshtml:14,23`, `_Filter.cshtml:16`) | **Durum ve tetik kapsamda.** Uç adı / izin pakette yazılı değil; `terminate` aynı varsayıma dayanarak `procurement.contracts.update` altında yazılmış (`Api/Controllers/ContractsController.cs:144-145`) — aynı yol izlenir. Yeni yazma komutu olduğu için **dar revizyon** (§3 komut + uç, §21 denetim satırı) |
| `Expired` | ASSUMPTION-0144-02: "`Expired` = `EffectiveTo` geçince türetilen/scheduled durum" | Enum'da var | Yazan / türeten kod yok (`Domain/Entities/Contract.cs:5` yalnız yorumda) | **Kapsamda**; paket iki yola da izin verir. Öneri: okuma anında türetme (yazma yok, komut yok). Gün sınırı ve etkinleştirme kuralı pakette yok → revizyonda bir cümle |
| Sabit `"USD"` | §4 `:49`, §8 `:98`, §12 `:119`, ASSUMPTION-0144-04 `:178`: para birimi boşsa **şirketin taban para birimi** | `currency` isteğe bağlı | Sabit değer üç yerde: `Contract/ContractModels.cs:16` (`DefaultCurrency = "USD"`), `CreateContractHandler.cs:102-104`, `UpdateContractHandler.cs:93`; test bunu sabitler (`ContractingBackendTests.cs:230`). Procurement'ta taban para birimi kaynağı **yok** (`ContractModels.cs:11-15`: "LE-base-currency seam … bağlı değil"); MDM'de var (`Diten.MdmService.Domain/Entities/LegalEntity.cs:39` `BaseCurrencyCode`) ama Procurement'ın MDM istemcisi yok (MOD-0140 DL-4 ile gelecek; o dilim kapalı) | **Düzeltme kapsamda (kod paket kuralına uymuyor)**; ama iki yol da paket metni ister: (a) "boşsa red" kuralı değiştirir (§4, §12, ASSUMPTION-04); (b) MDM okuması §7'ye yeni bağımlılık ekler. **Revizyon gerekir** — Bölüm 9 Soru 1 |

### 2.2 MOD-0145 Sourcing

| Konu | Pakette yazan | Sözleşme (`sourcing.openapi.yaml` 1.1.0, FROZEN) | Kod | Yargı |
|---|---|---|---|---|
| `Evaluating` | §2 `:26`, §4 `:45` ("server-driven geçiş"), §12 `:112` (ödül `Published` / `Evaluating`'den), §16 madde 5 `:137`; ASSUMPTION-SRC-02 `:167`: "`Evaluating` ilk bid/skorlama ile" | Enum'da var (`:150`) | Yazan kod yok; yalnız okunur (`AwardRfxEventHandler.cs:40`) | **Kapsamda.** Tetik seçimi: "ilk teklif" paketin kendi kuralıyla çelişir — teklif yalnız `Published` iken kabul edilir (§12 `:111`, §16 madde 3 `:135`; kod `SubmitBidHandler.cs:51-54`), ilk teklifte `Evaluating`'e geçilirse ikinci teklif reddedilir. Tutarlı tetik **"skorlama"**: ilk değerlendirme puanı yazılınca |
| `evaluationScore` | §4 `:52` "nullable; Evaluating aşamasında set; okuma-yalnız yüzey"; §16 madde 4 `:136` ve 5 `:137` (puan kalıcı + denetime yazılır); ASSUMPTION-SRC-03 `:168` (algoritma koda gömülmez); §20 `:175` puanlama motoru takip işi. **§3'te puanı yazan komut, uç ve izin yok** (`:32`, `:35`, `:37`) | `Bid.evaluationScore` okuma alanı; yazan işlem yok | Alan ve DTO var, yazan yok (`Domain/Entities/Bid.cs:36`, `Sourcing/SourcingMapping.cs:25`) | **Paket yazma yüzeyini kapsamıyor → revizyon gerekir:** elle puan girişi için komut + uç + izin + §21 |
| `RfxAwarded` | §7 `:77` "Event Bus (MOD-0035, `RfxAwarded` yayını)"; §17 `:146` "award→`RfxAwarded` event" | **Olay şeması yok** (dosyada `RfxAwarded` geçmiyor) | Yok. Serviste olay yolu bağlı değil; emsal: GRN olayı belgeye gömülü, yalnız eklenen kayıttır (`Domain/Entities/GoodsReceipt.cs:88-94`, ASSUMPTION-GRN-EVENT) | **Kapsamda** (§7, §17); yük şekli pakette ve sözleşmede yazılı değil → GRN emsaliyle gömülü kayıt, yük = ödül yanıtının mevcut şekli (`AwardDecision` + `rfxId`); **dar revizyon notu** (uydurma alan yok) |
| `Closed`, `Cancelled` | `Cancelled` takip işi (§20 `:174`); `Closed` "`closesAt` geçince (server-driven)" (SRC-02) | Enum'da var | Yazılmıyor; kapanış teklifte `closesAt` ile denetleniyor (`SubmitBidHandler.cs:51-52`) | **Bu işin dışında** (P-4 listesinde yok); bilinen sınır olarak rapora yazılır |

**Ortak ölçümler:** (1) Yeni yazma komutları denetlenmek zorunda: `tests/architecture/audit-ledger/Diten.ProcurementService.md` "Bilinen
borç yalnız küçülür, satır eklemek yasaktır"; iki pakette §21 yok. (2) İki paketin Repo Scope'u Web denetleyicilerini, testleri ve
manifestleri saymaz (`WP-PROC-COMMON-01` Bölüm 2). (3) Sözleşme dosyaları iki pakette "OWNED — yazılabilir, yalnız eklemeli" (MOD-0144
§6 `:83`, MOD-0145 §6 `:74`). (4) Rol köprüsünde `evaluate`, `submit`, `review` fiilleri `origin/main`'de var
(`Views/Governance/RoleAssignments/_IndexL10n.cshtml:201,195,212`); `award` ve `bid` yalnız hat dalında. (5) Manifestler yalnız hat dalında.

## 3. Başlama kapısı

| # | Kapı | Bugün | Kim |
|---|---|---|---|
| G-1 | Bölüm 9 Soru 1 (para birimi) ve Soru 2 (puanı kim girer) cevaplandı | **yok** | Beste |
| G-2 | İki paketin revizyonu (Bölüm 4) paketlere işlendi; CT-APR-02 incelemeleri + CT-APR-01 onay satırları **main'de**; `pack_approval.py check … --ref origin/main` iki paket için yeni sha'da "onaylı" | **yok** (taslak bu belgede) | CT (yazar), Ali (onay — öneri) |
| G-3 | Sıra: `WP-PROC-COMMON-01` DL-1 / DL-2 birleşmiş (aynı Web denetleyicileri, Details sayfaları, hata kodu eşlemesi) ve `WP-0140-DL6` birleşmiş (`CreateContractHandler.cs` iki işte de değişir) — ya da CT sırayı yazılı değiştirmiş | yok | CT |
| G-4 | Manifest satırları için (yeni eylemler / yeni izin): `ContractingManifestProvider.cs` ve `SourcingManifestProvider.cs` `origin/main`'de | **yok** (yalnız hat dalında) | Beste / Ali |

**Kapı durumu: KAPALI.** DL-0 (revizyonların yazılması) G-1'den sonra; kod G-2'den sonra.

## 4. Paket revizyon taslakları (öneri metni; paketlere yazılmadı)

**MOD-0144**

| # | Yer | Taslak |
|---|---|---|
| R-1 | §3 Commands / API | + `SubmitContract` — `POST /api/contracts/{contractId}/submit`; izin `procurement.contracts.update` (yeni izin açılmaz; `terminate` emsali). `Draft → InReview`; başka durumdan 409 `INVALID_STATE`; `Idempotency-Key` ile tekrar ikinci geçiş yapmaz. `InReview` sözleşme güncellenemez ve silinemez (bugünkü kural: yalnız `Draft`); ~~geri çekme (InReview → Draft) bu revizyonda **yok**~~ **Revizyon 4 (W-5):** geri çekme vardır — + `WithdrawContract`, `POST /api/contracts/{contractId}/withdraw` (`InReview → Draft`; izin `procurement.contracts.update`; `Idempotency-Key` zorunlu; ad CT önerisi) |
| R-2 | §8 / §12 | `Expired` türetilir: saklanan durum `Active` ve `EffectiveTo` doluysa ve **bugünün tarihi (UTC) `EffectiveTo`'dan büyükse** görünen durum `Expired`'dır (`EffectiveTo` günü dahil geçerlidir). Tek fonksiyon; yanıt eşlemesi, liste süzgeci (`status=Expired` / `status=Active`) ~~ve durum kapıları (sonlandırma: `Expired` → 409)~~ aynı fonksiyonu kullanır (Revizyon 4: durum kapısı kullanmaz — W-5: `Expired` sözleşme feshedilebilir, sonlandırma saklanan `Active`'e bakar). Arka plan işi yok, yazma yok. ~~`EffectiveTo` geçmiş bir sözleşmenin etkinleştirilmesi 422 `VALIDATION_FAILED`.~~ (Revizyon 4: kalktı — W-4 yalnız türetme ve UTC gün sınırını kabul etti.) **Karar notu — Revizyon 5 (X-2):** `EffectiveTo` geçmiş sözleşmenin etkinleştirilmesi **422 `CONTRACT_EFFECTIVE_TO_PAST`** (ad CT önerisi; aynı gün karşılaştırması; durum kapısından sonra — MOD-0144 §8). Bilinen sınır: şirketin saat dilimi kullanılmaz (kaynağı yok) |
| R-3 | §4 `Currency`, §12, ASSUMPTION-0144-04 | Soru 1 = (a): para birimi boşsa **422 `VALIDATION_FAILED`** (oluşturma ve güncelleme); sabit varsayılan kalkar; `ContractUpsert.currency` sözleşmede isteğe bağlı kalır (422 mevcut yanıt). Soru 1 = (b): §7'ye MDM legal entity bağımlılığı (Gateway üzerinden, çağıranın token'ı; `mdm.legal-entities.read`), MDM erişilemezse 503, kayıt yok; kaynağın sözleşmedeki yeri revizyonda ölçülür |
| R-4 | Sözleşme | `contracting.openapi.yaml` 1.1.0 → **1.2.0, yalnız eklemeli**: `submitContract` işlemi; `Expired` türetme notu (açıklama) |
| R-5 | §16 / §17 / §21 / standart bölümler | Ölçülebilir maddeler (Bölüm 6); `SubmitContractCommand` için §21 satırı (BL-501 yol `b`); sahip kararı R-5 (2026-11-30): davranışı değişen `CreateContract`, `UpdateContract`, `ActivateContract`, `TerminateContract` de aynı dilimde denetime bağlanır (defterden dört satır çıkar; Revizyon 4: `TerminateContract` davranış değiştirmeden CT önerisiyle; yeni `WithdrawContractCommand` ilk gününden işaretli); `data_mode`, `## Teslim dilimleri`, Repo Scope satırları (`WP-PROC-COMMON-01` Bölüm 5 ile **tek revizyonda**) |

**MOD-0145**

| # | Yer | Taslak |
|---|---|---|
| R-6 | §3 Commands / API | + `RecordBidEvaluation` — `POST /api/sourcing/events/{rfxId}/bids/{bidId}/evaluation`, gövde `{ evaluationScore }` (ondalık metin, ≥ 0; aralık ve ağırlık kuralı **yok** — ASSUMPTION-SRC-03: algoritma koda gömülmez, puanı insan girer). `Idempotency-Key` zorunlu |
| R-7 | §3 / §14 Permissions | Soru 2 = (a): + `procurement.sourcing.evaluate` (yeni anahtar; `evaluate` fiili rol köprüsünde var). Soru 2 = (b): `procurement.sourcing.award` altında, yeni anahtar yok |
| R-8 | §8 / §12 | Puan yalnız `Published` ya da `Evaluating` RFx'in kendi teklifine yazılır; ilk puanla RFx `Published → Evaluating` olur (ASSUMPTION-SRC-02'nin "skorlama" tetiği; "ilk teklif" tetiği §12 ile çeliştiği için kullanılmaz) ve **teklif kabulü kapanır** (bugünkü kural: teklif yalnız `Published`). **Paket Revizyon 3 (sahip kararı V-3):** puan yalnız kapanış tarihi geçmişse ya da kapanış tarihi yoksa yazılabilir; kapanış tarihi gelmemiş RFx'te 409 `INVALID_STATE` — ilk puan teklif kabulünü kapanış tarihinden önce kapatamaz. `Evaluating`'de puan değiştirilebilir (Karar notu — Revizyon 7, H-7: güncel `If-Match` ile; eski sürüm 409 `CONCURRENCY_CONFLICT`); `Awarded` / `Draft` / `Closed` / `Cancelled` RFx'te 409 `INVALID_STATE`; başka RFx'in teklifi 404 |
| R-9 | Ödül | `AwardRfxEvent` değişmez (kazanan elle seçilir; en yüksek puan zorunlu değildir). **Revizyon 4 (sahip kararı W-1):** ödül yalnız kapanış tarihi geçtikten sonra ya da kapanış tarihi yoksa verilir; aksi 409 `INVALID_STATE`, hiçbir şey yazılmaz (MOD-0145 §8). Ödülde RFx belgesine gömülü, yalnız eklenen `RfxAwarded` kaydı yazılır: yük = ödül yanıtının mevcut alanları (`rfxId`, `awardedBidId`, `awardedSupplierId`, `rationale`, `decidedAt`) + kazanan teklifin `evaluationScore`'u (varsa). Olay yolu bağlanınca yayınlanır (GRN emsali). Aynı anahtarla tekrar ikinci kayıt yazmaz |
| R-10 | §21 | `RecordBidEvaluationCommand` BL-501 yol `b`. Sahip kararı R-5 (2026-11-30): `AwardRfxEventCommand` de aynı işte BL-501'e bağlanır (defterden bir satır çıkar) — §16 madde 4'teki "rationale + evaluationScore audit'e yazılır" ancak böyle karşılanır. Kayda puan ve gerekçe **değer olarak** yazılır mı — revizyonda `audit-trail-standard.md` §3'e göre ölçülür |
| R-11 | Sözleşme | `sourcing.openapi.yaml` 1.1.0 → **1.2.0, yalnız eklemeli** (Karar notu — Revizyon 7: numara dilim başında `origin/main` + bir küçük sürüm; aynı sürüm H-7'nin `Bid.version`, zorunlu `If-Match` ve ayrı 409 bileşenini taşır): `recordBidEvaluation` işlemi; (paket Revizyon 3, F-4: Revizyon 2'nin saydığı isteğe bağlı `RfxAwardedEvent` şeması 1.2.0'a **yazılmaz** — hiçbir yanıtta kullanılmıyor; olay yolu gelince eklenir); `createRfxEvent` işlemine, kodun bugün döndüğü 404 yanıtı (mevcut `UnknownReference` bileşeni) — CT kararı 2026-11-30 |
| R-12 | §16 / §17 / standart bölümler | Ölçülebilir maddeler (Bölüm 6); `data_mode`, `## Teslim dilimleri`, Repo Scope (`WP-PROC-COMMON-01` Bölüm 5 ile tek revizyonda) |

Risk: MOD-0145 yeni uç + (Soru 2 = (a) ise) yeni izin + sözleşme sürümü → **HIGH**; MOD-0144 yeni uç + sözleşme sürümü + kural değişikliği → **HIGH** (ilk onay).

## 5. Yapılacak iş (revizyonlar onaylandıktan sonra) ve dosyalar

Kök: `services/Diten.ProcurementService/`. Her dilim ayrı kısa dal ve ayrı PR (Bölüm 8).

| Dilim | İş | Dosyalar |
|---|---|---|
| DL-0 (kodsuz) | Bölüm 4 taslakları iki pakete işlenir; inceleme + onay satırları | iki paket dosyası; `execution/approvals/{reviews,approvals}.tsv`; `docs/records/reviews/MOD-0144/**`, `MOD-0145/**` |
| DL-1 | MOD-0144 servis: `InReview`, `Expired`, para birimi | `src/…Application/Features/Contract/Commands/SubmitContractCommand.cs`, `Handlers/CommandHandlers/SubmitContractHandler.cs`; türetme fonksiyonu (öneri `Features/Contract/ContractEffectiveStatus.cs`) ve onu kullanan `ContractMapping.cs`, `Handlers/QueryHandlers/ListContractsHandler.cs`, `GetContractByIdHandler.cs` (Revizyon 4: `TerminateContractHandler.cs` ve `ActivateContractHandler.cs` türetmeyi kullanmaz — W-5, W-4); Revizyon 4 (W-5): `Commands/WithdrawContractCommand.cs`, `Handlers/CommandHandlers/WithdrawContractHandler.cs`; `ContractModels.cs` (`DefaultCurrency` kalkar), `CreateContractHandler.cs`, `UpdateContractHandler.cs` (para birimi kuralı handler'da; `Validators/**` dosyalarına kural **eklenmez** — paket Revizyon 3, ortak F-1: doğrulayıcı hatası 400 döner); `ActivateContractHandler.cs`'te sahte `WF-` üretimi kalkar (paket Revizyon 3, sahip kararı V-8); `Persistence/**` (liste süzgeci; denetim için işlem); `src/…Api/Controllers/ContractsController.cs` (`submit` ucu; Revizyon 4: `withdraw` ucu); `docs/analysis/contracts/contracting.openapi.yaml` (1.2.0); `tests/…/Contracting/**`; sahip kararı R-5: dört mevcut komutun denetim işareti, `tests/architecture/audit-ledger/Diten.ProcurementService.md` (dört satır **çıkar**) ve `tests/architecture/TenantArchitecture.ArchitectureTests/AuditTrailStandardTests.cs` (`Debt` dört azalır) |
| DL-2 | MOD-0145 servis: `Evaluating`, `evaluationScore`, `RfxAwarded` | `Features/Sourcing/Commands/RecordBidEvaluationCommand.cs`, `Handlers/CommandHandlers/RecordBidEvaluationHandler.cs` (doğrulayıcı dosyası **yazılmaz** — paket Revizyon 3, F-1: kural handler'da, 422); `AwardRfxEventHandler.cs` (olay kaydı; denetim bildirimi; Revizyon 4, W-1: kapanış kapısı); `Domain/Entities/RfxEvent.cs` (gömülü olay kaydı); `SourcingModels.cs`, `SourcingMapping.cs`; `Persistence/**`; `src/…Api/Controllers/SourcingController.cs` (`evaluation` ucu); `docs/analysis/contracts/sourcing.openapi.yaml` (DL-2 eklemeli sürümü; numara dilim başında — Karar notu Revizyon 7); `tests/…/Sourcing/**`; `tests/architecture/audit-ledger/Diten.ProcurementService.md` (yalnız `AwardRfxEventCommand` satırı **çıkar**) ve `tests/architecture/TenantArchitecture.ArchitectureTests/AuditTrailStandardTests.cs` (`Debt` bir azalır) — sahip kararı R-5 |
| DL-3 | Web + manifest (7 dil) | `frontend/Diten.Web/Controllers/{Contracts,Sourcing}Controller.cs` (proxy eylemleri); `Views/Procurement/Contracts/{Details,_Form}.cshtml` ("İncelemeye gönder" düğmesi; para birimi alanı ve ipucu metni — Soru 1'e göre zorunlu işareti); `Views/Procurement/Sourcing/Details.cshtml` (teklif satırında puan girişi); `wwwroot/assets/js/Procurement/{Contracts,Sourcing}/{details,form,index}.js`; `Resources/Views/Procurement/{Contracts,Sourcing}/*.{en,tr,fr,es,zh,ar,ru}.resx`; `src/…Api/ModuleRegistration/{Contracting,Sourcing}ManifestProvider.cs` (`SUBMIT`, `EVALUATE` eylemleri); `frontend/Diten.Web.Tests/Procurement/**` |

Değişmeyecekler: `PublishRfxEventHandler`, `SubmitBidHandler` (teklif kapısı zaten `Published` ister — `Evaluating`'de kendiliğinden
kapanır; satır değişmez, testle sabitlenir), `CreateRfxEventHandler`; MOD-0141 / 0142 / 0143 dosyaları; `ocelot.json`
(`/api/contracts/{everything}` ve `/api/sourcing/{everything}` rotalarının yeni alt yolları taşıdığı iş başında ölçülür; taşımıyorsa
integration-agent işi açılır); `.antigravity/**`; Governance rol köprüsü (`evaluate` fiili var; `Perm.Entity` etiket satırı gerekiyorsa
XMC-001 — önce sorulur). Mevcut "USD" kayıtları taşınmaz: kullanıcının yazdığı USD ile varsayılan USD ayırt edilemez (rapora yazılır).

## 6. Kabul kriterleri

**MOD-0144 (DL-1)**

- **AC-1:** `POST /api/contracts/{id}/submit` taslak sözleşmeyi `InReview` yapar; `InReview` / `Active` / `Terminated` sözleşmede 409
  `INVALID_STATE`; aynı `Idempotency-Key` ile tekrar ikinci geçiş yapmaz; `procurement.contracts.update` olmadan 403.
- **AC-2:** `InReview` sözleşme etkinleştirilebilir (mevcut `Activate_from_in_review_transitions_to_active` artık gerçek geçişle
  kurulur); güncellenemez ve silinemez (409). Revizyon 4 (W-5): `withdraw` ile `Draft`'a geri çekilir; sonra güncellenebilir, silinebilir,
  yeni anahtarla yeniden gönderilebilir; `InReview` dışındaki durumda `withdraw` 409; anahtarsız 422 (MOD-0144 §16).
- **AC-3:** `Active` ve `EffectiveTo` dünden eski olan sözleşme tekil okumada ve listede `Expired` görünür; `EffectiveTo` = bugün olan
  `Active` görünür; `EffectiveTo` boş olan hiç `Expired` olmaz. Saat, test edilebilir bir saat kaynağından okunur (sabit saatle test).
- **AC-4:** Liste süzgeci türetilmiş durumla çalışır: `status=Expired` yalnız süresi dolanları, `status=Active` yalnız süresi
  dolmayanları döner (aynı kayıt iki süzgeçte birden çıkmaz). ~~`Expired` sözleşmenin sonlandırılması 409; süresi geçmiş tarihle
  etkinleştirme 422.~~ Revizyon 4: `Expired` sözleşme sonlandırılır → `Terminated` (W-5); ~~süresi geçmiş tarihle etkinleştirme
  200, okumada `Expired` (W-4 dışında kalan ret kuralı yazılmaz).~~ Karar notu — Revizyon 5 (X-2): süresi geçmiş tarihle etkinleştirme
  **422 `CONTRACT_EFFECTIVE_TO_PAST`**, durum değişmez; `EffectiveTo` = bugün (UTC) 200 (MOD-0144 §16).
- **AC-5:** Para birimi (Soru 1 = (a)): boş para birimiyle oluşturma ve güncelleme 422 `VALIDATION_FAILED`, kayıt yok; kodda sabit
  para birimi **kalmaz** (kaynak ölçümü: `Features/Contract/**` altında `"USD"` 0 satır). (Soru 1 = (b) ise: boş para birimi şirketin
  MDM'deki taban para birimiyle dolar; MDM erişilemezse 503, kayıt yok.)
- **AC-6:** Şirket ve kiracı izolasyonu: başka şirketin / kiracının sözleşmesine `submit` 404.

**MOD-0145 (DL-2)**

- **AC-7:** `POST /api/sourcing/events/{rfxId}/bids/{bidId}/evaluation` `Published` RFx'in teklifine puan yazar; RFx `Evaluating` olur;
  teklif okumasında `evaluationScore` döner (ondalık metin). Kayan noktalı sayı, negatif ya da boş puan 422. Paket Revizyon 3 (sahip kararı V-3): ölçüt kapanış tarihi geçmiş ya da olmayan RFx ile kurulur; kapanış tarihi gelmemiş RFx'te puan 409 `INVALID_STATE`, RFx `Published` kalır.
- **AC-8:** `Evaluating` RFx'e yeni teklif 409 `INVALID_STATE` (teklif kaydı yok); ikinci teklifin puanı yazılabilir; yazılmış puan
  değiştirilebilir (Karar notu — Revizyon 7, H-7: güncel `If-Match` ile; eski sürüm ya da eşzamanlı ikinci yazan 409 `CONCURRENCY_CONFLICT`); `Awarded` RFx'te puan 409; başka RFx'in teklifi 404; izin (Soru 2'ye göre) olmadan 403.
- **AC-9:** Yaşam döngüsü uçtan uca: `Draft → Published → Evaluating → Awarded` (paket §16 madde 5); puan yazılmadan `Published`'dan
  ödül de çalışmaya devam eder (mevcut testler değişmeden yeşil). Revizyon 4 (W-1): ödül yalnız kapanış tarihi yoksa ya da geçmişse;
  kapanış tarihi gelmemiş RFx'e ödül 409 `INVALID_STATE`, RFx `Published` kalır, yeni teklif kabul edilir (MOD-0145 §16).
- **AC-10:** Ödülde RFx belgesine tek `RfxAwarded` kaydı yazılır (R-9 alanları; kazanan teklifin puanı varsa içinde); aynı anahtarla
  tekrar ikinci kayıt yazmaz; ödül başarısızsa kayıt yok.
- **AC-11:** Şirket ve kiracı izolasyonu: başka şirketin / kiracının RFx'ine puan 404.

**Denetim ve sözleşme**

- **AC-12:** `SubmitContractCommand`, (Revizyon 4) `WithdrawContractCommand`, `RecordBidEvaluationCommand` ve sahip kararı R-5 ile `AwardRfxEventCommand`, `CreateContractCommand`, `UpdateContractCommand`, `ActivateContractCommand`, `TerminateContractCommand` BL-501 ile
  denetlenir: başarılı komut iş verisiyle aynı Mongo işleminde bir kayıt bırakır; başarısız komut ve yazmadan biten tekrar bırakmaz.
  `AuditTrailStandardTests` yeşil; "Bilinen borç"a satır **eklenmez**; beş satır çıkar (DL-1: dört, DL-2: bir) ve `Debt` sabiti aynı değişikliklerde azalır.
- **AC-13:** İki sözleşmenin 1.2.0 sürümü (Karar notu — Revizyon 7: numara dilim başında `origin/main` + bir küçük sürüm; MOD-0144'te paket Revizyon 4'ten beri aynı kural) yalnız eklemelidir (önceki sürüme karşı silinen / değişen yol, işlem, parametre, alan, enum,
  `required`, yanıt kodu **0**); `createRfxEvent` işlemine 404 yanıtı eklenir (CT kararı 2026-11-30).

**Web (DL-3)**

- **AC-14:** Sözleşme Details'te "İncelemeye gönder" yalnız taslakta ve `update` izni olana çizilir (Revizyon 4, W-5: "Taslağa geri çek" yalnız `InReview`'da ve `update` izni olana; "Sonlandır" görünen `Expired`'da da); RFx Details'te puan girişi yalnız
  `Published` / `Evaluating` RFx'te ve izni olana çizilir; onay kutusu, başarı ve hata metinleri 7 dilde; ham kod yok.
- **AC-15:** Sözleşme formunda para birimi alanının zorunluluğu ve ipucu metni yeni kuralla aynıdır (7 dil); süzgeçte `InReview` ve
  `Expired` seçenekleri gerçek kayıt döndürür.
- **AC-16:** Manifestte yeni eylemler (ve varsa yeni izin) rol ekranında etiketli görünür (ham anahtar yok).

**Ortak**

- **AC-17:** Procurement tam suite, mimari testler, Web testleri ve vitest: dilim başına göre yeni kırmızı yok; atlanan Mongo testi yok.
  Değişen mevcut testler ikidir: `ContractingBackendTests.cs:230` (sabit para birimi beklentisi) ve — paket Revizyon 3, sahip kararı V-8 — `ContractingBackendTests.cs:288-289` (etkinleştirmede `WF-` kimliği beklentisi); ikisi de yeni kurala göre yeniden yazılır, silinmez.

## 7. Testler ve sabotajlar

- **Handler testleri:** `Contracting/ContractingBackendTests.cs`, `Sourcing/SourcingBackendTests.cs`'e ek (mevcut desen).
- **Gerçek ana makine + gerçek Mongo** (`ProcurementApiFactory`, `ProcurementMongoReplicaSet`; 27017–27021 ve ≥49152 dışı; ortak
  geliştirme Mongo'su yok): yeni uçların izin matrisi, izolasyon, türetilmiş durumun **Mongo süzgecinde** doğru çalışması (AC-4),
  denetim kaydı sayımı.
- **Sözleşme fark testi** (AC-13). **Web:** `frontend/Diten.Web.Tests/Procurement/**` + vitest (BL-586: "İncelemeye gönder" `chord`).

| # | Sabotaj (üretim kodunda tek değişiklik) | Kırmızı olması gereken |
|---|---|---|
| S1 | `SubmitContractHandler` durum denetimini atlar | `Active` sözleşmede 409 testi (AC-1) |
| S2 | `submit` ucundan `[HasPermission]` silinir | 403 testi (AC-1) |
| S3 | Türetme fonksiyonu hep saklanan durumu döner | `Expired` okuma ve liste testleri (AC-3, AC-4) |
| S4 | Türetmede `>` yerine `>=` (bugün biten sözleşme de `Expired`) | "`EffectiveTo` = bugün → `Active`" testi (AC-3) |
| S5 | Liste süzgeci saklanan durumu kullanır | `status=Active` süresi dolanı döndürmez testi (AC-4) |
| S6 | ~~`TerminateContractHandler` saklanan durumu kullanır~~ Revizyon 4 (W-5): `TerminateContractHandler` görünen durumu kullanır (yalnız görünen `Active`) | ~~`Expired` sonlandırma 409 testi~~ "`Expired` sözleşme sonlandırılır" testi (AC-4) |
| S7 | `CreateContractHandler`'a sabit para birimi geri konur | boş para birimi 422 testi + kaynak ölçüm testi (AC-5) |
| S8 | `UpdateContractHandler`'da aynı | güncelleme 422 testi (AC-5) |
| S9 | `RecordBidEvaluationHandler` RFx durumunu değiştirmez | `Evaluating` testi (AC-7) ve "yeni teklif 409" testi (AC-8) |
| S10 | Puan doğrulaması silinir (kayan nokta / negatif geçer) | 422 testleri (AC-7) |
| S11 | Teklifin RFx'e ait olduğu denetimi silinir | başka RFx'in teklifi 404 testi (AC-8) |
| S12 | `Awarded` RFx'te puan engeli silinir | 409 testi (AC-8) |
| S13 | `AwardRfxEventHandler` olay kaydını yazmaz / tekrarında ikinci kez yazar | `RfxAwarded` testleri (AC-10) |
| S14 | Bir komuttan `ICentralAuditDeclaration` ya da enlist çağrısı silinir | denetim testi / `AuditTrailStandardTests` (AC-12) |
| S15 | Depo süzgecinden `LegalEntityId` (ayrı koşuda `TenantId`) çıkarılır | izolasyon testleri (AC-6, AC-11) |
| S16 | Details'te düğme / puan girişi izin koşulu silinir | Web testleri (AC-14) |

Her sabotaj için bozuk hâlde kırmızı test adı + geri alınmış hâlde yeşil, çıktısıyla; sonunda `git status` temiz.

## 8. Dal kuralı ve test komutları

- **Dal (P-5):** her dilim `origin/main`'den ayrı kısa dal + ayrı PR (öneri: `docs/procurement/mod-0144-0145-rev-states`,
  `feature/procurement/mod-0144-dl-states`, `feature/procurement/mod-0145-dl-states`, `feature/procurement/mod-0144-0145-states-web`).
  `main`'e commit yok; hat dalında çalışılmaz; stage yalnız açık dosya yoluyla. Push ve PR P-5 kararıyla izinli; merge Ali / Beste
  onayıyla. Push öncesi `origin/main` birleştirilir, ölçüm yenilenir.
- **Procurement tam suite (süzgeçsiz), çıktı dosyaya:**
  `dotnet test services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests/Diten.ProcurementService.Api.Tests.csproj -c Release --logger "trx;LogFileName=wp-0144-0145-states.trx" > <kanıt klasörü>/procurement-suite.txt 2>&1`
  — `DITEN_TEST_MONGOD` gerekli; **27017 kullanılmaz**; aynı anda ikinci Procurement suite koşusu yok.
- **Mimari testler:** `dotnet test tests/architecture/TenantArchitecture.ArchitectureTests/TenantArchitecture.ArchitectureTests.csproj -c Release > <kanıt klasörü>/architecture.txt 2>&1`
- **Web:** `dotnet test frontend/Diten.Web.Tests/Diten.Web.Tests.csproj -c Release > <kanıt klasörü>/web-tests.txt 2>&1`; `frontend/Diten.Web` altında
  `npx vitest run > <kanıt klasörü>/vitest.txt 2>&1` (yeni izin varsa: `npx vitest run tests/role-assignments-label-ledger.test.js`).
- **Doğrulayıcı (liste dosyalarına dokunulursa):** `PYTHONUTF8=1 python3 .antigravity/scripts/verify_datatable_page.py . --area Procurement --module {Contracts|Sourcing} --reference compact --format gaps`
- **Onay ölçümü (her dilim başında ve push öncesi), iki paket:** `PYTHONUTF8=1 python3 scripts/pack_approval.py check execution/domains/procurement/module-packs/{paket}.md --ref origin/main`
- Build ve sabotaj, ana checkout'ta filo `dotnet watch` çalışıyorsa ayrı worktree'de (`-c core.autocrlf=false`).

## 9. Beste'ye sorular (öneriyle)

1. **Sözleşmede para birimi boş bırakılırsa ne olsun?** Bugün sessizce "USD" yazılıyor. (a) Kayıt reddedilsin, kullanıcı para birimini
   yazsın — hemen yapılır. (b) Şirketin taban para birimi MDM'den okunsun — Procurement'a MDM bağlantısı ve satın alma rollerine MDM okuma
   izni gerekir (MOD-0140 DL-4 ile aynı bağlantı; o iş Ali'nin cevabını bekliyor). **Öneri: şimdi (a); (b) MDM bağlantısı gelince.**
   Aynı cevap MOD-0141'deki "sipariş para birimi = şirketin taban para birimi" denetimine de uygulanır.
2. **Teklif puanını kim girsin?** (a) Ayrı bir "değerlendirme" izni olan kişi (`procurement.sourcing.evaluate`); (b) ödül kararını veren
   kişi (yeni izin açılmaz). **Öneri: (a)** — değerlendiren ile ödül veren ayrılabilsin; istenirse aynı role ikisi birden verilir.
3. **İki paketin revizyonunu kim onaylasın?** Öneri: Ali (`GMG-ERP`); yazar CT.

## 10. Teslim raporu (her dilim)

Dilim başı / sonu commit'leri; AC'ler için test adı + sonuç; S1…S16 çıktıları; suite sayıları (önce / sonra, atlanan = 0); sözleşme fark
ölçümleri; `git diff --stat` (revize paketlerin Repo Scope'u dışında dosya yok); onay ölçümü çıktıları; bilinen sınırlar (`Closed`,
`Cancelled`, saat dilimi, eski "USD" kayıtları, puanlama motoru); canlı tur (gap planı T-6: RFx → yayımla → teklif → puan → ödül →
sözleşme → incelemeye gönder → etkinleştir → sonlandır).
