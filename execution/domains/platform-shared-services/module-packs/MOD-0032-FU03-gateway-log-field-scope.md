---
id: MOD-0032-FU03
name: Gateway Log Field Scope
domain: platform-shared-services
service: Diten.ApiGateway
shell: none
golden_reference: none
entity_base: none
status: draft
owner: gateway-owner (MOD-0032 sahibi)
branch: docs/pss/mod-0032-fu03-gateway-log-field-scope
started: 2026-12-25
target: 2026-12-29
form_field_count: 0
parent: MOD-0032
---

# MOD-0032-FU03 — Gateway Log Field Scope (Gateway günlük alan kapsamı)

> **`draft`: kod izni değildir.** Kod için paket `approved` / `ready-for-dev` olmalı, bağımsız inceleme (CT-APR-02)
> yapılmalı ve CT-APR-01 onay satırı bulunmalıdır: `python3 scripts/pack_approval.py check <paket>` onaylı (çıkış 0)
> demelidir. **Onay satırı yoksa kod yok.**
>
> **Durum notu (r3, 2026-12-25).** Bağımsız inceleme: r1 UYGUN DEĞİL → r2 KOŞULLU (engel yok). Kayıtlar yereldir. Bu
> revizyon r2 bulgularını ve CT · Destek'in 2026-12-25 kararlarını işler (Açık kararlar). CT kararıyla r3, tur bütçesinin
> üçüncü turunda tam bağımsız incelemeden geçer (CT-APR-02).
>
> **Dallar.** Künyedeki `branch` paket metninin dalıdır. Kod dalı DL-1'in başında ayrıca açılır; öneri
> `feature/pss/mod-0032-fu03-gateway-log-field-scope` (`module-pack-standard.md` §2 biçimi). Kod dalı ana daldan
> (`origin/main`) açılır; açıldığı commit AC-5 ve AC-6'nın `<taban>`'ıdır.
>
> **Tarihler.** `target: 2026-12-29` paketin hedefidir (inceleme + onay). Kodun hedefi ilk gerçek çalışan verisinin
> sisteme girmesinden öncedir: **2027-01-10**.
>
> **Risk.** İşletme riski düşük-orta (trafik değişmez, yalnız günlük metni değişir). Onay katmanı yine de **yüksek**tir,
> çünkü değişiklik ağ geçidine dokunur (`module-pack-standard.md` Bölüm 16 "Sürüme bağlı onay": gateway değişikliği yüksek
> risktir). Onaylayıcı `execution/approvals/approvers.tsv`'de `high = evet` olan ve paketi yazmamış biridir; onay satırı
> yazılırken ölçülür.
>
> **DCP-002 kimlik notu (CT, 2026-12-25, HEAD `bbcf42ba2`):**
> `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0032-FU03 --name "Gateway Log Field Scope" --parent MOD-0032`
> → `OK  MOD-0032-FU03: proven against Blueprint/registry.` (çıkış 0). `git log --all --oneline -S "MOD-0032-FU03"` boş.
> Bu yazar ön kontrolü ve keşfi yeniden koşmadı; sonuçlar CT ölçümündendir. Kayıtta (`execution/registries/module-id-registry.md`)
> ana modül `:133`, `MOD-0032-FU1` (`[Non-executable]`, başka iş) `:134`; `MOD-0032-FU03` satırı yok (numaralı okuma, bu
> yazar). Kayıt satırı ayrı değişiklikle yazılır (Açık kararlar (d)).
>
> **Keşif (`--discover`, CT 2026-12-25):** iki koşu (rapor-sha256 `8f992873…0c791` ve `c6ba2b41…7d08`); mükerrer paket ya
> da iş bulunmadı.
>
> **Golden Reference kararı.** Yeni sayfa, DataTable, varlık, uç ya da kalıcı kayıt yok: `shell: none`,
> `golden_reference: none`, `entity_base: none`, `form_field_count: 0` bilinçli. `data_mode` yazılmaz (liste ekranı yok).
>
> **Ölçüm tabanı.** Aksi yazılmadıkça her `dosya:satır` bu dalda @`bbcf42ba2` (= `origin/main`) numaralı okumayla alındı.
> Derleme, test ya da servis koşturulmadı.

## Module Summary

**Hedef davranış:** Gateway günlük olaylarının hiçbir alanı istek adresinin sorgu metnini taşımaz; yol ve durum kodu
kalır.

**Gerekçe:** İstek adresinin sorgu metni kullanıcının ekrana yazdığı serbest metni (ör. arama kutusu, `?q=<ad>`) taşıyabilir.
OBS-001 (`.antigravity/rules/logging-observability.md:17`) kişisel verinin günlükte düz metin olarak bulunmamasını ister. Ağ
geçidi bütün ön yüz isteklerinin tek girişidir; kural orada bir kez uygulanınca bütün rotaları kapsar. Yol ve durum kodu
hata ayıklama için yeterlidir; ilişki `CorrelationId` ile kurulur.

**Nasıl:** Ağ geçidine **tek bir Serilog enricher'ı** eklenir. Enricher her günlük olayının metin değerlerinde, metindeki
ilk `/`'tan sonra gelen ilk `?`'ten **metnin sonuna kadar** olan kısmı sabit bir yer tutucuyla değiştirir; `?` ile başlayan
değeri tümden yer tutucuya çevirir. Aşağı akışa giden trafik değişmez: sorgu servise bugünkü gibi ulaşır.

