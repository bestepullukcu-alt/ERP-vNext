# WP-MOD-0168-FU01-FIX-a — Ön sipariş: sahipsiz onay turu ve geri çekme tekrarı

> **Durum: ONAYLI — 2026-12-25.** Kullanıcı kod istemini onayladı («evet»). İzin yalnız bu paketin kodu ve yerel commit içindir; push ve PR ayrı onay ister.
> Kaynak: PR #577 birleştirme notları 1 ve 2 (GMG-ERP, 2026-12-25). Üst paket: `MOD-0168-FU01` (ana dalda, kod `b0b6c0e02`).
> Ölçüm: `origin/main` `b0b6c0e02`. Test koşulmadı; bulgular kod okumasıdır.
> Yol kısaltması: `PO` = `services/Diten.CrmService/src/Diten.CrmService.Application/Features/Commercial/PreOrders`.

## Neden

1. **Sahipsiz onay görevi.** `RequestAsync` önce onay motorunda turu başlatır, sonra siparişi yazar. Siparişi o arada başkası
   değiştirdiyse yazım kaybeder; yalnız bağlantı silinir, tur açık kalır (`PO/PreOrderApprovalService.cs`, `lost_race` dalı).
   Yöneticinin Görev Merkezi'nde hiçbir siparişe bağlı olmayan bir görev durur.
2. **Aynı anahtar eski turu geri verir.** Tur anahtarı `commercial.pre-order:{id}:{submissionNo}`. Kaybeden gönderimde `SubmissionNo` artışı
   kaydedilmez, bu yüzden sonraki gönderim aynı anahtarı kullanır. Platform aynı anahtarda var olan turu, bitmiş olsa bile, aynen döner
   (`StartWorkflowInstanceHandler.cs:79-85`, `ExistingStartResponseAsync`); onaylayanlar bu arada değiştiyse 409 verir
   (`Fingerprint` adayları içerir). Sonuç: (a) turu yalnızca iptal eden bir düzeltme, sonraki gönderimi ölü tura bağlar;
   (b) bugün bile onaylayanı değişen sipariş o gönderim numarasıyla gönderilemez.
3. **Geri çekmenin merkezi kaydı eksik kalabilir.** Platform iptali kabul eder, CRM yazımı hata verir; sonuç olayı siparişi `draft`
   yapar. Temsilcinin tekrarı işleyicinin ilk durum denetiminde 409 alır (`PO/Handlers/CommandHandlers/PreOrderCommandHandlers.cs`,
   `Handle(WithdrawPreOrderCommand)`), başarılı komut olmadığı için `WithdrawPreOrderCommand` merkezi kaydı yazılmaz.
   Üst paket §21 "her zaman bırakır" diyor.

## Ne

1. **Tur anahtarı:** `{ObjectType}:{order.Id:D}:{order.SubmissionNo}:v{expectedVersion}`. Aynı sürümden iki gönderim aynı turu
   paylaşır (bugünkü gibi); sürüm ilerlediyse yeni tur açılır.
2. **Kaybeden yazım:** sipariş taze okunur.
   - Taze siparişin `Approval.WorkflowInstanceId`'si bu turla aynıysa (aynı sürümden eş gönderim kazandı) tura DOKUNULMAZ.
   - Sipariş okunamadıysa ya da okuma hata verdiyse DOKUNULMAZ, uyarı yazılır.
   - Değilse turun açık görevi `GetTasksAsync` ile bulunur ve `CancelTaskAsync` ile iptal edilir; neden kodu yeni sabit
     `{ReasonPrefix}_SUBMISSION_LOST`, anahtar `{ObjectType}:{order.Id:D}:{instanceId:D}:lost`.
   - İptal en iyi çabadır: ne dönerse dönsün (403, 404, 409, 503, istisna) yanıt bugünkü 409 `Stale` kalır; başarısızlık
     `pre_order.submit.orphan_round` uyarısıyla (sipariş ve tur kimliği, sonuç) günlüğe yazılır. Bağlantı silme aynen kalır.
   - Neden kodu geri çekme nedeni (`WithdrawnReason`) OLAMAZ: sonuç geri çekme sanılmamalı.
3. **Geri çekme tekrarı:** `withdrawn` olayının yüküne `source` eklenir: `command` (uç yazdı) / `outcome` (sonuç olayı ya da okuma
   uzlaştırması yazdı). İşleyicide sahiplik denetiminden SONRA, durum denetiminden ÖNCE: sipariş `draft`, güncel `SubmissionNo`'nun
   geri çekme olayı var ve `source = outcome` ise 200 + güncel sipariş döner. Komut başarılı bittiği için merkezi kayıt yazılır.
   Platform'a gidilmez, sipariş yazılmaz, e-posta çıkmaz. `source = command` ya da alan yoksa bugünkü 409 sürer (kaydı zaten var).
