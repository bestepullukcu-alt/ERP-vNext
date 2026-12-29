/* WP-VW-W4-FIX-e - DOM smoke of visit-presentation.js in Node (the REAL page script): a fake document, a stub fetch and
   controlled timers. Run by VwW4FixEWebTests with the CRM script folder as argv[2] and the scenario as argv[3]:
     empty       - an unplanned visit started without products: no preview / navigation / strip / Marks tab; "+ add product"
     emptyDraft  - the same, but the visit is a draft-week visit: no "+ add product"
     add         - a running visit with one plan product: "+ add product" -> PUT extra-products -> the re-read; the timers,
                   marks and notes stay, the rep moves to the new (extra) product, the capture carries both products
     light       - WP-VW-W4-FIX-g: a short visit with one product: the short mode (no slide, preview, navigation, strip, Marks),
                   an empty capture, then "open the presentation" -> today's page and today's capture
     lightFinish - the short visit finished without the presentation: an empty finish body, today's summary
     lightResumed- a short visit whose execution already carries presented seconds: the page goes on with the presentation
     lightMarked - the same with only a mark (no second presented)
   Prints one JSON object. The shared picker (extra-products.js) is a stub here: its DOM is not under test, the page flow is. */
const dir = process.argv[2];
const scenario = process.argv[3] || 'empty';
const nodes = {};
Date.now = () => Date.parse('2026-10-15T09:05:00Z');
const listeners = { doc: {}, root: {}, win: {} };
const mk = id => ({
  id, innerHTML: '', textContent: '', value: '', checked: false, disabled: false, dataset: {}, style: {}, attrs: {}, options: [],
  classList: { s: new Set(), add(...c) { c.forEach(x => this.s.add(x)); }, remove(...c) { c.forEach(x => this.s.delete(x)); }, toggle(c, on) { if (on === undefined ? !this.s.has(c) : on) this.s.add(c); else this.s.delete(c); }, contains(c) { return this.s.has(c); } },
  setAttribute(k, v) { this.attrs[k] = v; }, getAttribute(k) { return this.attrs[k] == null ? null : this.attrs[k]; },
  addEventListener(ev, fn) { (this.l = this.l || {})[ev] = fn; }, closest() { return null; }
});
const el = id => nodes[id] || (nodes[id] = mk(id));
const root = el('vp-root');
Object.assign(root.attrs, {
  'data-api-base': '/api', 'data-workspace-url': '/ws', 'data-report-url': '/report', 'data-planned-visit-id': 'pv1', 'data-phase': 'run',
  'data-can-record': 'true', 'data-can-read-visit': 'true', 'data-can-pick-people': 'false', 'data-can-add-products': 'true',
  'data-extra-products-url': '/CRM/VisitWorkspace/api/planned-visits', 'data-products-url': '/CRM/VisitPlanning/api/products',
  'data-product-content-url': '/CRM/VisitPlanning/api/product-content'
});
root.addEventListener = (ev, fn) => { listeners.root[ev] = fn; };
global.document = {
  documentElement: { lang: 'tr', dir: 'ltr' }, visibilityState: 'visible', getElementById: el,
  addEventListener: (ev, fn) => { listeners.doc[ev] = fn; }, createElement: () => mk('x')
};
const timeouts = [];
let intervalFn = null;
global.setTimeout = (fn, ms) => { timeouts.push({ fn, ms }); return timeouts.length; };
global.clearTimeout = id => { if (id && timeouts[id - 1]) { timeouts[id - 1].fn = null; } };
const flush = () => { const run = timeouts.splice(0); run.forEach(t => t.fn && t.fn()); };
const tick = () => new Promise(r => setImmediate(r));
const settle = async () => { for (let i = 0; i < 10; i++) { await tick(); } };

const A = 'aaaaaaaa-0000-0000-0000-00000000000a', B = 'bbbbbbbb-0000-0000-0000-00000000000b';
const slideA = { index: 0, productId: A, productCode: 'TUTU', productName: 'Tutukon', role: 'promo', stepId: 's1', contentId: 'c1', title: 'Gece idrarı',
  subtitle: null, bullets: [], references: [], asset: { kind: 'none', url: null }, presentation: { targetSeconds: 60 }, objections: [], kind: 'content', source: 'play' };
const slideB = { index: 1, productId: B, productCode: 'ALM', productName: 'Almiba', role: 'non-promo', stepId: '00000000-0000-0000-0000-000000000000', contentId: '00000000-0000-0000-0000-000000000000',
  title: 'Almiba', subtitle: null, bullets: [], references: [], asset: { kind: 'none', url: null }, presentation: {}, objections: [], kind: 'product', noContentReason: 'no_approved_content', source: 'rep-extra' };
