/* WP-VW-W4-FIX-n - the hand-written searches on the REAL page scripts in Node: a fake document, timers and search answers
   released by hand. Run by VwW4FixNSearchRaceWebTests with the CRM script folder as argv[2], the scenario as argv[3] and a
   JSON file of the Turkish script texts (the real resx) as argv[4]; prints one JSON object.
   Every scenario asks the same questions of one search box (see raceOf): the text changes -> the rows before are gone at
   once and the "searching" text is there; the LATE answer of an older text draws nothing; only the last one draws; a failed
   answer does not read as "nothing found".
     unplanned / pharmacy  the unplanned visit's target (+ a stale row, a pick, an answer after the pick, the saved id)
     start                 the start dialog and the detail band of a full and of a short visit
     products / extra      "apply products" and the shared extra-product picker
     reportGsku / reportContact   the pharmacy report's two searches
     reps                  the rep of a new evidence exception
     reportAdd             the visit report's "+ unplanned product"
     doctors               Visit Planning: another institution is opened while its doctors are on their way
     saveTwice             the unplanned visit's save: a second save, and a dialog opened again before the answer
     extraTwice            the same for "edit products" of a visit
     accounts / picker     Visit Planning: "My accounts" and the product picker
     claims / path         the claim evidence documents and the knowledge path's add panel
     visitDoctor / visitPharmacy / visitPharmacySample / visitNoAccount   the presentation page: the top line, the note's
                           placeholder, the finish line, the last day and the confirmation card of a doctor and of a pharmacy
     tabletDoctor / tabletPharmacy   the same page on a tablet with a slide and the visit before */
const fs = require('fs');
const dir = process.argv[2];
const scenario = process.argv[3];
const texts = JSON.parse(fs.readFileSync(process.argv[4], 'utf8'));

// ── the fake page ───────────────────────────────────────────────────────────────────────────────────────────
const nodes = {};
const docListeners = {};
const escText = s => String(s == null ? '' : s).replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;');
function mk(id) {
  const n = { id, innerHTML: '', value: '', disabled: false, checked: false, dataset: {}, style: { setProperty() {} }, attrs: {}, className: '', options: [], l: {}, scrollTop: 0, clientHeight: 0, scrollHeight: 1000,
    classList: { s: new Set(), add(...c) { c.forEach(x => this.s.add(x)); }, remove(...c) { c.forEach(x => this.s.delete(x)); }, toggle(c, on) { if (on === undefined ? !this.s.has(c) : on) this.s.add(c); else this.s.delete(c); }, contains(c) { return this.s.has(c); } },
    setAttribute(k, v) { this.attrs[k] = v; }, getAttribute(k) { return this.attrs[k] == null ? null : this.attrs[k]; }, removeAttribute(k) { delete this.attrs[k]; }, hasAttribute(k) { return k in this.attrs; },
    addEventListener(ev, fn) { const before = this.l[ev]; this.l[ev] = before ? function (e) { before.call(this, e); fn.call(this, e); } : fn; }, removeEventListener() {}, dispatchEvent() {},
    closest() { return null; }, querySelector() { return null; }, querySelectorAll() { return []; }, appendChild(c) { return c; }, append() {}, remove() {}, focus() {}, setSelectionRange() {}, contains() { return false; } };
  let text = '';
  Object.defineProperty(n, 'textContent', { get: () => text, set: v => { text = String(v == null ? '' : v); n.innerHTML = escText(text); } });
  return n;
}
const el = id => nodes[id] || (nodes[id] = mk(id));
global.document = { documentElement: { lang: 'tr', dir: 'ltr' }, visibilityState: 'visible', body: mk('body'), title: '', getElementById: el, querySelector: () => null, querySelectorAll: () => [],
  addEventListener: (ev, fn) => { (docListeners[ev] = docListeners[ev] || []).push(fn); }, createElement: () => mk('x') };
const timers = [];
global.setTimeout = fn => timers.push({ fn });
global.clearTimeout = id => { if (id && timers[id - 1]) { timers[id - 1].fn = null; } };
const flush = () => { timers.forEach(t => { const fn = t.fn; t.fn = null; if (fn) { fn(); } }); };
const settle = async () => { for (let i = 0; i < 25; i++) { await new Promise(r => setImmediate(r)); } };

// ── the answers: a search waits in "asked" until the scenario releases it ─────────────────────────────────────
const asked = [];
const calls = [];
const toasts = [];
let isSearch = () => false;
let answerOf = () => null;
const response = (status, body) => ({ ok: status < 300, status, json: () => Promise.resolve(body), text: () => Promise.resolve(JSON.stringify(body)) });
global.fetch = (url, o) => {
  const method = (o && o.method) || 'GET';
  calls.push({ url, method, body: o && typeof o.body === 'string' ? JSON.parse(o.body) : null });
  if (!isSearch(url)) { return Promise.resolve(response(200, answerOf(url, method) || { data: null })); }
  return new Promise(resolve => asked.push({ url, answer: (body, status) => resolve(response(status || 200, body)) }));
};
const hidden = [];
const modal = { getOrCreateInstance: n => ({ show() {}, hide() { hidden.push(n && n.id); } }), getInstance: () => null };
global.window = { document: global.document, innerWidth: 1280, location: { search: '', pathname: '/', href: '', assign() {} }, localStorage: { getItem: () => null, setItem: () => {} }, sessionStorage: { getItem: () => null, setItem: () => {}, removeItem: () => {} },
  addEventListener() {}, showToast: t => toasts.push(t), bootstrap: { Modal: modal, Offcanvas: modal, Tab: modal }, L10n: texts, setTimeout: global.setTimeout, clearTimeout: global.clearTimeout, requestAnimationFrame: fn => fn(), matchMedia: () => ({ matches: false, addEventListener() {} }) };
