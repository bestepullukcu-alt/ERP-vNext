// MOD-0168-FU02 DL-1 (AC-42) — the pre-order form's PRODUCTION scripts (commercial-rules, preorders-core, preorders-ui, form.js)
// in their own vm context, on a small stand-in page and a stand-in CRM that keeps one order with the server's own rules: a stale
// version is 409, a save that changes the depot or the lines drops the signature, a submission that finds another distributor
// drops it, saves the draft and answers 422. No jsdom, so the same scenarios run in vitest and in PreOrderFormSignatureWebTests.
'use strict';

const fs = require('fs');
const path = require('path');
const vm = require('vm');

const scripts = path.resolve(__dirname, '..', 'wwwroot/assets/js/Commercial');
const wait = (ms) => new Promise((resolve) => setTimeout(resolve, ms));
const REASON = 'the distributor changed: sign again';

/** The canvas remembers its strokes; setting its width empties it, as in a browser. */
function element(id) {
    const classes = new Set();
    const listeners = {};
    let strokes = [];
    let width = 0;
    return {
        id, attrs: {}, value: '', innerHTML: '', textContent: '', disabled: false,
        get width() { return width; }, set width(v) { width = v; strokes = []; },
        classList: {
            add: (c) => classes.add(c), remove: (c) => classes.delete(c), contains: (c) => classes.has(c),
            toggle: (c, on) => ((on === undefined ? !classes.has(c) : on) ? classes.add(c) : classes.delete(c))
        },
        getAttribute(n) { return n in this.attrs ? this.attrs[n] : null; },
        setAttribute(n, v) { this.attrs[n] = String(v); },
        addEventListener(n, f) { (listeners[n] = listeners[n] || []).push(f); },
        fire(n, e) { return Promise.all((listeners[n] || []).map((f) => f(e || { target: this }))); },
        querySelector: () => null, querySelectorAll: () => [], closest: () => null, scrollIntoView() {}, setPointerCapture() {},
        getBoundingClientRect: () => ({ left: 0, top: 0, width: 300, height: 120 }),
        getContext: () => ({ scale() {}, beginPath() {}, moveTo() {}, stroke() {}, lineTo: (x) => strokes.push(x) }),
        toDataURL: () => 'drawing:' + strokes.join('-')
    };
}

function open(saved) {
    const els = {};
    const byId = (id) => els[id] || (els[id] = element(id));
    const picks = {};
    const calls = [];
    const crm = {
        order: Object.assign({
            id: 'o1', code: 'MG-ORD-000001', status: 'draft', version: 5, submissionNo: 0, seller: { name: 'GM' }, countryCode: 'TR', localCurrencyCode: 'TRY',
            pharmacy: { accountId: 'p1', name: 'Pharmacy' }, depot: { accountId: 'd1', name: 'Depot 1' }, lines: [{ skuId: 's1', sku: { name: 'SKU 1' }, quantity: 10 }],
            signature: { signerName: 'First Signer', signedAt: '2026-12-28T09:00:00Z' }, events: [], can: { edit: true }
        }, saved),
        distributorChanged: false, previewFails: false
    };
    const answer = (status, body) => ({ ok: status < 300, status, text: () => Promise.resolve(JSON.stringify(body)) });
    const fail = (status, code) => answer(status, { errors: [code] });
    const fetch = async (url, options) => {
        const body = options.body ? JSON.parse(options.body) : null;
        calls.push({ method: options.method, url: url.replace('/Commercial/PreOrders/api', ''), body });
        const o = crm.order;
        const stale = body && body.expectedVersion != null && body.expectedVersion !== o.version;
        if (url.endsWith('/context')) return answer(200, { data: { priceMode: 'quantity', legalEntityName: 'GM' } });
        if (url.includes('/list?')) return answer(200, { data: { items: [] } });
        if (url.endsWith('/preview')) return crm.previewFails ? fail(503, 'pre_order_context_unavailable') : answer(200, { data: { mode: 'quantity', outcome: 'ok', lines: [] } });
        if (stale) return fail(409, 'pre_order_stale_version');
        if (options.method === 'PUT') {
            const lines = body.lines.map((l) => ({ skuId: l.skuId, sku: { name: l.skuId }, quantity: l.quantity }));
            const same = JSON.stringify(lines.map((l) => [l.skuId, l.quantity])) === JSON.stringify(o.lines.map((l) => [l.skuId, l.quantity]));
            crm.order = Object.assign({}, o, {
                version: o.version + 1, lines, depot: { accountId: body.depotAccountId, name: body.depotAccountId },
                signature: same && o.depot.accountId === body.depotAccountId ? o.signature : null
            });
        } else if (url.endsWith('/signature')) {
            crm.order = Object.assign({}, o, { version: o.version + 1, signature: { signerName: body.signerName, signedAt: '2026-12-28T10:00:00Z', image: body.imageBase64 } });
        } else if (url.endsWith('/submit')) {
            if (crm.distributorChanged) {
                crm.distributorChanged = false;
                crm.order = Object.assign({}, o, { version: o.version + 1, signature: null });
                return fail(422, 'pre_order_signature_required');
            }
            crm.order = Object.assign({}, o, { version: o.version + 1, status: 'pending_approval' });
        }
        return answer(200, { data: crm.order });
    };

    const jQuery = (el) => {
        const api = {
            select2: () => api, trigger: () => api, hasClass: () => false,
            on: (name, handler) => { if (name === 'select2:select') picks[el.id] = handler; return api; }
        };
        return api;
    };
    jQuery.fn = { select2: true };
    let ready = null;
    const window = {
        jQuery, fetch, setTimeout, clearTimeout, console, URLSearchParams, location: { href: '' }, history: { replaceState() {} }, addEventListener() {},
        requestAnimationFrame: (f) => f(), getComputedStyle: () => ({ color: 'black' }), showToast() {}, sessionStorage: { setItem() {} },
        L10n: { SignAgainDistributor: REASON, Err_generic: 'generic', Err_unavailable: 'unavailable', Err_conflict: 'conflict' },
        document: { getElementById: byId, addEventListener: (n, f) => { ready = f; }, documentElement: { lang: 'en' } }
    };
    window.window = window;
    const root = byId('po-root');
    root.attrs = { 'data-screen': 'edit', 'data-order-id': 'o1', 'data-can-submit': 'true' };
    byId('po-pharmacy');
    vm.createContext(window);
    ['commercial-rules.js', 'PreOrders/preorders-core.js', 'PreOrders/preorders-ui.js', 'PreOrders/form.js']
        .forEach((f) => vm.runInContext(fs.readFileSync(path.join(scripts, f), 'utf8'), window, { filename: f }));

    const page = {
        crm, calls, REASON,
        visible: (id) => !byId(id).classList.contains('d-none'),
        el: byId,
        count: (method, end) => calls.filter((c) => c.method === method && c.url.endsWith(end)).length,
        last: (end) => calls.filter((c) => c.url.endsWith(end)).pop(),
        /** Longer than the form's own delay before it asks the preview. */
        settle: () => wait(520),
        click: async (id) => { if (byId(id).disabled) return false; await byId(id).fire('click'); await wait(5); return true; },
        draw: async (x, name) => {
            const canvas = byId('po-sign-canvas');
            await canvas.fire('pointerdown', { clientX: 0, clientY: 0, pointerId: 1 });
            await canvas.fire('pointermove', { clientX: x, clientY: 1 });
            await canvas.fire('pointerup', {});
            byId('po-signer').value = name;
            await byId('po-signer').fire('input');
        },
        pickDepot: (id) => picks['po-depot']({ params: { data: { id, text: id } } }),
        /** The quantity input of the first line, typed over. */
        type: (quantity) => {
            const key = /data-key="([^"]+)"/.exec(byId('po-lines').innerHTML)[1];
            return byId('po-lines').fire('input', { target: { value: String(quantity), getAttribute: () => key, classList: { contains: (c) => c === 'po-qty', toggle() {} } } });
        }
    };
    return Promise.resolve(ready()).then(() => wait(5)).then(() => page);
}

