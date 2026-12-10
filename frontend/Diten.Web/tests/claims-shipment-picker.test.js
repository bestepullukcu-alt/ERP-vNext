// WP-0187-PICK-01 (CCC-1, CCC-15 S-4, CCC-16): MOD-0187 Claims — the shipment UUID text boxes of the create panel and the
// list filter became "search and pick" Select2 pickers over GET /SupplyChain/Claims/api/eligible-shipments. Measured on the
// PRODUCTION script (wwwroot/assets/js/SupplyChain/Claims/index.js), mounted in jsdom with the page's real ids, as in
// claims-create-opens-on-page-company.test.js. A jQuery double records the configuration the page hands to select2; its
// transport is driven the way select2 drives it, and a pick is a real option + change event (what select2 does on select).
const fs = require('fs');
const path = require('path');

const root = path.resolve(__dirname, '..');
const script = fs.readFileSync(path.join(root, 'wwwroot/assets/js/SupplyChain/Claims/index.js'), 'utf8');
const flush = () => new Promise((resolve) => setTimeout(resolve, 0));
const settle = async () => { for (let i = 0; i < 6; i++) await flush(); };

const FIRST = '11111111-0000-4000-8000-000000000001';
const PAGE = '22222222-0000-4000-8000-000000000002';
const THIRD = '33333333-0000-4000-8000-000000000003';
const SHIP_A = 'aaaaaaaa-0000-4000-8000-00000000000a';
const SHIP_B = 'bbbbbbbb-0000-4000-8000-00000000000b';
const CARRIER = 'cccccccc-0000-4000-8000-00000000000c';
const ENTITIES = [
    { legalEntityId: FIRST, displayName: 'AZERBAIJAN RO' },
    { legalEntityId: PAGE, displayName: 'GMG' },
    { legalEntityId: THIRD, displayName: 'DITEN TR' }
];
const L10N = {
    NotProvided: 'n/a', OldRecord: 'Old record', NameNotFound: 'Not found', NameUnavailable: 'Name unavailable',
    ShipmentStatusDelivered: 'Delivered', ShipmentStatusPlanned: 'Planned', ShipmentStatusInTransit: 'In transit',
    PickerSearching: 'Searching…', PickerNoResults: 'No matching shipment.', PickerUnavailable: 'The list could not be loaded.',
    ShipmentId: 'Shipment ID', ErrForbidden: 'forbidden'
};

// WP-0187-BRD-01: Save also needs a chosen reason and currency (CCC-41).
const REFERENCE_LISTS = {
    reasons: { state: 'ok', items: [{ code: 'TRANSIT_DAMAGE', label: 'Damaged in transit' }] },
    currencies: { state: 'ok', items: [{ code: 'EUR', label: 'Euro' }] }
};
const chooseReasonAndCurrency = () => ['claimReasonCode', 'claimCurrency'].forEach((id) => {
    const select = document.getElementById(id);
    select.value = select.options[1].value;
    select.dispatchEvent(new Event('change'));
});

let pickers;
let closes;
const installJQuery = () => {
    pickers = new Map();
    closes = [];
    const jq = (target) => {
        const element = typeof target === 'string' ? document.querySelector(target) : target;
        return {
            hasClass: () => false,
            data: () => '',
            stop: () => {},
            // a string is a method call (select2('close')), not a configuration
            select2: (config) => { if (typeof config === 'string') closes.push(`${element?.id}:${config}`); else if (element?.id) pickers.set(element.id, config); },
            on: (type, fn) => element?.addEventListener(type, fn),
            trigger: (type) => element?.dispatchEvent(new Event(type))
        };
    };
    jq.fn = { select2: true };
    window.jQuery = jq;
};

/** Drives a picker's transport like select2 does; resolves with what reached success / failure. */
const search = async (id, params) => {
    const seen = { success: [], failure: 0 };
    const config = pickers.get(id);
    config.ajax.transport({ data: params }, (data) => seen.success.push(data), () => { seen.failure += 1; });
    await settle();
    return seen;
};

/** A pick: select2 adds the chosen option and fires change. */
const pick = (id, value, text = 'row') => {
    const select = document.getElementById(id);
    select.replaceChildren();
    const option = document.createElement('option');
    option.value = value; option.textContent = text; option.selected = true;
    select.appendChild(option);
    select.dispatchEvent(new Event('change'));
};