const page = file => require(dir + '/' + file);
const clickDoc = target => (docListeners.click || []).forEach(fn => fn({ target }));
const at = map => ({ disabled: false, closest: q => { const k = Object.keys(map).find(x => q.split(',').some(p => p.trim() === x)); return k ? map[k] : null; } });
const attr = o => ({ disabled: false, dataset: {}, classList: { contains: () => false }, getAttribute: k => (o[k] == null ? null : o[k]) });

/** The four questions, on one search box. type(text) writes the text; shown() is what the list says; rows(name) an answer. */
async function raceOf(type, shown, rows) {
  const out = {};
  const from = asked.length;
  const go = async text => { type(text); flush(); await settle(); };
  await go('Birinci');
  asked[from].answer(rows('BIRINCI'));
  await settle();
  out.first = shown();
  type('Ikinci');                              // typed, not sent yet
  out.typed = shown();
  flush(); await settle();
  await go('Ucuncu');                          // the second one is still on its way
  out.sent = asked.length - from;
  asked[from + 1].answer(rows('IKINCI')); await settle();
  out.lateBeforeLast = shown();
  asked[from + 2].answer(rows('UCUNCU')); await settle();
  out.last = shown();
  await go('Dorduncu');
  asked[from + 3].answer({ errors: ['x', 'dependency_unavailable'] }, 503); await settle();
  out.failed = shown();
  await go('Besinci');
  asked[from + 4].answer(rows(null)); await settle();
  out.none = shown();
  return out;
}

const scenarios = {};

// ── the Visit Workspace ─────────────────────────────────────────────────────────────────────────────────────
async function workspace(visits) {
  const C = page('VisitWorkspace/workspace-core.js');
  const today = new Date().toISOString().slice(0, 10), monday = C.mondayOf(today);
  Object.assign(el('vw-root').attrs, { 'data-api-base': '/api', 'data-can-manage': 'true', 'data-can-record': 'true', 'data-can-apply': 'true', 'data-can-search-contacts': 'true',
    'data-can-search-pharmacies': 'true', 'data-can-execute': 'true', 'data-can-plan': 'true', 'data-planning-api-base': '/plan' });
  const list = (visits || []).map(v => Object.assign({ plannedDate: today, weekStart: monday, workStatus: 'today', targetType: 'contact', targetId: 't', plannedContent: [], startTime: '10:00', endTime: '10:20' }, v));
  const calendar = { visits: list, weeks: [{ weekStart: monday, weekNumber: 1, state: 'approved' }], days: [0, 1, 2, 3, 4].map(i => ({ date: C.addDays(monday, i), kind: 'working', capacityMinutes: 480, plannedMinutes: 0, freeMinutes: 480 })) };
  answerOf = (url, method) => url.includes('/calendar') ? { data: calendar } : url.includes('/execution/contract') ? { data: { policy: {} } } : method === 'POST' ? { data: 'pv-1' } : null;
  const cal = {};
  window.VisitWorkspaceCore = C;
  window.VisitWorkspaceL10n = texts;
  window.navigator = {};
  window.DitenCalendar = { create: (h, o) => { cal.o = o; return { calendar: { setOption() {}, gotoDate() {} }, setData() {}, date: () => monday }; } };
  window.VisitPlanningTargetsCore = page('VisitPlanning/targets-core.js');
  page('VisitPlanning/format.js');
  page('VisitWorkspace/visit-workspace.js');
  await settle();
  return cal;
}

