// MOD-0162-FU06 (saha temsilcisinin içerik dosyası) — GERİ DÖNÜŞ betiği. CRM'i FU06 öncesi sürüme döndürmeden ÖNCE çalışır.
//
// NEDEN: CRM sınıf eşlemeleri katıdır; eski sürüm tanımadığı alanı taşıyan içeriği ve yol revizyonunu OKUYAMAZ (hata verir).
// SIRA: 1) yazımı durdur  2) yedek al  3) bu betiği KURU çalıştır, sayıları oku  4) FU06_APPLY=YES ile çalıştır
//       5) "kalan yeni alan: 0" satırını gör  6) ancak ondan sonra eski sürümü aç (CRM ve Web birlikte; Platform kalabilir).
//
// NASIL (PowerShell):
//   $env:FU06_APPLY = ''            # boş = KURU çalışma (hiçbir şey yazmaz); YES = yaz; başka değer = hata
//   mongosh "<CRM veritabanı bağlantısı>" scripts/golive/mod0162-fu06-rollback.js
//
// Ne yapar: aşağıdaki listelerde adı geçen yeni alanları siler; başka hiçbir alana dokunmaz, belge silmez. İçeriğin belge bağı
//   (FileRef) ve adresi (Url), yolların onay ve yayın durumu kalır.
//
// NE KAYBOLUR (geri gelmez; yalnız yedektedir) — knowledge_contents:
//   PinnedFile                          içeriğe sabitlenen belge sürümü (belge, sürüm no, dosya adı, tür, boyut, özet, kim, ne zaman)
//   HcpFacingSetting                    yazarın "Doktora gösterilebilir" seçimi (Evet / Hayır); hepsi Otomatik'e döner
//   FileRefChangedAt, UrlChangedAt      belgenin ve adresin en son ne zaman değiştiği
// knowledge_path_revisions (Snapshot.Steps[]):
//   FileVersionId, FileVersionRecorded, FileRef, Url      incelemecilere gönderilen dosya sürümü, belge ve adres
//
// YENİ SÜRÜM TEKRAR AÇILIRSA: içerikler, yazar yeniden kaydedene kadar indirilemez. FU06 döneminde gönderilen revizyonlar eski
//   revizyon gibi okunur ve değişim izleri silinmiştir; onaydan sonra belgesi ya da adresi değişmiş veya "Hayır" seçilmiş bir içerik
//   "Otomatik"te yeniden doktora gösterilebilir çıkabilir. Bu yüzden açmadan önce paketteki MLR'li eski içerik kontrolü (AC-41)
//   baştan yapılır ve "Hayır" seçimleri yedekten okunup yeniden girilir.
//
// Eski sürüm hiçbir kiracının belgesini okuyamayacağı için betik BÜTÜN kiracılarda ve BÜTÜN durumlarda çalışır (arşivli ve silinmiş
// kayıtlar dahil). Tekrar çalıştırmak güvenlidir. İlk satırda veritabanının adını ve toplam içerik sayısını yazar; hiç içerik yoksa
// yanlış veritabanına bağlanılmıştır, betik durur.

(function () {
  const STEPS = 'Snapshot.Steps';
  // find: alan bir kayıtta var mı; unset: silinecek yol (dizide her adım)
  const plain = f => ({ find: f, unset: f });
  const step = f => ({ find: STEPS + '.' + f, unset: STEPS + '.$[].' + f });
  const FIELDS = {
    knowledge_contents: ['PinnedFile', 'HcpFacingSetting', 'FileRefChangedAt', 'UrlChangedAt'].map(plain),
    knowledge_path_revisions: ['FileVersionId', 'FileVersionRecorded', 'FileRef', 'Url'].map(step)
  };

  const env = (typeof process !== 'undefined' && process.env) || {};
  const asked = env.FU06_APPLY || '';
  if (asked !== '' && asked !== 'YES') {
    throw new Error("DUR: FU06_APPLY boş (kuru çalışma) ya da YES olmalı; gelen: '" + asked + "'");
  }

  const APPLY = asked === 'YES';

  print('MOD-0162-FU06 geri dönüş · ' + (APPLY ? 'YAZMA' : 'KURU ÇALIŞMA'));
  const total = db.getCollection('knowledge_contents').countDocuments({});
  print('veritabanı: ' + db.getName() + ' · toplam içerik: ' + total);
  if (total === 0) {
    throw new Error("DUR: '" + db.getName() + "' veritabanında hiç içerik yok; bağlantı doğru mu?");
  }

  let left = 0;
  for (const [name, fields] of Object.entries(FIELDS)) {
    const collection = db.getCollection(name);
    const carries = { $or: fields.map(f => ({ [f.find]: { $exists: true } })) };
    print((APPLY ? 'alanları siliniyor' : 'alanları silinecek') + ': ' + name + ' = ' + collection.countDocuments(carries));
    if (APPLY) {
      collection.updateMany(carries, { $unset: Object.fromEntries(fields.map(f => [f.unset, ''])) });
    }

    left += collection.countDocuments(carries);
  }

  print('kalan yeni alan: ' + left);
  if (APPLY && left !== 0) {
    throw new Error('DUR: yeni alan taşıyan ' + left + ' kayıt kaldı; eski sürümü AÇMAYIN');
  }

  if (!APPLY) {
    print('KURU ÇALIŞMA: hiçbir şey yazılmadı.');
  }
})();