let routes;
let calls;
async function mount(permissions = { canCreate: true }) {
    document.body.innerHTML = `
        <script id="claims-permissions" type="application/json">${JSON.stringify(permissions)}</script>
        <form id="filterForm">
            <select id="filterLegalEntity"></select>
            <select id="filterStatus"><option value="">all</option><option value="Open">Open</option></select>
            <select id="filterShipmentId" data-placeholder="pick"></select>
            <button type="button" id="btnFilterApply">Apply</button>
            <button type="reset" id="btnFilterReset">Reset</button>
        </form>
        <button type="button" class="add-new">Add</button>
        <table class="datatables-claims"></table>
        <div class="offcanvas" id="offcanvasCreateEdit">
            <div id="formClaimAlert" class="d-none"></div>
            <form id="formClaim">
                <select id="formLegalEntity"></select>
                <select id="claimShipmentId" data-placeholder="pick"></select>
                <div id="claimShipmentResolved" class="d-none"><bdi id="claimShipmentNumber"></bdi><span id="claimShipmentStatus"></span></div>
                <div id="claimIneligibleNote" class="d-none"></div>
                <input type="checkbox" id="claimLinkCarrier" disabled />
                <select id="claimReasonCode"><option value="">reason</option></select><input id="claimClaimedAmount" />
                <select id="claimCurrency"><option value="">currency</option></select>
                <div id="claimEvidenceList"></div>
                <button type="button" id="btnSaveClaim" disabled>Save</button>
            </form>
        </div>`;
    window.L10n = { ...L10N };
    window.DtDefaults = { create: (options) => options, exportButtons: () => [], showError: vi.fn(), updateVisualState: () => {} };
    window.showToast = vi.fn();
    const offcanvasState = { shown: 0, hidden: 0 };
    vi.stubGlobal('bootstrap', {
        Offcanvas: { getOrCreateInstance: () => ({ show: () => { offcanvasState.shown += 1; }, hide: () => { offcanvasState.hidden += 1; } }) },
        Collapse: { getOrCreateInstance: () => ({ toggle: () => {} }) }
    });
    let tableOptions = null;
    vi.stubGlobal('DataTable', function (_el, options) {
        tableOptions = options;
        const api = {
            on: () => {}, ajax: { reload: () => {} }, search: () => '', order: () => [[1, 'desc']], draw: () => {},
            column: () => ({ visible: () => true }), columns: { adjust: () => {} }
        };
        options.initComplete.call({ api: () => api });
        return api;
    });
    installJQuery();
    calls = [];
    routes = [];
    vi.stubGlobal('fetch', vi.fn((url) => {
        const text = String(url);
        calls.push(text);
        if (text.startsWith('/SupplyChain/api/legal-entities')) return Promise.resolve({ ok: true, status: 200, json: async () => ENTITIES });
        // WP-0187-BRD-01: the reason and currency Reference Data lists the panel reads when it opens.
        if (text.startsWith('/SupplyChain/Claims/api/create-options')) return ok(REFERENCE_LISTS);
        const route = routes.find((r) => r.match(text));
        if (route) return route.answer(text);
        return Promise.resolve({ ok: true, status: 200, json: async () => ({ items: [], total: 0 }), headers: { get: () => '' } });
    }));
    const starts = [];
    const add = document.addEventListener;
    document.addEventListener = (type, fn, options) => (type === 'DOMContentLoaded' ? starts.push(fn) : add.call(document, type, fn, options));
    try { new Function(`${script}\n;return ClaimsList;`)(); } finally { document.addEventListener = add; }
    starts.forEach((start) => start());
    await settle();
    return { offcanvasState, tableOptions: () => tableOptions };
}

const ok = (body) => Promise.resolve({ ok: true, status: 200, json: async () => body, headers: { get: () => '' } });
const shipmentAnswer = (status, number = 'SHP-1', carrierId = CARRIER) => ok({ shipmentNumber: number, status, carrierId });
const applyFilterCompany = (id) => {
    document.getElementById('filterLegalEntity').value = id;
    document.getElementById('btnFilterApply').click();
};
const openCreate = () => document.querySelector('.add-new').click();
const query = (url) => new URL(url, 'http://x').searchParams;

