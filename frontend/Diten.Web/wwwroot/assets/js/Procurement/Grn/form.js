'use strict';

// MOD-0142 Receiving (GRN) Create/Edit form init. Shared by Create.cshtml and Edit.cshtml so the views carry no
// inline script. Adds repeatable GrnLine rows (item/sku/level/lot/serials/quantity/uom/stock-status/po-line).
// Quantities are Decimal strings (float YASAK). No hardcoded gateway port in browser JS.
document.addEventListener('DOMContentLoaded', function () {
    // Repeatable GrnLine rows. Names are reindexed contiguously (Lines[0..n]) on every add/remove so the
    // MVC model binder receives a dense list. Both <input> and <select> line controls carry .grn-line-input.
    var body = document.getElementById('grnLinesBody');
    if (!body) return;
    var prefix = body.getAttribute('data-line-prefix') || 'Lines';

    var reindex = function () {
        var rows = body.querySelectorAll('.grn-line-row');
        rows.forEach(function (row, i) {
            row.querySelectorAll('.grn-line-input').forEach(function (input) {
                var field = input.getAttribute('data-line-field');
                input.setAttribute('name', prefix + '[' + i + '].' + field);
                input.setAttribute('id', prefix + '_' + i + '__' + field);
            });
            var removeBtn = row.querySelector('.grn-line-remove');
            if (removeBtn) removeBtn.disabled = rows.length <= 1;
        });
    };

    var addRow = function () {
        var rows = body.querySelectorAll('.grn-line-row');
        var template = rows[rows.length - 1];
        if (!template) return;
        var clone = template.cloneNode(true);
        clone.querySelectorAll('.grn-line-input').forEach(function (input) {
            if (input.tagName === 'SELECT') { input.selectedIndex = 0; }
            else { input.value = ''; input.readOnly = false; }
        });
        body.appendChild(clone);
        reindex();
    };

    document.getElementById('btnAddLine')?.addEventListener('click', addRow);
    body.addEventListener('click', function (e) {
        var btn = e.target.closest('.grn-line-remove');
        if (!btn) return;
        var rows = body.querySelectorAll('.grn-line-row');
        if (rows.length <= 1) return;
        btn.closest('.grn-line-row')?.remove();
        reindex();
    });

    reindex();

    // ── MOD-0142 DL-6 (sahip kararı Y-1, AC-P11): the order-line picker of the Create form ──────────────────────────
    // The order code is typed by hand (Q-4 (b)); its lines come from /Grn/po-lines/{poId} (server proxy, localized
    // errors). A completed line cannot be chosen; a choice fills item / SKU / unit from the order line (read-only).
    // No order code → no picker (the column is hidden and the selects are disabled, so no PoLineId is posted).
    var table = document.getElementById('grnLinesTable');
    var poInput = document.getElementById('PoId');
    if (!table || table.getAttribute('data-po-picker') !== 'true' || !poInput) return;

    var message = document.getElementById('grnPoLinesMessage');
    var text = function (name) { return table.getAttribute('data-text-' + name) || ''; };
    var orderLines = [];

    var showMessage = function (value) {
        if (!message) return;
        message.textContent = value || '';
        message.classList.toggle('d-none', !value);
    };

    var pickers = function () { return body.querySelectorAll('.grn-po-line-picker'); };

    var setColumnVisible = function (visible) {
        table.querySelectorAll('.grn-po-line-col').forEach(function (cell) { cell.classList.toggle('d-none', !visible); });
        pickers().forEach(function (select) { select.disabled = !visible; });
    };

    var optionText = function (line) {
        var parts = [line.poLineId, line.itemId,
            text('ordered') + ' ' + line.orderedQuantity,
            text('remaining') + ' ' + line.remainingQuantity];
        if (line.completed) parts.push(text('completed'));
        return parts.join(' · ');
    };

    var fill = function (select) {
        var keep = select.value;
        while (select.options.length > 1) select.remove(1);
        orderLines.forEach(function (line) {
            var option = document.createElement('option');
            option.value = line.poLineId;
            option.textContent = optionText(line);
            option.disabled = !!line.completed;
            select.appendChild(option);
        });
        var still = orderLines.some(function (l) { return l.poLineId === keep && !l.completed; });
        select.value = still ? keep : '';
        apply(select);
    };

    var field = function (row, name) { return row.querySelector('[data-line-field="' + name + '"]'); };

    var apply = function (select) {
        var row = select.closest('.grn-line-row');
        if (!row) return;
        var line = orderLines.find(function (l) { return l.poLineId === select.value; });
        ['ItemId', 'SkuId', 'UomId'].forEach(function (name) {
            var input = field(row, name);
            if (!input) return;
            var value = line ? (name === 'ItemId' ? line.itemId : name === 'SkuId' ? line.skuId : line.uomId) : null;
            if (value) { input.value = value; input.readOnly = true; }
            else { input.readOnly = false; }
        });
    };

    var load = async function () {
        var poId = (poInput.value || '').trim();
        orderLines = [];
        showMessage('');
        if (!poId) {
            pickers().forEach(fill);
            setColumnVisible(false);
            return;
        }

        setColumnVisible(true);
        try {
            var res = await fetch(table.getAttribute('data-po-lines-url') + encodeURIComponent(poId), {
                credentials: 'same-origin', headers: { 'Accept': 'application/json' }
            });
            var json = await res.json().catch(function () { return null; });
            if (res.ok && json && json.success && json.data) {
                orderLines = json.data.lines || [];
            } else {
                showMessage((json && json.errors && json.errors[0]) || text('load-failed'));
            }
        } catch (e) {
            showMessage(text('load-failed'));
        }
        pickers().forEach(fill);
    };

    body.addEventListener('change', function (e) {
        var select = e.target.closest('.grn-po-line-picker');
        if (select) apply(select);
    });
    document.getElementById('btnAddLine')?.addEventListener('click', function () {
        var all = pickers();
        if (all.length) fill(all[all.length - 1]);
    });
    poInput.addEventListener('change', load);
    if ((poInput.value || '').trim()) load();
});