4. Üst paketin metni değişmez (onayı SHA'ya bağlı). Doğru cümle bu pakettedir: *CRM merkezi kaydı başarılı `withdraw` çağrısında
   yazılır; temsilci tekrar etmezse iz, onay motorunun kendi geçişinde (iptal eden kişi ve neden) kalır.*

## Kapsam dışı

- Onay motoru (MOD-0023) kodu; iptal ucuna "yalnız başlatan" kuralı (MOD-0023-FU07) ve temsilciye `platform.workflow.tasks.cancel` izni.
  İzin verilene kadar kaybeden turun iptali 403 alır, görev bugünkü gibi açık kalır ve uyarı yazılır (gerileme değil).
- Canlıda birikmiş sahipsiz görevlerin temizliği (canlı ön sipariş henüz yok).
- Ön sipariş dizin kurulumunun hata yutması (not 3): canlı kontrol listesinde.
- İddia (claims) onayındaki benzer akış: ölçülmedi, ayrı kontrol.

## Dosyalar

- `PO/PreOrderApprovalService.cs`, `PO/Handlers/CommandHandlers/PreOrderCommandHandlers.cs` (yalnız `WithdrawPreOrderCommand` işleyicisi).
- Test: `services/Diten.CrmService/tests/Diten.CrmService.Application.Tests/Commercial/PreOrders/PreOrderFu01FixATests.cs` (yeni); gerekiyorsa
  `PreOrderTestWorld.cs` sahte istemcisine anahtar başına tur ve iptal kaydı.
- Uç, DTO alanı, izin, gateway, Web ve göç YOK. `withdrawn` yükündeki `source` eklemelidir; geçmiş ekranında çizilmez.

## Kabul ölçütleri

| AC | Ölçüt | Sabotaj (kırmızı olmalı) |
|---|---|---|
| AC-1 | Yazım, siparişi düzenleyen başka bir istek yüzünden kaybeder: yanıt 409, bağlantı yok, turun görevi bir kez iptal edilir, sipariş tura bağlı değil. | İptal çağrısı silinir. |
| AC-2 | Aynı sürümden iki eş gönderim: biri 200, öteki 409; kazanan siparişin turu AÇIK kalır, iptal çağrısı 0. | "Aynı tur mu" denetimi silinir. |
| AC-3 | AC-1'den sonra yeniden gönderim: yeni tur açılır (farklı kimlik), görevi açık, sipariş ona bağlı. Onaylayan değişmiş olsa da 200. | Anahtardan `v{sürüm}` çıkarılır. |
| AC-4 | İptal 403 / 404 / reddedildi / ulaşılamadı / istisna: yanıt yine 409 ve uyarı günlükte; taze okuma `null` ise iptal çağrısı 0. | İptal sonucu yanıta yansıtılır; `null` denetimi silinir (iki ayrı koşu). |
| AC-5 | Kaybeden turun `cancelled` sonuç olayı gelir: güncel sipariş değişmez, `withdrawn` olayı ve e-posta yok. | Neden kodu `WithdrawnReason` yapılır ve tur kimliği eşlemesi kaldırılır. |
| AC-6 | Platform iptali tamam, CRM yazımı hata verir, sonuç olayı siparişi `draft` yapar; temsilcinin tekrarı 200 döner, `WithdrawPreOrderCommand` merkezi kaydı tam 1, `withdrawn` olayı tam 1, Platform çağrısı artmaz. İmzalı ve imzasız ayrı. | Yeni dal silinir. |
| AC-7 | Uçtan geri çekilmiş siparişte tekrar: bugünkü 409 ve merkezi kayıt 1. `source` alanı olmayan eski olay da 409. | `source` koşulu kaldırılır. |
| AC-8 | Tekrar yolu yalnız sahibine: başka temsilci ve yönetici bugünkü 403'ü, başka kiracı 404'ü alır. Önceki gönderimin geri çekmesi sayılmaz. | Yeni dal sahiplik denetiminden önceye alınır; `SubmissionNo` karşılaştırması silinir (iki ayrı koşu). |
| AC-9 | Geç bulunan onaylayan (`ReconcileAsync`): iki eş okuma tek tur bırakır, kazananın turu iptal edilmez. | AC-2 ile aynı satır. |

Bilinen sınır: `source = outcome` olan siparişte ikinci tekrar da 200 döner ve ikinci kayıt yazar (aynı kişi, aynı sipariş; zararsız).

## Test planı

Taban: CRM Application takımı, değişiklikten önce ve sonra (kalanlar adıyla). `tests/architecture` denetim defteri sayısı değişmez.
Her sabotaj ÜRETİM kodunda tek tek uygulanır, kırmızısı kaydedilir, geri alınır.
E4: yerel filo, CT: gönder → geri çek → tekrar gönder; Görev Merkezi'nde tek açık görev.

## Dağıtım

Yalnız CRM. Göç yok. Bekleyen siparişler etkilenmez (anahtar yalnız tur başlatırken kullanılır). Geri alma: eski sürüme dönüş yeterli.

## İstem

```text
@[.antigravity/agents/backend-architect.md]
Görev: execution/domains/commercial-suite/work-packs/WP-MOD-0168-FU01-FIX-a-approval-round-races.md paketini uygula. Rapor dili Türkçe.
Dal: wp/mod0168-fu01-fix-a, taban güncel origin/main + docs/crm/mod0168-fu01-fix-a-01; worktree C:\tmp\mod0168-fix-a-code.
Önce: paketi, üst paketin §4.4 ve §21'ini, PreOrderApprovalService.cs'i ve Platform StartWorkflowInstanceHandler'ın aynı anahtar davranışını oku;
paketteki ölçüm kodla tutmuyorsa DUR ve yaz.
Sıra: taban testleri → testleri yaz, kırmızıyı gör → kod → yeşil → sabotajlar tek tek → son koşu.
Sınır: yalnız "Dosyalar" bölümü. MOD-0023, Web, gateway, izin, kayıt defteri, .antigravity değişmez.
Ortam: x64 dotnet ("C:\Program Files\dotnet\dotnet.exe"); derlemeler sırayla; localhost:27017 ve çalışan filoya dokunma;
yalnız kendi başlattığın süreci durdur.
Commit: yerel, açık dosya yoluyla; push ve PR yok.
Rapor: değişen dosyalar; taban → son sayılar ve kalan testlerin adları; AC ↔ test ↔ sabotaj tablosu; sapmalar; ölçülmeyenler; açık kalanlar.
```
