/**
 * MOD-0182 DL-4 — Etiket Basımları (LABELPRINTS) — DataTables index script.
 *
 * THE LIST IS A COMPONENT (BL-440): Save View, column state, filters, paging and export come from DitenDataTable.createList. This file
 * writes only the screen's own business: the columns, the reprint badge (icon + text), the job panel with "PDF'i aç" and "Yeniden bas", and
 * the "Yeni basım" panel (sources, preview, print).
 *
 * SERVER MODE, PROXY PROFILE (pack §11): '/Warehouse/LabelPrints/api' translates the factory's wire for listLabelPrintJobs; the browser never
 * calls the inventory service (5067), /api/warehouse or the Gateway. "Yeni basım" and "Yeniden bas" are drawn only for
 * warehouse.barcode.label-prints.create. The server never reaches a printer (Q-5 = A): after a print the job's PDF opens in a new tab and the
 * browser prints it. "Bas" stays disabled until the preview of the current form has loaded (preview.js — E-1, AC-52).
 */
'use strict';

const LabelPrintsList = (function () {
    let list = null;

    const tableEl = document.querySelector('.datatables-labelprints');
    const endpoint = '/Warehouse/LabelPrints/api';
    const root = '/Warehouse/LabelPrints';
    const L = () => window.L10n || {};
    const W = (key) => (L().Words || {})[key] || '';
    const byId = (id) => document.getElementById(id);
    const esc = (value) => String(value ?? '').replace(/[&<>"']/g, (c) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));
    const can = (key) => window.Permissions?.has?.(key) === true;
    const canPrint = () => can('warehouse.barcode.label-prints.create') && !!byId('formLabelPrint');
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
    const fileUrl = (jobId) => `${root}/file/${encodeURIComponent(jobId)}`;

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
    const reprintBadge = (row) => (row.isReprint
        ? `<span class="badge bg-label-warning" data-reprint><i class="bx bx-revision me-1" aria-hidden="true"></i>${esc(W('ReprintBadge'))}</span>`
        : '');

    const sourceText = (s) => format(W(`Label.ScopeLine.${s.scope}`), s.locationCode, String(s.binCount));

    // ─── Filters ─────────────────────────────────────────────────────────────
    const filterFields = [
        { id: 'filterType', key: 'labelType', kind: 'multi' },
        { id: 'filterReprint', key: 'reprint', kind: 'text' },
        { id: 'filterSearch', key: 'q', kind: 'text' }
    ];

    const showListError = (text) => {
        const box = byId('lp-list-error');
        if (!box) return;
        const target = box.querySelector('[data-lp-error-text]');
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

    const actionButtons = () => {
        const buttons = [`<a class="btn btn-outline-primary" data-job-action="pdf" target="_blank" rel="noopener">${esc(W('Label.Action.OpenPdf'))}</a>`];
        if (canPrint()) buttons.push(`<button type="button" class="btn btn-primary" data-job-action="reprint" data-bs-dismiss="offcanvas">${esc(W('Label.Action.Reprint'))}</button>`);
        return buttons.join('');
    };

    let previewRow = null;

    const fill = (row) => {
        previewRow = row;
        byId('offcanvasDetailsPreviewLabel').textContent = row.number || '–';
        text('oc-subtitle', [W(`Label.Type.${row.labelType}`), W(`Label.Size.${row.size}`)].filter(Boolean).join(' · '));
        byId('oc-reprint').innerHTML = row.isReprint
            ? `${reprintBadge(row)}<div class="small mt-2">${esc(format(W('ReprintOfLine'), row.reprintOfNumber, W(`Label.ReprintReason.${row.reprintReasonCode}`)))}</div>`
              + (row.reprintNote ? `<div class="small text-muted text-break">${esc(row.reprintNote)}</div>` : '')
            : '';
        text('oc-template', format(W('TemplateVersion'), row.templateName, String(row.templateVersion)));
        text('oc-count', format(W('LabelCountLine'), String(row.labelCount), String(row.copies)));
        text('oc-language', W(`Label.Language.${row.language}`));
        // WP-0182-DL4-FIX-01: the PDF's words may be drawn in another language than the one chosen (zh / ar → English) — said, in the page's language
        const pdfNote = byId('oc-pdf-language');
        if (pdfNote) {
            pdfNote.textContent = window.LabelPrintPreview?.languageNote?.(W, row.language, row.pdfLanguage) || '';
            pdfNote.classList.toggle('d-none', !pdfNote.textContent);
        }
        text('oc-created', [row.createdByName, when(row.createdAt)].filter(Boolean).join(' · '));
        text('oc-file', row.fileSize ? format(W('FileSizeValue'), String(Math.max(1, Math.round(row.fileSize / 1024)))) : '');
        byId('oc-sources').innerHTML = (row.sources || []).map((s) => `<li>${esc(sourceText(s))}</li>`).join('');
        byId('oc-actions').innerHTML = actionButtons();
        byId('oc-actions').querySelector('[data-job-action="pdf"]')?.setAttribute('href', fileUrl(row.jobId));
    };

    const populateDetailsOffcanvas = async (row) => {
        showAlert('oc-error', '');
        fill(row);
        const answer = await getJson(`${root}/job/${encodeURIComponent(row.jobId)}`);
        if (!answer.ok || !answer.json?.job) { showAlert('oc-error', failure(answer)); return; }
        fill(answer.json.job);
    };

    // ─── "Yeni basım" / "Yeniden bas" ────────────────────────────────────────
    let formState = null; // { key, reprintOf, sources: [{ locationId, scope, text }] }
    let gate = null;

    const previewGate = () => {
        if (!gate) {
            gate = window.LabelPrintPreview.create({
                panel: document.querySelector('#offcanvasCreateEdit [data-preview]'),
                button: byId('btnPrintLabels'),
                read: (body) => post(`${root}/preview`, body),
                words: W
            });
        }
        return gate;
    };

    const toggleReprint = (on) => document.querySelectorAll('#formLabelPrint [data-reprint-only]').forEach((el) => el.classList.toggle('d-none', !on));

    const drawSources = () => {
        const target = byId('printSources');
        if (!target) return;
        target.innerHTML = formState.sources.map((s, i) => `<li class="list-group-item d-flex justify-content-between align-items-center gap-2">
                <span>${esc(s.text)} <small class="text-muted">· ${esc(W(`Label.Scope.${s.scope}`))}</small></span>
                <button type="button" class="btn btn-sm btn-icon btn-text-danger" data-remove-source="${i}" aria-label="${esc(W('RemoveSource'))}"><i class="bx bx-x" aria-hidden="true"></i></button>
            </li>`).join('');
    };

    const loadTemplates = async (selected) => {
        const select = byId('printTemplate');
        const notice = byId('printTemplateUnavailable');
        const answer = await getJson(`${root}/templates?labelType=${encodeURIComponent(byId('printType').value)}`);
        const items = answer.ok ? (answer.json?.items || []) : [];
        select.innerHTML = '<option value=""></option>' + items.map((t) => `<option value="${esc(t.value)}">${esc(t.isDefault ? format(W('DefaultTemplate'), t.text) : t.text)}</option>`).join('');
        const pick = selected && items.some((t) => t.value === selected) ? selected : (items.find((t) => t.isDefault) || items[0])?.value;
        if (pick) select.value = pick;
        const unavailable = !answer.ok || answer.json?.available === false;
        notice.textContent = unavailable ? W('PickerUnavailable') : (items.length ? '' : W('NoActiveTemplate'));
        notice.classList.toggle('d-none', !notice.textContent);
        previewGate().invalidate();
    };

    const initLocationPicker = () => {
        const el = byId('printLocation');
        if (!el || !window.jQuery?.fn?.select2 || window.jQuery(el).hasClass('select2-hidden-accessible')) return;
        window.jQuery(el).select2({
            placeholder: window.jQuery(el).data('placeholder') || '',
            allowClear: true,
            width: '100%',
            dropdownParent: window.jQuery('#offcanvasCreateEdit'),
            language: { searching: () => L().Searching || '', noResults: () => L().NoResults || '' },
            ajax: {
                url: `${root}/locations`,
                dataType: 'json',
                delay: 250,
                data: (params) => ({ q: params.term || '' }),
                processResults: (data) => {
                    const notice = byId('printLocationUnavailable');
                    if (notice) { notice.textContent = data?.available === false ? W('PickerUnavailable') : ''; notice.classList.toggle('d-none', data?.available !== false); }
                    return { results: (data?.items || []).map((item) => ({ id: item.value, text: `${item.text} (${W(`Label.LocationType.${item.type}`)})` })) };
                }
            }
        });
    };

    const addSource = () => {
        const el = byId('printLocation');
        const id = el?.value;
        if (!id) return;
        const scope = byId('printScope').value;
        const label = el.options[el.selectedIndex]?.text || '';
        if (!formState.sources.some((s) => s.locationId === id && s.scope === scope)) formState.sources.push({ locationId: id, scope, text: label });
        el.innerHTML = '<option value=""></option>';
        if (window.jQuery) window.jQuery(el).trigger('change');
        byId('printSourcesError').textContent = '';
        drawSources();
        previewGate().invalidate();
    };

    const removeSource = (index) => {
        formState.sources.splice(index, 1);
        drawSources();
        previewGate().invalidate();
    };

    /** The body the preview and the print share; null (with the field's message) while the form is incomplete. */
    const commonBody = () => {
        const copies = Number(byId('printCopies').value || '1');
        const copiesValid = Number.isInteger(copies) && copies >= 1 && copies <= 20;
        byId('printCopiesError').textContent = copiesValid ? '' : W('ValidationCopies');
        byId('printSourcesError').textContent = formState.sources.length ? '' : W('ValidationSources');
        const templateId = byId('printTemplate').value;
        if (!copiesValid || !formState.sources.length || !templateId) return null;
        const body = { labelType: byId('printType').value, templateId, sources: formState.sources.map((s) => ({ locationId: s.locationId, scope: s.scope })), copies };
        const language = byId('printLanguage').value;
        if (language) body.language = language;
        return body;
    };

    const runPreview = async () => {
        showAlert('formLabelPrintAlert', '');
        const body = commonBody();
        if (!body) { previewGate().invalidate(); return; }
        await previewGate().load(body);
    };

    const openPanel = async (reprintOf) => {
        if (!canPrint()) return;
        formState = { key: newKey(), reprintOf: reprintOf || null, sources: [] };
        showAlert('formLabelPrintAlert', '');
        ['printSourcesError', 'printCopiesError', 'printReasonError', 'printNoteError'].forEach((id) => { const el = byId(id); if (el) el.textContent = ''; });
        toggleReprint(!!reprintOf);
        byId('offcanvasCreateEditLabel').textContent = W(reprintOf ? 'FormTitleReprint' : 'FormTitleCreate');
        byId('printReprintOf').textContent = reprintOf ? format(W('ReprintOfIntro'), reprintOf.number) : '';
        byId('printReason').value = '';
        byId('printNote').value = '';
        byId('printCopies').value = String(reprintOf?.copies || 1);
        byId('printLanguage').value = reprintOf?.language || '';
        byId('printType').value = 'Location';
        if (reprintOf) formState.sources = (reprintOf.sources || []).map((s) => ({ locationId: s.locationId, scope: s.scope, text: s.locationCode }));
        drawSources();
        previewGate().invalidate();
        offcanvas('offcanvasCreateEdit')?.show();
        await loadTemplates(reprintOf?.templateId);
    };

    const submitPrint = async () => {
        if (!formState || !previewGate().ready()) return; // AC-52: no print without the current preview
        showAlert('formLabelPrintAlert', '');
        const body = commonBody();
        if (!body) return;
        if (formState.reprintOf) {
            const reason = byId('printReason').value;
            const note = byId('printNote').value.trim();
            byId('printReasonError').textContent = reason ? '' : W('ValidationReason');
            const noteValid = reason !== 'Other' || (note.length >= 10 && note.length <= 500);
            byId('printNoteError').textContent = noteValid ? '' : W('ValidationReprintNote');
            if (!reason || !noteValid) return;
            Object.assign(body, { reprintOfJobId: formState.reprintOf.jobId, reprintReasonCode: reason, reprintNote: note || null });
        }
        byId('btnPrintLabels').disabled = true;
        const answer = await post(`${root}/create`, Object.assign(body, { idempotencyKey: formState.key }));
        if (!answer.ok) {
            showAlert('formLabelPrintAlert', failure(answer));
            byId('btnPrintLabels').disabled = !previewGate().ready();
            return;
        }
        offcanvas('offcanvasCreateEdit')?.hide();
        window.showToast?.(answer.json?.message || '', 'success');
        reload();
        // the browser prints the stored PDF (the server never reaches a printer)
        if (answer.json?.job?.jobId) window.open(fileUrl(answer.json.job.jobId), '_blank', 'noopener');
    };

    const renderAction = (full) => {
        const rowJson = JSON.stringify(full).replace(/'/g, '&#39;');
        return window.DitenDataTable.renderActions([
            { key: 'quickView', className: 'js-quick-view', icon: 'bx bx-show', attrs: { 'data-json': rowJson, title: L().QuickView, 'aria-label': L().QuickView } },
            { key: 'pdf', icon: 'bx bxs-file-pdf', text: W('Label.Action.OpenPdf'), attrs: { 'data-json': rowJson } },
            { key: 'reprint', visible: canPrint(), icon: 'bx bx-revision', text: W('Label.Action.Reprint'), attrs: { 'data-json': rowJson } }
        ]);
    };

    // ─── The list ────────────────────────────────────────────────────────────
    const initDataTable = async () => {
        if (!tableEl) return;
        const visible = [1, 2, 3, 4, 5, 6, 7];
        list = await window.DitenDataTable.createList({
            tableEl,
            dataMode: 'server',
            ajax: { url: endpoint, type: 'GET', error: onListError },
            onResponse: () => showListError(''),
            export: { mode: 'server', url: `${root}/export`, fileName: 'label-prints' },
            actions: {
                onRowAction: {
                    pdf: ({ row }) => row && window.open(fileUrl(row.jobId), '_blank', 'noopener'),
                    reprint: ({ row }) => row && openPanel(row)
                }
            },
            toolbar: { addNewText: canPrint() ? (L().AddNew || '') : '', onAddNew: () => openPanel(null), colvisColumns: visible },
            filters: { hostId: 'inlineFilterHost', collapseId: 'inlineFilterCollapse', fields: filterFields },
            savedView: { moduleKey: 'Warehouse', pageKey: 'LabelPrints', saveViewColumnIndexes: visible, defaultVisibleColumnIndexes: visible, baseOrder: [] },
            quickView: { offcanvasId: 'offcanvasDetailsPreview', populate: populateDetailsOffcanvas },
            config: {
                ordering: false,
                searching: false,
                columns: [
                    { data: 'jobId', name: 'control' },
                    { data: 'number', name: 'number' },
                    { data: 'labelType', name: 'type' },
                    { data: 'templateName', name: 'template' },
                    { data: 'sources', name: 'sources' },
                    { data: 'labelCount', name: 'labels' },
                    { data: 'createdByName', name: 'createdBy' },
                    { data: 'createdAt', name: 'createdAt' },
                    { data: 'jobId', name: 'action' }
                ],
                columnDefs: [
                    { targets: 0, className: 'control', searchable: false, orderable: false, responsivePriority: 2, render: () => '' },
                    { targets: 1, responsivePriority: 1, render: (data, type, full) => `<span class="fw-medium text-heading font-monospace">${esc(data)}</span> ${reprintBadge(full)}` },
                    { targets: 2, render: (data) => esc(W(`Label.Type.${data}`)) },
                    { targets: 3, defaultContent: '', render: (data) => esc(data) },
                    { targets: 4, defaultContent: '', render: (data) => esc((data || []).map((s) => s.locationCode).join(', ')) },
                    { targets: 5, defaultContent: '', render: (data) => esc(data) },
                    { targets: 6, defaultContent: '', render: (data) => esc(data) },
                    { targets: 7, defaultContent: '', render: (data) => `<span class="text-nowrap">${esc(when(data))}</span>` },
                    { targets: -1, title: L().Actions, searchable: false, orderable: false, className: 'cell-fit all', render: (data, type, full) => renderAction(full) }
                ]
            }
        });
    };

    const bindEvents = () => {
        byId('lp-retry')?.addEventListener('click', () => { showListError(''); reload(); });
        byId('btnPrintLabels')?.addEventListener('click', submitPrint);
        byId('btnPreviewLabel')?.addEventListener('click', runPreview);
        byId('btnAddSource')?.addEventListener('click', addSource);
        byId('printType')?.addEventListener('change', () => loadTemplates(null));
        ['printTemplate', 'printCopies', 'printLanguage'].forEach((id) => {
            byId(id)?.addEventListener('change', () => previewGate().invalidate());
            byId(id)?.addEventListener('input', () => previewGate().invalidate());
        });
        byId('offcanvasCreateEdit')?.addEventListener('show.bs.offcanvas', () => window.setTimeout(initLocationPicker, 50));
        document.addEventListener('click', (event) => {
            const remove = event.target.closest?.('[data-remove-source]');
            if (remove) { removeSource(Number(remove.getAttribute('data-remove-source'))); return; }
            const action = event.target.closest?.('[data-job-action="reprint"]');
            if (action && previewRow) openPanel(previewRow);
        });
    };

    return {
        init: function () {
            initDataTable();
            bindEvents();
        }
    };
})();

document.addEventListener('DOMContentLoaded', () => LabelPrintsList.init());
