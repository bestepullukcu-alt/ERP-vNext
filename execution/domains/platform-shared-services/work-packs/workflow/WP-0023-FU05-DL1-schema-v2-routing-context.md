# WP-0023-FU05-DL1 — MOD-0023-FU05 DL-1: tanım şeması v2 + başlatma bağlamı + yayın denetimi (İSKELET)

Tarih: 2026-12-07 · Veren: CT (merkez, Beste adına) · Sahip: **Beste** · Yürüten: **TBD** (S-2; paket künyesi: "kodu sahip yazar, başka kişi merge eder")
Durum: **iskelet (draft) — kod yok.** Kapılar §0'da; K-2 (WF-S17-DL2 kabulü) ve K-3 (T-4, T-5, T-6, T-9) kapanmadan bu belge "hazır" yapılmaz.
Bu iskelet kapsamı ve kapıları sabitler; test listesi ve sabotaj tablosu kapılar kapanınca paketten tam yazılır (emsal biçim:
`execution/domains/supply-chain-execution/work-packs/mvp6/WP-0184-DL3-carrier-no-event-manifest-tests.md`).

- Modül: **MOD-0023-FU05** (ebeveyn MOD-0023 Workflow Designer), servis `Diten.Platform` (**5057**, paket künyesi), platform modülü.
  Yeni uç, yeni rota, yeni izin yok (§15, AC-42) → Gateway 5000 ve `ocelot.json` kapsam dışı.
- Paket: `execution/domains/platform-shared-services/module-packs/MOD-0023-FU05-workflow-routing-role-manager-condition-parallel.md` **r6d**,
  LF sha256 `6b1fec2b05c4ca1a59809ff5599367321850e73f5122c85179398f7a9668a736` (CT ölçümü 2026-12-07, `git show origin/main:<yol> | tr -d '\r' | sha256sum`,
  `origin/main` @ `fa6b5d517`; 2534 satır). Künye `status: ready-for-dev`, `approval_status` alanı yok (r6d, S-49).
- Onay: `origin/main` `execution/approvals/approvals.tsv` **satır 153** — sha `6b1fec2b…`, `approve`, HIGH, yazan `bestepullukcu-alt`, onaylayan
  `GMG-ERP`, 2026-12-04, not "r6d yalnız künye (S-49) … r6c satırının (approvals.tsv:149) ready-for-dev sürümü". Bu yol için iki satır var (149
  r6c `7037098d`, 153 r6d); **son satır 153**. İnceleme `docs/records/reviews/MOD-0023/2026-12-03-6b1fec2b.md` (UYGUN; F-1 DÜŞÜK §18 işaretleri).
- **Onay aracı ölçümü (2026-12-07):** `scripts/pack_approval.py check <paket> --ref origin/main` — ilk koşu GitHub API'ye ulaşamadığı
  için "onay dosyası güvenilmez" ile çıkış 1 verdi (araç fail-closed; paketle ilgili değil); ikinci koşu 900 sn sınırında bitmedi (çıkış 124, üç
  paket paralel koşuyordu). **Sonuç yok — K-1'de tek başına yeniden koşulur.**
- Dilim: **DL-1** (paket §23 satır 2474; §24 satır 2498), kanıt **E4**. AC: AC-1…AC-9, AC-47, AC-50, AC-40, AC-41, AC-42 (§16 satır 1523-1602,
  2008-2026). Sabotaj: S-1, S-1b, S-2, S-2b, S-3…S-9, S-4b, S-47, S-50a…S-50c, S-40, S-41 (§24).
- Sıra: LL-4 (`ct-owner-decisions-2026-12-03-07.md:11`): MOD-0186 DL-6 → MOD-0191 DL-2 → MOD-0188 DL-3 → MOD-0189 DL-2 → **MOD-0023-FU05 DL-1** →
  MOD-0187 + MOD-0185 DL-2; hat birleştirmesi ve MOD-0182 DL-4 FIX-01'den sonra.

## 0. Başlama kapıları (fail-closed)

