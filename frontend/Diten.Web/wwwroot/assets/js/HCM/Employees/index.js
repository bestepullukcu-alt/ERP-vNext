/**
 * MOD-0251 Employee list: employees and open requests, paged, searched, sorted and filtered by the service.
 */
'use strict';

window.HcmEmployeeRegistry = (function () {
    const dtTableEl = document.querySelector('.datatables-employees');
    const page = document.getElementById('hcm-employee-registry-page');
    const endpoint = '/HCM/Employees/api';
    const U = window.HcmEmployeeUi;
    const L = () => window.L10n || {};
    const getAuthHeaders = () => window.DitenDataTable?.getAuthHeaders?.() || {};

    // control 0 · number 1 · name 2 · unit 3 · position 4 · manager 5 · start 6 · status 7 · actions 8
    const DATA_COLUMNS = [1, 2, 3, 4, 5, 6, 7];
    const filterFields = [
        { id: 'filterView', key: 'view', kind: 'single' },
        { id: 'filterStatus', key: 'status', kind: 'multi' },
        { id: 'filterUnit', key: 'organizationUnitId', kind: 'multi' }
    ];

    const esc = (value) => String(value ?? '')
        .replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;').replace(/'/g, '&#39;');
    const escapeHtml = esc;

    const canView = () => page?.getAttribute('data-can-view') === 'true';
    const canCreate = () => page?.getAttribute('data-can-create') === 'true';
    // The caller's own draft opens in the form; the service says which rows those are, never whose the others are.
    const editable = (row) => row?.kind === 'request' && row.isOwnDraft === true && canCreate();
    const opens = (row) => !!row?.id && (editable(row) || canView());
    const addressOf = (row) => {
        const base = editable(row) ? '/HCM/Employees/Edit/' : row?.kind === 'request' ? '/HCM/Employees/Requests/' : '/HCM/Employees/Details/';
        return base + encodeURIComponent(row?.id || '');
    };
    const titleOf = (row) => (editable(row) ? L().EditDraft : row?.kind === 'request' ? L().ViewRequest : L().ViewProfile) || '';
    const nameOf = (row) => row?.fullName || (row?.kind === 'request' ? L().UnnamedDraft || '' : '—');

    const STATUS_CLASS = { Draft: 'bg-label-secondary', PendingApproval: 'bg-label-warning', PendingStart: 'bg-label-info', Active: 'bg-label-success', Cancelled: 'bg-label-danger' };
    const statusBadge = (value) => {
        const text = U.statusText(value);
        return text ? `<span class="badge ${STATUS_CLASS[value]}">${escapeHtml(text)}</span>` : '';
    };

    const text = (value) => (value === null || value === undefined ? '' : value);
    const render = (display, plain) => (data, type, row) => (type === 'display' ? display(row) : text(plain(row)));

    const showError = (message) => {
        const box = document.getElementById('hcm-registry-error');
        if (!box) return;
        box.textContent = message || '';
        box.classList.toggle('d-none', !message);
    };

    // The names a directory refused are marked in every row; what is missing is said once, above the table.
    const showMissingPermissions = (json) => {
        const box = document.getElementById('hcm-directory-message');
        if (!box) return;
        const states = json?.data?.directory || {};
        const missing = [['organizationUnit', states.organizationUnits], ['position', states.positions]]
            .filter(([, state]) => state === 'forbidden')
            .map(([kind]) => U.PERMISSIONS[kind]);
        box.textContent = missing.length ? `${L().NameForbidden || ''}: ${missing.join(', ')}` : '';
        box.classList.toggle('d-none', !missing.length);
    };

    // The name opens what the row's action opens.
    const nameCell = (row) => {
        const name = escapeHtml(nameOf(row));
        return opens(row)
            ? `<a href="${escapeHtml(addressOf(row))}" class="text-break">${name}</a>`
            : `<span class="text-break">${name}</span>`;
    };

    const unitMessage = (message) => {
        const box = document.getElementById('hcm-unit-filter-message');
        const chip = document.getElementById('filterUnit')?.closest('.filter-chip');
        chip?.classList.add('d-none');
        if (!box) return;
        box.textContent = message || '';
        box.classList.remove('d-none');
    };

    // An empty list of units would say there are none: a list that could not be read says so instead.
    const loadUnits = async ({ fillSelect }) => {
        let status = 0;
        try {
            const response = await fetch(`${endpoint}/organization-units`, { method: 'GET', headers: getAuthHeaders() });
            status = response.status;
            const payload = U.parse(await response.text());
            if (!response.ok || !Array.isArray(payload?.data)) throw new Error('units');
            fillSelect(document.getElementById('filterUnit'), payload.data.map((unit) => ({ value: unit.id, text: unit.name })));
        } catch (error) {
            unitMessage(status === 403 ? L().UnitFilterForbidden : L().UnitFilterUnavailable);
        }
    };

    const open = ({ row }) => {
        if (opens(row)) window.location.assign(addressOf(row));
    };

    const columns = [
        { data: 'id', name: 'control' },
        { data: 'employeeNumber', name: 'employeeNumber' },
        { data: 'fullName', name: 'fullName' },
        { data: 'organizationUnit', name: 'organizationUnit' },
        { data: 'position', name: 'position' },
        { data: 'manager', name: 'manager' },
        { data: 'startDate', name: 'startDate' },
        { data: 'status', name: 'status' },
        { data: 'id', name: 'action' }
    ];

    const columnDefs = [
        { targets: 0, className: 'control', searchable: false, orderable: false, responsivePriority: 1, render: () => '' },
        {
            targets: 1,
            render: render(
                (row) => (row.employeeNumber ? `<span class="fw-medium text-heading">${escapeHtml(row.employeeNumber)}</span>` : `<span class="text-muted">${escapeHtml(L().NumberOnApproval)}</span>`),
                (row) => row.employeeNumber)
        },
        { targets: 2, className: 'all', render: render(nameCell, (row) => row.fullName) },
        { targets: 3, orderable: false, render: render((row) => escapeHtml(U.named(row.organizationUnit)), (row) => row.organizationUnit?.name) },
        { targets: 4, orderable: false, render: render((row) => escapeHtml(U.named(row.position)), (row) => row.position?.name) },
        { targets: 5, orderable: false, render: render((row) => escapeHtml(U.managerName(row.manager)), (row) => row.manager?.name) },
        { targets: 6, render: render((row) => escapeHtml(U.formatDate(row.startDate)), (row) => row.startDate) },
        { targets: 7, className: 'all', render: render((row) => statusBadge(row.status), (row) => row.status) },
        {
            targets: -1,
            title: L().Actions,
            searchable: false,
            orderable: false,
            className: 'cell-fit all',
            render: (data, type, row) => (opens(row)
                ? window.DitenDataTable.renderActions([
                    { key: 'quickView', className: 'js-quick-view', icon: 'bx bx-show', attrs: { 'data-id': row.id, title: titleOf(row), 'aria-label': titleOf(row) } }
                ])
                : '')
        }
    ];

    // jQuery leaves an apostrophe as it is; the search is sent fully encoded.
    const encodeApostrophe = (xhr, settings) => {
        settings.url = settings.url.replace(/'/g, '%27');
    };

    const listFailed = (xhr) => {
        showError(U.errorText(xhr?.status || 0, xhr?.responseJSON || U.parse(xhr?.responseText)));
        return false;
    };

    const init = async () => {
        if (!dtTableEl || !U || !window.DitenDataTable) return;
        await window.DitenDataTable.createList({
            tableEl: dtTableEl,
            dataMode: 'server',
            ajax: { url: endpoint, type: 'GET', beforeSend: encodeApostrophe, error: listFailed },
            onResponse: (json) => {
                showError('');
                showMissingPermissions(json);
            },
            actions: { onRowAction: { quickView: open } },
            // Nothing here makes a file of the list; the new-record button needs both keys.
            toolbar: { addNewText: canCreate() ? L().NewEmployee : '', onAddNew: () => window.location.assign('/HCM/Employees/Create'), exportColumns: DATA_COLUMNS, colvisColumns: DATA_COLUMNS, exportPermitted: false },
            filters: { hostId: 'inlineFilterHost', collapseId: 'inlineFilterCollapse', fields: filterFields, loadOptions: loadUnits },
            savedView: { moduleKey: 'HCM', pageKey: 'Employees', saveViewColumnIndexes: DATA_COLUMNS, defaultVisibleColumnIndexes: DATA_COLUMNS, baseOrder: [[2, 'asc']] },
            config: {
                order: [[2, 'asc']],
                columns: columns,
                columnDefs: columnDefs,
                language: { emptyTable: L().EmptyState, zeroRecords: L().FilteredEmptyState, processing: L().LoadingState }
            }
        });
    };

    document.addEventListener('DOMContentLoaded', init);

    return { init: init, _test: { columns, columnDefs, addressOf, nameOf, statusBadge, encodeApostrophe, loadUnits, listFailed } };
})();
