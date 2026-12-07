/**
 * MOD-0145 Sourcing (RFQ/RFP) - DataTables Index Script
 * Golden Compact aligned (>8 form fields): create/details use full MVC pages; RFx lifecycle actions on Details.
 * Direct-gateway profile: browser reads/deletes through the Gateway (window.API.procurement + /api/sourcing/events).
 *
 * WP-PROC-COMMON-01 DL-4 (MOD-0145 DL-5, data_mode: server): the list is the shared component
 * (DitenDataTable.createList): paging, search, sort and the filters run on the service — the factory sends
 * start/length/search/orderBy/orderDir + the repeated `statuses` and `types` filters and reads back { items, total, filteredTotal }.
 * No filter `matches`: the browser never filters a row. CSV/Excel ask the service for EVERY matching row
 * (/api/sourcing/events/export, BL-452).
 * The RFx-type filter travels as the repeated `types` parameter (additive; CT önerisi — the pack names only the status).
 */
'use strict';

const SourcingList = (function () {
    let list = null;

    const dtTableEl = document.querySelector('.datatables-sourcing');
    const apiUrl = window.API?.procurement;
    const L = () => window.L10n || {};

    // WP-PROC-COMMON-01 DL-2 (UAS-001, AC-A3): the actions this reader may take, decided on the server from the
    // permission snapshot (Index.cshtml → #sourcing-page-flags). Absent or unreadable means not allowed:
    // no "+ New", no Delete, no selection column (bulk delete). Display only — the service's [HasPermission] stays the authority.
    const pageFlags = (() => {
        try { return JSON.parse(document.getElementById('sourcing-page-flags')?.textContent || '{}') || {}; }
        catch (e) { return {}; }
    })();
    const can = (flag) => pageFlags[flag] === true;

    // Contract RfxType / RfxStatus — the service answers names (JsonStringEnumConverter); numbers are still read.
    const RFX_TYPE_NAMES = ['RFQ', 'RFP', 'RFI'];
    const RFX_STATUS_NAMES = ['Draft', 'Published', 'Evaluating', 'Awarded', 'Cancelled', 'Closed'];

    // WP-PROC-COMMON-01 DL-1: Procurement error codes are never shown raw — each maps to a page resource
    // (SourcingIndex.*.resx). An unmapped code, free text or a non-JSON body shows the shared GatewayError text;
    // 403 is AccessDenied, 401 is Unauthorized.
    const ERROR_CODE_KEYS = {
        INVALID_STATE: 'ErrorInvalidState',
        NOT_FOUND: 'ErrorNotFound',
        UNKNOWN_REFERENCE: 'ErrorUnknownReference',
        VALIDATION_FAILED: 'ErrorValidationFailed',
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
    const typeName = (v) => {
        if (typeof v === 'number') return RFX_TYPE_NAMES[v] || String(v);
        return normalizeString(v);
    };
    const statusName = (v) => {
        if (typeof v === 'number') return RFX_STATUS_NAMES[v] || String(v);
        return normalizeString(v);
    };

    const getStatusMap = () => ({
        'Draft': { title: L().StatusDraft || 'Draft', class: 'bg-label-secondary' },
        'Published': { title: L().StatusPublished || 'Published', class: 'bg-label-primary' },
        'Evaluating': { title: L().StatusEvaluating || 'Evaluating', class: 'bg-label-warning' },
        'Awarded': { title: L().StatusAwarded || 'Awarded', class: 'bg-label-success' },
        'Cancelled': { title: L().StatusCancelled || 'Cancelled', class: 'bg-label-danger' },
        'Closed': { title: L().StatusClosed || 'Closed', class: 'bg-label-dark' }
    });
    const renderStatusBadge = (status) => {
        const name = statusName(status);
        const s = getStatusMap()[name] || { title: name || (L().Unknown || ''), class: 'bg-label-primary' };
        return `<span class="badge ${s.class}">${s.title || ''}</span>`;
    };
    const getTypeMap = () => ({
        'RFQ': L().TypeRFQ || 'RFQ',
        'RFP': L().TypeRFP || 'RFP',
        'RFI': L().TypeRFI || 'RFI'
    });
    const renderType = (type) => {
        const name = typeName(type);
        const title = getTypeMap()[name] || name || '';
        return title ? `<span class="badge bg-label-info">${title}</span>` : '';
    };
    const formatDate = (v) => {
        if (!v) return '';
        const d = new Date(v);
        return isNaN(d.getTime()) ? '' : d.toLocaleDateString();
    };

    // Status → repeated `statuses` (MOD-0145 AC-C7; the single `status` stays); RFx type → repeated `types`.
    const filterFields = [
        { id: 'filterStatus', key: 'statuses', kind: 'multi' },
        { id: 'filterType', key: 'types', kind: 'multi' }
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
                        const res = await fetch(`${apiUrl}/api/sourcing/events/bulk`, {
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
            if (id) window.location.href = `/Sourcing/Details/${id}`;
        },
        delete: ({ row }) => {
            if (!row?.rfxId) return;
            window.showConfirm?.(L().AreYouSure, async () => {
                try {
                    const res = await fetch(`${apiUrl}/api/sourcing/events/${encodeURIComponent(row.rfxId)}`, {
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

    const initDataTable = async () => {
        if (!dtTableEl) return;
        if (!apiUrl) { console.error('[Sourcing] window.API.procurement is required.'); return; }

        list = await window.DitenDataTable.createList({
            tableEl: dtTableEl,
            dataMode: 'server',
            bulk: bulkOptions,
            ajax: { url: apiUrl + '/api/sourcing/events', type: 'GET', xhrFields: { withCredentials: true } },
            // BL-452: CSV/Excel = every matching row with the visible columns, filters, search and order.
            export: { mode: 'server', url: apiUrl + '/api/sourcing/events/export', fileName: 'rfx-events' },
            actions: { onRowAction: rowActionHandlers },
            toolbar: {
                addNewText: can('create') ? L().AddNew : '',
                addNewAttr: { href: '/Sourcing/Create' },
                onAddNew: () => { window.location.href = '/Sourcing/Create'; },
                exportColumns: [2, 3, 4, 5, 6],
                colvisColumns: [2, 3, 4, 5, 6]
            },
            filters: { hostId: 'inlineFilterHost', collapseId: 'inlineFilterCollapse', fields: filterFields },
            savedView: {
                moduleKey: 'Procurement',
                pageKey: 'Sourcing',
                saveViewColumnIndexes: [2, 3, 4, 5, 6],
                defaultVisibleColumnIndexes: [2, 3, 4, 5, 6],
                baseOrder: [[2, 'asc']]
            },
            config: {
                columns: [
                    { data: 'rfxId', name: 'control' },
                    { data: 'rfxId', name: 'checkbox' },
                    { data: 'rfxId', name: 'rfxId' },
                    { data: 'type', name: 'type' },
                    { data: 'title', name: 'title' },
                    { data: 'status', name: 'status' },
                    { data: 'closesAt', name: 'closesAt' },
                    { data: 'rfxId', name: 'action' }
                ],
                columnDefs: [
                    { targets: 0, className: 'control', searchable: false, orderable: false, responsivePriority: 2, render: () => '' },
                    { targets: 1, visible: can('bulkDelete'), orderable: false, searchable: false, responsivePriority: 3, className: 'dt-checkboxes-cell cell-fit', render: (data) => `<input type="checkbox" class="dt-checkboxes form-check-input" value="${data}">` },
                    { targets: 2, render: (data) => `<span class="fw-medium text-heading">${data ?? ''}</span>` },
                    {
                        targets: 3,
                        render: (data, type) => type === 'display' ? renderType(data) : typeName(data)
                    },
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
                                    attrs: { 'data-id': full.rfxId, 'title': L().QuickView }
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
        }
    };
})();

document.addEventListener('DOMContentLoaded', () => SourcingList.init());