async function unplanned(pharmacy) {
  await workspace();
  isSearch = url => url.includes(pharmacy ? '/pharmacies/search' : '/contacts/search');
  const box = el('vw-unp-search'), list = el('vw-unp-results'), save = el('vw-unp-save');
  const type = text => { box.value = text; box.l.input(); };
  const row = name => (pharmacy ? { id: 'id-' + name, accountName: name + ' ECZANESI' } : { id: 'id-' + name, displayName: 'DR ' + name });
  const rows = name => ({ data: name ? [row(name)] : [] });
  const click = name => clickDoc(at({ [pharmacy ? '[data-pharmacy]' : '[data-contact]']: attr({ [pharmacy ? 'data-pharmacy' : 'data-contact']: 'id-' + name }) }));
  el('vw-unplanned-open').l.click();
  if (pharmacy) { docListeners.change.forEach(fn => fn({ target: { name: 'vw-unp-type', value: 'pharmacy' } })); }
  const out = await raceOf(type, () => list.innerHTML, rows);

  // a row of the list before (the click reaches the page late): nothing is chosen
  click('UCUNCU');
  out.staleSaveDisabled = save.disabled;
  // two texts on their way, the last one answered and picked, then the older answer arrives
  const from = asked.length;
  type('Abd'); flush(); await settle();
  type('Har'); flush(); await settle();
  asked[from + 1].answer({ data: [row('HARZADIN'), row('HARZEMLI')] }); await settle();
  click('HARZADIN'); await settle();
  out.pickedBox = box.value; out.picked = list.innerHTML; out.pickedSaveDisabled = save.disabled;
  asked[from].answer(rows('BELADA')); await settle();
  out.afterLateBox = box.value; out.afterLate = list.innerHTML;
  save.l.click(); await settle();
  out.savedId = calls.filter(c => c.url.endsWith('/planned-visits/unplanned')).pop().body.targetId;
  // the text changes after a pick: nothing is chosen any more
  type('Harz');
  out.retypedSaveDisabled = save.disabled; out.retyped = list.innerHTML;
  // the type changes while a search is on its way
  flush(); await settle();
  docListeners.change.forEach(fn => fn({ target: { name: 'vw-unp-type', value: pharmacy ? 'contact' : 'pharmacy' } }));
  asked[asked.length - 1].answer(rows('ESKI')); await settle();
  out.otherType = list.innerHTML;
  return out;
}
/** What Bootstrap says when the dialog is closed (its X, Cancel, Escape). */
const close = id => { const fn = el(id).l['hide.bs.modal']; if (fn) { fn({}); } };
scenarios.saveTwice = async () => {
  await workspace();
  const post = url => url.endsWith('/planned-visits/unplanned');
  isSearch = url => url.includes('/contacts/search') || post(url);
  const box = el('vw-unp-search'), save = el('vw-unp-save');
  const pick = async name => {
    box.value = name; box.l.input(); flush(); await settle();
    asked[asked.length - 1].answer({ data: [{ id: 'id-' + name, displayName: 'DR ' + name }] }); await settle();
    clickDoc(at({ '[data-contact]': attr({ 'data-contact': 'id-' + name }) })); await settle();
  };
  const saves = () => asked.filter(a => post(a.url));
  const open = () => el('vw-unplanned-open').l.click();
  const out = {};
  open(); await pick('Bir');
  save.l.click(); await settle();
  out.savingDisabled = save.disabled;
  el('vw-unp-account').l.change({ target: { value: '' } });         // anything that syncs the button while the answer is on its way
  out.savingDisabledAfterSync = save.disabled;
  save.l.click(); await settle();
  out.sent = saves().length;                                        // one visit, one save
  open(); await pick('Iki');                                        // closed and opened again: another visit
  out.newDisabled = save.disabled;
  hidden.length = 0; toasts.length = 0;
  saves()[0].answer({ data: 'pv-1' }); await settle();
  out.hiddenByOld = hidden.slice(); out.toastOfOld = toasts.slice(); out.newBox = box.value;
  save.l.click(); await settle();
  open(); await pick('Uc');
  save.l.click(); await settle();                                   // the third one is on its way when the second is refused
  saves()[1].answer({ errors: ['x', 'validation'] }, 400); await settle();
  out.errorInNew = !el('vw-unp-error').classList.contains('d-none') && !!el('vw-unp-error').textContent; out.toasts = toasts.length;
  out.stillSaving = save.disabled;
  saves()[2].answer({ data: 'pv-3' }); await settle();
  out.hiddenByOwn = hidden.slice();
  open(); await pick('Dort');                                       // closed (not opened again) while the save is on its way
  save.l.click(); await settle();
  close('vw-unplanned-modal'); toasts.length = 0;
  saves()[3].answer({ errors: ['x', 'validation'] }, 400); await settle();
  out.closedToasts = toasts.slice(); out.closedBox = !el('vw-unp-error').classList.contains('d-none');
  open(); await pick('Bes');
  out.reopenedDisabled = save.disabled;
  save.l.click(); await settle();
  close('vw-unplanned-modal'); toasts.length = 0;
  saves()[4].answer({ data: 'pv-5' }); await settle();
  out.closedSaved = toasts.slice();
  return out;
};
scenarios.extraTwice = async () => {
  page('VisitPlanning/format.js');
  window.VisitExtraProductsCore = page('VisitWorkspace/extra-products-core.js');
  el('vw-root').attrs['data-can-edit-products'] = 'true';
  let chips = [];
  window.VisitExtraProducts = { create: o => { chips = o.chips; return { chips: () => chips, set: c => { chips = c; } }; } };
  const visits = ['v1', 'v2', 'v3'].map(id => ({ plannedVisitId: id, workStatus: 'planned', planStatus: 'planned', targetDisplayName: 'DR ' + id }));
  const cal = await workspace(visits);
  isSearch = url => url.endsWith('/extra-products');
  const save = el('vw-xp-save'), box = el('vw-xp-error');
  const open = async id => { cal.o.onEventClick(window.VisitWorkspaceCore.visitKey(visits.find(v => v.plannedVisitId === id))); await settle(); el('vw-detail-edit-products').l.click(); chips = [{ productId: 'p-' + id, role: 'promo', extra: true }]; };
  const out = {};
  await open('v1');
  save.l.click(); await settle();
  out.savingDisabled = save.disabled;
  save.disabled = false; save.l.click(); await settle();
  out.sent = asked.length;
  await open('v2');
  hidden.length = 0; toasts.length = 0;
  asked[0].answer({ data: true }); await settle();
  out.hiddenByOld = hidden.slice(); out.toastOfOld = toasts.length; out.target = el('vw-xp-target').innerHTML;
  save.l.click(); await settle();
  await open('v3');
  save.l.click(); await settle();
  toasts.length = 0;
  asked[1].answer({ errors: ['x', 'validation'] }, 400); await settle();
  out.errorInNew = !box.classList.contains('d-none') && !!box.textContent; out.toastOfRefused = toasts.length; out.stillSaving = save.disabled;
  asked[2].answer({ errors: ['x', 'validation'] }, 400); await settle();
  out.ownError = !box.classList.contains('d-none') && !!box.textContent; out.againEnabled = !save.disabled;
  save.l.click(); await settle();
  asked[3].answer({ data: true }); await settle();
  out.hiddenByOwn = hidden.slice();
  out.bodies = asked.map(a => a.url.split('/')[3]);
  await open('v1');                                                 // closed (not opened again) while the save is on its way
  save.l.click(); await settle();
  close('vw-xp-modal'); toasts.length = 0;
  asked[4].answer({ errors: ['x', 'validation'] }, 400); await settle();
  out.closedToasts = toasts.slice(); out.closedBox = !box.classList.contains('d-none');
  return out;
};
scenarios.unplanned = () => unplanned(false);
scenarios.pharmacy = () => unplanned(true);

