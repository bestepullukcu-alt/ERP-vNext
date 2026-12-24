# İzin paketi: O-12 kararı için hazır metin (25 Aralık 2026)

> **Sahibe tek soru.** Ayşe 11–15 Ocak için izin istedi; yöneticisi Mehmet talebi Görev Merkezi'ndeki kartta görüyor. Bugün kartta reddederken kutuya
> "ameliyat olacakmış" yazabilir, onayı başka bölümden Can'a da devredebilir. **Kartta yalnız "Onayla" ve izin sayfasının bağlantısı kalsın mı?**
> - **Evet (önerimiz):** Mehmet izin sayfasında hazır listeden neden seçerek reddeder. Karttan devredemez; tek onaylayan oysa ve birkaç gün yoksa talep onu bekler.
> - **Hayır:** Kart bugünkü gibi kalır. Karta sağlık bilgisi yazılabileceğini yazılı kabul edersiniz; devralan kişi için ayrıca kural yazılır.

**Bu dosya karar değildir.** Karar gelince hangi parçaların işleneceği:

| Sahibin cevabı | Parçalar |
|---|---|
| Evet | O, A, sonra D |
| Hayır | O, B |
| "Metin kalsın ama devredilmesin" | O, B, sonra D |
| "Ret kapansın ama devredilebilsin" | O, A |

**O her cevapta işlenir;** O-12'ye bağlı değildir, yalnız onay satırının yerini düzeltir.

D işlenmezse F-107 açık kalır: devralanın yetkisi, neyi göreceği ve bildirimi için kural ve kabul maddesi yazılmadan DL-5 başlamaz. O metin burada yok.

- Paket: `execution/domains/human-capital-management/module-packs/MOD-0280-FU02-leave-absence-management.md`, revizyon 15
- sha256: `adb7ff27026ecff1418e80c15040fd7c8a1ec7b79aa4acae01f3817934123ce5`. Satır numaraları yalnız bu özet için geçerlidir; özet farklıysa eski metinle ara.
- A ya da B alttan üste doğru uygulanır; öyle yapılınca satır numaraları kaymaz. D sonra, satır numarasıyla değil aranan satırla eklenir.
- `{tarih}` ve `{yıl-ay}` karar günüyle doldurulur. K-İ29 (O-12) ve K-İ30 (devir), iş defterinin "İzin kararları" listesine 29. ve 30. madde olarak yazılınca geçerli
  adlardır.
- A, B, A + D ve B + D, O ile birlikte bellekte uygulanıp ölçüldü: 20 dilim, 120 kabul maddesi, her madde tek dilimde, toplam 35–58 saat.
- İnceleme kaydı: `docs/records/reviews/MOD-0280-FU02/2026-12-25-adb7ff27.md` (F-107, F-108, F-109 burada karşılandı).

## Karşılaştırma

| | A (öneri) | B | D (ek; öneri) |
|---|---|---|---|
| Yönetici ne görür | Kartta onayla ve izin sayfasının bağlantısı; ret, "bilgi iste" ve not yok | Kart bugünkü gibi | Kartta "Devret" yok |
| Ret nerede | İzin sayfasında, hazır listeden nedenle | Kartta serbest metinle ya da izin sayfasında listeden | Değiştirmez |
| Çalışan nedeni görür mü | Evet | Karttan reddedilirse hayır | Değiştirmez |
| Kod | MOD-0024'te 5 dosya, 1–2 ajan saati | Yok | Aynı 5 dosya: A ile aynı değişiklikte, B ile 1–2 ajan saati |
| Paket metni | 18 değişiklik | 18 değişiklik | 6 ekleme |
| Gereken izin | Sahibin «onayla» sözü; MOD-0024 için XMC-001 izni | Sahibin «onayla» sözü ve riski kabul ettiğini yazan sözü | MOD-0024 için XMC-001 izni |
| DL-4 neyi bekler | MOD-0024 değişikliği ve DL-12 ana dalda | Kabul kaydı ana dalda | MOD-0024 değişikliği ana dalda |

