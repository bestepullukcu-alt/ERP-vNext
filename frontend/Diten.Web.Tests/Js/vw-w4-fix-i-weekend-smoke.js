/* WP-VW-W4-FIX-i — a weekend visit is visible: DOM smoke of visit-workspace.js in Node with a FIXED clock, a stub fetch
   and a DitenCalendar stub that moves like the vendored FullCalendar 6 (measured in a browser, 2026-12-26):
     - with weekends off a day view asked for a Saturday / Sunday goes on to the next Monday (backwards: to the Friday);
     - setOption('weekends') rebuilds the shown range and calls onRangeChange SYNCHRONOUSLY, inside setOption;
     - a month that starts on a weekend loses its first row with weekends off.
   Run by VwW4FixIWebTests: argv[2] = the CRM script folder, argv[3] = the scenario; prints one JSON object. */
const dir = process.argv[2];
const scenario = process.argv[3];

const SCENARIOS = {
  weekendVisit: { now: '2026-12-23', visits: ['2026-12-22', '2026-12-26'] },
  weekdayOnly: { now: '2026-12-23', visits: ['2026-12-22', '2027-01-09'] },
  todaySaturday: { now: '2026-12-26', visits: ['2026-12-22'] },
  todaySunday: { now: '2026-12-27', visits: [] },
  filtered: { now: '2026-12-23', visits: ['2026-12-22', '2026-12-26'], filters: { statuses: ['reported'] } },
  todayButtonWeek: { now: '2026-12-26', visits: [] },
  todayButtonDay: { now: '2026-12-26', visits: [] },
  todayButtonMonth: { now: '2026-10-31', visits: [] },
  dayBack: { now: '2026-12-28', visits: ['2026-12-26'] },
  mondayBack: { now: '2026-12-28', visits: ['2027-01-02'] },
  saturdayBack: { now: '2026-12-26', visits: [] },
  sundayNext: { now: '2026-12-27', visits: [] },
  fridayNext: { now: '2026-12-25', visits: [] },
  phoneAndBack: { now: '2026-12-26', visits: [] },
  drops: { now: '2026-12-23', visits: ['2026-12-22:draft', '2026-12-26'] },
  month: { now: '2026-12-09', visits: ['2026-12-19'] },
  monthClosed: { now: '2026-12-09', visits: ['2026-12-17'] },
  monthStartsOnSaturday: { now: '2026-08-12', visits: ['2026-08-01'] },
  list: { now: '2026-12-23', visits: ['2026-12-22', '2026-12-26'], width: 375 },
  listWeekday: { now: '2026-12-23', visits: ['2026-12-22'], width: 375 }
};
const S = SCENARIOS[scenario];

// ── the clock: the result never depends on the day the test runs ──────────────────────────────────────────────
const RealDate = Date;
const NOW = RealDate.parse(S.now + 'T09:00:00Z');
global.Date = class extends RealDate {
  constructor(...a) { if (a.length) { super(...a); } else { super(NOW); } }
  static now() { return NOW; }
};

// ── the DOM ───────────────────────────────────────────────────────────────────────────────────────────────────
const nodes = {};
const listeners = { root: {} };
const mk = id => ({ id, innerHTML: '', textContent: '', value: '', disabled: false, dataset: {}, style: {}, attrs: {}, className: '',
  classList: { s: new Set(), add(c) { this.s.add(c); }, remove(c) { this.s.delete(c); }, toggle(c, on) { if (on === undefined ? !this.s.has(c) : on) this.s.add(c); else this.s.delete(c); }, contains(c) { return this.s.has(c); } },
  setAttribute(k, v) { this.attrs[k] = v; }, getAttribute(k) { return this.attrs[k] == null ? null : this.attrs[k]; },
  addEventListener(ev, fn) { (this.l = this.l || {})[ev] = fn; }, closest() { return null; } });
const el = id => nodes[id] || (nodes[id] = mk(id));
Object.assign(el('vw-root').attrs, { 'data-api-base': '/api', 'data-planning-api-base': '/plan', 'data-can-manage': 'true', 'data-can-plan': 'true' });
el('vw-root').addEventListener = (ev, fn) => { listeners.root[ev] = fn; };
global.document = { documentElement: { lang: 'tr' }, getElementById: el, querySelectorAll: () => [], addEventListener: () => {}, createElement: () => mk('x') };

