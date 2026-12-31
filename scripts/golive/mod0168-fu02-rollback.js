// MOD-0168-FU02 (satan taraf: distribütör) — GERİ DÖNÜŞ betiği. CRM'i FU02 öncesi sürüme döndürmeden ÖNCE çalışır.
//
// NEDEN: CRM sınıf eşlemeleri katıdır; eski sürüm tanımadığı alanı taşıyan ön siparişi OKUYAMAZ (hata verir).
// SIRA (paket §4.5): 1) yazımı durdur  2) yedek al  3) bu betiği KURU çalıştır, sayıları oku  4) FU02_APPLY=YES ile çalıştır
//        5) "kalan yeni alan: 0" satırını gör  6) ancak ondan sonra eski sürümü aç.
//
// NASIL (PowerShell):
//   $env:FU02_APPLY = ''            # boş = KURU çalışma (hiçbir şey yazmaz); YES = yaz; başka değer = hata
//   mongosh "<CRM veritabanı bağlantısı>" scripts/golive/mod0168-fu02-rollback.js
//
// Ne yapar: aşağıdaki listede adı geçen yeni alanları belgelerden siler; başka hiçbir alana dokunmaz, belge silmez.
//   Silinen distribütör ve liste bitiş bilgisi geri gelmez (yedektedir); yeni sürüm yeniden açılınca taslaklar ilk kayıtta yeniden dolar.
//   Fiyatlar siparişte kalır. Fiyat kaynağı ayarı seller-list ise silinir, kiracı own-list'e döner (yeniden seçmek gerekir).
// Eski sürüm hiçbir kiracının belgesini okuyamayacağı için betik BÜTÜN kiracılarda çalışır (silinmiş kayıtlar dahil).
// FU02'nin bütün dilimlerini geri alır; DL-2'den DL-1'e ara dönüş aracı değildir.
// Tekrar çalıştırmak güvenlidir. İlk satırda veritabanının adını ve toplam sipariş sayısını yazar; hiç sipariş yoksa yanlış
// veritabanına bağlanılmıştır, betik durur.
//
// YENİ DİLİM: FU02'nin her dilimi, CRM belgesine eklediği alanı aynı PR'da bu listeye ekler (DL-2: fiyat kaynağı ve kullanılan
// liste alanları, ayar belgesi).

(function () {
  const FIELDS = {
    commercial_pre_orders: ['Distributor', 'Pharmacy.CountryCode', 'Depot.CountryCode', // DL-1
      'Transmission.PharmacyCopyFormat', // DL-4
      'PriceSource', 'Price.SellerAccountId', 'Price.SellerAccountName', 'Price.ValidTo', 'Price.Expired', // DL-2
      'Price.MainDistributorList', 'Price.SellerHidden'], // DL-2
    commercial_pre_order_settings: ['PriceSource'] // DL-2: ayar kendiliğinden own-list olur
  };

  const env = (typeof process !== 'undefined' && process.env) || {};
  const asked = env.FU02_APPLY || '';
  if (asked !== '' && asked !== 'YES') {
    throw new Error("DUR: FU02_APPLY boş (kuru çalışma) ya da YES olmalı; gelen: '" + asked + "'");
  }

  const APPLY = asked === 'YES';
  const anyOf = fields => ({ $or: fields.map(f => ({ [f]: { $exists: true } })) });

  print('MOD-0168-FU02 geri dönüş · ' + (APPLY ? 'YAZMA' : 'KURU ÇALIŞMA'));
  const total = db.getCollection('commercial_pre_orders').countDocuments({});
  print('veritabanı: ' + db.getName() + ' · toplam ön sipariş: ' + total);
  if (total === 0) {
    throw new Error("DUR: '" + db.getName() + "' veritabanında hiç ön sipariş yok; bağlantı doğru mu?");
  }

  let left = 0;
  for (const [name, fields] of Object.entries(FIELDS)) {
    const collection = db.getCollection(name);
    print((APPLY ? 'alanları siliniyor' : 'alanları silinecek') + ': ' + name + ' = ' + collection.countDocuments(anyOf(fields)));
    if (APPLY) {
      collection.updateMany(anyOf(fields), { $unset: Object.fromEntries(fields.map(f => [f, ''])) });
    }

    left += collection.countDocuments(anyOf(fields));
  }

  print('kalan yeni alan: ' + left);
  if (APPLY && left !== 0) {
    throw new Error('DUR: yeni alan taşıyan ' + left + ' kayıt kaldı; eski sürümü AÇMAYIN');
  }

  if (!APPLY) {
    print('KURU ÇALIŞMA: hiçbir şey yazılmadı.');
  }
})();
