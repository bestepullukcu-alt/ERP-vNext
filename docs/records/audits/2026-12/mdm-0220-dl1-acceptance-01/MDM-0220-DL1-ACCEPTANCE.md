---
format: rep-001-v2
module: MOD-0220
work_package: MDM-0220-DL1
queue: mdm
evidence_level: E4
required_evidence_level: E4
required_evidence_source: docs/guides/operations/control-tower-sop.md@410e175c562e4c24cce46d9e91669c759e70691c:1659
decision: conditional
completion: yok
conditions: Gerekli kanıt seviyesi onaylı bir paket ya da WP satırına yazılır (paket §22 ve talimat v1.7 seviye söylemiyor, SOP §23.1 durum değiştiren arka uç için E4 der) · kule (CT, Ürün ana verisi) ve MDM sahibi · 2026-12-09; MdmService Application.Tests ve Api.Tests süitlerinin tamamı bc14d68aa ile aynı services ağacında koşar ve yeşil sonuç bir run_record kanıtına bağlanır (paket AC-T4 MDM WP kısmı ve §22.5 "existing MdmService tests unchanged") · kule (CT, Ürün ana verisi) · 2026-12-09
commit: bc14d68aa41c6973a3225b92535a413c334c267a
evidence: docs/records/audits/2026-11/mdm-0220-dl1/accept-run-1/run-record-v1.json@a9735d9dfc29d0ff4b47db7c8f0b0853af72c603
acceptance_list: docs/records/audits/2026-12/mdm-0220-dl1-acceptance-01/MDM-0220-DL1-ACCEPTANCE-LIST.md@079c8d0f4e58f5918baa19261032564af515d584
date: 2026-12-02
supersedes: -
verifier: Claude Opus 5.5 (claude-opus-5-5), bağımsız doğrulayıcı alt ajan; kule chore/ct/mdm-ct-02 oturumundan başlatıldı, kodu, testleri ve kabul betiğini yazmadı, test ve betik koşmadı
implementer: işçi oturumu local_748017b0 (Ana veri › Şirket onay durumu)
module_pack: execution/domains/master-data-management/module-packs/MOD-0220-legal-entity-foundation.md@1d1ba2c28fd6cb13b3a2d18f49d845bfe3857a25
---

# Kabul kaydı — MDM-0220-DL1

**Karar: koşullu (doğrulayıcının kanıt kararı). Tamamlanma: yok.** MOD-0220 §22 DL-1'de şirket arama ve doğrulama
yanıtı yedinci özellik olarak `approvalStatus` taşıyor. Yeni şirket her zaman APPROVED doğuyor. Başlangıçta, kiracı
başına bir kez, eski uygun satırlar APPROVED'a aktarılıyor; her aktarımın aynı işlemde kalıcı makbuzu ve merkezi denetim
kaydı var. On üç ölçütün on ikisi tek koşuda (`accept-run-1`) kanıtla geçti. AC-T4'ün "var olan MdmService testleri
değişmeden geçer" yarısı yalnız kısmen ölçüldü. Gerekli kanıt seviyesi de onaylı bir satırda yazılı değil (SOP §24.1:
«Yoksa ya da belirsizse kabul durur»). İki koşul kapanınca aynı iş için `supersedes` ile yeni bir `accepted` kaydı
yazılır. Liste: `MDM-0220-DL1-ACCEPTANCE-LIST.md`.

## Dayanak (doğrulayıcının kendi ölçümü)

- Dal `feature/mdm/mdm-0220-dl1-r2`, HEAD `a9735d9df`. Kod commit'i `bc14d68aa`; ebeveyni Expected HEAD `1d1ba2c28`.
  Kanıt commit'i `a9735d9df`, ebeveyni `bc14d68aa`. `bc14d68aa..a9735d9df` yalnız `accept-run-1/` altına dosya ekler
  (dışında 0 yol).
- Koşu kaydı: argv betiği `--base 1d1ba2c28…` ile koşuyor, `commit` `bc14d68aa…`, `tree` `4b68989ce…`
  (`bc14d68aa^{tree}` ile aynı), `exit` 0, 98 artefakt. 98 artefaktın baytı ve sha256'sı `git show a9735d9df:<yol>` ile
  ölçüldü: 98/98 eşit, eksik yok. `run_record.py verify` HEAD koşunun commit'i olmadığı için koşulmadı; bu ölçüm onun
  yerine geçer.
