// MOD-0180 DL-5 — the Wave Performance page (WAVEKPIS) measured on the PRODUCTION script in jsdom (pack §8.16, §11):
//  - one answer of the same-origin proxy is drawn TWICE for each of the four series: a chart and a table with the SAME values, day for day;
//  - a day without a value is "—" in the table and a gap (null) in the chart — never a zero; the cutoff hit rate (0..1) is shown as a percentage;
//  - without the chart library, or when it throws, the tables still carry everything and a sentence says the chart is missing;
//  - an answer with no fact says so instead of drawing empty charts; a refusal shows the service's sentence (503 → "Stok servisine ulaşılamadı.");
//  - a filter without a warehouse, with a broken range or with more than 92 days never leaves the browser;
//  - the CSV button asks the proxy's export with the SAME filter.
// The live measurement (a real warehouse, 375 px, Arabic, the downloaded file) is the live tour's.
const fs = require('fs');
const path = require('path');

const root = path.resolve(__dirname, '..');
const source = fs.readFileSync(path.join(root, 'wwwroot/assets/js/Warehouse/WaveKpis/index.js'), 'utf8');
const flush = async (turns = 8) => { for (let i = 0; i < turns; i++) await new Promise((resolve) => setTimeout(resolve, 0)); };

const WAREHOUSE = 'a2222222-0000-0000-0000-000000000002';
const MEMBERS = ['releasedCount', 'avgCompletionMinutes', 'cutoffHitRate', 'linesPerPickerHour'];
const WORDS = {
    'Kpi.Series.Released': 'Günlük serbest bırakılan dalga', 'Kpi.Series.AvgCompletion': 'Ortalama tamamlanma süresi', 'Kpi.Series.CutoffHitRate': 'Kesime yetişme oranı',
    'Kpi.Series.LinesPerPickerHour': 'Toplayıcı başına satır / saat', 'Kpi.MinutesValue': '{0} dk', PercentValue: '%{0}', 'Kpi.NoValue': 'değer yok',
    'Kpi.Exported': 'CSV dosyası indirildi.', 'WaveKpi.Error.RangeTooLarge': 'Aralık en çok 92 gün olabilir.',
    'WaveKpi.Error.RangeInvalid': 'Başlangıç ve bitiş tarihi seçin; başlangıç bitişten sonra olamaz.', 'WaveKpi.Error.WarehouseRequired': 'Bir depo seçin.',
    'Wave.Error.ServiceUnavailable': 'Stok servisine ulaşılamadı.', 'Wave.Error.Generic': 'Bir şeyler ters gitti.'
};

// the fixture of pack AC-51 as the service answers it: day 3 has no cutoff rate and no picker speed
const SERIES = {
    warehouseId: WAREHOUSE, from: '2026-03-10', to: '2026-03-12',
    days: [
        { date: '2026-03-10', releasedCount: 2, avgCompletionMinutes: 120, cutoffHitRate: 1, linesPerPickerHour: 3.2 },
        { date: '2026-03-11', releasedCount: 2, avgCompletionMinutes: 150, cutoffHitRate: 0.3333, linesPerPickerHour: 1 },
        { date: '2026-03-12', releasedCount: 1, avgCompletionMinutes: 1440 }
    ]
};

const reply = (status, json, headers = {}) => ({
    ok: status >= 200 && status < 300, status, json: async () => json, blob: async () => new Blob(['csv']), headers: { get: (name) => headers[name] || null }
});

let drawn;

function mount({ answer = reply(200, SERIES), withChart = true, chartThrows = false, canExport = true } = {}) {
    document.documentElement.lang = 'tr';
    document.body.innerHTML = `
        <form id="wk-filter-form" data-wk-max-days="92">
            <select id="wk-warehouse"><option value=""></option><option value="${WAREHOUSE}">D01</option></select>
            <input type="date" id="wk-from" /><input type="date" id="wk-to" />
            <select id="wk-type"><option value=""></option><option value="Cargo">Kargo</option></select>
            <button type="submit" id="wk-show"></button>${canExport ? '<button type="button" id="wk-export"></button>' : ''}
        </form>
        <div id="wk-warehouse-required"></div><div id="wk-error" class="d-none"></div><p id="wk-live"></p>
        <div id="wk-loading" class="d-none"></div><div id="wk-empty" class="d-none"></div>
        <div id="wk-body" class="d-none">${MEMBERS.map((m) => `
            <div id="wk-chart-${m}"></div><p id="wk-chart-note-${m}" class="d-none"></p>
            <table id="wk-table-${m}"><tbody></tbody></table>`).join('')}
        </div>`;
    drawn = {};
    window.L10n = { Words: WORDS };
    delete window.jQuery;
    if (withChart) {
        window.ApexCharts = function (box, options) {
            if (chartThrows) throw new Error('no canvas');
            this.render = () => { drawn[box.id] = options; };
            this.destroy = () => { delete drawn[box.id]; };
        };
    } else {
        delete window.ApexCharts;
    }

    const calls = [];
    vi.stubGlobal('fetch', vi.fn(async (url) => { calls.push(url); return answer; }));
    new Function(source)();
    return calls;
}

