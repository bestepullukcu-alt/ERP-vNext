# Eski düzenden EES'e ad ad harita

Bu dosya eski yapay zekâ geliştirme düzeninin (`.antigravity/`, eski kule, eski akış araçları) her parçasının EES'teki akıbetini gösterir.
Yalnız bir listedir: hiçbir dosyayı değiştirmez, silmez, taşımaz, kapatmaz. "Yerini aldı" yeni akış için geçerlidir; eski akışta süren iş, kapanışa dek eski parçayı kullanır.
Dört akıbet kullanılır: süreç parçasının yerini yeni parça aldı · ürün standardı yürürlükte kalır · donuk, yeni akış okumaz ve yazmaz · karar bekliyor.

Akıbetler:
- `yerini aldı: <yeni ad ya da kural no>` — süreç parçası; yerine geçen dosya, komut, ajan ya da kural.
- `ürün standardı, kalır` — yürürlükte; yeni kartlar anar (`cards/core.md` Ç2, Ç28).
- `donuk, üretilmez` — karşılığı yok; dosya yerinde durur, yeni akış yüklemez ve yazmaz.
- `karar bekliyor` — akıbeti düzenin sahibinin kararına bağlı; o güne dek olduğu gibi kalır.

Kısaltma: T… `cards/ct.md`, L… `cards/lane.md`, Ç… `cards/core.md`, Y… `cards/writer.md`, MP… `standards/module-pack.md`; yollar `.ees/` altında, ajanlar `ees-<ad>` olarak üretilir.

## Ajanlar (`.antigravity/agents/`, 20)

| Eski ad | Akıbet |
|---|---|
| backend-architect | yerini aldı: ees-worker |
| business-analyst | yerini aldı: ees-analyst |
| code-quality-agent | yerini aldı: ees-auditor |
| data-agent | yerini aldı: ees-worker |
| debugger | yerini aldı: ees-worker (L27 küçük düzeltme) |
| devops-agent | donuk, üretilmez: ihtiyaç ölçülmedi |
| documentation-writer | yerini aldı: ees-docs |
| explorer-agent | yerini aldı: /ees-module-research |
| frontend-ui-ux | yerini aldı: ees-worker |
| integration-agent | yerini aldı: ees-integration |
| l10n-agent | yerini aldı: ees-l10n |
| module-pack-author | yerini aldı: ees-pack-author |
| orchestrator | yerini aldı: /ees-ct, /ees-lane (T1, L1) |
| performance-optimizer | donuk, üretilmez: ihtiyaç ölçülmedi |
| product-manager | donuk, üretilmez: plan hazır gelir (T5) |
| product-owner | donuk, üretilmez: plan hazır gelir (T5) |
| read-only-auditor | yerini aldı: ees-auditor |
| security-agent | yerini aldı: ees-security-auditor |
| testing-agent | yerini aldı: ees-worker (L22) |
| user-manual-generator | yerini aldı: ees-docs |

## Beceriler (`.antigravity/skills/`, 16)

| Eski ad | Akıbet |
|---|---|
| control-tower | yerini aldı: /ees-ct, /ees-module-research |
| resx-check | ürün standardı, kalır: ees-l10n okur |
| api-patterns, architecture, backend-specialist, clean-code, code-review-checklist, database-design, frontend-design, frontend-specialist, gateway-specialist, i18n-localization, lint-and-validate, performance-profiling, testing-patterns, vulnerability-scanner | donuk, üretilmez: genel bilgi, kartlar anmaz |

## İş akışları (`.antigravity/workflows/`, 18)

| Eski ad | Akıbet |
|---|---|
| add-module | yerini aldı: /ees-lane (L2 sıfırdan) |
| add-page | yerini aldı: /ees-lane (L2 ek) |
| prepare-module-pack | yerini aldı: ees-pack-author (MP2) |
| prepare-capability-pack | donuk, üretilmez: yeni akışta çok modüllü iş L25 ile |
| read-only-audit | yerini aldı: ees-auditor |
| tenant-audit | yerini aldı: ees-security-auditor |
| test | yerini aldı: L22 |
| reconcile-records | yerini aldı: L34 |
| details-page-rules, quality-gate-datatable, migrate-datatable-v2, connect-module-to-workcenter | ürün standardı, kalır |
| add-endpoint-cqrs, add-mongo-collection, backend-specialist-bootstrap | donuk, üretilmez: işçi kural haritasını okur (Y6) |
| bootstrap-domain | donuk, üretilmez: eski Excel kurulumu |
| debug | donuk, üretilmez: ihtiyaç ölçülmedi |
| release-checklist | donuk, üretilmez: canlıya geçiş sonraki başlık |

## Kurallar (`.antigravity/rules/`, 46)

