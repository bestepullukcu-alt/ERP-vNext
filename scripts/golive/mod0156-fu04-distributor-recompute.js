// MOD-0156-FU04 §4.1.1 — alt distribütör bağı SONRADAN girildiğinde listelerin distribütör kaydını (DistributorAccountId)
// yeniden hesaplar.
//
// NEDEN: bağlar ilk satıcılı listeden ÖNCE girilir. Sonradan girilen bağda o hesabın ve ona bağlı depoların eski listeleri ana
//        distribütörün kaydını taşır, ekranda "seller-changed" görünür ve siparişte kullanılmaz.
//
// NASIL (PowerShell):
//   $env:FU04_TENANT_ID = '<kiracı kimliği>'     # zorunlu
//   $env:FU04_APPLY     = ''                      # boş = KURU çalışma: uymayan listeleri yazar, hiçbir şeyi değiştirmez
//   mongosh "<CRM veritabanı bağlantısı>" scripts/golive/mod0156-fu04-distributor-recompute.js
//   İşletme çıkan listeleri TEK TEK seçer; sonra yalnız onlar yazılır:
//   $env:FU04_LIST_IDS  = '<liste kimliği>,<liste kimliği>'
//   $env:FU04_APPLY     = 'YES'
//
// Yazma koşulları (hepsi birden): liste adıyla seçilmiş · bizim ekibin listesi · yayımlı ya da taslak · kayıtlı distribütör, bağın
// gösterdiği ana distribütör ya da onun üst hesap zincirindeki bir distribütör. Onaydaki liste yalnız raporlanır: iade edilip
// yeniden kaydedilir. Aynı satıcı ve günde yeni distribütörün yayımlı listesi varsa o liste atlanır ve yazılır.
// Çıktı hesap adı ve kodu içerir: işletmede kalır, depoya konmaz.

