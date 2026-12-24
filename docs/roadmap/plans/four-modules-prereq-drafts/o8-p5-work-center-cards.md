# Ö-8 ve P-5: Görev Merkezi'nde işe giriş ve izin kartı

> **TASLAK, onay değil.** Kod izni vermez. Hazırlık tarihi: 2026-12-25. İkinci sürüm: bağımsız inceleme işlendi.
> Kod ve belgeler okundu, hiçbir şey çalıştırılmadı.
> Saatler ajan süresidir ve tahmindir. İzin kartı bölümü `docs/roadmap/plans/leave-o12-ready-text-2026-12-25.md` ile aynıdır; fark çıkarsa **o dosya** geçerlidir.
> İki kart **iki ayrı sözdür**: O-12 yalnız izin kartını, Ö-8 yalnız işe giriş kartını kapsar. İzin kartı yalnız sahip O-12'ye "Evet" derse yapılır.

## Kısa cevap

- İki kart, **tek mekanizma, iki kural**. Aynı beş dosya bir kez açılır.
- İkisi aynı iş **değildir**: işe girişte "Devret" kalır, izinde kapanır. İzin kısıtlı onay türünü kullanmaz.
- Ayrı paket gerekmez; MOD-0024-WC1 paketine ve DCP-004'e **ek** gerekir. WC1'in onay satırı yok.

## Ne ve neden

Yönetici Mehmet izin kartında reddederken kutuya "ameliyat olacakmış" yazabilir. İşe girişte onaylayan, gerekçeye Ayşe hakkında özel bir şey yazabilir.
İkisi de ortak onay geçmişinde kalır. Çözüm: bu kartlarda metin yazacak yer bırakmamak; ret, ilgili modülün kendi sayfasında yapılır.

## Ölçülen durum

- `WorkItemProjectionService.BuildActionableActions` **her** onay için dört eylem üretir: onayla, geri çevir, bilgi iste, devret.
- Geri çevir ve bilgi iste metin ister; onayla ve devret isteğe bağlı not alır.
- `WorkflowApprovalWorkItemActionDispatcher` görev kimliğini bilir, konunun türünü bilmez. Metni `Comment`, `Reason`, `Note` alanlarından okur; `SignatureId` de "Onayla" ile motora gider ve serbest metindir.
- Kart başlığını sahibi modül verir (`IApprovalSourceResolver`). İşe giriş için çözücü yok.

## Sözleşme

### Kartta ne var

