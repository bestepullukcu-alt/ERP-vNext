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

## Ek 1 — kod incelemesi tur 1'in kapanışı (2026-12-26)

Hedef `b4fb9bc76`, sonuç KOŞULLU, engel yok. Aşağıdaki maddeler yukarıdaki metinle çelişirse bu bölüm geçerlidir.

| Bulgu | Kapanış |
|---|---|
| F-1 Yüksek: kaybeden tur iptal edilemezse ya da iptal kodu hiç çalışmazsa (kayıt istisnası, kaybolan başlatma yanıtı) yeniden gönderim ikinci açık görev bırakır | K-1, AC-10…AC-12 |
| F-2 Orta: istek iptal edilirse telafi yarım ve sessiz kalır | K-2, AC-13 |
| F-3 Düşük: geri çekme tekrarının ikinci merkezi kaydı | Bilinen sınır genişledi (aşağıda); kod değişmez |
| F-4 Düşük: taze okuma eski veri dönerse kazananın turu iptal edilir | K-3, AC-14 |
| F-5 Düşük: karar kaydındaki 7 satır "Dosyalar"da yok | PR açıklamasında yazılır |

- **K-1 — başarılı gönderim eski turları kapatır.** Sipariş yazımı başarılı olduktan sonra `GetInstancesByObjectsAsync` ile siparişin
  turları okunur. Bu turdan **önce** başlamış ve hâlâ açık görevi olan her turun görevi, kaybeden turla aynı neden kodu ve aynı anahtar
  kalıbıyla iptal edilir. "Önce", Platform'un sırasıdır (en yeni başta): listede bu turdan sonra gelenler. Bu tur listede yoksa hiçbir
  tura dokunulmaz, uyarı yazılır. Bu turdan yeni olan tura asla dokunulmaz. İptal en iyi çabadır: gönderimin yanıtı değişmez, e-posta
  yine çıkar, kapanmayan her tur `pre_order.submit.orphan_round` uyarısı yazar. Yazım **öncesinde** temizlik yapılmaz: henüz
  yazmamış bir eş gönderimin turu kapatılabilirdi.
- **K-2 — telafi istekten bağımsızdır.** Yazım kaybedince ya da istisna atınca bağlantı silme ve tur iptali, isteğin belirteciyle değil
  toplam 5 saniye sınırlı kendi belirteciyle koşar; K-1 temizliği de öyledir. Yazım istisna atarsa da aynı telafi yapılır, sonra özgün
  istisna aynen yükselir. Yazım belirsizse (istisna atıldı ama kaydolmuş olabilir) taze okuma kararı verir: sipariş bu tura bağlıysa
  ne bağlantıya ne tura dokunulur.
- **K-3 — bayat okuma "okunamadı" sayılır.** Yazım kaybedildiğinde taze siparişin `Version`'ı `expectedVersion`'dan büyük değilse tur
  iptal edilmez, uyarı `order_stale` sonucuyla yazılır. Yazım istisna attıysa sürüm aynı kalmış olabilir; orada bu denetim uygulanmaz.

**Düzeltilen cümle ("Kapsam dışı", ilk madde).** İptal izni verilene kadar sonuç "gerileme değil" sayılamaz: aynı sipariş için iki açık
görev kalabilir. Yönetici eskisini onaylarsa siparişe işlenmez, sipariş yeni görevi bekler. K-1 bunu yalnız iptal izni varken kapatır.

**Bilinen sınır (F-3).** `source = outcome` olan siparişte tekrar, taslak düzenlenmiş ya da yeniden imzalanmış olsa da 200 döner; sonuç
olayı ilk komutun içinde düşerse merkezi kayıt iki olabilir. Kişi ve sipariş aynıdır, sipariş değişmez.

**Bilinen sınır (sahip kararı, Beste, 2026-12-27: canlıya çıkışı bekletmez).** Temsilcide görev iptal izni yokken nadir bir durumda yöneticide
aynı sipariş için iki açık görev kalabilir. Eskisi onaylanırsa siparişe işlenmez; sipariş yeni görevi bekler. İptal izni, yalnız
başlatan iptal eder kuralı canlıya çıkınca verilir. K-1 o günden sonra eski görevi, siparişin **bir sonraki başarılı gönderiminde**
kapatır; yeniden gönderilmeyen siparişin eski görevi açık kalır (F-9).

**Bilinen sınır (kod raporu, 2026-12-28).** Bağlantı silme sırasında taze okuma da başarısız olursa bağlantı silinmez, yalnız
`pre_order.submit.orphan_round` uyarısı yazılır (`link_left` yalnız silme çağrısı hata verince çıkar; F-7): siparişin hangi tura bağlı olduğu bilinmeden silmek doğru bağlantıyı koparabilir.

| AC | Ölçüt | Sabotaj (kırmızı olmalı) |
|---|---|---|
| AC-10 | İptal izni varken incelemenin üç durumu (iptal 403 alıp izin sonradan gelir; kayıt istisnası; 503 ile kaybolan başlatma yanıtı), sonra düzenle ve gönder: yanıt 200, siparişin tam 1 açık görevi var ve sipariş ona bağlı. | K-1 çağrısı silinir. |
| AC-11 | K-1 iptali 403 / 503 / istisna alır ya da tur listesi okunamaz: yanıt 200, e-posta çıkar, uyarı yazılır. | Sonuç yanıta yansıtılır. |
| AC-12 | Listede bu turdan yeni bir tur varsa ona dokunulmaz; bu tur listede yoksa iptal çağrısı 0. | "Yalnız sonra gelenler" koşulu silinir. |
| AC-13 | İstek, yazım sırasında ve yazımdan hemen sonra iptal edilir (iki durum): bağlantı silinir, tur iptal edilir ya da uyarı yazılır. Yazım kaydolup istisna atarsa bağlantı ve tur durur. | Telafi isteğin belirteciyle koşulur; "bu tura bağlı mı" denetimi silinir (iki ayrı koşu). |
| AC-14 | Yazım kaybetti, taze okuma `expectedVersion` ile aynı sürümü döndü: iptal çağrısı 0, uyarı `order_stale`. | Sürüm denetimi silinir. |