scenarios.start = async () => {
  const cal = await workspace([
    { plannedVisitId: 'full', targetDisplayName: 'Dr. Ada Örnek', accountDisplayName: 'Örnek Hastanesi' },
    { plannedVisitId: 'light', visitDepth: 'light', targetType: 'pharmacy', targetDisplayName: 'ÖRNEK ECZANESİ', accountDisplayName: 'ÖRNEK ECZANESİ' },
    { plannedVisitId: 'fullRunning', workStatus: 'in_progress', targetDisplayName: 'Dr. Ada Örnek' }, { plannedVisitId: 'lightRunning', workStatus: 'in_progress', visitDepth: 'light', targetDisplayName: 'Dr. Can Örnek' }]);
  const out = {};
  for (const id of ['fullRunning', 'lightRunning']) { cal.o.onEventClick(id); await settle(); out[id] = el('vw-detail-actions').innerHTML; }
  for (const id of ['full', 'light']) {
    out[id] = { card: cal.o.renderExtras({ id }) };
    cal.o.onEventClick(id); await settle();
    out[id].band = el('vw-detail-band').innerHTML;
    clickDoc(at({ '[data-start]': attr({}) })); await settle();
    out[id].begin = el('vw-e3-begin-label').textContent;
    out[id].icon = el('vw-e3-begin-icon').className;
    out[id].target = el('vw-e3-target').innerHTML;
  }
  return out;
};

const productRows = name => ({ options: name ? [{ productId: 'p-' + name, productName: name }] : [] });
scenarios.products = async () => {
  await workspace();
  isSearch = url => url.startsWith('/plan/products?');
  const box = el('vw-prod-search');
  return raceOf(text => { box.value = text; box.l.input(); }, () => el('vw-prod-results').innerHTML, productRows);
};
scenarios.extra = async () => {
  page('VisitPlanning/format.js');
  window.VisitExtraProductsCore = page('VisitWorkspace/extra-products-core.js');
  page('VisitWorkspace/extra-products.js');
  isSearch = url => url.startsWith('/products?');
  const host = el('host');
  host.querySelector = q => el(q.replace('#', ''));
  const picker = window.VisitExtraProducts.create({ host, L: texts, searchUrl: '/products', unplanned: true, chips: [] });
  const id = (host.innerHTML.match(/id="([^"]+)-search"/) || [])[1];
  const box = el(id + '-search');
  const type = text => { box.value = text; host.l.input({ target: { id: id + '-search' } }); };
  const shown = () => el(id + '-results').innerHTML + el(id + '-note').textContent;
  const out = await raceOf(type, shown, productRows);
  type('Eski'); flush(); await settle();
  picker.set([], true); // the dialog opens again while the search is on its way
  asked[asked.length - 1].answer(productRows('ESKI')); await settle();
  out.reopened = shown();
  return out;
};

