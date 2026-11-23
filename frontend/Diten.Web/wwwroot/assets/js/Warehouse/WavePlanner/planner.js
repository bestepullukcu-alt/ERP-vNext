/**
 * MOD-0180 DL-4 — Dalga Planlayıcı (WAVEPLANNER) — the board (pack §8.15, §11; Q-19: not a DataTable).
 *
 * Left: the warehouse's eligible outbound orders (a row the service marks not eligible — reservation still pending — is grey, says why and can
 * never be added). Right: the Draft waves as cards (fill, cutoff on the warehouse's clock, limit warnings) with their orders.
 *
 * ONE WRITE, WHATEVER THE GESTURE (AC-45): the "Ekle" button, Enter on a row, the target chooser (Shift+Enter) and a drop on a wave card all call
 * add(); the "Çıkar" button and Delete on a card's order call remove(). Both go to the same-origin proxy ('/Warehouse/WavePlanner/add-orders/{wave}'
 * and '/remove-orders/{wave}') with a fresh Idempotency-Key and the wave's ETag as If-Match. Drag-and-drop is a mouse / touch convenience only;
 * on a narrow screen (≤ 767 px) it is switched off and the board is a read-only list with the "Ekle" buttons. Every result is spoken in the
 * aria-live region. The browser never calls the inventory service, /api/warehouse or the Gateway.
 */
'use strict';

