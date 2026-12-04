/**
 * MOD-0143 Invoice Capture & 3-Way Match - DataTables Index Script
 * Golden Compact aligned (>8 form fields): capture/details use full MVC pages; the lifecycle actions
 * (runThreeWayMatch, resolveMatchException) live on Details, with a per-row Resolve on the queue.
 * Direct-gateway profile: browser reads the exception queue through the Gateway
 * (window.API.procurement + /api/invoice-match).
 * ASSUMPTION-P2P-FE-02 / sahip kararı V-1: the screen's list is the EXCEPTION QUEUE (GET /exceptions); each row is an
 * invoice with an open/resolved exception. Individual invoices are reached via Details (GET /invoices/{id}).
 *
 * WP-PROC-COMMON-01 DL-4 (MOD-0143 DL-5, data_mode: server): the queue is the shared component
 * (DitenDataTable.createList): paging, search, sort and both filters run on the service — the factory sends
 * start/length/search/orderBy/orderDir + the repeated `status` (exception status) and `reasonCodes` filters and reads
 * back { items, total, filteredTotal }; no filter `matches`, the browser never filters a row. CSV/Excel ask the service
 * for EVERY matching exception (/api/invoice-match/exceptions/export, BL-452).
 * Sahip kararları X-4 / Q-1: no Delete row action, no bulk delete, no selection column, no bulk bar — a queue row
 * cannot delete its invoice. Sahip kararı Y-2: the status filter starts on Open (no saved view yet, and after Reset).
 */
'use strict';

