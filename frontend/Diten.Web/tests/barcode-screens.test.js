// MOD-0182 DL-2 — the four barcode screens' PRODUCTION scripts run in jsdom (the list component stubbed), pack §8.14 / §16:
//   AC-37 (f)  the PIN page shows the expiry date, the end of a RUNNING lock and the last lock time from the status endpoint — and no
//              "locked" line without lockedUntil, no "last lock" line without lastLockedUntil; the PIN is wiped from the fields after a send;
//   AC-35      the scan monitor draws names and codes — no id reaches visible text; the cards say what the service counted;
//   AC-36      the device screen never draws a key; the one-time pairing code is shown once and wiped when the panel closes;
//   AC-34      a device action is drawn only for the reader who holds its key ("Engelle" needs warehouse.barcode.devices.deactivate).
// MOD-0182 DL-4 — the two label screens:
//   AC-52      "Bas" is disabled until the preview of the CURRENT form has loaded; a failed preview, or any change after it, disables it again;
//   AC-34      a template action is drawn only for the reader who holds its key ("Pasifleştir" needs warehouse.barcode.label-templates.deactivate).
const fs = require('fs');
const path = require('path');

const root = path.resolve(__dirname, '..');
const read = (relative) => fs.readFileSync(path.join(root, relative), 'utf8');
const flush = () => new Promise((resolve) => setTimeout(resolve, 0));
const settle = async (n = 6) => { for (let i = 0; i < n; i++) await flush(); };
const GUID = /[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}/i;
const ID = (n) => `${String(n).repeat(8)}-0000-0000-0000-00000000000${n}`;
const json = (body, status = 200) => Promise.resolve({ ok: status >= 200 && status < 300, status, json: async () => body });

/** Every W(key) answers "⟦key⟧" (+ its holes), so a test can assert WHICH sentence was drawn without copying the resx. */
const words = new Proxy({}, { get: (_, key) => (typeof key === 'string' ? `⟦${key}⟧ {0} {1}` : undefined) });

/** Runs a production page script with its DOMContentLoaded start called directly; returns what it gave createList (list pages). */
async function boot(script, { permissions = () => true, fetchImpl } = {}) {
    let options = null;
    const reloads = [];
    window.L10n = { Words: words, Actions: 'Actions', QuickView: 'Quick View', AddNew: 'Register Device' };
    window.Permissions = { has: permissions };
    window.DitenDataTable = {
        createList: async (o) => { options = o; return { dt: { ajax: { reload: () => reloads.push(1) } } }; },
        renderActions: (items) => items.filter((i) => i.visible !== false).map((i) => `<a data-action="${i.key}">${i.text || ''}</a>`).join(''),
        getAuthHeaders: () => ({})
    };
    window.bootstrap = { Offcanvas: { getOrCreateInstance: () => ({ show() {}, hide() {} }) } };
    window.showToast = vi.fn();
    vi.stubGlobal('fetch', vi.fn(fetchImpl || (() => json({}))));
    const starts = [];
    const add = document.addEventListener;
    document.addEventListener = (type, fn, o) => (type === 'DOMContentLoaded' ? starts.push(fn) : add.call(document, type, fn, o));
    try { new Function(read(script))(); } finally { document.addEventListener = add; }
    starts.forEach((start) => start());
    await settle();
    return { options, reloads };
}

const visible = (id) => !document.getElementById(id).classList.contains('d-none');

afterEach(() => {
    vi.unstubAllGlobals();
    delete window.L10n; delete window.Permissions; delete window.DitenDataTable; delete window.bootstrap; delete window.showToast;
    document.body.innerHTML = '';
});

