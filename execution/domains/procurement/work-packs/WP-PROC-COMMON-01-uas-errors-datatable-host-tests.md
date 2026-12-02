# WP-PROC-COMMON-01 — MVP-2 Procurement ortak düzeltmeler: yetkisiz yüzey (UAS-001), hata kodu çevirisi (7 dil), liste standardı, gerçek ana makine testleri

> **TASLAK — başlama kapısı KAPALI** (Bölüm 3). Bu belge kod, commit ya da dağıtım izni değildir. Yeni MOD kimliği açılmadı.
>
> **Karar notu (2026-11-30).** Beş paketin Revizyon 2'si bu belgedeki taslaktan yazıldı ve sahip kararları R-1…R-6 (`docs/records/decisions/2026-11/ct-owner-decisions-2026-11-30-05.md` §2)
> ile CT kararlarına göre yerinde tamamlandı; çakışmada **paket kazanır**. Bu belgede yalnız kararlarla çelişen satırlar düzeltildi
> (Bölüm 5 tablosundaki R-1…R-6 bu belgenin kendi satır numaralarıdır, sahip kararlarıyla karıştırılmaz): MOD-0142'de sözleşme dosyası
> yazılmaz (tablo R-2); toplu silme yolunda paket metni koda göre düzeltilir ve `createRfxEvent` 404 sözleşmeye eklenir (tablo R-6); künye
> `owner` / `branch` değişmez; ürün seçiciler için ikinci revizyon kabul edilir (Bölüm 5). Hata kodu adı `SUPPLIER_NOT_TRANSACTABLE`
> bu belgede zaten günceldir (eski ad: 0 satır).
>
> **Karar notu — paket Revizyon 3 (2026-11-30).** MOD-0141, MOD-0142 ve MOD-0145 Revizyon 2 bağımsız incelemeden geçemedi (KOŞULLU), MOD-0144 Revizyon 2 incelenmedi; dördü Revizyon 3 olarak yeniden yazıldı (`docs/records/decisions/2026-11/ct-owner-decisions-2026-11-30-06.md`). MOD-0143 sahip kararını (V-1) bekler ve bu notun dışındadır. Çakışmada **paket kazanır**; bu belgede yalnız çelişen satırlar düzeltildi: (**V-2**) sunucu modundaki her liste için dışa aktarma ucu DL-4'ün kapsamındadır (Bölüm 5 R-2, AC-C3, Bölüm 7); (**V-7**) MOD-0142-FU01 DL-1 main'e girmeden MOD-0142'nin DL-3 ve DL-4'ü başlamaz (Bölüm 3; AC-D5); "kayıt bulunamadı" yüzeyi yalnız servis 404 içindir (AC-A2); listelerde "Düzenle" satır eylemi bugün yoktur — ölçüt "yoktur, koruma testi" oldu (Bölüm 9'daki "Düzenle" sorusunun önerisi); MOD-0142-FU01 kodlarının ekran eşlemesinin sahibi FU01'dir (AC-B1).
>
> **Karar notu — Revizyon 4 (2026-12-01).** Sahip kararları W-2, W-3, V-1 (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-01-01.md` §1) paketlere yazıldı: MOD-0142 Revizyon 4, MOD-0143 Revizyon 3, MOD-0144 Revizyon 4, MOD-0145 Revizyon 4 (hepsi onaysız). Çakışmada **paket kazanır**; bu belgede yalnız kararlarla çelişen satırlar düzeltildi ve yukarıdaki iki notun çelişen kısımları bununla geçersizdir: (**W-3**) MOD-0142'de GRN dışa aktarma ucunun sözleşme satırı **bu işin DL-4'üne** (paketin DL-5'i) girer; liste ucunun satırı da aynı sürüme alınır (CT önerisi) — "MOD-0142'de sözleşme dosyası yazılmaz" / "takip satırıdır" ifadeleri kalktı (Bölüm 5 R-2); (**W-2**) MOD-0142'nin Grn Web dosyalarında bu işin DL-1 (Parça B) ve DL-2 (Parça A) dilimleri MOD-0142-FU01 DL-3'ü **beklemez**; ortak dosyada FU01 önce birleşmişse onun üstüne yazılır (V-7 korunur) — "aynı dosyaya aynı anda iki dal açılmaz" kuralı bu dosyalar için uygulanmaz (Bölüm 3); (**V-1**) MOD-0143 artık beklemiyor: InvoiceMatch ekranının listesi **istisna kuyruğudur** (yalnız uyuşmayan faturalar) — bu işin DL-4'ü InvoiceMatch'te `GET /api/invoice-match/exceptions` ucunu sunucu moduna taşır ve dışa aktarma ucu `GET /api/invoice-match/exceptions/export`'tur; fatura kaydı ucu (`listInvoices`) ve bütün faturalar listesi ayrı iştir (Bölüm 4.3, AC-C3). Ölçüm ek bilgisi (karar değil): InvoiceMatch listesinde de "Düzenle" satır eylemi yoktur (Bölüm 9 Soru 4 — MOD-0143 Revizyon 3 §11). MOD-0142'nin yeni DL-6'sı (sipariş bağı; K-090, K-158, K-159, K-225) bu işin dilimi **değildir**.
> **Karar notu — Revizyon 5 (2026-12-01).** Sahip kararları X-1, X-4 (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-01-02.md`), Y-1, Y-2 (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-01-03.md`) paketlere yazıldı: MOD-0142 Revizyon 5, MOD-0143 Revizyon 4 (ikisi de onaysız). Çakışmada **paket kazanır**; bu belgede yalnız çelişen satır düzeltildi: (**X-4**) InvoiceMatch istisna kuyruğunda Sil ve Toplu sil **yoktur** — bu işin DL-4'ünde (paketin DL-5'i) kalkar, seçim sütunu ve toplu çubukla birlikte (AC-A3); (**Y-2**) aynı dilimde kuyruğun varsayılan durum süzgeci `Open`'dır (MOD-0143 AC-C7). Y-2'nin yeniden eşleştirme kuralı ve X-1 / Y-1 (mal kabulde miktar sınırı ve sipariş satırı seçicisi) bu işin dilimlerinde değildir — paketlerin DL-6'sıdır.
> **Karar notu — Revizyon 6 (2026-12-01).** Paketler yeniden yazıldı (hepsi onaysız): MOD-0141 Revizyon 4, MOD-0142 Revizyon 6, MOD-0143 Revizyon 5, MOD-0144 Revizyon 6, MOD-0145 Revizyon 6 (girdi: bağımsız incelemeler `docs/records/reviews/MOD-014x/2026-12-01-*.md` ve `2026-11-30-f4274982.md`, sahip kararları `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-01-05.md` Q-1…Q-6 ve `-06.md` G-1, düzeltme planı `docs/records/audits/2026-12/surec-fark-duzeltme-plani-2026-12-01.md` D-01…D-04 ve K-160). Çakışmada **paket kazanır**. Bu işin dilimlerine düşen tek ek: (DL-4 = paketlerin DL-5'i) `Diten.ProcurementService.Api.csproj` tek satırlık `ListExport` referansı **beş** paketin ortak satırıdır (MOD-0143 istisna kuyruğu dahil; ilk birleşen ekler) ve MOD-0145'in DL-5 sabotajlarına SC-9…SC-12 eklendi (413, geçersiz biçim 400, `cursor` ile `start` / `length` birlikte 400, silinmiş RFx dosyada yok). Yeni kurallar (Q-2 bayat istisnalar, D-01…D-04, K-160, G-1) bu işin dilimlerinde değildir — paketlerin DL-6, DL-7 (MOD-0143), DL-9 / DL-10 (MOD-0141) dilimleridir. Bu belgede çelişen satır bulunmadı; satır değiştirilmedi.
> **Karar notu — Revizyon 7 (2026-12-01).** Paketler yeniden yazıldı (hepsi onaysız): MOD-0141 Revizyon 5 (Revizyon 4 ve 3'ün yerine geçer — sahip kararı H-4), MOD-0142 Revizyon 7, MOD-0143 Revizyon 6, MOD-0144 Revizyon 7, MOD-0145 Revizyon 7 (girdi: incelemeler `docs/records/reviews/MOD-014x/2026-12-01-{5cf0b22b,25af13a5,eaaf568b,73de80d2,d2679bd9}.md`, Revizyon 3 incelemeleri `docs/records/reviews/MOD-0141/2026-11-30-f4274982.md` ve `docs/records/reviews/MOD-0145/2026-11-30-61c3af98.md`; sahip kararları `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-01-07.md` H-1…H-7). Çakışmada **paket kazanır**. Bu işin dilimlerine düşen ekler (hepsi CT önerisi): (DL-4 = paketlerin DL-5'i) MOD-0141 ve MOD-0145 listelerinde çoklu durum süzgeci yeni, isteğe bağlı, tekrarlı `statuses` parametresiyle gider — mevcut `status` değişmez, sözleşme yalnız eklemeli; MOD-0141 dışa aktarma sütun listeleri adıyla ve iki satır sınırı yolu (liste `length` 1…500, dışa aktarma 50 000); sabotaj ekleri MOD-0141 SC-9…SC-13, MOD-0145 SC-13; sözleşme sürüm numaraları sabit değildir — dilim başında `origin/main` + bir küçük sürüm. Ortak denetim defteri / `Debt` listesi beş pakette tek metindir (paketlerin §5'i); bu işin dilimleri o iki dosyaya dokunmaz. Yeni kurallar (H-1…H-7) bu işin dilimlerinde değildir — paketlerin DL-6 / DL-7 (MOD-0142 DL-6, MOD-0143 DL-6 / DL-7, MOD-0145 DL-6 / DL-7) ve DL-9 / DL-10 (MOD-0141) dilimleridir. Bu belgede çelişen tek satır düzeltildi (MOD-0145 `createRfxEvent` 404 satırındaki "sözleşme 1.2.0").
>
> **Karar notu — Revizyon 8 (2026-12-01).** Paketler yeniden yazıldı (hepsi onaysız): MOD-0141 Revizyon 6, MOD-0142 Revizyon 8, MOD-0143 Revizyon 7, MOD-0144 Revizyon 8, MOD-0145 Revizyon 8 (girdi: incelemeler `docs/records/reviews/MOD-014x/2026-12-01-{d5b74b43,6bf14c20,03c5b8fe,78cc44b7,49a40cc8}.md`; sahip kararları `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-01-08.md` J-1…J-4; yeni taban `origin/main` `5d4b97957` — PR #465, #466, #467 birleşti). Çakışmada **paket kazanır**. Bu işin dilimlerine düşen ekler (hepsi CT önerisi): (DL-4 = paketlerin DL-5'i) çoklu durum süzgecinin yeni, isteğe bağlı, tekrarlı `statuses` parametresi MOD-0142 (Grn) ve MOD-0144 (Contracts) listelerine de uygulanır — mevcut `status` değişmez, sözleşme yalnız eklemeli; MOD-0144'te her değer türetilmiş durumla süzülür; MOD-0141 talep dışa aktarmasında `lineCount` = satır sayısı, `needBy` = en erken dolu satır tarihi (yoksa boş hücre), iki sütun sunucu modunda sıralanamaz (`orderBy` 400); sabotaj ekleri MOD-0141 SC-14, SC-15, MOD-0142 SC-13, SC-14, MOD-0144 SC-12…SC-14. **V-7 kapısı sağlandı:** MOD-0142-FU01 DL-1 (PR #467) `origin/main` `5d4b97957`'dedir — bu işin MOD-0142'ye ait DL-3 ve DL-4'ü yalnız paket onayını bekler (Bölüm 3'teki iki kapı cümlesi buna göre işaretlendi). Ortak denetim defteri / `Debt` listesi beş pakette tek metindir (sabit 27; paketlerin §5'i); bu işin dilimleri o iki dosyaya dokunmaz. J-1…J-4 bu işin dilimlerinde değildir (MOD-0141 DL-9 / DL-10, MOD-0142 DL-6, MOD-0143 DL-7, MOD-0144 DL-6).
> **Karar notu — Revizyon 9 (2026-12-01).** Paketler yeniden yazıldı (hepsi onaysız): MOD-0141 Revizyon 7, MOD-0142 Revizyon 9, MOD-0143 Revizyon 8, MOD-0145 Revizyon 9; MOD-0144 Revizyon 8 değişmedi (inceleme `docs/records/reviews/MOD-0144/2026-12-01-65a47d93.md` UYGUN, bulgusuz). Girdi: incelemeler `docs/records/reviews/MOD-014x/2026-12-01-{f83faebf,c19dfc98,63d5a9c3,d6e98148}.md`; sahip kararları `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-01-09.md` L-1, L-2. Çakışmada **paket kazanır**; bu belgede çelişen satır yoktur. Bu işin dilimlerine düşen ek (CT önerisi): (DL-4 = MOD-0143 DL-5) istisna kuyruğunda neden süzgecinin çoklu seçimi yeni, isteğe bağlı, tekrarlı `reasonCodes` parametresiyle gider — mevcut tekil `reasonCode` değişmez, ikisi aynı çağrıda 400, bilinmeyen değer 400; dışa aktarma aynı anahtarı taşır; sözleşme yalnız eklemeli (MOD-0143 AC-C3, AC-C7, SC-16…SC-18). L-1, L-2 ve MOD-0145'in ilk puan `If-Match: 0` Web ölçütü bu işin dilimlerinde değildir (MOD-0141 DL-9 / DL-10, MOD-0143 DL-7, MOD-0145 DL-7). Ortak denetim defteri paragrafı değişmedi (sabit 27; bu işin dilimleri o iki dosyaya dokunmaz).
> **Karar notu — Revizyon 10 (2026-12-02).** Sahip kararı U-8 (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-02-03.md`; sıra U-0: D-25 ilk) bu işe **yeni bir dilim, DL-5** ekler: düzeltme planı D-25 (`docs/records/audits/2026-12/surec-fark-duzeltme-plani-2026-12-01.md`) — canlıda menüde iki "Satın Alma" başlığı. DL-5 **MVP-1 hattında** yapılır (main'de değil: main'de yalnız Suppliers manifesti var, altı sayfa menüden kaybolur); `_LayoutTenantShell.cshtml`'deki statik Procurement bloğu kaldırılır, tek kaynak dinamik menüdür; önce manifestlerin `RequiredPermission` / rota değerlerinin statik bloktaki `Perms.Has` anahtarları ve adreslerle eşitliği kanıtlanır. Ölçüm (Bölüm 11.2, hat dalı `dcb3685a1`): **yedi bağlantının yedisinde anahtar ve adres eşit** — manifest eşitlemesi gerekmez; anahtar dışı sunum farkları (grup yapısı, sıra, etkin durum, kiracı ataması) CT kararıdır (Bölüm 11.11). **Kod izni değildir:** kabuk hiçbir Procurement paketinin Repo Scope'unda değil — paket revizyonu / sahip onayı gerekir (Bölüm 11.4). Bu işin DL-5'i **paketlerin DL-5'i değildir** (bu işin DL-4'ü = paketlerin DL-5'i, Revizyon 4). Bu belgede çelişen satır çizilmedi; iki satıra yalnız ek not kondu (Bölüm 2 kapsam dışı listesi, Bölüm 8 dal kuralı); Bölüm 3'e DL-5 satırı, sona Bölüm 11 eklendi.

## 1. Künye

| Alan | Değer |
|---|---|
| Kimlik | WP-PROC-COMMON-01 (çalışma adı; MOD kimliği değildir). Gap planındaki E-1…E-4'ün tek iş paketi |
| Modüller | MOD-0141 Requisition & Purchase Orders, MOD-0142 Receiving (GRN), MOD-0143 Invoice Capture & 3-Way Match, MOD-0144 Contracting & Clause Library, MOD-0145 Sourcing (RFQ/RFP) — beş modül, **altı ekran** (Requisitions, PurchaseOrders, Grn, InvoiceMatch, Contracts, Sourcing). `Diten.ProcurementService` (5065) + `frontend/Diten.Web`; kiracı modülü, 7 dil |
| Kimlik ön kontrolü | `verify_module_id.py . --check-id` MOD-0141, MOD-0142, MOD-0143, MOD-0144, MOD-0145 (paketlerdeki `name` ile) → beşi `OK … proven against Blueprint/registry`, çıkış 0 (2026-11-30) |
| Paketler | `execution/domains/procurement/module-packs/MOD-0141…0145*.md` — beşi `ready-for-dev`; `pack_approval.py check … --ref origin/main` beşinde: "paket kural başlangıcından (31945cb004f5) beri değişmedi … eski onay geçerli", çıkış 0 (2026-11-30). **Metni değişen paket bu korumayı kaybeder ve yeni onay satırı ister** |
| Sahip kararları | `docs/records/decisions/2026-11/ct-owner-decisions-2026-11-30-03.md` §3: MVP-2 sırası madde (3) "ortak düzeltmeler (yetki kapıları UAS-001, hata çevirileri, liste standardı, gerçek testler)"; P-5 dal kuralı. Ölçüm: `docs/records/audits/2026-11/mvp2-acceptance-gap-plan-2026-11-30.md` O-1, O-4, O-5, O-6; E-1…E-4 |
| Sahip / CT | merkezi ekip geliştirici oturumu (MVP-2 sahibi Beste) / MVP-2 CT |
| Ölçüm tabanı | `origin/main` `2cea20b67` (2026-11-30 `git fetch`). Web denetleyicileri, görünümler, betikler, RESX ve servis kodu `origin/main`'den okundu; doğrulayıcı bu worktree'nin dosyalarında koşuldu (gap planıyla aynı üç sapma). Build ve test **koşulmadı** |
| Durum | **draft** |

## 2. Kapsam yargısı (beş paket ölçülerek)

Paketlerin Repo Scope'u (§5) beşinde aynı kalıptadır: servis `Application/Features/{X}/**`, `Domain/**`, `Persistence/**`,
`Api/Controllers/{X}Controller.cs`; Web `Views/Procurement/{X}/**`, `wwwroot/assets/js/Procurement/{X}/**`,
`Resources/Views/Procurement/{X}/**` (MOD-0141 `:84-92`, MOD-0142 `:70-75`, MOD-0143 `:65-70`, MOD-0144 `:68-74`, MOD-0145 `:61-66`).
**Saymadıkları:** Web denetleyicileri (`frontend/Diten.Web/Controllers/*.cs`), Web modelleri (`frontend/Diten.Web/Models/Procurement/**`),
Web testleri (`frontend/Diten.Web.Tests/**`), servis testleri (`services/Diten.ProcurementService/tests/**`), manifestler
(`Api/ModuleRegistration/**`). Aynı boşluk `WP-PROC-PM-01` Bölüm 2'de de ölçüldü.

| Parça | Paketlerde yazan gerek | Dosyalar §5'te mi | Yargı |
|---|---|---|---|
| **A — UAS-001** (Create / Edit / Details kapısı, liste düğmeleri, kayıt yoksa yönlendirme) | Beşinde: §13 "Unauthorized actor → 403 + action disabled/permission-denied (UAS-001: iskelet çizilmez, yönlendirme yok)" ve §16 "unauthorized 403 (UAS-001)" (MOD-0141 `:143,162`; 0142 `:127,147`; 0143 `:127,145`; 0144 `:129,146`; 0145 `:120,140`) | Görünümler ve betikler **evet**; Web denetleyicileri (yönlendirmenin kaldırılacağı yer) ve Web testleri **hayır** | Gerek **beş paketin kapsamında**. Denetleyici ve test dosyaları için **paket revizyonu gerekir** (Repo Scope satırı) |
| **B — hata kodu çevirisi** | Beşinde §11 "7 dil", §16 "RESX 7-dil parite"; ham kodun gösterilmemesi çekirdek kural 4 (`localization-standard`). Kod → metin eşlemesi paketlerde ayrıca yazılı değil | RESX, görünüm L10n blokları ve betikler **evet**; Web denetleyicileri (MOD-0143 deseninde eşleme oradadır) ve Web testleri **hayır** | Gerek kapsamda (7 dil). Denetleyici ve test dosyaları için **paket revizyonu gerekir** |
| **C — liste standardı** (doğrulayıcı) | Beşinde §16 "`verify_datatable_page.py … --reference compact` PASS". `data_mode` hiçbir pakette yok (zorunlu alan: `module-pack-standard.md` §3 `:71`; doğrulayıcı paketin künyesinden okur) | `_DataTable.cshtml`, `index.js` **evet**. `data_mode` **paket metnidir**. Sunucu modu için liste uçları (`Api/Controllers`, `Features/**`, `Persistence/**`) **evet**; dört sözleşmeye eklemeli sorgu parametreleri — sözleşme dosyası MOD-0143 / 0144 / 0145'te "OWNED, yazılabilir" (§6), MOD-0141 ve MOD-0142'de yazım satırı yok | **Paket revizyonu gerekir (beş paket):** `data_mode` + (MOD-0141, MOD-0142) sözleşme yazım satırı. Üçüncü sapma Procurement'ın değil (Bölüm 4.3) |
| **D — gerçek ana makine testleri** | Beşinde §13 "Unauthorized … 403", "Cross-tenant/LE erişim → 404" ve §17 "Integration: tenant isolation (cross-LE 404), soft-delete …" | Servis test projesi **hayır** (yalnız MOD-0140 §5 `tests/**` sayar) | Gerek kapsamda. Test yolları için **paket revizyonu gerekir** (Repo Scope satırı) |

**Sonuç:** dört parçanın gereği beş paketin kapsamındadır; hiçbir parça, testleriyle birlikte, paketlerin bugünkü Repo Scope'una
sığmaz ve Parça C paket metnine `data_mode` ister. Bu yüzden iş **DL-0 (kodsuz): beş pakete dar revizyon** ile başlar (Bölüm 5).
Revizyon güncel standardın zorunlu bölümleriyle ölçülür: `data_mode` / `screens`, `## Teslim dilimleri` tablosu (CT-APR-02;
2026-11-01 sütunları — plan satırı CT'ye verilmediyse `plan satırı yok`), §21 "Audited Events" (AUD-001; mevcut komutlar defterde
"Bilinen borç"tadır — bu hâlin §21'de nasıl yazılacağı incelemede ölçülür, burada varsayılmadı).

**Kapsam dışı (bu WP yazmaz):** MOD-0140 Suppliers ekranı (aynı bulgular ölçüldü: Create / Edit / Details kapısı yok, doğrulayıcıda
aynı üç sapma — MOD-0140 DL-5'in işi); ürün seçiciler (`WP-PROC-PM-01`); talep onayı ve güncelleme (`WP-0141-APPROVAL-UPDATE-01`);
durum geçişleri (`WP-0144-0145-STATES-01`); üç üretim taklidi (O-2), sahte onay kimlikleri (O-3), denetim izi (O-7), sözleşme
testleri (O-9); `ocelot.json`; `.antigravity/**`; `Views/Shared/**` (Karar notu — Revizyon 10: tek istisna DL-5 — `_LayoutTenantShell.cshtml`'den statik Procurement bloğunun silinmesi, Bölüm 11; paket revizyonu ister) ve ortak betikler (`personalization-client.js`, `diten-datatable.js`).

## 3. Başlama kapısı

| Dilim | İş | Kapı |
|---|---|---|
| DL-0 (kodsuz) | Beş pakete dar revizyon taslağı (Bölüm 5) | **Şimdi başlayabilir** (CT). Karar gereği: Soru 1 ve Soru 2 (Bölüm 9) |
| DL-1 | Parça B — hata kodu çevirisi | (1) DL-0 revizyonlarının CT-APR-02 incelemesi + CT-APR-01 onay satırı **main'de** (`check` beş pakette yeni sha için "onaylı"); (2) MOD-0140 **Revizyon 9.5 onay satırı main'de** — `SUPPLIER_NOT_TRANSACTABLE` adı onunla kesinleşir |
| DL-2 | Parça A — UAS-001 | (1) |
| DL-3 | Parça D — gerçek ana makine testleri | (1). İzin anahtarları `[HasPermission]`'dan okunur; manifestlere bağlı değildir |
| DL-4 | Parça C — liste standardı | (1) + Soru 2'nin cevabı (sunucu modu bu işte mi) |
| DL-5 (Revizyon 10) | D-25 — kabuktan statik Procurement bloğunun kaldırılması (MVP-1 hattında) | Bölüm 11.5: paket revizyonu / sahip onayı (11.4), dilim başında eşitlik yeniden ölçümü, canlı ön ölçüm (dinamik menüde yedi sayfa). (1)'e bağlı değildir |

Ortak kapılar: MVP-2 sırası (bu iş 3. sıradadır: önce MOD-0142-FU01 DL-1 (Karar notu — Revizyon 8: `origin/main` `5d4b97957`'de — sağlandı) ve `WP-0140-DL6`; sıra CT'dedir, DL-1'in (1) ve (2)
kapıları geçiyorsa DL-6 kodunun birleşmesi beklenmez — metin kod adına bağlıdır, koda değil). Aynı dosyaya aynı anda iki dal açılmaz:
`WP-PROC-PM-01` aynı formlara ve Web denetleyicilerine, `WP-0141-APPROVAL-UPDATE-01` Requisitions / PurchaseOrders Edit sayfalarına,
`WP-0144-0145-STATES-01` Contracts / Sourcing Details sayfalarına dokunur. **İstisna (sahip kararı W-2; paket MOD-0142 Revizyon 4):** MOD-0142'nin Grn Web dosyalarında bu işin DL-1 ve DL-2'si MOD-0142-FU01 DL-3'ü beklemez; iki dal aynı anda açık olabilir, ikinci birleşen `origin/main`'i alır ve ötekinin satırını değiştirmez. **MOD-0142 için ek kapı (sahip kararı V-7; paket Revizyon 3; Karar notu — Revizyon 8: sağlandı, PR #467 `origin/main` `5d4b97957`'de):** MOD-0142-FU01 DL-1 (PR #467) main'e girmeden bu işin MOD-0142'ye ait DL-3 (Parça D) ve DL-4 (Parça C) dilimleri başlamaz; ortak dosyalarda FU01 önce, bu iş sonra yazar; dosya bazlı sınır MOD-0142 §5'teki tablodur.

**Kapı durumu: KAPALI** (DL-0 dışında).

## 4. Ölçülen durum (`origin/main` `2cea20b67`)

### 4.1 Parça A — yetkisiz yüzey

- Altı Web denetleyicisi: `frontend/Diten.Web/Controllers/{Requisitions,PurchaseOrders,Grn,InvoiceMatch,Contracts,Sourcing}Controller.cs`.
  Beşinde `AccessDenied` / `Forbid` / izin denetimi **0 satır**; `InvoiceMatchController` yalnız servisin 403 yanıtını metne çevirir (`:381-382`).
- Altı `Index.cshtml` okuma izni yoksa `_AccessDenied` çizer (ör. `Views/Procurement/PurchaseOrders/Index.cshtml:14-16`). `Create.cshtml`,
  `Edit.cshtml`, `Details.cshtml` kapı içermez (Details yalnız eylem düğmesi için `Perms.Has` kullanır, ör. PurchaseOrders `Details.cshtml:32`).
- `Edit` / `Details` kayıt okunamazsa `TempData` + `RedirectToAction(nameof(Index))` (`PurchaseOrdersController.cs:99-109,126-133`; öteki beşi aynı kalıp — iş başında satırları ölçülür).
- Liste düğmeleri (Yeni, Sil, Toplu sil) izne göre gizlenmiyor.
- Emsal (kopyalanacak desen): `Views/Manufacturing/Boms/{Create,Edit,Details}.cshtml` (`@inject IPermissionSnapshot Perms` →
  `!Perms.Has(…)` → `<partial name="_AccessDenied" …/>` + `return;`), kural `.antigravity/rules/unauthorized-surface-standard.md` §4;
  test emsali `frontend/Diten.Web.Tests/Controllers/LskuAccessDeniedTests.cs` (gerçek denetleyici + gerçek görünüm).

Sayfa → izin (kaynak: hat dalındaki manifestlerin `RequiredPermission` değerleri; main'de manifest yok — O-8):

| Ekran | Liste | Create | Edit | Details |
|---|---|---|---|---|
| Requisitions | `procurement.requisitions.read` | `.create` | `.read` (güncelleme `WP-0141-…` ile gelince `.update`) | `.read` |
| PurchaseOrders | `procurement.purchase-orders.read` | `.create` | `.read` (aynı not) | `.read` |
| Grn | `procurement.grn.read` | `.create` | `.read` | `.read` |
| InvoiceMatch | `procurement.invoice-match.read` | `.create` | `.read` | `.read` |
| Contracts | `procurement.contracts.read` | `.create` | `.update` | `.read` |
| Sourcing | `procurement.sourcing.read` | `.create` | `.read` | `.read` |

### 4.2 Parça B — hata kodu

- Servisin döndürdüğü kodlar (`Response.Fail`, `Features/**`): Requisition ve PurchaseOrder `INVALID_STATE`, `NOT_FOUND`,
  `UNKNOWN_REFERENCE`, `VALIDATION_FAILED`; Grn `CONFLICT`, `INVALID_STATE`, `NOT_FOUND`, `UNKNOWN_GRN`, `UNKNOWN_ITEM`, `UNKNOWN_PO`,
  `VALIDATION_FAILED`; InvoiceMatch `CURRENCY_MISMATCH`, `DUPLICATE_INVOICE`, `INVALID_STATE`, `LINE_AMOUNT_MISMATCH`, `NOT_FOUND`,
  `UNKNOWN_REFERENCE`, `VALIDATION_FAILED`; Contract `INVALID_STATE`, `NOT_FOUND`, `UNKNOWN_REFERENCE`, `VALIDATION_FAILED`; Clause
  `DUPLICATE_CLAUSE`, `VALIDATION_FAILED`; Sourcing `INVALID_STATE`, `NOT_FOUND`, `UNKNOWN_REFERENCE`, `VALIDATION_FAILED`.
  Gelecek: `SUPPLIER_NOT_TRANSACTABLE` (MOD-0140 Revizyon 9.5, DL-6 — PO, fatura, RFx, teklif, sözleşme oluşturmada).
- Yalnız `InvoiceMatchController` kodu çevirir: `ErrorCodeKeys` sözlüğü (`:45-54`), `LocalizeErrorCode` (`:374-375`), eşlenmeyen kod ve
  JSON olmayan gövde `SharedResource` `GatewayError`'a düşer; test `frontend/Diten.Web.Tests/Procurement/InvoiceMatchErrorL10nTests.cs`.
  Öteki beş denetleyici servis `errors` dizisini ve istisna iletisini aynen `ModelState`'e yazar (`PurchaseOrdersController.cs:286-317`).
- **Betikler de ham gösterir (gap planında okunmamıştı):** `wwwroot/assets/js/Procurement/PurchaseOrders/details.js:21-30` `readErrors`
  `errs.join(' ')` döner; aynı ham birleştirme beş `details.js`'te var (Requisitions, PurchaseOrders, Grn, Contracts, Sourcing — birer
  satır). Yalnız `InvoiceMatch/details.js:27-54` kodu `L` anahtarına çevirir (`ERROR_CODE_KEYS`, `ERROR_CODE_PATTERN`). `index.js`
  dosyalarındaki silme ve toplu silme hata yolları iş başında ölçülür.
- RESX: altı ekranın yedişer dosyası var (`Resources/Views/Procurement/{X}/{X}Index.{dil}.resx`).

### 4.3 Parça C — liste standardı

`python3 .antigravity/scripts/verify_datatable_page.py . --area Procurement --module {X} --reference compact --format gaps`
→ altı ekranda çıkış 1, aynı üç satır (2026-11-30):

1. **`data_mode` bildirilmemiş** (pakette ve `<table data-dt-data-mode>`'da) — `Views/Procurement/{X}/_DataTable.cshtml`.
2. **Eski iskelet bloğu** (`<partial name="_TableSkeleton" />` yok) — aynı dosya.
3. **`personalizationClient` kiracı başlığı** — dosya `frontend/Diten.Web/wwwroot/assets/js/personalization-client.js` (**ortak dosya**).

Ek ölçümler (gap planında yoktu):

- **Üçüncü sapma Procurement'ın değildir.** Aynı satır varsayılan profilde `DevEnablement/GoldenReferenceCompact` (referansın kendisi)
  ve `Manufacturing/Boms` için de çıkar: doğrulayıcının doğrudan-Gateway dalı ortak betikte eski başlık kalıbını arar
  (`verify_datatable_page.py:79-87`); ortak betik same-origin proxy modeline geçmiştir. `--api-profile proxy` ile bu satır kalkar,
  yerine "index.js same-origin proxy ucu kullanmalı (`/Procurement/{X}/api`)" gelir (PurchaseOrders ve Contracts'ta ölçüldü). Yani altı
  ekran bugünkü doğrudan-Gateway profilinde **çıkış 0'a ulaşamaz**; ulaşmanın yolu ya ekranları proxy profiline taşımak ya da ortak
  dosya / doğrulayıcı sahibinin kararıdır (ikisi de bu WP'nin dosyası değil).
- **`data_mode` bir etiket değildir.** Kural (`module-pack-standard.md:146`, `frontend-datatable-template.md:72-100`): kiracının
  sınırsız ekleyebildiği varlık `server`'dır. Talep, sipariş, mal kabul, fatura, sözleşme ve RFx sınırsızdır. Bugün altı liste
  istemci tablosudur (altı `index.js`'te `DitenDataTable.createCrudTable`, ör. `PurchaseOrders/index.js:450-456`) ve altı liste
  işleyicisi **50'lik imleçli sayfa** döner (`PageSize = 50`: `GetRequisitionListHandler.cs:13`, `GetPurchaseOrderListHandler.cs:13`,
  `GetGrnListHandler.cs:12`, `ListInvoicesHandler.cs:14` (**Revizyon 4 düzeltmesi, sahip kararı V-1:** InvoiceMatch ekranının listesi istisna kuyruğudur — işleyicisi `ListMatchExceptionsHandler.cs:13`, uç `GET /api/invoice-match/exceptions`; `ListInvoicesHandler` ekrana bağlı değildir ve bu işin kapsamı dışındadır), `ListContractsHandler.cs:13`, `GetRfxEventListHandler.cs:12`; PO sorgusu
  yalnız `supplierId`, `status`, `cursor` alır). Altı `index.js`'te ve ortak fabrikada (`diten-datatable.js`) `cursor` sözcüğü **hiç geçmiyor** (0 satır) —
  kod okumasına göre 51. kayıttan sonrası listede görünmez (**canlı turda doğrulanır**).
  `server` beyanı şunları ister: liste uçlarında
  `start` / `length` / `search` / `orderBy` / `orderDir` + `{ items, total, filteredTotal }`, sayfada `createList({ dataMode: 'server' })`,
  sunucu tarafı dışa aktarma (BL-452). `data_mode` yazılınca doğrulayıcının sunucu modu denetimleri de açılır; sapma listesi **büyür**.
- Bu yüzden Parça C gap planındaki "küçük" iş değildir: altı liste ucu + altı ekran.

### 4.4 Parça D — testler

- `ProcurementApiFactory` / `ProcurementMongoReplicaSet` kullanan dosyalar yalnız `Suppliers/**` ve (hat dalında)
  `ModuleRegistration/ProcurementModuleManifestsTests.cs`. Beş modülün test sınıfları sahte depo kurar:
  `RequisitionPo/{Requisition,PurchaseOrder}BackendTests.cs`, `Grn/GrnBackendTests.cs`, `InvoiceMatch/InvoiceMatchBackendTests.cs`,
  `Contracting/ContractingBackendTests.cs`, `Sourcing/SourcingBackendTests.cs` (+ `Fake*Repository.cs`).
- 403 testi ve **kiracılar arası** 404 testi beş modülde yok; şirketler arası 404 sahte depoda ölçülüyor.
- Altyapı hazır: `TestInfrastructure/ProcurementApiFactory.cs` (`ClientFor(tenant, company, user, permissions, superAdmin)` `:55`;
  `Suppliers:Model` kurucu parametresi `:21,33`), `ProcurementMongoReplicaSet.cs` (kendi tek üyeli replika kümesi; `DITEN_TEST_MONGOD`).

## 5. DL-0 — paket revizyonu taslağı (beş pakete aynı kalıp; **bu belgede öneridir, paketlere yazılmadı**)

| # | Yer | Eklenecek / değişecek |
|---|---|---|
| R-1 | Künye | `data_mode: server` (MOD-0141 iki ekran taşır: `screens:` listesiyle Requisitions ve PurchaseOrders ayrı ayrı). Karar gerekçesi "Implementation Notes"a: sınırsız varlık |
| R-2 | §5 Repo Scope | `frontend/Diten.Web/Controllers/{X}Controller.cs`; `frontend/Diten.Web/Models/Procurement/{X}/**`; `frontend/Diten.Web.Tests/Procurement/**`; `services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests/{modül klasörü}/**` ve ortak `TestInfrastructure/**` (yalnız ekleme); `Api/ModuleRegistration/{X}ManifestProvider.cs`; (MOD-0141) sahip olunan sözleşme dosyası "yazılabilir, yalnız eklemeli"; ~~MOD-0142'de GRN liste ucu için sözleşme satırı **eklenmez** — MOD-0142-FU01'in GRN-EVENT sözleşme PR'ına bırakıldı (CT kararı 2026-11-30).~~ **Revizyon 4 (sahip kararı W-3):** MOD-0142'de GRN dışa aktarma ve (CT önerisi) liste uçlarının sözleşme satırları bu işin DL-4'ünde `grn-event.openapi.yaml`'a yalnız eklemeli yazılır (paketin DL-5'i; numara birleşme sırasına göre — MOD-0142 §5). Liste parametreleri sözleşmesi olan paketlerde bu işin DL-4'ü ile ayrı eklemeli sürümdür (numarası o dilimde). **Paket Revizyon 3 (sahip kararı V-2):** sunucu modundaki her liste için dışa aktarma ucu (`GET …/export`; izin ilgili `read`) bu işin DL-4'üne girer — `Api/Diten.ProcurementService.Api.csproj` (yalnız `Diten.BuildingBlocks.ListExport` referansı; dört paketin ortak dosyası), `Api/Export/**`, `Api/Resources/**` (ekran başına yedi dosya) ve ekranın `index.js` `export` beyanı; sözleşmesi olan paketlerde işlem aynı DL-4 sürümüne yazılır ~~, MOD-0142'de takip satırıdır~~ (Revizyon 4, W-3: MOD-0142'de de aynı DL-4 sürümüne yazılır). **Revizyon 4 (V-1):** InvoiceMatch'te dışa aktarma ucu istisna kuyruğunundur (`GET /api/invoice-match/exceptions/export`) ve sözleşme işlemi `invoice-match.openapi.yaml`'ın DL-4 sürümüne yazılır; `Api/Diten.ProcurementService.Api.csproj` beş paketin ortak dosyasıdır |
| R-3 | §13 / §16 | UAS-001'in dört sayfada (liste, Create, Edit, Details) ölçülebilir maddesi; "servis hata kodu kullanıcıya ham gösterilmez, 7 dilde metin" maddesi; sunucu modu liste maddesi; gerçek ana makine testleri (403, kiracılar arası ve şirketler arası 404, gerçek Mongo) |
| R-4 | §17 | Sabotaj maddeleri (Bölüm 7) |
| R-5 | Zorunlu bölümler | `## Teslim dilimleri` tablosu (teslim edilmiş kapsam DL-1; bu WP'nin parçaları yeni dilimler); §21 "Audited Events"; revizyon notu + `Implementation Notes` kaydı |
| R-6 | Kararlar (CT, 2026-11-30; önceki hâli "bilinen sapma, karar değil") | MOD-0142: toplu silme yolunda **paket metni koda göre düzeltilir** — yol kodda ve standartta olduğu gibi `DELETE /api/grn/bulk`'tır (paketin ilk sürümü `POST /api/grn/bulk-delete` yazıyordu; O-9); kod değişmez, toplu silme ölçütü (403, soft delete, kiracı / şirket) MOD-0142 §16'da DL-4 maddesidir (bu işin DL-3'ü, Parça D). MOD-0145: `createRfxEvent` 404 yanıtı sözleşmeye **eklemeli yazılır** (`WP-0144-0145-STATES-01` DL-2, sözleşmenin o dilimdeki eklemeli sürümü — Karar notu Revizyon 7: numara dilim başında `origin/main` + bir küçük sürüm); kod değişmez |

Künyedeki `owner: procurement / control-tower` ve `branch: feature/procurement-mvp-2` satırları B-4 ve P-5 sonrası eskidir (gap planı
Bölüm 8 madde 8); CT kararı 2026-11-30: bu satırlar **değişmez**. Aynı paketlere `WP-PROC-PM-01` (seçiciler) ve `WP-0141-…` / `WP-0144-0145-…` de
revizyon ister: **paket başına tek revizyon ve tek onay** olacak biçimde birleştirilmesi önerilir (her ayrı revizyon ayrı inceleme ve
ayrı onay satırıdır). Sahip kararı R-6 (2026-11-30): ürün seçiciler geldiğinde bu paketlere **ikinci revizyon** kabul edilir; "paket başına tek revizyon" yalnız bu tur içindir. Risk: ilk onay + izin / kiracı yüzeyi → HIGH (CT-APR-01); onaylayan `high: evet` ve paketi yazmamış biri.

## 6. Kabul kriterleri

**Parça B — hata kodu (DL-1)**

- **AC-B1:** Altı ekranda (form gönderimi ve Details / liste eylemleri) servis hata kodu kullanıcıya **ham gösterilmez**; Bölüm 4.2'deki
  her kod, ilgili ekranın RESX'inde 7 dilde (en, tr, fr, es, zh, ar, ru) bir anahtara eşlenir. Paket Revizyon 3 (MOD-0142 F-1): MOD-0142-FU01'in getirdiği kodların eşlemesinin sahibi FU01'dir; bu iş Grn ekranında yalnız Bölüm 4.2'de ölçülen kodları eşler.
- **AC-B2:** `SUPPLIER_NOT_TRANSACTABLE` PurchaseOrders, InvoiceMatch, Sourcing (RFx ve teklif) ve Contracts ekranlarında 7 dilde, ne
  yapılacağını söyleyen metinle gösterilir ("tedarikçi bu şirkette işleme kapalı; tedarikçi kaydındaki durumu kontrol edin" anlamında).
- **AC-B3:** Eşlenmeyen kod, JSON olmayan gövde ve taşıma hatası genel hata metnine düşer; istisna iletisi ve kod ekrana çıkmaz.
  403 yanıtı `AccessDenied` metnidir.
- **AC-B4:** İngilizce dışındaki altı dilde değer İngilizcesinden farklıdır; anahtar yedi dosyada da vardır (koruma testi).

**Parça A — UAS-001 (DL-2)**

- **AC-A1:** Altı ekranın Create, Edit ve Details sayfaları, Bölüm 4.1 tablosundaki izni olmayan oturumlu kullanıcıya kabuk içinde
  **yalnız** `_AccessDenied` çizer: başlık, form iskeleti, kart, düğme, sayfa betiği ve L10n bloğu yok; yönlendirme yok; adres aynı kalır.
- **AC-A2:** Okunamayan kayıt (yok, başka şirketin, başka kiracının) için Edit / Details listeye **yönlendirmez**; aynı adreste "kayıt
  bulunamadı" yüzeyi çizer (404), izinsiz kullanıcıya AC-A1 uygulanır — "yetki yok" ile "kayıt yok" ayırt edilir, kaydın varlığı sızmaz. Paket Revizyon 3: bu yüzey yalnız servis 404 döndüğünde çizilir; öteki başarısız okumalar (5xx, taşıma hatası, JSON olmayan gövde) aynı adreste genel hata metnidir.
- **AC-A3:** Liste sayfasında izni olmayan eylemin düğmesi çizilmez: Yeni (`.create`), Sil (`.delete`), Toplu sil (`.bulk-delete`),
  satır eylemleri ve Details eylem düğmeleri (gönder, onayla, ters kayıt, eşleştir, istisna çöz, yayımla, teklif, ödül, etkinleştir,
  sonlandır) kendi izinleriyle. Karar notu — Revizyon 5 (X-4): InvoiceMatch istisna kuyruğunda Sil ve Toplu sil izinden bağımsız
  **çizilmez** (DL-4 / paketin DL-5'i; MOD-0143 AC-X1); öteki beş ekranda bu ölçüt aynen geçerlidir.
- **AC-A4:** Servis `[HasPermission]` denetimi değişmez ve tek yetki kaynağı olarak kalır; görünüm kapısı kaldırılsa da servis 403 döner.
- **AC-A5:** `_AccessDenied` ve "kayıt bulunamadı" metinleri 7 dilde RESX'ten gelir; ekranda `403`, `Forbidden`, `Permission denied` geçmez.

**Parça D — gerçek ana makine testleri (DL-3)**

- **AC-D1:** Beş modülün her HTTP ucu için: gereken izin olmadan istek **403**, izinle başarı — gerçek ana makine (`ProcurementApiFactory`),
  gerçek izin denetimi.
- **AC-D2:** Kiracı A'nın kaydı, kiracı B kullanıcısıyla okuma, liste, durum geçişi ve silmede **404** / listede yok; şirket A'nın kaydı
  aynı kiracının şirket B kullanıcısıyla aynı sonuç. **Gerçek Mongo** (`ProcurementMongoReplicaSet`), sahte depo değil.
- **AC-D3:** Soft delete gerçek Mongo'da: silinen kayıt listede ve tekil okumada yok, belge koleksiyonda `IsDeleted` / `DeletedAt` ile durur.
- **AC-D4:** Testler 27017–27021 ve ≥49152 portlarına, ortak geliştirme Mongo'suna bağlanmaz; `DITEN_TEST_MONGOD` yoksa kırmızıdır (atlanmaz).
- **AC-D5:** Mevcut sahte depolu testler silinmez ve değiştirilmeden yeşil kalır. (Paket Revizyon 3, V-7: MOD-0142'de "mevcut hâl" MOD-0142-FU01 DL-1 sonrası hâldir. Paketlerin kendi servis dilimlerinde değişen mevcut testler paketlerde adıyla yazılıdır.)

**Parça C — liste standardı (DL-4; kapsamı Soru 2'ye bağlı)**

- **AC-C1:** Altı ekranda `data_mode` paket künyesi, `<table data-dt-data-mode>` ve sayfa betiğinde aynıdır.
- **AC-C2:** Altı `_DataTable.cshtml` ortak `_TableSkeleton` parçasını kullanır.
- **AC-C3:** (sunucu modu) Liste 50'den fazla kayıtta bütün kayıtlara sayfalama, arama ve sıralamayla ulaşır; sayım kiracı + şirket
  süzgecinden gelir; dışa aktarma eşleşen bütün satırları verir (BL-452); parametresiz çağrı eski şeklini korur (sözleşmeye yalnız ekleme).
  Paket Revizyon 3 (sahip kararı V-2): dışa aktarma ayrı bir uçtur (`GET …/export`; izin ilgili `read`; sütun beyaz listesi dışı 400,
  50 000 üstü 413, başlıklar istek kültüründe) ve bu dilimin kapsamındadır; ölçütü paketlerin §16 AC-C5 / AC-C6 maddeleridir.
  Karar notu — Revizyon 4 (sahip kararı V-1): InvoiceMatch ekranında "liste" istisna kuyruğudur (`GET /api/invoice-match/exceptions`);
  bu ölçüt orada kuyruk ucuyla ölçülür (MOD-0143 Revizyon 3 §16 AC-C3, AC-C5); fatura kaydı ucu bu işin dışındadır.
- **AC-C4:** Doğrulayıcı altı ekranda koşulur; kalan her sapma numaralı listeyle rapora yazılır. Ortak dosya kaynaklı satır (Bölüm 4.3
  madde 3) Soru 3'ün cevabına göre ya kapanır ya da modülün test kaydına "bilinen sapma (ortak dosya)" olarak yazılır. **Sessiz düzeltme
  ve sessiz atlama yok** (BL-440).

**Ortak**

- **AC-O1:** Procurement tam suite, mimari testler, `frontend/Diten.Web.Tests` ve Web vitest: dilim başına göre yeni kırmızı yok.
- **AC-O2:** `git diff --stat` ile dokunulan dosyaların tamamı revize paketlerin Repo Scope'undadır.

## 7. Testler ve sabotajlar

| Parça | Test (yeni dosya önerisi) | Sabotaj (üretim kodunda tek değişiklik) → kırmızı olması gereken |
|---|---|---|
| B | `frontend/Diten.Web.Tests/Procurement/{Requisitions,PurchaseOrders,Grn,Contracts,Sourcing}ErrorL10nTests.cs` (`InvoiceMatchErrorL10nTests` deseni: kod → anahtar, eşlenmeyen kod, 403, JSON olmayan gövde, taşıma hatası, 7 dilde anahtar ve çeviri); `InvoiceMatchErrorL10nTests`'e `SUPPLIER_NOT_TRANSACTABLE` | SB-1 bir denetleyicide eşleme sözlüğünden bir kod silinir → o ekranın testi; SB-2 bir dilin RESX'inden bir hata anahtarı silinir → parite testi; SB-3 `details.js`'te çeviri atlanıp `errs.join` geri konur → betik testi (vitest) ya da kaynak ölçüm testi; SB-4 istisna iletisi `ModelState`'e yazılır → "taşıma hatası" testi |
| A | `frontend/Diten.Web.Tests/Procurement/ProcurementAccessDeniedTests.cs` (`LskuAccessDeniedTests` deseni: gerçek denetleyici + gerçek görünüm; altı ekran × Create / Edit / Details × izinsiz kullanıcı; okunamayan kayıt; yalnız `read` kullanıcıda düğmeler) | SA-1 bir `Create.cshtml`'den kapı silinir → o sayfanın testi; SA-2 bir denetleyicide `RedirectToAction(nameof(Index))` geri konur → "yönlendirme yok" testi; SA-3 `Index`'te Yeni düğmesinin izin koşulu silinir → düğme testi; SA-4 Edit kapısı `.read` yerine koşulsuz yapılır → izinsiz Edit testi; paket Revizyon 3: listeye "Düzenle" eylemi eklenir → koruma testi; denetleyicide başarısız her yanıt "kayıt yok" sayılır → "servis 500 → genel hata metni" testi (numaralar paketlerin §17'sinde) |
| D | `services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests/{RequisitionPo,Grn,InvoiceMatch,Contracting,Sourcing}/*HostTests.cs` (izin matrisi `[Theory]`; kiracı ve şirket izolasyonu; soft delete) | SD-1 bir depo süzgecinden `TenantId` çıkarılır → kiracılar arası testler; SD-2 `LegalEntityId` çıkarılır → şirketler arası testler; SD-3 bir denetleyici eyleminden `[HasPermission]` silinir → o ucun 403 testi; SD-4 silme, belgeyi gerçekten siler (soft delete yerine) → AC-D3 testi; SD-5 liste sorgusundan `!IsDeleted` çıkarılır → silinen kayıt listede testi |
| C | Sunucu modu için servis testleri (sayfalama, arama, sıralama beyaz listesi 400, sayım kiracı + şirket süzgeçli) + doğrulayıcı çıktısı | SC-1 sayım sorgusundan `TenantId` çıkarılır → sayım testi; SC-2 `orderBy` beyaz listesi kaldırılır → 400 testi; SC-3 `_DataTable`'dan `data-dt-data-mode` silinir → doğrulayıcı çıkışı; paket Revizyon 3 (V-2): dışa aktarma ucu için SC-4…SC-8 (izin, kiracı / şirket süzgeci, sütun beyaz listesi, başlık eşitliği, `export` beyanı) — paketlerin §17'si |

Her sabotaj için: bozuk hâlde kırmızı test adı + geri alınmış hâlde yeşil, kanıt dosyasında çıktıyla; sonunda `git status` temiz.
UAS-001 kuralı gereği Parça A ayrıca **canlı** denenir (gap planı T-3, T-4, T-5): testler bu kusuru tek başına göstermez.

## 8. Dal kuralı ve test komutları

- **Dal (P-5):** her dilim (DL-0…DL-4) `origin/main`'den ayrı kısa dal + ayrı PR (öneri: `docs/procurement/wp-proc-common-01-dl0-pack-revisions`,
  `feature/procurement/wp-proc-common-01-{dl1-error-l10n | dl2-uas | dl3-host-tests | dl4-list-standard}`). `main`'e commit yok; hat
  dalında çalışılmaz (Karar notu — Revizyon 10: DL-0…DL-4 için; DL-5 sahip kararı U-8 gereği MVP-1 hattındadır — Bölüm 11.6); stage yalnız açık dosya yoluyla. Push ve PR P-5 kararıyla izinlidir; merge Ali / Beste onayıyla. Push öncesi
  `origin/main` birleştirilir ve ölçüm yenilenir.
- **Çalışma yeri:** ana checkout'ta filo `dotnet watch` çalışıyorsa build ve sabotaj ayrı worktree'de; worktree `-c core.autocrlf=false`
  ile açılır (aksi halde `supplier*.yaml` CRLF gelir, sözleşme testleri sahte kırmızı verir).
- **Procurement tam suite (süzgeçsiz), çıktı dosyaya:**
  `dotnet test services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests/Diten.ProcurementService.Api.Tests.csproj -c Release --logger "trx;LogFileName=wp-proc-common-01.trx" > <kanıt klasörü>/procurement-suite.txt 2>&1`
  — `DITEN_TEST_MONGOD` bir `mongod` ikilisini gösterir; **27017 kullanılmaz**; aynı anda ikinci Procurement suite koşusu başlatılmaz.
- **Mimari testler:**
  `dotnet test tests/architecture/TenantArchitecture.ArchitectureTests/TenantArchitecture.ArchitectureTests.csproj -c Release > <kanıt klasörü>/architecture.txt 2>&1`
- **Web testleri:** `dotnet test frontend/Diten.Web.Tests/Diten.Web.Tests.csproj -c Release > <kanıt klasörü>/web-tests.txt 2>&1`
  ve `frontend/Diten.Web` altında `npx vitest run > <kanıt klasörü>/vitest.txt 2>&1`
  (Windows'ta bilinen sahte kırmızılar aynı gün `origin/main` ile karşılaştırılır).
- **Doğrulayıcı (altı ekran):**
  `PYTHONUTF8=1 python3 .antigravity/scripts/verify_datatable_page.py . --area Procurement --module {Requisitions|PurchaseOrders|Grn|InvoiceMatch|Contracts|Sourcing} --reference compact --format gaps`
- **Onay ölçümü (her dilim başında ve push öncesi), beş paket:**
  `PYTHONUTF8=1 python3 scripts/pack_approval.py check execution/domains/procurement/module-packs/{paket}.md --ref origin/main` (~2 dakika / paket).
- Dilim başında aynı komutlar koşulur ve sayılar yazılır; dilim başında kırmızı varsa aynı gün `origin/main`'de ölçülür.

## 9. Beste'ye sorular (öneriyle)

1. **Beş paketin dar revizyonunu kim onaylasın?** Öneri: Ali (`GMG-ERP`) — MOD-0140 ile aynı; yazar CT. (Gap planı Bölüm 8 madde 6.)
2. **Liste ekranları kod okumasına göre yalnız ilk 50 kaydı gösteriyor (canlı turda doğrulanacak); standart "sunucu modu" ister (altı liste ucu + altı ekran,
   büyük iş). Bu işin içinde mi yapılsın?** Öneri: evet ama **son dilim** olarak (DL-4) — yetki, hata metni ve testler onu beklemesin.
3. **Doğrulayıcının üçüncü satırı ortak dosyadan geliyor ve referans ekranın kendisinde de kırmızı. Ne yapalım?** Öneri: şimdilik
   "bilinen sapma (ortak dosya)" olarak kayda yazılsın; altı ekranı proxy profiline taşımak ayrı karar olsun.
4. **Kaydetmeyen Edit sayfaları (Grn, InvoiceMatch, Sourcing; Requisitions ve PurchaseOrders güncelleme gelene kadar) kalsın mı?**
   Öneri: sayfa kalsın, listedeki "Düzenle" eylemi gizlensin (kullanıcı kaydetmeyen forma gitmesin). (Gap planı madde 5.) **Paket Revizyon 3 (ölçüm):** Requisitions, PurchaseOrders, Grn, Contracts ve Sourcing listelerinde "Düzenle" satır eylemi bugün **yoktur** (yalnız hızlı bakış ve silme; Contracts'ta düğme Details sayfasındadır; InvoiceMatch bu turda ölçülmedi) — paketlerde ölçüt "yoktur, koruma testi" olarak yazıldı; gizlenecek bir eylem yoktur.

## 10. Teslim raporu (her dilim)

Dilim başı / sonu commit'leri; AC'ler için test adı + sonuç; sabotaj çıktıları; suite sayıları (önce / sonra, atlanan = 0); doğrulayıcı
çıktıları (altı ekran, numaralı sapma listesi); `git diff --stat`; canlı tur kanıtı (Parça A ve B: T-2, T-3, T-4, T-5, T-7); onay
ölçümü çıktıları. Kanıt yeri önerisi: `docs/records/acceptance-reports/<yıl-ay>/mvp2-acceptance-01/` (gap planı Bölüm 5).

## 11. DL-5 — D-25: menüde tek "Satın Alma" başlığı (Karar notu — Revizyon 10, 2026-12-02)

> **TASLAK — DL-5 başlama kapısı KAPALI** (11.5). Kod, commit ya da dağıtım izni değildir.

### 11.1 Kaynak ve ölçüm tabanı

- **Karar:** U-8 (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-02-03.md:16`), sıra U-0 (`:8`). **Bulgu:** D-25 (`docs/records/audits/2026-12/surec-fark-duzeltme-plani-2026-12-01.md`).
- **Ölçüm tabanı:** MVP-1 hattı `feature/sce/mod-0173-inventory-ledger-valuation` `dcb3685a1` (2026-12-02), `git show <dal>:<yol>` ile salt okunur. Ana checkout'ta dosya değiştirilmedi; build ve test **koşulmadı**. `origin/main` `7eb4c8354` hat dalının atası değildir.
- **Neden iki başlık:** kabuktaki statik blok başlığı `@SharedLocalizer["Nav.Domain.PROCUREMENT"]` ile yazar (`frontend/Diten.Web/Views/Shared/_LayoutTenantShell.cshtml:331-333`); hemen ardından `@await Component.InvokeAsync("DynamicModuleMenu")` (`:415`) aynı alanı katalogdan çizer: altı manifestin `Domain: "Procurement"` değeri `NavNameLocalizer.Normalize` ile (`frontend/Diten.Web/Services/Navigation/NavNameLocalizer.cs:21,52,66-79`) yine `Nav.Domain.PROCUREMENT` anahtarına düşer ve başlık `Views/Shared/Components/DynamicModuleMenu/Default.cshtml:59-61`'de ikinci kez çizilir (tr "Satın Alma", `SharedResource.tr.resx:1049`).
- **main:** aynı statik blok main'de de aynı satırlardadır (`:316-409`); main'de Procurement'ta yalnız `SupplierOnboardingManifestProvider.cs` vardır → main'de kaldırmak altı sayfayı menüden düşürür (U-8). Düzeltme main'e hattın birleşmesiyle gelir.

### 11.2 Eşitlik tablosu (statik blok ↔ manifest; hat dalı `dcb3685a1`)

Kabuk: `frontend/Diten.Web/Views/Shared/_LayoutTenantShell.cshtml`. Manifestler: `services/Diten.ProcurementService/src/Diten.ProcurementService.Api/ModuleRegistration/` (aşağıda `MR/`).
Dinamik menüde tek sayfalı modül **modül adını** (`Nav.Module.{ModuleCode normalize}`), çok sayfalı modül grup + **sayfa adlarını** (`Nav.Page.{PageCode}`) yazar (`Default.cshtml:65-81, 93-138`; `DynamicModuleMenuViewComponent.cs:323`).

| # | Statik: `Perms.Has` (satır) | Statik: `href` (satır) | Statik etiket | Manifest: `RequiredPermission` (dosya:satır) | Manifest: `RoutePath` (satır) | `PageCode` / nav-görünür | Dinamik etiket | Anahtar | Adres |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `procurement.suppliers.read` (:334) | `/Suppliers` (:337) | `Nav.Module.SUPPLIERS` (:339) | `procurement.suppliers.read` (`MR/SupplierOnboardingManifestProvider.cs:30`) | `/Suppliers` (:29) | `SUPPLIERS` (:27) / `true` (:32) | `Nav.Module.PROCUREMENTSUPPLIERS` (modül `procurement-suppliers` :15) | eşit | eşit |
| 2 | `procurement.sourcing.read` (:345) | `/Sourcing` (:348) | `Nav.Module.SOURCING` (:350) | `procurement.sourcing.read` (`MR/SourcingManifestProvider.cs:32`) | `/Sourcing` (:31) | `SOURCING` (:29) / `true` (:34) | `Nav.Module.PROCUREMENTSOURCING` (:17) | eşit | eşit |
| 3 | `procurement.requisitions.read` (:356) | `/Requisitions` (:359) | `Nav.Module.REQUISITIONS` (:361) | `procurement.requisitions.read` (`MR/RequisitionPurchaseOrdersManifestProvider.cs:34`) | `/Requisitions` (:33) | `REQUISITIONS` (:31) / `true` (:36) | grup `Nav.Module.PROCUREMENTREQUISITIONPO` (:18) → `Nav.Page.REQUISITIONS` | eşit | eşit |
| 4 | `procurement.purchase-orders.read` (:367) | `/PurchaseOrders` (:370) | `Nav.Module.PURCHASEORDERS` (:372) | `procurement.purchase-orders.read` (aynı dosya :86) | `/PurchaseOrders` (:85) | `PURCHASEORDERS` (:83) / `true` (:88) | aynı grup → `Nav.Page.PURCHASEORDERS` | eşit | eşit |
| 5 | `procurement.grn.read` (:378) | `/Grn` (:381) | `Nav.Module.GRN` (:383) | `procurement.grn.read` (`MR/ReceivingGrnManifestProvider.cs:31`) | `/Grn` (:30) | `GRN` (:28) / `true` (:33) | `Nav.Module.PROCUREMENTGRN` (:16) | eşit | eşit |
| 6 | `procurement.invoice-match.read` (:389) | `/InvoiceMatch` (:392) | `Nav.Module.INVOICEMATCH` (:394) | `procurement.invoice-match.read` (`MR/InvoiceMatchManifestProvider.cs:32`) | `/InvoiceMatch` (:31) | `INVOICEMATCH` (:29) / `true` (:34) | `Nav.Module.PROCUREMENTINVOICEMATCH` (:17) | eşit | eşit |
| 7 | `procurement.contracts.read` (:400) | `/Contracts` (:403) | `Nav.Module.CONTRACTS` (:405) | `procurement.contracts.read` (`MR/ContractingManifestProvider.cs:34`) | `/Contracts` (:33) | `CONTRACTS` (:31) / `true` (:36) | `Nav.Module.PROCUREMENTCONTRACTS` (:19) | eşit | eşit |
| B | Başlık kapısı: yedi `read`'in VEYA'sı (:323-329) | — | `Nav.Domain.PROCUREMENT` (:332) | Başlık, en az bir modülde izinli düğüm varsa (`Default.cshtml:53-57`; izin `:10-14`) | — | — | `Nav.Domain.PROCUREMENT` (`Domain: "Procurement"`: Suppliers :18, Sourcing :20, ReqPO :21, Grn :19, InvoiceMatch :20, Contracting :22) | eşdeğer | — |

- **Alt sayfalar menüye girmez:** Create / Edit / Details sayfalarının yirmisi de `IsNavigationVisible: false` (ör. `MR/ReceivingGrnManifestProvider.cs:47,60,70`); Platform menü ucu yalnız `IsNavigationVisible && Active` sayfaları döner (`services/Diten.Platform/src/Diten.Platform.Application/Features/Navigation/Handlers/GetTenantNavigationMenuQueryHandler.cs:98`, ana checkout).
- **Etiketlerin metni (tr / en):** dinamik anahtarların metni statik etiketlerle aynıdır (Tedarikçiler, Tedarik, Talepler, Satın Alma Siparişleri, Mal Kabul, Fatura Eşleştirme, Sözleşmeler — `SharedResource.tr.resx:1049-1073`, `en.resx` aynı satırlar); yedi dil `NavManifestL10nGuardTests` ile korunur (`frontend/Diten.Web.Tests/Navigation/NavManifestL10nGuardTests.cs:42,55,68`).
- **Sonuç: yedi bağlantının yedisinde `Perms.Has` anahtarı = `RequiredPermission` ve `href` = `RoutePath`. Manifest anahtar eşitlemesi gerekmez.** Manifest anahtarlarının servisin `[HasPermission]`'ına eşitliğini ayrıca `services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests/ModuleRegistration/ProcurementModuleManifestsTests.cs:65-67` (anahtar), `:92-94` (rota), `:163-164` (yalnız liste sayfaları nav) korur.

**Anahtar dışı farklar (ölçüm; karar CT'nin, öneriyle):**

| # | Fark | Kanıt | Öneri |
|---|---|---|---|
| F-1 | Talepler ve Satın Alma Siparişleri dinamik menüde **tek açılır grup** ("Talepler ve Satın Alma Siparişleri", ikon `bx-clipboard`, alt bağlantılar ikonsuz); statikte iki düz bağlantı (`bx-clipboard`, `bx-cart`) | `RequisitionPurchaseOrdersManifestProvider.cs:18,26` (bir modül, iki nav sayfası); `Default.cshtml:82-138` | Kabul (katalog standardı); ayırmak manifest değişikliğidir, bu dilimin işi değildir |
| F-2 | **Sıra** katalogdan gelir (modül `SortOrder` 140 Suppliers, 141 ReqPO, 142 Grn, 143 InvoiceMatch, 144 Contracts, 145 Sourcing); statik sıra Suppliers, Sourcing, Requisitions, PurchaseOrders, Grn, InvoiceMatch, Contracts | manifestler (Suppliers :22, ReqPO :25, Grn :23, InvoiceMatch :24, Contracting :26, Sourcing :24); `DynamicModuleMenuViewComponent.cs:134-135` | Kabul; sıra kiracı menü ayarından değiştirilebilir. Canlı denemede gözlenen sıra yazılır |
| F-3 | **Etkin durum:** statik denetleyici adıyla, dinamik adres önekiyle (`/Grn/Create` de "Mal Kabul"u etkin yapar) | `_LayoutTenantShell.cshtml:336,347,…`; `Default.cshtml:20-24` | Kabul |
| F-4 | **Kiracı ataması:** dinamik menü yalnız kiracıya atanmış (`IsTenantAssignable: true`, ör. `SupplierOnboardingManifestProvider.cs:21`) modülleri çizer; statik blok yalnız izne bakıyordu | `DynamicModuleMenuViewComponent.cs` (menü ucu yanıtı) | Kabul (doğru davranış); hat filosundaki kiracıda altı modülün atanmış olduğu 11.5 (3)'te ölçülür |
| F-5 | **Menü ucu düşerse** Procurement bağlantıları da düşer; yerine BL-294 uyarısı çıkar (statik yedek kalmaz) | `Default.cshtml:34-45` | **Bilinen sınır** (öteki katalog alanlarıyla aynı); AC-N6 ile sabitlenir |
| F-6 | Statik blok `LEGACY-NAV` çitinin **dışındaydı** (çit "elle yazılan her bağlantı içeride" der) | `_LayoutTenantShell.cshtml:240-313`; `frontend/Diten.Web/tests/dynamic-module-menu-never-silent.test.js:117-141` | Bilgi: kaldırma bu boşluğu kapatır; vitest testi değişmez |
| F-7 | Statik etiket anahtarları (`Nav.Module.SUPPLIERS`, `.SOURCING`, `.REQUISITIONS`, `.PURCHASEORDERS`, `.GRN`, `.INVOICEMATCH`, `.CONTRACTS`) kabukta kullanılmaz olur | `SharedResource.*.resx:1049-1073` | Yerinde kalır (BL-060 emsali, `_LayoutTenantShell.cshtml:258-260`); `SharedResource` ortak dosyadır (XMC-001). Başka kullanıcıları iş başında ölçülür |

### 11.3 Kapsam

- **Yalnız** `frontend/Diten.Web/Views/Shared/_LayoutTenantShell.cshtml` `:316-409` (yorum `:316-322` + `@if` bloğu `:323-409`) silinir; yerine WC-1b emsalinde (`:225-233`) kısa bir Razor yorumu kalır (görünür metin değil): bloğun neden kalktığı, tek kaynağın altı Procurement manifesti olduğu, U-8 / D-25. Satır numaraları dilim başında hattın güncel ucunda yeniden ölçülür.
- **Manifest anahtar eşitlemesi:** 11.2'ye göre gerekmez. Dilim başındaki yeniden ölçümde fark çıkarsa düzeltme **manifestte** yapılır (ilgili paketin `Api/ModuleRegistration/{X}ManifestProvider.cs` satırı, Bölüm 5 R-2), kabukta değil; o durumda Procurement tam suite koşulur (11.9).
- **Yeni test dosyası:** `frontend/Diten.Web.Tests/Navigation/ProcurementNavSingleSourceTests.cs` (öneri adı; 11.8).
- **Dokunulmaz:** `DynamicModuleMenuViewComponent.cs`, `DynamicModuleMenu/Default.cshtml`, `NavNameLocalizer.cs`, `SharedResource.*.resx`, `LEGACY-NAV` çiti ve içindeki iki bağlantı, Platform kodu, `ocelot.json`, `_Layout.cshtml`, main.

### 11.4 Paket kapsamı değerlendirmesi

- **Ölçüm:** beş paket `Views/Shared/**`'ı ortak dosya olarak sayar — "kullanılır, yazılmaz; değişiklik gerekirse dokunmadan önce sorulur (XMC-001)": `MOD-0141-requisition-purchase-orders.md:157`, `MOD-0142-receiving-grn.md:157`, `MOD-0143-invoice-capture-3-way-match.md:127`, `MOD-0144-contracting-clause-library.md:131`, `MOD-0145-sourcing-rfq-rfp.md:124`. `MOD-0140-supplier-onboarding.md` §5 (`:320-337`) kabuğu saymaz. `MOD-0142-FU01` kabuğu yalnız `Layout =` beyanı için anar. Procurement `domain-config.md`'de kabuk satırı yok. Bu WP'nin Bölüm 2'si (`Views/Shared/**` kapsam dışı) ve Bölüm 5 R-2 önerisi de kabuğu ve `frontend/Diten.Web.Tests/Navigation/**`'ı saymaz (R-2 yalnız `frontend/Diten.Web.Tests/Procurement/**`).
- **Emsal:** `execution/domains/platform-shared-services/module-packs/MOD-0024-WC1B-frontend-wiring-module-manifest.md:168` — kabuktan statik `<li>` kaldırma Repo Scope'ta dosya adı ve satır aralığıyla yazılmış, paket `ready-for-dev`.
- **Yargı: `_LayoutTenantShell.cshtml` hiçbir onaylı paketin Repo Scope'unda değildir → paket revizyonu / sahip onayı gerekir.** Blok altı modülün yüzeyidir (MOD-0140…0145; blame: `74e04c454`, `b1345159d`, `d348d727f`, `12c29078c`, `6abaae4cf`, `109024a6c`, 2026-09-16/17). Revizyon şu satırları ister: (a) Repo Scope: `frontend/Diten.Web/Views/Shared/_LayoutTenantShell.cshtml` — **yalnız DL-5: statik Procurement bloğunun silinmesi** (satır aralığıyla; başka satır yok); (b) `frontend/Diten.Web.Tests/Navigation/ProcurementNavSingleSourceTests.cs`; (c) §16 / §17'ye AC-N1…N9 ve SN-1…SN-4. Taşıyıcı seçimi açık karardır (11.11 A-1).

### 11.5 Başlama kapısı (DL-5)

1. 11.4'teki paket revizyonu CT-APR-02 incelemesinden geçmiş ve CT-APR-01 onay satırı yazılmış (`pack_approval.py check` → "onaylı"; ölçümün ref'i açık karar A-2).
2. Dilim başında 11.2 tablosu hattın güncel ucunda yeniden ölçülür; fark → önce manifest düzeltmesi (11.3).
3. **Canlı ön ölçüm (kaldırmadan önce):** hat filosunda yedi `read` izinli kullanıcının dinamik menüsünde yedi sayfa zaten görünür (Procurement servisi altı manifesti Platform'a kaydetmiş, kiracıya altı modül atanmış — F-4). Görünmüyorsa kaldırma **yapılmaz** (sayfalar menüden kaybolur); eksik kayıt / atama önce giderilir.
4. Sıra U-0: D-25 ilk — sağlandı. Bölüm 3'teki (1) kapısına bağlı değildir.

**DL-5 kapı durumu: KAPALI** (1).

### 11.6 Dal kuralı

- MVP-1 hattının güncel ucundan **detached worktree**, satır sonu dönüşümü kapalı:
  `git -c core.autocrlf=false worktree add --detach <worktree yolu> feature/sce/mod-0173-inventory-ledger-valuation`.
  Ana checkout'ta filo `dotnet watch` çalışır: orada dosya değişikliği, build, test ve sabotaj **yok**.
- Worktree'de yerel commit; stage yalnız açık dosya yoluyla (`git add -A` / `git add .` yok). Push ve PR bu dilimde yok (tek dal; push / PR modül sonunda).
- Hatta birleştirmeyi **CT** yapar: `--no-ff` merge; merge öncesi filo durdurulur, merge sonrası filo sırayla yeniden başlatılır, sonra 11.10 canlı denemesi.
- main'e commit yok; DL-5 main'de yapılmaz (U-8). Bölüm 8'deki "her dilim `origin/main`'den kısa dal + PR" kuralı DL-5'e uygulanmaz.

### 11.7 Kabul kriterleri (DL-5)

- **AC-N1:** Kabuk kaynağında statik Procurement bloğu yoktur: `_LayoutTenantShell.cshtml`'de `Nav.Domain.PROCUREMENT` **0** satır, `Perms.Has("procurement.` **0** satır, yedi adresin (`/Suppliers`, `/Sourcing`, `/Requisitions`, `/PurchaseOrders`, `/Grn`, `/InvoiceMatch`, `/Contracts`) hiçbiri `href` olarak geçmez.
- **AC-N2:** Yedi `read` izinli kullanıcının çizilmiş kabuğunda "Procurement" alan başlığı **tam bir kez**, yedi bağlantının her biri **tam bir kez**; hepsi dinamik menüden gelir.
- **AC-N3:** Tek izinli kullanıcı (ör. yalnız `procurement.grn.read`): başlık bir kez, yalnız `/Grn` bağlantısı.
- **AC-N4 (UAS-001):** Hiçbir Procurement izni olmayan kullanıcı: başlık yok, yedi bağlantıdan hiçbiri yok.
- **AC-N5 (eşitlik):** Yedi nav-görünür manifest sayfasının (`RoutePath`, `RequiredPermission`) çifti 11.2'de sabitlenen yedi çifte eşittir; Procurement'ta başka nav-görünür sayfa yoktur.
- **AC-N6 (bilinen sınır):** Menü ucu yanıt vermezse BL-294 uyarısı görünür ve Procurement bağlantısı yoktur (statik yedek yok) — testle sabitlenir, kusur sayılmaz (F-5).
- **AC-N7:** Kabuğun öteki bölümleri değişmez (`LEGACY-NAV` çiti ve içindeki iki bağlantı, WC-1b yorumları, `:415` çağrısı); vitest `dynamic-module-menu-never-silent.test.js` yeşil.
- **AC-N8:** Yeni görünür metin ve RESX değişikliği yok.
- **AC-N9:** `frontend/Diten.Web.Tests` ve Web vitest'te dilim başına göre yeni kırmızı yok; `git diff --stat` yalnız 11.3 dosyaları (ve fark çıkarsa manifest satırları).

### 11.8 Testler ve sabotajlar (DL-5)

Yeni dosya `frontend/Diten.Web.Tests/Navigation/ProcurementNavSingleSourceTests.cs`. Emsaller: kabuk çizimi `frontend/Diten.Web.Tests/Controllers/LayoutRenderer.cs` (görünüm + `_LayoutTenantShell`, izin talepleriyle); menü ucu taklidi `frontend/Diten.Web.Tests/Navigation/WorkCenterMenuWithoutPermissionsTests.cs` (`StubHandler` `:110`); manifest kaynaklarını depodan okuma `frontend/Diten.Web.Tests/Navigation/NavManifestL10nGuardTests.cs` (`ProviderFiles` `:286`, `RepoRoot` `:466`).

| Test | Ölçer | AC |
|---|---|---|
| T-1 | Kabuk + menü ucu taklidi (altı modül, yedi nav sayfası, `Domain: "Procurement"`) + yedi izin → "Procurement" başlığı 1, her adres 1 | N2 |
| T-2 | Aynı taklit + yalnız `procurement.grn.read` → başlık 1, yalnız `/Grn` | N3 |
| T-3 | Aynı taklit + Procurement izni yok → başlık 0, yedi adres 0 | N4 |
| T-4 | Menü ucu 500 → `data-nav-load-failed-notice` var, yedi adres 0 | N6 |
| T-5 | Kaynak eşitliği: altı `*ManifestProvider.cs`'ten nav-görünür sayfaların (`RoutePath`, `RequiredPermission`) kümesi = sabit yedi çift | N5 |
| T-6 | Kabuk kaynağında `Nav.Domain.PROCUREMENT` ve `Perms.Has("procurement.` geçmez | N1 |

| Sabotaj (üretim kodunda tek değişiklik) | Kırmızı olması gereken |
|---|---|
| SN-1 Statik blok geri konur (hattın `dcb3685a1` hâlindeki `:316-409`) | T-1 (başlık 2, adresler 2), T-2 (başlık 2), T-4 (adresler görünür), T-6. T-3 yeşil kalır (statik blok da izin kapılıdır) — beklenen |
| SN-2 Bir manifestte `RequiredPermission` değişir (ör. `ReceivingGrnManifestProvider.cs:31` `procurement.grn.read` → `procurement.grn.view`) | T-5 (Procurement suite'te `ProcurementModuleManifestsTests` de kırmızı olabilir — ölçülür, şart değil) |
| SN-3 Bir manifestte `RoutePath` değişir (`/Grn` → `/Grns`) | T-5 |
| SN-4 Dinamik görünümde izin kapısı koşulsuz yapılır (`Default.cshtml:10-11` → `true`) | T-3 (UAS-001 testinin boş geçmediğinin kanıtı) |

Her sabotaj için: bozuk hâlde kırmızı test adı + geri alınmış hâlde yeşil, kanıt dosyasında çıktıyla; sonunda worktree'de `git status` temiz. Sabotajlar yalnız detached worktree'de yapılır.

### 11.9 Test komutları (Bölüm 8 biçimi; Platform testi yok)

Hepsi DL-5 worktree'sinde, süzgeçsiz, çıktı dosyaya; dilim başında aynı komutlar hattın ucunda koşulur ve sayılar yazılır:

- **Web testleri:** `dotnet test frontend/Diten.Web.Tests/Diten.Web.Tests.csproj -c Release > <kanıt klasörü>/web-tests.txt 2>&1`
- **Web vitest:** `frontend/Diten.Web` altında `npx vitest run > <kanıt klasörü>/vitest.txt 2>&1` (Windows'ta worktree'ye `node_modules` bağlantısı gerekir; bilinen sahte kırmızılar aynı gün hattın ucuyla karşılaştırılır).
- **Procurement tam suite:** yalnız manifest değişirse (11.3) — Bölüm 8'deki komut (`DITEN_TEST_MONGOD`, 27017 yok, aynı anda ikinci koşu yok).
- **Platform testi yok:** Platform kodu değişmez. Mimari testler: servis kodu değişmediği için gerekmez; manifest değişirse Bölüm 8 komutu.

### 11.10 Canlı deneme (merge ve filo yeniden başlatma sonrası)

- **L-1 yetkili kullanıcı** (yedi `read`): kenar çubuğunda tek "Satın Alma" başlığı (tr) / "Procurement" (en); yedi sayfa açılır (Tedarikçiler; "Talepler ve Satın Alma Siparişleri" grubu altında Talepler ve Satın Alma Siparişleri; Mal Kabul; Fatura Eşleştirme; Sözleşmeler; Tedarik); her sayfada etkin durum doğru; gözlenen sıra yazılır (F-2).
- **L-2 yetkisiz kullanıcı** (Procurement izni yok): başlık ve bağlantı yok; adres çubuğundan `/Grn` → yönlendirme yok, `_AccessDenied` (Bölüm 4.1 liste kapısı).
- **L-3 kısmi izin** (yalnız `procurement.grn.read`): başlık bir kez, yalnız Mal Kabul.
- Kanıt: ekran görüntüsü + DOM sayımı (`.menu-header-text` içinde "Satın Alma" sayısı = 1), kullanıcı ve kiracı adı kanıt dosyasında.

### 11.11 Açık kararlar (DL-5)

| # | Karar | Öneri |
|---|---|---|
| A-1 | Paket taşıyıcısı: (a) tek paket — MOD-0141 (bloğun en büyük payı ve başlık kapısı onun commit'inde, `d348d727f`) dar Repo Scope satırıyla + öteki beş modülün bağlantısı için XMC-001 sahip onayı karar kaydında (emsal `MOD-0140-supplier-onboarding.md:330`, K-7); ya da (b) DL-0 R-2 satırına beş pakette aynı dar satır + MOD-0140'a ayrı revizyon satırı | (a) — tek inceleme, tek onay; (b) altı paketin onay korumasını düşürür |
| A-2 | Onay ölçümünün ref'i: `pack_approval.py check … --ref origin/main` mı, hat dalı mı (kod hatta yazılır) | Onay satırı main'de (Bölüm 3 (1) ile aynı); hat dalı main'i alınca ölçülür — CT karar verir |
| A-3 | Sunum farkları F-1 (grup), F-2 (sıra), F-3 (etkin durum), F-4 (kiracı ataması) kabul mü | Kabul |
| A-4 | Kullanılmayan yedi `Nav.Module.*` anahtarı (F-7) | Yerinde kalsın |
| A-5 | main'de de aynı statik blok + Suppliers manifesti var; main'de Suppliers katalogdan çiziliyorsa orada da çift başlık olabilir (**ölçülmedi**) | main'de iş yok (U-8); hat birleşince kapanır — CT bilgi notu |