(function () {
  const env = (typeof process !== 'undefined' && process.env) || {};
  const TENANT = String(env.FU04_TENANT_ID || '').trim().toLowerCase();
  const APPLY = env.FU04_APPLY === 'YES';
  const CHOSEN = String(env.FU04_LIST_IDS || '').split(',').map(s => s.trim().toLowerCase()).filter(s => s.length > 0);
  const GUID = /^[0-9a-f]{8}(-[0-9a-f]{4}){3}-[0-9a-f]{12}$/;
  if (!GUID.test(TENANT)) {
    throw new Error('DUR: FU04_TENANT_ID zorunlu (kiracı kimliği).');
  }

  if (CHOSEN.some(id => !GUID.test(id)) || (APPLY && CHOSEN.length === 0)) {
    throw new Error('DUR: yazmak için FU04_LIST_IDS zorunlu (kuru çalışmadan seçilen liste kimlikleri).');
  }

  // The rule of SellerResolver.cs (the application's only copy); a script cannot call it. Keep the two alike.
  const MAX_STEPS = 10;
  const same = (value, wanted) => String(value || '').trim().toLowerCase() === wanted;
  const isSeller = account => ['distributor', 'wholesaler'].includes(String(account.AccountType || '').trim().toLowerCase());
  // A DateTimeOffset is stored as [local ticks, offset minutes].
  const utcTicks = value => Number(String(value[0])) - Number(String(value[1])) * 600000000;
  const nowTicks = Date.now() * 10000 + 621355968000000000;

  const accounts = new Map();
  for (const account of db.getCollection('accounts').find({ TenantId: TENANT, IsDeleted: false },
    { AccountCode: 1, AccountName: 1, AccountType: 1, ParentAccountId: 1 }).toArray()) {
    if (isSeller(account)) {
      accounts.set(account._id, account);
    }
  }

  // account → the main distributors its active links name
  const links = new Map();
  for (const link of db.getCollection('account_relationships').find({ TenantId: TENANT, IsDeleted: false }).toArray()) {
    const active = same(link.RelationshipType, 'sub-distributor-of') && same(link.Status, 'active')
      && (!link.ValidFrom || utcTicks(link.ValidFrom) <= nowTicks) && (!link.ValidTo || utcTicks(link.ValidTo) > nowTicks);
    if (active) {
      links.set(link.SourceAccountId, (links.get(link.SourceAccountId) || []).concat(link.TargetAccountId));
    }
  }

  // The distributor that sells through the account, or null (a cycle).
  const sellerOf = id => {
    let current = accounts.get(id);
    for (let step = 0; current; step++) {
      const parent = links.has(current._id) ? undefined : accounts.get(current.ParentAccountId);
      if (!parent) {
        return current._id;
      }

      if (step === MAX_STEPS) {
        return null;
      }

      current = parent;
    }

    return null;
  };

  // The main distributors of a linked account and the distributors above them.
  const mainsOf = id => {
    const found = new Set();
    for (const target of links.get(id) || []) {
      let current = accounts.get(target);
      for (let step = 0; current && step <= MAX_STEPS; step++) {
        found.add(current._id);
        current = accounts.get(current.ParentAccountId);
      }
    }

    return found;
  };

  const name = id => {
    const account = accounts.get(id);
    return account ? account.AccountCode + ' ' + account.AccountName : String(id);
  };
  const day = value => Array.isArray(value) ? new Date((utcTicks(value) - 621355968000000000) / 10000).toISOString().slice(0, 10) : '-';

  // The linked accounts and the depots they sell through.
  const affected = Array.from(accounts.keys()).filter(id => links.has(sellerOf(id)));
  const candidates = db.getCollection('commercial_price_lists').find({
    TenantId: TENANT, IsDeleted: false, SellerAccountId: { $in: affected }, EntryOrigin: { $in: ['own-team', null] },
    Status: { $in: ['published', 'draft', 'in_review'] }
  }).toArray().filter(list => list.DistributorAccountId !== sellerOf(list.SellerAccountId));

  print('MOD-0156-FU04 distribütör yeniden hesaplama · ' + (APPLY ? 'YAZMA' : 'KURU ÇALIŞMA') + ' · uymayan liste: ' + candidates.length);
  for (const list of candidates) {
    print(['LİSTE ' + list._id, name(list.SellerAccountId), list.Status, 'başlangıç ' + list.ValidFrom, 'yayım ' + day(list.PublishedAt),
      name(list.DistributorAccountId) + ' -> ' + name(sellerOf(list.SellerAccountId))].join(' · '));
  }

  if (!APPLY) {
    print('KURU ÇALIŞMA: hiçbir şey yazılmadı.');
    return;
  }

  let written = 0;
  for (const id of CHOSEN) {
    const list = candidates.find(c => c._id === id);
    if (!list) {
      print('ATLANDI ' + id + ': uymayan listeler arasında değil');
      continue;
    }

    if (list.Status === 'in_review') {
      print('ATLANDI ' + id + ': onayda; iade edip yeniden kaydedin');
      continue;
    }

    const seller = sellerOf(list.SellerAccountId);
    if (!mainsOf(seller).has(list.DistributorAccountId)) {
      print('ATLANDI ' + id + ': kayıtlı distribütör bağın ana distribütörü değil (başka distribütörden devredilmiş)');
      continue;
    }

    try {
      const result = db.getCollection('commercial_price_lists').updateOne(
        { _id: id, TenantId: TENANT, Version: list.Version, Status: list.Status, DistributorAccountId: list.DistributorAccountId },
        { $set: { DistributorAccountId: seller }, $inc: { Version: 1 } });
      if (result.modifiedCount === 1) {
        written++;
        print('YAZILDI ' + id);
      } else {
        print('ATLANDI ' + id + ': liste bu sırada değişti; yeniden çalıştırın');
      }
    } catch (error) {
      if (error.code !== 11000) {
        throw error;
      }

      print('ATLANDI ' + id + ': aynı satıcı ve günde yeni distribütörün yayımlı listesi var');
    }
  }

  print('yazılan liste: ' + written);
})();