/** What a scenario found, as plain data. */
const look = (page) => ({
    alert: page.el('po-alert').textContent, alertVisible: page.visible('po-alert'), padOpen: page.visible('po-sign-pad'), signedShown: page.visible('po-signed'),
    signer: page.el('po-signer').value, drawing: page.el('po-sign-canvas').toDataURL(), saveOpen: !page.el('po-sign-save').disabled,
    sendOpen: !page.el('po-send').disabled, version: page.crm.order.version, signedBy: (page.crm.order.signature || {}).signerName || null
});

const scenarios = {
    /** AC-42: 422 → the draft is read again → a new signature and the submission go with the new version. */
    refused: async () => {
        const page = await open({ signature: null });
        await page.draw(2, 'First Signer');                         // signed on this page: the drawing is still on the pad
        await page.click('po-sign-save');
        const out = { start: look(page) };
        page.crm.distributorChanged = true;
        await page.click('po-send');
        out.after = look(page);
        out.reads = page.count('GET', '/orders/o1');
        await page.settle();                                       // the preview has answered since
        out.previews = page.count('POST', '/preview');
        out.later = look(page);
        out.emptySaved = await page.click('po-sign-save');
        await page.draw(7, 'Second Signer');
        out.signed = await page.click('po-sign-save');
        out.signature = page.last('/signature').body;
        out.reasonGone = look(page);
        out.sent = await page.click('po-send');
        out.submitVersion = page.last('/submit').body.expectedVersion;
        out.status = page.crm.order.status;
        out.saves = page.count('PUT', '/orders/o1');
        return out;
    },
    /** The preview's own message comes and goes; the reason is still there after it. */
    previewError: async () => {
        const page = await open();
        page.crm.distributorChanged = true;
        page.crm.previewFails = true;
        await page.click('po-send');
        await page.settle();
        const during = look(page);
        page.crm.previewFails = false;
        await page.el('po-note').fire('input');
        await page.settle();
        return { during, after: look(page) };
    },
    /** F-29 / F-33: a signed draft, the depot (or a line) changes, a new signature is drawn, "save signature" saves both. */
    changed: async (what) => {
        const page = await open();
        const out = { start: look(page) };
        await page.draw(3, 'Old Drawing');                          // drawn for the old order, never saved
        if (what === 'depot') { page.pickDepot('d2'); } else { await page.type(12); }
        out.after = look(page);
        await page.draw(9, 'New Signer');
        out.signed = await page.click('po-sign-save');
        const sent = page.last('/signature');
        out.signature = sent && sent.body;
        out.saves = page.count('PUT', '/orders/o1');
        out.end = look(page);
        out.sent = await page.click('po-send');
        out.status = page.crm.order.status;
        return out;
    },
    /** A change that the pharmacist did not sign for keeps the signature and the drawing. */
    untouched: async () => {
        const page = await open();
        await page.el('po-note').fire('input');
        page.pickDepot('d1');                                       // the same depot again
        const signed = look(page);
        const draft = await open({ signature: null });
        await draft.draw(4, 'Signer');
        await draft.el('po-note').fire('input');
        return { signed, drawing: look(draft) };
    }
};

module.exports = { open, look, scenarios, REASON };