**Kullanıcı:** Yeni ekran, uç, metin yok. Kullanıcı farkı görmez.

## Ownership and Boundaries

**Kapsam içi**

- `gateway/Diten.ApiGateway/Observability/` altında tek yeni enricher sınıfı.
- `Program.cs`'te enricher'ın tek kayıt satırı.
- `gateway/Diten.ApiGateway.Tests/` altında yeni testler (birim + gerçek `Program.cs` üzerinden).
- **İstisna kanalının ölçümü** (aşağı akış istisnası AC-3, genel istisna yolları İ7). Ölçüm DL-1'dedir. Enricher'ın
  erişemediği bir alanda sorgu metni görülürse DL-1 durur ve DL-2 açılır (Teslim dilimleri).

**Kapsam dışı**

- `gateway/Diten.ApiGateway/ocelot.json` (yalnız `integration-agent`; gerek de yok — Gateway / API Routing Decision).
- `services/**` ve `services/Diten.Platform.Common/**` (ortak redactor ve ortak enricher değişmez).
- Öteki servislerin günlükleri: kapsam dışı, ayrı iş (Açık kararlar (c)).
- İstek günlüğünün `RequestPath` alanı (yolun kendisi kimlik taşıyabilir; MOD-0032-FU02 Açık kararlar (d) ile aynı konu,
  ayrı iş — Follow-up Items).

**Sahiplik:** Ağ geçidi MOD-0032'dir; paketin sahibi MOD-0032 sahibidir (künye).

## Owned Objects

| Tür | Ad | Durum |
|---|---|---|
| Serilog enricher | `GatewayQueryStringLogEventEnricher` (`gateway/Diten.ApiGateway/Observability/`), `ILogEventEnricher` | yeni |
| Yer tutucu sabit | `GatewayQueryStringLogEventEnricher.QueryPlaceholder` = `"?[QUERY_REMOVED]"` (Açık kararlar (b), kapandı) | yeni |
| Kayıt satırı | `Program.cs`'te `.Enrich.With<GatewayQueryStringLogEventEnricher>()` | yeni satır |
| Yazma komutu / izin anahtarı / uç / resx | — | yok |

## Entity Fields

Yeni varlık, koleksiyon, dizin ya da kalıcı alan yok. Enricher durum tutmaz.

## Repo Scope

### DL-1 — enricher + kayıt satırı + testler

- `gateway/Diten.ApiGateway/Observability/GatewayQueryStringLogEventEnricher.cs` — (yeni). Runtime Constraints "Kesme kuralı".
- `gateway/Diten.ApiGateway/Program.cs` — **tek satır, tek yer:** `.Enrich.With<GatewayQueryStringLogEventEnricher>()`,
  `.Enrich.WithMachineName()` (`:68`) satırının hemen altına, yani `.Enrich.With<SensitiveDataLogEventEnricher>()` (`:69`)
  satırının hemen üstüne. Böylece `.Enrich.FromLogContext()`'ten (`:67`) sonra koşar (bağlam özellikleri de taranır) ve
  ortak enricher değerleri kırpılmış görür. Ad alanı `Diten.ApiGateway.Observability` `Program.cs:3`'te zaten içeri
  alınmış; `using` eklenmez.
- `gateway/Diten.ApiGateway.Tests/Mod0032Fu03GatewayQueryStringLogEventEnricherTests.cs` — (yeni) birim.
- `gateway/Diten.ApiGateway.Tests/Mod0032Fu03GatewayLogFieldScopeTests.cs` — (yeni) gerçek `Program.cs` üzerinden. Sınıf
  `GatewayProgramCollection`'a girer (`GatewayPipelineCorrelationTests.cs:61-62`, `DisableParallelization = true`), çünkü
  `Program.cs` Serilog'u süreç düzeyinde kurar ve günlük yakalama konsolu kullanır (Açık kararlar (h)). Konak, aynı
  dosyada `GatewayProgramHost` desenini (`GatewayPipelineCorrelationTests.cs:72-158`) izleyen yalnız teste ait küçük bir
  konaktır (Açık kararlar (g)). Aşağı akış yerine geçen son global delegating handler (desen `:97-98`, `:174-180`) seçilen
  durum kodunu (404 / 503) döndürür ya da istisna fırlatır (AC-3). **Döndürülen yanıtta `RequestMessage = request`
  zorunludur** (emsal `GatewayPipelineCorrelationTests.cs:179`). Mevcut test dosyasına dokunulmaz.

## Protected Paths

- `gateway/Diten.ApiGateway/ocelot.json` (yalnız `integration-agent`; AGENTS.md §4).
- `gateway/Diten.ApiGateway/appsettings*.json` — yeni ayar yok.
- `gateway/Diten.ApiGateway/Middleware/**`, `gateway/Diten.ApiGateway/Authentication/**`.
- `gateway/Diten.ApiGateway.Tests/GatewayPipelineCorrelationTests.cs` ve öteki mevcut test dosyaları; test `.csproj`'u.
- `services/**` (ortak `Diten.Platform.Common` dahil), `frontend/**`, `.antigravity/**`, `execution/registries/**`.

## Dependencies