// ── the data: the CRM answers the asked window only ───────────────────────────────────────────────────────────
const C = require(dir + '/VisitWorkspace/workspace-core.js');
const dow = d => new RealDate(d + 'T00:00:00Z').getUTCDay();
const weekend = d => dow(d) === 0 || dow(d) === 6;
const VISITS = S.visits.map((x, i) => {
  const [day, status] = x.split(':');
  return { plannedVisitId: status === 'draft' ? null : 'v' + i, previewKey: 'k' + i, plannedDate: day, weekStart: C.mondayOf(day), startTime: '10:00', endTime: '10:30', targetType: 'contact',
    targetId: 't' + i, contactId: 't' + i, accountId: 'acc1', targetDisplayName: 'Dr. ' + day, workStatus: status || 'planned', plannedContent: [{ productId: 'p1', productName: 'Tutukon' }] };
});
const calls = [];
const calendarData = url => {
  const q = new URLSearchParams(url.split('?')[1]);
  const from = q.get('from'), to = q.get('to');
  const days = [], weeks = [];
  for (let d = from; d <= to; d = C.addDays(d, 1)) {
    days.push({ date: d, kind: weekend(d) ? 'weekend' : 'working', isHoliday: false, capacityMinutes: weekend(d) ? 0 : 480, plannedMinutes: 0, freeMinutes: weekend(d) ? 0 : 480 });
    if (dow(d) === 1) { weeks.push({ weekStart: d, weekNumber: 1, state: 'draft', planningSessionId: 's1', sessionVersion: 1, capacityMinutes: 2400, plannedMinutes: 0, visitCount: 0, unplacedCount: 0 }); }
  }
  return { days, weeks, visits: VISITS.filter(v => v.plannedDate >= from && v.plannedDate <= to) };
};
global.fetch = (url, o) => {
  const method = (o && o.method) || 'GET';
  calls.push({ method, url, body: o && o.body ? JSON.parse(o.body) : null });
  let data = null;
  if (url.startsWith('/api/calendar')) { data = calendarData(url); }
  else if (url.startsWith('/plan/sessions/s1/targets')) { data = { accounts: [{ accountId: 'acc1', accountName: 'A' }] }; }
  else if (url.startsWith('/plan/sessions/s1')) { data = method === 'PUT' ? true : { planningSessionId: 's1', version: 1, selectedContacts: [{ contactId: 't0', accountId: 'acc1' }], weeks: [] }; }
  else if (url.startsWith('/plan/')) { data = { items: [] }; }
  return Promise.resolve({ ok: true, status: 200, text: () => Promise.resolve(JSON.stringify({ data })) });
};

// ── the calendar stub (see the header) ────────────────────────────────────────────────────────────────────────
const TYPES = { timeGridDay: 'day', timeGridWeek: 'week', dayGridMonth: 'month' };
const cal = { weekends: true, view: 'week', cur: null, from: null, to: null, events: [], sets: [], turns: 0 };
const hidden = d => !cal.weekends && weekend(d);
const skip = (d, step) => { while (hidden(d)) { d = C.addDays(d, step || 1); } return d; };
const firstOf = d => d.slice(0, 7) + '-01';
function build(date, step) {
  if (cal.view === 'day') { cal.cur = cal.from = cal.to = skip(date, step); }
  else {
    cal.cur = date;
    const start = cal.view === 'month' ? C.mondayOf(skip(firstOf(date))) : C.mondayOf(date);
    const end = cal.view === 'month' ? C.addDays(C.mondayOf(firstOf(date)), 41) : C.addDays(start, 6);
    cal.from = skip(start); cal.to = skip(end, -1);
  }
  if (++cal.turns > 100) { throw new Error('the calendar turns forever'); }
  cal.opts.onRangeChange({ view: cal.view, from: cal.from, to: cal.to, date: cal.cur });
}
const shiftMonth = n => { const d = new RealDate(firstOf(cal.cur) + 'T00:00:00Z'); d.setUTCMonth(d.getUTCMonth() + n); return d.toISOString().slice(0, 10); };
const turn = n => (cal.view === 'day' ? build(C.addDays(cal.cur, n), n) : build(cal.view === 'month' ? shiftMonth(n) : C.addDays(C.mondayOf(cal.cur), 7 * n)));
global.window = { document: global.document, innerWidth: S.width || 1280, addEventListener: (ev, fn) => { listeners[ev] = fn; }, showToast: () => {},
  localStorage: { getItem: () => (S.filters ? JSON.stringify(S.filters) : null), setItem: () => {} },
  DitenCalendar: { DRAG_TYPE: 'x', create: (host, opts) => {
    cal.opts = opts; cal.view = opts.view; cal.events = opts.events;
    build(opts.date);
    return {
      calendar: {
        setOption: (k, v) => { if (k !== 'weekends') { return; } cal.sets.push(v); if (cal.weekends !== v) { cal.weekends = v; build(cal.cur); } },
        gotoDate: d => build(d), today: () => build(new Date().toISOString().slice(0, 10)), prev: () => turn(-1), next: () => turn(1),
        changeView: (type, d) => { cal.view = TYPES[type]; build(d || cal.cur); }, updateSize: () => {}
      },
      setEditable: () => {}, setData: events => { cal.events = events; }, date: () => cal.cur
    };
  } } };
global.window.VisitWorkspaceCore = C;
global.window.VisitPlanningTargetsCore = require(dir + '/VisitPlanning/targets-core.js');
require(dir + '/VisitPlanning/format.js');
global.window.VisitWorkspaceL10n = { MonthVisits: '{0} ziyaret', DayLoad: '{0} · {1}', HoursShort: '{0} sa' };
require(dir + '/VisitWorkspace/visit-workspace.js');

