// MOD-0183 r11 §26 R11-7 / CR-7 (DL-8) — the X-Correlation-Id of a Shipment Details command, run by Node against the
// SHIPPED details.js.
//
//   node --test frontend/Diten.Web.Tests/JavaScript/Node/shipment-details-intent.test.mjs
// ShipmentDetailActionTests.cs runs it from `dotnet test`. The page is loaded with a shipment whose lifecycleCorrelationId
// is a known value, then transitions and PODs are sent through the page's own send(); the fetch stub records the headers
// that left the page. The DOM is a stand-in that accepts every call: layout and texts are not measured here.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import vm from 'node:vm';

const repo = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '../../../..');
const source = readFileSync(path.join(repo, 'frontend/Diten.Web/wwwroot/assets/js/SupplyChain/Shipments/details.js'), 'utf8');

const uuid = /^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/;
const root = '11111111-2222-4333-8444-555555555555';
const shipmentId = 'aaaaaaaa-0000-4000-8000-000000000001';
const legalEntityId = 'bbbbbbbb-0000-4000-8000-000000000002';

// An element that accepts any read, write or call and is never a thenable.
const anything = new Proxy(function () { }, {
    get: (_, property) => property === 'then' ? undefined : property === Symbol.toPrimitive ? () => '' : anything,
    set: () => true,
    apply: () => anything
});

const page = (answers = {}) => {
    const posts = [];
    const detail = { shipmentId, shipmentNumber: 'SHP-1', status: 'Planned', dispatchState: 'None', lifecycleCorrelationId: root, lines: [], pod: null };
    const response = (status, body) => ({ ok: status >= 200 && status < 300, status, json: async () => body, clone() { return this; }, headers: { get: () => null } });
    const fetch = async (url, options = {}) => {
        if (options.method === 'POST') {
            posts.push({ url, headers: options.headers, body: options.body });
            return (answers.post || (() => response(200, { shipmentId, status: 'Dispatched', idempotentReplay: false })))(posts.length);
        }
        return String(url).includes('/legal-entities') ? response(503, null) : response(200, detail);
    };
    const host = { dataset: { shipmentId, legalEntityId } };
    const document = { getElementById: (id) => id === 'shipment-details' ? host : anything, querySelector: () => anything,
        querySelectorAll: () => [], createElement: () => anything, createTextNode: () => anything, addEventListener: () => { },
        documentElement: { lang: 'en' } };
    let confirmed = Promise.resolve();
    const window = { L10n: { statuses: {}, dispatchStates: {}, inventoryCodes: {} }, showToast: () => { },
        showConfirm: (_, execute) => { confirmed = execute(); } };
    const context = vm.createContext({ document, window, Intl, crypto, fetch, bootstrap: anything, Option: function () { } });
    const details = vm.runInContext(`${source}\n;ShipmentDetails`, context);
    const send = async (kind, payload) => { await details.send(kind, payload, anything, 'alert'); await confirmed; return posts.at(-1); };
    const loaded = async () => { details.init(); for (let i = 0; i < 20; i++) await new Promise((resolve) => setImmediate(resolve)); };
    return { send, loaded, posts, response };
};
const correlation = (post) => post.headers['X-Correlation-Id'];
const key = (post) => post.headers['Idempotency-Key'];

test('a command carries a UUID minted for its intent, never the lifecycle root the page loaded', async () => {
    const p = page(); await p.loaded();
    const post = await p.send('transition', { targetStatus: 'Dispatched', occurredAt: '2026-11-19T08:00:00.000Z' });
    assert.equal(p.posts.length, 1);
    assert.match(correlation(post), uuid);
    assert.notEqual(correlation(post), root);
    assert.notEqual(correlation(post), key(post));
    assert.ok(post.url.includes(`/SupplyChain/Shipments/api/${shipmentId}/transition`));
});

test('a retry of the same intent keeps its correlation and its key', async () => {
    const p = page(); await p.loaded();
    const payload = { targetStatus: 'Dispatched', occurredAt: '2026-11-19T08:00:00.000Z' };
    const first = await p.send('transition', payload);
    const retry = await p.send('transition', { ...payload });
    assert.equal(p.posts.length, 2);
    assert.equal(correlation(retry), correlation(first));
    assert.equal(key(retry), key(first));
    assert.equal(retry.body, first.body);
});

test('another payload is another intent: a new correlation and a new key', async () => {
    const p = page(); await p.loaded();
    const first = await p.send('transition', { targetStatus: 'Dispatched', occurredAt: '2026-11-19T08:00:00.000Z' });
    const other = await p.send('transition', { targetStatus: 'Cancelled', occurredAt: '2026-11-19T08:00:00.000Z' });
    assert.match(correlation(other), uuid);
    assert.notEqual(correlation(other), correlation(first));
    assert.notEqual(key(other), key(first));
    assert.notEqual(correlation(other), root);
});

test('transition and POD are separate intents, and neither sends the root', async () => {
    const p = page(); await p.loaded();
    const transition = await p.send('transition', { targetStatus: 'InTransit', occurredAt: '2026-11-19T08:00:00.000Z' });
    const pod = await p.send('pod', { recipientName: 'R', receivedAt: '2026-11-19T09:00:00.000Z', evidenceReferenceIds: ['e'], note: null });
    assert.ok(pod.url.includes(`/SupplyChain/Shipments/api/${shipmentId}/pod`));
    assert.match(correlation(pod), uuid);
    assert.notEqual(correlation(pod), correlation(transition));
    assert.notEqual(correlation(pod), root);
    assert.equal(correlation(await p.send('transition', { targetStatus: 'InTransit', occurredAt: '2026-11-19T08:00:00.000Z' })), correlation(transition));
});

test('a command is sent before the page has loaded a shipment: the root is not needed', async () => {
    const p = page();
    const post = await p.send('transition', { targetStatus: 'Planned', occurredAt: '2026-11-19T08:00:00.000Z' });
    assert.equal(p.posts.length, 1);
    assert.match(correlation(post), uuid);
});

test('IDEMPOTENCY_KEY_REUSED drops the intent: the next send mints a new key and a new correlation', async () => {
    const p = page();
    const refused = page({ post: (n) => n === 1 ? p.response(409, { error: { code: 'IDEMPOTENCY_KEY_REUSED' } }) : p.response(200, { idempotentReplay: false }) });
    await refused.loaded();
    const payload = { targetStatus: 'Dispatched', occurredAt: '2026-11-19T08:00:00.000Z' };
    const first = await refused.send('transition', payload);
    const second = await refused.send('transition', payload);
    assert.equal(refused.posts.length, 2);
    assert.notEqual(key(second), key(first));
    assert.notEqual(correlation(second), correlation(first));
    assert.match(correlation(second), uuid);
});
