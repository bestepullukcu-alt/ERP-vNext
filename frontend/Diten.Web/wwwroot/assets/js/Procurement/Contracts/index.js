/**
 * MOD-0144 Contracting & Clause Library - DataTables Index Script
 * Golden Compact aligned (>8 form fields): create/edit/details use full MVC pages; contract lifecycle actions on Details.
 * Direct-gateway profile: browser reads/deletes through the Gateway (window.API.procurement + /api/contracts).
 * The clause library (read/create) uses the same-origin controller proxy (/Contracts/clauses) so the Idempotency-Key
 * stays server-side.
 *
 * WP-PROC-COMMON-01 DL-4 (MOD-0144 DL-5, data_mode: server): the list is the shared component
 * (DitenDataTable.createList): paging, search, sort and the filters run on the service — the factory sends
 * start/length/search/orderBy/orderDir + the repeated `statuses` filter and reads back { items, total, filteredTotal }.
 * No filter `matches`: the browser never filters a row. CSV/Excel ask the service for EVERY matching row
 * (/api/contracts/export, BL-452).
 * The clause library panel is not part of the list (its endpoint is unchanged in this slice).
 */
'use strict';

const ContractsList = (function () {
    let list = null;

    const dtTableEl = document.querySelector('.datatables-contracts');
    const apiUrl = window.API?.procurement;
    const L = () => window.L10n || {};

    // WP-PROC-COMMON-01 DL-2 (UAS-001, AC-A3): the actions this reader may take, decided on the server from the
    // permission snapshot (Index.cshtml → #contracts-page-flags). Absent or unreadable means not allowed:
    // no "+ New", no Delete, no selection column (bulk delete). Display only — the service's [HasPermission] stays the authority.
    const pageFlags = (() => {
        try { return JSON.parse(document.getElementById('contracts-page-flags')?.textContent || '{}') || {}; }
        catch (e) { return {}; }
    })();
    const can = (flag) => pageFlags[flag] === true;

    // Contract ContractStatus — the service answers names (JsonStringEnumConverter); numbers are still read.
    const STATUS_NAMES = ['Draft', 'InReview', 'Active', 'Expired', 'Terminated'];

    // WP-PROC-COMMON-01 DL-1: Procurement error codes are never shown raw — each maps to a page resource
    // (ContractsIndex.*.resx). An unmapped code, free text or a non-JSON body shows the shared GatewayError text;
    // 403 is AccessDenied, 401 is Unauthorized.
    const ERROR_CODE_KEYS = {
        INVALID_STATE: 'ErrorInvalidState',
        NOT_FOUND: 'ErrorNotFound',
        UNKNOWN_REFERENCE: 'ErrorUnknownReference',
        VALIDATION_FAILED: 'ErrorValidationFailed',
        DUPLICATE_CLAUSE: 'ErrorDuplicateClause',
        SUPPLIER_NOT_TRANSACTABLE: 'ErrorSupplierNotTransactable'
    };
    const errorText = (value) => {
        const key = ERROR_CODE_KEYS[String(value ?? '').trim()];
        return (key && L()[key]) || L().GatewayError || L().ErrorOccurred || '';
    };
    const readErrors = async (res) => {
        if (res?.status === 403) return L().AccessDenied || L().ErrorOccurred || '';
        if (res?.status === 401) return L().Unauthorized || L().ErrorOccurred || '';
        try {
            const body = await res.json();
            const errs = body?.errors || body?.Errors;
            if (Array.isArray(errs) && errs.length) return [...new Set(errs.map(errorText).filter(Boolean))].join(' ');
            const code = body?.error?.code || body?.data?.error?.code;
            if (code) return errorText(code);
        } catch (e) { }
        return L().GatewayError || L().ErrorOccurred || '';
    };

    const getAuthHeaders = (includeJson = false) =>
        window.DitenDataTable?.getAuthHeaders?.(includeJson) || {};

    const normalizeString = (v) => (typeof v === 'string' ? v.trim() : '');
    const statusName = (v) => {
        if (typeof v === 'number') return STATUS_NAMES[v] || String(v);
        return normalizeString(v);
    };

    const getStatusMap = () => ({
        'Draft': { title: L().StatusDraft || 'Draft', class: 'bg-label-secondary' },
        'InReview': { title: L().StatusInReview || 'In Review', class: 'bg-label-warning' },
        'Active': { title: L().StatusActive || 'Active', class: 'bg-label-success' },
        'Expired': { title: L().StatusExpired || 'Expired', class: 'bg-label-dark' },
        'Terminated': { title: L().StatusTerminated || 'Terminated', class: 'bg-label-danger' }
    });
    const renderStatusBadge = (status) => {
        const name = statusName(status);
        const s = getStatusMap()[name] || { title: name || (L().Unknown || ''), class: 'bg-label-primary' };
        return `<span class="badge ${s.class}">${s.title || ''}</span>`;
    };
    const formatDate = (v) => {
        if (!v) return '';
        const d = new Date(v);
        return isNaN(d.getTime()) ? '' : d.toLocaleDateString();
    };

    // The status filter travels as the repeated `statuses` parameter (MOD-0144 AC-C7): the single `status` stays.
    const filterFields = [
        { id: 'filterStatus', key: 'statuses', kind: 'multi' }
    ];

    const bulkOptions = {
        bulkBarSelector: '#bulkActionBar',
        bulkCountSelector: '#bulkSelectedCount',
        bulkActionSelector: '[data-bulk-action]',
        checkboxSelector: '.dt-checkboxes',
        clearSelectionSelector: '#btnClearSelection',
        selectAllSelector: '.dt-checkboxes-select-all',
        onBulkAction: {
            delete: async ({ ids }) => {
                if (!ids.length) return;
                const confirmText = (L().BulkDeleteConfirm || '').replace('{0}', ids.length);
                window.showConfirm?.(confirmText, async () => {
                    try {
                        const res = await fetch(`${apiUrl}/api/contracts/bulk`, {
                            method: 'DELETE',
                            credentials: 'include',
                            headers: getAuthHeaders(true),
                            body: JSON.stringify(ids)
                        });
                        if (!res.ok) { window.showToast?.(await readErrors(res), 'error'); return; }
                        list.reload('BulkDeleteSuccess', String(ids.length));
                    } catch (error) {
                        console.error(error);
                        window.showToast?.(L().ErrorOccurred, 'error');
                    }
                }, { entityName: String(ids.length), type: 'danger', confirmButtonText: L().Delete });
            }
        }
    };
    const rowActionHandlers = {
        quickView: ({ id }) => {
            if (id) window.location.href = `/Contracts/Details/${id}`;
        },
        delete: ({ row }) => {
            if (!row?.contractId) return;
            window.showConfirm?.(L().AreYouSure, async () => {
                try {
                    const res = await fetch(`${apiUrl}/api/contracts/${encodeURIComponent(row.contractId)}`, {
                        method: 'DELETE',
                        credentials: 'include',
                        headers: getAuthHeaders()
                    });
                    if (!res.ok) { window.showToast?.(await readErrors(res), 'error'); return; }
                    list.reload('RecordDeleted');
                } catch (error) {
                    console.error(error);
                    window.showToast?.(L().ErrorOccurred, 'error');
                }
            }, { entityName: row.title, type: 'danger', confirmButtonText: L().Delete });
        }
    };

    // ── Clause library (read/create) — same-origin controller proxy keeps Idempotency-Key server-side ──
    const escapeHtml = (v) => String(v ?? '').replace(/[&<>"']/g, (c) => (
        { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]
    ));
    const clauseBody = () => document.getElementById('clauseLibraryBody');
    const renderClauses = (items) => {
        const body = clauseBody();
        if (!body) return;
        if (!Array.isArray(items) || !items.length) {
            body.innerHTML = `<tr><td colspan="4" class="text-muted text-center">${L().NotAvailable || '-'}</td></tr>`;
            return;
        }
        body.innerHTML = items.map((c) => `<tr>
            <td class="fw-medium text-heading">${escapeHtml(c.clauseId)}</td>
            <td>${escapeHtml(c.category)}</td>
            <td>${escapeHtml(c.title)}</td>
            <td class="text-truncate" style="max-width: 320px;" title="${escapeHtml(c.body)}">${escapeHtml(c.body)}</td>
        </tr>`).join('');
    };
    const loadClauses = async () => {
        const body = clauseBody();
        if (!body) return;
        try {
            const res = await fetch('/Contracts/clauses', { method: 'GET', credentials: 'same-origin' });
            if (!res.ok) return;
            const payload = await res.json();
            const items = payload?.data?.items || payload?.data?.Items || payload?.items || [];
            renderClauses(items);
        } catch (error) {
            console.error('[Contracts] Failed to load clause library.', error);
        }
    };
    const bindClauseLibrary = () => {
        if (!clauseBody()) return;
        loadClauses();
        const submitBtn = document.getElementById('btnSubmitClause');
        submitBtn?.addEventListener('click', async () => {
            const category = document.getElementById('clauseCategory')?.value?.trim() || '';
            const title = document.getElementById('clauseTitle')?.value?.trim() || '';
            const bodyText = document.getElementById('clauseBody')?.value?.trim() || '';
            if (!category || !title || !bodyText) { window.showToast?.(L().FormValidationError || L().ErrorOccurred, 'error'); return; }
            try {
                const res = await fetch('/Contracts/clauses', {
                    method: 'POST',
                    credentials: 'same-origin',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify({ category, title, body: bodyText })
                });
                if (!res.ok) { window.showToast?.(await readErrors(res), 'error'); return; }
                window.showToast?.(L().ClauseCreated || L().RecordCreated, 'success');
                bootstrap.Modal.getInstance(document.getElementById('clauseModal'))?.hide();
                ['clauseCategory', 'clauseTitle', 'clauseBody'].forEach((id) => { const el = document.getElementById(id); if (el) el.value = ''; });
                loadClauses();
            } catch (error) {
                console.error(error);
                window.showToast?.(L().ErrorOccurred, 'error');
            }
        });
    };


    const initDataTable = async () => {
        if (!dtTableEl) return;
        if (!apiUrl) { console.error('[Contracts] window.API.procurement is required.'); return; }

        list = await window.DitenDataTable.createList({
            tableEl: dtTableEl,
            dataMode: 'server',
            bulk: bulkOptions,
            ajax: { url: apiUrl + '/api/contracts', type: 'GET', xhrFields: { withCredentials: true } },
            // BL-452: CSV/Excel = every matching row with the visible columns, filters, search and order.
            export: { mode: 'server', url: apiUrl + '/api/contracts/export', fileName: 'contracts' },
            actions: { onRowAction: rowActionHandlers },
            toolbar: {
                addNewText: can('create') ? L().AddNew : '',
                addNewAttr: { href: '/Contracts/Create' },
                onAddNew: () => { window.location.href = '/Contracts/Create'; },
                exportColumns: [2, 3, 4, 5, 6],
                colvisColumns: [2, 3, 4, 5, 6]
            },
            filters: { hostId: 'inlineFilterHost', collapseId: 'inlineFilterCollapse', fields: filterFields },
            savedView: {
                moduleKey: 'Procurement',
                pageKey: 'Contracts',
                saveViewColumnIndexes: [2, 3, 4, 5, 6],
                defaultVisibleColumnIndexes: [2, 3, 4, 5, 6],
                baseOrder: [[2, 'asc']]
            },
            config: {
                columns: [
                    { data: 'contractId', name: 'control' },
                    { data: 'contractId', name: 'checkbox' },
                    { data: 'contractId', name: 'contractId' },
                    { data: 'supplierId', name: 'supplierId' },
                    { data: 'title', name: 'title' },
                    { data: 'status', name: 'status' },
                    { data: 'effectiveFrom', name: 'effectiveFrom' },
                    { data: 'contractId', name: 'action' }
                ],
                columnDefs: [
                    { targets: 0, className: 'control', searchable: false, orderable: false, responsivePriority: 2, render: () => '' },
                    { targets: 1, visible: can('bulkDelete'), orderable: false, searchable: false, responsivePriority: 3, className: 'dt-checkboxes-cell cell-fit', render: (data) => `<input type="checkbox" class="dt-checkboxes form-check-input" value="${data}">` },
                    { targets: 2, render: (data) => `<span class="fw-medium text-heading">${data ?? ''}</span>` },
                    {
                        targets: 5,
                        render: (data, type) => type === 'display' ? renderStatusBadge(data) : (getStatusMap()[statusName(data)]?.title || statusName(data))
                    },
                    {
                        targets: 6,
                        render: (data, type) => type === 'display' ? formatDate(data) : (data || '')
                    },
                    {
                        targets: -1,
                        title: L().Actions,
                        searchable: false,
                        orderable: false,
                        className: 'cell-fit all',
                        render: (data, type, full) => {
                            const rowJson = JSON.stringify(full).replace(/'/g, "&#39;");
                            const actions = [
                                {
                                    key: 'quickView',
                                    className: 'js-quick-view me-1',
                                    icon: 'bx bx-show',
                                    attrs: { 'data-id': full.contractId, 'title': L().QuickView }
                                }
                            ];
                            if (can('delete')) {
                                actions.push({
                                    key: 'delete',
                                    className: 'text-danger',
                                    icon: 'bx bx-trash',
                                    text: L().Delete,
                                    attrs: { 'data-json': rowJson }
                                });
                            }
                            return window.DitenDataTable.renderActions(actions);
                        }
                    }
                ]
            }
        });
    };

    return {
        init: function () {
            initDataTable();
            bindClauseLibrary();
        }
    };
})();

document.addEventListener('DOMContentLoaded', () => ContractsList.init());
