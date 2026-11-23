/**
 * MOD-0180 DL-4 — Dalga İstisna Kuyruğu (WAVEEXCEPTIONS) — DataTables index script.
 *
 * THE LIST IS A COMPONENT (BL-440): Save View, column state, filters and paging come from DitenDataTable.createList. This file writes only the
 * screen's own business: columns and badges (kind and status are an icon AND a word), the QuickView with its links (the wave, MOD-0178's task,
 * the stock movements — stock is never corrected here) and the ACTION form: remove the order from the wave / move it to the next wave (+ an
 * optional target) / ignore — only the actions the exception's kind allows (pack §8.10), each with a reason of 10–500.
 *
 * SERVER MODE, PROXY PROFILE (pack §11): '/Warehouse/WaveExceptions/api' translates the factory's wire for listWaveExceptions; the browser never
 * calls the inventory service (5067), /api/warehouse or the Gateway. Nothing is created and nothing is deleted on this screen.
 */
'use strict';

const WaveExceptionsList = (function () {
    let list = null;

    const tableEl = document.querySelector('.datatables-waveexceptions');
    const root = '/Warehouse/WaveExceptions';
    const endpoint = '/Warehouse/WaveExceptions/api';
    const L = () => window.L10n || {};
    const W = (key) => (L().Words || {})[key] || '';
    const byId = (id) => document.getElementById(id);
    const esc = (value) => String(value ?? '').replace(/[&<>"']/g, (c) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));
    const can = (key) => window.Permissions?.has?.(key) === true;
    const getAuthHeaders = (includeJson = false) => window.DitenDataTable?.getAuthHeaders?.(includeJson) || {};
    const newKey = () => (window.crypto?.randomUUID ? window.crypto.randomUUID() : 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, (c) => {
        const r = Math.random() * 16 | 0;
        return (c === 'x' ? r : (r & 0x3 | 0x8)).toString(16);
    }));
    const token = () => document.querySelector('input[name="__RequestVerificationToken"]')?.value || '';
    const offcanvas = (id) => (byId(id) ? window.bootstrap?.Offcanvas.getOrCreateInstance(byId(id)) : null);
    const format = (template, ...values) => values.reduce((text, value, i) => text.replace(`{${i}}`, value ?? ''), template || '');
    const dateText = (value) => (value ? new Date(value).toLocaleString(document.documentElement.lang || undefined) : '—');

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
    const showAlert = (id, text) => { const box = byId(id); if (box) { box.textContent = text || ''; box.classList.toggle('d-none', !text); } };
    const reload = () => list?.dt?.ajax?.reload(null, false);

    // ─── Badges: an icon AND a word (never colour alone) ─────────────────────
    const kindLook = {
        ShortPick: ['warning', 'bx-minus-circle'], StockMissing: ['danger', 'bx-package'], LotUnderRecall: ['danger', 'bx-shield-x'], CutoffMissed: ['danger', 'bx-time-five'],
        TaskWaitingLong: ['warning', 'bx-hourglass'], OrderCancelledInWave: ['dark', 'bx-block'], OrderNotIssuable: ['warning', 'bx-error']
    };
    const statusLook = { Open: ['danger', 'bx-bell'], Resolved: ['success', 'bx-check-circle'], Ignored: ['secondary', 'bx-hide'] };
    const badge = (look, text) => `<span class="badge bg-label-${look[0]}"><i class="bx ${look[1]} me-1" aria-hidden="true"></i>${esc(text)}</span>`;
    const kindBadge = (kind) => badge(kindLook[kind] || ['secondary', 'bx-question-mark'], W(`WaveException.Kind.${kind}`));
    const statusBadge = (status) => badge(statusLook[status] || ['secondary', 'bx-question-mark'], W(`WaveException.Status.${status}`));
    const resolver = (row) => {
        const r = row.resolution;
        if (!r) return '—';
        if (r.action === 'SystemCleared' || !r.by) return W('ActorSystem');
        return r.byName || W('NameUnknown');
    };

    // ─── Filters ─────────────────────────────────────────────────────────────
    const filterFields = [
        { id: 'filterWarehouse', key: 'warehouseId', kind: 'text' },
        { id: 'filterStatus', key: 'status', kind: 'multi' },
        { id: 'filterKind', key: 'kind', kind: 'multi' }
    ];

    const loadLookupOptions = async () => {
        const el = byId('filterWarehouse');
        if (!el || !window.jQuery?.fn?.select2) return;
        const $el = window.jQuery(el);
        $el.select2({
            placeholder: $el.data('placeholder') || '',
            allowClear: true,
            width: 'element',
            dropdownParent: window.jQuery(document.body),
            dropdownCssClass: 'dt-inline-filter-dropdown',
            selectionCssClass: 'form-select form-select-sm',
            language: { searching: () => L().Searching || '', noResults: () => L().NoResults || '' },
            ajax: {
                url: `${root}/warehouses`,
                dataType: 'json',
                delay: 250,
                data: (params) => ({ q: params.term || '' }),
                processResults: (answer) => {
                    const notice = byId('wx-picker-unavailable');
                    if (notice) { notice.textContent = answer?.available === false ? W('Wave.Error.ServiceUnavailable') : ''; notice.classList.toggle('d-none', answer?.available !== false); }
                    return { results: (answer?.items || []).map((item) => ({ id: item.value, text: item.text })) };
                }
            }
        });
    };

    const onListError = (xhr) => {
        let message = '';
        try { message = JSON.parse(xhr?.responseText || '{}')?.error?.message || ''; } catch (error) { message = ''; }
        showAlert('wx-list-error', message || W('Wave.Error.ServiceUnavailable'));
    };

    const onListResponse = (json) => {
        byId('wx-list-error')?.classList.add('d-none');
        byId('wx-warehouse-required')?.classList.toggle('d-none', json?.warehouseRequired !== true);
    };

    // ─── QuickView ───────────────────────────────────────────────────────────
    let current = null; // { exception, etag }

    const populateDetailsOffcanvas = async (row) => {
        current = null;
        byId('offcanvasDetailsPreviewLabel').textContent = W(`WaveException.Kind.${row.kind}`);
        byId('oc-subtitle').innerHTML = statusBadge(row.status);
        showAlert('oc-error', '');
        byId('oc-btn-resolve')?.classList.add('d-none');
        const answer = await getJson(`${root}/exception/${encodeURIComponent(row.exceptionId)}`);
        if (!answer.ok) { showAlert('oc-error', failure(answer)); return; }
        const x = answer.json.exception;
        current = { exception: x, etag: answer.json.etag };
        byId('oc-subtitle').innerHTML = statusBadge(x.status);
        byId('oc-meaning').textContent = W(`WaveException.Meaning.${x.kind}`);
        byId('oc-wave').textContent = x.waveNumber || '—';
        byId('oc-order').textContent = x.outboundNumber || '—';
        byId('oc-line').textContent = x.lineSeq ?? '—';
        byId('oc-task').textContent = x.taskNumber || '—';
        byId('oc-detected').textContent = dateText(x.detectedAt);
        const r = x.resolution;
        byId('oc-resolution-block')?.classList.toggle('d-none', !r);
        if (r) {
            byId('oc-res-action').textContent = W(`WaveException.Resolution.${r.action}`);
            byId('oc-res-by').textContent = resolver(x);
            byId('oc-res-at').textContent = dateText(r.at);
            byId('oc-res-reason').textContent = r.reason || '—';
        }
        const wave = byId('oc-link-wave');
        if (wave) { wave.href = `/Warehouse/Waves/Details/${encodeURIComponent(x.waveId)}`; wave.classList.remove('d-none'); }
        const task = byId('oc-link-task');
        if (task) {
            task.classList.toggle('d-none', !x.taskNumber);
            task.href = `/Warehouse/PickTasks?waveId=${encodeURIComponent(x.waveId)}&search=${encodeURIComponent(x.taskNumber || '')}`;
        }
        byId('oc-link-stock')?.classList.toggle('d-none', !['StockMissing', 'ShortPick'].includes(x.kind));
        byId('oc-btn-resolve')?.classList.toggle('d-none', !(x.allowedActions || []).length);
    };

    // ─── The action form (the screen's only write) ───────────────────────────
    let formState = null; // { exception, etag, key }

    const chosenAction = () => document.querySelector('input[name="wxAction"]:checked')?.value || '';

    const toggleTarget = () => byId('wxTargetBlock')?.classList.toggle('d-none', chosenAction() !== 'MoveToNextWave');

    const loadTargets = async (warehouseId) => {
        const select = byId('wxTarget');
        if (!select) return;
        select.length = 1;                                                  // keep the "default target" option
        const hint = byId('wxTargetHint');
        const answer = await getJson(`${root}/targets?warehouseId=${encodeURIComponent(warehouseId)}`);
        if (!answer.ok || answer.json?.available === false) { if (hint) hint.textContent = W('TargetUnavailable'); return; }
        if (hint) hint.textContent = W('TargetHint');
        (answer.json?.items || []).forEach((w) => select.add(new Option(format(W('TargetOption'), w.text, (w.cutoffLocal || '').replace('T', ' ')), w.value)));
    };

    const openForm = async (id) => {
        if (!can('warehouse.waves.exceptions.resolve')) return;
        const answer = await getJson(`${root}/exception/${encodeURIComponent(id)}`);
        if (!answer.ok) { window.showToast?.(failure(answer), 'error'); return; }
        const x = answer.json.exception;
        const allowed = x.allowedActions || [];
        if (!allowed.length) { window.showToast?.(W('NoActions'), 'info'); return; }
        formState = { exception: x, etag: answer.json.etag, key: newKey() };
        showAlert('formWaveExceptionAlert', '');
        ['wxActionError', 'wxReasonError'].forEach((e) => { byId(e).textContent = ''; });
        byId('offcanvasCreateEditLabel').textContent = W(`WaveException.Kind.${x.kind}`);
        byId('wxSubject').textContent = x.outboundNumber ? format(W('SubjectOrder'), x.waveNumber, x.outboundNumber) : format(W('SubjectWave'), x.waveNumber);
        // only the actions this kind allows are offered (pack §8.10); the others are not drawn at all
        document.querySelectorAll('[data-wx-action]').forEach((block) => {
            const action = block.getAttribute('data-wx-action');
            block.classList.toggle('d-none', !allowed.includes(action));
            const radio = block.querySelector('input');
            if (radio) radio.checked = allowed.length === 1 && allowed[0] === action;
        });
        byId('wxReason').value = '';
        byId('wxTarget').value = '';
        toggleTarget();
        offcanvas('offcanvasCreateEdit')?.show();
        if (allowed.includes('MoveToNextWave')) loadTargets(x.warehouseId);
    };

    const submitForm = async () => {
        if (!formState) return;
        showAlert('formWaveExceptionAlert', '');
        ['wxActionError', 'wxReasonError'].forEach((e) => { byId(e).textContent = ''; });
        const action = chosenAction();
        const reason = byId('wxReason').value.trim();
        if (!action) { byId('wxActionError').textContent = W('ValidationAction'); return; }
        if (reason.length < 10) { byId('wxReasonError').textContent = W('Wave.Error.WAVE_REASON_REQUIRED'); return; }
        const body = { idempotencyKey: formState.key, ifMatch: formState.etag, action, reason };
        if (action === 'MoveToNextWave' && byId('wxTarget').value) body.targetWaveId = byId('wxTarget').value;
        const answer = await post(`${root}/resolve/${encodeURIComponent(formState.exception.exceptionId)}`, body);
        if (!answer.ok) {
            showAlert('formWaveExceptionAlert', failure(answer));
            // the order may already have left the wave although the move did not finish (pack §8.10): the queue is read again
            if (answer.json?.error?.details?.orderWithdrawn === true || answer.json?.error?.code === 'WAVE_CONFLICT') { formState.key = newKey(); reload(); }
            return;
        }
        offcanvas('offcanvasCreateEdit')?.hide();
        const moved = answer.json?.targetWaveNumber;
        window.showToast?.(moved ? format(W('MovedTo'), moved) : (answer.json?.message || ''), 'success');
        formState = null;
        reload();
    };

    const renderAction = (full) => {
        const rowJson = JSON.stringify(full).replace(/'/g, '&#39;');
        return window.DitenDataTable.renderActions([
            { key: 'quickView', className: 'js-quick-view', icon: 'bx bx-show', attrs: { 'data-json': rowJson, title: L().QuickView, 'aria-label': L().QuickView } },
            { key: 'resolve', visible: can('warehouse.waves.exceptions.resolve') && (full.allowedActions || []).length > 0, icon: 'bx bx-check-shield',
              text: W('WaveException.Action.Resolve'), attrs: { 'data-json': rowJson } }
        ]);
    };

    // ─── The list ────────────────────────────────────────────────────────────
    const initDataTable = async () => {
        if (!tableEl) return;
        list = await window.DitenDataTable.createList({
            tableEl,
            dataMode: 'server',
            export: { mode: 'server', url: '/Warehouse/WaveExceptions/export', fileName: 'wave-exceptions' },
            ajax: { url: endpoint, type: 'GET', error: onListError },
            onResponse: onListResponse,
            actions: { onRowAction: { resolve: ({ row }) => row?.exceptionId && openForm(row.exceptionId) } },
            toolbar: { addNewText: '', colvisColumns: [2, 3, 4, 5, 6, 7] },
            filters: { hostId: 'inlineFilterHost', collapseId: 'inlineFilterCollapse', fields: filterFields, loadOptions: loadLookupOptions },
            savedView: { moduleKey: 'Warehouse', pageKey: 'WaveExceptions', saveViewColumnIndexes: [2, 3, 4, 5, 6, 7], defaultVisibleColumnIndexes: [2, 3, 4, 5, 6, 7], baseOrder: [] },
            quickView: { offcanvasId: 'offcanvasDetailsPreview', populate: populateDetailsOffcanvas },
            config: {
                ordering: false,
                searching: false,
                language: { emptyTable: W('EmptyList'), zeroRecords: W('EmptyList') },
                columns: [
                    { data: 'exceptionId', name: 'control' },
                    { data: 'waveNumber', name: 'wave' },
                    { data: 'outboundNumber', name: 'order', defaultContent: '' },
                    { data: 'lineSeq', name: 'line', defaultContent: '' },
                    { data: 'kind', name: 'kind' },
                    { data: 'detectedAt', name: 'detected' },
                    { data: 'status', name: 'status' },
                    { data: 'exceptionId', name: 'resolvedBy' },
                    { data: 'exceptionId', name: 'action' }
                ],
                columnDefs: [
                    { targets: 0, className: 'control', searchable: false, orderable: false, responsivePriority: 2, render: () => '' },
                    { targets: 1, render: (data) => `<span class="fw-medium text-heading font-monospace">${esc(data)}</span>` },
                    { targets: 2, render: (data) => (data ? `<span class="font-monospace">${esc(data)}</span>` : '—') },      // CutoffMissed: the subject is the wave
                    { targets: 3, render: (data) => esc(data ?? '—') },
                    { targets: 4, render: (data) => kindBadge(data) },
                    { targets: 5, render: (data) => `<small class="text-muted">${esc(dateText(data))}</small>` },
                    { targets: 6, render: (data) => statusBadge(data) },
                    { targets: 7, render: (data, type, full) => esc(resolver(full)) },
                    { targets: -1, title: L().Actions, searchable: false, orderable: false, className: 'cell-fit all', render: (data, type, full) => renderAction(full) }
                ]
            }
        });
    };

    const bindEvents = () => {
        byId('btnApplyWaveException')?.addEventListener('click', submitForm);
        document.querySelectorAll('input[name="wxAction"]').forEach((el) => el.addEventListener('change', toggleTarget));
        byId('oc-btn-resolve')?.addEventListener('click', () => current && openForm(current.exception.exceptionId));
    };

    return {
        init: function () {
            initDataTable();
            bindEvents();
        }
    };
})();

document.addEventListener('DOMContentLoaded', () => WaveExceptionsList.init());
