# PVG — iş bitiminde tek PR için yerel birikim planı

HAZIRLIK / 2026-12-24 UTC. Kaynak yerel CT HEAD6ff4349ca; yayımlanmış PR568 başı f54b8fbbc ayrıdır. Bu not PR, kod GO, onay satırı veya READY işi oluşturmaz.

## Geçerli sahip talimatı

“Beste’nin incelemesini beklerken sıradaki hazırlıklara ayrı ajanlarla devam et; sen CT olarak yönet. PR #568 birleşene kadar push yapma, merge yapma. is bitdikden sonra tek PR acılacak”

Yeni işler yerelde birikir. PR568 birleşmesi ayrıca gözlenmeden push yok; CT merge yapmaz. Bu hazırlık turunun bitmesi tek başına yeni PR açma zamanı değildir. Yetkilendirilmiş işin bütünü tamamlandığında, incelenmiş çıktılar tek PR'da sunulur; dilim veya belge başına PR açılmaz.

## Yerelde biriken kapsam

1. Mevcut yerel6ff4349ca commit'indeki altı metadata yolu: Ali'nin kapsam kararı, Beste'nin onay isteği, bunların kaynak/bağımsız inceleme kayıtları ve CT takip satırı. Beste'nin belirlenmesi onay cümlesi değildir; approvals.tsv değişmedi.
2. Bu turda iki ayrı teknik ajanın aynı mevcut istem yollarına hazırladığı MOD-0231 ve MOD-0232 replacement taslakları; ortak geçmişsiz belge incelemesiyle. Yeni katalog veya ürün/test kodu değildir.
3. Önceki turun GH-CLI-READINESS notu ve bağımsız incelemesi: UYGUN, INFO kaynak sınırı korunur. Bu not CLI kurulduğu veya normal kapının geçtiği anlamına gelmez.
4. PR568'in40/40 kapanışı, kısa açıklama güncellemesi ve Beste inceleme çağrısı için küçük CT operasyon kaydı. Tam API yardımcıları, controller denemeleri ve ham geniş envanterler bu belge PR'ına otomatik dahil edilmez; gerekli en küçük kanıt/receipt seçilir.

## Birleştirme ve inceleme sırası

- Yazarlar yalnız ayrı dış klasörlerine yazar; repo/ortak sözleşme/ledger tek-yazıcı CT'de kalır. Bu tur Git işçi worktree'si açılmaz; kaldırılacak yeni worktree yoktur.
- CT tam yazar dosyalarını, Git/raw kaynak pinlerini ve gelecek repo bağlantılarını doğrular; bağımsız rapor ve bulguları olduğu gibi saklar. Gerekli düzeltme teknik yazara döner.
- Gelecek entegrasyonda mevcut iki istem yolu korunur; kaynak/tarih/gerçek karar durumları güncellenir. Ali'nin23Aralık producer-only seçimi uygulanır; AT için kişi ataması istenmez. MOD-0232 ilk19/T2 sınırı değişmez; diğer62 açıktır.
- Gerçek Beste HIGH onay cümlesi geldiğinde exact paketler yeniden doğrulanıp normal kayıt/kapı akışı yürütülür. Bu belge veya yeşil CI, cümle ya da normal kapı sonucu yerine geçmez. Yeni WP/ExpectedHEAD/mode/işçi/kod GO türetilmez.
- PR568 sonrasında gerçek main/dal farkı yeniden ölçülür; izin verilen yerel dosya entegrasyonu ve açık dosya staging/diff kontrolleri yapılır; bu not Git merge/rebase yetkisi vermez. Push zamanı geldiğinde yeni exact SHA gizli-bilgi taramasından geçer; yalnız CT dalı, force/main push yok.
- Son tek PR açıklaması gerçek kapsamı ve doğrulamayı söyler. Merge, sahibin incelemesinden sonra yetkili insanındır; CT yapmaz.

Bu tur normal approval/require/prompt kapısı, yeni keşif, CLI edinimi/login/PATH değişimi, C# veya test/build/restore/scratch/runtime çalıştırmaz. Eski kaynak/discovery ve40/40 CI tarihî başlarına bağlı kalır; yeni test başarısı sayılmaz. Dış dosyalar sonraki tek PR için yerel hazırlıktır; henüz repoya entegre/push edilmiş gibi raporlanmaz.
