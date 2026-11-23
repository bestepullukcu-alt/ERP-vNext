/**
 * MOD-0180 DL-4 — Dalga Planlayıcı (WAVEPLANNER) — the page's start: the warehouse picker (the board shows ONE warehouse — the service requires
 * it), the two search boxes of the left list and the refresh button. The board itself — rows, cards, the keyboard, drag-and-drop and the two
 * writes — is planner.js (window.WavePlanner). Same-origin proxy '/Warehouse/WavePlanner' only.
 */
'use strict';

const WavePlannerPage = (function () {
    const root = '/Warehouse/WavePlanner';
    const L = () => window.L10n || {};
    const W = (key) => (L().Words || {})[key] || '';
    const byId = (id) => document.getElementById(id);

    const reload = () => {
        window.WavePlanner.setFilters(byId('wp-search')?.value, byId('wp-shipto')?.value);
        return window.WavePlanner.load(byId('wp-warehouse')?.value || '');
    };

    const initWarehousePicker = () => {
        const el = byId('wp-warehouse');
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
                    const notice = byId('wp-picker-unavailable');
                    if (notice) { notice.textContent = answer?.available === false ? W('Wave.Error.ServiceUnavailable') : ''; notice.classList.toggle('d-none', answer?.available !== false); }
                    return { results: (answer?.items || []).map((item) => ({ id: item.value, text: item.text })) };
                }
            }
        });
        $el.on('change', reload);
    };

    let typing = null;
    const onType = () => {
        window.clearTimeout(typing);
        typing = window.setTimeout(reload, 350);
    };

    return {
        init: function () {
            if (!byId('wp-board') || !window.WavePlanner) return;
            window.WavePlanner.bind();
            initWarehousePicker();
            byId('wp-search')?.addEventListener('input', onType);
            byId('wp-shipto')?.addEventListener('input', onType);
            byId('wp-refresh')?.addEventListener('click', reload);
            window.WavePlanner.render();
        }
    };
})();

document.addEventListener('DOMContentLoaded', () => WavePlannerPage.init());
