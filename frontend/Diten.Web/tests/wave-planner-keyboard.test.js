// MOD-0180 DL-4 — the wave screens' browser logic measured on the PRODUCTION scripts in jsdom (WP-0180-DL4 §4; pack §8.15, §11):
//  - AC-45: the planner works with the keyboard alone — Enter adds to the target wave, Shift+Enter chooses the wave, Delete removes — and a drop,
//    the "Ekle" button and the keys all send the SAME write (URL, method, If-Match = the wave's ETag, a fresh Idempotency-Key); every result is
//    written to the aria-live region; an order whose reservation is pending is grey, says why and can never be added.
//  - AC-44 (script half): on a narrow screen the rows are not draggable and a drop does nothing; the "Ekle" button still works.
//  - AC-43 (script half): 503 → the board's error text, an empty warehouse → the empty words, 409 WAVE_CONFLICT → the conflict sentence + a re-read.
//  - AC-46 (script half): the cutoff shows the warehouse's clock, and the reader's clock next to it only when the two differ.
// The live measurements (375 px scrollWidth, a real 503, the real clocks) are the live tour's.
const fs = require('fs');
const path = require('path');

const root = path.resolve(__dirname, '..');
const plannerSource = fs.readFileSync(path.join(root, 'wwwroot/assets/js/Warehouse/WavePlanner/planner.js'), 'utf8');
const wavesL10nSource = fs.readFileSync(path.join(root, 'wwwroot/assets/js/Warehouse/Waves/index.l10n.js'), 'utf8');
const flush = async (turns = 8) => { for (let i = 0; i < turns; i++) await new Promise((resolve) => setTimeout(resolve, 0)); };

const WAREHOUSE = 'a2222222-0000-0000-0000-000000000002';
const WAVE_1 = 'b1111111-0000-0000-0000-000000000001';
const WAVE_2 = 'b1111111-0000-0000-0000-000000000002';
const OUT_A = 'a3333333-0000-0000-0000-00000000000a';
const OUT_B = 'a3333333-0000-0000-0000-00000000000b';
const OUT_PENDING = 'a3333333-0000-0000-0000-00000000000c';
const OUT_IN_WAVE = 'a3333333-0000-0000-0000-00000000000d';
const KEY = /^[0-9a-f]{8}-[0-9a-f]{4}-4[0-9a-f]{3}-[89ab][0-9a-f]{3}-[0-9a-f]{12}$/;

const WORDS = {
    'Planner.Action.Add': 'Ekle', 'Planner.Action.ChooseTarget': 'Dalga Seç', 'Planner.Action.SelectTarget': 'Hedef Yap', 'Planner.Action.Remove': 'Çıkar',
    'Planner.Ineligible.AllocationPending': 'Rezervasyonu henüz bitmedi — eklenemez.', 'Planner.Counts': '{0} satır · {1} toplama', 'Planner.WeightVolume': 'ağırlık / hacim —',
    'Planner.Fill': '{0} sipariş · {1} satır', 'Planner.Cutoff': 'Kesim {0} ({1})', 'Planner.TargetBadge': 'Hedef dalga', 'Planner.TargetIs': 'Hedef dalga: {0}',
    'Planner.NoTarget': 'Önce bir hedef dalga seçin.', 'Planner.ChooserLabel': 'Şu dalgaya ekle', 'Planner.ChooserPlaceholder': 'Dalga seçin…',
    'Planner.RemoveLabel': '{0} siparişini dalgadan çıkar', 'Planner.Added': '{0}, {1} dalgasına eklendi.', 'Planner.Removed': '{0}, {1} dalgasından çıkarıldı.',
    'Planner.EmptyCandidates': 'Dalgaya girmemiş sipariş yok.', 'Planner.EmptyWaves': 'Bu depoda Taslak dalga yok.', 'Planner.EmptyOrders': 'Henüz sipariş yok.',
    SelectWarehouse: 'Dalgaları görmek için bir depo seçin.', 'Planner.SelectWarehouseOrders': 'Siparişleri görmek için bir depo seçin.', Loading: 'Yükleniyor…', 'Wave.Type.Cargo': 'Kargo', 'Wave.Error.Generic': 'Bir şeyler ters gitti.',
    'Wave.LimitWarning.MaxOrders': 'Dalgada {0} sipariş var; sınırı {1}.'
};

