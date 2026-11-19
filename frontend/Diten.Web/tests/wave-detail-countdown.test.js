// MOD-0180 DL-4 — the wave detail page's countdown measured on the PRODUCTION scripts in jsdom (live tour 2026-11-19, observation 3):
// "Kesime 29 sa 2 dk kaldı" must move while the page stays open — the page re-writes it every 30 seconds from the reader's clock (no request),
// and once more the moment a hidden tab becomes visible again (a browser slows or stops the timers of a tab nobody looks at).
const fs = require('fs');
const path = require('path');

const root = path.resolve(__dirname, '..');
const detailsSource = fs.readFileSync(path.join(root, 'wwwroot/assets/js/Warehouse/Waves/details.js'), 'utf8');
const l10nSource = fs.readFileSync(path.join(root, 'wwwroot/assets/js/Warehouse/Waves/index.l10n.js'), 'utf8');

const WAVE_ID = 'b1111111-0000-0000-0000-000000000001';
const WAVE = {
    waveId: WAVE_ID, number: 'GMG-WAV-000001', warehouseId: 'a2222222-0000-0000-0000-000000000002', warehouseCode: 'D01', waveType: 'Cargo', status: 'Released',
    cutoffLocal: '2026-11-20T14:30', cutoffAtUtc: '2026-11-20T11:30:00.000Z', timeZoneId: 'Europe/Istanbul', orderCount: 1, lineCount: 1, plannedTaskCount: 1,
    progress: { pickPercent: 0, packPercent: 0, shipPercent: 0, pickTasksDone: 0, pickTasksTotal: 1 }, version: 5
};
const reply = (status, json) => ({ ok: status >= 200 && status < 300, status, json: async () => json });
const countdown = () => document.getElementById('wd-countdown').textContent;

async function mount(wave) {
    // every element the script addresses by id, so the test follows the script instead of a copy of the view
    const ids = Array.from(new Set(detailsSource.match(/'wd-[a-z-]+'/g).map((id) => id.slice(1, -1))));
    document.body.innerHTML = `<div id="wd-page" data-wave-id="${WAVE_ID}"></div>` + ids.filter((id) => id !== 'wd-page').map((id) => `<div id="${id}"></div>`).join('');
    window.Permissions = { has: (key) => key === 'warehouse.waves.read' };
    const calls = [];
    vi.stubGlobal('fetch', vi.fn(async (url) => {
        calls.push(url);
        return url.includes('/wave/') ? reply(200, { wave, etag: `W/"${wave.version}"` }) : reply(200, { items: [], total: 0, zones: [], pickers: [] });
    }));
    new Function(l10nSource)();
    window.L10n = Object.assign(window.L10n || {}, { Words: { 'Cutoff.Left': 'Kesime {0} sa {1} dk kaldı', 'Cutoff.Passed': 'Kesim {0} sa {1} dk önce geçti' } });
    new Function(detailsSource)();
    document.dispatchEvent(new Event('DOMContentLoaded'));
    await vi.advanceTimersByTimeAsync(0);
    await vi.advanceTimersByTimeAsync(0);
    return calls;
}

beforeEach(() => { vi.useFakeTimers({ now: new Date('2026-11-19T06:28:10.000Z') }); });

afterEach(() => {
    vi.useRealTimers();
    vi.unstubAllGlobals();
    delete window.WaveCutoff;
    delete window.L10n;
    delete window.Permissions;
    document.body.innerHTML = '';
});

describe('MOD-0180 wave detail — the countdown moves while the page is open', () => {
    it('is re-written from the reader\'s clock within the minute, with no request', async () => {
        const calls = await mount(WAVE);
        expect(countdown()).toBe('Kesime 29 sa 2 dk kaldı');
        const reads = calls.length;

        await vi.advanceTimersByTimeAsync(60000);
        expect(countdown()).toBe('Kesime 29 sa 1 dk kaldı');
        await vi.advanceTimersByTimeAsync(5 * 60000);
        expect(countdown()).toBe('Kesime 28 sa 56 dk kaldı');
        expect(calls.length).toBe(reads);                                            // the clock is the reader's: nothing is asked
    });

    it('is written again the moment a hidden tab becomes visible (its timers were paused)', async () => {
        await mount(WAVE);
        expect(countdown()).toBe('Kesime 29 sa 2 dk kaldı');

        vi.setSystemTime(new Date('2026-11-19T06:48:10.000Z'));                      // 20 minutes pass, no timer fires (a background tab)
        expect(countdown()).toBe('Kesime 29 sa 2 dk kaldı');
        document.dispatchEvent(new Event('visibilitychange'));
        expect(countdown()).toBe('Kesime 28 sa 42 dk kaldı');
    });

    it('says the cutoff has passed once it has, and a finished wave has no countdown', async () => {
        await mount(WAVE);
        vi.setSystemTime(new Date('2026-11-20T12:35:00.000Z'));
        document.dispatchEvent(new Event('visibilitychange'));
        expect(countdown()).toBe('Kesim 1 sa 5 dk önce geçti');
        document.body.innerHTML = '';

        await mount(Object.assign({}, WAVE, { status: 'Completed' }));
        expect(countdown()).toBe('');
    });
});
