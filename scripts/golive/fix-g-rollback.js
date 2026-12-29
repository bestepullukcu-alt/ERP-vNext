// WP-VW-W4-FIX-g (plan dışı kısa ziyaret) — GERİ DÖNÜŞ betiği. CRM'i FIX-g öncesi sürüme döndürmeden ÖNCE çalışır.
//
// NEDEN: CRM sınıf eşlemeleri katıdır; eski sürüm tanımadığı alanı taşıyan belgeyi OKUYAMAZ (hata verir). İki alan yalnız kısa
//        ziyarette yazılır: planned_visits.VisitDepth ("light") ve visit_reports.ProductSections[].Presented. Tam ziyaretin ve tam
//        raporun belgesinde alan yoktur; betik onlara dokunmaz.
// SIRA: 1) CRM'i durdur  2) yedek al  3) bu betiği KURU çalıştır, sayıları oku  4) FIXG_APPLY=YES ile çalıştır
//       5) veritabanı adını ve "kalan yeni alan: 0" satırını gör  6) ancak ondan sonra eski sürümü aç.
//
// NASIL (PowerShell):
//   $env:FIXG_APPLY = ''             # boş = KURU çalışma (hiçbir şey yazmaz); YES = yaz
//   mongosh "<CRM veritabanı bağlantısı>" scripts/golive/fix-g-rollback.js
//
// Ne yapar: iki alanı siler. Silinen bilgi geri GELMEZ (yedekten okunur): kısa ziyaret bundan sonra TAM ziyaret okunur; açık kısa
//   ziyaretin raporu tam rapor sorularını sorar, "sunuldu mu?" yanıtları kalmaz ve ziyaret sıklık hedefine sayılır.
// Eski sürüm hiçbir kiracının belgesini okuyamayacağı için betik BÜTÜN kiracılarda çalışır; kiracı parametresi yoktur.
// Tekrar çalıştırmak güvenlidir.

(function () {
  const env = (typeof process !== 'undefined' && process.env) || {};
  const APPLY = env.FIXG_APPLY === 'YES';
  const FIELDS = [
    { name: 'planned_visits', field: 'VisitDepth', unset: 'VisitDepth' },
    { name: 'visit_reports', field: 'ProductSections.Presented', unset: 'ProductSections.$[].Presented' }
  ];

  print('WP-VW-W4-FIX-g geri dönüş · ' + (APPLY ? 'YAZMA' : 'KURU ÇALIŞMA'));

  // a wrong database would also say "0 left": the operator sees where the script ran, and an empty one stops it
  const visits = db.getCollection('planned_visits').countDocuments({});
  print('veritabanı: ' + (typeof db.getName === 'function' ? db.getName() : '?') + ' · toplam ziyaret: ' + visits);
  if (visits === 0) {
    throw new Error('DUR: bu veritabanında ziyaret yok; bağlantıyı kontrol edin, eski sürümü AÇMAYIN');
  }

  let left = 0;
  FIELDS.forEach(({ name, field, unset }) => {
    const carries = { [field]: { $exists: true } };
    const count = db.getCollection(name).countDocuments(carries);
    print((APPLY ? 'alan siliniyor' : 'alan silinecek') + ': ' + name + '.' + field + ' = ' + count);
    if (APPLY && count > 0) {
      db.getCollection(name).updateMany(carries, { $unset: { [unset]: '' } });
    }

    left += db.getCollection(name).countDocuments(carries);
  });

  print('kalan yeni alan: ' + left);
  if (APPLY && left !== 0) {
    throw new Error('DUR: yeni alan taşıyan ' + left + ' kayıt kaldı; eski sürümü AÇMAYIN');
  }

  if (!APPLY) {
    print('KURU ÇALIŞMA: hiçbir şey yazılmadı.');
  }
})();
