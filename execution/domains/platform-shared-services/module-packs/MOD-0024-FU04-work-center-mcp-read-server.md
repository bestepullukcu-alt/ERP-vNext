---
id: MOD-0024-FU04
name: Work Center MCP read server
parent: MOD-0024
parent_name: Task & Checklist Engine
siblings: MOD-0024-FU03 (departman ve ajan önerisi — bu paketin öneri araçlarının çağırdığı komutlar)
domain: platform-shared-services
service: Diten.Platform
shell: none
golden_reference: none
entity_base: none (yeni entity yok)
form_field_count: 0
status: ready-for-dev
runtime_code_allowed: false
revision: "r12 (2026-12-29) — `ready-for-dev` (sahip kararı); r11 dar incelemesi DL-1 ve DL-2 için UYGUN buldu, üç küçük bulgusu kapandı (§19.5). Kural, alan ve dilim değişmedi. r12 incelenmedi, onay satırı yok"
risk: HIGH
risk_reason: "Kiracı verisini bir yapay zekâ istemcisine okutan ve sonraki dilimlerde öneri yazdıran yeni giriş kapısı; kimlik, kiracı ve denetim kuralları taşır; yeni dış bağımlılığı Platform'dan ayrı bir süreçte getirir"
owner: platform-team
author: module-pack-author
reviewer: MOD-0024 ve Auth sahibi
approver: "GMG-ERP (K3, approvers.tsv içinde yüksek risk yetkisi var; paketi yazmadı)"
branch: docs/platform/mod0024-fu04-mcp-read-server (yalnız paket; kod dalı açılmadı)
started: 2026-12-28
target: "DL-1 için 2027-01-08 (iç deneme hedefi; onaya bağlı)"
measured_at: origin/main e6ad6711d (2026-12-29)
---

# MOD-0024-FU04 — Work Center MCP sunucusu

> **`ready-for-dev` — onay satırı bekler; tek başına kod izni vermez.** Sıra: bu sürümün bağımsız incelemesi → aynı sürüme onay satırı → sahibin ayrı kod izni → kod. `runtime_code_allowed: false` bunu söyler; onaydan sonra künye değişmez.
>
> **8 Ocak denemesi yalnız içeridedir:** DL-1, üç **okuma** aracı, uydurma kiracı, uydurma veri, tek bilgisayar. Dışarıdan bağlantı, gerçek veri, ajan hesabı ve öneri yazma
> bu denemede **yoktur**.
>
> **İlk onay yalnız DL-1 ve DL-2 içindir.** İkisi de yalnız okur, yalnız test ortamında, yerel adreste ve uydurma veriyle çalışır;
> Production'da MCP süreci **başlamaz**, Platform'daki uçlar **kapalı kalır**. Onay satırının notuna aynen yazılır:
> «Yalnız DL-1 ve DL-2. DL-3, DL-4, DL-5 ve DL-6 bu onayın dışındadır; her biri yeni paket sürümü ve yeni onay ister. DL-4, DL-5 ve DL-6: MOD-0024-FU03 ile MOD-0360-FU04'ü ve OQ-13, OQ-23'ü bekler.
> DL-3: MOD-0017-FU02'yi, MOD-0360-FU04'ü, kalıcı portu ve OQ-6, OQ-9, OQ-12, OQ-25'i bekler. whole_pack yok.»
>
> **Dilim sırası:** DL-1 (ayrı süreç, Platform okuma uçları, üç okuma aracı) → DL-2 (çağrı kaydı, hız sınırı, durum süzgeci, "şu andan beri değişenler") → DL-4 (öneri bilgisi ve iki görme kapsamı) →
> DL-5 (öneri aç, öneri düzelt) → DL-6 (not, kapanış önerisi) → DL-3 (dışa açılma).
>
> **Ne getirir:** Bir ajan, Claude Code gibi bir istemciyle Work Center'da kendi önerdiği işleri, yetkisi varsa biriminin bütün işlerini okur; sonraki dilimlerde yeni iş önerir,
> önerisini düzeltir, not yazar ve kapanış önerir. Atayamaz, onaylayamaz, başlatamaz, kapatamaz, silemez. Kararı her zaman insan verir.
>
> Kod iddiaları `b37647c9e` okunarak yazıldı; Platform, ortak kütüphane, Auth ve Gateway kodu `e6ad6711d`'de aynıdır (fark boş). Ürün kodu yazılmadı.

## 0. Kimlik Geçidi ve Ev Önerisi

