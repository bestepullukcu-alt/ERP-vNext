/**
 * MOD-0177 R7a — Vaka Detayı (pack §11.1, §11.3, §8.3–§8.8; mockup "isCase"). Reads: ONE door /Recall/data/cases/{id}?part=… (case, scope, diff,
 * stock, customers, returns, effectiveness, timeline). Commands: each through its own door /Recall/cmd/cases/{id}/… (antiforgery header,
 * Idempotency-Key = the body's key, If-Match = the case version where the record is versioned). Which button shows is RecallCaseView.offers
 * (key + status + four-eyes); the signed decisions are RecallCaseDecision (prepare → MOD-0022 dialog → command). After every write the case
 * and the open tab are read again — the server's answer is the truth. No movement is ever posted from here (D-3, D-27).
 */
'use strict';

/**
 * MOD-0177-FU01 (pack §8.8) — the customer of the case page, the PURE part (no DOM; the Node test runs it against THIS file): a customer is
 * shown as "{name} · {code}" or as its state, never as its CRM key; a row without a CRM id keeps its label and a badge; a customer whose name
 * cannot be read now (Unresolved) or may not be read (Forbidden) takes no command; customer names come in pages of 25 (the service's order).
 */
var RecallCustomerView = (function () {
    const PAGE = 25;
    const GUID = /^\s*[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}\s*$/i;
    const BASE = { Unresolved: 'Recall.Customer.Unresolved', NotFound: 'Recall.Customer.NotFound', Forbidden: 'Recall.Customer.Forbidden' };

    /** The visible text; <c>fallback</c> (an old label) only when there is no display and it is not a GUID. */
    const text = (c, t, fallback) => {
        if (!c) return fallback && !GUID.test(fallback) ? fallback : '';
        if (c.state === 'Resolved') return t('Recall.Customer.NameCode', c.name, c.code);
        if (c.state === 'Deferred') return t('Recall.Customer.Deferred');
        if (BASE[c.state]) {
            const parts = [c.shipTo, c.shipmentNumber].filter((p) => p && !GUID.test(p));
            const distinguisher = parts.length === 2 ? t('Recall.Customer.Distinguisher', parts[0], parts[1]) : parts[0];
            return distinguisher ? t(BASE[c.state] + 'With', distinguisher) : t(BASE[c.state]);
        }
        return GUID.test(c.label || '') ? '' : c.label || '';
    };

    /** The badge of a row without a CRM id (Legacy / NoCrm) or of a kept CRM row the last re-trace could not confirm; null otherwise. */
    const badge = (c) => {
        if (!c) return null;
        if (c.state === 'Legacy') return { key: 'Recall.Customer.LegacyBadge', hint: 'Recall.Customer.LegacyHint' };
        if (c.state === 'NoCrm') return { key: 'Recall.Customer.NoCrmBadge', hint: c.source === 'Manual' ? 'Recall.Customer.ManualHint' : 'Recall.Customer.NoCrmHint' };
        return c.source === 'Crm' && c.noCrmWarning ? { key: 'Recall.Customer.NoCrmBadge', hint: 'Recall.Customer.NoCrmHint' } : null;
    };

    /** Why the record commands are closed for this customer (the text drawn instead of them), or null when they are open. */
    const blocked = (c) => (c?.state === 'Unresolved' ? 'Recall.Customer.CrmUnavailable' : c?.state === 'Forbidden' ? 'Recall.Customer.CrmForbidden' : null);

    /** The distinct customer keys, ordinal (JS sort = UTF-16 code units — the service's order). */
    const keys = (refs) => [...new Set(refs.filter(Boolean))].sort();

    /** The rows of the requested customer page. */
    const slice = (rows, page) => {
        const inPage = new Set(keys(rows.map((r) => r.customerRef)).slice((page - 1) * PAGE, page * PAGE));
        return rows.filter((r) => inPage.has(r.customerRef));
    };

    const pager = (total, page) => ({ show: total > PAGE, from: Math.min((page - 1) * PAGE + 1, total), to: Math.min(page * PAGE, total), total,
        prev: page > 1, next: page * PAGE < total });

    /** The return-link choice of a page: the customers that take a command, and the notes of those that do not. */
    const linkChoice = (rows, page, t) => {
        const own = slice(rows, page);
        return {
            options: own.filter((r) => !blocked(r.customer)).map((r) => ({ value: r.customerRef, text: text(r.customer, t, r.label) })),
            notes: keys(own.map((r) => blocked(r.customer)))
        };
    };

    return { PAGE, text, badge, blocked, keys, slice, pager, linkChoice };
})();

if (typeof window !== 'undefined') window.RecallCustomerView = RecallCustomerView;

