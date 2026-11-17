/**
 * MOD-0182 DL-2 — Okutma Cihazları (SCANDEVICES, Device Health) — DataTables index script.
 *
 * THE LIST IS A COMPONENT (BL-440): Save View, column state, filters, paging and export come from DitenDataTable.createList. This file
 * writes only the screen's own business: the columns, the status + health badges (icon + text), the side panel, the register / edit form,
 * approve / block / re-activate, and the one-time pairing code.
 *
 * SERVER MODE, PROXY PROFILE (pack §11): '/Warehouse/ScanDevices/api' translates the factory's wire for listScanDevices; the browser never
 * calls the inventory service (5067), /api/warehouse or the Gateway. Each write is drawn only for its own warehouse.barcode.devices.* key
 * (absent otherwise); the service's [HasPermission] stays the authority. NO delete (G-0182-01): a device is blocked with a reason.
 *
 * THE DEVICE KEY IS NEVER HERE (AC-36): the proxy always registers with keyDelivery = Pairing; the answer carries a pairing code + QR that is
 * shown once in the open panel and wiped when the panel closes.
 */
'use strict';

const ScanDevicesList = (function () {
    let list = null;

    const tableEl = document.querySelector('.datatables-scandevices');
    const endpoint = '/Warehouse/ScanDevices/api';
    const root = '/Warehouse/ScanDevices';
    const L = () => window.L10n || {};
    const W = (key) => (L().Words || {})[key] || '';
    const byId = (id) => document.getElementById(id);
    const esc = (value) => String(value ?? '').replace(/[&<>"']/g, (c) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));
    const can = (key) => window.Permissions?.has?.(key) === true;
    const canCreate = () => can('warehouse.barcode.devices.create') && !!byId('formScanDevice');
    const canUpdate = () => can('warehouse.barcode.devices.update') && !!byId('formScanDevice');
    const canActivate = () => can('warehouse.barcode.devices.activate') && !!byId('formDeviceReason');
    const canDeactivate = () => can('warehouse.barcode.devices.deactivate') && !!byId('formDeviceReason');
    const getAuthHeaders = (includeJson = false) => window.DitenDataTable?.getAuthHeaders?.(includeJson) || {};
    const newKey = () => (window.crypto?.randomUUID ? window.crypto.randomUUID() : 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, (c) => {
        const r = Math.random() * 16 | 0;
        return (c === 'x' ? r : (r & 0x3 | 0x8)).toString(16);
    }));
    const token = () => document.querySelector('input[name="__RequestVerificationToken"]')?.value || '';
    const offcanvas = (id) => (byId(id) ? window.bootstrap?.Offcanvas.getOrCreateInstance(byId(id)) : null);
    const format = (template, ...values) => values.reduce((text, value, i) => text.replace(`{${i}}`, value ?? ''), template || '');
    const locale = () => document.documentElement.lang || undefined;
    const when = (iso) => {
        if (!iso) return '';
        const date = new Date(iso);
        return Number.isNaN(date.getTime()) ? '' : date.toLocaleString(locale(), { dateStyle: 'short', timeStyle: 'short' });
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

    const post = async (url, body) => {
        try {
            const headers = Object.assign({}, getAuthHeaders(true), { RequestVerificationToken: token() });
            const res = await fetch(url, { method: 'POST', credentials: 'same-origin', cache: 'no-store', headers, body: JSON.stringify(body) });
            let json = null;
            try { json = await res.json(); } catch (error) { json = null; }
            return { ok: res.ok, status: res.status, json };
        } catch (error) {
            return { ok: false, status: 0, json: null };
        }
    };

    const failure = (answer) => answer?.json?.error?.message || W('Barcode.Error.ServiceUnavailable');
    const showAlert = (id, text) => { const box = byId(id); if (box) { box.textContent = text || ''; box.classList.toggle('d-none', !text); } };
    const reload = () => list?.dt?.ajax?.reload(null, false);

    // ─── Badges (icon + text — never colour alone; AC-36) ────────────────────
    const statusBadge = (row) => {
        const look = { Pending: ['bg-label-warning', 'bx-time-five'], Active: ['bg-label-success', 'bx-check-circle'], Blocked: ['bg-label-danger', 'bx-block'] }[row.status]
            || ['bg-label-secondary', 'bx-help-circle'];
        return `<span class="badge ${look[0]}"><i class="bx ${look[1]} me-1" aria-hidden="true"></i>${esc(W(`Barcode.DeviceStatus.${row.status}`))}</span>`;
    };

    const healthBadges = (row) => {
        const h = row.health || {};
        const badges = [];
        if (h.silent) badges.push(['bg-label-warning', 'bx-volume-mute', 'silent']);
        if (h.lowBattery) badges.push(['bg-label-warning', 'bx-battery', 'lowBattery']);
        if (h.pinLock) badges.push(['bg-label-danger', 'bx-lock-alt', 'pinLock']);
        return badges.map(([cls, icon, key]) => `<span class="badge ${cls}" data-health="${key}"><i class="bx ${icon} me-1" aria-hidden="true"></i>${esc(W(`Barcode.Health.${key}`))}</span>`).join(' ');
    };

    const pairingState = (row) => {
        if (row.keySet) return '';
        if (row.pairingExpiresAt && new Date(row.pairingExpiresAt).getTime() > Date.now()) return format(W('Pairing.Waiting'), when(row.pairingExpiresAt));
        return row.status === 'Blocked' ? '' : W('Pairing.Expired');
    };

    // ─── Filters ─────────────────────────────────────────────────────────────
    const filterFields = [
        { id: 'filterStatus', key: 'status', kind: 'multi' },
        { id: 'filterType', key: 'deviceType', kind: 'multi' },
        { id: 'filterWarehouse', key: 'warehouseId', kind: 'text' },
        { id: 'filterSearch', key: 'q', kind: 'text' }
    ];

    const pickerNotice = (available) => {
        const notice = byId('sd-picker-unavailable');
        if (!notice) return;
        notice.textContent = available === false ? W('PickerUnavailable') : '';
        notice.classList.toggle('d-none', available !== false);
    };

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
                processResults: (data) => {
                    pickerNotice(data?.available);
                    return { results: (data?.items || []).map((item) => ({ id: item.value, text: item.text })) };
                }
            }
        }, extra));
    };

    const loadLookupOptions = async () => {
        ajaxSelect(byId('filterWarehouse'), `${root}/warehouses`,
            { dropdownParent: window.jQuery?.(document.body), dropdownCssClass: 'dt-inline-filter-dropdown', selectionCssClass: 'form-select form-select-sm', width: 'element' });
    };

    const showListError = (text) => {
        const box = byId('sd-list-error');
        if (!box) return;
        const target = box.querySelector('[data-sd-error-text]');
        if (target) target.textContent = text || '';
        box.classList.toggle('d-none', !text);
    };

    const onListError = (xhr) => {
        let message = '';
        try { message = JSON.parse(xhr?.responseText || '{}')?.error?.message || ''; } catch (error) { message = ''; }
        showListError(message || W('Barcode.Error.ServiceUnavailable'));
    };

    // ─── The one-time pairing code ───────────────────────────────────────────
    let pairingTimer = null;

    const clearPairing = (panel) => {
        if (pairingTimer) { window.clearInterval(pairingTimer); pairingTimer = null; }
        const block = panel?.querySelector('[data-pairing]');
        if (!block) return;
        block.classList.add('d-none');
        const code = block.querySelector('[data-pairing-code]');
        if (code) code.value = '';
        const qr = block.querySelector('[data-pairing-qr]');
        if (qr) qr.removeAttribute('src');
        const left = block.querySelector('[data-pairing-left]');
        if (left) left.textContent = '';
    };

    /** Shows the code in the open panel — once. The form and its primary button step aside; only "close" remains. */
    const showPairing = (panelId, formId, primaryId, answer) => {
        const panel = byId(panelId);
        const block = panel?.querySelector('[data-pairing]');
        if (!block || !answer?.pairing) return false;
        byId(formId)?.classList.add('d-none');
        byId(primaryId)?.classList.add('d-none');
        block.querySelector('[data-pairing-saved]').textContent = answer.message || '';
        block.querySelector('[data-pairing-code]').value = answer.pairing.code || '';
        block.querySelector('[data-pairing-qr]').setAttribute('src', `data:image/png;base64,${answer.pairing.qrPng || ''}`);
        const left = block.querySelector('[data-pairing-left]');
        const expires = new Date(answer.pairing.expiresAt).getTime();
        const tick = () => {
            const seconds = Math.max(0, Math.round((expires - Date.now()) / 1000));
            if (seconds <= 0) {
                left.textContent = W('Pairing.ExpiredNow');
                block.querySelector('[data-pairing-code]').value = '';
                block.querySelector('[data-pairing-qr]').removeAttribute('src');
                if (pairingTimer) { window.clearInterval(pairingTimer); pairingTimer = null; }
                return;
            }
            left.textContent = format(W('Pairing.Left'), String(Math.floor(seconds / 60)), String(seconds % 60).padStart(2, '0'));
        };
        if (pairingTimer) window.clearInterval(pairingTimer);
        tick();
        pairingTimer = window.setInterval(tick, 1000);
        block.classList.remove('d-none');
        return true;
    };

    const copyCode = async (button) => {
        const code = button.closest('[data-pairing]')?.querySelector('[data-pairing-code]')?.value || '';
        if (!code) return;
        try { await window.navigator.clipboard.writeText(code); window.showToast?.(W('Pairing.Copied'), 'success'); } catch (error) { window.showToast?.(W('Pairing.CopyFailed'), 'warning'); }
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
            </div>`).join('')
        : `<span class="text-muted">${esc(W('NoAttempts'))}</span>`);

    const actionButtons = (row) => {
        const buttons = [];
        if (canUpdate()) buttons.push(`<button type="button" class="btn btn-outline-primary" data-device-action="edit" data-bs-dismiss="offcanvas">${esc(W('Barcode.Action.Edit'))}</button>`);
        if (canActivate() && row.status === 'Pending') buttons.push(`<button type="button" class="btn btn-primary" data-device-action="approve" data-bs-dismiss="offcanvas">${esc(W('Barcode.Action.Approve'))}</button>`);
        if (canActivate() && row.status === 'Blocked') buttons.push(`<button type="button" class="btn btn-primary" data-device-action="reactivate" data-bs-dismiss="offcanvas">${esc(W('Barcode.Action.Reactivate'))}</button>`);
        if (canDeactivate() && row.status === 'Active') buttons.push(`<button type="button" class="btn btn-label-danger" data-device-action="block" data-bs-dismiss="offcanvas">${esc(W('Barcode.Action.Block'))}</button>`);
        return buttons.join('');
    };

    let previewRow = null;

    const fill = (row) => {
        previewRow = row;
        byId('offcanvasDetailsPreviewLabel').textContent = row.name || '–';
        text('oc-subtitle', row.number);
        byId('oc-status').innerHTML = statusBadge(row);
        byId('oc-health').innerHTML = healthBadges(row) || `<span class="text-muted">${esc(W('HealthOk'))}</span>`;
        text('oc-pairing-state', pairingState(row));
        byId('oc-pairing-state')?.classList.toggle('d-none', !pairingState(row));
        text('oc-type', W(`Barcode.DeviceType.${row.deviceType}`));
        text('oc-platform', W(`Barcode.Platform.${row.platform}`));
        text('oc-warehouse', row.warehouseCode || W('AnyWarehouse'));
        text('oc-installation', row.installationId);
        text('oc-lastseen', when(row.lastSeenAt) || W('NeverSeen'));
        text('oc-lastuser', row.lastUserName);
        text('oc-version', row.appVersion);
        text('oc-battery', row.batteryPercent === undefined || row.batteryPercent === null ? '' : format(W('BatteryValue'), String(row.batteryPercent)));
        text('oc-created', [row.createdByName, when(row.createdAt)].filter(Boolean).join(' · '));
        text('oc-note', row.note);
        byId('oc-block-section')?.classList.toggle('d-none', !row.blockedAt);
        text('oc-blockedat', when(row.blockedAt));
        text('oc-blockedreason', row.blockedReason);
        byId('oc-actions').innerHTML = actionButtons(row);
    };

    /** The row gives the panel its first paint; the detail read adds the last override attempts (only getScanDevice carries them). */
    const populateDetailsOffcanvas = async (row) => {
        showAlert('oc-error', '');
        fill(row);
        byId('oc-attempts').innerHTML = `<span class="text-muted">${esc(W('Loading'))}</span>`;
        const answer = await getJson(`${root}/device/${encodeURIComponent(row.deviceId)}`);
        if (!answer.ok || !answer.json?.device) {
            byId('oc-attempts').innerHTML = '';
            showAlert('oc-error', failure(answer));
            return;
        }
        fill(answer.json.device);
        byId('oc-attempts').innerHTML = attemptRows(answer.json.device.overrideAttempts);
    };

    // ─── Register / edit form ────────────────────────────────────────────────
    let formState = null; // { mode, row, key }

    const toggleFormMode = (edit) => {
        document.querySelectorAll('#formScanDevice [data-create-only]').forEach((el) => el.classList.toggle('d-none', edit));
        document.querySelectorAll('#formScanDevice [data-edit-only]').forEach((el) => el.classList.toggle('d-none', !edit));
    };

    const resetFormPanel = () => {
        clearPairing(byId('offcanvasCreateEdit'));
        byId('formScanDevice')?.classList.remove('d-none');
        byId('btnSaveScanDevice')?.classList.remove('d-none');
        showAlert('formScanDeviceAlert', '');
        ['deviceNameError', 'deviceInstallationError'].forEach((id) => { const el = byId(id); if (el) el.textContent = ''; });
    };

    const initWarehousePicker = () => {
        const el = byId('deviceWarehouse');
        if (el && window.jQuery && !window.jQuery(el).hasClass('select2-hidden-accessible')) ajaxSelect(el, `${root}/warehouses`, { dropdownParent: window.jQuery('#offcanvasCreateEdit') });
    };

    const setWarehouse = (id, label) => {
        const el = byId('deviceWarehouse');
        if (!el) return;
        el.innerHTML = '<option value=""></option>';
        if (id) el.appendChild(new Option(label || '', id, true, true));
        if (window.jQuery) window.jQuery(el).trigger('change');
    };

    const openCreate = () => {
        if (!canCreate()) return;
        formState = { mode: 'create', row: null, key: newKey() };
        resetFormPanel();
        toggleFormMode(false);
        byId('offcanvasCreateEditLabel').textContent = W('FormTitleCreate');
        byId('deviceName').value = '';
        byId('deviceInstallation').value = '';
        byId('deviceNote').value = '';
        setWarehouse(null);
        offcanvas('offcanvasCreateEdit')?.show();
    };

    const openEdit = async (id) => {
        if (!canUpdate()) return;
        const answer = await getJson(`${root}/device/${encodeURIComponent(id)}`);
        if (!answer.ok || !answer.json?.device) { window.showToast?.(failure(answer), 'error'); return; }
        const row = answer.json.device;
        formState = { mode: 'edit', row, key: newKey() };
        resetFormPanel();
        toggleFormMode(true);
        byId('offcanvasCreateEditLabel').textContent = W('FormTitleEdit');
        byId('deviceName').value = row.name || '';
        byId('deviceNote').value = row.note || '';
        byId('deviceTypeText').textContent = W(`Barcode.DeviceType.${row.deviceType}`);
        byId('devicePlatformText').textContent = W(`Barcode.Platform.${row.platform}`);
        byId('deviceInstallationText').textContent = row.installationId || '';
        setWarehouse(row.warehouseId, row.warehouseCode);
        offcanvas('offcanvasCreateEdit')?.show();
    };

    const submitForm = async () => {
        if (!formState) return;
        showAlert('formScanDeviceAlert', '');
        const name = byId('deviceName').value.trim();
        byId('deviceNameError').textContent = name.length >= 2 ? '' : W('ValidationName');
        if (name.length < 2) return;
        const body = { idempotencyKey: formState.key, name, warehouseId: byId('deviceWarehouse')?.value || null, note: byId('deviceNote').value.trim() || null };
        let answer;
        if (formState.mode === 'create') {
            const installation = byId('deviceInstallation').value.trim();
            const valid = /^[A-Za-z0-9._:-]{8,100}$/.test(installation);
            byId('deviceInstallationError').textContent = valid ? '' : W('ValidationInstallation');
            if (!valid) return;
            answer = await post(`${root}/create`, Object.assign(body, { deviceType: byId('deviceType').value, platform: byId('devicePlatform').value, installationId: installation }));
        } else {
            answer = await post(`${root}/edit/${encodeURIComponent(formState.row.deviceId)}`, Object.assign(body, { ifMatch: formState.row.etag }));
        }
        if (!answer.ok) { showAlert('formScanDeviceAlert', failure(answer)); return; }
        reload();
        // a registration answers with the one-time pairing code: it is shown in THIS panel, once
        if (showPairing('offcanvasCreateEdit', 'formScanDevice', 'btnSaveScanDevice', answer.json)) return;
        offcanvas('offcanvasCreateEdit')?.hide();
        window.showToast?.(answer.json?.pairingNotice || answer.json?.message || '', answer.json?.pairingNotice ? 'warning' : 'success');
    };

    // ─── Approve / block / re-activate ───────────────────────────────────────
    let reasonState = null; // { action, row, key }

    const approve = (row) => {
        if (!canActivate() || !row?.deviceId) return;
        window.showConfirm?.(format(W('ApproveConfirm'), row.name), async () => {
            const answer = await post(`${root}/activate/${encodeURIComponent(row.deviceId)}`, { idempotencyKey: newKey(), ifMatch: row.etag });
            if (!answer.ok) { window.showToast?.(failure(answer), 'error'); return; }
            window.showToast?.(answer.json?.message || '', 'success');
            reload();
        }, { entityName: row.name, confirmButtonText: W('Barcode.Action.Approve') });
    };

    const openReason = (action, row) => {
        if (!row?.deviceId || (action === 'block' ? !canDeactivate() : !canActivate())) return;
        reasonState = { action, row, key: newKey() };
        clearPairing(byId('offcanvasDeviceReason'));
        byId('formDeviceReason')?.classList.remove('d-none');
        byId('btnConfirmDeviceReason')?.classList.remove('d-none');
        showAlert('formDeviceReasonAlert', '');
        byId('deviceReason').value = '';
        byId('deviceReasonError').textContent = '';
        byId('offcanvasDeviceReasonLabel').textContent = format(W(action === 'block' ? 'BlockTitle' : 'ReactivateTitle'), row.name);
        byId('deviceReasonIntro').textContent = W(action === 'block' ? 'BlockIntro' : 'ReactivateIntro');
        const confirm = byId('btnConfirmDeviceReason');
        confirm.textContent = W(action === 'block' ? 'Barcode.Action.Block' : 'Barcode.Action.Reactivate');
        confirm.className = action === 'block' ? 'btn btn-danger' : 'btn btn-primary';
        offcanvas('offcanvasDeviceReason')?.show();
    };

    const submitReason = async () => {
        if (!reasonState) return;
        showAlert('formDeviceReasonAlert', '');
        const reason = byId('deviceReason').value.trim();
        const valid = reason.length >= 10 && reason.length <= 500;
        byId('deviceReasonError').textContent = valid ? '' : W('ValidationReason');
        if (!valid) return;
        const path = reasonState.action === 'block' ? 'deactivate' : 'activate';
        const answer = await post(`${root}/${path}/${encodeURIComponent(reasonState.row.deviceId)}`, { idempotencyKey: reasonState.key, ifMatch: reasonState.row.etag, reason });
        if (!answer.ok) { showAlert('formDeviceReasonAlert', failure(answer)); return; }
        reload();
        // a re-activation answers with a NEW one-time pairing code: shown in THIS panel, once
        if (showPairing('offcanvasDeviceReason', 'formDeviceReason', 'btnConfirmDeviceReason', answer.json)) return;
        offcanvas('offcanvasDeviceReason')?.hide();
        window.showToast?.(answer.json?.pairingNotice || answer.json?.message || '', answer.json?.pairingNotice ? 'warning' : 'success');
    };

    const runAction = (action, row) => {
        if (action === 'edit') openEdit(row.deviceId);
        else if (action === 'approve') approve(row);
        else if (action === 'block') openReason('block', row);
        else if (action === 'reactivate') openReason('reactivate', row);
    };

    const renderAction = (full) => {
        const rowJson = JSON.stringify(full).replace(/'/g, '&#39;');
        return window.DitenDataTable.renderActions([
            { key: 'quickView', className: 'js-quick-view', icon: 'bx bx-show', attrs: { 'data-json': rowJson, title: L().QuickView, 'aria-label': L().QuickView } },
            { key: 'edit', visible: canUpdate(), icon: 'bx bx-edit', text: W('Barcode.Action.Edit'), attrs: { 'data-json': rowJson } },
            { key: 'approve', visible: canActivate() && full.status === 'Pending', icon: 'bx bx-check-shield', text: W('Barcode.Action.Approve'), attrs: { 'data-json': rowJson } },
            { key: 'reactivate', visible: canActivate() && full.status === 'Blocked', icon: 'bx bx-revision', text: W('Barcode.Action.Reactivate'), attrs: { 'data-json': rowJson } },
            { key: 'block', visible: canDeactivate() && full.status === 'Active', className: 'text-danger', icon: 'bx bx-block', text: W('Barcode.Action.Block'), attrs: { 'data-json': rowJson } }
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
            onResponse: () => showListError(''),
            export: { mode: 'server', url: `${root}/export`, fileName: 'scan-devices' },
            actions: {
                onRowAction: {
                    edit: ({ row }) => row && runAction('edit', row), approve: ({ row }) => row && runAction('approve', row),
                    reactivate: ({ row }) => row && runAction('reactivate', row), block: ({ row }) => row && runAction('block', row)
                }
            },
            toolbar: { addNewText: canCreate() ? (L().AddNew || '') : '', onAddNew: openCreate, colvisColumns: visible },
            filters: { hostId: 'inlineFilterHost', collapseId: 'inlineFilterCollapse', fields: filterFields, loadOptions: loadLookupOptions },
            savedView: { moduleKey: 'Warehouse', pageKey: 'ScanDevices', saveViewColumnIndexes: visible, defaultVisibleColumnIndexes: visible, baseOrder: [] },
            quickView: { offcanvasId: 'offcanvasDetailsPreview', populate: populateDetailsOffcanvas },
            config: {
                ordering: false,
                searching: false,
                columns: [
                    { data: 'deviceId', name: 'control' },
                    { data: 'name', name: 'device' },
                    { data: 'deviceType', name: 'type' },
                    { data: 'warehouseCode', name: 'warehouse' },
                    { data: 'lastSeenAt', name: 'lastSeen' },
                    { data: 'lastUserName', name: 'lastUser' },
                    { data: 'appVersion', name: 'version' },
                    { data: 'batteryPercent', name: 'battery' },
                    { data: 'status', name: 'status' },
                    { data: 'deviceId', name: 'action' }
                ],
                columnDefs: [
                    { targets: 0, className: 'control', searchable: false, orderable: false, responsivePriority: 2, render: () => '' },
                    { targets: 1, responsivePriority: 1, render: (data, type, full) => `<span class="fw-medium text-heading">${esc(data)}</span><small class="text-muted d-block font-monospace">${esc(full.number)}</small>` },
                    { targets: 2, render: (data) => esc(W(`Barcode.DeviceType.${data}`)) },
                    { targets: 3, defaultContent: '', render: (data) => (data ? esc(data) : `<span class="text-muted">${esc(W('AnyWarehouse'))}</span>`) },
                    { targets: 4, defaultContent: '', render: (data) => (data ? `<span class="text-nowrap">${esc(when(data))}</span>` : `<span class="text-muted">${esc(W('NeverSeen'))}</span>`) },
                    { targets: 5, defaultContent: '', render: (data) => esc(data) },
                    { targets: 6, defaultContent: '', render: (data) => esc(data) },
                    { targets: 7, defaultContent: '', render: (data) => (data === undefined || data === null ? '' : esc(format(W('BatteryValue'), String(data)))) },
                    { targets: 8, responsivePriority: 1, render: (data, type, full) => `${statusBadge(full)} ${healthBadges(full)}` },
                    { targets: -1, title: L().Actions, searchable: false, orderable: false, className: 'cell-fit all', render: (data, type, full) => renderAction(full) }
                ]
            }
        });
    };

    const bindEvents = () => {
        byId('sd-retry')?.addEventListener('click', () => { showListError(''); reload(); });
        byId('btnSaveScanDevice')?.addEventListener('click', submitForm);
        byId('btnConfirmDeviceReason')?.addEventListener('click', submitReason);
        byId('offcanvasCreateEdit')?.addEventListener('show.bs.offcanvas', () => window.setTimeout(initWarehousePicker, 50));
        // the code is shown once: closing the panel wipes it
        byId('offcanvasCreateEdit')?.addEventListener('hidden.bs.offcanvas', () => clearPairing(byId('offcanvasCreateEdit')));
        byId('offcanvasDeviceReason')?.addEventListener('hidden.bs.offcanvas', () => clearPairing(byId('offcanvasDeviceReason')));
        document.addEventListener('click', (event) => {
            const copy = event.target.closest?.('[data-pairing-copy]');
            if (copy) { copyCode(copy); return; }
            const action = event.target.closest?.('[data-device-action]');
            if (action && previewRow) runAction(action.getAttribute('data-device-action'), previewRow);
        });
    };

    return {
        init: function () {
            initDataTable();
            bindEvents();
        }
    };
})();

document.addEventListener('DOMContentLoaded', () => ScanDevicesList.init());
