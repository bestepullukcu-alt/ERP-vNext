// WP-0187-BRD-01 §5.2 (CCC-4, CCC-8, CCC-41, CCC-42): MOD-0187 Claims — the "New claim" reason and currency are chosen from
// Reference Data lists read through GET /SupplyChain/Claims/api/create-options. Measured on the PRODUCTION script
// (wwwroot/assets/js/SupplyChain/Claims/index.js), mounted in jsdom with the page's real ids, as in
// claims-create-opens-on-page-company.test.js and claims-shipment-picker.test.js.
const fs = require('fs');
const path = require('path');

const root = path.resolve(__dirname, '..');
const script = fs.readFileSync(path.join(root, 'wwwroot/assets/js/SupplyChain/Claims/index.js'), 'utf8');
const flush = () => new Promise((resolve) => setTimeout(resolve, 0));
const settle = async () => { for (let i = 0; i < 6; i++) await flush(); };

const FIRST = '11111111-0000-4000-8000-000000000001';
const PAGE = '22222222-0000-4000-8000-000000000002';
const SHIP_A = 'aaaaaaaa-0000-4000-8000-00000000000a';
const ENTITIES = [
    { legalEntityId: FIRST, displayName: 'AZERBAIJAN RO' },
    { legalEntityId: PAGE, displayName: 'GMG' }
];
const OK_LISTS = {
    reasons: { state: 'ok', items: [{ code: 'TRANSIT_DAMAGE', label: 'Taşıma sırasında hasar' }, { code: 'OTHER', label: 'Diğer' }] },
    currencies: { state: 'ok', items: [{ code: 'EUR', label: 'Euro' }, { code: 'TRY', label: 'Turkish Lira' }] }
};

let calls;
let posts;
let optionsAnswers;
async function mount() {
    document.body.innerHTML = `
        <script id="claims-permissions" type="application/json">${JSON.stringify({ canCreate: true })}</script>
        <form id="filterForm">
            <select id="filterLegalEntity"></select>
            <select id="filterStatus"><option value="">all</option></select>
            <select id="filterShipmentId"></select>
            <button type="button" id="btnFilterApply">Apply</button>
        </form>
        <button type="button" class="add-new">Add</button>
        <table class="datatables-claims"></table>
        <div class="offcanvas" id="offcanvasCreateEdit">
            <div id="formClaimAlert" class="d-none"></div>
            <form id="formClaim">
                <select id="formLegalEntity"></select>
                <select id="claimShipmentId"></select>
                <div id="claimShipmentResolved" class="d-none"><bdi id="claimShipmentNumber"></bdi><span id="claimShipmentStatus"></span></div>
                <div id="claimIneligibleNote" class="d-none"></div>
                <input type="checkbox" id="claimLinkCarrier" disabled />
                <select id="claimReasonCode" aria-describedby="claimReasonCodeHelp"><option value="">Neden seçin</option></select>
                <div id="claimReasonCodeUnavailable" class="d-none">Liste yüklenemedi.</div>
                <input id="claimClaimedAmount" />
                <select id="claimCurrency" dir="ltr"><option value="">Para birimi seçin</option></select>
                <div id="claimCurrencyUnavailable" class="d-none">Liste yüklenemedi.</div>
                <div id="claimEvidenceList"></div>
                <button type="button" id="btnSaveClaim" disabled>Save</button>
            </form>
        </div>`;
    window.L10n = { NotProvided: 'n/a', ShipmentStatusDelivered: 'Delivered', ClaimCreated: 'created' };
    window.DtDefaults = { create: (options) => options, exportButtons: () => [], showError: vi.fn(), updateVisualState: () => {} };
    window.showToast = vi.fn();
    vi.stubGlobal('bootstrap', {
        Offcanvas: { getOrCreateInstance: () => ({ show: () => {}, hide: () => {} }) },
        Collapse: { getOrCreateInstance: () => ({ toggle: () => {} }) }
    });
    vi.stubGlobal('DataTable', function (_el, options) {
        const api = {
            on: () => {}, ajax: { reload: () => {} }, search: () => '', order: () => [[1, 'desc']], draw: () => {},
            column: () => ({ visible: () => true }), columns: { adjust: () => {} }
        };
        options.initComplete.call({ api: () => api });
        return api;
    });
    const jq = (target) => {
        const element = typeof target === 'string' ? document.querySelector(target) : target;
        return {
            hasClass: () => false, data: () => '', stop: () => {}, select2: () => {},
            on: (type, fn) => element?.addEventListener(type, fn),
            trigger: (type) => element?.dispatchEvent(new Event(type))
        };
    };
    jq.fn = { select2: true };
    window.jQuery = jq;
    calls = [];
    posts = [];
    optionsAnswers = [];
    vi.stubGlobal('fetch', vi.fn((url, init) => {
        const text = String(url);
        calls.push(text);
        const ok = (body) => Promise.resolve({ ok: true, status: 200, json: async () => body, headers: { get: () => '' } });
        if (text.startsWith('/SupplyChain/api/legal-entities')) return ok(ENTITIES);
        if (text.startsWith('/SupplyChain/Claims/api/create-options')) return ok(optionsAnswers.length ? optionsAnswers.shift() : OK_LISTS);
        if (text.includes(`/shipments/${SHIP_A}`)) return ok({ shipmentNumber: 'SHP-1', status: 'Delivered', carrierId: null });
        if (init?.method === 'POST') {
            posts.push(init.body);
            return Promise.resolve({ ok: true, status: 201, json: async () => ({ idempotentReplay: false }), headers: { get: () => '' } });
        }
        return ok({ items: [], total: 0 });
    }));
    const starts = [];
    const add = document.addEventListener;
    document.addEventListener = (type, fn, options) => (type === 'DOMContentLoaded' ? starts.push(fn) : add.call(document, type, fn, options));
    try { new Function(`${script}\n;return ClaimsList;`)(); } finally { document.addEventListener = add; }
    starts.forEach((start) => start());
    await settle();
}