// ── the pharmacy report ─────────────────────────────────────────────────────────────────────────────────────
async function pharmacyReport(kind) {
  Object.assign(el('ph-root').attrs, { 'data-api-base': '/api', 'data-planned-visit-id': 'PV1', 'data-can-record': 'true', 'data-can-amend': 'true', 'data-can-read-gskus': 'true', 'data-can-read-contacts': 'true' });
  const empty = { stock: [], shelf: null, sales: [], competitors: [], noCompetitor: false, recommendation: null, training: null };
  answerOf = url => url === '/api/PV1/prefill' ? { data: { plannedVisitId: 'PV1', reportKind: 'pharmacy', accountId: 'A1', version: 0, executionStatus: 'finished', body: { general: { visitKindCode: 'in_person', coVisitorUserIds: [] }, productSections: [], pharmacy: empty, safety: {} }, competitors: [], optionSets: {} } }
    : url.startsWith('/api/lookups/') ? { data: [] } : null;
  page('VisitPlanning/format.js');
  window.PharmacyReportL10n = texts;
  window.ReportPharmacyCore = page('PharmacyReport/report-pharmacy-core.js');
  page('PharmacyReport/pharmacy-report.js');
  await settle();
  const gsku = kind === 'gsku';
  await window.PharmacyReportPage.goStep(gsku ? 'stock' : 'market'); await settle();
  isSearch = url => url.startsWith(gsku ? '/api/lookups/gskus?q=' : '/api/lookups/contacts?q=');
  const input = el(gsku ? 'ph-gsku-q' : 'ph-contact-q'), results = el(gsku ? 'ph-gsku-results' : 'ph-contact-results'), step = el(gsku ? 'ph-stock' : 'ph-market');
  // the step is drawn again by an answer: its results box is new then
  let html = step.innerHTML;
  const part = () => (html.match(new RegExp('id="' + results.id + '">([\\s\\S]*?)</div></div>')) || [])[1] || '';
  Object.defineProperty(step, 'innerHTML', { get: () => html, set: v => { html = v; results.innerHTML = part(); } });
  const type = text => { input.value = text; const box = { value: text, getAttribute: k => (k === 'data-act' ? kind + '-q' : null) }; el('ph-root').l.input({ target: { closest: () => box } }); };
  const rows = name => ({ data: !name ? [] : [gsku ? { id: 'g-' + name, code: name, productId: 'p1', productName: name } : { id: 'c-' + name, name }] });
  const out = await raceOf(type, () => results.innerHTML, rows);
  out.box = input.value;
  type('Son '); flush(); await settle();
  asked[asked.length - 1].answer(rows('SON')); await settle();
  out.boxAsTyped = input.value;
  return out;
}
scenarios.reportGsku = () => pharmacyReport('gsku');
scenarios.reportContact = () => pharmacyReport('contact');

// ── the evidence settings: the rep of a new exception ─────────────────────────────────────────────────────────
scenarios.reps = async () => {
  Object.assign(el('ve-root').attrs, { 'data-api-base': '/api', 'data-me': 'me', 'data-can-manage-policy': 'true', 'data-can-read-exceptions': 'true', 'data-can-manage-exceptions': 'true' });
  answerOf = url => url.startsWith('/api/policy/reps') ? { data: [{ resourceId: 'rep-0', displayName: 'ILK' }] } : null;
  page('VisitPlanning/format.js');
  window.VisitEvidenceCore = page('VisitEvidenceSettings/evidence-core.js');
  window.VisitEvidenceSettingsL10n = texts;
  page('VisitEvidenceSettings/visit-evidence-settings.js');
  await settle();
  window.VisitEvidenceSettingsPage.openNew(); await settle();
  isSearch = url => url.startsWith('/api/policy/reps?q=');
  const select = el('ve-nx-rep');
  const type = text => el('ve-nx-rep-search').l.input({ target: { value: text } });
  const rows = name => ({ data: name ? [{ resourceId: 'rep-' + name, displayName: name }] : [] });
  const out = await raceOf(type, () => select.innerHTML, rows);
  type('Ayse'); flush(); await settle();
  asked[asked.length - 1].answer(rows('AYSE')); await settle();
  select.l.change({ target: { value: 'rep-AYSE' } }); await settle();
  type('Baska');                                                                // the chosen rep stays listed and selected ...
  out.pickedWhileSearching = select.innerHTML;
  flush(); await settle();
  asked[asked.length - 1].answer(rows('BASKA')); await settle();                // ... also when the answer does not carry it
  out.pickedAfterAnswer = select.innerHTML;
  return out;
};