| Eski ad | Akıbet |
|---|---|
| GEMINI.md | karar bekliyor: Gemini / Antigravity kopyası araç onayına bağlı |
| git-safety | yerini aldı: Ç23–Ç25 (eski akışta ve Çekirdek 8'de kapanışa dek geçerli) |
| git-backup-policy | karar bekliyor: yedek konusunun yeni karşılığı yok |
| module-pack-standard | yerini aldı: standards/module-pack.md (eski paketlerde geçerli) |
| capability-pack-standard | donuk, üretilmez: yeni akışta çok modüllü iş L25 ile |
| cross-module-change-consent | ürün standardı, kalır: L31 ve Y5 anar |
| status-reporting-and-evidence | yerini aldı: T37, Ç21, Ç29 |
| api-conventions, audit-trail-standard, business-module-enforcement-standard, code-style, configuration-safety, data-scope-enforcement, dev-runbook, diten_standards, docs-organization, dynamic-localization-standard, entity-base-template, entity-versioning, erp-architecture, frontend-datatable-template, frontend-details-template, frontend-form-template, frontend-js-standard, frontend-standards, handler-design, localization-standard, logging-observability, module-self-registration-standard, mongo-indexing, multi-tenancy, page-help-and-keyboard, permission-key-standard, pipeline-behaviors, platform-global-search-registry, platform-lookups-reference-data, ports, premium-modal-standard, record-coding-standard, repository-standard, response-envelope, routes, security-jwt, unauthorized-surface-standard, views-organization, workcenter-bridge-standard | ürün standardı, kalır |

## Araçlar, defterler, belgeler

| Eski ad | Akıbet |
|---|---|
| verify_module_id.py, verify_datatable_page.py, list_screen_touch_hook.py | ürün standardı, kalır: yeni akış koşar |
| excel_parser.py | donuk, üretilmez: eski Excel kurulumu |
| verify_all.py | donuk, üretilmez: yalnız eski kayıtlar anıyor (doğrulanmadı) |
| pack_approval.py | yerini aldı: L16, scripts/ees/pack_fingerprint.py (CI'daki defter kontrolü hâlâ koşar) |
| pack_readiness.py | yerini aldı: scripts/pack_contract_check.py |
| prompt_gate.py | yerini aldı: L20, templates/lane-forms.md |
| review_zip.py | yerini aldı: L15, templates/pack-review-request.md |
| acceptance_record.py | yerini aldı: L30, T10 |
| ct_queue.py | yerini aldı (kısmen): T17, templates/lane-record.md |
| ct_route.py | yerini aldı (kısmen): T20 |
| status_report.py, status_report_v2.py | yerini aldı: T37, templates/ct-summary.md |
| flow_metrics.py | yerini aldı: T35 |
| run_record.py | karar bekliyor: komut kanıtının yeni karşılığı yok |
| merge_append_only.py | donuk, üretilmez: yeni akış defter yazmaz |
| approvals.tsv, reviews.tsv, append-only-exceptions.tsv, POLICY-START.md, POLICY-REVIEW-START.md, POLICY-DISPATCH-REVIEW-START.md, POLICY-BRANCH-START.md | donuk, üretilmez: değişmez geçmiş; CI'daki yalnız ekleme kontrolü sürer |
| approvers.tsv | karar bekliyor: canlı biçimde onaylayanların listesi olabilir |
| control-tower-sop.md, control-tower-operating-card.md | yerini aldı: cards/ct.md, cards/lane.md, /ees-ct, /ees-lane |
| AGENTS.md Çekirdek | karar bekliyor: ürün maddeleri kalır; süreç maddelerinin (1, 7, 8) yeni akıştaki karşılığı cards/core.md |
| AGENTS.md §7 | karar bekliyor: yeni akıştaki karşılığı .ees/agents/ (ees-*) |
| AGENTS.md §8 | karar bekliyor: yeni akıştaki karşılığı /ees-lane (L2) |
| AGENTS.md §9, `feature/` öneki | karar bekliyor: yeni akıştaki karşılığı `lane/` öneki (T28, L11) |
| AGENTS.md §10 | karar bekliyor: yeni akıştaki karşılığı standards/module-pack.md (MP2) |

Hiç değişmeyenler: kayıtlar (`docs/records/**`), `execution/approvals/` defterleri, eski paketler ve `.antigravity/**` dosyaları; hepsi yerinde, değişmez geçmiş ya da yürürlükte standarttır.
Eski süreci kapatmak sonraki bir adımdır ve yalnız düzenin sahibinin sözüyle yapılır; bu dosya hiçbir şeyi kapatmaz.
Bu listede olmayan CI ve ürün araçları (`scripts/` altındaki ölçüt kapsamı, sayfa uyumu, duman testleri ve benzerleri) yerinde ve yürürlüktedir.
Bu liste `.ees/standards/ees-change.md` yoluyla güncellenir.
