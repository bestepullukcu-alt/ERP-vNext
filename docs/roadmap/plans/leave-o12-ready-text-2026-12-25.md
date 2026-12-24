# İzin paketi: O-12 kararı için hazır metin (25 Aralık 2026)

**Bu dosya karar değildir.** O-12'yi sahip verir. Karar gelince aşağıdaki yollardan yalnız biri pakete işlenir.

- Paket: `execution/domains/human-capital-management/module-packs/MOD-0280-FU02-leave-absence-management.md`, revizyon 15
- sha256: `adb7ff27026ecff1418e80c15040fd7c8a1ec7b79aa4acae01f3817934123ce5`. Satır numaraları yalnız bu özet için geçerlidir; özet farklıysa eski metinle ara.
- Değişiklikler alttan üste doğru uygulanır; öyle yapılınca satır numaraları kaymaz.
- `{tarih}` ve `{yıl-ay}` karar günüyle doldurulur. K-İ29, karar İş defterinin "İzin kararları" listesine 29. madde olarak yazılınca geçerli bir addır.
- İki yol da pakete bellekte uygulanıp ölçüldü: 20 dilim, 120 kabul maddesi, her madde tek dilimde, toplam 35–58 saat.

## Soru

Yönetici, Görev Merkezi'ndeki izin kartından ret ya da "bilgi iste" yapınca serbest metin yazıyor. Oraya "ameliyat olacakmış" gibi sağlık bilgisi
yazılabilir ve onay modülünde (MOD-0023) kalır.

| | A (öneri) | B |
|---|---|---|
| Yönetici ne görür | Kartta onayla, devret ve izin sayfasının bağlantısı. Ret ve "bilgi iste" yok, not alanı yok | Kart bugünkü gibi |
| Ret nerede | İzin sayfasında, hazır listeden nedenle | Kartta serbest metinle ya da izin sayfasında listeden |
| Çalışan nedeni görür mü | Evet | Karttan reddedilirse hayır |
| Kod | MOD-0024'te 5 dosya, 1–2 ajan saati | Yok |
| Paket metni | Aşağıdaki 12 değişiklik | Aşağıdaki 14 değişiklik |
| Gereken izin | Sahibin «onayla» sözü; MOD-0024 için XMC-001 izni | Sahibin «onayla» sözü ve riski kabul ettiğini yazan sözü |
| DL-4 neyi bekler | MOD-0024 değişikliği ve DL-12 ana dalda | Kabul kaydı ana dalda |
| İki yoldan sonra | Yeni revizyon için kısa bağımsız inceleme ve yeni onay satırı | Aynı |

"Devret" sahibe sorulan cümlede geçmiyor. Paket onu kartta bırakıyor, çünkü notsuz devirde serbest metin yok. Sahip "yalnız onay" derken devri de kapatmak
istiyorsa pakette satır 371–373 (*Card* ve *Server*) ayrıca değişir.

## A yolu: karttan ret kapalı

### Etkilenenler

- **Kabul maddeleri:** AC-120 (metni aynı; ölçtüğü şey A bloğundaki "Shown in DL-4"). AC-93 aynı kalır ve reddin tek yolu olur. AC-85, AC-86 ve AC-112 değişmez.
- **Dilim:** DL-4 artık DL-12'yi de bekler. DL-1, DL-2, DL-3, DL-19 ve DL-5…DL-15 beklemez.
- **MOD-0024 dosyaları** (kök `services/Diten.Platform/`): `src/Diten.Platform.Application/Features/WorkAggregation/Services/IApprovalSourceResolver.cs`,
  `…/Services/WorkItemProjectionService.cs`, `…/Providers/WorkflowApprovalWorkItemActionDispatcher.cs`,
  `tests/Diten.Platform.Application.Tests/WorkAggregation/WorkItemProjectionServiceTests.cs`, `…/WorkItemActionDispatchTests.cs`.
- **Önce karşı paket:** `MOD-0024-WC1-work-item-provider-projection.md` kart ve kaynak çözücüyü anlatıyor. Gönderme kapısını (dispatcher) anlatan belge
  `execution/portfolio/delivery-capability-packs/DCP-004-provider-action-dispatch.md`. MOD-0024 tarafı kaydı yazarken ikisine de bakmalı.

### Paket değişiklikleri

**1. satır 31** (sürüm)

Eski:

````text
> **Revision 15 (2026-12-25).** `ready-for-dev` means ready for review. **It is not an approval:** no code is written without the owner's
````

Yeni:

````text
> **Revision 16 ({tarih}).** `ready-for-dev` means ready for review. **It is not an approval:** no code is written without the owner's
````

**2. satır 303** (izin MOD-0024 için de istenir)

Eski:

````text
  No calendar or Working Hours file changes. If the chosen route of §Task Center card changes MOD-0024, that consent is asked with the choice.
````

Yeni:

````text
  No calendar or Working Hours file changes. The change in MOD-0024 (§Task Center card, five files) is part of this consent.
````

**3. satır 335** (yalnız son iki hücre)

Eski:

````text
| P-5 | The Task Center card of a leave approval. Measured: every open approval offers reject and "request info" with required free text, and an optional note on approve and delegate (`WorkItemProjectionService.BuildActionableActions`). The text can hold health information and stays in MOD-0023. Leave cannot close this from its own files: the resolver has no answer about actions, and the dispatcher knows only the task id | MOD-0024; **not** the same change as MOD-0251's Ö-8, which covers only `restrictedContent` types and brings no reason list; leave does not use that kind of definition | §Task Center card | **DL-4**, because DL-4 opens real use. What exactly it waits for is in §Task Center card |
````

Yeni:

````text
| P-5 | The Task Center card of a leave approval. Measured: every open approval offers reject and "request info" with required free text, and an optional note on approve and delegate (`WorkItemProjectionService.BuildActionableActions`). The text can hold health information and stays in MOD-0023. Leave cannot close this from its own files: the resolver has no answer about actions, and the dispatcher knows only the task id | MOD-0024; **not** the same change as MOD-0251's Ö-8, which covers only `restrictedContent` types and brings no reason list; leave does not use that kind of definition | 1–2 h | **DL-4**, because DL-4 opens real use |
````

**4. satır 364–367** (karar yazılır)

Eski:

````text
K-İ23 stands: in the end the card offers the closed list. Open is the time until then, and it matters from **DL-4** on: DL-4 opens the real employee
adapter, so from there a real manager sees the card. Before DL-4 no real request can exist. **DL-4 does not start its acceptance, and the adapter is not switched
on, before the chosen route's "DL-4 waits for" is there.** Everything that differs between the routes is in the two blocks. When the owner has
chosen (O-12), the other block and the O-12 row are deleted; no other text depends on the choice.
````

Yeni:

````text
K-İ23 stands: in the end the card offers the closed list. Until then the owner's decision K-İ29 ({tarih}) holds. It matters from **DL-4** on: DL-4 opens the real
employee adapter, so from there a real manager sees the card. Before DL-4 no real request can exist. **DL-4 does not start its acceptance, and the adapter is not
switched on, before "DL-4 waits for" below is there.**
````

**5. satır 369** (başlık)

Eski:

````text
**Route A (recommended): the card is closed.**
````

Yeni:

````text
**The card is closed (K-İ29).**
````

**6. satır 384–392** (B bloğu silinir)

Eski:

````text
**Route B: the risk is accepted.**

- *Card and server:* stay as they are; nothing changes in MOD-0024. A manager may type health information into the card; it stays in MOD-0023, where whoever may
  read the approval's log can read it. A reject from the card stores `UNSPECIFIED`, so the employee sees no reason.
- *Who:* the owner accepts it in writing. The CT writes the owner's words, the date, this risk and its end (the closed list in the card) into
  `docs/records/decisions/{year-month}/hcm-leave-task-center-card-risk-01.md`. Without that file there is no acceptance.
- *DL-4 waits for:* that file on main.
- *Shown in DL-4 (AC-120):* the path of that file in DL-4's delivery, and a reject from the card is stored as `UNSPECIFIED` without its text.
````

Yeni: silinir.

**7. satır 393** (başlık)

Eski:

````text
**After either route: the closed list in the card (K-İ23).** MOD-0024, 2.5–4 h, no slice of this pack waits: `WorkAggregationModels.cs`, the projection and the
````

Yeni:

````text
**Later: the closed list in the card (K-İ23).** MOD-0024, 2.5–4 h, no slice of this pack waits: `WorkAggregationModels.cs`, the projection and the
````

**8. satır 396**

Eski:

````text
MOD-0023's own endpoints and its task page still take a comment, whatever is chosen. Leave never sends, copies or shows one.
````

Yeni:

````text
MOD-0023's own endpoints and its task page still take a comment. Leave never sends, copies or shows one.
````

**9. satır 1087** (bekleme hücresi)

Eski:

````text
| DL-4 | P-2 (first two reads), P-3, P-4; DL-5; **P-5**: what the chosen route of §Task Center card names | 1.5–2.5 | about 12 files; first outgoing service token of Platform | AC-15, AC-101, AC-102, AC-120 |
````

Yeni:

````text
| DL-4 | P-2 (first two reads), P-3, P-4; DL-5, **DL-12**; **P-5** on main | 1.5–2.5 | about 12 files; first outgoing service token of Platform | AC-15, AC-101, AC-102, AC-120 |
````

**10. satır 1117** (üstüne bir madde)

Eski:

````text
- **Revision 15 (2026-12-25), third review (suitable, two low findings).** Checked in code first; both hold. F-105 → §Runtime Constraints 3 and 8, AC-106. The same
````

Yeni:

````text
- **Revision 16 ({tarih}).** The owner chose route A for O-12 (K-İ29): the leave card is closed for reject, "request info" and notes. Route B is deleted.
- **Revision 15 (2026-12-25), third review (suitable, two low findings).** Checked in code first; both hold. F-105 → §Runtime Constraints 3 and 8, AC-106. The same
````

**11. satır 1181** (kapanan soru)

Eski:

````text
A row stops the slice named in its last column. Answered on 2026-12-24 and worked in: K-İ22…K-İ28 (revision 11's O-1…O-8 and O-10).
````

Yeni:

````text
A row stops the slice named in its last column. Answered on 2026-12-24 and worked in: K-İ22…K-İ28 (revision 11's O-1…O-8 and O-10). Answered on {tarih}: O-12 → K-İ29, route A.
````

**12. satır 1187** (satır silinir)

Eski:

````text
| O-12 | **Waiting for the owner.** The Task Center card until the closed list is there. K-İ23 rested on "the same change as Ö-8"; the code does not bear that out. Route A: close reject, "request info" and the notes on the leave card. Route B: accept the risk in writing. Both are complete in §Task Center card | route A | **DL-4** |
````

Yeni: silinir.

## B yolu: risk yazılı kabul edilir

### Etkilenenler

- **Kabul maddeleri:** AC-120 (metni aynı; ölçtüğü şey B bloğundaki "Shown in DL-4"). AC-86 karttan gelen reddi zaten `UNSPECIFIED` olarak ölçüyor.
- **Dilim:** DL-4 yalnız kabul kaydını bekler.
- **Dosya:** yeni kayıt `docs/records/decisions/{yıl-ay}/hcm-leave-task-center-card-risk-01.md`. Kod değişmez.

### Kabul kaydının taslağı

Sahip sözünü söylemeden bu dosya oluşturulmaz.

````text
# İzin: Görev Merkezi kartındaki serbest metin riski

Karar tarihi: {tarih} · Karar veren: sahip · Yazan: CT · Paket: MOD-0280-FU02, revizyon 16 (O-12, K-İ29)

Sahibin sözü (aynen): "{söz}"

Risk: Yönetici, izin kartından reddederken, bilgi isterken, onaylarken ya da devrederken serbest metin yazabilir. Metin sağlık bilgisi içerebilir. MOD-0023'te
kalır ve onay günlüğünü okuyabilen herkes görebilir. İzin modülü bu metni okumaz, kopyalamaz, göstermez. Karttan reddedilen çalışan nedeni görmez.
Geçerlilik: karta hazır neden listesi gelene kadar (K-İ23). Liste gelince bu kabul biter.
````

### Paket değişiklikleri

**1. satır 31** (sürüm)

Eski:

````text
> **Revision 15 (2026-12-25).** `ready-for-dev` means ready for review. **It is not an approval:** no code is written without the owner's
````

Yeni:

````text
> **Revision 16 ({tarih}).** `ready-for-dev` means ready for review. **It is not an approval:** no code is written without the owner's
````

**2. satır 303** (MOD-0024 izni gerekmez)

Eski:

````text
  No calendar or Working Hours file changes. If the chosen route of §Task Center card changes MOD-0024, that consent is asked with the choice.
````

Yeni:

````text
  No calendar or Working Hours file changes, and nothing in MOD-0024.
````

**3. satır 335** (yalnız son iki hücre)

Eski:

````text
| P-5 | The Task Center card of a leave approval. Measured: every open approval offers reject and "request info" with required free text, and an optional note on approve and delegate (`WorkItemProjectionService.BuildActionableActions`). The text can hold health information and stays in MOD-0023. Leave cannot close this from its own files: the resolver has no answer about actions, and the dispatcher knows only the task id | MOD-0024; **not** the same change as MOD-0251's Ö-8, which covers only `restrictedContent` types and brings no reason list; leave does not use that kind of definition | §Task Center card | **DL-4**, because DL-4 opens real use. What exactly it waits for is in §Task Center card |
````

Yeni:

````text
| P-5 | The Task Center card of a leave approval. Measured: every open approval offers reject and "request info" with required free text, and an optional note on approve and delegate (`WorkItemProjectionService.BuildActionableActions`). The text can hold health information and stays in MOD-0023. Leave cannot close this from its own files: the resolver has no answer about actions, and the dispatcher knows only the task id | MOD-0024; **not** the same change as MOD-0251's Ö-8, which covers only `restrictedContent` types and brings no reason list; leave does not use that kind of definition | no code; the owner accepted the risk (K-İ29) | **DL-4**: the acceptance record on main |
````

**4. satır 364–367** (karar yazılır)

Eski:

````text
K-İ23 stands: in the end the card offers the closed list. Open is the time until then, and it matters from **DL-4** on: DL-4 opens the real employee
adapter, so from there a real manager sees the card. Before DL-4 no real request can exist. **DL-4 does not start its acceptance, and the adapter is not switched
on, before the chosen route's "DL-4 waits for" is there.** Everything that differs between the routes is in the two blocks. When the owner has
chosen (O-12), the other block and the O-12 row are deleted; no other text depends on the choice.
````

Yeni:

````text
K-İ23 stands: in the end the card offers the closed list. Until then the owner's decision K-İ29 ({tarih}) holds. It matters from **DL-4** on: DL-4 opens the real
employee adapter, so from there a real manager sees the card. Before DL-4 no real request can exist. **DL-4 does not start its acceptance, and the adapter is not
switched on, before "DL-4 waits for" below is there.**
````

**5. satır 369–383** (A bloğu silinir)

Eski:

````text
**Route A (recommended): the card is closed.**

- *Card:* "Approve", "Delegate" and the link to the detail page. No reject, no "request info", no note on approve or delegate. Reject is done on the detail page.
- *Server:* for object type `leave-request`, read from the task's own instance, the dispatcher refuses `reject` and `requestInfo`, and also refuses `approve` and
  `delegate` when `Comment`, `Reason` or `Note` holds text. It refuses, it does not drop the text silently. Nothing reaches MOD-0023.
- *Who:* MOD-0024, recorded in its pack `MOD-0024-WC1-work-item-provider-projection.md` first; consent XMC-001; 1–2 h. Files:
  `Features/WorkAggregation/Services/IApprovalSourceResolver.cs` (which actions an object type allows, default "all"), `WorkItemProjectionService.cs`,
  `Providers/WorkflowApprovalWorkItemActionDispatcher.cs`, `WorkItemProjectionServiceTests.cs`, `WorkItemActionDispatchTests.cs`. The answer goes by object type, not by the
  resolver's data: a failing resolver would otherwise bring all buttons back.
- *DL-4 waits for:* this change on main **and DL-12**, because the detail page is then the only place to reject. Between the two the order is free: until DL-4
  nobody real needs to reject.
- *Shown in DL-4 (AC-120):* the leave card has no reject, no "request info" and no note, also when leave's resolver fails; a direct call of the two actions, and an
  approve or delegate with text, is refused and MOD-0023's log has no new row; a timesheet card keeps its four actions and its note; sabotage evidence:
  without the object-type rule the buttons are back.
````

Yeni: silinir.

**6. satır 384** (başlık)

Eski:

````text
**Route B: the risk is accepted.**
````

Yeni:

````text
**The risk is accepted (K-İ29).**
````

**7. satır 388–389** (kayıt adı)

Eski:

````text
- *Who:* the owner accepts it in writing. The CT writes the owner's words, the date, this risk and its end (the closed list in the card) into
  `docs/records/decisions/{year-month}/hcm-leave-task-center-card-risk-01.md`. Without that file there is no acceptance.
````

Yeni:

````text
- *Who:* the owner accepted it in writing. The owner's words, the date, this risk and its end (the closed list in the card) are in
  `docs/records/decisions/{yıl-ay}/hcm-leave-task-center-card-risk-01.md`. Without that file there is no acceptance.
````

**8. satır 393** (başlık)

Eski:

````text
**After either route: the closed list in the card (K-İ23).** MOD-0024, 2.5–4 h, no slice of this pack waits: `WorkAggregationModels.cs`, the projection and the
````

Yeni:

````text
**Later: the closed list in the card (K-İ23).** MOD-0024, 2.5–4 h, no slice of this pack waits: `WorkAggregationModels.cs`, the projection and the
````

**9. satır 396**

Eski:

````text
MOD-0023's own endpoints and its task page still take a comment, whatever is chosen. Leave never sends, copies or shows one.
````

Yeni:

````text
MOD-0023's own endpoints and its task page still take a comment. Leave never sends, copies or shows one.
````

**10. satır 1087** (bekleme hücresi)

Eski:

````text
| DL-4 | P-2 (first two reads), P-3, P-4; DL-5; **P-5**: what the chosen route of §Task Center card names | 1.5–2.5 | about 12 files; first outgoing service token of Platform | AC-15, AC-101, AC-102, AC-120 |
````

Yeni:

````text
| DL-4 | P-2 (first two reads), P-3, P-4; DL-5; **P-5**: the acceptance record on main | 1.5–2.5 | about 12 files; first outgoing service token of Platform | AC-15, AC-101, AC-102, AC-120 |
````

**11. satır 1092–1093** (MOD-0024 işi kalmaz)

Eski:

````text
- **Total: 35–58 agent hours; without DL-17 and DL-18 31.5–52.5.** Not in it, because another module writes it: a change in MOD-0024 (§Task Center card). What waits
  for nothing but this pack's approval, P-1 and the slices before it: DL-1, DL-2, DL-3, DL-19, DL-5, DL-6, DL-7, DL-8, DL-9.
````

Yeni:

````text
- **Total: 35–58 agent hours; without DL-17 and DL-18 31.5–52.5.** What waits
  for nothing but this pack's approval, P-1 and the slices before it: DL-1, DL-2, DL-3, DL-19, DL-5, DL-6, DL-7, DL-8, DL-9.
````

**12. satır 1117** (üstüne bir madde)

Eski:

````text
- **Revision 15 (2026-12-25), third review (suitable, two low findings).** Checked in code first; both hold. F-105 → §Runtime Constraints 3 and 8, AC-106. The same
````

Yeni:

````text
- **Revision 16 ({tarih}).** The owner chose route B for O-12 (K-İ29): the card stays as it is and the risk is accepted in writing. Route A is deleted.
- **Revision 15 (2026-12-25), third review (suitable, two low findings).** Checked in code first; both hold. F-105 → §Runtime Constraints 3 and 8, AC-106. The same
````

**13. satır 1181** (kapanan soru)

Eski:

````text
A row stops the slice named in its last column. Answered on 2026-12-24 and worked in: K-İ22…K-İ28 (revision 11's O-1…O-8 and O-10).
````

Yeni:

````text
A row stops the slice named in its last column. Answered on 2026-12-24 and worked in: K-İ22…K-İ28 (revision 11's O-1…O-8 and O-10). Answered on {tarih}: O-12 → K-İ29, route B.
````

**14. satır 1187** (satır silinir)

Eski:

````text
| O-12 | **Waiting for the owner.** The Task Center card until the closed list is there. K-İ23 rested on "the same change as Ö-8"; the code does not bear that out. Route A: close reject, "request info" and the notes on the leave card. Route B: accept the risk in writing. Both are complete in §Task Center card | route A | **DL-4** |
````

Yeni: silinir.

## İşledikten sonra

1. `scripts/pack_approval.py` içindeki `slices()` ve kabul maddesi eşleşmesi yeniden ölçülür.
2. Yeni sha256 için kısa bağımsız inceleme istenir. Önceki inceleme (revizyon 14) bu metni kapsamaz.
3. İş defterine 29. madde yazılır; ardından sahipten «onayla» istenir. Onay sözü R-5 ve R-10 sapmalarını da adıyla anmalıdır.