// ── AC-37 (f): the supervisor PIN page ────────────────────────────────────────────────────────────────
describe('MOD-0182 supervisor PIN page — the status lines come from the status endpoint', () => {
    const PAGE = `
        <div id="sp-loading"></div><div id="sp-error" class="d-none"><span data-sp-error-text></span><button id="sp-retry"></button></div>
        <div id="sp-status" class="d-none">
          <p id="sp-none" class="d-none"></p>
          <dl id="sp-dates" class="d-none"><dd id="sp-state"></dd><dd id="sp-setat"></dd><dd id="sp-expiresat"></dd></dl>
          <div id="sp-locked" class="d-none"><span id="sp-locked-text"></span></div>
          <p id="sp-lastlock" class="d-none"><span id="sp-lastlock-text"></span></p>
        </div>
        <div id="sp-form-alert" class="d-none"></div>
        <form id="formSupervisorPin"><input name="__RequestVerificationToken" value="t" />
          <input id="sp-pin" data-pin /><div id="sp-pin-error"></div><input id="sp-pin-repeat" data-pin /><div id="sp-pin-repeat-error"></div>
          <button id="btnSaveSupervisorPin" type="submit"></button></form>`;
    const SCRIPT = 'wwwroot/assets/js/Warehouse/SupervisorPin/index.js';
    const withStatus = (status) => (url) => (String(url).endsWith('/status') ? json({ status }) : json({ success: true, message: 'ok' }));

    it('no PIN yet: only the "not set" line — no dates, no lock line, no last-lock line', async () => {
        document.body.innerHTML = PAGE;
        await boot(SCRIPT, { fetchImpl: withStatus({}) });
        expect(visible('sp-status')).toBe(true);
        expect(visible('sp-none')).toBe(true);
        expect(visible('sp-dates')).toBe(false);
        expect(visible('sp-locked')).toBe(false);
        expect(visible('sp-lastlock')).toBe(false);
    });

    it('a valid PIN shows its set and expiry dates; without lockedUntil there is no lock line, without lastLockedUntil no last-lock line', async () => {
        document.body.innerHTML = PAGE;
        await boot(SCRIPT, { fetchImpl: withStatus({ setAt: '2026-11-01T08:00:00.000Z', expiresAt: '2027-01-30T08:00:00.000Z', expired: false }) });
        expect(visible('sp-dates')).toBe(true);
        expect(document.getElementById('sp-state').textContent).toContain('⟦StatusValid⟧');
        expect(document.getElementById('sp-expiresat').textContent).toMatch(/2027/);
        expect(document.getElementById('sp-setat').textContent).toMatch(/2026/);
        expect(visible('sp-locked')).toBe(false);
        expect(visible('sp-lastlock')).toBe(false);
    });

    it('a running lock shows its end, and the last lock line shows lastLockedUntil', async () => {
        document.body.innerHTML = PAGE;
        await boot(SCRIPT, {
            fetchImpl: withStatus({ setAt: '2026-11-01T08:00:00.000Z', expiresAt: '2027-01-30T08:00:00.000Z', expired: false,
                lockedUntil: '2031-03-04T10:05:00.000Z', lastLockedUntil: '2031-03-04T10:05:00.000Z' })
        });
        expect(visible('sp-locked')).toBe(true);
        expect(document.getElementById('sp-locked-text').textContent).toContain('⟦StatusLockedUntil⟧');
        expect(document.getElementById('sp-locked-text').textContent).toMatch(/2031/);
        expect(visible('sp-lastlock')).toBe(true);
        expect(document.getElementById('sp-lastlock-text').textContent).toContain('⟦StatusLastLock⟧');
        expect(document.getElementById('sp-lastlock-text').textContent).toMatch(/2031/);
    });

    it('after the lock ended (and after a new PIN) the last lock stays, the lock line is gone; an expired PIN says so', async () => {
        document.body.innerHTML = PAGE;
        await boot(SCRIPT, { fetchImpl: withStatus({ setAt: '2026-01-01T08:00:00.000Z', expiresAt: '2026-04-01T08:00:00.000Z', expired: true, lastLockedUntil: '2029-06-07T10:05:00.000Z' }) });
        expect(visible('sp-locked')).toBe(false);
        expect(visible('sp-lastlock')).toBe(true);
        expect(document.getElementById('sp-lastlock-text').textContent).toMatch(/2029/);
        expect(document.getElementById('sp-state').textContent).toContain('⟦StatusExpired⟧');
    });

    it('a failed status read shows the error with a retry, not an empty card', async () => {
        document.body.innerHTML = PAGE;
        await boot(SCRIPT, { fetchImpl: () => json({ error: { message: 'Depo servisine ulaşılamadı.' } }, 503) });
        expect(visible('sp-error')).toBe(true);
        expect(visible('sp-status')).toBe(false);
        expect(document.querySelector('[data-sp-error-text]').textContent).toBe('Depo servisine ulaşılamadı.');
    });

    it('the PIN is sent once in the body and wiped from both fields — after a success and after a refusal', async () => {
        for (const status of [200, 400]) {
            document.body.innerHTML = PAGE;
            const calls = [];
            await boot(SCRIPT, {
                fetchImpl: (url, options) => {
                    calls.push({ url: String(url), options });
                    return String(url).endsWith('/status') ? json({ status: {} }) : json(status === 200 ? { success: true, message: 'ok' } : { error: { message: 'no' } }, status);
                }
            });
            document.getElementById('sp-pin').value = '4827';
            document.getElementById('sp-pin-repeat').value = '4827';
            document.getElementById('formSupervisorPin').dispatchEvent(new Event('submit', { cancelable: true }));
            await settle();
            const send = calls.find((c) => c.url.endsWith('/set'));
            expect(JSON.parse(send.options.body).pin).toBe('4827');
            expect(send.url).not.toContain('4827');
            expect(document.getElementById('sp-pin').value).toBe('');
            expect(document.getElementById('sp-pin-repeat').value).toBe('');
            expect(document.body.innerHTML).not.toContain('4827');
        }
    });

    it('two different PINs are not sent', async () => {
        document.body.innerHTML = PAGE;
        const calls = [];
        await boot(SCRIPT, { fetchImpl: (url) => { calls.push(String(url)); return json({ status: {} }); } });
        document.getElementById('sp-pin').value = '4827';
        document.getElementById('sp-pin-repeat').value = '4828';
        document.getElementById('formSupervisorPin').dispatchEvent(new Event('submit', { cancelable: true }));
        await settle();
        expect(calls.some((c) => c.endsWith('/set'))).toBe(false);
        expect(document.getElementById('sp-pin-repeat-error').textContent).toContain('⟦ValidationPinRepeat⟧');
    });
});