describe('WP-0187-PICK-01 — Claims shipment pickers', () => {
    afterEach(() => {
        vi.unstubAllGlobals();
        delete window.DtDefaults; delete window.jQuery; delete window.L10n; delete window.showToast;
        document.body.innerHTML = '';
    });

    it('(a) the create picker searches in the panel company (formLegalEntity), not the filter company', async () => {
        await mount();
        applyFilterCompany(PAGE);
        openCreate();
        document.getElementById('formLegalEntity').value = THIRD;
        await search('claimShipmentId', { term: '0042', page: 2 });
        const url = calls.filter((c) => c.includes('/eligible-shipments')).at(-1);
        expect(url.startsWith('/SupplyChain/Claims/api/eligible-shipments?')).toBe(true);
        const q = query(url);
        expect(q.get('legalEntityId')).toBe(THIRD);
        expect(q.get('page')).toBe('2');
        expect(q.get('search')).toBe('0042');
        expect(q.has('any')).toBe(false);
    });

    it('(b) a pick resolves the shipment in the panel company; number, status and carrier fill; an ineligible status keeps Save shut', async () => {
        await mount();
        applyFilterCompany(PAGE);
        openCreate();
        await settle();
        chooseReasonAndCurrency();
        routes.push({ match: (u) => u.includes(`/shipments/${SHIP_A}`), answer: () => shipmentAnswer('Delivered') });
        pick('claimShipmentId', SHIP_A);
        await settle();
        const resolve = calls.find((c) => c.includes(`/SupplyChain/Claims/api/shipments/${SHIP_A}`));
        expect(resolve).toBeDefined();
        expect(query(resolve).get('legalEntityId')).toBe(PAGE);
        expect(document.getElementById('claimShipmentNumber').textContent).toBe('SHP-1');
        expect(document.getElementById('claimShipmentStatus').textContent).toBe('Delivered');
        expect(document.getElementById('claimShipmentResolved').classList.contains('d-none')).toBe(false);
        expect(document.getElementById('claimLinkCarrier').disabled).toBe(false);
        expect(document.getElementById('btnSaveClaim').disabled).toBe(false);

        routes.push({ match: (u) => u.includes(`/shipments/${SHIP_B}`), answer: () => shipmentAnswer('Planned', 'SHP-2', null) });
        pick('claimShipmentId', SHIP_B);
        await settle();
        expect(document.getElementById('claimShipmentNumber').textContent).toBe('SHP-2');
        expect(document.getElementById('claimIneligibleNote').classList.contains('d-none')).toBe(false);
        expect(document.getElementById('btnSaveClaim').disabled).toBe(true);
        expect(document.getElementById('claimLinkCarrier').disabled).toBe(true);
    });

    it('(c) the late answer of a previous pick never fills the panel', async () => {
        await mount();
        openCreate();
        let releaseA;
        routes.push({ match: (u) => u.includes(`/shipments/${SHIP_A}`), answer: () => new Promise((resolve) => { releaseA = () => resolve(shipmentAnswer('Delivered', 'SHP-OLD')); }) });
        routes.push({ match: (u) => u.includes(`/shipments/${SHIP_B}`), answer: () => shipmentAnswer('Planned', 'SHP-NEW') });
        pick('claimShipmentId', SHIP_A);
        await settle();
        pick('claimShipmentId', SHIP_B);
        await settle();
        releaseA();
        await settle();
        expect(document.getElementById('claimShipmentNumber').textContent).toBe('SHP-NEW');
        expect(document.getElementById('btnSaveClaim').disabled).toBe(true);

        // Clearing the pick removes the shipment from the DOM, with no warning.
        pick('claimShipmentId', '');
        await settle();
        expect(document.getElementById('claimShipmentNumber').textContent).toBe('');
        expect(document.getElementById('claimShipmentResolved').classList.contains('d-none')).toBe(true);
        expect(document.getElementById('formClaimAlert').classList.contains('d-none')).toBe(true);
    });

    it('(d) changing the panel company clears the pick and the resolved shipment', async () => {
        await mount();
        openCreate();
        routes.push({ match: (u) => u.includes(`/shipments/${SHIP_A}`), answer: () => shipmentAnswer('Delivered') });
        pick('claimShipmentId', SHIP_A);
        await settle();
        expect(document.getElementById('claimShipmentNumber').textContent).toBe('SHP-1');
        const panelCompany = document.getElementById('formLegalEntity');
        panelCompany.value = THIRD;
        panelCompany.dispatchEvent(new Event('change'));
        await settle();
        expect(document.getElementById('claimShipmentId').value).toBe('');
        expect(document.getElementById('claimShipmentNumber').textContent).toBe('');
        expect(document.getElementById('btnSaveClaim').disabled).toBe(true);
    });

    it('(e) a row reads number · customer · status · date; never a GUID; non-UUID rows dropped; customer text per state', async () => {
        await mount();
        openCreate();
        routes.push({
            match: (u) => u.includes('/eligible-shipments'),
            answer: () => ok({
                items: [
                    { id: SHIP_A, number: 'SHP-1', date: '2026-12-02T08:00:00Z', status: 'Delivered', customer: { state: 'resolved', name: 'Acme', code: 'C-1' } },
                    { id: SHIP_B, number: null, date: null, status: 'InTransit', customer: { state: 'oldRecord' } },
                    { id: FIRST, number: 'SHP-3', date: null, status: 'Delivered', customer: { state: 'notFound' } },
                    { id: PAGE, number: 'SHP-4', date: null, status: 'Delivered', customer: { state: 'unavailable' } },
                    { id: THIRD, number: 'SHP-5', date: null, status: 'Delivered', customer: null },
                    { id: 'not-a-uuid', number: 'SHP-X', date: null, status: 'Delivered', customer: null }
                ],
                hasMore: true
            })
        });
        const seen = await search('claimShipmentId', { page: 1 });
        const result = pickers.get('claimShipmentId').ajax.processResults(seen.success[0]);
        expect(result.pagination.more).toBe(true);
        expect(result.results.map((r) => r.id)).toEqual([SHIP_A, SHIP_B, FIRST, PAGE, THIRD]);
        const texts = result.results.map((r) => r.text);
        expect(texts[0].startsWith('SHP-1 · C-1 · Acme · Delivered · ')).toBe(true);
        expect(texts[1]).toBe('n/a · Old record · In transit');
        expect(texts[2]).toBe('SHP-3 · Not found · Delivered');
        expect(texts[3]).toBe('SHP-4 · Name unavailable · Delivered');
        expect(texts[4]).toBe('SHP-5 · Delivered');
        texts.forEach((text) => expect(text).not.toMatch(/[0-9a-f]{8}-[0-9a-f]{4}-/i));
        expect(pickers.get('claimShipmentId').language.noResults()).toBe('No matching shipment.');
    });

    it('(f) a new panel opens empty on the page company and its picker searches there', async () => {
        await mount();
        applyFilterCompany(PAGE);
        openCreate();
        routes.push({ match: (u) => u.includes(`/shipments/${SHIP_A}`), answer: () => shipmentAnswer('Delivered') });
        pick('claimShipmentId', SHIP_A);
        await settle();
        openCreate();
        await settle();
        expect(document.getElementById('claimShipmentId').value).toBe('');
        expect(document.getElementById('formLegalEntity').value).toBe(PAGE);
        expect(document.getElementById('claimShipmentNumber').textContent).toBe('');
        await search('claimShipmentId', { page: 1 });
        expect(query(calls.filter((c) => c.includes('/eligible-shipments')).at(-1)).get('legalEntityId')).toBe(PAGE);
    });

    it('(g) a 403 on the resolve closes the panel and shuts the Add buttons', async () => {
        const { offcanvasState } = await mount();
        openCreate();
        routes.push({
            match: (u) => u.includes(`/shipments/${SHIP_A}`),
            answer: () => Promise.resolve({ ok: false, status: 403, json: async () => ({ error: { code: 'FORBIDDEN' } }), headers: { get: () => '' } })
        });
        pick('claimShipmentId', SHIP_A);
        await settle();
        expect(offcanvasState.hidden).toBeGreaterThan(0);
        expect(document.querySelector('.add-new').disabled).toBe(true);
        expect(window.showToast).toHaveBeenCalled();
    });

    it('(h) the filter picker searches every status in the filter company; Apply sends the pick; Reset clears it', async () => {
        const { tableOptions } = await mount();
        applyFilterCompany(PAGE);
        await search('filterShipmentId', { term: 'X', page: 1 });
        const url = calls.filter((c) => c.includes('/eligible-shipments')).at(-1);
        expect(query(url).get('any')).toBe('true');
        expect(query(url).get('legalEntityId')).toBe(PAGE);

        document.getElementById('filterLegalEntity').value = PAGE;
        pick('filterShipmentId', SHIP_A, 'SHP-1 · Acme');
        document.getElementById('btnFilterApply').click();
        tableOptions().ajax({}, () => {});
        await settle();
        const list = calls.filter((c) => c.startsWith('/SupplyChain/Claims/api?')).at(-1);
        expect(query(list).get('shipmentId')).toBe(SHIP_A);
        expect([...query(list).keys()].sort()).toEqual(['legalEntityId', 'shipmentId']);

        document.getElementById('btnFilterReset').click();
        await settle();
        expect(document.getElementById('filterShipmentId').value).toBe('');
        tableOptions().ajax({}, () => {});
        await settle();
        expect(query(calls.filter((c) => c.startsWith('/SupplyChain/Claims/api')).at(-1)).has('shipmentId')).toBe(false);
    });

    it('changing the filter company clears the filter pick', async () => {
        await mount();
        pick('filterShipmentId', SHIP_A, 'SHP-1');
        const filterCompany = document.getElementById('filterLegalEntity');
        filterCompany.value = THIRD;
        filterCompany.dispatchEvent(new Event('change'));
        expect(document.getElementById('filterShipmentId').value).toBe('');
    });

    // ── WP-0187-BRD-01 §2.8 (CCC-108): PICK-01 live tour 01 findings B-1 and G-1 ─────────────────────────────────────

    it('T-B1 the filter picker searches in the company chosen in the filter now, before Apply', async () => {
        await mount();
        applyFilterCompany(PAGE);
        document.getElementById('filterLegalEntity').value = THIRD; // chosen, Apply not pressed
        await search('filterShipmentId', { term: 'X', page: 1 });
        const url = calls.filter((c) => c.includes('/eligible-shipments')).at(-1);
        expect(query(url).get('any')).toBe('true');
        expect(query(url).get('legalEntityId')).toBe(THIRD);

        // no company in the filter select → the applied page company
        document.getElementById('filterLegalEntity').value = '';
        await search('filterShipmentId', { page: 1 });
        expect(query(calls.filter((c) => c.includes('/eligible-shipments')).at(-1)).get('legalEntityId')).toBe(PAGE);
    });

    it('T-B1b the create picker still searches in the panel company, whatever the filter holds', async () => {
        await mount();
        applyFilterCompany(PAGE);
        document.getElementById('filterLegalEntity').value = THIRD;
        openCreate();
        document.getElementById('formLegalEntity').value = FIRST;
        await search('claimShipmentId', { page: 1 });
        const url = calls.filter((c) => c.includes('/eligible-shipments')).at(-1);
        expect(query(url).get('legalEntityId')).toBe(FIRST);
        expect(query(url).has('any')).toBe(false);
    });

    /** Bootstrap's offcanvas closes on an Escape keydown that bubbles to the panel element; this stands in for it. */
    const bootstrapEscape = () => {
        const panelHides = { count: 0 };
        document.getElementById('offcanvasCreateEdit').addEventListener('keydown', (event) => { if (event.key === 'Escape') panelHides.count += 1; });
        return panelHides;
    };
    /** Select2 puts its search box in the dropdown, inside the panel (dropdownParent); the key starts there. */
    const escapeFromList = () => {
        const searchBox = document.createElement('input');
        document.getElementById('offcanvasCreateEdit').appendChild(searchBox);
        const event = new KeyboardEvent('keydown', { key: 'Escape', bubbles: true, cancelable: true });
        searchBox.dispatchEvent(event);
        return event;
    };

    it('T-G1 Escape on an open picker list closes the list only; the panel stays open and focus stays on the picker', async () => {
        await mount();
        openCreate();
        const panelHides = bootstrapEscape();
        const select = document.getElementById('claimShipmentId');
        select.dispatchEvent(new Event('select2:open'));
        const event = escapeFromList();
        expect(panelHides.count).toBe(0);
        expect(event.defaultPrevented).toBe(true);
        expect(closes).toEqual(['claimShipmentId:close']);
        expect(document.activeElement).toBe(select);

        // the filter picker the same way: its list closes, the key goes no further
        const filter = document.getElementById('filterShipmentId');
        filter.dispatchEvent(new Event('select2:open'));
        const beyond = vi.fn();
        document.body.addEventListener('keydown', beyond);
        filter.dispatchEvent(new KeyboardEvent('keydown', { key: 'Escape', bubbles: true, cancelable: true }));
        expect(closes).toEqual(['claimShipmentId:close', 'filterShipmentId:close']);
        expect(beyond).not.toHaveBeenCalled();
    });

    it('T-G1b Escape with the list closed reaches the panel and closes it', async () => {
        await mount();
        openCreate();
        const panelHides = bootstrapEscape();
        const select = document.getElementById('claimShipmentId');
        escapeFromList();
        expect(panelHides.count).toBe(1);

        // a list that was opened and then closed by Select2 itself no longer holds the key
        select.dispatchEvent(new Event('select2:open'));
        select.dispatchEvent(new Event('select2:close'));
        escapeFromList();
        expect(panelHides.count).toBe(2);
        expect(closes).toEqual([]);

        // the second Escape after a list close closes the panel
        select.dispatchEvent(new Event('select2:open'));
        escapeFromList();
        expect(panelHides.count).toBe(2);
        escapeFromList();
        expect(panelHides.count).toBe(3);
    });
});
