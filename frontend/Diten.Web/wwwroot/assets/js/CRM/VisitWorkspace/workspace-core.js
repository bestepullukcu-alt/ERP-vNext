/**
 * WP-VW-W2 (WEB-a) — the Visit Workspace's PURE rules: no DOM, no fetch of its own (the two-step save takes the
 * page's post function). Loaded before visit-workspace.js; the Web tests run these functions in Node.
 *
 *   STATUSES / statusStyle(code)      the 10 work statuses (W1 9 + draft) → tone, icon, dashed / faded / strike / locked
 *   countdown(deadline, nowMs)        hours + minutes left to reportDeadline (null when no deadline)
 *   showsCountdown(status)            missed / report_missing carry the countdown
 *   layoutFor(width)                  'list' under 768 px (the phone's day list), 'grid' otherwise
 *   actionsFor(visit, today, perms)   the detail panel's actions by status
 *   noteState(reason, note, max)      the note rule: requiresNote ⇒ required; counter; too long
 *   canSave(kind, form, max)          the dialog's Save button
 *   saveNotDone(post, form)           not done / reschedule = TWO calls; the second only when the first succeeded
 *   errorKey(codes) / errorText(...)  CRM refusal codes → the user's language
 *   contentRoles(items)               "what do I present": the first product promo, the others reminders
 *   filterVisits / loadFilters / saveFilters   the filters (remembered in the browser, never required)
 *   capacity(planned, cap), weekWindow(monday), lastReportOf(visits, visit), eventOf(visit, editable), unplannedBody(...)
 * WP-VW-W2 (WEB-b) — Plan mode:
 *   canPlanWeek(week, mode)           only a DRAFT week in Plan mode is edited; approved / past / Execute = read-only
 *   pinFromDrop(drop) / roundToStep   a calendar drop → the day pin: the day + the start on the 15-minute grid; all day = no time
 *   pinsWith(current, target, pin)    the week's pins after one visit pin (the update REPLACES that week's pins)
 *   pinKey / pinText / pinMoveCode    the pin codes (7) → the user's language; a moved time pin's likely reason
 *   dragItem / parseDragItem          a Targets row on the drag
 *   accountOptions(visits)            the institution filter: accountDisplayName ONLY (never a doctor's name)
 *   unplacedRows(week, L)             the "N visits did not fit" list (weeks[].unplaced[])
 *   sessionVersionOf(week)            the version approve / reopen expects (weeks[].sessionVersion), null = read it
 *   weekStateOfSession(session, ws)   W6-FIX-e (G-16) — the week's state from the planning session read (weeks[].status),
 *                                     in the calendar's words (the CRM's StateOf: empty → none); null = not in the session
 * WP-VW-W2 (WEB-c) — the mockup's look (pure; the page only draws what these say):
 *   cardModel(v, ctx)                 a calendar card: status look, time, name, institution, product chips (promo filled /
 *                                     reminder outlined), the bottom line ("report in 31 h", "mark within 3 h", "→ 13 Oct",
 *                                     locked) and the compact form (time + name) for a short visit or a narrow column
 *   compactCard(minutes, narrow)      the compact threshold
 *   stepMinutes(item) / estimate(v)   the duration rule (user decision): the content steps' minutes when EVERY product has
 *                                     them, else the planned visit length, else nothing
 *   monthCell(visits, date)           the month view's day: visit count + one dot per status present
 *   dialogTabs(v, today, perms)       the one E2 dialog's tabs (cancel · not done · reschedule) and which are enabled
 *   dayHead(day, count, today)        a day column's head: today, the fill bar, "N visits · X h free"
 *   LEGEND                            the legend's statuses
 *   productDistribution(visits)       the selection summary's "TUTUKON 12 · ALMIBA 10"
 *   alertFor(v, nowMs)                the detail panel's status box (title + text keys)
 * WP-VW-W3-FIX-2:
 *   noContentReason(item)             a step-less product's reason (no_approved_content | ambiguous_journey)
 *   journeyBadge(count)               the "apply products" sign: 0 → 'none', >1 → 'several', else none
 * WP-VW-W3 (WEB-a) — start the visit (E3) and the in_progress status:
 *   in_progress                       a started, unfinished visit (info tone + a pulse dot, "N min" on the card)
 *   minutesSince(iso, nowMs) / clockOf(iso, offset)   the running minutes; the server start instant as hh:mm
 *   canStart(v, perms) / visitActions(v, today, perms)   today + approved + no execution => Start (+ not done /
 *                                     reschedule / cancel); in_progress => back to the presentation + finish; else W2
 *   presentationUrl(base, id, summary)   /CRM/VisitPresentation?plannedVisitId=...[&phase=summary]
 *   reportUrl(base, id)                  /CRM/VisitReport?plannedVisitId=... (W4: the report wizard v2)
 *   evidenceNeeds(policy) / startMissing(policy, ev) / canBegin(policy, ev)   the E3 Start button: the tenant
 *                                     setting (contract.policy) x what is still missing (photo, location)
 *   locationView(loc, policy)         the location box: pending / ok / inaccurate / denied / unavailable / timeout
 *   startFields(id, ev)               the POST start multipart fields (numbers in the invariant culture)
 *   photoSize(w, h) / PHOTO_*         the JPEG: the longest edge 1600 px, quality 0.85
 *   cameraConstraints(layout) / cameraErrorKey(err)   the phone's back camera; a refused / missing camera
 *   startError(response)              a refused start -> the key in the user's language (+ the distance when far)
 *
 * WP-VW-W3E (W3E-WEB-a) — the institution QR at the start (S1–S8); with qrMode off (or no setting) NOTHING changes:
 *   qrMode(policy, kind)              'off' | 'optional' | 'required' (a remote visit is always 'off')
 *   qrView(check, mode)               a qr-check answer -> the box state: ok | wrong | invalid | unverifiable | noPrinted | idle
 *   qrNoCodeState(mode, check)        "I can't find the code" -> nocodeOpt | nocodeReq | noPrinted
 *   qrSatisfied(mode, qr)             may the required QR let the start go (ok, noPrinted, scanned-unchecked)
 *   showDeviceLine(policy)            S7: antiFraudMode = flag (a browser is never verified)
 * WP-VW-W4-FIX-i — a weekend visit is visible:
 *   isWeekend(day)                    Saturday / Sunday
 *   weekRange(monday) / monthGrid(day)   the shown range: the seven days / the month's six rows, weekend included
 *   showWeekend(visits, range, today) are the Saturday / Sunday columns open (a visit there, or today is one of them)
 * Reason codes / labels are NOT here: they come from the reference set (GET reasons), never a local list.
 */
