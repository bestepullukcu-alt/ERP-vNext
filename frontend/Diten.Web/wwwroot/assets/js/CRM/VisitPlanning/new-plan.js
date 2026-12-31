/**
 * WP-VP-4B (MK-1, brief §2) — the "New plan" right-hand drawer, shared by the list and the detail.
 *   - Period (MOD-0155-FU10 DL-3): every period of the tenant that is not over and not closed, as "name (code)" — the
 *     server does not tell a period's country, so there is no country field. It is chosen automatically only when exactly
 *     ONE period covers today; with several, or with only future ones, the person chooses. When the server still refuses
 *     one (closed / gone meanwhile), the drawer says so and reads the periods again.
 *   - Opening week: every week of the period that is NOT over yet (a past week is never listed — E7-B5); default = the
 *     current week, else the period's first open week.
 *   - Rep: the signed-in person (resources/me), read-only. No audience or play picker at all (K-3, K-4).
 *   - One plan per rep + period: an existing plan is announced up front and on the server's 409
 *     planning_session_exists, with "Go to plan" (the id from the answer). Up front it is the SAME plan the server would
 *     name (E4-4B-1): the OLDEST not-archived plan of the rep + period.
 * Opens from any [data-vp-new-plan] element or window.VisitPlanningNewPlan.open().
 */