| Bağımlılık | Bugünkü durum (okuma) | Bu pakete etkisi |
|---|---|---|
| Serilog kurulumu | `Program.cs:60-82`; enricher sırası `:67` `FromLogContext`, `:68` `WithMachineName`, `:69` ortak enricher; konsola `JsonFormatter(renderMessage: true)` (`:72`), koşullu Seq (`:74-81`) | Kayıt yeri tektir: `:68`'in altı, `:69`'un üstü (Repo Scope) |
| Ortak enricher | `SensitiveDataLogEventEnricher.cs:8-64`: özellikleri gezer; dizi / yapı / sözlükte yinelemeli | Yeni enricher aynı gezinme biçimini izler; ortak sınıf değişmez |
| Yönlendirme bileşeni | Ocelot 24.1.0 (`Diten.ApiGateway.csproj:14`) | Sürüm yükseltmesi İ1–İ7 ölçümünü yeniden gerektirir (Follow-up Items) |
| Test konağı deseni | `GatewayPipelineCorrelationTests.cs:61-62` koleksiyon, `:72-158` `GatewayProgramHost` (gerçek `Program.cs`, `TestServer`, son global delegating handler ile aşağı akış taklidi `:97-98`; yanıtta `RequestMessage = request` `:179`) | Yeni test aynı deseni kendi dosyasında kurar |
| Rota | `ocelot.json`'da `/api/platform-auth/{everything}` var (GET dahil; JSON okuması). Kiracı çözümü bu önekte doğrudan geçer (`TenantResolutionMiddleware.cs:45-49`, `IsPlatformAuthPath` `:486-489`); mevcut test bu rotaya belirteçsiz gidip aşağı akışa ulaşıyor (`GatewayPipelineCorrelationTests.cs:33`) | Test isteği bu rotayı kullanır; belirteç gerekmez |
| Test projesi paketleri | Test projesi ağ geçidi projesine `ProjectReference` ile bağlı (`Diten.ApiGateway.Tests.csproj:20`); Serilog paketleri ağ geçidi projesinde (`Diten.ApiGateway.csproj:16-18`) | Yeni paket gerekmemeli (geçişli başvuru; ölçülmedi). Gerekirse DL-1 durur (`.csproj` izinli değil) |
| Denetim altyapısı | `tests/architecture/audit-ledger/` altında ağ geçidi dosyası yok (`ls`) | Audited Events |
| Kayıt satırı | `MOD-0032-FU03` satırı yok | Açık kararlar (d) |

## Runtime Constraints

- **Kesme kuralı (`GatewayQueryStringLogEventEnricher`):**
  1. Her olayın her özellik değeri gezilir; `SequenceValue`, `StructureValue` ve `DictionaryValue` içine yinelemeli
     girilir (ortak enricher'ın gezinme biçimi). Kapsam: **tüm olaylar** (Açık kararlar (a), kapandı).
  2. `ScalarValue` metinse: **metindeki ilk `/` karakteri** bulunur; ondan **sonra gelen ilk `?`** bulunur; o `?`'ten
     **metnin sonuna kadar** her şey `QueryPlaceholder` ile değiştirilir (Açık kararlar (j), kapandı). Arama metnin
     başından yapılır: son `/` ya da `/` öncesindeki bir `?` başlangıç sayılmaz. Boşluk, tırnak, satır sonu ya da başka bir
     karakter kesimi bitirmez; gerekçe: sorgu metni bunları kodlu ya da çözülmüş olarak taşıyabilir. İlk `/`'tan sonra `?`
     yoksa metin değişmez.
  3. Metin `?` ile başlıyorsa (yalnız sorgudan oluşan değer) değerin tamamı `QueryPlaceholder` olur.
  4. `ScalarValue` bir `System.Uri` ise: `ToString()` ile metne çevrilir ve 2. ile 3. kural uygulanır; `?` yoksa değer
     değişmez.
  5. Özellik adı değişmez; özellik eklenmez ya da silinmez. Değişmeyen değer aynı nesne olarak kalır (ortak enricher'daki
     `ReferenceEquals` deseni, `SensitiveDataLogEventEnricher.cs:16-19`).
  6. `MessageTemplate` metni ve `LogEvent.Exception` enricher'dan değiştirilemez (Serilog'da salt okunur). `RenderedMessage`
     şablondan ve özelliklerden çizilir (çerçeve bilgisi; İ4 ölçer). Bu iki alanda sorgu metni görülürse DL-1 durur ve DL-2
     açılır (İ1, İ6, İ7).
- **Bilinçli bedel (fazla silme):** kural adres olup olmadığına bakmaz. İlk `/`'tan sonra `?` taşıyan her metinde `?`'ten
  metin sonuna kadar olan kısım gider: düz metin (`ve/veya? …`), yolda kodu çözülmüş `?`, sorgudan sonra gelen ek metin,
  çok satırlı bir metinde sonraki satırlar (ör. ileti metnine gömülmüş istisna yığını). Sorgu metninin günlüğe girmemesi
  hata ayıklama metninin bir kısmının kaybından önce gelir; durum kodu, yol ve `CorrelationId` kalır.
- **Trafik değişmez:** enricher yalnız günlük olayına dokunur; aşağı akış isteği, yanıt ve başlıklar değişmez (AC-1 ölçer).
- **Ayar anahtarı yok:** enricher'ı kapatan yapılandırma eklenmez; her ortamda açıktır. Geri alma kod geri almadır.
- **Kiracı / yetki / port:** dokunulmaz. Yeni port yok (ağ geçidi 5000, AGENTS.md §3).
- **Dil:** kullanıcıya görünen metin yok; resx yok, l10n yok.
- **Başarım:** her metin değerinde iki `IndexOf` taraması; düzenli ifade gerekmez. Ölçülmedi; AC-7'deki tam test koşusu
  gerilemeyi gösterir.