(function (root, factory) {
    'use strict';
    const api = factory();
    if (typeof module === 'object' && module.exports) { module.exports = api; }
    if (root) { root.VisitWorkspaceCore = api; }
}(typeof window !== 'undefined' ? window : globalThis, function () {
    'use strict';

    // ── statuses (W1 priority order, then the workspace-only draft) ──────────────────────────────────────────
    // WP-VW-W3 (WEB-a) — in_progress sits BEFORE today (W3-BE-a: a started, unfinished visit, even on a later day).
    const STATUSES = ['cancelled', 'not_done', 'rescheduled', 'reported', 'expired', 'report_missing', 'missed', 'in_progress', 'today', 'planned', 'draft'];

    const STYLE = {
        cancelled: { tone: 'muted', icon: 'bx-block', strike: true },
        not_done: { tone: 'muted', icon: 'bx-x-circle' },
        rescheduled: { tone: 'muted', icon: 'bx-calendar-edit' },
        reported: { tone: 'success', icon: 'bx-check-circle' },
        expired: { tone: 'danger', icon: 'bx-lock-alt', locked: true },
        report_missing: { tone: 'warning', icon: 'bx-time-five' },
        missed: { tone: 'danger', icon: 'bx-error-circle' },
        in_progress: { tone: 'info', icon: 'bx-radio-circle-marked', live: true },
        today: { tone: 'today', icon: 'bx-play-circle' },
        planned: { tone: 'planned', icon: 'bx-calendar-check' },
        draft: { tone: 'draft', icon: 'bx-edit-alt', dashed: true, faded: true }
    };

    /** A status → its card look. An unknown code reads as planned (never a blank card). */
    const statusStyle = code => {
        const known = Object.prototype.hasOwnProperty.call(STYLE, code);
        const s = STYLE[known ? code : 'planned'];
        return {
            code: known ? code : 'planned',
            tone: s.tone,
            icon: s.icon,
            dashed: !!s.dashed,
            faded: !!s.faded,
            strike: !!s.strike,
            locked: !!s.locked,
            live: !!s.live,
            labelKey: 'Status_' + (known ? code : 'planned'),
            cssClass: 'vw-st-' + (known ? code : 'planned')
        };
    };

    // ── countdown ────────────────────────────────────────────────────────────────────────────────────────────
    const showsCountdown = status => status === 'missed' || status === 'report_missing';

    /** Time left to <paramref deadline> (ISO). Passed ⇒ { passed: true, hours: 0, minutes: 0 }. */
    const countdown = (deadline, nowMs) => {
        if (!deadline) { return null; }
        const end = Date.parse(deadline);
        if (isNaN(end)) { return null; }
        const left = end - nowMs;
        if (left <= 0) { return { passed: true, hours: 0, minutes: 0, totalMinutes: 0 }; }
        const total = Math.floor(left / 60000);
        return { passed: false, hours: Math.floor(total / 60), minutes: total % 60, totalMinutes: total };
    };

    // ── layout ───────────────────────────────────────────────────────────────────────────────────────────────
    const PHONE_MAX = 768;
    const layoutFor = width => (typeof width === 'number' && width < PHONE_MAX ? 'list' : 'grid');

    // ── detail panel actions ────────────────────────────────────────────────────────────────────────────────
    /**
     * By status (WP-VW-W2 WEB-a): today / planned → cancel (+ result today); missed → not done, reschedule;
     * report_missing → send the report; expired → locked (information only); draft → plan. perms = { manage, record }.
     */
    const actionsFor = (visit, today, perms) => {
        const p = perms || {};
        const status = visit && visit.workStatus;
        const out = [];
        if (!visit) { return out; }
        if (status === 'today' || status === 'planned') {
            if (p.manage && visit.plannedVisitId && visit.plannedDate >= today) { out.push('cancel'); }
            if (status === 'today' && visit.plannedVisitId) { out.push('result'); }
        } else if (status === 'missed') {
            if (p.record && visit.plannedVisitId) { out.push('notDone', 'reschedule'); }
        } else if (status === 'report_missing') {
            out.push('sendReport');
        } else if (status === 'expired') {
            out.push('locked');
        } else if (status === 'draft') {
            out.push('plan');
        }
        return out;
    };

    // ── dialogs ──────────────────────────────────────────────────────────────────────────────────────────────
    const DEFAULT_NOTE_MAX = 500;

    /** The note rule of a reason: requiresNote ⇒ required; a counter; over the limit ⇒ invalid. */
    const noteState = (reason, note, max) => {
        const limit = max || DEFAULT_NOTE_MAX;
        const text = String(note || '').trim();
        const required = !!(reason && reason.requiresNote);
        const tooLong = text.length > limit;
        return { required, length: text.length, max: limit, tooLong, valid: !tooLong && (!required || text.length > 0) };
    };

    /** kind = cancel | notDone | reschedule; form = { reason, note, date }. */
    const canSave = (kind, form, max) => {
        const f = form || {};
        if (!f.reason || !f.reason.code) { return false; }
        if (!noteState(f.reason, f.note, max).valid) { return false; }
        if (kind === 'reschedule' && !f.date) { return false; }
        return true;
    };

    const OUTCOME = { notDone: 'missed', reschedule: 'rescheduled' };

    /**
     * Not done / reschedule = TWO calls (Sözleşme eki): 1) the outcome as a draft, 2) the submit that finalises it (the
     * reschedule's new visit is born here). The second runs ONLY when the first succeeded; a repeated Save is safe (the
     * first overwrites the draft, the second finalises; inside 60 min the second is a no-op). Only reasonNote is sent.
     * post(path, body) → Promise<{ ok, status, body }>.  Resolves { ok, step, response }.
     */
    const saveNotDone = (post, form) => {
        const outcome = OUTCOME[form.kind];
        const first = {
            plannedVisitId: form.plannedVisitId,
            executionOutcome: outcome,
            reasonCode: form.reasonCode,
            reasonNote: form.reasonNote ? String(form.reasonNote).trim() : null
        };
        if (outcome === 'rescheduled') { first.rescheduleToDate = form.rescheduleToDate; }
        return Promise.resolve(post('/outcome', first)).then(r1 => {
            if (!r1 || !r1.ok) { return { ok: false, step: 1, response: r1 }; }
            return Promise.resolve(post('/reports', { plannedVisitId: form.plannedVisitId, executionOutcome: outcome }))
                .then(r2 => ({ ok: !!(r2 && r2.ok), step: 2, response: r2 }));
        });
    };

    // ── refusal codes → user text ─────────────────────────────────────────────────────────────────────────────
    const ERROR_CODES = [
        'visit_report_deadline_passed', 'visit_report_plan_cancelled', 'visit_reason_invalid',
        'visit_reason_note_required', 'visit_reason_note_too_long', 'visit_reschedule_date_invalid',
        'visit_report_reschedule_date_invalid', 'visit_reschedule_already_applied', 'visit_cancel_past_day',
        'unplanned_visit_today_only', 'reference_data_unavailable', 'visit_report_edit_window_closed',
        'visit_report_invalid_transition', 'resource_not_caller', 'visit_reason_applies_to_invalid',
        'visit_not_yet_due', 'planned_visit_invalid_transition', 'planned_visit_overlap',
        'planned_visit_duplicate_same_day_type', 'planned_visit_time_window_invalid', // W4-FIX-c — the unplanned visit
        // WP-VW-W4-FIX-e — the products of an unplanned visit and the extra products (the detail panel)
        'planned_visit_products_too_many', 'planned_visit_extra_products_draft', 'planned_visit_extra_products_closed',
        'planned_visit_extra_products_locked_in_progress', 'planned_visit_extra_products_in_plan',
        'planned_visit_extra_products_too_many', 'planned_visit_extra_products_duplicate', 'planned_visit_concurrency_conflict',
        'planned_visit_depth_invalid', 'planned_visit_depth_unplanned_only' // WP-VW-W4-FIX-g — the short visit
    ];

    /** The first known code in an envelope's errors (the CRM puts the code next to the message). */
    const errorKey = codes => {
        const list = Array.isArray(codes) ? codes : [];
        const hit = list.find(c => ERROR_CODES.indexOf(c) > -1);
        return hit ? 'Err_' + hit : null;
    };

    /** The user's text for a failed response: the mapped code, else the generic failure (never a raw code). */
    const errorText = (response, L) => {
        const labels = L || {};
        const errors = response && response.body && Array.isArray(response.body.errors) ? response.body.errors : [];
        const key = errorKey(errors);
        if (key && labels[key]) { return labels[key]; }
        if (response && response.status === 503) { return labels.Err_reference_data_unavailable || labels.ActionFailed || ''; }
        return labels.ActionFailed || '';
    };

    // ── content ──────────────────────────────────────────────────────────────────────────────────────────────
    const productLabel = c => (c && (c.productName || c.productCode)) || '';

    /** "What do I present": the first product is the promo, the others reminders (the mockup rule). */
    const contentRoles = items => (items || []).map((c, i) => ({ name: productLabel(c), roleKey: i === 0 ? 'RolePromo' : 'RoleReminder' }));

    /** WP-VW-W3-FIX-2 — why a planned product has no content: its first frozen no_approved_content / ambiguous_journey
     *  warning, else no_approved_content. */
    const noContentReason = item => {
        const found = ((item && item.warnings) || []).find(w => w === 'no_approved_content' || w === 'ambiguous_journey');
        return found || 'no_approved_content';
    };

    /** WP-VW-W3-FIX-2 — the "apply products" dialog's sign for one product (never a block): 0 published journeys →
     *  'none', several → 'several', one or unknown (the read failed) → null (no badge). */
    const journeyBadge = count => (typeof count !== 'number' ? null : count === 0 ? 'none' : count > 1 ? 'several' : null);

    // ── filters ──────────────────────────────────────────────────────────────────────────────────────────────
    /** f = { statuses: [], accountId, productId } — empty = everything EXCEPT cancelled (W2 closing, CT 2026-10-12: a
     * cancelled visit sat on top of the live / draft cards; it shows when "cancelled" is picked in the status filter). */
    const filterVisits = (visits, f) => {
        const filter = f || {};
        const statuses = filter.statuses || [];
        return (visits || []).filter(v =>
            (statuses.length === 0 ? v.workStatus !== 'cancelled' : statuses.indexOf(v.workStatus) > -1)
            && (!filter.accountId || v.accountId === filter.accountId)
            && (!filter.productId || (v.plannedContent || []).some(c => c.productId === filter.productId)));
    };

    const FILTER_KEY = 'diten.crm.visitWorkspace.filters';

    /** The remembered filters; storage may be absent or throw (private window) — then nothing is remembered. */
    const loadFilters = storage => {
        try {
            const raw = storage && storage.getItem(FILTER_KEY);
            const parsed = raw ? JSON.parse(raw) : null;
            if (!parsed || typeof parsed !== 'object') { return { statuses: [], accountId: '', productId: '' }; }
            return {
                statuses: Array.isArray(parsed.statuses) ? parsed.statuses.filter(s => STATUSES.indexOf(s) > -1) : [],
                accountId: typeof parsed.accountId === 'string' ? parsed.accountId : '',
                productId: typeof parsed.productId === 'string' ? parsed.productId : ''
            };
        } catch (e) {
            return { statuses: [], accountId: '', productId: '' };
        }
    };

    const saveFilters = (storage, f) => {
        try { if (storage) { storage.setItem(FILTER_KEY, JSON.stringify(f || {})); } return true; } catch (e) { return false; }
    };

    // ── weeks / days ─────────────────────────────────────────────────────────────────────────────────────────
    const pad = n => String(n).padStart(2, '0');
    const ymd = d => d.getUTCFullYear() + '-' + pad(d.getUTCMonth() + 1) + '-' + pad(d.getUTCDate());
    const addDays = (day, n) => { const d = new Date(day + 'T00:00:00Z'); d.setUTCDate(d.getUTCDate() + n); return ymd(d); };
    const mondayOf = day => { const d = new Date(day + 'T00:00:00Z'); return addDays(day, -((d.getUTCDay() + 6) % 7)); };

    /** The read window around a week: two weeks back, two ahead (35 days ≤ the 42-day limit). */
    const weekWindow = monday => ({ from: addDays(monday, -14), to: addDays(monday, 20) });

    // ── the weekend columns (WP-VW-W4-FIX-i) ─────────────────────────────────────────────────────────────────
    const isWeekend = day => { const d = new Date(day + 'T00:00:00Z').getUTCDay(); return d === 0 || d === 6; };
    const weekRange = monday => ({ from: monday, to: addDays(monday, 6) });

    /** The month's grid as the calendar draws it WITH its weekends: six rows from the first day's Monday (42 days, the
     *  read's limit). With the weekends off a month that starts on one loses that row, so the range on screen cannot tell. */
    const monthGrid = day => { const from = mondayOf(day.slice(0, 7) + '-01'); return { from, to: addDays(from, 41) }; };

    /** Saturday and Sunday open only when needed (K-i1): a visit on one of them in the range, or today is one of them.
     *  visits = ALL the read's visits, before the reader's filters (K-i2). */
    const showWeekend = (visits, range, today) => {
        const open = day => day >= range.from && day <= range.to && isWeekend(day);
        return open(today) || (visits || []).some(v => open(v.plannedDate));
    };

    /** The capacity bar: planned / capacity in percent (an empty capacity is 0 %, over 100 % is flagged). */
    const capacity = (planned, cap) => {
        const p = Math.max(0, planned || 0);
        const c = Math.max(0, cap || 0);
        const pct = c === 0 ? 0 : Math.round((p / c) * 100);
        return { pct: Math.min(100, pct), over: c > 0 && p > c, raw: pct };
    };

    const REOPEN_MIN = 10;
    const reopenOk = reason => String(reason || '').trim().length >= REOPEN_MIN;

    /** The same target's latest earlier visit that carries a report (the panel's "from the previous visit"). */
    const lastReportOf = (visits, visit) => (visits || [])
        .filter(v => v !== visit && v.visitReportId && v.targetId === visit.targetId && v.plannedDate < visit.plannedDate)
        .sort((a, b) => (a.plannedDate < b.plannedDate ? 1 : -1))[0] || null;

    const visitKey = v => v.plannedVisitId || v.previewKey;

    /** WP-VW-W4-FIX-n — the institution written beside a target's name: none when it is the same name (a pharmacy visit). */
    const accountBeside = (target, account) => {
        const name = String(account || '').trim();
        return name === String(target || '').trim() ? '' : name;
    };

    /** A visit → a DitenCalendar event (zone UTC: the CRM times are wall clock). No time ⇒ an all-day card. WP-VW-W2
     *  (WEB-b) — editable (dragged to another day / time) only when the host says so: a draft visit in Plan mode. */
    const eventOf = (v, editable) => {
        const time = v.startTime || (v.isPinned ? v.pinnedTime : null);
        const base = { id: visitKey(v), title: v.targetDisplayName || '', kind: 'visit', editable: !!editable, classNames: ['vw-event', statusStyle(v.workStatus).cssClass] };
        if (!time) { return Object.assign(base, { allDay: true, date: v.plannedDate }); }
        const start = v.plannedDate + 'T' + time + ':00Z';
        const minutes = v.durationMinutes || 30;
        const end = v.endTime ? v.plannedDate + 'T' + v.endTime + ':00Z' : new Date(Date.parse(start) + minutes * 60000).toISOString();
        return Object.assign(base, { allDay: false, startUtc: start, endUtc: end });
    };

    /**
     * W4-FIX-c (G-4) — an unplanned visit with a time is a WINDOW: the CRM takes plannedStartTime and plannedEndTime together
     * or neither (planned_visit_time_window_invalid). The end is the start + this default length: the workspace has no
     * contract / tenant visit length to read (the per-doctor availability length is a separate, per-contact read), so the
     * unplanned visit uses a fixed 20 minutes. A window never crosses midnight (the CRM compares HH:mm on the same day).
     */
    const UNPLANNED_MINUTES = 20;
    const endTimeOf = (time, minutes) => {
        const m = /^([01]\d|2[0-3]):([0-5]\d)$/.exec(String(time || ''));
        if (!m) { return null; }
        const end = Math.min(23 * 60 + 59, Number(m[1]) * 60 + Number(m[2]) + (minutes == null ? UNPLANNED_MINUTES : minutes));
        return String(Math.floor(end / 60)).padStart(2, '0') + ':' + String(end % 60).padStart(2, '0');
    };

    /**
     * The unplanned-visit create body: today, the chosen target and time, a generated code, unplanned: true.
     * W4-FIX-c (G-3) — the target is a doctor (a contact id, as before) or { type: 'pharmacy', id: <account id> }.
     * (G-4) — a time sends start + end together; no time sends neither.
     * WP-VW-W4-FIX-e — a doctor with an institution link ({ type: 'contact', id, linkId }) is sent as the
     * 'account-contact-link' target (the CRM derives the institution; no account id from here); the doctor's optional
     * products ([{ productId, role }], in order, at most 5) go as `products`. A pharmacy body is unchanged.
     * WP-VW-W4-FIX-g — a short visit (doctor or pharmacy) adds visitDepth: 'light'; otherwise the field is not sent (= full).
     */
    const UNPLANNED_MAX_PRODUCTS = 5;
    const unplannedBody = (target, today, time, nowMs, products, light) => {
        const t = target && typeof target === 'object' ? target : { type: 'contact', id: target };
        const start = time && endTimeOf(time) ? time : null;
        const pharmacy = t.type === 'pharmacy';
        const link = !pharmacy && t.linkId ? t.linkId : null;
        const body = {
            visitCode: 'UNP-' + today.replace(/-/g, '') + '-' + String(nowMs).slice(-6),
            targetType: pharmacy ? 'pharmacy' : link ? 'account-contact-link' : 'contact',
            targetId: link || t.id,
            plannedDate: today,
            plannedStartTime: start,
            plannedEndTime: start ? endTimeOf(start) : null,
            visitPurpose: 'medical-visit',
            visitType: 'field-visit',
            planStatus: 'planned',
            unplanned: true
        };
        const picked = !pharmacy && Array.isArray(products) ? products.filter(p => p && p.productId).slice(0, UNPLANNED_MAX_PRODUCTS) : [];
        if (picked.length) {
            body.products = picked.map(p => ({ productId: p.productId, role: String(p.role || '').toLowerCase() === 'promo' ? 'promo' : 'non-promo' }));
        }
        if (light) { body.visitDepth = 'light'; }
        return body;
    };

    // ── Plan mode (WP-VW-W2 WEB-b) ───────────────────────────────────────────────────────────────────────────
    /** Plan mode edits ONLY a draft week; an approved or past week — or Execute mode — is read-only (no drag, no drop). */
    const canPlanWeek = (week, mode) => mode === 'plan' && !!week && week.state === 'draft';

    const PIN_STEP = 15;
    const LAST_START = 23 * 60 + 45;
    /** Minutes → the nearest 15-minute mark (a half rounds up). */
    const roundToStep = minutes => Math.round(minutes / PIN_STEP) * PIN_STEP;
    const hhmm = m => pad(Math.floor(m / 60)) + ':' + pad(m % 60);

    /**
     * A calendar drop → the day pin. drop = { allDay, date } (the all-day row: a DAY pin, no time) or { startUtc } /
     * { date, time } (a time slot: the start rounded to the 15-minute grid — the CRM refuses anything off it). The
     * workspace calendar runs in 'UTC' wall clock, so the UTC parts ARE the tenant's day and time.
     */
    const pinFromDrop = drop => {
        if (!drop) { return null; }
        if (drop.allDay) { return drop.date ? { date: drop.date, startTime: null } : null; }
        const iso = drop.startUtc || (drop.date && drop.time ? drop.date + 'T' + drop.time + ':00Z' : null);
        const d = iso ? new Date(iso) : null;
        if (!d || isNaN(d)) { return null; }
        const minutes = roundToStep(d.getUTCHours() * 60 + d.getUTCMinutes());
        return { date: ymd(d), startTime: hhmm(Math.min(minutes, LAST_START)) };
    };

    /** The week's pins after a VISIT pin of `target` on `pin`: its earlier visit pin is replaced, every other pin kept. */
    const pinsWith = (current, target, pin) => (current || [])
        .filter(p => !((p.scope || 'visit') === 'visit' && p.targetType === target.targetType && p.targetId === target.targetId))
        .concat([{ targetType: target.targetType, targetId: target.targetId, contactId: target.contactId || null, date: pin.date, scope: 'visit', startTime: pin.startTime || null }]);

    const PIN_CODES = ['pin_time_invalid', 'pin_time_outside_hours', 'pin_time_conflict', 'pin_time_past_day_end', 'pin_overflow', 'pin_day_full', 'week_already_approved'];
    const pinKey = code => (PIN_CODES.indexOf(code) > -1 ? 'Pin_' + code : null);

    /** A refused pin / selection update → the user's text: the first pin code, else the workspace's refusal text. */
    const pinText = (response, L) => {
        const labels = L || {};
        const errors = response && response.body && Array.isArray(response.body.errors) ? response.body.errors : [];
        const hit = errors.map(pinKey).find(k => k && labels[k]);
        return hit ? labels[hit] : errorText(response, labels);
    };

    /** The calendar read carries no move reason: a time pin that sits EARLIER than asked was pulled back from the day's
     *  end (pin_time_past_day_end), a LATER one lost its time to another pin (pin_time_conflict); null = kept its time. */
    const pinMoveCode = v => (!v || !v.pinnedTime || !v.startTime || v.startTime === v.pinnedTime
        ? null : (v.startTime < v.pinnedTime ? 'pin_time_past_day_end' : 'pin_time_conflict'));

    const DRAG_PREFIX = 'doctor:';
    const dragItem = (contactId, accountId) => DRAG_PREFIX + contactId + '|' + (accountId || '');
    const parseDragItem = s => {
        const m = /^doctor:([^|]+)\|(.*)$/.exec(String(s || ''));
        return m ? { contactId: m[1], accountId: m[2] || null } : null;
    };

    /** The institution filter: { accountId: accountDisplayName } — a visit without accountDisplayName adds nothing (a
     *  doctor's name is never an institution); empty ⇒ the page hides the filter. */
    const accountOptions = visits => {
        const map = {};
        (visits || []).forEach(v => { if (v && v.accountId && v.accountDisplayName) { map[v.accountId] = v.accountDisplayName; } });
        return map;
    };

    /** "N visits did not fit": name, institution and the reason in the user's language (a pin code, a planning reason,
     *  else the generic text). */
    const unplacedRows = (week, L) => {
        const labels = L || {};
        return (week && Array.isArray(week.unplaced) ? week.unplaced : []).map(u => ({
            name: u.displayName || '—',
            account: accountBeside(u.displayName, u.accountDisplayName),
            reason: labels[pinKey(u.reason)] || labels['Reason_' + u.reason] || labels.UnplacedReasonOther || ''
        }));
    };

    const sessionVersionOf = week => (week && typeof week.sessionVersion === 'number' ? week.sessionVersion : null);

    /** W6-FIX-e (G-16) — the week's state as the planning session read reports it (no engine run), in the calendar's
     *  words: GetWorkspaceCalendarHandler.StateOf maps the same display status (past / approved / draft, else none). */
    const weekStateOfSession = (session, weekStart) => {
        const w = (session && Array.isArray(session.weeks) ? session.weeks : []).find(x => x && x.weekStart === weekStart);
        if (!w) { return null; }
        return w.status === 'past' || w.status === 'approved' || w.status === 'draft' ? w.status : 'none';
    };

    // ── WP-VW-W2 (WEB-c) — the mockup's look ────────────────────────────────────────────────────────────────
    const toMinutes = t => { const m = /^(\d{1,2}):(\d{2})/.exec(String(t || '')); return m ? Number(m[1]) * 60 + Number(m[2]) : null; };
    const lengthOf = v => {
        const a = toMinutes(v && v.startTime), b = toMinutes(v && v.endTime);
        if (a != null && b != null && b > a) { return b - a; }
        return v && v.durationMinutes > 0 ? v.durationMinutes : null;
    };

    /**
     * A card turns compact under 25 minutes, or under 45 minutes in a narrow column (Plan mode): time, name and
     * institution only (no chips, no bottom line). Under 25 minutes it is TINY: one line, time + name (the mockup).
     */
    const compactCard = (minutes, narrow) => minutes != null && (minutes < 25 || (!!narrow && minutes < 45));
    const tinyCard = minutes => minutes != null && minutes < 25;

    /** The product's role: the content's own role when it says so, else the order (the first promo, the others reminders). */
    const isPromo = (c, i) => (c && c.role ? String(c.role).toLowerCase() === 'promo' : i === 0);

    /**
     * ctx = { nowMs, narrow, visits } — visits: the read's visits (a rescheduled visit's new date is its successor's).
     * bottom = { key, args } in the user's language, or null.
     */
    /** WP-VW-W4-FIX-g — a short visit (the CRM's visitDepth; a visit without the field is full). */
    const isLight = v => !!v && v.visitDepth === 'light';

    const cardModel = (v, ctx) => {
        const c = ctx || {};
        const st = statusStyle(v && v.workStatus);
        const minutes = lengthOf(v);
        let bottom = null;
        const cd = showsCountdown(st.code) ? countdown(v.reportDeadline, c.nowMs) : null;
        if (st.code === 'report_missing' && cd && !cd.passed) { bottom = { key: 'CardReportLeft', args: [cd.hours] }; }
        else if (st.code === 'missed' && cd && !cd.passed) { bottom = { key: 'CardMarkLeft', args: [cd.hours] }; }
        else if (st.code === 'in_progress' && v.startedAt) { bottom = { key: 'CardLiveMinutes', args: [minutesSince(v.startedAt, c.nowMs)] }; }
        else if (st.code === 'expired' || (st.code === 'missed' && cd && cd.passed)) { bottom = { key: 'CardLocked', args: [] }; }
        else if (st.code === 'rescheduled' && v.rescheduledToPlannedVisitId) {
            const next = (c.visits || []).find(x => x.plannedVisitId === v.rescheduledToPlannedVisitId);
            if (next) { bottom = { key: 'CardMovedTo', args: [next.plannedDate], date: true }; }
        }
        return {
            status: st,
            icon: st.code === 'missed' && cd && cd.passed ? 'bx-lock-alt' : st.icon,
            time: v && v.startTime ? v.startTime + (v.endTime ? '–' + v.endTime : '') : '',
            // W2 closing (CT): a TINY card shows the start only, so the name keeps the room (the full range is the title)
            shortTime: (v && v.startTime) || '',
            name: (v && v.targetDisplayName) || '—',
            account: accountBeside(v && v.targetDisplayName, v && v.accountDisplayName),
            chips: ((v && v.plannedContent) || []).map((x, i) => ({ name: productLabel(x), promo: isPromo(x, i) })),
            pinned: !!(v && v.isPinned),
            unplanned: !!(v && v.source === 'unplanned'),
            light: isLight(v),
            rescheduledFrom: !!(v && v.rescheduledFromPlannedVisitId),
            live: st.live,
            bottom: bottom,
            compact: compactCard(minutes, c.narrow),
            tiny: tinyCard(minutes),
            minutes: minutes
        };
    };

    /** A content item's step minutes: their sum when EVERY step carries one (the W3 step target), else null. */
    const stepMinutes = item => {
        const steps = (item && item.steps) || [];
        if (!steps.length) { return null; }
        let sum = 0;
        for (let i = 0; i < steps.length; i++) {
            const st = steps[i] || {};
            const m = typeof st.durationMinutes === 'number' ? st.durationMinutes : (typeof st.targetMinutes === 'number' ? st.targetMinutes : null);
            if (m == null) { return null; }
            sum += m;
        }
        return sum;
    };

    /** The visit's duration (user decision 2026-10-09): the steps' minutes > the planned length > nothing. */
    const estimate = v => {
        const items = (v && v.plannedContent) || [];
        const per = items.map(stepMinutes);
        if (items.length && per.every(m => m != null)) { return { minutes: per.reduce((a, b) => a + b, 0), source: 'steps' }; }
        const planned = lengthOf(v);
        if (planned != null) { return { minutes: planned, source: 'planned' }; }
        return null;
    };

    /** The month view's day: how many visits (a cancelled one does not count) and one dot per status present. */
    const monthCell = (visits, date) => {
        const day = (visits || []).filter(v => v.plannedDate === date);
        const live = day.filter(v => v.workStatus !== 'cancelled');
        return { count: live.length, dots: STATUSES.filter(code => day.some(v => statusStyle(v.workStatus).code === code)) };
    };

    /** The ONE E2 dialog: three tabs; a tab is enabled when the visit's actions allow it (a past day takes no cancel). */
    const DIALOG_TABS = ['cancel', 'notDone', 'reschedule'];
    const dialogTabs = (v, today, perms) => {
        const allowed = visitActions(v, today, perms); // WP-VW-W3 — a startable visit also takes not done / reschedule
        return DIALOG_TABS.map(key => ({ key: key, enabled: allowed.indexOf(key) > -1 }));
    };

    /** A day column's head: today, the holiday, the fill bar and "N visits · X h free". */
    const dayHead = (day, count, today) => {
        const d = day || {};
        const cap = capacity(d.plannedMinutes, d.capacityMinutes);
        return { isToday: d.date === today, holiday: !!d.isHoliday, pct: cap.pct, over: cap.over, count: count || 0, freeMinutes: Math.max(0, d.freeMinutes || 0) };
    };

    /** The legend under the calendar (the mockup's order). */
    const LEGEND = ['draft', 'planned', 'today', 'in_progress', 'report_missing', 'reported', 'missed', 'cancelled'];

    /** The selection summary's product counts over the given visits (a cancelled visit does not count), most first. */
    const productDistribution = visits => {
        const map = {};
        (visits || []).filter(v => v.workStatus !== 'cancelled').forEach(v => (v.plannedContent || []).forEach(c => {
            const name = productLabel(c);
            if (name) { map[name] = (map[name] || 0) + 1; }
        }));
        return Object.keys(map).map(name => ({ name: name, count: map[name] }))
            .sort((a, b) => b.count - a.count || (a.name < b.name ? -1 : 1));
    };

    /** The detail panel's status box: tone + icon + title / text keys (with their arguments). WP-VW-W3 (WEB-a) —
     *  args: what the texts take ({0}, {1}); in_progress = the running minutes + the server start as hh:mm (offset =
     *  the browser's minutes east of UTC). */
    const alertFor = (v, nowMs, offsetMinutes) => {
        const st = statusStyle(v && v.workStatus);
        if (st.code === 'in_progress') {
            const minutes = v.startedAt ? minutesSince(v.startedAt, nowMs) : 0;
            const clock = clockOf(v.startedAt, offsetMinutes);
            return { cssClass: st.cssClass, icon: st.icon, titleKey: 'AlertTitle_in_progress', textKey: 'AlertText_in_progress', hours: null, time: clock, minutes: minutes, args: [minutes, clock] };
        }
        const cd = showsCountdown(st.code) ? countdown(v.reportDeadline, nowMs) : null;
        const locked = st.code === 'expired' || (st.code === 'missed' && cd && cd.passed);
        const key = st.code === 'missed' && locked ? 'missed_locked' : st.code;
        return {
            cssClass: st.cssClass,
            icon: locked ? 'bx-lock-alt' : st.icon,
            titleKey: 'AlertTitle_' + key,
            textKey: 'AlertText_' + key,
            hours: cd && !cd.passed ? cd.hours : null,
            time: (v && v.startTime) || '',
            args: [cd && !cd.passed ? cd.hours : '', (v && v.startTime) || '']
        };
    };

    // ── WP-VW-W3 (WEB-a) — start the visit (E3), in_progress ─────────────────────────────────────────────────
    /** Whole minutes from <paramref iso> to now (never negative; an unreadable instant is 0). */
    const minutesSince = (iso, nowMs) => {
        const t = Date.parse(iso || '');
        return isNaN(t) ? 0 : Math.max(0, Math.floor((nowMs - t) / 60000));
    };

    /** An instant as hh:mm on a clock <paramref offsetMinutes> east of UTC (the page passes the browser's own). */
    const clockOf = (iso, offsetMinutes) => {
        const t = Date.parse(iso || '');
        if (isNaN(t)) { return ''; }
        const d = new Date(t + (offsetMinutes || 0) * 60000);
        return pad(d.getUTCHours()) + ':' + pad(d.getUTCMinutes());
    };

    /** Today, approved (a written plan, not a draft), no execution yet, and the execution keys => Start. */
    const canStart = (v, perms) => !!v && v.workStatus === 'today' && !!v.plannedVisitId && !v.executionId && !!(perms && perms.execute);

    /**
     * The detail panel's actions with the visit execution (perms.execute = crm.visit-execution.read + record):
     *   today, startable -> start (primary, full width) + not done / reschedule (record) + cancel (manage)
     *   in_progress      -> back to the presentation + finish (both open the presentation page)
     *   anything else    -> the W2 actions unchanged (actionsFor).
     */
    const visitActions = (v, today, perms) => {
        const p = perms || {};
        if (v && v.workStatus === 'in_progress') { return p.execute && v.plannedVisitId ? ['presentation', 'finish'] : []; }
        if (canStart(v, p)) {
            const out = ['start'];
            if (p.record) { out.push('notDone', 'reschedule'); }
            if (p.manage) { out.push('cancel'); }
            return out;
        }
        return actionsFor(v, today, p);
    };

    /** WP-VW-W4 (W4-WEB-a) — the report wizard v2 of a visit ("Raporu yaz"); the v1 screen stays for reading v1 reports. */
    const reportUrl = (base, plannedVisitId) => (base || '/CRM/VisitReport') + '?plannedVisitId=' + encodeURIComponent(plannedVisitId || '');

    /** The presentation page of a visit; the finish opens its summary (that page calls finish). */
    const presentationUrl = (base, plannedVisitId, summary) => (base || '/CRM/VisitPresentation')
        + '?plannedVisitId=' + encodeURIComponent(plannedVisitId || '') + (summary ? '&phase=summary' : '');

    /** The tenant setting (contract.policy). Without it the CT defaults hold: location required, photo optional. */
    const evidenceNeeds = policy => {
        const p = policy || {};
        return { photo: p.photoMode === 'required', location: p.locationMode !== 'info' };
    };

    const LOCATION_ERRORS = ['denied', 'unavailable', 'timeout'];
    const hasFix = loc => !!loc && loc.status === 'ok' && typeof loc.latitude === 'number' && typeof loc.longitude === 'number';

    /** What still blocks the start: 'photo' (required, none taken), 'location' (required, no position yet). */
    const startMissing = (policy, ev) => {
        const n = evidenceNeeds(policy);
        const e = ev || {};
        const out = [];
        if (n.photo && !e.photo) { out.push('photo'); }
        if (n.location && !hasFix(e.location)) { out.push('location'); }
        // WP-VW-W3E (W3E-WEB-a, S8) — a required QR not read yet: "Missing: QR code" and the start stays off
        if (qrMode(policy, e.kind) === 'required' && !qrSatisfied('required', e.qr)) { out.push('qr'); }
        return out;
    };

    // ── WP-VW-W3E (W3E-WEB-a) — the institution QR at the start ──────────────────────────────────────────────
    const QR_MODES = ['optional', 'required'];

    /** The effective QR setting of this start: off without a setting, for a remote visit, or when the tenant says off. */
    const qrMode = (policy, kind) => {
        const m = policy && policy.qrMode;
        return kind === 'remote' || QR_MODES.indexOf(m) < 0 ? 'off' : m;
    };

    /**
     * A qr-check answer (§2.10) -> the box: ok (+ the scanned institution, via the parent), wrong (+ its name), invalid
     * (a bad / revoked code), unverifiable (no signing key), noPrinted (required, the chain has no code: start without a
     * penalty), idle (nothing scanned yet). The server's wouldRefuse stays the final word at the start.
     */
    const qrView = (check, mode) => {
        const c = check || {};
        switch (c.status) {
            case 'ok': return { state: 'ok', accountName: c.accountName || null, viaParent: c.matchedVia === 'parent' };
            case 'wrong_account': return { state: 'wrong', accountName: c.accountName || null };
            case 'invalid':
            case 'revoked': return { state: 'invalid' };
            case 'unverifiable': return { state: 'unverifiable', refused: !!c.wouldRefuse };
            case 'not_issued': return { state: mode === 'required' ? 'noPrinted' : 'idle' };
            case 'not_applicable': return { state: 'off' };
            default: return { state: 'idle' };
        }
    };

    /** "I can't find the code": optional -> continue without; required -> no code in the chain: start, else ask for an exception. */
    const qrNoCodeState = (mode, check) => (mode !== 'required' ? 'nocodeOpt' : check && check.expectedHasActiveCode === false ? 'noPrinted' : 'nocodeReq');

    /** The required QR lets the start go after a verified code, when the institution has none, or a read code that could
     * not be pre-checked (the start checks it). Optional / off never block. */
    const qrSatisfied = (mode, qr) => {
        if (mode !== 'required') { return true; }
        const st = qr && qr.state;
        return st === 'ok' || st === 'noPrinted' || st === 'scanned';
    };

    /** S7 — a browser is never a verified device: with antiFraudMode = flag the rep is told before starting. */
    const showDeviceLine = policy => !!policy && policy.antiFraudMode === 'flag';

    /** "Start the presentation": nothing missing and no start in flight. The distance is the SERVER's to judge. */
    const canBegin = (policy, ev) => !(ev && ev.busy) && startMissing(policy, ev).length === 0;

    /**
     * The location box. loc = { status: pending | ok | denied | unavailable | timeout, accuracyMeters }. An accuracy
     * worse than the setting's maxAccuracyMeters is shown as inaccurate (the server decides; this only warns).
     */
    const locationView = (loc, policy) => {
        const l = loc || { status: 'pending' };
        const max = (policy && policy.maxAccuracyMeters) || null;
        const required = evidenceNeeds(policy).location;
        if (hasFix(l)) {
            const acc = typeof l.accuracyMeters === 'number' ? Math.round(l.accuracyMeters) : null;
            const bad = acc != null && max != null && acc > max;
            return { status: bad ? 'inaccurate' : 'ok', tone: bad ? 'warning' : 'success', labelKey: bad ? 'Loc_inaccurate' : 'Loc_ok',
                textKey: bad ? 'Loc_inaccurateDetail' : 'Loc_okDetail', args: [acc == null ? '—' : acc, max == null ? '—' : max], required: required, retry: bad };
        }
        const status = LOCATION_ERRORS.indexOf(l.status) > -1 ? l.status : 'pending';
        return { status: status, tone: status === 'pending' ? 'muted' : 'danger', labelKey: 'Loc_' + status, textKey: status === 'pending' ? null : 'Loc_' + status + 'Detail',
            args: [], required: required, retry: status !== 'pending' };
    };

    /** navigator.geolocation's error code -> our status (1 denied, 2 unavailable, 3 timeout). */
    const geoErrorStatus = err => (err && err.code === 1 ? 'denied' : err && err.code === 3 ? 'timeout' : 'unavailable');

    const num = n => String(Number(n)); // invariant: "41.0123", never "41,0123"

    /**
     * The POST start multipart fields, in order: [name, value, fileName?]. plannedVisitId, kind; the position
     * (latitude, longitude, accuracyMeters) or why there is none (locationError); the photo (JPEG) + its capture time.
     */
    const startFields = (plannedVisitId, ev) => {
        const e = ev || {};
        const out = [['plannedVisitId', plannedVisitId], ['kind', e.kind || 'in_person']];
        if (hasFix(e.location)) {
            out.push(['latitude', num(e.location.latitude)], ['longitude', num(e.location.longitude)]);
            if (typeof e.location.accuracyMeters === 'number') { out.push(['accuracyMeters', num(e.location.accuracyMeters)]); }
        } else if (e.location && LOCATION_ERRORS.indexOf(e.location.status) > -1) {
            out.push(['locationError', e.location.status]);
        }
        if (e.photo) {
            out.push(['photo', e.photo, e.photoName || 'visit-photo.jpg']);
            if (e.photoCapturedAt) { out.push(['photoCapturedAt', e.photoCapturedAt]); }
        }
        // WP-VW-W3E — the scanned text as read (never parsed here) + the client's scan instant (informative only)
        if (e.qr && e.qr.payload && e.qr.state !== 'skipped') {
            out.push(['qrPayload', e.qr.payload]);
            if (e.qr.scannedAt) { out.push(['qrScannedAt', e.qr.scannedAt]); }
        }
        return out;
    };

    const PHOTO_MAX_EDGE = 1600;
    const PHOTO_QUALITY = 0.85;
    const PHOTO_TYPE = 'image/jpeg';

    /** The JPEG's size: the longest edge at most 1600 px, the ratio kept, never enlarged. */
    const photoSize = (width, height) => {
        const w = Math.max(1, Math.round(width || 0)), h = Math.max(1, Math.round(height || 0));
        const scale = Math.min(1, PHOTO_MAX_EDGE / Math.max(w, h));
        return { width: Math.max(1, Math.round(w * scale)), height: Math.max(1, Math.round(h * scale)) };
    };

    /** getUserMedia: the phone (list layout) asks for the BACK camera; a desktop / tablet takes its own. No sound. */
    const cameraConstraints = layout => ({ audio: false, video: layout === 'list' ? { facingMode: { ideal: 'environment' } } : true });

    /** A camera failure -> the user's text key: refused, missing, else failed. */
    const cameraErrorKey = err => {
        const name = err && err.name;
        if (name === 'NotAllowedError' || name === 'SecurityError') { return 'Cam_denied'; }
        if (name === 'NotFoundError' || name === 'OverconstrainedError' || name === 'NotReadableError' || name === 'unsupported') { return 'Cam_unavailable'; }
        return 'Cam_failed';
    };

    const START_CODES = [
        'visit_not_today', 'visit_not_confirmed', 'visit_already_started', 'visit_already_reported',
        'visit_location_required', 'visit_location_too_far', 'visit_location_inaccurate', 'visit_account_location_unknown',
        'visit_photo_required', 'visit_photo_invalid', 'visit_capture_invalid', 'visit_evidence_store_unavailable',
        'visit_execution_not_found', 'visit_execution_concurrency_conflict'
    ];
    const DISTANCE_PREFIX = 'distance_meters=';

    /** WP-VW-W3E — the QR refusals of a start (StartErr_* keys too; START_CODES stays the W3 list). */
    const QR_START_CODES = ['visit_qr_required', 'visit_qr_invalid', 'visit_qr_wrong_account', 'visit_qr_revoked', 'visit_qr_signing_unavailable'];

    /**
     * A refused start -> { key, code, distanceMeters, hintKey }: the code's text (StartErr_*), the distance a too-far
     * refusal carries ("distance_meters=N"), and for too far the setting's hint. Unknown / network -> UploadFailed /
     * ActionFailed (never a raw code).
     */
    const startError = response => {
        const errors = response && response.body && Array.isArray(response.body.errors) ? response.body.errors : [];
        const code = errors.find(c => START_CODES.indexOf(c) > -1 || QR_START_CODES.indexOf(c) > -1) || null;
        const line = errors.find(c => typeof c === 'string' && c.indexOf(DISTANCE_PREFIX) === 0);
        const distance = line ? Number(line.slice(DISTANCE_PREFIX.length)) : null;
        if (code) {
            return { key: 'StartErr_' + code, code: code, distanceMeters: distance != null && isFinite(distance) ? distance : null, hintKey: code === 'visit_location_too_far' ? 'Loc_requiredNote' : null };
        }
        if (response && response.status === 404) { return { key: 'StartErr_visit_execution_not_found', code: null, distanceMeters: null, hintKey: null }; }
        return { key: !response || response.status === 0 ? 'UploadFailed' : 'ActionFailed', code: null, distanceMeters: null, hintKey: null };
    };

    /** A distance in the user's language: under 1 km in metres, else km with one decimal (the page formats the number). */
    const distanceParts = meters => (meters == null ? null : meters < 1000 ? { key: 'DistanceMeters', value: Math.round(meters) } : { key: 'DistanceKm', value: Math.round(meters / 100) / 10 });

    return {
        STATUSES, statusStyle, countdown, showsCountdown, layoutFor, PHONE_MAX, actionsFor, noteState, canSave,
        saveNotDone, ERROR_CODES, errorKey, errorText, productLabel, contentRoles, noContentReason, journeyBadge, filterVisits, loadFilters,
        saveFilters, FILTER_KEY, addDays, mondayOf, weekWindow, isWeekend, weekRange, monthGrid, showWeekend, capacity, reopenOk, REOPEN_MIN, lastReportOf, visitKey,
        eventOf, accountBeside, unplannedBody, isLight, endTimeOf, UNPLANNED_MINUTES, UNPLANNED_MAX_PRODUCTS,
        canPlanWeek, PIN_STEP, roundToStep, pinFromDrop, pinsWith, PIN_CODES, pinKey, pinText, pinMoveCode,
        dragItem, parseDragItem, accountOptions, unplacedRows, sessionVersionOf, weekStateOfSession,
        compactCard, tinyCard, cardModel, stepMinutes, estimate, monthCell, DIALOG_TABS, dialogTabs, dayHead, LEGEND, productDistribution, alertFor, isPromo,
        minutesSince, clockOf, canStart, visitActions, presentationUrl, reportUrl, evidenceNeeds, startMissing, canBegin, locationView,
        geoErrorStatus, startFields, PHOTO_MAX_EDGE, PHOTO_QUALITY, PHOTO_TYPE, photoSize, cameraConstraints, cameraErrorKey,
        START_CODES, startError, distanceParts,
        QR_MODES, qrMode, qrView, qrNoCodeState, qrSatisfied, showDeviceLine, QR_START_CODES
    };
}));