(function () {
    if (typeof document === 'undefined' || !window.RecallUi || !window.RecallCaseView || !window.RecallCaseDecision) return;
    const ui = window.RecallUi;
    const view = window.RecallCaseView;
    const decision = window.RecallCaseDecision;
    const cv = window.RecallCustomerView;
    const { t, esc, byId } = ui;
    const root = byId('rc-case');
    if (!root) return;
    const caseId = root.dataset.caseId;
    const me = root.dataset.userId;
    const state = { detail: null, offers: {}, loaded: {}, data: {}, selected: new Set(), diff: null, dialog: null, pendingReason: null, row: null,
        pages: { scope: 1, diff: 1, customers: 1, returns: 1, effectiveness: 1 } };

    // ── calls ─────────────────────────────────────────────────────────────────────────────────────────────────────
    const antiforgery = () => document.querySelector('#rc-antiforgery input[name="__RequestVerificationToken"]')?.value || '';
    const write = async (path, body, options = {}) => {
        const headers = { Accept: 'application/json', 'Content-Type': 'application/json', RequestVerificationToken: antiforgery() };
        if (options.ifMatch) headers['If-Match'] = options.ifMatch;
        try {
            const res = await fetch(path, { method: 'POST', credentials: 'same-origin', headers, body: JSON.stringify(body) });
            const json = await res.json().catch(() => null);
            return { ok: res.ok, status: res.status, json };
        } catch (error) {
            return { ok: false, status: 0, json: null };
        }
    };
    const deps = {
        write,
        newKey: () => ui.newKey().replace(/^r6-/, 'r7-'),
        sign: (subject) => (window.ESign?.open ? window.ESign.open(subject) : Promise.resolve(null))
    };
    const read = async (part, query = '') => {
        // MOD-0177-FU01: the parts that carry customers ask for their customer page (the CRM names of that 25-customer slice)
        const page = state.pages[part];
        if (page > 1) query += `&customerPage=${page}`;
        const reply = await ui.get(`/Recall/data/cases/${encodeURIComponent(caseId)}${part ? `?part=${part}${query}` : ''}`);
        if (reply.ok && reply.json?.labelsAvailable === false) byId('rc-labels-unavailable')?.classList.remove('d-none');
        return reply;
    };
    const sentence = (reply, kind) => {
        const code = reply?.json?.error?.code;
        const key = code ? view.errorKey(code, kind) : null;
        return key && ui.has(key) ? t(key) : ui.errorText(reply);
    };

    // ── formatting ───────────────────────────────────────────────────────────────────────────────────────────────
    const qty = (n, unit) => `${ui.qty(n)}${unit ? ' ' + esc(unit) : ''}`;
    // FU-0177-HEAD-NAMES: the name, else "unknown user" (the id only in the title, never as the name)
    const person = (u) => (u?.userId && !u?.name ? `<span title="${esc(u.userId)}">${esc(view.personName(u, t))}</span>` : esc(view.personName(u, t)));
    const when = (wire) => {
        if (!wire) return '';
        const d = new Date(wire);
        return Number.isNaN(d.getTime()) ? esc(wire) : esc(d.toLocaleString(document.documentElement.lang || undefined, { dateStyle: 'short', timeStyle: 'short' }));
    };
    const product = (o) => esc(o?.itemLabel || o?.item?.itemId || '');
    const show = (el, on) => el?.classList.toggle('d-none', !on);
    const action = (name) => document.querySelector(`[data-rc-action="${name}"]`);
    const modal = (id) => window.bootstrap.Modal.getOrCreateInstance(byId(id));
    const toast = (text) => window.showToast?.(text, 'success');
    const fail = (box, reply, kind) => { if (box) { box.textContent = sentence(reply, kind); box.classList.remove('d-none'); } };

    // ── MOD-0177-FU01: the customer cell and the customer page selector ─────────────────────────────────────────────
    const customerBadge = (c) => {
        const b = cv.badge(c);
        return b ? ` <span class="badge bg-label-warning" data-customer-badge="${esc(b.key)}" title="${esc(t(b.hint))}">${esc(t(b.key))}</span>` : '';
    };
    /** The selector of a part's customer page, drawn before / after <c>anchor</c> once there are more than 25 customers. */
    const drawPager = (id, anchor, after, total, part, reload) => {
        let box = byId(id);
        if (!box) {
            box = document.createElement('div');
            box.id = id;
            box.className = 'd-flex align-items-center gap-2 small my-2';
            anchor.parentElement.insertBefore(box, after ? anchor.nextSibling : anchor);
        }
        const p = cv.pager(total, state.pages[part]);
        box.classList.toggle('d-none', !p.show);
        box.innerHTML = p.show
            ? `<span>${esc(t('Recall.Customer.NamesPage', p.from, p.to, p.total))}</span>`
              + `<button type="button" class="btn btn-xs btn-label-secondary" data-cpage="-1" ${p.prev ? '' : 'disabled'}>${esc(t('Recall.Customer.PagePrev'))}</button>`
              + `<button type="button" class="btn btn-xs btn-label-secondary" data-cpage="1" ${p.next ? '' : 'disabled'}>${esc(t('Recall.Customer.PageNext'))}</button>`
            : '';
        box.querySelectorAll('[data-cpage]').forEach((b) => b.addEventListener('click', () => { state.pages[part] += Number(b.dataset.cpage); reload(); }));
    };

    // ── the case head, steps, buttons ─────────────────────────────────────────────────────────────────────────────
    const drawHead = (c) => {
        byId('rc-h-number').textContent = c.number;
        document.querySelector('.breadcrumb .active')?.replaceChildren(document.createTextNode(t('Recall.Case.Crumb', c.number)));
        byId('rc-h-badges').innerHTML = `${ui.typeBadge('Case')} ${ui.classBadge(c.class)} <span class="badge bg-label-secondary">${esc(t('Recall.Level.' + c.level) || c.level)}</span> ${ui.statusBadge(c.status)}`;
        byId('rc-h-product').textContent = c.itemLabel || c.item?.itemId || '';
        byId('rc-h-lot').textContent = c.rootLot?.lotNumber || '';
        const enterReturn = byId('rc-enter-return'); // R7c: drawn only for a holder of inventory.movements.create (MOD-0173's key)
        if (enterReturn) {
            const href = view.customerReturnHref(c);
            enterReturn.classList.toggle('d-none', !href);
            if (href) enterReturn.setAttribute('href', href);
        }
        byId('rc-h-reason').textContent = [c.reason, c.reasonReference].filter(Boolean).join(' · ');
        byId('rc-h-opened').innerHTML = `${person(c.owner)} · ${when(c.openedAtUtc)}`;
        const final = byId('rc-h-final');
        if (c.closure) {
            final.innerHTML = esc(t('Recall.Case.ClosedInfo', view.personName(c.closure.closedBy, t), ui.date(c.closure.closedBy?.atUtc)))
                + (c.closure.signatureId ? ` · <span class="font-monospace">${esc(t('Recall.Case.Signature', c.closure.signatureId))}</span>` : '');
        } else if (c.cancellation) {
            final.textContent = t('Recall.Case.CancelledInfo', view.personName(c.cancellation.cancelledBy, t), c.cancellation.reason);
        }
        show(final, !!(c.closure || c.cancellation));

        const current = view.step(c.status);
        document.querySelectorAll('#rc-steps [data-step]').forEach((li, i) => {
            const mark = li.querySelector('[data-step-mark]');
            mark.className = `badge rounded-pill ${i < current ? 'bg-success' : i === current ? 'bg-primary' : 'bg-label-secondary'}`;
            mark.innerHTML = i < current ? '<i class="bx bx-check"></i>' : String(i + 1);
            li.classList.toggle('fw-semibold', i === current);
        });

        const o = state.offers;
        show(byId('rc-sod-note'), o.approveSod || o.closeSod);
        byId('rc-sod-note').textContent = o.approveSod ? t('Recall.Case.YouSubmitted') : o.closeSod ? t('Recall.Case.YouCompleted') : '';
        const rev = c.pendingRevision;
        show(byId('rc-revision-note'), !!rev);
        if (rev) byId('rc-revision-note').textContent = t('Recall.Case.PendingRevision', rev.revision, (rev.addedNodeKeys || []).length);
        const buttons = { cancel: o.cancel, close: o.close, rescan: o.rescan, 'save-marks': o.mark, submit: o.submit, return: o.returnScope, approve: o.approve,
            'eff-start': o.effStart, 'eff-complete': o.effComplete };
        Object.entries(buttons).forEach(([name, on]) => show(action(name), !!on));
        // four-eyes (CT-R1): for the excluded user the button is not hidden but REMOVED from the page — it is not drawn at all
        if (o.approveSod) action('approve')?.remove();
        if (o.closeSod) action('close')?.remove();
    };

    const loadCase = async () => {
        const reply = await read('');
        if (!reply.ok) { ui.showError(byId('rc-error'), reply.status === 404 ? t('Recall.Case.NotFound') : sentence(reply)); return false; }
        state.detail = reply.json.data;
        state.offers = view.offers(state.detail, ui.can, me);
        drawHead(state.detail);
        return true;
    };

    // ── MOD-0177 FIX-UI-01 (Beste 2026-11-23): the tab tables are the shared list ─────────────────────────────────────────────
    // Every tab table is the Golden Reference Compact list: the shared shell (_ListShell, CaseDetails.cshtml) driven by the shared factory
    // (DitenDataTable.createList) in CLIENT mode — its source is this page's own read of the part (one page of at most 25 customers, in the
    // service's order), so nothing here asks a URL of its own and no server call or body changes. A row is its cells' HTML in the header
    // order; the list pages, searches and hides columns. Built once when the page opens (the shared placeholder of each shell goes when its
    // list has drawn), drawn again with every read. The toolbar is the column chooser only: no Save View (nothing to filter), no file
    // export (a case's customers leaving the screen is not this screen's decision).
    const LISTS = {
        'rc-scope-table': { pageKey: 'RecallCaseScope', columns: 5, ordering: false, empty: 'Recall.Common.None', right: [4] },
        'rc-stock-table': { pageKey: 'RecallCaseStock', columns: 7, empty: 'Recall.Stock.Empty', right: [4], fixed: [1] },
        'rc-cust-table': { pageKey: 'RecallCaseCustomers', columns: 7, ordering: false, empty: 'Recall.Cust.Empty', right: [4, 5, 6] },
        'rc-ret-links': { pageKey: 'RecallCaseReturnLinks', columns: 7, empty: 'Recall.Ret.Empty', right: [4] },
        'rc-ret-candidates': { pageKey: 'RecallCaseReturnCandidates', columns: 6, empty: 'Recall.Ret.NoCandidates', right: [3], fixed: [6] },
        'rc-eff-table': { pageKey: 'RecallCaseEffectiveness', columns: 6, empty: 'Recall.Eff.Empty', right: [2, 3, 4, 5] }
    };
    const lists = {};
    const bound = new WeakSet();
    /** One listener per element: a list keeps its rows when it pages, so the same button is seen by more than one draw. */
    const once = (el, type, handler) => { if (!bound.has(el)) { bound.add(el); el.addEventListener(type, handler); } };
    const mountList = (id) => {
        const spec = LISTS[id];
        const tableEl = byId(id);
        const entry = (lists[id] = { rows: [], bind: null, dt: null, drawn: false });
        if (!tableEl || !window.DitenDataTable?.createList) return;
        const indexes = Array.from({ length: spec.columns + 1 }, (_, i) => i);
        const shown = indexes.slice(1);
        entry.ready = window.DitenDataTable.createList({
            tableEl,
            dataMode: 'client',
            ajax: (request, callback) => callback({ data: entry.rows.slice() }),
            toolbar: { exportPermitted: false, colvisColumns: shown.filter((i) => !(spec.fixed || []).includes(i)), extraButtons: { filterBtn: null, saveFilterBtn: null } },
            savedView: { moduleKey: 'Recall', pageKey: spec.pageKey, saveViewColumnIndexes: shown, defaultVisibleColumnIndexes: shown, baseOrder: [] },
            config: {
                ordering: spec.ordering !== false,
                order: [],
                pageLength: 10,
                language: { emptyTable: t(spec.empty) },
                columns: indexes.map((i) => ({ data: i, name: i === 0 ? 'control' : `c${i}` })),
                columnDefs: [
                    { targets: 0, className: 'control', searchable: false, orderable: false, responsivePriority: 2, render: () => '' },
                    { targets: spec.right, className: 'text-end' },
                    { targets: spec.fixed || [], searchable: false, orderable: false }
                ],
                createdRow: (row, data) => { if (data?.rowClass) row.classList.add(data.rowClass); },
                drawCallback: () => entry.bind?.(tableEl)
            }
        }).then((list) => {
            entry.dt = list?.dt || null;
            if (entry.drawn) entry.dt?.ajax?.reload?.(null, false);
        }).catch((error) => console.error(`[Recall] The ${id} list could not be built.`, error));
    };
    /** Hands a table its rows (cells in header order) and the binder of its buttons; the list draws them. */
    const drawRows = (id, rows, bind) => {
        const entry = lists[id];
        if (!entry) return;
        entry.rows = rows.map((cells) => Object.assign(['', ...cells], cells.rowClass ? { rowClass: cells.rowClass } : {}));
        entry.bind = bind || null;
        entry.drawn = true;
        entry.dt?.ajax?.reload?.(null, false);
    };
    /** A list drawn while its tab was hidden measures its columns again once the tab is shown. */
    const adjustLists = (pane) => Object.keys(lists).forEach((id) => {
        const entry = lists[id];
        if (entry.dt && pane?.contains?.(byId(id))) { try { entry.dt.columns.adjust().responsive?.recalc?.(); } catch (error) { /* not drawn yet */ } }
    });
    /** The box a customer-page selector stands before / after: the list's card, not the table inside the list's own layout. */
    const listBox = (id) => byId(id)?.closest?.('.card') || byId(id);

    // ── tabs ─────────────────────────────────────────────────────────────────────────────────────────────────────
    const drawScope = (scope) => {
        const items = scope.items || [];
        // WP-MVP1-FIX-LIVE2 (finding 4): the STORED seals rc-v1 signs, by the names the e-sign dialog and the evidence pack use; the live digest
        // of the current items under its own name, with a warning when it is not the last seal
        const seals = view.seals(state.detail, scope);
        byId('rc-scope-summary').innerHTML = esc(t('Recall.Scope.Summary', items.length, scope.excludedCount, scope.revision))
            + seals.lines.map((s) => `<div class="small"><span class="font-monospace" data-seal="${esc(s.kind)}" data-hash="${esc(s.hash)}" title="${esc(s.hash)}">${esc(t(s.key, s.hash.slice(0, 12)))}</span></div>`).join('')
            + (seals.differs ? `<div class="small text-warning" id="rc-scope-differs">${esc(t('Recall.Scope.SealDiffers'))}</div>` : '');
        byId('rc-scope-hint').textContent = scope.editable ? t('Recall.Scope.EditHint')
            : state.detail?.approvedScope ? t('Recall.Scope.LockedHint') : t('Recall.Scope.PendingHint');
        const editable = scope.editable && state.offers.mark;
        // FIX-UI-01: the marks live here, not in the rows — the list draws one page at a time, and "Save marks" sends every markable item
        state.marks = new Map();
        const rows = view.treeOrder(items).map(({ item: i, depth }) => {
            const place = i.kind === 'Shipment' ? esc(cv.text(i.customer, t)) + customerBadge(i.customer) : esc([i.warehouseLabel, i.locationLabel].filter(Boolean).join(' · '));
            const quantity = i.quantity == null ? '' : qty(i.quantity, i.baseUomId);
            const markable = editable && !i.isRoot; // the root stays; excluding an item excludes its subtree (CT-R6, the server's rule)
            if (markable) state.marks.set(i.nodeKey, { included: !!i.included, reason: i.exclusionReason || '' });
            const markCell = i.isRoot
                ? `<span class="badge bg-label-primary">${esc(t('Recall.Scope.Root'))}</span>`
                : markable
                    ? `<div class="d-flex flex-column gap-1"><div class="form-check form-switch mb-0"><input class="form-check-input" type="checkbox" data-mark="${esc(i.nodeKey)}" ${i.included ? 'checked' : ''}>`
                      + `<label class="form-check-label small">${esc(t(i.included ? 'Recall.Scope.Included' : 'Recall.Scope.Excluded'))}</label></div>`
                      + `<input type="text" class="form-control form-control-sm ${i.included ? 'd-none' : ''}" data-reason="${esc(i.nodeKey)}" maxlength="1000" placeholder="${esc(t('Recall.Scope.ExclusionReason'))}" value="${esc(i.exclusionReason || '')}"></div>`
                    : `<span class="badge ${i.effectivelyIncluded ? 'bg-label-success' : 'bg-label-secondary'}">${esc(t(i.included ? (i.effectivelyIncluded ? 'Recall.Scope.Included' : 'Recall.Scope.ExcludedByParent') : 'Recall.Scope.Excluded'))}</span>`
                      + (i.exclusionReason ? `<div class="small text-muted">${esc(i.exclusionReason)}</div>` : '');
            // the tree depth is drawn as indent steps (classes, no inline style)
            const indent = depth > 0 ? `${'<span class="d-inline-block ms-4"></span>'.repeat(Math.min(depth, 6) - 1)}<i class="bx bx-subdirectory-right text-muted me-1"></i>` : '';
            const node = `${indent}${esc(t('Recall.Kind.' + i.kind) || i.kind)}${i.new ? ` <span class="badge bg-label-warning">${esc(t('Recall.Scope.New'))}</span>` : ''}`;
            const cells = [node, ui.productCell(i, i.lot?.lotNumber), `<span class="small">${place}</span>`, quantity, markCell];
            if (!i.effectivelyIncluded) cells.rowClass = 'opacity-75'; // an item out of the scope is drawn faded, as before
            return cells;
        });
        drawRows('rc-scope-table', rows, (table) => {
            table.querySelectorAll('[data-mark]').forEach((box) => once(box, 'change', () => {
                const mark = state.marks.get(box.dataset.mark);
                if (mark) mark.included = box.checked;
                const reason = box.closest?.('td')?.querySelector(`[data-reason="${CSS.escape(box.dataset.mark)}"]`);
                show(reason, !box.checked);
                if (box.nextElementSibling) box.nextElementSibling.textContent = t(box.checked ? 'Recall.Scope.Included' : 'Recall.Scope.Excluded');
            }));
            table.querySelectorAll('[data-reason]').forEach((input) => once(input, 'input', () => {
                const mark = state.marks.get(input.dataset.reason);
                if (mark) mark.reason = input.value;
            }));
        });
        drawPager('rc-scope-cpager', listBox('rc-scope-table'), false, cv.keys(items.filter((i) => i.kind === 'Shipment').map((i) => i.customerRef)).length, 'scope', loaders.scope);
    };

    /** The live diff (getCaseScopeDiff) of the current customer page. */
    const rescanDiff = async () => {
        const r = await read('diff');
        if (r.ok) drawDiff(r.json.data); else ui.showError(byId('rc-error'), sentence(r));
    };

    const drawDiff = (diff) => {
        state.diff = diff;
        const added = diff.added || [];
        const removed = diff.removed || [];
        let html = added.length === 0 && removed.length === 0 ? `<p class="small text-success mb-0">${esc(t('Recall.Scope.DiffNone'))}</p>` : '';
        if (added.length > 0) {
            html += `<p class="small mb-1">${esc(t('Recall.Scope.DiffFound', added.length))}</p><ul class="list-unstyled small mb-2">`
                + added.map((n) => `<li class="bg-label-warning rounded px-2 py-1 mb-1">${state.offers.revise ? `<input class="form-check-input me-2" type="checkbox" checked data-add="${esc(n.nodeKey)}">` : ''}`
                    + `${esc(t('Recall.Kind.' + n.kind) || n.kind)} · ${esc(n.lot?.lotNumber || '')} ${n.quantity != null ? '· ' + qty(n.quantity, n.baseUomId) : ''} ${n.customer ? '· ' + esc(cv.text(n.customer, t)) : ''}</li>`).join('')
                + '</ul>';
        }
        if (removed.length > 0) html += `<p class="small text-muted mb-0">${esc(t('Recall.Scope.DiffRemoved', removed.length))}</p>`;
        byId('rc-diff-body').innerHTML = html;
        drawPager('rc-diff-cpager', byId('rc-diff-body'), false, cv.keys(added.filter((n) => n.kind === 'Shipment').map((n) => n.customerRef)).length, 'diff', rescanDiff);
        show(byId('rc-diff'), true);
        show(byId('rc-revise-box'), state.offers.revise && added.length > 0);
    };

    const requestCell = (line) => {
        const r = line.request;
        if (!r) return `<span class="badge bg-label-secondary">${esc(t('Recall.Stock.NoRequest'))}</span>`;
        const tone = { Held: 'bg-label-success', PartiallyHeld: 'bg-label-warning', NotNeeded: 'bg-label-info', Pending: 'bg-label-secondary' }[r.status] || 'bg-label-danger';
        const why = r.notNeededReason ? ` · ${esc(t('Recall.NotNeeded.' + r.notNeededReason))}` : '';
        const reserved = (r.reservations || []).map((x) => `${esc(x.holderModule || '')} ${esc(x.sourceDocumentId || '')} ${ui.qty(x.remainingQuantity)}`).join(', ');
        const retry = state.offers.quarantine && view.retryable(line)
            ? ` <button type="button" class="btn btn-xs btn-sm btn-label-warning py-0" data-retry="${esc(r.requestId)}">${esc(t('Recall.Stock.Retry'))}</button>` : '';
        return `<span class="badge ${tone}">${esc(t('Recall.ReqStatus.' + r.status))}</span>${why}${retry}`
            + (reserved ? `<div class="small text-muted">${esc(t('Recall.Stock.Reserved', ''))}${reserved}</div>` : '');
    };

    const drawStock = (lines) => {
        state.selected.clear();
        const rows = lines.map((l) => {
            const pick = state.offers.quarantine && view.requestable(l) ? `<input class="form-check-input" type="checkbox" data-pick="${esc(l.nodeKey)}">` : '';
            const holds = (l.request?.holds || []).map((h) => `<a href="/Quarantine/Details/${encodeURIComponent(h.holdId)}" class="font-monospace small">${esc(h.holdNumber)}</a>`).join(' ') || '—';
            const segregated = Number(l.segregatedQuantity) > 0 ? `<span class="badge bg-label-success">${esc(t('Recall.Stock.Segregated', ui.qty(l.segregatedQuantity)))}</span>` : '';
            const segButton = state.offers.segregate && view.segregatable(l) && byId('rc-seg-modal')
                ? ` <button type="button" class="btn btn-sm btn-label-primary py-0" data-segregate="${esc(l.nodeKey)}">${esc(t('Recall.Stock.Segregate'))}</button>` : '';
            return [pick, `<span class="small">${esc([l.warehouseLabel, l.locationLabel].filter(Boolean).join(' · '))}</span>`, `<span class="font-monospace small">${esc(l.lot?.lotNumber || '')}</span>`,
                `${qty(l.quantity, l.baseUomId)}${l.stockStatus ? `<div class="small text-muted">${esc(t('Recall.StockStatus.' + l.stockStatus) || l.stockStatus)}</div>` : ''}`,
                requestCell(l), holds, `${segregated || '—'}${segButton}`];
        });
        // the mockup's "Toplam 950 adet · D01 650 · D02 300": per SKU + unit (never across units), then per warehouse of the same unit
        const totals = {};
        lines.forEach((l) => {
            const k = `${l.item?.skuId}|${l.baseUomId}`;
            const sum = totals[k] || (totals[k] = { q: 0, u: l.baseUomId, wh: {} });
            sum.q += Number(l.quantity || 0);
            const w = l.warehouseLabel || l.warehouseId || '—';
            sum.wh[w] = (sum.wh[w] || 0) + Number(l.quantity || 0);
        });
        byId('rc-stock-totals').textContent = Object.values(totals).length
            ? t('Recall.Stock.Totals', Object.values(totals).map((x) => `${ui.qty(x.q)} ${x.u}`
                + (Object.keys(x.wh).length > 1 ? ' (' + Object.entries(x.wh).map(([w, q]) => `${w} ${ui.qty(q)}`).join(' · ') + ')' : '')).join(' · '))
            : '';
        const send = action('quarantine-send');
        const sync = () => { if (send) { send.textContent = t('Recall.Stock.SendSelected', state.selected.size); send.disabled = state.selected.size === 0; } };
        show(send, state.offers.quarantine && lines.some(view.requestable));
        sync();
        drawRows('rc-stock-table', rows, (table) => {
            table.querySelectorAll('[data-pick]').forEach((box) => once(box, 'change', () => {
                if (box.checked) state.selected.add(box.dataset.pick); else state.selected.delete(box.dataset.pick);
                sync();
            }));
            table.querySelectorAll('[data-retry]').forEach((b) => once(b, 'click', () => run(() => decision.command(deps, caseId, `quarantine/${b.dataset.retry}/retry`, {}), 'stock')));
            table.querySelectorAll('[data-segregate]').forEach((b) => once(b, 'click', () => openSegregation(lines.find((l) => l.nodeKey === b.dataset.segregate))));
        });
    };

    const delivery = (s) => {
        if (s.read === 'Ok') return s.actualDeliverAt ? esc(t('Recall.Cust.Delivered', ui.date(s.actualDeliverAt))) : esc(t('Recall.Cust.NotDelivered', s.status || ''));
        return `<span class="text-muted">${esc(t('Recall.Read.' + s.read))}</span>`;
    };

    const drawCustomers = (rows, effectiveness) => {
        state.data.customers = rows;
        const notified = rows.filter((r) => r.notification).length;
        byId('rc-cust-summary').textContent = t('Recall.Cust.Summary', notified, rows.length);
        // MOD-0177-FU01: the tab draws the requested customer page only (its CRM names are the ones the service read)
        // FIX-UI-01: one list row per shipment, each naming its customer (a list row stands alone when it is searched or paged); the
        // customer's notification and its record commands stay on the customer's first shipment
        const body = cv.slice(rows, state.pages.customers).flatMap((r) => r.shipments.map((s, i) => {
            const eff = view.customerRows(effectiveness, r.customerRef).find((e) => e.skuId === s.item?.skuId && e.baseUomId === s.baseUomId);
            const doc = (s.movements || []).map((m) => `${esc(m.number || m.transactionId)} · ${esc(ui.date(m.postingDate))}`).join('<br>') || esc(s.sourceDocumentId || '');
            const first = i === 0;
            const n = r.notification;
            const consumed = (r.consumptions || []).reduce((a, d) => a + Number(d.quantity || 0), 0);
            const noteCell = first
                ? `<span class="badge ${n ? 'bg-label-success' : 'bg-label-danger'}">${esc(t(n ? 'Recall.Cust.Notified' : 'Recall.Cust.NotNotified'))}</span>`
                  + (n ? `<div class="small text-muted">${esc(ui.date(n.notifiedOn))} · ${esc(t('Recall.Channel.' + n.channel))}${n.note ? ' · ' + esc(n.note) : ''}</div>` : '')
                  + (consumed > 0 ? `<div class="small text-muted">${esc(t('Recall.Cust.Consumed', ui.qty(consumed)))}</div>` : '')
                  + (cv.blocked(r.customer)
                      // MOD-0177-FU01 (F-1, F-2@fbafd3af): no record on a customer whose CRM name cannot be read now / may not be read
                      ? `<div class="small text-warning mt-1" data-customer-blocked="${esc(cv.blocked(r.customer))}">${esc(t(cv.blocked(r.customer)))}</div>`
                      : `<div class="d-flex flex-wrap gap-1 mt-1">`
                        + (state.offers.notify && byId('rc-notify-modal') ? `<button type="button" class="btn btn-sm btn-label-primary py-0" data-notify="${esc(r.customerRef)}">${esc(t('Recall.Cust.Mark'))}</button>` : '')
                        + (state.offers.consume && byId('rc-consume-modal') ? `<button type="button" class="btn btn-sm btn-label-secondary py-0" data-consume="${esc(r.customerRef)}">${esc(t('Recall.Cust.Consumption'))}</button>` : '')
                        + '</div>')
                : '';
            return [`<span class="fw-medium text-heading">${esc(cv.text(r.customer, t, r.label))}</span>${first ? customerBadge(r.customer) : ''}`,
                `<span class="small">${doc}<div class="text-muted">${product(s)} · <span class="font-monospace">${esc(s.lot?.lotNumber || '')}</span></div></span>`, `<span class="small">${delivery(s)}</span>`,
                qty(s.quantity, s.baseUomId), eff ? qty(eff.returned, eff.baseUomId) : '—', eff ? qty(eff.open, eff.baseUomId) : '—', noteCell];
        }));
        drawRows('rc-cust-table', body, (table) => {
            table.querySelectorAll('[data-notify]').forEach((b) => once(b, 'click', () => openNotify(rows.find((r) => r.customerRef === b.dataset.notify))));
            table.querySelectorAll('[data-consume]').forEach((b) => once(b, 'click', () => openConsume(rows.find((r) => r.customerRef === b.dataset.consume))));
        });
        drawPager('rc-cust-cpager', listBox('rc-cust-table'), true, cv.keys(rows.map((r) => r.customerRef)).length, 'customers', loaders.customers);
    };

    const drawReturns = (returns) => {
        const links = returns.links || [];
        drawRows('rc-ret-links', links.map((l) => [`<span class="font-monospace small">${esc(l.transactionNumber || l.transactionId)}</span>`, `<span class="small">${esc(cv.text(l.customer, t))}</span>`,
            `<span class="font-monospace small">${esc(l.lot?.lotNumber || '')}</span>`, qty(l.quantity, l.baseUomId), `<span class="small">${esc(ui.date(l.postedAtUtc))}</span>`,
            `<span class="badge bg-label-info">${esc(t('Recall.Ret.Source.' + l.source))}</span>`,
            // D-28 (RECALL 1.7.0): the hold MOD-0175 opened for THIS movement → its quarantine record page; none → "—" (never another hold)
            l.holdId ? `<a href="/Quarantine/Details/${encodeURIComponent(l.holdId)}" class="font-monospace small">${esc(l.holdNumber || l.holdId)} →</a>` : '—']));
        drawPager('rc-ret-cpager', listBox('rc-ret-links'), false, cv.keys(links.map((l) => l.customerRef)).length, 'returns', loaders.returns);
        const candidates = returns.candidates || [];
        drawRows('rc-ret-candidates', candidates.map((c) => {
            const button = c.eligible && state.offers.link && byId('rc-link-modal')
                ? `<button type="button" class="btn btn-sm btn-primary py-0" data-link="${esc(c.transactionId)}">${esc(t('Recall.Ret.Link'))}</button>`
                : c.eligible ? '' : `<span class="small text-muted">${esc(t('Recall.Ret.Ineligible.' + c.ineligibleReason))}</span>`;
            return [`<span class="font-monospace small">${esc(c.transactionNumber || c.transactionId)}</span>`, `<span class="font-monospace small">${esc(c.lot?.lotNumber || '')}</span>`,
                qty(c.quantity, c.baseUomId), `<span class="small">${esc(c.toStockStatus ? t('Recall.StockStatus.' + c.toStockStatus) || c.toStockStatus : '')}</span>`,
                `<span class="small">${esc(ui.date(c.postedAtUtc))}</span>`, button];
        }), (table) => table.querySelectorAll('[data-link]').forEach((b) => once(b, 'click', () => openLink(candidates.find((c) => c.transactionId === b.dataset.link)))));
    };

    const percent = (p) => `%${String(p).replace('.', ',')}`;
    const drawEffectiveness = (eff) => {
        state.data.effectiveness = eff;
        byId('rc-eff-source').textContent = eff.source === 'Stored' ? t('Recall.Eff.Stored', ui.date(eff.computedAtUtc)) : t('Recall.Eff.Live');
        const target = t('Recall.Eff.Target', eff.targetPercent, eff.class);
        byId('rc-eff-totals').innerHTML = (eff.totals || []).map((x) => `<div class="col-12 col-lg-6"><div class="card h-100"><div class="card-body p-3">`
            + `<div class="small text-muted mb-1">${esc(x.baseUomId)} · <span class="font-monospace">${esc(x.skuId)}</span></div>`
            + `<div class="small">${esc(t('Recall.Eff.Shipped'))} ${qty(x.shipped)} − ${esc(t('Recall.Eff.Returned'))} ${qty(x.returned)} − ${esc(t('Recall.Eff.Consumed'))} ${qty(x.consumed)} = <strong>${esc(t('Recall.Eff.Open'))} ${qty(x.open, x.baseUomId)}</strong></div>`
            + `<div class="d-flex align-items-center gap-2 mt-2"><h5 class="mb-0">${esc(percent(x.percent))}</h5><span class="badge ${x.met ? 'bg-label-success' : 'bg-label-danger'}">${esc(t(x.met ? 'Recall.Eff.Met' : 'Recall.Eff.NotMet'))}</span><small class="text-muted">${esc(target)}</small></div>`
            + '</div></div></div>').join('') || `<div class="col-12 text-muted small">${esc(t('Recall.Eff.Empty'))}</div>`;
        drawRows('rc-eff-table', (eff.rows || []).map((r) => [`<span class="small">${esc(cv.text(r.customer, t))}${r.notified ? '' : ` <span class="badge bg-label-danger">${esc(t('Recall.Cust.NotNotified'))}</span>`}</span>`,
            qty(r.shipped, r.baseUomId), qty(r.returned), qty(r.consumed), qty(r.open),
            `<span class="badge ${r.met ? 'bg-label-success' : 'bg-label-warning'}">${esc(percent(r.percent))}</span>`]));
        drawPager('rc-eff-cpager', listBox('rc-eff-table'), false, cv.keys((eff.rows || []).map((r) => r.customerRef)).length, 'effectiveness', loaders.effectiveness);
    };

    // ── FIX-UI-01: the timeline is the Work Center "Activity" list (WorkCenterNext/Details; FIX-03's business partner history) ──────
    // One `.wcn-audit-item` per case event, newest first: an avatar (the person's initials; a glyph when the name is not known, a cog for
    // the system), the person (FU-0177-HEAD-NAMES: the name, else "unknown user" — the id never as text), what happened, the event's own
    // text, its signature, and a relative time in the reader's language (Intl) with the exact time as the tooltip. No comment box.
    const RELATIVE_STEPS = [['second', 60], ['minute', 60], ['hour', 24], ['day', 30], ['month', 12], ['year', Infinity]];
    const lang = () => document.documentElement.lang || undefined;
    const relativeTime = (wire, now) => {
        const at = wire ? new Date(wire) : null;
        if (!at || Number.isNaN(at.getTime())) return '';
        if (typeof Intl.RelativeTimeFormat !== 'function') return when(wire);
        let amount = (at.getTime() - now) / 1000;
        for (const [unit, size] of RELATIVE_STEPS) {
            if (Math.abs(amount) < size) return esc(new Intl.RelativeTimeFormat(lang(), { numeric: 'auto' }).format(Math.round(amount), unit));
            amount /= size;
        }
        return when(wire);
    };
    const initials = (name) => String(name).split(/\s+/).filter(Boolean).slice(0, 2).map((part) => Array.from(part)[0]).join('').toLocaleUpperCase(lang());
    const timelineEntry = (e, now) => {
        const name = e.actor?.name ? String(e.actor.name).trim() : '';
        const avatar = name
            ? `<span class="diten-opt-avatar wcn-audit-avatar" aria-hidden="true">${esc(initials(name))}</span>`
            : `<span class="diten-opt-avatar diten-opt-avatar--glyph wcn-audit-avatar" aria-hidden="true"><i class="bx ${e.actor?.userId ? 'bx-user' : 'bx-cog'}"></i></span>`;
        const who = person(e.actor);
        return `<li class="wcn-audit-item" data-rc-tl-entry>${avatar}<div class="wcn-audit-body">`
            + (who ? `<span class="wcn-audit-author">${who}</span>` : '')
            + `<span class="wcn-audit-text">${esc(t('Recall.Event.' + e.kind) || e.kind)}</span>`
            + (e.text ? `<span class="wcn-audit-line d-block">${esc(e.text)}</span>` : '')
            + (e.signatureId ? `<span class="wcn-audit-line d-block"><span class="badge bg-label-success"><i class="bx bx-pen me-1"></i>${esc(t('Recall.Case.Signature', e.signatureId))}</span></span>` : '')
            + `<span class="wcn-audit-meta"><time datetime="${esc(e.atUtc || '')}" title="${when(e.atUtc)}">${relativeTime(e.atUtc, now)}</time></span>`
            + '</div></li>';
    };
    const drawTimeline = (page) => {
        const items = (page.items || []).slice().reverse();
        const now = Date.now();
        byId('rc-timeline').innerHTML = items.map((e) => timelineEntry(e, now)).join('');
        const status = byId('rc-timeline-status');
        if (status) { status.textContent = items.length ? '' : t('Recall.Tl.Empty'); show(status, !items.length); }
        const count = byId('rc-timeline-count');
        if (count) { count.textContent = String(items.length); show(count, true); }
    };

    const loaders = {
        scope: async () => { const r = await read('scope'); if (r.ok) drawScope(r.json.data); else ui.showError(byId('rc-error'), sentence(r)); },
        stock: async () => { const r = await read('stock'); if (r.ok) drawStock(r.json.data || []); else ui.showError(byId('rc-error'), sentence(r)); },
        customers: async () => {
            const [r, e] = await Promise.all([read('customers'), read('effectiveness')]);
            if (r.ok) drawCustomers(r.json.data || [], e.ok ? e.json.data : null); else ui.showError(byId('rc-error'), sentence(r));
        },
        returns: async () => { const r = await read('returns'); if (r.ok) drawReturns(r.json.data || {}); else ui.showError(byId('rc-error'), sentence(r)); },
        effectiveness: async () => { const r = await read('effectiveness'); if (r.ok) drawEffectiveness(r.json.data); else ui.showError(byId('rc-error'), sentence(r)); },
        timeline: async () => { const r = await read('timeline', '&page=1&pageSize=200'); if (r.ok) drawTimeline(r.json.data || {}); else ui.showError(byId('rc-error'), sentence(r)); }
    };
    const activeTab = () => document.querySelector('#rc-case-tabs .nav-link.active')?.dataset.rcTab || 'scope';

    /** After a write: the case + the open tab again (other tabs reload when opened). */
    const refresh = async (tab) => {
        state.loaded = {};
        ui.hideError(byId('rc-error'));
        if (await loadCase()) {
            const open = tab || activeTab();
            state.loaded[open] = true;
            await loaders[open]();
        }
    };
    const run = async (call, tab, onError) => {
        const result = await call();
        if (result.ok) { toast(t('Recall.Case.Saved')); await refresh(tab); return true; }
        if (result.reply?.json?.error?.code === 'RECALL_CONFLICT') await refresh(tab);
        if (onError) onError(result.reply); else ui.showError(byId('rc-error'), sentence(result.reply));
        return false;
    };

    // ── unsigned commands ───────────────────────────────────────────────────────────────────────────────────────
    const saveMarks = () => {
        // FIX-UI-01: every markable item of the scope, as the page holds it (the list may show another page than the one changed)
        const marks = [...(state.marks || new Map())].map(([nodeKey, held]) => {
            const mark = { nodeKey, included: held.included };
            if (!held.included) mark.exclusionReason = String(held.reason || '').trim();
            return mark;
        });
        if (marks.some((m) => !m.included && m.exclusionReason.length < decision.MIN)) { ui.showError(byId('rc-error'), t('Recall.Errors.RECALL_SCOPE_EXCLUSION_REASON_REQUIRED')); return; }
        if (marks.length === 0) return;
        run(() => decision.command(deps, caseId, 'marks', { marks }, state.detail.version), 'scope');
    };

    const askReason = (title, verb) => {
        state.pendingReason = verb;
        byId('rc-reason-title').textContent = title;
        byId('rc-reason-text').value = '';
        byId('rc-reason-text').classList.remove('is-invalid');
        ui.hideError(byId('rc-reason-error'));
        modal('rc-reason-modal').show();
    };
    byId('rc-reason-form')?.addEventListener('submit', async (event) => {
        event.preventDefault();
        const reason = byId('rc-reason-text').value.trim();
        if (reason.length < decision.MIN) { byId('rc-reason-text').classList.add('is-invalid'); return; }
        const ok = await run(() => decision.command(deps, caseId, state.pendingReason, { reason }, state.detail.version), 'scope', (reply) => fail(byId('rc-reason-error'), reply));
        if (ok) modal('rc-reason-modal').hide();
    });

    const openNotify = (row) => {
        state.row = row;
        byId('rc-notify-customer').textContent = cv.text(row.customer, t, row.label);
        byId('rc-notify-date').value = new Date().toISOString().slice(0, 10);
        byId('rc-notify-note').value = '';
        ui.hideError(byId('rc-notify-error'));
        modal('rc-notify-modal').show();
    };
    byId('rc-notify-form')?.addEventListener('submit', async (event) => {
        event.preventDefault();
        const body = { customerRef: state.row.customerRef, notifiedOn: byId('rc-notify-date').value, channel: byId('rc-notify-channel').value };
        const note = byId('rc-notify-note').value.trim();
        if (note) body.note = note;
        if (state.row.notification) body.supersedesId = state.row.notification.notificationId;
        if (await run(() => decision.command(deps, caseId, 'notifications', body), 'customers', (reply) => fail(byId('rc-notify-error'), reply))) modal('rc-notify-modal').hide();
    });

    const openConsume = (row) => {
        state.row = row;
        byId('rc-consume-customer').textContent = cv.text(row.customer, t, row.label);
        const select = byId('rc-consume-sku');
        select.replaceChildren(...row.shipments.filter((s, i, all) => all.findIndex((x) => x.item?.skuId === s.item?.skuId && x.baseUomId === s.baseUomId) === i)
            .map((s) => { const o = new Option(`${s.itemLabel || s.item?.itemId} · ${s.baseUomId}`, s.item?.skuId); o.dataset.level = s.item?.skuLevel; o.dataset.unit = s.baseUomId; return o; }));
        byId('rc-consume-unit').textContent = select.selectedOptions[0]?.dataset.unit ? `(${select.selectedOptions[0].dataset.unit})` : '';
        byId('rc-consume-qty').value = '';
        byId('rc-consume-date').value = new Date().toISOString().slice(0, 10);
        byId('rc-consume-evidence').value = '';
        ui.hideError(byId('rc-consume-error'));
        modal('rc-consume-modal').show();
    };
    byId('rc-consume-sku')?.addEventListener('change', (event) => { byId('rc-consume-unit').textContent = `(${event.target.selectedOptions[0]?.dataset.unit || ''})`; });
    byId('rc-consume-form')?.addEventListener('submit', async (event) => {
        event.preventDefault();
        const option = byId('rc-consume-sku').selectedOptions[0];
        const body = { customerRef: state.row.customerRef, skuId: option?.value, skuLevel: option?.dataset.level, quantity: Number(byId('rc-consume-qty').value),
            declaredOn: byId('rc-consume-date').value, evidence: byId('rc-consume-evidence').value.trim() };
        if (await run(() => decision.command(deps, caseId, 'consumptions', body), 'customers', (reply) => fail(byId('rc-consume-error'), reply))) modal('rc-consume-modal').hide();
    });

    const openLink = async (candidate) => {
        state.row = candidate;
        byId('rc-link-movement').textContent = `${candidate.transactionNumber || candidate.transactionId} · ${candidate.lot?.lotNumber || ''} · ${ui.qty(candidate.quantity)} ${candidate.baseUomId}`;
        const customers = state.data.customers || (await read('customers')).json?.data || [];
        state.data.customers = customers;
        drawLinkChoice(customers);
        byId('rc-link-reference').value = '';
        ui.hideError(byId('rc-link-error'));
        modal('rc-link-modal').show();
    };
    /**
     * The customers of the link dialog: the current customer page, without the ones that take no command (Unresolved / Forbidden) — their
     * reason is said in the dialog; with no option left the fields and the bind button are not drawn (WP-MVP1-FIX-LIVE2 finding 7 pattern).
     */
    const drawLinkChoice = (customers) => {
        const choice = cv.linkChoice(customers, state.pages.customers, t);
        byId('rc-link-customer').replaceChildren(...choice.options.map((o) => new Option(o.text, o.value)));
        const fields = byId('rc-link-fields');
        let note = byId('rc-link-crm-note');
        if (!note && fields) {
            note = document.createElement('div');
            note.id = 'rc-link-crm-note';
            note.className = 'small text-warning mb-2';
            fields.parentElement.insertBefore(note, fields);
        }
        if (note) {
            note.textContent = choice.notes.map((k) => t(k)).join(' ');
            note.classList.toggle('d-none', choice.notes.length === 0);
        }
        if (fields) {
            drawPager('rc-link-cpager', note || fields, false, cv.keys(customers.map((c) => c.customerRef)).length, 'customers', async () => {
                const reply = await read('customers');
                if (reply.ok) { state.data.customers = reply.json?.data || []; drawLinkChoice(state.data.customers); }
            });
        }
        const none = view.linkable(customers) === false;
        ['rc-link-fields', 'rc-link-reference-box', 'rc-link-submit'].forEach((id) => byId(id)?.classList.toggle('d-none', none));
        byId('rc-link-none')?.classList.toggle('d-none', !none);
        // MOD-0177-FU01: customers in the case, but none of this page takes a command (Unresolved / Forbidden) — not drawn either
        if (choice.options.length === 0) ['rc-link-fields', 'rc-link-reference-box', 'rc-link-submit'].forEach((id) => byId(id)?.classList.add('d-none'));
    };
    byId('rc-link-form')?.addEventListener('submit', async (event) => {
        event.preventDefault();
        const body = { transactionId: state.row.transactionId, customerRef: byId('rc-link-customer').value };
        const reference = byId('rc-link-reference').value.trim();
        if (reference) body.returnReference = reference;
        if (await run(() => decision.command(deps, caseId, 'return-links', body), 'returns', (reply) => fail(byId('rc-link-error'), reply))) modal('rc-link-modal').hide();
    });

    const openSegregation = (line) => {
        state.row = line;
        byId('rc-seg-line').textContent = `${[line.warehouseLabel, line.locationLabel].filter(Boolean).join(' · ')} · ${line.lot?.lotNumber || ''}`;
        byId('rc-seg-qty').value = String(line.request?.heldQuantity || line.quantity || '');
        byId('rc-seg-unit').textContent = `(${line.baseUomId})`;
        byId('rc-seg-note').value = '';
        ui.hideError(byId('rc-seg-error'));
        modal('rc-seg-modal').show();
    };
    byId('rc-seg-form')?.addEventListener('submit', async (event) => {
        event.preventDefault();
        const body = { nodeKey: state.row.nodeKey, requestId: state.row.request?.requestId, locationId: state.row.locationId, quantity: Number(byId('rc-seg-qty').value) };
        const note = byId('rc-seg-note').value.trim();
        if (note) body.note = note;
        if (await run(() => decision.command(deps, caseId, 'segregations', body), 'stock', (reply) => fail(byId('rc-seg-error'), reply))) modal('rc-seg-modal').hide();
    });

    // ── the signed decisions: dialog step 1 (prepare) → step 2 (MOD-0022) → command ─────────────────────────────────
    const TITLES = { approve: 'Recall.Sign.ApproveTitle', complete: 'Recall.Sign.CompleteTitle', close: 'Recall.Sign.CloseTitle' };
    const openDecision = async (kind) => {
        const c = state.detail;
        let effectiveness = c.effectiveness;
        if (kind !== 'approve' && !effectiveness) effectiveness = (await read('effectiveness')).json?.data;
        const openRemains = kind === 'close' && view.hasOpen(effectiveness);
        state.dialog = { kind, openRemains, prepared: null };
        byId('rc-sign-title').textContent = t(TITLES[kind]);
        const lines = kind === 'approve'
            ? [t('Recall.Scope.Summary', c.counts?.scopeItems ?? '', c.counts?.excludedItems ?? '', c.scopeRevision)]
            : (effectiveness?.totals || []).map((x) => `${t('Recall.Eff.Shipped')} ${ui.qty(x.shipped)} − ${t('Recall.Eff.Returned')} ${ui.qty(x.returned)} − ${t('Recall.Eff.Consumed')} ${ui.qty(x.consumed)} = ${t('Recall.Eff.Open')} ${ui.qty(x.open)} ${x.baseUomId} · ${percent(x.percent)}`);
        if (kind !== 'approve' && effectiveness) lines.push(t('Recall.Eff.Target', effectiveness.targetPercent, effectiveness.class));
        if (kind === 'close') {
            // the mockup's closure summary (L:301): the quarantine requests with their status and the notified customers
            const stock = (await read('stock')).json?.data || [];
            const requests = stock.filter((l) => l.request).map((l) => `${(l.request.holds || []).map((h) => h.holdNumber).join(', ') || l.lot?.lotNumber} (${t('Recall.ReqStatus.' + l.request.status)})`);
            lines.push(t('Recall.Sign.LineQuarantine', requests.join(', ') || t('Recall.Common.None')));
            lines.push(t('Recall.Sign.LineNotified', c.counts?.notified ?? 0, c.counts?.customers ?? 0));
        }
        byId('rc-sign-lines').innerHTML = lines.map((l) => `<li>${esc(l)}</li>`).join('');
        document.querySelectorAll('[data-sign-field]').forEach((f) => show(f, false));
        show(document.querySelector('[data-sign-field="note"]'), kind !== 'close');
        byId('rc-sign-note-label').textContent = t(kind === 'approve' ? 'Recall.Sign.ApproveNote' : 'Recall.Sign.CompleteNote');
        show(document.querySelector('[data-sign-field="summary"]'), kind === 'close');
        show(document.querySelector('[data-sign-field="acceptance"]'), openRemains);
        ['rc-sign-note', 'rc-sign-summary', 'rc-sign-acceptance'].forEach((id) => { byId(id).value = ''; byId(id).classList.remove('is-invalid'); byId(id).disabled = false; });
        show(byId('rc-sign-ready'), false);
        ui.hideError(byId('rc-sign-error'));
        show(byId('rc-sign-next'), true);
        show(byId('rc-sign-commit'), false);
        byId('rc-sign-step1').className = 'fw-medium';
        byId('rc-sign-step2').className = 'text-muted';
        modal('rc-sign-modal').show();
    };
    const dialogInput = () => ({
        caseId, version: state.detail.version, note: byId('rc-sign-note').value, summary: byId('rc-sign-summary').value,
        acceptance: byId('rc-sign-acceptance').value, openRemains: state.dialog.openRemains
    });
    byId('rc-sign-form')?.addEventListener('submit', async (event) => {
        event.preventDefault();
        ui.hideError(byId('rc-sign-error'));
        const first = await decision.prepare(deps, state.dialog.kind, dialogInput());
        if (!first.ok) {
            if (first.step === 'validate') {
                Object.keys(first.errors).forEach((field) => byId(`rc-sign-${field}`)?.classList.add('is-invalid'));
                return;
            }
            fail(byId('rc-sign-error'), first.reply, state.dialog.kind);
            if (first.reply?.json?.error?.code === 'RECALL_CONFLICT') await refresh();
            return;
        }
        state.dialog.prepared = first.prepared;
        ['rc-sign-note', 'rc-sign-summary', 'rc-sign-acceptance'].forEach((id) => { byId(id).disabled = true; });
        byId('rc-sign-step1').className = 'text-muted';
        byId('rc-sign-step2').className = 'fw-medium';
        byId('rc-sign-ready').textContent = first.signatureRequired ? t('Recall.Sign.ToSign') : t('Recall.Sign.NoSignature');
        show(byId('rc-sign-ready'), true);
        byId('rc-sign-commit-text').textContent = t(first.signatureRequired ? 'Recall.Sign.SignSave' : 'Recall.Sign.Save');
        show(byId('rc-sign-next'), false);
        show(byId('rc-sign-commit'), true);
    });
    byId('rc-sign-commit')?.addEventListener('click', async () => {
        const { kind, prepared } = state.dialog;
        if (decision.needsSignature(prepared) && !window.ESign?.open) { ui.showError(byId('rc-sign-error'), t('Recall.Errors.ESIGN_UNAVAILABLE')); return; }
        const result = await decision.signAndCommit(deps, kind, prepared, dialogInput());
        if (result.ok) {
            modal('rc-sign-modal').hide();
            toast(result.signatureId ? t('Recall.Sign.DoneSigned', result.signatureId) : t('Recall.Case.Saved'));
            await refresh();
            return;
        }
        if (result.cancelled) { ui.showError(byId('rc-sign-error'), t('Recall.Sign.Cancelled')); return; }
        fail(byId('rc-sign-error'), result.reply, kind);
    });

    // ── wiring ──────────────────────────────────────────────────────────────────────────────────────────────────
    const on = (name, handler) => action(name)?.addEventListener('click', handler);
    on('save-marks', saveMarks);
    on('submit', () => run(() => decision.command(deps, caseId, 'submit', {}, state.detail.version), 'scope'));
    on('return', () => askReason(t('Recall.Reason.ReturnTitle'), 'return'));
    on('cancel', () => askReason(t('Recall.Reason.CancelTitle'), 'cancel'));
    on('approve', () => openDecision('approve'));
    on('eff-start', () => run(() => decision.command(deps, caseId, 'effectiveness/start', {}, state.detail.version), 'effectiveness'));
    on('eff-complete', () => openDecision('complete'));
    on('close', () => openDecision('close'));
    on('rescan', () => { state.pages.diff = 1; return rescanDiff(); });
    on('revise', () => {
        const addNodeKeys = [...document.querySelectorAll('#rc-diff [data-add]:checked')].map((b) => b.dataset.add);
        const reason = byId('rc-revise-reason').value.trim();
        if (addNodeKeys.length === 0 || reason.length < decision.MIN) { ui.showError(byId('rc-error'), t('Recall.Common.ReasonMin')); return; }
        run(() => decision.command(deps, caseId, 'revise', { addNodeKeys, reason }, state.detail.version), 'scope').then((ok) => { if (ok) show(byId('rc-diff'), false); });
    });
    on('quarantine-send', () => {
        const nodeKeys = [...state.selected];
        if (nodeKeys.length > 0) run(() => decision.command(deps, caseId, 'quarantine', { nodeKeys }), 'stock');
    });
    document.querySelectorAll('#rc-case-tabs [data-rc-tab]').forEach((tab) => tab.addEventListener('shown.bs.tab', () => {
        const name = tab.dataset.rcTab;
        adjustLists(byId(`rc-tab-${name}`));
        if (!state.loaded[name]) { state.loaded[name] = true; loaders[name](); }
    }));

    document.addEventListener('DOMContentLoaded', async () => {
        Object.keys(LISTS).forEach(mountList); // FIX-UI-01: every tab list is built once, now; the reads below hand them their rows
        if (await loadCase()) { state.loaded.scope = true; await loaders.scope(); }
    });
})();