const candidate = (id, number, extra) => Object.assign({
    outboundId: id, outboundNumber: number, shipTo: { name: 'Eczane A', country: 'tr', city: 'Ankara' }, lineCount: 3, allocationCount: 4, plannedTaskCount: 5,
    createdAt: '2026-11-18T08:00:00.000Z', eligible: true
}, extra);
const wave = (id, number, version, extra) => Object.assign({
    waveId: id, number, waveType: 'Cargo', cutoffLocal: '2026-11-20T14:30', timeZoneId: 'Europe/Istanbul', orderCount: 1, lineCount: 3, status: 'Draft', version,
    etag: `W/"${version}"`
}, extra);
const reply = (status, json) => ({ ok: status >= 200 && status < 300, status, json: async () => json });

// A same-origin proxy that answers the board's reads from `world` and records every request; `writes` scripts the answers of the two writes.
function proxy(world, writes = []) {
    const calls = [];
    const fetchMock = vi.fn(async (url, init = {}) => {
        const method = init.method || 'GET';
        calls.push({ url, method, headers: init.headers || {}, body: init.body ? JSON.parse(init.body) : null });
        if (method === 'POST') {
            const scripted = writes.shift();
            if (scripted) return reply(scripted.status, scripted.json);
            const waveId = url.split('/').pop();
            const outboundId = JSON.parse(init.body).outboundIds[0];
            const target = world.waves.find((w) => w.waveId === waveId);
            if (url.includes('/add-orders/')) {
                const moved = world.candidates.find((c) => c.outboundId === outboundId);
                world.candidates = world.candidates.filter((c) => c.outboundId !== outboundId);
                world.orders[waveId] = (world.orders[waveId] || []).concat([{ outboundId, outboundNumber: moved.outboundNumber, state: 'Planned' }]);
            } else {
                const gone = world.orders[waveId].find((o) => o.outboundId === outboundId);
                world.orders[waveId] = world.orders[waveId].filter((o) => o.outboundId !== outboundId);
                world.candidates = world.candidates.concat([candidate(outboundId, gone.outboundNumber)]);
            }
            target.version += 1;
            target.etag = `W/"${target.version}"`;
            target.orderCount = world.orders[waveId].length;
            return reply(200, { success: true, wave: Object.assign({}, target), orders: [{ outboundId, outcome: 'Added' }], message: 'ok' });
        }
        if (url.includes('/candidates')) return world.down ? reply(503, { error: { code: 'WAVE_INVENTORY_UNAVAILABLE', message: 'Stok servisine ulaşılamadı.' } })
            : reply(200, { items: world.candidates.slice(), total: world.candidates.length });
        if (url.includes('/waves?')) return reply(200, { items: world.waves.map((w) => Object.assign({}, w)), total: world.waves.length });
        if (url.includes('/orders/')) return reply(200, { items: (world.orders[url.split('/').pop()] || []).slice(), total: 0 });
        return reply(404, {});
    });
    vi.stubGlobal('fetch', fetchMock);
    return calls;
}

function world() {
    return {
        candidates: [candidate(OUT_A, 'GMG-OUT-000001'), candidate(OUT_B, 'GMG-OUT-000002'),
            candidate(OUT_PENDING, 'GMG-OUT-000003', { eligible: false, ineligibleReason: 'AllocationPending' })],
        waves: [wave(WAVE_1, 'GMG-WAV-000001', 3), wave(WAVE_2, 'GMG-WAV-000002', 7, { orderCount: 0, lineCount: 0 })],
        orders: { [WAVE_1]: [{ outboundId: OUT_IN_WAVE, outboundNumber: 'GMG-OUT-000009', state: 'Planned' }], [WAVE_2]: [] }
    };
}

async function mount(theWorld, { canUpdate = true, narrow = false, writes = [] } = {}) {
    document.body.innerHTML = `
        <form id="formWavePlanner"><input name="__RequestVerificationToken" value="csrf-1"></form>
        <div id="wp-error" class="d-none"></div><p id="wp-live" aria-live="polite"></p><p id="wp-target-hint"></p>
        <div class="wp-board" id="wp-board"><ul id="wp-candidates"></ul><div id="wp-waves"></div></div>`;
    window.L10n = { Words: WORDS };
    window.Permissions = { has: (key) => key === 'warehouse.waves.read' || (canUpdate && key === 'warehouse.waves.update') };
    window.matchMedia = () => ({ matches: narrow, addEventListener: () => {} });
    const calls = proxy(theWorld, writes);
    new Function(plannerSource)();
    window.WavePlanner.bind();
    await window.WavePlanner.load(WAREHOUSE);
    await flush();
    return calls;
}