// ── AC-35: the scan monitor ───────────────────────────────────────────────────────────────────────────
describe('MOD-0182 scan monitor — names and codes, never an id; the cards are the last 24 hours', () => {
    const SCRIPT = 'wwwroot/assets/js/Warehouse/ScanEvents/index.js';
    const PAGE = `<table class="datatables-scanevents"></table>
        <span id="se-kpi-range"></span>
        <div data-se-kpi="scanCount"><span data-se-value></span></div><div data-se-kpi="rejectRatePercent"><span data-se-value></span></div>
        <div data-se-kpi="topRejectReason"><span data-se-value></span></div><div data-se-kpi="manualRatePercent"><span data-se-value></span></div>
        <div id="se-warehouse-required" class="d-none"></div>
        <div id="se-list-error" class="d-none"><span data-se-error-text></span><button id="se-retry"></button></div>
        <select id="filterWarehouse"><option value="${ID(9)}" selected>ANK</option></select><button id="btnFilterApply"></button>`;
    // what the proxy hands the page: the ids it needs for nothing visible are already removed (ScanEventsController.Shape)
    const row = {
        scanId: ID(1), deviceNumber: 'GMG-DVC-000007', deviceName: 'Depo Telefonu 7', userName: 'Ayse Calisan', warehouseName: 'ANK · Ankara Depo',
        source: 'Camera', rawValue: '0108699512340407', parsed: { kind: 'Gs1', gtin: '08699512340407', lot: 'LOT-1' }, resolved: { skuCode: 'SKU-1', lotNumber: 'LOT-1' },
        context: { kind: 'Putaway', step: 'Product' }, outcome: 'Warning', reasonCode: 'WRONG_LOCATION', overridable: true, receivedAt: '2026-11-14T08:00:00.000Z',
        override: { supervisorName: 'Mehmet Sorumlu', approvedAt: '2026-11-14T08:01:00.000Z' }, manual: { reasonCode: 'NoLabel' }, taskUrl: '/Warehouse/PutawayTasks'
    };

    function cells(options, data) {
        const host = document.createElement('div');
        host.innerHTML = options.config.columnDefs.filter((d) => d.targets > 0 && d.render)
            .map((d) => `<span>${d.render(data[options.config.columns[d.targets].data], 'display', data)}</span>`).join(' ');
        return host;
    }

    it('a row draws the person, the device, the warehouse name, the parsed value, the result with its override and "manual" — and no id', async () => {
        document.body.innerHTML = PAGE;
        const { options } = await boot(SCRIPT, { fetchImpl: () => json({ dashboard: {} }) });
        const host = cells(options, row);
        const text = host.textContent;
        expect(text).not.toMatch(GUID);
        for (const word of ['Ayse Calisan', 'Depo Telefonu 7', 'GMG-DVC-000007', 'ANK · Ankara Depo', '08699512340407', 'LOT-1', 'Mehmet Sorumlu',
            '⟦Barcode.Outcome.Warning⟧', '⟦Barcode.Reason.WRONG_LOCATION⟧', '⟦Overridden⟧', '⟦ManualBadge⟧', '⟦Barcode.Context.Putaway⟧', '⟦Barcode.Task.Putaway⟧'])
            expect(text).toContain(word);
        // every badge carries an icon beside its text (never colour alone)
        host.querySelectorAll('.badge').forEach((badge) => expect(badge.querySelector('i.bx')).not.toBeNull());
        // a warehouse whose name could not be read is said in words
        expect(cells(options, Object.assign({}, row, { warehouseName: undefined })).textContent).toContain('⟦UnknownWarehouse⟧');
        // read-only: the only row action is the side panel; no selection column, no "new" button
        expect(options.toolbar.addNewText).toBe('');
        expect(options.bulk).toBeUndefined();
        expect(options.config.columns.some((c) => c.name === 'checkbox')).toBe(false);
        expect(options.export).toEqual({ mode: 'server', url: '/Warehouse/ScanEvents/export', fileName: 'scan-events' });
    });

    it('the cards show what the service counted and its window; without a warehouse the page says a warehouse is required', async () => {
        document.body.innerHTML = PAGE;
        const urls = [];
        const { options } = await boot(SCRIPT, {
            fetchImpl: (url) => {
                urls.push(String(url));
                return json({ dashboard: { from: '2026-11-13T08:00:00.000Z', to: '2026-11-14T08:00:00.000Z', scanCount: 12, rejectedCount: 3, rejectRatePercent: 25.0,
                    topRejectReason: 'WRONG_PRODUCT', manualCount: 1, manualRatePercent: 8.3 } });
            }
        });
        options.onResponse({ data: { items: [] } });
        await settle();
        expect(urls.some((u) => u === `/Warehouse/ScanEvents/dashboard?warehouseId=${ID(9)}`)).toBe(true);
        const value = (name) => document.querySelector(`[data-se-kpi="${name}"] [data-se-value]`).textContent;
        expect(value('scanCount')).toBe('12');
        expect(value('rejectRatePercent')).toContain('⟦Kpi.PercentValue⟧');
        expect(value('topRejectReason')).toContain('⟦Barcode.Reason.WRONG_PRODUCT⟧');
        expect(document.getElementById('se-kpi-range').textContent).toContain('⟦Kpi.Range⟧');
        expect(document.querySelectorAll('[data-se-kpi]').length).toBe(4); // no "offline pending" card
        expect(visible('se-warehouse-required')).toBe(false);
        options.onResponse({ data: { items: [] }, warehouseRequired: true });
        expect(visible('se-warehouse-required')).toBe(true);
    });

    it('a failed list read shows the sentence with "retry"', async () => {
        document.body.innerHTML = PAGE;
        const { options, reloads } = await boot(SCRIPT, { fetchImpl: () => json({ dashboard: {} }) });
        options.ajax.error({ responseText: JSON.stringify({ error: { message: 'Depo servisine ulaşılamadı.' } }) });
        expect(visible('se-list-error')).toBe(true);
        expect(document.querySelector('[data-se-error-text]').textContent).toBe('Depo servisine ulaşılamadı.');
        document.getElementById('se-retry').click();
        expect(visible('se-list-error')).toBe(false);
        expect(reloads.length).toBe(1);
    });
});