const byId = (id) => document.getElementById(id);
const fill = ({ warehouse = WAREHOUSE, from = '2026-03-10', to = '2026-03-12', type = '' } = {}) => {
    byId('wk-warehouse').value = warehouse;
    byId('wk-from').value = from;
    byId('wk-to').value = to;
    byId('wk-type').value = type;
};
const cells = (member) => [...byId(`wk-table-${member}`).querySelectorAll('tbody tr')].map((row) => row.querySelector('td').textContent);
const hidden = (id) => byId(id).classList.contains('d-none');

describe('MOD-0180 DL-5 — Wave Performance page', () => {
    it('draws each of the four series as a chart AND a table with the same values, day for day', async () => {
        const calls = mount();
        fill();
        await window.WaveKpis.load();

        expect(calls).toEqual([`/Warehouse/WaveKpis/series?warehouseId=${WAREHOUSE}&from=2026-03-10&to=2026-03-12`]);
        expect(hidden('wk-body')).toBe(false);
        expect(hidden('wk-empty')).toBe(true);
        expect(hidden('wk-error')).toBe(true);

        // the chart's numbers: the service's values (the rate as a percentage); a missing value is a gap, never 0
        expect(drawn['wk-chart-releasedCount'].series[0].data).toEqual([2, 2, 1]);
        expect(drawn['wk-chart-avgCompletionMinutes'].series[0].data).toEqual([120, 150, 1440]);
        expect(drawn['wk-chart-cutoffHitRate'].series[0].data.map((v) => (v === null ? null : Math.round(v * 100) / 100))).toEqual([100, 33.33, null]);
        expect(drawn['wk-chart-linesPerPickerHour'].series[0].data).toEqual([3.2, 1, null]);
        expect(drawn['wk-chart-releasedCount'].chart.type).toBe('bar');
        expect(drawn['wk-chart-cutoffHitRate'].yaxis.max).toBe(100);

        // the table says the SAME numbers the chart draws, formatted by the one formatter both use
        for (const series of window.WaveKpis.SERIES) {
            const chart = drawn[`wk-chart-${series.member}`];
            expect(cells(series.member)).toEqual(chart.series[0].data.map((value) => window.WaveKpis.valueText(series, value)));
            expect(chart.xaxis.categories).toHaveLength(3);
            expect(chart.series[0].name).toBe(WORDS[series.title]);
        }

        expect(cells('releasedCount')).toEqual(['2', '2', '1']);
        expect(cells('avgCompletionMinutes')).toEqual(['120 dk', '150 dk', '1.440 dk']);
        expect(cells('cutoffHitRate')).toEqual(['%100', '%33,3', '—']);
        expect(cells('linesPerPickerHour')).toEqual(['3,2', '1', '—']);
        // the day is the WAREHOUSE's day, written without a time-zone shift, as a row header
        const first = byId('wk-table-releasedCount').querySelector('tbody tr th');
        expect(first.getAttribute('scope')).toBe('row');
        expect(first.textContent).toBe('10.03.2026');
        // "—" is said, not only drawn
        expect(byId('wk-table-cutoffHitRate').querySelectorAll('tbody td')[2].getAttribute('aria-label')).toBe('değer yok');
    });

    it('sends the wave type with the filter and draws again over the old charts', async () => {
        const calls = mount();
        fill({ type: 'Cargo' });
        await window.WaveKpis.load();
        await window.WaveKpis.load();

        expect(calls).toHaveLength(2);
        expect(calls[1]).toBe(`/Warehouse/WaveKpis/series?warehouseId=${WAREHOUSE}&from=2026-03-10&to=2026-03-12&waveType=Cargo`);
        expect(Object.keys(drawn)).toHaveLength(4);
        expect(cells('releasedCount')).toHaveLength(3);
    });

    it.each([[false, false], [true, true]])('keeps the tables and says so when the chart cannot be drawn (library present: %s, throws: %s)', async (withChart, chartThrows) => {
        vi.spyOn(console, 'error').mockImplementation(() => {});
        mount({ withChart, chartThrows });
        fill();
        await window.WaveKpis.load();

        expect(cells('avgCompletionMinutes')).toEqual(['120 dk', '150 dk', '1.440 dk']);
        for (const member of MEMBERS) {
            expect(hidden(`wk-chart-${member}`)).toBe(true);
            expect(hidden(`wk-chart-note-${member}`)).toBe(false);
        }
    });

    it('says that nothing happened in the range instead of drawing empty charts', async () => {
        mount({ answer: reply(200, { warehouseId: WAREHOUSE, from: '2026-03-10', to: '2026-03-11', days: [{ date: '2026-03-10', releasedCount: 0 }, { date: '2026-03-11', releasedCount: 0 }] }) });
        fill({ to: '2026-03-11' });
        await window.WaveKpis.load();

        expect(hidden('wk-empty')).toBe(false);
        expect(hidden('wk-body')).toBe(true);
        expect(drawn).toEqual({});
    });

    it('shows the service refusal in its own sentence and hides the series', async () => {
        mount({ answer: reply(503, { error: { code: 'WAVE_INVENTORY_UNAVAILABLE', message: 'Stok servisine ulaşılamadı.' } }) });
        fill();
        await window.WaveKpis.load();

        expect(byId('wk-error').textContent).toBe('Stok servisine ulaşılamadı.');
        expect(hidden('wk-error')).toBe(false);
        expect(hidden('wk-body')).toBe(true);
    });

    it('falls back to the unreachable sentence when the answer is not JSON', async () => {
        mount({ answer: { ok: false, status: 502, json: async () => { throw new Error('html'); } } });
        fill();
        await window.WaveKpis.load();

        expect(byId('wk-error').textContent).toBe('Stok servisine ulaşılamadı.');
    });

    it.each([
        [{ warehouse: '' }, '', false],
        [{ from: '' }, WORDS['WaveKpi.Error.RangeInvalid'], true],
        [{ from: '2026-03-13' }, WORDS['WaveKpi.Error.RangeInvalid'], true],
        [{ from: '2026-01-01', to: '2026-04-03' }, WORDS['WaveKpi.Error.RangeTooLarge'], true]
    ])('never sends a filter outside the contract: %j', async (filter, sentence, warehouseNoticeHidden) => {
        const calls = mount();
        fill(filter);
        await window.WaveKpis.load();

        expect(calls).toEqual([]);
        expect(byId('wk-error').textContent).toBe(sentence);
        expect(hidden('wk-warehouse-required')).toBe(warehouseNoticeHidden);     // without a warehouse the page asks for one — that is not an error
        expect(hidden('wk-body')).toBe(true);
    });

    it('accepts exactly 92 days', async () => {
        const calls = mount();
        fill({ from: '2026-01-01', to: '2026-04-02' });
        await window.WaveKpis.load();

        expect(calls).toHaveLength(1);
        expect(window.WaveKpis.readFilter().query).toBe(`warehouseId=${WAREHOUSE}&from=2026-01-01&to=2026-04-02`);
    });

    it('downloads the CSV of the SAME filter and says so; a refusal is shown, not downloaded', async () => {
        const created = [];
        URL.createObjectURL = vi.fn(() => { created.push('blob:1'); return 'blob:1'; });
        URL.revokeObjectURL = vi.fn();
        const clicks = [];
        vi.spyOn(HTMLAnchorElement.prototype, 'click').mockImplementation(function () { clicks.push(this.download); });

        let calls = mount({ answer: reply(200, null, { 'Content-Disposition': 'attachment; filename=wave-kpis-2026-03-10-2026-03-12.csv' }) });
        fill({ type: 'Cargo' });
        await window.WaveKpis.exportCsv();
        expect(calls).toEqual([`/Warehouse/WaveKpis/export?warehouseId=${WAREHOUSE}&from=2026-03-10&to=2026-03-12&waveType=Cargo`]);
        expect(clicks).toEqual(['wave-kpis-2026-03-10-2026-03-12.csv']);
        expect(byId('wk-live').textContent).toBe('CSV dosyası indirildi.');
        expect(byId('wk-export').disabled).toBe(false);

        calls = mount({ answer: reply(400, { error: { code: 'WAVE_KPI_RANGE_TOO_LARGE', message: 'Aralık en çok 92 gün olabilir.' } }) });
        fill();
        await window.WaveKpis.exportCsv();
        expect(calls).toHaveLength(1);
        expect(clicks).toHaveLength(1);                                           // nothing new was downloaded
        expect(byId('wk-error').textContent).toBe('Aralık en çok 92 gün olabilir.');

        calls = mount();
        fill({ from: '2026-01-01', to: '2026-04-03' });
        await window.WaveKpis.exportCsv();
        expect(calls).toEqual([]);                                                // 93 days never leave the browser
        expect(byId('wk-error').textContent).toBe(WORDS['WaveKpi.Error.RangeTooLarge']);
    });

    it('binds the form and the button once the page is ready and starts with the last 30 days', async () => {
        const calls = mount();
        await flush();
        expect(byId('wk-from').value).toMatch(/^\d{4}-\d{2}-\d{2}$/);
        const span = (Date.parse(byId('wk-to').value) - Date.parse(byId('wk-from').value)) / 86400000;
        expect(Math.round(span)).toBe(29);

        fill();
        byId('wk-filter-form').dispatchEvent(new Event('submit', { cancelable: true }));
        await flush();
        expect(calls).toHaveLength(1);
        expect(cells('releasedCount')).toEqual(['2', '2', '1']);
    });
});
