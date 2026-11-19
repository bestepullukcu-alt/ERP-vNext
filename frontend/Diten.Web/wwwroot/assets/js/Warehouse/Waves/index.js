/**
 * MOD-0180 DL-4 — Dalga Panosu (WAVES) — DataTables index script.
 *
 * THE LIST IS A COMPONENT (BL-440): Save View, column state, filters and paging come from DitenDataTable.createList. This file writes only the
 * screen's own business: the KPI cards (the service counts them at read time for the chosen warehouse), columns and badges (status and risk are an
 * icon AND a word — never colour alone), the QuickView, the 8-field Draft form with "Siparişleri öner", and the confirmed actions "Serbest bırak",
 * "İptal" and "Kalan görevleri geri çek" (the last two with a reason).
 *
 * SERVER MODE, PROXY PROFILE (pack §11): '/Warehouse/Waves/api' translates the factory's wire for listWaves; the browser never calls the inventory
 * service (5067), /api/warehouse or the Gateway. A control whose key the reader lacks is absent; the service's [HasPermission] and state rules stay
 * the authority. The Draft row action is "İptal" (warehouse.waves.cancel) — there is no "Sil" (G-0180-01).
 */
'use strict';

const WavesList = (function () {
    let list = null;

    const tableEl = document.querySelector('.datatables-waves');
    const root = '/Warehouse/Waves';
    const endpoint = '/Warehouse/Waves/api';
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
    const modal = (id) => (byId(id) ? window.bootstrap?.Modal.getOrCreateInstance(byId(id)) : null);
    const format = (template, ...values) => values.reduce((text, value, i) => text.replace(`{${i}}`, value ?? ''), template || '');
    const locale = () => document.documentElement.lang || undefined;
    const dateText = (value) => (value ? new Date(value).toLocaleString(locale()) : '—');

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
    const reload = () => { list?.dt?.ajax?.reload(null, false); loadKpis(); };

    // ─── Badges: an icon AND a word (pack §8.11 — never colour alone) ────────
    const statusLook = {
        Draft: ['secondary', 'bx-pencil'], Releasing: ['info', 'bx-loader-alt'], Released: ['info', 'bx-play-circle'], Picking: ['primary', 'bx-package'],
        Completed: ['success', 'bx-check-circle'], PartiallyCompleted: ['warning', 'bx-adjust'], Cancelled: ['dark', 'bx-block']
    };
    const statusBadge = (status) => {
        const [tone, icon] = statusLook[status] || ['secondary', 'bx-question-mark'];
        return `<span class="badge bg-label-${tone}"><i class="bx ${icon} me-1" aria-hidden="true"></i>${esc(W(`Wave.Status.${status}`))}</span>`;
    };
    const riskBadge = (row) => (row.atRisk === true
        ? ` <span class="badge bg-label-danger"><i class="bx bx-error me-1" aria-hidden="true"></i>${esc(W('Wave.Risk.AtRisk'))}</span>` : '');
    const cutoffHtml = (row) => {
        const clocks = window.WaveCutoff.clocks(row, window.WaveCutoff.userZone(), locale());
        return `<span class="text-nowrap">${esc(clocks.warehouse)}</span> <small class="text-muted">${esc(clocks.zone)}</small>`
            + (clocks.user ? `<small class="text-muted d-block">${esc(format(W('Cutoff.YourTime'), clocks.user))}</small>` : '');
    };
    const pickTasksText = (row) => (row.progress
        ? format(W('PickTasksValue'), row.progress.pickTasksDone, row.progress.pickTasksTotal, row.progress.pickPercent) : '—');

    // ─── KPI cards (pack §8.15) ──────────────────────────────────────────────
    const loadKpis = async () => {
        const warehouse = byId('filterWarehouse')?.value || '';
        const cards = document.querySelectorAll('[data-wv-kpi]');
        if (!warehouse) { cards.forEach((card) => { const v = card.querySelector('[data-wv-value]'); if (v) v.textContent = '–'; }); return; }
        const answer = await getJson(`${root}/dashboard?warehouseId=${encodeURIComponent(warehouse)}`);
        cards.forEach((card) => {
            const name = card.getAttribute('data-wv-kpi');
            const value = card.querySelector('[data-wv-value]');
            if (!value) return;
            if (!answer.ok) { value.textContent = '–'; return; }
            const raw = answer.json?.[name];
            if (name === 'avgCompletionMinutes7d') value.textContent = raw === undefined || raw === null ? '—' : format(W('Kpi.MinutesValue'), raw);
            else value.textContent = String(raw ?? 0);
        });
    };

    // ─── Filters ─────────────────────────────────────────────────────────────
    const filterFields = [
        { id: 'filterWarehouse', key: 'warehouseId', kind: 'text' },
        { id: 'filterStatus', key: 'status', kind: 'multi' },
        { id: 'filterType', key: 'waveType', kind: 'text' },
        { id: 'filterCutoffFrom', key: 'cutoffFromDay', kind: 'text' },
        { id: 'filterCutoffTo', key: 'cutoffToDay', kind: 'text' },
        { id: 'filterRisk', key: 'atRisk', kind: 'text' }
    ];

    const ajaxSelect = (el, url, extra = {}) => {
        if (!el || !window.jQuery?.fn?.select2) return;
        const $el = window.jQuery(el);
        $el.select2(Object.assign({
            placeholder: $el.data('placeholder') || '',
            allowClear: true,
            width: '100%',
            language: { searching: () => L().Searching || '', noResults: () => L().NoResults || '' },
            ajax: {
                url,
                dataType: 'json',
                delay: 250,
                data: (params) => ({ q: params.term || '' }),
                processResults: (answer) => {
                    const notice = byId('wv-picker-unavailable');
                    if (notice) { notice.textContent = answer?.available === false ? W('Wave.Error.ServiceUnavailable') : ''; notice.classList.toggle('d-none', answer?.available !== false); }
                    return { results: (answer?.items || []).map((item) => ({ id: item.value, text: item.text })) };
                }
            }
        }, extra));
    };

    const loadLookupOptions = async () => {
        ajaxSelect(byId('filterWarehouse'), `${root}/warehouses`,
            { dropdownParent: window.jQuery?.(document.body), dropdownCssClass: 'dt-inline-filter-dropdown', selectionCssClass: 'form-select form-select-sm', width: 'element' });
        window.jQuery?.(byId('filterWarehouse'))?.on('change', loadKpis);
    };

    const onListError = (xhr) => {
        let message = '';
        try { message = JSON.parse(xhr?.responseText || '{}')?.error?.message || ''; } catch (error) { message = ''; }
        showAlert('wv-list-error', message || W('Wave.Error.ServiceUnavailable'));
    };

    const onListResponse = (json) => {
        byId('wv-list-error')?.classList.add('d-none');
        byId('wv-warehouse-required')?.classList.toggle('d-none', json?.warehouseRequired !== true);
    };

    // ─── QuickView ───────────────────────────────────────────────────────────
    let current = null; // { wave, etag }

    const bar = (label, percent, extra) => `<div><div class="d-flex justify-content-between small"><span>${esc(label)}</span>`
        + `<span class="fw-medium">${esc(format(W('PercentValue'), percent))}${extra ? ` · ${esc(extra)}` : ''}</span></div>`
        + `<div class="progress" role="progressbar" aria-label="${esc(label)}" aria-valuenow="${Number(percent) || 0}" aria-valuemin="0" aria-valuemax="100">`
        + `<div class="progress-bar" style="width:${Number(percent) || 0}%"></div></div></div>`;

    const populateDetailsOffcanvas = async (row) => {
        current = null;
        byId('offcanvasDetailsPreviewLabel').textContent = row.number || '-';
        byId('oc-subtitle').innerHTML = statusBadge(row.status) + riskBadge(row);
        showAlert('oc-error', '');
        ['oc-btn-edit', 'oc-btn-release', 'oc-btn-cancel', 'oc-btn-recall'].forEach((id) => byId(id)?.classList.add('d-none'));
        const answer = await getJson(`${root}/wave/${encodeURIComponent(row.waveId)}`);
        if (!answer.ok) { showAlert('oc-error', failure(answer)); return; }
        const w = answer.json.wave;
        current = { wave: w, etag: answer.json.etag };
        byId('oc-subtitle').innerHTML = statusBadge(w.status) + riskBadge(w);
        byId('oc-warehouse').textContent = w.warehouseCode || '—';
        byId('oc-type').textContent = W(`Wave.Type.${w.waveType}`);
        byId('oc-cutoff').innerHTML = cutoffHtml(w) + (w.cutoffAmbiguousResolved ? `<small class="text-muted d-block">${esc(W('Cutoff.AmbiguousResolved'))}</small>` : '');
        byId('oc-shipto').textContent = w.shipToFilter || '—';
        byId('oc-limits').textContent = (w.maxOrders || w.maxLines) ? format(W('LimitsValue'), w.maxOrders ?? '—', w.maxLines ?? '—') : '—';
        byId('oc-orders').textContent = format(W('OrdersLinesValue'), w.orderCount ?? 0, w.lineCount ?? 0, w.plannedTaskCount ?? 0);
        byId('oc-responsible').textContent = w.responsibleUserId ? (w.responsibleName || W('NameUnknown')) : '—';
        byId('oc-note').textContent = w.note || '—';
        byId('oc-cancel').textContent = w.cancelReason || '—';
        const warnings = (w.limitWarnings || []).map((x) => format(W(`Wave.LimitWarning.${x.kind}`), x.actual, x.limit)).join(' ');
        showAlert('oc-warnings', warnings);
        const readonly = w.status === 'Cancelled' ? W('ReadonlyCancelled') : ['Completed', 'PartiallyCompleted'].includes(w.status) ? W('ReadonlyCompleted')
            : w.status === 'Releasing' ? W('ReadonlyReleasing') : '';
        showAlert('oc-readonly', readonly);
        byId('oc-progress-block')?.classList.toggle('d-none', !w.progress);
        if (w.progress) {
            byId('oc-progress').innerHTML = bar(W('Progress.Pick'), w.progress.pickPercent, format(W('TasksDoneOfTotal'), w.progress.pickTasksDone, w.progress.pickTasksTotal))
                + bar(W('Progress.Pack'), w.progress.packPercent) + bar(W('Progress.Ship'), w.progress.shipPercent, format(W('ReadyToShipValue'), w.progress.readyToShipCount));
        }
        const open = byId('oc-btn-open');
        if (open) open.href = `${root}/Details/${encodeURIComponent(w.waveId)}`;
        byId('oc-btn-edit')?.classList.toggle('d-none', w.status !== 'Draft');
        byId('oc-btn-release')?.classList.toggle('d-none', w.status !== 'Draft');
        byId('oc-btn-cancel')?.classList.toggle('d-none', w.status !== 'Draft');
        byId('oc-btn-recall')?.classList.toggle('d-none', !['Released', 'Picking'].includes(w.status));
    };

    // ─── Release (confirmed; a limit warning needs a second, explicit yes — D-7) ──
    const sendRelease = async (target, confirmLimitOverride) => {
        const answer = await post(`${root}/release/${encodeURIComponent(target.id)}`, { idempotencyKey: target.key, ifMatch: target.etag, confirmLimitOverride });
        if (!answer.ok) {
            if (answer.json?.error?.code === 'WAVE_LIMIT_CONFIRMATION_REQUIRED' && !confirmLimitOverride) {
                window.showConfirm?.(W('ReleaseLimitConfirm'), () => sendRelease(Object.assign({}, target, { key: newKey() }), true),
                    { entityName: target.number, type: 'warning', confirmButtonText: W('Wave.Action.Release') });
                return;
            }
            window.showToast?.(failure(answer), 'error');
            return;
        }
        offcanvas('offcanvasDetailsPreview')?.hide();
        const excluded = (answer.json?.excludedOrders || []).length;
        window.showToast?.(excluded ? format(W('ReleaseResultExcluded'), answer.json.issuedOrderCount, answer.json.issuedTaskCount, excluded)
            : format(W('ReleaseResult'), answer.json.issuedOrderCount, answer.json.issuedTaskCount), excluded ? 'warning' : 'success');
        reload();
    };

    const release = (row) => {
        if (!row?.waveId || !can('warehouse.waves.release')) return;
        const target = { id: row.waveId, etag: row.etag, number: row.number, key: newKey() };
        window.showConfirm?.(W('ReleaseConfirm'), () => sendRelease(target, false),
            { entityName: row.number, type: 'warning', confirmButtonText: W('Wave.Action.Release') });
    };

    // ─── Cancel / recall — a reason of 10..500 (the service owns the rule) ───
    let reasonTarget = null; // { kind: 'cancel' | 'recall', id, etag, key }

    const askReason = (target, title, lead) => {
        reasonTarget = target;
        byId('wvReasonModalLabel').textContent = title;
        byId('wvReasonLead').textContent = lead;
        byId('wvReason').value = '';
        showAlert('wvReasonAlert', '');
        modal('wvReasonModal')?.show();
    };

    const confirmReason = async () => {
        if (!reasonTarget) return;
        const reason = byId('wvReason').value.trim();
        if (reason.length < 10) { showAlert('wvReasonAlert', W('Wave.Error.WAVE_REASON_REQUIRED')); return; }
        const answer = await post(`${root}/${reasonTarget.kind}/${encodeURIComponent(reasonTarget.id)}`, { idempotencyKey: reasonTarget.key, ifMatch: reasonTarget.etag, reason });
        if (!answer.ok) { showAlert('wvReasonAlert', failure(answer)); return; }
        if (reasonTarget.kind === 'recall') {
            const j = answer.json || {};
            window.showToast?.(format(W('RecallResult'), j.withdrawn, j.started, j.failed), j.failed ? 'warning' : 'success');
        } else {
            window.showToast?.(answer.json?.message || '', 'success');
        }
        modal('wvReasonModal')?.hide();
        offcanvas('offcanvasDetailsPreview')?.hide();
        reasonTarget = null;
        reload();
    };

    const cancelRow = (row) => {
        if (!row?.waveId || !can('warehouse.waves.cancel')) return;
        askReason({ kind: 'cancel', id: row.waveId, etag: row.etag, key: newKey() }, format(W('CancelTitle'), row.number), W('CancelLead'));
    };

    const recallRow = (row) => {
        if (!row?.waveId || !can('warehouse.waves.recall')) return;
        askReason({ kind: 'recall', id: row.waveId, etag: row.etag, key: newKey() }, format(W('RecallTitle'), row.number), W('RecallLead'));
    };

    // ─── Form (8 fields, pack §4.1) ──────────────────────────────────────────
    let formState = null; // { mode, wave, etag, key }

    const initFormPickers = () => {
        const $ = window.jQuery;
        if (!$) return;
        const parent = $('#offcanvasCreateEdit');
        if (!$('#wvWarehouse').hasClass('select2-hidden-accessible')) ajaxSelect(byId('wvWarehouse'), `${root}/warehouses`, { dropdownParent: parent });
        if (!$('#wvResponsible').hasClass('select2-hidden-accessible')) ajaxSelect(byId('wvResponsible'), `${root}/people`, { dropdownParent: parent });
    };

    const setSelect = (id, options) => {
        const $el = window.jQuery?.(byId(id));
        if (!$el) return;
        $el.empty();
        (options || []).forEach((o) => $el.append(new Option(o.text, o.value, true, true)));
        $el.trigger('change');
    };

    // ─── The warehouse's wave setting (settings.js; the button and the panel exist only with warehouse.waves.settings.configure) ───
    const chosenWarehouse = (selectId) => {
        const chosen = window.jQuery?.(byId(selectId))?.select2?.('data')?.[0];
        return chosen?.id ? { id: chosen.id, text: chosen.text } : null;
    };
    const openSettings = (warehouse) => {
        if (!warehouse) { window.showToast?.(W('Settings.SelectWarehouse'), 'warning'); return; }
        window.WaveSettings?.open(warehouse, { onSaved: reload });
    };

    const clearFormErrors = () => {
        showAlert('formWaveAlert', '');
        byId('btnOpenWaveSettings')?.classList.add('d-none');
        ['wvWarehouseError', 'wvCutoffError'].forEach((id) => { const el = byId(id); if (el) el.textContent = ''; });
    };

    const openCreate = () => {
        if (!can('warehouse.waves.create')) return;
        formState = { mode: 'create', wave: null, etag: null, key: newKey() };
        clearFormErrors();
        byId('offcanvasCreateEditLabel').textContent = W('FormTitleCreate');
        byId('wvSuggestBlock')?.classList.add('d-none');
        offcanvas('offcanvasCreateEdit')?.show();
        window.setTimeout(() => {
            initFormPickers();
            const chosen = window.jQuery?.(byId('filterWarehouse'))?.select2?.('data')?.[0];
            setSelect('wvWarehouse', chosen?.id ? [{ value: chosen.id, text: chosen.text }] : []);
            window.jQuery?.(byId('wvWarehouse'))?.prop('disabled', false);
            byId('wvWarehouseHint')?.classList.add('d-none');
            setSelect('wvResponsible', []);
            byId('wvType').value = 'Cargo';
            byId('wvCutoff').value = '';
            ['wvShipTo', 'wvMaxOrders', 'wvMaxLines', 'wvNote'].forEach((id) => { byId(id).value = ''; });
        }, 50);
    };

    const openEdit = async (id) => {
        if (!can('warehouse.waves.update')) return;
        const answer = await getJson(`${root}/wave/${encodeURIComponent(id)}`);
        if (!answer.ok) { window.showToast?.(failure(answer), 'error'); return; }
        const w = answer.json.wave;
        formState = { mode: 'edit', wave: w, etag: answer.json.etag, key: newKey() };
        clearFormErrors();
        byId('offcanvasCreateEditLabel').textContent = format(W('FormTitleEdit'), w.number);
        byId('wvSuggestBlock')?.classList.remove('d-none');
        const result = byId('wvSuggestResult');
        if (result) result.textContent = '';
        offcanvas('offcanvasCreateEdit')?.show();
        window.setTimeout(() => {
            initFormPickers();
            // the wave's warehouse never changes after it is created (WAVE_WAREHOUSE_IMMUTABLE): shown, not editable
            setSelect('wvWarehouse', [{ value: w.warehouseId, text: w.warehouseCode || W('NameUnknown') }]);
            window.jQuery?.(byId('wvWarehouse'))?.prop('disabled', true);
            byId('wvWarehouseHint')?.classList.remove('d-none');
            setSelect('wvResponsible', w.responsibleUserId ? [{ value: w.responsibleUserId, text: w.responsibleName || W('NameUnknown') }] : []);
            byId('wvType').value = w.waveType;
            byId('wvCutoff').value = (w.cutoffLocal || '').slice(0, 16);
            byId('wvShipTo').value = w.shipToFilter || '';
            byId('wvMaxOrders').value = w.maxOrders ?? '';
            byId('wvMaxLines').value = w.maxLines ?? '';
            byId('wvNote').value = w.note || '';
        }, 50);
    };

    const wholeNumber = (id) => { const raw = byId(id).value.trim(); return raw === '' ? null : Number(raw); };

    const submitForm = async () => {
        if (!formState) return;
        clearFormErrors();
        const body = {
            idempotencyKey: formState.key,
            warehouseId: byId('wvWarehouse').value,
            waveType: byId('wvType').value,
            cutoffLocal: byId('wvCutoff').value.slice(0, 16),
            shipToFilter: byId('wvShipTo').value.trim() || null,
            maxOrders: wholeNumber('wvMaxOrders'),
            maxLines: wholeNumber('wvMaxLines'),
            responsibleUserId: byId('wvResponsible').value || null,
            note: byId('wvNote').value.trim() || null
        };
        if (!body.warehouseId) { byId('wvWarehouseError').textContent = W('ValidationWarehouse'); return; }
        if (!body.cutoffLocal) { byId('wvCutoffError').textContent = W('ValidationCutoff'); return; }
        if ([body.maxOrders, body.maxLines].some((n) => n !== null && (!Number.isInteger(n) || n < 1))) { showAlert('formWaveAlert', W('ValidationLimits')); return; }
        const answer = formState.mode === 'create'
            ? await post(`${root}/create`, body)
            : await post(`${root}/edit/${encodeURIComponent(formState.wave.waveId)}`, Object.assign(body, { ifMatch: formState.etag }));
        if (!answer.ok) {
            showAlert('formWaveAlert', failure(answer));
            // the warehouse takes no waves yet: the reader who may configure it gets the way to its setting
            byId('btnOpenWaveSettings')?.classList.toggle('d-none', answer.json?.error?.code !== 'WAVE_SETTINGS_REQUIRED');
            return;
        }
        offcanvas('offcanvasCreateEdit')?.hide();
        window.showToast?.(answer.json?.message || '', 'success');
        reload();
    };

    // "Siparişleri öner": read what the service proposes, ask, add (via = Suggestion) — the wave's ETag moves with every write.
    const suggestOrders = async () => {
        if (!formState || formState.mode !== 'edit' || !can('warehouse.waves.update')) return;
        const result = byId('wvSuggestResult');
        const id = formState.wave.waveId;
        const answer = await getJson(`${root}/suggestions/${encodeURIComponent(id)}`);
        if (!answer.ok) { result.textContent = failure(answer); return; }
        const items = answer.json?.items || [];
        if (!items.length) { result.textContent = W('SuggestNone'); return; }
        window.showConfirm?.(format(W('SuggestConfirm'), items.length), async () => {
            const added = await post(`${root}/add-orders/${encodeURIComponent(id)}`,
                { idempotencyKey: newKey(), ifMatch: formState.etag, outboundIds: items.map((o) => o.outboundId), via: 'Suggestion' });
            if (!added.ok) { result.textContent = failure(added); return; }
            formState.etag = added.json.etag;
            formState.key = newKey();
            result.textContent = format(W('SuggestAdded'), items.length);
            reload();
        }, { entityName: formState.wave.number, type: 'info', confirmButtonText: W('Wave.Action.Suggest') });
    };

    const renderAction = (full) => {
        const rowJson = JSON.stringify(full).replace(/'/g, '&#39;');
        return window.DitenDataTable.renderActions([
            { key: 'quickView', className: 'js-quick-view', icon: 'bx bx-show', attrs: { 'data-json': rowJson, title: L().QuickView, 'aria-label': L().QuickView } },
            { key: 'open', icon: 'bx bx-link-external', text: W('Wave.Action.Open'), attrs: { 'data-json': rowJson } },
            { key: 'edit', visible: can('warehouse.waves.update') && full.status === 'Draft', icon: 'bx bx-edit', text: W('Wave.Action.Edit'), attrs: { 'data-json': rowJson } },
            { key: 'release', visible: can('warehouse.waves.release') && full.status === 'Draft', icon: 'bx bx-play-circle', text: W('Wave.Action.Release'), attrs: { 'data-json': rowJson } },
            { key: 'recall', visible: can('warehouse.waves.recall') && ['Released', 'Picking'].includes(full.status), className: 'text-warning', icon: 'bx bx-undo',
              text: W('Wave.Action.Recall'), attrs: { 'data-json': rowJson } },
            { key: 'cancel', visible: can('warehouse.waves.cancel') && full.status === 'Draft', className: 'text-danger', icon: 'bx bx-block',
              text: W('Wave.Action.Cancel'), attrs: { 'data-json': rowJson } }
        ]);
    };

    // ─── The list ────────────────────────────────────────────────────────────
    const initDataTable = async () => {
        if (!tableEl) return;
        list = await window.DitenDataTable.createList({
            tableEl,
            dataMode: 'server',
            export: { mode: 'server', url: '/Warehouse/Waves/export', fileName: 'waves' },
            ajax: { url: endpoint, type: 'GET', error: onListError },
            onResponse: onListResponse,
            actions: {
                onRowAction: {
                    open: ({ row }) => { if (row?.waveId) window.location.href = `${root}/Details/${encodeURIComponent(row.waveId)}`; },
                    edit: ({ row }) => row?.waveId && openEdit(row.waveId),
                    release: ({ row }) => release(row),
                    recall: ({ row }) => recallRow(row),
                    cancel: ({ row }) => cancelRow(row)
                }
            },
            toolbar: { addNewText: can('warehouse.waves.create') ? (L().AddNew || '') : '', onAddNew: openCreate, colvisColumns: [2, 3, 4, 5, 6, 7, 8] },
            filters: { hostId: 'inlineFilterHost', collapseId: 'inlineFilterCollapse', fields: filterFields, loadOptions: loadLookupOptions },
            savedView: { moduleKey: 'Warehouse', pageKey: 'Waves', saveViewColumnIndexes: [2, 3, 4, 5, 6, 7, 8], defaultVisibleColumnIndexes: [2, 3, 4, 5, 6, 7, 8], baseOrder: [] },
            quickView: { offcanvasId: 'offcanvasDetailsPreview', populate: populateDetailsOffcanvas },
            config: {
                ordering: false,
                searching: true,
                language: { emptyTable: W('EmptyList'), zeroRecords: W('EmptyList') },
                columns: [
                    { data: 'waveId', name: 'control' },
                    { data: 'number', name: 'number' },
                    { data: 'status', name: 'status' },
                    { data: 'waveType', name: 'type' },
                    { data: 'cutoffAtUtc', name: 'cutoff' },
                    { data: 'orderCount', name: 'orders' },
                    { data: 'plannedTaskCount', name: 'pickTasks' },
                    { data: 'responsibleName', name: 'responsible', defaultContent: '' },
                    { data: 'createdAt', name: 'created' },
                    { data: 'waveId', name: 'action' }
                ],
                columnDefs: [
                    { targets: 0, className: 'control', searchable: false, orderable: false, responsivePriority: 2, render: () => '' },
                    { targets: 1, render: (data, type, full) => `<a class="fw-medium text-heading font-monospace" href="${root}/Details/${encodeURIComponent(full.waveId)}">${esc(data)}</a>` },
                    { targets: 2, render: (data, type, full) => statusBadge(data) + riskBadge(full) },
                    { targets: 3, render: (data) => esc(W(`Wave.Type.${data}`)) },
                    { targets: 4, render: (data, type, full) => cutoffHtml(full) },
                    { targets: 5, render: (data, type, full) => esc(format(W('OrdersLinesShort'), full.orderCount ?? 0, full.lineCount ?? 0)) },
                    { targets: 6, render: (data, type, full) => esc(pickTasksText(full)) },
                    { targets: 7, render: (data, type, full) => esc(full.responsibleUserId ? (data || W('NameUnknown')) : '—') },
                    { targets: 8, render: (data, type, full) => `<small class="text-muted">${esc(dateText(data))}${full.createdBy ? ` · ${esc(full.createdByName || W('NameUnknown'))}` : ''}</small>` },
                    { targets: -1, title: L().Actions, searchable: false, orderable: false, className: 'cell-fit all', render: (data, type, full) => renderAction(full) }
                ]
            }
        });
    };

    const bindEvents = () => {
        byId('btnSaveWave')?.addEventListener('click', submitForm);
        byId('btnSuggestOrders')?.addEventListener('click', suggestOrders);
        byId('btnWaveSettings')?.addEventListener('click', () => openSettings(chosenWarehouse('filterWarehouse')));
        byId('btnOpenWaveSettings')?.addEventListener('click', () => {
            const warehouse = chosenWarehouse('wvWarehouse');
            offcanvas('offcanvasCreateEdit')?.hide();
            openSettings(warehouse);
        });
        byId('oc-btn-edit')?.addEventListener('click', () => current && openEdit(current.wave.waveId));
        byId('oc-btn-release')?.addEventListener('click', () => current && release({ waveId: current.wave.waveId, etag: current.etag, number: current.wave.number }));
        byId('oc-btn-cancel')?.addEventListener('click', () => current && cancelRow({ waveId: current.wave.waveId, etag: current.etag, number: current.wave.number }));
        byId('oc-btn-recall')?.addEventListener('click', () => current && recallRow({ waveId: current.wave.waveId, etag: current.etag, number: current.wave.number }));
        byId('wvReasonConfirm')?.addEventListener('click', confirmReason);
    };

    return {
        init: function () {
            initDataTable();
            bindEvents();
            loadKpis();
        }
    };
})();

document.addEventListener('DOMContentLoaded', () => WavesList.init());