// ── AC-34, AC-36: the device screen ───────────────────────────────────────────────────────────────────
describe('MOD-0182 device screen — actions by key, no key on screen, the pairing code once', () => {
    const SCRIPT = 'wwwroot/assets/js/Warehouse/ScanDevices/index.js';
    const pairingBlock = `<section class="d-none" data-pairing><div data-pairing-saved></div><img data-pairing-qr /><input data-pairing-code />
        <button data-pairing-copy></button><span data-pairing-left></span></section>`;
    const PAGE = `<table class="datatables-scandevices"></table>
        <div id="sd-list-error" class="d-none"><span data-sd-error-text></span><button id="sd-retry"></button></div>
        <input name="__RequestVerificationToken" value="t" />
        <div id="offcanvasCreateEdit"><h5 id="offcanvasCreateEditLabel"></h5><div id="formScanDeviceAlert" class="d-none"></div>
          <form id="formScanDevice"><input id="deviceName" /><div id="deviceNameError"></div><select id="deviceType"><option value="PhoneCamera" selected></option></select>
            <select id="devicePlatform"><option value="Android" selected></option></select><input id="deviceInstallation" /><div id="deviceInstallationError"></div>
            <select id="deviceWarehouse"></select><textarea id="deviceNote"></textarea></form>
          ${pairingBlock}<button id="btnSaveScanDevice"></button></div>
        <div id="offcanvasDeviceReason"><h5 id="offcanvasDeviceReasonLabel"></h5><div id="formDeviceReasonAlert" class="d-none"></div>
          <form id="formDeviceReason"><p id="deviceReasonIntro"></p><textarea id="deviceReason"></textarea><div id="deviceReasonError"></div></form>
          ${pairingBlock}<button id="btnConfirmDeviceReason"></button></div>`;
    const device = (status) => ({ deviceId: ID(2), number: 'GMG-DVC-000002', name: 'Depo Telefonu 2', deviceType: 'PhoneCamera', platform: 'Android', installationId: 'inst-0002-abcdef',
        warehouseCode: 'ANK', status, keySet: true, health: { silent: true, lowBattery: true, pinLock: true }, version: 3, etag: 'W/"3"', lastUserName: 'Ayse Calisan', batteryPercent: 12 });
    const actionsOf = (options, data) => {
        const host = document.createElement('div');
        host.innerHTML = options.config.columnDefs.find((d) => d.targets === -1).render(null, 'display', data);
        return Array.from(host.querySelectorAll('[data-action]')).map((a) => a.getAttribute('data-action'));
    };
    const only = (...keys) => (key) => keys.includes(key);

    it('each action is drawn only with its own key and only in the status it applies to', async () => {
        document.body.innerHTML = PAGE;
        let page = await boot(SCRIPT, { permissions: only('warehouse.barcode.devices.read') });
        for (const status of ['Pending', 'Active', 'Blocked']) expect(actionsOf(page.options, device(status))).toEqual(['quickView']);
        expect(page.options.toolbar.addNewText).toBe(''); // no "Register" without devices.create

        document.body.innerHTML = PAGE;
        page = await boot(SCRIPT, { permissions: only('warehouse.barcode.devices.read', 'warehouse.barcode.devices.activate') });
        expect(actionsOf(page.options, device('Pending'))).toEqual(['quickView', 'approve']);
        expect(actionsOf(page.options, device('Blocked'))).toEqual(['quickView', 'reactivate']);
        expect(actionsOf(page.options, device('Active'))).toEqual(['quickView']); // "Engelle" needs devices.deactivate

        document.body.innerHTML = PAGE;
        page = await boot(SCRIPT, { permissions: () => true });
        expect(actionsOf(page.options, device('Active'))).toEqual(['quickView', 'edit', 'block']);
        expect(page.options.toolbar.addNewText).toBe('Register Device');
        // there is no delete and no bulk action anywhere (G-0182-01)
        expect(JSON.stringify(Object.keys(page.options.actions.onRowAction))).not.toMatch(/delete/i);
        expect(page.options.bulk).toBeUndefined();
    });

    it('status and health are badges with an icon and a text; a row draws no id and has no place for a key', async () => {
        document.body.innerHTML = PAGE;
        const { options } = await boot(SCRIPT);
        const host = document.createElement('div');
        const data = Object.assign(device('Active'), { deviceKey: 'SECRET-KEY-MUST-NOT-SHOW', keyHash: 'HASH-MUST-NOT-SHOW' });
        host.innerHTML = options.config.columnDefs.filter((d) => d.targets > 0 && d.render)
            .map((d) => `<span>${d.render(data[options.config.columns[d.targets].data], 'display', data)}</span>`).join(' ');
        expect(host.textContent).not.toMatch(GUID);
        expect(host.textContent).not.toContain('SECRET-KEY-MUST-NOT-SHOW');
        expect(host.textContent).not.toContain('HASH-MUST-NOT-SHOW');
        const badges = Array.from(host.querySelectorAll('.badge'));
        expect(badges.length).toBe(4); // status + silent + low battery + PIN lock
        badges.forEach((badge) => { expect(badge.querySelector('i.bx')).not.toBeNull(); expect(badge.textContent.trim().length).toBeGreaterThan(0); });
        for (const word of ['⟦Barcode.DeviceStatus.Active⟧', '⟦Barcode.Health.silent⟧', '⟦Barcode.Health.lowBattery⟧', '⟦Barcode.Health.pinLock⟧']) expect(host.textContent).toContain(word);
        expect(options.config.columns.some((c) => /key/i.test(String(c.data)))).toBe(false);
    });

    it('a registration shows the pairing QR, the code and the time left in the same panel — once: closing the panel wipes them', async () => {
        document.body.innerHTML = PAGE;
        const sent = [];
        const { options } = await boot(SCRIPT, {
            fetchImpl: (url, o) => {
                if (String(url).endsWith('/create')) {
                    sent.push(JSON.parse(o.body));
                    return json({ success: true, message: 'saved', device: device('Pending'),
                        pairing: { code: 'PAIRCODE-0123456789', qrPng: 'QRBYTES', expiresAt: new Date(Date.now() + 9 * 60 * 1000).toISOString() } });
                }
                return json({});
            }
        });
        options.toolbar.onAddNew();
        document.getElementById('deviceName').value = 'Depo Telefonu 2';
        document.getElementById('deviceInstallation').value = 'inst-0002-abcdef';
        document.getElementById('btnSaveScanDevice').click();
        await settle();

        // the browser sends no key delivery of its own: the proxy decides (always Pairing) — and no key member exists in the body
        expect(sent).toHaveLength(1);
        expect(Object.keys(sent[0]).sort()).toEqual(['deviceType', 'idempotencyKey', 'installationId', 'name', 'note', 'platform', 'warehouseId']);

        const panel = document.getElementById('offcanvasCreateEdit');
        const block = panel.querySelector('[data-pairing]');
        expect(block.classList.contains('d-none')).toBe(false);
        expect(block.querySelector('[data-pairing-code]').value).toBe('PAIRCODE-0123456789');
        expect(block.querySelector('[data-pairing-qr]').getAttribute('src')).toBe('data:image/png;base64,QRBYTES');
        expect(block.querySelector('[data-pairing-left]').textContent).toContain('⟦Pairing.Left⟧');
        expect(document.getElementById('formScanDevice').classList.contains('d-none')).toBe(true);
        expect(document.getElementById('btnSaveScanDevice').classList.contains('d-none')).toBe(true);

        // the panel closes → the code and the QR are gone from the page
        panel.dispatchEvent(new Event('hidden.bs.offcanvas'));
        expect(block.classList.contains('d-none')).toBe(true);
        expect(block.querySelector('[data-pairing-code]').value).toBe('');
        expect(block.querySelector('[data-pairing-qr]').hasAttribute('src')).toBe(false);
        expect(document.body.innerHTML).not.toContain('PAIRCODE-0123456789');
        expect(document.body.innerHTML).not.toContain('QRBYTES');
    });

    it('blocking needs a reason of at least 10 characters before anything is sent', async () => {
        document.body.innerHTML = PAGE;
        const sent = [];
        const { options } = await boot(SCRIPT, { fetchImpl: (url, o) => { if (o?.method === 'POST') sent.push({ url: String(url), body: JSON.parse(o.body) }); return json({ success: true, device: device('Blocked') }); } });
        options.actions.onRowAction.block({ row: device('Active') });
        document.getElementById('deviceReason').value = 'kayıp';
        document.getElementById('btnConfirmDeviceReason').click();
        await settle();
        expect(sent).toHaveLength(0);
        expect(document.getElementById('deviceReasonError').textContent).toContain('⟦ValidationReason⟧');
        document.getElementById('deviceReason').value = 'Cihaz kayip - DEV-2026-182';
        document.getElementById('btnConfirmDeviceReason').click();
        await settle();
        expect(sent).toHaveLength(1);
        expect(sent[0].url).toBe(`/Warehouse/ScanDevices/deactivate/${ID(2)}`);
        expect(sent[0].body.reason).toBe('Cihaz kayip - DEV-2026-182');
        expect(sent[0].body.ifMatch).toBe('W/"3"');
    });
});

