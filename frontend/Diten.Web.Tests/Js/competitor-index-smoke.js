/* WP-MDM-COMP-UI — smoke of the competitor products records list (index.js) in Node: a fake document, a stub fetch and a
   stub list component that records the createList options. Run by CompetitorProductsWebTests with the script folder as
   argv[2] and the scenario as argv[3]; prints one JSON object.
   Scenarios: manage | readonly
   The fakes answer EXACTLY what the Web proxies answer: a MOD-0048 set is { items: [{ code, label, isActive, sortOrder,
   attributes: { label_<lang> } }] }; the people lookup answers { people: [{ userId, displayName }] } for at most 10 ids and
   400 for a call with neither search nor ids (the proxy's own refusal, CompetitorProductsController.People). */
const dir = process.argv[2];
const scenario = process.argv[3] || 'manage';
const nodes = {};
const mk = (id) => ({
  id, innerHTML: '', textContent: '', value: '', attrs: {}, children: [],
  classList: { s: new Set(), add(...c) { c.forEach((x) => this.s.add(x)); }, remove(...c) { c.forEach((x) => this.s.delete(x)); }, contains(c) { return this.s.has(c); } },
  setAttribute(k, v) { this.attrs[k] = v; }, getAttribute(k) { return this.attrs[k] == null ? null : this.attrs[k]; }, addEventListener() {},
  querySelectorAll() { return []; }
});
const el = (id) => nodes[id] || (nodes[id] = mk(id));
const host = el('cp-list');
Object.assign(host.attrs, {
  'data-api-base': '/api', 'data-base': '/cp', 'data-can-manage': scenario === 'readonly' ? 'false' : 'true',
  'data-can-read-products': 'true', 'data-can-read-usage': scenario === 'readonly' ? 'false' : 'true', 'data-can-read-people': 'true'
});
el('dt-competitorproducts');
const docListeners = {};
global.document = {
  documentElement: { lang: 'tr', dir: 'ltr' },
  getElementById: (id) => (['cp-list', 'dt-competitorproducts', 'filterProduct', 'filterMarket', 'filterReimbursement', 'cp-list-alert'].includes(id) || nodes[id] ? el(id) : null),
  addEventListener: (ev, fn) => { (docListeners[ev] = docListeners[ev] || []).push(fn); }
};
const tick = () => new Promise((r) => setImmediate(r));
const settle = async () => { for (let i = 0; i < 20; i++) { await tick(); } };

const guid = (n) => 'aaaaaaaa-0000-4000-8000-' + String(n).padStart(12, '0');
const PEOPLE = {};
for (let i = 1; i <= 12; i++) { PEOPLE[guid(i)] = 'Kişi ' + i; }
const TUTU = 'bbbbbbbb-0000-4000-8000-00000000000a';
const calls = [];
global.fetch = (url) => {
  calls.push(url);
  const path = url.split('?')[0];
  const q = new URLSearchParams(url.split('?')[1] || '');
  let status = 200, data = null;
  if (path === '/api/products') data = { items: [{ id: TUTU, canonicalCode: 'TUTU', globalProductName: 'TUTUKON' }], pageNumber: 1, pageSize: 100, totalCount: 1 };
  else if (path === '/api/reference-data/market/values') data = { setCode: 'market', items: [
    { code: 'TR', label: 'Türkiye', isActive: true, sortOrder: 1, attributes: null }, { code: 'AE', label: 'UAE', isActive: true, sortOrder: 2, attributes: { label_tr: 'Birleşik Arap Emirlikleri' } },
    { code: 'AZ', label: 'Azerbaijan', isActive: true, sortOrder: 3, attributes: null }] };
  else if (path === '/api/reference-data/mdm-reimbursement-status/values') data = { setCode: 'mdm-reimbursement-status', items: [
    { code: 'reimbursed', label: 'Reimbursed', isActive: true, sortOrder: 1, attributes: { label_tr: 'Geri ödemede' } }] };
  else if (path === '/api/people') {
    const ids = (q.get('ids') || '').split(',').filter(Boolean);
    if (!ids.length && !q.get('search')) { status = 400; data = null; }
    else if (ids.length > 10) { status = 400; }
    else data = { people: ids.filter((id) => PEOPLE[id]).map((id) => ({ userId: id, displayName: PEOPLE[id] })) };
  }
  else if (path === '/api/usage') data = { months: 3, items: (q.get('competitorIds') || '').split(',').map((id, i) => ({ competitorProductId: id, doctorCount: '<5', reportCount: i === 0 ? '61' : '<5' })) };
  else status = 404;
  return Promise.resolve({ ok: status < 400, status, text: () => Promise.resolve(JSON.stringify({ data })) });
};
let created = null;
global.window = {
  document: global.document, location: { href: '' },
  DitenDataTable: { createList: (options) => { created = options; return Promise.resolve({ dt: null }); } },
  L10n: { NewButton: 'Yeni rakip ürün', ViewDetails: 'Ayrıntı', QuickView: 'Ayrıntı', EditButton: 'Düzenle', PricedText: '{0}/{1} fiyatlı', Status_active: 'Aktif', Status_inactive: 'Pasif',
    UserShort: 'kullanıcı {0}', UsageNoAccess: 'Yetki yok', Aka: 'ayrıca:', Form_modified_release_tablet: 'değiştirilmiş salımlı tablet', UnknownProduct: 'Adı bilinmeyen ürün' }
};
global.window.CompetitorCore = require(dir + '/competitor-core.js');
const List = require(dir + '/index.js');

