/**
 * SYNC S1B — screen D · one FX rate (MOD-0156 §5 FxRates Details): the rate's own fields (company · pair · day · rate ·
 * source), who created it and its last change. Read only; "Correct" opens the correction form for commercial.fx-rates.update.
 * The rate comes from the same-origin proxy's single-rate read (/Commercial/Pricing/api/fx-rates/{id}).
 */
'use strict';

const FxRateDetails = (function () {
    const U = window.PreOrdersUi;
    const PU = window.PricingUi;
    const L = () => window.L10n || {};
    const byId = (id) => document.getElementById(id);
    const root = byId('pr-detail-root');
    const endpoint = PU ? PU.api + '/fx-rates' : '';
    const flag = (n) => !!root && root.getAttribute('data-' + n) === 'true';

    const alertBox = (t) => { const a = byId('pr-alert'); a.textContent = t || ''; a.classList.toggle('d-none', !t); };
    const fact = (key, html) => '<div class="col-6 col-md-4"><dt class="small text-muted fw-normal">' + U.esc(L()[key]) + '</dt><dd class="mb-0 text-heading">' + html + '</dd></div>';
    const pair = (r) => U.esc((r.fromCurrency || '') + ' \u2192 ' + (r.toCurrency || ''));
    /** The writer by NAME (the CRM resolves it); no name -> a dash, never the user id (G-3). */
    const who = (name) => U.bidi(name || '\u2014');

    const draw = (r, companies) => {
        byId('pr-title').innerHTML = pair(r);
        byId('pr-subtitle').textContent = U.day(r.rateDate);
        byId('pr-facts').innerHTML = '<dl class="row g-3 mb-0">'
            + fact('ColCompany', U.bidi(PU.companyName(companies, r.legalEntityId) || r.legalEntityId || ''))
            + fact('ColPair', pair(r))
            + fact('ColRateDate', U.esc(U.day(r.rateDate)))
            + fact('ColRate', U.esc(window.PreOrdersCore.num(r.rate, U.culture(), 6)))
            + fact('ColSource', U.bidi(r.source || ''))
            + '</dl>';
        byId('pr-changes').innerHTML = '<dl class="row g-3 mb-0">'
            + fact('ColCreated', U.esc(U.moment(r.createdAt)) + ' \u00b7 ' + who(r.createdByName))
            + (r.updatedAt && r.updatedBy ? fact('ColUpdated', U.esc(U.moment(r.updatedAt)) + ' \u00b7 ' + who(r.updatedByName)) : '')
            + '</dl>';
        const edit = byId('pr-edit');
        edit.setAttribute('href', '/Commercial/Pricing/FxRates/Edit/' + encodeURIComponent(r.id));
        edit.classList.toggle('d-none', !flag('can-update'));
    };

    const init = async () => {
        if (!root || !U || !PU) return;
        const [response, companies] = await Promise.all([
            U.request('GET', endpoint + '/' + encodeURIComponent(root.getAttribute('data-id'))),
            PU.loadCompanies().catch(() => [])
        ]);
        const rate = U.data(response);
        if (!rate || !rate.id) { alertBox(U.errorText(response)); return; }
        draw(rate, companies);
    };

    return { init: init };
})();

document.addEventListener('DOMContentLoaded', () => FxRateDetails.init());
