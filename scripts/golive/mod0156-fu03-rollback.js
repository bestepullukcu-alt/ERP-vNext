// MOD-0156-FU03 (iskonto kuralında varış ülkesi, distribütör ve maliyet) — GERİ DÖNÜŞ betiği. CRM'i FU03 öncesi sürüme
// döndürmeden ÖNCE çalışır.
//
// HEDEF: FU03 öncesi sürüm. Yalnız DL-3'ten DL-2'ye ya da DL-2'den DL-1'e dönmek için KULLANILMAZ: DL-1 ve DL-2 kural
//        alanlarını okur, bu betik onları da siler.
//
// NEDEN: CRM sınıf eşlemeleri katıdır; eski sürüm tanımadığı alanı taşıyan kuralı OKUYAMAZ (hata verir). Alan silinince de ülkeye
//        ya da distribütöre özel kural HERKESE açılırdı; bu yüzden böyle bir kural taslak, onayda ya da etkinken betik durur.
// HAZIRLIK (ayrı izinle): yazma kapısını kapat (Commercial:Pricing:ScopedRuleWritesEnabled = false, CRM'i yeniden başlat),
//        ölçütlü taslakları at, onaydakileri sonuçlandır, etkin olanları emekliye ayır.
// SIRA (paket §4.4): 1) yazımı durdur  2) yedek al  3) bu betiği KURU çalıştır, sayıları oku  4) FU03_APPLY=YES ile çalıştır
//        5) "kalan yeni alan: 0" satırını gör  6) ancak ondan sonra eski sürümü aç.
//
// NASIL (PowerShell):
//   $env:FU03_APPLY = ''             # boş = KURU çalışma (hiçbir şey yazmaz); YES = yaz
//   mongosh "<CRM veritabanı bağlantısı>" scripts/golive/mod0156-fu03-rollback.js
//
// Ne yapar: kurallardan ve ön siparişlerden yeni alanları siler. Silinen ölçüt, maliyet bilgisi (kuralda ve sipariş
//   satırında) ve siparişin varış ülkesi geri GELMEZ (yedekten okunur); kuralın sınırları, siparişin fiyatı ve bulguları kalır.
//   Ölçütü olmayan ama maliyeti distribütörde olan etkin kuralları ayrıca listeler; bunlar betiği durdurmaz.
//   DL-1 (kural), DL-2 (siparişin varış ülkesi) ve DL-3 (sipariş satırında maliyeti üstlenen) alanları aşağıdaki FIELDS tablosundadır.
// Eski sürüm hiçbir kiracının belgesini okuyamayacağı için betik BÜTÜN kiracılarda çalışır; kiracı parametresi yoktur.
// Tekrar çalıştırmak güvenlidir.

(function () {
  const env = (typeof process !== 'undefined' && process.env) || {};
  const APPLY = env.FU03_APPLY === 'YES';
  const RULES = 'commercial_pricing_rules';
  const FIELDS = {
    [RULES]: ['DestinationCountryCode', 'DistributorAccountId', 'DistributorName', 'DistributorCode', 'CostBearer'], // DL-1
    commercial_pre_orders: ['DestinationCountryCode', // DL-2
      'Lines.RuleRef.CostBearer'] // DL-3
  };
  const unsetPath = f => f.replace('Lines.', 'Lines.$[].'); // on every line of the order
  const CLOSED = ['superseded', 'retired', 'discarded'];
  const anyOf = fields => ({ $or: fields.map(f => ({ [f]: { $exists: true } })) });

  print('MOD-0156-FU03 geri dönüş · ' + (APPLY ? 'YAZMA' : 'KURU ÇALIŞMA'));

  const scoped = [{ DestinationCountryCode: { $type: 'string' } }, { DistributorAccountId: { $type: 'string' } }];

  // information only: an active rule without a criterion keeps its limits, but who bears its cost is lost (= our company again)
  const costOnly = db.getCollection(RULES).find(
    { $and: [{ CostBearer: 'distributor' }, { Status: 'active' }, { $nor: scoped }, { IsDeleted: { $ne: true } }] },
    { _id: 1, TenantId: 1, SkuCode: 1 }).toArray();
  print('maliyeti distribütörde olan ölçütsüz etkin kural: ' + costOnly.length + ' (durdurmaz)');
  costOnly.forEach(r => print('MALİYET BİLGİSİ SİLİNECEK ' + r._id + ' · kiracı ' + r.TenantId + ' · ' + (r.SkuCode || '-')));

  // a rule with a criterion that is a draft, in review or active (any status that is not closed)
  const blocking = db.getCollection(RULES).find(
    { $and: [{ $or: scoped }, { Status: { $nin: CLOSED } }, { IsDeleted: { $ne: true } }] },
    { _id: 1, TenantId: 1, Status: 1, SkuCode: 1, DestinationCountryCode: 1, DistributorCode: 1 }).toArray();
  blocking.forEach(r => print('ÖLÇÜTLÜ KURAL ' + r._id + ' · kiracı ' + r.TenantId + ' · ' + r.Status + ' · ' + (r.SkuCode || '-')
    + ' · ülke ' + (r.DestinationCountryCode || '-') + ' · distribütör ' + (r.DistributorCode || '-')));
  if (blocking.length > 0) {
    throw new Error('DUR: ' + blocking.length + ' ölçütlü kural taslak, onayda ya da etkin; önce HAZIRLIK adımını bitirin. Hiçbir şey yazılmadı.');
  }

  let left = 0;
  Object.entries(FIELDS).forEach(([name, fields]) => {
    const count = db.getCollection(name).countDocuments(anyOf(fields));
    print((APPLY ? 'alanları siliniyor' : 'alanları silinecek') + ': ' + name + ' = ' + count);
    if (APPLY && count > 0) {
      // one field at a time: a record that has the field has the array it lies in
      fields.forEach(f => db.getCollection(name).updateMany({ [f]: { $exists: true } }, { $unset: { [unsetPath(f)]: '' } }));
    }

    left += db.getCollection(name).countDocuments(anyOf(fields));
  });

  print('kalan yeni alan: ' + left);
  if (APPLY && left !== 0) {
    throw new Error('DUR: yeni alan taşıyan ' + left + ' kayıt kaldı; eski sürümü AÇMAYIN');
  }

  if (!APPLY) {
    print('KURU ÇALIŞMA: hiçbir şey yazılmadı.');
  }
})();
