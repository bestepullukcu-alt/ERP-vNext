# Zaman Çizelgesi (MOD-0280-FU01): 10 Ocak paket eki

> **PAKETE İŞLENDİ, 2026-12-25.** 45 bloğun hepsi işlendi. İlk işlenen sürüm `82286dfc…` incelendi (KOŞULLU,
> `docs/records/reviews/MOD-0280-FU01/2026-12-25-82286dfc.md`); F-10…F-17 düzeltmeleri pakete yazıldı.
> İkinci inceleme (`2026-12-25-adec0bc8.md`, KOŞULLU) F-18 ve F-19'u buldu; ikisi de pakete yazıldı, saat değişmedi. Paketin şimdiki sha256'sı
> `ef626ee5abb78076163cd742cc64d6941fef3508ed9fa2f981421dab65185346`. Bu düzeltmeler §4'te yoktur; yalnız pakettedir.
> Bu, paketin onayı **değildir**: yeni sürüm bağımsız inceleme ve kendi onay satırını bekler; DL-6 da yeniden onay ister.
> Sahip J-1…J-7'yi öneri yönünde verdi, 8 saatlik günü onayladı (`docs/roadmap/plans/four-modules-2027-01-10-work-ledger.md`, madde 83).
> §4 kararlardan önceki metindir. Pakette karar cümleleri "verildi" diye yazıldı: E-01, E-17, E-32, E-33, E-37, E-38, E-39, E-41, E-42, E-43,
> E-44; ayrıca başlıktaki `decided_by`. Fark olan yerde **paket geçerlidir**. §5'teki ters karar metinleri kullanılmadı; §5.1 sonraki sürümün işidir.
>
> İnceleme: B1…B10 ve C1…C3 bulguları kapandı (`docs/records/reviews/MOD-0280-FU01/2026-12-25-PACK-ADDENDUM-DRAFT-v2.md`, UYGUN).
> Bu dosya module pack değildir; kod, commit ya da dağıtım izni vermez.
> Blokların dayandığı eski paket: `execution/domains/human-capital-management/module-packs/MOD-0280-FU01-time-entry-weekly-timesheet.md`,
> sha256 `6e95726df08bd98d274a2cf3a69b058018d349ae1f64660c0939afc9d3631472`. Satır numaraları bu sürümündür.

| Bilgi | Değer |
|---|---|
| Tarih | 2026-12-25 |
| Dayanak | `JANUARY-2027-SCOPE-DRAFT.md` (aynı klasör), sürüm 3, sha256 `40e25f3ab8d1d0e5fc4248a9e01d5f5be4ad5f82c3d7191fe091b08755a6bb6e`; incelemesi UYGUN: `docs/records/reviews/MOD-0280-FU01/2026-12-25-january-scope-draft-v3.md` |
| Bu ekin incelemesi | `docs/records/reviews/MOD-0280-FU01/2026-12-25-PACK-ADDENDUM-DRAFT.md` (`f7f43f59…` için KOŞULLU); kapanış: `…-DRAFT-v2.md` (`0b83971f…` için UYGUN) |
| Ekim bulguları | `docs/records/reviews/MOD-0280-FU01/2026-10-22-17f29160.md` ve `…-ct-karsilastirma-01.md` |
| Nasıl hazırlandı | Paket ve kod okundu. Eski metinler betikle alındı. Servis, test ve tarayıcı çalıştırılmadı; canlıya bakılmadı |
| Dil | Pakete girecek metin İngilizcedir (paketin dili); açıklamalar Türkçedir |

## 1. Kısa cevap

- **Ne eklenir:** on küçük iş (K0–K9), üç teslim diliminde: **DL-8** (K0–K3, inmez), **DL-9** (K9, K7, K8, K6, K4), **DL-10** (K5, yardım).
- **Ne düzelir:** Ekim incelemesinin dokuz bulgusunun (F-1…F-9) paket metni. F-1’in testi (T-49) ayrı kalır, sayaç açılmadan önce yazılır.
- **Ne eklenmez:** yeni uç, izin anahtarı, tablo, port numarası ya da ağ geçidi satırı yoktur.
- **Süre:** kod 31,25–35,5 saat, kurulum ve deneme 6 saat, **toplam 37,25–41,5**. İlk işlenen sürümden 3,5–5 saat çok; fark F-10…F-14 (§3).
- **Sahipten beklenen:** yedi karar (J-1…J-7) 2026-12-25'te öneri yönünde **verildi**. Kalan: yeni paket sürümünün onayı. 10 Ocak kodunu 5 ve 7 etkiler; 1 ve 6 tersine dönerse iş ve saat eklenir (§5).

## 2. Sıra: paket ne zaman değişir

1. Sahip yedi kararı verir. Tersine dönen kararda §5’teki cümleler değişir.
2. Bu ek bağımsız incelenir; bulgular burada düzeltilir.
3. §4’teki bloklar pakete işlenir. Her “Eski” metin paketin o günkü hâlinde bir kez bulunmalıdır; bulunmazsa durulur.
4. Yeni paket bağımsız incelenir ve **kendi sha256’sıyla** onay satırı alır. Ürün kodu yoluna dokunduğu için yüksek risklidir; onaylayan, paketi yazmamış biridir.
5. DL-8 dağıtılır, kabul edilir; sonra DL-9 ve DL-10.

DL-6’nın (ekip toplamları) onayı paketin eski hâlinindir (`120caffe…`). Yeni sürümde o da yeniden inceleme ve onay ister.

## 3. Dilimler ve saat

| Sıra | İş | Dilim | Saat | Kabul | Test |
|---|---|---|---|---|---|
| 1 | K0 Kayıt ve hafta yükleme sırasında yazılan kaybolmasın | DL-8 | 4–5,5 | K0-1…K0-10 | T-39 |
| 2 | K1 Onaylayan ne onayladığını görsün | DL-8 | 7–8,5 | K1-1…K1-8 | T-40 |
| 3 | K2 Eksik gün ve geçersiz süre | DL-8 | 4,5–4,75 | K2-1…K2-6 | T-41 |
| 4 | K3 Biten görevler listede | DL-8 | 3,75–4,25 | K3-1…K3-6 | T-42 |
| 5 | K9 “8.30” tahmin edilmez | DL-9 | 0,5–1 | K9-1…K9-2 | T-48 |
| 6 | K7 Kategori yoksa doğru neden | DL-9 | 1 | K7-1 | T-46 |
| 7 | K8 İlk tıklama çalışsın | DL-9 | 2 | K8-1 | T-47 |
| 8 | K6 Plan ve elle satır tek satır | DL-9 | 1 | K6-1 | T-45 |
| 9 | K4 Telefonda not ve tatil adı | DL-9 | 3 | K4-1…K4-2 | T-43 |
| 10 | K5 Yazılı yardım | DL-10 | 4,5 | K5-1…K5-3 | T-44 |
| | **Kod toplamı** | | **31,25–35,5** | | |
| | Kurulum ve deneme (E-32, §19.5) | kod yok | 6 | on adım | on deneme satırı |
| | **Toplam** | | **37,25–41,5** | | |

Dilim başına: DL-8 19,25–23, DL-9 7,5–8, DL-10 4,5 saat. Saatler ajan süresidir, kaba tahmindir. Paket ekinin yazımı ve incelemesi (3–6 saat) ayrıdır.
İnceleme ekleri kapsam taslağının saatine eklendi: K0 0,25 · K1 0,5–1 (dört ayrı kiracı düzeneği) · K2 0,25 · K3 0,25–0,5 (sayfa testi). Bu dört sayı kaba tahmindir.
Paket incelemesinin (F-10…F-14) eklediği: K0 2,75–3,75 (21 yolun kilidi, metni koruması ve bozma testleri) · K2 0,25–0,5 · K3 0,5–0,75. Aynı dosya yazıldığı için işler sırayla yapılır.
Süre yetmezse iniş sırası: K5, K4, K6, K8, K7, K9. K0–K3 inmez; yetişmezse çizelge 10 Ocak’ta gösterilmez.

**Kapsam, dosyalar, tasarım, ön koşul ve bitti tanımı** E-17’de; **kabul** E-27’de; **test ve bozma** E-29’da; **rol tablosu** E-23’te;
**kurulum, geri alma ve kanıt haritası** E-32’dedir.

## 4. Paket değişiklikleri: eski ve yeni

“Satır” paketin bugünkü satırıdır. “Eklenir” yazan blokta eski cümle değişmez; yeni metin gösterilen satırın hemen altına girer.

| Blok | Satır | Ne | Konu |
|---|---|---|---|
| E-01 | 45 | Eklenir | Yeni ekin duyurusu |
| E-02 | 109 | Değişir | Ekim karşılaştırmasının tek satırlık isteği: Blueprint adı |
| E-03 | 111 | Değişir | F-6 |
| E-04 | 608 | Değişir | F-6 |
| E-05 | 1287 | Değişir | F-6 |
| E-06 | 1464 | Değişir | F-6 |
| E-07 | 1464 | Değişir | F-6 |
| E-08 | 133 | Değişir | F-2 |
| E-09 | 881–882 | Değişir | F-2 (T3 ile gelen dokuzuncu koleksiyon da sayılır) |
| E-10 | 173 | Değişir | F-4 |
| E-11 | 186 | Değişir | K3 |
| E-12 | 189 | Değişir | F-3 |
| E-13 | 643 | Değişir | F-3 |
| E-14 | 200 | Değişir | F-4 |
| E-15 | 202 | Değişir | F-4 |
| E-16 | 203 | Değişir | F-4 |
| E-17 | 575 | Eklenir | K0–K9: kapsam, dosya listesi, sıra (§5.5 yeni) |
| E-18 | 714 | Eklenir | §11: K0–K4 ekran sözleşmesi |
| E-19 | 732 | Değişir | K7: yeni neden kodu |
| E-20 | 735 | Değişir | K0, K2, K9; karar 5 |
| E-21 | 788 | Eklenir | §13: yeni hata yolları |
| E-22 | 823 | Değişir | F-8 (bugünkü ekran) |
| E-23 | 850 | Eklenir | F-8: rol tablosu (§14.1 yeni) |
| E-24 | 903–904 | Değişir | F-1 |
| E-25 | 1101–1102 | Değişir | F-1 |
| E-26 | 766 | Değişir | F-1 |
| E-27 | 1007 | Eklenir | K0–K9 kabul maddeleri (§16) |
| E-28 | 1019–1020 | Değişir | Bozma testi şartı yeni dilimlere de uygulanır |
| E-29 | 1062 | Eklenir | T-39…T-49 ve bozma testleri (§17) |
| E-30 | 1083 | Eklenir | §18 kabul satırları |
| E-31 | 872 | Değişir | F-9 |
| E-32 | 1158 | Eklenir | F-8 ve F-9: kurulum, geri alma, kanıt haritası (§19.5–§19.7 yeni) |
| E-33 | 1183 | Eklenir | F-7 ve sonraya kalanlar (§20) |
| E-34 | 1321 | Değişir | K9 |
| E-35 | 1342 | Değişir | F-5 |
| E-36 | 1358 | Değişir | F-5 |
| E-37 | 1360–1363 | Değişir | Üç işin kuralı koşullu olur; F-1 ve karar 6 |
| E-38 | 1387 | Eklenir | Yedi karar (§21.5 yeni) |
| E-39 | 1427 | Eklenir | §23 dilim satırları |
| E-40 | 1429 | Değişir | DL eşlemesi |
| E-41 | 1450 | Eklenir | §25 açık sorular |
| E-42 | 1474 | Eklenir | Yeni sapmalar (§26) |
| E-43 | 1490 | Değişir | DL-6'nın eskiyen durumu; karar 7 |
| E-44 | 1491 | Eklenir | §27 dilim satırları |
| E-45 | 1078 | Değişir | §13 sayısına yeni yollar |

### E-01 — satır 45: Yeni ekin duyurusu

Şu satırın altına (değişmez):

```text
> version's independent review and its own approval row (CT-APR-01/02). DL-1…DL-5 are unchanged.
```

Eklenir:

```text
>
> **2026-12-25 addition — January 2027 scope (DL-8, DL-9, DL-10; §5.5).** Ten small slices (K0–K9) that make the
> delivered timesheet safe to use from 2027-01-10. They bring no new collection, endpoint, permission key, gateway
> route or plan capability. Their code waits for this version's independent review and its own approval row
> (CT-APR-01/02). DL-1…DL-5 stay as delivered; the text of DL-6 is unchanged. Sentences that rest on an owner decision
> carry a mark **J-1…J-7** (§21.5).
```

### E-02 — satır 109: Ekim karşılaştırmasının tek satırlık isteği: Blueprint adı

Eski:

