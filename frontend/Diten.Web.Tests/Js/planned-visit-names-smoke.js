/* WP-VW-W4-FIX-m - the REAL planned-visit scripts (index.l10n.js, diten-people-search.js, form.js, index.js) in Node on a
   page built from the HTML the REAL views rendered. Run by VwW4FixMPlannedVisitNamesWebTests: argv[2] = wwwroot/assets/js,
   argv[3] = scenario, stdin = { html, answers, people }. Prints one JSON object of snapshots: what the page shows, what it
   asked for, and what the form would post. */
const path = require('path');
const js = p => path.join(process.argv[2], p);
let input;
['log', 'info', 'warn', 'error', 'debug'].forEach(k => { console[k] = () => {}; });
const ENT = { lt: '<', gt: '>', quot: '"', amp: '&', nbsp: ' ' };
const unesc = s => s.replace(/&(#x?[0-9a-f]+|\w+);/gi, (all, e) => e[0] !== '#' ? (ENT[e] ?? all)
  : String.fromCodePoint(/^#x/i.test(e) ? parseInt(e.slice(2), 16) : parseInt(e.slice(1), 10)));

class Node_ {
  constructor(tag) {
    this.tagName = tag; this.id = ''; this.name = ''; this.type = ''; this.disabled = false; this.checked = false; this.dataset = {};
    this.textContent = ''; this.handlers = {}; this._value = ''; const classes = new Set(); this.classes = classes;
    this.classList = { add: (...c) => c.forEach(x => classes.add(x)), remove: (...c) => c.forEach(x => classes.delete(x)), contains: c => classes.has(c),
      toggle: (c, on) => { if (on === undefined ? !classes.has(c) : on) classes.add(c); else classes.delete(c); } };
  }
  get value() { return this._value; }
  set value(v) { this._value = v == null ? '' : String(v); }
  appendChild(n) { all.push(n); return n; }
  remove() { all = all.filter(n => n !== this); }
  closest() { return null; }
  addEventListener(ev, fn) { (this.handlers[ev] = this.handlers[ev] || []).push(fn); }
  dispatchEvent(e) { (this.handlers[e.type] || []).forEach(fn => fn({ type: e.type, target: this })); }
  hasAttribute(k) { return new RegExp('\\s' + k + '(?=[\\s=>/]|$)').test(this.raw || ''); }
  setAttribute() {}
  checkValidity() { return true; }
  async fire(ev) { for (const fn of this.handlers[ev] || []) await fn({ type: ev, target: this, preventDefault() {} }); }
}
class Select_ extends Node_ {
  constructor() { super('select'); this.options = []; this.selectedIndex = -1; }
  set innerHTML(html) {
    this.options = []; let m, chosen = -1; const re = /<option\b([^>]*)>([^<]*)<\/option>/g;
    while ((m = re.exec(html))) { if (/\sselected/.test(m[1])) chosen = this.options.length; this.options.push({ value: unesc((/\svalue="([^"]*)"/.exec(m[1]) || [])[1] || ''), text: unesc(m[2]) }); }
    this.selectedIndex = chosen >= 0 ? chosen : (this.options.length && !this.multiple ? 0 : -1);
  }
  get value() { return this.selectedIndex < 0 ? '' : this.options[this.selectedIndex].value; }
  set value(v) { this.selectedIndex = this.options.findIndex(o => o.value === String(v)); }
}

let all = [];
const asked = [];
const byId = id => all.find(n => n.id === id) || null;
const open = id => { const n = byId(id); return !!n && !n.classList.contains('d-none'); };
function build(html) {
  all = [];
  const re = /<(form|input|select|textarea|div|span|table|button|script)\b((?:[^>"]|"[^"]*")*)>/g; let m;
  while ((m = re.exec(html))) {
    const attr = k => { const a = new RegExp('(?:^|\\s)' + k + '="([^"]*)"').exec(m[2]); return a ? unesc(a[1]) : null; };
    if (attr('id') === null && attr('name') === null) continue;
    const n = m[1] === 'select' ? new Select_() : new Node_(m[1]), rest = html.slice(re.lastIndex);
    n.raw = m[2]; n.id = attr('id') || ''; n.name = attr('name') || ''; n.type = attr('type') || ''; n.readOnly = /\sreadonly/.test(m[2]); n.disabled = /\sdisabled/.test(m[2]);
    (attr('class') || '').split(/\s+/).filter(Boolean).forEach(c => n.classList.add(c));
    for (const d of m[2].matchAll(/\sdata-([a-z-]+)="([^"]*)"/g)) n.dataset[d[1].replace(/-([a-z])/g, (_, c) => c.toUpperCase())] = unesc(d[2]);
    n.multiple = /\smultiple/.test(m[2]);
    if (m[1] === 'select') n.innerHTML = rest.slice(0, rest.indexOf('</select>'));
    else if (m[1] === 'script') n.textContent = rest.slice(0, rest.indexOf('</script>'));
    else if (m[1] === 'textarea') n.value = unesc(rest.slice(0, rest.indexOf('<')));
    else if (m[1] === 'input') n.value = attr('value');
    else n.textContent = unesc(rest.slice(0, rest.indexOf('<'))).trim();
    all.push(n);
  }
}

// what is drawn inside a multiple select2: only what the page itself puts in it
class Shown {
  constructor(cls) { this.cls = new Set(cls.split(/\s+/)); this.kids = []; this.length = 1; this.said = ''; this.handlers = {}; }
  static box(el) { const box = new Shown('select2-container ' + (el.s2.containerCssClass || '')), inner = new Shown('select2-selection--multiple'); inner.kids.push(new Shown('select2-selection__rendered')); box.kids.push(inner); return box; }
  find(sel) { const seen = []; const walk = n => n.kids.forEach(k => { if (k.cls.has(sel.slice(1))) seen.push(k); walk(k); }); walk(this); return seen[0] || { length: 0, remove() {} }; }
  prepend(k) { this.kids.unshift(k); k.parent = this; } append(k) { this.kids.push(k); k.parent = this; }
  remove() { this.parent.kids = this.parent.kids.filter(k => k !== this); } attr() { return this; }
  text(t) { this.said = t; return this; } toggleClass(c, on) { if (on) this.cls.add(c); else this.cls.delete(c); return this; }
  on(ev, fn) { this.handlers[ev] = fn; return this; }
}

// select2: what the page configured, and the two things a user does with it - type, and pick a line
function jq(sel) {
  if (sel === document.body) return sel;
  if (typeof sel === 'string' && sel[0] === '<') return new Shown(/class="([^"]*)"/.exec(sel)[1]);
  if (sel === '#inlineFilterHost .select2') { return { each: fn => all.filter(n => n.classList.contains('select2')).forEach(n => fn.call(n)) }; }
  const el = typeof sel === 'string' ? byId(sel.replace('#', '')) : sel;
  const o = {
    select2: a => { if (a === 'data') return el.options.filter(x => el.value === x.value).map(x => ({ text: x.text })); if (el && typeof a === 'object') el.s2 = a; return o; }, on: (ev, fn) => { el.addEventListener(ev, fn); return o; },
    each: () => o, hasClass: () => false, data: k => (el && el.dataset[k]) || '', prop: k => !!(el && el[k]), trigger: ev => { if (el && el.box) (el.handlers[ev + '.select2-summary'] || []).forEach(fn => fn()); return o; },
    off: () => o, next: () => el.box = el.box || Shown.box(el),
    val: v => { if (v === undefined) return el ? el.value : ''; if (el) el.value = v || ''; return o; }
  };
  return o;
}
jq.fn = { select2: {}, dataTable: { ext: { search: [] } } };
const typeInto = (id, term) => new Promise(done => {
  const s2 = byId(id).s2;
  s2.ajax.transport({ data: { term } }, d => done({ results: d.results }), () => done({ failure: s2.language.errorLoading() }));
});
const pickLine = (id, line) => (byId(id).handlers['select2:select'] || []).forEach(fn => fn({ params: { data: line } }));

let answers = {}, tables = [], clicked = [], toasts = [], counted = null;
const settle = async () => { for (let i = 0; i < 12; i++) await new Promise(r => setImmediate(r)); };
async function page(over, scripts) {
  build(input.html); asked.length = 0; clicked = []; toasts = []; counted = null; tables = []; jq.fn.dataTable.ext.search.length = 0;
  answers = Object.assign({}, input.answers, over);
  global.document = { getElementById: byId, createElement: t => (t === 'select' ? new Select_() : new Node_(t)), querySelector: () => null, querySelectorAll: () => [],
    addEventListener: (ev, fn) => { if (ev === 'click') clicked.push(fn); }, body: {}, documentElement: { lang: 'tr' } };
  global.window = global.self = { document: global.document, jQuery: jq, DtDefaults: { exportButtons: () => [], create: c => c, updateVisualState: (_dt, n) => { counted = n; } },
    showToast: (text, kind) => toasts.push(kind + ': ' + text), showConfirm: (_text, yes) => yes(), prompt: () => 'reason', location: { assign() {} } };
  global.window.window = global.window;
  global.window.requestAnimationFrame = fn => fn();
  global.fetch = async url => {
    asked.push(url);
    let body = url in answers ? answers[url] : answers[url.split('?')[0]];
    if (typeof body === 'function') body = await body();
    if (body && body.refuse) return { ok: false, status: body.refuse, json: async () => ({ errors: body.errors }) };
    if (body === 'offline') throw new TypeError('Failed to fetch');
    if (body === 'html') return { ok: true, status: 200, json: async () => JSON.parse('<html>') };
    const status = typeof body === 'number' ? body : (body === undefined ? 404 : 200);
    return { ok: status === 200, status, json: async () => (status === 200 ? { data: body } : { errors: ['refused'] }) };
  };
  global.DataTable = class { constructor(el, config) { this.config = config; this.rows = Object.assign(() => ({ invalidate: () => ({ draw() {} }) }), { add: () => ({ draw() {} }) }); tables.push(this); config.initComplete.call({ api: () => this }); } on() {} draw() {} clear() {} };
  if (tracker) tracker(global.document);
  for (const s of scripts) { delete require.cache[require.resolve(js(s))]; require(js(s)); }
  await settle();
}
// a classic script's top-level "global" is the window: the shared file asks for `window` first, so both names are set above
// the REAL required-field badge: it starts when the page is loaded, that is before the first list answers
async function badge(over) {
  const said = { all: [], text: '' }, spans = { '.required-text': { set textContent(t) { said.text = t; said.all.push(t); } }, '.error-text': {}, '.error-part': new Node_('div') };
  const box = Object.assign(new Node_('span'), { querySelector: s => spans[s] });
  const start = scripts => page(over, scripts);
  const real = Node_.prototype.querySelectorAll;
  Node_.prototype.querySelectorAll = function () { return all.filter(n => ['input', 'select', 'textarea'].includes(n.tagName.toLowerCase())).map(n => { Object.defineProperty(n, 'tagName', { value: n.tagName.toUpperCase(), configurable: true }); return n; }); };
  global.$ = jq; global.MutationObserver = class { observe() {} };
  tracker = doc => {
    const byIdBefore = doc.getElementById;
    doc.getElementById = id => (/^unified-tracker/.test(id) ? box : byIdBefore(id));
    doc.querySelectorAll = () => [byId('plannedVisitForm')];
    doc.querySelector = s => (/^button/.test(s) ? { parentNode: { insertBefore() {}, firstChild: null } } : null);
    doc.addEventListener = (ev, fn) => fn();
    global.window.RequiredProgressText = 'Zorunlu: {0} / {1}';
  };
  await start([...FORM, 'custom/required-fields-tracker.js']);
  tracker = null; Node_.prototype.querySelectorAll = real;
  return { first: said.all[0], last: said.text };
}
let tracker = null;
const FORM = ['CRM/PlannedVisits/index.l10n.js', 'shared/diten-people-search.js', 'CRM/PlannedVisits/form.js'];
const LIST = ['CRM/PlannedVisits/index.l10n.js', 'CRM/PlannedVisits/index.js'];
const posted = name => all.filter(n => n.name === name && !n.disabled && !(n instanceof Select_ && n.selectedIndex < 0)).map(n => n.value);
const texts = id => byId(id).options.map(o => o.text);
const rep = () => ({
  picker: open('repPickerField'), nameBox: open('repNameField'), name: byId('repName').value, readOnly: byId('repName').readOnly,
  id: posted('ResourceId'), type: posted('ResourceType'), asked: asked.filter(u => u.includes('/api/people'))
});
const place = () => ({ text: byId('territoryName') && byId('territoryName').textContent, node: posted('TerritoryNodeId'), model: posted('TerritoryModelId') });
const PEOPLE = '/CRM/PlannedVisits/api/people', NODES = '/CRM/PlannedVisits/api/territory-nodes';

const scenarios = {
  async rep() {
    const out = {};
    await page({}, FORM); out.opened = rep(); out.shown = texts('repPicker');
    out.short = await typeInto('repPicker', ' a'); out.afterShort = rep();
    out.found = await typeInto('repPicker', 'ay'); out.searched = rep();
    pickLine('repPicker', out.found.results[0]); out.picked = rep();
    pickLine('repPicker', { id: input.answers.stored.id.toUpperCase(), text: 'x' }); out.back = rep();
    return out;
  },
  async refused() {
    const out = {};
    for (const [name, answer] of [['forbidden', 403], ['down', 503], ['offline', 'offline'], ['html', 'html'], ['busy', 429]]) {
      await page({ [PEOPLE]: answer }, FORM); out[name + 'Said'] = await typeInto('repPicker', 'ay'); await settle(); out[name] = rep();
    }
    return out;
  },
  async plain() { await page({}, FORM); return { rep: rep(), place: place() }; },
  async territory() {
    const out = {};
    await page({}, FORM); out.read = place(); out.asked = asked.filter(u => u.includes('territory-nodes'));
    for (const [name, answer] of [['forbidden', 403], ['offline', 'offline'], ['empty', []], ['nameless', [{ id: input.answers[NODES][0].id, name: '' }]]]) {
      await page({ [NODES]: answer }, FORM); out[name] = place();
    }
    return out;
  },
  async counter() {
    const out = { opened: await badge({}), contentSource: posted('ContentSource') };
    out.unread = await badge({ '/CRM/PlannedVisits/api/accounts': 503 });
    return out;
  },
  async filter() {
    await page({}, LIST);
    const el = byId('filterPlanStatus'), look = () => { if (!el.box) return { text: '' }; const s = el.box.find('.dt-inline-filter-multi__summary'), c = el.box.find('.dt-inline-filter-multi__count'); return { text: s.said, count: c.cls.has('d-none') ? '' : c.said, clear: el.box.find('.dt-multi-clear-btn').length === 1 }; };
    const out = { styled: !!el.box && el.box.cls.has('dt-inline-filter-multi'), empty: look(), single: byId('filterTargetType').s2.placeholder };
    el.value = 'planned'; jq(el).trigger('change'); out.chosen = look();
    return out;
  },
  // a refused action: what the list and the Details page say
  async refusedList() {
    const out = {};
    for (const [name, answer] of Object.entries(input.refusals)) {
      await page({ ['/CRM/PlannedVisits/api/plans/1/' + input.action]: answer }, LIST);
      const button = { dataset: { id: '1', version: '1' } };
      clicked.forEach(fn => fn({ preventDefault() {}, target: { closest: s => (s === '.js-' + input.action + '-plan' ? button : null) } })); await settle();
      out[name] = toasts;
    }
    await page({ '/CRM/PlannedVisits/api/plans': 'offline' }, LIST); out.unreadList = toasts;
    await page({ '/CRM/PlannedVisits/api/contract': 'offline' }, LIST); out.unreadContract = toasts;
    return out;
  },
  async refusedDetails() {
    const out = {}, inline = [...input.html.matchAll(/<script>([\s\S]*?)<\/script>/g)].map(m => m[1]).filter(s => s.includes("getElementById('detailActions')"));
    if (inline.length !== 1) throw new Error('inline scripts: ' + inline.length);
    for (const [name, answer] of Object.entries(input.refusals)) {
      const url = '/CRM/PlannedVisits/api/plans/' + /data-plan-id="([^"]*)"/.exec(input.html)[1] + '/' + input.action;
      await page({ [url]: answer }, FORM);
      const buttons = {};
      byId('detailActions').querySelector = s => (input.html.includes(s.slice(1)) ? buttons[s] = buttons[s] || new Node_('button') : null);
      new Function('window', 'document', inline[0])(global.window, global.document);
      await buttons['.js-detail-' + input.action].fire('click'); await settle();
      out[name] = toasts;
    }
    return out;
  },
  async unnamed() {
    await page({}, FORM);
    const out = { target: texts('targetId'), values: byId('targetId').options.map(o => o.value), journey: texts('journeyId'), stage: texts('stageId') };
    byId('targetType').value = 'account-contact-link'; await byId('targetType').fire('change'); await settle(); out.link = texts('targetId');
    return out;
  },
  // another target type: the stored target leaves at once and never comes back, not even with its own type
  async retarget() {
    const look = () => ({ target: posted('TargetId'), options: texts('targetId'), name: posted('TargetDisplay'), hints: ['targetHint', 'targetLinkHint'].filter(open) });
    await page({}, FORM);
    const out = { opened: look() };
    let answer; const slow = new Promise(r => { answer = r; });
    const change = async type => { byId('targetType').value = type; await Promise.race([byId('targetType').fire('change'), settle()]); await settle(); };
    answers['/CRM/PlannedVisits/api/contacts'] = () => slow;
    await change('contact'); out.waiting = look();
    answer(input.answers['/CRM/PlannedVisits/api/contacts']); await settle(); out.contact = look();
    await change('account-contact-link'); out.link = look();
    await change('account'); out.back = look();
    return out;
  },
  async targetRace() {
    let answer; const slow = new Promise(r => { answer = r; });
    await page({}, FORM);
    answers['/CRM/PlannedVisits/api/accounts'] = () => slow;
    const change = async type => { byId('targetType').value = type; await Promise.race([byId('targetType').fire('change'), settle()]); await settle(); };
    await change('account'); await change('contact');
    const out = { chosen: texts('targetId') };
    answer({ items: [{ accountId: 'a-late', accountName: 'Geç kalan hesap' }] }); await settle(); out.afterLate = texts('targetId');
    return out;
  },
  async archived() {
    await page({ '/CRM/PlannedVisits/api/plans?includeArchived=true': { items: input.archivedRows } }, LIST);
    const el = byId('filterPlanStatus'), out = {}, box = byId('filterIncludeArchived');
    const apply = async v => {
      asked.length = 0; el.value = v; await byId('btnFilterApply').fire('click'); await settle();
      return { asked: asked.slice(), counted, rows: input.archivedRows.filter(r => jq.fn.dataTable.ext.search.every(f => f({ nTable: byId('dt-planned-visits') }, [], 0, r))).map(r => r.visitCode) };
    };
    out.archived = await apply('archived'); out.planned = await apply('planned');
    box.checked = true; out.ticked = await apply('archived');
    return out;
  },
  async vocab() {
    await page({}, FORM);
    return { targetType: texts('targetType'), purpose: texts('visitPurpose'), type: texts('visitType'), status: byId('planStatus') ? texts('planStatus') : [] };
  },
  // the purpose of the form, and what the table keeps for a chosen purpose
  async purpose() {
    const look = () => { const el = byId('visitPurpose'); return { options: texts('visitPurpose'), shown: el.options[el.selectedIndex].text, posted: posted('VisitPurpose') }; };
    await page({}, FORM); const out = { opened: look() };
    byId('visitPurpose').value = 'training'; await byId('visitPurpose').fire('change'); await settle(); out.changed = look();
    return out;
  },
  async purposeList() {
    await page({ '/CRM/PlannedVisits/api/plans': { items: input.rows } }, LIST);
    const { config } = tables[0], render = config.columnDefs.find(c => c.targets === 5).render, out = { cells: input.rows.map(r => [render(r.visitPurpose, 'display', r), render(r.visitPurpose, 'sort', r)]) };
    for (const v of ['other', 'training', '']) {
      byId('filterVisitPurpose').value = v; await byId('btnFilterApply').fire('click');
      out['by' + v] = input.rows.filter(r => jq.fn.dataTable.ext.search.every(f => f({ nTable: byId('dt-planned-visits') }, [], 0, r))).map(r => r.visitCode);
    }
    return out;
  },
  async list() {
    await page({}, LIST);
    const { config } = tables[0], rows = input.answers['/CRM/PlannedVisits/api/plans'].items;
    const cell = (i, row, kind) => { const v = row[config.columns[i].data], d = config.columnDefs.find(c => c.targets === i); return d && d.render ? d.render(v, kind, row) : v; };
    const kept = async set => {
      set(); await byId('btnFilterApply').fire('click');
      return rows.filter(r => jq.fn.dataTable.ext.search.every(f => f({ nTable: byId('dt-planned-visits') }, [], 0, r))).map(r => r.visitCode);
    };
    const type = v => () => { byId('filterResourceName').value = v; };
    return {
      cells: rows.map(r => ({ rep: cell(4, r, 'display'), repSort: cell(4, r, 'sort'), target: cell(2, r, 'display'), purpose: cell(5, r, 'display'), status: cell(6, r, 'display'), consent: cell(7, r, 'display'), frequency: cell(8, r, 'display') })),
      purposes: texts('filterVisitPurpose'), targetTypes: texts('filterTargetType'), statuses: texts('filterPlanStatus'),
      byName: await kept(type('ışık')), byId: await kept(type(rows[0].resourceId.slice(0, 8))), byNoName: await kept(type('bilinmeyen')), byNothing: await kept(type(''))
    };
  }
};
process.on('unhandledRejection', e => { process.stderr.write(String(e && e.stack || e)); process.exit(1); });
(async () => {
  const chunks = [];
  for await (const c of process.stdin) chunks.push(c);
  input = JSON.parse(Buffer.concat(chunks).toString('utf8'));
  return scenarios[process.argv[3]]();
})().then(out => process.stdout.write(JSON.stringify(out)), e => { process.stderr.write(String(e && e.stack || e)); process.exit(1); });
