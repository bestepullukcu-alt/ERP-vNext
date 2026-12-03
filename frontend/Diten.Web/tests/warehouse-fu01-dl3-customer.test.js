// MOD-0178-FU01 DL-3 (FU01 pack §8.4, §16 AC-25 … AC-32; WP-0178-FU01-DL3 parts A + B) — the recipient of an outbound: typed by hand or picked
// from CRM. Measured on the PRODUCTION scripts (rules.js + form.js, details.js) in jsdom; the same-origin proxy answers are stubbed. The form
// markup is a fixture whose ids are pinned against the real _Form.cshtml / Details.cshtml below; the words are the real tr page resx.
//
// The ship-to answers are the proxy's shape of CRM-ACCOUNT-LOOKUP 1.1.0 U-4, DRAFT r7 (docs/analysis/contracts/drafts/
// crm-account-lookup-v1.1-ship-to-proposal.md, LF sha256 fb75840983bac16b01bcd366e563dd918ae68df1e3261618c98a402f477e363b — WP "Ek — B-1 kararı"):
// two addresses (the SECOND is the default, with a postal code), one address ("primary", no postal code), an empty list.
const fs = require('fs');
const path = require('path');

const root = path.resolve(__dirname, '..');
const read = (relative) => fs.readFileSync(path.join(root, relative), 'utf8');
const flush = () => new Promise((resolve) => setTimeout(resolve, 0));
const settle = async () => { for (let i = 0; i < 10; i++) await flush(); };
const JS = (file) => `wwwroot/assets/js/Warehouse/OutboundShipments/${file}`;
const VIEW = (file) => `Views/Warehouse/OutboundShipments/${file}`;
const P = '/Warehouse/OutboundShipments';