```text
| Meeting, attendee response, minutes attendance | **MOD-0357** |
```

Yeni:

```text
| Meeting, attendee response, minutes attendance | **MOD-0357** (Blueprint name: Management Review & Cadence; product name: Meetings / Toplantılar) |
```

### E-03 — satır 111: F-6

Eski:

```text
**Working Calendar** (registry `CAND-CAP-0010`) + `IWorkingHoursProvider`
```

Yeni:

```text
**MOD-0362 Working Calendar & Public Holidays** (former ids: §26 C-4) + `IWorkingHoursProvider`
```

### E-04 — satır 608: F-6

Eski:

```text
| Working Calendar (`CAND-CAP-0010`) | holidays read-only |
```

Yeni:

```text
| MOD-0362 Working Calendar & Public Holidays | holidays read-only |
```

### E-05 — satır 1287: F-6

Eski:

```text
registry's `CAND-CAP-0010`; stale `CAND-CAP-0008` file name noted for CT (§26 C-4)
```

Yeni:

```text
`MOD-0362` is the canonical id; `CAND-CAP-0010` and the earlier `CAND-CAP-0008` are history (§26 C-4)
```

### E-06 — satır 1464: F-6

Eski:

```text
Registry: working calendar = `CAND-CAP-0010`; `CAND-CAP-0008` = deprecated alias of MOD-0354
```

Yeni:

```text
Registry: working calendar = `MOD-0362`; `CAND-CAP-0010` = its deprecated alias; `CAND-CAP-0008` = deprecated alias of MOD-0354, although the calendar pack once carried that id too
```

### E-07 — satır 1464: F-6

Eski:

```text
this pack uses `CAND-CAP-0010`. **Note for CT:**
```

Yeni:

```text
this pack uses `MOD-0362` (until 2026-12-25 it said `CAND-CAP-0010`). **Note for CT (closed):**
```

### E-08 — satır 133: F-2

Eski:

```text
- Every record keyed by **TenantId + UserId**. No Employee id
```

Yeni:

```text
- Every record carries **TenantId**. **Person records** (`TimerSegment`, `TimeEntry`, `TimesheetWeek`,
  `TimeSuggestion`) also carry **UserId**. **Tenant records** (`WorkCategory`, `TimeEntrySettings`,
  `LegalEntityTimeSetting`, `TaskTimeTotal`, `TimeEntryNotificationMark`) carry no `UserId` as owner. No Employee id
```

### E-09 — satır 881–882: F-2 (T3 ile gelen dokuzuncu koleksiyon da sayılır)

Eski:

```text
- [ ] All eight collections carry the `time_entry_` prefix; every document has `TenantId` + `UserId`; no document
      carries an Employee id.
```

Yeni:

```text
- [ ] All nine collections carry the `time_entry_` prefix; every document has `TenantId`; every person record also has
      `UserId` (the two lists are in §2.4); no document carries an Employee id.
```

### E-10 — satır 173: F-4

Eski:

```text
`GetWorkCategoryList`, `GetWorkCategoryById`, `GetTimeEntrySettings`.
```

Yeni:

```text
`GetWorkCategoryList`, `GetWorkCategoryById`, `GetTimeEntrySettings`, `GetTimeEntryTaskOptions` (the "+ Task row" picker, at most 50).
```

### E-11 — satır 186: K3

Eski:

```text
latest invalidating transition. **T4a adds one method**
```

Yeni:

```text
latest invalidating transition. **K3 (§5.5) adds one read:** tasks assigned to the person and completed inside the edit window, each passed through the same read rule. **T4a adds one method**
```

### E-12 — satır 189: F-3

Eski:

```text
starts the instance, idempotency key `timesheet-week:{tenant}:{weekId}:{revision}`; cancels it
```

Yeni:

```text
starts the instance, idempotency key `timesheet-week:{tenant}:{weekId}:{revision}:{submission}` (a revision can be submitted, withdrawn and submitted again; the submission number is claimed on the week first, any instance left from the previous attempt is retired, then the new one starts); cancels it
```

### E-13 — satır 643: F-3

Eski:

```text
`timesheet-week:{tenant}:{weekId}:{revision}`; finalization keyed
```

Yeni:

```text
`timesheet-week:{tenant}:{weekId}:{revision}:{submission}`; finalization keyed
```

### E-14 — satır 200: F-4

Eski:

```text
`DELETE /weeks/{weekKey}/corrections/draft` ·
```

Yeni:

```text
`DELETE /weeks/{weekKey}/corrections/draft` · `GET /task-options` (`time-entry.timesheets.update`) ·
```

### E-15 — satır 202: F-4

Eski:

```text
`POST /admin/weeks/{weekId}/reopen` ·
```

Yeni:

```text
`POST /admin/weeks/reopen` (body: `UserId`, `WeekKey`, `ExpectedVersion`, `Reason` — a week never saved has no id yet) ·
```

### E-16 — satır 203: F-4

Eski:

```text
`GET /categories` · `GET /categories/{id}` ·
```

Yeni:

```text
`GET /categories` (active only) · `GET /categories/manage` (active and retired, `time-entry.categories.manage`) · `GET /categories/{id}` ·
```

### E-17 — satır 575: K0–K9: kapsam, dosya listesi, sıra (§5.5 yeni)

Şu satırın altına (değişmez):

```text
§27 row.
```

Eklenir:

```text

### 5.5 January 2027 scope — K0–K9 (DL-8, DL-9, DL-10)

Short paths: `TE` = `services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry`; `J` =
`frontend/Diten.Web/wwwroot/assets/js/TimeEntry`; `V` = `frontend/Diten.Web/Views/TimeEntry`; `R` =
`frontend/Diten.Web/Resources/Views/TimeEntry`; `ST` =
`services/Diten.Platform/tests/Diten.Platform.Application.Tests/TimeEntry`; `WT` = `frontend/Diten.Web/tests`.

| Slice | DL | What changes | Files (nothing else) | Tests |
|---|---|---|---|---|
| **K0** no typed time is lost while a save or a week load is in flight | DL-8 | Save: the request carries the values at the click; the answer updates the version and does not rebuild the grid when something was typed meanwhile. Submit, attended, not attended and fill from plan: duration input locked until the answer. Every week load: durations, notes and row adding locked until the answer; of two overlapping loads the last requested week opens | `J/index.js`, `J/core.js`, `V/_IndexL10n.cshtml`, `R/TimeEntryIndex.{7}.resx` | `WT/time-entry-page.test.js` |
| **K1** the approver sees what they approve | DL-8 | Category name, open note, day target, holiday name, correction reason, day-by-day view on a phone, dates next to the week key, days below target in the confirm box | `TE/TimeEntryModels.cs`, `TE/Handlers/QueryHandlers/GetApprovalWeekHandler.cs`, `V/Approvals/Details.cshtml`, `V/Approvals/_IndexL10n.cshtml`, `J/Approvals/details.js`, `J/Approvals/index.js`, `J/core.js`, `J/index.js` (the label rule moves out of it), `R/Approvals/ApprovalsIndex.{7}.resx`, `backbone-custom.css` (`.time-entry-*` only) | `ST/TimesheetApprovalHttpMongoTests.cs`, `WT/time-entry-t2b-admin.test.js` |
| **K2** missing days are named, an unreadable duration is kept (J-5) | DL-8 | Submit box lists empty, short and not-yet-reached working days; the week can still be submitted. An unreadable duration stays in the cell and stops every write | `J/core.js`, `J/index.js`, `V/_IndexL10n.cshtml`, `R/TimeEntryIndex.{7}.resx` | `WT/time-entry-core.test.js`, `WT/time-entry-page.test.js` |
| **K3** tasks finished in the last four weeks can be picked | DL-8 | Second group "Finished in the last 4 weeks" under the open tasks | `TE/TimeEntryPorts.cs`, `TE/Adapters/TaskGatewayAdapter.cs`, `TE/Handlers/QueryHandlers/GetTimeEntryTaskOptionsHandler.cs`, `TE/TimeEntryModels.cs`, `J/index.js`, `V/_IndexL10n.cshtml`, `R/TimeEntryIndex.{7}.resx` | `ST/TimeEntryT2aReadHttpMongoTests.cs`, `WT/time-entry-page.test.js` |
| **K4** note and holiday name on the phone | DL-9 | Note and "Note" button under the row; holiday name or "Half day" in the day header; "Half day" also in the desktop grid | `J/index.js`, `backbone-custom.css` (`.time-entry-*` only), `V/_IndexL10n.cshtml`, `R/TimeEntryIndex.{7}.resx` | `WT/time-entry-page.test.js` |
| **K5** written page help | DL-10 | Help text for five pages: `MYTIMESHEET`, `TIMEAPPROVALS`, `TIMEAPPROVALDETAIL`, `TIMECATEGORIES`, `TIMESETTINGS`; the approval detail page declares its own help code | `frontend/Diten.Web/Resources/PageHelpResource.{7}.resx`, `frontend/Diten.Web/Services/Help/PageHelpCatalog.cs`, `V/Approvals/Details.cshtml`, `docs/roadmap/backlog/page-help-ledger.md` | `WT/page-help-ledger.test.js`, `WT/page-help-rule-contract.test.js` |
| **K6** plan row and manual row are one row | DL-9 | "Task row" goes to the existing plan row of the same task and says so; the server rule is unchanged | `J/index.js`, `V/_IndexL10n.cshtml`, `R/TimeEntryIndex.{7}.resx` | `WT/time-entry-page.test.js` |
| **K7** the right reason when the meeting category is not installed | DL-9 | New reason code `TIME_SUGGESTION_CATEGORY_MISSING` | `TE/TimeEntryModels.cs`, `TE/Handlers/CommandHandlers/AcceptTimeSuggestionHandler.cs`, `J/core.js`, `V/_IndexL10n.cshtml`, `R/TimeEntryIndex.{7}.resx` | `ST/TimeSuggestionHttpMongoTests.cs`, `WT/time-entry-reason-code-bridge.test.js` |
| **K8** "Save draft" works on the first click | DL-9 | The button opens while typing; the footer buttons are updated, not redrawn | `J/index.js` | `WT/time-entry-page.test.js` |
| **K9** `8.30` is not guessed | DL-9 | Two digits after a point or comma: only 00, 25, 50, 75 are read (U5) | `J/core.js`, `J/index.js`, `V/_IndexL10n.cshtml`, `R/TimeEntryIndex.{7}.resx` | `WT/time-entry-core.test.js`, `WT/time-entry-page.test.js` |

**Order.** K0 → K1 → K2 → K3 → K9 → K7 → K8 → K6 → K4 → K5. K2, K8 and K6 follow K0 because they edit the same file.
If time runs out, slices are dropped in this order: K5, K4, K6, K8, K7, K9. K0–K3 are never dropped: without them the
timesheet is not shown on 10 January. A half-finished slice does not ship.

**Design rules.**

- K1 additive answer: `ApprovalWeekDto.Categories` = code, `LabelText`, `LabelResourceKey` of every category used in the
  week or in its changes, retired ones included. Label order on screen: `LabelText` → translation of the key → code.
  The rule moves from `J/index.js` to `J/core.js` and both pages use it. The browser does not call `GET /categories`
  there: that needs `timesheets.read`, which an approver may not have. Notes are printed with `textContent`.
- K1/K4 half day: the calendar sends no name for a half day, so the screen says "Half day" only.
- K2 day list is one plain-text sentence (no HTML body in the confirm box); only days with a target count. A duration
  that parses but is too small (`5dk`) keeps today's behaviour.
- K3 additive field on `TimeEntryTaskOptionDto` tells open from finished. The window starts on the Monday four weeks
  before the current week, in the tenant zone. Cancelled or handed-over tasks appear only if time was recorded on them
  in the window. The Task Center code is read, not changed.
- The pages accept an answer without the new K1/K3 fields (an older Platform): code instead of name, one task group.
- No new endpoint, port number, permission key, collection, index or `ocelot.json` line. New text in 7 languages.

**Not touched:** `Features/WorkingHours/**`, `Features/Tasks/**`, `Features/Meetings/**`, `Features/Workflow/**`,
AuthService, `_Layout.cshtml`, `WT/global-confirm-text-is-text.test.js`.

**Preconditions.** (1) This version reviewed and its approval row in main. (2) The owner's answers J-1…J-7 written into
§21.5. (3) For DL-10: turn taken on the shared help files (Meetings and Leave write to them too).

**Done condition.** Every criterion in §16 "January 2027" green through T-39…T-48; every sabotage named there executed,
its red output recorded, then reverted and green; Platform and Web build PASS; RESX parity ×7; a try-out in a real
browser **and** on a real phone for K0, K1, K4 and K8 (these behaviours were read from the code, not yet seen).

```

### E-18 — satır 714: §11: K0–K4 ekran sözleşmesi

Şu satırın altına (değişmez):

```text
  it (§17 declares the expected skip).
```

Eklenir:

```text
  *January 2027 (§5.5):* while a save, submit, suggestion answer, plan fill or week load runs, the page says what it
  waits for and never drops typed time (K0). The submit box names the empty, short and not-yet-reached days with
  "Back to the week" and "Submit anyway" (K2, J-5). An unreadable duration stays marked in its cell across redraw, day
  change and phone/desktop view (K2). Phone day view: note and holiday name (K4). Task picker: open tasks first, then
  "Finished in the last 4 weeks" (K3).
- **Approval detail, January 2027 (K1)** — category name instead of code (also in the changes list), note as open text,
  day-target row, holiday name or "Half day", correction reason, and below 768 px a day-by-day view with the same facts.
  The confirm box counts the days below target and does not block. Known limit: the bulk approval and the Task Center
  card still show neither rows nor missing days (§20).
```

### E-19 — satır 732: K7: yeni neden kodu

Eski:

```text
task readable by the person; category active | handler via gateway | `TIME_ENTRY_TARGET_INVALID` / `TIME_ENTRY_CATEGORY_INACTIVE` |
```

Yeni:

```text
task readable by the person; category active | handler via gateway | `TIME_ENTRY_TARGET_INVALID` / `TIME_ENTRY_CATEGORY_INACTIVE` |
| accept a meeting suggestion (K7) | the tenant has the recommended "internal meeting" category; if it exists but is retired → `TIME_ENTRY_CATEGORY_INACTIVE` as today; an unreadable task keeps `TIME_ENTRY_TARGET_INVALID` | handler; the suggestion stays open. Only for the default category (request without a `CategoryCode`, or with the default one); any other unknown code keeps `TIME_ENTRY_TARGET_INVALID` | `TIME_SUGGESTION_CATEGORY_MISSING` |
```

### E-20 — satır 735: K0, K2, K9; karar 5

Eski:

```text
`TIMESHEET_EMPTY_WEEK` / `TIME_ENTRY_DAY_IMPLAUSIBLE` / `TIMESHEET_NO_APPROVER` |
```

Yeni:

```text
`TIMESHEET_EMPTY_WEEK` / `TIME_ENTRY_DAY_IMPLAUSIBLE` / `TIMESHEET_NO_APPROVER` |
| submit, missing days (K2, **J-5**) | working days that are empty, below target or still to come are named; **a warning only**, the person may submit | none (page) | — |
| duration text (K2, K9) | unreadable text, or two digits after a point or comma other than 00/25/50/75, is kept in the cell; save, submit, attended, not attended and plan fill do not start | none (page; the server still checks `DurationMinutes`) | — |
| any page action while another is in flight (K0) | no second request; typed time is kept (save) or input is locked (submit, suggestion answers, plan fill, week load) | none (page; `expectedVersion` still guards the server) | — |
```

### E-21 — satır 788: §13: yeni hata yolları

Şu satırın altına (değişmez):

```text
  metadata; approver reads a draft → 404 (D11).
```

Eklenir:

```text
- **Typing while a save is in flight (K0)** → the typed value stays, the page says it is not saved yet, the next save
  writes it with the new version; never "Saved" alone.
- **Typing while a week loads (K0)**, also after the browser's back/forward → input is locked and says why; a failed
  load opens the input again on the old week.
- **Unreadable duration in one cell, another cell changed, save or submit pressed (K2)** → no request; text, mark and
  the other value stay.
- **`8.30` typed (K9)** → not read as 8:15; the cell stays invalid and the page proposes `8:30` or `8,5`.
- **"Attended" pressed before the categories are installed (K7)** → `TIME_SUGGESTION_CATEGORY_MISSING`, nothing
  written, the suggestion stays and can be accepted after the install.
- **Tenant country empty** → the working calendar is not asked, weekends and holidays count as working days and the
  missing-day list is wrong; prevented by setup step 2 (§19.5), not by code.
```

### E-22 — satır 823: F-8 (bugünkü ekran)

Eski:

```text
  time-entry.settings.manage        time-admin pool, legal-entity timer switch
```

Yeni:

```text
  time-entry.settings.manage        time-admin pool, legal-entity timer switch, weekly reminder switch
```

### E-23 — satır 850: F-8: rol tablosu (§14.1 yeni)

Şu satırın altına (değişmez):

```text
`timeentry.week.reminder`, `timeentry.meeting.minutesconflict`.
```

Eklenir:

```text

### 14.1 Roles to set up (F-8; measured in the code 2026-12-25, live roles not read)

Roles add up; one person may hold several.

| Role | Own keys | Extra keys for the lists on its pages |
|---|---|---|
| Employee | `time-entry.timesheets.read`, `time-entry.timesheets.update` | none |
| Approver (managers and pool members) | Employee + `time-entry.approvals.read` + `platform.workflow.tasks.approve`, `platform.workflow.tasks.reject` | none |
| Time admin (at least two people) | `time-entry.settings.manage`, `time-entry.weeks.reopen` | `platform.positions.read` (pool position), `mdm.legal-entities.read` (company list) |
| Category admin | `time-entry.categories.manage` | none |

- Without the two list keys the Settings page opens with a warning: no position can be picked, companies have no names.
- An approver without the two `platform.workflow.tasks.*` keys sees the week but cannot decide; submit does not check
  this. The two keys also apply to other workflow approvals, so they go only to people who really decide.
- A pool member needs the Approver role, not Time admin. Nobody approves or reopens their own week.
- **Granted by the system:** when the module is opened for a tenant, `Admin` gets all six `time-entry.*` keys of T1–T3
  and `Viewer` gets `timesheets.read` and `approvals.read`. They cannot be revoked by hand (409): take the person out of
  the role instead. The workflow keys and the two list keys do not come with the module.
```

### E-24 — satır 903–904: F-1

Eski:

```text
- [ ] Exactly one morning notification per auto-closed person-day (idempotent); none when jobs are off (the banner
      replaces it).
```

Yeni:

```text
- [ ] When the **midnight job** closes the timer, **at most one** notification goes out for that person-day, normally
      shortly after local midnight (the job runs every 15 minutes). The segment is marked **before** the send, so a crash
      in between loses the e-mail and never sends two (N6). When a **page read** closes it first, no e-mail is sent, also not by a later job run: the person is
      looking at the page and the banner tells them. None when jobs are off.
```

### E-25 — satır 1101–1102: F-1

Eski:

```text
the day after, one notification ("your timer ran
  until midnight — check yesterday").
```

Yeni:

```text
after midnight, at most one notification ("your timer ran
  until midnight — check yesterday"; N6) if the job closed it, or the banner if a page read closed it first (D3).
```

### E-26 — satır 766: F-1

Eski:

```text
  local midnight with `LocalMidnight`; the next morning's first page load shows the one-time banner.
```

Yeni:

```text
  local midnight with `LocalMidnight`; the next morning's first page load shows the one-time banner.
- **Page read after midnight, then the midnight job** → the read closes the segment, the job finds nothing running and
  sends no e-mail (D3; T-49).
```

### E-27 — satır 1007: K0–K9 kabul maddeleri (§16)

Şu satırın altına (değişmez):

```text
      `PageHelpResource` files and the help ledger gains no row (T-36).
```

Eklenir:

```text

### January 2027 — K0–K9 (§5.5; DL-8, DL-9, DL-10)

**K0 — nothing typed is lost (T-39)**
- [ ] K0-1 A value typed into another cell while a save is in flight stays; "Saved" does not stand alone; the second save
      writes it.
- [ ] K0-2 The same cell typed again keeps the last value; focus and caret do not move.
- [ ] K0-3 Two quick clicks on "Save draft" send one request.
- [ ] K0-4 While a submit, attended, not attended or plan fill runs no duration can be typed; the submitted week holds
      exactly the values on screen.
- [ ] K0-5 The second save goes with the new version and is not refused as a conflict.
- [ ] K0-6 While a week loads (previous, this week, next, back/forward, reload) durations, notes and row adding are
      locked and the reason is visible; the new week opens the input. Of two overlapping loads the last requested wins.
- [ ] K0-7 A failed save keeps everything typed; a failed load opens the input again with the old week's rows.

**K1 — the approver sees what they approve (T-40)**
- [ ] K1-1 The category name shows for a typed name, a recommended category (translation key only) and a retired one; a
      recommended name follows the language.
- [ ] K1-2 A person with only `time-entry.approvals.read` sees the category name.
- [ ] K1-3 The note is readable without hovering; HTML in it does not run.
- [ ] K1-4 The target row is empty on a holiday and half on a half day; 1 January shows its name, a half day shows "Half
      day" only.
- [ ] K1-5 A correction shows its reason and the changed rows together.
- [ ] K1-6 At 375 px rows, notes and targets are visible and the page does not scroll sideways (seen on a real phone).
- [ ] K1-7 Another tenant's week answers 404 (unchanged). A category name comes from the caller's tenant only, also when
      another tenant uses the same code.
- [ ] K1-8 The confirm box counts the days below target, in plain text, and does not block the approval.

**K2 — missing days and unreadable durations (T-41; J-5)**
- [ ] K2-1 On Friday 2027-01-08 with Thursday and Friday empty, both are named and the week can still be submitted.
- [ ] K2-2 Submitted on Wednesday 2027-01-06, the two remaining days are named as "not here yet".
- [ ] K2-3 Weekends and full holidays are not named; a half day counts with half the target.
- [ ] K2-4 The count includes values on screen that are not saved yet.
- [ ] K2-5 With "abc" in one cell and another cell changed, "Save draft" sends nothing; "abc", its mark and the other
      value stay. The same for submit, attended, not attended and plan fill.
- [ ] K2-6 A redraw, day change or phone/desktop change keeps the text and the mark; after the fix the save goes through.

**K3 — finished tasks (T-42)**
- [ ] K3-1 A task finished on 2027-01-05 is in the list on 2027-01-08 and can be saved.
- [ ] K3-2 Finished on the first Monday of the window: in the list; one day earlier: not (tenant-local day). A task
      finished before the window but with time recorded in it stays, as today.
- [ ] K3-3 A task the person can no longer read is not in the list.
- [ ] K3-4 At the limit of 50 open tasks come first; a finished task left out is found by search. Each task appears once.
- [ ] K3-5 On the page the finished tasks stand under their own heading, below the open ones; an answer with 50 rows shows
      "type to search"; an answer without the new field (older Platform) shows one group and no heading.
- [ ] K3-6 Neither another tenant's finished task nor one assigned to somebody else is offered, also when the caller may
      read it.

**K4 — phone (T-43)**
- [ ] K4-1 At 375 px a note can be written, saved and seen again after a reload; focus returns to its button.
- [ ] K4-2 1 January shows its name, a half day shows "Half day" (also in the desktop grid); the Arabic layout holds (seen on a real phone).

**K5 — written help (T-44)**
- [ ] K5-1 "?" opens **its own** help on all five pages (the approval detail does not open the list's help).
- [ ] K5-2 All 7 languages are filled; no button that does not exist is described.
- [ ] K5-3 The text says: how to type a duration (`8:30` or `8,5`, not `8.30`); "Withdraw" for a forgotten day and
      "Request correction" after approval; an approved week stays valid until its correction is approved; a wrong
      "attended" keeps at least 15 minutes; a week fully on leave need not be submitted; if the approver left, withdraw
      and submit again; hours on a holiday are not an overtime calculation; the pool needs someone besides the top manager.

**K6 — one row per task (T-45)**
- [ ] K6-1 Adding a task that already has a plan row goes to that row, says so and the save succeeds; timer and meeting
      rows stay separate.

**K7 — right reason (T-46)**
- [ ] K7-1 Without the category "attended" answers `TIME_SUGGESTION_CATEGORY_MISSING`; the suggestion stays and is accepted
      after the install. A retired category keeps today's answer; another unknown code keeps `TIME_ENTRY_TARGET_INVALID`.

**K8 — first click (T-47)**
- [ ] K8-1 Typing a duration and pressing "Save draft" straight away sends one request on one click; the same for submit.

**K9 — no guessing (T-48)**
- [ ] K9-1 `8.30`, `1.30`, `2.30`, `8.45` (also with a comma) and `8.30sa` are refused; `8.80` is refused with the
      general text, without proposing "8:80". `1,25`, `8.50`, `8.75`, `8.00`, `8.3`, `1,5`, `8:30`, `90dk` are read.
- [ ] K9-2 The refused text stays as an unreadable duration (K2); the meeting-duration correction field follows the same rule.
```

### E-28 — satır 1019–1020: Bozma testi şartı yeni dilimlere de uygulanır

Eski:

```text
recorded in the WP report. For DL-6
(T-28…T-38) this is a done condition:
```

Yeni:

```text
recorded in the WP report. For DL-6
(T-28…T-38) and for DL-8…DL-10 (T-39…T-48) this is a done condition:
```

### E-29 — satır 1062: T-39…T-49 ve bozma testleri (§17)

Şu satırın altına (değişmez; başı gösterildi):

```text
| T-38 | T4a / pull failure | Fixture (every asserted cell ≥ 3 people), week W: **category C** — P2, P3, P4 in-force approved 60 min each; **task K** …
```

Eklenir:

```text
| T-39 | K0 | `time-entry-page.test.js`, save and week answers held back by a hand-released promise: K0-1…K0-7 | each alone → red: rebuild the week after every save; drop the double-click check; drop the submit lock; drop the lock of "attended"; drop the lock of "not attended"; drop the lock of plan fill; send the old version; drop the load lock; lock only the buttons and forget back/forward; let the answer that arrives last win when two loads overlap (the first request's answer is released last); keep the lock after a failed load; clear the typed values after a failed save |
| T-40 | K1 | HTTP + Mongo: three category kinds, caller with only `approvals.read`, correction reason. **Tenant, 404 — three separate fixtures** (the handler asks three tenant-bound reads in a row, so one shared fixture stays 404 when a single bound is gone; same pattern as T-33, cross-tenant links written straight to Mongo): **week** — a tenant-B week whose instance id has an open approval task and an assignment snapshot in tenant A naming the caller; **approval task** — a tenant-A week and a tenant-A snapshot, but the approval task is tenant B's; **snapshot** — a tenant-A week and a tenant-A task, but the snapshot is tenant B's. All three → 404. **Tenant, category** — two rows of the week, so the result does not depend on insert order: code `X` exists in both tenants with different names and **tenant B's record is inserted first** → only tenant A's name is in the answer; code `Y` exists **only in tenant B** and is used on a tenant-A row → no name in the answer, the page shows the code. Web: name order, note as text, target row, the day view is drawn with the same facts, confirm sentence. **Not measurable in the page test** (no CSS layout there): K1-6 is looked at on a real phone, the screenshot goes into the evidence | ignore the translation key; drop retired categories; put the note back into `title`; drop the correction reason; do not draw the day view; remove the target row; print the code in the changes list; make the confirm box block. Tenant: a test-only decorator drops exactly **one** bound per run — `ITimesheetWeekRepository.GetByIdAsync`, the approval-task `ListByInstanceIdsAsync`, the snapshot `ListByIdsAsync`, the category read — and turns only its own fixture red |
| T-41 | K2 | Pure day calculation in `time-entry-core.test.js`; invalid cell across save, submit, suggestion, plan fill, redraw, day change in `time-entry-page.test.js` | count the weekend; skip days still to come; count only saved values (K2-4); drop the invalid text from the state; remove the check from one action at a time: save, submit, "attended", "not attended", plan fill (five runs) |
| T-42 | K3 | HTTP + Mongo. **Existing assertion changes on purpose:** `TimeEntryT2aReadHttpMongoTests.cs:267` `Assert.DoesNotContain(ownDone, ids)` splits into "inside the window: listed" and "outside: not listed". Added to the fixture, all finished inside the window: a **tenant-B** task assigned to the same user id; a task assigned to **somebody else** that the caller created (so may read) and has no time on. Neither is offered. A task of the caller finished inside the window whose read is refused by a test-only decorator of `ITaskReadAccessPolicy` (the real rule always lets the assignee read) is not offered either. Page (`time-entry-page.test.js`): heading, order below the open tasks, "type to search" at 50 rows, one group without a heading for an answer lacking the new field | drop the date bound; drop the read check in the new finished-task read → the refused task appears; drop it in the existing recorded-time read → `recentHidden` appears; drop the tenant bound of the finished-task read (test-only decorator) → the tenant-B task appears; drop its assignee bound → the other person's task appears; put finished before open; stop removing duplicates; page: do not draw the heading; do not print "type to search"; draw the heading when the field is missing |
| T-43 | K4 | Page test of the drawn day view: note written, saved, re-read, focus back on the button; holiday name and "Half day", also in the desktop grid. **Not measurable there:** the 375 px and Arabic layout is looked at on a real phone, the screenshots go into the evidence | remove the note from the day view; print "Holiday" instead of the name |
| T-44 | K5 | Help ledger and rule-contract tests; the detail page renders help code `TIMEAPPROVALDETAIL` | delete one step in one language; add text without removing the ledger row; drop the detail page's help code |
| T-45 | K6 | Plan row + "Task row" for the same task → one row, save succeeds | look at manual rows only |
| T-46 | K7 | HTTP + Mongo: no category → new code, suggestion open; install → accepted; another unknown code → `TIME_ENTRY_TARGET_INVALID`. Existing expectations for an **unreadable task** stay | put the old code back; answer the new code for every unknown category; delete the `core.js` mapping |
| T-47 | K8 | Type and click in one go → one request; the button is the same element before and after. Plus a try-out in a real browser | open the button only on leaving the cell; redraw the footer buttons |
| T-48 | K9 | Table of spellings in `time-entry-core.test.js` (existing cases unchanged), cell behaviour in `time-entry-page.test.js` | remove the rule → 8:15 comes back; refuse every two-digit spelling |
| T-49 | D3 (F-1) | **Before the timer is switched on anywhere; not part of DL-8…DL-10:** timer left running, page read at 00:10, then the midnight job → segment closed once at 00:00, no e-mail, banner shown | let the read send the e-mail → red; let the job send for a segment a read closed → red |
```

### E-30 — satır 1083: §18 kabul satırları

Şu satırın altına (değişmez):

```text
      recorded in the acceptance evidence; none stayed green (§5.4 done condition).
```

Eklenir:

```text
- [ ] **DL-8…DL-10 acceptance:** every sabotage in §17 T-39…T-48 executed, red output recorded, none stayed green (§5.5
      done condition).
- [ ] **Go-live:** the ten setup steps and the trial of §19.5 passed; the legal answers of §22 written down.
```

### E-31 — satır 872: F-9

Eski:

```text
## 16. Acceptance Criteria (per decision; each maps to a test in §17)
```

Yeni:

```text
## 16. Acceptance Criteria (per decision; each maps to a test in §17)

The boxes below are not an acceptance record. What is proven for each criterion, and what is not, is in §19.7; the
acceptance commit of each slice is in §27.
```

### E-32 — satır 1158: F-8 ve F-9: kurulum, geri alma, kanıt haritası (§19.5–§19.7 yeni)

Şu satırın altına (değişmez):

```text
new plan capability and no follow-up pack is opened.
```

Eklenir:

```text

DL-8…DL-10 (added 2026-12-25) are small corrections of delivered screens. They bring no new plan MVP and no new plan
capability, so they stay in this pack (module-pack-standard §16); their rows say `plan kimliği yok` / `plan satırı yok`.

### 19.5 Go-live setup (F-8; no code)

Done by hand, in this order. Each live change needs the owner's own permission; this pack does not give it. Live roles,
settings and data were not read. Estimate: 6 hours if organisation and calendar data are ready.

| # | Who | What | How to see it is right |
|---|---|---|---|
| 1 | System operator | Deploy **Platform first, then Web** (BL-484); open the module for the tenant | My Timesheet, Timesheet Approvals, Work Categories and Time Entry Settings are in the menu of those with the key |
| 2 | Platform admin | On the tenant's edit page set **country** and **time zone** (empty zone = UTC) | at 00:30 "today" is the right day. One time zone per tenant (§20) |
| 3 | Platform admin (`platform.working-calendar.manage` and the activate key; a tenant role cannot hold them) | Load and activate the country's **2026 and 2027** working calendars | 1 January shows its name; weekends have no target. A weekend with 8:00 means country or calendar is missing |
| 4 | Organisation admin | Set every position's parent position and everyone's **primary** assignment | the manager-link check below |
| 5 | Organisation admin | Create the pool position; assign at least one person **other than the top manager** | the top manager can submit |
| 6 | Tenant admin | Give the roles of §14.1; look at who is in `Admin` and `Viewer` | an employee sees only their own page |
| 7 | Category admin | Work Categories → "Install recommended"; keep "Internal meeting" active | the category list is filled |
| 8 | Time admin | Settings → pick the pool position. Weekly reminder and the timer of every company stay **off** (J-6) | the choice is still there after a reload |
| 9 | System operator | Turn on the decision sweep job (§21.3); e-mail sending on (`Smtp:Enabled` is off in the base file) | trial step 7 |
| 10 | One employee, one manager | The trial below, on a computer and on a real phone | every row passes |

The daily target is 8 hours for every tenant and no screen changes it. If the company's day differs, target row and
missing-day warning are wrong: ask before go-live; it would be separate work.

**Manager-link check.** (1) Every first user has exactly one primary assignment. (2) Their position's parent is filled and
right. (3) List people without a parent (the top manager): their week goes to the pool. (4) Every approver found has the
Approver role; submit does not check it. (5) If the manager changes after a submit, the week stays with the former one:
withdraw and submit again.

**Jobs.** Before `BackgroundJobs:Enabled` is turned on, read the live `EnabledJobs` list: names already there start too.
Retrying a failed e-mail is `Diten.Platform.MOD-0027.EmailDispatchJob`; without it a failed e-mail is not tried again.

**Trial.** In a separate tenant with made-up data. If that is not possible, write down which week is the trial: an
approved week cannot be deleted.

| # | Done | Expected |
|---|---|---|
| 1 | Employee adds a task row and a category row, durations and notes, saves | same values after a reload |
| 2 | Leaves one day empty and submits | the day is named; "Submit anyway" works |
| 3 | Reads the approver's name in the banner | the person found in the manager-link check |
| 4 | Manager looks at e-mail and list | both arrive; not in anyone else's list |
| 5 | Employee withdraws, corrects, submits again | back in the list; **no** second "submitted" e-mail the same day (N4) |
| 6 | Manager opens it on a phone and returns it with a reason | rows, notes, targets visible; the employee reads the reason in the banner and the e-mail |
| 7 | Employee submits again; manager approves **in the Task Center**; nobody opens a timesheet page | within 15 minutes the approval e-mail arrives and the task shows the time |
| 8 | Employee requests a correction, changes, submits; manager approves | reason and changed rows visible; the new revision is in force |
| 9 | Top manager submits | it goes to the pool member |
| 10 | Someone without the key opens the address | "no permission", no page skeleton |

E-mails come in the person's language, then the tenant's, then English (N7).

**Legal.** §22 stays a go-live condition. Without the answers only made-up data may be used.

### 19.6 Rollback (January 2027)

Written from the code and the design; not rehearsed.

- **Order.** Deploy Platform first, then Web. Roll back **Web first, then Platform**.
- **One slice.** Each slice is its own commit set and is reverted alone, latest first (K0, K2, K3, K4, K6,
  K8 and K9 share `index.js`; K9 stands on K2, so K2 is not reverted while K9 stays). No slice has a data migration, new collection, index, endpoint or permission key.
- **K0, K2, K4, K6, K8, K9** — page only. Reverting brings the old behaviour back; reverting K0 also brings back the silent
  loss, so if K0 cannot stay the timesheet is taken out of use, not run without it.
- **K1, K3** — additive answer fields. An old Web ignores them (K3 without the heading: finished tasks appear among the
  others); a new Web on an old Platform shows the category code and one group (§5.5). Time saved on a finished task stays
  valid: the save accepted it before K3 too. The K3 test change is reverted with it.
- **K7** — an old Web shows its general error text for the new code.
- **K5** — texts, help codes, ledger rows and the ledger ceiling go back together.
- **Setup.** Sweep job off → decisions are applied when someone opens the week or the approvals page. Categories are
  deactivated, not deleted. Roles are taken back except the keys `Admin` and `Viewer` get from the system. **Submitted and
  approved weeks are never deleted**; a wrong one is corrected through "Request correction".

### 19.7 Evidence map (F-9; written 2026-12-25)

What each §16 group rests on. The named tests were found in the repository; **they were not run for this revision**.
"Not measured" means no evidence was found for that part. The boxes of §16 stay empty until CT runs the tests on the
release commit. Slice acceptance commits: §27.

| Group | Evidence found | Not measured |
|---|---|---|
| Governance | both identity preflights exit 0, 2026-09-29 (top of this pack); HcmService / HumanCapitalService untouched by time-entry commits (October comparison, F-9) | "exactly the enumerated edits" of §5.1; the other untouched paths |
| D1 | `Outside_Adapters_the_module_names_no_other_modules_repository_entity_or_collection`; nine `time_entry_*` collection names and the `UserId` fields read in the code 2026-12-25 | no test for the prefix or for "no Employee id" |
| D2 | `Starting_a_task_on_the_wire_starts_the_holders_timer_on_it`, `The_same_transition_observed_twice_starts_one_segment`, `Timer_controls_never_write_a_task_transition_and_never_change_the_lifecycle`, `Starting_another_target_switches_and_the_switch_can_be_undone_from_now`, `Every_write_that_ends_the_holders_run_stops_the_timer`, `Twenty_parallel_starts_leave_exactly_one_running_segment`, `With_time_tracking_on_the_timer_state_is_the_readers_own` | — |
| D3 | `A_timer_left_running_is_closed_at_local_midnight_by_the_first_read_with_the_jobs_off`, `The_midnight_job_closes_at_midnight_and_sends_exactly_one_notification`, `Minutes_outside_the_working_window_are_counted`, `Timer_time_is_summed_per_day_and_target_and_rounded_to_15_with_an_8_minute_floor` | page read first, then the job (T-49) |
| D4 | `Approval_clears_the_weeks_segment_instants_keeps_every_row_and_duration_and_audits_it_once`; the "not a statutory record" line, §19.3 row 8 | — |
| D5 | `A_20_minute_row_is_400_TIME_ENTRY_STEP_INVALID`, `A_future_day_is_400_TIME_ENTRY_FUTURE_DATE`, `A_day_above_960_minutes_is_400_TIME_ENTRY_DAY_IMPLAUSIBLE_and_nothing_is_written`, `Four_weeks_back_is_editable_five_weeks_back_is_409_until_a_time_admin_reopens_it_with_a_reason`, `An_empty_week_cannot_be_submitted`, `Withdraw_after_the_approver_decided_is_409_and_the_decision_is_taken_on_board`, `A_correction_needs_a_reason_keeps_the_original_in_force_until_approved_then_supersedes_it`, `Every_state_change_is_audited_through_the_pipeline_and_a_quiet_read_audits_nothing` | — |
| D6 | `Submit_starts_a_MOD_0023_instance_keyed_by_week_revision_and_submission_routed_to_the_line_manager`, `A_vacant_manager_seat_walks_up_to_the_next_level`, `No_chain_falls_back_to_the_time_admin_pool_and_an_empty_pool_refuses_the_submit`, `Rejecting_a_timesheet_without_a_comment_is_refused_by_MOD_0023_and_with_one_returns_the_week` | no test named for "no edit endpoint for the approver" |
| D7 | `Approval_locks_the_week_and_the_next_read_sets_the_task_total_to_the_approved_sum`, `A_replayed_finalization_writes_the_same_total_not_a_doubled_one`, `The_source_returns_approved_and_submitted_minutes_separately`, `The_work_report_effort_and_its_export_read_the_approved_total` | result of the `SpentHours` preflight query; no test for "only the finalizer writes" |
| D8 | `Only_accepted_ended_uncancelled_meetings_are_suggested_and_reading_writes_nothing`, `Minutes_saying_absent_withdraw_an_unaccepted_suggestion`, `An_accepted_row_the_minutes_contradict_is_flagged_to_the_person_and_a_correction_is_picked_up` | the "confirmed by minutes" badge on screen |
| D9 | `Fill_in_returns_ghost_values_and_writes_nothing`, `A_cell_the_timer_already_covers_gets_no_ghost_value`, `An_accepted_ghost_row_is_saved_with_source_plan` | — |
| D10 | `Categories_are_created_deactivated_not_deleted_and_a_duplicate_code_is_409`, `Leave_and_absence_cannot_be_categories`, `The_recommended_set_installs_by_resource_key_and_a_second_install_changes_nothing` | recommended labels on screen in 7 languages |
| D11 | `Nobody_reads_anyone_elses_timer_and_another_tenant_sees_nothing`, `A_draft_never_reaches_the_approver_not_even_a_withdrawn_one_that_still_names_them`, `A_week_routed_to_someone_else_is_404_for_another_approver` | the two report keys: DL-6 and DL-7 are not delivered |
| D12 | `With_no_switch_row_the_timer_is_off_task_start_still_works_and_manual_entry_still_works`, `No_switch_row_means_off_and_switching_on_requires_a_reason` | the chip when the switch is off |
| D13 | `The_day_target_is_the_tenant_target_a_half_day_holiday_is_half_of_it_and_a_weekend_is_zero` | `TaskCalendarGuardTests` not run |
| T4a | none: DL-6 is not delivered (J-7) | all eleven criteria |
| January 2027 | none: not coded | all of K0–K9 |
| l10n | counted 2026-12-25: the four TimeEntry resource sets have one key set each in 7 languages (185, 57, 35, 39 keys); the five `Nav.*` keys are in all 7 `SharedResource` files; the two named mock-timer keys are not found under `Resources` or the scripts | — |
| §19.3 | ten rows measured 2026-09-30 | the three after-deploy counts of §19.3 (7 events, 49 templates, one index) have no recorded result |
| §18 | the eight ticked lines date from 2026-09-29 | the line "per slice, before its code" has no record; DL-6, DL-8…DL-10 and go-live are open |
```

### E-33 — satır 1183: F-7 ve sonraya kalanlar (§20)

Şu satırın altına (değişmez):

```text
  tenant-configurable floor (v1 constant 3), membership by historical assignment instead of today's (§5.4 rule 3).
```

Eklenir:

```text

**Open backlog lines of this module (F-7; ledger read 2026-12-25):**

| Line | State | What is left |
|---|---|---|
| BL-479 | partly closed | the ledger still asks for an index for approved weeks without totals. The code already has `ix_time_entry_weeks_tenant_totals_outstanding` and a test for it; CT checks and closes the line |
| BL-483 | partly closed | items (3)–(6), T1a leftovers |
| BL-484 | partly closed | per-row reads; **deploy order Platform first, then Web** (§19.5 step 1) |
| BL-486 | open | items (3)–(4), T2b leftovers |
| BL-488 | partly closed | items (2)–(3): shortened text of a retried e-mail; e-mails sent inside the request |
| BL-489 | open | event names have no translation in any module |

**Right after January (each needs a revision of this pack before its code):**

- **Before 2027-02-08** (the week 4–10 January locks that day): a returned week stays open until approved, and a "Reopen
  week" screen for the time admin (J-4).
- Leave on the timesheet (J-1) and the mark for hours on a leave day (J-2). Needs Leave live and an addition to both packs.
- Setting a wrong meeting or timer row to zero with a reason (J-3).
- Approval list and Task Center card: target and "missing day" mark. Until then a bulk or card approval can pass a short
  week unnoticed.
- "Goes to" line in the submit box; two-tab conflict keeps the typed values; a change of the note alone in the changes list;
  note lost when its duration is cleared; time on a handed-over or cancelled task (owner question).
- Meeting accept interrupted half-way leaves an accepted suggestion without a row (3 h); a withdraw can leave the approval
  open (4 h). Both rare; found in the December report (B8, B11).
- Daily target other than 8 hours: there is no screen for it; asked before go-live (§19.5).
```

### E-34 — satır 1321: K9

Eski:

```text
keyboard entry (`1:30`, `1,5`, `1.5`, `90dk`, snap to 15)
```

Yeni:

```text
keyboard entry (`1:30`, `1,5`, `1.5`, `90dk`, snap to 15; after a point or comma **two** digits are read only as 00, 25, 50 or 75 — `8.30` is refused with "write 8:30 or 8,5", never read as 8:15; K9)
```

### E-35 — satır 1342: F-5

Eski:

```text
Locale = the tenant's (existing resolver). |
```

Yeni:

```text
Locale = the person's preferred language → the tenant's → English. |
```

### E-36 — satır 1358: F-5

Eski:

```text
- Locale = the tenant's; per-person language is not in T3.
```

Yeni:

```text
- Locale: the person's preferred language, then the tenant's, then English (`TimeEntryNotifier` passes it per recipient).
  Corrected 2026-12-25; the earlier sentence "the tenant's" was behind the code.
```

### E-37 — satır 1360–1363: Üç işin kuralı koşullu olur; F-1 ve karar 6

Eski:

```text
**Go-live: three job flags must be on (CT acceptance round 1, M4).** Nothing below is sent — and approvals are applied
only when someone opens a week — unless each environment turns on, in `BackgroundJobs:EnabledJobs` (with
`BackgroundJobs:Enabled` and `RegisterStandardJobs` true): `Diten.Platform.MOD-0280.TimerMidnightCloseJob`,
`Diten.Platform.MOD-0280.TimesheetDecisionSweepJob`, `Diten.Platform.MOD-0280.TimesheetReminderJob`.
```

Yeni:

```text
**Go-live: which job must be on, and when (changed 2026-12-25; follows from J-6, waits for the owner).** A job runs only
with `BackgroundJobs:Enabled`, `RegisterStandardJobs` and its own name in `BackgroundJobs:EnabledJobs`.
`Diten.Platform.MOD-0280.TimesheetDecisionSweepJob`: **always on**; without it a decision made in the Task Center is
applied, and its e-mail sent, only when someone opens the week or the approvals page.
`Diten.Platform.MOD-0280.TimerMidnightCloseJob`: on **before** the timer is switched on for any legal entity, and after
T-49 is green; with every switch off it has nothing to do. `Diten.Platform.MOD-0280.TimesheetReminderJob`: on **before**
the tenant's weekly reminder switch; with the switch off it sends nothing.
```

### E-38 — satır 1387: Yedi karar (§21.5 yeni)

Şu satırın altına (değişmez):

```text
default — the floor is ours, from the Swiss/KVKK stance of D11.
```

Eklenir:

```text

### 21.5 January 2027 decisions

**None of these is decided yet.** The right column is Control Tower's recommendation of 2026-12-25; the text of
DL-8…DL-10 follows it. Before approval each row gets the owner's answer and its date.

| # | Question | Written here as (recommendation, **owner decision pending**) | Reaches the January code? |
|---|---|---|---|
| J-1 | When does a leave day show on the timesheet? | Right after January, once Leave is live | No |
| J-2 | May time be written on a leave day? | Yes; the person is warned and the approver sees a mark | No (goes with J-1) |
| J-3 | May a wrong meeting or timer row be set to zero? | Yes, with a mandatory reason, the old value stays as a trace. Right after January; until then the 15-minute minimum of §4.2 applies | No |
| J-4 | How is a week past its window opened? | A returned week stays open until it is approved; any other is reopened by the time admin with a reason. In use **before 2027-02-08** | No |
| J-5 | May a week with missing days be submitted? | Yes; empty, short and not-yet-reached days are named one by one | **Yes, K2** |
| J-6 | Is the timer off on 10 January? | Yes, for every company; the weekly reminder is off too, so only the decision sweep job runs (§21.3) | No, a setting |
| J-7 | Do all ten slices go into January while team totals wait? | Yes: DL-8, DL-9, DL-10 now, DL-6 after 10 January | **Yes, the slice list** |
```

### E-39 — satır 1427: §23 dilim satırları

Şu satırın altına (değişmez; başı gösterildi):

```text
| T4b — per-person report (not scheduled) | per-person weekly report under `time-entry.person-reports.read`, every read logged via `IDataExportAuditWr …
```

Eklenir:

```text
| **K0–K3 — January core** (Platform + Web; §5.5) | no typed time lost; approver sees names, notes, targets, reason, also on a phone; missing days named; finished tasks in the picker | this version's review + approval row; J-1…J-7 answered | leave on the grid, reopen screen, marks on the approval list, server-side block for missing days |
| **K9, K7, K8, K6, K4 — January additions** (Platform + Web; §5.5) | `8.30` refused; right category reason; first click; one row per task; note and holiday name on the phone | DL-8 accepted (same files) | — |
| **K5 — written help** (Web; §5.5) | help for five pages in 7 languages | the screens of DL-8 and of the shipped DL-9 slices finished; turn on the shared help files | page tour |
```

### E-40 — satır 1429: DL eşlemesi

Eski:

```text
T4a = DL-6, T4b = DL-7. Her WP
```

Yeni:

```text
T4a = DL-6, T4b = DL-7, K0–K3 = DL-8, K9 + K7 + K8 + K6 + K4 = DL-9, K5 = DL-10. Her WP
```

### E-41 — satır 1450: §25 açık sorular

Şu satırın altına (değişmez):

```text
one dedicated tenant role, "Ekip toplamı görüntüleyici" (§21.4). Nothing is open for DL-6.
```

Eklenir:

```text

**J-1…J-7 (January 2027, §21.5) wait for the owner.** The text of DL-8…DL-10 is written in the recommended direction; it
is final only after the answers are recorded.
```

### E-42 — satır 1474: Yeni sapmalar (§26)

Şu satırın altına (değişmez; başı gösterildi):

```text
| C-14 | D2 "no new field" | WC-1 needs `timeEntries` with `timeTracking` (`fixture-contract.js:200,318`) | T1 emits the already-declared block (§5.1 …
```

Eklenir:

```text
| C-15 | §5.2 file list; UXH-001 | K5 writes `PageHelpResource.{7}.resx`, `PageHelpCatalog.cs` and the help ledger, shared with other modules | added in §5.5; five ledger rows leave and the tenant ceiling goes down by five from its value on that day (246 on 2026-12-25); turn taken with Meetings and Leave | DL-10 only |
| C-16 | §21.3 M4 "three job flags must be on" | in January one job is on, because the timer and the reminder are off | the rule is now conditional (§21.3); waits for the owner with J-6 | go-live only |
| C-17 | `TimeEntryT2aReadHttpMongoTests.cs:267` protects "finished tasks are not offered" | K3 offers those finished inside the edit window | rule and test change together, split in two (T-42) | No |
```

### E-43 — satır 1490: DL-6'nın eskiyen durumu; karar 7

Eski:

```text
yazıldı 2026-11-11; inceleme ve DL-6 onay satırı bekliyor |
```

Yeni:

```text
yazıldı 2026-11-11; önceki sürüm (`120caffe…`) incelendi (UYGUN) ve onay satırı aldı; onay sürüme bağlı olduğu için bu sürümde yeniden inceleme ve onay gerekir; 10 Ocak'tan sonraya bırakıldı (J-7, sahip kararı bekliyor) |
```

### E-44 — satır 1491: §27 dilim satırları

Şu satırın altına (değişmez; başı gösterildi):

```text
| DL-7 | T4b — per-person weekly report (`time-entry.person-reports.read`, access-logged; DL-1'e dayanır) | Follow-up Items / Out of Scope, Delivery S …
```

Eklenir:

```text
| DL-8 | K0–K3 — January core: typed time never lost, approver sees names/notes/targets/reason also on a phone, missing days named, finished tasks in the picker (Platform + Web; DL-1, DL-3 ve DL-4'e dayanır; dosyalar, sıra ve bitti tanımı §5.5; T-39…T-42'deki her bozma testi koşulur ve kırmızı çıktısı kanıta yazılır) | January 2027 scope — K0–K9 (DL-8, DL-9, DL-10), Frontend File Contract, Validation Rules, Failure Path to Verify, Acceptance Criteria (per decision; each maps to a test in §17), Test Expectations, January 2027 decisions | E4 | plan kimliği yok | plan satırı yok | yazıldı 2026-12-25; J-1…J-7 cevapları, inceleme ve onay satırı bekliyor |
| DL-9 | K9, K7, K8, K6, K4 — January additions: `8.30` refused, right category reason, first click, one row per task, note and holiday name on the phone (Platform + Web; DL-8'e dayanır; her iş ayrı commit; süre yetmezse K4, K6, K8, K7, K9 sırasıyla iner; T-43, T-45…T-48 bozma testleri koşulur) | January 2027 scope — K0–K9 (DL-8, DL-9, DL-10), Frontend File Contract, Validation Rules, Failure Path to Verify, Acceptance Criteria (per decision; each maps to a test in §17), Test Expectations | E4 | plan kimliği yok | plan satırı yok | yazıldı 2026-12-25; J-1…J-7 cevapları, inceleme ve onay satırı bekliyor |
| DL-10 | K5 — written help for five pages in 7 languages (Web; DL-8'e dayanır, ekranlar bitince yazılır; süre yetmezse ilk inen iştir; T-44 bozma testi koşulur) | January 2027 scope — K0–K9 (DL-8, DL-9, DL-10), Acceptance Criteria (per decision; each maps to a test in §17), Test Expectations | E4 | plan kimliği yok | plan satırı yok | yazıldı 2026-12-25; J-1…J-7 cevapları, ortak yardım dosyalarında sıra, inceleme ve onay satırı bekliyor |
```

### E-45 — satır 1078: §13 sayısına yeni yollar

Eski:

```text
(§13 lists 22 for T1–T3, plus the T4a group)
```

Yeni:

```text
(§13 lists 22 for T1–T3, plus the T4a and January 2027 groups)
```

## 5. Yedi karar: hepsi verildi (2026-12-25, öneri yönünde)

Öneri E-38’de (§21.5) yazılıdır. Karar **tersine dönerse** aşağıdaki cümle değişir. “Bugünkü cümle” §4’teki yeni metnin parçasıdır.

| Karar | Soru | Öneri yönü | Durum |
|---|---|---|---|
| J-1 | İzinli gün çizelgede ne zaman görünsün? | İzin canlıya çıkınca, hemen sonra | **verildi, 2026-12-25** |
| J-2 | İzinli güne saat yazılabilsin mi? | Evet; kişi uyarılır, yönetici işareti görür | **verildi, 2026-12-25** |
| J-3 | Yanlış toplantı ya da sayaç satırı sıfırlanabilsin mi? | Evet; neden zorunlu. Hemen sonra | **verildi, 2026-12-25** |
| J-4 | Süresi geçen hafta nasıl açılsın? | Geri gönderilen açık kalır, ötekini yetkili açar. 8 Şubat’tan önce | **verildi, 2026-12-25** |
| J-5 | Eksik hafta gönderilebilsin mi? | Evet; eksik günler tek tek yazılır | **verildi, 2026-12-25** |
| J-6 | Sayaç 10 Ocak’ta kapalı mı? | Evet. Sonucu: üç arka plan işinden yalnız biri açılır; bu da onay ister | **verildi, 2026-12-25** |
| J-7 | On işin hepsi girsin, ekip toplamları sonraya kalsın mı? | Evet | **verildi, 2026-12-25** |

### 5.0 Karar tersine dönerse saat

> Kararlar öneri yönünde verildi; bu tablo kullanılmadı ve F-10…F-17’den önceki saatlerle durur. Geçerli saat §3’tedir.

| Karar | 10 Ocak’a etkisi | Kod | Kurulumla toplam |
|---|---|---|---|
| Öneri yönü | — | 27,75–30,5 | 33,75–36,5 |
| J-1 tersi | +10 saat | 37,75–40,5 | 43,75–46,5 |
| J-2 tersi | yok | 27,75–30,5 | 33,75–36,5 |
| J-3 tersi | yok | 27,75–30,5 | 33,75–36,5 |
| J-4 tersi | yok | 27,75–30,5 | 33,75–36,5 |
| J-5 tersi | +3–5 saat | 30,75–35,5 | 36,75–41,5 |
| J-6 tersi | +8,5–9 saat | 36,25–39,5 | 42,25–45,5 |
| J-7 tersi | yalnız DL-8; +0,5–1 saat bir sayfalık yazı | 15,75–18 | 22,25–25 |

Her satır yalnız o kararın tersini sayar. Birden çok karar dönerse farklar toplanır; J-7 de dönerse onun satırından başlanır.

**Birden çok karar birlikte dönerse metin.** Önce J-7’nin değişiklikleri işlenir, sonra ötekiler. Aşağıdaki parçalarda tek kararlık metin
değil, **buradaki metin geçerlidir**; ötekiler olduğu gibi işlenir. Bu yolla yedi kararın 128 birleşimi de betikle işlendi ve tablolar bozulmadı.
Kararlar verilince sonuç yine baştan sona okunur.

**J-5 + J-7.** J-5’in E-32’deki “page only” parçası işlenmez; yerine:

E-32, önceki değişikliklerden sonraki metin:

```text
- **K0, K2** — page only.
```

Yerine:

```text
- **K2** — server and page: roll back Web first, then Platform. A new Web on an old Platform names the days but the week is
  accepted; an old Web on a new Platform shows its general error text. Weeks already submitted are not touched.
- **K0** — page only.
```

**J-6 + J-7.** J-6’nın E-17 (sıra cümlesi), E-28, E-29 (T-49 satırı), E-30 ve E-40 parçaları işlenmez; yerine aşağıdakiler. DL-11 satırındaki başlık da kısalır (E-44).

E-17, önceki değişikliklerden sonraki metin:

```text
**Order.** K0 → K1 → K2 → K3. None is dropped:
```

Yerine:

```text
**Order.** K0 → K1 → K2 → K3; DL-11 before the timer is switched on. K0–K3 are not dropped:
```

E-28, önceki değişikliklerden sonraki metin:

```text
for DL-8 (T-39…T-42)
```

Yerine:

```text
for DL-8 and DL-11 (T-39…T-42, T-49…T-51)
```

E-29, önceki değişikliklerden sonraki metin:

```text
**Before the timer is switched on anywhere; not part of DL-8:**
```

Yerine:

```text
**DL-11, before the timer is switched on anywhere:**
```

E-30, önceki değişikliklerden sonraki metin:

```text
**DL-8 acceptance:** every sabotage in §17 T-39…T-42
```

Yerine:

```text
**DL-8 and DL-11 acceptance:** every sabotage in §17 T-39…T-42 and T-49…T-51
```

E-40, önceki değişikliklerden sonraki metin:

```text
K0–K3 = DL-8. Her WP
```

Yerine:

```text
K0–K3 = DL-8, T-49 + K10 + K11 = DL-11. Her WP
```

E-44, önceki değişikliklerden sonraki metin:

```text
January 2027 scope — K0–K9 (DL-8, DL-9, DL-10)
```

Yerine:

```text
January 2027 scope — K0–K3 (DL-8)
```

**J-1 + J-2.** E-33’te J-1 geçerlidir: izin satırı bütünüyle çıkar, J-2’nin E-33 parçası işlenmez. Saat yazmayı reddetme kuralı J-1’in izin dilimine girer:

E-38, önceki değişikliklerden sonraki metin:

```text
the leave is corrected first | No (goes with J-1) |
```

Yerine:

```text
the leave is corrected first | **Yes, with J-1** |
```

Her kararın ters hâli pakete betikle tek başına işlendi: eski parçalar bir kez bulundu, tablolar bozulmadı, J-7’de K4–K9, DL-9 ve DL-10’dan söz eden cümle kalmadı.

#### J-1 tersine dönerse

İzin paketine de ek gerekir ve §5.5’e bir izin dilimi yazılır; o cümleler bugün yazılamaz, çünkü işin sahibi belli değil. İzin aynı gün canlı olmalıdır.

**E-38**, bugünkü:

```text
Right after January, once Leave is live | No |
```

Yerine:

```text
On 2027-01-10; Leave goes live the same day | **Yes, a leave slice** |
```

**E-33**, şu parça çıkar:

```text
- Leave on the timesheet (J-1) and the mark for hours on a leave day (J-2). Needs Leave live and an addition to both packs.
```

#### J-2 tersine dönerse

10 Ocak kodu değişmez; karar 1 ile birlikte yapılır.

**E-38**, bugünkü:

```text
Yes; the person is warned and the approver sees a mark
```

Yerine:

```text
No; a duration on a leave day is refused, the leave is corrected first
```

**E-33**, bugünkü:

```text
the mark for hours on a leave day (J-2)
```

Yerine:

```text
the refusal of hours on a leave day (J-2)
```

#### J-3 tersine dönerse

10 Ocak kodu değişmez. K5’in “en az 15 dakika kalır” cümlesi iki hâlde de doğrudur.

**E-38**, bugünkü:

```text
Yes, with a mandatory reason, the old value stays as a trace. Right after January; until then the 15-minute minimum of §4.2 applies
```

Yerine:

```text
No; the 15-minute minimum of §4.2 stays
```

**E-33**, şu parça çıkar:

```text
- Setting a wrong meeting or timer row to zero with a reason (J-3).
```

#### J-4 tersine dönerse

10 Ocak kodu değişmez. Bedeli: geç gelen ret ekrandan düzeltilemez.

| Blok | Ne olur | Başı |
|---|---|---|
| E-33 | Bu madde çıkar | `- **Before 2027-02-08**` |

**E-38**, bugünkü:

```text
A returned week stays open until it is approved; any other is reopened by the time admin with a reason. In use **before 2027-02-08**
```

Yerine:

```text
No change: a week past its window stays locked and only the existing endpoint reopens it
```

#### J-5 tersine dönerse

Saat: sunucu kuralı 0,5–1, sunucu testi 1, ekran ile yedi dil 0,5–1, var olan testlerin ortak düzeneği 1–2. Son kalem şundandır: test düzeneği bugün iki saatlik hafta gönderiyor (`TimeEntryScenario.cs`, `SubmittedWeekAsync`) ve 16 test dosyası bu yolu ya da gönderme ucunu kullanıyor. İzin görünmediği için izinli günü olan herkes takılır.

**E-38**, bugünkü:

```text
Yes; empty, short and not-yet-reached days are named one by one
```

Yerine:

```text
No; a week with an empty, short or not-yet-reached working day is refused by the server and the days are named
```

**E-17**, bugünkü:

```text
missing days are named, an unreadable duration is kept (J-5)
```

Yerine:

```text
a week with missing days is refused, an unreadable duration is kept (J-5)
```

**E-17**, bugünkü:

```text
Submit box lists empty, short and not-yet-reached working days; the week can still be submitted. An unreadable duration stays in the cell and stops every write | `J/core.js`, `J/index.js`, `V/_IndexL10n.cshtml`, `R/TimeEntryIndex.{7}.resx` | `WT/time-entry-core.test.js`, `WT/time-entry-page.test.js` |
```

Yerine:

```text
The server refuses a week with an empty, short or not-yet-reached working day; the page names the days before it asks. An unreadable duration stays in the cell and stops every write | `TE/Handlers/CommandHandlers/SubmitTimesheetWeekHandler.cs`, `TE/TimeEntryModels.cs` (reason code), `J/core.js` (also the code-to-text map), `J/index.js`, `V/_IndexL10n.cshtml`, `R/TimeEntryIndex.{7}.resx` | `ST/TimesheetWeekHttpMongoTests.cs`, `ST/TimeEntryScenario.cs` (the shared fixture submits a two-hour week and must fill it), `WT/time-entry-core.test.js`, `WT/time-entry-page.test.js`, `WT/time-entry-reason-code-bridge.test.js` |
```

**E-18**, bugünkü:

```text
"Back to the week" and "Submit anyway" (K2, J-5)
```

Yerine:

```text
"Back to the week" only (K2, J-5)
```

**E-18**, bugünkü:

```text
card still show neither rows nor missing days (§20).
```

Yerine:

```text
card still do not show the rows (§20).
```

**E-20**, bugünkü:

```text
working days that are empty, below target or still to come are named; **a warning only**, the person may submit | none (page) | — |
```

Yerine:

```text
no working day may be empty, below its target or still to come; a day the calendar cannot resolve counts as a working day | handler, from the same day targets the grid shows → 409 | `TIMESHEET_DAYS_MISSING` |
```

**E-21**, bugünkü:

```text
  missing-day list is wrong; prevented by
```

Yerine:

```text
  submit is refused for the wrong reason; prevented by
```

**E-27**, bugünkü:

```text
missing days and unreadable durations (T-41; J-5)
```

Yerine:

```text
missing days refused, unreadable durations (T-41; J-5)
```

**E-27**, bugünkü:

```text
both are named and the week can still be submitted.
```

Yerine:

```text
both are named and the submit is refused with 409 `TIMESHEET_DAYS_MISSING`; nothing is written.
```

**E-27**, bugünkü:

```text
the two remaining days are named as "not here yet".
```

Yerine:

```text
the two remaining days are named as "not here yet" and the submit is refused.
```

**E-29**, bugünkü:

```text
| T-41 | K2 | Pure day calculation
```

Yerine:

```text
| T-41 | K2 | HTTP + Mongo: empty, short, future working day → 409 `TIMESHEET_DAYS_MISSING`, week still Draft, no approval started; weekend, holiday and half day at half target → accepted. The code has its text through the bridge test. Pure day calculation
```

**E-29**, bugünkü:

```text
| count the weekend; skip days still to come;
```

Yerine:

```text
| remove the server check; check only empty days, not short ones; delete the `core.js` mapping; count the weekend; skip days still to come;
```

**E-32**, bugünkü:

```text
the day is named; "Submit anyway" works
```

Yerine:

```text
the day is named and the submit is refused; the day is then filled to go on
```

**E-32**, bugünkü:

```text
- **K0, K2, K4, K6, K8, K9** — page only.
```

Yerine:

```text
- **K2** — server and page: roll back Web first, then Platform. A new Web on an old Platform names the days but the week is
  accepted; an old Web on a new Platform shows its general error text. Weeks already submitted are not touched.
- **K0, K4, K6, K8, K9** — page only.
```

**E-32**, bugünkü:

```text
missing-day warning are wrong: ask before go-live
```

Yerine:

```text
submit check are wrong and people cannot submit: ask before go-live
```

**E-33**, bugünkü:

```text
target and "missing day" mark. Until then a bulk or card approval can pass a short
  week unnoticed.
```

Yerine:

```text
target and rows. A short week can no longer be submitted (J-5); a short week submitted before that
  date can still be approved unnoticed.
```

**E-39**, bugünkü:

```text
missing days named; finished tasks in the picker
```

Yerine:

```text
missing days refused; finished tasks in the picker
```

**E-39**, bugünkü:

```text
marks on the approval list, server-side block for missing days |
```

Yerine:

```text
marks on the approval list |
```

**E-44**, bugünkü:

```text
missing days named, finished tasks
```

Yerine:

```text
missing days refused, finished tasks
```

#### J-6 tersine dönerse

Yeni dilim **DL-11** gerekir: T-49 0,5–1 saat, K10 gece yarısı uyarısı 4, K11 çakışmada yazılanı koruma 4. Son ikisini Aralık raporu “sayaç açılmadan önce” ister (rapor §5, 12, 13 ve 16. satırlar). Hukuk cevapları (§22) ayrıca gerekir; İsviçre şirketinde 1–3 ve 6. maddeler cevaplanmadan açılmaz.

**E-38**, bugünkü:

```text
Yes, for every company; the weekly reminder is off too, so only the decision sweep job runs (§21.3) | No, a setting |
```

Yerine:

```text
No; the timer is switched on for the companies named here, after the §22 answers and the acceptance of DL-11; the sweep and midnight jobs run | **Yes, DL-11** |
```

**E-01**, bugünkü:

```text
(CT-APR-01/02). DL-1…DL-5 stay
```

Yerine:

```text
(CT-APR-01/02). DL-11 (T-49, K10, K11) makes the timer safe to switch on (J-6). DL-1…DL-5 stay
```

**E-17**, bugünkü:

```text
**Order.** K0
```

Yerine:

```text
| **T-49** page read first, then the midnight job | DL-11 | Test only; the rule is D3 | — | `ST/TimerMidnightAndDraftHttpMongoTests.cs` |
| **K10** work past midnight is not lost silently | DL-11 | The timer still stops at 00:00; the banner says that time after midnight was not recorded and is entered by hand | `J/index.js`, `V/_IndexL10n.cshtml`, `R/TimeEntryIndex.{7}.resx` | `WT/time-entry-page.test.js` |
| **K11** a version conflict keeps what was typed | DL-11 | When the timer or another tab changed the week, the page takes the new version, keeps the typed values as not saved and says so | `J/core.js`, `J/index.js`, `V/_IndexL10n.cshtml`, `R/TimeEntryIndex.{7}.resx` | `WT/time-entry-core.test.js`, `WT/time-entry-page.test.js` |

**Order.** K0
```

**E-17**, bugünkü:

```text
→ K4 → K5. K2,
```

Yerine:

```text
→ K4 → K5; DL-11 before the timer is switched on. K2,
```

**E-27** bloğunun sonuna eklenir:

```text
**DL-11 — before the timer is switched on (T-49…T-51)**
- [ ] K10-1 A timer started at 22:00 and still running at 00:30: 2 hours on the first day, and the banner says the rest was
      not recorded and is entered by hand.
- [ ] K11-1 The week changed elsewhere while a value was typed: after the refused save the typed value stays as not saved,
      the page says why, and the next save writes it without losing the other change.
```

**E-28**, bugünkü:

```text
for DL-8…DL-10 (T-39…T-48)
```

Yerine:

```text
for DL-8…DL-11 (T-39…T-51)
```

**E-29**, bugünkü:

```text
**Before the timer is switched on anywhere; not part of DL-8…DL-10:**
```

Yerine:

```text
**DL-11, before the timer is switched on anywhere:**
```

**E-29** bloğunun sonuna eklenir:

```text
| T-50 | K10 | Page test: banner after a run cut at midnight names the unrecorded time | show the plain "auto-closed" banner → red |
| T-51 | K11 | Page test: save answered with `TIMESHEET_CONCURRENCY_CONFLICT`, then a changed week | rebuild the rows from the server → typed value gone → red; overwrite the other change → red |
```

**E-30**, bugünkü:

```text
**DL-8…DL-10 acceptance:** every sabotage in §17 T-39…T-48
```

Yerine:

```text
**DL-8…DL-11 acceptance:** every sabotage in §17 T-39…T-51
```

**E-32**, bugünkü:

```text
Weekly reminder and the timer of every company stay **off** (J-6)
```

Yerine:

```text
Weekly reminder stays **off**; the timer is switched on only for the companies named in J-6, with a reason, after step 9
```

**E-32**, bugünkü:

```text
Turn on the decision sweep job (§21.3)
```

Yerine:

```text
Turn on the decision sweep job and the midnight job (§21.3)
```

**E-32**, bugünkü:

```text
- **Setup.** Sweep job off
```

Yerine:

```text
- **Timer.** Switch the company off again: running timers close at that moment, time already written stays. Then turn the
  midnight job off.
- **Setup.** Sweep job off
```

**E-33**, şu parça çıkar:

```text
two-tab conflict keeps the typed values; 
```

**E-39** bloğunun sonuna eklenir:

```text
| **T-49, K10, K11 — timer ready** (Web + test; §5.5) | proof that a page read before the job sends nothing; work past midnight named; conflict keeps typed values | DL-8 accepted; the §22 answers for the companies named in J-6 | idle detection; overlap check with meetings |
```

**E-40**, bugünkü:

```text
K5 = DL-10. Her WP
```

Yerine:

```text
K5 = DL-10, T-49 + K10 + K11 = DL-11. Her WP
```

**E-42**, bugünkü:

```text
in January one job is on, because the timer and the reminder are off
```

Yerine:

```text
in January two jobs are on, because only the reminder is off
```

**E-44** bloğunun sonuna eklenir:

```text
| DL-11 | T-49, K10, K11 — timer ready: page read before the midnight job sends nothing, work past midnight is named, a conflict keeps typed values (Web + test; DL-2 ve DL-8'e dayanır; T-49…T-51 bozma testleri koşulur; sayaç bu dilim kabul edilmeden açılmaz) | January 2027 scope — K0–K9 (DL-8, DL-9, DL-10), Acceptance Criteria (per decision; each maps to a test in §17), Test Expectations | E4 | plan kimliği yok | plan satırı yok | yazıldı 2026-12-25; hukuk cevapları, inceleme ve onay satırı bekliyor |
```

#### J-7 tersine dönerse

DL-9 ve DL-10 pakete hiç yazılmaz. **“8.30” cümlesi:** E-34 işlenmez, E-20 bugünkü davranışı söyler (8:15 kaydedilir), §20 bunu bilinen sınır olarak yazar; paket ile kod çelişmez. Yardım yerine uygulama dışında bir sayfalık yazı verilir (0,5–1 saat, tahmin).

**İşlenmeyen bloklar:** E-19, E-34. Paketin eski cümlesi kalır.

| Blok | Ne olur | Başı |
|---|---|---|
| E-17 | Bu satır çıkar | `**K4**` |
| E-17 | Bu satır çıkar | `**K5**` |
| E-17 | Bu satır çıkar | `**K6**` |
| E-17 | Bu satır çıkar | `**K7**` |
| E-17 | Bu satır çıkar | `**K8**` |
| E-17 | Bu satır çıkar | `**K9**` |
| E-17 | Bu madde çıkar | `**Order.**` |
| E-21 | Bu madde çıkar | `- **`8.30` typed (K9)**` |
| E-21 | Bu madde çıkar | `- **"Attended" pressed before the categories` |
| E-27 | Buradan bloğun sonuna kadar çıkar | `**K4 — phone (T-43)**` |
| E-29 | Bu satır çıkar | `T-43` |
| E-29 | Bu satır çıkar | `T-44` |
| E-29 | Bu satır çıkar | `T-45` |
| E-29 | Bu satır çıkar | `T-46` |
| E-29 | Bu satır çıkar | `T-47` |
| E-29 | Bu satır çıkar | `T-48` |
| E-32 | Bu satır çıkar | `- **K7** —` |
| E-32 | Bu satır çıkar | `- **K5** —` |
| E-39 | Bu satır çıkar | `**K9, K7, K8, K6, K4` |
| E-39 | Bu satır çıkar | `**K5 — written help` |
| E-42 | Bu satır çıkar | `C-15` |
| E-44 | Bu satır çıkar | `DL-9` |
| E-44 | Bu satır çıkar | `DL-10` |

**E-01**, bugünkü:

```text
(DL-8, DL-9, DL-10; §5.5).** Ten small slices (K0–K9) that make the
```

Yerine:

```text
(DL-8; §5.5).** Four small slices (K0–K3) that make the
```

**E-17**, bugünkü:

```text
January 2027 scope — K0–K9 (DL-8, DL-9, DL-10)
```

Yerine:

```text
January 2027 scope — K0–K3 (DL-8)
```

**E-17**, bugünkü:

```text
**Design rules.**
```

Yerine:

```text
**Order.** K0 → K1 → K2 → K3. None is dropped: without them the timesheet is not shown on 10 January. A half-finished
slice does not ship.

**Design rules.**
```

**E-17**, bugünkü:

```text
- K1/K4 half day:
```

Yerine:

```text
- K1 half day:
```

**E-17**, bugünkü:

```text
§21.5. (3) For DL-10: turn taken on the shared help files (Meetings and Leave write to them too).
```

Yerine:

```text
§21.5.
```

**E-17**, bugünkü:

```text
T-39…T-48
```

Yerine:

```text
T-39…T-42
```

**E-17**, bugünkü:

```text
for K0, K1, K4 and K8 (these
```

Yerine:

```text
for K0 and K1 (these
```

**E-18**, şu parça çıkar:

```text
 Phone day view: note and holiday name (K4).
```

**E-20**, bugünkü:

```text
| duration text (K2, K9) | unreadable text, or two digits after a point or comma other than 00/25/50/75, is kept in the cell;
```

Yerine:

```text
| duration text (K2) | unreadable text is kept in the cell; `8.30` is **not** unreadable: it is still read as 8.3 hours and saved as 8:15 with the rounding note (known limit, §20);
```

**E-27**, bugünkü:

```text
### January 2027 — K0–K9 (§5.5; DL-8, DL-9, DL-10)
```

Yerine:

```text
### January 2027 — K0–K3 (§5.5; DL-8)
```

**E-28**, bugünkü:

```text
for DL-8…DL-10 (T-39…T-48)
```

Yerine:

```text
for DL-8 (T-39…T-42)
```

**E-29**, bugünkü:

```text
not part of DL-8…DL-10:**
```

Yerine:

```text
not part of DL-8:**
```

**E-30**, bugünkü:

```text
**DL-8…DL-10 acceptance:** every sabotage in §17 T-39…T-48
```

Yerine:

```text
**DL-8 acceptance:** every sabotage in §17 T-39…T-42
```

**E-32**, bugünkü:

```text
DL-8…DL-10 (added 2026-12-25) are small corrections of delivered screens. They bring
```

Yerine:

```text
DL-8 (added 2026-12-25) is a set of small corrections of delivered screens. It brings
```

**E-32**, bugünkü:

```text
capability, so they stay in this pack (module-pack-standard §16); their rows say
```

Yerine:

```text
capability, so it stays in this pack (module-pack-standard §16); its row says
```

**E-32**, bugünkü:

```text
(K0, K2, K3, K4, K6,
  K8 and K9 share `index.js`; K9 stands on K2, so K2 is not reverted while K9 stays)
```

Yerine:

```text
(all four edit
  `index.js`)
```

**E-32**, bugünkü:

```text
- **K0, K2, K4, K6, K8, K9** — page only.
```

Yerine:

```text
- **K0, K2** — page only.
```

**E-32**, bugünkü:

```text
none: not coded | all of K0–K9 |
```

Yerine:

```text
none: not coded | all of K0–K3 |
```

**E-32**, bugünkü:

```text
DL-6, DL-8…DL-10 and go-live are open
```

Yerine:

```text
DL-6, DL-8 and go-live are open
```

**E-33** bloğunun sonuna eklenir:

```text
- **Known limits left by J-7:** `8.30` is saved as 8:15; the first click on "Save draft" can be lost; a manual row next to a
  plan row of the same task makes the save fail; a missing meeting category is reported as a task problem; no note and no
  holiday name on the phone; no page help — users get a one-page note outside the product that says to type `8:30`.
```

**E-38**, bugünkü:

```text
DL-8…DL-10 follows it.
```

Yerine:

```text
DL-8 follows it.
```

**E-38**, bugünkü:

```text
Yes: DL-8, DL-9, DL-10 now, DL-6 after 10 January
```

Yerine:

```text
No: only DL-8 (K0–K3) goes into January
```

**E-40**, bugünkü:

```text
K0–K3 = DL-8, K9 + K7 + K8 + K6 + K4 = DL-9, K5 = DL-10. Her WP
```

Yerine:

```text
K0–K3 = DL-8. Her WP
```

**E-41**, bugünkü:

```text
The text of DL-8…DL-10 is
```

Yerine:

```text
The text of DL-8 is
```

**E-44**, bugünkü:

```text
(Platform + Web; DL-1, DL-3 ve DL-4'e dayanır; dosyalar, sıra ve bitti tanımı §5.5; T-39…T-42'deki her bozma testi koşulur ve kırmızı çıktısı kanıta yazılır) | January 2027 scope — K0–K9 (DL-8, DL-9, DL-10)
```

Yerine:

```text
(Platform + Web; DL-1, DL-3 ve DL-4'e dayanır; dosyalar, sıra ve bitti tanımı §5.5; T-39…T-42'deki her bozma testi koşulur ve kırmızı çıktısı kanıta yazılır) | January 2027 scope — K0–K3 (DL-8)
```

J-7’nin ikinci yarısı tersine dönerse (ekip toplamları öne alınırsa) E-43’teki “10 Ocak'tan sonraya bırakıldı (J-7, sahip kararı bekliyor)” parçası çıkar;
DL-6 bu sürümün inceleme ve onayından sonra dağıtılır. Süresi bu ekte yoktur.

### 5.1 Karar 3 ve 4 öneri yönünde çıkarsa: sonraki revizyonun cümleleri

Bu cümleler **şimdi işlenmez**; kural koddan önce değişirse paket ile ekran çelişir. İşi yapacak revizyon hazır bulsun diye yazıldı.

| Karar | Satır | Eski | Yeni |
|---|---|---|---|
| J-3 | 249 | multiple of 15, 15…960 (> 960 refused as implausible — A3) | multiple of 15, 15…960 (> 960 refused as implausible — A3); a `Meeting` or `Timer` row may also be 0 with a mandatory reason, the captured value is kept |
| J-3 | 730 | \| `TimeEntry.DurationMinutes` \| multiple of 15, 15…960 \| validator \| | \| `TimeEntry.DurationMinutes` \| multiple of 15, 15…960; 0 only for a `Meeting` or `Timer` row with a reason \| validator \| |
| J-4 | 325 | older unsubmitted weeks need a time-admin reopen with reason (A9) | older unsubmitted weeks need a time-admin reopen with reason (A9); a week returned by the approver stays open until it is approved |
| J-4 | 734 | revision `Status == Draft` **and** (inside the edit window **or** reopened) | revision `Status == Draft` **and** (inside the edit window **or** reopened **or** returned by the approver and not approved since) |
| J-4 | 916 | (current + 4 previous weeks) unless reopened with a reason (server-checked). | (current + 4 previous weeks) unless reopened with a reason or returned by the approver (server-checked). |

Karar 4 ayrıca “Haftayı aç” ekranını §5.2’ye ekler. Karar 1 ve 2 İzin paketine de (`MOD-0280-FU02`) dokunur; cümleleri o iş sahiplenilince yazılır.

## 6. Ekim bulguları nerede kapanıyor

| Bulgu | Bloklar | İşlenince ne kalır |
|---|---|---|
| F-1 (ENGEL) sabah bildirimi | E-24, E-25, E-26, E-29 (T-49), E-37 | Metin kapanır; T-49 **yazılmadan sayaç açılmaz** |
| F-2 kayıt anahtarları | E-08, E-09 | Kalmaz |
| F-3 onay anahtarı | E-12, E-13 | Kalmaz |
| F-4 uç listesi | E-10, E-14, E-15, E-16 | Kalmaz |
| F-5 e-posta dili | E-35, E-36, E-32 | Kalmaz |
| F-6 takvim kimliği | E-03…E-07 | Kalmaz |
| F-7 açık borçlar | E-33 | Borçların kendisi açık; BL-479’un dizini kodda var, defteri CT kapatır |
| F-8 kurulum ve roller | E-22, E-23, E-32, E-37 | Canlı roller ve ayarlar okunmadı |
| F-9 kanıt ve kutular | E-31, E-32 (§19.7), E-30, E-45 | Testler yayın sürümünde koşulmalı; ölçülmeyenler haritada yazılı |

“Kalmaz”, metnin pakete işlenip incelenmesinden sonrası içindir. Bugün paket değişmediği için bulgular açıktır.

## 7. Kapsam taslağından farklar

- K3 dosyalarına `TimeEntryPorts.cs` eklendi: yeni okuma, bağlantı arayüzüne (port) de yazılır.
- F-9’da kutular işaretlenmedi, ayrı kanıt haritası yazıldı; Ekim karşılaştırmasının istediği budur.
- F-2’de “sekiz” yerine “dokuz” koleksiyon yazıldı: bildirim işareti tablosu sonradan geldi.
- Web, K1 ve K3’ün yeni alanları gelmese de çalışır kuralı eklendi; geri alma buna dayanır.
- Üst bilgide (frontmatter) değişiklik yazılmadı. Kararlar verilince `decided_by` satırına J-1…J-7 ve tarihi eklenir.

## 8. Açık kalanlar

1. Sahibin prototipi görmesi (yedi karar 2026-12-25'te verildi).
2. Yeni paketin bağımsız incelemesi ve onay satırı.
3. K0, K1, K3, K4 ve K8 davranışları koddan okundu; gerçek tarayıcı ve telefonda denenmeli.
4. Kapandı: şirketin günü 8 saat (sahip, 2026-12-25).
5. Hukuk cevapları (paket §22): gerçek çalışan verisi bunlardan önce girilmez.
6. Geri alma adımları denenmedi.
7. Haftalık hatırlatmanın 10 Ocak’ta kapalı kalması kurulum önerisidir, J-6’nın parçası değildir; sahip 25 Aralık 2026’da kabul etti (defter 103).
8. T-49, sayaç açılmadan önce ayrı dilim ve onayla yazılır.

## 9. İncelemenin bulguları ve cevabı

Her bulgu kaynağından yeniden okundu. Bozma testleri koşulmadı; kırmızı olacakları koddan çıkarıldı.

| Bulgu | Sonuç | Nerede |
|---|---|---|
| B1 kiracı bozma testi | Kabul, **eksik söylenmiş:** arka arkaya iki değil **üç** kiracı süzgeci var. Hafta (`GetByIdAsync`), onay görevi (`ListByInstanceIdsAsync`) ve atama kaydı (`RuntimeAssignmentSnapshotRepository.ListByIdsAsync`, `WorkflowRepositories.cs:785`). Üçü ayrı düzenekle, kategori okuması dördüncü düzenekle ölçülür | E-27 (K1-7, K3-6), E-29 (T-40, T-42) |
| B2 eksik bozma testleri | Kabul. “Katıldım”, “katılmadım”, plan, üst üste yükleme ve kaydedilmemiş değer eklendi; geçersiz süre denetimi beş işlemde tek tek bozulur | E-29 (T-39, T-41) |
| B3 K3 ekran testi | Kabul. Sayfa testi, başlık, sıra, arama sözü ve eski Platform cevabı eklendi | E-17, E-27 (K3-5), E-29 (T-42) |
| B4 ters kararlar | Kabul. J-5, J-6 ve J-7 blok blok, saatiyle yazıldı; J-6 için DL-11 metni hazır | §5 |
| B5 E-24 ile N6 | Kabul. İkisi de “en çok bir”; işaret gönderimden önce alınır; e-posta gece yarısından hemen sonra çıkar | E-24, E-25 |
| B6 `J/index.js` | Kabul | E-17 |
| B7 ölçülemeyen yerleşim | Kabul. İki madde gerçek telefonda bakılır, görüntü kanıta konur | E-27, E-29 (T-40, T-43) |
| B8 tek ön koşul | Kabul. Yedi cevabın hepsi yazılmadan onay istenmez | E-17, E-39, E-44 |
| B9 sayı ve başlık | Kabul | E-45, E-38, E-44 |
| B10 bilinmeyen kategori kodu | Kabul. Yeni neden yalnız varsayılan kategori içindir | E-19, E-27 (K7-1), E-29 (T-46) |

**Katılınmayan tek ölçüm:** inceleme kanıt haritasında 34 test adı sayıyor. Betik haritada **44** ayrı test adı buldu; 44’ü de test
kaynaklarında tanımlı. Sonucu değiştirmez.