const lightVisit = scenario.indexOf('light') === 0; // WP-VW-W4-FIX-g
const timed = scenario === 'add' || scenario === 'lightResumed';
let added = false; // after the PUT the read carries the extra product at the end
const presentation = () => ({ plannedVisitId: 'pv1', visitDepth: lightVisit ? 'light' : 'full', slides: lightVisit ? [slideA] : scenario === 'add' ? (added ? [slideA, slideB] : [slideA]) : [], objectionCategories: [], warnings: [] });
const itemA = { productId: A, productCode: 'TUTU', productName: 'Tutukon', role: 'promo', source: 'play', order: 0 };
const itemB = { productId: B, productCode: 'ALM', productName: 'Almiba', role: 'non-promo', source: 'rep-extra', order: 1 };
const visit = () => ({
  plannedVisitId: 'pv1', targetDisplayName: 'Dr. Ayşe Kaya', accountDisplayName: '', source: scenario === 'add' ? 'approved' : 'unplanned',
  planStatus: scenario === 'emptyDraft' ? 'draft' : 'confirmed', isDraft: scenario === 'emptyDraft', isCancelled: false, isArchived: false, version: added ? 4 : 3,
  workStatus: 'in_progress', contentItems: lightVisit ? [Object.assign({}, itemA, { source: 'rep-extra' })] : scenario === 'add' ? (added ? [itemA, itemB] : [itemA]) : []
});
const started = {
  id: 'ex1', plannedVisitId: 'pv1', status: 'started', kind: 'in_person', startedAt: '2026-10-15T09:00:00Z',
  productTimings: timed ? [{ productId: A, seconds: 40 }] : [], slideTimings: timed ? [{ productId: A, stepId: 's1', seconds: 40 }] : [],
  marks: scenario === 'add' || scenario === 'lightMarked' ? [{ productId: A, interest: 'interested', flags: ['question'], objectionCategory: null }] : [],
  note: 'Ziyaret notu', personalNotes: scenario === 'add' ? [{ productId: A, text: 'kendi notum' }] : [], coVisitors: [], signature: { present: false }, flags: []
};
const calls = [];
global.fetch = (url, o) => {
  const method = (o && o.method) || 'GET';
  calls.push({ url, method, body: o && o.body });
  let data = null;
  if (url.startsWith('/api/presentation/')) data = presentation();
  else if (url === '/api/execution/by-plan/pv1') data = started;
  else if (url.endsWith('/brief')) data = null;
  else if (url === '/api/execution/contract') data = { policy: {} };
  else if (url === '/api/visits/pv1') data = visit();
  else if (url.endsWith('/capture')) data = started;
  else if (url.endsWith('/finish')) data = Object.assign({}, started, { status: 'finished', finishedAt: '2026-10-15T09:05:00Z', durationSeconds: 300 });
  else if (url === '/CRM/VisitWorkspace/api/planned-visits/pv1/extra-products' && method === 'PUT') { added = true; data = { plannedVisitId: 'pv1', version: 4, contentItems: [itemA, itemB] }; }
  return Promise.resolve({ ok: true, status: 200, text: () => Promise.resolve(JSON.stringify({ data })) });
};
const pickers = [];
global.window = {
  document: global.document, innerWidth: 1440, location: { href: '' },
  addEventListener: (ev, fn) => { listeners.win[ev] = fn; }, setInterval: fn => { intervalFn = fn; return 1; }, showToast: () => {}
};
global.window.VisitExtraProductsCore = require(dir + '/VisitWorkspace/extra-products-core.js');
// the picker stub: the page's chips + whatever the "rep" picks (the shared rules add it)
global.window.VisitExtraProducts = {
  create: o => {
    const p = { options: o, chips: o.chips.slice(), pick(product) { this.chips = global.window.VisitExtraProductsCore.addChip(this.chips, product, o.unplanned).chips; if (o.onChange) { o.onChange(this.chips); } } };
    pickers.push(p);
    return { chips: () => p.chips.slice(), set: () => {} };
  }
};
global.window.VisitPresentationCore = require(dir + '/VisitPresentation/presentation-core.js');
global.window.VisitPresentationL10n = {
  NoSlides: 'Bu ziyarette sunulacak onaylı içerik yok.', TabNotes: 'Notlar', TabMarks: 'İşaretler', TabNote: 'Not al', FinishVisit: 'Ziyareti bitir',
  PrevSlide: 'Geri', NextSlide: 'İleri', SkipProduct: 'Ürün atla', AddProduct: 'Ürün ekle', AddProductTitle: 'Ziyarete ürün ekle', AddProductSave: 'Ekle',
  LightVisitText: 'Kısa ziyaret — sunum zorunlu değil.', OpenPresentation: 'Sunumu aç', SummaryTitle: 'Ziyaret bitti', EnterReport: 'Rapor gir',
  CancelButton: 'Vazgeç', XpExtra: 'ekstra', TotalLabel: 'Toplam {0}', RolePromo: 'Tanıtım', RoleReminder: 'Hatırlatma', LiveChip: 'Devam ediyor · {0}'
};
require(dir + '/VisitPresentation/visit-presentation.js');

