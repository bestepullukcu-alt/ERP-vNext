/**
 * MOD-0182 DL-2 — Okutma Olayları (SCANEVENTS, Scan Event Monitor) — DataTables index script.
 *
 * THE LIST IS A COMPONENT (BL-440): Save View, column state, filters, paging and export come from DitenDataTable.createList. This file
 * writes only the screen's own business: the cards (last 24 hours), the columns, the result badges ("Aşıldı — sorumlu", "elle"), and the
 * side panel with the event's override attempts.
 *
 * SERVER MODE, PROXY PROFILE (pack §11): '/Warehouse/ScanEvents/api' translates the factory's wire for listScanEvents; the browser never
 * calls the inventory service (5067), /api/warehouse or the Gateway. READ-ONLY: a scan event is insert-only — no form, no edit, no delete
 * (G-0182-01). The warehouse is REQUIRED: without one the list is empty and the page says so. No id is drawn — names and codes only.
 */
'use strict';

const ScanEventsList = (function () {
    let list = null;

    const tableEl = document.querySelector('.datatables-scanevents');
    const endpoint = '/Warehouse/ScanEvents/api';
    const root = '/Warehouse/ScanEvents';
    const L = () => window.L10n || {};
    const W = (key) => (L().Words || {})[key] || '';
    const byId = (id) => document.getElementById(id);
    const esc = (value) => String(value ?? '').replace(/[&<>"']/g, (c) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));
    const getAuthHeaders = (includeJson = false) => window.DitenDataTable?.getAuthHeaders?.(includeJson) || {};
    const format = (template, ...values) => values.reduce((text, value, i) => text.replace(`{${i}}`, value ?? ''), template || '');
    const locale = () => document.documentElement.lang || undefined;
    const when = (iso) => {
        if (!iso) return '';
        const date = new Date(iso);
        return Number.isNaN(date.getTime()) ? '' : date.toLocaleString(locale(), { dateStyle: 'short', timeStyle: 'medium' });
    };

    const getJson = async (url) => {
        try {
            const res = await fetch(url, { credentials: 'same-origin', headers: getAuthHeaders() });
            let json = null;
            try { json = await res.json(); } catch (error) { json = null; }
            return { ok: res.ok, status: res.status, json };
        } catch (error) {
            return { ok: false, status: 0, json: null };
        }
    };

    const failure = (answer) => answer?.json?.error?.message || W('Barcode.Error.ServiceUnavailable');
    const reload = () => list?.dt?.ajax?.reload(null, false);

    // ─── Badges (icon + text — never colour alone) ───────────────────────────
    const outcomeBadge = (row) => {
        const look = { Accepted: ['bg-label-success', 'bx-check-circle'], Warning: ['bg-label-warning', 'bx-error'], Rejected: ['bg-label-danger', 'bx-x-circle'] }[row.outcome]
            || ['bg-label-secondary', 'bx-help-circle'];
        let html = `<span class="badge ${look[0]} me-1"><i class="bx ${look[1]} me-1" aria-hidden="true"></i>${esc(W(`Barcode.Outcome.${row.outcome}`))}</span>`;
        if (row.reasonCode) html += `<small class="text-muted d-block">${esc(W(`Barcode.Reason.${row.reasonCode}`))}</small>`;
        if (row.override) html += `<span class="badge bg-label-info mt-1"><i class="bx bx-shield-quarter me-1" aria-hidden="true"></i>${esc(format(W('Overridden'), row.override.supervisorName))}</span>`;
        if (row.manual) html += `<span class="badge bg-label-secondary mt-1 ms-1"><i class="bx bx-edit-alt me-1" aria-hidden="true"></i>${esc(W('ManualBadge'))}</span>`;
        return html;
    };

    /** What was read, as a person reads it: GTIN / lot / expiry / serial / SSCC when parsed, else the resolved code, else the raw value. */
    const readValue = (row) => {
        const p = row.parsed || {};
        const r = row.resolved || {};
        const parts = [];
        if (p.gtin) parts.push(`${W('FieldGtin')} ${p.gtin}`);
        if (p.lot || r.lotNumber) parts.push(`${W('FieldLot')} ${p.lot || r.lotNumber}`);
        if (p.expiry) parts.push(`${W('FieldExpiry')} ${p.expiry}`);
        if (p.serial) parts.push(`${W('FieldSerial')} ${p.serial}`);
        if (p.sscc) parts.push(`${W('FieldSscc')} ${p.sscc}`);
        if (!parts.length && r.locationCode) parts.push(r.locationCode);
        if (!parts.length && r.skuCode) parts.push(r.skuCode);
        if (!parts.length) parts.push(row.rawValue || '');
        return parts.map((part) => `<span class="d-block text-break">${esc(part)}</span>`).join('');
    };

    const contextText = (row) => {
        const kind = row.context?.kind ? W(`Barcode.Context.${row.context.kind}`) : '';
        const step = row.context?.step ? W(`Barcode.Step.${row.context.step}`) : '';
        return step ? `${kind} · ${step}` : kind;
    };

    const taskLink = (row) => (row.taskUrl
        ? `<a href="${esc(row.taskUrl)}" class="text-nowrap"><i class="bx bx-link-external me-1" aria-hidden="true"></i>${esc(W(`Barcode.Task.${row.context?.kind}`))}</a>`
        : `<span class="text-muted">${esc(W('NoTask'))}</span>`);

    // ─── Cards: the last 24 hours, counted by the service at read time ───────
    const loadDashboard = async () => {
        const warehouse = byId('filterWarehouse')?.value || '';
        const cards = document.querySelectorAll('[data-se-kpi]');
        const range = byId('se-kpi-range');
        const blank = () => { cards.forEach((card) => { const v = card.querySelector('[data-se-value]'); if (v) v.textContent = '–'; }); if (range) range.textContent = ''; };
        if (!warehouse) { blank(); return; }
        const answer = await getJson(`${root}/dashboard?warehouseId=${encodeURIComponent(warehouse)}`);
        if (!answer.ok || !answer.json?.dashboard) { blank(); return; }
        const d = answer.json.dashboard;
        cards.forEach((card) => {
            const name = card.getAttribute('data-se-kpi');
            const value = card.querySelector('[data-se-value]');
            if (!value) return;
            if (name === 'scanCount') value.textContent = String(d.scanCount ?? 0);
            else if (name === 'topRejectReason') value.textContent = d.topRejectReason ? W(`Barcode.Reason.${d.topRejectReason}`) : W('Kpi.NoReject');
            else value.textContent = format(W('Kpi.PercentValue'), Number(d[name] ?? 0).toLocaleString(locale(), { minimumFractionDigits: 1, maximumFractionDigits: 1 }));
        });
        if (range) range.textContent = format(W('Kpi.Range'), when(d.from), when(d.to));
    };

    // ─── Filters ─────────────────────────────────────────────────────────────
    const filterFields = [
        { id: 'filterWarehouse', key: 'warehouseId', kind: 'text' },
        { id: 'filterFrom', key: 'from', kind: 'text' },
        { id: 'filterTo', key: 'to', kind: 'text' },
        { id: 'filterUser', key: 'userId', kind: 'text' },
        { id: 'filterDevice', key: 'deviceId', kind: 'text' },
        { id: 'filterOutcome', key: 'outcome', kind: 'multi' },
        { id: 'filterContext', key: 'contextKind', kind: 'multi' }
    ];

    const pickerNotice = (available) => {
        const notice = byId('se-picker-unavailable');
        if (!notice) return;
        notice.textContent = available === false ? W('PickerUnavailable') : '';
        notice.classList.toggle('d-none', available !== false);
    };

    const ajaxSelect = (el, url) => {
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
                url,
                dataType: 'json',
                delay: 250,
                data: (params) => ({ q: params.term || '' }),
                processResults: (data) => {
                    pickerNotice(data?.available);
                    return { results: (data?.items || []).map((item) => ({ id: item.value, text: item.text })) };
                }
            }
        });
    };

    /** "Depo zorunlu": when no warehouse is chosen yet and the company has warehouses, the first one is chosen so the monitor opens with data. */
    const preselectWarehouse = async () => {
        const el = byId('filterWarehouse');
        if (!el || el.value) return;
        const answer = await getJson(`${root}/warehouses`);
        const first = (answer.json?.items || [])[0];
        if (!answer.ok || !first || el.value) return;
        el.appendChild(new Option(first.text, first.value, true, true));
        if (window.jQuery) window.jQuery(el).trigger('change');
        byId('btnFilterApply')?.click();
    };

    const loadLookupOptions = async () => {
        ajaxSelect(byId('filterWarehouse'), `${root}/warehouses`);
        ajaxSelect(byId('filterUser'), `${root}/people`);
        ajaxSelect(byId('filterDevice'), `${root}/devices`);
    };

    const showListError = (text) => {
        const box = byId('se-list-error');
        if (!box) return;
        const target = box.querySelector('[data-se-error-text]');
        if (target) target.textContent = text || '';
        box.classList.toggle('d-none', !text);
    };

    const onListError = (xhr) => {
        let message = '';
        try { message = JSON.parse(xhr?.responseText || '{}')?.error?.message || ''; } catch (error) { message = ''; }
        showListError(message || W('Barcode.Error.ServiceUnavailable'));
    };

    const onListResponse = (json) => {
        showListError('');
        byId('se-warehouse-required')?.classList.toggle('d-none', json?.warehouseRequired !== true);
        loadDashboard();
    };

    // ─── QuickView ───────────────────────────────────────────────────────────
    const text = (id, value) => { const el = byId(id); if (el) el.textContent = value || '–'; };

    const attemptRows = (attempts) => ((attempts || []).length
        ? attempts.map((a) => `<div class="border rounded p-2">
                <div class="d-flex flex-wrap justify-content-between gap-2">
                    <span class="badge bg-label-${a.result === 'PinInvalid' ? 'warning' : 'danger'}"><i class="bx bx-lock-alt me-1" aria-hidden="true"></i>${esc(W(`Barcode.Attempt.${a.result}`))}</span>
                    <small class="text-muted">${esc(when(a.at))}</small>
                </div>
                <small class="d-block mt-1">${esc(format(W('AttemptBy'), a.attemptedByName, a.supervisorName))}</small>
                ${a.lockedUntil ? `<small class="d-block text-muted">${esc(format(W('AttemptLockedUntil'), when(a.lockedUntil)))}</small>` : ''}
            </div>`).join('')
        : `<span class="text-muted">${esc(W('NoAttempts'))}</span>`);

    const fill = (row) => {
        const p = row.parsed || {};
        const r = row.resolved || {};
        byId('offcanvasDetailsPreviewLabel').textContent = when(row.receivedAt) || '–';
        text('oc-subtitle', `${row.userName || ''} · ${row.deviceName || ''}`);
        byId('oc-outcome').innerHTML = outcomeBadge({ outcome: row.outcome });
        text('oc-reason', row.reasonCode ? W(`Barcode.Reason.${row.reasonCode}`) : '');
        text('oc-override', row.override ? `${format(W('Overridden'), row.override.supervisorName)} · ${when(row.override.approvedAt)}${row.override.note ? ` · ${row.override.note}` : ''}` : '');
        text('oc-manual', row.manual ? `${W(`Barcode.ManualReason.${row.manual.reasonCode}`)}${row.manual.note ? ` · ${row.manual.note}` : ''}` : '');
        text('oc-raw', row.rawValue);
        text('oc-gtin', p.gtin);
        text('oc-lot', p.lot || r.lotNumber);
        text('oc-expiry', p.expiry);
        text('oc-serial', p.serial);
        text('oc-sscc', p.sscc);
        text('oc-sku', [r.skuCode, r.skuName].filter(Boolean).join(' · '));
        text('oc-location', r.locationCode);
        text('oc-time', when(row.receivedAt));
        text('oc-user', row.userName);
        text('oc-device', [row.deviceName, row.deviceNumber].filter(Boolean).join(' · '));
        text('oc-warehouse', row.warehouseName);
        text('oc-context', contextText(row));
        byId('oc-task').innerHTML = taskLink(row);
        text('oc-source', row.source ? W(`Barcode.Source.${row.source}`) : '');
    };

    /** The row gives the panel its first paint; the detail read adds the override attempts (only getScanEvent carries them). */
    const populateDetailsOffcanvas = async (row) => {
        const error = byId('oc-error');
        if (error) { error.textContent = ''; error.classList.add('d-none'); }
        fill(row);
        byId('oc-attempts').innerHTML = `<span class="text-muted">${esc(W('Loading'))}</span>`;
        const answer = await getJson(`${root}/detail/${encodeURIComponent(row.scanId)}`);
        if (!answer.ok || !answer.json?.scan) {
            byId('oc-attempts').innerHTML = '';
            if (error) { error.textContent = failure(answer); error.classList.remove('d-none'); }
            return;
        }
        fill(answer.json.scan);
        byId('oc-attempts').innerHTML = attemptRows(answer.json.scan.overrideAttempts);
    };

    const renderAction = (full) => {
        const rowJson = JSON.stringify(full).replace(/'/g, '&#39;');
        return window.DitenDataTable.renderActions([
            { key: 'quickView', className: 'js-quick-view', icon: 'bx bx-show', attrs: { 'data-json': rowJson, title: L().QuickView, 'aria-label': L().QuickView } }
        ]);
    };

    // ─── The list ────────────────────────────────────────────────────────────
    const initDataTable = async () => {
        if (!tableEl) return;
        const visible = [1, 2, 3, 4, 5, 6, 7, 8];
        list = await window.DitenDataTable.createList({
            tableEl,
            dataMode: 'server',
            ajax: { url: endpoint, type: 'GET', error: onListError },
            onResponse: onListResponse,
            export: { mode: 'server', url: `${root}/export`, fileName: 'scan-events' },
            toolbar: { addNewText: '', colvisColumns: visible },
            filters: { hostId: 'inlineFilterHost', collapseId: 'inlineFilterCollapse', fields: filterFields, loadOptions: loadLookupOptions },
            savedView: { moduleKey: 'Warehouse', pageKey: 'ScanEvents', saveViewColumnIndexes: visible, defaultVisibleColumnIndexes: visible, baseOrder: [] },
            quickView: { offcanvasId: 'offcanvasDetailsPreview', populate: populateDetailsOffcanvas },
            config: {
                ordering: false,
                searching: false,
                columns: [
                    { data: 'scanId', name: 'control' },
                    { data: 'receivedAt', name: 'time' },
                    { data: 'userName', name: 'user' },
                    { data: 'deviceName', name: 'device' },
                    { data: 'warehouseName', name: 'warehouse' },
                    { data: 'context', name: 'context' },
                    { data: 'rawValue', name: 'value' },
                    { data: 'outcome', name: 'outcome' },
                    { data: 'taskUrl', name: 'task' },
                    { data: 'scanId', name: 'action' }
                ],
                columnDefs: [
                    { targets: 0, className: 'control', searchable: false, orderable: false, responsivePriority: 2, render: () => '' },
                    { targets: 1, responsivePriority: 1, render: (data) => `<span class="text-nowrap">${esc(when(data))}</span>` },
                    { targets: 2, defaultContent: '', render: (data) => esc(data) },
                    { targets: 3, defaultContent: '', render: (data, type, full) => `${esc(data)}<small class="text-muted d-block">${esc(full.deviceNumber)}</small>` },
                    { targets: 4, defaultContent: '', render: (data) => esc(data || W('UnknownWarehouse')) },
                    { targets: 5, defaultContent: '', render: (data, type, full) => esc(contextText(full)) },
                    { targets: 6, defaultContent: '', render: (data, type, full) => readValue(full) },
                    { targets: 7, responsivePriority: 1, render: (data, type, full) => outcomeBadge(full) },
                    { targets: 8, defaultContent: '', render: (data, type, full) => taskLink(full) },
                    { targets: -1, title: L().Actions, searchable: false, orderable: false, className: 'cell-fit all', render: (data, type, full) => renderAction(full) }
                ]
            }
        });
        preselectWarehouse();
    };

    const bindEvents = () => {
        byId('se-retry')?.addEventListener('click', () => { showListError(''); reload(); });
    };

    return {
        init: function () {
            initDataTable();
            bindEvents();
        }
    };
})();

document.addEventListener('DOMContentLoaded', () => ScanEventsList.init());