window.WavePlanner = (function () {
    const root = '/Warehouse/WavePlanner';
    const NARROW = '(max-width: 767.98px)';
    const L = () => window.L10n || {};
    const W = (key) => (L().Words || {})[key] || '';
    const byId = (id) => document.getElementById(id);
    const esc = (value) => String(value ?? '').replace(/[&<>"']/g, (c) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));
    const format = (template, ...values) => values.reduce((text, value, i) => text.replace(`{${i}}`, value ?? ''), template || '');
    const can = (key) => window.Permissions?.has?.(key) === true;
    const getAuthHeaders = (includeJson = false) => window.DitenDataTable?.getAuthHeaders?.(includeJson)
        || (includeJson ? { 'Content-Type': 'application/json', Accept: 'application/json' } : { Accept: 'application/json' });
    const newKey = () => (window.crypto?.randomUUID ? window.crypto.randomUUID() : 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, (c) => {
        const r = Math.random() * 16 | 0;
        return (c === 'x' ? r : (r & 0x3 | 0x8)).toString(16);
    }));
    const token = () => document.querySelector('input[name="__RequestVerificationToken"]')?.value || '';

    const state = { warehouseId: '', candidates: [], waves: [], orders: {}, targetId: null, search: '', shipTo: '', busy: false };

    const getJson = async (url) => {
        const res = await fetch(url, { credentials: 'same-origin', headers: getAuthHeaders() });
        let json = null;
        try { json = await res.json(); } catch (error) { json = null; }
        return { ok: res.ok, status: res.status, json };
    };

    const post = async (url, body) => {
        const headers = Object.assign({}, getAuthHeaders(true), { RequestVerificationToken: token() });
        const res = await fetch(url, { method: 'POST', credentials: 'same-origin', headers, body: JSON.stringify(body) });
        let json = null;
        try { json = await res.json(); } catch (error) { json = null; }
        return { ok: res.ok, status: res.status, json };
    };

    const failure = (answer) => answer?.json?.error?.message || W('Wave.Error.Generic');
    const canUpdate = () => can('warehouse.waves.update');
    const narrow = () => (typeof window.matchMedia === 'function' ? window.matchMedia(NARROW).matches === true : false);

    /** Every outcome — success or refusal — is written to the aria-live region (and shown as the board's status line). */
    const announce = (text, isError = false) => {
        const live = byId('wp-live');
        if (!live) return;
        live.textContent = text || '';
        live.classList.toggle('text-danger', isError === true);
    };

    const showError = (text) => { const box = byId('wp-error'); if (box) { box.textContent = text || ''; box.classList.toggle('d-none', !text); } };

    const wave = (id) => state.waves.find((w) => w.waveId === id) || null;
    const candidate = (id) => state.candidates.find((c) => c.outboundId === id) || null;
    const target = () => wave(state.targetId);

    // ─── Rendering ───────────────────────────────────────────────────────────
    const shipToText = (s) => [s?.name, s?.city, s?.postalCode, (s?.country || '').toUpperCase()].filter(Boolean).join(' · ');

    const candidateHtml = (c) => {
        const addable = c.eligible === true && canUpdate();
        const dragging = addable && !narrow();
        const reason = c.eligible === true ? '' : W(`Planner.Ineligible.${c.ineligibleReason || 'AllocationPending'}`);
        return `<li class="wp-candidate list-group-item${c.eligible === true ? '' : ' wp-ineligible'}" tabindex="0" data-outbound-id="${esc(c.outboundId)}"`
            + ` draggable="${dragging ? 'true' : 'false'}"${c.eligible === true ? '' : ' aria-disabled="true"'}>`
            + '<div class="d-flex flex-wrap align-items-start justify-content-between gap-2"><div class="min-w-0">'
            + `<span class="fw-medium font-monospace">${esc(c.outboundNumber)}</span>${c.orderRef ? ` <small class="text-muted">${esc(c.orderRef)}</small>` : ''}`
            + `<small class="d-block text-muted text-break">${esc(shipToText(c.shipTo))}</small>`
            + `<small class="d-block text-muted">${esc(format(W('Planner.Counts'), c.lineCount ?? 0, c.plannedTaskCount ?? 0))} · ${esc(W('Planner.WeightVolume'))}</small>`
            + (reason ? `<small class="d-block wp-reason"><i class="bx bx-time-five me-1" aria-hidden="true"></i>${esc(reason)}</small>` : '')
            + '</div>'
            + (addable ? '<div class="d-flex flex-wrap gap-2 wp-row-actions">'
                + `<button type="button" class="btn btn-sm btn-primary wp-add" data-action="add"><i class="bx bx-plus me-1" aria-hidden="true"></i>${esc(W('Planner.Action.Add'))}</button>`
                + `<button type="button" class="btn btn-sm btn-label-secondary wp-choose" data-action="choose" aria-haspopup="listbox">${esc(W('Planner.Action.ChooseTarget'))}</button>`
                + '</div>' : '')
            + '</div><div class="wp-chooser d-none mt-2"></div></li>';
    };

    const warningHtml = (w) => (w.limitWarnings || []).map((x) =>
        `<span class="badge bg-label-warning text-wrap"><i class="bx bx-error me-1" aria-hidden="true"></i>${esc(format(W(`Wave.LimitWarning.${x.kind}`), x.actual, x.limit))}</span>`).join(' ');

    const fillText = (w) => format(W('Planner.Fill'), w.maxOrders ? `${w.orderCount ?? 0} / ${w.maxOrders}` : (w.orderCount ?? 0),
        w.maxLines ? `${w.lineCount ?? 0} / ${w.maxLines}` : (w.lineCount ?? 0));

    const waveHtml = (w) => {
        const isTarget = w.waveId === state.targetId;
        const orders = state.orders[w.waveId];
        const removable = canUpdate();
        return `<section class="wp-wave card${isTarget ? ' wp-target' : ''}" tabindex="0" data-wave-id="${esc(w.waveId)}" aria-label="${esc(w.number)}">`
            + '<div class="card-body"><div class="d-flex flex-wrap align-items-start justify-content-between gap-2 mb-2"><div class="min-w-0">'
            + `<a class="fw-medium font-monospace" href="/Warehouse/Waves/Details/${encodeURIComponent(w.waveId)}">${esc(w.number)}</a> <small class="text-muted">${esc(W(`Wave.Type.${w.waveType}`))}</small>`
            + `<small class="d-block text-muted">${esc(format(W('Planner.Cutoff'), (w.cutoffLocal || '').replace('T', ' '), w.timeZoneId || ''))}</small>`
            + `<small class="d-block">${esc(fillText(w))}</small>`
            + '</div>'
            + (isTarget ? `<span class="badge bg-label-primary"><i class="bx bx-target-lock me-1" aria-hidden="true"></i>${esc(W('Planner.TargetBadge'))}</span>`
                : `<button type="button" class="btn btn-sm btn-label-primary wp-select" data-action="select">${esc(W('Planner.Action.SelectTarget'))}</button>`)
            + '</div>'
            + (warningHtml(w) ? `<div class="mb-2">${warningHtml(w)}</div>` : '')
            + '<ul class="list-unstyled mb-0 wp-orders">'
            + (orders === undefined ? `<li class="text-muted small">${esc(W('Loading'))}</li>`
                : orders.length === 0 ? `<li class="text-muted small">${esc(W('Planner.EmptyOrders'))}</li>`
                : orders.map((o) => `<li class="wp-order d-flex align-items-center justify-content-between gap-2" tabindex="0" data-outbound-id="${esc(o.outboundId)}">`
                    + `<span class="font-monospace">${esc(o.outboundNumber)}</span>`
                    + (removable ? `<button type="button" class="btn btn-sm btn-label-danger wp-remove" data-action="remove" aria-label="${esc(format(W('Planner.RemoveLabel'), o.outboundNumber))}">`
                        + `<i class="bx bx-minus me-1" aria-hidden="true"></i>${esc(W('Planner.Action.Remove'))}</button>` : '')
                    + '</li>').join(''))
            + '</ul></div></section>';
    };

    const render = () => {
        const board = byId('wp-board');
        if (!board) return;
        board.classList.toggle('wp-narrow', narrow());
        const list = byId('wp-candidates');
        const cards = byId('wp-waves');
        if (list) {
            list.innerHTML = state.candidates.length ? state.candidates.map(candidateHtml).join('')
                : `<li class="list-group-item text-muted">${esc(state.warehouseId ? W('Planner.EmptyCandidates') : W('Planner.SelectWarehouseOrders'))}</li>`;
        }
        if (cards) {
            cards.innerHTML = state.waves.length ? state.waves.map(waveHtml).join('')
                : `<p class="text-muted mb-0">${esc(state.warehouseId ? W('Planner.EmptyWaves') : W('SelectWarehouse'))}</p>`;
        }
        const hint = byId('wp-target-hint');
        if (hint) hint.textContent = target() ? format(W('Planner.TargetIs'), target().number) : (state.waves.length ? W('Planner.NoTarget') : '');
    };

    // ─── Reads ───────────────────────────────────────────────────────────────
    const loadOrders = async (waveId) => {
        const answer = await getJson(`${root}/orders/${encodeURIComponent(waveId)}`);
        state.orders[waveId] = answer.ok ? (answer.json?.items || []) : [];
    };

    const load = async (warehouseId) => {
        state.warehouseId = warehouseId || '';
        state.candidates = [];
        state.waves = [];
        state.orders = {};
        showError('');
        if (!state.warehouseId) { state.targetId = null; render(); return; }
        const query = `warehouseId=${encodeURIComponent(state.warehouseId)}`;
        const tail = (state.search ? `&q=${encodeURIComponent(state.search)}` : '') + (state.shipTo ? `&shipTo=${encodeURIComponent(state.shipTo)}` : '');
        const [candidates, waves] = await Promise.all([getJson(`${root}/candidates?${query}&page=1${tail}`), getJson(`${root}/waves?${query}`)]);
        if (!candidates.ok || !waves.ok) { showError(failure(candidates.ok ? waves : candidates)); render(); return; }
        state.candidates = candidates.json?.items || [];
        state.waves = waves.json?.items || [];
        // the default target is the wave with the nearest cutoff (the service lists the Draft waves earliest cutoff first)
        if (!wave(state.targetId)) state.targetId = state.waves[0]?.waveId || null;
        render();
        await Promise.all(state.waves.map((w) => loadOrders(w.waveId)));
        render();
    };

    const reloadCandidates = async () => {
        const tail = (state.search ? `&q=${encodeURIComponent(state.search)}` : '') + (state.shipTo ? `&shipTo=${encodeURIComponent(state.shipTo)}` : '');
        const answer = await getJson(`${root}/candidates?warehouseId=${encodeURIComponent(state.warehouseId)}&page=1${tail}`);
        if (answer.ok) state.candidates = answer.json?.items || [];
    };

    // ─── The two writes ──────────────────────────────────────────────────────
    const applyWave = (updated) => {
        if (!updated?.waveId) return;
        const at = state.waves.findIndex((w) => w.waveId === updated.waveId);
        if (at >= 0) state.waves[at] = updated;
    };

    const write = async (kind, outboundId, waveId) => {
        if (state.busy) return false;
        const w = wave(waveId);
        if (!canUpdate() || !w) return false;
        state.busy = true;
        try {
            const answer = await post(`${root}/${kind === 'add' ? 'add-orders' : 'remove-orders'}/${encodeURIComponent(waveId)}`,
                { idempotencyKey: newKey(), ifMatch: w.etag, outboundIds: [outboundId] });
            if (!answer.ok) {
                announce(failure(answer), true);
                // a stale wave (409 WAVE_CONFLICT): the board is read again — never a silent overwrite (D-14)
                if (answer.json?.error?.code === 'WAVE_CONFLICT') await load(state.warehouseId);
                return false;
            }
            applyWave(answer.json?.wave);
            return true;
        } finally {
            state.busy = false;
        }
    };

    /** Adds an order to a wave — the ONE path of the button, Enter, the chooser and a drop. */
    const add = async (outboundId, waveId) => {
        const c = candidate(outboundId);
        if (!c) return false;
        if (c.eligible !== true) { announce(W(`Planner.Ineligible.${c.ineligibleReason || 'AllocationPending'}`), true); return false; }
        const w = wave(waveId);
        if (!w) { announce(W('Planner.NoTarget'), true); return false; }
        if (!await write('add', outboundId, waveId)) return false;
        await Promise.all([reloadCandidates(), loadOrders(waveId)]);
        render();
        announce(format(W('Planner.Added'), c.outboundNumber, w.number));
        return true;
    };

    /** Removes an order from its Draft wave — the ONE path of the button and Delete. */
    const remove = async (outboundId, waveId) => {
        const w = wave(waveId);
        const order = (state.orders[waveId] || []).find((o) => o.outboundId === outboundId);
        if (!w || !order) return false;
        if (!await write('remove', outboundId, waveId)) return false;
        await Promise.all([reloadCandidates(), loadOrders(waveId)]);
        render();
        announce(format(W('Planner.Removed'), order.outboundNumber, w.number));
        return true;
    };

    const selectTarget = (waveId) => {
        if (!wave(waveId)) return;
        state.targetId = waveId;
        render();
        announce(format(W('Planner.TargetIs'), wave(waveId).number));
    };

    /** Shift+Enter / "Hedef seç": a list of the Draft waves inside the row; choosing one adds the order to it. */
    const openChooser = (row) => {
        const host = row?.querySelector('.wp-chooser');
        const outboundId = row?.getAttribute('data-outbound-id');
        if (!host || !outboundId || !canUpdate() || candidate(outboundId)?.eligible !== true) return;
        if (!state.waves.length) { announce(W('Planner.EmptyWaves'), true); return; }
        host.innerHTML = `<label class="form-label small mb-1" for="wp-chooser-${esc(outboundId)}">${esc(W('Planner.ChooserLabel'))}</label>`
            + `<select class="form-select form-select-sm wp-chooser-select" id="wp-chooser-${esc(outboundId)}">`
            + `<option value="">${esc(W('Planner.ChooserPlaceholder'))}</option>`
            + state.waves.map((w) => `<option value="${esc(w.waveId)}">${esc(w.number)} · ${esc((w.cutoffLocal || '').replace('T', ' '))}</option>`).join('')
            + '</select>';
        host.classList.remove('d-none');
        host.querySelector('select')?.focus();
    };

    // ─── Events: clicks, keys, drag and drop ─────────────────────────────────
    const rowOf = (el) => el?.closest?.('.wp-candidate') || null;
    const cardOf = (el) => el?.closest?.('.wp-wave') || null;
    const orderOf = (el) => el?.closest?.('.wp-order') || null;

    const onClick = (event) => {
        const button = event.target.closest?.('[data-action]');
        if (!button) return;
        const action = button.getAttribute('data-action');
        if (action === 'add') add(rowOf(button)?.getAttribute('data-outbound-id'), state.targetId);
        else if (action === 'choose') openChooser(rowOf(button));
        else if (action === 'select') selectTarget(cardOf(button)?.getAttribute('data-wave-id'));
        else if (action === 'remove') remove(orderOf(button)?.getAttribute('data-outbound-id'), cardOf(button)?.getAttribute('data-wave-id'));
    };

    const onChange = (event) => {
        const select = event.target.closest?.('.wp-chooser-select');
        if (!select || !select.value) return;
        const outboundId = rowOf(select)?.getAttribute('data-outbound-id');
        state.targetId = select.value;
        add(outboundId, select.value);
    };

    const onKeyDown = (event) => {
        if (event.target.closest?.('button, select, input, a')) return;      // a control keeps its own keys
        const row = rowOf(event.target);
        if (row && event.key === 'Enter') {
            event.preventDefault();
            if (event.shiftKey) openChooser(row); else add(row.getAttribute('data-outbound-id'), state.targetId);
            return;
        }
        const order = orderOf(event.target);
        if (order && event.key === 'Delete') {
            event.preventDefault();
            remove(order.getAttribute('data-outbound-id'), cardOf(order)?.getAttribute('data-wave-id'));
            return;
        }
        const card = cardOf(event.target);
        if (card && !order && event.key === 'Enter') { event.preventDefault(); selectTarget(card.getAttribute('data-wave-id')); }
    };

    const DRAG_TYPE = 'text/plain';
    const onDragStart = (event) => {
        const row = rowOf(event.target);
        if (!row || row.getAttribute('draggable') !== 'true' || narrow()) { event.preventDefault?.(); return; }
        event.dataTransfer?.setData(DRAG_TYPE, row.getAttribute('data-outbound-id'));
        if (event.dataTransfer) event.dataTransfer.effectAllowed = 'move';
    };
    const onDragOver = (event) => {
        const card = cardOf(event.target);
        if (!card || narrow() || !canUpdate()) return;
        event.preventDefault();
        card.classList.add('wp-drop');
    };
    const onDragLeave = (event) => cardOf(event.target)?.classList.remove('wp-drop');
    const onDrop = (event) => {
        const card = cardOf(event.target);
        if (!card || narrow()) return;
        event.preventDefault();
        card.classList.remove('wp-drop');
        const outboundId = event.dataTransfer?.getData(DRAG_TYPE);
        if (outboundId) add(outboundId, card.getAttribute('data-wave-id'));
    };

    let bound = false;
    const bind = () => {
        const board = byId('wp-board');
        if (!board || bound) return;
        bound = true;
        board.addEventListener('click', onClick);
        board.addEventListener('change', onChange);
        board.addEventListener('keydown', onKeyDown);
        board.addEventListener('dragstart', onDragStart);
        board.addEventListener('dragover', onDragOver);
        board.addEventListener('dragleave', onDragLeave);
        board.addEventListener('drop', onDrop);
        // crossing the narrow / wide line redraws the rows (draggable on / off)
        if (typeof window.matchMedia === 'function') window.matchMedia(NARROW).addEventListener?.('change', render);
    };

    return {
        state,
        bind,
        render,
        load,
        add,
        remove,
        selectTarget,
        setFilters(search, shipTo) { state.search = (search || '').trim(); state.shipTo = (shipTo || '').trim(); },
        reset() { bound = false; Object.assign(state, { warehouseId: '', candidates: [], waves: [], orders: {}, targetId: null, search: '', shipTo: '', busy: false }); }
    };
})();
