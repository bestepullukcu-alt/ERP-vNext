/**
 * WP-VW-W4 · the potential thresholds — W3E-E4R2-FIX-c (U-5, K-STD): the CHANGE HISTORY, the page's second table.
 *
 * data_mode: server — the CRM pages the append-only history (newest first). SYNC S1B (CT decision 2026-11-14, step 1): the
 * second table is the SHARED LIST COMPONENT too — DitenDataTable.createList with its own `root` (the history pane), so
 * its toolbar and its lookups stay inside that pane and never reach the thresholds list's buttons. The factory owns the
 * server wire (start · length · draw; the history has no search and no sort), the answer ({ items, total, filteredTotal }
 * → DataTables), the export (CSV / Excel = EVERY change, BL-452: the proxy's /history/export) and print / PDF (the same
 * export's CSV). Read only, as before: no selection, no actions, no filter bar, no Save View button — the toolbar is the
 * page length, the Action menu and the column visibility.
 *
 * window.PotentialThresholdsHistory.create({ tableEl, root, endpoint, cells, onNames(displayNames) }) → { reload(), table, ready }
 */
'use strict';

window.PotentialThresholdsHistory = (function () {
    function create(options) {
        const o = options || {};
        const cells = o.cells || {};
        const D = window.DitenDataTable;
        // 0 = the responsive control · date 1 · person 2 · target 3 · field 4 · change 5
        const DATA_COLUMNS = [1, 2, 3, 4, 5];
        let list = null;

        const ready = D.createList({
            tableEl: o.tableEl,
            root: o.root,
            dataMode: 'server',
            ajax: { url: o.endpoint + '/thresholds/history', type: 'GET' },
            onResponse: (json) => { if (typeof o.onNames === 'function') { o.onNames((json && json.data && json.data.displayNames) || {}); } },
            export: { mode: 'server', url: o.endpoint + '/thresholds/history/export', fileName: 'potential-threshold-history' },
            toolbar: { exportColumns: DATA_COLUMNS, colvisColumns: DATA_COLUMNS },
            // its own page key: a saved view (none can be saved from this read-only table) never meets the thresholds list's
            savedView: { moduleKey: 'CRM', pageKey: 'PotentialThresholdsHistory', saveViewColumnIndexes: DATA_COLUMNS, defaultVisibleColumnIndexes: DATA_COLUMNS, baseOrder: [] },
            config: {
                // the history has no search and no sort of its own (newest first, the CRM's order)
                searching: false,
                ordering: false,
                order: [],
                // read only: page length · the Action menu · column visibility — no filter button, no Save View, no Add New
                buttons: window.DtDefaults.exportButtons('', {}, {}, {
                    exportColumns: DATA_COLUMNS,
                    colvisColumns: DATA_COLUMNS,
                    serverExport: (format) => (list ? list.exportToServer(format) : null),
                    controlledCopy: { rows: () => (list ? list.controlledCopyRows() : null), meta: () => ({ filters: [], search: '' }) }
                }),
                // the empty / no-match line is the shared DataTables wording (dt-defaults' _DataTableL10n), as on every list
                columns: [
                    { data: 'at', name: 'control' },
                    { data: 'at', name: 'at' },
                    { data: 'by', name: 'by' },
                    { data: 'productId', name: 'productId' },
                    { data: 'field', name: 'field' },
                    { data: 'newValue', name: 'newValue' }
                ],
                columnDefs: [
                    { targets: 0, className: 'control', searchable: false, responsivePriority: 1, render: () => '' },
                    { targets: 1, className: 'pt-nowrap all', render: (d, type) => (type === 'display' ? cells.esc(cells.when(d)) : d) },
                    { targets: 2, responsivePriority: 4, render: (d, type) => (type === 'display' ? cells.person(d) : d) },
                    { targets: 3, responsivePriority: 3, render: (d, type) => (type === 'display' ? cells.target(d) : d) },
                    { targets: 4, responsivePriority: 2, render: (d, type) => cells.esc(cells.field(d)) },
                    { targets: 5, className: 'all', render: (d, type, full) => (type === 'display' ? cells.change(full.oldValue, full.newValue) : full.oldValue + ' → ' + full.newValue) }
                ]
            }
        }).then((handle) => { list = handle; return handle; });

        return {
            reload: () => { if (list) { list.dt.ajax.reload(null, false); } },
            get table() { return list ? list.dt : null; },
            ready: ready
        };
    }

    return { create: create };
})();