(function (window, document) {
    'use strict';
    const drawer = document.getElementById('vp-new-plan-drawer');
    if (!drawer) return;

    const L = window.L10n || {};
    const base = '/CRM/VisitPlanning/api';
    const el = id => document.getElementById(id);
    const esc = s => { const d = document.createElement('div'); d.textContent = s == null ? '' : String(s); return d.innerHTML; };

    const api = (path, options) => {
        options = options || {};
        options.credentials = 'same-origin';
        options.headers = Object.assign({ Accept: 'application/json', 'Content-Type': 'application/json' }, options.headers || {});
        return fetch(base + path, options).then(r => r.text().then(t => { let b = null; try { b = t ? JSON.parse(t) : null; } catch (e) { b = null; } return { ok: r.ok, status: r.status, body: b }; }));
    };
    const items = body => { if (!body) return []; const d = body.data !== undefined ? body.data : body; return Array.isArray(d) ? d : (d && Array.isArray(d.items) ? d.items : []); };

    // ── dates (local days) ──
    const day = v => { const d = new Date(v); if (isNaN(d)) return null; d.setHours(0, 0, 0, 0); return d; };
    const today = () => { const d = new Date(); d.setHours(0, 0, 0, 0); return d; };
    const mondayOf = date => { const d = new Date(date); d.setHours(0, 0, 0, 0); d.setDate(d.getDate() - ((d.getDay() + 6) % 7)); return d; };
    const ymd = d => d.getFullYear() + '-' + String(d.getMonth() + 1).padStart(2, '0') + '-' + String(d.getDate()).padStart(2, '0');
    const isoWeek = date => { const d = new Date(date); d.setHours(0, 0, 0, 0); d.setDate(d.getDate() + 3 - ((d.getDay() + 6) % 7)); const w1 = new Date(d.getFullYear(), 0, 4); return 1 + Math.round(((d - w1) / 86400000 - 3 + ((w1.getDay() + 6) % 7)) / 7); };
    const dm = d => window.VisitPlanningFormat.dayMonth(d); // WP-VP-4H — the app's language

    /** The period's weeks a plan may OPEN on: Monday-weeks touching the period whose Sunday is today or later — a week
     *  that is already over is never listed. */
    const openingWeeks = (period, now) => {
        const out = [];
        if (!period || !period.start || !period.end) return out;
        for (let mon = mondayOf(period.start); mon <= period.end; mon = new Date(mon.getTime() + 7 * 86400000)) {
            const sun = new Date(mon.getTime() + 6 * 86400000);
            if (sun < now) continue; // already over (E7-B5)
            const shownEnd = sun > period.end ? period.end : sun;
            out.push({ value: ymd(mon), mon: new Date(mon), sun, label: (L.WeekNumberLabel || '{0}. Hafta').replace('{0}', isoWeek(mon)) + ' · ' + dm(mon) + ' – ' + dm(shownEnd) });
        }
        return out;
    };
    /** Only periods that are active today or still ahead, and not closed. */
    const openPeriods = (periods, now) => periods.filter(p => p.end && p.end >= now && p.cycleStatus !== 'closed').sort((a, b) => a.start - b.start);
    /** The one period that covers today; null when none or several do — then nothing is chosen for the person. */
    const currentPeriod = (list, now) => {
        const current = list.filter(p => p.start <= now && now <= p.end);
        return current.length === 1 ? current[0] : null;
    };

    /** "name (code)": two countries' periods of the same name stay apart. Isolated, so the bracket stays put in RTL. */
    const periodLabel = p => {
        const name = p.cycleName || p.cycleCode || p.name || p.cyclePeriodId || p.id;
        return window.VisitPlanningFormat.isolate(p.cycleCode && p.cycleCode !== name ? name + ' (' + p.cycleCode + ')' : name);
    };

    let periods = [], me = null, plans = [], loaded = null;

    const loadPeriods = () => api('/cycle-periods').then(r => {
        if (!r.ok) return; // a failed re-read keeps the list it had
        periods = items(r.body).map(p => ({
            id: p.cyclePeriodId || p.id,
            label: periodLabel(p),
            cycleStatus: String(p.cycleStatus || '').toLowerCase(),
            start: day(p.startDate || p.start), end: day(p.endDate || p.end)
        })).filter(p => p.id && p.start && p.end);
    }).catch(() => { });

    const load = () => loaded || (loaded = Promise.all([
        loadPeriods(),
        api('/me').then(r => { me = ((r.body && r.body.data && r.body.data.items) || [])[0] || null; }).catch(() => { me = null; }),
        api('/sessions').then(r => { plans = items(r.body); }).catch(() => { plans = []; })
    ]));

    // The server's rule (3A, CreatePlanningSession 409): the OLDEST not-archived plan of the rep + period.
    const existingPlanFor = periodId => plans
        .filter(s => (s.cyclePeriodId === periodId)
            && String(s.status || '').toLowerCase() !== 'archived'
            && (!me || !me.resourceId || String(s.resourceId || '').toLowerCase() === String(me.resourceId).toLowerCase()))
        .sort((a, b) => String(a.createdAt || '').localeCompare(String(b.createdAt || '')))[0];

    const showExists = id => {
        const box = el('vp-np-exists'); if (!box) return;
        box.classList.toggle('d-none', !id);
        const go = el('vp-np-goto'); if (go && id) go.setAttribute('href', '/CRM/VisitPlanning/Details/' + encodeURIComponent(id));
        el('vp-np-save').disabled = !!id || !el('vp-np-period').value || !el('vp-np-week').value;
    };
    const showError = text => { const b = el('vp-np-error'); if (b) { b.textContent = text || ''; b.classList.toggle('d-none', !text); } };

    const renderWeeks = () => {
        const p = periods.find(x => x.id === el('vp-np-period').value);
        const now = today();
        const weeks = openingWeeks(p, now);
        const sel = el('vp-np-week');
        sel.innerHTML = weeks.map(w => '<option value="' + esc(w.value) + '">' + esc(w.label) + '</option>').join('');
        const current = weeks.find(w => now >= w.mon && now <= w.sun);
        if (current) sel.value = current.value; else if (weeks.length) sel.value = weeks[0].value;
        const existing = p ? existingPlanFor(p.id) : null;
        showExists(existing ? (existing.planningSessionId || existing.id) : null);
    };
    const renderPeriods = () => {
        const list = openPeriods(periods, today());
        const sel = el('vp-np-period');
        const current = currentPeriod(list, today());
        // No automatic choice → an empty option first, chosen: the save button stays off until the person picks a period.
        sel.innerHTML = (list.length && !current ? '<option value=""></option>' : '')
            + list.map(p => '<option value="' + esc(p.id) + '">' + esc(p.label) + '</option>').join('');
        sel.value = current ? current.id : '';
        el('vp-np-no-period').classList.toggle('d-none', list.length > 0);
        el('vp-np-period-hint').classList.toggle('d-none', !current); // "active period selected" — only when it was
        sel.disabled = list.length === 0;
        renderWeeks();
    };
    const renderRep = () => { el('vp-np-rep').value = me ? (me.displayName || me.resourceId || '—') : '—'; };

    /** Reads the periods again and redraws the choices. */
    const reloadPeriods = () => loadPeriods().then(renderPeriods);
    // The server's refusals of the period itself: gone (404), closed or over (409).
    const PERIOD_REFUSALS = ['planning_session_period_not_found', 'planning_session_period_not_open'];

    const save = () => {
        showError('');
        const periodId = el('vp-np-period').value, week = el('vp-np-week').value;
        if (!periodId || !week) return;
        const btn = el('vp-np-save'); btn.disabled = true;
        // A new plan starts with no targets; the server writes the signed-in rep as its resource.
        api('/sessions', {
            method: 'POST',
            body: JSON.stringify({ cyclePeriodId: periodId, targetWeekStart: week, selectedAccountIds: [], selectedPharmacyIds: [], selectedContacts: [] })
        }).then(r => {
            if (r.ok && r.body && r.body.data) {
                window.location.assign('/CRM/VisitPlanning/Details/' + encodeURIComponent(r.body.data) + '?week=' + encodeURIComponent(week));
                return;
            }
            const errors = (r.body && r.body.errors) || [];
            if (r.status === 409 && errors[0] === 'planning_session_exists') {
                showExists((r.body && r.body.data) || errors[2]); // "You already have a plan for this period" → Go to plan
                return;
            }
            if (PERIOD_REFUSALS.indexOf(errors[0]) > -1) {
                showError(L.NewPlanPeriodNotOpen || L.ErrorOccurred);
                return reloadPeriods(); // redraws the choices and the button; the drawer stays open
            }
            btn.disabled = false;
            showError(errors.length ? errors.join(' · ') : (L.ErrorOccurred || ('HTTP ' + r.status)));
        });
    };

    const open = () => {
        showError('');
        const canvas = window.bootstrap ? window.bootstrap.Offcanvas.getOrCreateInstance(drawer) : null;
        if (canvas) canvas.show();
        load().then(() => { renderRep(); renderPeriods(); });
    };

    // A refusal belongs to the choice that was refused: another choice clears its text (reloadPeriods redraws, it does not).
    el('vp-np-period')?.addEventListener('change', () => { showError(''); el('vp-np-period-hint').classList.add('d-none'); renderWeeks(); });
    el('vp-np-week')?.addEventListener('change', () => { showError(''); const p = el('vp-np-period').value; const ex = existingPlanFor(p); showExists(ex ? (ex.planningSessionId || ex.id) : null); });
    el('vp-np-save')?.addEventListener('click', save);
    document.addEventListener('click', e => { const t = e.target.closest('[data-vp-new-plan]'); if (t) { e.preventDefault(); open(); } });

    window.VisitPlanningNewPlan = Object.freeze({ open, openingWeeks, openPeriods });
})(window, document);
