# MOD-0232 DL-2 — ilk19/T2 için hazırlık ve kanıt listesi

HAZIRLIK / ÖNERİ / NONDISPATCH · **2026-12-24**. Yerel kaynak S=`6ff4349ca8d53f790b705c466da31b6621047316`; gelecekteki ExpectedHEAD değildir. Bu dış replacement, [ilk19 brief'i](../pvg-governance-next-work-2026-12-21/MOD-0232-DL2-PROMPT-DRAFT.md) için önerilen ilk partinin DoR'unu uzlaştırır. E25 brief replacement'ı ayrı dış girdidir; henüz bu repo yoluna uygulanmış değildir. İstenen profil inherited Codex; fiilî model/effort unknown/unmeasured, override yok. Bu liste yürütülebilir worker istemi, READY veya kod GO değildir.

## Açık giriş koşulları

- [ ] Normal kayıtlı WP/kuyruk ve yalnız gerçek DL-2 **ilk19/T2** alt kümesi. Yeni kimlik bu hazırlıkta oluşturulmadı.
- [ ] Exact paket sürümüne bağlı gerçek insan HIGH onayı ve gerçek yazar/onaylayan hesap bağı. [Ali'nin kararı](../../../records/decisions/2026-12/pvg-mod0231-narrow-scope-and-high-approver-2026-12-23.md) Beste'yi belirler; [istekte](BESTE-HIGH-APPROVAL-REQUEST.md) gerçek onay cümlesi yerel kaynakta henüz gelmiş olarak kaydedilmemiştir.
- [ ] Normal incelenmiş istem/model-effort-mode/registered dispatch kapıları ve ayrı Root kod GO.
- [ ] Temiz tek-yazıcılı code worktree/branch ve gerçek ExpectedHEAD. Buradaki S veya E25 dosya hash'i worker ExpectedHEAD değildir.
- [ ] Source/test pinleri gelecekteki hedefte yeniden eşleştirilir; fark varsa bu liste veya katalog otomatik yürütme izni sayılmaz.
- [ ] Fixture/veri seçimi ve literal beklentiler bağımsız karşılaştırılır; 19/81 plan hücresi sayısı runner discovery/PASS/coverage veya kabul sayısı yapılmaz.

Pack ready-for-dev/build-open yalnız ayrı WP sonrası non-operational class-library sınırıdır; operasyon kapalıdır. DL-2, DL-1 persistent teslimini beklemez. Ali'nin [D1–D4 kabulü](../../../records/decisions/2026-12/pvg-owner-decisions-approval-2026-12-21.md), D3 dahil, yeniden seçilmez veya onaya çıkarılmaz. AT kişiye bağlı olmayan roldür. Operasyonel QA/QPPV/lisans/CODESET/klinik kişi TBD'leri kendi kapsamlarında açık kalır; dar sentetik ilk19 önerisine toplu önkoşul yapılmaz. Formal/HIGH incelemeler veya belirlenmiş Beste, verilmiş insan onayı sayılmaz.

## Bu ilk parti için önerilen tek dosya tavanı

`services/Diten.PvgService/tests/Diten.PvgService.MeddraCoding.Tests/MeddraCodingInMemoryServiceTests.cs` (**T2**).

T1 `MeddraCodingContractTests.cs` yalnız okunacak kaynaktır; ikinci yazım yolu değildir. A/S/D üretim dosyaları, TP csproj, bütün shared helper/proje/bağımlılık/host/API/DI/config/persistence/Gateway/frontend salt okunur kalır. Yeni test dosyası veya paket seçilmez. Gerekli yerel test metodu/provider/fixture/snapshot assertion düzeni yalnız T2 içinde ve gerçek production çağrısını koruyan future öneridir. Başka yol/derleme ihtiyacı çıkarsa DUR ve CT'ye exact kapsam önerisi ver; sessiz genişleme, assertion zayıflatma veya mevcut test silme yok.

T2'nin `Missing_or_invalid_correlation_blocks_mutation()` Fact'i ve diğer mevcut testleri korunur. Bu mevcut Fact'teki iki correlation örneği yeni19'a eklenmiş yeni runner vakaları gibi sayılmaz. [Katalog](MOD-0232-CASE-CATALOG.md) 1–19 için tek satır kaynağıdır: **17 ret +2 kabul**. Diğer62 hücre ertelenmiş açık kapsamdır. Önceki iki-dosyalı geniş hazırlık, T1 guard matrisi, kültür/M witness ve diğer geniş matris önerileri bu ilk partinin yazım/teslim koşulları değildir; ertelenmiş olup tamamlanmış, iptal edilmiş veya global kurallardan muaf sayılmaz. Yeni tablo/katalog türetilmez.

## Gelecek ilk19 tesliminde kaydedilecek kanıt

- [ ] Değişiklikten önce korunan correlation Fact baseline'ının gerçek source/commit/komut/cwd/ortam/exit/stdout/stderr/TRX kaydı. Gerekli SDK/restore/output önkoşulları normal yetkili istemde bağlanır; bu liste install veya indirme başlatmaz.
- [ ] Yeni diff, yalnız mevcut ilk19 hücresini somut service çağrısına ve literal expectedAllowed/reason/metadata assertion'ına bağlar. Guardı yeniden çağırarak expected hesaplanmaz; mevcut Fact/provider/testler seyreltilmez.
- [ ] Her satır fresh service kullanır; gerçek Create→Propose arrange'ı ile count1, tek owner ID, Proposed/HasProposedTerm=true kurulur. Valid owner Get/List öncesi/sonrası doludur; bozuk hedef context'i snapshot okumalarına taşınmaz. Count/ID/status/bool primitive değerleri karşılaştırılır, mutable sonuç nesnesine alias verilmez.
- [ ] Deny17'de tam ret reason'ı ve boş Records; allow2'de tam tek owner kaydı, None ve sabit module/operation/result metadata anahtarları beklenir. Tam literal mapping ve beş somut çağrı, ilk19 brief'inde kalır; burada ikinci katalog yazılmaz.
- [ ] Korunan Fact + önerilen context theory için final filtered ve aynı final source üzerinde TP full run'ın gerçek komut/çıktı/exit/TRX bilgisi. Filtreli başarı full-suite kanıtı değildir; runner'ın gerçek isim/sayıları, başarısız/atlanan/koşmayanlar ayrı raporlanır.
- [ ] U yalnız count/ID/status/HasProposedTerm public owner görünümünü kanıtlayabilir; private ProposedTerm/version/code/hierarchy, iç sayaç, tam state/atomiklik/audit teslimi veya klinik/lisans/sürüm uyumu iddiası yapılamaz. Aynı public Proposed/true altında private overwrite görünmeyebilir; hedef ret/metadata assertion'ı bu yüzden ayrıca zorunludur.

Gelecek komut planı E25 ilk19 brief'indeki değişmeyen sıradır: korunan Fact baseline → Fact+context theory final filtered → aynı `Diten.PvgService.MeddraCoding.Tests.csproj` full run. Kaynak/çalışma dizini/çıktı ve filtre adı normal gerçek istemde bağlanır. `--no-restore` ancak uygun restore mevcutsa kullanılır; yoksa ayrı yetkili normal süreç gerekir. Bu tur komut, test, build, restore, discovery veya coverage çalıştırılmadı. Kültür/M witness ertelenmiş kapsamda kendi platform/kültür/finally-restore önkoşullarını korur; mevcut sınırlı liste o kanıtın verildiğini iddia etmez.

## Ayrı izin gerektiren üretim olumsuz kanıtı

- [ ] A/S/D içinde tek bozucu değişiklik/scratch mutant için ayrıca açık yetki ve kontrollü ortam; T2 test-only tavanı bu yetkiyi vermez.
- [ ] Gerekli her exact mutant için kaynak pini, baseline hedef GREEN, derlenebilir mutantta yalnız amaçlanan assertion RED, original hash'in tam restore'u ve aynı hedef restore GREEN zinciri. Setup/derleme/unexpected exception veya kültür önkoşulu eksikliği amaçlanan RED değildir.
- [ ] İlk19'a uygulanabilir branch/source/test bağı, gerçek commit/komut/çıktıyla kurulur; bir seferde tek değişiklik. Public U ile private-byte değişimi yakalandığı veya API/reflection/hook eklendiği iddia edilmez.
- [ ] Ayrı yetki yoksa mutation yapılmaz; gereken negatif kanıt eksik olarak açık kalır ve normal kabul/kapı sürecinde ele alınır. Mutant ürün teslimine/commit'e girmez.

## Tarihî keşif ve sınır

Önceki DoR, DISC14/DISP14 ve695 ref bağlamını atfeder; bu uzlaştırma o keşfi/Blueprint'i yeniden açmadı veya çalıştırmadı. Eski “iki dosya” önerisi daha geniş bir hazırlık kaynağıdır, mevcut ilk19 için tavan değildir. Mevcut canonical MedDRA Coding/pack ve hazırlık devamı korunur; yeni MOD/FU/WP/AC veya READY satırı üretilmez. Kaynakça Git pinleri ile sağlanan E25 dış girdilerinin ayrı ham hash'lerini gösterir; full-file hash tam semantik denetim veya evaluated MSBuild closure değildir. Uzak/başka makine/kayıt dışı iş ve keşfin okumadığı kapsam görünürlüğü ölçülmedi.

MSSO/Hukuk, QA/QPPV, CODESET, MOD-0231/0234 ve gerçek audit/evidence/workflow/masking/trace operasyonel bağımlılıkları açık kalır. Auth bu belge hazırlığının bağımlılığı değildir. Kod/test/checker/scratch/runtime, yeni onay, yeni worker/person/mode veya gate PASS yoktur. PR568 birleşene kadar push/merge yok; hazırlıklar yerelde tutulur, yetkilendirilmiş tüm iş bitince tek PR akışı CT tarafından yönetilir. Şimdi yalnız dış dört dosya yazılır; repoya entegrasyon/yayın/kabul kanıtı üretilmiş sayılmaz.