| # | Kapı | Bugün (2026-12-07) | Kapanınca |
|---|---|---|---|
| K-1 | Paket sha `6b1fec2b…` ve `approvals.tsv`'de bu yolun **son** satırı `approve` + aynı sha; `pack_approval.py check … --ref <taban>` çıkış 0 | sha ve satır ölçüldü (yukarıda); araç koşusu yeniden yapılacak | raporun ilk satırı |
| K-2 | **WF-S17-DL2 kabulü (T-10, U-1):** `execution/domains/platform-shared-services/work-packs/workflow/CT-QUEUE.tsv` satır `WF-S17-DL2` = **`ACCEPTED`** (sop7 sözlüğünde `DONE` yoktur; T-10 okuması `WP-WF-S17-DL2-ACCEPT-01` S-1) | **KAPALI** — `VERIFYING`. İş: `WP-WF-S17-DL2-ACCEPT-01-kabul-eksikleri.md` (E-1, E-2, E-3, E-6) | kabul kaydı yolu + kuyruk satırı |
| K-3 | §25 açık kararları: **T-4** bağlam saklama biçimi (CT), **T-5** alan adı `routingContext` (sahip, ad), **T-6** v2 metni `workflow_schema_v2` / yalnız VE / alan yoksa 400 / v1 tanımla gelen bağlam (sahip), **T-9** `PublishWorkflowDefinitionCommand` DL-1'de denetlenir mi (CT; öneri evet → AC-9 zorunlu) | **açık** (dördü de; paket §18 satır 2073-2075) | karar kaydı yolu; T-9 "evet" ise `tests/architecture/audit-ledger/Diten.Platform.md` satırı kapsamda |
| K-4 | LL-4 sırası: önceki dört kod işi bitti (ya da Beste sırayı değiştirdi) | MOD-0186 DL-6 kabul edildi (WP-0184-DL3 K-2); MOD-0191 DL-2, MOD-0188 DL-3, MOD-0189 DL-2 için durum bu iskelette ölçülmedi | CT durum satırı |
| K-5 | Dal ve taban: CT açar. Öneri **`feature/pss/mod-0023-fu05-dl1`**, taban CT'nin verdiği `origin/main` commit'i (U-1 "main'e girdikten sonra"; Platform kodu `main`'de) | TBD (S-1) | dal adı + `<taban>`; `git merge-base --is-ancestor bbd232fde HEAD` → 0 (DL-2 tabanda) |
| K-6 | Ölçülen dosyalar değişmemiş: paket §19.2 ölçümü `origin/main` `7eb4c8354`'tedir | ölçüldü: `git diff 7eb4c8354 fa6b5d517 -- …/Features/Workflow …/Platform.API …/Domain/Entities/Workflow` **boş** | `<taban>`'da aynı fark boş; değilse satır atıfları yeniden ölçülür |
| K-7 | Ortam: Platform testleri **makine çapında Mongo kilidi** (iki Platform koşusu aynı anda yok); tam süit ~45 dk; ana checkout'ta derleme / test yok; LF ayrık worktree; sabotaj ayrı ayrık worktree'de, commit edilmez | bilinen kural | rapora worktree yolları + `git ls-files --eol` örneği |
| K-8 | Yazan ≠ birleştiren (ana paket D32/1, FU05 künyesi) | yazan TBD (S-2) | PR'da ölçülür |

## 1. Kapsam (paket §5 ve §23'ün DL-1 satırları — özet; bağlayıcı olan pakettir)

- **v2 şeması (§8.1, §8.1.1, §8.1.2):** `WorkflowDefinitionSchemaV2.cs` (yeni; katı doğrulayıcı, **yalnız DL-1 alanları** — dilim başına izinli küme,
  AC-47); `WorkflowDefinitionRuntimePlan.cs` (v1 okuyucu aynen; v2 kardeş giriş, CT önerisi `WorkflowDefinitionRuntimePlanV2.cs`);
  `PublishWorkflowDefinitionHandler.cs` / `Command` / `Validator` (v2 yolu, `DefinitionSchemaLevel`, denetim işareti §21).
- **Başlatma bağlamı (§8.2):** yalnız güvenilir başlatmada (`WorkflowInstanceStartCoordinator.cs`; r6 F-1: `IWorkflowInstanceStartCoordinator.cs` ve
  `StartTrustedWorkflowInstanceHandler.cs`'e **dokunulmaz**); genel başlatmada dolu `context` → 400 `WORKFLOW_CONTEXT_REQUIRES_TRUSTED_START`
  (`StartWorkflowInstanceValidator`, CC-3); `TrustedWorkflowConsumerRequestModels.cs`, `InternalTrustedWorkflowConsumerController.cs`,
  `TrustedWorkflowConsumerRequestParser.cs` (r3 F-5, ham ≤ 8 KB); `GetWorkflowInstanceByIdHandler.cs` (yalnız özet + anahtar adı, F-16);
  `WorkflowModels.cs` (isteğe bağlı `Context`, hata kodu sabitleri); `WorkflowCandidateResolver.cs` (eklemeli dil parametresi, §8.1.1).
- **Varlıklar (§4):** `WorkflowTemplateVersion`, `WorkflowInstance` eklemeli alanlar.
- **Denetim:** T-9 "evet" ise `PublishWorkflowDefinitionCommand` merkezi denetime (AC-9) ve "Bilinen borç" satırı çıkar.
- **Testler:** `services/Diten.Platform/tests/Diten.Platform.Application.Tests/Workflow/**` (birim + gerçek Mongo replika kümesi).
- **Dokunulmaz (§6, bağlayıcı):** `services/Diten.AuthService/**`, `services/Diten.Platform.Common/**`, PR #49 dosyaları (U-6), `Features/TimeEntry/**`,
  `Features/Tasks/**`, `Features/DocumentManagementApproval/**` (DL-1'de istisna yok), başka domain servisleri, `ocelot.json`, `_Layout.cshtml`,
  `.antigravity/**`, `execution/approvals/**`. Mevcut sahteler değişmeden derlenir (AC-54 DL-1'de değil ama r6 F-1 şartı: `RecordingCoordinator`,
  Strict Moq testleri, `TrustedWorkflowCancellationMongoTests.cs:251`, `TrustedWorkflowTerminalDecisionEvidenceMongoTests.cs:306` değişmez).

## 2. Yazılacaklar (kapılar kapanınca)

- §2 AC → test tablosu (AC-1…AC-9, AC-47, AC-50, AC-40…AC-42; AC-9 T-9'a bağlı).
- §3 sabotaj tablosu (üretim dosyası:satır, `<taban>`'da yeniden ölçülerek).
- §4 ölçüm komutları: Platform tam süit filtresiz (taban + son), mimari süit, `known_failures.py check` BİLİNEN=0 YENİ=0 (paket §17).
- §5 teslim raporu sırası (WP-0184-DL3 §5 emsali).

## 3. Açık sorular

| # | Soru | Sahip | Öneri |
|---|---|---|---|
| S-1 | Dal adı ve tabanı: `origin/main`'den kısa dal mı (Platform kodu main'de), MVP-1 hattı mı? | Beste | `origin/main`'den `feature/pss/mod-0023-fu05-dl1` |
| S-2 | Kodu kim yazar, kim birleştirir (D32/1)? Platform 2026-12-01'den beri merkezde | Beste | merkez yazar; birleştiren yazardan farklı hesap (Ali / `GMG-ERP`) |
| S-3 | T-5 ad `routingContext` ve T-6 (v2 metni, yalnız VE, alan yoksa 400, v1 tanımla gelen bağlam saklanır ama yönlendirmez) — paketteki CT önerileri aynen kabul mü? | Beste | aynen |
| S-4 | T-4 (kanonik JSON + özet) ve T-9 (evet, DL-1'de denetim) CT kararı olarak kayda yazılsın mı? | CT | evet; karar kaydıyla |

## 4. Tahmini boyut

DL-1 kodu + testler + ~20 sabotaj: **4-6 iş günü** (paket büyük: v2 doğrulayıcı, bağlam ayrıştırıcı, parmak izi sabitleri, gerçek Mongo testleri;
Platform tam süiti ~45 dk ve koşular sıralı). K-2 kapanmadan başlamaz.
