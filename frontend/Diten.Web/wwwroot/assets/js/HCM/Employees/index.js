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

    // The server decides both: whether the account column of a later delivery is drawn, and whether companies may be read.
    const showAccount = page?.getAttribute('data-show-account') === 'true';
    const canReadCompanies = () => page?.getAttribute('data-can-read-companies') === 'true';
    // The columns by name: a column is numbered by its place here, with the account column or without it.
    const NAMES = ['control', 'employeeNumber', 'fullName', 'legalEntity', 'organizationUnit', 'position', 'manager', 'startDate',
        ...(showAccount ? ['account'] : []), 'status', 'action'];
    const at = (name) => NAMES.indexOf(name);
    const DATA_COLUMNS = NAMES.slice(1, -1).map((name) => at(name));
    const filterFields = [
        { id: 'filterView', key: 'view', kind: 'single' },
        { id: 'filterStatus', key: 'status', kind: 'multi' },
        // Without the permission the filter is not declared, so a saved view cannot send it either.
        ...(canReadCompanies() ? [{ id: 'filterCompany', key: 'legalEntityId', kind: 'multi' }] : []),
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

    const statusBadge = (value) => {
        const text = U.statusText(value);
        return text ? `<span class="badge ${U.statusClass(value)}">${escapeHtml(text)}</span>` : '';
    };

    const text = (value) => (value === null || value === undefined ? '' : value);
    const render = (display, plain) => (data, type, row) => (type === 'display' ? display(row) : text(plain(row)));

    const showError = (message) => {
        const box = document.getElementById('hcm-registry-error');
        if (!box) return;
        box.textContent = message || '';
        box.classList.toggle('d-none', !message);
    };

    // The companies of the filter come with the list itself: the ones of every row it can show, whatever is filtered.
    let companies;
    let list = null;
    let filledCompanies = '';
    // What the last request was to filter by, and whether it carried it or had to leave it out.
    let appliedCompanies = [];
    let askedByCompany = false;
    let heldBack = false;
    let askedAgain = false;
    const askAgain = () => setTimeout(() => list?.dt.ajax.reload(), 0);
    const showCompanies = (json) => {
        const select = document.getElementById('filterCompany');
        if (!select) return;
        const options = json?.data?.legalEntityOptions;
        companies = Array.isArray(options) ? options : null;
        // Asked again for a company once and still not given it: no filter is drawn, and there is no third try.
        if (heldBack && askedAgain) companies = null;
        select.closest('.filter-chip')?.classList.toggle('d-none', !companies);
        if (!companies) {
            // Their names could not be read: no filter is drawn, and a company a saved view holds is asked for no more.
            filledCompanies = '';
            if (askedByCompany) askAgain();
            return;
        }

        const key = JSON.stringify(companies);
        if (key !== filledCompanies) {
            // A box that had no choices yet takes what the list is filtered by; a filled one keeps what is in it.
            const chosen = filledCompanies ? Array.from(select.selectedOptions).map((option) => option.value) : appliedCompanies;
            filledCompanies = key;
            window.DitenDataTable.fillSelect(select, companies.map((company) => ({ value: company.id, text: company.name })));
            Array.from(select.options).forEach((option) => { option.selected = chosen.includes(option.value); });
            window.jQuery?.(select).trigger('change');
        }
        // The rows of this answer were not filtered by the company the box now shows: they are asked for again.
        if (heldBack) {
            askedAgain = true;
            askAgain();
        } else if (askedByCompany) {
            askedAgain = false;
        }
    };

    // The name opens what the row's action opens.
    // On a phone the status column is folded away, so the status stands under the name.
    const nameCell = (row) => {
        const name = escapeHtml(nameOf(row));
        const shown = opens(row)
            ? `<a href="${escapeHtml(addressOf(row))}">${name}</a>`
            : `<span>${name}</span>`;
        const status = statusBadge(row.status);
        return status ? `${shown}<span class="d-block d-sm-none mt-1" data-narrow-status>${status}</span>` : shown;
    };
    // The detail of a row lists every column, the status among them: the copy under the name leaves it.
    document.addEventListener('show.bs.modal', (event) => {
        event.target.querySelectorAll?.('[data-narrow-status]').forEach((copy) => copy.remove());
    });

    // Each sentence on its own line: the shared ones are not written with a full stop.
    const unitMessage = (...sentences) => {
        const box = document.getElementById('hcm-unit-filter-message');
        const chip = document.getElementById('filterUnit')?.closest('.filter-chip');
        chip?.classList.add('d-none');
        if (!box) return;
        box.textContent = '';
        sentences.forEach((sentence) => {
            const line = document.createElement('span');
            line.className = 'd-block';
            line.textContent = sentence || '';
            box.appendChild(line);
        });
        box.classList.remove('d-none');
    };

    // An empty list of units would say there are none: a list that could not be read says so instead.
    const loadUnits = async ({ fillSelect }) => {
        let status = 0;
        try {
            const response = await fetch(`${endpoint}/organization-units`, { method: 'GET', headers: getAuthHeaders() });
            status = U.statusOf(response);
            const payload = U.parse(await response.text());
            if (!response.ok || !Array.isArray(payload?.data)) throw new Error('units');
            fillSelect(document.getElementById('filterUnit'), payload.data.map((unit) => ({ value: unit.id, text: unit.name })));
        } catch (error) {
            if (status === 403) unitMessage(L().NameForbidden, L().AskManagerForPermission);
            else unitMessage(status === 401 ? U.errorText(status) : L().UnitFilterUnavailable);
        }
    };

    const open = ({ row }) => {
        if (opens(row)) window.location.assign(addressOf(row));
    };

    const columns = NAMES.map((name) => ({ data: name === 'control' || name === 'action' ? 'id' : name, name, defaultContent: '' }));
    const fromService = (name) => render((row) => escapeHtml(U.named(row[name])), (row) => row[name]?.name);

    const columnDefs = [
        { targets: at('control'), className: 'control', searchable: false, orderable: false, responsivePriority: 1, render: () => '' },
        {
            targets: at('employeeNumber'),
            render: render(
                (row) => (row.employeeNumber ? `<span class="fw-medium text-heading" dir="ltr">${escapeHtml(row.employeeNumber)}</span>` : `<span class="text-muted">${escapeHtml(row.status === 'Cancelled' ? '—' : L().NumberOnApproval)}</span>`),
                (row) => row.employeeNumber)
        },
        { targets: at('fullName'), className: 'all', render: render(nameCell, (row) => row.fullName) },
        { targets: at('legalEntity'), orderable: false, searchable: false, render: fromService('legalEntity') },
        { targets: at('organizationUnit'), orderable: false, render: fromService('organizationUnit') },
        { targets: at('position'), orderable: false, render: fromService('position') },
        { targets: at('manager'), orderable: false, render: render((row) => escapeHtml(U.managerName(row.manager, row.position)), (row) => row.manager?.name) },
        { targets: at('startDate'), render: render((row) => escapeHtml(U.formatDate(row.startDate)), (row) => row.startDate) },
        // The account of an employee is read by a later delivery: it has its place and no value.
        ...(showAccount ? [{ targets: at('account'), orderable: false, searchable: false, render: () => '—' }] : []),
        { targets: at('status'), responsivePriority: 3, render: render((row) => statusBadge(row.status), (row) => row.status) },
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

    // jQuery leaves an apostrophe as it is; the search is sent fully encoded. A company whose name cannot be read is not
    // filtered by.
    const prepareRequest = (xhr, settings) => {
        let url = settings.url.replace(/'/g, '%27');
        appliedCompanies = Array.from(url.matchAll(/[?&]legalEntityId=([^&]*)/g), (match) => decodeURIComponent(match[1]));
        heldBack = companies === null && appliedCompanies.length > 0;
        askedByCompany = !heldBack && appliedCompanies.length > 0;
        if (companies === null) url = url.replace(/&legalEntityId=[^&]*/g, '').replace(/\?legalEntityId=[^&]*&?/, '?');
        settings.url = url;
    };

    const listFailed = (xhr) => {
        // The extra request came back with no list: the next one the reader asks for starts again.
        askedAgain = false;
        // The table's request does not say where it ended; a page in place of the list is the sign-in page.
        const signIn = xhr?.status === 200 && /^\s*</.test(xhr.responseText || '');
        showError(U.errorText(signIn ? 401 : xhr?.status || 0, xhr?.responseJSON || U.parse(xhr?.responseText)));
        return false;
    };

    const init = async () => {
        if (!dtTableEl || !U || !window.DitenDataTable) return;
        list = await window.DitenDataTable.createList({
            tableEl: dtTableEl,
            dataMode: 'server',
            ajax: { url: endpoint, type: 'GET', beforeSend: prepareRequest, error: listFailed },
            onResponse: (json) => {
                showError('');
                showCompanies(json);
            },
            actions: { onRowAction: { quickView: open } },
            // Nothing here makes a file of the list; the new-record button needs both keys.
            toolbar: { addNewText: canCreate() ? L().NewEmployee : '', addNewAttr: { href: '/HCM/Employees/Create' }, onAddNew: () => window.location.assign('/HCM/Employees/Create'), exportColumns: DATA_COLUMNS, colvisColumns: DATA_COLUMNS, exportPermitted: false },
            filters: { hostId: 'inlineFilterHost', collapseId: 'inlineFilterCollapse', fields: filterFields, loadOptions: loadUnits },
            // A saved view keeps columns by number, so each set of columns has a name of its own.
            savedView: { moduleKey: 'HCM', pageKey: showAccount ? 'EmployeeListWithAccount' : 'EmployeeList', saveViewColumnIndexes: DATA_COLUMNS, defaultVisibleColumnIndexes: DATA_COLUMNS.filter((index) => NAMES[index] !== 'account'), baseOrder: [[2, 'asc']] },
            config: {
                order: [[2, 'asc']],
                columns: columns,
                columnDefs: columnDefs,
                // Every column but the first and the last can be moved, the employee number too.
                colReorder: { columns: ':gt(0):not(:last-child)' },
                language: { emptyTable: L().EmptyState, zeroRecords: L().FilteredEmptyState, processing: L().LoadingState }
            }
        });
    };

    document.addEventListener('DOMContentLoaded', init);

    return { init: init, _test: { columns, columnDefs, addressOf, nameOf, statusBadge, prepareRequest, loadUnits, showCompanies, listFailed } };
})();