const click = (act, attrs) => listeners.root.click({ target: { closest: q => (q === '[data-act]' ? { getAttribute: k => (k === 'data-act' ? act : (attrs || {})[k]) } : null) } });
const puts = suffix => calls.filter(c => c.method === 'PUT' && c.url.endsWith(suffix));

(async () => {
  await settle();
  const out = { scenario };
  out.rep = el('vp-rep').innerHTML;
  out.slide = el('vp-slide').innerHTML;
  if (scenario === 'empty' || scenario === 'emptyDraft') {
    // the rep types the visit note → the page's own debounced capture: no product, no slide, no mark
    listeners.root.input({ target: { value: 'Ürünsüz ziyaret notu', getAttribute: k => (k === 'data-field' ? 'note' : null) } });
    flush();
    await settle();
    const cap = puts('/capture').pop();
    out.captureBody = cap ? JSON.parse(cap.body) : null;
    process.stdout.write(JSON.stringify(out));
    return;
  }
  if (lightVisit) {
    const note = text => listeners.root.input({ target: { value: text, getAttribute: k => (k === 'data-field' ? 'note' : null) } });
    out.shortClass = root.classList.contains('vp-short');
    intervalFn(); intervalFn(); // two visible seconds: nothing is presented, nothing is counted
    note('Uğradım');
    flush();
    await settle();
    out.captureBody = JSON.parse(puts('/capture').pop().body);
    if (scenario === 'lightFinish') {
      click('finish');
      click('confirm-yes');
      await settle();
      const fin = calls.filter(c => c.method === 'POST' && c.url.endsWith('/finish'))[0];
      out.finishBody = fin ? JSON.parse(fin.body) : null;
      out.summary = el('vp-summary').innerHTML;
      out.shortClassAfter = root.classList.contains('vp-short');
    } else if (scenario === 'light') {
      click('open-presentation');
      out.repOpened = el('vp-rep').innerHTML;
      out.slideOpened = el('vp-slide').innerHTML;
      out.shortClassAfter = root.classList.contains('vp-short');
      intervalFn(); intervalFn(); intervalFn();
      note('Uğradım, sundum');
      flush();
      await settle();
      out.captureOpened = JSON.parse(puts('/capture').pop().body);
    }
    process.stdout.write(JSON.stringify(out));
    return;
  }
  // ── add: two visible seconds on A, then "+ add product" → Almiba (no content) → Add ──
  intervalFn(); intervalFn();
  out.totalBefore = el('vp-total').textContent;
  click('add-product');
  out.addOpen = !el('vp-add').classList.contains('d-none');
  out.pickerChips = pickers.length ? pickers[0].options.chips.map(c => ({ productId: c.productId, locked: c.locked, extra: c.extra })) : null;
  out.pickerUnplanned = pickers.length ? pickers[0].options.unplanned : null;
  pickers[0].pick({ productId: B, productName: 'Almiba' });
  click('add-save');
  await settle();
  const put = puts('/extra-products')[0];
  out.putUrl = put ? put.url : null;
  out.putBody = put ? JSON.parse(put.body) : null;
  out.addClosed = el('vp-add').classList.contains('d-none');
  out.slideNo = el('vp-slide-no').textContent;
  out.slideAfter = el('vp-slide').innerHTML;
  out.repAfter = el('vp-rep').innerHTML;
  out.totalAfter = el('vp-total').textContent;
  out.rereads = calls.filter(c => c.url.startsWith('/api/presentation/')).length;
  flush(); // the debounced capture after the re-read
  await settle();
  const cap = puts('/capture').pop();
  out.captureBody = cap ? JSON.parse(cap.body) : null;
  process.stdout.write(JSON.stringify(out));
})().catch(e => { console.error(e); process.exit(1); });
