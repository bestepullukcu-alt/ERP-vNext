/**
 * WP-MDM-COMP-UI §NE 4 — MDM competitor products · the records list on the Golden Compact LIST STANDARD.
 *
 * The list component (DitenDataTable.createList, SERVER mode) owns the table, the inline filter, Save View, the column
 * chooser, the skeleton, the toolbar and the server wire (start / length / search / orderBy / orderDir + the filters →
 * the same-origin MVC proxy → MDM). The file is MDM's server export (THE FILE IS THE SCREEN). This file keeps only the
 * register's own business: the lookups the filter and the cells need, the cell renderers, and the two reads a drawn page
 * asks for — the CRM report usage of the rows on screen (at most 100, "—" without the key) and the names of the people
 * on screen (by id, 10 an ask: CompetitorCore.loadPeople — never the directory).
 *
 * The "Proposals" tab is drawn by competitor-pages.js (its "proposals" mode); the rules live in competitor-core.js.
 * Same-origin MVC proxy only — the MdmService port never appears in browser code.
 */
'use strict';

const CompetitorProductsList = (function () {
    const host = document.getElementById('cp-list');
    const tableEl = document.getElementById('dt-competitorproducts');
    const C = window.CompetitorCore;
    const L = window.L10n || {};
    const attr = (name) => (host && host.getAttribute ? host.getAttribute(name) : null) || '';
    const flag = (name) => attr(`data-${name}`) === 'true';
    const base = attr('data-api-base') || '/MasterDataManagement/CompetitorProducts/api';
    const pageBase = attr('data-base') || '/MasterDataManagement/CompetitorProducts';
    const perms = { manage: flag('can-manage'), products: flag('can-read-products'), usage: flag('can-read-usage'), people: flag('can-read-people') };
    const lang = String((document.documentElement && document.documentElement.lang) || 'tr').toLowerCase().split('-')[0];
    // The data columns, in the order _DataTable.cshtml declares them (0 = control, 10 = actions). The usage column (7) is a
    // CRM count of the rows on screen — not in the file and not sortable.
    const DATA_COLUMNS = [1, 2, 3, 4, 5, 6, 7, 8, 9];
    const EXPORT_COLUMNS = [1, 2, 3, 4, 5, 6, 8, 9];
    const USAGE_MAX = 100;

    const state = { products: [], markets: [], reimbursement: [], people: {}, usage: {} };
    let list = null;

    const esc = (v) => String(v == null ? '' : v).replace(/[&<>"']/g, (c) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));
    const fmt = C.fmt;

    const getAuthHeaders = () => ({ 'X-Requested-With': 'XMLHttpRequest', Accept: 'application/json' });
    async function api(path) {
        try {
            const res = await fetch(base + path, { credentials: 'same-origin', headers: getAuthHeaders() });
            const text = await res.text();
            let json = null;
            try { json = text ? JSON.parse(text) : null; } catch (e) { json = null; }
            return { ok: res.ok, status: res.status, data: json ? (json.data !== undefined ? json.data : json.Data) : null };
        } catch (e) {
            return { ok: false, status: 0, data: null };
        }
    }
    const items = (d) => (Array.isArray(d) ? d : (d && Array.isArray(d.items) ? d.items : []));

    // ── words ────────────────────────────────────────────────────────────────────────────────────────────────────
    let regionNames = null;
    try { regionNames = new Intl.DisplayNames([lang], { type: 'region' }); } catch (e) { regionNames = null; }
    const regionName = (code) => (regionNames ? regionNames.of(code) : null);
    const countryName = (code) => {
        let name = null;
        try { name = regionName(code); } catch (e) { name = null; }
        if (name && name !== code) { return name; }
        const m = state.markets.find((x) => x.code === code);
        return (m && m.name) || code || '';
    };
    const date = (v) => { if (!v) { return ''; } const d = new Date(v); return isNaN(d.getTime()) ? '' : d.toLocaleDateString(lang, { day: '2-digit', month: '2-digit', year: 'numeric' }); };
    const statusLabel = (s) => L[`Status_${s}`] || s || '';
    const formLabel = (c) => (c ? L[`Form_${String(c).replace(/-/g, '_')}`] || c : '');
    const productName = (id) => { const p = state.products.find((x) => x.id === id); return p ? (p.globalProductName || p.canonicalCode) : (L.UnknownProduct || '—'); };
    const initials = (n) => String(n || '').split(/\s+/).filter(Boolean).map((z) => z[0]).join('').slice(0, 2).toUpperCase();

    // ── lookups (before the first draw: the cells name our products) ─────────────────────────────────────────────
    const PRODUCT_PAGE = 100;
    async function loadProducts() {
        if (!perms.products) { return; }
        const all = [];
        for (let page = 1; page <= 50; page++) {
            const r = await api(`/products?pageSize=${PRODUCT_PAGE}&pageNumber=${page}`);
            if (!r.ok) { break; }
            const got = items(r.data);
            got.forEach((p) => { if (p && !all.some((x) => x.id === p.id)) { all.push(p); } });
            const total = Number(r.data && r.data.totalCount);
            if (got.length < PRODUCT_PAGE || (total > 0 && all.length >= total)) { break; }
        }
        state.products = all;
    }

    async function loadLookups() {
        await Promise.all([
            loadProducts(),
            api('/reference-data/market/values').then((r) => {
                state.markets = r.ok ? C.referenceOptions(r.data, lang).map((o) => ({ code: o.code, name: o.label })) : [];
            }),
            api('/reference-data/mdm-reimbursement-status/values').then((r) => {
                state.reimbursement = r.ok ? C.referenceOptions(r.data, lang) : [];
            })
        ]);
    }

    // The filter's option lists — from their sources, never from the rows on screen (§0/7: an unpriced list still offers
    // every country of the market set).
    const countryFilterOptions = () => C.countryOptions(state.markets, regionName);
    const loadFilterOptions = async ({ fillSelect }) => {
        const products = state.products
            .map((p) => ({ value: p.id, text: p.globalProductName || p.canonicalCode }))
            .sort((a, b) => a.text.localeCompare(b.text, lang));
        fillSelect(document.getElementById('filterProduct'), products, { showAllText: '' });
        fillSelect(document.getElementById('filterMarket'), countryFilterOptions(), { showAllText: '' });
        fillSelect(document.getElementById('filterReimbursement'), state.reimbursement.map((x) => ({ value: x.code, text: x.label })), { showAllText: '' });
    };

    // ── cells ────────────────────────────────────────────────────────────────────────────────────────────────────
    const nameCell = (data, type, r) => `<div class="d-flex align-items-center gap-2"><span class="avatar avatar-sm"><span class="avatar-initial rounded-circle bg-label-primary">${esc(initials(r.name))}</span></span>`
        + `<div><a class="fw-medium text-heading" href="${esc(`${pageBase}/${r.id}`)}">${esc(r.name)}</a>`
        + ((r.aliases || []).length ? `<small class="d-block text-muted">${esc(L.Aka || '')} ${esc(r.aliases.join(', '))}</small>` : '') + '</div></div>';
    const formCell = (data, type, r) => `${esc(formLabel(r.formCode))} <strong>${esc(r.strength || '')}</strong>`;
    const oursCell = (ids) => (ids || []).map((id) => `<span class="badge bg-label-primary me-1">${esc(productName(id))}</span>`).join('') || '—';
    const countriesCell = (prices) => {
        const rows = prices || [];
        const priced = rows.filter((c) => c.boxPrice !== null && c.boxPrice !== undefined).length;
        return `<div class="d-flex flex-wrap gap-1">${rows.map((c) => `<span class="badge ${c.boxPrice === null || c.boxPrice === undefined ? 'bg-label-secondary' : 'bg-label-info'}" title="${esc(countryName(c.marketCode))}">${esc(c.marketCode)}</span>`).join('')}</div>`
            + `<small class="text-muted">${esc(fmt(L.PricedText || '{0}/{1}', priced, rows.length))}</small>`;
    };
    const usageText = (id) => {
        if (!perms.usage) { return '—'; }
        const u = state.usage[id];
        return u === undefined ? '…' : C.countText(u ? u.reportCount : 0);
    };
    const usageCell = (id) => (perms.usage
        ? `<span class="fw-medium" data-cp-usage="${esc(id)}">${esc(usageText(id))}</span>`
        : `<span class="text-muted" title="${esc(L.UsageNoAccess || '')}">—</span>`);
    const statusCell = (s) => `<span class="badge bg-label-${C.statusTone(s)}">${esc(statusLabel(s))}</span>`;
    const lastCell = (data, type, r) => {
        const last = (r.changeLog || [])[0];
        const by = r.updatedBy || r.createdBy;
        return `<div data-cp-person="${esc(by || '')}">${esc(C.personName(by, state.people, L))}</div><small class="text-muted">${esc(date(last ? last.at : (r.updatedAt || r.createdAt)))}</small>`;
    };
    // The row menu: the quick view (the list component dispatches `data-row-action`), the record's page, and edit when
    // the record offers it (CompetitorCore.recordActions: status × mdm.competitor-products.manage).
    const rowActionPresentation = {
        details: { key: 'quickView', className: 'js-quick-view', icon: 'bx bx-show' }
    };
    const actionsCell = (data, type, r) => {
        const id = esc(r.id);
        const quick = rowActionPresentation.details;
        const menu = [
            `<a href="javascript:void(0);" class="dropdown-item ${quick.className}" data-row-action="${quick.key}" data-id="${id}"><i class="${quick.icon} me-2"></i>${esc(L.QuickView || L.ViewDetails || '')}</a>`,
            `<a class="dropdown-item" href="${esc(`${pageBase}/${r.id}`)}"><i class="bx bx-detail me-2"></i>${esc(L.ViewDetails || '')}</a>`
        ];
        if (C.recordActions(r, perms).indexOf('edit') > -1) {
            menu.push(`<a class="dropdown-item" href="${esc(`${pageBase}/${r.id}/Edit`)}"><i class="bx bx-edit me-2"></i>${esc(L.EditButton || '')}</a>`);
        }
        return `<div class="dropdown" data-id="${id}"><button type="button" class="btn btn-sm btn-icon" data-bs-toggle="dropdown" aria-label="${esc(L.Actions || '')}"><i class="bx bx-dots-vertical-rounded"></i></button><div class="dropdown-menu dropdown-menu-end">${menu.join('')}</div></div>`;
    };

    // ── the quick view: the row as the list read it; nothing is fetched or changed here ─────────────────────────────
    const setText = (elementId, value) => {
        const element = document.getElementById(elementId);
        if (element) { element.textContent = value === null || value === undefined || value === '' ? '—' : String(value); }
    };
    const populatePreview = (r) => {
        if (!r) { return; }
        const last = (r.changeLog || [])[0];
        const prices = r.countryPrices || [];
        const priced = prices.filter((c) => c.boxPrice !== null && c.boxPrice !== undefined).length;
        setText('oc-title', r.name);
        setText('oc-subtitle', (r.aliases || []).length ? `${L.Aka || ''} ${r.aliases.join(', ')}` : r.company);
        setText('oc-company', r.company);
        setText('oc-ingredient', (r.activeIngredients || []).join(' + '));
        setText('oc-form', [formLabel(r.formCode), r.strength].filter(Boolean).join(' '));
        setText('oc-ours', (r.competesWithGlobalProductIds || []).map(productName).join(', '));
        setText('oc-countries', prices.length ? `${prices.map((c) => c.marketCode).join(', ')} · ${fmt(L.PricedText || '{0}/{1}', priced, prices.length)}` : '');
        setText('oc-status', statusLabel(r.status));
        setText('oc-last', `${C.personName(r.updatedBy || r.createdBy, state.people, L)} · ${date(last ? last.at : (r.updatedAt || r.createdAt))}`);
        const link = document.getElementById('oc-open-details');
        if (link) { link.setAttribute('href', `${pageBase}/${encodeURIComponent(r.id)}`); }
    };
    // A quick view opened from the responsive row modal is the same row action — the list component delegates both;
    // this only keeps a plain click on the item from following its void link.
    document.addEventListener('click', (event) => {
        const trigger = event.target && event.target.closest ? event.target.closest('.js-quick-view') : null;
        if (trigger && trigger.getAttribute('href') === 'javascript:void(0);') { event.preventDefault(); }
    });

    // ── after a draw: the usage counts and the names of the rows on screen ──────────────────────────────────────────
    async function enrich(rows) {
        const jobs = [];
        if (perms.usage) {
            const ids = rows.map((r) => r.id).filter(Boolean).slice(0, USAGE_MAX);
            if (ids.length) {
                jobs.push(api(`/usage?months=3&competitorIds=${encodeURIComponent(ids.join(','))}`).then((r) => {
                    ids.forEach((id) => { state.usage[id] = r.ok ? (C.usageOf(r.data, id) || null) : null; });
                }));
            }
        }
        if (perms.people) {
            // only the person a row SHOWS (its last change: updatedBy, else createdBy)
            jobs.push(C.loadPeople(C.peopleIdsIn(rows.map((r) => ({ by: r.updatedBy || r.createdBy }))), state.people, api));
        }
        await Promise.all(jobs);
        if (!tableEl || !tableEl.querySelectorAll) { return; }
        tableEl.querySelectorAll('[data-cp-usage]').forEach((node) => { node.textContent = usageText(node.getAttribute('data-cp-usage')); });
        tableEl.querySelectorAll('[data-cp-person]').forEach((node) => { node.textContent = C.personName(node.getAttribute('data-cp-person'), state.people, L); });
    }

    const onResponse = (json) => {
        const data = json && (json.data !== undefined ? json.data : json.Data);
        void enrich(items(data));
    };

    const showError = () => {
        const box = document.getElementById('cp-list-alert');
        if (box) { box.textContent = L.ActionFailed || ''; box.classList.remove('d-none'); }
    };
    const onListError = function (xhr) {
        const status = Number(xhr && xhr.status) || 0;
        if (status === 401) {
            if (!this || !this._retried) { window.DtDefaults?.handleUnauthorized?.(this); }
            return;
        }
        if (xhr && xhr.statusText === 'abort') { return; }
        showError();
    };

    // The createList options of the register — one place, so the wire, the file and the saved-view keys are measurable.
    const buildListOptions = () => ({
        tableEl,
        dataMode: 'server',
        ajax: { url: `${base}/records`, type: 'GET', headers: getAuthHeaders(), error: onListError },
        onResponse,
        quickView: { offcanvasId: 'offcanvasDetailsPreview', populate: populatePreview, actionKey: rowActionPresentation.details.key },
        // THE FILE IS THE SCREEN: CSV / Excel ask MDM for every matching row (read key; the visible columns, filters, search, order).
        export: { mode: 'server', url: `${base}/records/export`, fileName: 'competitor-products' },
        toolbar: {
            addNewText: perms.manage ? (L.NewButton || '') : '',
            onAddNew: () => { window.location.href = `${pageBase}/Create`; },
            exportColumns: EXPORT_COLUMNS,
            colvisColumns: DATA_COLUMNS,
            exportPermitted: true
        },
        filters: {
            hostId: 'inlineFilterHost',
            collapseId: 'inlineFilterCollapse',
            applyBtn: 'btnFilterApply',
            resetBtn: 'btnFilterReset',
            loadOptions: loadFilterOptions,
            fields: [
                { id: 'filterProduct', key: 'productId', kind: 'single' },
                { id: 'filterCompany', key: 'company', kind: 'single' },
                { id: 'filterIngredient', key: 'ingredient', kind: 'single' },
                { id: 'filterMarket', key: 'market', kind: 'single' },
                { id: 'filterReimbursement', key: 'reimbursement', kind: 'single' },
                { id: 'filterStatus', key: 'status', kind: 'single' }
            ]
        },
        savedView: {
            moduleKey: 'MasterData',
            pageKey: 'CompetitorProducts',
            saveViewColumnIndexes: DATA_COLUMNS,
            defaultVisibleColumnIndexes: DATA_COLUMNS,
            baseOrder: [[1, 'asc']]
        },
        config: {
            pageLength: 25,
            colReorder: { columns: ':gt(0):not(:last-child)' },
            language: { emptyTable: L.EmptyTitle, zeroRecords: L.NoResults, processing: L.Loading, searchPlaceholder: L.SearchPlaceholder },
            // `data` names are MDM's orderBy whitelist (name, company, status, updatedAt) and the export's column keys.
            columns: [
                { data: 'id', name: 'control' },
                { data: 'name', name: 'name' },
                { data: 'company', name: 'company' },
                { data: 'activeIngredients', name: 'activeIngredients' },
                { data: 'formCode', name: 'formCode' },
                { data: 'competesWithGlobalProductIds', name: 'competesWithGlobalProductIds' },
                { data: 'countryPrices', name: 'countryPrices' },
                { data: null, name: 'usage' },
                { data: 'status', name: 'status' },
                { data: 'updatedAt', name: 'updatedAt' },
                { data: null, name: 'action' }
            ],
            columnDefs: [
                { targets: 0, className: 'control', searchable: false, orderable: false, responsivePriority: 2, render: () => '' },
                { targets: 1, render: nameCell },
                { targets: 2, render: (data) => esc(data) },
                { targets: 3, orderable: false, render: (data) => esc((data || []).join(' + ')) },
                { targets: 4, orderable: false, render: formCell },
                { targets: 5, orderable: false, render: oursCell },
                { targets: 6, orderable: false, render: countriesCell },
                { targets: 7, orderable: false, searchable: false, render: (data, type, r) => usageCell(r.id) },
                { targets: 8, render: statusCell },
                { targets: 9, render: lastCell },
                { targets: -1, searchable: false, orderable: false, className: 'cell-fit all text-end pe-3', render: actionsCell }
            ]
        }
    });

    const init = async () => {
        if (!host || !tableEl || !window.DitenDataTable || !window.DitenDataTable.createList) { return; }
        await loadLookups();
        list = await window.DitenDataTable.createList(buildListOptions());
        // a table laid out while its tab was hidden is re-measured when the tab shows
        document.addEventListener('diten:tab-change', (event) => {
            if (!event.detail || event.detail.key !== 'records') { return; }
            try { list?.dt?.columns?.adjust?.(); list?.dt?.responsive?.recalc?.(); } catch (e) { /* not drawn yet */ }
        });
    };

    return { init, buildListOptions, loadFilterOptions, countryFilterOptions, state, enrich };
})();

if (typeof module === 'object' && module.exports) { module.exports = CompetitorProductsList; }
document.addEventListener('DOMContentLoaded', () => { CompetitorProductsList.init(); });