## Layout & Shell Contract

- `shell: none`. Yeni sayfa yok; hiçbir Razor düzeni (`Layout = "..."`) eklenmez ya da değişmez.
- Ölçüt: AC-6'daki `git diff --name-only` çıktısında `frontend/` ile başlayan satır yoktur.

## Backend File Convention

Golden Reference CQRS düzeni (komut / sorgu / işleyici) uygulanmaz; komut, sorgu, işleyici yoktur. Ağ geçidinin bugünkü
düzeni izlenir: gözlemlenebilirlik sınıfları `gateway/Diten.ApiGateway/Observability/` altında, ad alanı
`Diten.ApiGateway.Observability` (bugün `EdgeCorrelation.cs`, `CorrelationPropagationDelegatingHandler.cs`). Sınıf
`public sealed class GatewayQueryStringLogEventEnricher : ILogEventEnricher`, parametresiz kurucu (`Enrich.With<T>()` gereği).
Test dosya adları modül öneki desenini izler (`Mod0032Fu03…`).

## Frontend File Contract

Ön yüz dosyası yok. Sayfa, kısmi görünüm, JS ya da resx yok.

## Validation Rules

Form alanı yok. "Doğrulanan" şey günlük olayının metin değerleridir.

| Field | Required | Format/Rule | DB-level | Pre-check |
|---|---|---|---|---|
| Olay özelliği (metin / `Uri`, iç içe dahil) | — | Kesme kuralı 1–5 | — | — |
| Yol ve durum kodu | — | Değişmez (AC-1, AC-2) | — | — |

## Failure Path to Verify

- **Aşağı akış 4xx, sorguda iki kelime** — Expected: yakalanan hiçbir satırda sorgu işaretleri yok; yol ve durum kodu
  günlükte var; servis sorguyu alır (AC-1).
- **Aşağı akış 5xx** — Expected: aynı, `503` ile (AC-2).
- **Aşağı akış isteği istisnayla biter** (istisna iletisi sorgulu tam adresi taşır; iki istisna türü) — Expected: yakalanan
  hiçbir satırın hiçbir alanında sorgu işaretleri yok; yer tutucu ve yol işareti var (AC-3).
- **Genel istisna yolları** — Expected: hiçbir alanda sorgu metni yok; İ7 ölçer, aksi DL-1'i durdurur.
- **Sorgusuz istek / `?` taşımayan metin** — Expected: olay değişmez.
- **İç içe değer** (dizi, yapı, sözlük içinde adres) — Expected: kırpılır (AC-4).
- **Kayıt satırı yok** (sabotaj) — Expected: AC-1, AC-2 ve AC-3 kırmızı.
- **Duplicate / Concurrency / Unauthorized actor** — Uygulanmaz: enricher durum tutmaz, yetki kararı vermez.

## Authorization Convention

```text
Policy:     — (Serilog enricher; [Authorize] yok)
Permission: — (yeni izin anahtarı yok; PKS-001 uygulanmaz)
Actor type: — (günlük katmanı; aktörden bağımsız)
```

## Gateway / API Routing Decision

Karar: Gateway **rota** değişikliği **gereksiz**; ağ geçidi **kodu** değişir (`Program.cs` + yeni enricher).
`ocelot.json` değişmez, `integration-agent` görevi yok. Ön yüz Gateway 5000 üzerinden çağırmaya devam eder.

## Acceptance Criteria

Test adları önerilen adlardır; uygulayıcı adı değiştirirse aynı değişiklikte bu bölüm de değişir.

**İşaretler.** Gerçek boru hattı testlerinde işaretler her testte rastgele üretilir ve **yalnız küçük ASCII harften**
oluşur (rakam, `@` ve ASCII dışı harf yok). Gerekçe: ortak redactor'ın telefon ve e-posta desenleri
(`SensitiveDataRedactor.cs:29-33`) rakam dizisini ya da e-postayı maskeleyip sahte yeşil üretmesin; JSON çıktısında kaçış
farkı olmasın. Türkçe karakterli satırlar birim testtedir (AC-4).

**"Yakalanan satır"** konsol yakalamasında (Açık kararlar (h)) test süresince yazılan her çıktı satırıdır; JSON satırında
`MessageTemplate`, `RenderedMessage`, `Properties` ve `Exception` alanlarının tamamı bu satırın içindedir. "Geçmez" ölçütü
satırın **ham metninin tamamında** aranır; alan seçilmez.

**Pozitif kontrol satırı** DL-1'in ilk adımında seçilir (İ1, İ6): yönlendirme bileşeninden gelen (`SourceContext`'i
`Ocelot` ile başlayan) ve aşağı akış yanıtını ya da istisnasını anlatan satır. Seçim ölçütü (kaynak, düzey, ayırt edici
metin) teslim kaydına yazılır ve testte sabit olarak kullanılır.