// ── the settings form ─────────────────────────────────────────────────────────────────────────────────
describe('MOD-0182 settings form — the whole setting with the If-Match the read gave', () => {
    const SCRIPT = 'wwwroot/assets/js/Warehouse/BarcodeSettings/index.js';
    const NAMES = ['silentDeviceHours', 'lowBatteryPercent', 'pinMaxAttempts', 'pinLockMinutes', 'pinValidityDays', 'scanSessionMaxMinutes'];
    const RANGES = { silentDeviceHours: [1, 720], lowBatteryPercent: [1, 90], pinMaxAttempts: [1, 10], pinLockMinutes: [1, 1440], pinValidityDays: [1, 365], scanSessionMaxMinutes: [1, 480] };
    const page = (configure) => `<div id="bs-loading"></div><div id="bs-error" class="d-none"><span data-bs-error-text></span><button id="bs-retry"></button></div>
        <div id="bs-card" class="d-none"><div id="bs-form-alert" class="d-none"></div>
        <form id="formBarcodeSettings" data-can-configure="${configure}"><input name="__RequestVerificationToken" value="t" />
        ${NAMES.map((n) => `<input data-setting="${n}" min="${RANGES[n][0]}" max="${RANGES[n][1]}" /><div data-setting-error="${n}"></div>`).join('')}
        <p id="bs-updated"></p>${configure ? '<button id="btnResetBarcodeSettings" type="button"></button><button id="btnSaveBarcodeSettings" type="submit"></button>' : ''}</form></div>`;
    const settings = { silentDeviceHours: 24, lowBatteryPercent: 20, pinMaxAttempts: 3, pinLockMinutes: 5, pinValidityDays: 90, scanSessionMaxMinutes: 30, version: 4 };

    it('the save sends all six members with the read ETag; a stale form (409) takes the current record', async () => {
        document.body.innerHTML = page(true);
        const sent = [];
        let reads = 0;
        await boot(SCRIPT, {
            fetchImpl: (url, o) => {
                if (o?.method === 'POST') { sent.push(JSON.parse(o.body)); return json({ error: { message: 'Kayıt değişti.' } }, 409); }
                reads++;
                return json({ settings: reads === 1 ? settings : Object.assign({}, settings, { pinMaxAttempts: 5, version: 5 }), etag: reads === 1 ? 'W/"4"' : 'W/"5"' });
            }
        });
        expect(visible('bs-card')).toBe(true);
        document.querySelector('[data-setting="silentDeviceHours"]').value = '48';
        document.getElementById('formBarcodeSettings').dispatchEvent(new Event('submit', { cancelable: true }));
        await settle();
        expect(sent).toHaveLength(1);
        expect(sent[0].ifMatch).toBe('W/"4"');
        for (const name of NAMES) expect(typeof sent[0][name]).toBe('number');
        expect(sent[0].silentDeviceHours).toBe(48);
        expect(visible('bs-form-alert')).toBe(true);
        expect(document.querySelector('[data-setting="pinMaxAttempts"]').value).toBe('5'); // the current record, not a silent overwrite
    });

    it('a value outside its range is not sent; a reader without the configure key sends nothing', async () => {
        document.body.innerHTML = page(true);
        const sent = [];
        await boot(SCRIPT, { fetchImpl: (url, o) => { if (o?.method === 'POST') sent.push(1); return json({ settings, etag: 'W/"4"' }); } });
        document.querySelector('[data-setting="pinMaxAttempts"]').value = '11';
        document.getElementById('formBarcodeSettings').dispatchEvent(new Event('submit', { cancelable: true }));
        await settle();
        expect(sent).toHaveLength(0);
        expect(document.querySelector('[data-setting-error="pinMaxAttempts"]').textContent).toContain('⟦ValidationRange⟧');

        document.body.innerHTML = page(false);
        await boot(SCRIPT, { permissions: (key) => key !== 'warehouse.barcode.settings.configure', fetchImpl: (url, o) => { if (o?.method === 'POST') sent.push(1); return json({ settings, etag: 'W/"4"' }); } });
        document.getElementById('formBarcodeSettings').dispatchEvent(new Event('submit', { cancelable: true }));
        await settle();
        expect(sent).toHaveLength(0);
    });

    // MOD-0182 DL-3 (CCC-37 (a)) — the "scan required warehouses" field
    const listField = (configure) => `<select data-setting-list="scanRequiredWarehouseIds" data-max="200" multiple ${configure ? '' : 'disabled'}></select>
        <small id="bs-warehouses-unavailable" class="d-none"></small><div data-setting-error="scanRequiredWarehouseIds"></div>`;
    const withList = (configure) => page(configure).replace('<p id="bs-updated">', `${listField(configure)}<p id="bs-updated">`);
    const W1 = 'a2222222-0000-0000-0000-000000000001';
    const W2 = 'a2222222-0000-0000-0000-000000000002';
    const GONE = 'a2222222-0000-0000-0000-000000000009';

    it('DL-3: the active warehouses are the options, the stored ones selected, a stored id no longer active stays visible; the save sends the selection', async () => {
        document.body.innerHTML = withList(true);
        const sent = [];
        const urls = [];
        await boot(SCRIPT, {
            fetchImpl: (url, o) => {
                urls.push(url);
                if (o?.method === 'POST') { sent.push(JSON.parse(o.body)); return json({ settings: Object.assign({}, settings, { scanRequiredWarehouseIds: [W2] }), etag: 'W/"5"' }); }
                if (String(url).endsWith('/warehouses')) return json({ items: [{ value: W1, text: 'ANK - Ankara' }, { value: W2, text: 'IST - Istanbul' }], available: true });
                return json({ settings: Object.assign({}, settings, { scanRequiredWarehouseIds: [W1, GONE] }), etag: 'W/"4"' });
            }
        });
        const select = document.querySelector('[data-setting-list="scanRequiredWarehouseIds"]');
        expect(urls).toContain('/Warehouse/BarcodeSettings/warehouses');
        expect(urls.every((u) => String(u).startsWith('/Warehouse/BarcodeSettings/'))).toBe(true); // same-origin proxy only
        expect(Array.from(select.options).map((o) => [o.value, o.textContent, o.selected])).toEqual([[W1, 'ANK - Ankara', true], [W2, 'IST - Istanbul', false], [GONE, GONE, true]]);
        expect(visible('bs-warehouses-unavailable')).toBe(false);

        select.options[0].selected = false;
        select.options[1].selected = true;
        document.getElementById('formBarcodeSettings').dispatchEvent(new Event('submit', { cancelable: true }));
        await settle();
        expect(sent).toHaveLength(1);
        expect(sent[0].scanRequiredWarehouseIds).toEqual([W2, GONE]);
        expect(Array.from(select.selectedOptions).map((o) => o.value)).toEqual([W2]); // the answer is painted
    });

    it('DL-3: the picker unavailable says so and keeps the stored selection; a reader sends nothing', async () => {
        document.body.innerHTML = withList(true);
        const sent = [];
        await boot(SCRIPT, {
            fetchImpl: (url, o) => {
                if (o?.method === 'POST') { sent.push(JSON.parse(o.body)); return json({ settings, etag: 'W/"5"' }); }
                if (String(url).endsWith('/warehouses')) return json({ items: [], available: false });
                return json({ settings: Object.assign({}, settings, { scanRequiredWarehouseIds: [W1] }), etag: 'W/"4"' });
            }
        });
        expect(visible('bs-warehouses-unavailable')).toBe(true);
        document.getElementById('formBarcodeSettings').dispatchEvent(new Event('submit', { cancelable: true }));
        await settle();
        expect(sent[0].scanRequiredWarehouseIds).toEqual([W1]);

        document.body.innerHTML = withList(false);
        sent.length = 0;
        await boot(SCRIPT, { permissions: (key) => key !== 'warehouse.barcode.settings.configure', fetchImpl: (url, o) => { if (o?.method === 'POST') sent.push(1); return json({ settings, etag: 'W/"4"' }); } });
        expect(document.querySelector('[data-setting-list="scanRequiredWarehouseIds"]').disabled).toBe(true);
        document.getElementById('formBarcodeSettings').dispatchEvent(new Event('submit', { cancelable: true }));
        await settle();
        expect(sent).toHaveLength(0);
    });
});