// ── the visit report: "+ unplanned product" ───────────────────────────────────────────────────────────────────
scenarios.reportAdd = async () => {
  Object.assign(el('vr-root').attrs, { 'data-api-base': '/api', 'data-workspace-url': '/ws', 'data-planned-visit-id': 'pv1', 'data-can-record': 'true', 'data-can-read-visit': 'true', 'data-can-pick-products': 'true' });
  answerOf = url => url.startsWith('/api/prefill/') ? { data: { plannedVisitId: 'pv1', reportKind: 'doctor', contactId: 'c1', version: 0, executionStatus: 'finished', body: { general: { visitKindCode: 'in_person', coVisitorUserIds: [] }, productSections: [], doctor: {}, safety: {}, followUp: {} }, potentials: [], indicationRows: [], competitors: [], optionSets: {} } }
    : url === '/api/visits/pv1' ? { data: { targetDisplayName: 'Dr. Ada Örnek', plannedDate: '2026-10-15', contentItems: [] } } : null;
  page('VisitPlanning/format.js');
  window.VisitReportCore = window.ReportCore = page('VisitReport/report-core.js');
  window.VisitReportL10n = texts;
  page('VisitReport/visit-report.js');
  await settle();
  isSearch = url => url.startsWith('/api/products?search=');
  const type = text => { const box = { value: text, tagName: 'INPUT', getAttribute: k => (k === 'data-local' ? 'addSearch' : null) }; box.closest = () => box; el('vr-root').l.input({ target: box }); };
  return raceOf(type, () => el('vr-add-results').innerHTML, name => ({ data: { items: name ? [{ id: 'p-' + name, globalProductName: name }] : [] } }));
};

// ── Visit Planning ──────────────────────────────────────────────────────────────────────────────────────────
function planning() {
  Object.assign(el('visit-planning-details').dataset, { sessionId: 's1', canGenerate: 'true', canApply: 'true', readOnly: 'false' });
  page('VisitPlanning/format.js');
  window.VisitPlanningTargetsCore = page('VisitPlanning/targets-core.js');
}
scenarios.accounts = async () => {
  planning();
  global.URLSearchParams = URLSearchParams;
  answerOf = url => url.includes('/my-accounts') ? { data: { items: [], totalCount: 0 } } : { data: {} };
  page('VisitPlanning/details.js');
  await settle(); flush(); await settle();
  isSearch = url => url.includes('/my-accounts?search=');
  const box = el('vp-acc-search');
  return raceOf(text => { box.value = text; box.l.input.call(box); }, () => el('vp-acc-list').innerHTML,
    name => ({ data: { items: name ? [{ accountId: 'a-' + name, accountName: name, accountType: 'clinic' }] : [], totalCount: name ? 1 : 0 } }));
};
// two institutions of "My accounts" with a doctor each; the doctor reads wait for the scenario
async function institutions() {
  planning();
  global.URLSearchParams = URLSearchParams;
  window.VisitPlanningPage = { state: { weekStart: '2026-10-12', preview: null }, on() {}, emit() {}, request() {}, setSession() {}, setPreview() {}, isLegacy: () => false, weekStatus: () => 'draft', week: () => null, actionsFor: () => [] };
  answerOf = url => url.includes('/my-accounts?') ? { data: { items: ['A', 'B'].map(x => ({ accountId: x, accountName: 'KURUM ' + x, accountType: 'clinic' })), totalCount: 2 } }
    : /\/sessions\/s1$/.test(url) ? { data: { planningSessionId: 's1', version: 3, status: 'draft', cyclePeriodId: 'p', resourceId: 'r', selectedAccountIds: [], selectedContacts: [], selectedPharmacyIds: [] } } : { data: {} };
  page('VisitPlanning/details.js');
  await settle(); flush(); await settle();
  isSearch = url => /\/my-accounts\/[AB]\/doctors|\/accounts\/[AB]\/related-accounts/.test(url);
  return {
    table: () => el('vp-doc-tbody').innerHTML,
    open: async id => { el('vp-acc-list').l.click({ target: { closest: () => ({ dataset: { id } }) } }); await settle(); },
    pharmacies: async (id, n) => {
      asked.filter(x => x.url.includes('/accounts/' + id + '/related-accounts')).forEach(a => a.answer({ data: { items: Array.from({ length: n }, (_, i) => ({ relatedAccountId: 'ph-' + id + i, relatedAccountName: 'ECZANE ' + id + i, relatedAccountType: 'pharmacy' })) } })); await settle();
    },
    quick: async q => { el('vp-quick-filters').l.click({ target: { closest: () => ({ dataset: { quick: q } }) } }); await settle(); },
    answer: async (id, n) => {
      asked.filter(a => !a.done && a.url.includes('/my-accounts/' + id + '/doctors')).forEach(a => {
        a.done = true;
        a.answer({ data: { items: Array.from({ length: n }, (_, i) => ({ contactId: 'doc-' + id + i, displayName: 'DR ' + id + i, accountContactLinkId: 'link-' + id + i, status: { dueThisWeek: true } })), totalCount: n } });
      });
      await settle();
    }
  };
}
scenarios.doctors = async () => {
  const p = await institutions();
  const tick = cid => { const cb = { dataset: { cid }, checked: true, closest: () => cb }; el('dt-vp-contacts').l.change({ target: cb }); return cb.checked; };
  const out = {};
  await p.open('A');
  out.waiting = el('vp-contacts-hint').textContent;
  const all = () => el('vp-select-all-doctors').l.click.call(el('vp-select-all-doctors'));
  const save = async () => { el('vp-save-targets').l.click.call(el('vp-save-targets')); await settle(); return calls.filter(c => c.method === 'PUT').pop(); };
  all();                                                            // "select all" while nothing has come yet
  const early = await save();
  out.earlySaved = early ? { accounts: early.body.selectedAccountIds, contacts: early.body.selectedContacts.length } : null;
  await p.answer('A', 1);
  out.first = p.table();
  await p.open('B');
  out.opening = p.table(); out.hint = el('vp-contacts-hint').textContent; out.count = el('vp-doctors-count').textContent;
  out.staleTicked = tick('doc-A0');                                 // the click of a row that has just gone
  await p.answer('B', 1);
  out.second = p.table(); out.ownTicked = tick('doc-B0');
  el('vp-save-targets').l.click.call(el('vp-save-targets')); await settle();
  const put = calls.filter(c => c.method === 'PUT').pop();
  out.saved = put ? put.body.selectedContacts.map(c => c.accountId + '|' + c.contactId + '|' + c.accountContactLinkId) : null;
  all();
  const late = await save();
  out.allSaved = { accounts: late.body.selectedAccountIds, contacts: late.body.selectedContacts.map(c => c.contactId) };
  await p.open('A'); await p.answer('A', 0);                        // known already: at once
  out.back = p.table(); out.backHint = el('vp-contacts-hint').textContent;
  return out;
};
// two institutions opened one after the other; the first one's answer comes last
scenarios.doctorsLate = async () => {
  const p = await institutions();
  await p.open('A'); await p.open('B');
  await p.answer('B', 1); await p.answer('A', 5);
  const out = { table: p.table(), count: el('vp-doctors-count').textContent };
  await p.pharmacies('B', 1); await p.pharmacies('A', 4);
  out.pharmacies = el('vp-pharmacies').innerHTML; out.pharmacyCount = el('vp-pharm-count').textContent;
  await p.quick('never'); await p.quick('due');                     // back before "never" has answered
  await p.answer('B', 3);
  out.afterQuick = p.table();
  return out;
};
scenarios.picker = async () => {
  planning();
  const on = {};
  window.VisitPlanningPage = { state: { session: { selectedContacts: [] }, preview: null, weekStart: '2026-10-12' }, on: (e, fn) => { (on[e] = on[e] || []).push(fn); }, emit() {}, request() {}, isLegacy: () => false, weekStatus: () => 'draft', actionsFor: () => [] };
  page('VisitPlanning/targets.js');
  on['targets:selection'].forEach(fn => fn({ doctors: [{ contactId: 'c1', name: 'Dr. Ada Örnek' }] }));
  isSearch = url => url.includes('/products?');
  on['request:pick-products'].forEach(fn => fn({ contactId: 'c1', accountId: 'a1', name: 'Dr. Ada Örnek' }));
  await settle();
  const opened = asked.length; // the picker reads the first page when it opens: that answer comes last below
  const box = el('vp-dp-search');
  const out = await raceOf(text => { box.value = text; box.l.input.call(box); }, () => el('vp-dp-results').innerHTML, productRows);
  out.opened = opened;
  return out;
};

