/**
 * WP-VW-W3E · the visit evidence settings — W3E-E4R2-FIX-d (U-7, K-STD): the settings tab's CHANGE HISTORY and REP ROSTER,
 * the page's second and third tables.
 *
 * data_mode: server — the CRM pages both (the history newest first; the roster by name, then id). SYNC S1B (CT decision
 * 2026-11-14, step 3): both are the SHARED LIST COMPONENT too — DitenDataTable.createList, each with ITS OWN `root` (the
 * table's card), so a table's toolbar and lookups stay inside its card and never reach the exceptions list's buttons
 * (index.js) or each other's. The factory owns the server wire (start · length · search · draw; no sort: both keep the
 * CRM's order), the answer ({ items, total, filteredTotal } → DataTables) and — the history only — the export (EVERY
 * change, BL-452: the proxy's /policy/history/export; print / PDF read the same CSV).
 * The rep roster has no file export (its cells are the page's rule over the policy + the exception list: a file would need
 * a server twin of that rule — K13), only the column choice. Read only, as before: no selection, no actions, no filter
 * bar, no Save View button — the toolbar is the page length, the search (roster), the Action menu and column visibility.
 *
 * FU-DT-SKELETON-ID — every DtDefaults table removes the FIRST shaped placeholder of the document when it is ready; these
 * tables sit before the exceptions list, so each one removes ITS OWN placeholder when it is built (it is built when its
 * pane is first shown) and the shared rule is left with the exceptions list's own.
 *
 * window.VisitEvidenceSettingsTables.history({ tableEl, root, endpoint, cells, onNames, query }) → { reload(), table, ready }
 *   (WP-VW-W3L: query() → the scope filter { scope, scopeRef } of every read and of the export)
 * window.VisitEvidenceSettingsTables.reps({ tableEl, root, endpoint, cells })              → { reload(), redraw(), table, ready }
 */
'use strict';

