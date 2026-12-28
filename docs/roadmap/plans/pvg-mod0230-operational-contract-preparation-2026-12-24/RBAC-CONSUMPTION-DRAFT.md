# PVG MOD-0230 RBAC tüketim hazırlığı

**TASLAK / NON-DISPATCH · 2026-12-24.** Sabit kaynak `6ff4349ca8d53f790b705c466da31b6621047316` (S). Bounded statik eşleme; runtime güvenlik kabulü veya imzalı sözleşme değildir. [21 Aralık gerçek kabulü](../../../records/decisions/2026-12/pvg-owner-decisions-approval-2026-12-21.md) M103-RBAC’in imza/rol/bağımlılık yaklaşımını kabul eder; kaynak sahibi imzası, çalışan adapter ve E5 üretmez. [Tarihli M1-03](../pvg-owner-decisions-2026-12-21/M1-03-OPERATIONAL-APPROVALS.md) kendi ölçüm tarihinin taslağıdır.

[Pack](../../../../execution/domains/pharmacovigilance/module-packs/MOD-0230-case-intake-triage.md) revision 23: `status: ready-for-dev`, `approval_status: approved`, `build_gate: open`, `operational_runtime_gate: closed`. Üstteki revizyon açıklaması bunları dar ACL test kaynağı geçişinin insan onayıyla sınırlar; bütün ürün/runtime onayı değildir. [Domain](../../../../execution/domains/pharmacovigilance/domain-config.md) PVG’nin ortak temelleri yeniden üretmesini açmaz. OD-PVG-1 anahtar ailesi/katalog→Auth yolu ve OD-PVG-2 `tenant_id`/subject kararı korunur.

## Kaynakta görülen beş anahtar

Önek her satırda tam olarak `pvg.case-intake-triage.`. API tabanı `/api/v1/pv-case-intake-triage`; MVC tabanı `/Pharmacovigilance/CaseIntakeTriage`; MVC Gateway’e `/api/pv-case-intake-triage` ailesini çağırır. Kaynaklar: [API](../../../../services/Diten.PvgService/src/Diten.PvgService.Api/PvgCaseIntakeTriageEndpoints.cs), [uygulama](../../../../services/Diten.PvgService/src/Diten.PvgService.Application/RegPvBase/PvgIntakeDraftApplicationService.cs), [MVC](../../../../frontend/Diten.Web/Controllers/PharmacovigilanceCaseIntakeTriageController.cs).

| Tam anahtar | API → uygulama çağrısı / operation | MVC çağrı ve gate |
|---|---|---|
| `pvg.case-intake-triage.read` | GET taban → `ListDraftsAsync/GetList`; GET `/{id}` → `GetDraftByIdAsync/GetById` | `Index`, `Details`: `RequirePage`; `List`, `Detail`, `Options`: `RequireJson` |
| `pvg.case-intake-triage.create` | POST taban → `CreateDraftAsync/Create` | `Create`: `RequirePage`; `api/create`: `RequireJson` |
| `pvg.case-intake-triage.update` | PUT `/{id}` → `UpdateDraftAsync/Update` | `Edit`: `RequirePage`; `api/update/{id}`: `RequireJson` |
| `pvg.case-intake-triage.triage` | POST `/{id}/triage` → `TriageDraftAsync/Triage` | `api/triage/{id}`: `RequireJson` |
| `pvg.case-intake-triage.route` | POST `/{id}/route` → `RouteDraftAsync/Route` | `api/route/{id}`: `RequireJson` |

API yedi route’ta `RequireAuthorization()` kullanır; permission denetimi veri işlemlerinde `EnsureContextPermissionGuardrailsAsync` → `IPvgPermissionGate.EvaluateAsync` yolundadır. MVC `[Authorize]` taşır; `[HasPermission]` attribute’u yerine yukarıdaki house-pattern çağrıları vardır. Yazma MVC eylemleri ayrıca antiforgery filtresi taşır. AC-34 options istisnası: API GET `/options` tenant eşleşmesini denetler; actor/correlation, store veya permission portunu çağırmaz. MVC Options ise read ister. Bu eşleme istisnayı yeniden kararlaştırmaz.

## Tenant, actor ve scope’un gerçek sınırı

