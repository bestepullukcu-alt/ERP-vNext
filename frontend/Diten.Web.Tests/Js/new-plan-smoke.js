/* WP-VW-W4-FIX-k - DOM smoke of new-plan.js in Node (the REAL drawer script): a fake document and a stub fetch. Run by
   VwW4FixKNewPlanWebTests with the VisitPlanning script folder as argv[2], the scenario as argv[3] and the drawer's texts
   (JSON) as argv[4]:
     offer     - which periods the drawer offers (draft / active / closed / ended / future)
     single    - exactly one open period covers today (MOD-0155-FU10 DL-3: chosen for the person)
     several   - two open periods cover today, both named the same (the person chooses)
     future    - only periods that have not begun (the person chooses)
     notfound  - the server answers 404 planning_session_period_not_found
     notopen   - the server answers 409 planning_session_period_not_open
     exists    - the server answers 409 planning_session_exists (unchanged)
     other     - any other refusal (unchanged)
   After the refusal the select named in argv[5] (default: the period) changes; "chosen" is the drawer after that. A period
   select without a choice first takes its last offered period.
   After the refused save the period list of the server no longer holds the refused period. Prints one JSON object. */
const dir = process.argv[2];
const scenario = process.argv[3] || 'offer';
const L10n = JSON.parse(process.argv[4] || '{}');

const nodes = {};
const mk = id => {
  let html = '';
  const node = {
    id, textContent: '', value: '', disabled: false, attrs: {}, l: {},
    classList: { s: new Set(), add(c) { this.s.add(c); }, remove(c) { this.s.delete(c); }, contains(c) { return this.s.has(c); },
      toggle(c, on) { if (on === undefined ? !this.s.has(c) : on) this.s.add(c); else this.s.delete(c); } },
    setAttribute(k, v) { this.attrs[k] = v; }, addEventListener(ev, fn) { this.l[ev] = fn; }
  };
  // a <select> takes its first option when its options are written, and has no value without options
  Object.defineProperty(node, 'innerHTML', {
    get: () => html || node.textContent,
    set: v => { html = v; const o = options(node); node.value = o.length ? o[0].value : ''; }
  });
  return node;
};
const options = node => [...node.innerHTML.matchAll(/<option value="([^"]*)">([^<]*)<\/option>/g)].map(m => ({ value: m[1], text: m[2] }));
const el = id => nodes[id] || (nodes[id] = mk(id));
['vp-np-error', 'vp-np-exists'].forEach(id => el(id).classList.add('d-none'));
global.document = { getElementById: el, createElement: () => mk('x'), addEventListener: () => {} };

const at = days => { const d = new Date(); d.setHours(0, 0, 0, 0); d.setDate(d.getDate() + days); return d.toISOString(); };
const period = (id, status, from, to) => ({ cyclePeriodId: id, cycleCode: 'K-' + id, cycleName: scenario === 'several' ? 'Dönem' : 'Dönem ' + id, cycleStatus: status, startDate: at(from), endDate: at(to) });
const reading = {
  single: () => [period('p1', 'active', -10, 20), period('p2', 'active', 21, 50), period('old', 'active', -40, -11)],
  several: () => [period('p1', 'active', -10, 20), period('p2', 'draft', -5, 25), period('p3', 'active', 26, 50)],
  future: () => [period('p1', 'active', 5, 20), period('p2', 'draft', 21, 50)]
};
let periods = reading[scenario] ? reading[scenario]() : scenario === 'offer'
  ? [period('active', 'active', -10, 20), period('draft', 'draft', -5, 25), period('closed', 'closed', -10, 20),
     period('ended', 'active', -40, -1), period('lastday', 'active', -30, 0), period('future', 'active', 30, 60)]
  : [period('p1', 'active', -10, 20), period('p2', 'active', 21, 50)];

const answers = {
  notfound: [404, ['planning_session_period_not_found', 'The period does not exist.']],
  notopen: [409, ['planning_session_period_not_open', 'The period is closed or already over.']],
  exists: [409, ['planning_session_exists', 'This rep already has a plan for this period; open it instead.', 'plan-1']],
  other: [400, ['invalid_week', 'Some other refusal.']]
};
const calls = [];
global.fetch = (url, o) => {
  const method = (o && o.method) || 'GET';
  calls.push(method + ' ' + url);
  let status = 200, body = { data: { items: [] } };
  if (url.endsWith('/cycle-periods')) body = { data: { items: periods } };
  else if (url.endsWith('/me')) body = { data: { items: [{ resourceId: 'rep-1', displayName: 'Rep' }] } };
  else if (method === 'POST') {
    status = answers[scenario][0];
    body = { data: scenario === 'exists' ? 'plan-1' : null, errors: answers[scenario][1] };
    periods = periods.filter(p => p.cyclePeriodId !== 'p1');
  }
  return Promise.resolve({ ok: status < 400, status, text: () => Promise.resolve(JSON.stringify(body)) });
};
let hidden = 0, shown = 0;
const location = { assigned: null, assign(u) { this.assigned = u; } };
global.window = {
  L10n, location, bootstrap: { Offcanvas: { getOrCreateInstance: () => ({ show: () => { shown++; }, hide: () => { hidden++; } }) } },
  VisitPlanningFormat: { dayMonth: d => d.getDate() + '.' + (d.getMonth() + 1), isolate: s => s, culture: () => 'tr' }
};
require(dir + '/new-plan.js');

const settle = async () => { for (let i = 0; i < 20; i++) { await new Promise(r => setImmediate(r)); } };
const state = () => ({
  offered: options(el('vp-np-period')).map(o => o.value).filter(v => v), selected: el('vp-np-period').value,
  labels: options(el('vp-np-period')).filter(o => o.value).map(o => o.text),
  blankFirst: (options(el('vp-np-period'))[0] || { value: null }).value === '',
  hintShown: !el('vp-np-period-hint').classList.contains('d-none'),
  error: el('vp-np-error').textContent, errorShown: !el('vp-np-error').classList.contains('d-none'),
  existsShown: !el('vp-np-exists').classList.contains('d-none'), saveDisabled: el('vp-np-save').disabled,
  periodReads: calls.filter(c => c.endsWith('/cycle-periods')).length
});
(async () => {
  global.window.VisitPlanningNewPlan.open();
  await settle();
  const out = { before: state() };
  if (scenario !== 'offer' && !reading[scenario]) {
    el('vp-np-save').l.click();
    await settle();
    out.after = state();
    // the person makes another choice: argv[5] names the select
    const chosen = el(process.argv[5] || 'vp-np-period');
    if (chosen.id === 'vp-np-period' && !chosen.value) chosen.value = state().offered.slice(-1)[0];
    if (chosen.l.change) { chosen.l.change(); await settle(); }
    out.chosen = state();
  }
  if (reading[scenario]) {
    const select = el('vp-np-period'); // the person picks the last offered period
    select.value = state().offered.slice(-1)[0];
    select.l.change();
    await settle();
    out.picked = state();
  }
  out.calls = calls;
  out.goto = el('vp-np-goto').attrs.href || null;
  out.shown = shown; out.hidden = hidden; out.assigned = location.assigned;
  process.stdout.write(JSON.stringify(out));
})().catch(e => { process.stdout.write(JSON.stringify({ crash: String(e && e.stack || e) })); });
