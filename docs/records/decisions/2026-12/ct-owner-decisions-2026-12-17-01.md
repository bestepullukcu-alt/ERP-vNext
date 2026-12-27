# CT sahip kararları — 2026-12-17 (01) (Ali) — sahipte bekleyen 20 madde, CT önerileriyle

- **Tarih:** 2026-12-17. **Karar veren:** Ali (GMG-ERP; Auth, MDM, MOD-0021, MOD-0023, MOD-0024 sahibi).
- **Sahibin sözü (aynen):** «Hepsi önerin gibi» — CT · Destek ve koordinasyon oturumunda, aşağıdaki 20 soru ve CT
  önerilerinin listesine cevap olarak. Her satırdaki "Karar" sütunu, o sorudaki CT önerisinin kendisidir.
- **Kaynak:** dört salt-okunur CT taraması (origin/main `fa20c465b`); her maddenin kaynağı satırında.
- **Sınır:** Bu kayıt kod, push, PR, birleştirme ya da dağıtım izni değildir. Her satırda "Açtığı adım" yazanın dışında
  bir yetki vermez. Kod başlatma, push ve PR her iş için ayrı söz ister.

| # | Konu | Karar (CT önerisi) | Açtığı adım | Kaynak |
|---|---|---|---|---|
| 1 | CRM'nin Auth test projesine `AccountContactReadAllPermissionSeedTests.cs` eklemesi (MOD-0149-FU02 OD-11b, XMC-001) | Evet. Yalnız bu tek test dosyası; üretim kodu değişmez | CRM pakete yazar | `docs/records/decisions/2026-12/mod0149-fu02-owner-decisions-01.md` (OD-11b, dal 293a3d54f) |
| 2 | PR #538 (MOD-0155-FU08 beşinci tur) | K-FU08-11 ve K-FU08-12 için kayda geçen Ali cevapları doğru kabul edildi. Kayıt dosyasının yeniden düzenlenmesi (docs-organization K4) bu seferlik kabul; sonraki düzeltmeler yeni kayıtla. CI yeşil olunca Ali birleştirir | Birleştirme (Ali, CI yeşil sonrası) | PR #538 |
| 3 | PR #551 (MDM rakip ürünler ekranı) | MDM liste ucu genişlemesi ve yeni `export` ucu kabul (XMC-001). CI-10 (`colReorder`, `CompetitorProducts/index.js:263`) düzeltilip CI yeşil olmadan birleşmez | Beste düzeltir; sonra Ali birleştirir | PR #551 |
| 4 | PR #552 (CRM-ACCOUNT-LOOKUP 1.1.0) | CI (kapasite iptali) yeniden koşup yeşil olunca birleştir | Birleştirme (Ali) | PR #552 |
| 5 | MOD-0018-FU32 K-14 | Sayım ve geri çağırma rolleri için ayrı kopya düzenek; dondurulmuş depo koduna dokunulmaz | Paket 5. sürüm yazımı (yeni inceleme + onay) | `MOD-0018-FU32-…md:1206` |
| 6 | MOD-0018-FU32 K-6 | Sekiz rol kodu paketteki gibi; açıklamalar çeviri ajanıyla 5 dilde | Paket 5. sürüm yazımı | `MOD-0018-FU32-…md:1198` |
| 7 | MOD-0018-FU32 K-19 | 3D depo izni mevcut kiracılara yalnız o izni ekleyen dar, tek seferlik çalıştırmayla | Paket 5. sürüm yazımı | `MOD-0018-FU32-…md:1211` |
| 8 | MOD-0018-FU32 DL-1 | Auth sırasına girer | Kuyruk satırı + hazırlık | `MOD-0018-FU32-…md:1177-1187` |
| 9 | Tedarikçi kabulü onay şablonu (S-3) | `PROC-SUPPLIER-ONBOARDING`, sahibi Satın Alma, onaylayan "Tedarikçi Onaylayıcı" rolü (rol tabanlı) | MOD-0140 DL-4 paket revizyonu + şablon kaydı | `MOD-0140-supplier-onboarding.md:586`, `:761`; `ali-mdm-auth-answers-2026-11-30.md:28` |
| 10 | Satın Alma Yöneticisi rolü | Auth paketi MOD-0018-FU33, rol kodu `ProcurementManager`; paket şimdi, kod Satın Alma izinleri Auth'a bildirdikten sonra | Kimlik ön kontrolü + paket yazımı | `mod-0018-fu33-decisions-01.md`; `MOD-0141-…md:487` |
| 11 | `LoadPlanner` + `SupplierEvaluator` rol şablonları | Tek Auth paketi, iki bölüm: Yük planlama hemen, Tedarikçi değerlendirme izinleri (MOD-0147 DL-3) gelince | Kimlik ön kontrolü + paket yazımı | `ct-owner-decisions-2026-12-04-08.md` YY-1, YY-4/YY-7 |
| 12 | MOD-0018-FU27 (Hazine izin eki) | Önce CT kısa özet + başlık düzeltmesi + inceleme satırı hazırlar; Ali özeti okuyup ayrıca onaylar | Özet ve hazırlık (onay değil) | `MOD-0018-FU27-…md:1-40`; `treasury-intake-owner-decisions-07.md:46-50` |
| 13 | MOD-0290-FU08 DL-1 (MDM servis token'ı) | Şimdi başlasın: CT prompt, kabul betiği, kuyruk satırı, inceleme ve dağıtım kapısı; işçi başlatma sözü ayrıca Ali'den | Prompt hazırlığı | `approvals.tsv:128`; `MOD-0290-FU08-…md:556-610` |
| 14 | MDM-0220-FU01-DL1 (şirket kısa kodu kilidi) | FU08 ile paralel; CT prompt'u yeni tabana sabitler, inceler, kapıdan geçirir | Prompt yenileme | `master-data-management/work-packs/CT-QUEUE.tsv:5` |
| 15 | WF-S17 için MDM tüketici testi (AC-W3, AC-W17) | Küçük iş olarak açılır | Paket/prompt hazırlığı | `mod0023-s17-architecture-audit-01.md:118-122`; `treasury-intake-owner-decisions-02.md:325` |
| 16 | Hazine'nin 5 onay şablonu (WF-TPL-01) | Hazine DL-1 başlayana kadar bekler; kuyruk satırı DISCOVERED kalır | Yok | `workflow/CT-QUEUE.tsv:4` |
| 17 | PVG `PVG-MOD0230-AuditEvent-v1` sözleşmesi | MOD-0021-FU03 (bac14a08) sürümü sözleşme olarak onaylandı; geçerlik PR #548 birleştikten sonra | MOD-0230 `:1262` kutusunun PVG tarafından işaretlenmesi (#548 sonrası) | `MOD-0230-case-intake-triage.md:1262`, `:2547` |
| 18 | SEC-002 kural commit'i 37f82a227 | Kural main'den açılan yeni dala alınır, ayrı PR | Dal + yerel commit; push/PR komutlarını Ali çalıştırır | yerel dal `claude/mod0024-task-request-ui-pack-d4dd1e` |
| 19 | AUD-001 §3 satır 3 (`System` / `Service`) | Metin koda uyar: servis jetonu `Service`, kişisiz iş `System` | `.antigravity` tek satır düzeltme + `sync_adapters.py` | `.antigravity/rules/audit-trail-standard.md:103`; `AuditEnums.cs:76-84` |
| 20 | MOD-0024-FU02 açık kararları | Önce DL-1'i açan 2, 3, 4 numaralı kararlar ayrı turda sorulur | Yeni soru turu | `MOD-0024-FU02-task-request-screen.md:187-198` (dal) |

**Soru gerekmeyenler (ölçüldü):** GxP fail-closed kapalı (AUD-001 K2, 2026-10-02); WMS Q-13 kapalı
(`mvp5-wms-ct-owner-decisions-2026-11-13.md:182-185`); BL-667 tetikleyicisi (BL-584) gelmedi; #548 ve #553 Beste'nin
birleştirmesini bekler; kuyruk bayatlıkları CT işidir.