// ── DL-4: the label template screen ───────────────────────────────────────────────────────────────────
describe('MOD-0182 label templates — actions by key, no delete', () => {
    const SCRIPT = 'wwwroot/assets/js/Warehouse/LabelTemplates/index.js';
    const PAGE = `<table class="datatables-labeltemplates"></table>
        <div id="lt-list-error" class="d-none"><span data-lt-error-text></span><button id="lt-retry"></button></div>
        <form id="formLabelTemplate"></form>`;
    const template = (status) => ({ templateId: ID(1), name: 'Raf 100x50', labelType: 'Location', size: '100x50', humanReadableFields: ['BinCode'], isDefault: status === 'Active',
        status, version: 2, etag: 'W/"2"' });
    const actionsOf = (options, data) => {
        const host = document.createElement('div');
        host.innerHTML = options.config.columnDefs.find((d) => d.targets === -1).render(null, 'display', data);
        return Array.from(host.querySelectorAll('[data-action]')).map((a) => a.getAttribute('data-action'));
    };
    const only = (...keys) => (key) => keys.includes(key);

    it('each action is drawn only with its own key and only in the status it applies to', async () => {
        document.body.innerHTML = PAGE;
        let page = await boot(SCRIPT, { permissions: only('warehouse.barcode.label-templates.read') });
        for (const status of ['Active', 'Inactive']) expect(actionsOf(page.options, template(status))).toEqual(['quickView']);
        expect(page.options.toolbar.addNewText).toBe('');

        document.body.innerHTML = PAGE;
        page = await boot(SCRIPT, { permissions: only('warehouse.barcode.label-templates.read', 'warehouse.barcode.label-templates.activate') });
        expect(actionsOf(page.options, template('Inactive'))).toEqual(['quickView', 'activate']);
        expect(actionsOf(page.options, template('Active'))).toEqual(['quickView']); // "Pasifleştir" needs label-templates.deactivate

        document.body.innerHTML = PAGE;
        page = await boot(SCRIPT, { permissions: () => true });
        expect(actionsOf(page.options, template('Active'))).toEqual(['quickView', 'edit', 'deactivate']);
        expect(JSON.stringify(Object.keys(page.options.actions.onRowAction))).not.toMatch(/delete/i);
        expect(page.options.bulk).toBeUndefined();
    });
});

