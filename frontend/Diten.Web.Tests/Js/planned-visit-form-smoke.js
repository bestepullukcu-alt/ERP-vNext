/* WP-VW-W4-FIX-j - the REAL planned-visit form script (PlannedVisits/form.js) in Node on a fake page. The fake select
   behaves like the browser's: its options come from innerHTML, a value that is not among them empties it, and a disabled
   control is not posted. Run by VwW4FixJPlannedVisitFormWebTests with form.js as argv[2] and the scenario as argv[3];
   prints one JSON object of named snapshots: what the page shows and what the form would post at that moment. */
const formJs = process.argv[2];
const scenario = process.argv[3];

const J1 = 'aaaaaaaa-0000-0000-0000-000000000001', J2 = 'aaaaaaaa-0000-0000-0000-000000000002';
const S1 = 'bbbbbbbb-0000-0000-0000-000000000001', S2 = 'bbbbbbbb-0000-0000-0000-000000000002', S9 = 'bbbbbbbb-0000-0000-0000-000000000009';
const T1 = 'cccccccc-0000-0000-0000-000000000001', T2 = 'cccccccc-0000-0000-0000-000000000002';
const PLAN = 'dddddddd-0000-0000-0000-000000000001';

const logged = [];
['log', 'info', 'warn', 'error', 'debug'].forEach(k => { console[k] = (...a) => logged.push(a.map(String).join(' ')); });
const unesc = s => s.replace(/&lt;/g, '<').replace(/&gt;/g, '>').replace(/&#39;/g, "'").replace(/&quot;/g, '"').replace(/&amp;/g, '&');

class Node_ {
  constructor(tag) {
    this.tagName = tag.toUpperCase(); this.id = ''; this.name = ''; this.type = ''; this.disabled = false; this.dataset = {}; this.title = '';
    this.attrs = {}; this.textContent = ''; this.children = []; this.parentNode = null; this.handlers = {}; this._value = '';
    const self = this; this.classes = new Set();
    this.classList = { add: (...c) => c.forEach(x => self.classes.add(x)), remove: (...c) => c.forEach(x => self.classes.delete(x)),
      contains: c => self.classes.has(c), toggle: (c, on) => { if (on === undefined ? !self.classes.has(c) : on) self.classes.add(c); else self.classes.delete(c); } };
  }
  get className() { return [...this.classes].join(' '); }
  set className(v) { this.classes.clear(); String(v).split(/\s+/).filter(Boolean).forEach(c => this.classes.add(c)); }
  get value() { return this._value; }
  set value(v) { this._value = v == null ? '' : String(v); }
  setAttribute(k, v) { if (k === 'disabled') this.disabled = true; else if (k in this && k !== 'title') this[k] = v; else this.attrs[k] = v; }
  removeAttribute(k) { if (k === 'disabled') this.disabled = false; else delete this.attrs[k]; }
  appendChild(n) { n.remove(); n.parentNode = this; this.children.push(n); return n; }
  insertAdjacentElement(where, n) {
    if (where !== 'afterend') throw new Error('not supported: ' + where);
    n.remove(); n.parentNode = this.parentNode; this.parentNode.children.splice(this.parentNode.children.indexOf(this) + 1, 0, n); return n;
  }
  remove() { if (this.parentNode) { this.parentNode.children = this.parentNode.children.filter(c => c !== this); this.parentNode = null; } }
  addEventListener(ev, fn) { (this.handlers[ev] = this.handlers[ev] || []).push(fn); }
  dispatchEvent(e) { this.fire(e.type); }
  fire(ev) { (this.handlers[ev] || []).forEach(fn => fn({ type: ev, target: this })); }
}
class Select_ extends Node_ {
  constructor() { super('select'); this.options = []; this.selectedIndex = -1; this._html = ''; }
  get innerHTML() { return this._html; }
  set innerHTML(html) {
    this._html = html; this.options = [];
    const re = /<option\s+value="([^"]*)"([^>]*)>([^<]*)<\/option>/g; let m, chosen = -1;
    while ((m = re.exec(html))) { if (/\sselected/.test(m[2])) chosen = this.options.length; this.options.push({ value: unesc(m[1]), text: unesc(m[3]) }); }
    this.selectedIndex = chosen >= 0 ? chosen : (this.options.length ? 0 : -1);
  }
  get value() { return this.selectedIndex < 0 ? '' : this.options[this.selectedIndex].value; }
  set value(v) { this.selectedIndex = this.options.findIndex(o => o.value === String(v)); }
}