const openCreate = async () => { document.querySelector('.add-new').click(); await settle(); };
const optionCalls = () => calls.filter((c) => c.startsWith('/SupplyChain/Claims/api/create-options'));
const choose = (id, value) => {
    const select = document.getElementById(id);
    select.value = value;
    select.dispatchEvent(new Event('change'));
};
const pickEligibleShipment = async () => {
    const select = document.getElementById('claimShipmentId');
    const option = document.createElement('option');
    option.value = SHIP_A; option.textContent = 'SHP-1'; option.selected = true;
    select.replaceChildren(option);
    select.dispatchEvent(new Event('change'));
    await settle();
};
const save = () => document.getElementById('btnSaveClaim');

describe('WP-0187-BRD-01 — Claims reason and currency from Reference Data', () => {
    afterEach(() => {
        vi.unstubAllGlobals();
        delete window.DtDefaults; delete window.jQuery; delete window.L10n; delete window.showToast;
        document.body.innerHTML = '';
    });

    it('(a) the panel reads create-options once, fills both lists, and a second open does not read again', async () => {
        await mount();
        await openCreate();
        expect(optionCalls()).toEqual(['/SupplyChain/Claims/api/create-options']);
        const reason = document.getElementById('claimReasonCode');
        const currency = document.getElementById('claimCurrency');
        expect([...reason.options].map((o) => [o.value, o.textContent])).toEqual([
            ['', 'Neden seçin'], ['TRANSIT_DAMAGE', 'Taşıma sırasında hasar'], ['OTHER', 'Diğer']]);
        expect([...currency.options].map((o) => [o.value, o.textContent])).toEqual([
            ['', 'Para birimi seçin'], ['EUR', 'EUR — Euro'], ['TRY', 'TRY — Turkish Lira']]);
        expect(reason.disabled).toBe(false);
        expect(currency.disabled).toBe(false);
        await openCreate();
        expect(optionCalls()).toHaveLength(1);
        expect(reason.options).toHaveLength(3);
    });

    it('(b) the chosen reason and currency reach the body as the codes themselves, not the labels', async () => {
        await mount();
        await openCreate();
        await pickEligibleShipment();
        choose('claimReasonCode', 'TRANSIT_DAMAGE');
        choose('claimCurrency', 'TRY');
        document.getElementById('claimClaimedAmount').value = '250.00';
        save().click();
        await settle();
        expect(posts).toHaveLength(1);
        const body = JSON.parse(posts[0]);
        expect(body.reasonCode).toBe('TRANSIT_DAMAGE');
        expect(body.currency).toBe('TRY');
        expect(Object.keys(body)).toEqual(['shipmentId', 'reasonCode', 'claimedAmount', 'currency']);
        expect(posts[0]).not.toContain('Turkish Lira');
        expect(posts[0]).not.toContain('Taşıma');
    });

    it('(c) Save stays shut until both lists are chosen (and the shipment is eligible)', async () => {
        await mount();
        await openCreate();
        await pickEligibleShipment();
        expect(save().disabled).toBe(true);
        choose('claimReasonCode', 'OTHER');
        expect(save().disabled).toBe(true);
        choose('claimCurrency', 'EUR');
        expect(save().disabled).toBe(false);
        choose('claimReasonCode', '');
        expect(save().disabled).toBe(true);
        save().click();
        await settle();
        expect(posts).toHaveLength(0);
    });

    it('(d) an unavailable list warns, is disabled, keeps Save shut; the next open reads it again', async () => {
        await mount();
        optionsAnswers.push({ reasons: { state: 'unavailable', items: [] }, currencies: OK_LISTS.currencies });
        await openCreate();
        const reason = document.getElementById('claimReasonCode');
        expect(document.getElementById('claimReasonCodeUnavailable').classList.contains('d-none')).toBe(false);
        expect(document.getElementById('claimCurrencyUnavailable').classList.contains('d-none')).toBe(true);
        expect(reason.disabled).toBe(true);
        expect(reason.options).toHaveLength(1);
        await pickEligibleShipment();
        choose('claimCurrency', 'EUR');
        expect(save().disabled).toBe(true);

        await openCreate();
        expect(optionCalls()).toHaveLength(2);
        expect(reason.disabled).toBe(false);
        expect(reason.options).toHaveLength(3);
        expect(document.getElementById('claimReasonCodeUnavailable').classList.contains('d-none')).toBe(true);

        // a refused read (5xx) is unavailable too, never a free-text box
        await mount();
        vi.mocked(fetch).mockImplementationOnce(() => Promise.resolve({ ok: false, status: 503, json: async () => ({}), headers: { get: () => '' } }));
        await openCreate();
        expect(document.getElementById('claimReasonCode').disabled).toBe(true);
        expect(document.getElementById('claimCurrency').disabled).toBe(true);
        expect(document.querySelectorAll('input#claimReasonCode, input#claimCurrency')).toHaveLength(0);
    });

    it('(e) a label carrying markup is text, never an element', async () => {
        await mount();
        window.__hit = 0;
        optionsAnswers.push({
            reasons: { state: 'ok', items: [{ code: 'X', label: '<img src=x onerror="window.__hit=1">' }] },
            currencies: { state: 'ok', items: [{ code: 'EUR', label: '<b>Euro</b>' }] }
        });
        await openCreate();
        const reason = document.getElementById('claimReasonCode');
        expect(reason.options[1].textContent).toBe('<img src=x onerror="window.__hit=1">');
        expect(document.querySelectorAll('#claimReasonCode img, #claimCurrency b')).toHaveLength(0);
        expect(document.getElementById('claimCurrency').options[1].textContent).toBe('EUR — <b>Euro</b>');
        await settle();
        expect(window.__hit).toBe(0);
        delete window.__hit;
    });

    it('(f) a reopened panel starts on the empty options and keeps the page company default (BBB-3)', async () => {
        await mount();
        document.getElementById('filterLegalEntity').value = PAGE;
        document.getElementById('btnFilterApply').click();
        await openCreate();
        choose('claimReasonCode', 'OTHER');
        choose('claimCurrency', 'TRY');
        document.getElementById('formLegalEntity').value = FIRST;
        await openCreate();
        expect(document.getElementById('claimReasonCode').value).toBe('');
        expect(document.getElementById('claimCurrency').value).toBe('');
        expect(document.getElementById('formLegalEntity').value).toBe(PAGE);
        expect(save().disabled).toBe(true);
    });
});