- [ ] AC-1 (zorunlu) — **4xx:** Gerçek `Program.cs` (TestServer) üzerinden
  `GET /api/platform-auth/<yolİşareti>/search?q=<işaret1>%20<işaret2>` gönderilir; aşağı akış yerine geçen 404 döner
  (`RequestMessage = request`). Ölçütler: (i) yakalanan hiçbir satırın ham metninde `<işaret1>` ya da `<işaret2>` geçmez;
  (ii) pozitif kontrol satırı `<yolİşareti>`'ni ve `404`'ü taşır; (iii) istek günlüğü satırı `RequestPath` içinde
  `<yolİşareti>`'ni ve `StatusCode` 404'ü taşır; (iv) aşağı akış yerine geçenin kaydettiği isteğin sorgusu iki işareti de
  taşır (trafik değişmedi). Test adı
  `Mod0032Fu03GatewayLogFieldScopeTests.A_downstream_client_error_logs_path_and_status_but_not_the_query`. Sabotaj: kayıt
  satırı `Program.cs`'ten çıkarılınca (i) kırmızı olmalıdır; olmazsa test sabotaj kanıtı veremez ve DL-1 durur (İ1).
- [ ] AC-2 (zorunlu) — **5xx:** AC-1'in aynısı, aşağı akış 503 döner; (ii) ve (iii) `503` taşır. Test adı
  `…A_downstream_server_error_logs_path_and_status_but_not_the_query`. Sabotaj: AC-1 ile aynı.
- [ ] AC-3 (zorunlu) — **Aşağı akış istisnası:** Aşağı akış yerine geçen handler, iletisi isteğin sorgulu tam adresini
  (`request.RequestUri.ToString()`) taşıyan bir istisna fırlatır; iki ayrı test satırı iki türü dener: `HttpRequestException`
  ve `InvalidOperationException` (yönlendirme bileşeni istisna türüne göre farklı hata yolu seçebilir). İstek AC-1'deki gibi
  iki işaretli sorguyla gönderilir. Ölçütler: (i) yakalanan hiçbir satırın ham metninde (`Exception` alanı dahil)
  `<işaret1>` ya da `<işaret2>` geçmez; (ii) **pozitif kontrol:** her tür için seçilen istisna satırı (İ6) istisna iletisinin
  `?`'ten önceki kısmını ve `?[QUERY_REMOVED]`'ı taşır; istek günlüğü satırı `<yolİşareti>`'ni taşır. İstemcinin aldığı
  durum kodu ve satırların düzeyi teslim kaydına yazılır (beklenti sabitlenmez). Test adı
  `…A_downstream_exception_does_not_log_the_query`. Sabotaj: kayıt satırı çıkarılınca (i) ve (ii) kırmızı olmalıdır;
  olmazsa DL-1 durur (İ6).
- [ ] AC-4 (zorunlu) — **Enricher tek başına (birim):** Satırlar: (1) mutlak adres + tek kelimelik sorgu; (2) `/` ile
  başlayan yol + sorgu; (3) durum kodu ve adres taşıyan metin `"<kod> <metin> http://h:1/p/<yol>?q=<w1> <w2>"` (kodu
  çözülmüş boşluk); (4) aynı metin `%20` ile kodlu; (5) `%22` ve çözülmüş `"` taşıyan sorgu (`?q=<w1>"<w2> <w3>`);
  (6) Türkçe karakterli uydurma iki kelimelik sorgu (ör. `?q=<w1>çğ <w2>şı`; gerçek ad değil); (7) sorgu içinde satır sonu
  (`?q=<w1>\n<w2>`); (8) iki adresli metin (ilk `/`'tan sonraki ilk `?`'ten sonrası gider); (9) `Uri` değeri; (10) dizi,
  yapı ve sözlük içinde adres; (11) `?` taşımayan adres (değişmez, aynı nesne); (12) `/` taşımayan metinde `?` (değişmez,
  ör. `neden?`); (13) sorgu değeri `/` taşır: `http://h:1/p?q=<w1>/<w2> <w3>`; (14) adresten önce `/`'suz `?`:
  `neden? http://h:1/p?q=<w1> <w2>` (`neden?` kalır, sorgu gider); (15) yalnız sorgudan oluşan değer `?q=<w1> <w2>` →
  tamamı `?[QUERY_REMOVED]`. Her satırda: sorgu kelimelerinin hiçbiri sonuçta yok; ilk `/`'tan sonraki ilk `?`'ten önceki
  metin (yol, durum kodu) aynen var. Test adı
  `Mod0032Fu03GatewayQueryStringLogEventEnricherTests.Each_value_shape_loses_only_its_query`. Sabotaj: (s1) kesim ilk
  `char.IsWhiteSpace` karakterinde bitecek biçimde değiştirilince (3), (5), (6), (7) kırmızı; (s2) yinelemeli gezinme
  kaldırılınca (10) kırmızı; (s3) `Uri` dalı kaldırılınca (9) kırmızı; (s4) başlangıç `LastIndexOf('/')` ile bulunursa (13)
  kırmızı; (s5) "ilk `?`'i al, önünde `/` yoksa dokunma" biçimine çevrilince (14) kırmızı; ayrıca 3. kural kaldırılınca (15)
  kırmızı. Altı sabotaj teslimde ayrı gösterilir.
- [ ] AC-5 (zorunlu) — **Program.cs farkı:** `git diff -U0 <taban>..HEAD -- gateway/Diten.ApiGateway/Program.cs` çıktısında,
  başlık satırları dışında, tek bir `+` satırı vardır; baştaki `+` ve boşluklar atılınca değeri
  `.Enrich.With<GatewayQueryStringLogEventEnricher>()`'dır; bir önceki satır `.Enrich.WithMachineName()`, bir sonraki
  `.Enrich.With<SensitiveDataLogEventEnricher>()`'dır. `-` satırı yoktur. `<taban>` başlıktaki "Dallar" notundadır.