- `summary.json`: `betik_sha256` `c9b0caa5…eed4`, `base` `1d1ba2c28…`, `çıkış` 0, AC-T1…AC-T13 ve KAPSAM `geçti`.
  Betiğin sha256'sı ve blob'u (`c7fe7f7d9`) taban ve kod commit'inde aynı.
- Paket `0227b308…` taban commit'inde. Onay satırı `approvals.tsv:126` (taban commit'inde; `approve`, HIGH). Tutuş
  kaldırma kaydı hold-lift-02 tabanda var.
- Taban ve son testler aynı: app 80/80, api 23/23, mimari 22/22, Python 11/11; NotExecuted 0, atlanan 0. Theory
  satırlarının tam kümesi koştu (A1 ve H1 4, A2 5, B1 10, K1 ve K2 6).
- Sabotajlar 25/25 tuttu. Tanımlı 25 = ölçülen 25. Her sabotajda beklenen kırmızı görüldü, eksik satır yok, derleme hatası
  yok. Geri alma bayt bayt eşit, `git diff --exit-code` 0, `--out-dir` dışında `git status` boş. Her koşuda etkilenmeyen
  denetim testi (X1, X2, X3) geçti. Paket §22.4'teki 18 sabotaj (T6a–f, T7 iki, T8 iki, T9 üç, T11 iki, T12, T13 iki) ve
  talimatın S1a–S6'sı bire bir eşleşiyor. Çapa metinleri paket tarifiyle aynı değişikliği seçiyor (doğrulayıcı okudu).
- Kapsam: `git diff --no-renames --name-status 1d1ba2c28 bc14d68aa` 27 yol (20 A, 7 M, D yok). Hepsi talimat v1.7
  İzinli yollarında. Auth, Platform, Inventory, Web, Gateway, `ocelot.json` ve `.antigravity/**` dokunulmadı.
  `LegalEntity.cs` ve `MdmDocumentClassMaps.cs` değişmedi. Var olan test dosyalarında değişiklik yalnız
  `AuditTrailStandardTests.cs`'te; tek bir yorum dışı satır ekleniyor. `git diff --check` temiz.
- Kiracı ve soft delete (üretim kodu okundu): uygunluk süzgecinde `IsDeleted == false` var. Kimlik okuma ve yazım
  süzgeçleri `TenantId`, `Id` ve uygunluk koşulunu birlikte taşıyor. İşaret `_id`'si kiracı başına
  (`<anahtar>:<kiracı>`). Aday kiracı okuması (`Distinct`) bilerek kiracılar arası; bir başlangıç bakımı ve HTTP yüzeyi
  yok. Boş kiracı reddedilip başlangıç durduruluyor. Silme yok; işaret yalnız §22.5 adım 8'deki elle çare ile silinir.
  Yeni rota, kontrolör ya da izin yok; `LegalEntitiesControllerPermissionTests` değişmeden geçti. Başka kiracının Active
  ve Approved satırı 404 veriyor (H2).
- AC-T5 taraması `bc14d68aa`'da yeniden koşuldu: tek yapım yeri `LegalEntityModels.cs:243` `ToLookupDto`.
- Kanıt artefaktlarında JWT, yetki başlığı ve kimlik bilgili bağlantı metni yok (doğrulayıcı taradı).

## Bulgular

