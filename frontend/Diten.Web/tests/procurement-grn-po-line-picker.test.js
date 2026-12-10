// MOD-0142 DL-6 (sahip kararı Y-1, AC-P11): the Grn Create form's order-line picker. Measured on the PRODUCTION script
// (wwwroot/assets/js/Procurement/Grn/form.js) mounted in jsdom over the form's markup shape: no order code → no picker;
// an order code lists the order's lines (item, ordered, remaining), a completed line cannot be chosen, a choice fills
// item / SKU / unit read-only; a refusal shows the server's localized text (never a raw code), a broken answer the
// "could not be loaded" text.
const fs = require('fs');
const path = require('path');

const root = path.resolve(__dirname, '..');
const script = fs.readFileSync(path.join(root, 'wwwroot/assets/js/Procurement/Grn/form.js'), 'utf8');
const flush = () => new Promise((resolve) => setTimeout(resolve, 0));

const LINES = [
    { poLineId: '1', itemId: 'ITEM-A', skuId: 'SKU-A', uomId: 'BOX', orderedQuantity: '10', receivedQuantity: '10', remainingQuantity: '0', completed: true },
    { poLineId: '2', itemId: 'ITEM-B', skuId: 'SKU-B', uomId: 'EA', orderedQuantity: '5', receivedQuantity: '2', remainingQuantity: '3', completed: false }
];

function respond(status, body) {
    return {
        ok: status >= 200 && status < 300,
        status,
        json: async () => {
            if (typeof body === 'string') throw new SyntaxError('Unexpected token');
            return body;
        }
    };
}

function row() {
    return `<tr class="grn-line-row">
        <td><input class="grn-line-input" data-line-field="ItemId" /></td>
        <td><input class="grn-line-input" data-line-field="SkuId" /></td>
        <td><input class="grn-line-input" data-line-field="Quantity" /></td>
        <td><input class="grn-line-input" data-line-field="UomId" /></td>
        <td class="grn-po-line-col d-none"><select class="grn-line-input grn-po-line-picker" data-line-field="PoLineId" disabled><option value="">TXT:Placeholder</option></select></td>
        <td><button type="button" class="grn-line-remove"></button></td>
    </tr>`;
}

async function mount(poId, answer) {
    document.body.innerHTML = `
        <input id="PoId" value="${poId}" />
        <div id="grnPoLinesMessage" class="d-none"></div>
        <button id="btnAddLine" type="button"></button>
        <table id="grnLinesTable" data-po-picker="true" data-po-lines-url="/Grn/po-lines/"
               data-text-ordered="TXT:Ordered" data-text-remaining="TXT:Remaining" data-text-completed="TXT:Completed"
               data-text-load-failed="TXT:LoadFailed">
            <thead><tr><th class="grn-po-line-col d-none">TXT:PoLine</th></tr></thead>
            <tbody id="grnLinesBody" data-line-prefix="Lines">${row()}</tbody>
        </table>`;
    const fetchMock = vi.fn(async () => answer);
    vi.stubGlobal('fetch', fetchMock);
    new Function(script)();
    document.dispatchEvent(new Event('DOMContentLoaded'));
    for (let i = 0; i < 4; i++) await flush();
    return fetchMock;
}

const picker = () => document.querySelector('.grn-po-line-picker');
const field = (name) => document.querySelector(`[data-line-field="${name}"]`);
const message = () => document.getElementById('grnPoLinesMessage');

describe('Grn Create — order-line picker (MOD-0142 DL-6)', () => {
    it('without an order code there is no picker and nothing is fetched', async () => {
        const fetchMock = await mount('', respond(200, { success: true, data: { lines: LINES } }));

        expect(fetchMock).not.toHaveBeenCalled();
        expect(picker().disabled).toBe(true);
        expect(picker().closest('td').classList.contains('d-none')).toBe(true);
        expect(document.querySelector('th.grn-po-line-col').classList.contains('d-none')).toBe(true);
    });

    it('lists the order lines with item, ordered and remaining; a completed line cannot be chosen', async () => {
        const fetchMock = await mount('PO-1', respond(200, { success: true, data: { poId: 'PO-1', lines: LINES } }));

        expect(fetchMock.mock.calls[0][0]).toBe('/Grn/po-lines/PO-1');
        expect(picker().disabled).toBe(false);
        expect(picker().closest('td').classList.contains('d-none')).toBe(false);
        const options = Array.from(picker().options).slice(1);
        expect(options.map((o) => o.value)).toEqual(['1', '2']);
        expect(options[0].disabled).toBe(true);
        expect(options[0].textContent).toContain('TXT:Completed');
        expect(options[1].disabled).toBe(false);
        expect(options[1].textContent).toBe('2 · ITEM-B · TXT:Ordered 5 · TXT:Remaining 3');
        expect(message().classList.contains('d-none')).toBe(true);
    });

    it('choosing a line fills item, SKU and unit from the order line and locks them', async () => {
        await mount('PO-1', respond(200, { success: true, data: { lines: LINES } }));

        picker().value = '2';
        picker().dispatchEvent(new Event('change', { bubbles: true }));

        expect([field('ItemId').value, field('SkuId').value, field('UomId').value]).toEqual(['ITEM-B', 'SKU-B', 'EA']);
        expect([field('ItemId').readOnly, field('SkuId').readOnly, field('UomId').readOnly]).toEqual([true, true, true]);

        picker().value = '';
        picker().dispatchEvent(new Event('change', { bubbles: true }));
        expect(field('ItemId').readOnly).toBe(false);
    });

    it('a refusal shows the localized text from the server, never a raw code', async () => {
        await mount('PO-X', respond(404, { success: false, errors: ['TXT:PoLinePickerNotFound'] }));

        expect(message().classList.contains('d-none')).toBe(false);
        expect(message().textContent).toBe('TXT:PoLinePickerNotFound');
        expect(picker().options.length).toBe(1);
    });

    it('a non-JSON or failed answer shows the "could not be loaded" text', async () => {
        await mount('PO-X', respond(502, 'upstream exploded'));

        expect(message().textContent).toBe('TXT:LoadFailed');
    });

    it('clearing the order code hides the picker again and clears the choice', async () => {
        await mount('PO-1', respond(200, { success: true, data: { lines: LINES } }));
        picker().value = '2';

        const po = document.getElementById('PoId');
        po.value = '';
        po.dispatchEvent(new Event('change'));
        for (let i = 0; i < 4; i++) await flush();

        expect(picker().disabled).toBe(true);
        expect(picker().value).toBe('');
        expect(picker().closest('td').classList.contains('d-none')).toBe(true);
    });
});
