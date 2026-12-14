# Bağımsız doğrulama 02 — AUDIT-FU03-DL1
doğrulayan: bağımsız alt ajan (general-purpose, claude-opus, ipucusuz, salt okunur; kodu ve kaydı yazmadı)
kod: f0c9338ae · kanıt: kanit-02@7333d7ab7 · liste: LISTE-02@b3a9c1894
kontrol uygulama: tamam — dogrulama-01'deki ölçüm aynen geçerli. Kod değişmedi: f0c9338ae..0ba015c3a (koşu HEAD'i) ve 51dc014b5..b3a9c1894 yalnız docs/records/audits/2026-12/mod-0021-fu03-dl1/kabul-01/ altında. Koşucu sırası CentralAuditCommandRunner.cs:30-67; davranış yalnız RunAsync çağırıyor; AddCentralAuditCore pipeline davranışı kaydetmiyor; Core IVT yalnız testlere (Core.csproj:33); depo arayüzü R100; changedFields açılmadı; DL-2…DL-6 adları yok.
kontrol gerileme: tamam — dogrulama-01'deki karşılaştırma aynen geçerli; somut gerileme yok. Begin null, istisna (yığın korunuyor), başarısız zarf, başarı ve iptal yolları eskisiyle eşdeğer. Eskiden de olan açık sürüyor: classify istisna atarsa pending yığında kalıyor.
kontrol kanıt: tamam — kanit-02'de 18 adımın 18'i çıkış 0 verdi.
- 003 kütüphane 39/39; yedi DL-1 testinin hepsinde must_pass=true.
- 004 mimari 24/24.
- 005 CRM 3547/3547.
- 006 Inventory TAM takım: 2218 testin 2214'ü geçti, 0 başarısız. Kalan 4 NotExecuted kaynakta `Skip` ile kapatılmış performans testi (INVENTORY_PERF, ör. ExpiryHookPerformanceTests.cs:177); DL-1 ile ilgisiz.
- 007 bu koşunun kendi replica set'i başladı (primary=true).
- 008 SupplyChain `~CentralAudit` 14/14; CentralAuditOutboxStartupTests ve komut işlemine yazan iki SupplierPerformance testi dahil.
- 009 Procurement `~CentralAudit` 3/3.
- 010 Platform CentralAuditAppendMongoTests 5/5.
- 011-014 dört API'nin Release derlemesi çıkış 0.
- 001 kapsam temiz; korunan dokuz yol boş, diff --check temiz.
Sabotajların dördü de adı verilen testi kırmızı yaptı; geri alınınca sha doğrulandı, test yeniden 1/1 yeşil, ağaç temiz, derleme hatası yok:
- S-A → Runner_restores_ambient_when_the_body_throws
- S-B → Core_assembly_does_not_reference_MediatR
- S-C → RunnerCall_InSourceTypeFixture_CountsAsWriterTrail
- S-D (yeni) davranış kurucusuna CentralAuditRecorder parametresi ekliyor → Behavior_takes_only_the_runner_and_has_no_recorder_dependency (018)
LISTE-02 atıflarının gösterdiği satırlar doğru: 003 :15/:17/:19/:20/:21, 004 :18, 001 :28.
kontrol kapsam: tamam — 001 (HEAD 0ba015c3a) dogrulama-01 ile aynı 21 kod dosyasını gösteriyor; hepsi izinli yollarda. Tüketici servisler, PVG, Platform ve audit-ledger'da fark yok. Yeni commit'ler yalnız kabul-01 kayıtlarını ekliyor.
bulgu: diğer · dogrulama-01'deki AC-4 engelleyicisi kapandı. AC-4 metni dört servisin merkezi denetim testlerini istiyor; kanit-02 bunları koştu: CRM tam, Inventory tam, SupplyChain ve Procurement CentralAudit süzgeciyle. SupplyChain ve Procurement tam takımları hâlâ koşmadı; LISTE-02 bunu ortam nedeniyle açıkça yazıyor. Ölçütün kapsamı için yeterli.
bulgu: diğer · Kanıt betiğinin green() kontrolü TRX'teki notExecuted sayacına bakıyor. Inventory'de sayaç 0 iken 4 sonuç NotExecuted (sayaç ile sonuçlar tutarsız). Bu koşuda zararsız, çünkü atlananlar kaynakta Skip ile kapatılmış performans testleri; ama sonraki betiklerde atlamayı sonuç satırlarından da saymak gerekir.
bulgu: diğer · classify istisna atarsa pending yığında kalıyor (runner :60 try dışında). Eskisiyle aynı, gerileme değil; MediatR'sız çağıranlar için sonraki dilimde kapatılması önerilir.
bulgu: diğer · AC-2 ve AC-30 için CT sabotajı yok; AC-38'in ölçüm dalı sabotajı (S8) yalnız işçi raporunda. LISTE-02 bunu açıkça yazıyor, çelişki yok.
sonuç: UYGUN
not: kanit-02, dogrulama-01'deki tek engelleyiciyi (AC-4'teki eksik takımlar) ve iki "diğer" notunu (Platform DOĞRULA 6, AC-3 için CT sabotajı) kapattı. LISTE-02 başlığındaki commit ifadesi düzeltildi (işçi kodu f0c9338ae, koşu HEAD'i 0ba015c3a). DL-1 ölçütleri AC-1/2/3/4/5/24/30/38 kanıtla geçti.