- [ ] AC-6 (zorunlu) — **Kapsam:** `<taban>`, kod dalının (`feature/pss/mod-0032-fu03-gateway-log-field-scope` önerisi)
  `origin/main`'den açıldığı commit'tir; dal açılınca `git rev-parse HEAD` çıktısı teslim kaydına yazılır. Ana dal sonradan
  kod dalına birleştirilirse `<taban>` `git merge-base origin/main HEAD` ile yeniden ölçülür ve yazılır.
  `git diff --name-only <taban>..HEAD -- . ':(exclude)execution/approvals/**' ':(exclude)execution/registries/**' ':(exclude)docs/records/**' ':(exclude)execution/domains/platform-shared-services/module-packs/MOD-0032-FU03-gateway-log-field-scope.md'`
  çıktısındaki her satır şu dört yoldan biridir: `gateway/Diten.ApiGateway/Observability/GatewayQueryStringLogEventEnricher.cs`,
  `gateway/Diten.ApiGateway/Program.cs`, `gateway/Diten.ApiGateway.Tests/Mod0032Fu03GatewayQueryStringLogEventEnricherTests.cs`,
  `gateway/Diten.ApiGateway.Tests/Mod0032Fu03GatewayLogFieldScopeTests.cs`. `git diff <taban>..HEAD -- gateway/Diten.ApiGateway/ocelot.json`
  boştur. Başka yol gerekirse DL-1 durur: paket revizyonu, yeni inceleme, yeni onay.
- [ ] AC-7 (zorunlu) — **Gerileme:** `dotnet test gateway/Diten.ApiGateway.Tests` tam koşulur; önceden yeşil her test yeşil
  kalır (sayılar tabanla karşılaştırmalı; bilinen kırmızılar adıyla). `dotnet build gateway/Diten.ApiGateway/Diten.ApiGateway.csproj -c Release` geçer.
- [ ] AC-8 (zorunlu) — **Çalışan ağ geçidinde kanıt (E3):** `dev` ortamında 5000'deki ağ geçidine, aşağı akışın 4xx
  döneceği bir istek uydurma harf işaretleriyle gönderilir:
  `curl -s -o /dev/null -w '%{http_code}' 'http://localhost:5000/api/platform-auth/<yolİşareti>?q=<işaret1>%20<işaret2>'`.
  curl'ün yazdığı durum kodu teslim kaydına yazılır. **Pozitif kontrol:** ağ geçidinin günlüğünde (konsol ya da Seq; yer
  teslimde seçilir) İ1'de seçilen ölçütle pozitif kontrol satırı bulunur; o satır `<yolİşareti>`'ni ve curl'ün yazdığı
  durum kodunu taşır. Böyle bir satır yoksa negatif kanıt geçersizdir ve madde kırmızıdır; istek günlüğü satırı pozitif
  kontrol sayılmaz. **Negatif kanıt:** günlüğün tamamında `<işaret1>` ve `<işaret2>` bulunmaz. Komutlar, çıktılar ve ortam
  adı teslim kaydına yazılır.

## Test Expectations

| Alan | Gerekli kanıt |
|---|---|
| Birim | `Mod0032Fu03GatewayQueryStringLogEventEnricherTests` (AC-4) |
| Gerçek boru hattı | `Mod0032Fu03GatewayLogFieldScopeTests`: gerçek `Program.cs`, gönderilen `ocelot.json`; 404, 503 ve iki istisna türüyle aşağı akış yerine geçeni, yanıtta `RequestMessage = request` (AC-1, AC-2, AC-3). Ölçüt yakalanan satırın ham metninin tamamıdır |
| Sabotaj — kayıt satırı | Satır çıkarılınca AC-1, AC-2 ve AC-3 kırmızı; birim testleri yeşil kalır (beklenen). "Kaldır → kırmızı → geri koy → yeşil" teslim kaydında, test adlarıyla |
| Sabotaj — kural | AC-4 (s1)–(s5) ve 3. kural |
| Gerileme + derleme | AC-7 |
| Çalışma kanıtı | AC-8 (pozitif kontrol + negatif kanıt) |

Kural üretim koduyla ölçülür: gerçek boru hattı testi ağ geçidinin kendi `Program.cs`'ini koşturur; enricher'ı kendi
Serilog kurulumuna koyan test sabotaj kanıtı sayılmaz.

## Ready-for-dev Checklist