Hepsinden sonra yeni revizyon için kısa bağımsız inceleme ve yeni onay satırı gerekir.

## Devir kapalıyken iş kime gider

Kaynak: paketin Runtime Constraints 12 (onaylayan sırası) ve "adaylar gönderimde sabitlenir" kuralı.

| Durum | Bekleyen talep | Yeni talep |
|---|---|---|
| Birden çok onaylayan var, biri izinde | Öbürü karar verir | Aynı |
| Tek yönetici birkaç gün yok | Onu bekler. İptal edip yeniden istemek de aynı kişiyi bulur, çünkü pozisyonu dolu | Yine ona gider |
| Tek yönetici uzun süre yok | Pozisyonuna ikinci kişi, asıl olmayan (vekil) atamayla eklenir (MOD-0288; bir pozisyonda aynı anda tek asıl atama olur). Sonra çalışan iptal edip yeniden ister | Pozisyondaki iki kişiye gider |
| Yönetici ayrıldı, ataması kapatıldı | Kendiliğinden taşınmaz. Çalışan iptal edip yeniden ister (30 güne kadar geriye dönük) ya da İK iptal eder | Üstteki dolu pozisyona, yoksa şirketin pozisyonuna, yoksa grup yedeğine gider |
| Yönetici ayrıldı, ataması açık unutuldu | Eski kişiyi bekler | Yine eski kişiye gider; önce atama kapatılmalı |

**Kalan boşluklar:**

1. Tek yönetici kısa süre yokken işi başkasına geçirmenin yolu yok. İK iptal edebilir ama onaylayamaz. Vekâlet, paketin "10 Ocak'tan hemen sonra" listesindeki 5. iş.
2. Ayrılan yöneticinin bekleyen talepleri kendiliğinden taşınmaz. Devir açık olsaydı da hesabı kapanmış kişi devredemezdi.
3. D yalnız Görev Merkezi kartını kapatır. MOD-0023'ün kendi devir uç noktası ve onay sayfası, devir yetkisi olan kişi için açık kalır; kapatmak MOD-0023 değişikliği ister.

## A yolu: karttan ret kapalı

### Etkilenenler

- **Kabul maddeleri:** AC-120 (metni aynı; ölçtüğü şey A bloğundaki "Shown in DL-4"). AC-93 aynı kalır ve reddin tek yolu olur. AC-85, AC-86 ve AC-112 değişmez.
- **Dilim:** DL-4 artık DL-12'yi de bekler. DL-1, DL-2, DL-3, DL-19 ve DL-5…DL-15 bu değişikliği beklemez.
- **MOD-0024 dosyaları** (kök `services/Diten.Platform/`): `src/Diten.Platform.Application/Features/WorkAggregation/Services/IApprovalSourceResolver.cs`,
  `…/Services/WorkItemProjectionService.cs`, `…/Providers/WorkflowApprovalWorkItemActionDispatcher.cs`,
  `tests/Diten.Platform.Application.Tests/WorkAggregation/WorkItemProjectionServiceTests.cs`, `…/WorkItemActionDispatchTests.cs`.
- **Önce karşı belgeler:** `MOD-0024-WC1-work-item-provider-projection.md` (kart) ve `DCP-004-provider-action-dispatch.md` (gönderme kapısı).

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

**2. satır 35** (F-108: yeni karar numaraları)

Eski:

````text
> (`docs/roadmap/plans/four-modules-2027-01-10-work-ledger.md`, "İzin kararları"; cited below as **K-İ1…K-İ28**). They are a
````

Yeni:

````text
> (`docs/roadmap/plans/four-modules-2027-01-10-work-ledger.md`, "İzin kararları"; cited below as **K-İ1…K-İ28**; later ones of the same list with their number and own date). They are a
````

