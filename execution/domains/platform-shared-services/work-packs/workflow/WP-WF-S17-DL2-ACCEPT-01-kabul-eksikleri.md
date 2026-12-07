# WP-WF-S17-DL2-ACCEPT-01 — MOD-0023 §17 DL-2 kabul eksikleri (WF-S17-DL2'yi kapatma işi)

Tarih: 2026-12-07 · Veren: CT (merkez, Beste adına) · Sahip: **Beste** · Yürüten: CT + adı geçen tüketici sahipleri
Durum: **taslak (draft)** — iş listesi ölçüldü ve yazıldı; üç sahip sorusu (S-1…S-3) yanıtlanmadan kapanış kaydı yazılmaz. Bu belge kod,
commit, push ya da dağıtım izni değildir. Kod yazımı yalnız §2'de "test" diye işaretli maddelerde ve o maddenin sahibinin kendi WP'siyle olur.

- **Kaynak karar:** `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-11.md` **PP-4** (Beste, 2026-12-03): "WF-S17-DL2 kabul
  eksikleri listesi iş olarak açılır". Beste 2026-12-07: "devam edelim".
- **Neden şimdi:** MOD-0023-FU05 DL-1'in kod kapısı bu işin sonucudur. Paket `MOD-0023-FU05-…` r6d §25 **T-10** (satır 2518): "kapı, kuyrukta
  WF-S17-DL2'nin kabul kaydıdır; yalnız main'de olması yetmez"; §24 DL-1 satırı (2498) ve §18 (2080) aynı kapıyı yazar. LL-4 sırasında FU05 DL-1
  beşinci sıradadır (`ct-owner-decisions-2026-12-03-07.md:11`).
- **Liste kaynağı:** `docs/records/audits/2026-11/mod0023-s17-architecture-audit-01.md` §6 (satır 113-127, 11 madde; rapor durumu "taslak",
  ölçüm tabanı `b78dcb0b5`, 2026-11-02). Ek kaynaklar: aynı klasörün `DL2-DOGRULAMA-01.md`, `DL2-DOGRULAMA-02.md`, `DL2-TUKETICI-TABLOSU-01.md`;
  ana paket `MOD-0023-workflow-config-approval-templates.md` §17.8 (D32, satır 696-735), §17.9 (AC-W17 satır 763-765, kapanış 767-770, AC-W18 1055-1061).

## 0. Ölçüm (CT, 2026-12-07, `origin/main` @ `fa6b5d517`; salt okuma, test koşulmadı)

| # | Ölçüm | Sonuç |
|---|---|---|
| M-1 | Kuyruk satırı `execution/domains/platform-shared-services/work-packs/workflow/CT-QUEUE.tsv:3` | `WF-S17-DL2` **VERIFYING** (since 2026-11-02, kayıt `DL2-ISCI-RAPORU-01.md`); `WF-S17-DL1` (`:2`) de **VERIFYING**; `origin/main` ve CT zinciri aynı |
| M-2 | DL-2 kodu `main`'de mi | `git merge-base --is-ancestor` → `1e5615697` evet, `07caa63c1` evet (DL-1 `d30e93c36` de evet). İlk taşıyan `main` commit'i: **PR #340** birleştirmesi `bbd232fde` (2026-11-02) |
| M-3 | D32/1 (yazan ≠ birleştiren) | PR #340: açan `GMG-ERP`, birleştiren `bestepullukcu-alt` (`gh pr view 340`); iki ayrı hesap → **karşılandı** (ölçüldü) |
| M-4 | Kuyruğun durum sözlüğü | `execution/delivery/ct-queue-registry.tsv` satır `pss-wf` → sözlük **`sop7`**. `sop7`'de **`DONE` yoktur**; kapalı durum **`ACCEPTED`**'tır (`execution/delivery/ct-queue-states.tsv`). Geçişler (`execution/delivery/ct-sop7-transitions.tsv`): `VERIFYING → VERIFIED` = "doğrulama raporu PASS; testli işte `known_failures.py check` çıkış 0 (TRX)"; `VERIFIED → ACCEPTED` = "entegrasyon gerekmediği yazılı + künyeli CT kabul kaydı (CT-OPS-03)" |
| M-5 | Son `check` sonucu (DL-2 için) | Mimari süit çıkış **1** (`BİLİNEN=0 KISMEN-DÜZELDİ=1 YENİ=0 YENİ-AYRINTI=2`; birleşik dal koşusu `b78dcb0b5`, audit §5); `platform-app` çıkış 0. O günden bu yana ölçülmedi |
| M-6 | İşçinin geçici dalı `feature/pss/wf-s17-dl2-r2-wip` (`1a43e453e`) | Bu makinenin deposunda yerel ya da uzak dal olarak **yok** (`git branch -a --list "*wf-s17*"`: yalnız `origin/feature/pss/wf-s17-dl1-r1`) |
| M-7 | Kayıtta "8 boşluk" ifadesi | Depoda **yok** (`git grep` "8 boşluk" / "sekiz boşluk" / "8 eksik": MOD-0023 ile ilgili sonuç 0). Okuma §3'te |