let form, nodes;
const byId = id => nodes[id] || null;
function page(o) {
  nodes = {};
  form = new Node_('form'); form.id = 'plannedVisitForm'; nodes[form.id] = form;
  form.dataset = { mode: o.create ? 'create' : 'edit', contractUrl: '/contract', accountsUrl: '/accounts', contactsUrl: '/contacts', journeysUrl: '/journeys' };
  const add = (node, id, name) => { node.id = id; node.name = name; nodes[id] = node; form.appendChild(node); return node; };
  const hidden = (id, name, value) => { const n = add(new Node_('input'), id, name); n.type = 'hidden'; n.value = value; };
  const select = (id, name, selected) => { const n = add(new Select_(), id, name); n.dataset.selected = selected || ''; n.innerHTML = '<option value="">Select</option>'; return n; };
  hidden('PlannedVisitId', 'PlannedVisitId', o.create ? '' : PLAN);
  hidden('contentSource', 'ContentSource', o.source || '');
  select('targetType', 'TargetType', 'account');
  select('targetId', 'TargetId', T1).dataset.display = 'Acme';
  select('visitPurpose', 'VisitPurpose', 'medical-visit');
  select('visitType', 'VisitType', 'field-visit');
  select('journeyId', 'ContentEngagementJourneyId', o.journey);
  select('stageId', 'ContentEngagementJourneyStageId', o.stage);
  add(new Node_('span'), 'contentSourceBadge', '').className = 'badge bg-label-secondary d-none';

  const contract = { vocabularies: { targetTypes: ['account', 'contact', 'pharmacy'], purposes: ['medical-visit'], visitTypes: ['field-visit'], statuses: ['draft', 'planned'] } };
  const answers = Object.assign({
    '/contract': contract,
    '/accounts': { items: [{ accountId: T1, accountName: 'Acme' }, { accountId: T2, accountName: 'Beta' }] },
    '/contacts': { items: [] },
    ['/CRM/PlannedVisits/api/plans/' + PLAN]: { content: { journeyId: J1, stageId: S1, journeyDisplayName: 'Planned journey', stageDisplayName: 'Planned stage' } }
  }, o.answers);
  const asked = [];
  global.fetch = async url => {
    asked.push(url);
    if (o.hold) return new Promise(() => {});
    const a = answers[url];
    if (a && a.wait) await a.wait;
    const body = a && a.wait ? a.body : a;
    if (body === 'offline') throw new TypeError('Failed to fetch');
    if (body === 'html') return { ok: true, status: 200, json: async () => JSON.parse('<html>') };
    const status = typeof body === 'number' ? body : (body === undefined ? 404 : 200);
    return { ok: status === 200, status, json: async () => (status === 200 ? { data: body } : { errors: ['refused'] }) };
  };
  global.document = { getElementById: byId, createElement: t => (t === 'select' ? new Select_() : new Node_(t)), querySelector: () => null, querySelectorAll: () => [] };
  global.window = { document: global.document, L10n: { Unknown: 'Unknown', Loading: 'Loading...', SelectPlaceholder: 'Select', ContentSourceManual: 'Manual', ContentSourceStrategy: 'Strategy' } };
  delete require.cache[require.resolve(formJs)];
  require(formJs);
  return { asked };
}

// what the browser would post: every named, enabled control, in order; a select without a selected option is left out
const posted = name => form.children.filter(n => n.name === name && !n.disabled && !(n instanceof Select_ && n.selectedIndex < 0)).map(n => n.value);
const field = id => { const n = byId(id); return { value: n.value, text: n.selectedIndex < 0 ? null : n.options[n.selectedIndex].text, disabled: n.disabled, options: n.options.map(o => o.value) }; };
const snap = () => {
  const badge = byId('contentSourceBadge');
  return {
    journey: field('journeyId'), stage: field('stageId'),
    post: { journey: posted('ContentEngagementJourneyId'), stage: posted('ContentEngagementJourneyStageId'), source: posted('ContentSource') },
    badge: badge.classList.contains('d-none') ? null : badge.textContent,
    // everything this script wrote on the page (the hidden source value apart): no campaign / play word may be in it
    written: [badge.textContent, badge.className, badge.title, JSON.stringify(badge.attrs), byId('journeyId').innerHTML, byId('stageId').innerHTML,
      JSON.stringify([byId('journeyId').attrs, byId('stageId').attrs]), logged.join('|')].join('\n')
  };
};
const settle = async () => { for (let i = 0; i < 8; i++) await new Promise(r => setImmediate(r)); };
const choose = async (id, value) => { const n = byId(id); if (n.disabled) throw new Error(id + ' is disabled'); n.value = value; n.fire('change'); await settle(); };

