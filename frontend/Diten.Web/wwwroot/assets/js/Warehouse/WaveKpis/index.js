/**
 * MOD-0180 DL-5 — Dalga Performansı (WAVEKPIS) — the page script.
 *
 * ONE answer, two views: '/Warehouse/WaveKpis/series' (same-origin proxy → getWaveKpis) gives one row per local day of the warehouse; each of
 * the four series is drawn from it TWICE — as a chart (ApexCharts, the repo's vendored library) and as a plain table with the same values. The
 * table is the accessible view (the chart is aria-hidden); if the chart library is missing or throws, the table still carries everything and a
 * sentence says so. A day without a value is "—" in the table and a gap in the chart — never a zero.
 *
 * The CSV button (drawn only for warehouse.waves.kpis.export) downloads '/Warehouse/WaveKpis/export' with the SAME filter; the service writes
 * the file (header in the page's language, numbers with a '.' decimal). The browser never calls the inventory service or the Gateway.
 */
'use strict';

const WaveKpis = (function () {
    const root = '/Warehouse/WaveKpis';
    const L = () => window.L10n || {};
    const W = (key) => (L().Words || {})[key] || '';
    const byId = (id) => document.getElementById(id);
    const format = (template, ...values) => values.reduce((text, value, i) => text.replace(`{${i}}`, value ?? ''), template || '');
    const locale = () => document.documentElement.lang || undefined;
    const DASH = '—';

    // wire member → how its value is shown (the table and the chart's labels use the SAME text)
    const SERIES = [
        { member: 'releasedCount', title: 'Kpi.Series.Released', type: 'bar', decimals: 0 },
        { member: 'avgCompletionMinutes', title: 'Kpi.Series.AvgCompletion', type: 'line', decimals: 1, wrap: 'Kpi.MinutesValue' },
        { member: 'cutoffHitRate', title: 'Kpi.Series.CutoffHitRate', type: 'line', decimals: 1, scale: 100, max: 100, wrap: 'PercentValue' },
        { member: 'linesPerPickerHour', title: 'Kpi.Series.LinesPerPickerHour', type: 'line', decimals: 2 }
    ];

    const charts = {};

    const number = (value, decimals) => Number(value).toLocaleString(locale(), { minimumFractionDigits: 0, maximumFractionDigits: decimals });
    const present = (value) => value !== undefined && value !== null;
    // the number a series shows for a day (the rate travels as 0..1 and is shown as a percentage); null = the day has no value
    const shown = (series, day) => (present(day[series.member]) ? Number(day[series.member]) * (series.scale || 1) : null);
    const valueText = (series, value) => {
        if (value === null) return DASH;
        const text = number(value, series.decimals);
        return series.wrap ? format(W(series.wrap), text) : text;
    };
    // a day as the reader's calendar writes it — built from its parts, never through a time zone (the day is the WAREHOUSE's)
    const dayText = (date) => {
        const [y, m, d] = String(date).split('-').map(Number);
        return new Date(Date.UTC(y, m - 1, d)).toLocaleDateString(locale(), { timeZone: 'UTC', year: 'numeric', month: '2-digit', day: '2-digit' });
    };

    const showAlert = (id, text) => { const box = byId(id); if (box) { box.textContent = text || ''; box.classList.toggle('d-none', !text); } };
    const toggle = (id, hidden) => byId(id)?.classList.toggle('d-none', hidden);
    const say = (text) => { const live = byId('wk-live'); if (live) live.textContent = text || ''; };
    const failure = (json) => json?.error?.message || W('Wave.Error.Generic');

    // ─── Filter ──────────────────────────────────────────────────────────────
    const iso = (date) => `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')}`;
    const dayNumber = (text) => { const [y, m, d] = text.split('-').map(Number); return Math.round(Date.UTC(y, m - 1, d) / 86400000); };
    const maxDays = () => Number(byId('wk-filter-form')?.dataset.wkMaxDays) || 92;

    /** The filter as the proxy's query, or the resx key of what is missing / wrong (nothing is sent then). */
    const readFilter = () => {
        const warehouse = byId('wk-warehouse')?.value || '';
        const from = byId('wk-from')?.value || '';
        const to = byId('wk-to')?.value || '';
        const type = byId('wk-type')?.value || '';
        if (!warehouse) return { error: 'WaveKpi.Error.WarehouseRequired', warehouseMissing: true };
        if (!/^\d{4}-\d{2}-\d{2}$/.test(from) || !/^\d{4}-\d{2}-\d{2}$/.test(to) || from > to) return { error: 'WaveKpi.Error.RangeInvalid' };
        if (dayNumber(to) - dayNumber(from) + 1 > maxDays()) return { error: 'WaveKpi.Error.RangeTooLarge' };
        const query = new URLSearchParams({ warehouseId: warehouse, from, to });
        if (type) query.set('waveType', type);
        return { query: query.toString() };
    };

    // ─── The two views of a series ───────────────────────────────────────────
    const drawTable = (series, days) => {
        const body = byId(`wk-table-${series.member}`)?.querySelector('tbody');
        if (!body) return;
        body.replaceChildren(...days.map((day) => {
            const row = document.createElement('tr');
            const date = document.createElement('th');
            date.scope = 'row';
            date.className = 'fw-normal';
            date.textContent = dayText(day.date);
            const value = document.createElement('td');
            value.className = 'text-end';
            value.dir = 'ltr';
            const amount = shown(series, day);
            value.textContent = valueText(series, amount);
            if (amount === null) value.setAttribute('aria-label', W('Kpi.NoValue'));
            row.append(date, value);
            return row;
        }));
    };

    const drawChart = (series, days) => {
        const box = byId(`wk-chart-${series.member}`);
        const note = byId(`wk-chart-note-${series.member}`);
        if (!box) return;
        charts[series.member]?.destroy?.();
        delete charts[series.member];
        box.replaceChildren();
        let drawn = false;
        if (typeof window.ApexCharts === 'function') {
            try {
                const chart = new window.ApexCharts(box, {
                    chart: { type: series.type, height: 240, toolbar: { show: false }, zoom: { enabled: false }, fontFamily: 'inherit', animations: { enabled: false } },
                    series: [{ name: W(series.title), data: days.map((day) => shown(series, day)) }],
                    colors: ['#696cff'],
                    stroke: { width: series.type === 'line' ? 2 : 0, curve: 'straight' },
                    markers: { size: series.type === 'line' ? 3 : 0 },
                    plotOptions: { bar: { borderRadius: 3, columnWidth: '60%' } },
                    dataLabels: { enabled: false },
                    legend: { show: false },
                    xaxis: { categories: days.map((day) => dayText(day.date)), labels: { rotate: -45, hideOverlappingLabels: true }, tickAmount: Math.min(days.length, 12) },
                    yaxis: { min: 0, max: series.max, forceNiceScale: !series.max, labels: { formatter: (v) => valueText(series, v) } },
                    tooltip: { y: { formatter: (v) => valueText(series, present(v) ? v : null) } }
                });
                chart.render();
                charts[series.member] = chart;
                drawn = true;
            } catch (error) {
                console.error('[WaveKpis] The chart could not be drawn.', error);
            }
        }

        box.classList.toggle('d-none', !drawn);
        note?.classList.toggle('d-none', drawn);
    };

    /** Draws the answer: every series as its table and its chart. An answer with no fact at all says so instead. */
    const render = (answer) => {
        const days = Array.isArray(answer?.days) ? answer.days : [];
        const empty = days.every((day) => !(Number(day.releasedCount) > 0) && SERIES.slice(1).every((series) => !present(day[series.member])));
        toggle('wk-empty', !empty);
        toggle('wk-body', empty);
        if (empty) return;
        SERIES.forEach((series) => { drawTable(series, days); drawChart(series, days); });
    };

    // ─── Reads ───────────────────────────────────────────────────────────────
    let sequence = 0;

    const load = async () => {
        const filter = readFilter();
        toggle('wk-warehouse-required', !filter.warehouseMissing);
        if (filter.error) {
            showAlert('wk-error', filter.warehouseMissing ? '' : W(filter.error));
            toggle('wk-body', true);
            toggle('wk-empty', true);
            return;
        }

        const mine = ++sequence;
        showAlert('wk-error', '');
        toggle('wk-loading', false);
        let ok = false;
        let json = null;
        try {
            const res = await fetch(`${root}/series?${filter.query}`, { credentials: 'same-origin', headers: { Accept: 'application/json' } });
            ok = res.ok;
            try { json = await res.json(); } catch (error) { json = null; }
        } catch (error) {
            ok = false;
        }

        if (mine !== sequence) return; // a newer filter was applied while this one was read
        toggle('wk-loading', true);
        if (!ok) {
            toggle('wk-body', true);
            toggle('wk-empty', true);
            showAlert('wk-error', json ? failure(json) : W('Wave.Error.ServiceUnavailable'));
            return;
        }

        render(json);
    };

    const exportCsv = async () => {
        const filter = readFilter();
        toggle('wk-warehouse-required', !filter.warehouseMissing);
        if (filter.error) { showAlert('wk-error', W(filter.error)); return; }
        showAlert('wk-error', '');
        const button = byId('wk-export');
        if (button) button.disabled = true;
        try {
            const res = await fetch(`${root}/export?${filter.query}`, { credentials: 'same-origin', headers: { Accept: 'text/csv' } });
            if (!res.ok) {
                let json = null;
                try { json = await res.json(); } catch (error) { json = null; }
                showAlert('wk-error', json ? failure(json) : W('Wave.Error.ServiceUnavailable'));
                return;
            }

            const name = /filename\*?=(?:UTF-8'')?"?([^";]+)"?/i.exec(res.headers.get('Content-Disposition') || '')?.[1] || 'wave-kpis.csv';
            const url = URL.createObjectURL(await res.blob());
            const link = document.createElement('a');
            link.href = url;
            link.download = decodeURIComponent(name);
            document.body.append(link);
            link.click();
            link.remove();
            URL.revokeObjectURL(url);
            say(W('Kpi.Exported'));
        } catch (error) {
            showAlert('wk-error', W('Wave.Error.ServiceUnavailable'));
        } finally {
            if (button) button.disabled = false;
        }
    };

    // ─── Warehouse picker (LOCATION master through the page's proxy) ─────────
    const bindWarehouse = () => {
        const el = byId('wk-warehouse');
        if (!el || !window.jQuery?.fn?.select2) return;
        const $el = window.jQuery(el);
        $el.select2({
            placeholder: $el.data('placeholder') || '',
            allowClear: true,
            width: '100%',
            language: { searching: () => L().Searching || '', noResults: () => L().NoResults || '' },
            ajax: {
                url: `${root}/warehouses`,
                dataType: 'json',
                delay: 250,
                data: (params) => ({ q: params.term || '' }),
                processResults: (answer) => {
                    const notice = byId('wk-picker-unavailable');
                    if (notice) { notice.textContent = answer?.available === false ? W('Wave.Error.ServiceUnavailable') : ''; notice.classList.toggle('d-none', answer?.available !== false); }
                    return { results: (answer?.items || []).map((item) => ({ id: item.value, text: item.text })) };
                }
            }
        });
        $el.on('change', load);
    };

    const init = () => {
        const form = byId('wk-filter-form');
        if (!form) return;
        // the first view: the last 30 days up to today
        const today = new Date();
        const start = new Date(today.getFullYear(), today.getMonth(), today.getDate() - 29);
        if (!byId('wk-to').value) byId('wk-to').value = iso(today);
        if (!byId('wk-from').value) byId('wk-from').value = iso(start);
        form.addEventListener('submit', (event) => { event.preventDefault(); load(); });
        byId('wk-export')?.addEventListener('click', exportCsv);
        bindWarehouse();
    };

    return { init, load, render, readFilter, exportCsv, valueText, shown, SERIES };
})();

window.WaveKpis = WaveKpis;
if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', WaveKpis.init);
else WaveKpis.init();