- [ ] **Kod izni:** paket `approved` / `ready-for-dev` ve CT-APR-01 onay satırı var (`pack_approval.py check` → 0)
- [ ] Frontmatter zorunlu alanları dolu; `golden_reference: none` / `entity_base: none` gerekçesi okundu (başlık notu)
- [ ] Layout & Shell, Validation Rules, Failure Path (en az 4 senaryo), Authorization ve Gateway kararı yazılı
- [ ] Audited Events: yazma komutu yok
- [ ] Kayıt satırı `MOD-0032-FU03` ayrı değişiklikle yazıldı ve ön kontrol `--parent MOD-0032` ile yeniden koşuldu (Açık kararlar (d))
- [ ] Açık kararlar: hepsi kapandı (CT · Destek, 2026-12-25); DL-2 yalnız DL-1 ölçümüyle açılır
- [ ] CT-APR-02 bağımsız inceleme: bu sürümün incelemesi yapıldı ve `reviews.tsv` satırı var
- [ ] CT-APR-01 onay satırı: yüksek katman (gateway); onaylayıcının `high = evet` olduğu satır yazılırken ölçülür
- [ ] **Tek dilim:** Teslim dilimleri tablosunda tek dilim (DL-1) var ve tek WP onu alır; bu yüzden onay satırının notunda
  `whole_pack=<WP>` yazılır (`module-pack-standard.md` §6 #22; `scripts/prompt_gate.py:983-985`)

**DL-1'in ilk adımı** (onaydan sonra, kod dalında, kayıt satırı eklenmeden önce; onay maddesi değildir): Implementation
Notes tablosundaki her soru numaralı ölçümle (komut + çıktı, ölçülen commit) teslim kaydına yazılır.

## Implementation Notes

**Okunan (bu yazar, @`bbcf42ba2`):** `Program.cs:1-15`, `:60-82`, `:128-191`; `Diten.ApiGateway.csproj:14-18`;
`Diten.ApiGateway.Tests.csproj:10-20`; `GatewayPipelineCorrelationTests.cs:22-62`, `:86-111`, `:139-181`;
`SensitiveDataLogEventEnricher.cs:1-65`; `SensitiveDataRedactor.cs:5-51`; `TenantResolutionMiddleware.cs:40-52`, `:483-490`,
`:512-522`; `ocelot.json` JSON okuması (`/api/platform-auth/{everything}`, yöntemler GET, POST, PUT, OPTIONS, DELETE);
`module-id-registry.md:133-134`; `logging-observability.md:17`; `module-pack-standard.md:76` (dal biçimi);
`scripts/prompt_gate.py:967-989` (`whole_pack`); `approvers.tsv` başlığı; `tests/architecture/audit-ledger/` listesi.

**Plan hizalaması:** Bu pakete plan satırı verilmedi; plan dosyası depoda değil. Teslim dilimlerinde `plan kimliği yok` ve
`plan satırı yok` yazıldı; değer uydurulmadı.

**Koşturulmayan:** derleme, test, dev sunucusu (bilgisayar yükü; görev iletisi).

**DL-1'in ilk adımı (durma kuralı).** Sorular enricher **eklenmeden önce**, gerçek `Program.cs` üzerinden, AC-1…AC-3'ün
istekleriyle ölçülür; cevaplar teslim kaydına yazılır. Paket cevap öngörmez. Bir cevap aşağıdaki "Durma" sütununa düşerse
DL-1 durur: paket revizyonu, yeni bağımsız inceleme, yeni CT-APR-01 onayı; enricher'ın erişemediği alan söz konusuysa DL-2
açılır. İ8 bilgi sorusudur.

| # | Soru (ölç, teslim kaydına yaz) | Durma | Etkilediği ölçüt |
|---|---|---|---|
| İ1 | 4xx ve 5xx isteklerinde hangi günlük kaynakları (`SourceContext`, düzey, alan) yol işaretini, durum kodunu ve sorgu işaretlerini taşıyor? Pozitif kontrol satırı hangisi, seçim ölçütü ne? | Hiçbir satır sorgu işaretlerini taşımıyorsa (sabotaj kanıtı verilemez) ya da pozitif kontrol satırı yoksa | AC-1, AC-2, AC-8 |
| İ2 | Seçilen satırlar ağ geçidinin bugünkü en düşük düzey ayarıyla (`Program.cs:63-66`) yazılıyor mu? | Yazılmıyorsa | AC-1 (ii), AC-2 |
| İ3 | Konsol çıktısı test süresince, `Program.cs`'e ek satır gerekmeden yakalanabiliyor mu? | Yakalanamıyorsa | AC-1…AC-3 |
| İ4 | Bir özellik değeri değiştirildiğinde `RenderedMessage` da değişiyor mu? | Değişmiyorsa | AC-1 (i) |
| İ5 | Sorgu işaretleri hangi biçimde görünüyor (kodlu / kodu çözülmüş); yol ve durum kodu aynı metinde ilk `/`'tan sonraki ilk `?`'ten önce mi? | Yol ya da durum kodu o `?`'ten sonra geliyorsa | AC-1 (ii), Kesme kuralı 2 |
| İ6 | İki istisna türünde hangi kaynaklar ve alanlar (`Exception` dahil) sorgu işaretlerini taşıyor? Pozitif kontrol istisna satırı hangisi? | İşaret hiçbir satırda yoksa (sabotaj kanıtı verilemez); ya da enricher'ın erişemediği bir alanda (`MessageTemplate`, `Exception`) varsa → DL-2 | AC-3 |
| İ7 | Genel istisna yolları istek adresini sorgusuyla bir alana yazıyor mu: (a) yönlendirme bileşeninin istisna ara katmanı, (b) ASP.NET Core'un işlenmemiş istisna satırı, (c) Serilog istek günlüğünün hata olayı (`Program.cs:133-134`: `ex is not null` → `Error`, olayın `Exception` alanı dolu)? Ölçüm: derleme okuması ve izinli dosyalar içinde mümkünse test konağında tetikleme; tetiklenemeyen yol için okuma sonucu ve neden yazılır | Sorgu metni enricher'ın erişemediği bir alanda görülürse → DL-2 | DL-2 |
| İ8 | Yönlendirme bileşeni dışında istek adresi yazan bir kategori var mı (ör. `System.Net.Http.*`)? | — (bilgi; kural tüm olaylara uygulanır) | Açık kararlar (a) |

## Follow-up Items

- **Öteki servisler** (Açık kararlar (c)): kapsam dışı, ayrı iş.
- **İstek günlüğünün `RequestPath` alanı** (`Program.cs:144`): yolun kendisi kimlik taşıyabilir; MOD-0032-FU02 Açık
  kararlar (d) ile birlikte ayrı karar.
- **Sürüm yükseltmesi:** Ocelot ya da Serilog paket yükseltmesinde İ1–İ7 yeniden ölçülür.
- **Şablon metninde adres:** adresi yer tutucu yerine şablon metnine gömen bir günlük çağrısını enricher kırpamaz
  (Kesme kuralı 6). Ağ geçidi kodunda böyle çağrı aranmadı; ayrı tarama.

## Audited Events

**Servisin denetim altyapısı bugün:** `tests/architecture/audit-ledger/` altında ağ geçidi dosyası yok. Bu paket yazma
komutu eklemez ve değiştirmez; enricher hiçbir iş durumunu değiştirmez.

| Komut | Olay adı | Nesne (tür) | Yol | Önceki/sonraki ya da değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| — (yazma komutu yok) | — | — | — | — | Uygulanmaz: AUD-001 tablosu yalnız yazma komutlarını sayar |

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | çekirdek dilim: `GatewayQueryStringLogEventEnricher` + `Program.cs` kayıt satırı + birim ve gerçek `Program.cs` testleri (4xx, 5xx, aşağı akış istisnası) + DL-1'in ilk adımı (İ1–İ8) + sabotaj kanıtı + dev çalışma kanıtı; Acceptance Criteria'nın tamamı | Owned Objects, Repo Scope, Protected Paths, Dependencies, Runtime Constraints, Backend File Convention, Validation Rules, Failure Path to Verify, Gateway / API Routing Decision, Acceptance Criteria, Test Expectations, Audited Events | E3 (çalışan ağ geçidinde istek / günlük; E2 testleri dahil) | plan kimliği yok | plan satırı yok |

Tek dilim yeterlidir: iş tek sınıf ve tek satırdır; kalıcı veri, ekran ya da yeni sözleşme yoktur.

**DL-2 — olası ek dilim, ölçüme bağlı (bugün tabloda değil).** İ6 ya da İ7 sorgu metnini enricher'ın erişemediği bir alanda
(`MessageTemplate`, `LogEvent.Exception`) gösterirse açılır; kalan risk olarak kabul edilmez (Açık kararlar (e)). Yön:
`Program.cs`'te konsol ve Seq sink'lerinin önünde, olayı `Exception` alanı boş olarak yeniden kuran, istisnayı metne indirip
Kesme kuralından geçirilmiş bir özelliğe (ör. `ExceptionText`) koyan bir önlem. Bedeli: Seq'te yapılandırılmış istisna
görünümü metne döner ve `Program.cs` farkı tek satırı aşar. Ayrıntı DL-2 açılırken paket revizyonuyla yazılır; tabloya
yeni satır, yeni bağımsız inceleme ve yeni CT-APR-01 onayı gerekir.

## Açık kararlar

Kararlar CT · Destek'in 2026-12-25 iletisiyle işlendi. Paketin ölçütleri bu kararlar üzerine yazıldı; farklı karar paket
revizyonu ve yeniden inceleme ister.

| # | Konu | Karar | Durum |
|---|---|---|---|
| (a) | Enricher hangi olaylara uygulanır | Tüm olaylar | Kapandı (2026-12-25) |
| (b) | Kırpılan kısmın yerine ne yazılır | Sabit `?[QUERY_REMOVED]` | Kapandı (2026-12-25) |
| (c) | Öteki servisler | Kapsam dışı, ayrı iş | Kapandı (2026-12-25) |
| (d) | Kayıt satırı | `module-id-registry.md`'ye `MOD-0032-FU03` satırı ayrı değişiklikle; `MOD-0032-FU1` satırı (`:134`) değişmez | Kapandı (2026-12-25) |
| (e) | Ölçüm sorgu metnini enricher'ın erişemediği bir alanda gösterirse (İ6, İ7) | Kalan risk olarak kabul edilmez: DL-1 durur, DL-2 açılır (Teslim dilimleri) | Kapandı (2026-12-25); uygulanması ölçüme bağlı |
| (f) | Paket dalının itilmesi | Onay koddan önce gerekir ve onaylayan paketi okuyabilmelidir; paket dalı onay için itilebilir. Paket gövdesi bu yüzden hedef davranış diliyle yazılır | Kapandı (2026-12-25) |
| (g) | Test konağı | Yeni test dosyasında kendi küçük konağı; mevcut `GatewayPipelineCorrelationTests.cs` değişmez | Kapandı (2026-12-25) |
| (h) | Günlük yakalama yöntemi | Konsol çıktısını test süresince yakalamak (koleksiyon paralel değil); İ3 yakalanamadığını gösterirse DL-1 durur | Kapandı (2026-12-25) |
| (i) | Genel istisna yolları (İ7) | (e) ile aynı kural | Kapandı (2026-12-25) |
| (j) | Kesme nerede biter | `?`'ten metin sonuna kadar | Kapandı (2026-12-25) |