// ── DL-4: the label print screen — AC-52 ──────────────────────────────────────────────────────────────
describe('MOD-0182 label prints — "Bas" waits for the preview of the current form', () => {
    const SCRIPT = 'wwwroot/assets/js/Warehouse/LabelPrints/index.js';
    const PREVIEW = 'wwwroot/assets/js/Warehouse/LabelPrints/preview.js';
    const PAGE = `<table class="datatables-labelprints"></table>
        <div id="lp-list-error" class="d-none"><span data-lp-error-text></span><button id="lp-retry"></button></div>
        <input name="__RequestVerificationToken" value="t" />
        <div id="offcanvasCreateEdit"><h5 id="offcanvasCreateEditLabel"></h5><div id="formLabelPrintAlert" class="d-none"></div>
          <form id="formLabelPrint">
            <div data-reprint-only class="d-none"><span id="printReprintOf"></span></div>
            <select id="printType"><option value="Location" selected></option></select>
            <select id="printTemplate"><option value=""></option></select><small id="printTemplateUnavailable" class="d-none"></small>
            <select id="printLocation"><option value=""></option></select><select id="printScope"><option value="Single" selected></option><option value="Below"></option></select>
            <button type="button" id="btnAddSource"></button><small id="printLocationUnavailable" class="d-none"></small>
            <ul id="printSources"></ul><div id="printSourcesError"></div>
            <input id="printCopies" value="1" /><div id="printCopiesError"></div>
            <select id="printLanguage"><option value="" selected></option><option value="tr"></option></select>
            <div data-reprint-only class="d-none"><select id="printReason"><option value=""></option><option value="Damaged"></option><option value="Other"></option></select>
              <div id="printReasonError"></div></div>
            <div data-reprint-only class="d-none"><textarea id="printNote"></textarea><div id="printNoteError"></div></div>
          </form>
          <section data-preview><button type="button" id="btnPreviewLabel"></button><p data-preview-state></p>
            <div class="d-none" data-preview-card><img data-preview-image /><ol data-preview-lines></ol></div>
            <p class="d-none" data-preview-language></p><p data-preview-count></p></section>
          <button data-print-button type="button" id="btnPrintLabels" disabled></button></div>
        <div id="offcanvasDetailsPreview"><h5 id="offcanvasDetailsPreviewLabel"></h5><small id="oc-subtitle"></small><div id="oc-error" class="d-none"></div>
          <div id="oc-reprint"></div><dd id="oc-template"></dd><dd id="oc-count"></dd><dd id="oc-language"></dd><dd id="oc-created"></dd><dd id="oc-file"></dd>
          <p id="oc-pdf-language" class="d-none"></p><ul id="oc-sources"></ul><div id="oc-actions"></div></div>`;
    const PNG = 'iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNkYPhfDwAChwGA60e6kgAAAABJRU5ErkJggg==';
    const PREVIEW_OK = { labelType: 'Location', templateId: ID(1), templateVersion: 2, size: '100x50', labelCount: 2, barcodeContent: 'A-01', imagePng: PNG,
        fields: [{ field: 'BinCode', label: 'Raf kodu', value: 'A-01' }], language: 'tr', pdfLanguage: 'tr' };
    // WP-0182-DL4-FIX-01: zh asked, the PDF (and so the preview's lines) in English
    const PREVIEW_ZH = Object.assign({}, PREVIEW_OK, { fields: [{ field: 'Role', label: 'Role', value: 'Receiving' }], language: 'zh', pdfLanguage: 'en' });
    const JOB = (language, pdfLanguage) => ({ jobId: ID(2), number: 'GMG-LBL-000002', labelType: 'Location', templateName: 'Raf 100x50', templateVersion: 2, size: '100x50',
        sources: [], copies: 1, labelCount: 1, language, pdfLanguage, isReprint: false, fileSize: 2048, createdByName: 'Ayse', createdAt: '2026-12-04T08:00:00.000Z' });
    const click = async (id) => { document.getElementById(id).click(); await settle(); };
    const button = () => document.getElementById('btnPrintLabels');

    async function open(previewAnswers, job) {
        document.body.innerHTML = PAGE;
        new Function(read(PREVIEW))();
        const calls = [];
        const answers = [...previewAnswers];
        window.open = vi.fn();
        const page = await boot(SCRIPT, {
            fetchImpl: (url, init) => {
                calls.push({ url, method: (init && init.method) || 'GET', body: init && init.body ? JSON.parse(init.body) : null });
                if (url.startsWith('/Warehouse/LabelPrints/templates')) return json({ items: [{ value: ID(1), text: 'Raf 100x50', size: '100x50', isDefault: true }], available: true });
                if (url === '/Warehouse/LabelPrints/preview') { const [body, status] = answers.shift(); return json(body, status); }
                if (url === '/Warehouse/LabelPrints/create') return json({ success: true, message: 'ok', job: { jobId: ID(2), number: 'GMG-LBL-000001' } });
                if (job && url.startsWith('/Warehouse/LabelPrints/job/')) return json({ job });
                return json({});
            }
        });
        await page.options.toolbar.onAddNew();
        await settle();
        // one source: A-01, "This shelf"
        document.getElementById('printLocation').innerHTML = `<option value="${ID(3)}" selected>A-01</option>`;
        await click('btnAddSource');
        return { page, calls };
    }

    it('is disabled when the panel opens and stays disabled after a failed preview — and a click then prints nothing', async () => {
        const { calls } = await open([[{ error: { code: 'LABEL_SOURCE_INVALID', message: 'too many' } }, 422]]);
        expect(button().disabled).toBe(true);
        await click('btnPreviewLabel');
        expect(button().disabled).toBe(true);
        expect(document.querySelector('[data-preview-state]').textContent).toBe('too many');
        button().disabled = false; // even a forced click prints nothing without the current preview
        await click('btnPrintLabels');
        expect(calls.some((c) => c.url === '/Warehouse/LabelPrints/create')).toBe(false);
    });

    it('is enabled by the preview of the current form, disabled again by any change, and then prints with one idempotency key', async () => {
        const { calls } = await open([[PREVIEW_OK, 200], [PREVIEW_OK, 200]]);
        await click('btnPreviewLabel');
        expect(button().disabled).toBe(false);
        expect(document.querySelector('[data-preview-image]').getAttribute('src')).toBe(`data:image/png;base64,${PNG}`);
        expect(document.querySelector('[data-preview-lines]').textContent).toContain('A-01');

        // a change after the preview: the old preview no longer describes the print
        document.getElementById('printCopies').value = '3';
        document.getElementById('printCopies').dispatchEvent(new Event('input'));
        expect(button().disabled).toBe(true);

        await click('btnPreviewLabel');
        expect(button().disabled).toBe(false);
        const preview = calls.filter((c) => c.url === '/Warehouse/LabelPrints/preview').pop();
        expect(preview.body).toEqual({ labelType: 'Location', templateId: ID(1), sources: [{ locationId: ID(3), scope: 'Single' }], copies: 3 });

        await click('btnPrintLabels');
        const create = calls.filter((c) => c.url === '/Warehouse/LabelPrints/create');
        expect(create).toHaveLength(1);
        expect(create[0].body.idempotencyKey).toMatch(GUID);
        expect(create[0].body.copies).toBe(3);
        // the browser prints the stored PDF: the server never reaches a printer
        expect(window.open).toHaveBeenCalledWith(`/Warehouse/LabelPrints/file/${encodeURIComponent(ID(2))}`, '_blank', 'noopener');
    });

    // ── WP-0182-DL4-FIX-01 (KK-12, RR-1 = B): the PDF's language, said in the page's language when it is not the one chosen ──
    const note = () => document.querySelector('[data-preview-language]');
    /** The note's sentence with the drawn language in hole {0} and the chosen one after it (the test words keep their own holes). */
    const says = (text, drawn, chosen) => {
        expect(text.startsWith('⟦PdfLanguageNote⟧ ')).toBe(true);
        const d = text.indexOf(`⟦Label.Language.${drawn}⟧`);
        const c = text.indexOf(`⟦Label.Language.${chosen}⟧`);
        expect(d).toBeGreaterThan(0);
        expect(c).toBeGreaterThan(d);
    };

    it('the preview says the PDF is drawn in another language when pdfLanguage is not the chosen language — and nothing when they match', async () => {
        await open([[PREVIEW_ZH, 200], [PREVIEW_OK, 200]]);
        await click('btnPreviewLabel');
        expect(button().disabled).toBe(false); // the note does not hold "Bas" back (AC-52 unchanged)
        expect(note().classList.contains('d-none')).toBe(false);
        says(note().textContent, 'en', 'zh');
        expect(document.querySelector('[data-preview-lines]').textContent).toContain('Receiving');

        // the same language: no note; a change of the form wipes the old one
        document.getElementById('printCopies').value = '2';
        document.getElementById('printCopies').dispatchEvent(new Event('input'));
        expect(note().textContent).toBe('');
        expect(note().classList.contains('d-none')).toBe(true);
        await click('btnPreviewLabel');
        expect(note().textContent).toBe('');
        expect(note().classList.contains('d-none')).toBe(true);
    });

    it('the job panel says the same for a job whose PDF language is not the chosen one — and nothing for a job whose languages match', async () => {
        const detail = () => document.getElementById('oc-pdf-language');
        const ar = await open([], JOB('ar', 'en'));
        await ar.page.options.quickView.populate(JOB('ar', 'en'));
        await settle();
        expect(detail().classList.contains('d-none')).toBe(false);
        says(detail().textContent, 'en', 'ar');

        const tr = await open([], JOB('tr', 'tr'));
        await tr.page.options.quickView.populate(JOB('tr', 'tr'));
        await settle();
        expect(detail().textContent).toBe('');
        expect(detail().classList.contains('d-none')).toBe(true);
    });
});