| # | Önem | Bulgu |
|---|---|---|
| B-1 | orta (kabulü durdurur) | Gerekli kanıt seviyesi onaylı bir paket ya da WP satırında yazılı değil. Paket `0227b308` (§22 dahil) ve talimat v1.7 E-seviyesi söylemiyor. SOP §24.1'e göre kabul durur. Bu kayıttaki `required_evidence_level: E4` ve SOP satırı (`:1659`) yalnız doğrulayıcının önerisidir: iş durum değiştiriyor (başlangıç aktarımı, oluşturma). `check` bu kaynağı onaylı paket ya da WP saymaz; satır birden çok seviye söylediği için de ENGEL verir. Koşul 1. |
| B-2 | orta (kabulü durdurur) | AC-T4 (MDM WP kısmı) ve §22.5 «var olan MdmService testleri değişmeden geçer» diyor. Kanıt yalnız talimatın süzgecindeki üç var olan sınıfı koşturdu: `LegalEntityReferenceValidationTests`, `LegalEntitiesControllerPermissionTests`, `ProductLegalEntityScopeWriteAdmissionContractTests`. Süitlerin geri kalanı kanıtta yok. Risk gerçek: oluşturma artık istek değerini yok sayıp APPROVED yazıyor (var olan `LegalEntityTestData.cs:46` istekte `"Draft"` gönderir). `MdmHttpHost` başlangıcında da aktarım koşuyor. İşçi raporu "tam koşu CI'da" diyor; dal push edilmedi, CI sonucu yok. Koşul 2. |
| B-3 | düşük | `known_failures check` mimari: BL-615'in iki satırı (`AuditTrailStandardTests.EveryServiceWithWriteCommands_HasALedger_AndCommandNamesAreUnambiguous`, `…EveryWriteCommand_IsAudited_OrADeclaredException_OrKnownDebt`) geçti. Sonuç `DÜZELDİ=2`, çıkış 0 (`known-failures-arch.txt:1`–`:4`). Taban ve son koşuda ikisi de `Passed`. Talimat çıkış 0'ı şart koşar, kabul ölçütü karşılanıyor. Kayıt güncellemesi kulenin borcu (Sınırlar). |
| B-4 | düşük (süreç) | İşçinin bildirdiği sapma 1: iki elle sabotaj denemesi (T13b, T6e) 1 dakikalık yük 12,18'deyken başladı (eşik 12). Kanıt değiller. Kanıt koşusunun her test adımı eşik altında başladı (en yüksek 11,94, `summary.json:153`–`:154`); betik eşik üstünde bekledi (`stdout.txt:8`–`:9`, `:23`–`:25`). Kanıta etkisi yok. |
| B-5 | düşük (süreç) | İşçinin bildirdiği sapma 2: `git add -N` sonrasında `git reset -q -- .` koşuldu. Yol sınırlı bu reset yalnız index'i geri alır; çalışma ağacına, HEAD'e ve dala dokunmaz, yıkıcı değildir. Talimatın "reset yok" kuralını yine de çiğner. Kanıta etkisi yok: kod commit'inin 27 yolu ve kanıt commit'inin içeriği bağımsız ölçüldü. Kule bunu süreç sapması olarak kaydeder. |
| B-6 | bilgi | `summary.json` ve betik `talimat` alanında v1.6 yazıyor (`summary.json:4`); işçi v1.7'yi izledi. v1.6 ile v1.7 arasındaki fark yalnız doldurulan yer tutuculardır: Expected HEAD ve betik sha256'sı. Ölçüt ya da sabotaj farkı yok (doğrulayıcı `diff` ile ölçtü). |
| B-7 | bilgi | T13b sabotajı makbuzu "işlemin dışında, beklenmeden" yazıyor; paket "commit'ten sonra" diyor. İkisinde de satır makbuzsuz APPROVED kalıyor ve Q3 kırmızı oluyor; amaç aynı. Birçok sabotajda beklenenin üstünde kırmızı var (`fazladan_kırmızı`, ör. S2/S3/S4'te M1, K2). Ölçüt "en az" olduğu için bunlar bulgu değil, değişikliğin doğal yayılımı. |
| B-8 | bilgi | Geliştirme ortamında, işlemsiz tek mongod kipinde depo önce makbuzu sonra satırı yazar. Bu yüzden yetim makbuz mümkündür; kodda belgelenmiş, üretim yolu işlemlidir (`LegalEntityApprovalStatusBackfillStore.cs:105`–`:114`, bc14d68aa). Paket bu kipte "işlem yoksa ve `AllowNonTransactionalWrites = false` ise hiçbir şey yazılmaz" der (Q4 geçti). Development kipi paketin ölçütü dışında. |

## AC başına sonuç

AC-T1 geçti · AC-T2 geçti · AC-T3 geçti · AC-T4 inceleme bekler (B-2) · AC-T5 geçti · AC-T6 geçti · AC-T7 geçti ·
AC-T8 geçti · AC-T9 geçti · AC-T10 geçti · AC-T11 geçti · AC-T12 geçti · AC-T13 geçti.

## Sınırlar ve açık kayıtlar

- **Eksik artefakt yok.** Koşu kaydının 98 artefaktının hepsi kanıt commit'inde; TRX'ler talimatın istediği gibi
  `git add -f` ile girmiş (`.gitignore:32` `*.trx`). Tek eksik doğrulama: `run_record.py verify` HEAD koşunun commit'i
  olmadığı için koşulmadı; yerine bayt ve sha256 ölçümü yapıldı.
- **Kulenin borcu, kayıt güncellemesi (B-3).** `tests/known-failures.tsv` satır 2 ve 3'te iki BL-615 mimari satırı
  `status=open`, `last_verified_commit=e121aef81`. Araç notu: «DÜZELDİ satırları için kaydı güncelleyin (status=fixed ve
  last_verified_commit); sessizce silmeyin». Yapılacaklar: iki satır `fixed` olur, `last_verified_commit` doğrulanan
  commit olur (`bc14d68aa…` ya da kulenin main'de yeniden ölçtüğü commit). Satırlar silinmez. Değişiklikten sonra
  `tests/known-failures-items.json` ile tutarlılık için `known_failures.py validate` koşulur. Satırın sahiplerine
  (BL-615: CRM ekibi, SCE / MVP-6 ekibi) haber verilir. İşçi raporu iki satırın taban commit'inde de geçtiğini söylüyor,
  yani düzelme bu işten önce. Bu yalnız işçinin beyanıdır (E0), commit'li kanıtta taban commit'inin mimari sonucu yok.
  Ölçüm bir özellik dalında yapıldı; main'deki durum ölçülmedi.
- **İşçinin iki sapması** (B-4, B-5): kanıta etkisi yok, süreç kaydı olarak kalır.
- **Doğrulayıcının ölçmedikleri.** Test, sabotaj ve betik yeniden koşulmadı; sonuçlar koşunun commit'li özetlerinden ve
  TRX'lerden okundu. Test kodu satır satır okunmadı. Üç dosya örneklendi: aktarım (AC-T6), HTTP 404 gövdesi (AC-T2) ve
  makbuz (AC-T13). Kabul betiğinin doğruluğu kod düzeyinde incelenmedi. AC-T3'te "özellik sırası ölçülmez" test kodunda
  doğrulanmadı.
- **Paket biçimi.** `acceptance_record.py draft --part list` çıkış 2 verdi: «pakette AC kimliği yok (eski biçim)». Liste
  elle yazıldı. `check`, `module_pack` dolu olduğu sürece «paket: AC kimliği yok (eski biçim)» ENGEL'i verir;
  `AC-T<n>` kimlikleri de aracın `AC-<n>` biçimine uymaz. Paket §22.4 aracın biçimine getirilmeden bu kayıt ve onun
  `accepted` halefi `check`'ten geçmez. Emsal: MDM-FU06-DL1 kayıt 01.
- **Onay.** `0227b308` onay satırı kule dalında (`approvals.tsv:126`, taban commit'inde), main'de değil (main'de 0
  satır). Dal onayıdır (S-115); insan adımı modül PR'ında ölçülür.
- **Kapsam dışı (bu kaydın kabulü değil).** §22.5 sürüm adımları 1–8, her ortamda işlem ön kontrolü, `--dry-run` /
  `--verify`, kısa dondurma ve işaret silme çaresi bu kaydın konusu değil. Platform okuma noktası 14 (MOD-0040-FU02
  FU-RCS-15, aynı sürüm koşulu) da öyle. Hazine F-12 / O-5 koşulu, §22.6a tüketici takipleri ve TRM-14 kapanışı açık. AC-T4
  regresyon dumanı (Manufacturing, SupplyChain, Planning, Web yeşil) uyumluluk kanıtı değildir. Bu kayıt Module Done
  demek değildir.

## Araç durumu

`acceptance_list` commit'i bilerek `<LIST_COMMIT>` bırakıldı; kule listeyi commit'leyip doldurur. Bu kayıt
`check`'ten ENGEL ile döner: eski biçimli paket (AC kimliği), onaylı olmayan ve çok seviyeli `required_evidence_source`
ve `inceleme bekler` satırı (AC-T4). Bunlar kararla tutarlı; karar zaten koşullu.