**Sonuç (M-4):** T-10'daki "`DONE`" bu kuyrukta `ACCEPTED` olarak okunmalıdır (öneri; karar S-1). Aşağıda "kapanış" = `WF-S17-DL2` → `ACCEPTED`.

## 1. Kapanış yolu (sop7)

1. **VERIFYING → VERIFIED:** doğrulama PASS zaten var (`DL2-DOGRULAMA-01.md` "engel yok"; B-1…B-3 `DL2-DOGRULAMA-02.md` ile kapandı). Eksik
   olan **`check` çıkış 0**'dır (E-1). AC-W17 ve AC-W18 "kısmi" olduğu için doğrulama raporunun PASS sayılması E-2 ve E-3'ün kayıtlarına bağlıdır.
2. **VERIFIED → ACCEPTED:** entegrasyon gerekmez — kod PR #340 ile `main`'de (M-2); bu cümle kabul kaydına yazılır. Künyeli CT kabul kaydı (E-6).
3. Kuyruk satırının iki geçişi CT tarafından, her biri kendi kanıt kaydıyla yazılır (E-6). `reassessment_record` sütunu kabul kaydını gösterir.

## 2. Eksik listesi — audit §6'nın 11 maddesi

Sütun "DL-2 kapanışı": **GEREKLİ** = bu madde kapanmadan `WF-S17-DL2` `ACCEPTED` olmaz; **KAYIT** = kapanış kaydına bilinen açık olarak yazılır,
kapanışı bekletmez; **KAPANDI** = ölçümle kapandı; **BAŞKA** = DL-2'nin değil.

