// MOD-0180 DL-4 — the warehouse wave settings panel measured on the PRODUCTION script in jsdom (FU-0180-SETTINGS-UI; pack §4.5, §8.13, §8.19):
//  - the panel opens only for a reader holding warehouse.waves.settings.configure, reads ONE warehouse's setting and fills the form;
//  - the write is one POST to the same-origin proxy with a fresh Idempotency-Key, If-Match = the setting's ETag (W/"0" before the first write),
//    the antiforgery token and the WHOLE setting + the reason;
//  - wave management on without a time zone, a threshold outside its range and a short reason never leave the browser;
//  - switching wave management off shows the service's pendingRelease in words (never a code) and keeps the panel open;
//  - 409 → the conflict sentence, the stored setting is read again and the next write carries the NEW ETag and a NEW key.
// The live measurement (a real warehouse, the real service) is the live tour's.
const fs = require('fs');
const path = require('path');

const root = path.resolve(__dirname, '..');
const source = fs.readFileSync(path.join(root, 'wwwroot/assets/js/Warehouse/Waves/settings.js'), 'utf8');
const flush = async (turns = 8) => { for (let i = 0; i < turns; i++) await new Promise((resolve) => setTimeout(resolve, 0)); };

const WAREHOUSE = 'a2222222-0000-0000-0000-000000000002';
const URL = `/Warehouse/Waves/settings/${WAREHOUSE}`;
const KEY = /^[0-9a-f]{8}-[0-9a-f]{4}-4[0-9a-f]{3}-[89ab][0-9a-f]{3}-[0-9a-f]{12}$/;
const REASON = 'D01 deposunda dalga planlama açılıyor.';

const WORDS = {
    NameUnknown: 'Ad okunamadı', 'Wave.Error.Generic': 'Bir şeyler ters gitti.', 'Settings.Deferred': 'Dalga bekleyen sipariş: {0}', 'Settings.Releasing': 'Serbest bırakılmakta olan sipariş: {0}',
    'Settings.ValidationTimeZone': 'Saat dilimini seçin.', 'Settings.ValidationThresholds': 'Tam sayı girin.', 'Settings.ValidationReason': '10–500 karakterlik bir gerekçe yazın.',
    'Settings.PendingRelease': '{0} siparişin görevleri dalgasız açıldı; {1} sipariş bekliyor.', 'Settings.PendingFailed': '{0} siparişin görevleri açılamadı: {1}',
    'Settings.Stop.RoundBudgetReached': 'Tur sınırına ulaştı.', 'Settings.StopOther': 'Tur erken durdu.'
};

const stored = (version, extra) => Object.assign({
    warehouseId: WAREHOUSE, waveManaged: false, riskMinutesBeforeCutoff: 90, riskProgressPercent: 70, pendingTaskMinutes: 30, deferredOrderCount: 4, releasingOrderCount: 1,
    stuckOrders: [], version
}, extra);
const reply = (status, json) => ({ ok: status >= 200 && status < 300, status, json: async () => json });

let shown;
let hidden;
let toasts;

// reads answer `reads` in order (the last one repeats); writes answer `writes` in order
function mount({ canConfigure = true, reads = [], writes = [] } = {}) {
    document.body.innerHTML = `
        <div id="offcanvasWaveSettings">
            <div id="wsAlert" class="d-none"></div><div id="wsResult" class="d-none"></div>
            <form id="formWaveSettings"><input name="__RequestVerificationToken" type="hidden" value="tok-settings" />
                <input id="wsWarehouse" readonly /><input type="checkbox" id="wsManaged" /><select id="wsTimeZone" data-placeholder="Saat dilimi seçin"></select>
                <div id="wsTimeZoneError"></div><input id="wsRiskMinutes" /><input id="wsRiskPercent" /><input id="wsPendingMinutes" /><div id="wsThresholdError"></div>
                <textarea id="wsReason"></textarea><div id="wsReasonError"></div></form>
            <p id="wsDeferred"></p><p id="wsReleasing"></p><div id="wsStuckBlock" class="d-none"><ul id="wsStuck"></ul></div>
            <button id="btnSaveWaveSettings"></button>
        </div>`;
    shown = 0; hidden = 0; toasts = [];
    window.L10n = { Words: WORDS };
    window.Permissions = { has: (key) => key === 'warehouse.waves.read' || (canConfigure && key === 'warehouse.waves.settings.configure') };
    window.bootstrap = { Offcanvas: { getOrCreateInstance: () => ({ show: () => { shown++; }, hide: () => { hidden++; } }) } };
    window.showToast = (message, kind) => toasts.push([message, kind]);
    const calls = [];
    vi.stubGlobal('fetch', vi.fn(async (url, init = {}) => {
        const method = init.method || 'GET';
        calls.push({ url, method, headers: init.headers || {}, body: init.body ? JSON.parse(init.body) : null });
        if (method === 'POST') return writes.length ? writes.shift() : reply(500, null);
        return reads.length > 1 ? reads.shift() : (reads[0] || reply(503, { error: { message: 'Stok servisine ulaşılamadı.' } }));
    }));
    new Function(source)();
    window.WaveSettings.bind();
    return calls;
}

