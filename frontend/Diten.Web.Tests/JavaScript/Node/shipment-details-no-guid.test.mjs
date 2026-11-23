// MOD-0183 r11 §26.3 / CR-6 (DL-9) — the Shipment Details page shows no GUID. Run by Node against the SHIPPED details.js.
//
//   node --test frontend/Diten.Web.Tests/JavaScript/Node/shipment-details-no-guid.test.mjs
// ShipmentDetailActionTests.cs runs it from `dotnet test`. The page's own load() and render() fill a recording DOM from a
// detail whose every id-like field is a GUID (root, carrier, load, item, SKU, the references of every unresolved name), and
// the test reads back every text, title and attribute the page wrote — what is on the page at the end, and (`ever`) every
// text that was written at any moment, so a value a later reload overwrites is seen too. Every L10n value is a sentinel
// naming its property.
// What the Razor view itself prints (labels, cells) is measured by ShipmentDetailActionTests.cs; the 7 languages there too.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import vm from 'node:vm';

const repo = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '../../../..');
const source = readFileSync(path.join(repo, 'frontend/Diten.Web/wwwroot/assets/js/SupplyChain/Shipments/details.js'), 'utf8');

const guid = /[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}/i;
const bare = /[0-9a-f]{32}/i;
const id = (n) => `${String(n).repeat(8)}-0000-4000-8000-${String(n).repeat(12)}`;
const shipmentId = id(1); const legalEntityId = id(2);
const ids = { root: id(3), carrier: id(4), load: id(5), warehouse: id(6), item: id(7), sku: id('a'), lot: id('b'), location: id('c'),
    customer: id('d'), issue: id('e'), support: id('f') };

// A recording element: it keeps what the page writes, every element ever created is listed in `all`, and every text or
// title ever assigned is listed in `ever` with the element it was assigned to.
const dom = () => {
    const all = []; const byId = new Map(); const ever = [];
    const element = (name) => {
        const children = []; const attributes = {}; let content = ''; let title = '';
        const self = { name, className: '', dir: '', hidden: false, value: '', style: {}, dataset: {}, attributes, children,
            get textContent() { return content; }, set textContent(value) { content = String(value ?? ''); ever.push({ name, value: content }); },
            get title() { return title; }, set title(value) { title = String(value ?? ''); ever.push({ name, value: title }); },
            classList: { add() { }, remove() { }, toggle() { }, contains: () => false },
            setAttribute: (key, value) => { attributes[key] = String(value); ever.push({ name, value: String(value) }); }, toggleAttribute() { }, removeAttribute() { },
            replaceChildren: (...nodes) => { children.length = 0; content = ''; children.push(...nodes); },
            append: (...nodes) => { children.push(...nodes); nodes.filter((node) => typeof node === 'string').forEach((value) => ever.push({ name, value })); },
            appendChild: (node) => { children.push(node); return node; },
            insertRow: () => { const row = element('tr'); children.push(row); return row; },
            insertCell: () => { const cell = element('td'); children.push(cell); return cell; },
            addEventListener() { }, focus() { }, closest: () => self, querySelector: () => ({ value: 'token' }), querySelectorAll: () => [] };
        all.push(self); return self;
    };
    const get = (key) => { if (!byId.has(key)) byId.set(key, element(`#${key}`)); return byId.get(key); };
    return { all, get, element, ever };
};
const written = (node) => [node.textContent, node.title, ...Object.values(node.attributes),
    ...node.children.map((child) => typeof child === 'string' ? child : written(child))].flat(Infinity).filter((value) => typeof value === 'string' && value !== '');

const L10n = { unavailable: 'unavailable', nameUnavailable: 'nameUnavailable', nameNotFound: 'nameNotFound', oldRecord: 'oldRecord', unknown: 'unknown',
    notFound: 'notFound', validationError: 'validationError', accessDenied: 'accessDenied', persistenceUnavailable: 'persistenceUnavailable',
    invalidTransition: 'invalidTransition', supportReference: 'supportReference', transition: 'transition', capturePod: 'capturePod',
    statuses: { Dispatched: 'status:Dispatched' }, dispatchStates: {}, inventoryCodes: {}, skuLevels: {}, confirmTitle: 'confirmTitle', confirmAction: 'confirmAction' };

const detail = () => ({ shipmentId, shipmentNumber: `SHP-${shipmentId.replaceAll('-', '')}`, status: 'Dispatched', dispatchState: 'None',
    lifecycleCorrelationId: ids.root, carrierId: ids.carrier, loadId: ids.load, sourceDocumentId: 'SO-900', shipToReference: 'CUST-100/ADDR-2',
    warehouseReferenceId: ids.warehouse, warehouse: { state: 'unavailable', reference: ids.warehouse },
    customer: { state: 'unavailable', reference: ids.customer }, plannedShipAt: '2026-11-19T08:00:00Z', plannedDeliverAt: null,
    lines: [{ lineNumber: '1', itemId: ids.item, skuId: ids.sku, lotId: ids.lot, fromLocationId: ids.location, quantity: '2.000', uomId: 'EA',
        issueTransactionId: ids.issue, sku: { state: 'unavailable', reference: ids.sku }, lot: { state: 'unavailable', reference: ids.lot },
        fromLocation: { state: 'unavailable', reference: ids.location }, fefoBypassReason: null }],
    pod: null });