// ── the claim evidence documents, the knowledge path's add panel ───────────────────────────────────────────────
scenarios.claims = async () => {
  el('claim-form-l10n').textContent = JSON.stringify(texts);
  page('Claims/claim-evidence.js');
  const evidence = window.ClaimEvidence.create({ linkUrl: () => '/x', source: () => ({ text: 'Örnek metin', languageCode: 'tr' }) });
  answerOf = url => ({ data: [] });
  await evidence.open(); await settle();
  isSearch = url => url.includes('document-options');
  const box = el('evSearch');
  const type = text => { box.value = text; box.l.input(); };
  const rows = name => ({ data: name ? [{ documentId: 'd-' + name, title: name, kind: 'controlled', currentVersionId: 'v1' }] : [] });
  const out = await raceOf(type, () => el('evDocList').innerHTML + el('evAlert').textContent, rows);
  type('Belge'); flush(); await settle();
  asked[asked.length - 1].answer(rows('BELGE')); await settle();
  const doc = { disabled: false, dataset: { index: '0' } };
  clickDoc(at({ '.js-ev-doc': doc }));
  out.nextAfterPick = el('evNext').disabled;
  type('Belge 2');                             // the chosen document is no longer on the screen
  out.nextAfterTyping = el('evNext').disabled;
  return out;
};
scenarios.path = async () => {
  el('kpStudioRoot').dataset.pathId = 'p1';
  const get = url => fetch('/CRM/KnowledgePaths/api' + url).then(async r => { const b = await r.json(); if (!r.ok) { throw new Error('failed'); } return b; });
  window.KpStudio = { t: k => texts[k] || k, esc: escText, api: { get, post: get, put: get }, showAlert: (n, e) => { n.textContent = e.message; }, hideAlert: n => { n.textContent = ''; }, storage: { get: () => '1', set: () => {} } };
  const branch = { code: 'b1', name: 'Dal', steps: [{ chainStepId: 's1', name: 'Adım', items: [] }], slots: [{ chainStepId: 's1', name: 'Adım', items: [] }] };
  answerOf = url => url.includes('/studio/paths/') ? { data: { pathId: 'p1', canEdit: true, status: 'draft', branches: [branch], context: null } } : { data: [], options: [] };
  page('KnowledgePaths/workspace.js');
  await settle();
  clickDoc(at({ '.js-add': { dataset: { branch: 'b1', step: 's1' } } })); await settle();
  el('kpAddTabContent').dataset.kind = 'content'; el('kpAddTabClaim').dataset.kind = 'claim';
  el('kpAddTabClaim').l.click(); await settle();
  isSearch = url => url.includes('/lookups/path-claims');
  const box = el('kpAddSearch');
  return raceOf(text => { box.value = text; box.l.input(); }, () => el('kpAddList').innerHTML + el('kpAddAlert').textContent,
    name => ({ options: name ? [{ claimId: 'c-' + name, code: name, name, usable: true, addable: true }] : [] }));
};

