# MOD-0232 DL-2 — gelecek test-only teslimin hazırlık ve kanıt listesi

2026-12-22 · ÖNERİ / NONDISPATCH. Kaynak 282b5805f4f7132b912debafb2e443b56ab208c7. Root HAZIRLIK GO yalnız bu dört dış belgedir. Kullanıcı hazırlığı yetkilendirdi; exact dış author dizinini Root CT belirledi. Bu metin yürütülebilir worker prompt'u veya kod GO değildir.

## Açık giriş koşulları

- [ ] Normal kayıtlı WP/kuyruk ve yalnız gerçek DL-2 subset'i. Yeni kimlik bu hazırlıkta oluşturulmadı.
- [ ] Sürüme bağlı insan pack onayı ve yetkili account; mevcut formal/HIGH ve ready-for-dev metadata bu eksikleri doldurmaz.
- [ ] Normal prompt/HIGH/model-mode/READY/dispatch kapıları; ayrı Root kod GO.
- [ ] Temiz tek yazıcılı code worktree/branch ve gerçek ExpectedHEAD. Buradaki source commit ExpectedHEAD değildir.
- [ ] Source/test pinleri gelecekteki hedefte yeniden eşleştirilir; fark varsa katalog otomatik geçerli sayılmaz.
- [ ] Fixture/veri ve öncelik seçimi reviewer tarafından karşılaştırılır; planned satır sayısı runner discovery veya kabul sayısı yapılmaz.

Pack P:21–30,653–658/723 ready-for-dev/build-open sınırını yalnız non-operational class-library ile sınırlar; operasyon kapalıdır. DL-2, DL-1 persistent teslimini beklemez. P:662–683 D1–D4 planlama kabulü kişi/account/lisans/QA/QPPV/klinik ölçüm değildir. AT rol; kişi/delege/QA/QPPV/teknik operasyon ve lisans, hedef sürüm/dil/tarih/kapsam/eşik/rollback TBD'leri yazar doldurmaz.

## Önerilen tek yazım tavanı

- services/Diten.PvgService/tests/Diten.PvgService.MeddraCoding.Tests/MeddraCodingContractTests.cs
- services/Diten.PvgService/tests/Diten.PvgService.MeddraCoding.Tests/MeddraCodingInMemoryServiceTests.cs

A/S/D, TP csproj, tüm shared helper/proje/bağımlılık/host/API/DI/config/persistence/Gateway/frontend salt okunur kalır. Yeni test dosyası veya paket gereği görülmedi. Compile/davranış engeli çıkarsa CT'ye kanıtla bildirilir; sessiz scope genişlemesi, assertion zayıflatması veya mevcut test silme yok. Fixture/snapshot helper gerekirse yalnız bu iki dosya içinde ve gerçek production çağrısını korur.

## Gelecek teslimde kaydedilecek kanıt

- [ ] Önce mevcut targeted baseline ve aynı TP proje koşusunun gerçek commit/komut/çalışma dizini/ortam/exit/TRX/log kaydı. Hiç çalışmayan, başarısız veya skipped olanlar ayrı.
- [ ] Test diff'i her katalog satırını tek metot/veri girdisi/gerçek çağrı/literal assertion'a bağlar. Eski covered satırlar korunur; toplam case sayısı ancak runner çıktısından verilir.
- [ ] T2 owner arrange ve snapshot kontrolleri dolu; T1 guard-only state iddiası yok; metadata key setleri exact; farklı input canary'leri gerçek girdilerden.
- [ ] Aynı hedef/full test koşusunun final source commit'e bağlı gerçek çıktısı; gerekiyorsa repo normal required checks. Bu belgede hiçbir komut çalıştırılmadı.
- [ ] M culture witness platform önkoşulu, kültür atama ve finally restore kanıtı; önkoşul tutmazsa CurrentCulture mutant duyarlılığı ölçülemedi. Yalnız tr-TR atama garanti değildir.
- [ ] Private ProposedTerm bytes, tam iç state, klinik/lisans/dictionary sürüm uyumu, atomiklik veya gerçek güvenlik teslimi iddiası yok.

Gelecek komut planı yalnız TP'nin tam yolundaki dotnet test ile hedefli baseline/final ve aynı proje full run'dır; bu tur restore/build/install/test/discovery/coverage yürütülmedi. Gerekli komut/filtre ve output yeri normal onaylı prompt'ta somutlaştırılır; burada sahte koşu kaydı veya kopya checker üretilmez.

## Ayrı üretim mutation yetkisi ve kontrollü kanıt

- [ ] Üretim dosyasına tek bozucu değişiklik için ayrıca açık izin ve kontrollü ortam; iki test dosyasına verilen olası gelecekteki izin bunu kapsamaz.
- [ ] Her exact tek mutant için source pin + baseline hedef assertion GREEN, derlenebilir mutant ve yalnız hedef assertion RED, tam original hash restore, aynı hedef restore GREEN. Unexpected exception/compile hata/önkoşul eksikliği başarı değildir.
- [ ] Bir seferde tek değişiklik; E13 exact branch eşlemesi ve katalog sıra bağı kayda geçer. Private bytes görünmezliğini kapatmak için API/reflection/hook eklenmez.
- [ ] Ayrı izin yoksa mutation uygulanmaz; eksik negatif kanıt açık raporlanır. Mutant ürün teslimine/commit'e dahil edilmez.

## Keşif ve kapsam hükmü

DISC14 ve DISP14 mevcut MedDRA Coding/Coded terms on Safety Case parent'ını, registry/pack ve PVG-M1-01/PVG-M1-05 devamını gösterir. Yeni modül/FU veya mükerrer uygulama önerisi yok. Tek ilk öneri mevcut iki dosyada CASE-CATALOG hücreleri; yeni AC/WP numarası yok. Kaynakça manifesttedir; tablo hücreleri statik kaynak karşılaştırmasından yazar çıkarımıdır.

Kısmi inceleme: keşif Root tarafından üretildi; bu yazar yeniden discover/preflight/check-report çalıştırmadı, Blueprint XLSX açmadı. Yeni keşfin tüm kaynak/BULGU/EKSİK/sonuç özetini okudu; 695 ref satırının tamamını bağımsız semantik incelemedi. Uzak/başka makine/kayıt dışı işler ve keşfin okumadığı kapsam eksikleri sürer. Normal gelecekteki dispatch güncelliği yerine geçmez.

MSSO/Hukuk, QA/QPPV, CODESET, MOD-0231/0234 ve gerçek audit/evidence/workflow/masking/trace bağımlılıkları operasyon için açık kalır. Auth hazırlığın bağımlılığı değildir. Bu belgeler yerel hazırlıktır; REP kapsamında yayımlanmış ürün/test kabul kanıtı değildir. Beş belge sorusu: ekip üretimi; katalog/DoR henüz olmayan iş → roadmap, pin/REPORT tarihli kayıt → records; şimdi yalnız Root'un belirlediği dış author konumu, repo köküne yazım yok.
