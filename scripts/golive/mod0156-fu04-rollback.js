// MOD-0156-FU04 (distribütör ve depo fiyat listeleri) — GERİ DÖNÜŞ betiği. CRM'i FU04 öncesi sürüme döndürmeden ÖNCE çalışır.
//
// NEDEN: CRM sınıf eşlemeleri katıdır; eski sürüm tanımadığı alanı taşıyan belgeyi OKUYAMAZ (hata verir). Satıcılı liste
//        eski sürümde kalırsa da ülke aynıysa şirketimizin listesi sanılır.
// SIRA (paket §4.5): 1) yazımı durdur  2) yedek al  3) bu betiği KURU çalıştır, sayıları oku  4) FU04_APPLY=YES ile çalıştır
//        5) "kalan yeni alan: 0" satırını gör  6) ancak ondan sonra eski sürümü aç.
//
// NASIL (PowerShell):
//   $env:FU04_SLICES = 'DL-1'        # geri alınan dilim(ler): DL-1 | DL-3 | DL-1,DL-3 …  (zorunlu)
//   $env:FU04_APPLY  = ''            # boş = KURU çalışma (hiçbir şey yazmaz); YES = yaz
//   mongosh "<CRM veritabanı bağlantısı>" scripts/golive/mod0156-fu04-rollback.js
//
// Ne yapar:
//   DL-1 geri alınıyorsa (onu bekleyen DL-2…DL-5 de onunla geri alınır): satıcılı listeleri HER durumda (taslak, onayda,
//   yayımlı, atılmış, silinmiş), kalemlerini ve içe aktarmalarını <koleksiyon>_fu04_rollback koleksiyonuna taşır; kalan
//   listelerden DL-1 alanlarını siler.
//   Yalnız DL-3 geri alınıyorsa: satıcılı listeler YERİNDE kalır; kalemlerden DL-3 alanlarını siler, satıcılı içe
//   aktarmaları taşır (sahibi silinen içe aktarma şirketimizin listesine dönüşürdü).
//   DL-2, DL-4 ve DL-5 CRM kaydına alan yazmaz.
// Eski sürüm hiçbir kiracının belgesini okuyamayacağı için betik BÜTÜN kiracılarda çalışır; kiracı parametresi yoktur.
// Tekrar çalıştırmak güvenlidir. Hiçbir kaydı yedeklemeden silmez.

(function () {
  const env = (typeof process !== 'undefined' && process.env) || {};
  const APPLY = env.FU04_APPLY === 'YES';
  const KNOWN = ['DL-1', 'DL-2', 'DL-3', 'DL-4', 'DL-5'];
  const asked = String(env.FU04_SLICES || '').split(',').map(s => s.trim().toUpperCase()).filter(s => s.length > 0);
  if (asked.length === 0 || asked.some(s => !KNOWN.includes(s))) {
    throw new Error("DUR: FU04_SLICES zorunlu; değerler: " + KNOWN.join(', '));
  }

  const slices = asked.includes('DL-1') ? KNOWN : asked;
  const DL1_LIST_FIELDS = ['SellerAccountId', 'SellerAccountName', 'SellerAccountCode', 'DistributorAccountId', 'EntryOrigin',
    'ContributorIds', 'SubmittedItems'];
  const DL3_ITEM_FIELDS = ['DistributorSkuCode', 'SkuFromRecord'];
  const LISTS = 'commercial_price_lists';
  const ITEMS = 'commercial_price_list_items';
  const IMPORTS = 'commercial_price_list_imports';
  const IMPORT_ROWS = 'commercial_price_list_import_rows';
  const OWNED = { SellerAccountId: { $type: 'string' } };
  const anyOf = fields => ({ $or: fields.map(f => ({ [f]: { $exists: true } })) });
  const unsetOf = fields => ({ $unset: Object.fromEntries(fields.map(f => [f, ''])) });
  const idsOf = docs => docs.map(d => d._id);

  // Copies the matching documents to the side collection, measures the copy, then removes the originals.
  function move(name, filter) {
    const count = db.getCollection(name).countDocuments(filter);
    print((APPLY ? 'taşınıyor' : 'taşınacak') + ': ' + name + ' = ' + count);
    if (!APPLY || count === 0) {
      return;
    }

    const side = name + '_fu04_rollback';
    const ids = idsOf(db.getCollection(name).find(filter, { _id: 1 }).toArray());
    for (let i = 0; i < ids.length; i += 1000) {
      const part = { _id: { $in: ids.slice(i, i + 1000) } };
      db.getCollection(name).aggregate([{ $match: part }, { $merge: { into: side, on: '_id', whenMatched: 'replace', whenNotMatched: 'insert' } }]).toArray();
      const wanted = ids.slice(i, i + 1000).length;
      const copied = db.getCollection(side).countDocuments(part);
      if (copied !== wanted) {
        throw new Error('DUR: ' + side + ' kopyası eksik (' + copied + ' / ' + wanted + '); asıl kayıtlar silinmedi');
      }

      db.getCollection(name).deleteMany(part);
    }
  }

  function unset(name, fields) {
    const count = db.getCollection(name).countDocuments(anyOf(fields));
    print((APPLY ? 'alanları siliniyor' : 'alanları silinecek') + ': ' + name + ' = ' + count);
    if (APPLY && count > 0) {
      db.getCollection(name).updateMany(anyOf(fields), unsetOf(fields));
    }
  }

  print('MOD-0156-FU04 geri dönüş · dilimler: ' + slices.join(', ') + ' · ' + (APPLY ? 'YAZMA' : 'KURU ÇALIŞMA'));
  const dl1 = slices.includes('DL-1');
  const dl3 = slices.includes('DL-3');

  if (dl1) {
    // the children first: a run cut in the middle still finds their lists the next time
    const owned = idsOf(db.getCollection(LISTS).find(OWNED, { _id: 1 }).toArray());
    move(ITEMS, { PriceListId: { $in: owned } });
  }

  if (dl1 || dl3) {
    const imports = idsOf(db.getCollection(IMPORTS).find(OWNED, { _id: 1 }).toArray());
    move(IMPORT_ROWS, { ImportId: { $in: imports } });
    move(IMPORTS, OWNED);
    unset(ITEMS, DL3_ITEM_FIELDS);
  }

  if (dl1) {
    move(LISTS, OWNED);
    unset(LISTS, DL1_LIST_FIELDS);
  }

  let left = 0;
  if (dl1) {
    left += db.getCollection(LISTS).countDocuments(anyOf(DL1_LIST_FIELDS));
  }

  if (dl1 || dl3) {
    left += db.getCollection(ITEMS).countDocuments(anyOf(DL3_ITEM_FIELDS));
    left += db.getCollection(IMPORTS).countDocuments(OWNED);
  }

  print('kalan yeni alan: ' + left);
  if (APPLY && left !== 0) {
    throw new Error('DUR: yeni alan taşıyan ' + left + ' kayıt kaldı; eski sürümü AÇMAYIN');
  }

  if (!APPLY) {
    print('KURU ÇALIŞMA: hiçbir şey yazılmadı.');
  }
})();