| # (audit §6) | Ne | Kanıt (bugün) | Yapılacak iş / test | Sahip | DL-2 kapanışı |
|---|---|---|---|---|---|
| 1 | AC-W15: dördüncü türetilmiş depo `WorkflowStartRecoveryStore` (S17-8) silmeme override'ı yok | `mod0023-s17-owner-decisions-05.md` S17-8: "bekçi şimdi, kapanış bir sonraki paket revizyonunda"; bekçi `WorkflowRetentionSourceGuardTests` 40/40 | Ana paketin sonraki revizyonuna madde; DL-1 kabul kaydına bilinen açık | CT (paket) | **BAŞKA** (AC-W15 DL-1'in ölçütü) — DL-1 kaydında KAYIT |
| 2 | **AC-W17** DL-2 tüketici uyumu: Platform içi geçti; Platform dışı tüketiciler ve **sahip kayıtları** yok (MDM dahil, D32/5) | `DL2-DOGRULAMA-01.md` AC tablosu "Kısmi"; `DL2-TUKETICI-TABLOSU-01.md` §1 satır 8a-12; §2 madde 7 "no consumer test … sends a start 409, a transition 409 or a Cancel 403" | Her tüketici için **ya** kendi testi yeni 409 / `idempotentReplay` karşısında yeşil **ya** sahibin "bu durumu hiç göndermez" kaydı + kod satırı (§17.9 AC-W17). Satırlar: **E-2a** Inventory (8a, 8b), **E-2b** CRM (9a-9d), **E-2c** MDM (10a-10c; D32/5 gereği **test zorunlu**, kayıt yetmez: `GatewayWorkflowClient` `by-objects` / `history` tüketici testi), **E-2d** Web (11a-11c), **E-2e** Treasury ("kod yok", satır 13), **E-2f** HCM (ölü istemci, satır 12 — "uyumlu tüketici sayılmaz" kaydı). B-4 okuması (yarım başlatmada `DueAt` 409'u DL-2'nin değil) E-2'nin Tasks satırına yazılır | tüketici sahipleri (S-2); toplayan CT | **GEREKLİ** |
| 3 | **AC-W18** Cancel tekrarı: üç test geçti; **sahip kaydı** yok (Timesheet withdraw, Diten.Web `cancelTask`) | `DL2-DOGRULAMA-01.md` "W18 Kısmi"; ana paket 1061 | **E-3a** TimeEntry `TimesheetApprovalService.cs:230-271` (`timesheet-withdraw:{approvalTaskId}`) sahibinin kaydı; **E-3b** Web `workflow.api.js:127-136` `cancelTask` sahibinin kaydı. Kayıt: aynı anahtarla başka aktörün tekrarı ne alır, tüketici onu nasıl işler, kod satırı | E-3a **Ali** (TimeEntry / Tasks, CC-2); E-3b **merkez** (ortak Web 2026-12-01'den beri merkezde) | **GEREKLİ** |
| 4 | AC-W3 (DL-1) tüketici kanıtı: MDM `GatewayWorkflowClient` testi ve Web geçmiş gövdesi testi sahiplerde | `DL1-DOGRULAMA-01.md` | MDM tüketici testi (E-2c ile **aynı test dosyası**, bir kez yazılır); Web geçmiş gövdesi testi | MDM sahibi (S-2), merkez (Web) | **BAŞKA** (WF-S17-DL1'in) — ama DL-2 `depends_on WF-S17-DL1`; öneri S-3 |
| 5 | O-S17-1 kişisel veri silme yöntemi (hukuk görüşü) | ana paket §17.8/4; kapanış metni (767-770): "O-S17-1 does not block the slices" | Karar; ilk silme isteğinden önce | Beste + hukuk / veri koruma | **KAYIT** |
| 6 | TRM-15 açık | kapanış koşulu (767-770): AC-W1…W17 geçti + Platform derlemesi yeşil + her AC-W3 / AC-W17 sonucu sahibinin kanıtına bağlı + yazar dışı birleştirme | E-1…E-3 ve DL-1 kaydı bitince TRM-15 kapanış kaydı (ayrı satır) | CT | **KAYIT** (DL-2 kapanışının sonucu, koşulu değil) |
| 7 | Cancel'ın geç ikizi: 409 `WORKFLOW_TASK_INVALID_STATE` mümkün | `DL2-ISCI-RAPORU-01.md` "Açık kayıtlar" | Davranış değişmez; kabul kaydına bilinen davranış olarak | CT | **KAYIT** |
| 8 | Zaman çizelgesi geri çekme açığı (yarım başlatmada "iptal edecek görev yok" başarı döner) | `TIMESHEET-CANCEL-GAP.md` | MOD-0280-FU01 kulesinin işi | Ali (TimeEntry) | **BAŞKA** |
| 9 | Karar isteyen tüketici bulguları | `DL2-TUKETICI-TABLOSU-01.md` §2 madde 1-5 | Her biri için tek karar: **9a** Inventory karantina yeniden gönderimi (aynı anahtar, değişebilen olgular → her denemede 400); **9b** Görev Merkezi anahtarı (kayıp yanıttan sonra yeni gerekçe/imza → 409, ekranda kodun karşılığı yok); **9c** Tasks `DueAt` için supersede testi; **9d** CRM / MDM başlatmasında başka kişinin 400'ü (K1 gereği, test yok); **9e** Web konsolu sözcükleri. CT önerisi: hepsi **izlenen ayrı iş**, DL-2'yi bekletmez; 9b kullanıcıya görünen davranıştır, en önce o | Beste (S-2 ile birlikte) | **KAYIT** (karar verilip kayda yazılmalı; karar içeriği kapanışı bekletmez) |
| 10 | İşçinin geçici dalı `feature/pss/wf-s17-dl2-r2-wip` | M-6: bu makinede yok | Kabul kaydına "ölçüldü, dal yok" | CT | **KAPANDI** (ölçüm) |
| 11 | DL-2'nin `main`'e girişi | M-2, M-3: PR #340, `bbd232fde`; yazan ≠ birleştiren | Kabul kaydına | CT | **KAPANDI** (ölçüm) |

**Audit §6'da olmayan ama kapanış için gereken iki iş** (sop7 geçişinden gelir):

| # | Ne | Kanıt | Yapılacak iş / test | Sahip | DL-2 kapanışı |
|---|---|---|---|---|---|
| E-1 | `known_failures.py check` çıkış 0 (VERIFIED şartı) | M-5: son ölçüm çıkış 1 (2026-11-02). Üç sebep o gün DL-2 dışıydı: iki `AuditTrailStandardTests` (e-imza komutları), `DocsPathGuardTests` mesaj parmak izi | `origin/main` tabanında (CT'nin verdiği commit) **mimari süit** + **Platform `~Workflow` + `TimesheetApprovalHttpMongoTests`** koşusu, TRX, `check --suite …`. Çıkış 1 ise: kırmızıların DL-2 dışı olduğu `main`'de aynı gün ölçülerek gösterilir ve **bilinen kırmızı kaydı tazelenir** (CT şartı atlamaz — `DL1-DOGRULAMA-01.md`). Ortam: Platform makine çapında Mongo kilidi — aynı anda iki Platform koşusu yok; LF ayrık worktree; ana checkout'ta derleme yok | CT | **GEREKLİ** |
| E-6 | Künyeli CT kabul kaydı + iki kuyruk geçişi | M-4 | `docs/records/acceptance-reports/2026-12/mod0023-s17-dl2-kabul-01/` altında kabul kaydı (künye CT-OPS-03): E-1 TRX'leri, E-2 / E-3 kayıtlarının yolları, madde 1, 5-11'in KAYIT satırları, "entegrasyon gerekmez — PR #340"; ardından `CT-QUEUE.tsv` satır 3: `VERIFYING → VERIFIED → ACCEPTED` | CT | **GEREKLİ** |

### 2.1 WF-S17-DL2'yi kapatan küme (özet)

**E-1 + E-2 (audit #2) + E-3 (audit #3) + E-6** — ve audit #9'un beş kararının kayda yazılması (içerik serbest). Öteki maddeler kapanışı bekletmez.
WF-S17-DL1'in kapanışı ayrıca audit #1 (KAYIT) ve #4'ü (GEREKLİ) ister; ikisini aynı kabul kaydında kapatmak önerilir (S-3).

## 3. "8 boşluk" ne demek

Depoda bu ifade yok (M-7); Beste'nin duyduğu sayı sözlü bir özettir. Kayıtlarda **sekiz** çıkan iki liste var, ikisi de aynı işe bakar:

- **(a) CT okuması — audit §6'nın gerçek boşlukları:** 11 maddeden üçü boşluk değildir: #10 (geçici dal — ev işi, bugün yok), #11 (`main`'e giriş —
  2026-11-02'de PR #340 ile kapandı) ve #8 (başka kulenin işi, MOD-0280-FU01). Kalan **8**: #1 AC-W15, #2 AC-W17, #3 AC-W18, #4 AC-W3,
  #5 O-S17-1, #6 TRM-15, #7 Cancel geç ikizi, #9 tüketici kararları.
- **(b) Tüketici tablosunun "karar isteyen bulguları":** `DL2-TUKETICI-TABLOSU-01.md` §2'de tam **8** madde var (Inventory yeniden gönderim, Görev
  Merkezi anahtarı, Tasks `DueAt`, CRM / MDM başlatma 400'ü, Web konsolu, HCM ölü istemci, ölçülmeyenler, `idempotentReplay`'i kimsenin
  okumaması). Bunların beşi audit #9'dur.

Öneri: Beste'ye (a) olarak söylenir — "11 maddelik listenin 8'i gerçek boşluk; DL-2'yi kapatmak için bunlardan **ikisi** (AC-W17, AC-W18)
kapanmalı, artı bir test koşusu ve kabul kaydı" (S-4 ile teyit).

## 3.1 Kurallar

- **Kiracı / yetki / dil:** bu iş kod değiştirmez; E-2 / E-3 testleri yazılırsa kendi modüllerinin WP'siyle ve kurallarıyla (Çekirdek 2-4).
- **XMC-001:** Inventory, CRM, MDM, TimeEntry / Tasks dosyalarına CT dokunmaz; sahibine sorulur. E-2c MDM testi MDM sahibinin işidir (D32/5).
- **Git:** CT zincirinde yerel commit; push / PR yok (sahip onayı). `.antigravity/**` ve `ocelot.json` kapsam dışı.

## 4. Açık sorular

| # | Soru | Sahip | Öneri |
|---|---|---|---|
| S-1 | T-10'daki "`DONE`", sop7 kuyruğunda `ACCEPTED` olarak okunsun mu? | Beste (T-10 sahibi) | Evet; FU05 paketinin sonraki revizyonunda T-10 metni düzeltilir (bu belge paketi değiştirmez) |
| S-2 | AC-W17 tüketici sahipleri kim: Inventory, CRM, MDM satırlarının kaydını / testini kim yazar? Web merkezde; TimeEntry / Tasks Ali'de | Beste | Inventory ve Web merkez; CRM ve MDM için ad gerekli (TBD) |
| S-3 | WF-S17-DL1 ve WF-S17-DL2 tek kabul kaydında birlikte kapatılsın mı? (DL-2 DL-1'e bağlı; MDM testi ikisinde ortak) | Beste | Evet, tek kayıt, iki kuyruk satırı |
| S-4 | "8 boşluk" §3 (a) okumasıyla mı kastedildi? | Beste | (a) |
| S-5 | E-3a: Timesheet withdraw kaydını Ali mi yazar, yoksa CT okuyup Ali onaylar mı? | Ali | CT taslak yazar, Ali "doğru" der |

## 5. Tahmini boyut

E-1: bir yarım gün (Platform ~45 dk tam koşu + mimari + kayıt). E-2: MDM tüketici testi 0,5-1 gün (MDM sahibi); öteki satırlar okuma + kayıt,
satır başına ~1 saat. E-3: iki kayıt, ~2 saat. E-6: ~2 saat. Toplam **~2-3 iş günü**, çoğu sahip yanıtını bekler.