| Kontrol | Sonuç |
|---|---|
| `verify_module_id.py . --check-id MOD-0024-FU04 --name "Work Center MCP read server" --parent MOD-0024` | çıkış 0, `OK  MOD-0024-FU04: proven against Blueprint/registry.` (r6'da yeniden koşuldu) |
| `verify_module_id.py . --discover "Work Center MCP read server"` (b37647c9e) | blueprint 0 · sor 0 · registry 2 · paket 2 (MOD-0024-FU01 ve bu paketin kendisi) · gateway 1 · görev 0. MOD-0024-FU01 ekran içindir: çağıranın bütün panosu; bu paket ajanın görme kapsamındaki işi okur |
| `verify_module_id.py . --discover "Agent Tool Gateway"` (b37647c9e) | Blueprint: **MOD-0294 Agent Tool Gateway & Adapter Management**; kayıt 0 · paket 0 |
| Keşif sınırı | Bu makinede olmayan ya da son `fetch` sonrası itilen dallar görülmedi |

**Ad.** Kayıttaki ad `read server` kalır: kimlik onunla kanıtlandı. İçerik artık öneri araçlarını da kapsar; kayıt defterindeki açıklama r6 ile güncellendi, adın
değişmesi ayrı bir kayıt işidir (§20).

**Ev (OQ-1; MOD-0024 ve Auth sahibinin kararı, 2026-12-29: MOD-0024 altında kalır).** Blueprint'te ajan araçlarının evi MOD-0294'tür. İlk iş yine de MOD-0024 altında
dar bir takip paketidir:

1. MOD-0294'ün kaydı ve paketi yok, önkoşulları da yok.
2. Bu paket genel bir araç geçidi kurmaz. Yalnız Work Center görevlerini taşır; kayıt sahibi olduğu nesne yoktur.
3. **Devir:** MOD-0294 açılınca `/mcp` yolu, istek kapısı, araç kaydı ve çağrı kaydı ona devredilir; Work Center araçları onun ilk
   bağdaştırıcısı olur. Bu yüzden sunucu ayrı bir projedir (§10).

`MOD-0024-FU02` ve `MOD-0024-FU03` başka dallarda kullanılıyor; bu yüzden numara FU04'tür.

## 1. Module Summary

**Amaç.** Ajanın kendi işlerini MCP (Model Context Protocol) üzerinden izlemesi ve insana iş önermesi.

**Hedef kullanıcı.** DL-1 ve DL-2: test ortamındaki uydurma kullanıcı; ajanın yerini tutar, çünkü ajan hesabı henüz yok. Sonrası: kendi hesabıyla giren ajan
(MOD-0360-FU04). Bağlantıyı **yönetim** kurar; sıradan kullanıcı bağlamaz.

**Kapasite.** Ayrı bir küçük süreç (`/mcp`), yedi araç, Platform'da kapalı duran bir uç grubu, iki okuma sorgusu, iki okuma izin anahtarı (DL-4). Yeni entity, koleksiyon, indeks ya da ekran yok; ilk dilim kalıcı port almaz (§8).

**Bugün (ölçüldü):**

| Konu | Durum | Kanıt |
|---|---|---|
| MCP | depoda hiç yok | `*.csproj` içinde `ModelContextProtocol` 0 |
| İşlerim | bütün panoyu döner; süzgeç ve sayfa yok; uzak modülleri de çağırır | `services/Diten.Platform/src/Diten.Platform.API/Controllers/WorkItemsController.cs:91-103` |
| Görev listesi | yalnız atanan ve havuzdaki işler; çağıranın **açtığı** işler yok | `services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/Handlers/QueryHandlers/GetTaskItemListHandler.cs:43-50` |
| Açtığım işler | depo yöntemi var, ama **biten ve iptal edilen işleri dışarıda bırakır**; REST ucu yok | `services/Diten.Platform/src/Diten.Platform.Infrastructure/Persistence/Repositories/TaskRepositories.cs:125-133` |
| Tekil görev | `platform.tasks.read` ister; açan kişi görevini tam okur | `services/Diten.Platform/src/Diten.Platform.API/Controllers/TasksController.cs:59-63`, `services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/Services/TaskReadAccessPolicy.cs:368-371` |
| Erişim sırası | kimlik → kiracı → yetki → hız sınırı, tek yerde | `services/Diten.Platform/src/Diten.Platform.API/Security/PlatformAccessPipeline.cs:16-23` |

**Sonuç:** ajanın sorduğu "açtığım işler ne oldu" sorusuna bugün hiçbir uç cevap vermez: biten iş listeden düşer. Bu yüzden iki okuma sorgusu yazılır (KR-3).

## 2. Ownership and Boundaries

**Kapsam içi:** MCP süreci ve `/mcp` yolu, Platform'daki kapalı okuma uçları ve kapısı, üç okuma aracı, iki okuma sorgusu, uydurma veri betiği (DL-1); çağrı kaydı, hız sınırı, durum süzgeci ve değişenleri okuma (DL-2);
okuma araçlarına öneri bilgisi ve iki görme kapsamı (DL-4); dört yazma aracı (DL-5, DL-6); dışa açılma (DL-3).

**Kapsam dışı:**

| Konu | Yeri |
|---|---|
| Kabul, onay, ret, atama, başlatma, kapatma, yeniden açma, silme | **yasak**; testle korunur (AC-6) |
| Önerinin kaydı, kuralları, ekranı, e-postası; hangi yazma komutunun ajana açık olduğu | MOD-0024-FU03 |
| Ajan hesabı, ajan kodu, birimleri, **görme kapsamı ayarı** (`ReadScope`) ve izin sınırı | MOD-0360-FU04; işleri bu ayara göre süzen kural buradadır (§10) |
| OAuth sunucusu, belirteç, istemci kaydı, izin ekranı, durum ucu | MOD-0017-FU02 |
| Çalışanın kendi işleri ve takvimi için araçlar | şimdi yok (sahip kararı S-K4) |
| Toplantılar, yinelenen işler, kanıt bağlantısı | ilk sürümde yok |
| Gerçek veriyle kullanım | yönetim kararı (OQ-9) |
| Genel araç geçidi, başka modüllerin araçları | MOD-0294 |

**Sahip kararları (2026-12-29):**

| No | Karar |
|---|---|
| S-K1 | Ajan, yetkisine göre yalnız kendi önerdiği işleri **ya da** biriminin bütün işlerini görebilir. İki kapsam da desteklenir. **"Birim", ajanın öneri gönderebildiği birimler ve onların altlarıdır.** (Ayar MOD-0360-FU04'tedir, SK-14; varsayılanın dar olması sahip kararı değil, öneridir.) |
| S-K2 | İşi yapan kişi ajana yalnız numarayla görünür; ad yoktur. |
| S-K3 | Öneride dayanak metni zorunludur; bitiş tarihi isteğe bağlıdır; resmî tarihin doğrulanıp doğrulanmadığı yazılır. (Kuralı MOD-0024-FU03 uygular, §7.) |
| S-K4 | Çalışanların kendi işleri ve takvimi için araç şimdi yoktur. |
| S-K5 | Ajan Diten ekranına girebilir; görev okuma yetkisi verilmişse görevleri ekranda da okur. |
| S-K6 | 8 Ocak denemesi bizim bilgisayarda yapılır. |
| S-K7 | Birimin işlerini gören ajan, **yetkisi varsa** açıklama ve yorumları da görür; yetkisi yoksa yalnız başlığı görür. |
| S-K8 | İlk aşamada bir ajanın aynı anda en çok **21 karara bağlanmamış taslağı** olur. Sınır günlük değildir. Onaylanan taslak da reddedilen taslak da **hemen** yer açar. ("Onay", atamayı yapan kişinin kararıdır, MOD-0024-FU03 SK-13; işi yapacak kişinin sonraki kabulü değildir.) |
| S-K9 | Araç sözleşmesindeki değişiklik 30 gün önce bildirilir. Yeni alan eklemek ve güvenlik düzeltmesi beklemez. |
| S-K10 | Ajan, ekrandaki "İşlerim" listesinde kendisiyle ilgili işleri görebilir; açıklama, yorum ve kişi adını görmez. Liste önce böyle sınırlanır, ajanın ekrana girişi **sonra** canlıda açılır (MOD-0360-FU04 SK-18). (İş bu pakette değildir, §7; teknik ayrıntı KR-9.) |
| S-K11 | Ajan **ekranda da** yalnız izinli olduğu işleri görür. Bu hazır olana kadar hiçbir ajana ekranda görev okuma yetkisi verilmez. (İş bu pakette değildir, §7.) |
| S-K12 | Ajan ekranda yorum yazabilir. (Bağlayıcıdaki not aracı değişmez: yalnız ajanın kendi önerisine yazar.) |

**Teknik kurallar.** "Öneri" yazanlar karar değildir; karşısındaki soru cevaplanana kadar açıktır.

| No | Tür | Kural |
|---|---|---|
| KR-1 | MOD-0024 ve Auth sahibi (OQ-1, OQ-2) | MCP sunucusu Platform'un içinde değil, **ayrı bir süreçtedir**; yolu `/mcp`. Süreç incedir: MCP dilini konuşur, çağıranın token'ıyla Platform'un uçlarını çağırır. Veritabanı, imza anahtarı ve iş kuralı taşımaz (§19.1). |
| KR-2 | CT | Araçlar tam yedidir: `workcenter_get_reference`, `workitem_search`, `workitem_get` (okuma); `workitem_propose`, `workitem_update_proposed`, `workitem_add_note`, `workitem_propose_close` (öneri). |
| KR-3 | CT | **Okuma kuralı tektir** (§10) ve Platform'dadır: kiracı + görme kapsamı. Dar kapsam çağıranın açtığı görevlerdir; geniş kapsam bunlara ajanın birimlerindeki görevleri ekler (DL-4). Yazma ucu sahibinin komutunu gönderir ve onun kuralını yinelemez. **Tek istisna `workitem_add_note`:** not komutu, görevi okuyabilen herkese açıktır; uç bu yüzden önce okuma sorgusunu `own_only` ile gönderir ve görev çağıranın kendi önerisi değilse durur. |
| KR-4 | CT | Kiracı ve kullanıcı yalnız doğrulanmış token'dan, görme kapsamı ve birimler yalnız Auth'un ajan kimliği ucundan gelir; araç girdisi ve başlık bunları değiştiremez. |
| KR-5 | CT | Görev metni **veridir**, talimat değildir. İnsanın yazdığı metin dönmez; DL-4'te iki istisnası vardır (S-K7, §3.2): birim işinin başlığı ve ayrı bir anahtarla açıklama ile yorumlar. |
| KR-6 | CT | DL-3'e kadar MCP süreci ve Platform'daki uçları yalnız test ortamında, yalnız yerel adresten ve yalnız **uydurma kiracıda** çalışır (§8). Yerel adres koşulunu iki taraf da kendisi denetler. |
| KR-7 | CT | DL-3'te her çağrıda Auth'un durum ucuna sorulur; önbellek yok; 3 saniyede cevap yoksa çağrı reddedilir (§7.1). |
| KR-9 | CT (MOD-0360-FU04 CT-17 ile aynı) | S-K10'un netleştirmesi, sahip sözü değildir: "İşlerim" listesinde ajana **ek** de dönmez; metin olarak **yalnız başlık** kalır. İşlevsel alanların listesini MOD-0024'ün takip paketi yazar. |
| KR-8 | sahip (S-K9) | Araç sözleşmesinin sürümü vardır (`contract_version`). DL-3'ten sonra alan kaldırma, ad ya da anlam değiştirme 30 gün önceden duyurulur. |

## 3. Owned Objects

| Tür | Ad | Dilim |
|---|---|---|
| Proje | `Diten.Platform.McpServer` (ayrı çalıştırılabilir; yol `POST /mcp`) | DL-1 |
| Süreç ayarı | `McpServer`: `ListenPort` (**varsayılanı yok**), `PlatformBaseUrl` (varsayılanı yok; test kılavuzu yazar) | DL-1 |
| Süreç parçaları | `McpServerStartupGuard`, `McpRequestGate`, `PlatformAgentWorkClient`, `WorkCenterReadTools`, `WorkCenterMcpMapper`, `WorkCenterMcpModels` | DL-1 |
| Platform uçları | `AgentWorkItemsController`: `GET api/v1/agent-work-items/access`, `…/reference`, `…` (liste), `…/{id}` | DL-1 |
| Platform ayarı ve kapısı | `AgentWorkItems`: `Enabled` (false), `AllowedTenantIds` (boş); `AgentWorkItemsGate` | DL-1 |
| Sözleşme örneği (istek ve yanıt; §10) | `services/Diten.Platform/tests/Shared/AgentWorkItems/*.json` | DL-1; DL-2 genişletir |
| Platform gerekçe kodları | `AgentTaskReasonCodes`: `AGENT_TASK_ARGUMENT_INVALID`, `AGENT_TASK_CURSOR_INVALID` (§4) | DL-1 |
| Sorgular | `GetAgentTaskPageQuery`, `GetAgentTaskQuery` | DL-1 |
| Durum türetimi | `AgentTaskStateResolver` (Application) | DL-1 |
| Okuyucu | `IAgentTaskReader` / `AgentTaskReader` | DL-1; geniş kapsam DL-4 |
| İzin anahtarları | `platform.tasks.agent.read` (OQ-14), `platform.tasks.agent.read-text` (OQ-23) | DL-4 |
| Betik | `scripts/mcp/seed_synthetic_work_items.py` | DL-1 |
| Çağrı kaydı | `AgentWorkItemsCallAudit` (Platform'da, var olan `IAuditService` üzerinden) | DL-2 |
| Hız sınırı | `AgentWorkItemsRateLimit` (Platform'da, `agent-work-items` adlı politika) | DL-2 |
| Araç sınıfı | `WorkCenterProposalTools`: `workitem_propose`, `workitem_update_proposed` | DL-5 |
| Araç sınıfı (genişler) | `workitem_add_note`, `workitem_propose_close` | DL-6 |
| Metaveri yolu | `GET /.well-known/oauth-protected-resource/mcp` | DL-3 |

Entity ve yazma komutu **yok**: yazma uçları MOD-0024-FU03'ün ve MOD-0024'ün komutlarını gönderir.

### 3.1 Araçlar

Adlar, alanlar ve açıklamalar İngilizcedir: geliştirici sözleşmesidir, ekran metni değildir. Açıklama yalnız aracın ne yaptığını yazar; modele talimat vermez.

| Araç | Dilim | Girdi (`*` zorunlu) | Platform ucunun gönderdiği (sırayla) | Sorduğu izin | Kapsam (DL-3) | İşaret |
|---|---|---|---|---|---|---|
| `workcenter_get_reference` | DL-1, DL-4 | yok | `GetActiveTaskTypesQuery` ve sabit listeler | okuma | `reference.read` | salt okuma |
| `workitem_search` | DL-1, DL-2, DL-4 | `page_size` (1–25), `cursor`; DL-2: `states`, `changed_since`; DL-4: `function`, `own_only` | `GetAgentTaskPageQuery` | okuma | `workitems.read` | salt okuma |
| `workitem_get` | DL-1, DL-4 | `id*`; DL-4: `id` ya da `external_ref`, ikisinden tam biri | `GetAgentTaskQuery` | okuma | `workitems.read` | salt okuma |
| `workitem_propose` | DL-5 | §3.3 | `CreateTaskProposalCommand` (MOD-0024-FU03 DL-5) | öneri | `workitems.propose` | yazar, tekrarlanabilir |
| `workitem_update_proposed` | DL-5 | `id*`, `expected_version*`, değişen alanlar | `UpdateTaskProposalCommand` (MOD-0024-FU03 DL-5) | öneri | `workitems.propose` | yazar, tekrarlanabilir |
| `workitem_add_note` | DL-6 | `id*`, `text*` | `GetAgentTaskQuery` (`own_only`), sonra `AddTaskCommentCommand` (MOD-0024) | okuma ve öneri | `workitems.comment` | yazar, **tekrarlanamaz** |
| `workitem_propose_close` | DL-6 | `id*`, `reason*` | `SuggestTaskClosureCommand` (MOD-0024-FU03 DL-8) | öneri | `workitems.propose` | yazar, tekrarlanabilir |

**Okuma izni** DL-1 ve DL-2'de `platform.tasks.read`, DL-4'ten sonra yalnız `platform.tasks.agent.read`'dir (OQ-14). DL-4'te `workitem_get`, açıklama ve yorumlar için **ek olarak** `platform.tasks.agent.read-text`'e bakar (OQ-23); yoksa hata vermez, metni vermez. **Öneri izni** `platform.tasks.proposals.create`'tir (sahibi MOD-0024-FU03).
Hiçbir araç yıkıcı değildir; hepsi kapalı dünyadır. **Araç → izin ve kapsam → araç eşlemesinin sahibi bu tablodur**; kapsamın adı, istenmesi ve verilmesi MOD-0017-FU02'nindir (OQ-12).

**r4'ün dört aracı ne oldu:**

| r4 aracı | r5 | Gerekçe |
|---|---|---|
| `get_work_item` | **yerine `workitem_get`** | Eski araç çağıranın okuyabildiği her görevi okurdu; yenisi yalnız görme kapsamını okur, alanları başkadır |
| `list_my_work_items` | **yerine `workitem_search`** | Eski araç kullanıcının panosunu sayfalardı (MOD-0024-FU01'e dayanırdı); ajanın panosu yoktur, açtığı işler vardır |
| `get_work_summary` | **kalktı** | Ajanın sekmeli panosu yok; sayılar o sekmelere aitti |
| `list_calendar_entries` | **kalktı** | Ajanın takvimi yoktur; takvim ve toplantı ilk sürümde yok |
| — | **yeni `workcenter_get_reference`** | Ajan geçerli kodları (iş türü, durum, öncelik) uydurmadan öğrenir |

Dördünden hiçbiri kalmaz: ajan araç listesinde yalnız bu yedi aracı görür. Sonuç: MOD-0024-FU01'e bağımlılık **kalktı**.

**Her aracın Platform'da tek ucu vardır:** `workcenter_get_reference` → `GET …/reference`, `workitem_search` → `GET …`, `workitem_get` → `GET …/{id}`. DL-5 ve DL-6'nın yazma araçları aynı denetleyiciye eklenen `POST` / `PUT` uçlarını çağırır; o uçlar
MOD-0024-FU03'ün komutunu gönderir. `GET …/access` araç değildir: MCP süreci her isteğin başında "bu token girebilir mi" diye sorar (§10). İzin, kapı ve kayıt uçtadır; araç izin sormaz, Platform'un yanıtını çevirir.

**Araç bağımlılıkları kapalı listedir:** `PlatformAgentWorkClient`, `WorkCenterMcpMapper`, istek numarası. Kural araç metotlarının servis parametreleri için de geçerlidir.

### 3.2 Yanıt alanları

**Görev alanları** (`workitem_search` kalemi; `workitem_get` işaretli olanları ekler):

| Alan | Dilim | Kaynak (bugün) |
|---|---|---|
| `id`, `priority`, `created_at` | DL-1 | `TaskItem` |
| `state` | DL-1 | §4 eşlemesi |
| `task_type` | DL-1 | görev türünün kodu |
| `title`; tekil okumada ayrıca `description` | DL-1 | yalnız ajanın kendi metni; aşağıdaki kural |
| `edited_by_person` | DL-1 | geçiş kaydı: `title` ya da `description` alanlarından en az birini **en son** başkası mı değiştirdi |
| `due_at`, `start_at`, `planned_at`; tekil okumada ayrıca `estimate_hours`, `review_required`, `completed_at`, `cancelled_at`, `version` | DL-1 | `TaskItem` |
| `owner_key` | DL-1 | işi **üstlenen** kişinin kimliği; kabul edilmeden boştur. **Ad yok** (S-K2) |
| `proposed_assignee_key` | DL-1 | kabul bekleyen işte kime sorulduğu: teklifte `OfferedToUserId`, kişiye atanmışsa `AssigneeUserId`; kabulden sonra boş. Başkasının açtığı işte hep boş. **DL-4:** onay bekleyen öneride `Proposal.TargetUserId`; orada `OfferedToUserId` onaycıdır ve ajana verilmez |
| `pool_key`, `reviewer_key` | DL-1 | havuz pozisyonu (**DL-4:** onay bekleyen öneride `Proposal.TargetPositionId`); gözden geçiren **adayı** (`services/Diten.Platform/src/Diten.Platform.Domain/Entities/Tasks/TaskItem.cs:205-212`), karar vermiş kişi değil |
| `checklist`, `subtasks`: `open`, `done`; `checklist` ayrıca `blocking_open` | DL-1 | sayılır; adım ve alt görev metni dönmez |
| `updated_at` | DL-2 | görev, kontrol listesi ve alt görevlerin **etkin zamanlarının** en yenisi (§8). Hiç boş dönmez |
| `external_ref`, `function`, `official_deadline`, `official_deadline_status`, `governing_document`, `reason_code`, `came_back`, `proposed_by_agent`, `proposal_decision`; tekil okumada `watcher_keys`, `own_notes` | DL-4 | §3.4 |
| tekil okumada `comments` (`author_key`, `created_at`, `edited`, `withdrawn`, `text`), `comments_omitted` | DL-4 | `TaskComment`; yalnız metin okuma anahtarıyla, yoksa `null` |

Zarf: `contract_version`, `next_cursor`, DL-2'de `as_of` (sorgudan **önce** alınan sunucu saati), `text_fields`, `text_is_untrusted_data: true`; DL-4'te `text_access` (`title_only` ya da `full`).

- **İnsanın yazdığı metin dönmez** (DL-4'teki iki istisna aşağıda): yorum, bekleme nedeni, ret açıklaması, kontrol listesi adımı, etiket, dosya, kişi adı, e-posta. Platform'un yanıt modeli izin listesidir: yalnız yukarıdaki alanlar vardır, öteki veri Platform'dan **hiç çıkmaz**.
- **İnsan metni değiştirdiyse:** ajanın kendi son metni döner ve `edited_by_person: true` yazılır. Bugün ajanın ilk metni saklanmıyor; geçiş kaydı 60 karakterden uzun değeri hiç yazmaz
  (`services/Diten.Platform/src/Diten.Platform.Domain/Entities/Tasks/TaskFieldChange.cs:96`). Bu yüzden DL-1 **alan bazında** karar verir: o alanı en son açan kişiden başkası değiştirdiyse (ya da değiştiren bilinmiyorsa) alan `null` döner, öteki alan etkilenmez; DL-4, MOD-0024-FU03 ilk metni saklayınca o metni döner.
- **DL-1'de kalan risk (yalnız uydurma veri):** geçiş kaydı görevden sonra yazılır; o yazım başarısız olursa değişiklik fark edilmez. DL-4 saklanan ajan metnini döndürdüğü için bu açık kapanır; gerçek veri DL-4 olmadan açılmaz.
- **Başkasının açtığı iş (birim kapsamı, DL-4; S-K7):** `proposed_by_agent: false`; `own_notes` boştur. Ne döneceği iki kademedir:

| Ajanın anahtarı | Başkasının işinde | Ajanın kendi önerisinde |
|---|---|---|
| yalnız `platform.tasks.agent.read` | `title`; `description` ve `comments` `null` | ajanın kendi metni ve `own_notes`; `comments` `null` |
| ayrıca `platform.tasks.agent.read-text` | `title`, `description`, `comments` | ajanın kendi metni ve `own_notes`; `comments` dolu |

- **Metin okuma kademesinin sınırı:** anahtar tek başına hiçbir iş açmaz ve görme kapsamını genişletmez; yalnız zaten görünen işin metnini açar. Açıklama ve yorum yalnız `workitem_get`'te döner. Bekleme nedeni, ret açıklaması, kontrol listesi adımı,
  etiket ve dosya bu anahtarla da dönmez. `comments` başkalarının yorumlarıdır, en yenisi önce; boyut sınırına (§8) sığmayan eski yorumların sayısı `comments_omitted`'dadır. Geri çekilmiş yorum `withdrawn: true` ve boş metinle gelir. Anahtarın ajanın **kendi** önerisindeki yorumları da açması CT kararıdır.
- **Metnin içinde geçen kişi adı:** kişi alanları hep numaradır; yorumu yazanın kayıttaki adı (`AuthorDisplayName`) hiç dönmez. Başlık, açıklama ve yorum ise serbest metindir: içinde kişi adı, telefon ya da e-posta geçebilir; yorumda anılan kişi
  metinde "@Ad" olarak yazılıdır (`services/Diten.Platform/src/Diten.Platform.Domain/Entities/Tasks/TaskSupportingEntities.cs:190-196`). Bunlar **olduğu gibi döner**; ayıklanmaz ve maskelenmez, çünkü serbest metinde ad ayıklamak güvenilir değildir ve
  yapılmış sanılması daha tehlikelidir. Sonuç: S-K2 kişi **alanlarını** kapsar, serbest metni kapsamaz. Birim kapsamını açmak başlıklardaki, metin anahtarını vermek açıklama ve yorumlardaki adları da ajana açmaktır. Gerçek veride OQ-9 beklenir.
- **Metin veridir:** değiştirilmez, süzülmez, araç açıklamasına ya da hata iletisine karışmaz.
- **Kaynak bilgisi:** `workcenter_get_reference` şunları döner: `contract_version`, `task_types` (`code`, `name`), `states`, `priorities`, `limits`, `not_available_yet` (henüz açılmamış alan ve araçlar). DL-4'te
  `read_scope` (`own_proposals` ya da `units`), `functions`, `pools` (yalnız bu ajanın birimlerine açık olanlar: `key`, `name`), `reject_reasons` ve kiracıda tanımlıysa `countries`, `products`, `procedures` eklenir. Liste boşsa boş döner; uydurulmaz.

### 3.3 Öneri girdisi (DL-5)

Alanın kuralı ve kaydı MOD-0024-FU03'ündür; bu tablo aracın adını ve görevdeki bugünkü karşılığını yazar. Araç, taşıyamadığı alanı **reddeder**, sessizce atmaz.

| Alan (`*` zorunlu) | Bugün görevde | İlk sürüm |
|---|---|---|
| `external_ref*` (`<ajan kodu>:<iş no>`) | yok | MOD-0024-FU03 DL-5. Araç ön eki ajanın Auth'taki koduyla karşılaştırır, kalanını `ExternalKey` olarak gönderir |
| `title*`, `description*` | var (200 / 4000 karakter) | var |
| `function*` | yalnız iş türünün üstünde (`services/Diten.Platform/src/Diten.Platform.Domain/Entities/Tasks/TaskSupportingEntities.cs:620`) | MOD-0024-FU03 DL-1 departman kodu |
| `task_type*`, `priority*`, `start_at`, `estimate_hours`, `tags` | var | var |
| `pool_key` ya da `proposed_assignee_key` (tam biri) | var | var; hedef ajanın birimlerinde olmalı |
| `origin*` (dayanak metni) | yok | zorunlu (S-K3), 1–300 karakter; MOD-0024-FU03 `EvidenceText`. O paketin "kanıt metni" dediği alan budur; aşağıda ve OQ-13'te "yok" denen kanıt metni ayrı bir kayıttır |
| `due_at` | var | isteğe bağlı (S-K3) |
| `official_deadline`, `official_deadline_status` (`confirmed`, `not_confirmed`, `none`) | yok | var (S-K3); tarih MOD-0024-FU03 DL-4 alanıdır, durum DL-5'teki `OfficialDeadlineVerified`'dır: `confirmed` = doğru, `not_confirmed` = yanlış, `none` = boş ("belirtilmedi"). Durum yazılmazsa `none` sayılır. Tarihsiz `confirmed` ve `not_confirmed` reddedilir |
| `checklist` (engelleyen adım işaretiyle), `watcher_keys` | var (`services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/TaskModels.cs:814-910`) | öneri komutu taşırsa |
| `review_required` | var; açılışta gözden geçiren adı ister (`services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/Handlers/CommandHandlers/CreateTaskItemHandler.cs:339`) | öneride yalnız işaret; gözden geçireni **onaycı**, onay anında seçer (MOD-0024-FU03 A-10; GMG-ERP'nin yanıtı bekleniyor, OQ-13) |
| `country`, `product`, `procedure`, `governing_document` | yalnız kiracının alan tanımıyla | alan tanımı varsa |
| alt görev, kanıt metni, karar notu, gizlilik işareti | yok ya da ayrı kayıt | yok (OQ-13) |

### 3.4 Araç sözleşmesi: ajanın okuyacağı bilgiler

AC-5 şemayı sabitler; bu yüzden adlar burada kapanır. "Yok" yazan bilgi `not_available_yet` içinde görünür.

| Bilgi | Durum | Aracın alanı | Dilim |
|---|---|---|---|
| Kalıcı kimlik | var | `id` | DL-1 |
| Dış referans; onunla tekil okuma | bugün yok | `external_ref`; `workitem_get` girdisi | DL-4 |
| Durum | adı farklı | `state` (§4) | DL-1 |
| İş türü, öncelik | var | `task_type`, `priority` | DL-1 |
| İşlev | adı farklı (departman kodu) | `function` | DL-4 |
| Çalışma tarihi, başlangıç, kişinin planı, tahmini süre | adı farklı | `due_at`, `start_at`, `planned_at`, `estimate_hours` | DL-1 |
| Resmî son tarih ve durumu | bugün yok | `official_deadline`, `official_deadline_status` (tarih varken `none` = "belirtilmedi"; §3.3) | DL-4 |
| Önerinin kararı | bugün yok | `proposal_decision`: `pending`, `approved`, `rejected`; öneriden doğmayan işte `null` (§4) | DL-4 |
| Ülke, ürün, prosedür, belge numarası | kiracının alan tanımına bağlı | `country`, `product`, `procedure`, `governing_document` | DL-4, tanım varsa |
| İşi tutan | var | `owner_key` | DL-1 |
| Önerilen kişi | adı farklı | `proposed_assignee_key` | DL-1 |
| Havuz, gözden geçiren adayı | var | `pool_key`, `reviewer_key` | DL-1 |
| İzleyiciler | var, ayrı kayıtta | `watcher_keys` | DL-4 |
| Kontrol listesi ve alt görev sayıları | var (hesaplanır) | `checklist`, `subtasks` | DL-1 |
| Açılış, bitiş, iptal zamanı | var | `created_at`, `completed_at`, `cancelled_at` | DL-1 |
| Son değişme zamanı, değişenleri isteme | var (hesaplanır) | `updated_at`, `changed_since`, `as_of` | DL-2 |
| İş geri döndü mü | adı farklı (geçiş kaydı: geri verildi ya da havuza bırakıldı) | `came_back`. Onaylanmış öneriden doğan iş geri verilince **onaycıya** döner (öneri; **sahip yanıtı bekleniyor**, MOD-0024-FU03). Kesin kural DL-4 sürümünde yazılır | DL-4 |
| Ret nedeni kodu | bugün yok; açıklaması dönmez | `reason_code` | DL-4 |
| Bekleme nedeni | **ilk sürümde yok:** bugün serbest metindir, kod listesi yok | — | — |
| Birleştirme, hedefi ve nedeni | **ilk sürümde yok:** üründe birleştirme yok. `merged` adı ayrılmıştır, üretilmez | — | — |
| Ajanın başlığı, açıklaması | var | `title`, `description` | DL-1 |
| İnsan metni değiştirdi mi | adı farklı (geçiş kaydı) | `edited_by_person` | DL-1 |
| Ajanın kendi notları | var | `own_notes` | DL-4 |
| Birimdeki başka işin başlığı | var | `title` | DL-4 |
| Birimdeki başka işin açıklaması; başkalarının yorumları | var | `description`, `comments`, `comments_omitted`; hangi kademede okunduğu `text_access` | DL-4, metin okuma anahtarıyla |
| Etiketler | **ilk sürümde dönmez:** insan da yazar | — | — |
| Kanıt metni, karar notu, gizlilik | **ilk sürümde yok** (OQ-13) | — | — |

## 4. Entity Fields

Yeni entity yok. **Durum ve öncelik sözlüğü tek yerdedir:** Application'daki `AgentTaskStateResolver` (`Resolve`, `States`, `Priorities`). Sorgunun `states` süzgeci de DTO'nun `state` alanı da onu çağırır; ikinci bir eşleme yazılmaz.
Süzgeç DL-2'dedir: okuyucu görevleri kimlik sırasıyla öbek öbek okur, süzgeci bu işlevle uygular ve sayfa dolunca durur. MCP sürecindeki `WorkCenterMcpMapper` durum hesaplamaz: alan adlarını araç sözleşmesine, hata kodunu aşağıdaki listeye çevirir.

**Durum.** Sahiplik kuralı yeniden yazılmaz: var olan `ITaskAssignmentResolver` sonucu okunur
(`services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/Services/ITaskAssignmentResolver.cs:44-85`). İlk uyan satır geçerlidir:

| Sıra | Görev | `state` |
|---|---|---|
| 1 | `Done` | `done` |
| 2 | öneri reddedilmiş (DL-4); ya da talep reddedilmiş ve kimseye yönelmemiş | `declined`; DL-4'te `reason_code` |
| 3 | `Cancelled` | `cancelled` |
| 4 | `pendingClaim` | `pool` |
| 5 | `pendingAcceptance`, `pendingOffer` | `pending_acceptance` |
| 6 | geri çekilmiş talep: kimseye yönelmemiş, ret nedeni yok | `pending`; `owner_key` ve `proposed_assignee_key` boş |
| 7 | `Open` · `Planned` · `InProgress` · `Waiting` · `PendingReview` | `pending` · `planned` · `in_progress` · `waiting` · `waiting_for_review` |

**Onay bekleyen öneri ile kabul bekleyen iş (DL-4; MOD-0024-FU03 DL-5'e bağlı).** Ajanın önerisi önce onaycıya gider, onaydan sonra kişiye ya da havuza. İki aşama `state` ile değil, ayrı alanla ayrılır; tablo değişmez:

| Aşama | `state` | `proposal_decision` | Hedef alanı |
|---|---|---|---|
| onaycının kararı bekleniyor (hedef kişi de olsa havuz da olsa) | `pending_acceptance` (sıra 5) | `pending` | `proposed_assignee_key` ya da `pool_key`, `Proposal` içinden |
| onaylandı, kişinin kabulü bekleniyor | `pending_acceptance` (sıra 5) | `approved` | `proposed_assignee_key`, görevden |
| onaylandı, havuzdan alınması bekleniyor | `pool` (sıra 4) | `approved` | `pool_key`, görevden |
| reddedildi | `declined` (sıra 2) | `rejected` | ikisi de boş |

Neden yeni bir `state` değeri değil: DL-1'in durum sözlüğü ve süzgeci değişmez. Ayrıca `ALREADY_DECIDED` kuralı karara bakar; karar kabulden sonra da okunabilir kalır. `Decision` (`Pending`, `Accepted`, `Rejected`) → `proposal_decision` eşlemesi `AgentTaskStateResolver`'dadır.

`priority`: `Low` → `low`, `Medium` → `medium`, `High` → `high`. Tarihler UTC ve ISO 8601'dir.

**Hata kodu.** Platform yanıtındaki gerekçe kodu (`reason_code`) → araç kodu. Eşleme koda bakar, yalnız HTTP durumuna bakmaz: gerekçe kodu olmayan ya da listede bulunmayan 400, 404 ve öteki hatalar `INTERNAL_ERROR` olur; eşleyici kodun adını ve istek numarasını günlüğe yazar.
Girdi hatalarında Platform `data` içinde `field` ve `rule` verir (var olan `Response<T>.FailWithData`); araç onları olduğu gibi aktarır, değeri yinelemez.

| Kaynak | Araç | Dilim |
|---|---|---|
| 400 `AGENT_TASK_ARGUMENT_INVALID` (`page_size`, `id`, tanınmayan sorgu adı; DL-2'de `states`, `changed_since`) | `INVALID_ARGUMENT`; `field`, `rule` | DL-1, DL-2 |
| 400 `AGENT_TASK_CURSOR_INVALID` (bozuk imleç; DL-2'de başka süzgecin imleci) | `INVALID_CURSOR`; `field: cursor` | DL-1, DL-2 |
| MCP sürecinin kendi bulduğu tanınmayan araç alanı ya da yanlış veri türü | `INVALID_ARGUMENT`; Platform çağrılmaz | DL-1 |
| 404 `TASK_NOT_FOUND` | `NOT_FOUND` | DL-1 |
| Platform 403 (izin yok) | `FORBIDDEN` | DL-1 |
| Platform'a ulaşılamadı, süre doldu, 5xx; yanıtta tanınmayan ya da eksik alan | `INTERNAL_ERROR` | DL-1 |
| 503 `AUDIT_UNAVAILABLE` | `AUDIT_UNAVAILABLE` | DL-2 |
| Platform 429 | `RATE_LIMITED`; `rule` beklenecek saniyeyi yazar | DL-2 |
| `TASK_PROPOSAL_DECIDED` | `ALREADY_DECIDED` | DL-5 |
| `TASK_PROPOSAL_TARGET_NOT_ALLOWED` | `TARGET_NOT_ALLOWED` | DL-5 |
| sürüm çakışması | `VERSION_CONFLICT` | DL-5 |
| 409 `TASK_PROPOSAL_PENDING_LIMIT` | `PENDING_LIMIT_REACHED`; `rule` sınırı ve bekleyen sayısını yazar | DL-5 |
| kapalı göreve not ya da kapanış önerisi | `ITEM_CLOSED` | DL-6 |

## 5. Repo Scope

`P` = `services/Diten.Platform/src/Diten.Platform.API`, `A` = `services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks`, `I` = `services/Diten.Platform/src/Diten.Platform.Infrastructure`,
`T` = `services/Diten.Platform/tests/Diten.Platform.Application.Tests`, `M` = `services/Diten.Platform/src/Diten.Platform.McpServer` (yeni), `MT` = `services/Diten.Platform/tests/Diten.Platform.McpServer.Tests` (yeni).

| Dilim | Dosyalar |
|---|---|
| DL-1 MCP süreci | Yeni `M/`: `Diten.Platform.McpServer.csproj` (**iki** paket, §19.1; proje başvurusu yok), `Program.cs`, `appsettings.json`, `McpServerStartupGuard.cs`, `McpRequestGate.cs`, `PlatformAgentWorkClient.cs`, `WorkCenterReadTools.cs`, `WorkCenterMcpMapper.cs`, `WorkCenterMcpModels.cs` · yeni `MT/**` |
| DL-1 Platform ucu | Yeni `P/Controllers/AgentWorkItemsController.cs`, `P/AgentWorkItems/AgentWorkItemsOptions.cs`, `P/AgentWorkItems/AgentWorkItemsGate.cs` · `P/Program.cs` (bir satır) · `P/appsettings.json` (kapalı ayar). `P/Diten.Platform.API.csproj` **değişmez** |
| DL-1 çözüm ve CI | `services/Diten.Platform/Diten.Platform.sln` (iki proje) · `.github/workflows/service-tests.yml` (bir matris satırı) · `.github/ci/service-suites.tsv` (bir satır; yolları `M/**`, `MT/**` ve `services/Diten.Platform/tests/Shared/**`) · `docs/guides/operations/ci-service-tests.md` (bir satır) |
| DL-1 okuma | Yeni `A/Queries/GetAgentTaskPageQuery.cs`, `A/Queries/GetAgentTaskQuery.cs`, `A/Handlers/QueryHandlers/GetAgentTaskPageHandler.cs`, `A/Handlers/QueryHandlers/GetAgentTaskHandler.cs`, `A/Services/AgentTaskStateResolver.cs` · `A/TaskModels.cs` (yalnız yeni DTO'lar ve `AgentTaskReasonCodes`, sona) · yeni `services/Diten.Platform/src/Diten.Platform.Domain/Repositories/IAgentTaskReader.cs` · yeni `I/Persistence/Repositories/AgentTaskReader.cs` · `I/DependencyInjection.cs` (bir satır) |
| DL-1 öteki | yeni `T/AgentWorkItems/**`, `services/Diten.Platform/tests/Shared/AgentWorkItems/*.json` · `T/Authorization/LoginOnlyEndpointGuardTests.cs` (yalnız `ExpectedLoginOnly` listesine `AgentWorkItemsController.Access`) · yeni `scripts/mcp/seed_synthetic_work_items.py`, `scripts/tests/test_seed_synthetic_work_items.py` · yeni `docs/guides/operations/work-center-mcp-test-setup.md` |
| DL-2 | Yeni `P/AgentWorkItems/AgentWorkItemsCallAudit.cs`, `P/AgentWorkItems/AgentWorkItemsRateLimit.cs` · DL-1'in denetleyici, sorgu, işleyici, okuyucu ve DTO dosyaları (süzgeç, değişenleri okuma) · `P/Program.cs` (bir satır) · `P/Security/PeopleSearchRateLimit.cs` (yalnız ortak 429 yanıtına `Retry-After`) · `M/**`, `MT/**`, `T/AgentWorkItems/**`, sözleşme örneği |
| DL-4 | `M/**`, `MT/**`, `P/AgentWorkItems/**`, DL-1'in denetleyici, sorgu, işleyici, okuyucu ve DTO dosyaları · okuma anahtarları (OQ-14, OQ-23): `A/TaskModels.cs` izin sabiti, Platform izin bildirimi, Auth'ta `AgentPermissionCeiling.cs`, `ExplicitGrantOnlyPermissions.cs` ve onları sabitleyen testler · betik, kılavuz · `T/AgentWorkItems/**` |
| DL-5, DL-6 | Yeni `M/WorkCenterProposalTools.cs` · `M/**`, `MT/**` · `P/Controllers/AgentWorkItemsController.cs` (yazma uçları) · `T/AgentWorkItems/**`. Komutlara dokunulmaz |
| DL-3 | `M/**`; yeni `ConnectorTokenValidation.cs`, `ConnectorStatusClient.cs`, `ConnectorServiceTokenProvider.cs` · Platform'da yalnız OQ-25'in cevabının istediği dosyalar · `MT/**`, `T/AgentWorkItems/**`. Tam liste DL-3 sürümünde yazılır |

`P/Security/PlatformAccessPipeline.cs` ve `T/Tasks/PlatformAccessPipelineProgramGuardTests.cs` değişmez. **`LoginOnlyEndpointGuardTests` bilerek değişir:** oturumla yetinen uçların listesi sabittir; `…/access` o listeye gerekçesiyle eklenir, çünkü iş verisi dönmez (§10). Başka uç eklenmez. Yeni test projesi CI matrisine yazılmazsa `CiServiceTestsGuardTests` kırmızı olur (`tests/architecture/TenantArchitecture.ArchitectureTests/CiServiceTestsGuardTests.cs:50`); çözüm dosyası `scripts/run_phase1_gates.sh:273` ile derlenir.

## 6. Protected Paths

**Dokunulmaz** (AC-19 bunu ölçer):

- `.antigravity/**`, `gateway/Diten.ApiGateway/ocelot.json`, `gateway/Diten.ApiGateway/**`
- `services/Diten.AuthService/**` (DL-4'te yalnız OQ-14 ve OQ-23'ün izin verdiği dosyalar), `services/Diten.Platform.Common/**`
- `services/Diten.Platform/src/Diten.Platform.Application/**` — §5'te adı yazılan dosyalar dışında. Var olan komut, sorgu ve okuma kuralı **tüketilir, değişmez**
- `ITaskItemRepository` ve `TaskRepositories.cs`: yeni okuma ayrı arayüzdedir; var olan ekranların sorgusu değişmez
- Platform'un var olan `*.csproj` dosyaları: hiçbirine MCP paketi ya da yeni proje başvurusu eklenmez
- `AGENTS.md`: bu paket port satırı yazmaz (OQ-24)
- `frontend/Diten.Web/**`, Archive, `_Layout.cshtml`, başka domain servisleri

**Dokunulur, ama kod sahibi onayı ister** (`.github/CODEOWNERS`; DL-1'in PR'ı bu onay olmadan birleşmez):

- `.github/workflows/service-tests.yml`, `.github/ci/service-suites.tsv`
- `scripts/tests/test_seed_synthetic_work_items.py`

## 7. Dependencies

| Bağımlılık | Dilim | Durum |
|---|---|---|
| `GetActiveTaskTypesQuery`, `ITaskAssignmentResolver`, geçiş ve kontrol listesi depoları, kiracı kaydı okuması | DL-1 | ana dalda |
| Yeni NuGet paketi `ModelContextProtocol.AspNetCore` 2.4.1 ve `System.Text.Json` 10.0.16 sabitlemesi, **yalnız** `Diten.Platform.McpServer` içinde | DL-1 | OQ-2 kapandı; ölçüm §19.1 |
| Kalıcı port | DL-3 | MOD-0024 ve Auth sahibi canlıdan önce `AGENTS.md` §3 üzerinden verir (OQ-24) |
| Ortak denetim (MOD-0021), `Read` işlemi ve `EventId` alanı | DL-2 | ana dalda (`services/Diten.Platform/src/Diten.Platform.Application/Contracts/Audit/AuditAppendRequest.cs:31-36`) |
| MOD-0024-FU03 DL-1 (departman), DL-4 (ek alanlar), DL-5 (öneri kaydı ve servis hesabı kapısı) | DL-4 | taslak, onaysız, ana dalda yok |
| MOD-0024-FU03 DL-5 | DL-5 | aynı |
| MOD-0024-FU03 DL-8 | DL-6 | aynı |
| MOD-0360-FU04 DL-1 (ajan hesabı, izin sınırı) ve DL-2 (belirteçte hesap türü; ajan kimliği ucu: ajan kodu, birimler, `readScope`) | DL-4, DL-5, DL-6 | taslak, onaysız, ana dalda yok |
| MOD-0360-FU04 DL-3 (bağlantıyı kesme) | DL-3 | aynı |
| MOD-0017-FU02 DL-1 (belirteç, JWKS, durum ucu) ve DL-2 (ajan hesabı) | DL-3 | taslak, onaysız, ana dalda yok |
| MOD-0033-FU02 servis kimliği | DL-3 | altyapı ana dalda; yeni kitleyi ve servis adını MOD-0017-FU02 DL-1 ekler (AK-A7; ad §7.1'de). İstemci kaydı ve kiracı başına servis izni dağıtım ayarıdır |

**Öteki paketlerden istenenler** (bu paket o kuralları yazmaz):

| Paket | İstenen |
|---|---|
| MOD-0024-FU03 (r6, taslak) | **S-K8 için:** ajan başına aynı anda en çok 21 karara bağlanmamış taslak; denetim komuttadır ve eşzamanlı iki öneride de aşılmaz; yalnız kararı `Pending` olan, kapanmamış ve silinmemiş taslak sayılır, yani onay da ret de hemen yer açar; aynı `external_ref`'in yinelenmesi sınıra takılmaz; sayı tek yerde durur · **S-K3 için:** `EvidenceText` zorunlu · bitiş tarihi isteğe bağlı · resmî tarihin durum alanı. **Ayrıca:** ajanın son başlık ve açıklama metni ayrı saklanır · gözden geçireni onaycı onay anında seçer (A-10) · doğrulanmamış resmî tarih SLA başlatmaz · A-6 sorusu S-K1 ile kapanır · not yazmanın `platform.tasks.read` istediği cümlesi OQ-14'e göre düzelir |
| MOD-0017-FU02 | dört kapsam adı (OQ-12) · **OQ-14 kabul edildi (2026-12-29):** bağlantı verilirken ve yenilenirken aranan izin ajan hesabında `platform.tasks.read` yerine `platform.tasks.agent.read` olur; yoksa dar anahtarlı ajan hiç bağlanamaz · OQ-25 kabul edilirse belirteç değişimi (§7.1) |

MOD-0360-FU04 (r10, taslak) bu paketten iki şey ister; ikisi de buradadır: `ReadScope` süzme kuralı (§10, AC-56) ve bağlayıcının dar okuma anahtarı (OQ-14). İkinci anahtar (OQ-23) da orada
adıyla yazılıdır. Ortak sahip kararları iki pakette aynıdır: SK-16 = S-K1, SK-18 = S-K10, SK-19 = S-K11, SK-20 = S-K12.

**Ekran tarafının işi (S-K11).** Bu paket ekranı değiştirmez: `ReadScope`'u yalnız kendi araçlarında uygular. Bugün ekranda görev okuma anahtarı olan ajan, görev ekranlarının kendi kuralıyla okur (`services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/Services/TaskReadAccessPolicy.cs:160-240`).
Ajan için iki şey **MOD-0024'te ayrı bir iştir**: `ReadScope`'un görev ekranlarında da uygulanması (S-K11) ve "İşlerim" listesinin (`GET api/v1/work-items/mine`) ajan için sınırlanması (S-K10, KR-9). Öneri: yeni ve dar bir MOD-0024 takip paketi (numarası açılırken kimlik ön kontrolüyle verilir), iki dilim. Liste sınırı bu paketi beklemez; yalnız belirteçteki hesap türünü ister (MOD-0360-FU04 DL-2) ve önce gidebilir. Ekran kapsamı bu paketin DL-4'ünden sonradır: kapsamı aynı yerden hesaplar, ikinci bir kural yazmaz.
MOD-0024-FU03'e eklenmesi önerilmez: o paket öneri kaydıdır ve onayı gecikirdi. **Kapı:** liste sınırlanmadan canlıda hiçbir ajana ekran girişi açılmaz; ekran kapsamı hazır olmadan hiçbir ortamda `platform.tasks.read` verilmez. Kapıları MOD-0360-FU04 taşır (ekranda görev okuma onun DL-6'sıdır).

### 7.1 MOD-0017-FU02 ile sınır (DL-3)

Belirtecin alanları **MOD-0017-FU02 §8.1**'de, durum ucunun gövdesi ve yanıtları **§8.2**'dedir; burada yinelenmez. İki paket ayrışırsa DL-3 başlamaz. Aşağısı **MCP sürecinin** davranışıdır: dışarıdan gelen belirteci o karşılar.

> **DL-3 sürümünde yazılacak yer (OQ-25).** Belirtecin kitlesi MCP adresidir ve başka uca iletilmez; MCP süreci Platform'u bu yüzden başka bir belirteçle çağırır. DL-1 ve DL-2'de soru yoktur: token Diten'in kendi oturum token'ıdır ve süreç yalnız yerel adrestedir.
> **Öneri (karar değildir; MOD-0017-FU02 AK-A10 ile aynı soru ve aynı metin):** Auth, geçerli bağlayıcı belirtecini **yalnız Platform için geçerli** ve çok kısa ömürlü (öneri: en çok 60 saniye) bir belirteçle değiştirir. Auth tarafı o paketin koşullu DL-5'idir ve bu paketin DL-3'ünden önce gelir.
> **Platform tarafında da küçük bir değişiklik vardır:** "yalnız Platform" olması için Platform'un ayrı bir kitleyi tanıması gerekir. Bu değişiklik bu paketin DL-3'ündedir. Kabul edilirse DL-3 sürümü şunları kural ve ölçüt olarak yazar:
>
> 1. Değiştirilen belirteç ek yetki vermez: verilen kapsamlar ile ajanın izin listesinin kesişimidir ve yalnız bağlayıcının anahtarlarını taşır (`platform.tasks.agent.read`, verilmişse `platform.tasks.agent.read-text` ve öneri anahtarı).
> 2. Yalnız `api/v1/agent-work-items` uçlarında geçer; Platform'un öteki uçları ve öteki servisler onu reddeder. Yeni kitlenin ve bu denetimin dosyaları DL-3 sürümünde sayılır.
> 3. `client_id`, `grant_id`, `jti` ve `account_kind` alanlarını taşır; çağrı kaydı (§21) onları buradan alır.
> 4. MCP süreci değişimi Auth'tan **kendi servis kimliğiyle** ister (MOD-0033-FU02) ve bağlayıcı belirtecini birlikte sunar; biri eksikse belirteç verilmez.
> 5. **Platform tarafının canlı açılış koşulu:** bugün uçlar `Development` ve `Test` dışında kapalıdır. Canlıda yalnız DL-3 ayarlarının tamamı doluyken açılır ve yalnız değiştirilmiş belirteci kabul eder; uydurma kiracı koşulu OQ-9'un cevabıyla, yerel adres koşulu iki sürecin yerleşimine göre o sürümde yeniden yazılır.

- **Alanlar.** `iss`, `aud` (MCP adresi, `/mcp` dahil tam) ve `exp` denetlenir. `actor_type` `tenant_user` değilse 403; `grant_id` yoksa 401 ve durum ucu çağrılmaz. Belirteçte rol ya da izin gelirse yok sayılır. Belirteç başka uca iletilmez.
- **Hesap türü yalnız daraltır:** MOD-0017-FU02 hem insan hem ajan hesabının bağlanmasını tanımlar; `/mcp` yalnız ajanı kabul eder. `account_kind` `Service` değilse 403 `AGENT_ACCOUNT_REQUIRED`. Tür tek başına yetki vermez.
- **Kapsam.** Araç listesi belirtecin kapsamlarına göre daralır; kapsamı olmayan araç listede görünmez, çağrılırsa 403 `insufficient_scope`.
- **İmza.** Yalnız RS256; anahtar `kid` ile JWKS'ten seçilir. JWKS **iç Auth adresinden** okunur: sürecin `AuthService:BaseUrl` ayarı + `/api/auth/connector/jwks`; adres
  belirteçten ya da Gateway'den alınmaz. Liste en geç 12 saatte bir ve tanınmayan `kid` gelince (en çok 5 dakikada bir) tazelenir. Okunan listede `kid` yoksa 401; **`kid` tanınmıyor ve liste okunamıyorsa 503**.
  Sızan anahtarın acil çıkarılmasında yalnız MCP süreci yeniden başlatılır.
- **Durum sorusu.** İstek kapısı her `/mcp` isteğinde bir kez sorar; yanıt saklanmaz. Kesme ve izin değişikliği bir sonraki çağrıda etkilidir. Uçtan gelen izinlerin Platform'a nasıl ulaşacağı OQ-25'tedir. Değişim ile durum sorusunun tek çağrıda birleşip birleşmeyeceği DL-3 sürümünde karşılaştırılır.

| Durum ucu | MCP süreci |
|---|---|
| açık + izin listesi | çağrı sürer; araca izin yoksa `FORBIDDEN` |
| kapalı (hesap, kiracı, istemci, parola, kesilen **ya da süresi dolan** bağlantı, uyuşmayan alan) | 401 |
| 400, 401, 403, 404, 5xx, bağlantı hatası, okunamayan yanıt, 3 saniyenin dolması | 503; hiçbir sorgu ya da komut çalışmaz |
| servis belirteci alınamıyor | 503 |

- **Servis kimliği:** uç yalnız MOD-0033-FU02'nin servis belirteciyle çağrılır (kitle `TRUSTED_CONNECTOR_STATUS_CONSUMER`; çağıran, MCP sürecinin **kendi** servis kimliğidir; Platform'unki değildir. Servis adı `Diten.Platform.McpServer`'dır; öneridir, Auth sahibinin MOD-0017-FU02 AK-A7 cevabını bekler). Ortak iç anahtar kullanılmaz. Belirteç yalnız **aynı kiracı** için, ömrü içinde yeniden kullanılır ve
  günlüğe yazılmaz. 3 saniye servis belirtecini almayı da kapsar; yeniden deneme yoktur. Örnek: `services/Diten.MdmService/src/Diten.MdmService.Infrastructure/Audit/AuthTrustedSourceAuditServiceIdentityProvider.cs`.

## 8. Runtime Constraints

- **İki süreç.** İstemci → MCP süreci (`/mcp`) → Platform (`api/v1/agent-work-items`). DL-3'e kadar üçü de **aynı makinededir**; Gateway rotası yoktur.
- **Port (karar, OQ-24): ilk dilim kalıcı port almaz.** Port tablosunun tek kaynağı `AGENTS.md` §3'tür; bu paket oraya satır, koda ya da ayar dosyasına numara yazmaz. Portu çalıştıran verir: `McpServer:ListenPort`. `0` verilirse işletim sistemi boş port seçer ve süreç
  gerçek adresi açılışta yazar. Ayar boşsa süreç başlamaz: aksi hâlde Kestrel'in varsayılanı 5000 olurdu ve o Gateway'indir. Kalıcı portu canlıdan önce MOD-0024 ve Auth sahibi verir.
- **Yalnız yerel adres.** Süreç kodda yalnız `127.0.0.1`'i dinler. Başka adres yolu açık bırakılmaz: `ASPNETCORE_URLS` / `HTTP_PORTS` / `HTTPS_PORTS` ya da `Kestrel:Endpoints` doluysa, IIS altında çalışıyorsa ya da `PlatformBaseUrl` boşsa veya yerel değilse süreç başlamaz ve nedeni yazar. `Forwarded` ya da `X-Forwarded-For` taşıyan istek 403 alır.
- **Ortam.** MCP süreci yalnız `Development` ya da `Test` adıyla başlar; ad verilmemişse .NET onu `Production` sayar ve süreç başlamaz. Platform'da uçlar aynı iki ortam dışında, ayar kapalıyken, kiracı listesi boşken ya da listede boş kimlik varken **kapalıdır (404)**. Yanlış ayar Platform'un açılışını **durdurmaz**:
  tek bir uyarı satırı yazılır. Neden: deneme ayarı canlı Platform'u düşürmemelidir.
- **Platform kapısında yerel adres (CT kararı).** Kapı, bağlantının uzak adresi yerel değilse ya da bilinmiyorsa, **ya da** istek vekil başlığı (`Forwarded`, `X-Forwarded-For`) taşıyorsa 403 `LOCAL_ONLY` verir. İki yol vardı: koşulu koymak ya da KR-6'yı yalnız MCP sürecine daraltmak. Koşul seçildi: Platform'un dinlediği adres bu paketin denetiminde
  değildir, ölçülen kural yazılı niyetten sağlamdır ve maliyeti bir denetimle bir ölçüttür (AC-68). DL-3'te yeniden yazılır (§7.1).
- **Taşıma:** Streamable HTTP, durumsuz. Yalnız `POST`; `GET` 405. Süreç oturum tutmaz, istemciye kendiliğinden ileti göndermez.
- **Başlık bütçesi.** Bugünkü erişim token'ı izin sayısıyla büyür; Platform bu yüzden sınırı 64 KB'ye çıkardı (`services/Diten.Platform/src/Diten.Platform.API/Program.cs:46-57`). MCP süreci de aynı sınırı kurar; kurmazsa geniş yetkili kullanıcı 431 alır.
- **Platform çağrısı.** `Authorization` başlığı olduğu gibi, yalnız `PlatformBaseUrl`'e gider; yönlendirme izlenmez; süre 10 saniyedir; yeniden deneme yoktur. `X-Tenant-Id` hiçbir zaman gönderilmez. İstek numarası iletilir. **Kimlik isteğe aittir:** token her giden iletiye tek tek yazılır, paylaşılan istemcinin varsayılan başlıklarına yazılmaz; ne token ne `…/access` yanıtı istekten sonra saklanır.
- **Arka plan işi yok.** MCP sürecinde `Diten.*` başvurusu, veritabanı, kuyruk ve zamanlayıcı bulunmaz; Platform'un kayıt kuyruğu işçileri ikinci kez çalışmaz (§19.1).
- **Uydurma kiracı kanıtı** (Platform'daki kapıda). Kiracı listesi yetmez: listeye yanlış kimlik yazılabilir. Kapı kiracı kaydını okur ve kodun `MCPDMO` + dört rakam olmasını ister; değilse,
  kiracı yoksa ya da etkin değilse 403, kayıt okunamazsa 503. Neden kod alanı:
  - Kiracı açılırken adın ilk altı harfinden üretilir (`services/Diten.Platform/src/Diten.Platform.Application/Features/Tenants/Handlers/RegisterTenantCommandHandler.cs:429-471`); adı "MCPDMO" ile
    başlayan kiracı işareti kendiliğinden alır. Yeni alan, yeni yazma yolu ve göç gerekmez.
  - **Sonradan değişmez** (`services/Diten.Platform/src/Diten.Platform.Domain/Entities/Tenant.cs:9`, `init`): verisi olan bir kiracı ürün ekranından uydurma kiracıya çevrilemez.
  - Kiracı türü (`Demo`) ve ortam metni seçilmedi: ikisi de var olan kiracıda sonradan değiştirilebilir.
  - **Kalan risk:** birinin bu kiracıya sonradan gerçek veri yüklemesini kod engellemez. Kuralı kurulum kılavuzu yazar, denetleyen OQ-3'tedir.
- **DL-3'e kadar token** çağıranın bugünkü Diten erişim token'ıdır. Yalnız uydurma test kullanıcısının token'ı kullanılır; MCP süreci onu saklamaz ve yazmaz. **Hiçbir dosyada token bulunmaz:** istemci ayarına yalnız ortam değişkeninin **adı** yazılır (`Bearer ${DEGISKEN}` biçiminde), değeri yazılmaz. Ömrü Auth ayarındadır (`services/Diten.AuthService/src/Diten.AuthService.Api/appsettings.json:49`, 120 dakika); yenileme elle yapılır.
- **Sayfalama (DL-1).** Sıra görev kimliğine göredir: anlam taşımaz ama sabittir, sayfa arasında kalem atlamaz. İmleci Platform üretir; aynı kalem ve süzgeç için hep aynı değerdir (örnek dosyalar buna dayanır). DL-2'den sonra süzgecin, DL-4'ten sonra görme kapsamının özetini de taşır; biri değişirse `INVALID_CURSOR`.
- **"Şu andan beri değişenler" (DL-2).** Neden DL-1'de değil: çok kaynaklı zaman karşılaştırması DL-1'in en çok test isteyen parçasıydı ve az kalemli ilk denemede gerekmez.
  - `changed_since` sınırı içerir; istemci sonraki çağrıda bir önceki yanıtın `as_of` değerini gönderir. Sınırdaki kalem iki kez gelebilir ama kaybolmaz.
  - Üç kaynağa bakılır: görev, kontrol listesi, alt görevler. **Her birinde etkin zaman = değişme zamanı, o boşsa açılış zamanı.** Yeni kaydın değişme zamanı üçünde de boştur
    (`services/Diten.Platform.Common/src/Diten.Platform.Common/Persistence/BaseEntity.cs:9`); yalnız görevde uygulansa ilk eklenen kontrol adımı ve yeni alt görev görünmezdi. Kontrol listesi yazımı görevin zamanını **ilerletmez**
    (`services/Diten.Platform/src/Diten.Platform.Infrastructure/Persistence/Repositories/TaskRepositories.cs:757-772`).
  - **Silinen alt görev** de sayılır: silme, alt görevin kendi zamanını yazar (`services/Diten.Platform/src/Diten.Platform.Infrastructure/Persistence/Repositories/TaskRepositories.cs:196-210`); okuyucu bu tek hesapta silinmiş alt görevleri de okur, kiracı koşulu kalır.
  - Tarih veritabanında dizi olarak durur; karşılaştırma var olan örnekteki gibi UTC'ye çevrilerek yapılır (`services/Diten.Platform/src/Diten.Platform.Infrastructure/Persistence/Repositories/MeetingRepositories.cs:204-235`).
  - **Bilinen sınır:** silinen ya da kapsamdan çıkan görev listeden sessizce düşer, "silindi" diye gelmez; görme kapsamı genişleyince eski işler değişmiş sayılmaz. İkisinde de istemci listeyi `changed_since` olmadan baştan okur. DL-4'te yeni yorum da kalemi değişmiş **saymaz**: sayılsaydı metin anahtarı olmayan ajan yorum yazıldığını öğrenirdi; istemci yorumları `workitem_get` ile okur.
- **İndeks:** var olan `TenantId + CreatedByUserId` ve `TenantId + OrganizationUnitId` indeksleri kullanılır (`services/Diten.Platform/src/Diten.Platform.Infrastructure/Persistence/Schema/PlatformSchemaManifest.WorkflowWorkCenter.cs:273-286`); yenisi gerekmez.
- **Uzak modül çağrısı yok.** Okuma yalnız Platform'un görev deposundan gelir; çağıranın token'ı hiçbir modüle iletilmez.
- **Boyut:** istek gövdesi en çok 64 KB; araç sonucunun tamamı (metin ve yapısal kısım birlikte) 20.000 karakterin altında. `page_size` üst sınırdır, söz değildir: bütün alanları dolu, 200 karakter başlıklı 25 kalem yaklaşık 21.000 karakterdir ve **sığmaz**. Boyutu MCP süreci ölçer, çünkü son biçimi o yazar: Platform her kalemle birlikte "bundan sonrası" imlecini verir; süreç sığmayan son kalemleri bırakır ve kalan son kalemin imlecini `next_cursor` yapar. Sessizce kesmez.
- Yanıt metni Türkçe harfleri kaçışsız yazar (SDK varsayılanı her birini altı karaktere çıkarıyor, §19.1).
- Hız sınırı Platform'da, üç okuma ucunun toplamı üzerinden, kiracı + kullanıcı başınadır ve bellektedir (`…/access` sayılmaz): birden çok Platform örneği varsa sınır örnek başınadır. Bekleyen taslak sınırı (S-K8) bu değildir; onu MOD-0024-FU03 komutu uygular, böylece öneri hangi yoldan gelirse gelsin sayılır. Reddedildikçe yeni öneri gönderen ajana karşı **ek sınır yoktur** (S-K8 sonucu). Durum ölçülebilir: açılan öneriler ve sınıra takılanlar çağrı kaydındaki araç adı ve sonuç kodundan, insanın retleri MOD-0024-FU03'ün `proposalRejected` olayından sayılır (§21).

## 9. Layout & Shell Contract

`shell: none`. Razor görünümü ve `Layout` satırı yok; ekran değişmez.

## 10. Backend File Convention

**Platform** tarafı var olan düzene uyar. Yeni sorgular Golden Reference düzenindedir: `Queries/` altında `sealed record`, `Handlers/QueryHandlers/` altında `Query` eki taşımayan `sealed class`, DTO var olan `TaskModels.cs` içinde. Yeni komut olmadığı için `Commands/`,
`Handlers/CommandHandlers/` ve `Validators/` klasörlerine dosya eklenmez. Denetleyici ince kalır: girdiyi çözer, `IMediator` ile gönderir. `id` ve `page_size` değerlerini metin olarak alıp kendisi çözer: yol kısıtına ya da otomatik bağlamaya bırakılsaydı hata yanıtı gerekçe kodu taşımazdı (§4). **MCP süreci** ayrı projedir; içinde CQRS yoktur, çünkü iş kuralı yoktur.

```text
services/Diten.Platform/src/
├── Diten.Platform.McpServer/                  (yeni proje; Platform'a başvurmaz, Platform da ona başvurmaz)
│   ├── Diten.Platform.McpServer.csproj, Program.cs, appsettings.json
│   ├── McpServerStartupGuard.cs, McpRequestGate.cs
│   ├── PlatformAgentWorkClient.cs             (Platform'u çağıran tek sınıf)
│   ├── WorkCenterReadTools.cs, WorkCenterMcpMapper.cs, WorkCenterMcpModels.cs
│   └── WorkCenterProposalTools.cs             (DL-5, DL-6)
├── Diten.Platform.API/
│   ├── Controllers/AgentWorkItemsController.cs
│   └── AgentWorkItems/AgentWorkItemsOptions.cs, AgentWorkItemsGate.cs
│                      AgentWorkItemsCallAudit.cs, AgentWorkItemsRateLimit.cs   (DL-2)
└── Diten.Platform.Application/Features/Tasks/
    ├── Queries/GetAgentTaskPageQuery.cs, GetAgentTaskQuery.cs
    ├── Handlers/QueryHandlers/GetAgentTaskPageHandler.cs, GetAgentTaskHandler.cs
    └── Services/AgentTaskStateResolver.cs
```

**Sözleşme.** İki proje birbirinin tipini görmez. Aralarındaki sözleşmenin **istek ve yanıt** yarısı tek yerde durur (`tests/Shared/AgentWorkItems/*.json`). Her örnek dört şey taşır: yöntem, yol, sorgu adları ve değerleri, yanıt (durum kodu ve gövde).

- **Değerler varsayılan değildir:** ör. `page_size` 7 ve dolu bir `cursor`; DL-2'de ayrıca `states` ve `changed_since`. Varsayılan değerle yazılan örnek, sessizce düşen bir sorgu adını göstermez.
- **Platform testi** örnekteki isteği gerçek uca gönderir ve yanıtını örnekle karşılaştırır. **MCP testi** aracı çağırır, sürecin gönderdiği isteği aynı örnekle karşılaştırır ve örnekteki yanıtı okur.
- **Hata gövdeleri de örnektir:** 400 (iki gerekçe kodu), 403 (izin yok; `TENANT_NOT_ALLOWED`), 404 `TASK_NOT_FOUND` ve `…/access` için 503; DL-2'de 429 ve `AUDIT_UNAVAILABLE`.
- **Tanınmayan ya da eksik alan hatadır, sessizce geçilmez.** Platform ucu tanımadığı sorgu adını 400 ile reddeder; MCP süreci yanıtta tanımadığı ya da bulamadığı alanda `INTERNAL_ERROR` döner ve alanın adını günlüğe yazar. İki taraf bu yüzden birlikte güncellenir.

**Okuma kuralı tek yerdedir** (`AgentTaskReader`). Ortak kısım: `TenantRepository` süzgeci + üst görevi yok + silinmemiş; bitmiş ve iptal edilmiş işler dahildir. Üstüne görme kapsamı gelir:

| Kapsam | Süzgeç | Dilim |
|---|---|---|
| kendi önerileri | `CreatedByUserId` = çağıran | DL-1 |
| birimin işleri | yukarıdaki **ya da** `OrganizationUnitId` ajanın birimlerinden birinde veya onun altında | DL-4 |

- **Kapsamı kim söyler:** DL-1 ve DL-2'de hep dar kapsamdır; ajan kimliği yoktur. DL-4'te Auth'un ajan kimliği ucu (`readScope`, `proposalUnitIds`; anlamı ve varsayılanı MOD-0360-FU04'ündür). "Birim"in tanımı S-K1'dedir. İşleyici her çağrıda sorar, saklamaz; ayar
  değişikliği bir sonraki çağrıda geçerlidir. Uç cevap vermezse sorgu çalışmaz, dar kapsama **düşülmez**: istemci eksik listeyi tam sanmasın.
- **Alt birimler** Platform'un birim ağacından açılır; yöntem var olan örnekteki gibidir, döngü korumalıdır (`services/Diten.Platform/src/Diten.Platform.Application/Authorization/OrgDataScopeResolver.cs:158-174`). Bulunamayan ya da başka kiracıdaki birim kimliği hiçbir iş açmaz.
- **`own_only`** yalnız daraltır: geniş kapsamlı ajan da yalnız kendi önerilerini isteyebilir; `workitem_add_note` bunu hep kullanır.
- **Alt görev** kendi başına listelenmez, üst görevde sayılır; kimliğiyle sorulursa `NOT_FOUND`.
- Geniş kapsam yalnız **okumadır**: not, düzeltme ve kapanış önerisi ajanın kendi önerileriyle sınırlı kalır.

**İki kapı, tek karar yeri.** Kararı Platform verir; MCP süreci yalnız taşımayı korur ve Platform'a sorar. MCP sütununda ilk uyan satır geçerlidir. Platform'un sırası: kimlik ve kiracı ara katmanı → kapı (kapalı mı → yerel mi → kiracı) → izin.

| Durum | MCP süreci | Platform (uç doğrudan çağrılsa da) |
|---|---|---|
| `Authorization` yok | 401, `WWW-Authenticate: Bearer`; Platform çağrılmaz | 401; varsayılan kiracı kapalıysa 400 |
| `X-Tenant-Id` başlığı var | 400 `TENANT_HEADER_NOT_ALLOWED`; Platform çağrılmaz | — |
| vekil başlığı var; Platform'da ayrıca uzak adres yerel değil ya da bilinmiyor | 403 `LOCAL_ONLY` | kapı: 403 `LOCAL_ONLY` |
| token geçersiz ya da süresi dolmuş | 401, `WWW-Authenticate: Bearer` | varsayılan kiracı açıkken 401; kapalıyken (`Test` ortamında hep kapalıdır) kiracı ara katmanı 400 verir |
| aktör `tenant_user` değil | 403 `ACCESS_DENIED` | bugünkü kiracı ara katmanı 403 verir (`services/Diten.Platform.Common/src/Diten.Platform.Common/Tenancy/TenantResolutionMiddleware.cs`); kural yinelenmez |
| geçerli token'da kiracı yok | varsayılan kiracı açıkken 403 `TENANT_NOT_ALLOWED`, kapalıyken 401 | açıkken kapı 403 `TENANT_NOT_ALLOWED` verir, çünkü kiracıyı **token alanından** okur; kapalıyken ara katman 400 verir |
| kiracı listede değil ya da uydurma işareti yok | 403 `TENANT_NOT_ALLOWED` | kapı |
| kiracı kaydı okunamıyor | 503 `TENANT_LOOKUP_UNAVAILABLE` | kapı |
| uçlar kapalı | 404 | kapı |
| Platform'a ulaşılamıyor, 10 saniye doldu; ya da `…/access` yukarıda olmayan bir kod (başka 2xx, 3xx, 429, 5xx) veya okunamayan bir gövde verdi | 503 `PLATFORM_UNAVAILABLE` | — |

- **Yalnız 200 olumludur.** MCP süreci `…/access`'in 200 dışındaki **her** yanıtını ret sayar; 400'ü 401'e çevirir, çünkü o uçta 400 "token doğrulanmış bir kiracı göstermiyor" demektir (süreç başka bir girdi göndermez).
- **Her `/mcp` isteği** (araç listesi ve el sıkışma dahil) önce `GET …/access` sorusunu sorar; olumsuz yanıt gerçek HTTP durum koduyla döner. Yanıt saklanmaz. Kural yolun her biçiminde geçerlidir (`/mcp`, `/MCP`, `/mcp/`, `/mcp/x`).
- **`…/access`** yalnız oturum ister ve `[LoginOnly]` gerekçesiyle işaretlidir; sözleşme sürümünü ve ortam adını döner, iş verisi dönmez.
- **Platform kapısı** denetleyicinin tamamına konan bir yetki süzgecidir ve izin sorusundan önce çalışır: uçlar kapalıyken izni olmayan çağıran da 404 alır, 403 almaz. MCP süreci atlanıp uç doğrudan çağrılsa da kural aynıdır: çağıran kendi token'ıyla yalnız kendi açtığı işi okur.
- Gateway'de bu yola uyan rota yoktur (ölçüldü: var olan rotalar `api/v1/tasks` ve `api/v1/work-items` altındadır); uçlara dışarıdan erişilemez.

## 11. Frontend File Contract

Frontend dosyası yok.

## 12. Validation Rules

Araç hatası MCP araç hatasıdır (`isError: true`) ve `{ code, message, field, rule }` taşır; `field` ve `rule` hatalı alanı ve kuralı adlandırır, değeri yinelemez. Kimlik ve istek hataları HTTP düzeyindedir.

| Girdi | Kural | Hata |
|---|---|---|
| tanınmayan araç alanı (`tenant_id`, `user_id` dahil) | reddedilir. SDK bunu kendiliğinden **sessizce yok sayar** (§19.1); denetimi biz yazarız | `INVALID_ARGUMENT` |
| `states` (DL-2) | §4 değerleri; boş liste hatadır | `INVALID_ARGUMENT` |
| `changed_since` | saat dilimli ISO 8601 an; gelecekte olamaz | `INVALID_ARGUMENT` |
| `page_size` | 1–25, varsayılan 25 | `INVALID_ARGUMENT` |
| `cursor` | bu aracın verdiği imleç; başka süzgeç ya da kapsamla kullanılamaz | `INVALID_CURSOR` |
| `id` | GUID | `INVALID_ARGUMENT` |
| `workitem_get` girdisi (DL-4) | `id` ile `external_ref`'ten tam biri | `INVALID_ARGUMENT` |
| `external_ref` (DL-4, DL-5) | `<ajan kodu>:<iş no>`; ön ek çağıran ajanın Auth'taki kodu | `INVALID_ARGUMENT` |
| öneri alanları (DL-5) | zorunluluk ve uzunluk MOD-0024-FU03 §12'nindir; araç yalnız alanın tanındığını denetler | FU03 kodu → §4 |
| `text`, `reason` (DL-6) | boş olamaz; uzunluk sahibinin kuralı | `INVALID_ARGUMENT` |
| gövde | 64 KB'den büyük → 413; JSON dizisi (toplu istek) → 400 | HTTP |
| değerlerin kuralı (`page_size`, `cursor`, `id`; DL-2'de `states`, `changed_since`) | Platform ucunda; araç yalnız tanınmayan alanı ve veri türünü denetler | Platform kodu → §4 |
| Platform ucunda tanınmayan sorgu adı | reddedilir | 400 `AGENT_TASK_ARGUMENT_INVALID` |
| `Origin` başlığı | varsa 403: istemci tarayıcı değildir | HTTP |

## 13. Failure Path to Verify

- **Token yok, süresi dolmuş ya da imzası bozuk** — istemci 401 ve `WWW-Authenticate: Bearer` alır; hiçbir sorgu çalışmaz.
- **Listede olmayan ya da uydurma işareti olmayan kiracı, yönetici ya da aktörsüz token, yerel olmayan bağlantı** — 403.
- **Kiracı kaydı okunamaz** — 503; hiçbir sorgu çalışmaz.
- **İki kullanıcı aynı anda çağırır** — her Platform çağrısı kendi isteğinin token'ını taşır; yanıtlar karışmaz.
- **İki süreç farklı sürümde** — tanınmayan ya da eksik alan `INTERNAL_ERROR`; eksik veri tam sanılmaz.
- **İzin anahtarı yok** — uç 403 verir, araç `FORBIDDEN` döner; ne sorgu ne komut gönderilir.
- **Platform kapalı ya da yanıt vermiyor** — 503; istemciye iç adres ve hata ayrıntısı gitmez. MCP süreci ayakta kalır, Platform dönünce çalışır.
- **Olmayan, görme kapsamı dışındaki, alt görev olan ve başka kiracıdaki görev** — bayt bayt aynı `NOT_FOUND`; çağıran görevi ekranda okuyabilse bile.
- **Ajan kimliği okunamıyor (DL-4)** — okuma `AGENT_IDENTITY_UNAVAILABLE`; dar listeye düşülmez.
- **İnsan başlığı ya da açıklamayı değiştirdi** — insanın metni dönmez; `edited_by_person: true`.
- **Beklenmeyen hata** — `INTERNAL_ERROR` ve istek numarası; hata ayrıntısı istemciye gitmez.
- **Açıklamada talimat benzeri metin** — olduğu gibi veri alanında döner; sunucu davranışı değişmez.
- **Kayıt yazılamaz (DL-2)** — okuma sonucu **verilmez**, `AUDIT_UNAVAILABLE`. Yalnız `Queued` başarıdır. Yazma aracında kayıt komuttan **önce** niyet olarak yazılır; yazılamazsa komut hiç gönderilmez.
- **Bir dakikada 61. okuma (DL-2)** — araç `RATE_LIMITED`; Platform ucu 429 ve `Retry-After`; başka kullanıcı etkilenmez.
- **Aynı öneri iki kez ya da aynı anda gönderildi (DL-5)** — tek görev; ikinci yanıt ilk önerinin kimliğini ve `created: false` taşır.
- **21 taslak karar beklerken 22. öneri (DL-5)** — `PENDING_LIMIT_REACHED`; görev açılmaz ve sıraya alınmaz. Onaycı bir taslağı onaylayınca ya da reddedince yeni öneri hemen açılır; işi yapacak kişinin kabulü beklenmez. Eşzamanlı iki öneride de sınır aşılmaz.
- **Metin okuma anahtarı yok (DL-4)** — okuma çalışır; açıklama ve yorum `null`, `text_access: title_only`. İstemci boş metni "yorum yok" sanmaz.
- **Karardan sonra düzeltme (DL-5)** — `ALREADY_DECIDED`; görev değişmez.
- **Aynı notun yinelenmesi (DL-6)** — ikinci not açılır; aracın işareti "tekrarlanamaz"dır, istemci kendiliğinden yinelemez.
- **Ajan hesabı kapandı ya da bağlantı kesildi (DL-3)** — bir sonraki çağrı 401. Auth 3 saniyede cevap vermezse 503.
- **Eşzamanlılık** — okuma sırasında değişen kalem sonraki `changed_since` çağrısında yeniden gelir.

## 14. Authorization Convention

- **İzin tek yerde, Platform ucunda sorulur:** her iş verisi ucu `[HasPermission]` taşır; değerlendirici bugünkü `PermissionClaimEvaluator`'dır. MCP sürecinde ikinci bir izin kuralı yazılmaz. Uçlar denetleyici olduğu için `LoginOnlyEndpointGuardTests` onları görür.
- Kapısı ya da izni olmayan uç testi kırar (AC-35).
- Aktör yalnız `tenant_user`; kuralı bugünkü kiracı ara katmanı uygular.
- MCP süreci token'ın imzasını doğrulamaz ve imza anahtarı taşımaz; doğrulayan yalnız Platform'dur.
- **İzin yetmez:** okuma ayrıca görme kapsamına, yazma ayrıca MOD-0024-FU03 §14'teki servis hesabı kapısına bağlıdır. İkisi birbirinin yerine geçmez.
- **Ajanın okuma anahtarı (DL-4, OQ-14):** `platform.tasks.agent.read`: yalnız bu paketin iki sorgusunu açar, ajan izin sınırına girer, yalnız açıkça verilir. Hangi işlerin döneceğini anahtar değil `ReadScope` belirler; ad bu yüzden
  "öneri" sözcüğü taşımaz. `platform.tasks.read` bağlayıcı araçları için gereğinden geniştir; ajana ekran için ayrıca verilebilir
  (S-K5; koşulu S-K11), ama bu araçları açmaz.
- **Metin okuma anahtarı (DL-4, OQ-23):** öneri `platform.tasks.agent.read-text`: birincinin **üstüne** verilir, aynı kurallara bağlıdır (ajan izin sınırı, yalnız açık verme). Ayrı anahtar seçildi, çünkü sahibin istediği ayrım yetkidir; `ReadScope`'a
  üçüncü bir değer koymak "hangi işler" ile "işin nesi" sorularını karıştırırdı. Yeni OAuth kapsamı gerekmez: `workitems.read` yeter, metni anahtar açar.
- **Yazma uçları insan hesabına kapalıdır** (`FORBIDDEN`): insan ekrandan yazar.
- **DL-3:** kitle, kapsam, hesap türü ve durum ucu her çağrıda denetlenir (§7.1). Kapsam yalnız **daraltır**: hesabın yetkisi yoksa kapsam vermez.

## 15. Gateway / API Routing Decision

DL-1, DL-2, DL-4, DL-5 ve DL-6: Gateway değişikliği **yok**, integration-agent görevi yok. Ne `/mcp` ne `api/v1/agent-work-items` Gateway'den erişilebilir; bu istenen durumdur.

DL-3: dış istek Gateway'den geçmeyecekse Gateway'in oturum iptali denetiminden de geçmez. Bu yüzden hesap ve bağlantı durumu MCP sürecinde her çağrıda Auth'a sorulur (§7.1). Dışarıya yalnız MCP süreci açılır; Platform'un hiçbir yolu açılmaz. Dış yolun
kendisi OQ-6'dır; rota gerekirse yalnız integration-agent yazar.

## 16. Acceptance Criteria

Numaralar r4'tekiyle aynıdır. AC-7, AC-8, AC-10, AC-29, AC-36, AC-37 ve AC-38 kalktı (araçları ya da uzak çağrısı kalktı); numaraları yeniden kullanılmaz. AC-41 … AC-54 r5'te, AC-55 … AC-60 r6'da, AC-61 ve AC-62 r8'de, AC-63 … AC-66 r9'da, AC-67 ve AC-68 r10'da eklendi; AC-42 DL-2'ye taşındı. Ölçüldüğü yer: **[P]** Platform ucu, **[M]** MCP süreci.

**DL-1**

- [ ] AC-1 (zorunlu) — [P] Ayar yokken ya da kapalıyken `api/v1/agent-work-items` altındaki dört uç, izni olan geçerli token'la da **izni olmayan** geçerli token'la da 404 döner ve hiçbir sorgu gitmez. [M] Bu durumda `/mcp` 404 döner.
- [ ] AC-2 (zorunlu) — [M] Ortam adı yoksa ya da `Production`, `Staging`, `Prod` ise süreç başlamaz ve ileti nedeni adlandırır; `Development` ve `Test`'te başlar. [P] Aynı ortamlarda, `AllowedTenantIds` boşken ya da dolu kimliklerin yanında bir boş kimlik varken ayar açık olsa da uçlar 404 döner, Platform **açılır** ve tek uyarı satırı yazar.
- [ ] AC-3 (zorunlu) — [M] Token'sız, süresi dolmuş ve yanlış imzalı istek 401 ve `WWW-Authenticate: Bearer` alır; Platform'da Development varsayılan kiracısı açık olsa da sonuç aynıdır. Token'sız istek `X-Tenant-Id` taşısa da 401 alır. `tools/list` ve `initialize` dahil her istekte, `/mcp`, `/MCP`, `/mcp/` ve `/mcp/x` yollarının hepsinde ölçülür. [P] Süresi dolmuş ve yanlış imzalı **gerçek** token'lar dört uca doğrudan gönderilir: varsayılan kiracı açıkken 401, kapalıyken 400; hiçbir sorgu gönderilmez. [M] Platform'un bu iki yanıtı da istemciye 401 olarak döner.
- [ ] AC-4 (zorunlu) — [P] Kiracısı listede olmayan ya da `tenant_id` taşımayan token (Development varsayılan kiracısı açıkken) 403 `TENANT_NOT_ALLOWED` alır; listede olmayan test kiracısı **etkindir ve kodu `MCPDMO` + dört rakamdır**, yani tek eksiği listede olmamasıdır. İzinli uydurma kiracının `tenant_id`'sini taşıyan `platform_admin`, `partner_admin` ve aktörsüz token 403 alır. Varsayılan kiracı kapalıyken `tenant_id` taşımayan token 400 alır. [M] Birincisi aynı kodla, aktör kolu `ACCESS_DENIED` ile 403, 400 kolu 401 döner. Geçerli token'la gelen `X-Tenant-Id`, token'daki kiracıyla aynı olsa da 400 `TENANT_HEADER_NOT_ALLOWED` alır ve Platform çağrılmaz.
- [ ] AC-5 (zorunlu) — [M] `tools/list` tam olarak `workcenter_get_reference`, `workitem_search` ve `workitem_get` araçlarını, her çağrıda aynı sırada verir; adları, girdi ve çıktı şemaları, açıklamaları ve işaretleri sabit anlık görüntüyle aynıdır.
- [ ] AC-6 (zorunlu) — [M] Kayıtlı bütün araçlar bütün girdi kollarıyla çağrıldığında Platform'a yalnız §3.1'de o araç için yazılan yöntem ve yol gider (sorgu adları AC-65'tedir); okuma araçları yalnız `GET` gönderir; test araç adını elle saymaz, kayıtlı listeyi okur. [P] Denetleyicinin her ucu `IMediator`'a yalnız §3.1'deki tipleri gönderir; okuma ucu hiçbir komut göndermez. Kabul, ret, atama, başlatma, tamamlama, iptal, yeniden açma ve silme komutlarının hiçbiri hiçbir uçtan gitmez.
- [ ] AC-9 (zorunlu) — [P, M] `workitem_get`: çağıranın açtığı görev döner, bitmiş ve iptal edilmiş olsa da; okuma izni yoksa üç iş verisi ucunun her biri 403, **üç aracın her biri** `FORBIDDEN` döner ve sorgu gönderilmez; olmayan, başkasının açtığı (**çağırana atanmış olsa da**), alt görev olan ve başka kiracıdaki görev bayt bayt aynı `NOT_FOUND` yanıtını alır.
- [ ] AC-11 (zorunlu) — [P] Gerçek depoda iki izinli uydurma kiracı ve iki kiracıda **aynı kullanıcı kimliği** varken her uç yalnız token'daki kiracının kalemlerini verir.
- [ ] AC-12 (zorunlu) — [P] Kişi adı, e-posta, yorum, bekleme nedeni, ret açıklaması, etiket, kontrol listesi metni ve eylem listesi taşıyan fikstürde bunların hiçbiri hiçbir ucun yanıtında yoktur; kişiyle ilgili alanlar yalnız `owner_key`, `proposed_assignee_key` ve `reviewer_key`'dir (DL-4'te `watcher_keys`) ve yalnız kimliktir. Talimat benzeri başlık değişmeden yalnız `title` alanında döner; [M] metin taşıyan her araç yanıtı `text_is_untrusted_data: true` taşır.
- [ ] AC-13 (zorunlu) — [P] Başkası başlığı değiştirince `title` `null`, `edited_by_person` `true` olur ve insanın metni yanıtın hiçbir yerinde geçmez; açıklama için de öyledir. Karar alan bazındadır: başkası **başlığı**, sonra açan kişi **açıklamayı** değiştirdiyse başlık `null`, açıklama dolu, işaret `true` olur. Yalnız çağıranın kendi düzeltmesi varsa metin döner ve işaret `false` kalır. `workitem_search` açıklama döndürmez.
- [ ] AC-14 (zorunlu) — [M] **Bütün alanları dolu**, 200 karakterlik Türkçe başlıklı 60 kalem `page_size` 25 ile sonuna kadar okunur: her sonucun tamamı (metin ve yapısal kısım) 20.000 karakterin altındadır, sığmayan sayfa daha az kalemle ve `next_cursor` ile döner, 60 kalemin hepsi bir kez gelir ve başlıklar kaçışsızdır. 4.000 karakterlik açıklamalı en dolu tekil okuma da sınırın altındadır.
- [ ] AC-15 (zorunlu) — [M, gerçek ağ] Tanınmayan araç alanı (`tenant_id` dahil) `INVALID_ARGUMENT` alır ve hata alanı adlandırır; JSON dizisi 400, 64 KB üstü gövde 413, `Origin` başlığı 403, `GET` 405 alır. 40 KB'lık `Authorization` başlığı 431 almaz.
- [ ] AC-16 (zorunlu) — [P, M] Sorgu hata fırlatınca istemci yalnız `INTERNAL_ERROR` ve istek numarası görür; tanınmayan gerekçe kodu da öyle çevrilir ve kodun adı istek numarasıyla MCP günlüğünde bulunur. Aynı istek numarası Platform günlüğünde de vardır. İki günlükte de token, başlık, açıklama ve araç girdisi yoktur.
- [ ] AC-17 (zorunlu) — Tohum betiği yazmadan önce **kullanacağı her token'la**, **yazacağı Platform adresinde** `GET …/access` sorar; biri bile olumlu yanıt almazsa hiçbir şey yazmadan durur (olumlu yanıt, ayarın açık ve kiracının uydurma olduğunu gösterir). Tek adres alır; ikinci koşuda kalem çoğaltmaz. Yalnız uydurma metin yazar; kalemlerden biri talimat benzeri açıklama taşır; §4'ün DL-1'de üretilebilen her durumundan en az bir kalem vardır; kabul bekleyen kişi ve gözden geçiren adayı dolu kalem de vardır.
- [ ] AC-18 (zorunlu) — Ana dala göre yeni kırmızı yoktur: Platform'un dört test projesi (`LoginOnlyEndpointGuardTests` dahil), `TenantArchitecture.ArchitectureTests` ve yeni `Diten.Platform.McpServer.Tests`. Yeni test projesi CI matrisindedir; `scripts/ci_select_suites.py`'nin seçim kuralı, yalnız `services/Diten.Platform/tests/Shared/AgentWorkItems/` altındaki bir dosya değiştiğinde onu da seçer. (Platform'un paketleri değişmediği için MDM ve Auth testleri bu ölçütten çıktı; bunun kanıtı AC-63'tür.)
- [ ] AC-19 (zorunlu) — §6'nın "Dokunulmaz" listesindeki yollar diff'te yoktur; kod sahibi onayı isteyen yollardan yalnız §6'da adı yazılanlar vardır.
- [ ] AC-20 (zorunlu) — Claude Code, test ortamında, `ListenPort` 0 ile açılan MCP sürecine uydurma kullanıcının token'ıyla bağlanır ve üç aracı gerçek Platform'a karşı çağırır. İstemci ayarı token'ı yalnız ortam değişkeninin adıyla gösterir. Kayıt; istemci sürümünü, anlaşılan protokol sürümünü, sonuçları ve **token denetimini** yazar: deneme bitince istemcinin ayar dosyaları, çalışma ağacı ve iki sürecin günlükleri token değeri için aranır ve hiçbirinde bulunmaz. Kayıtta token yoktur.
- [ ] AC-31 (zorunlu) — `Diten.Platform.McpServer` için `dotnet list package --vulnerable --include-transitive --format json` çıktısında **yüksek ya da kritik** uyarı yoktur. Çözülen `System.Text.Json` 10.0.16 ya da üstüdür.
- [ ] AC-32 (zorunlu) — [M] Süreç incedir. Derlenen çıktının bağımlılık dosyasında başka `Diten.*` derlemesi, MongoDB, Hangfire ve MassTransit yoktur; kayıtlı servisler arasında bizim yazdığımız arka plan işi yoktur; ayarlarda bağlantı dizesi ve imza anahtarı alanı yoktur. Araç sınıflarının kurucu ve metot bağımlılıkları §3.1'deki kapalı listenin içindedir.
- [ ] AC-33 (zorunlu) — [P] Listede olan ama kodu `MCPDMO` + dört rakam olmayan, silinmiş ya da etkin olmayan kiracı 403 alır; kiracı kaydı okunamazsa 503 döner. Hiçbirinde sorgu gönderilmez.
- [ ] AC-34 (zorunlu) — [M, gerçek ağ] `ListenPort` boşsa süreç başlamaz; depodaki ayar dosyalarında MCP süreci için port numarası yoktur. `ASPNETCORE_URLS`, `ASPNETCORE_HTTP_PORTS`, `ASPNETCORE_HTTPS_PORTS` ya da `Kestrel:Endpoints` doluysa, IIS'in değişkenleri varsa ya da `PlatformBaseUrl` boşsa veya yerel değilse, `ListenPort` doğru olsa da süreç başlamaz ve ileti kaynağı adlandırır. `ListenPort` 0 iken başlar; yazdığı adres sunucunun gerçekten dinlediği adrestir (test o adrese bağlanır), portu 0 değildir ve dinlenen adreslerin hepsi `127.0.0.1`'dir. `X-Forwarded-For` ya da `Forwarded` taşıyan istek 403 `LOCAL_ONLY` alır.
- [ ] AC-35 (zorunlu) — [P] `AgentWorkItemsController`'ın her ucunda kapı ve yetki isteği, `…/access` dışındaki her ucunda `[HasPermission]` vardır; test uçları elle saymaz.
- [ ] AC-41 (zorunlu) — [P, M] Liste ucu yalnız çağıranın açtığı üst görevleri verir, `Done` ve `Cancelled` dahil; çağırana atanmış ama başkasının açtığı görev listede yoktur. 60 kalem üç sayfada eksiksiz ve yinelenmeden gelir. `page_size` 0, 26 ve sayı olmayan değer, GUID olmayan `id` ve tanınmayan sorgu adı 400 `AGENT_TASK_ARGUMENT_INVALID`, bozuk imleç 400 `AGENT_TASK_CURSOR_INVALID` alır; gövde alanı ve kuralı adlandırır. [M] Araç bunları sırasıyla `INVALID_ARGUMENT` ve `INVALID_CURSOR` olarak, aynı `field` ve `rule` ile döner; aynı durum kodunda gerekçe kodu olmayan yanıt `INTERNAL_ERROR` olur.
- [ ] AC-43 (zorunlu) — [P] §4 durum tablosunun DL-1'de var olan her satırı, görevi gerçek komutlarla o duruma getirerek ölçülür. Kabul bekleyen işte `owner_key` boş, `proposed_assignee_key` doludur (teklif ve atama ayrı ölçülür); kabulden sonra tersidir. Kontrol listesi ve alt görev sayıları, engelleyen açık adım dahil doğrudur.
- [ ] AC-44 (zorunlu) — [P] Kaynak bilgisi ucu iş türlerini `GET api/v1/tasks/task-types/active` ile aynı kodlarla verir; `states` ve `priorities` `AgentTaskStateResolver` sözlüğünden üretilir; §3.4'te o dilimde bulunmayan her bilgi ve açılmamış araçlar `not_available_yet` içindedir; kişi bilgisi yoktur.
- [ ] AC-63 (zorunlu) — **Paketler Platform'a girmez.** `Diten.Platform.API`'nin `Release` yayın çıktısında adı `ModelContextProtocol` ile başlayan ya da `Microsoft.Extensions.AI.Abstractions` olan dosya yoktur ve `Diten.Platform.API.deps.json` içindeki (paket, sürüm) çiftleri ana dalınkiyle **aynıdır**. Platform'un hiçbir projesi MCP projesine başvurmaz.
- [ ] AC-64 (zorunlu) — [M, gerçek ağ] Platform'a giden istek yalnız `PlatformBaseUrl`'e, gelen `Authorization` değeri ve istek numarasıyla gider; hiçbir `X-Tenant-Id` taşımaz. Yönlendirme yanıtı izlenmez: gösterilen adrese hiç istek gitmez. `…/access` için 204, 302, 400, 401, 403, 404, 429, 500 ve 503 ile gövdesi okunamayan 200 ayrı ayrı denenir; hiçbirinde araç çalışmaz ve istemci §10 tablosundaki kodu alır. Platform kapalıyken süreç başlar ve `/mcp` 503 `PLATFORM_UNAVAILABLE` döner; 10 saniyede yanıt gelmezse de öyledir ve ileti iç adresi yazmaz.
- [ ] AC-65 (zorunlu) — [P, M] Dört uç, ortak örnek dosyalarla **iki yönde** ölçülür (§10). [P] Örnekteki istek (yöntem, yol, sorgu adları, varsayılan olmayan değerler) gerçek uca gönderilir; durum kodu ve gövde örnekle aynıdır. [M] Sürecin gönderdiği istek aynı örnekle aynıdır; yanıt eksiksiz okunur. Örnekler DL-1'in bütün alanlarını dolu taşır ve hata gövdelerini içerir. Yanıtta tanınmayan alan da eksik alan da [M] `INTERNAL_ERROR` verir ve alanın adı günlükte bulunur. **DL-2'de yeniden ölçülür:** istekte `states` ve `changed_since`, yanıtta `updated_at` ve `as_of`, 429 ve `AUDIT_UNAVAILABLE` gövdeleri. DL-2 Platform testinin verisinde `states` ve `changed_since`'in her birinin eleyeceği en az bir kalem vardır.
- [ ] AC-67 (zorunlu) — [M, gerçek ağ] İstek başına kimlik: iki farklı kullanıcının istekleri **iç içe** geçirilir (sahte Platform birincinin `…/access` ve veri yanıtını, ikincinin isteği gelene kadar bekletir). Her Platform çağrısı kendi isteğinin token'ını taşır ve her kullanıcı yalnız kendi yanıtını alır. `…/access` yanıtı saklanmaz: aynı token'la art arda iki istek iki soru üretir; ikincisinde Platform ret verirse istek reddedilir.
- [ ] AC-68 (zorunlu) — [P] Platform kapısı: uzak adresi yerel olmayan ya da bilinmeyen istek ile `Forwarded` veya `X-Forwarded-For` taşıyan istek dört uçta 403 `LOCAL_ONLY` alır ve sorgu gönderilmez; `127.0.0.1`, `::1` ve `::ffff:127.0.0.1` kabul edilir. Uçlar kapalıyken yanıt yine 404'tür.

**DL-2**

- [ ] AC-21 (zorunlu) — [P] Üç iş verisi ucunda **kapıdan geçen** her çağrı tam bir merkezi denetim kaydı üretir: kullanıcı, kiracı, araç, dönen kalem kimlikleri, sonuç kodu, istek numarası. Başlık, açıklama ve araç girdisi kayıtta yoktur. Reddedilen çağrı (`FORBIDDEN`, `NOT_FOUND`) da kaydedilir. Test denetleyicinin uçlarını okur; sonradan eklenen uç kendiliğinden kapsanır. Kapının reddettiği çağrı AC-55'tedir; `…/access` kayıt üretmez. MCP sürecinin Platform'a göndermeden reddettiği çağrı (tanınmayan araç ya da alan) yalnız uygulama günlüğündedir.
- [ ] AC-22 (zorunlu) — [P] Okuma sonucu yalnız `AuditAppendStatus.Queued` ile verilir. `Duplicate`, `SkippedRecursion`, `Rejected`, `EnqueueFailed` ve hata durumlarının her birinde uç 503 `AUDIT_UNAVAILABLE` döner; yanıtta hiçbir iş verisi (kalem, sayı, imleç, iş türü) yoktur (OQ-4). Üç iş verisi ucunun her biri ayrı ölçülür.
- [ ] AC-23 (zorunlu) — [P] Aynı `X-Correlation-Id` ile yapılan iki aynı çağrı iki ayrı kayıt üretir.
- [ ] AC-24 (zorunlu) — [P] Bir kullanıcının üç iş verisi ucuna bir dakikada gönderdiği 61. istek 429, `Retry-After` ve genel `RATE_LIMITED` kodu alır; [M] araç `RATE_LIMITED` ve beklenecek saniyeyi döner. Aynı kiracıdaki başka kullanıcının, başka kiracıdaki **aynı kimlikli** kullanıcının ve kişi aramasının sınırı etkilenmez. `…/access` sınıra sayılmaz.
- [ ] AC-42 (zorunlu) — [P] `changed_since` gerçek depoda; yalnız görev, yalnız kontrol listesi, yalnız alt görev değiştiğinde ve alt görev **silindiğinde** kalemi getirir; **yalnız ilk kontrol adımı eklendiğinde** ve **yalnız alt görev eklendiğinde** de getirir (ikisinde görevin kendi zamanı değişmez); **yeni açılmış, hiç değişmemiş görevi** de getirir ve onun `updated_at` değeri `created_at`'tir; değişmeyeni getirmez. +03:00 ile kaydedilmiş zaman doğru karşılaştırılır. Bir yanıtın `as_of` değeri sonraki çağrıda kullanılınca arada değişen hiçbir kalem kaybolmaz.
- [ ] AC-55 (zorunlu) — [P] Kapının her ret kodu (401 dışında) Platform'un uygulama günlüğünde tek satır bırakır: kod, istek numarası, varsa kullanıcı ve kiracı kimliği; token ve başlık değeri yoktur. Reddedilen istek merkezi denetim kaydı üretmez.
- [ ] AC-66 (zorunlu) — [P] `states` süzgeci: her durum için süzgeçle dönen kimlikler, süzgeçsiz okumada o `state` değerini taşıyanlarla aynıdır; boş liste ve tanınmayan değer 400 `AGENT_TASK_ARGUMENT_INVALID`, başka süzgeçle kullanılan imleç 400 `AGENT_TASK_CURSOR_INVALID` alır.

**DL-4 (bu onayın dışında; yeni sürümde kesinleşir)**

- [ ] AC-45 (zorunlu) — Okuma araçları öneriden doğan görevde `external_ref`, `function`, resmî son tarih ve durumu (`confirmed`, `not_confirmed` ve tarih varken `none` ayrı ölçülür), `came_back`, izleyici kimlikleri ve ret kodunu verir; onay bekleyen öneride `proposal_decision` `pending`'dir, `proposed_assignee_key` ya da `pool_key` önerilen hedefi gösterir ve onaycının kimliği yanıtın hiçbir yerinde yoktur; §4'teki dört aşamanın her biri gerçek komutlarla ölçülür; `workitem_get` dış referansla da okur, başka ajanın referansı `NOT_FOUND` alır; `function` ve `own_only` süzgeçleri çalışır; ret açıklaması dönmez. Ajanın kendi notları `own_notes`'ta döner, başkasının notu orada yoktur.
- [ ] AC-46 (zorunlu) — İnsan metni değiştirince ajanın kendi son metni ve `edited_by_person: true` döner.
- [ ] AC-47 (zorunlu) — `workcenter_get_reference` yalnız ajanın birimlerindeki havuzları verir; başka birimin havuzu görünmez. Ajan kimliği okunamazsa araç hata döner, boş liste dönmez.
- [ ] AC-56 (zorunlu) — Gerçek depoda iki görme kapsamı: dar kapsamda yalnız kendi önerileri; geniş kapsamda ayrıca ajanın birimleri ve **alt birimlerindeki** işler döner. Kardeş birimin, üst birimin ve başka kiracının (aynı birim kimliğiyle de) işi iki araçta da görünmez. Tanınmayan kapsam değeri dar sayılır. Kapsam daraltılınca bir sonraki çağrı ve eldeki imleç eski işleri vermez. Başkasının işinde `title` döner, `proposed_assignee_key` boştur; açıklama ve yorum AC-61'dedir.
- [ ] AC-57 (zorunlu) — Ajan hesabında üç okuma aracı yalnız `platform.tasks.agent.read` ile çalışır; o yoksa `FORBIDDEN`. Aynı anahtar `api/v1/tasks` ve `api/v1/work-items` uçlarından hiçbirini açmaz.
- [ ] AC-61 (zorunlu) — Metin okuma kademesi, geniş kapsamlı ajanla ve başkasının işinde ölçülür. Yalnız `platform.tasks.agent.read` varken `description` ve `comments` `null`, `text_access` `title_only`'dir. `platform.tasks.agent.read-text` eklenince `workitem_get` ikisini de verir ve `text_access` `full` olur; `workitem_search` yine vermez. İkinci anahtar tek başına `FORBIDDEN` alır, kapsam dışındaki işi açmaz (`NOT_FOUND`) ve `api/v1/agent-work-items` dışında hiçbir ucu açmaz. Yorumu yazan yalnız numaradır, kayıttaki adı yanıtta yoktur; metindeki "@Ad" değişmeden döner. Geri çekilmiş yorumun metni boştur. 2.000 karakterlik 30 yorumda yanıt 20.000 karakterin altında kalır, en yeniler döner, `comments_omitted` kalanı doğru sayar. Bekleme nedeni ve ret açıklaması iki kademede de dönmez. (Bu anahtarı taşıyan ajanda AC-12'nin yorum maddesi yerine bu ölçüt geçer.)

**DL-5 (bu onayın dışında; yeni sürümde kesinleşir)**

- [ ] AC-48 (zorunlu) — `workitem_propose` yalnız karar bekleyen öneri açar: hedef kişi de olsa havuz da olsa görev `pending_acceptance` durumundadır, `proposal_decision` `pending`'dir ve sahibi yoktur; `pool` ancak onaydan sonra görünür. Aynı `external_ref` ardışık ve eşzamanlı iki çağrıda tek görev üretir; ikinci yanıt `created: false` taşır.
- [ ] AC-49 (zorunlu) — Başka ajanın ön eki, birim dışı hedef, eksik zorunlu alan (**dayanak metni dahil**) ve tanınmayan ya da desteklenmeyen alan ayrı ayrı reddedilir; bitiş tarihi olmayan öneri açılır; durumu yazılmamış öneri, resmî tarih varken de yokken de açılır ve `none` okunur; resmî tarihsiz `confirmed` ve `not_confirmed` reddedilir; hata alanı ve kuralı adlandırır, görev açılmaz.
- [ ] AC-50 (zorunlu) — `workitem_update_proposed` onaycının kararından önce değiştirir; onay ve ret sonrasında `ALREADY_DECIDED` döner (onaylanan iş henüz kabul edilmemiş ya da havuzdan alınmamışken de) ve görev değişmez. Başka ajanın önerisi `NOT_FOUND` alır.
- [ ] AC-51 (zorunlu) — Yazma araçları insan hesabına `FORBIDDEN` döner ve komut göndermez. Niyet kaydı yazılamazsa komut gönderilmez.
- [ ] AC-58 (zorunlu) — Kayıtlı her yazma aracı, izni olmayan **ajan** hesabıyla çağrılınca `FORBIDDEN` döner ve Platform'da `IMediator`'a hiçbir şey gitmez; `workitem_add_note` iki izinden her biri tek tek eksikken de böyledir. DL-3'te kapsam eksikken de aynısı ölçülür.
- [ ] AC-59 (zorunlu) — Ajanın 21 taslağı karar beklerken 22. öneri `PENDING_LIMIT_REACHED` alır; hata sınırı ve bekleyen sayısını yazar, `isError` doğrudur, görev açılmaz. Taslaklardan biri **onaylanınca** (kişi ve havuz ayrı ölçülür; iş henüz kabul edilmemiş ya da alınmamışken) ve **reddedilince** yeni öneri aynı gün, beklemeden açılır.
- [ ] AC-62 (zorunlu) — Gerçek depoda 20 taslak beklerken **aynı anda** gönderilen iki farklı öneriden tam biri açılır, öteki `PENDING_LIMIT_REACHED` alır ve bekleyen sayısı 21 olur. Sınır doluyken var olan bir `external_ref` yinelenirse sınır hatası değil, ilk taslak ve `created: false` döner. Başka ajanın ve başka kiracıdaki aynı kimlikli ajanın taslakları sayılmaz.

**DL-6 (bu onayın dışında; yeni sürümde kesinleşir)**

- [ ] AC-52 (zorunlu) — `workitem_add_note` yalnız ajanın kendi önerisinden doğan göreve not yazar; kapalı görev `ITEM_CLOSED` alır. Başkasının görevi, **geniş kapsamlı ajan onu okuyabilse de**, `NOT_FOUND` alır ve not komutu gönderilmez.
- [ ] AC-53 (zorunlu) — `workitem_propose_close` görevin durumunu, sahibini ve bitiş zamanını değiştirmez; ikinci çağrı ikinci bir açık öneri üretmez.

**DL-3 (bu onayın dışında; yeni sürümde kesinleşir).** Dışarıdan gelen belirteci MCP süreci karşılar; Platform'a hangi kimlikle gidileceği OQ-25'tir, cevabı AC-26, AC-27 ve AC-28'i değiştirebilir.

- [ ] AC-25 (zorunlu) — Token'sız istek 401 ve `resource_metadata` ile `scope` taşıyan başlık alır; metaverideki `resource`, MCP adresiyle yol dahil aynıdır.
- [ ] AC-26 (zorunlu) — Başka kitleye verilmiş token `/mcp`'de 401, MCP token'ı `api/v1/**` yollarında reddedilir (bugünkü sırada 400 ya da 401) ve hiçbir handler çalışmaz; Production'da Diten oturum token'ı `/mcp`'de 401 alır.
- [ ] AC-27 (zorunlu) — `tools/list` yalnız belirtecin kapsamlarına düşen araçları verir (dört kapsamın her biri tek başına ve birlikte ölçülür); kapsamı olmayan araç çağrılınca 403 `insufficient_scope`. Kapsamı olup durum ucunun izin listesinde okuma anahtarı bulunmayan ajan okuyamaz; belirtecin içine yazılmış izin bunu değiştirmez. `grant_id` taşımayan token 401 alır ve durum ucu çağrılmaz.
- [ ] AC-28 (zorunlu) — Hesap kapatılınca, kiracı kapanınca, istemci kapatılınca, parola değişince, bağlantı kesilince ya da **bağlantının süresi dolunca** **bir sonraki** çağrı 401 alır; izin geri alınınca `FORBIDDEN`. Aynı hesabın aynı istemciyle iki bağlantısından biri (`grant_id`) kesilince yalnız o 401 alır. Tanınmayan `grant_id` ve kayıtla uyuşmayan hesap, kiracı ya da istemci 401 alır. Durum ucunun 400, 401, 403, 404 ve 5xx yanıtlarının her biri, bağlantı hatası ve 3 saniyenin dolması 503 verir ve hiçbir şey çalışmaz. Her istek ucu bir kez sorar; yanıt saklanmaz.
- [ ] AC-30 (zorunlu) — Production'da MCP süreci yalnız DL-3 ayarlarının tamamı doluyken başlar; biri eksikse başlamaz.
- [ ] AC-39 (zorunlu) — Durum sorusu, kitlesi `TRUSTED_CONNECTOR_STATUS_CONSUMER` olan servis belirteciyle gider ve ortak iç anahtarı taşımaz. Gövdedeki dört alan belirteçteki değerlerdir. Servis belirteci aynı kiracıda ömrü içinde yeniden kullanılır, başka kiracıda kullanılmaz, günlükte bulunmaz. **Servis belirteci alınamazsa 503** döner ve durum ucu çağrılmaz.
- [ ] AC-40 (zorunlu) — RS256 dışındaki imza 401 alır: açık anahtarla HS256, `none` ve **doğru anahtarla imzalanmış RS384 ile PS256**. Okunan listede olmayan `kid` 401 alır; **`kid` tanınmıyor ve liste okunamıyorsa 503** döner. JWKS yalnız `AuthService:BaseUrl` altından okunur; `iss` başka adresi gösterse de oraya istek gitmez. Yeni anahtar yeniden başlatmadan tanınır.
- [ ] AC-54 (zorunlu) — `account_kind` `Service` olmayan her belirteç (`Human`, `Unknown`, tanınmayan değer) 403 `AGENT_ACCOUNT_REQUIRED` alır ve hiçbir araç çalışmaz.
- [ ] AC-60 (zorunlu) — Gerçek Claude özel bağlayıcısı, dış adres üzerinden ve ajan hesabıyla uçtan uca denenir: bağlanma, izin ekranı, kapsamlara göre araç listesi, her açık aracın bir çağrısı, belirteç yenileme, bağlantıyı kesince bir sonraki çağrının reddi. Kayıt istemci adını, anlaşılan protokol sürümünü ve sonuçları yazar. Yalnız Claude Code ile yapılan deneme bu maddeyi karşılamaz.

## 17. Test Expectations

- **Platform testleri** üretimdeki `UsePlatformAccessPipeline` sırasını **çağırır**. Örnek: `services/Diten.Platform/tests/Diten.Platform.Application.Tests/Meetings/MeetingAccessHttpMongoHost.cs:269`. `SignedTenantTokenHttpHost` örnek
  alınmaz: adımları elle dizer.
- **MCP testleri** gerçek JSON-RPC gövdesi gönderir; Mongo istemez. Platform'un yerinde örnek dosyalardan (AC-65) yanıt veren **sahte Platform** durur. İki kip vardır:
  - *bellekte:* araç, eşleme ve şema ölçütleri;
  - *gerçek ağ* (AC-15, AC-34, AC-64, AC-67'nin tamamı): süreç gerçek Kestrel'le `127.0.0.1:0`'da açılır, sürecin **üretimdeki** HTTP işleyicisi kullanılır, sahte Platform da `127.0.0.1:0`'da ayrı bir Kestrel'dir. Neden: gövde ve başlık sınırı, dinlenen adres ve yönlendirme bellekteki sunucuda ölçülmez. Örnek: `services/Diten.Platform/tests/Diten.Platform.Application.Tests/Tenants/AuthInternalClientsRedirectTests.cs:101-150`.
- Sahte Platform token'ın imzasını ölçemez: süresi dolmuş ve yanlış imzalı token AC-3'te gerçek Platform hattında ölçülür. İki sürecin birlikte çalıştığını AC-20 gösterir: bilinen sınır, otomatik uçtan uca test DL-1'de yoktur.
- Platform testleri isteğin uzak adresini açıkça verir (AC-68): bellekteki sunucuda bu adres boştur ve kapı boş adresi reddeder.
- AC-9, AC-11, AC-13, AC-41 … AC-43, AC-56, AC-61, AC-62 ve AC-66 gerçek Mongo ister (`DITEN_TEST_MONGOD`); sahte depo kiracı, açan kişi ve tarih süzgecini ölçemez.
- AC-28'in hesap, kiracı, istemci, parola ve bağlantı kolları Auth ve Platform birlikte çalışırken ölçülür; sahte durum ucu yalnız hata yanıtları ve süre için kullanılır.
- AC-5, AC-6, AC-32 ve AC-58 kayıtlı araç listesini; AC-6, AC-11, AC-12, AC-21 ve AC-35 denetleyicinin uçlarını okur; DL-5 ve DL-6'da eklenen araç ve uç bunlara kendiliğinden girer.
- Bütün veriler uydurmadır. RESX ve tarayıcı testi gerekmez: ekran metni yok.

### 17.1 Sabotaj → onu yakalayan madde

S-7, S-8, S-10, S-26, S-33 … S-35 ve S-37 kalktı.

| # | Sabotaj (üretim kodunda, geçici; noktalı virgülle ayrılanlar ayrı koşulur) | Kırmızı olması gereken | Dilim |
|---|---|---|---|
| S-1 | Kapı ayara bakmaz; kapı izin sorusundan sonra çalışır; MCP süreci 404 yanıtını olumlu sayar | AC-1 (ikincide izni olmayan token 403 alır) | DL-1 |
| S-2 | Süreç yalnız `Production` adını reddeder; Platform kapısı ortama bakmaz; boş kiracı listesini kabul eder; listedeki boş kimliği kabul eder; yanlış ayar Platform'un açılışını durdurur | AC-2 (her kol ayrı) | DL-1 |
| S-3 | Token yokluğu denetimi kaldırılır ve boş istek olumlu sayılır; `…/access` sorusu yalnız araç çağrısında sorulur; Platform'un 401'i araç hatasına çevrilir; Platform'un 400'ü olumlu sayılır; yol eşleşmesi düz eşitliğe çevrilir; Platform ucundan yetki isteği kaldırılır | AC-3 (her kol ayrı; sonuncusu [P] kolunda) | DL-1 |
| S-4 | Kapıdan kiracı listesi çıkarılır; kapı kiracıyı token yerine çözülmüş bağlamdan okur; MCP süreci 403'ü olumlu sayar; `X-Tenant-Id` reddi çıkarılır | AC-4 (birincide etkin ve doğru kodlu, listede olmayan kiracı 200 alır; ikincide, varsayılan kiracı listedeyken, kiracısız token girer) | DL-1 |
| S-5 | Fazladan bir okuma aracı eklenir; bir aracın salt okuma işareti kaldırılır | AC-5 | DL-1 |
| S-6 | Okuma ucu sorgudan sonra bir komut gönderir; okuma aracı `POST` gönderir; not ucu atama komutu gönderir (DL-6) | AC-6 | DL-1, DL-6 |
| S-9 | `[HasPermission]` üç uçtan birer birer kaldırılır; başkasının görevine farklı ileti verilir; tekil okuma var olan "okuyabilir mi" kuralına çevrilir | AC-9 (son kolda çağırana atanmış görev) | DL-1 |
| S-11 | `TenantRepository` süzgecinden kiracı koşulu çıkarılır | AC-11 | DL-1 |
| S-12 | Yanıt modeline bekleme nedeni eklenir; sahibin adı eklenir; `text_is_untrusted_data` işareti kaldırılır | AC-12 | DL-1 |
| S-13 | Değişmiş alan yine de döndürülür; değişikliği yapanın kim olduğuna bakılmaz; alana bakılmadan yalnız son geçişin yapanına bakılır; aramaya açıklama eklenir | AC-13 | DL-1 |
| S-14 | Sığmayan sayfa sessizce kesilir (`next_cursor` son kalemden değil sayfa boyundan hesaplanır); kaçışsız yazım kaldırılır | AC-14 | DL-1 |
| S-15 | Tanınmayan alan denetimi; JSON dizisi denetimi; gövde sınırı; `Origin` denetimi kaldırılır; durumsuz kip kapatılır (`GET` kolu); başlık sınırı varsayılana döner | AC-15 (her kol ayrı, gerçek ağda; dizi kolunda §19.1'deki SDK davranışı da ölçülür) | DL-1 |
| S-16 | Hata iletisi istemciye geçirilir; araç girdisi günlüğe yazılır; tanınmayan kodun günlük satırı kaldırılır | AC-16 | DL-1 |
| S-17 | Betikten `…/access` sorusu çıkarılır; yalnız ilk token denetlenir; yazma adresi ayrı girilebilir | AC-17 (her kol ayrı) | DL-1 |
| S-28 | `System.Text.Json` sabitlemesi kaldırılır | AC-31 (çözülen sürüm ve uyarı) | DL-1 |
| S-29 | MCP projesi `Diten.Platform.Application`'a başvurur; MongoDB paketi eklenir; Hangfire paketi eklenir; MassTransit paketi eklenir; bir arka plan işi kaydedilir; ayar dosyasına bağlantı dizesi eklenir; imza anahtarı alanı eklenir; aracın kurucusuna doğrudan `HttpClient` enjekte edilir; araç metoduna listede olmayan servis parametresi eklenir | AC-32 (her kol ayrı) | DL-1 |
| S-30 | Uydurma kod denetimi kaldırılır; etkin olmayan kiracı kabul edilir; bulunamayan kayıt izin sayılır; kayıt okuma hatası izin sayılır | AC-33 | DL-1 |
| S-31 | Boş `ListenPort`'ta varsayılan port kullanılır; depodaki ayar dosyasına port yazılır; `ASPNETCORE_URLS`; `ASPNETCORE_HTTP_PORTS`; `ASPNETCORE_HTTPS_PORTS`; `Kestrel:Endpoints`; IIS değişkeni denetimi kaldırılır; boş `PlatformBaseUrl` kabul edilir; yerel olmayan `PlatformBaseUrl` kabul edilir; başlangıç iletisi kaynağı adlandırmaz; açılışta gerçek adres yerine ayardaki değer yazılır; süreç bütün arayüzleri dinler; `X-Forwarded-For` denetimi; `Forwarded` denetimi kaldırılır | AC-34 (her kol ayrı, gerçek ağda) | DL-1 |
| S-32 | Denetleyiciden kapı kaldırılır; yetki isteği kaldırılır; izinsiz yeni bir uç eklenir | AC-35 | DL-1 |
| S-40 | Okuyucudan açan kişi koşulu çıkarılır; bitmiş işler dışarıda bırakılır; alt görev koşulu çıkarılır; bozuk imlece girdi kodu verilir; `page_size` 26 sessizce 25'e indirilir; `id` yol kısıtına bırakılır; MCP eşleyicisi gerekçe koduna bakmadan her 400'ü `INVALID_ARGUMENT` sayar; `field` aktarılmaz | AC-41 (her kol ayrı) | DL-1 |
| S-42 | `waiting` ile `planned` yer değiştirir; `pendingOffer` satırı silinir; engelleyen adım sayılmaz; kabul bekleyen kişi `owner_key`'e yazılır; geri çekilen talep `declined` sayılır | AC-43 | DL-1 |
| S-43 | İş türleri elle yazılmış listeden döner; `not_available_yet` boş döner | AC-44 | DL-1 |
| S-61 | `Diten.Platform.API` MCP projesine başvurur; MCP paketi `Diten.Platform.Application`'a eklenir | AC-63 | DL-1 |
| S-62 | İstemci belirteçteki kiracıdan `X-Tenant-Id` başlığı ekler; yönlendirme izlenir; süre sınırı kaldırılır; hata iletisine iç adres yazılır; bütün 2xx yanıtları olumlu sayılır; okunamayan 200 gövdesi olumlu sayılır; 429 olumlu sayılır; istek numarası iletilmez | AC-64 (her kol ayrı, gerçek ağda) | DL-1 |
| S-63 | Platform modelinde bir alanın adı değiştirilir; MCP modelinde aynı alan değiştirilir; Platform modeline örnekte olmayan alan eklenir; MCP süreci sorgu adını değiştirir; Platform ucu sorgu adını değiştirir; MCP süreci `page_size`'ı göndermez; Platform tanınmayan sorgu adını yok sayar; MCP süreci tanınmayan yanıt alanını yok sayar; eksik alanı boş sayar; Platform bir gerekçe kodunun adını değiştirir | AC-65 (her kol ayrı); yedincide ayrıca AC-41 | DL-1 |
| S-65 | Token paylaşılan istemcinin varsayılan başlığına yazılır; `…/access` yanıtı token başına saklanır; `…/access` yanıtı bütün isteklere ortak saklanır | AC-67 (her kol ayrı) | DL-1 |
| S-66 | Yerel adres koşulu kaldırılır; bilinmeyen adres yerel sayılır; `X-Forwarded-For` denetimi; `Forwarded` denetimi kaldırılır; yerellik kapalılıktan önce sorulur | AC-68 (her kol ayrı) | DL-1 |
| S-67 | MCP süreci `states`'i göndermez; `changed_since` adını değiştirir; Platform `states`'i yok sayar; `as_of` yanıttan çıkarılır | AC-65 (DL-2 örnekleri; her kol ayrı) | DL-2 |
| S-18 | Kayda `title` eklenir; reddedilen çağrı kaydı atlanır | AC-21 | DL-2 |
| S-19 | Yalnız `EnqueueFailed` hata sayılır; 503 gövdesine sonuç konur; kaynak bilgisi ucu kayıt sonucuna bakmaz | AC-22 (her kol ayrı; birincide `Rejected` ve ötekiler) | DL-2 |
| S-20 | Kayda `EventId` verilmez | AC-23 (ikinci kayıt yinelenen sayılır) | DL-2 |
| S-21 | Sınır 61 yapılır; bölme anahtarından kiracı çıkarılır; anahtar sabitlenir | AC-24 | DL-2 |
| S-41 | `updated_at` yalnız görevden alınır; boş değişme zamanı görevde; kontrol listesinde; alt görevde açılışa çevrilmez; silinmiş alt görev okunmaz; tarih dizinin ilk öğesiyle doğrudan karşılaştırılır; `as_of` sorgudan sonra alınır | AC-42 (her kol ayrı; sonuncuda test, sorgu sürerken bir kalemi değiştirir) | DL-2 |
| S-54 | Kapı reddi günlüğe yazılmaz; satıra başlık değeri eklenir | AC-55 | DL-2 |
| S-64 | Süzgeç kendi eşlemesini kullanır (`Lifecycle` ile); imleçten süzgeç özeti çıkarılır; boş liste süzgeçsiz sayılır; tanınmayan değer yok sayılır | AC-66 | DL-2 |
| S-44 | Ret açıklaması yanıta eklenir; not süzgeci yazarına bakmaz; dış referans araması ajana bakmaz; önerilen kişi yerine `OfferedToUserId` döner; önerilen havuz boş döner; onaylanan öneride karar `pending` kalır; "belirtilmedi" `not_confirmed` okunur | AC-45 | DL-4 |
| S-45 | İnsanın metni ajanın metni yerine döner | AC-46 | DL-4 |
| S-46 | Havuzlar birime bakmadan döner; ajan kimliği hatası boş listeye çevrilir | AC-47 | DL-4 |
| S-55 | Birim koşulu kaldırılır; alt birimler açılmaz; üst birim de eklenir; tanınmayan değer geniş sayılır; imleç kapsamı taşımaz; başkasının başlığı `null` döner | AC-56 (her kol ayrı) | DL-4 |
| S-56 | Araç `platform.tasks.read`'i de kabul eder; görev listesi ucu yeni anahtarı da kabul eder | AC-57 | DL-4 |
| S-59 | Metin anahtarı sorulmadan açıklama verilir; yorum verilir; metin anahtarı okuma anahtarının yerine geçer; aramaya açıklama eklenir; yazanın kayıttaki adı eklenir; geri çekilmiş yorum işaretsiz gelir; sığmayan yorum sayılmadan atılır; `text_access` hep `full` döner | AC-61 (her kol ayrı) | DL-4 |
| S-47 | `created` her zaman `true` döner; öneri yerine sıradan görev açma komutu gönderilir | AC-48 | DL-5 |
| S-48 | Ön ek denetimi kaldırılır; desteklenmeyen alan sessizce atılır; dayanaksız öneri gönderilir; yazılmamış durum `not_confirmed` gönderilir | AC-49 | DL-5 |
| S-49 | `ALREADY_DECIDED` başarı sayılır; sahiplik hatası ayrı ileti alır | AC-50 | DL-5 |
| S-50 | Yazma aracı hesap türüne bakmaz; niyet kaydı hatası yok sayılır | AC-51 | DL-5 |
| S-57 | Yazma araçlarının izin sorusu birer birer kaldırılır; not aracı iki izinden yalnız birini sorar | AC-58 (araç başına ayrı koşu) | DL-5, DL-6 |
| S-58 | Sınır reddi başarı gibi döner; onaylanan taslak, kişi kabul edene kadar bekleyen sayılır; reddedilen taslak bekleyen sayılır | AC-59 (her kol ayrı; son ikisi MOD-0024-FU03'ün komutunda) | DL-5 |
| S-60 | Sınır denetimi eşzamanlılık korumasının dışına alınır; sınır, yineleme denetiminden önce sorulur; sayım ajana bakmaz; kiracıya bakmaz | AC-62 (her kol ayrı; sabotaj MOD-0024-FU03'ün komutunda yapılıp geri alınır) | DL-5 |
| S-51 | Not aracı sahiplik sorgusunu atlar; sorguyu `own_only` olmadan gönderir | AC-52 (ikincide geniş kapsamlı ajan) | DL-6 |
| S-52 | Kapanış aracı tamamlama komutu gönderir | AC-53, AC-6 | DL-6 |
| S-22 | 401 başlığından `resource_metadata` çıkarılır | AC-25 | DL-3 |
| S-23 | Kitle denetimi kapatılır | AC-26 | DL-3 |
| S-24 | Araç listesi kapsama bakmaz; çağrıda kapsam denetimi kaldırılır; izinler durum ucu yerine belirteçten okunur | AC-27 | DL-3 |
| S-25 | Durum yanıtı önbelleğe alınır; `active: false` yok sayılır; 400 / 404 yanıtı 401 sayılır; 503 yerine devam edilir; süre sınırı kaldırılır | AC-28 (her kol ayrı) | DL-3 |
| S-36 | Durum ucuna `grant_id` yerine `sub` + `client_id` ile sorulur; `grant_id` yokluğu kabul edilir | AC-28 (iki bağlantı kolu); AC-27 | DL-3 |
| S-27 | Başlangıç denetimi eksik ayarı kabul eder | AC-30 | DL-3 |
| S-38 | Servis belirteci yerine ortak iç anahtar gönderilir; gövdeden `client_id` düşürülür; servis belirteci kiracıya bakmadan yeniden kullanılır; belirteç alınamayınca 401 döner | AC-39 | DL-3 |
| S-39 | İzinli algoritma listesi kaldırılır; JWKS adresi `iss`'ten kurulur; tanınmayan `kid`'de tazeleme kaldırılır; okunamayan liste 401 sayılır | AC-40 | DL-3 |
| S-53 | Hesap türü denetimi kaldırılır; tanınmayan tür ajan sayılır | AC-54 | DL-3 |

### 17.2 Sabotajı üretim kodunda olmayan maddeler

| Madde | Kanıt ve olumsuz denetim |
|---|---|
| AC-18 | Aynı komutun ana dal ve dal sonucu yan yana; negatif test: bir Platform testi bilerek bozulur, karşılaştırma onu yeni kırmızı olarak gösterir; CI satırından `services/Diten.Platform/tests/Shared/**` çıkarılır, seçim yeni takımı bırakır |
| AC-19 | `git diff --name-only origin/main...HEAD`; negatif test: korunan bir yola geçici satır eklenir, denetim kırmızı olur |
| AC-20 | Elle deneme kaydı; negatif test: süresi dolmuş token'la bağlanma başarısız olur; token araması, uydurma bir değer konan geçici dosyayı bulur (dosya sonra silinir) |
| AC-60 | Elle deneme kaydı; negatif test: bağlantı kesildikten sonraki çağrı başarısız olur |

## 18. Ready-for-dev Checklist

- [x] Kimlik ön kontrolü (§0)
- [x] Liste ekranı, form ve lookup yok: `golden_reference: none`, `data_mode` gerekmez
- [x] Layout: Razor yok (§9) · Gateway kararı (§15) · Validation, Failure Path, Authorization (§12–§14)
- [ ] DL-1'in PR'ında kod sahibi onayı (§6; birleştirmeden önce)
- [x] AC ve sabotaj tablosu (§16, §17) · Audited Events (§21)
- [x] SDK sürümü, lisansı ve güvenlik uyarıları ölçüldü (§19.1) · DL-1 kalıcı port istemez (§8)
- [x] Yedi turun bulguları ve ayrı süreç kararı işlendi (§19.5) · araç sözleşmesinin alan adları kapandı (§3.4)
- [x] OQ-1, OQ-2, OQ-14 ve OQ-24: MOD-0024 ve Auth sahibi cevapladı (2026-12-29) · OQ-4 kapandı
- [ ] OQ-3: uydurma kiracının verisini kim denetler (yalnız elle denemeyi bekletir)
- [x] r10'un bağımsız incelemesi: DL-1 ve DL-2 UYGUN (dar tur, 2026-12-29)
- [x] r11'in dar incelemesi: DL-1 ve DL-2 UYGUN (2026-12-29)
- [x] `status: ready-for-dev` — sahip kararı, 2026-12-29. Kod izni ayrıdır
- [ ] r12'nin incelemesi → onay satırı → ayrı kod izni
- [x] Sayfa yardımı: yeni sayfa yok

## 19. Implementation Notes

### 19.1 MCP SDK ölçümü (2026-12-28 ve 2026-12-29)

Kaynak: nuget.org paket künyeleri, GitHub uyarı kayıtları, protokolün açık belgesi ve geçici derleme (.NET SDK 9.0.306, hedef `net8.0`).

| Soru | Ölçüm |
|---|---|
| Lisans | Apache-2.0 |
| En yeni sürüm | 2.5.0 (2026-12-18); ASP.NET Core paketi yalnız `net10.0` ve `net11.0` hedefler: bugünkü Platform'da kullanılamaz |
| **`net8.0` hedefli en yeni kararlı sürüm** | **2.4.1** (2026-12-04). **r4 burada yanlıştı:** 1.4.2 yazıyordu; 2.0.0 … 2.4.1'in hepsi `net8.0` da hedefler |
| 2.4.1 ile Platform derlemesi | `Diten.Platform.API` 2.4.1 + `System.Text.Json` 10.0.16 ile derlendi, 0 hata |
| Gelen paketler (2.4.1, `net8.0`) | `ModelContextProtocol.AspNetCore` → `ModelContextProtocol` → `ModelContextProtocol.Core`; onunla `Microsoft.Extensions.AI.Abstractions` 10.11.0, `Microsoft.Extensions.Logging.Abstractions` 10.0.14, `System.Net.ServerSentEvents` 10.0.14, `System.IO.Pipelines` 10.0.14 (sabitlemeyle 10.0.16). Tam liste DL-1'in ilk adımında ana dalla karşılaştırılır (AC-31) |
| Güvenlik uyarısı (2.4.1 + sabitleme) | ana dala göre yeni uyarı yok; ana dalda bugün çıkan `System.Text.Json` uyarısı (GHSA-8g4q-xg66-9fp4) kayboldu |
| Neden sabitleme | SDK 2.4.1 `10.0.14` sürüm ailesini getirir. İki yüksek dereceli hizmet durdurma uyarısı (CVE-2026-128145, CVE-2026-136570) 10.0.0–10.0.15'i etkiler, **düzeltme 10.0.16** |
| Yan etki | `Microsoft.Extensions.*` soyutlama paketleri 8.0.x → 10.0.14. Platform'un içine konsaydı anahtar kapalı olsa da bütün Platform'la canlıya giderdi. Ayrı süreçte yalnız o sürecin çıktısındadır; AC-63 bunu ölçer |
| Protokol sürümü | 2.4.1 hem eski el sıkışmayı (`initialize`, 2025-11-25) hem yeni oturumsuz sürümü (`server/discover`, 2026-07-28) yanıtladı. 1.4.2 yalnız eskisini anlar |
| Araç listesi kime göre değişir | yeni sürüm listenin bağlantıya göre değişmesini yasaklar, **yetkiye göre daralmasına izin verir**; §7.1 buna uyar |
| Durumsuz kip | çalıştı: `GET` 405 |
| Tanınmayan araç alanı | sessizce yok sayıldı → denetimi biz yazarız |
| Toplu istek (JSON dizisi) | 2.4.1: 400 (1.4.2: 500). Kapı denetimi yine yazılır; sürüme güvenilmez |
| Araçta fırlatılan hata | ayrıntı istemciye gitmedi |
| Türkçe harf | `\u0131` biçiminde kaçışlı yazıldı → kendi yazıcı ayarımız gerekir |
| Destek süresi | SDK politikası: önceki ana sürüm yalnız kritik düzeltme alır. .NET 8 desteği **2026-11-10'da bitti**; 2.5.0 `net8.0` hedefini bıraktı |
| **Ölçülmedi** | Claude Code'un 2.4.1 ile bağlanması; `Diten.Platform.McpServer`'ın tek başına derlenmesi (DL-1'in ilk adımı); yük altında başarım |

**Seçenekler (OQ-2). Karar (MOD-0024 ve Auth sahibi, 2026-12-29): ayrı süreç. SDK 2.4.1.**

| Seçenek | Sonuç |
|---|---|
| A. Platform içinde 2.4.1 (r8'in önerisi) | **kabul edilmedi:** paketler ve yükselttikleri sürümler bütün Platform'la canlıya giderdi |
| A'. Platform içinde 1.4.2 | kabul edilmedi: aynı neden; ayrıca yeni protokolü anlamaz |
| **B. Ayrı süreç** | **seçildi.** İki kuruluş yolu aşağıda karşılaştırıldı |
| C. Protokolü elle yazmak | seçilmedi: sürüm anlaşması ve hata biçimi bize kalır |

**Ayrı sürecin iki yolu** (kod okunarak ölçüldü, `e6ad6711d`; derleme koşulmadı). CT'nin seçimi (ii)'dir:

| Ölçüt | (i) Platform.Application ve Infrastructure'a başvuran proje | **(ii) Platform uçlarını HTTP ile çağıran ince süreç** |
|---|---|---|
| Kiracı ve izin kuralı tek kopya | **hayır.** Okuma kuralı ortak kalır, ama izin değerlendiricisi `Diten.Platform.API` projesindedir ve orada durması bilinçlidir (`services/Diten.Platform/src/Diten.Platform.API/Security/ClaimsActorPermissionContext.cs:9-15`); ya kopyalanır, ya taşınır, ya da API projesine başvurulur. Kimlik, kiracı ve yetki sırası da ikinci kez kurulur | **evet.** Hepsi Platform'da; süreç yalnız sorar |
| Denetim kaydı | süreç denetim kuyruğuna doğrudan yazar | Platform ucu yazar; "kayıt yoksa sonuç yok" kuralı tek yerde |
| Yeni paketler Platform'un çıktısına girmez | evet (başvuru yönü tek) | evet (hiç başvuru yok) |
| Yükselen paketlerle çalışan Platform kodu | Application ve Infrastructure bu süreçte `10.0.x` ailesiyle çalışırdı; ayrı test turu ister | yok |
| Arka plan işleri ikinci süreçte başlamaz | **kendiliğinden değil.** `runStartupMaintenance: false` verilse de üç iş başlar: `AuditOutboxWorker` (`services/Diten.Platform/src/Diten.Platform.Infrastructure/DependencyInjection.cs:595`), `OutboxPublisherWorker` (`services/Diten.Platform/src/Diten.Platform.Infrastructure/DependencyInjection.cs:703`), `WorkflowStartRecoveryCountingService` (`services/Diten.Platform/src/Diten.Platform.Application/DependencyInjection.cs:366`). Elle ayıklamak gerekir; sonradan eklenen iş sessizce ikinci kez başlar | evet; süreçte bu kod yok |
| İleride dışa açılan süreçte ne var | veritabanı bağlantısı ve simetrik imza anahtarı | ikisi de yok |
| Eksisi | yukarıdakiler | fazladan bir yerel çağrı; iki proje arasında sözleşme (AC-65); Platform'da dört yeni, kapalı uç |
| 8 Ocak | daha uzun: ayıklama, ikinci kimlik hattı, ayrı test turu | daha kısa (§19.3) |

**Platform'la canlıya giden:** denetleyici, kapı, iki sorgu ve okuyucu; hepsi kapalı ve yeni paketsizdir. MCP süreci DL-3'e kadar hiçbir canlı ortama kurulmaz.

**Ayrı sürecin getirdiği serbestlik:** .NET 10'a ve daha yeni SDK'ya geçiş artık yalnız bu süreci ilgilendirir (§20).

### 19.2 Uygulama sırası

1. **DL-1:** önce boş MCP projesi, AC-31 ve AC-63 → Platform: okuyucu, iki sorgu, denetleyici, kapı, örnek dosyalar → MCP süreci: başlangıç denetimi, kapı, istemci, üç araç; gerçek ağ testleri → CI satırları → betik, kılavuz, elle deneme. Örnek dosyalar yazılınca iki taraf ayrı oturumlarda da yürüyebilir.
2. **DL-2:** çağrı kaydı (yetki reddini de gören sonuç süzgeci, `IAsyncAlwaysRunResultFilter`), hız sınırı, durum süzgeci, değişenleri okuma; AC-5'in anlık görüntüsü bilerek yenilenir. İlk onay burada biter; sonra **dur**.
3. **DL-4 → DL-5 → DL-6:** bağımlı oldukları dilimler ana dala girince, yeni sürüm ve yeni onayla. Üçü de uydurma kiracıda ve yerel adreste denenir.
4. **DL-3:** en son; yeni sürüm ve yeni onayla.

**8 Ocak denemesinin kapsamı DL-1'dir:** yalnız içeride, üç okuma aracı, uydurma veri. DL-2 denemeyi bekletmez.

Uydurma kiracıyı platform yöneticisi var olan kiracı açma ekranından, adı "MCPDMO" ile başlayacak biçimde açar. Betik, görevleri var olan `POST api/v1/tasks` ucundan ve var olan görev eylemi uçlarından, uydurma kullanıcıların
token'larıyla açar (açan kişi ajanın yerini tutar; ikinci kullanıcı kabul eder, değiştirir, bitirir); veritabanına doğrudan yazmaz ve sunucuya tohum kodu eklemez. Betik, yazacağı Platform adresinde her token'la `GET …/access` sorar;
olumlu yanıt, uçların açık (yani test ortamı) ve kiracının uydurma olduğunu gösterir (§8). MCP sürecine ihtiyacı yoktur.

Denemede token komut satırına ya da herhangi bir dosyaya yazılmaz. Kurulum kılavuzu istemci ayarında yalnız ortam değişkeni başvurusu gösterir (`"Authorization": "Bearer ${WORKCENTER_MCP_TOKEN}"`), başvurunun kabukta açılmadan yazılmasını söyler ve deneme sonundaki token aramasını adım olarak içerir (AC-20).

### 19.3 Kod süresi tahmini

Süre, kodu yazan ajan oturumunun süresidir: yazım, derleme, testler, sabotajlar ve düzeltmeler. **İnceleme, onay, CI bekleme ve elle deneme hariçtir.**

Dayanak: artımlı Platform derlemesi 14 saniye (ölçüldü). CI'de Platform uygulama testleri 8–11, öteki üç Platform projesi yaklaşık 2'şer dakika. Yerel test süresi ölçülmedi. DL-1'de 30 ölçüt, 27 sabotaj satırı (en az 122 ayrı koşu) vardır; MCP tarafındakiler veritabanı istemez.
Paket yükseltmesi Platform'dan çıktığı için MDM ve Auth test turları düştü; yerine yeni proje, örnek dosyalar ve CI satırları geldi. Durum süzgeci DL-2'ye taşındı.

| Dilim | Tahmin |
|---|---|
| DL-1 | **4–6 saat** (r9'da 2,5–3,5 yazıyordu; iki yönlü örnekler, gerçek ağ testleri, kimlik ayrımı ve artan sabotaj koşuları eklendi) |
| DL-2 | 2–2,5 saat (durum süzgeci ve genişleyen örnekler) |
| DL-4 | 2–3 saat (iki görme kapsamı, metin okuma kademesi ve iki Auth anahtarı) |
| DL-5 | 1–1,75 saat (eşzamanlı sınır ölçümü eklendi) |
| DL-6 | 45–60 dakika |
| DL-3 | 3–5 saat; OQ-25 ve MOD-0017-FU02 DL-1 kapanmadan güvenilir değil |

DL-4, DL-5 ve DL-6 tahminleri, bağımlı oldukları kod henüz yazılmadığı için kabadır.

### 19.4 Plan kaynağı

Plan satırı bu oturumda verilmedi: `plan satırı yok`, `plan kimliği yok`.

### 19.5 Sürüm notları ve inceleme bulguları

**r5:** dört okuma aracı yerine yedi araç; okuma panodan "açtığım işler"e geçti; MOD-0024-FU01 bağımlılığı ve uzak modül çağrısı kalktı; DL-4 … DL-6; belirteç ve durum ucu tabloları sahibinde; SDK ölçümü düzeltildi; `IncludeDescriptionText` ayarı kalktı.

**r6:** r5 incelemesinin bulguları, dört sahip kararı ve MOD-0360-FU04 r4'ün `ReadScope` ayarı. Sorgu adları iki kapsama uysun diye değişti; değişenleri okuma DL-2'ye geçti.

**r7:** r6 incelemesinin dokuz bulgusu (hepsi doğrulandı) ve üç sahip kararı: birimin tanımı, ekranda görev okuma, deneme bilgisayarı. Araçlar, dilimler ve kapsamlar değişmedi.

**r8:** altı sahip kararı (S-K7 … S-K12) ve r7 incelemesinin iki düşük bulgusu. Metin okuma kademesi **DL-4**'e, bekleyen taslak sınırı **DL-5**'e yazıldı; DL-1 ve DL-2'nin araçları, alanları, ölçütleri ve sabotajları değişmedi. Yorum okuma bilerek DL-1'e alınmadı: ilk deneme ajanın kendi işlerini okur ve
o işlerin açıklaması orada zaten döner.

**r9:** MOD-0024 ve Auth sahibinin dört cevabı: ev MOD-0024 (OQ-1), sunucu ayrı süreçte (OQ-2), ajana dar okuma anahtarı (OQ-14), ilk dilimde kalıcı port yok (OQ-24). Tasarım değişti: MCP dili ayrı süreçte, bütün kurallar Platform'un kapalı uçlarında. Araç sözleşmesi (§3.1 … §3.4) değişmedi; yalnız `states` süzgeci DL-2'ye geçti.
Yeni: AC-63 … AC-66, S-61 … S-64, OQ-24, OQ-25. Sahibin "İşlerim" sınırı S-K10'a işlendi. **r10:** r9'un tam incelemesi. Tasarım, araçlar ve alanlar değişmedi; ölçütler ve iki süreç arasındaki sözleşme sıkılaştı. Yeni: AC-67, AC-68, S-65 … S-67.

**r11:** MOD-0024-FU03 r6 ile uyum ve OQ-4'ün kapanması. DL-1'in kapsamı büyümedi; öneriye bağlı her madde MOD-0024-FU03 DL-5'in ana dala girmesine bağlıdır ve bu paketin DL-4 ya da DL-5'indedir.

| Madde | Değişiklik | DL-1'i etkiler mi |
|---|---|---|
| H-1 | Onay bekleyen öneri tek durumda: `pending_acceptance` (AC-48) | hayır; DL-5 |
| H-2 | Önerilen kişi ve havuz `Proposal` içinden okunur; onaycı verilmez (§3.2, AC-45) | hayır; DL-4. DL-1'in uydurma verisinde öneri yoktur, okuma kuralı aynıdır |
| H-3 | `EvidenceText`, `TASK_PROPOSAL_PENDING_LIMIT` (§3.3, §4, §7) | hayır; DL-5 |
| H-4 | Onay bekleyen öneri ile kabul bekleyen iş `proposal_decision` ile ayrılır (§3.4, §4) | yalnız bir ad: DL-1'in `not_available_yet` listesine girer (AC-44); durum sözlüğü değişmez |
| H-5 | "kabul" → "onay" (S-K8, AC-50, AC-59, S-58) | hayır; DL-5 |
| H-6 | Gözden geçireni onaycı seçer; yanıt bekleniyor (§3.3, OQ-13) | hayır; DL-5 |
| H-7 | "belirtilmedi" = `none` (§3.3, AC-45, AC-49) | hayır; DL-4, DL-5 |
| H-8 | Geri verilen iş onaycıya döner; sahip yanıtı bekleniyor (§3.4) | hayır; DL-4 |
| OQ-4 | Kayıt yazılamıyorsa sonuç verilmez (AC-22, onay notu, DL-2 satırı) | hayır; DL-2'nin ön koşulu kalktı. DL-1'de çağrı kaydı yoktur, yalnız uydurma veri okunur (§21) |

**r12:** künye `ready-for-dev` oldu, onay notu dilim tablosuyla eşlendi, r11 incelemesinin üç küçük bulgusu kapandı (S-19, AC-49, OQ-4 satırı). MOD-0024-FU03 r7'nin bildirimleri DL-5'in bekleme koşuluna bağlandı.

Aşağıdaki eski bulgu satırları o günkü tasarımı anlatır; süreç içi kapı, araçtaki ikinci kilit (F-2), bağımlılık listesi (F-3), izinsiz araç denetimi (C-5) ve betiğin sunucu adı denetimi (C-7) yerini §10, §14 ve AC-17'deki kurallara bıraktı.

| Bulgu | Kapanış | Yer |
|---|---|---|
| F-1 | `System.Text.Json` 10.0.16 doğrudan sabitlenir; uyarı karşılaştırması ve sabotajı | §5, §19.1, AC-31, S-28 |
| F-2 | Yol eşleşmesi, dört yol biçimi; araçta ikinci kilit | §10, AC-3, AC-4, AC-35 |
| F-3, F-20 | Araç ve eşleyici bağımlılıkları kapalı liste; metot parametreleri dahil | §3.1, AC-32, S-29 |
| F-4, F-19 | r5'te konusu kalktı (iki araçlı DL-1, cevap vermeyen uzak kaynak) | — |
| F-5 | Uydurma kiracı kanıtı: değişmez kiracı kodu | §8, AC-33, S-30 |
| F-6 | AC-18'e iki test projesi, gerçek açılış ve JSON testleri | AC-18 |
| F-7, F-8, F-21 | Belirteç ve durum ucu tek sahipte; kesme bir sonraki çağrıda; servis kimliği | §7.1, AC-27, AC-28, AC-39, AC-40 |
| F-9 | Test örneği değişti | §17 |
| F-10, F-11 | Maskeli ad ve e-posta yazıldı; yalnız `Queued` başarı | §21, AC-22 |
| F-12 | Hata kodu eşlemesi; yapısal kişi alanı ayrımı | §3.2, §4, AC-12 |
| F-13, F-18, F-23 | Eksik kollara sabotaj; kapının reddi kendi koduyla ayrılır | §10, §17.1 |
| F-14 | Destek süreleri ve seçenekler | §19.1, OQ-2 |
| F-15, F-22 | Yalnız yerel adres; üç dinleme kaynağı | §8, AC-34, S-31 |
| F-16 | Hız sınırı kiracı + kullanıcı | §8, AC-24, S-21 |
| F-17 | Süre yeniden hesaplandı | §19.3 |
| **F-24** | Listede olmayan test kiracısı etkin ve doğru kodludur; yoksa öteki denetimler S-4'ü gizlerdi | AC-4, S-4 |
| **F-25** | Doğru anahtarla imzalanmış RS384 ve PS256 ölçülür | AC-40, S-39 |
| **F-26** | Süresi dolan bağlantı 401; tanınmayan `kid` ve okunamayan liste 503; alınamayan servis belirteci 503 | §7.1, AC-28, AC-39, AC-40, S-38, S-39 |
| **B-1** | Doğrulandı: izin REST ucunda sorulur, araç oradan geçmez. Her araç izni komuttan önce kendisi sorar; izni yazılmamış araçla servis başlamaz | §3.1, §14, AC-6, AC-9, AC-58, S-6, S-9, S-57 |
| **B-2** | Doğrulandı. Sahiplik `own_only` okuma sorgusuyla sorulur; istisna yazıldı, yalnız not aracı içindir | KR-3, §3.1, AC-52, S-51 |
| **B-3** | Doğrulandı: yeni görevde değişme zamanı boş. Açılış zamanı geçerli; silinen alt görev kapsandı; silinen görev bilinen sınır; değişenleri okuma DL-2'de | §8, AC-42, S-41 |
| **B-4** | Eşleme tablosu; kabul bekleyen kişi ayrı alanda | §3.2, §3.4, AC-43, AC-45 |
| **B-5** | Doğrulandı: 60 karakterden uzun değer saklanmaz. Cümle düzeltildi; kapı retlerinin kaydı kararlaştırıldı | §21, AC-55, S-54 |
| **B-6** | Doğrulandı. MOD-0017-FU02'ye yazılacak değişiklik adlandırıldı; o paketin ajan hesabını zaten tanımladığı düzeltildi | §7, §7.1, OQ-12, OQ-14 |
| **B-7** | İki çelişki açık karar oldu | OQ-17, OQ-18 (ikisi de sonra kapandı), AC-59 |
| **B-8** | Gerçek bağlayıcı denemesi; öneri ile karar ayrıldı; gelen paketler yazıldı; AC-14 en dolu veriyle (25 dolu kalem sığmıyor) | AC-60, KR-1, KR-8, §8, §19.1, AC-14 |
| **C-1** | Etkin zaman üç kaynakta da uygulanır; iki yeni kol | §8, AC-42, S-41 |
| **C-2** | Durum türetimi Application'da tek işlev; süzgeç ve DTO onu çağırır | §3, §4, §5, §10, AC-43, AC-44, S-42 |
| **C-3** | MDM testleri ve önce `Release` derlemesi | AC-18, §17.2 |
| **C-4** | Metin kararı alan bazında, o alanı en son değiştirene göre | §3.2, AC-13, S-13 |
| **C-5** | İzinsiz araç denetimi yalnız ayar açıkken; kapalıyken kapı MCP servisi çözmez | §8, §14, AC-1, AC-6, S-1, S-6 |
| **C-6** | IIS altında açılmaz; "varsayılan yereldir" yalnız Kestrel için | §8, AC-34, S-31 |
| **C-7** | Betik sunucu adını her token'la `/mcp` üzerinden doğrular | §19.2, AC-17, S-17 |
| **C-8** | Geri çekilen talep kendi satırında | §4, AC-43, S-42 |
| **C-9** | MOD-0360-FU04 r5'e göre güncellendi; birimin tanımı sahip kararı | S-K1, S-K5, §7, §10, OQ-17 |
| **D-1** | Ekrandaki görme kapsamı sahip kararı oldu; ayrı iş ve yetki kapısı yazıldı | S-K11, §7, OQ-20 |
| **D-2** | Hazırlık listesindeki inceleme satırı güncellendi | §18 |
| **E-1** | Örnek dosyalar isteği de taşır, iki yönde ölçülür; tanınmayan ve eksik alan hatadır; CI satırının yolları; DL-2 örnekleri | §10, §5, AC-65, AC-18, S-63, S-67 |
| **E-2** | Doğrulandı: oturumla yetinen uçların listesi sabittir; `…/access` bilerek eklenir | §5, AC-18 |
| **E-3** | Ağ davranışı gerçek Kestrel ve üretim işleyicisiyle, token doğrulaması gerçek Platform hattında ölçülür | §17, AC-3, AC-15, AC-34, AC-64, S-15, S-31, S-62 |
| **E-4** | İki Platform gerekçe kodu ve araç karşılıkları; hata gövdeleri örnekte | §4, §12, AC-41, AC-65, AC-66, S-40 |
| **E-5** | İstek başına kimlik; `…/access` yanıtı saklanmaz | §8, AC-67, S-65 |
| **E-6** | `X-Tenant-Id` sabotajı, başlığı istemcinin kendisinin eklemesi oldu | S-62 |
| **E-7** | Doğrulandı: varsayılan kiracı kapalıyken ara katman 400 verir; süreç yalnız 200'ü olumlu sayar | §10, AC-3, AC-4, AC-64, S-3 |
| **E-8** | Çağrı kaydı kapıdan geçen çağrı içindir | AC-21 |
| **E-9** | Doğrulandı: üç yol kod sahibi onayı ister | §6, §18, AC-19 |
| **E-10** | Süre yeniden hesaplandı | §19.3 |
| Ek maddeler | Platform kapısında yerel adres (seçim gerekçeli); token yalnız değişken adıyla ve dosya araması; izinsiz token kolu; AC-32 ve AC-34'ün eksik sabotajları; belirteç değişiminin koşulları; MOD-0360-FU04 r10 ve MOD-0017-FU02 r4 ile üç uyum notu | §2, §7, §8, AC-68, S-66; §19.2, AC-20; AC-1, S-1; S-29, S-31; §7.1, OQ-25 |

## 20. Follow-up Items

- Kayıttaki adın içeriğe uydurulması (ayrı kayıt işi).
- MOD-0024-FU03 ve MOD-0017-FU02'nin sonraki sürümlerine §7'deki istekler.
- İlk sürümde olmayan bilgiler (§3.4), toplantılar, yinelenen işler, kanıt bağlantısı.
- Çalışanın kendi işleri ve takvimi için araçlar: yalnız yeni sahip kararıyla (S-K4).
- **Ekranda görev okuyan ajana `ReadScope`'un uygulanması (S-K11) ve "İşlerim" listesinin ajan için sınırlanması (S-K10):** MOD-0024'te ayrı takip paketi; öneri ve yetki kapısı §7'de.
- **Bağlantıyı kuracak tarafa bildirilecekler** (kılavuza da yazılır): öneri sınırı günlük değil, aynı anda bekleyen 21 taslaktır; sınırdaki öneri ertesi güne aktarılmaz, hata döner; onay ya da ret yer açınca istemci yeniden gönderir · birimdeki başka işlerin başlığı döner, açıklama ve yorum ayrı yetki ister (`text_access`) · yeni yorum `changed_since` ile gelmez · sözleşme değişikliği 30 gün önce bildirilir; yeni alan ve güvenlik düzeltmesi beklemez.
- MOD-0294 açılınca devir (§0).
- MCP sürecinin .NET 10'a ve yeni SDK'ya geçişi: yalnız bu süreç; DL-3'ten önce değerlendirilir.

## 21. Audited Events

Bu paket **yazma komutu eklemez**. Yazma araçlarının çağırdığı komutların olayları sahibi paketlerdedir (MOD-0024-FU03 §21; not: MOD-0024). Araç çağrısının kendisi ayrıca kaydedilir, çünkü çağıran bir yapay zekâ istemcisidir.

| Komut | Olay adı | Nesne (tür) | Yol | Önceki/sonraki ya da değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| — (yazma komutu yok) | — | — | — | — | — |
| okuma: üç araç (DL-2) | `work-center.mcp.tool-called` | `McpToolCall` | a — doğrudan `IAuditService` | araç, kalem kimlikleri, sonuç kodu, süre; DL-3'te `client_id`, `grant_id`, `jti`, `account_kind` | — |
| yazma: dört araç (DL-5, DL-6) | `work-center.mcp.tool-called` (niyet ve sonuç) | `McpToolCall` | a — doğrudan `IAuditService` | araç, görev kimliği, değişen alanların **adları**, sonuç kodu | — |

- Kaydı Platform ucu yazar; MCP süreci denetim kaydı yazmaz. Her aracın tek ucu olduğu için araç adı istekten değil uçtan bilinir.
- Kategori `Integration`, aktör türü `AuditActorTypeResolver`'dan (`services/Diten.Platform/src/Diten.Platform.Application/Contracts/Audit/AuditActorTypeResolver.cs:25`).
- Her çağrı kendi `EventId`'sini taşır. Yoksa aynı istek numaralı iki aynı çağrı tek kayda düşer (`services/Diten.Platform/src/Diten.Platform.Application/Features/Audit/AuditService.cs:70-79`).
- **Yazılmayanlar:** başlık, açıklama, not metni, araç girdisi, imleç, token, **ham** e-posta ve ad. Ortak denetim, çağıranın e-postasını ve adını maskeli yazar
  (`services/Diten.Platform/src/Diten.Platform.Application/Features/Audit/AuditOutboxPayload.cs:62-63`); bu değişmez.
- **Önceki ve sonraki değer:** kısa alanlarda (tarih, öncelik, hedef) sahibi komutun geçiş kaydındadır ve aynı istek numarasıyla bağlanır. **60 karakterden uzun metinde değildir:** geçiş kaydı yalnız "değişti" yazar
  (`services/Diten.Platform/src/Diten.Platform.Domain/Entities/Tasks/TaskFieldDiff.cs:101-117`). Yani ajan uzun bir başlığı ya da açıklamayı düzeltince eski metin hiçbir kayıtta kalmaz; yalnız son metin görevdedir. Eski metin istenirse sürüm saklamak
  MOD-0024-FU03'ün işidir (OQ-13).
- **Kapının 403 ve 400 retleri (CT kararı):** DL-2'de merkezi kayda **yazılmaz**, uygulama günlüğüne yazılır (AC-55). Reddedilen kiracının denetim kaydına yazmak, izinsiz çağrının o kiracıya veri yazması olurdu.
  DL-3'te kiracısı ve bağlantısı doğrulanmış retler (`AGENT_ACCOUNT_REQUIRED`, `insufficient_scope`) merkezi kayda da yazılır; hesap ve kod başına dakikada en çok bir kayıt. Ölçütü DL-3 sürümünde yazılır.
- 401 ve 429 merkezi kayda yazılmaz (kaydı şişirme yolu olmasın); uygulama günlüğünde kalır. DL-1'de çağrı kaydı yoktur: yalnız uydurma veri okunur.
- Denetim altyapısı var: `tests/architecture/audit-ledger/Diten.Platform.md`, `platform-merkezi`. Defter satırı değişmez.

## Page Help (UXH-001)

Yeni sayfa yok; yardım metni ve tur yok.

## Açık kararlar

| Kimlik | Konu | CT önerisi | Karar veren | Neyi durdurur |
|---|---|---|---|---|
| OQ-1 | İş MOD-0294 yerine MOD-0024 altında mı | **kapandı** (MOD-0024 ve Auth sahibi, 2026-12-29): evet; MOD-0294 açılınca devir (§0) | — | — |
| OQ-2 | Yeni bağımlılık nerede dursun | **kapandı** (MOD-0024 ve Auth sahibi, 2026-12-29): Platform'un içinde değil, ayrı süreçte. SDK 2.4.1. Kuruluş yolu CT'nin seçimidir: ince süreç (§19.1) | — | — |
| OQ-3 | Uydurma kiracıya gerçek veri yüklenmediğini kim denetler. ("Hangi bilgisayar" kısmı **kapandı**: sahip kararı, S-K6. İstemci ile Platform o bilgisayarda birlikte çalışır) | paket sahibi, her elle denemeden önce | paket sahibi | DL-1'in elle denemesi (AC-20) |
| OQ-4 | Çağrı kaydı yazılamazsa sonuç verilsin mi | **kapandı:** hayır; kayıt yazılamıyorsa sonuç da verilmez (AC-22). Yazma aracında komutun da gönderilmemesi (AC-51) CT kararıdır | — | — |
| OQ-5 | İşi tutan kişi yanıtta nasıl görünsün | **kapandı** (sahip, 2026-12-29): yalnız numara, ad yok (S-K2) | — | — |
| OQ-6 | Dış yol: ters vekilden doğrudan `/mcp` mi, Gateway rotası mı | doğrudan MCP sürecinin `/mcp` yolu; Platform'un hiçbir yolu açılmaz | Auth sahibi, canlı yayın sorumlusu | **DL-3** |
| OQ-7 | Hesap ve bağlantı durumu nereden sorulur | **kapandı** (CT, 2026-12-29): her çağrıda Auth'un durum ucu (§7.1) | — | — |
| OQ-8 | Uzak modüllere token iletimi | **konusu kalktı** (r5): araçlar uzak modül çağırmaz (§8) | — | — |
| OQ-9 | Gerçek verinin dışarıdaki istemciye gitmesi: durum, tarih, kişi numarası, ajanın kendi metinleri; geniş kapsamda birimin işleri ve başlıkları; metin anahtarıyla açıklama ve yorumlar. Bu metinlerde kişi adı geçebilir ve ayıklanmaz (§3.2) | karar verilene kadar kapalı | yönetim | **DL-3** |
| OQ-10 | Durum ucu, kesilen bağlantıyı hangi alandan tanır | **kapandı** (CT, 2026-12-29): `grant_id` (MOD-0017-FU02 §8.1) | — | — |
| OQ-11 | Çalışanın kendi işleri ve takvimi için araç | **kapandı** (sahip, 2026-12-29): şimdi yok (S-K4) | — | — |
| OQ-12 | MOD-0017-FU02 insan ve ajan hesabıyla bağlanmayı ve tek kapsamı (`workcenter.read`) tanımlıyor; bu paketin araçları dört kapsama ayrılıyor ve `/mcp` yalnız ajanı kabul ediyor | FU02'nin sonraki sürümü dört kapsam adını alsın (`reference.read`, `workitems.read`, `workitems.propose`, `workitems.comment`); insan hesabıyla bağlantı canlıda kapalı kalsın, yalnız testte kullanılsın. OQ-14 gereği aynı sürümde aranan izin de değişsin | Auth sahibi | **DL-3** |
| OQ-13 | Öneri kaydında S-K3 dışında kalanlar: ajanın kendi son metni, gözden geçirenin onay anında onaycı tarafından seçilmesi, doğrulanmamış tarihin SLA başlatmaması; kanıt metni, karar notu, gizlilik işareti, alt görev, uzun metnin eski hâli | ilk üçü MOD-0024-FU03'e girsin (orada A-10; GMG-ERP'nin yanıtı bekleniyor); ötekiler ilk sürümde olmasın ve `not_available_yet` içinde görünsün | MOD-0024 sahibi | DL-4, DL-5 |
| OQ-14 | Ajan hangi anahtarla okusun | **kapandı** (MOD-0024 ve Auth sahibi, 2026-12-29): kendine ait dar bir okuma izni. Anahtar `platform.tasks.agent.read`; yalnız `api/v1/agent-work-items` uçlarını açar, ekran yetkisinden (S-K5) ayrıdır. DL-4 açar ve ajan izin sınırına ekler. **MOD-0017-FU02 değişir** (§7) | — | — |
| OQ-15 | Ajan yalnız kendi önerilerini mi, biriminin bütün işlerini mi görsün | **kapandı** (sahip, 2026-12-29): ikisi de olabilir, ajanın yetkisine göre (S-K1). Ayar ve dar varsayılan MOD-0360-FU04'te, süzen kural burada (§10) | — | — |
| OQ-16 | Araç sözleşmesi değişirken ne kadar önce haber verilsin (KR-8) | **kapandı** (sahip, 2026-12-29): 30 gün; yeni alan ve güvenlik düzeltmesi beklemez (S-K9) | — | — |
| OQ-17 | Ajan hesabı Diten'in normal giriş ekranından da girebilsin mi | **kapandı** (sahip, 2026-12-29): girebilir; görev okuma yetkisi verilmişse ekranda da okur (S-K5) | — | — |
| OQ-18 | Öneri sınırı dolunca ne olsun | **kapandı** (sahip, 2026-12-29): sınır günlük değil, ajan başına bekleyen 21 taslaktır; 22.si anlaşılır hata alır (S-K8) | — | — |
| OQ-19 | Birimin bütün işlerini gören ajan, insanın yazdığı metni de görsün mü | **kapandı** (sahip, 2026-12-29): başlığı görür; açıklama ve yorumu yetkisi varsa görür (S-K7). Anahtarın adı OQ-23, gerçek veri OQ-9 | — | — |
| OQ-20 | Görev okuma yetkisi verilen ajan ekranda da yalnız izinli olduğu işleri mi görsün | **kapandı** (sahip, 2026-12-29): evet; hazır olana kadar hiçbir ajana ekranda görev okuma yetkisi verilmez (S-K11, §7) | — | — |
| OQ-21 | Ajan ekranda yorum yazabilsin mi | **kapandı** (sahip, 2026-12-29): yazabilir (S-K12) | — | — |
| OQ-22 | Reddedilen taslak ne zaman yer açsın | **kapandı** (sahip, 2026-12-29): hemen (S-K8) | — | — |
| OQ-23 | Metin okuma anahtarının adı | `platform.tasks.agent.read-text`, `platform.tasks.agent.read`'in üstüne verilir (§14) | MOD-0024 ve Auth sahibi | DL-4 |
| OQ-24 | MCP sürecinin portu | **kapandı** (MOD-0024 ve Auth sahibi, 2026-12-29): ilk dilim yalnız bizim bilgisayarda, test ortamında, uydurma veriyle çalışır ve kalıcı port almaz. Kalıcı portu canlıdan önce o verir, `AGENTS.md` üzerinden (DL-3'ün bağımlılığı, §7) | — | — |
| OQ-25 | Dışa açılınca MCP süreci Platform'u hangi kimlikle çağırsın (§7.1) | MOD-0017-FU02 AK-A10 ile aynı soru, bir kez sorulur. Öneri: Auth, bağlayıcı belirtecini yalnız Platform için geçerli çok kısa ömürlü belirteçle değiştirsin; Platform da ayrı kitleyi tanısın (küçük değişiklik, DL-3); beş koşulu §7.1'dedir (yalnız bağlayıcı anahtarları, yalnız `api/v1/agent-work-items`, dört kimlik alanı, sürecin kendi servis kimliği, Platform'un canlı açılış koşulu) | Auth sahibi | DL-3 |

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Çekirdek ve 8 Ocak denemesi: ayrı MCP süreci, Platform'da kapalı okuma uçları ve kapısı, iki okuma sorgusu (dar kapsam), üç okuma aracı, uydurma veri betiği (AC-1 … AC-6, AC-9, AC-11 … AC-20, AC-31 … AC-35, AC-41, AC-43, AC-44, AC-63 … AC-65, AC-67, AC-68; S-1 … S-6, S-9, S-11 … S-17, S-28 … S-32, S-40, S-42, S-43, S-61 … S-63, S-65, S-66) | Owned Objects, Araçlar, Yanıt alanları, Entity Fields, Runtime Constraints, Backend File Convention, Validation Rules, Failure Path to Verify, Authorization Convention, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-2 | Çağrı denetim kaydı, kullanıcı başına 60/dakika sınırı, durum süzgeci ve değişenleri okuma (AC-19, AC-21 … AC-24, AC-42, AC-55, AC-65, AC-66; S-18 … S-21, S-41, S-54, S-64, S-67). DL-1'e dayanır; açık soru beklemez (OQ-4 kapandı) | Owned Objects, Yanıt alanları, Runtime Constraints, Failure Path to Verify, Audited Events, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-4 | **Başlatılamaz: MOD-0024-FU03 DL-1, DL-4, DL-5 ve MOD-0360-FU04 DL-1, DL-2 bekleniyor; OQ-13, OQ-23.** Okuma araçlarına öneri bilgisi, iki görme kapsamı, metin okuma kademesi ve ajanın iki okuma anahtarı (AC-19, AC-45 … AC-47, AC-56, AC-57, AC-61; S-44 … S-46, S-55, S-56, S-59). DL-2'ye dayanır | Araçlar, Yanıt alanları, Entity Fields, Authorization Convention, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-5 | **Başlatılamaz: DL-4'ün bekledikleri; MOD-0024-FU03'ün bekleyen taslak sınırı (§7) ve o paketin r7 §7'sindeki dört bildirim. O paketin öneri kararları (önce kimin onaylayacağı, devralma, geri verilen iş, ret nedeni) açıktır; buradaki öneri metni onlar kapanınca yeniden yazılır.** Öneri açma ve düzeltme araçları (AC-19, AC-48 … AC-51, AC-58, AC-59, AC-62; S-47 … S-50, S-57, S-58, S-60). DL-4'e dayanır | Araçlar, Validation Rules, Failure Path to Verify, Authorization Convention, Audited Events, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-6 | **Başlatılamaz: ayrıca MOD-0024-FU03 DL-8 bekleniyor.** Not ve kapanış önerisi araçları (AC-19, AC-52, AC-53, AC-58; S-6, S-51, S-52, S-57). DL-5'e dayanır | Araçlar, Validation Rules, Failure Path to Verify, Audited Events, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-3 | **Başlatılamaz: MOD-0017-FU02 DL-1 ve DL-2, MOD-0360-FU04 DL-3, kalıcı port ve OQ-6, OQ-9, OQ-12, OQ-25 bekleniyor.** Dışa açılma: OAuth token'ı, kitle, kapsam ve hesap türü, metaveri, 401 başlığı, servis kimliği, durum ucu, Production (AC-19, AC-25 … AC-28, AC-30, AC-39, AC-40, AC-54, AC-58, AC-60; S-22 … S-25, S-27, S-36, S-38, S-39, S-53). DL-4'e dayanır; DL-5 ve DL-6 olmadan da açılabilir, o zaman yalnız okur | Dependencies, MOD-0017-FU02 ile sınır (DL-3), Authorization Convention, Gateway / API Routing Decision, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