const row = (id) => document.querySelector(`.wp-candidate[data-outbound-id="${id}"]`);
const card = (id) => document.querySelector(`.wp-wave[data-wave-id="${id}"]`);
const order = (waveId, id) => card(waveId).querySelector(`.wp-order[data-outbound-id="${id}"]`);
const live = () => document.getElementById('wp-live').textContent;
const key = (target, name, init = {}) => {
    const event = new KeyboardEvent('keydown', Object.assign({ key: name, bubbles: true, cancelable: true }, init));
    target.dispatchEvent(event);
    return event;
};
const writesOf = (calls) => calls.filter((c) => c.method === 'POST');

afterEach(() => {
    vi.unstubAllGlobals();
    delete window.WavePlanner;
    delete window.WaveCutoff;
    delete window.L10n;
    delete window.Permissions;
    delete window.matchMedia;
    document.body.innerHTML = '';
});

describe('MOD-0180 wave planner — every gesture is one write (AC-45)', () => {
    it('draws the eligible orders with an Add button, the Draft waves with their orders, and the nearest cutoff as the target', async () => {
        await mount(world());
        expect([...document.querySelectorAll('.wp-candidate')].map((r) => r.getAttribute('data-outbound-id'))).toEqual([OUT_A, OUT_B, OUT_PENDING]);
        expect(row(OUT_A).getAttribute('tabindex')).toBe('0');                       // Tab reaches every row
        expect(row(OUT_A).querySelector('.wp-add').textContent).toContain('Ekle');
        expect(row(OUT_A).textContent).toContain('ağırlık / hacim —');                // D-12: weight / volume are not known
        expect(card(WAVE_1).classList.contains('wp-target')).toBe(true);
        expect(card(WAVE_2).classList.contains('wp-target')).toBe(false);
        expect(order(WAVE_1, OUT_IN_WAVE).getAttribute('tabindex')).toBe('0');
        expect(document.getElementById('wp-target-hint').textContent).toBe('Hedef dalga: GMG-WAV-000001');
    });

    it('Enter on a row adds it to the target wave: POST add-orders with the wave ETag, a fresh key and the antiforgery token', async () => {
        const calls = await mount(world());
        const event = key(row(OUT_A), 'Enter');
        await flush();

        expect(event.defaultPrevented).toBe(true);
        const write = writesOf(calls)[0];
        expect(write.url).toBe(`/Warehouse/WavePlanner/add-orders/${WAVE_1}`);
        expect(write.method).toBe('POST');
        expect(write.body.ifMatch).toBe('W/"3"');
        expect(write.body.idempotencyKey).toMatch(KEY);
        expect(write.body.outboundIds).toEqual([OUT_A]);
        expect(write.headers.RequestVerificationToken).toBe('csrf-1');
        expect(Object.keys(write.body).sort()).toEqual(['idempotencyKey', 'ifMatch', 'outboundIds']);     // no tenant, no company, no status
        expect(live()).toBe('GMG-OUT-000001, GMG-WAV-000001 dalgasına eklendi.');                          // spoken by aria-live
        expect(row(OUT_A)).toBeNull();                                                                     // it left the left list …
        expect(order(WAVE_1, OUT_A)).not.toBeNull();                                                       // … and is on the card
    });

    it('the Add button and a drop send the SAME request as Enter; each write carries the wave ETag of that moment', async () => {
        const calls = await mount(world());
        row(OUT_A).querySelector('.wp-add').click();
        await flush();

        // drag OUT_B onto the second wave's card
        const data = { store: {}, setData(type, value) { this.store[type] = value; }, getData(type) { return this.store[type]; } };
        const start = new Event('dragstart', { bubbles: true, cancelable: true });
        start.dataTransfer = data;
        row(OUT_B).dispatchEvent(start);
        const over = new Event('dragover', { bubbles: true, cancelable: true });
        over.dataTransfer = data;
        card(WAVE_2).dispatchEvent(over);
        expect(over.defaultPrevented).toBe(true);                                    // the card accepts the drop
        const drop = new Event('drop', { bubbles: true, cancelable: true });
        drop.dataTransfer = data;
        card(WAVE_2).dispatchEvent(drop);
        await flush();

        const [button, dropped] = writesOf(calls);
        expect(button.url).toBe(`/Warehouse/WavePlanner/add-orders/${WAVE_1}`);
        expect(dropped.url).toBe(`/Warehouse/WavePlanner/add-orders/${WAVE_2}`);
        expect(Object.keys(dropped.body).sort()).toEqual(Object.keys(button.body).sort());
        expect(dropped.body.ifMatch).toBe('W/"7"');
        expect(dropped.body.outboundIds).toEqual([OUT_B]);
        expect(button.body.idempotencyKey).not.toBe(dropped.body.idempotencyKey);     // a fresh key per write
        expect(live()).toBe('GMG-OUT-000002, GMG-WAV-000002 dalgasına eklendi.');
    });

    it('a second add to the same wave carries the ETag the first write answered', async () => {
        const calls = await mount(world());
        key(row(OUT_A), 'Enter');
        await flush();
        key(row(OUT_B), 'Enter');
        await flush();
        expect(writesOf(calls).map((w) => w.body.ifMatch)).toEqual(['W/"3"', 'W/"4"']);
    });

    it('Shift+Enter opens the wave chooser in the row; choosing a wave adds the order to it and makes it the target', async () => {
        const calls = await mount(world());
        const event = key(row(OUT_B), 'Enter', { shiftKey: true });
        expect(event.defaultPrevented).toBe(true);
        expect(writesOf(calls)).toHaveLength(0);                                     // choosing is not adding yet

        const select = row(OUT_B).querySelector('.wp-chooser-select');
        expect([...select.options].map((o) => o.value)).toEqual(['', WAVE_1, WAVE_2]);
        expect(document.activeElement).toBe(select);
        select.value = WAVE_2;
        select.dispatchEvent(new Event('change', { bubbles: true }));
        await flush();

        expect(writesOf(calls)[0].url).toBe(`/Warehouse/WavePlanner/add-orders/${WAVE_2}`);
        expect(card(WAVE_2).classList.contains('wp-target')).toBe(true);
        expect(order(WAVE_2, OUT_B)).not.toBeNull();
    });

    it('Delete on a card order removes it: POST remove-orders with the wave ETag; the Remove button is the same request', async () => {
        const calls = await mount(world());
        const event = key(order(WAVE_1, OUT_IN_WAVE), 'Delete');
        await flush();

        expect(event.defaultPrevented).toBe(true);
        const write = writesOf(calls)[0];
        expect(write.url).toBe(`/Warehouse/WavePlanner/remove-orders/${WAVE_1}`);
        expect(write.body.ifMatch).toBe('W/"3"');
        expect(write.body.outboundIds).toEqual([OUT_IN_WAVE]);
        expect(write.body.idempotencyKey).toMatch(KEY);
        expect(live()).toBe('GMG-OUT-000009, GMG-WAV-000001 dalgasından çıkarıldı.');
        expect(order(WAVE_1, OUT_IN_WAVE)).toBeNull();
        expect(row(OUT_IN_WAVE)).not.toBeNull();                                     // eligible again, back in the left list

        key(row(OUT_IN_WAVE), 'Enter');                                              // put it back …
        await flush();
        order(WAVE_1, OUT_IN_WAVE).querySelector('.wp-remove').click();              // … and remove it with the button
        await flush();
        const again = writesOf(calls)[2];
        expect(again.url).toBe(write.url);
        expect(Object.keys(again.body).sort()).toEqual(Object.keys(write.body).sort());
    });

    it('Enter on a wave card makes it the target; the next Enter on a row goes there', async () => {
        const calls = await mount(world());
        key(card(WAVE_2), 'Enter');
        expect(card(WAVE_2).classList.contains('wp-target')).toBe(true);
        expect(live()).toBe('Hedef dalga: GMG-WAV-000002');
        key(row(OUT_A), 'Enter');
        await flush();
        expect(writesOf(calls)[0].url).toBe(`/Warehouse/WavePlanner/add-orders/${WAVE_2}`);
    });

    it('an order whose reservation is pending is grey, says why, has no button, cannot be dragged and is never sent', async () => {
        const calls = await mount(world());
        const pending = row(OUT_PENDING);
        expect(pending.classList.contains('wp-ineligible')).toBe(true);
        expect(pending.getAttribute('aria-disabled')).toBe('true');
        expect(pending.getAttribute('draggable')).toBe('false');
        expect(pending.querySelector('.wp-add')).toBeNull();
        expect(pending.querySelector('.wp-reason').textContent).toContain('Rezervasyonu henüz bitmedi — eklenemez.');

        key(pending, 'Enter');
        key(pending, 'Enter', { shiftKey: true });
        await window.WavePlanner.add(OUT_PENDING, WAVE_1);                           // even called directly
        await flush();
        expect(writesOf(calls)).toHaveLength(0);
        expect(pending.querySelector('.wp-chooser-select')).toBeNull();
        expect(live()).toBe('Rezervasyonu henüz bitmedi — eklenemez.');
    });

    it('a reader without warehouse.waves.update sees the board but gets no Add / Remove control and sends nothing', async () => {
        const calls = await mount(world(), { canUpdate: false });
        expect(document.querySelectorAll('.wp-add, .wp-choose, .wp-remove')).toHaveLength(0);
        expect(row(OUT_A).getAttribute('draggable')).toBe('false');
        key(row(OUT_A), 'Enter');
        key(order(WAVE_1, OUT_IN_WAVE), 'Delete');
        await flush();
        expect(writesOf(calls)).toHaveLength(0);
    });
});