| | İzin (`leave-request`) | İşe giriş (tür adı Çalışan DL-4'te sabitlenir) | Öteki türler |
|---|---|---|---|
| Onayla | Var, notsuz | Var, notsuz | Bugünkü gibi |
| Geri çevir | Yok | Yok | Bugünkü gibi |
| Bilgi iste | Yok | Yok | Bugünkü gibi |
| Devret | **Yok** (O-12 metninin D parçası) | Var, notsuz | Bugünkü gibi |
| Sayfa bağlantısı | Var | "Aç ve incele" | Bugünkü gibi |
| Başlık | İzin modülünün işi | "İşe giriş onayı" ve gönderim tarihi; **kişi adı yok** | Bugünkü gibi |

### Sunucu ne reddeder

Kartta düğmenin olmaması yetmez; doğrudan çağrı da reddedilir.

- Tür için kapalı olan eylem reddedilir.
- Açık eylemde `Comment`, `Reason`, `Note`, `EvidenceRef` ya da `SignatureId` doluysa reddedilir (FU06 AC-21 de `SignatureId`'yi reddediyor).
- `ReasonCode` boş değilse ve izinli kod değilse reddedilir. İzin: `LEAVE_APPROVED`. İşe giriş: `HIRE_APPROVED`, `WORKCENTER_APPROVE`, `WORKCENTER_DELEGATE`.
- Metin sessizce atılmaz. Reddedilen çağrı onay motoruna **hiç gitmez**. Yineleme anahtarı denetlenmez.
- Yanıt: var olan `WORK_ITEM_ACTION_UNKNOWN` (kapalı eylem; "bu kartta böyle bir eylem yok" anlamında) ya da `WORK_ITEM_ACTION_PAYLOAD_INVALID` ve alan adı (metin). Yeni hata kodu açılmaz [öneri].

### Kural nereden okunur

Karar, **görevin kendi kaydındaki nesne türüne** bakar; modülün çözücüsüne sorulmaz. Çözücü hata verirse düğmeler geri gelmesin diye böyledir.
Listede olmayan tür için varsayılan "hepsi açık"tır.

**Çalışan paketiyle fark:** paket kuralı `restrictedContent` işaretine bağlıyor. O işaret onay kaydında değil **şablonda** duruyor ve Ö-1 taşınmadan ana dalda yok.
Öneri: kart kuralı türe baksın; ayrı bir test, kısıtlı her şablonun türünün bu listede olduğunu ölçsün. Böylece izin kartı Ö-1'i beklemez.

## Dosyalar (kök `services/Diten.Platform/`)

1. `src/Diten.Platform.Application/Features/WorkAggregation/Services/IApprovalSourceResolver.cs`
2. `…/WorkAggregation/Services/WorkItemProjectionService.cs`
3. `…/WorkAggregation/Providers/WorkflowApprovalWorkItemActionDispatcher.cs`
4. `tests/Diten.Platform.Application.Tests/WorkAggregation/WorkItemProjectionServiceTests.cs`
5. `…/WorkAggregation/WorkItemActionDispatchTests.cs`

**Olası altıncı dosya:** `…/WorkAggregation/WorkItemsForEveryTenantUserHttpTests.cs` dağıtıcıyı kendisi kuruyor. Kurucu değişirse derlenmez; tek satır uzlaştırılır (XMC-001 §3) ve raporda adı yazılır.

Yalnız işe giriş için: yeni çözücü ve testi, `DependencyInjection.cs` satırı, 7 dilde başlık.
**Önce belgeler:** `MOD-0024-WC1-work-item-provider-projection.md` (kart) ve `DCP-004-provider-action-dispatch.md` (sunucu reddi).

## Kiracı ve yetki

- Görev ve nesne türü kiracı süzgeçli okunur; başka kiracının görevi 404.
- İzin anahtarları değişmez. Kural yalnız daraltır, kimseye yeni yetki vermez.
- Kararın denetimi onay motorunda kalır. Reddedilen metin günlüğe yazılmaz, yalnız alan adı yazılır.

## Kabul maddeleri (öneri)

1. İzin kartında yalnız "Onayla" ve bağlantı vardır; not kutusu yoktur. İzin'in çözücüsü hata verse de böyledir.
2. İzin türünde doğrudan `reject`, `requestInfo` ve `delegate` çağrısı reddedilir; motorun geçmişinde yeni satır yoktur, onaylayanlar aynıdır.
3. Notlu, `SignatureId`'li ya da başka neden kodlu onay reddedilir; metin hiçbir yere yazılmaz.
4. İşe giriş kartında "Onayla", notsuz "Devret" ve "Aç ve incele" vardır; geri çevir ve bilgi iste yoktur (Çalışan AC-47).
5. İşe giriş kartının satırında, ayrıntısında ve yanıt gövdesinde adayın adı yoktur (Çalışan AC-46).
6. Zaman Çizelgesi kartı dört eylemini ve notunu korur.
7. Kısıtlı her şablonun türü kart kuralı listesindedir.

## Test ve sabotaj

| Bozulan | Kırılması gereken |
|---|---|
| Tür kuralı kaldırılır | 1, 2, 4 (düğmeler geri gelir) |
| Kural çözücünün yanıtından okunur ve çözücü hata verir | 1 |
| Metin reddetmek yerine atılır | 3 |
| `SignatureId` denetimden çıkarılır | 3 |
| Başlığa kişi adı eklenir | 5 |
| Varsayılan "hepsi kapalı" yapılır | 6 |

## Saat

| Parça | Saat |
|---|---|
| İzin kartı ve ortak mekanizma (P-5) | 1–2 |
| İşe giriş kuralı, çözücü, başlık (Ö-8) | 1,5–3 |
| **İkisi birlikte** | **2,5–5** (ayrı ayrı yapılırsa 3–6) |

İki tahminin toplamı 3–6'dır; ortak mekanizma ikinci kez yazılmadığı için 0,5–1 saat düşüldü.

## Bekleyen iş

- P-5: İzin DL-4 ya da geçici çalışan kaynağı. Ret yalnız izin sayfasında kalacağı için İzin DL-12 de gerekir.
- Ö-8: Çalışan DL-7. DL-4'teki tür adını ve şablonu bekler.
- Sıra: mekanizma ve izin kuralı önce; işe giriş kuralı DL-4'ten sonra.

## Kimlik ve keşif

Yeni kimlik gerekmez: var olan MOD-0024-WC1'e ek. `--discover "task center approval card actions"`: çıkış 3, inceleme gerekli; çıkan MOD-0296 (yapay zekâ ajanı kuralları)
yalnız sözcük benzerliği. Rapor `6413b9efb20f…`

## Bilinen sınır

Yalnız Görev Merkezi kartı kapanır. Onay motorunun kendi sayfası ve devir ucu, yetkisi olan kişi için açık kalır. İşe girişte metni orada da Ö-1 (FU06 DL-5) reddeder; izinde böyle bir engel yoktur.

## Sahibe düşen onay

1. **O-12 (izin kartı):** kartta yalnız "Onayla" ve bağlantı kalsın mı? İşe giriş kartını kapsamaz.
2. **Ö-8 (işe giriş kartı):** ayrı söz, Çalışan DL-7'den önce. Devret kalır.
3. Her söz için WC1 ve DCP-004 ekine «onayla». Kod ek onaylanınca başlar.

## Açık sorular

1. A-16: işe giriş kartında "Onayla" kalsın mı, yalnız "Aç ve incele" mi olsun? Paketin varsayılanı: kalsın. DL-7'den önce karar gerekir.
2. Kart kuralı türe mi, `restrictedContent` işaretine mi baksın? **Öneri:** türe; yukarıdaki test ile.