[Host](../../../../services/Diten.PvgService/src/Diten.PvgService.Api/PvgServiceApiHost.cs) JWT bearer issuer/audience/lifetime/signing-key doğrulamasını yapılandırır. API `PvgCaseIntakeRequestContext.From`: `X-Tenant-Id` ilk header değerini trim eder, GUID çözer; principal’daki `tenant_id` GUID’ine eşitliği ister; ardından canonical GUID string’ini `PvgServerTenantContext` yapar. Actor, principal’daki `ClaimTypes.NameIdentifier`, yoksa `sub`; tür `actor_type` olur. Body’den actor/tenant çözmez. `X-Correlation-Id` ayrı yerel şekil kontrolüdür; trace authority imzası değildir. Gateway’in header üretimi bu okumada çalıştırılmadı/doğrulanmadı.

MVC `AddAuthHeaders`, principal `tenant_id` değerini header’a; access-token cookie’den okuduğu tokenı varsa Bearer’a; `TraceIdentifier` değerini correlation header’a koyar. Tenant yoksa proxy göndermez. Bu, Auth issuance/grant zincirinin kabul kanıtı değildir.

[Permission request](../../../../services/Diten.PvgService/src/Diten.PvgService.Application/RegPvBase/PvgPermissionRequest.cs) yalnız operation, required key, tenant ID, actor ID, correlation ID taşır. ActorKind yerelde zorunludur; request’e taşınmaz. Rol/grant/permission listesi veya row-scope alanı yoktur. Uygulamanın okunan list/detail yolları persistence scope’unu tenant ID ile kurar; `IDataScopeResolver` tüketimi bu yollarda gösterilmez. Bu, tüm repo için yokluk iddiası değildir. FieldSecurity gate’i ve tenant filtresi ayrı koşullardır; RBAC allow satır/alan erişimini kendiliğinden sağlamaz.

## Default deny ve imzaya kalan tamlık

Host, `UseNonProductionAdapters` dalında `IPvgPermissionGate → DenyAllPermissionGate` kaydeder; adapter her request’e `PVG_PERMISSION_DENIED` döner. Uygulama actor/correlation kontrolünden sonra portu çağırır; ret `Blocked` olur. Bu operasyonel adapter veya rol/scope matrisi değildir. [MVC helper](../../../../frontend/Diten.Web/Security/PermissionClaims.cs) authenticated principal’da permission/permissions varyantlarını, ayraçlı değerleri ve `*` değerini case-insensitive kabul eder. Bu gözlem operasyonel portun aynı davranışı seçtiği anlamına gelmez.

MOD-0018/Auth/Platform access-governance kaynağı ve PVG paket sahibi, **`PVG-MOD0230-RBAC-Contract v1`** için şunları sürüm/commit/hash’e bağlamalıdır; imzalayan kişi/delege **TBD**:

- Beş key × actor/rol × işlem/yüzey matrisi; mevcut katalog→Auth ve grant sahipliği; claim üretimi ve tüketim zinciri; MVC helper ile port arasındaki semantik uyumun sahibi tarafından tanımlanması.
- Tenant/actor kaynağı ve doğrulama sınırı; role/permission/scope bilgisinin operasyonel adapter’e nasıl güvenilir ulaşacağı; karar/ret/bağımlılık arızası ve no-PHI davranışı. Bu taslak yeni claim, rol, namespace, seed veya HTTP status seçmez.
- SEC-002 satır kapsamının PVG karşılığı, resolver tüketimi, desteklenen include/exclude türleri, boş/hatalı kapsam ve doğrudan-ID davranışı; kapsam yetki türetmez. Uygulama ve delil henüz burada sağlanmadı.
- Kaynakla bağlı deny/missing actor/tenant/permission/scope, cross-tenant ve scope dışı erişim, API’yi doğrudan çağırma, UAS iskeletsiz ret ve grant değişimi kanıtı; DL-4/6/7/9 kabul seviyesi ayrı korunur. Hiçbiri bu okumada koşturulmadı.

API `ToHttpResult` bugün Succeeded→200, Invalid→400, diğer outcome→409 yazar; MVC missing permission yolları 403 üretir. Evrensel 401/403/404 sonucu çıkarılmaz. OD-PVG-3 status kararı ile MOD-0041/Ops regulated zarf imzası/uygulaması ayrıdır. AuditEvent/merkezi yazma, FieldSecurity, workflow/evidence ve trace önkoşulları RBAC imzasıyla kapanmaz. FU03 DL-3…6 ve ayrı izin bekleyen PVG DL-5 burada açılmaz. **Operational NO-GO sürer.**