const byId = (id) => document.getElementById(id);
const fillForm = ({ managed = true, zone = 'Europe/Istanbul', risk = '90', percent = '70', pending = '30', reason = REASON } = {}) => {
    byId('wsManaged').checked = managed;
    byId('wsTimeZone').value = zone;
    byId('wsRiskMinutes').value = risk;
    byId('wsRiskPercent').value = percent;
    byId('wsPendingMinutes').value = pending;
    byId('wsReason').value = reason;
};
const writesOf = (calls) => calls.filter((c) => c.method === 'POST');

afterEach(() => {
    vi.unstubAllGlobals();
    delete window.WaveSettings;
    delete window.L10n;
    delete window.Permissions;
    delete window.bootstrap;
    delete window.showToast;
    document.body.innerHTML = '';
});

describe('MOD-0180 warehouse wave settings panel (FU-0180-SETTINGS-UI)', () => {
    it('opens for the configure key: reads the warehouse\'s setting and fills the form, the zone list and the counts', async () => {
        const calls = mount({ reads: [reply(200, { settings: stored(0), etag: 'W/"0"' })] });

        expect(await window.WaveSettings.open({ id: WAREHOUSE, text: 'D01 — Merkez Depo' })).toBe(true);

        expect(calls).toHaveLength(1);
        expect([calls[0].method, calls[0].url]).toEqual(['GET', URL]);
        expect(shown).toBe(1);
        expect(byId('wsWarehouse').value).toBe('D01 — Merkez Depo');
        expect(byId('wsManaged').checked).toBe(false);
        expect(byId('wsTimeZone').value).toBe('');                                   // not set yet: nothing is pre-chosen for the reader
        const zones = Array.from(byId('wsTimeZone').options).map((o) => o.value);
        expect(zones[0]).toBe('');
        expect(zones).toContain('Europe/Istanbul');                                  // IANA ids
        expect([byId('wsRiskMinutes').value, byId('wsRiskPercent').value, byId('wsPendingMinutes').value]).toEqual(['90', '70', '30']);
        expect(byId('wsDeferred').textContent).toBe('Dalga bekleyen sipariş: 4');
        expect(byId('wsReleasing').textContent).toBe('Serbest bırakılmakta olan sipariş: 1');
        expect(byId('wsStuckBlock').classList.contains('d-none')).toBe(true);
    });

    it('does not open and asks nothing without the configure key or without a warehouse; a failed read is the service\'s sentence', async () => {
        const denied = mount({ canConfigure: false, reads: [reply(200, { settings: stored(0), etag: 'W/"0"' })] });
        expect(await window.WaveSettings.open({ id: WAREHOUSE, text: 'D01' })).toBe(false);
        expect(await window.WaveSettings.submit()).toBe(false);
        expect(denied).toHaveLength(0);
        expect(shown).toBe(0);
        delete window.WaveSettings;

        const none = mount({ reads: [reply(200, { settings: stored(0), etag: 'W/"0"' })] });
        expect(await window.WaveSettings.open(null)).toBe(false);
        expect(none).toHaveLength(0);
        delete window.WaveSettings;

        mount({ reads: [reply(503, { error: { message: 'Stok servisine ulaşılamadı.' } })] });
        expect(await window.WaveSettings.open({ id: WAREHOUSE, text: 'D01' })).toBe(false);
        expect(toasts).toEqual([['Stok servisine ulaşılamadı.', 'error']]);
        expect(shown).toBe(0);
    });

    it('offers a stored zone this browser does not list, and shows the stuck orders by their number', async () => {
        mount({ reads: [reply(200, { etag: 'W/"5"', settings: stored(5, { waveManaged: true, timeZoneId: 'Mars/Olympus',
            stuckOrders: [{ outboundId: 'x', outboundNumber: 'GMG-OUT-000123', code: 'StockMissing', firstFailedAtUtc: '2026-11-18T09:00:00.000Z' }] }) })] });
        await window.WaveSettings.open({ id: WAREHOUSE, text: 'D01' });

        expect(byId('wsTimeZone').value).toBe('Mars/Olympus');
        expect(byId('wsStuckBlock').classList.contains('d-none')).toBe(false);
        expect(byId('wsStuck').textContent).toContain('GMG-OUT-000123');
        expect(byId('wsStuck').textContent).not.toContain('StockMissing');           // a code is never the reader's text
    });

    it('saves with ONE post: the whole setting, the reason, a fresh key, If-Match = the ETag and the antiforgery token', async () => {
        let savedWith = null;
        const calls = mount({
            reads: [reply(200, { settings: stored(0), etag: 'W/"0"' })],
            writes: [reply(200, { success: true, etag: 'W/"1"', message: 'Depo dalga ayarı kaydedildi.', settings: stored(1, { waveManaged: true, timeZoneId: 'Europe/Istanbul' }) })]
        });
        await window.WaveSettings.open({ id: WAREHOUSE, text: 'D01' }, { onSaved: (settings) => { savedWith = settings; } });
        fillForm();

        byId('btnSaveWaveSettings').click();
        await flush();

        const write = writesOf(calls);
        expect(write).toHaveLength(1);
        expect(write[0].url).toBe(URL);
        expect(write[0].headers.RequestVerificationToken).toBe('tok-settings');
        expect(write[0].body.idempotencyKey).toMatch(KEY);
        expect(write[0].body).toEqual({
            idempotencyKey: write[0].body.idempotencyKey, ifMatch: 'W/"0"', waveManaged: true, timeZoneId: 'Europe/Istanbul', riskMinutesBeforeCutoff: 90, riskProgressPercent: 70,
            pendingTaskMinutes: 30, reason: REASON
        });
        expect(toasts).toEqual([['Depo dalga ayarı kaydedildi.', 'success']]);
        expect(hidden).toBe(1);                                                      // nothing more to say: the panel closes
        expect(savedWith.version).toBe(1);                                           // the dashboard is told (it reloads its list and cards)
        expect(byId('wsResult').classList.contains('d-none')).toBe(true);
    });

    it('never sends wave management on without a time zone, a threshold outside its range or a short reason', async () => {
        const calls = mount({ reads: [reply(200, { settings: stored(0), etag: 'W/"0"' })] });
        await window.WaveSettings.open({ id: WAREHOUSE, text: 'D01' });

        fillForm({ zone: '' });
        expect(await window.WaveSettings.submit()).toBe(false);
        expect(byId('wsTimeZoneError').textContent).toBe('Saat dilimini seçin.');

        for (const bad of [{ risk: '0' }, { risk: '1441' }, { percent: '101' }, { pending: '' }, { pending: '2.5' }]) {
            fillForm(bad);
            expect(await window.WaveSettings.submit()).toBe(false);
            expect(byId('wsThresholdError').textContent).toBe('Tam sayı girin.');
            expect(byId('wsTimeZoneError').textContent).toBe('');                    // the earlier message is cleared
        }

        fillForm({ reason: 'kısa' });
        expect(await window.WaveSettings.submit()).toBe(false);
        expect(byId('wsReasonError').textContent).toBe('10–500 karakterlik bir gerekçe yazın.');

        expect(writesOf(calls)).toHaveLength(0);
        expect(hidden).toBe(0);
    });

    it('switching wave management off needs no time zone, shows the pendingRelease answer in words and keeps the panel open', async () => {
        const calls = mount({
            reads: [reply(200, { settings: stored(3, { waveManaged: true, timeZoneId: 'Europe/Istanbul' }), etag: 'W/"3"' })],
            writes: [reply(200, { success: true, etag: 'W/"4"', message: 'Depo dalga ayarı kaydedildi.', settings: stored(4, {
                deferredOrderCount: 7,
                pendingRelease: { issuedCount: 12, remainingCount: 7, stopReason: 'RoundBudgetReached',
                    failed: [{ outboundId: 'a', outboundNumber: 'GMG-OUT-000123', code: 'StockMissing' }, { outboundId: 'b', outboundNumber: 'GMG-OUT-000124', code: 'StockMissing' }] }
            }) })]
        });
        await window.WaveSettings.open({ id: WAREHOUSE, text: 'D01' });
        fillForm({ managed: false, zone: '' });

        expect(await window.WaveSettings.submit()).toBe(true);

        const write = writesOf(calls)[0];
        expect([write.body.waveManaged, write.body.timeZoneId, write.body.ifMatch]).toEqual([false, null, 'W/"3"']);
        const result = byId('wsResult');
        expect(result.classList.contains('d-none')).toBe(false);
        expect(Array.from(result.querySelectorAll('p')).map((p) => p.textContent)).toEqual([
            '12 siparişin görevleri dalgasız açıldı; 7 sipariş bekliyor.',
            '2 siparişin görevleri açılamadı: GMG-OUT-000123, GMG-OUT-000124',
            'Tur sınırına ulaştı.'
        ]);
        expect(result.textContent).not.toContain('StockMissing');
        expect(result.textContent).not.toContain('RoundBudgetReached');
        expect(hidden).toBe(0);                                                      // the reader must see what the switch did
        expect(byId('wsDeferred').textContent).toBe('Dalga bekleyen sipariş: 7');
    });

    it('a stop reason this screen does not know is still a sentence, never the code', async () => {
        mount({
            reads: [reply(200, { settings: stored(3, { waveManaged: true, timeZoneId: 'Europe/Istanbul' }), etag: 'W/"3"' })],
            writes: [reply(200, { success: true, etag: 'W/"4"', settings: stored(4, { pendingRelease: { issuedCount: 0, remainingCount: 3, failed: [], stopReason: 'SomethingNew' } }) })]
        });
        await window.WaveSettings.open({ id: WAREHOUSE, text: 'D01' });
        fillForm({ managed: false, zone: '' });
        await window.WaveSettings.submit();

        expect(Array.from(byId('wsResult').querySelectorAll('p')).map((p) => p.textContent)).toEqual(['0 siparişin görevleri dalgasız açıldı; 3 sipariş bekliyor.', 'Tur erken durdu.']);
    });

    it('409: the conflict sentence, the stored setting is read again, and the next write carries the new ETag and a new key', async () => {
        const calls = mount({
            reads: [
                reply(200, { settings: stored(2, { waveManaged: true, timeZoneId: 'Europe/Istanbul' }), etag: 'W/"2"' }),
                reply(200, { settings: stored(3, { waveManaged: true, timeZoneId: 'Europe/Berlin', riskMinutesBeforeCutoff: 45 }), etag: 'W/"3"' })
            ],
            writes: [
                reply(409, { error: { code: 'WAVE_CONFLICT', message: 'Kayıt değişti, yenileyin.' } }),
                reply(200, { success: true, etag: 'W/"4"', message: 'Depo dalga ayarı kaydedildi.', settings: stored(4, { waveManaged: true, timeZoneId: 'Europe/Berlin' }) })
            ]
        });
        await window.WaveSettings.open({ id: WAREHOUSE, text: 'D01' });
        fillForm();

        expect(await window.WaveSettings.submit()).toBe(false);
        expect(byId('wsAlert').textContent).toBe('Kayıt değişti, yenileyin.');
        expect(byId('wsAlert').classList.contains('d-none')).toBe(false);
        expect(calls.filter((c) => c.method === 'GET')).toHaveLength(2);             // read again
        expect([byId('wsTimeZone').value, byId('wsRiskMinutes').value]).toEqual(['Europe/Berlin', '45']);   // what is stored NOW
        expect(byId('wsReason').value).toBe(REASON);                                 // the reader's reason is kept
        expect(hidden).toBe(0);

        expect(await window.WaveSettings.submit()).toBe(true);
        const [first, second] = writesOf(calls);
        expect([first.body.ifMatch, second.body.ifMatch]).toEqual(['W/"2"', 'W/"3"']);
        expect(second.body.idempotencyKey).toMatch(KEY);
        expect(second.body.idempotencyKey).not.toBe(first.body.idempotencyKey);
    });

    it('a refusal shows the service\'s sentence and takes a new key; an unknown outcome keeps the key so a retry cannot write twice', async () => {
        const calls = mount({
            reads: [reply(200, { settings: stored(0), etag: 'W/"0"' })],
            writes: [
                reply(400, { error: { code: 'WAVE_REASON_REQUIRED', message: 'Gerekçe zorunludur (10–500 karakter).' } }),
                reply(503, { error: { code: 'WAVE_INVENTORY_UNAVAILABLE', message: 'Stok servisine ulaşılamadı.' } }),
                reply(200, { success: true, etag: 'W/"1"', settings: stored(1, { waveManaged: true, timeZoneId: 'Europe/Istanbul' }) })
            ]
        });
        await window.WaveSettings.open({ id: WAREHOUSE, text: 'D01' });
        fillForm();

        await window.WaveSettings.submit();
        expect(byId('wsAlert').textContent).toBe('Gerekçe zorunludur (10–500 karakter).');
        await window.WaveSettings.submit();
        expect(byId('wsAlert').textContent).toBe('Stok servisine ulaşılamadı.');
        await window.WaveSettings.submit();

        const keys = writesOf(calls).map((c) => c.body.idempotencyKey);
        expect(keys[1]).not.toBe(keys[0]);                                           // 400: final for that key
        expect(keys[2]).toBe(keys[1]);                                               // 503: the outcome is unknown — the same request again
        expect(calls.filter((c) => c.method === 'GET')).toHaveLength(1);             // only a conflict reads again
        expect(byId('wsAlert').classList.contains('d-none')).toBe(true);
    });
});
