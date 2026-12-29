// MOD-0168-FU02 DL-1 (AC-42) — the pre-order form's PRODUCTION scripts (commercial-rules, preorders-core, preorders-ui, form.js)
// in their own vm context, on a small stand-in page and a stand-in CRM that keeps one order with the server's own rules: a stale
// version is 409, a save that changes the depot, the pharmacy or the lines — or finds another distributor above the depot — drops
// the signature, a submission that finds another distributor drops it, saves the draft and answers 422. No jsdom, so the same scenarios run in vitest and in PreOrderFormSignatureWebTests.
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

function open(saved, attributes) {
    const els = {};
    const byId = (id) => els[id] || (els[id] = element(id));
    const picks = {};
    const calls = [];
    const crm = {
        order: Object.assign({
            id: 'o1', code: 'MG-ORD-000001', status: 'draft', version: 5, submissionNo: 0, seller: { name: 'GM' }, countryCode: 'TR', localCurrencyCode: 'TRY',
            pharmacy: { accountId: 'p1', name: 'Pharmacy' }, depot: { accountId: 'd1', name: 'Depot 1' }, distributor: { accountId: 'v1' }, lines: [{ skuId: 's1', sku: { name: 'SKU 1' }, quantity: 10 }],
            signature: { signerName: 'First Signer', signedAt: '2026-12-28T09:00:00Z' }, events: [], can: { edit: true }
        }, saved),
        /** Who sells through each depot today. */
        sellers: { d1: 'v1', d2: 'v1', d3: 'v2' },
        previewFails: false, readFails: false, submitError: null,
        /** The preview's own answer ({ status, body }), the reason the user writes and the answer to the page's question. */
        preview: null, reason: null, confirms: true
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
        if (url.endsWith('/preview') && crm.preview) return answer(crm.preview.status, crm.preview.body);
        if (url.endsWith('/preview')) return crm.previewFails ? fail(503, 'pre_order_context_unavailable') : answer(200, { data: { mode: 'quantity', outcome: 'ok', lines: [] } });
        if (options.method === 'GET' && crm.readFails) return fail(503, 'pre_order_context_unavailable');
        if (stale) return fail(409, 'pre_order_stale_version');
        if (options.method === 'PUT') {
            const seller = crm.sellers[body.depotAccountId];
            const lines = body.lines.map((l) => ({ skuId: l.skuId, sku: { name: l.skuId }, quantity: l.quantity }));
            const same = JSON.stringify(lines.map((l) => [l.skuId, l.quantity])) === JSON.stringify(o.lines.map((l) => [l.skuId, l.quantity]));
            crm.order = Object.assign({}, o, {
                version: o.version + 1, lines, note: body.note, depot: { accountId: body.depotAccountId, name: body.depotAccountId },
                pharmacy: { accountId: body.pharmacyAccountId, name: 'Pharmacy' }, distributor: { accountId: seller },
                signature: same && o.depot.accountId === body.depotAccountId && o.pharmacy.accountId === body.pharmacyAccountId
                    && (!o.distributor || o.distributor.accountId === seller) ? o.signature : null // the first distributor of an old draft is no change
            });
        } else if (url.endsWith('/signature')) {
            crm.order = Object.assign({}, o, { version: o.version + 1, signature: { signerName: body.signerName, signedAt: '2026-12-28T10:00:00Z', image: body.imageBase64 } });
        } else if (url.endsWith('/discard')) {
            crm.order = Object.assign({}, o, { version: o.version + 1, status: 'discarded' });
        } else if (url.endsWith('/submit')) {
            if (crm.submitError) return fail(422, crm.submitError);
            const seller = crm.sellers[o.depot.accountId];
            if (seller !== o.distributor.accountId) {
                crm.order = Object.assign({}, o, { version: o.version + 1, signature: null, distributor: { accountId: seller } });
                return fail(422, 'pre_order_signature_required');
            }
            crm.order = Object.assign({}, o, { version: o.version + 1, status: 'pending_approval' });
        }
        return answer(200, { data: crm.order });
    };

    const jQuery = (el) => {
        const api = {
            select2: () => api, trigger: () => api, hasClass: () => false,
            on: (name, handler) => { if (name === 'select2:select') picks[el.id || 'sku'] = handler; return api; }
        };
        return api;
    };
    jQuery.fn = { select2: true };
    let ready = null;
    const asked = [];
    const window = {
        jQuery, fetch, setTimeout, clearTimeout, console, URLSearchParams, location: { href: '' }, history: { replaceState() {} }, addEventListener() {},
        showConfirm: (title, yes, o) => { asked.push((o || {}).subtext); if (crm.confirms) return yes(); }, requestAnimationFrame: (f) => f(), getComputedStyle: () => ({ color: 'black' }), showToast() {}, sessionStorage: { setItem() {} },
        L10n: { SignAgainDistributor: REASON, Err_generic: 'generic', Err_unavailable: 'unavailable', Err_conflict: 'conflict', OrderDepotGone: 'DEPOT GONE', CancelOnlyConfirm: 'ONLY CANCEL?' },
        document: { getElementById: byId, addEventListener: (n, f) => { ready = f; }, documentElement: { lang: 'en' } }
    };
    window.window = window;
    const root = byId('po-root');
    root.attrs = { 'data-screen': 'edit', 'data-order-id': 'o1', 'data-can-submit': 'true', ...attributes };
    // the lines are drawn as HTML: their product inputs and remove buttons are found in it
    const keys = () => Array.from(byId('po-lines').innerHTML.matchAll(/class="po-line" data-key="([^"]+)"/g), (m) => m[1]);
    byId('po-lines').querySelectorAll = () => keys().map((key) => ({ getAttribute: () => key }));
    vm.createContext(window);
    ['commercial-rules.js', 'PreOrders/preorders-core.js', 'PreOrders/preorders-ui.js', 'PreOrders/form.js']
        .forEach((f) => vm.runInContext(fs.readFileSync(path.join(scripts, f), 'utf8'), window, { filename: f }));

    window.PreOrdersUi.askReason = () => Promise.resolve(crm.reason);

    const page = {
        crm, calls, asked, REASON,
        visible: (id) => !byId(id).classList.contains('d-none'),
        el: byId,
        count: (method, end) => calls.filter((c) => c.method === method && c.url.endsWith(end)).length,
        last: (end) => calls.filter((c) => c.url.endsWith(end)).pop(),
        /** The seller above every depot of the first distributor is another one from now on. */
        moveSeller: () => { crm.sellers = { d1: 'v2', d2: 'v2', d3: 'v2' }; },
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
        pickPharmacy: (id) => picks['po-pharmacy']({ params: { data: { id, text: id } } }),
        /** Another product on the last line. */
        pickSku: (id) => picks.sku({ params: { data: { id, text: id } } }),
        removeLine: () => { const button = { getAttribute: () => keys()[0] }; return byId('po-lines').fire('click', { target: { closest: () => button } }); },
        note: async (text) => { byId('po-note').value = text; await byId('po-note').fire('input'); },
        /** The quantity input of the first line, typed over. */
        type: (quantity) => {
            const key = keys()[0];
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
        await page.settle();                                        // no preview is waiting any more
        const out = { start: look(page) };
        page.moveSeller();
        const before = page.calls.length;
        await page.click('po-send');
        out.after = look(page);
        out.reads = page.count('GET', '/orders/o1');
        await page.settle();
        out.calls = page.calls.slice(before).map((c) => c.method + ' ' + c.url); // everything asked from the submission on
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
        page.moveSeller();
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
        if (what === 'depot') { page.pickDepot('d2'); }
        if (what === 'pharmacy') { page.pickPharmacy('p2'); }
        if (what === 'product') { page.pickSku('s9'); }
        if (what === 'line') { await page.type(12); }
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
    /** A line is taken out of a signed draft of two. */
    removed: async () => {
        const page = await open({ lines: [{ skuId: 's1', sku: { name: 'SKU 1' }, quantity: 10 }, { skuId: 's2', sku: { name: 'SKU 2' }, quantity: 5 }] });
        await page.draw(3, 'Old Drawing');
        await page.removeLine();
        return look(page);
    },
    /**
     * The seller above the depot changes and the rep only SAVES (the CRM drops the signature with a 200). `how`: note = signed on this
     * page, then a note; sign = "sign again" was pressed, a new drawing is on the pad, "save signature" saves the draft first; draft =
     * the same with "save draft"; depot = the rep picks a depot of the other distributor and the pharmacist draws before the save.
     * The last one is meant to ask again (CT, F-33's first way): the form learns the new seller only from the save, so what was
     * drawn before it was not drawn for that seller — it stops, says why and wants a new drawing.
     * opened = signed before this page was opened, nothing on the pad; drawn / named = never signed, only a drawing or only a name.
     */
    resold: async (how) => {
        const page = await open(how === 'opened' ? {} : { signature: null });
        if (['drawn', 'named', 'opened'].includes(how)) {
            page.moveSeller();
            await page.note('Other note');
            if (how !== 'opened') { await page.draw(2, how === 'named' ? 'First Signer' : ''); }
            if (how === 'named') { await page.click('po-sign-clear'); }
            const before = look(page);
            await page.click('po-save');
            return { before, after: look(page) };
        }
        await page.draw(2, 'First Signer');
        await page.click('po-sign-save');
        if (how === 'depot') { page.pickDepot('d3'); } else { page.moveSeller(); await page.note('Other note'); }
        if (how === 'sign' || how === 'draft') { await page.click('po-resign'); }
        if (how !== 'note') { await page.draw(5, 'Early Signer'); }
        const out = { before: look(page) };
        const signatures = page.count('POST', '/signature');
        await page.click(how === 'note' || how === 'draft' ? 'po-save' : 'po-sign-save');
        await page.settle();
        out.after = look(page);
        out.sentEarly = page.count('POST', '/signature') - signatures;
        await page.draw(8, 'Second Signer');
        await page.click('po-sign-save');
        out.end = look(page);
        await page.click('po-send');
        out.status = page.crm.order.status;
        return out;
    },
    /** The same distributor: what was drawn after a change is still there after "save draft"; a draft nobody signed says nothing. */
    kept: async () => {
        const page = await open();
        await page.type(12);
        await page.draw(9, 'New Signer');
        await page.click('po-save');
        const out = { saved: look(page) };
        await page.click('po-sign-save');
        out.end = look(page);
        const plain = await open({ signature: null });
        plain.moveSeller();
        await plain.note('Other note');
        await plain.click('po-save');
        out.unsigned = look(plain);
        const old = await open({ distributor: null });               // from before FU02: signed, no distributor yet
        await old.note('Other note');
        await old.click('po-resign');
        await old.draw(6, 'New Signer');
        await old.click('po-save');
        out.old = look(old);
        return out;
    },
    /** "Sign again" opens an empty pad; it stays open while the rep writes and the preview answers, until the page has a new draft. */
    resign: async () => {
        const page = await open({ signature: null });
        await page.draw(2, 'First Signer');
        await page.click('po-sign-save');
        await page.click('po-resign');
        const out = { opened: look(page) };
        await page.draw(4, 'Second Signer');
        await page.note('Other note');
        await page.settle();
        out.later = look(page);
        out.button = page.visible('po-resign');
        await page.click('po-sign-save');
        out.end = look(page);
        out.buttonBack = page.visible('po-resign');
        const sent = await open({ status: 'pending_approval' });
        await sent.el('po-resign').fire('click');                    // the button is hidden on a sent order; even so nothing opens
        out.locked = look(sent);
        return out;
    },
    /** Another 422 is not about the signature. */
    otherError: async () => {
        const page = await open();
        page.crm.submitError = 'pre_order_depot_no_email';
        await page.click('po-send');
        return { after: look(page), reads: page.count('GET', '/orders/o1') };
    },
    /** The draft cannot be read after the 422; `how`: sign = the pharmacist signs again; typed = the rep goes on
        writing and saves the draft; overtaken = the same, but somebody else saved the draft meanwhile. */
    unread: async (how) => {
        const typed = how !== 'sign';
        const page = await open({ signature: null });
        await page.draw(2, 'First Signer');
        await page.click('po-sign-save');
        await page.settle();
        page.moveSeller();
        page.crm.readFails = true;
        await page.click('po-send');
        const out = { after: look(page), why: page.el('po-send-why').innerHTML };
        await page.settle();
        out.later = look(page);
        await page.draw(7, 'Second Signer');
        if (typed) { await page.note('Typed meanwhile'); }
        if (how === 'overtaken') { page.crm.order = Object.assign({}, page.crm.order, { version: page.crm.order.version + 1, note: 'Somebody else' }); }
        let from = page.calls.length;
        await page.click(typed ? 'po-save' : 'po-sign-save');       // still unreadable: only the read is tried
        out.again = page.calls.slice(from).map((c) => c.method + ' ' + c.url);
        out.stillUnread = look(page);
        page.crm.readFails = false;
        from = page.calls.length;
        if (typed) { await page.click('po-save'); out.saved = look(page); }
        if (how !== 'overtaken') { await page.click('po-sign-save'); }
        out.signedBy = page.calls.slice(from).map((c) => c.method + ' ' + c.url);
        out.signature = (page.last('/signature') || {}).body;
        out.end = look(page);
        out.note = page.crm.order.note || null;
        out.typed = page.el('po-note').value;
        await page.click('po-send');
        out.status = page.crm.order.status;
        return out;
    },
    /**
     * The same refusal, nothing typed, the pharmacist drew again — and the draft that is read at last is not the one the refusal
     * left: `lines` = another device saved other lines; the others are the CRM's own single version with one thing different in it
     * (`depot`, `pharmacy`, `quantity`, `seller` = the old seller again); `signed` = signed and saved elsewhere.
     */
    changedElsewhere: async (what) => {
        const page = await open({ signature: null });
        await page.draw(2, 'First Signer');
        await page.click('po-sign-save');
        await page.settle();
        page.moveSeller();
        page.crm.readFails = true;
        await page.click('po-send');
        await page.draw(7, 'Second Signer');
        await page.settle();                                        // no preview is waiting any more
        const o = page.crm.order;
        const more = [{ skuId: 's1', sku: { name: 'SKU 1' }, quantity: 500 }];
        page.crm.order = Object.assign({}, o, {
            lines: { version: o.version + 1, lines: more }, quantity: { lines: more }, depot: { depot: { accountId: 'd2', name: 'Depot 2' } },
            pharmacy: { pharmacy: { accountId: 'p2', name: 'Pharmacy 2' } }, seller: { distributor: { accountId: 'v1' } },
            signed: { version: o.version + 1, signature: { signerName: 'Elsewhere', signedAt: '2026-12-28T11:00:00Z' } }
        }[what]);
        page.crm.readFails = false;
        const from = page.calls.length;
        await page.click('po-sign-save');
        await page.settle();
        const out = { after: look(page), calls: page.calls.slice(from).map((c) => c.method + ' ' + c.url), quantity: /class="form-control po-qty"[^>]*value="(\d+)"/.exec(page.el('po-lines').innerHTML)[1] };
        await page.draw(8, 'Third Signer');
        await page.click('po-sign-save');
        out.end = look(page);
        return out;
    },
    /** The draft is discarded after a refusal whose draft could not be read: read first, and only the draft on the screen goes. */
    discarded: async (elsewhere) => {
        const page = await open();
        page.moveSeller();
        page.crm.readFails = true;
        await page.click('po-send');
        const ask = async () => { const from = page.calls.length; await page.click('po-discard'); return page.calls.slice(from).map((c) => c.method + ' ' + c.url); };
        const out = { unread: await ask() };
        page.crm.readFails = false;
        if (elsewhere) { page.crm.order = Object.assign({}, page.crm.order, { version: page.crm.order.version + 1, note: 'Somebody else' }); }
        out.read = await ask();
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
