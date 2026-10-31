# MG-MEET-S13 ve MG-MEET-S14 — İnceleme notu (sayfa yardımı ve tur; tür işaretleri)

> Control Tower kaydıdır; onay, kod ya da dağıtım izni değildir. Ölçümler salt okunurdur, taban `d53e32dce`. Kapsam paket §24.8 ve §24.9'dur, bu not onu değiştirmez. Keşif kararları `mg-meetings-discovery-01/RECORD.md`'dedir (karar 7 ve 8).

## Kod ve çalışma gerçeği

**S13 (paket ile kod farkları):**
- Üç gizli sayfa menüde olmadığı için sayfa kodu `ViewData["PageCode"]` ile verilmezse MEETINGS yardımını gösterir (`GetTenantNavigationMenuQueryHandler.cs:98`, `MeetingManifestProvider.cs:98,109,120`); paket `Create.cshtml` ve `Edit.cshtml`'i anmaz.
- Düzenleme sayfasında katılımcı yoktur (`_Form.cshtml:93`, `form.js:87`); katılımcı ve iptal düğmesi ayrıntı sayfasındadır (`Details.cshtml:113,41`).
- `mt-filter` kapalı bir açılır kutuda kalır (`_Filter.cshtml:7`), `mt-create` betikle çizilir (`index.js:277–283`), davet kartı varsayılan görünümde gizlidir (`Index.cshtml:63,65`): işaretler görünen düğmelere konur.
- `diten-tour-targets.test.js:63–64` üç turu sabitler; paket anmaz ama değişmek zorundadır.
- "Yeni" düğmesi bugün herkese çizilir. Paket S13-5 "tur adımı hatasız atlar" der; adım ancak düğme yoksa atlanır, bu yüzden düğme `create` hakkına bağlanır. Bu, paketin kuralını karşılamanın yoludur, ek kapsam değildir.

**S14 (paket ile kod farkları):**
- Ayrıntı sayfasının türün e-imza işaretini bilme yolu yok: `MeetingDto` ve arama satırında alan yok (`MeetingModels.cs:167–196,325`), tür uçları `types-manage` ister (`MeetingTypesController.cs:34,42`). Ek alan `MeetingTypeRequiresESignature` CT okumasıdır.
- Paket `form.js`, `minutes-editor.js`, yardımcı betik ve üç tür görünümünün betik satırlarını anmaz; `_DataTable.cshtml`'i anar ama değişmesi gerekmez.
- `RequiresESignatureHint` (`MeetingTypesIndex.en.resx:14`) etkinlik durumunu teslim dilinde sabit yazar, kaldırılır.
- Tür güncelleme ucu gövde dönmez (`MeetingTypeCommandHandlers.cs:92`); `capabilities` liste, tekil, oluşturma ve aramada ölçülür.

## CT kararları (paket değişmez)

- Paketin ad vermediği tanımlayıcılar taslaklarda sabittir: `MeetingCapabilitiesDto`, `MeetingTypeRequiresESignature`, `flag-notes.js`, sekiz metin anahtarı, test dosya adları.
- Kullanıcıya görünen cümlelerde `§22 D5` ve `MOD-0022` gibi kodlar yazılmaz.
- Tutanak editörü yardımının MEETINGS'e düşmesi yalnız ölçülür; paket istemediği için değiştirilmez.
- Gizli sayfalarda panel başlığı yedek başlıktır; paket yalnız `PageHelpResource` der, diğer alt sayfalar da böyledir.

- Tür işaretleri parçası HIGH sayılır (`sözleşme`): tür araması modül dışında okunur, S16 ve S18 anahtar kümesine bağlıdır.
- Keşif kararları her talimatta o dilimin sözüyle yazılır; hüküm (`parent`) `mg-meetings-discovery-01/RECORD.md` ile aynıdır.
- Üç taslak bir alt ajana ön inceleme için verildi (2026-10-31, kayıt dışı): engel yok, 4 orta, 6 düşük; hepsi işlendi. Kod koşmadı.

## Takip (bu dilimlerin dışında)

- `diten-tour.js:62` gizli öğeyi bulur, `:102`'deki yorum atlandığını söyler; takvim görünümünde başlayan turda balon yanlış yerde çıkabilir (kod okundu, koşulmadı). Ortak dosyadır, ayrı düzeltme ve XMC-001 ister.
- `Help.MEETINGTYPES.Step4` S16 ve S18 gelince eskir; iki dilim bunu söylemiyor, talimatlarına yazılacak.
- S16'dan sonra türü olmayan kiracı ilk tür formunda "henüz değil" görür (arama boş); güvenli yönde hata, bilinen açık.

## Ölçülmeyen

- `dotnet`, vitest ve tarayıcı koşmadı. Çeviriler yazılmadı, taslaklar yalnız İngilizce özet taşır.
- Satır numaraları `d53e32dce`'de ölçüldü; S28 birleşirse S14 ve S13 P2 yeniden ölçülür.