const unxml = (text) => text.replace(/&lt;/g, '<').replace(/&gt;/g, '>').replace(/&quot;/g, '"').replace(/&apos;/g, "'").replace(/&amp;/g, '&');
const resx = (relative) => Object.fromEntries(Array.from(read(relative).matchAll(/<data name="([^"]+)"[^>]*>\s*<value>([\s\S]*?)<\/value>/g)).map((m) => [m[1], unxml(m[2])]));
const WORDS = resx('Resources/Views/Warehouse/OutboundShipments/OutboundShipmentsIndex.tr.resx');
const fmt = (template, ...values) => values.reduce((text, value, i) => text.replace(`{${i}}`, value), template);

const ACCOUNT = '3c9a1f2e-7b4d-4e61-9a2c-5d8e0f1a2b3c';
const OTHER = '7d2b5c1a-0e4f-4a6b-9c8d-1f2e3a4b5c6d';
const BRANCH = '9b1e4c7a-2d3f-4a5b-8c6d-7e8f9a0b1c2d';
const OUTBOUND = 'f70b63ed-58d2-4577-9211-8b34a2c132a0';
const WAREHOUSE = '11111111-1111-4111-8111-111111111111';
const ITEM = '33333333-3333-4333-8333-333333333333';
const SKU = 'Sku:44444444-4444-4444-8444-444444444444';
const GUID = /[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}/i;

const COUNTRIES = { items: [{ value: 'de', text: 'Almanya' }, { value: 'tr', text: 'Türkiye' }], available: true };
const CUSTOMERS = { items: [{ value: ACCOUNT, text: 'Ada Hastanesi', sub: 'ACC-2026-000042' }, { value: OTHER, text: 'Bora Eczanesi', sub: 'ACC-2026-000043' }], hasMore: false };

const PRIMARY = {
    addressId: 'primary', kind: 'primary', label: null, isDefault: false, country: { code: 'tr', name: 'Türkiye' }, city: { code: 'ist', name: 'İstanbul' },
    district: { code: 'kadikoy', name: 'Kadıköy' }, postalCode: null, addressLine: 'Örnek Mah. Örnek Cad. No: 1'
};
const DELIVERY = {
    addressId: BRANCH, kind: 'delivery', label: 'Ankara şube', isDefault: true, country: { code: 'tr', name: 'Türkiye' }, city: { code: 'ank', name: 'Ankara' },
    district: { code: 'cankaya', name: 'Çankaya' }, postalCode: '06000', addressLine: 'Örnek Sok. No: 5'
};
const shipTo = (addresses, defaultAddressId) => ({ accountId: ACCOUNT, code: 'ACC-2026-000042', name: 'Ada Hastanesi A.Ş.', defaultAddressId, addresses });
const TWO = shipTo([PRIMARY, DELIVERY], BRANCH);
const ONE = shipTo([Object.assign({}, PRIMARY, { isDefault: true })], 'primary');
const NONE = shipTo([], null);

/** The recipient card as _Form.cshtml draws it for the three key sets (UAS-001): no CRM key, the lookup key, both keys. */
const recipientDom = ({ lookup, shipTo: withShipTo, edit }) => `
    ${lookup || edit ? '<div id="outbound-crm-save-failed" class="d-none"><span id="outbound-crm-save-failed-text"></span><button type="button" id="btnSaveUnlinked"></button></div>' : ''}
    ${lookup ? '<div id="customer-picker-block"><select id="CustomerPicker" data-placeholder="ara"><option value=""></option></select></div>' : ''}
    ${lookup || edit ? `<div id="customer-link" class="d-none"><input type="hidden" id="CustomerRef"><input type="hidden" id="CustomerAddressId"><small id="customer-link-hint"></small>
        ${withShipTo && edit ? '<button type="button" id="btnCustomerRefetch"></button>' : ''}<button type="button" id="btnCustomerUnlink"></button></div>
        <div id="customer-alert-block" class="d-none"><div id="customer-alert"></div></div>` : ''}
    ${withShipTo ? '<div id="customer-address-block" class="d-none"><select id="CustomerAddress"></select></div>' : ''}
    <input id="ShipToName"><select id="ShipToCountry" required><option value=""></option></select><small id="ShipToCountryHint" class="d-none"></small>
    <input id="ShipToCity"><input type="hidden" id="ShipToCityRef"><small id="ShipToCityHint"></small>
    <input id="ShipToDistrict"><input type="hidden" id="ShipToDistrictRef"><small id="ShipToDistrictHint"></small>
    <input id="ShipToPostalCode"><input id="ShipToLine1"><input id="ShipToLine2"><div id="ShipToError"></div>`;

const formDom = (keys = {}) => `<form id="outboundForm" data-form-mode="${keys.edit ? 'edit' : 'create'}"${keys.edit ? ` data-outbound-id="${OUTBOUND}"` : ''}>
    <div id="outbound-form-alert" class="d-none"></div>
    <select id="WarehouseId"><option value="${WAREHOUSE}" selected>D01</option></select><div id="WarehouseIdError"></div>
    <select id="StagingLocationId"><option value="" selected></option></select><div id="StagingLocationIdError"></div>
    <input id="OrderRef"><textarea id="Note"></textarea>${recipientDom(keys)}
    <button type="button" id="btnAddLine"></button><button type="button" id="btnPreview"></button><small id="outbound-lines-limit" class="d-none"></small>
    <table id="outbound-lines-table"><thead><tr>${'<th></th>'.repeat(8)}</tr></thead><tbody id="outbound-lines-body"></tbody></table>
    <div id="LinesError"></div><button type="submit" id="btnSaveOutbound"></button><input name="__RequestVerificationToken" value="tok"></form>
    <div id="offcanvasOutboundLine"><h5 id="offcanvasOutboundLineLabel" data-title-add="a" data-title-edit="e"></h5><div id="lineAlert" class="d-none"></div>
    <select id="lineProduct"></select><select id="lineSku"></select><span id="lineUom" data-template="{0}"></span><input id="lineQuantity"><input id="lineOrderLine">
    <select id="lineLot"></select><div id="lineReasonBlock"><textarea id="lineReason"></textarea><small id="lineReasonHint"></small></div>
    <div id="linePreview" class="d-none"><div id="linePreviewBody"></div></div><button type="button" id="btnLinePreview"></button><button type="button" id="btnLineSave"></button></div>`;

const reply = (json, status = 200) => ({ ok: status < 400, status, json: async () => json });
const refusal = (status, code, message) => reply({ error: { code, message } }, status);
const byId = (id) => document.getElementById(id);
const text = (id) => byId(id).textContent;
const val = (id) => byId(id).value;
const shownId = (id) => !byId(id).classList.contains('d-none');
const calls = (fetchMock, part) => fetchMock.mock.calls.map(([url]) => String(url)).filter((url) => url.includes(part));
const posts = (fetchMock, part) => fetchMock.mock.calls.filter(([url, init]) => String(url).includes(part) && init?.method === 'POST').map(([, init]) => JSON.parse(init.body));

/** The proxy: countries, the customer search, the ship-to of ACCOUNT, sku-facts; create / edit / release answer OK unless overridden. */
const service = (overrides = {}) => (url, init) => {
    const u = String(url);
    const hit = Object.keys(overrides).find((part) => u.includes(part));
    if (hit) return overrides[hit](init?.body ? JSON.parse(init.body) : null, u);
    if (u.includes('countries')) return reply(COUNTRIES);
    if (u.includes('customers')) return reply(CUSTOMERS);
    if (u.includes('customer-ship-to')) return reply(TWO);
    if (u.includes('/sku-facts')) return reply({ available: true, baseUom: 'EA', lotControlled: true });
    if (u.includes('/create')) return reply({ success: true, id: OUTBOUND, number: 'GMG-OUT-000001', message: 'kaydedildi' });
    if (u.includes('/edit/')) return reply({ success: true, id: OUTBOUND, number: 'GMG-OUT-000001', message: 'güncellendi' });
    return reply({}, 404);
};

/** A jQuery / select2 stand-in that keeps each select2's options — the picker's real `ajax.transport` is what the tests call. */
const jqueryStub = (configs) => {
    const $ = (el) => {
        const api = {
            el,
            on: (event, fn) => { el.addEventListener(event, fn); return api; },
            trigger: (event) => { if (event === 'change') el.dispatchEvent(new Event('change')); return api; },
            val: (v) => { if (v === null) el.value = ''; return api; },
            data: (name) => el.dataset?.[name] || '',
            select2: (options) => { configs[el.id] = options; return api; }
        };
        return api;
    };
    $.fn = { select2: () => {} };
    return $;
};

async function boot(scripts, fetchImpl) {
    const configs = {};
    window.CurrentLanguage = 'tr';
    window.L10n = { Words: WORDS, Actions: 'İşlemler', Close: 'Kapat' };
    window.DitenDataTable = { getAuthHeaders: () => ({}) };
    window.Permissions = { has: () => true };
    window.bootstrap = { Offcanvas: { getOrCreateInstance: (el) => ({ show: () => el.classList.add('show'), hide: () => el.classList.remove('show') }) } };
    window.showToast = vi.fn();
    window.showConfirm = vi.fn();
    window.jQuery = jqueryStub(configs);
    const fetchMock = vi.fn(fetchImpl);
    vi.stubGlobal('fetch', fetchMock);
    const starts = [];
    const add = document.addEventListener;
    document.addEventListener = (type, fn, o) => (type === 'DOMContentLoaded' ? starts.push(fn) : add.call(document, type, fn, o));
    try { scripts.forEach((s) => new Function(read(s))()); } finally { document.addEventListener = add; }
    starts.forEach((start) => start());
    await settle();
    return { fetchMock, configs };
}

const bootForm = (keys, fetchImpl = service()) => {
    document.body.innerHTML = formDom(keys);
    return boot([JS('rules.js'), JS('form.js')], fetchImpl);
};

const type = (id, value) => { const el = byId(id); el.value = value; el.dispatchEvent(new Event('input', { bubbles: true })); };
const choose = (id, value, label) => {
    const el = byId(id);
    if (!Array.from(el.options).some((o) => o.value === value)) el.add(new Option(label ?? value, value));
    el.value = value;
    el.dispatchEvent(new Event('change', { bubbles: true }));
};

/** Types in the picker (the REAL select2 transport → the proxy), then picks the row as select2 does. */
const search = (configs, term, page) => new Promise((resolve, reject) => {
    const ajax = configs.CustomerPicker.ajax;
    ajax.transport({ data: ajax.data({ term, page }) }, (answer) => resolve(ajax.processResults(answer)), reject);
});
const pick = async (configs, id = ACCOUNT, term = 'ada') => {
    const found = await search(configs, term);
    const row = found.results.find((r) => r.id === id);
    choose('CustomerPicker', id, row?.text);
    await settle();
    return found;
};

/** One line through the panel, so "Kaydet" has a body to send. */
const addLine = async () => {
    byId('btnAddLine').click();
    choose('lineProduct', ITEM, 'Amoksisilin 500 mg');
    choose('lineSku', SKU, 'LSKU-TR-000045');
    await settle();
    type('lineQuantity', '2');
    byId('btnLineSave').click();
    await settle();
};
const save = async () => {
    byId('outboundForm').dispatchEvent(new Event('submit', { cancelable: true }));
    await settle();
};

const SAVED = (extra = {}) => ({
    outbound: Object.assign({
        id: OUTBOUND, number: 'GMG-OUT-000001', status: 'Allocated', warehouse: 'D01', warehouseId: WAREHOUSE, staging: 'A-01', orderRef: 'SO-1', note: 'not',
        shipTo: { name: 'Klinik', country: 'tr', countryName: 'Türkiye', city: 'İstanbul', line1: 'Cad. 1' }, lines: []
    }, extra),
    etag: 'W/"3"', timeline: [], timelineAvailable: true
});
const bootEdit = (keys, saved, overrides = {}) => bootForm(Object.assign({ edit: true }, keys), service(Object.assign({ [`/outbound/${OUTBOUND}`]: () => reply(saved) }, overrides)));

describe('MOD-0178-FU01 DL-3 — the outbound recipient: by hand or from CRM', () => {
    afterEach(() => {
        vi.unstubAllGlobals();
        ['L10n', 'Permissions', 'DitenDataTable', 'showToast', 'showConfirm', 'CurrentLanguage', 'OutboundRules', 'bootstrap', 'jQuery'].forEach((k) => delete window[k]);
        document.body.innerHTML = '';
    });

    it('the fixture ids are the real views\' — the form draws every id the script reads, each CRM control behind its key', () => {
        const form = read(VIEW('_Form.cshtml'));
        ['outbound-crm-save-failed', 'outbound-crm-save-failed-text', 'btnSaveUnlinked', 'customer-picker-block', 'CustomerPicker', 'customer-link', 'CustomerRef', 'CustomerAddressId',
            'customer-link-hint', 'btnCustomerRefetch', 'btnCustomerUnlink', 'customer-alert-block', 'customer-alert', 'customer-address-block', 'CustomerAddress', 'ShipToCountryHint',
            'ShipToCityRef', 'ShipToCityHint', 'ShipToDistrictRef', 'ShipToDistrictHint'].forEach((id) => expect(form, id).toContain(`id="${id}"`));
        ['ShipToName', 'ShipToCountry', 'ShipToCity', 'ShipToDistrict', 'ShipToPostalCode', 'ShipToLine1', 'ShipToLine2'].forEach((field) => expect(form, field).toContain(`asp-for="${field}"`));
        expect(form).toMatch(/<select asp-for="ShipToCountry"/);
        // UAS-001: the picker inside the lookup-key block, the address list inside the ship-to block, "CRM'den yeniden al" Edit + ship-to only
        const between = (start, id) => form.slice(form.lastIndexOf('@if (', form.indexOf(`id="${id}"`)), form.indexOf(`id="${id}"`));
        expect(between('@if', 'customer-picker-block')).toMatch(/^@if \(canCrmLookup\)\s*\{\s*<div[^>]*$/);
        expect(between('@if', 'customer-address-block')).toMatch(/^@if \(canCrmShipTo\)\s*\{\s*<div[^>]*$/);
        expect(between('@if', 'btnCustomerRefetch')).toMatch(/^@if \(canCrmShipTo && isEdit\)\s*\{\s*<button[^>]*$/);
        expect(form).toMatch(/canCrmLookup = Perms\.Has\([\w.]*CrmLookupPermission\)/);
        expect(form).toMatch(/canCrmShipTo = canCrmLookup && Perms\.Has\([\w.]*CrmShipToPermission\)/);
        const details = read(VIEW('Details.cshtml'));
        ['d-crm-badge', 'd-shipto-district'].forEach((id) => expect(details, id).toContain(`id="${id}"`));
    });

    // ── AC-25 ───────────────────────────────────────────────────────────────────────────────────────
    describe('AC-25: the picker only calls the same-origin proxy', () => {
        it('Create searches /Warehouse/OutboundShipments/customers with the term and the page — at least 2 characters; nothing goes to the Gateway or CRM', async () => {
            const { fetchMock, configs } = await bootForm({ lookup: true, shipTo: true });
            expect(configs.CustomerPicker.minimumInputLength).toBe(2);
            expect(await search(configs, 'a')).toEqual({ results: [] });
            expect(calls(fetchMock, 'customers')).toEqual([]); // under 2 characters: no request
            const found = await search(configs, ' ada ', 2);
            expect(calls(fetchMock, 'customers')).toEqual([`${P}/customers?q=ada&page=2`]); // S-FU01-25
            expect(found.results).toEqual([{ id: ACCOUNT, text: 'Ada Hastanesi — ACC-2026-000042' }, { id: OTHER, text: 'Bora Eczanesi — ACC-2026-000043' }]);
            await pick(configs);
            const urls = fetchMock.mock.calls.map(([url]) => String(url));
            urls.forEach((url) => {
                expect(url.startsWith(`${P}/`), url).toBe(true);
                expect(url).not.toMatch(/^https?:|:50(00|61)|\/api\//);
            });
            expect(calls(fetchMock, 'customer-ship-to')).toEqual([`${P}/customer-ship-to/${ACCOUNT}`]);
        });

        it('Edit uses its own reads (edit-customers, edit-customer-ship-to, edit-countries) — pack §14: one page key per action', async () => {
            const { fetchMock, configs } = await bootEdit({ lookup: true, shipTo: true }, SAVED());
            await pick(configs);
            expect(calls(fetchMock, 'countries')).toEqual([`${P}/edit-countries`]);
            expect(calls(fetchMock, 'customers')).toEqual([`${P}/edit-customers?q=ada&page=1`]);
            expect(calls(fetchMock, 'customer-ship-to')).toEqual([`${P}/edit-customer-ship-to/${ACCOUNT}`]);
        });
    });

    // ── AC-26 (A): the lookup key alone ─────────────────────────────────────────────────────────────
    describe('AC-26 / AC-28 (b): with the lookup key alone the name comes from the search row and the address is typed', () => {
        it('a pick fills the name, links the account, shows its code — no ship-to call, no customerAddressId; the name stays editable (Q-3)', async () => {
            const { fetchMock, configs } = await bootForm({ lookup: true });
            type('ShipToLine1', 'Elle yazılan adres');
            await pick(configs);
            expect(val('ShipToName')).toBe('Ada Hastanesi');
            expect(val('CustomerRef')).toBe(ACCOUNT);
            expect(shownId('customer-link')).toBe(true);
            expect(text('customer-link-hint')).toBe(fmt(WORDS['Customer.FilledFrom'], 'ACC-2026-000042'));
            expect(val('ShipToLine1')).toBe('Elle yazılan adres'); // the address is the reader's
            expect(calls(fetchMock, 'customer-ship-to')).toEqual([]);
            expect(document.body.textContent).not.toMatch(GUID); // the account id is never drawn

            type('ShipToName', 'Ada Hastanesi — Acil Servis'); // Q-3: editing the copy does not remove the link (S-FU01-26d)
            choose('ShipToCountry', 'tr');
            await addLine();
            await save();
            const [body] = posts(fetchMock, '/create');
            expect(body.customerRef).toBe(ACCOUNT);
            expect('customerAddressId' in body).toBe(false);
            expect(body.shipTo.name).toBe('Ada Hastanesi — Acil Servis');
            expect(body.shipTo.line1).toBe('Elle yazılan adres');
        });
    });

    // ── AC-27 ───────────────────────────────────────────────────────────────────────────────────────
    it('AC-27: "Bağlantıyı kaldır" — no customerRef / customerAddressId in the body, the fields stay', async () => {
        const { fetchMock, configs } = await bootForm({ lookup: true, shipTo: true });
        await pick(configs);
        expect(val('CustomerAddressId')).toBe(BRANCH);
        byId('btnCustomerUnlink').click();
        expect(val('CustomerRef')).toBe(''); // S-FU01-27
        expect(shownId('customer-link')).toBe(false);
        expect(shownId('customer-address-block')).toBe(false);
        expect(val('CustomerPicker')).toBe('');
        expect(val('ShipToName')).toBe('Ada Hastanesi A.Ş.');
        expect(val('ShipToCity')).toBe('Ankara');
        expect(val('ShipToLine1')).toBe('Örnek Sok. No: 5');
        await addLine();
        await save();
        const [body] = posts(fetchMock, '/create');
        expect('customerRef' in body).toBe(false);
        expect('customerAddressId' in body).toBe(false);
        expect(body.shipTo).toMatchObject({ name: 'Ada Hastanesi A.Ş.', country: 'tr', countryName: 'Türkiye', city: 'Ankara', district: 'Çankaya', postalCode: '06000', line1: 'Örnek Sok. No: 5' });
        expect(body.shipTo.cityRef).toBeNull(); // hand entry carries no CRM code
        expect(body.shipTo.districtRef).toBeNull();
    });

    // ── AC-28 ───────────────────────────────────────────────────────────────────────────────────────
    describe('AC-28: CRM is optional — a failed search, a reader without the key', () => {
        it.each([400, 401, 403, 500, 503])('a CRM search answered %i says "CRM araması yapılamadı", the hand fields stay open and a hand entry is saved', async (status) => {
            const { fetchMock, configs } = await bootForm({ lookup: true, shipTo: true }, service({ customers: () => refusal(status, 'CUSTOMER_SEARCH_FAILED', 'x') }));
            expect(await search(configs, 'ada')).toEqual({ results: [] });
            expect(text('customer-alert')).toBe(WORDS['Customer.SearchFailed']);
            expect(shownId('customer-alert-block')).toBe(true);
            expect(text('customer-alert')).not.toMatch(/yetki/i); // never a "no permission" text (pack §11)
            ['ShipToName', 'ShipToCountry', 'ShipToCity', 'ShipToDistrict', 'ShipToPostalCode', 'ShipToLine1', 'ShipToLine2']
                .forEach((id) => expect(byId(id).disabled, id).toBe(false)); // S-FU01-28
            type('ShipToName', 'Klinik');
            choose('ShipToCountry', 'tr');
            await addLine();
            await save();
            const [body] = posts(fetchMock, '/create');
            expect(body.shipTo).toMatchObject({ name: 'Klinik', country: 'tr', countryName: 'Türkiye' });
            expect('customerRef' in body).toBe(false);
        });

        it('(a) a reader without the lookup key has no CRM control: no customers / ship-to request is ever made, hand entry saves', async () => {
            const { fetchMock, configs } = await bootForm({});
            expect(byId('CustomerPicker')).toBeNull();
            expect(configs.CustomerPicker).toBeUndefined();
            type('ShipToName', 'Klinik');
            choose('ShipToCountry', 'de');
            type('ShipToCity', 'Berlin');
            await addLine();
            await save();
            expect(calls(fetchMock, 'customers')).toEqual([]);
            expect(calls(fetchMock, 'customer-ship-to')).toEqual([]);
            const [body] = posts(fetchMock, '/create');
            expect(body.shipTo).toMatchObject({ name: 'Klinik', country: 'de', countryName: 'Almanya', city: 'Berlin' });
            expect('customerRef' in body).toBe(false);
            expect('customerAddressId' in body).toBe(false);
        });

        it('(a) Edit without the key still shows a saved link with "Bağlantıyı kaldır" — the removal is a WMS write, no CRM call', async () => {
            const { fetchMock } = await bootEdit({}, SAVED({ customerRef: ACCOUNT, customerAddressId: 'primary' }));
            expect(shownId('customer-link')).toBe(true);
            expect(text('customer-link-hint')).toBe(WORDS['Customer.Linked']);
            expect(document.body.textContent).not.toMatch(GUID);
            byId('btnCustomerUnlink').click();
            await save();
            const [sent] = posts(fetchMock, '/edit/');
            expect(sent.changes).toEqual({ removeCustomerRef: true });
            expect(calls(fetchMock, 'customer')).toEqual([]);
        });
    });

    // ── AC-29 (first sentence) ──────────────────────────────────────────────────────────────────────
    describe('AC-29: CRM cannot confirm the account on save', () => {
        it('503 WMS_CUSTOMER_DIRECTORY_UNAVAILABLE → the warning + "Bağlantıyı kaldırıp elle kaydet": the same save without the link, with a NEW key', async () => {
            let attempt = 0;
            const { fetchMock, configs } = await bootForm({ lookup: true, shipTo: true }, service({
                '/create': () => (++attempt === 1
                    ? refusal(503, 'WMS_CUSTOMER_DIRECTORY_UNAVAILABLE', WORDS['Warehouse.Error.WMS_CUSTOMER_DIRECTORY_UNAVAILABLE'])
                    : reply({ success: true, id: OUTBOUND, message: 'kaydedildi' }))
            }));
            await pick(configs);
            await addLine();
            await save();
            expect(shownId('outbound-crm-save-failed')).toBe(true);
            expect(text('outbound-crm-save-failed-text')).toBe(WORDS['Warehouse.Error.WMS_CUSTOMER_DIRECTORY_UNAVAILABLE']);
            byId('btnSaveUnlinked').click();
            await settle();
            const [first, second] = posts(fetchMock, '/create');
            expect(first.customerRef).toBe(ACCOUNT);
            expect('customerRef' in second).toBe(false);
            expect('customerAddressId' in second).toBe(false);
            expect(second.idempotencyKey).toMatch(GUID);
            expect(second.idempotencyKey).not.toBe(first.idempotencyKey); // S-FU01-29: the old key with another body would be a 400
            expect(second.shipTo.name).toBe(first.shipTo.name);
            expect(shownId('outbound-crm-save-failed')).toBe(false);
        });

        it.each(['WMS_CUSTOMER_NOT_FOUND', 'WMS_CUSTOMER_NOT_ACTIVE'])('422 %s shows its own text and offers no hand save', async (code) => {
            const { configs } = await bootForm({ lookup: true }, service({ '/create': () => refusal(422, code, WORDS[`Warehouse.Error.${code}`]) }));
            await pick(configs);
            choose('ShipToCountry', 'tr');
            await addLine();
            await save();
            expect(text('outbound-form-alert')).toBe(WORDS[`Warehouse.Error.${code}`]);
            expect(shownId('outbound-crm-save-failed')).toBe(false);
        });

        it('a hand entry refused with the same 503 code gets the plain alert (there is no link to remove)', async () => {
            const { configs } = await bootForm({ lookup: true }, service({ '/create': () => refusal(503, 'WMS_CUSTOMER_DIRECTORY_UNAVAILABLE', 'x') }));
            expect(configs.CustomerPicker).toBeTruthy();
            type('ShipToName', 'Klinik');
            choose('ShipToCountry', 'tr');
            await addLine();
            await save();
            expect(shownId('outbound-crm-save-failed')).toBe(false);
            expect(text('outbound-form-alert')).toBe('x');
        });
    });

    // ── the country picker (A-5) and the old free-text country (F-11) ───────────────────────────────
    describe('AC-26: the country is a Reference Data code picker — and an old free-text country is kept as it is', () => {
        it('hand entry: the list is read once, the body carries the lowercase code and the name in the reader\'s language', async () => {
            const { fetchMock, configs } = await bootForm({});
            expect(calls(fetchMock, 'countries')).toEqual([`${P}/countries`]);
            expect(Array.from(byId('ShipToCountry').options).map((o) => [o.value, o.textContent])).toEqual([['', ''], ['de', 'Almanya'], ['tr', 'Türkiye']]);
            expect(configs.ShipToCountry.tags).toBe(false);
            expect(shownId('ShipToCountryHint')).toBe(false);
            type('ShipToName', 'Klinik');
            choose('ShipToCountry', 'tr');
            await addLine();
            await save();
            expect(posts(fetchMock, '/create')[0].shipTo).toMatchObject({ country: 'tr', countryName: 'Türkiye' });
        });

        it('a list that cannot be read lets the country be typed (the service only wants it filled) and says so', async () => {
            const { fetchMock, configs } = await bootForm({}, service({ countries: () => reply({ items: [], available: false }) }));
            expect(configs.ShipToCountry.tags).toBe(true);
            expect(shownId('ShipToCountryHint')).toBe(true);
            type('ShipToName', 'Klinik');
            choose('ShipToCountry', 'Türkiye');
            await addLine();
            await save();
            const { shipTo: sent } = posts(fetchMock, '/create')[0];
            expect(sent.country).toBe('Türkiye');
            expect(sent.countryName).toBeNull();
        });

        const OLD = () => SAVED({ shipTo: { name: 'Klinik', country: 'Türkiye', city: 'İstanbul' } });

        it('F-11: Edit shows the saved "Türkiye" preselected as the one extra option "(kayıtlı değer)" — never emptied', async () => {
            await bootEdit({ lookup: true, shipTo: true }, OLD());
            const select = byId('ShipToCountry');
            expect(select.value).toBe('Türkiye'); // S-FU01-26g
            expect(select.selectedOptions[0].textContent).toBe(`Türkiye ${WORDS['Customer.SavedValueSuffix']}`);
            expect(Array.from(select.options).filter((o) => o.dataset.saved === 'true')).toHaveLength(1);
            expect(Array.from(select.options).map((o) => o.value)).toEqual(['', 'de', 'tr', 'Türkiye']);
        });

        it('F-11: only the note changes → no shipTo in the body; only the city changes → the saved country text goes as it is', async () => {
            const noteOnly = await bootEdit({}, OLD());
            type('Note', 'yeni not');
            await save();
            expect(posts(noteOnly.fetchMock, '/edit/')[0].changes).toEqual({ note: 'yeni not' });

            document.body.innerHTML = '';
            const cityOnly = await bootEdit({}, OLD());
            type('ShipToCity', 'Ankara');
            await save();
            const { changes } = posts(cityOnly.fetchMock, '/edit/')[0];
            expect(Object.keys(changes)).toEqual(['shipTo']);
            expect(changes.shipTo.country).toBe('Türkiye');
            expect(changes.shipTo.countryName).toBeNull();
            expect(changes.shipTo.city).toBe('Ankara');
        });

        it('F-11: choosing a code from the list writes the code and its name', async () => {
            const { fetchMock } = await bootEdit({}, OLD());
            choose('ShipToCountry', 'tr');
            await save();
            expect(posts(fetchMock, '/edit/')[0].changes.shipTo).toMatchObject({ country: 'tr', countryName: 'Türkiye' });
        });

        it('a saved code without its name (a DL-2 record) is not a change until the reader touches the country', async () => {
            const { fetchMock } = await bootEdit({}, SAVED({ shipTo: { name: 'Klinik', country: 'tr' } }));
            expect(val('ShipToCountry')).toBe('tr');
            await save();
            expect(text('outbound-form-alert')).toBe(WORDS.NoChanges);
            expect(posts(fetchMock, '/edit/')).toEqual([]);
        });

        it('Edit counts the four new members: a changed district alone is a ship-to change', async () => {
            const { fetchMock } = await bootEdit({}, SAVED({ shipTo: { name: 'Klinik', country: 'tr', countryName: 'Türkiye', city: 'İstanbul', cityRef: 'ist', district: 'Kadıköy', districtRef: 'kadikoy' } }));
            expect(val('ShipToDistrict')).toBe('Kadıköy');
            expect(val('ShipToCityRef')).toBe('ist');
            type('ShipToDistrict', 'Üsküdar');
            await save();
            const { changes } = posts(fetchMock, '/edit/')[0];
            expect(changes.shipTo).toMatchObject({ city: 'İstanbul', cityRef: 'ist', district: 'Üsküdar', country: 'tr', countryName: 'Türkiye' });
            expect(changes.shipTo.districtRef).toBeNull(); // the typed name carries no code
        });
    });

    // ── AC-26 (B): the delivery address list ────────────────────────────────────────────────────────
    describe('AC-26: a pick with the ship-to key fills the name and the chosen delivery address', () => {
        it('two addresses: the default (the second) is preselected and fills the form — code + name, postal code; the body carries both', async () => {
            const { fetchMock, configs } = await bootForm({ lookup: true, shipTo: true });
            await pick(configs);
            const select = byId('CustomerAddress');
            expect(shownId('customer-address-block')).toBe(true);
            expect(select.disabled).toBe(false);
            expect(Array.from(select.options).map((o) => o.value)).toEqual(['primary', BRANCH]);
            expect(select.value).toBe(BRANCH); // S-FU01-26e
            expect(select.options[0].textContent).toBe(`${WORDS['Customer.AddressKind.primary']} — Örnek Mah. Örnek Cad. No: 1, Kadıköy, İstanbul`);
            expect(select.options[1].textContent).toBe('Ankara şube — Örnek Sok. No: 5, Çankaya, Ankara');
            expect(val('ShipToName')).toBe('Ada Hastanesi A.Ş.');
            expect(val('ShipToCountry')).toBe('tr');
            expect(val('ShipToCity')).toBe('Ankara');
            expect(val('ShipToCityRef')).toBe('ank'); // S-FU01-26a
            expect(val('ShipToDistrict')).toBe('Çankaya');
            expect(val('ShipToDistrictRef')).toBe('cankaya');
            expect(val('ShipToPostalCode')).toBe('06000');
            expect(val('ShipToLine1')).toBe('Örnek Sok. No: 5');
            expect(val('CustomerAddressId')).toBe(BRANCH);
            expect(text('customer-link-hint')).toBe(fmt(WORDS['Customer.FilledFrom'], 'ACC-2026-000042'));
            expect(document.body.textContent).not.toMatch(new RegExp(ACCOUNT, 'i'));

            await addLine();
            await save();
            const [body] = posts(fetchMock, '/create');
            expect(body.customerRef).toBe(ACCOUNT);
            expect(body.customerAddressId).toBe(BRANCH);
            expect(body.shipTo).toEqual({
                name: 'Ada Hastanesi A.Ş.', country: 'tr', countryName: 'Türkiye', city: 'Ankara', cityRef: 'ank', district: 'Çankaya', districtRef: 'cankaya',
                postalCode: '06000', line1: 'Örnek Sok. No: 5', line2: null
            });
        });

        it('one address ("primary", no postal code): shown, not chosen; a typed postal code goes in the body (Q-10)', async () => {
            const { fetchMock, configs } = await bootForm({ lookup: true, shipTo: true }, service({ 'customer-ship-to': () => reply(ONE) }));
            await pick(configs);
            const select = byId('CustomerAddress');
            expect(select.disabled).toBe(true);
            expect(select.value).toBe('primary');
            expect(val('ShipToPostalCode')).toBe('');
            expect(val('ShipToCity')).toBe('İstanbul');
            type('ShipToPostalCode', '34710');
            await addLine();
            await save();
            const [body] = posts(fetchMock, '/create');
            expect(body.customerAddressId).toBe('primary');
            expect(body.shipTo).toMatchObject({ postalCode: '34710', city: 'İstanbul', cityRef: 'ist', district: 'Kadıköy', districtRef: 'kadikoy' });
        });

        it('an empty list: the link is made, the name is filled, the address is empty and open, a warning — the save is not blocked', async () => {
            const { fetchMock, configs } = await bootForm({ lookup: true, shipTo: true }, service({ 'customer-ship-to': () => reply(NONE) }));
            type('ShipToCity', 'Eski şehir');
            await pick(configs);
            expect(val('CustomerRef')).toBe(ACCOUNT); // S-FU01-26f
            expect(val('ShipToName')).toBe('Ada Hastanesi A.Ş.');
            expect(text('customer-alert')).toBe(WORDS['Customer.NoAddress']);
            expect(shownId('customer-address-block')).toBe(false);
            ['ShipToCountry', 'ShipToCity', 'ShipToDistrict', 'ShipToPostalCode', 'ShipToLine1'].forEach((id) => {
                expect(val(id), id).toBe('');
                expect(byId(id).disabled, id).toBe(false);
            });
            expect(byId('btnSaveOutbound').disabled).toBe(false);
            choose('ShipToCountry', 'tr');
            type('ShipToLine1', 'Elle adres');
            await addLine();
            await save();
            const [body] = posts(fetchMock, '/create');
            expect(body.customerRef).toBe(ACCOUNT);
            expect('customerAddressId' in body).toBe(false);
            expect(body.shipTo).toMatchObject({ name: 'Ada Hastanesi A.Ş.', country: 'tr', line1: 'Elle adres' });
        });

        // G-1 (CRM U-4 implemented, main #476 170cc09a2 — AccountLookupContract.ToShipTo, draft r7 §6 S-PART): the main address is listed as soon as
        // ONE of its four fields is filled, so CRM may answer a "primary" address with a city and nothing else. The proxy then answers country /
        // district / addressLine null; the form fills what it got, leaves the country to the reader and refuses the save until one is chosen.
        it('G-1 S-PART: a main address with a city only — the city with its code, the country left to the reader, no save until it is chosen', async () => {
            const cityOnly = shipTo([Object.assign({}, PRIMARY, { isDefault: true, country: null, district: null, addressLine: null })], 'primary');
            const { fetchMock, configs } = await bootForm({ lookup: true, shipTo: true }, service({ 'customer-ship-to': () => reply(cityOnly) }));
            await pick(configs);
            expect(val('CustomerRef')).toBe(ACCOUNT);
            expect(val('CustomerAddressId')).toBe('primary');
            expect(val('ShipToCountry')).toBe('');
            expect(val('ShipToCity')).toBe('İstanbul');
            expect(val('ShipToCityRef')).toBe('ist');
            expect(val('ShipToDistrict')).toBe('');
            expect(val('ShipToDistrictRef')).toBe('');
            expect(val('ShipToLine1')).toBe('');
            expect(text('ShipToCityHint')).toBe('');

            await addLine();
            await save();
            expect(posts(fetchMock, '/create')).toEqual([]);
            expect(text('ShipToError')).toBe(WORDS.ValidationShipTo);

            choose('ShipToCountry', 'tr');
            await save();
            const [body] = posts(fetchMock, '/create');
            expect(body.customerRef).toBe(ACCOUNT);
            expect(body.customerAddressId).toBe('primary');
            expect(body.shipTo).toMatchObject({ name: 'Ada Hastanesi A.Ş.', country: 'tr', city: 'İstanbul', cityRef: 'ist', district: null, districtRef: null, line1: null });
        });

        it('a city / district name changed by hand sends no code (the name and the code never disagree)', async () => {
            const { fetchMock, configs } = await bootForm({ lookup: true, shipTo: true });
            await pick(configs);
            type('ShipToCity', 'Eskişehir');
            expect(val('ShipToCityRef')).toBe(''); // S-FU01-26b
            expect(val('ShipToDistrictRef')).toBe('cankaya'); // the district was not touched
            type('ShipToDistrict', 'Odunpazarı');
            await addLine();
            await save();
            const [body] = posts(fetchMock, '/create');
            expect(body.shipTo).toMatchObject({ city: 'Eskişehir', district: 'Odunpazarı' });
            expect(body.shipTo.cityRef).toBeNull();
            expect(body.shipTo.districtRef).toBeNull();
            expect(body.customerRef).toBe(ACCOUNT); // the link stays
            expect(body.customerAddressId).toBe(BRANCH);
        });

        it('Q-3: the name and Adres 1 edited after the fill go as edited — customerRef and customerAddressId stay', async () => {
            const { fetchMock, configs } = await bootForm({ lookup: true, shipTo: true });
            await pick(configs);
            type('ShipToName', 'Ada Hastanesi — Depo Girişi');
            type('ShipToLine1', 'Arka kapı, Örnek Sok. No: 5');
            await addLine();
            await save();
            const [body] = posts(fetchMock, '/create');
            expect(body.shipTo.name).toBe('Ada Hastanesi — Depo Girişi');
            expect(body.shipTo.line1).toBe('Arka kapı, Örnek Sok. No: 5');
            expect(body.customerRef).toBe(ACCOUNT); // S-FU01-26d
            expect(body.customerAddressId).toBe(BRANCH);
        });

        it('another address replaces the fields — asked first (the product\'s one confirm) only when the reader has edited them', async () => {
            const { configs } = await bootForm({ lookup: true, shipTo: true });
            await pick(configs);
            choose('CustomerAddress', 'primary'); // nothing edited: no question
            expect(window.showConfirm).not.toHaveBeenCalled();
            expect(val('ShipToCity')).toBe('İstanbul');
            expect(val('ShipToPostalCode')).toBe(''); // the other address's postal code is not left behind
            expect(val('CustomerAddressId')).toBe('primary');

            type('ShipToLine1', 'Düzenlenmiş adres');
            choose('CustomerAddress', BRANCH);
            expect(window.showConfirm).toHaveBeenCalledTimes(1);
            const [title, confirm, options] = window.showConfirm.mock.calls[0];
            expect(title).toBe(WORDS['Customer.AddressChangeConfirm']);
            expect(val('ShipToLine1')).toBe('Düzenlenmiş adres'); // not replaced before the answer
            options.onCancel();
            expect(byId('CustomerAddress').value).toBe('primary');
            expect(val('CustomerAddressId')).toBe('primary');
            choose('CustomerAddress', BRANCH);
            window.showConfirm.mock.calls[1][1]();
            expect(val('ShipToLine1')).toBe('Örnek Sok. No: 5');
            expect(val('CustomerAddressId')).toBe(BRANCH);
            expect(typeof confirm).toBe('function');
        });
    });

    // ── AC-32 ───────────────────────────────────────────────────────────────────────────────────────
    describe('AC-32: what the ship-to read answers', () => {
        it('404 → "CRM kaydı bulunamadı": NO link, the body carries no customerRef', async () => {
            const { fetchMock, configs } = await bootForm({ lookup: true, shipTo: true }, service({ 'customer-ship-to': () => refusal(404, 'CUSTOMER_NOT_FOUND', 'x') }));
            await pick(configs);
            expect(text('customer-alert')).toBe(WORDS['Customer.NotFound']);
            expect(val('CustomerRef')).toBe(''); // S-FU01-26c
            expect(shownId('customer-link')).toBe(false);
            expect(val('CustomerPicker')).toBe('');
            expect(val('ShipToName')).toBe('');
            type('ShipToName', 'Klinik');
            choose('ShipToCountry', 'tr');
            await addLine();
            await save();
            expect('customerRef' in posts(fetchMock, '/create')[0]).toBe(false);
        });

        it.each([400, 401, 403, 500, 503])('%i → "CRM adresi okunamadı": the name is filled, the address empty, the link kept, no customerAddressId', async (status) => {
            const { fetchMock, configs } = await bootForm({ lookup: true, shipTo: true }, service({ 'customer-ship-to': () => refusal(status, 'CUSTOMER_ADDRESS_FAILED', 'x') }));
            await pick(configs);
            expect(text('customer-alert')).toBe(WORDS['Customer.AddressFailed']);
            expect(text('customer-alert')).not.toMatch(/yetki/i);
            expect(val('ShipToName')).toBe('Ada Hastanesi'); // from the search row
            expect(val('CustomerRef')).toBe(ACCOUNT);
            expect(val('ShipToCity')).toBe('');
            expect(shownId('customer-address-block')).toBe(false);
            choose('ShipToCountry', 'tr');
            await addLine();
            await save();
            const [body] = posts(fetchMock, '/create');
            expect(body.customerRef).toBe(ACCOUNT);
            expect('customerAddressId' in body).toBe(false);
        });

        it('a code Reference Data cannot name is written as the code with "Ad okunamadı"; the reader can type the name', async () => {
            const unnamed = shipTo([Object.assign({}, PRIMARY, { isDefault: true, country: { code: 'xk', name: null }, city: { code: 'prn', name: null }, district: null })], 'primary');
            const { fetchMock, configs } = await bootForm({ lookup: true, shipTo: true }, service({ 'customer-ship-to': () => reply(unnamed) }));
            await pick(configs);
            expect(val('ShipToCountry')).toBe('xk');
            expect(byId('ShipToCountry').selectedOptions[0].textContent).toBe(`xk — ${WORDS['Customer.NameUnreadable']}`);
            expect(val('ShipToCity')).toBe('prn');
            expect(text('ShipToCityHint')).toBe(WORDS['Customer.NameUnreadable']);
            expect(val('ShipToDistrict')).toBe('');
            type('ShipToCity', 'Priştine');
            expect(text('ShipToCityHint')).toBe('');
            await addLine();
            await save();
            const { shipTo: sent } = posts(fetchMock, '/create')[0];
            expect(sent.country).toBe('xk');
            expect(sent.countryName).toBeNull(); // no name is invented
            expect(sent.city).toBe('Priştine');
            expect(sent.cityRef).toBeNull();
        });
    });

    // ── Edit: another address of the same account, "CRM'den yeniden al" (F-8) ───────────────────────
    describe('Edit: the saved link, "CRM\'den yeniden al"', () => {
        const LINKED = (addressId) => SAVED({ customerRef: ACCOUNT, customerAddressId: addressId, shipTo: { name: 'Ada (düzenlenmiş)', country: 'tr', countryName: 'Türkiye', city: 'Eski', line1: 'Eski adres' } });

        it('the saved address is selected when it is still listed; the body carries the SAVED customerRef as it is and the address copy', async () => {
            const { fetchMock } = await bootEdit({ lookup: true, shipTo: true }, LINKED('primary'));
            expect(calls(fetchMock, 'customer-ship-to')).toEqual([]); // opening Edit asks CRM nothing
            expect(shownId('customer-link')).toBe(true);
            byId('btnCustomerRefetch').click();
            await settle();
            expect(calls(fetchMock, 'customer-ship-to')).toEqual([`${P}/edit-customer-ship-to/${ACCOUNT}`]);
            expect(byId('CustomerAddress').value).toBe('primary'); // not CRM's default (the second)
            expect(val('ShipToCity')).toBe('İstanbul');
            expect(val('ShipToName')).toBe('Ada (düzenlenmiş)'); // the name is the reader's copy
            choose('CustomerAddress', BRANCH);
            await save();
            const { changes } = posts(fetchMock, '/edit/')[0];
            expect(changes.customerRef).toBe(ACCOUNT);
            expect(changes.customerAddressId).toBe(BRANCH);
            expect(changes.shipTo).toMatchObject({ city: 'Ankara', cityRef: 'ank', district: 'Çankaya', districtRef: 'cankaya', line1: 'Örnek Sok. No: 5', postalCode: '06000' });
            expect('removeCustomerRef' in changes).toBe(false);
        });

        it('a saved address that is no longer listed falls back to CRM\'s default', async () => {
            const { fetchMock } = await bootEdit({ lookup: true, shipTo: true }, LINKED('gone'));
            byId('btnCustomerRefetch').click();
            await settle();
            expect(byId('CustomerAddress').value).toBe(BRANCH);
            await save();
            expect(posts(fetchMock, '/edit/')[0].changes).toMatchObject({ customerRef: ACCOUNT, customerAddressId: BRANCH });
        });

        it('a refetch that fails changes nothing and says why', async () => {
            const { fetchMock } = await bootEdit({ lookup: true, shipTo: true }, LINKED('primary'), { 'customer-ship-to': () => refusal(503, 'CUSTOMER_ADDRESS_FAILED', 'x') });
            byId('btnCustomerRefetch').click();
            await settle();
            expect(text('customer-alert')).toBe(WORDS['Customer.AddressFailed']);
            expect(val('ShipToCity')).toBe('Eski');
            expect(val('CustomerRef')).toBe(ACCOUNT);
            await save();
            expect(posts(fetchMock, '/edit/')).toEqual([]);
        });

        it('only the ship-to fields change → the link is not a member of the body (the service keeps it)', async () => {
            const { fetchMock } = await bootEdit({ lookup: true, shipTo: true }, LINKED('primary'));
            type('ShipToLine1', 'Yeni adres satırı');
            await save();
            expect(Object.keys(posts(fetchMock, '/edit/')[0].changes)).toEqual(['shipTo']);
        });
    });

    // ── AC-29: Q-12 display (F-6) ───────────────────────────────────────────────────────────────────
    describe('AC-29 (Q-12): the account went inactive after it was chosen — the warning is not lost', () => {
        const DETAILS = `http://localhost/Warehouse/OutboundShipments/Details/${OUTBOUND}`;
        const stubLocation = () => {
            const location = { href: 'http://localhost/Warehouse/OutboundShipments/Edit/x', hash: '' };
            vi.stubGlobal('location', location);
            return location;
        };
        const landed = (location) => new URL(location.href, 'http://localhost').href;

        it('Edit: a customerWarning opens the product\'s one dialog BEFORE the page leaves; "Tamam" and closing both go to Details', async () => {
            for (const way of ['confirm', 'cancel']) {
                document.body.innerHTML = '';
                const location = stubLocation();
                const before = location.href;
                const { fetchMock } = await bootEdit({}, SAVED({ customerRef: ACCOUNT }), {
                    '/edit/': () => reply({ success: true, id: OUTBOUND, number: 'GMG-OUT-000001', message: 'güncellendi', customerWarning: { code: 'CustomerNotActive', accountCode: 'ACC-2026-000042' } })
                });
                type('Note', 'değişti');
                await save();
                expect(posts(fetchMock, '/edit/')).toHaveLength(1);
                expect(window.showConfirm).toHaveBeenCalledTimes(1);
                expect(location.href).toBe(before); // S-FU01-29d: not yet — the dialog is still open
                expect(window.showToast).not.toHaveBeenCalled();
                const [title, onConfirm, options] = window.showConfirm.mock.calls[0];
                expect(title).toBe(fmt(WORDS['Customer.NotActiveWarning'], 'ACC-2026-000042'));
                expect(options).toMatchObject({ icon: 'bx-error', entityName: 'GMG-OUT-000001', confirmButtonText: WORDS['Customer.Ok'] });
                (way === 'confirm' ? onConfirm : options.onCancel)();
                expect(landed(location)).toBe(DETAILS);
                vi.unstubAllGlobals();
            }
        });

        it('Edit: without a customerWarning nothing is asked — the toast and the redirect at once, as before', async () => {
            const location = stubLocation();
            await bootEdit({}, SAVED({ customerRef: ACCOUNT }));
            type('Note', 'değişti');
            await save();
            expect(window.showConfirm).not.toHaveBeenCalled();
            expect(window.showToast).toHaveBeenCalledWith('güncellendi', 'success');
            expect(landed(location)).toBe(DETAILS);
        });

        it('Details: after "Sevke hazır" the same dialog opens AFTER the page has reloaded; without a warning it does not', async () => {
            const detailsDom = `<div id="outbound-details" data-outbound-id="${OUTBOUND}">${['d-number', 'd-status', 'd-error', 'd-warehouse', 'd-staging', 'd-order-ref',
                'd-created', 'd-ready', 'd-shipto-name', 'd-shipto-country', 'd-shipto-city', 'd-shipto-district', 'd-shipto-postal', 'd-shipto-line1', 'd-shipto-line2', 'd-note',
                'd-cancel-reason', 'd-item-level', 'd-nothing-picked', 'd-names', 'd-pick-tasks-empty', 'd-packages-empty', 'd-short-dispatch', 'd-shipment', 'd-timeline-unavailable', 'd-crm-badge']
                .map((id) => `<span id="${id}"></span>`).join('')}<div id="d-shipment-card"></div><div id="d-lines"></div><div id="d-pick-tasks"></div><div id="d-packages"></div>
                <ul id="d-timeline"></ul><div id="d-actions"></div><a id="d-edit"></a><div id="outboundActionToken"><input name="__RequestVerificationToken" value="tok"></div></div>`;
            for (const warning of [{ code: 'CustomerNotActive', accountCode: 'ACC-2026-000042' }, undefined]) {
                document.body.innerHTML = detailsDom;
                const order = [];
                const packed = SAVED({ status: 'Packed', customerRef: ACCOUNT, pickTasks: [], packages: [] });
                const { fetchMock } = await boot([JS('rules.js'), JS('details.js')], (url, init) => {
                    order.push(`${init?.method || 'GET'} ${String(url).split('/').slice(3, 4)[0]}`);
                    if (String(url).includes('/release/')) return reply(Object.assign({ success: true, message: 'sevke hazır' }, warning ? { customerWarning: warning } : {}));
                    return reply(packed);
                });
                window.showConfirm.mockImplementation((title) => order.push(`confirm ${title}`));
                document.querySelector('button[data-d-action="Release"]').click();
                expect(window.showConfirm).toHaveBeenCalledTimes(1); // "Sevke hazır" itself — unchanged (FIX-01)
                window.showConfirm.mock.calls[0][1]();
                await settle();
                expect(posts(fetchMock, '/release/')).toHaveLength(1);
                expect(window.showToast).toHaveBeenCalledWith('sevke hazır', 'success');
                if (warning) {
                    expect(window.showConfirm).toHaveBeenCalledTimes(2);
                    const [title, , options] = window.showConfirm.mock.calls[1];
                    expect(title).toBe(fmt(WORDS['Customer.NotActiveWarning'], 'ACC-2026-000042'));
                    expect(options).toMatchObject({ icon: 'bx-error', entityName: 'GMG-OUT-000001', confirmButtonText: WORDS['Customer.Ok'] });
                    expect(typeof options.onCancel).toBe('function');
                    // the release, then the page's reload, THEN the warning
                    expect(order.slice(-3)).toEqual(['POST release', 'GET outbound', `confirm ${title}`]);
                } else {
                    expect(window.showConfirm).toHaveBeenCalledTimes(1);
                }
                vi.unstubAllGlobals();
                window.showConfirm = undefined;
            }
        });
    });

    // ── AC-30 ───────────────────────────────────────────────────────────────────────────────────────
    describe('AC-30: Details — the CRM badge, the country name, the district', () => {
        const dom = () => `<div id="outbound-details" data-outbound-id="${OUTBOUND}">${['d-number', 'd-status', 'd-error', 'd-warehouse', 'd-staging', 'd-order-ref',
            'd-created', 'd-ready', 'd-shipto-name', 'd-shipto-country', 'd-shipto-city', 'd-shipto-district', 'd-shipto-postal', 'd-shipto-line1', 'd-shipto-line2', 'd-note',
            'd-cancel-reason', 'd-item-level', 'd-nothing-picked', 'd-names', 'd-pick-tasks-empty', 'd-packages-empty', 'd-short-dispatch', 'd-shipment', 'd-timeline-unavailable']
            .map((id) => `<span id="${id}"></span>`).join('')}<div id="d-crm-badge" class="d-none"><span class="badge">${WORDS['Customer.Badge']}</span></div>
            <div id="d-shipment-card"></div><div id="d-lines"></div><div id="d-pick-tasks"></div><div id="d-packages"></div><ul id="d-timeline"></ul><div id="d-actions"></div><a id="d-edit"></a></div>`;
        const open = async (outbound) => {
            document.body.innerHTML = dom();
            return boot([JS('rules.js'), JS('details.js')], () => reply(outbound));
        };

        it('a CRM recipient: the badge (never the account id), "Türkiye (tr)", "Kadıköy"; the codes are not on the page; no CRM call', async () => {
            const { fetchMock } = await open(SAVED({
                customerRef: ACCOUNT, customerAddressId: 'primary',
                shipTo: { name: 'Ada Hastanesi', country: 'tr', countryName: 'Türkiye', city: 'İstanbul', cityRef: 'ist-kod', district: 'Kadıköy', districtRef: 'kadikoy-kod' }
            }));
            expect(shownId('d-crm-badge')).toBe(true);
            expect(text('d-crm-badge').trim()).toBe(WORDS['Customer.Badge']);
            expect(document.body.textContent).not.toMatch(GUID); // S-FU01-30
            expect(text('d-shipto-country')).toBe('Türkiye (tr)'); // S-FU01-30b
            expect(text('d-shipto-city')).toBe('İstanbul');
            expect(text('d-shipto-district')).toBe('Kadıköy');
            expect(document.body.textContent).not.toMatch(/ist-kod|kadikoy-kod/);
            expect(fetchMock.mock.calls.map(([url]) => String(url))).toEqual([`${P}/outbound/${OUTBOUND}`]);
        });

        it('an old outbound: no badge, the country as it was saved, the district "-"', async () => {
            await open(SAVED({ shipTo: { name: 'Klinik', country: 'Türkiye', city: 'İstanbul' } }));
            expect(shownId('d-crm-badge')).toBe(false);
            expect(text('d-shipto-country')).toBe('Türkiye');
            expect(text('d-shipto-district')).toBe('-');
        });
    });

    // ── §25 page help ───────────────────────────────────────────────────────────────────────────────
    it('page help (§25): step 4 offers the CRM pick only "if you have CRM access", in every language, and names the field as the form labels it', () => {
        ['en', 'tr', 'fr', 'es', 'zh', 'ar', 'ru'].forEach((lang) => {
            const step = resx(`Resources/PageHelpResource.${lang}.resx`)['Help.OUTBOUNDSHIPMENTS.Step4'];
            const words = resx(`Resources/Views/Warehouse/OutboundShipments/OutboundShipmentsIndex.${lang}.resx`);
            expect(step, lang).toContain(words['Customer.Picker']);
        });
        const tr = resx('Resources/PageHelpResource.tr.resx')['Help.OUTBOUNDSHIPMENTS.Step4'];
        expect(tr).toMatch(/elle yazın/);
        expect(tr).toMatch(/CRM yetkiniz varsa/); // a control that may not be drawn is never promised unconditionally
        expect(tr).toMatch(/Teslimat adresi listesi görünürse/);
        expect(read('Services/Help/PageHelpCatalog.cs')).not.toMatch(/OUTBOUNDSHIPMENTS[^\n]*Tour/); // no tour
    });
});
