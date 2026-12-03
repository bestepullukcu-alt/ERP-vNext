/**
 * MOD-0182 DL-4 — Etiket Şablonları (LABELTEMPLATES) — DataTables index script.
 *
 * THE LIST IS A COMPONENT (BL-440): Save View, column state, filters, paging and export come from DitenDataTable.createList. This file
 * writes only the screen's own business: the columns, the status + default badges (icon + text), the side panel, the new / edit form with
 * its live sketch, activate / deactivate.
 *
 * SERVER MODE, PROXY PROFILE (pack §11): '/Warehouse/LabelTemplates/api' translates the factory's wire for listLabelTemplates; the browser
 * never calls the inventory service (5067), /api/warehouse or the Gateway. Each write is drawn only for its own
 * warehouse.barcode.label-templates.* key (absent otherwise); the service's [HasPermission] stays the authority. NO delete (pack §8.9).
 */
'use strict';

const LabelTemplatesList = (function () {
    let list = null;

    const tableEl = document.querySelector('.datatables-labeltemplates');
    const endpoint = '/Warehouse/LabelTemplates/api';
    const root = '/Warehouse/LabelTemplates';
    const L = () => window.L10n || {};
    const W = (key) => (L().Words || {})[key] || '';
    const byId = (id) => document.getElementById(id);
    const esc = (value) => String(value ?? '').replace(/[&<>"']/g, (c) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));
    const can = (key) => window.Permissions?.has?.(key) === true;
    const canCreate = () => can('warehouse.barcode.label-templates.create') && !!byId('formLabelTemplate');
    const canUpdate = () => can('warehouse.barcode.label-templates.update') && !!byId('formLabelTemplate');
    const canActivate = () => can('warehouse.barcode.label-templates.activate');
    const canDeactivate = () => can('warehouse.barcode.label-templates.deactivate');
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

    // ─── Badges (icon + text — never colour alone) ───────────────────────────
    const statusBadge = (row) => {
        const look = { Active: ['bg-label-success', 'bx-check-circle'], Inactive: ['bg-label-secondary', 'bx-pause-circle'] }[row.status]
            || ['bg-label-secondary', 'bx-help-circle'];
        return `<span class="badge ${look[0]}"><i class="bx ${look[1]} me-1" aria-hidden="true"></i>${esc(W(`Label.Status.${row.status}`))}</span>`;
    };

    const defaultBadge = (row) => (row.isDefault
        ? `<span class="badge bg-label-primary" data-default><i class="bx bx-star me-1" aria-hidden="true"></i>${esc(W('DefaultBadge'))}</span>`
        : '');

    const fieldNames = (fields) => (fields || []).map((f) => W(`Label.Field.${f}`)).filter(Boolean);

    // ─── Filters ─────────────────────────────────────────────────────────────
    const filterFields = [
        { id: 'filterType', key: 'labelType', kind: 'multi' },
        { id: 'filterStatus', key: 'status', kind: 'multi' },
        { id: 'filterSearch', key: 'q', kind: 'text' }
    ];

    const showListError = (text) => {
        const box = byId('lt-list-error');
        if (!box) return;
        const target = box.querySelector('[data-lt-error-text]');
        if (target) target.textContent = text || '';
        box.classList.toggle('d-none', !text);
    };

    const onListError = (xhr) => {
        let message = '';
        try { message = JSON.parse(xhr?.responseText || '{}')?.error?.message || ''; } catch (error) { message = ''; }
        showListError(message || W('Barcode.Error.ServiceUnavailable'));
    };

    // ─── QuickView ───────────────────────────────────────────────────────────
    const text = (id, value) => { const el = byId(id); if (el) el.textContent = value || '–'; };

    const actionButtons = (row) => {
        const buttons = [];
        if (canUpdate()) buttons.push(`<button type="button" class="btn btn-outline-primary" data-template-action="edit" data-bs-dismiss="offcanvas">${esc(W('Label.Action.Edit'))}</button>`);
        if (canActivate() && row.status === 'Inactive') buttons.push(`<button type="button" class="btn btn-primary" data-template-action="activate" data-bs-dismiss="offcanvas">${esc(W('Label.Action.Activate'))}</button>`);
        if (canDeactivate() && row.status === 'Active') buttons.push(`<button type="button" class="btn btn-label-danger" data-template-action="deactivate" data-bs-dismiss="offcanvas">${esc(W('Label.Action.Deactivate'))}</button>`);
        return buttons.join('');
    };

    let previewRow = null;

    const fill = (row) => {
        previewRow = row;
        byId('offcanvasDetailsPreviewLabel').textContent = row.name || '–';
        text('oc-subtitle', W(`Label.Type.${row.labelType}`));
        byId('oc-status').innerHTML = `${statusBadge(row)} ${defaultBadge(row)}`;
        text('oc-type', W(`Label.Type.${row.labelType}`));
        text('oc-size', W(`Label.Size.${row.size}`));
        text('oc-default', W(row.isDefault ? 'DefaultYes' : 'DefaultNo'));
        text('oc-note', row.note);
        text('oc-created', [row.createdByName, when(row.createdAt)].filter(Boolean).join(' · '));
        text('oc-updated', when(row.updatedAt || row.createdAt));
        byId('oc-fields').innerHTML = fieldNames(row.humanReadableFields).map((name) => `<li>${esc(name)}</li>`).join('');
        byId('oc-actions').innerHTML = actionButtons(row);
    };

    const populateDetailsOffcanvas = async (row) => {
        showAlert('oc-error', '');
        fill(row);
        const answer = await getJson(`${root}/template/${encodeURIComponent(row.templateId)}`);
        if (!answer.ok || !answer.json?.template) { showAlert('oc-error', failure(answer)); return; }
        fill(answer.json.template);
    };

    // ─── New / edit form + the live sketch ───────────────────────────────────
    let formState = null; // { mode, row, key }

    const currentType = () => (formState?.mode === 'edit' ? formState.row.labelType : byId('templateType')?.value);

    /** The kind's fields only (pack §8.9): the other kinds' boxes are hidden and cleared. */
    const showFieldsOf = (type) => {
        document.querySelectorAll('#templateFields [data-field-type]').forEach((box) => {
            const mine = box.getAttribute('data-field-type') === type;
            box.classList.toggle('d-none', !mine);
            if (!mine) box.querySelector('[data-field]').checked = false;
        });
    };

    /** The chosen lines, in the kind's order. */
    const chosenFields = () => [...document.querySelectorAll('#templateFields [data-field]')]
        .filter((box) => box.checked && !box.closest('[data-field-type]').classList.contains('d-none')).map((box) => box.value);

    const drawSketch = () => {
        const sketch = byId('templateSketch');
        if (!sketch) return;
        const [width, height] = (byId('templateSize')?.value || '100x50').split('x').map(Number);
        // classes only, no inline style (UIC CI-6): the narrow size draws at half width, a tall size gets a taller barcode bar
        sketch.dataset.size = `${width}x${height}`;
        sketch.classList.toggle('w-100', width >= 100);
        sketch.classList.toggle('w-50', width < 100);
        const bar = sketch.querySelector('[data-sketch-bar]');
        if (bar) {
            bar.classList.toggle('py-5', height >= 100);
            bar.classList.toggle('py-4', height < 100);
        }
        byId('templateSketchLines').innerHTML = fieldNames(chosenFields()).map((name, i) => `<li class="${i === 0 ? 'fw-bold' : ''}">${esc(name)}</li>`).join('');
    };

    const toggleFormMode = (edit) => {
        document.querySelectorAll('#formLabelTemplate [data-create-only]').forEach((el) => el.classList.toggle('d-none', edit));
        document.querySelectorAll('#formLabelTemplate [data-edit-only]').forEach((el) => el.classList.toggle('d-none', !edit));
    };

    const resetFormPanel = () => {
        showAlert('formLabelTemplateAlert', '');
        ['templateNameError', 'templateFieldsError'].forEach((id) => { const el = byId(id); if (el) el.textContent = ''; });
    };

    const setFields = (fields) => document.querySelectorAll('#templateFields [data-field]').forEach((box) => { box.checked = (fields || []).includes(box.value); });

    const openCreate = () => {
        if (!canCreate()) return;
        formState = { mode: 'create', row: null, key: newKey() };
        resetFormPanel();
        toggleFormMode(false);
        byId('offcanvasCreateEditLabel').textContent = W('FormTitleCreate');
        byId('templateName').value = '';
        byId('templateType').value = 'Location';
        byId('templateSize').value = '100x50';
        byId('templateDefault').checked = false;
        byId('templateNote').value = '';
        showFieldsOf('Location');
        setFields(['BinCode', 'WarehousePath', 'Role']);
        drawSketch();
        offcanvas('offcanvasCreateEdit')?.show();
    };

    const openEdit = async (id) => {
        if (!canUpdate()) return;
        const answer = await getJson(`${root}/template/${encodeURIComponent(id)}`);
        if (!answer.ok || !answer.json?.template) { window.showToast?.(failure(answer), 'error'); return; }
        const row = answer.json.template;
        formState = { mode: 'edit', row, key: newKey() };
        resetFormPanel();
        toggleFormMode(true);
        byId('offcanvasCreateEditLabel').textContent = W('FormTitleEdit');
        byId('templateName').value = row.name || '';
        byId('templateTypeText').textContent = W(`Label.Type.${row.labelType}`);
        byId('templateSize').value = row.size;
        byId('templateDefault').checked = !!row.isDefault;
        byId('templateNote').value = row.note || '';
        showFieldsOf(row.labelType);
        setFields(row.humanReadableFields);
        drawSketch();
        offcanvas('offcanvasCreateEdit')?.show();
    };

    const submitForm = async () => {
        if (!formState) return;
        showAlert('formLabelTemplateAlert', '');
        const name = byId('templateName').value.trim();
        const fields = chosenFields();
        byId('templateNameError').textContent = name.length >= 2 ? '' : W('ValidationName');
        byId('templateFieldsError').textContent = fields.length >= 1 ? '' : W('ValidationFields');
        if (name.length < 2 || fields.length < 1) return;
        const body = {
            idempotencyKey: formState.key, name, size: byId('templateSize').value, humanReadableFields: fields,
            isDefault: byId('templateDefault').checked, note: byId('templateNote').value.trim() || null
        };
        const answer = formState.mode === 'create'
            ? await post(`${root}/create`, Object.assign(body, { labelType: currentType() }))
            : await post(`${root}/edit/${encodeURIComponent(formState.row.templateId)}`, Object.assign(body, { ifMatch: formState.row.etag }));
        if (!answer.ok) { showAlert('formLabelTemplateAlert', failure(answer)); return; }
        offcanvas('offcanvasCreateEdit')?.hide();
        window.showToast?.(answer.json?.message || '', 'success');
        reload();
    };

    // ─── Activate / deactivate ───────────────────────────────────────────────
    const transition = (verb, row) => {
        if (!row?.templateId || (verb === 'activate' ? !canActivate() : !canDeactivate())) return;
        const confirmKey = verb === 'activate' ? 'ActivateConfirm' : 'DeactivateConfirm';
        const actionKey = verb === 'activate' ? 'Label.Action.Activate' : 'Label.Action.Deactivate';
        window.showConfirm?.(format(W(confirmKey), row.name), async () => {
            const answer = await post(`${root}/${verb}/${encodeURIComponent(row.templateId)}`, { idempotencyKey: newKey(), ifMatch: row.etag });
            if (!answer.ok) { window.showToast?.(failure(answer), 'error'); return; }
            window.showToast?.(answer.json?.message || '', 'success');
            reload();
        }, { entityName: row.name, confirmButtonText: W(actionKey) });
    };

    const runAction = (action, row) => {
        if (action === 'edit') openEdit(row.templateId);
        else if (action === 'activate' || action === 'deactivate') transition(action, row);
    };

    const renderAction = (full) => {
        const rowJson = JSON.stringify(full).replace(/'/g, '&#39;');
        return window.DitenDataTable.renderActions([
            { key: 'quickView', className: 'js-quick-view', icon: 'bx bx-show', attrs: { 'data-json': rowJson, title: L().QuickView, 'aria-label': L().QuickView } },
            { key: 'edit', visible: canUpdate(), icon: 'bx bx-edit', text: W('Label.Action.Edit'), attrs: { 'data-json': rowJson } },
            { key: 'activate', visible: canActivate() && full.status === 'Inactive', icon: 'bx bx-play-circle', text: W('Label.Action.Activate'), attrs: { 'data-json': rowJson } },
            { key: 'deactivate', visible: canDeactivate() && full.status === 'Active', className: 'text-danger', icon: 'bx bx-pause-circle', text: W('Label.Action.Deactivate'), attrs: { 'data-json': rowJson } }
        ]);
    };

    // ─── The list ────────────────────────────────────────────────────────────
    const initDataTable = async () => {
        if (!tableEl) return;
        const visible = [1, 2, 3, 4, 5, 6];
        list = await window.DitenDataTable.createList({
            tableEl,
            dataMode: 'server',
            ajax: { url: endpoint, type: 'GET', error: onListError },
            onResponse: () => showListError(''),
            export: { mode: 'server', url: `${root}/export`, fileName: 'label-templates' },
            actions: {
                onRowAction: {
                    edit: ({ row }) => row && runAction('edit', row), activate: ({ row }) => row && runAction('activate', row),
                    deactivate: ({ row }) => row && runAction('deactivate', row)
                }
            },
            toolbar: { addNewText: canCreate() ? (L().AddNew || '') : '', onAddNew: openCreate, colvisColumns: visible },
            filters: { hostId: 'inlineFilterHost', collapseId: 'inlineFilterCollapse', fields: filterFields },
            savedView: { moduleKey: 'Warehouse', pageKey: 'LabelTemplates', saveViewColumnIndexes: visible, defaultVisibleColumnIndexes: visible, baseOrder: [] },
            quickView: { offcanvasId: 'offcanvasDetailsPreview', populate: populateDetailsOffcanvas },
            config: {
                ordering: false,
                searching: false,
                columns: [
                    { data: 'templateId', name: 'control' },
                    { data: 'name', name: 'name' },
                    { data: 'labelType', name: 'type' },
                    { data: 'size', name: 'size' },
                    { data: 'humanReadableFields', name: 'fields' },
                    { data: 'updatedAt', name: 'updated' },
                    { data: 'status', name: 'status' },
                    { data: 'templateId', name: 'action' }
                ],
                columnDefs: [
                    { targets: 0, className: 'control', searchable: false, orderable: false, responsivePriority: 2, render: () => '' },
                    { targets: 1, responsivePriority: 1, render: (data) => `<span class="fw-medium text-heading">${esc(data)}</span>` },
                    { targets: 2, render: (data) => esc(W(`Label.Type.${data}`)) },
                    { targets: 3, render: (data) => esc(W(`Label.Size.${data}`)) },
                    { targets: 4, defaultContent: '', render: (data) => esc(fieldNames(data).join(', ')) },
                    { targets: 5, defaultContent: '', render: (data, type, full) => `<span class="text-nowrap">${esc(when(data || full.createdAt))}</span>` },
                    { targets: 6, responsivePriority: 1, render: (data, type, full) => `${statusBadge(full)} ${defaultBadge(full)}` },
                    { targets: -1, title: L().Actions, searchable: false, orderable: false, className: 'cell-fit all', render: (data, type, full) => renderAction(full) }
                ]
            }
        });
    };

    const bindEvents = () => {
        byId('lt-retry')?.addEventListener('click', () => { showListError(''); reload(); });
        byId('btnSaveLabelTemplate')?.addEventListener('click', submitForm);
        byId('templateType')?.addEventListener('change', () => { showFieldsOf(byId('templateType').value); drawSketch(); });
        byId('templateSize')?.addEventListener('change', drawSketch);
        byId('templateFields')?.addEventListener('change', drawSketch);
        document.addEventListener('click', (event) => {
            const action = event.target.closest?.('[data-template-action]');
            if (action && previewRow) runAction(action.getAttribute('data-template-action'), previewRow);
        });
    };

    return {
        init: function () {
            initDataTable();
            bindEvents();
        }
    };
})();

document.addEventListener('DOMContentLoaded', () => LabelTemplatesList.init());