describe('MOD-0180 wave planner — narrow screens (AC-44, script half)', () => {
    it('at a narrow width the rows are not draggable and a drop does nothing; the Add button still works', async () => {
        const calls = await mount(world(), { narrow: true });
        expect(document.getElementById('wp-board').classList.contains('wp-narrow')).toBe(true);
        expect([...document.querySelectorAll('.wp-candidate')].every((r) => r.getAttribute('draggable') === 'false')).toBe(true);

        const data = { store: { 'text/plain': OUT_B }, setData() {}, getData(type) { return this.store[type]; } };
        const over = new Event('dragover', { bubbles: true, cancelable: true });
        over.dataTransfer = data;
        card(WAVE_2).dispatchEvent(over);
        expect(over.defaultPrevented).toBe(false);                                   // the card refuses the drop
        const drop = new Event('drop', { bubbles: true, cancelable: true });
        drop.dataTransfer = data;
        card(WAVE_2).dispatchEvent(drop);
        await flush();
        expect(writesOf(calls)).toHaveLength(0);

        row(OUT_A).querySelector('.wp-add').click();
        await flush();
        expect(writesOf(calls)).toHaveLength(1);
    });

    it('the planner stylesheet has one column at a narrow width and no physical left / right or fixed pixel width', () => {
        const css = fs.readFileSync(path.join(root, 'wwwroot/assets/css/Warehouse/waveplanner.css'), 'utf8');
        expect(css).toMatch(/@media \(max-width: 767\.98px\)\s*\{\s*\.wp-board\s*\{\s*grid-template-columns: minmax\(0, 1fr\);/);
        expect(css).not.toMatch(/(margin|padding|border)-(left|right)|\b(left|right)\s*:|text-align:\s*(left|right)|float:/);
        expect(css).not.toMatch(/\b(min-)?(width|inline-size):\s*\d+px/);
    });
});

describe('MOD-0180 wave planner — states (AC-43, script half)', () => {
    it('503 from the proxy is the board error text; nothing is drawn as if the warehouse were empty', async () => {
        const down = Object.assign(world(), { down: true });
        await mount(down);
        const error = document.getElementById('wp-error');
        expect(error.classList.contains('d-none')).toBe(false);
        expect(error.textContent).toBe('Stok servisine ulaşılamadı.');
        expect(document.querySelectorAll('.wp-candidate[data-outbound-id]')).toHaveLength(0);
    });

    it('a warehouse without orders and without Draft waves says so in words', async () => {
        await mount({ candidates: [], waves: [], orders: {} });
        expect(document.getElementById('wp-candidates').textContent).toBe('Dalgaya girmemiş sipariş yok.');
        expect(document.getElementById('wp-waves').textContent).toBe('Bu depoda Taslak dalga yok.');
    });

    it('before a warehouse is chosen the board asks for one and reads nothing', async () => {
        document.body.innerHTML = '<div id="wp-error" class="d-none"></div><p id="wp-live"></p><p id="wp-target-hint"></p><div id="wp-board"><ul id="wp-candidates"></ul><div id="wp-waves"></div></div>';
        window.L10n = { Words: WORDS };
        window.Permissions = { has: () => true };
        window.matchMedia = () => ({ matches: false, addEventListener: () => {} });
        const calls = proxy(world());
        new Function(plannerSource)();
        await window.WavePlanner.load('');
        // each column asks in its OWN words (live tour 2026-11-19): the left one lists orders, the right one waves
        expect(document.getElementById('wp-candidates').textContent).toBe('Siparişleri görmek için bir depo seçin.');
        expect(document.getElementById('wp-waves').textContent).toBe('Dalgaları görmek için bir depo seçin.');
        expect(calls).toHaveLength(0);
    });

    it('409 WAVE_CONFLICT says the record changed, reads the board again and writes nothing over it', async () => {
        const theWorld = world();
        const calls = await mount(theWorld, { writes: [{ status: 409, json: { error: { code: 'WAVE_CONFLICT', message: 'Kayıt değişti, yenileyin.' } } }] });
        theWorld.waves[0].version = 9;                                               // someone else wrote the wave meanwhile
        theWorld.waves[0].etag = 'W/"9"';
        const readsBefore = calls.filter((c) => c.method === 'GET').length;

        key(row(OUT_A), 'Enter');
        await flush(12);

        expect(live()).toBe('Kayıt değişti, yenileyin.');
        expect(document.getElementById('wp-live').classList.contains('text-danger')).toBe(true);
        expect(calls.filter((c) => c.method === 'GET').length).toBeGreaterThan(readsBefore);   // the board was read again
        expect(row(OUT_A)).not.toBeNull();                                           // the order is still where it was
        expect(window.WavePlanner.state.waves[0].etag).toBe('W/"9"');                 // the next write will carry the fresh ETag
        expect(writesOf(calls)).toHaveLength(1);                                     // no silent retry
    });

    it('another refusal is spoken with its own sentence and leaves the board as it was', async () => {
        const calls = await mount(world(), { writes: [{ status: 409, json: { error: { code: 'WAVE_ORDER_IN_OTHER_WAVE', message: 'Sipariş zaten başka bir dalgada.' } } }] });
        key(row(OUT_A), 'Enter');
        await flush();
        expect(live()).toBe('Sipariş zaten başka bir dalgada.');
        expect(row(OUT_A)).not.toBeNull();
        expect(writesOf(calls)).toHaveLength(1);
    });
});

describe('MOD-0180 wave cutoff — the warehouse clock, and the reader clock only when it differs (AC-46, script half)', () => {
    const WAVE = { cutoffLocal: '2026-11-20T14:30', cutoffAtUtc: '2026-11-20T11:30:00.000Z', timeZoneId: 'Europe/Istanbul' };

    beforeEach(() => {
        document.body.innerHTML = '';
        vi.spyOn(console, 'warn').mockImplementation(() => {});     // no page payload here: the script reports the missing shared words
        new Function(wavesL10nSource)();
    });

    it('a reader in the warehouse zone sees ONE clock', () => {
        const clocks = window.WaveCutoff.clocks(WAVE, 'Europe/Istanbul', 'en-GB');
        expect(clocks.warehouse).toBe('20/11/2026, 14:30');
        expect(clocks.zone).toBe('Europe/Istanbul');
        expect(clocks.user).toBeNull();
    });

    it('a reader in another zone sees TWO clocks: the warehouse minute and their own', () => {
        const berlin = window.WaveCutoff.clocks(WAVE, 'Europe/Berlin', 'en-GB');
        expect(berlin.warehouse).toBe('20/11/2026, 14:30');                          // the warehouse minute is never shifted
        expect(berlin.user).toBe('20/11/2026, 12:30');
        const tokyo = window.WaveCutoff.clocks(WAVE, 'Asia/Tokyo', 'en-GB');
        expect(tokyo.user).toBe('20/11/2026, 20:30');
    });

    it('a zone that shows the same wall clock as the warehouse is one clock, whatever its name', () => {
        expect(window.WaveCutoff.clocks(WAVE, 'Europe/Moscow', 'en-GB').user).toBeNull();     // UTC+3 like Istanbul
    });

    it('without a readable browser zone only the warehouse clock is drawn', () => {
        expect(window.WaveCutoff.clocks(WAVE, null, 'en-GB').user).toBeNull();
        expect(window.WaveCutoff.clocks(WAVE, 'Not/AZone', 'en-GB').user).toBeNull();
    });

    it('the countdown is whole minutes to the cutoff and knows when it has passed', () => {
        expect(window.WaveCutoff.countdown(WAVE.cutoffAtUtc, '2026-11-20T09:45:00.000Z')).toEqual({ past: false, hours: 1, minutes: 45 });
        expect(window.WaveCutoff.countdown(WAVE.cutoffAtUtc, '2026-11-20T13:35:00.000Z')).toEqual({ past: true, hours: 2, minutes: 5 });
    });
});