// ── the presentation page: whose name, whose confirmation ─────────────────────────────────────────────────────
async function presentation(visit, sample, tablet) {
  if (tablet) { window.innerWidth = 1000; }
  const slides = tablet ? [{ index: 0, productId: 'p1', productName: 'ÜRÜN', stepId: 's1', title: 'Başlık', role: 'promo', firstOfProduct: true, bullets: [], references: [], objections: [], presentation: {} }] : [];
  Object.assign(el('vp-root').attrs, { 'data-api-base': '/api', 'data-workspace-url': '/ws', 'data-report-url': '/report', 'data-planned-visit-id': 'pv1', 'data-phase': 'run', 'data-can-record': 'true', 'data-can-read-visit': 'true' });
  const execution = { id: 'ex1', plannedVisitId: 'pv1', status: 'started', kind: 'in_person', startedAt: '2026-10-15T09:00:00Z', productTimings: [], slideTimings: [], personalNotes: [], coVisitors: [], signature: { present: false }, flags: [], reportDeadline: visit.noDeadline ? null : '2026-10-17T23:59:59Z',
    marks: sample ? [{ productId: 'p1', interest: null, flags: ['sample_request'] }] : [] };
  const finished = Object.assign({}, execution, { status: 'finished', finishedAt: '2026-10-15T09:05:00Z', durationSeconds: 300 });
  let done = false;
  answerOf = url => ({ data: url.endsWith('/brief') ? (tablet ? { lastVisitDate: '2026-09-10' } : null) : url.startsWith('/api/presentation/') ? { plannedVisitId: 'pv1', visitDepth: 'full', slides, objectionCategories: [], warnings: [] }
    : url === '/api/execution/contract' ? { policy: { doctorConfirmation: true } } : url === '/api/visits/pv1' ? Object.assign({ plannedVisitId: 'pv1', planStatus: 'confirmed', source: 'unplanned', contentItems: [] }, visit)
    : url.endsWith('/finish') || done ? (done = true, finished) : url.includes('/execution/') ? execution : null });
  window.setInterval = () => 1;
  page('VisitPlanning/format.js');
  window.VisitPresentationCore = page('VisitPresentation/presentation-core.js');
  window.VisitPresentationL10n = texts;
  page('VisitPresentation/visit-presentation.js');
  await settle();
  const click = (act, more) => el('vp-root').l.click({ target: at({ '[data-act]': attr(Object.assign({ 'data-act': act }, more)) }) });
  const before = { rep: el('vp-rep').innerHTML, hint: el('vp-doc-hint').textContent, area: el('vp-doc').getAttribute('aria-label') };
  click('tab', { 'data-tab': 'note' });
  const out = { before, line: el('vp-visit-line').textContent, note: (el('vp-rep').innerHTML.match(/id="vp-visit-note"[^>]*placeholder="([^"]*)"/) || [])[1] };
  click('finish'); click('confirm-yes'); await settle();
  out.summary = el('vp-summary').innerHTML;
  return out;
}
const pharmacy = { targetType: 'pharmacy', targetDisplayName: 'ÖRNEK ECZANESİ', accountDisplayName: 'ÖRNEK ECZANESİ' };
scenarios.visitDoctor = () => presentation({ targetType: 'contact', targetDisplayName: 'Dr. Ada Örnek', accountDisplayName: 'Örnek Hastanesi' });
scenarios.visitPharmacy = () => presentation(pharmacy);
scenarios.visitPharmacySample = () => presentation(pharmacy, true);
scenarios.tabletDoctor = () => presentation({ targetType: 'contact', targetDisplayName: 'Dr. Ada Örnek', accountDisplayName: null }, false, true);
scenarios.tabletPharmacy = () => presentation(pharmacy, false, true);
scenarios.visitNoDeadline = () => presentation(Object.assign({ noDeadline: true }, pharmacy));
scenarios.visitNoAccount = () => presentation({ targetType: 'contact', targetDisplayName: 'Dr. Ada Örnek', accountDisplayName: null });

scenarios[scenario]().then(out => process.stdout.write(JSON.stringify(Object.assign({ scenario }, out))))
  .catch(e => { process.stdout.write(JSON.stringify({ scenario, crash: String((e && e.stack) || e) })); });