const stagesOf = j => '/CRM/PlannedVisits/api/journeys/' + j + '/stages';
const both = [{ journeyId: J1, journeyName: 'One', journeyStatus: 'published' }, { journeyId: J2, journeyName: 'Two', journeyStatus: 'published' }];
const readable = { '/journeys': { items: both }, [stagesOf(J1)]: { items: [{ stageId: S1, stageName: 'First' }, { stageId: S2, stageName: 'Second' }] }, [stagesOf(J2)]: { items: [{ stageId: S9, stageName: 'Other' }] } };
const stored = (answers, extra) => page(Object.assign({ journey: J1, stage: S1, source: 'strategy', answers: Object.assign({}, readable, answers) }, extra));

const scenarios = {
  async unreadable() {
    const out = {};
    for (const [name, answer] of [['forbidden', 403], ['offline', 'offline'], ['html', 'html']]) {
      stored({ '/journeys': answer, [stagesOf(J1)]: answer }); await settle(); out[name] = snap();
    }
    stored({ '/journeys': 403, [stagesOf(J1)]: 403, ['/CRM/PlannedVisits/api/plans/' + PLAN]: 403 }); await settle(); out.noNames = snap();
    page({ create: true, answers: { '/journeys': 403 } }); await settle(); out.create = snap();
    return out;
  },
  async unpublished() {
    const out = {}, answers = { '/journeys': { items: [Object.assign({}, both[0], { journeyStatus: 'archived' }), both[1]] }, [stagesOf(J1)]: { items: [] } };
    stored(answers); await settle(); out.opened = snap();
    await choose('journeyId', J2); out.other = snap();
    await choose('stageId', S9); out.otherStage = snap();
    await choose('journeyId', ''); out.cleared = snap();
    await choose('journeyId', J1); out.back = snap();
    stored({ '/journeys': { items: [] }, [stagesOf(J1)]: { items: [] } }); await settle(); out.emptyList = snap();
    return out;
  },
  async stages() {
    const out = {};
    stored({ [stagesOf(J1)]: 403 }); await settle(); out.opened = snap();
    await choose('journeyId', J2); out.other = snap();
    // the other journey's stages cannot be read either: nothing of the stored one is carried over
    stored({ [stagesOf(J1)]: 403, [stagesOf(J2)]: 403 }); await settle();
    await choose('journeyId', J2); out.otherUnreadable = snap();
    // the stored journey's stage list arrives after another journey was chosen
    let release; const wait = new Promise(r => { release = r; });
    stored({ [stagesOf(J1)]: { wait, body: { items: [{ stageId: S1, stageName: 'First' }] } } }); await settle();
    await choose('journeyId', J2); release(); await settle(); out.late = snap();
    return out;
  },
  async source() {
    const out = {};
    stored(); await settle(); out.untouched = snap();
    await choose('stageId', S2); out.stage = snap();
    stored(); await settle(); await choose('journeyId', J2); out.journey = snap();
    stored(); await settle(); await choose('targetId', T2); out.target = snap();
    stored(); await settle(); await choose('targetType', 'pharmacy'); out.targetType = snap();
    stored(); await settle(); await choose('journeyId', ''); out.cleared = snap();
    page({ source: '', answers: readable }); await settle(); await choose('targetId', T2); out.targetWithoutJourney = snap();
    page({ create: true, answers: readable }); await settle(); out.create = snap();
    await choose('journeyId', J1); out.createChosen = snap();
    return out;
  },
  async badge() {
    const out = {};
    stored(); out.opening = snap(); await settle(); out.strategy = snap();
    stored({ '/journeys': 403, [stagesOf(J1)]: 403 }); await settle(); out.strategyUnreadable = snap();
    stored({}, { source: 'manual' }); await settle(); out.manual = snap();
    stored(); await settle(); await choose('stageId', S2); out.changed = snap();
    await choose('journeyId', ''); out.cleared = snap();
    return out;
  },
  async early() {
    stored({}, { hold: true });
    const out = { atOnce: snap() };
    await settle(); out.waiting = snap();
    return out;
  }
};
process.on('unhandledRejection', e => { process.stderr.write(String(e && e.stack || e)); process.exit(1); });
scenarios[scenario]().then(out => process.stdout.write(JSON.stringify(out)), e => { process.stderr.write(String(e && e.stack || e)); process.exit(1); });
