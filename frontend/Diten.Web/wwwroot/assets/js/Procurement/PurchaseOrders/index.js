/**
 * MOD-0141 Purchase Order - DataTables Index Script
 * Golden Compact aligned (>8 form fields): create/details use full MVC pages; approve lifecycle action on Details.
 * Direct-gateway profile: browser reads/deletes through the Gateway (window.API.procurement + /api/purchase-orders).
 * Money is rendered as the raw Decimal string (float YASAK — never parseFloat).
 *
 * WP-PROC-COMMON-01 DL-4 (MOD-0141 DL-5, data_mode: server): the list is the shared component
 * (DitenDataTable.createList): paging, search, sort and the filters run on the service — the factory sends
 * start/length/search/orderBy/orderDir + the repeated `statuses` filter and reads back { items, total, filteredTotal }.
 * No filter `matches`: the browser never filters a row. CSV/Excel ask the service for EVERY matching row
 * (/api/purchase-orders/export, BL-452).
 * Total Amount is decimal TEXT on the service — not a service sort key (orderable: false; orderBy=totalAmount is a 400).
 */
'use strict';

const PurchaseOrdersList = (function () {
    let list = null;

    const dtTableEl = document.querySelector('.datatables-purchase-orders');
    const apiUrl = window.API?.procurement;
    const L = () => window.L10n || {};

    // WP-PROC-COMMON-01 DL-2 (UAS-001, AC-A3): the actions this reader may take, decided on the server from the
    // permission snapshot (Index.cshtml → #purchase-orders-page-flags). Absent or unreadable means not allowed:
    // no "+ New", no Delete, no selection column (bulk delete). Display only — the service's [HasPermission] stays the authority.
    const pageFlags = (() => {
        try { return JSON.parse(document.getElementById('purchase-orders-page-flags')?.textContent || '{}') || {}; }
        catch (e) { return {}; }
    })();
    const can = (flag) => pageFlags[flag] === true;

    // Contract PoStatus — the service answers names (JsonStringEnumConverter); numbers are still read.
    const PO_STATUS_NAMES = ['Draft', 'Approved', 'PartiallyReceived', 'Received', 'Closed', 'Cancelled'];

    // WP-PROC-COMMON-01 DL-1: Procurement error codes are never shown raw — each maps to a page resource
    // (PurchaseOrdersIndex.*.resx). An unmapped code, free text or a non-JSON body shows the shared GatewayError text;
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
    const statusName = (v) => {
        if (typeof v === 'number') return PO_STATUS_NAMES[v] || String(v);
        return normalizeString(v);
    };

    const getStatusMap = () => ({
        'Draft': { title: L().StatusDraft || 'Draft', class: 'bg-label-secondary' },
        'Approved': { title: L().StatusApproved || 'Approved', class: 'bg-label-success' },
        'PartiallyReceived': { title: L().StatusPartiallyReceived || 'Partially Received', class: 'bg-label-warning' },
        'Received': { title: L().StatusReceived || 'Received', class: 'bg-label-primary' },
        'Closed': { title: L().StatusClosed || 'Closed', class: 'bg-label-dark' },
        'Cancelled': { title: L().StatusCancelled || 'Cancelled', class: 'bg-label-danger' }
    });
    const renderStatusBadge = (status) => {
        const name = statusName(status);
        const s = getStatusMap()[name] || { title: name || (L().Unknown || ''), class: 'bg-label-primary' };
        return `<span class="badge ${s.class}">${s.title || ''}</span>`;
    };
    // Money is a Decimal string from the contract — never coerce to float; escape and render as-is.
    const escapeHtml = (v) => String(v ?? '').replace(/[&<>"']/g, (c) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));
    const renderMoney = (v) => v == null || v === '' ? '-' : `<span class="fw-medium">${escapeHtml(v)}</span>`;

    // The status filter travels as the repeated `statuses` parameter (MOD-0141 AC-C7): the single `status` stays the
    // contract's one-value filter.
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
                        const res = await fetch(`${apiUrl}/api/purchase-orders/bulk`, {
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
            if (id) window.location.href = `/PurchaseOrders/Details/${id}`;
        },
        delete: ({ row }) => {
            if (!row?.poId) return;
            window.showConfirm?.(L().AreYouSure, async () => {
                try {
                    const res = await fetch(`${apiUrl}/api/purchase-orders/${encodeURIComponent(row.poId)}`, {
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
            }, { entityName: row.poId, type: 'danger', confirmButtonText: L().Delete });
        }
    };

    const initDataTable = async () => {
        if (!dtTableEl) return;
        if (!apiUrl) { console.error('[PurchaseOrders] window.API.procurement is required.'); return; }

        list = await window.DitenDataTable.createList({
            tableEl: dtTableEl,
            dataMode: 'server',
            bulk: bulkOptions,
            ajax: { url: apiUrl + '/api/purchase-orders', type: 'GET', xhrFields: { withCredentials: true } },
            // BL-452: CSV/Excel = every matching row with the visible columns, filters, search and order.
            export: { mode: 'server', url: apiUrl + '/api/purchase-orders/export', fileName: 'purchase-orders' },
            actions: { onRowAction: rowActionHandlers },
            toolbar: {
                addNewText: can('create') ? L().AddNew : '',
                addNewAttr: { href: '/PurchaseOrders/Create' },
                onAddNew: () => { window.location.href = '/PurchaseOrders/Create'; },
                exportColumns: [2, 3, 4, 5, 6],
                colvisColumns: [2, 3, 4, 5, 6]
            },
            filters: { hostId: 'inlineFilterHost', collapseId: 'inlineFilterCollapse', fields: filterFields },
            savedView: {
                moduleKey: 'Procurement',
                pageKey: 'PurchaseOrders',
                saveViewColumnIndexes: [2, 3, 4, 5, 6],
                defaultVisibleColumnIndexes: [2, 3, 4, 5, 6],
                baseOrder: [[2, 'asc']]
            },
            config: {
                columns: [
                    { data: 'poId', name: 'control' },
                    { data: 'poId', name: 'checkbox' },
                    { data: 'poId', name: 'poId' },
                    { data: 'supplierId', name: 'supplierId' },
                    { data: 'status', name: 'status' },
                    { data: 'totalAmount', name: 'totalAmount' },
                    { data: 'currency', name: 'currency' },
                    { data: 'poId', name: 'action' }
                ],
                columnDefs: [
                    { targets: 0, className: 'control', searchable: false, orderable: false, responsivePriority: 2, render: () => '' },
                    { targets: 1, visible: can('bulkDelete'), orderable: false, searchable: false, responsivePriority: 3, className: 'dt-checkboxes-cell cell-fit', render: (data) => `<input type="checkbox" class="dt-checkboxes form-check-input" value="${data}">` },
                    { targets: 2, render: (data) => `<span class="fw-medium text-heading">${data ?? ''}</span>` },
                    { targets: 3, render: (data) => escapeHtml(data ?? '') },
                    {
                        targets: 4,
                        render: (data, type) => type === 'display' ? renderStatusBadge(data) : (getStatusMap()[statusName(data)]?.title || statusName(data))
                    },
                    // Decimal text — not a service sort key (orderBy=totalAmount is a 400).
                    {
                        targets: 5,
                        className: 'text-end',
                        searchable: false,
                        orderable: false,
                        render: (data, type) => type === 'display' ? renderMoney(data) : (data || '')
                    },
                    { targets: 6, render: (data) => escapeHtml(data ?? '') },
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
                                    attrs: { 'data-id': full.poId, 'title': L().QuickView }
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

document.addEventListener('DOMContentLoaded', () => PurchaseOrdersList.init());