const InvoiceMatchList = (function () {
    let list = null;

    const dtTableEl = document.querySelector('.datatables-invoice-match');
    const apiUrl = window.API?.procurement;
    const L = () => window.L10n || {};

    // WP-PROC-COMMON-01 DL-2 (UAS-001, AC-A3): the actions this reader may take, decided on the server from the
    // permission snapshot (Index.cshtml → #invoice-match-page-flags). Absent or unreadable means not allowed:
    // no "+ New", no "resolve" on a queue row. Display only — the service's [HasPermission] stays the authority.
    const pageFlags = (() => {
        try { return JSON.parse(document.getElementById('invoice-match-page-flags')?.textContent || '{}') || {}; }
        catch (e) { return {}; }
    })();
    const can = (flag) => pageFlags[flag] === true;
    const personalizationContext = { moduleKey: 'Procurement', pageKey: 'InvoiceMatch' };

    // Y-2: the queue's default status filter.
    const DEFAULT_STATUS = ['Open'];

    // Enum names — the service answers names (JsonStringEnumConverter); numbers are still read.
    const EXCEPTION_STATUS_NAMES = ['Open', 'Resolved'];
    const EXCEPTION_REASON_NAMES = ['QtyMismatch', 'PriceMismatch', 'AmountMismatch', 'NoReceipt', 'NoPo', 'DuplicateInvoice', 'CurrencyMismatch'];

    // WP-PROC-COMMON-01 DL-1: Procurement error codes are never shown raw — each maps to a page resource
    // (InvoiceMatchIndex.*.resx). An unmapped code, free text or a non-JSON body shows the shared GatewayError text;
    // 403 is AccessDenied, 401 is Unauthorized.
    const ERROR_CODE_KEYS = {
        VALIDATION_FAILED: 'ErrorValidationFailed',
        LINE_AMOUNT_MISMATCH: 'ErrorLineAmountMismatch',
        UNKNOWN_REFERENCE: 'ErrorUnknownReference',
        CURRENCY_MISMATCH: 'ErrorCurrencyMismatch',
        DUPLICATE_INVOICE: 'ErrorDuplicateInvoice',
        INVALID_STATE: 'ErrorInvalidState',
        NOT_FOUND: 'ErrorNotFound',
        SUPPLIER_NOT_TRANSACTABLE: 'ErrorSupplierNotTransactable',
        INVOICE_SELF_RESOLUTION_FORBIDDEN: 'ErrorSelfResolutionForbidden',
        PO_NOT_INVOICEABLE: 'ErrorPoNotInvoiceable'
    };
    const errorText = (value) => {
        const key = ERROR_CODE_KEYS[String(value ?? '').trim()];
        return (key && L()[key]) || L().GatewayError || L().ErrorOccurred || '';
    };
    // MOD-0143 DL-7 (AC-X10, owner decision UU-2): the queue's resolve path reads the body's code BEFORE the status code,
    // like Details — a 403 that carries a mapped code (INVOICE_SELF_RESOLUTION_FORBIDDEN) shows the rule's text; any other
    // 403 is AccessDenied.
    const isMapped = (value) => { const key = ERROR_CODE_KEYS[String(value ?? '').trim()]; return !!(key && L()[key]); };
    const readErrors = async (res) => {
        if (res?.status === 401) return L().Unauthorized || L().ErrorOccurred || '';
        let codes = [];
        try {
            const body = await res.json();
            const errs = body?.errors || body?.Errors;
            const code = body?.error?.code || body?.data?.error?.code;
            codes = Array.isArray(errs) && errs.length ? errs : (code ? [code] : []);
        } catch (e) { }
        if (res?.status === 403) {
            const mapped = codes.filter(isMapped);
            return mapped.length ? [...new Set(mapped.map(errorText))].join(' ') : (L().AccessDenied || L().ErrorOccurred || '');
        }
        if (codes.length) return [...new Set(codes.map(errorText).filter(Boolean))].join(' ');
        return L().GatewayError || L().ErrorOccurred || '';
    };

    // The tenant header (shared helper). The page's one call (resolve) sends a JSON body, so the JSON content type rides along.
    const getAuthHeaders = () =>
        window.DitenDataTable?.getAuthHeaders?.(true) || { 'Content-Type': 'application/json' };

    const normalizeString = (v) => (typeof v === 'string' ? v.trim() : '');
    const statusName = (v) => {
        if (typeof v === 'number') return EXCEPTION_STATUS_NAMES[v] || String(v);
        return normalizeString(v);
    };
    const reasonName = (v) => {
        if (typeof v === 'number') return EXCEPTION_REASON_NAMES[v] || String(v);
        return normalizeString(v);
    };

    const getReasonMap = () => ({
        'QtyMismatch': L().ReasonQtyMismatch || 'QtyMismatch',
        'PriceMismatch': L().ReasonPriceMismatch || 'PriceMismatch',
        'AmountMismatch': L().ReasonAmountMismatch || 'AmountMismatch',
        'NoReceipt': L().ReasonNoReceipt || 'NoReceipt',
        'NoPo': L().ReasonNoPo || 'NoPo',
        'DuplicateInvoice': L().ReasonDuplicateInvoice || 'DuplicateInvoice',
        'CurrencyMismatch': L().ReasonCurrencyMismatch || 'CurrencyMismatch'
    });
    const renderReason = (v) => {
        const name = reasonName(v);
        return getReasonMap()[name] || name || (L().Unknown || '');
    };
    const getStatusMap = () => ({
        'Open': { title: L().ExStatusOpen || 'Open', class: 'bg-label-danger' },
        'Resolved': { title: L().ExStatusResolved || 'Resolved', class: 'bg-label-success' }
    });
    const renderStatusBadge = (status) => {
        const name = statusName(status);
        const s = getStatusMap()[name] || { title: name || (L().Unknown || ''), class: 'bg-label-primary' };
        return `<span class="badge ${s.class}">${s.title || ''}</span>`;
    };

    // The exception status travels as the repeated `status`, the reasons as the repeated `reasonCodes`
    // (MOD-0143 AC-C7, Revizyon 8): the single `reasonCode` stays the contract's one-value filter.
    const filterFields = [
        { id: 'filterStatus', key: 'status', kind: 'multi' },
        { id: 'filterReasonCode', key: 'reasonCodes', kind: 'multi' }
    ];

    // Y-2: a reader without a saved view starts on the Open queue; "Reset" returns to it (not to every status).
    const hasSavedView = async () => {
        try {
            const views = await window.personalizationClient?.getViews?.(personalizationContext.moduleKey, personalizationContext.pageKey);
            const items = Array.isArray(views) ? views : (views?.data || views?.Data || []);
            return Array.isArray(items) && items.length > 0;
        } catch (e) {
            return false;
        }
    };
    const applyDefaultStatus = () => {
        const select = document.getElementById('filterStatus');
        if (!select) return;
        if (window.jQuery) $(select).val(DEFAULT_STATUS).trigger('change');
        else Array.from(select.options).forEach((o) => { o.selected = DEFAULT_STATUS.includes(o.value); });
        document.getElementById('btnFilterApply')?.click();
    };

    const resolveDecisionOptions = () => ({
        'approve': L().DecisionApprove || 'Approve',
        'reject': L().DecisionReject || 'Reject',
        'tolerance-override': L().DecisionToleranceOverride || 'Tolerance override'
    });
    const runResolve = (exceptionId) => {
        if (!exceptionId) return;
        window.showConfirm?.(L().ResolveTitle || L().AreYouSure, async (decision) => {
            if (!decision) return;
            try {
                const res = await fetch(`/InvoiceMatch/resolve/${encodeURIComponent(exceptionId)}`, {
                    method: 'POST',
                    credentials: 'same-origin',
                    headers: getAuthHeaders(),
                    body: JSON.stringify({ decision })
                });
                if (!res.ok) { window.showToast?.(await readErrors(res), 'error'); return; }
                list.reload('ResolveSuccess');
            } catch (error) {
                console.error(error);
                window.showToast?.(L().ErrorOccurred, 'error');
            }
        }, {
            type: 'warning',
            showInput: true,
            inputType: 'select',
            inputOptions: resolveDecisionOptions(),
            inputLabel: L().ResolveDecisionLabel || '',
            inputRequired: true,
            confirmButtonText: L().ActionResolve || L().Save
        });
    };

    // X-4 / Q-1: quick view and (on an Open exception) resolve. No delete.
    const rowActionHandlers = {
        quickView: ({ row }) => {
            if (row?.invoiceId) window.location.href = `/InvoiceMatch/Details/${encodeURIComponent(row.invoiceId)}`;
        },
        resolve: ({ row }) => {
            if (row?.exceptionId) runResolve(row.exceptionId);
        }
    };

    const initDataTable = async () => {
        if (!dtTableEl) return;
        if (!apiUrl) { console.error('[InvoiceMatch] window.API.procurement is required.'); return; }

        const listUrl = apiUrl + '/api/invoice-match/exceptions';
        // Y-2: without a saved view the FIRST request already asks for the Open queue; the page then hands the default to
        // the filter bar (so the chip shows it and every later request carries it) and drops it from the URL.
        const startOnDefault = !(await hasSavedView());

        list = await window.DitenDataTable.createList({
            tableEl: dtTableEl,
            dataMode: 'server',
            ajax: {
                url: startOnDefault ? `${listUrl}?${DEFAULT_STATUS.map((s) => 'status=' + encodeURIComponent(s)).join('&')}` : listUrl,
                type: 'GET',
                xhrFields: { withCredentials: true }
            },
            // BL-452: CSV/Excel = every matching exception with the visible columns, filters, search and order.
            export: { mode: 'server', url: apiUrl + '/api/invoice-match/exceptions/export', fileName: 'invoice-match-exceptions' },
            actions: { onRowAction: rowActionHandlers },
            toolbar: {
                addNewText: can('create') ? L().AddNew : '',
                addNewAttr: { href: '/InvoiceMatch/Create' },
                onAddNew: () => { window.location.href = '/InvoiceMatch/Create'; },
                exportColumns: [1, 2, 3, 4],
                colvisColumns: [1, 2, 3, 4]
            },
            filters: { hostId: 'inlineFilterHost', collapseId: 'inlineFilterCollapse', fields: filterFields },
            savedView: {
                moduleKey: personalizationContext.moduleKey,
                pageKey: personalizationContext.pageKey,
                saveViewColumnIndexes: [1, 2, 3, 4],
                defaultVisibleColumnIndexes: [1, 2, 3, 4],
                baseOrder: [[1, 'asc']]
            },
            config: {
                // No selection column: the reorderable columns start after the control column.
                colReorder: { columns: ':gt(0):not(:last-child)' },
                columns: [
                    { data: 'invoiceId', name: 'control' },
                    { data: 'invoiceId', name: 'invoiceId' },
                    { data: 'poId', name: 'poId' },
                    { data: 'reasonCode', name: 'reasonCode' },
                    { data: 'status', name: 'status' },
                    { data: 'invoiceId', name: 'action' }
                ],
                columnDefs: [
                    { targets: 0, className: 'control', searchable: false, orderable: false, responsivePriority: 2, render: () => '' },
                    { targets: 1, render: (data) => `<span class="fw-medium text-heading">${data ?? ''}</span>` },
                    { targets: 2, render: (data) => data ? `${data}` : '<span class="text-muted">-</span>' },
                    {
                        targets: 3,
                        render: (data, type) => type === 'display' ? renderReason(data) : reasonName(data)
                    },
                    {
                        targets: 4,
                        render: (data, type) => type === 'display' ? renderStatusBadge(data) : (getStatusMap()[statusName(data)]?.title || statusName(data))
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
                                    attrs: { 'data-id': full.invoiceId, 'data-json': rowJson, 'title': L().QuickView }
                                }
                            ];
                            if (statusName(full.status) === 'Open' && full.exceptionId) {
                                actions.push({
                                    key: 'resolve',
                                    className: 'text-warning me-1',
                                    icon: 'bx bx-git-merge',
                                    text: L().ActionResolve,
                                    attrs: { 'data-json': rowJson }
                                });
                            }
                            // DL-2 (AC-A3): resolve only with procurement.invoice-match.resolve-exception (page flags).
                            return window.DitenDataTable.renderActions(can('resolve') ? actions : actions.filter((a) => a.key !== 'resolve'));
                        }
                    }
                ],
                initComplete: function () {
                    // Runs after the factory bound Apply / Reset: the default goes through the same Apply path.
                    if (startOnDefault) {
                        this.api().ajax.url(listUrl);
                        applyDefaultStatus();
                    }
                    document.getElementById('btnFilterReset')?.addEventListener('click', () => setTimeout(applyDefaultStatus, 0));
                }
            }
        });
    };

    return {
        init: function () {
            initDataTable();
        }
    };
})();

document.addEventListener('DOMContentLoaded', () => InvoiceMatchList.init());