const page = async ({ post } = {}) => {
    const d = dom();
    const host = d.get('shipment-details'); host.dataset = { shipmentId, legalEntityId };
    d.get('shipment-permissions').textContent = JSON.stringify({ canDispatch: true, canCancel: true, canCapturePod: true });
    const response = (status, body) => ({ ok: status >= 200 && status < 300, status, json: async () => body, clone() { return this; }, headers: { get: () => null } });
    const fetch = async (url, options = {}) => options.method === 'POST' ? post(response)
        : String(url).includes('/legal-entities') ? response(503, null) : response(200, detail());
    const document = { getElementById: d.get, querySelector: () => d.element('query'), querySelectorAll: () => [],
        createElement: (name) => d.element(name), createTextNode: (text) => String(text), addEventListener() { }, documentElement: { lang: 'en' } };
    let confirmed = Promise.resolve();
    const window = { L10n, showToast() { }, showConfirm: (_, execute) => { confirmed = execute(); } };
    const offcanvas = { getInstance: () => null, getOrCreateInstance: () => ({ show() { } }) };
    const context = vm.createContext({ document, window, Intl, crypto, fetch, bootstrap: { Offcanvas: offcanvas }, Option: function () { } });
    const details = vm.runInContext(`${source}\n;ShipmentDetails`, context);
    details.init(); for (let i = 0; i < 30; i++) await new Promise((resolve) => setImmediate(resolve));
    const send = async (kind, payload) => { await details.send(kind, payload, d.element('form'), 'transitionAlert'); await confirmed; };
    const texts = (except = []) => d.all.filter((node) => !except.includes(node.name)).flatMap(written);
    const ever = (except = []) => d.ever.filter((entry) => !except.includes(entry.name));
    return { d, send, texts, ever };
};
const text = (p, key) => written(p.d.get(key)).join('');

test('the page loaded: the status, the source and the line were rendered', async () => {
    const p = await page();
    assert.equal(text(p, 'detailStatus'), 'status:Dispatched');
    assert.equal(text(p, 'detailSource'), 'SO-900');
    assert.equal(p.d.get('detailLines').children.length, 1);
    assert.equal(p.d.get('detailLines').children[0].children.length, 7);
});

test('no text, title or attribute the page writes holds a GUID', async () => {
    const p = await page();
    const hits = p.texts().filter((value) => guid.test(value));
    assert.deepEqual(hits, []);
    assert.deepEqual(p.ever().filter((entry) => guid.test(entry.value)), []);
    // The shipment number is the one id-like text (SHP-{id:N}, until the SHP record-code follow-up); nothing else is.
    assert.match(text(p, 'shipmentNumber'), /^SHP-[0-9a-f]{32}$/);
    assert.deepEqual(p.texts(['#shipmentNumber']).filter((value) => bare.test(value)), []);
});

test('an unresolved warehouse, SKU, lot and location show only the localized "name unavailable" text', async () => {
    const p = await page();
    assert.equal(text(p, 'detailWarehouse'), 'nameUnavailable');
    assert.equal(text(p, 'detailCustomer'), 'nameUnavailable');
    const cells = p.d.get('detailLines').children[0].children.map((cell) => written(cell).join(''));
    assert.deepEqual(cells, ['1', 'nameUnavailable', 'nameUnavailable', 'nameUnavailable', '2.000', 'EA', '—']);
});

test('the lifecycle root, the carrier and the load are written to no cell', async () => {
    const p = await page();
    const everything = p.texts().join('\n');
    for (const value of [ids.root, ids.carrier, ids.load]) assert.ok(!everything.includes(value));
    for (const cell of ['detailRoot', 'detailCarrier', 'detailLoad']) assert.ok(!p.d.all.some((node) => node.name === `#${cell}`), `${cell} is still filled`);
});

test('after a failed action the support reference is in the alert, labelled, and in no data cell', async () => {
    const p = await page({ post: (response) => response(422, { error: { code: 'INVALID_SHIPMENT_TRANSITION', correlationId: ids.support }, contractVersion: 'v1' }) });
    await p.send('transition', { targetStatus: 'InTransit', occurredAt: '2026-11-19T08:00:00.000Z' });
    assert.equal(text(p, 'transitionAlert'), `invalidTransition supportReference: ${ids.support}`);
    assert.deepEqual(p.texts(['#transitionAlert']).filter((value) => guid.test(value)), []);
    // Not even for a moment: the reload after the failed action must not be what removes it from a cell.
    assert.deepEqual(p.ever(['#transitionAlert']).filter((entry) => guid.test(entry.value)), []);
    assert.deepEqual(p.ever().filter((entry) => guid.test(entry.value)).map((entry) => entry.name), ['#transitionAlert']);
});