const row = (n, extra) => Object.assign({
  id: 'cccccccc-0000-4000-8000-' + String(n).padStart(12, '0'), name: 'Rakip ' + n, aliases: n === 1 ? ['Eski ad'] : [], company: 'Firma', activeIngredients: ['trimetazidin'],
  formCode: 'modified-release-tablet', strength: '35 mg', competesWithGlobalProductIds: [TUTU], status: n % 2 ? 'active' : 'inactive',
  countryPrices: [{ marketCode: 'TR', boxPrice: 186.3, currencyCode: 'TRY' }], changeLog: [], createdBy: guid(n <= 11 ? n : 1), updatedBy: n <= 11 ? guid(n) : null, // row 12: created by person 1 (on screen once)
  createdAt: '2026-09-01T00:00:00Z', updatedAt: '2026-10-08T09:00:00Z'
}, extra || {});

(async () => {
  const out = { scenario };
  try {
    (docListeners.DOMContentLoaded || []).forEach((fn) => fn());
    await settle();
    out.created = !!created;
    out.dataMode = created.dataMode;
    out.listUrl = created.ajax.url;
    out.exportSpec = created.export;
    out.addNewText = created.toolbar.addNewText;
    out.filterKeys = created.filters.fields.map((f) => f.key);
    out.orderable = created.config.columns.map((c, i) => {
      const def = created.config.columnDefs.find((d) => d.targets === i || (d.targets === -1 && i === created.config.columns.length - 1));
      return { data: c.data, orderable: !(def && def.orderable === false) };
    }).filter((c) => c.orderable).map((c) => c.data);
    out.exportKeys = created.toolbar.exportColumns.map((i) => created.config.columns[i].data);
    out.callsBeforeDraw = calls.slice();

    // the filter's option lists — the list has drawn NO row yet (an unpriced, empty list): the countries are the market set's
    const filled = {};
    await created.filters.loadOptions({ fillSelect: (select, items) => { if (select) { filled[select.id] = items; } } });
    out.marketOptions = filled.filterMarket || [];
    out.productOptions = filled.filterProduct || [];
    out.reimbursementOptions = filled.filterReimbursement || [];

    // a drawn page of 12 rows: 11 different people on screen (the last change's person), 12 ids for the usage read
    const rows = [];
    for (let i = 1; i <= 12; i++) { rows.push(row(i)); }
    const before = calls.length;
    created.onResponse({ data: { items: rows, total: 40, filteredTotal: 12, page: 1, pageSize: 25 } });
    await settle();
    out.drawCalls = calls.slice(before);
    out.peopleCalls = out.drawCalls.filter((u) => u.startsWith('/api/people'));
    // a second draw of the same rows asks nobody again
    const before2 = calls.length;
    created.onResponse({ data: { items: rows, total: 40, filteredTotal: 12 } });
    await settle();
    out.peopleCallsSecondDraw = calls.slice(before2).filter((u) => u.startsWith('/api/people'));

    // the cells (the column renderers as the table calls them)
    const render = (i, r) => {
      const def = created.config.columnDefs.find((d) => d.targets === i || (d.targets === -1 && i === created.config.columns.length - 1));
      const col = created.config.columns[i];
      return def && def.render ? def.render(col.data ? r[col.data] : null, 'display', r) : '';
    };
    out.cells = created.config.columns.map((c, i) => render(i, rows[0]));
    out.inactiveActions = render(created.config.columns.length - 1, rows[1]);
  } catch (e) { out.crash = String(e && e.stack || e); }
  process.stdout.write(JSON.stringify(out));
})();