**Dosyalar:** `PO/PreOrderApprovalService.cs`, `PreOrderFu01FixATests.cs`, gerekirse `ClaimWorkflowTestSupport.cs` ve `PreOrderTestWorld.cs`. Ortak
istemci arayüzü ve öteki onay akışları değişmez. AC-1…AC-9 ve mevcut testler olduğu gibi kalır.

## Ek 2 — kapanış incelemesi tur 2'nin kapanışı (2026-12-28)

Hedef `96120a4a3`, sonuç KOŞULLU (F-6 yüksek, F-7 orta, F-8 ve F-9 düşük). Bu bölüm yukarıdaki metinle çelişirse geçerlidir.

| Bulgu | Kapanış |
|---|---|
| F-6: kayıt istisnasında tur iptal edilir; aynı sürümle yeniden gönderim ya da eş gönderim bu ölü tura bağlanır | K-4, AC-15, AC-16; AC-13'ün "yazım sırasında" satırı değişir |
| F-7: bilinen sınır yanlış uyarı adını söylüyor | metin düzeltildi |
| F-8: bağlantı yazımı hata verirse uyarı yok | K-5, AC-17 |
| F-9: K-1'in ne zaman kapattığı geniş anlatılmış | metin düzeltildi |

- **K-4 — sürüm ilerlemediyse karar verilmez, istisnada da.** K-3'ün son cümlesi ("orada bu denetim uygulanmaz") kalkar. Yazım istisna
  attığında taze siparişin `Version`'ı `expectedVersion`'dan büyük değilse ne tura ne bağlantıya dokunulur; `orphan_round` uyarısı
  `order_stale` sonucuyla yazılır ve özgün istisna yükselir. Neden: tur anahtarı aynı sürümde aynıdır; aynı sürümle gönderim ya da henüz
  yazmamış eş gönderim bu turu kullanacaktır. Sipariş düzenlenip gönderilirse yeni tur açılır ve eskisini K-1 kapatır.
  Sürüm ilerlemiş ve sipariş bu tura bağlı değilse bugünkü telafi sürer (bağlantı silinir, tur iptal edilir).
- **K-5 — bağlantı yazımı hata verirse iz kalır.** `_links.InsertAsync` istisna atarsa `orphan_round` uyarısı `link_not_written` sonucuyla
  yazılır, tura dokunulmaz (aynı gerekçe), özgün istisna aynen yükselir.

| AC | Ölçüt | Sabotaj (kırmızı olmalı) |
|---|---|---|
| AC-13 (değişen satır) | İstek yazım **sırasında** iptal edilir ve sipariş yazılmamıştır: tur açık kalır, bağlantı durur, iptal çağrısı 0, uyarı `order_stale`. Yazımdan hemen sonra iptal ve "kaydoldu ama istisna attı" satırları değişmez. | Telafi isteğin belirteciyle koşulur (bugünkü sabotaj). |
| AC-15 | Yazım istisna atar; temsilci **düzenlemeden** yeniden gönderir: yanıt 200, sipariş aynı tura bağlı, o turun görevi açık, siparişin tam 1 açık görevi var. | İstisna yolundaki sürüm denetimi silinir. |
| AC-16 | Aynı sürümden iki gönderim: A'nın yazımı istisna atar ve telafisi biter, sonra B yazar: B 200, tur ve görevi açık. | AC-15 ile aynı satır. |
| AC-17 | Bağlantı yazımı istisna atar: istisna aynen yükselir, uyarı `link_not_written`, iptal çağrısı 0; sipariş değişmez. | Uyarı satırı silinir. |

Sahte onay istemcisi, aynı anahtarla gelen başlatmada **kapanmış turu da** aynen geri vermelidir (Platform böyle davranır:
`StartWorkflowInstanceHandler.cs`, `ExistingStartResponseAsync`); vermiyorsa AC-15'in sabotajı kırmızı olmaz.
**Dosyalar:** Ek 1 ile aynı. AC-10'un üç durumu ve öteki testler olduğu gibi yeşil kalır.

**Kapanış incelemesi tur 3 (2026-12-28, hedef `13b438a7b`): UYGUN.** F-6…F-9 kapandı; iki yeni düşük bulgu, kod değişmez:

- **Bilinen sınır (F-10; K-4'ün sonucu, kod okuması).** Kayıt istisna atıp tur açık kalırsa ve yönetici görevi temsilcinin yeniden
  gönderiminden **önce** onaylarsa, düzenlenmeden yeniden gönderilen sipariş aynı bitmiş tura bağlanır ve eski karar uygulanır. Gönderim
  fiyatı ve kuru yeniden hesapladığı için arada fiyat listesi değişmişse eski onay yeni tutara uygulanır. Ayrı iş adayı: bitmiş tura
  bağlanan gönderimde yeni onay istemek.
- **F-11.** "Kayıt istisna attı ve sipariş bulunamadı" birleşiminin testi yok; kod doğru. Dosyaya dokunan sonraki işte eklenir.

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