window.VisitEvidenceSettingsTables = (function () {
    /** FU-DT-SKELETON-ID — the table's own shaped placeholder goes when the table is built (never another list's). */
    const dropOwnSkeleton = (tableEl) => {
        const card = tableEl && tableEl.closest ? tableEl.closest('.card') : null;
        const own = card ? card.querySelector('[data-table-skeleton]') : null;
        if (own) { own.remove(); }
    };

    /** The table's own scope for the list component: the root the page hands, else the card that holds the table. */
    const rootOf = (o) => o.root || (o.tableEl && o.tableEl.closest ? o.tableEl.closest('.card') : null) || undefined;

    /** The table is measured once it stands (it is built when its pane first shows). */
    const measured = (handle) => {
        try { handle.dt.columns.adjust(); handle.dt.responsive?.recalc?.(); } catch (e) { /* not drawn yet: nothing to measure */ }
        return handle;
    };

    function history(options) {
        const o = options || {};
        const cells = o.cells || {};
        const D = window.DitenDataTable;
        // 0 = the responsive control · date 1 · scope 2 (WP-VW-W3L) · person 3 · field 4 · change 5
        const DATA_COLUMNS = [1, 2, 3, 4, 5];
        // WP-VW-W3L — the history's scope filter rides on every read and on the export (the proxy's ?scope=&scopeRef=)
        const scopeSuffix = () => {
            const query = new URLSearchParams(typeof o.query === 'function' ? o.query() || {} : {}).toString();
            return query ? '?' + query : '';
        };
        const listUrl = () => o.endpoint + '/policy/history' + scopeSuffix();
        // the SAME object the factory keeps: its url follows the scope filter (refreshed with every reload)
        const exportSpec = { mode: 'server', url: o.endpoint + '/policy/history/export' + scopeSuffix(), fileName: 'visit-evidence-policy-history' };
        let url = listUrl();
        let list = null;

        dropOwnSkeleton(o.tableEl);
        const ready = D.createList({
            tableEl: o.tableEl,
            root: rootOf(o),
            dataMode: 'server',
            ajax: { url: url, type: 'GET' },
            onResponse: (json) => { if (typeof o.onNames === 'function') { o.onNames((json && json.data && json.data.displayNames) || {}); } },
            export: exportSpec,
            toolbar: { exportColumns: DATA_COLUMNS, colvisColumns: DATA_COLUMNS },
            // its own page key (no Save View button here): never the exceptions list's stored view, never the roster's
            savedView: { moduleKey: 'CRM', pageKey: 'VisitEvidenceSettingsHistory', saveViewColumnIndexes: DATA_COLUMNS, defaultVisibleColumnIndexes: DATA_COLUMNS, baseOrder: [] },
            config: {
                // the history has no search and no sort of its own (newest first, the CRM's order)
                searching: false,
                ordering: false,
                order: [],
                buttons: window.DtDefaults.exportButtons('', {}, {}, {
                    exportColumns: DATA_COLUMNS,
                    colvisColumns: DATA_COLUMNS,
                    serverExport: (format) => (list ? list.exportToServer(format) : null),
                    controlledCopy: { rows: () => (list ? list.controlledCopyRows() : null), meta: () => ({ filters: [], search: '' }) }
                }),
                columns: [
                    { data: 'at', name: 'control' },
                    { data: 'at', name: 'at' },
                    { data: 'scope', name: 'scope' },
                    { data: 'by', name: 'by' },
                    { data: 'field', name: 'field' },
                    { data: 'newValue', name: 'newValue' }
                ],
                columnDefs: [
                    { targets: 0, className: 'control', searchable: false, responsivePriority: 1, render: () => '' },
                    { targets: 1, className: 've-nowrap all', render: (d, type) => (type === 'display' ? cells.esc(cells.when(d)) : d) },
                    { targets: 2, responsivePriority: 4, render: (d, type, full) => (cells.scope ? cells.scope(full, type) : d) },
                    { targets: 3, responsivePriority: 3, render: (d, type) => (type === 'display' ? cells.person(d) : d) },
                    { targets: 4, responsivePriority: 2, render: (d) => cells.esc(cells.field(d)) },
                    { targets: 5, className: 'all', render: (d, type, full) => (type === 'display' ? cells.change(full) : full.oldValue + ' → ' + full.newValue) }
                ]
            }
        }).then((handle) => { list = handle; return measured(handle); });

        return {
            // the same page again; a changed scope filter is a NEW query (it starts on its first page) and the export follows it
            reload: () => {
                if (!list) { return; }
                const next = listUrl();
                exportSpec.url = o.endpoint + '/policy/history/export' + scopeSuffix();
                if (next !== url) { url = next; list.dt.ajax.url(url).load(); } else { list.dt.ajax.reload(null, false); }
            },
            get table() { return list ? list.dt : null; },
            ready: ready
        };
    }

    function reps(options) {
        const o = options || {};
        const cells = o.cells || {};
        const D = window.DitenDataTable;
        // 0 = the responsive control · rep 1 · scope 2 (WP-VW-W3L) · location 3 · photo 4 · QR 5 · device 6
        const DATA_COLUMNS = [1, 2, 3, 4, 5, 6];
        const FIELDS = ['locationMode', 'photoMode', 'qrMode', 'antiFraudMode'];
        let list = null;

        dropOwnSkeleton(o.tableEl);
        const ready = D.createList({
            tableEl: o.tableEl,
            root: rootOf(o),
            dataMode: 'server',
            ajax: { url: o.endpoint + '/policy/reps/roster', type: 'GET' },
            toolbar: { exportColumns: DATA_COLUMNS, colvisColumns: DATA_COLUMNS, exportPermitted: false },
            // its own page key (no Save View button here): never the exceptions list's stored view, never the history's
            savedView: { moduleKey: 'CRM', pageKey: 'VisitEvidenceSettingsReps', saveViewColumnIndexes: DATA_COLUMNS, defaultVisibleColumnIndexes: DATA_COLUMNS, baseOrder: [] },
            config: {
                // the search box asks the CRM (q: the name or the resource id); the order is the CRM's (name, then id)
                searching: true,
                searchDelay: 300,
                ordering: false,
                order: [],
                // no file of its own (the cells are this page's rule) — the column choice only
                buttons: window.DtDefaults.exportButtons('', {}, {}, {
                    exportColumns: DATA_COLUMNS,
                    colvisColumns: DATA_COLUMNS,
                    exportPermitted: false
                }),
                columns: [{ data: 'resourceId', name: 'control' }, { data: 'displayName', name: 'displayName' }, { data: 'resourceId', name: 'scope' }]
                    .concat(FIELDS.map((f) => ({ data: 'resourceId', name: f }))),
                columnDefs: [
                    { targets: 0, className: 'control', searchable: false, responsivePriority: 1, render: () => '' },
                    { targets: 1, className: 'all', render: (d, type, full) => (type === 'display' ? cells.rep(full) : d) },
                    // WP-VW-W3L — the layers that apply to the rep today (the roster row's chain), by name
                    { targets: 2, responsivePriority: 7, render: (d, type, full) => (cells.scope ? cells.scope(full, type) : '') }
                ].concat(FIELDS.map((f, i) => ({
                    targets: 3 + i,
                    className: cells.isNew && cells.isNew(f) ? 've-col-new' : '',
                    responsivePriority: 2 + i,
                    render: (d, type, full) => cells.value(full, f, type)
                })))
            }
        }).then((handle) => { list = handle; return measured(handle); });

        return {
            reload: () => { if (list) { list.dt.ajax.reload(null, false); } },
            // the policy / the exception list changed: the same page, its cells again (one CRM read, never per rep)
            redraw: () => { if (list) { list.dt.ajax.reload(null, false); } },
            get table() { return list ? list.dt : null; },
            ready: ready
        };
    }

    return { history: history, reps: reps };
})();
