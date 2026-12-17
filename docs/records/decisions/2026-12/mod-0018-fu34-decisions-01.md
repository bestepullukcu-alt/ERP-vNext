# MOD-0018-FU34 — sahip kararları 01 (Yük planlama ve Tedarikçi değerlendirme rol şablonları)

- **Kaynak:** CT · Auth (Yetki kulesi).
- **Söz:** Sahip bu sözü bu sohbette doğrudan yazmadı. CT · Destek ve koordinasyon sohbeti, 20 soruluk listeye (her soruda CT
  önerisi) sahibin cevabını aynen aktardı: «Hepsi önerin gibi» (2026-12-17). Listenin kaydı
  `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-17-01.md` (CT · Destek'in yerel dalı
  `chore/ct/owner-decisions-2026-12-17`, commit `eb0224d3e`; bu kaydın yazıldığı anda main'de değil). Bu kayıt o listenin 11.
  satırıdır.
- **Kişi adı:** Yazılmaz; sahip = MOD-0018 sahibi (onaylayıcı listesinde GMG-ERP).

## Karar

| # | Karar | Liste satırı | Açtığı adım |
|---|---|---|---|
| 1 | `LoadPlanner` ("Yük planlama") ve `SupplierEvaluator` ("Tedarikçi değerlendirme") rol şablonları **tek Auth paketinde, iki bölüm** olarak yazılır. Yük planlama bölümü hemen yazılır ve kodlanabilir hâle gelir; Tedarikçi değerlendirme bölümü MOD-0147 DL-3 `supplier-performance` izinlerini manifestte bildirdiğinde açılır. | 11 | Kimlik ön kontrolü + paket yazımı |

## Dayanak (önceki sözler)

- `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-08.md` YY-1 (rol kodu `LoadPlanner`, içerik
  `supplychain.loads.read`, `.create`, `.transition`; kiracı modülü alınca uygulanır; var olan kiracıları Auth kulesi ölçer),
  YY-2 (şablon yalnız modülün kendi izinlerini verir), YY-4 ve YY-7 (iki şablon onaylı; sıra önce `LoadPlanner`, sonra
  `SupplierEvaluator`; ön koşul MOD-0147 DL-3).

## Ölçüm (2026-12-17, salt okunur)

- **Kimlik ön kontrolü (DCP-002, fail-closed):** `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0018-FU34
  --name "Load Planner and Supplier Evaluator Role Templates" --parent MOD-0018` → `OK MOD-0018-FU34: proven against
  Blueprint/registry`, çıkış 0. `git log --all -S "MOD-0018-FU34"` → sonuç yok. Ad bir öneridir.
- **Keşif:** `--discover "load planner supplier evaluator role template supplychain loads supplier performance"`, çıkış 3;
  rapor `docs/records/audits/2026-12/mod-0018-fu34/DISCOVERY.txt`, rapor-sha256 `5d886de9…`. Bulgular: MOD-0147 (blueprint,
  SoR, registry, paket — izinlerin kaynak modülü, mükerrer değil); gateway `roles` ve `suppliers` var olan rotalar; görev
  bulguları kelime eşleşmesi, Q354 ve Q477 rol şablonu konusunda okunmalıdır.
- **İzinler:** `supplychain.loads.read`, `.create`, `.transition` main'de (`LoadPermissions.cs:4-6`) ve manifestte
  (`RoutingLoadPlanningManifestProvider.cs`). `supplychain.supplier-performance.read`, `.evaluate`, `.publish` yalnız sabit
  olarak var (`SupplierPerformancePermissions.cs`); hiçbir manifest sağlayıcısı bildirmiyor.

## Sınırlar

- Bu kayıt paket yazımı içindir. Kayıt satırı (registry), kod, push, PR ya da birleştirme izni değildir; paket onayı ayrıca
  sahibin «onayla» sözünü ve CT-APR-01 satırını ister.

Bu kayıt commit'ten sonra değiştirilmez.