**3. satır 303** (izin MOD-0024 için de istenir)

Eski:

````text
  No calendar or Working Hours file changes. If the chosen route of §Task Center card changes MOD-0024, that consent is asked with the choice.
````

Yeni:

````text
  No calendar or Working Hours file changes. The change in MOD-0024 (§Task Center card, five files) is part of this consent.
````

**4. satır 331** (F-108: izin satırı kapsamı tek yerden alır)

Eski:

````text
| P-1 | XMC-001 consent for the new slices, the new path and the one changed line of §Repo Scope; the 2026-10-30 consent names the old slices only | owner | asked with the approval word, not separately | every slice that writes in `Diten.Platform` |
````

Yeni:

````text
| P-1 | XMC-001 consent for everything §Repo Scope names under "What the approval word asks for"; the 2026-10-30 consent names the old slices only | owner | asked with the approval word, not separately | every slice that writes in `Diten.Platform` |
````

**5. satır 335** (yalnız son iki hücre)

Eski:

````text
| P-5 | The Task Center card of a leave approval. Measured: every open approval offers reject and "request info" with required free text, and an optional note on approve and delegate (`WorkItemProjectionService.BuildActionableActions`). The text can hold health information and stays in MOD-0023. Leave cannot close this from its own files: the resolver has no answer about actions, and the dispatcher knows only the task id | MOD-0024; **not** the same change as MOD-0251's Ö-8, which covers only `restrictedContent` types and brings no reason list; leave does not use that kind of definition | §Task Center card | **DL-4**, because DL-4 opens real use. What exactly it waits for is in §Task Center card |
````

Yeni:

````text
| P-5 | The Task Center card of a leave approval. Measured: every open approval offers reject and "request info" with required free text, and an optional note on approve and delegate (`WorkItemProjectionService.BuildActionableActions`). The text can hold health information and stays in MOD-0023. Leave cannot close this from its own files: the resolver has no answer about actions, and the dispatcher knows only the task id | MOD-0024; **not** the same change as MOD-0251's Ö-8, which covers only `restrictedContent` types and brings no reason list; leave does not use that kind of definition | 1–2 h | **DL-4**, because DL-4 opens real use |
````

**6. satır 364–367** (karar yazılır)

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
switched on, before everything under "DL-4 waits for" below is there.**
````

**7. satır 369** (başlık)

Eski:

````text
**Route A (recommended): the card is closed.**
````

Yeni:

````text
**The card is closed for free text (K-İ29).**
````

**8. satır 371–373** (F-109; "Devret" burada anılmaz, bkz. D)

Eski:

````text
- *Card:* "Approve", "Delegate" and the link to the detail page. No reject, no "request info", no note on approve or delegate. Reject is done on the detail page.
- *Server:* for object type `leave-request`, read from the task's own instance, the dispatcher refuses `reject` and `requestInfo`, and also refuses `approve` and
  `delegate` when `Comment`, `Reason` or `Note` holds text. It refuses, it does not drop the text silently. Nothing reaches MOD-0023.
````

Yeni:

````text
- *Card:* "Approve" and the link to the detail page stay. No reject, no "request info", and no note on anything the card still offers. Reject is done on the detail page.
- *Server:* for object type `leave-request`, read from the task's own instance, the dispatcher refuses `reject` and `requestInfo`. It refuses every other action when
  `Comment`, `Reason`, `Note` or `EvidenceRef` holds text, or when `ReasonCode` is neither empty nor `LEAVE_APPROVED`. It does not drop the text silently; a refused call sends
  nothing to MOD-0023. The idempotency key stays a technical value and is not checked.
````

**9. satır 374** (F-108: DCP-004)

Eski:

````text
- *Who:* MOD-0024, recorded in its pack `MOD-0024-WC1-work-item-provider-projection.md` first; consent XMC-001; 1–2 h. Files:
````

Yeni:

````text
- *Who:* MOD-0024, recorded first in its pack `MOD-0024-WC1-work-item-provider-projection.md` (card, resolver) and in
  `execution/portfolio/delivery-capability-packs/DCP-004-provider-action-dispatch.md` (the dispatcher); consent XMC-001; 1–2 h. Files:
````

**10. satır 380–382** (F-109)

Eski:

````text
- *Shown in DL-4 (AC-120):* the leave card has no reject, no "request info" and no note, also when leave's resolver fails; a direct call of the two actions, and an
  approve or delegate with text, is refused and MOD-0023's log has no new row; a timesheet card keeps its four actions and its note; sabotage evidence:
  without the object-type rule the buttons are back.
````

Yeni:

````text
- *Shown in DL-4 (AC-120):* the leave card has no reject, no "request info" and no note, also when leave's resolver fails; a direct call of the two actions, and any
  other action with text in one of the four fields or with an unknown reason code, is refused and MOD-0023's log has no new row; a timesheet card keeps its four actions and its
  note; sabotage evidence: without the object-type rule the buttons are back.
````

**11. satır 384–392** (B bloğu silinir)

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

**12. satır 393** (başlık)

Eski:

````text
**After either route: the closed list in the card (K-İ23).** MOD-0024, 2.5–4 h, no slice of this pack waits: `WorkAggregationModels.cs`, the projection and the
````

Yeni:

````text
**Later: the closed list in the card (K-İ23).** MOD-0024, 2.5–4 h, no slice of this pack waits: `WorkAggregationModels.cs`, the projection and the
````

**13. satır 396** (yoldan bağımsız cümle)

Eski:

````text
MOD-0023's own endpoints and its task page still take a comment, whatever is chosen. Leave never sends, copies or shows one.
````

Yeni:

````text
MOD-0023's own endpoints and its task page still take a comment. Leave never sends, copies or shows one.
````

**14. satır 1087** (bekleme hücresi)

Eski:

````text
| DL-4 | P-2 (first two reads), P-3, P-4; DL-5; **P-5**: what the chosen route of §Task Center card names | 1.5–2.5 | about 12 files; first outgoing service token of Platform | AC-15, AC-101, AC-102, AC-120 |
````

Yeni:

````text
| DL-4 | P-2 (first two reads), P-3, P-4; DL-5, **DL-12**; **P-5** on main | 1.5–2.5 | about 12 files; first outgoing service token of Platform | AC-15, AC-101, AC-102, AC-120 |
````

**15. satır 1112** (F-108: kontrol listesi)

Eski:

````text
- [x] The owner's decisions for all slices are in (K-İ1…K-İ28); a row of §Open Questions that stops a slice names it
````

Yeni:

````text
- [x] The owner's decisions for all slices are in (K-İ1…K-İ28 and the later ones of the same ledger list); a row of §Open Questions that stops a slice names it
````

**16. satır 1117** (üstüne bir madde)

Eski:

````text
- **Revision 15 (2026-12-25), third review (suitable, two low findings).** Checked in code first; both hold. F-105 → §Runtime Constraints 3 and 8, AC-106. The same
````

Yeni:

````text
- **Revision 16 ({tarih}).** The owner chose route A for O-12 (K-İ29): the leave card is closed for reject, "request info" and notes. Route B is deleted.
  F-108 → the ranges of decision numbers, P-1, DCP-004. F-109 → `ReasonCode` and `EvidenceRef` in §Task Center card.
- **Revision 15 (2026-12-25), third review (suitable, two low findings).** Checked in code first; both hold. F-105 → §Runtime Constraints 3 and 8, AC-106. The same
````

**17. satır 1181** (kapanan soru)

Eski:

````text
A row stops the slice named in its last column. Answered on 2026-12-24 and worked in: K-İ22…K-İ28 (revision 11's O-1…O-8 and O-10).
````

Yeni:

````text
A row stops the slice named in its last column. Answered on 2026-12-24 and worked in: K-İ22…K-İ28 (revision 11's O-1…O-8 and O-10). Answered on {tarih}: O-12 → K-İ29, route A.
````

**18. satır 1187** (satır silinir)

Eski:

````text
| O-12 | **Waiting for the owner.** The Task Center card until the closed list is there. K-İ23 rested on "the same change as Ö-8"; the code does not bear that out. Route A: close reject, "request info" and the notes on the leave card. Route B: accept the risk in writing. Both are complete in §Task Center card | route A | **DL-4** |
````

Yeni: silinir.

## B yolu: risk yazılı kabul edilir

### Etkilenenler

- **Kabul maddeleri:** AC-120 (metni aynı; ölçtüğü şey B bloğundaki "Shown in DL-4"). AC-86 karttan gelen reddi zaten `UNSPECIFIED` olarak ölçüyor.
- **Dilim:** DL-4 yalnız kabul kaydını bekler; D de işlenirse MOD-0024 değişikliğini de bekler.
- **Dosya:** yeni kayıt `docs/records/decisions/{yıl-ay}/hcm-leave-task-center-card-risk-01.md`. Bu yolun kendisi kod değiştirmez.

### Kabul kaydının taslağı

Sahip sözünü söylemeden bu dosya oluşturulmaz.

````text
# İzin: Görev Merkezi kartındaki serbest metin riski

Karar tarihi: {tarih} · Karar veren: sahip · Yazan: CT · Paket: MOD-0280-FU02, revizyon 16 (O-12, K-İ29)

Sahibin sözü (aynen): "{söz}"

Risk: Yönetici, izin kartında karar verirken serbest metin yazabilir. Doğrudan çağrıda neden kodu ve kanıt alanı da metin taşıyabilir. Metin sağlık bilgisi
içerebilir. MOD-0023'te kalır ve onay günlüğünü okuyabilen herkes görebilir. İzin modülü bu metni okumaz, kopyalamaz, göstermez. Karttan reddedilen çalışan
nedeni görmez.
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

**2. satır 35** (F-108: yeni karar numaraları)

Eski:

````text
> (`docs/roadmap/plans/four-modules-2027-01-10-work-ledger.md`, "İzin kararları"; cited below as **K-İ1…K-İ28**). They are a
````

Yeni:

````text
> (`docs/roadmap/plans/four-modules-2027-01-10-work-ledger.md`, "İzin kararları"; cited below as **K-İ1…K-İ28**; later ones of the same list with their number and own date). They are a
````

**3. satır 303** (bu yol MOD-0024 izni istemez)

Eski:

````text
  No calendar or Working Hours file changes. If the chosen route of §Task Center card changes MOD-0024, that consent is asked with the choice.
````

Yeni:

````text
  No calendar or Working Hours file changes.
````

**4. satır 331** (F-108: izin satırı kapsamı tek yerden alır)

Eski:

````text
| P-1 | XMC-001 consent for the new slices, the new path and the one changed line of §Repo Scope; the 2026-10-30 consent names the old slices only | owner | asked with the approval word, not separately | every slice that writes in `Diten.Platform` |
````

Yeni:

````text
| P-1 | XMC-001 consent for everything §Repo Scope names under "What the approval word asks for"; the 2026-10-30 consent names the old slices only | owner | asked with the approval word, not separately | every slice that writes in `Diten.Platform` |
````

**5. satır 335** (yalnız son hücre)

Eski:

````text
| P-5 | The Task Center card of a leave approval. Measured: every open approval offers reject and "request info" with required free text, and an optional note on approve and delegate (`WorkItemProjectionService.BuildActionableActions`). The text can hold health information and stays in MOD-0023. Leave cannot close this from its own files: the resolver has no answer about actions, and the dispatcher knows only the task id | MOD-0024; **not** the same change as MOD-0251's Ö-8, which covers only `restrictedContent` types and brings no reason list; leave does not use that kind of definition | §Task Center card | **DL-4**, because DL-4 opens real use. What exactly it waits for is in §Task Center card |
````

Yeni:

````text
| P-5 | The Task Center card of a leave approval. Measured: every open approval offers reject and "request info" with required free text, and an optional note on approve and delegate (`WorkItemProjectionService.BuildActionableActions`). The text can hold health information and stays in MOD-0023. Leave cannot close this from its own files: the resolver has no answer about actions, and the dispatcher knows only the task id | MOD-0024; **not** the same change as MOD-0251's Ö-8, which covers only `restrictedContent` types and brings no reason list; leave does not use that kind of definition | §Task Center card | **DL-4**: what §Task Center card names under "DL-4 waits for" |
````

**6. satır 364–367** (karar yazılır)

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
switched on, before everything under "DL-4 waits for" below is there.**
````

**7. satır 369–383** (A bloğu silinir)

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

**8. satır 384** (başlık)

Eski:

````text
**Route B: the risk is accepted.**
````

Yeni:

````text
**The risk of free text is accepted (K-İ29).**
````

**9. satır 386–387** (F-109)

Eski:

````text
- *Card and server:* stay as they are; nothing changes in MOD-0024. A manager may type health information into the card; it stays in MOD-0023, where whoever may
  read the approval's log can read it. A reject from the card stores `UNSPECIFIED`, so the employee sees no reason.
````

Yeni:

````text
- *Card and server:* reject, "request info" and the notes stay as MOD-0024 offers them; this decision changes no code. A manager may type health information into the card;
  a direct call can also carry it in the reason code or the evidence field. It stays in MOD-0023, where whoever may read the approval's log can read it. A reject from
  the card stores `UNSPECIFIED`, so the employee sees no reason.
````

**10. satır 388–389** (kayıt adı)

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

**11. satır 393** (başlık)

Eski:

````text
**After either route: the closed list in the card (K-İ23).** MOD-0024, 2.5–4 h, no slice of this pack waits: `WorkAggregationModels.cs`, the projection and the
````

Yeni:

````text
**Later: the closed list in the card (K-İ23).** MOD-0024, 2.5–4 h, no slice of this pack waits: `WorkAggregationModels.cs`, the projection and the
````

**12. satır 396** (yoldan bağımsız cümle)

Eski:

````text
MOD-0023's own endpoints and its task page still take a comment, whatever is chosen. Leave never sends, copies or shows one.
````

Yeni:

````text
MOD-0023's own endpoints and its task page still take a comment. Leave never sends, copies or shows one.
````

**13. satır 1087** (bekleme hücresi)

Eski:

````text
| DL-4 | P-2 (first two reads), P-3, P-4; DL-5; **P-5**: what the chosen route of §Task Center card names | 1.5–2.5 | about 12 files; first outgoing service token of Platform | AC-15, AC-101, AC-102, AC-120 |
````

Yeni:

````text
| DL-4 | P-2 (first two reads), P-3, P-4; DL-5; **P-5**: what §Task Center card names under "DL-4 waits for" | 1.5–2.5 | about 12 files; first outgoing service token of Platform | AC-15, AC-101, AC-102, AC-120 |
````

**14. satır 1092–1093** (bu yolda MOD-0024 işi yok)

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

**15. satır 1112** (F-108: kontrol listesi)

Eski:

````text
- [x] The owner's decisions for all slices are in (K-İ1…K-İ28); a row of §Open Questions that stops a slice names it
````

Yeni:

````text
- [x] The owner's decisions for all slices are in (K-İ1…K-İ28 and the later ones of the same ledger list); a row of §Open Questions that stops a slice names it
````

**16. satır 1117** (üstüne bir madde)

Eski:

````text
- **Revision 15 (2026-12-25), third review (suitable, two low findings).** Checked in code first; both hold. F-105 → §Runtime Constraints 3 and 8, AC-106. The same
````

Yeni:

````text
- **Revision 16 ({tarih}).** The owner chose route B for O-12 (K-İ29): the free text of the card stays and the risk is accepted in writing. Route A is deleted.
  F-108 → the ranges of decision numbers, P-1. F-109 → the reason code and the evidence field are named in the risk.
- **Revision 15 (2026-12-25), third review (suitable, two low findings).** Checked in code first; both hold. F-105 → §Runtime Constraints 3 and 8, AC-106. The same
````

**17. satır 1181** (kapanan soru)

Eski:

````text
A row stops the slice named in its last column. Answered on 2026-12-24 and worked in: K-İ22…K-İ28 (revision 11's O-1…O-8 and O-10).
````

Yeni:

````text
A row stops the slice named in its last column. Answered on 2026-12-24 and worked in: K-İ22…K-İ28 (revision 11's O-1…O-8 and O-10). Answered on {tarih}: O-12 → K-İ29, route B.
````

**18. satır 1187** (satır silinir)

Eski:

````text
| O-12 | **Waiting for the owner.** The Task Center card until the closed list is there. K-İ23 rested on "the same change as Ö-8"; the code does not bear that out. Route A: close reject, "request info" and the notes on the leave card. Route B: accept the risk in writing. Both are complete in §Task Center card | route A | **DL-4** |
````

Yeni: silinir.

## D parçası: "Devret" kapalı (A ya da B'den sonra)

### Etkilenenler

- **Kabul maddeleri:** AC-120 (metni aynı; D bloğundaki "Shown in DL-4" de ölçülür). AC-78…AC-84'ün onaylayan sırası değişmez.
- **Dilim:** DL-4 bu değişikliği de bekler. DL-5 başlayabilir, çünkü devralan için kural gerekmez.
- **Dosya ve izin:** A'daki beş MOD-0024 dosyası ve XMC-001 izni.

### Paket eklemeleri

**1. satır 304 (rev 15) önüne** (izin)

Şununla başlayan satırın önüne:

````text
- **Shared registration files, lines added only**
````

Eklenecek:

````text
  Closing "Delegate" on the leave card (§Task Center card, K-İ30) changes MOD-0024 and is part of this consent.
````

**2. satır 393 (rev 15) önüne; o satırın A ya da B'den sonraki hâli** (yeni blok; A ya da B işlendikten sonraki başlığın önüne)

Şununla başlayan satırın önüne:

````text
**Later: the closed list in the card (K-İ23).**
````

Eklenecek:

````text
**"Delegate" is closed on the leave card (K-İ30, {tarih}).**

- *Why:* MOD-0023 checks only that the new person is a user, and is neither the one who delegates nor the employee (`WorkflowTaskTransitionSupport.DelegateAsync`). So the
  approval could go to somebody outside the order of §Runtime Constraints 12, who would see the dates and the remaining days and could approve.
- *Card and server:* the leave card has no "Delegate"; for object type `leave-request` the dispatcher refuses `delegate` and sends nothing to MOD-0023.
- *Who:* MOD-0024, recorded first in `MOD-0024-WC1-work-item-provider-projection.md` and `DCP-004-provider-action-dispatch.md`; consent XMC-001. Files:
  `IApprovalSourceResolver.cs`, `WorkItemProjectionService.cs`, `WorkflowApprovalWorkItemActionDispatcher.cs` and their two test files. Alone 1–2 h; one change when these files
  change for K-İ29 as well.
- *DL-4 waits for:* this change on main.
- *Shown in DL-4 (AC-120):* no "Delegate" on the leave card, also when leave's resolver fails; a direct call is refused and the approvers stay the same; a timesheet card keeps
  "Delegate"; sabotage evidence: without the object-type rule the button is back.
- *Known limit:* MOD-0023's own endpoint (`POST …/workflow/tasks/{id}/delegate`) and its task page still delegate for a user with `platform.workflow.tasks.delegate`. Closing
  that is a change of MOD-0023 and is not asked here.

````

**3. satır 501 (rev 15) önüne** (kural ve boşluk)

Şununla başlayan satırın önüne:

````text
    - FU01 has one pool for the whole tenant
````

Eklenecek:

````text
    - **Nobody hands an approval over from the leave card (K-İ30).** Several approvers: any of the others decides. One approver who is away for some days: the request waits;
      asking again finds the same person, because the seat is still filled. One approver who has left: as soon as the seat assignment has ended in MOD-0288, a **new** request
      goes to the next step of this order; a pending one does not move, so the employee cancels and asks again (back-dated up to 30 days), or HR cancels. HR never approves.
      Until the hand-over of §Follow-up Items 5 exists, the only help for a longer absence is a second holder of that position in
      MOD-0288 with a non-primary assignment (a position has one primary at a time), and then asking again.
````

**4. satır 1094 (rev 15) önüne** (toplam değişmez)

Şununla başlayan satırın önüne:

````text
- **Basis.** Not measured for leave.
````

Eklenecek:

````text
- Closing "Delegate" (K-İ30) is MOD-0024's work and not in the total either.
````

**5. satır 1117 (rev 15) önüne** (sürüm notu)

Şununla başlayan satırın önüne:

````text
- **Revision 15 (2026-12-25), third
````

Eklenecek:

````text
- **Revision 16, also:** the owner closed "Delegate" on the leave card (K-İ30). F-107 → §Task Center card, §Runtime Constraints 12.
````

**6. satır 1189 (rev 15) önüne** (kapanan soru)

Şununla başlayan satırın önüne:

````text
### For Legal and HR
````

Eklenecek:

````text
Also answered on {tarih}: "Delegate" on the leave card is closed (K-İ30).

````

## O parçası: onay satırı CT dalında yeter (her seçenekte)

**Neden.** Paket onay satırını ana dalda istiyor. Geçerli kural S-115 (`execution/approvals/POLICY-BRANCH-START.md`, ana dalda) satırı CT dalında yeterli sayar;
`scripts/prompt_gate.py` de dalı okur (`deferred=True`). Paket yetki sırasında üstte olduğu için cümle kalırsa İzin kodu gereksiz yere birleştirme bekler.
Kaynak: `docs/records/reviews/four-modules/2026-12-25-schedule-review.md` §6.1.

- **Değişmeyen:** bağımsız inceleme, sahibin "onayla" sözü, P-1 izni ve ana dala girişte ikinci kişi.
- **Etkilenen kabul maddesi, dilim, saat:** yok. A, B ve D bu satırlara dokunmaz; O metinle aranır, sırası önemsizdir.

**1. satır 1064–1065** (onay satırının yeri)

Eski:

````text
The rows are in working order; the numbers are names. DL-4 keeps its number because MOD-0251 refers to it. Every slice needs this version's approval row on
origin/main and, in `Diten.Platform`, P-1.
````

Yeni:

````text
The rows are in working order; the numbers are names. DL-4 keeps its number because MOD-0251 refers to it. Every slice needs this version's valid approval
row in the Control Tower's branch, with the owner's word "onayla" in its note (S-115, `execution/approvals/POLICY-BRANCH-START.md`), and, in `Diten.Platform`, P-1.
The row does not have to be on main before code starts; it reaches main with the module's pull request, where the second person is measured.
````

## İşledikten sonra

1. `scripts/pack_approval.py` içindeki `slices()` ve kabul maddesi eşleşmesi yeniden ölçülür.
2. Yeni sha256 için kısa bağımsız inceleme istenir. Revizyon 15'in incelemesi bu metni kapsamaz.
3. Kararlar iş defterine yazılır; ardından sahipten «onayla» istenir. Onay sözü R-5 ve R-10 sapmalarını da adıyla anmalıdır.