const settle = () => new Promise(r => setTimeout(r, 40));
const click = async id => { el(id).l.click(); await settle(); };
const view = async v => { listeners.root.click({ target: { closest: q => (q === '[data-view]' ? { getAttribute: () => v } : null) } }); await settle(); };
/** What the reader sees: the day columns / cells drawn and the events that fall on one of them. */
const shot = () => {
  const columns = [];
  for (let d = cal.from; d <= cal.to; d = C.addDays(d, 1)) { if (!hidden(d)) { columns.push(d); } }
  return { title: el('vw-range-title').textContent, view: cal.view, weekends: cal.weekends, columns, sets: cal.sets.slice(),
    cards: cal.events.filter(e => columns.indexOf(e.date || String(e.startUtc).slice(0, 10)) > -1).map(e => cal.opts.renderExtras({ id: e.id })) };
};
const puts = () => calls.filter(c => c.method === 'PUT').map(c => c.body.dayPins.pins[0]);

(async () => {
  await settle();
  const out = {};
  const listShot = () => ({ title: el('vw-range-title').textContent, tabs: (el('vw-day-list').innerHTML.match(/data-day="[^"]+"/g) || []).map(x => x.slice(10, -1)), html: el('vw-day-list').innerHTML });
  if (S.width) {
    out.first = listShot();
    listeners.root.click({ target: { closest: q => (q === '.vw-list-day' ? { getAttribute: () => '2026-12-26' } : null) } });
    out.saturday = listShot();
    await click('vw-next');
    out.next = listShot();
  } else {
    out.first = shot();
    if (scenario === 'weekendVisit' || scenario === 'todaySaturday') { await click('vw-next'); out.next = shot(); await click('vw-prev'); out.back = shot(); }
    if (scenario === 'weekdayOnly') { await click('vw-mode-plan'); await click('vw-mode-execute'); out.again = shot(); }
    if (scenario === 'filtered') { el('vw-filter-product').l.change({ target: { value: 'p1' } }); await settle(); out.changed = shot(); }
    if (scenario === 'todayButtonWeek') { await click('vw-next'); await click('vw-next'); out.away = shot(); await click('vw-today'); out.today = shot(); }
    if (scenario === 'todayButtonDay') { await view('day'); await click('vw-today'); await click('vw-next'); await click('vw-next'); await click('vw-next'); out.away = shot(); await click('vw-today'); out.today = shot(); }
    if (scenario === 'todayButtonMonth') { await view('month'); await click('vw-next'); await click('vw-next'); out.away = shot(); await click('vw-today'); out.today = shot(); }
    if (scenario === 'dayBack') { await view('day'); await click('vw-today'); out.monday = shot(); await click('vw-prev'); out.sunday = shot(); await click('vw-prev'); out.saturday = shot(); }
    const steps = { mondayBack: ['vw-prev', 'vw-next'], saturdayBack: Array(6).fill('vw-prev'), sundayNext: ['vw-next', 'vw-prev'], fridayNext: ['vw-next', 'vw-prev'] }[scenario];
    if (steps) {
      await view('day'); await click('vw-today');
      out.days = [cal.from];
      for (const id of steps) { await click(id); out.days.push(cal.from); }
    }
    if (scenario === 'phoneAndBack') {
      const resize = async w => { global.window.innerWidth = w; listeners.resize(); await settle(); };
      await resize(375); await click('vw-next'); await click('vw-next'); await resize(1280);
      out.back = shot();
    }
    if (scenario === 'month' || scenario === 'monthClosed' || scenario === 'monthStartsOnSaturday') {
      await view('month'); out.month = shot();
      await view('week'); out.week = shot();
      out.reads = calls.filter(c => c.url.startsWith('/api/calendar')).map(c => c.url.split('?')[1]);
    }
    if (scenario === 'drops') {
      await click('vw-mode-plan');
      const move = async day => { let reverted = false; cal.opts.onEventMove({ id: 'k0', allDay: false, startUtc: day + 'T11:00:00Z', revert: () => { reverted = true; } }); await settle(); return { reverted, puts: puts().length }; };
      const drop = async day => { cal.opts.onExternalDrop({ itemId: C.dragItem('t9', 'acc1'), allDay: false, date: day, startUtc: day + 'T11:00:00Z' }); await settle(); return { puts: puts().length }; };
      out.dropSaturday = await drop('2026-12-26'); out.dropSunday = await drop('2026-12-27');
      out.moveSaturday = await move('2026-12-26'); out.moveSunday = await move('2026-12-27');
      out.dropFriday = await drop('2026-12-25'); out.moveThursday = await move('2026-12-24'); // the weekday control
      out.pins = puts().map(p => p.date);
    }
  }
  process.stdout.write(JSON.stringify(out));
})().catch(e => { console.error(e); process.exit(1); });
