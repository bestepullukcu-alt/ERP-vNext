/**
 * WP-VW-W6 · W6-WEB-a — Details: one pre-order, read only, with the order's own abilities as buttons (can.*): edit (a
 * draft of the caller), the approval screen (the resolved approver), the document, cancel (a reason is required — D5),
 * copy into a new draft (rejected / cancelled — D6) and retry a failed transmission (sales operations). The CRM checks
 * each again; a refusal is said in the rule source's words.
 */
'use strict';

const PreOrderDetails = (function () {
    const U = window.PreOrdersUi;
    const L = () => window.L10n || {};
    const byId = (id) => document.getElementById(id);
    const root = byId('po-root');
    const endpoint = '/Commercial/PreOrders/api';
    let order = null;

    const alertBox = (text) => { const a = byId('po-alert'); a.textContent = text || ''; a.classList.toggle('d-none', !text); };
    const toggle = (id, on) => byId(id)?.classList.toggle('d-none', !on);

    const draw = () => {
        const o = order;
        byId('po-title').innerHTML = U.Th('DetailsTitleOrder', o.code);
        byId('po-subtitle').innerHTML = U.bidi((o.pharmacy || {}).name || '') + (o.depot ? ' · ' + U.bidi(o.depot.name) : '');
        byId('po-status').innerHTML = U.statusBadge(o.status);
        // SYNC S1B (crm-sync-s1b-uic-01) — the FORM's card map, read only: head · timeline · pharmacy · lines · this pharmacy's
        // previous orders · delivery · summary · is approval needed? · the pharmacist's signature
        const cards = U.detailCards(o);
        byId('po-facts').innerHTML = cards.head;
        byId('po-timeline').innerHTML = U.timelineHtml(o);
        byId('po-pharmacy').innerHTML = cards.pharmacy;
        byId('po-lines').innerHTML = U.linesTable(o);
        byId('po-delivery').innerHTML = cards.delivery;
        byId('po-summary').innerHTML = U.totals(o);
        byId('po-need').innerHTML = cards.approval;
        byId('po-signed').innerHTML = cards.signature;
        loadPrevious(o);
        const can = o.can || {};
        toggle('po-open-edit', can.edit);
        toggle('po-open-approve', can.decide);
        toggle('po-open-document', true);
        toggle('po-cancel', can.cancel);
        toggle('po-copy', can.copy);
        toggle('po-retry', can.retryTransmission && o.status === 'transmission_failed');
        byId('po-body').classList.remove('d-none');
    };

    /** This pharmacy's previous orders (the form's own source: the list read, the last three, never this order) — read only. */
    const loadPrevious = async (o) => {
        const host = byId('po-previous');
        const none = '<p class="text-muted small mb-0">' + U.esc(L().PreviousOrdersNone) + '</p>';
        const pharmacyId = (o.pharmacy || {}).id;
        if (!host || !pharmacyId) { if (host) { host.innerHTML = none; } return; }
        const r = await U.request('GET', endpoint + '/list?start=0&length=4&pharmacy=' + encodeURIComponent(pharmacyId));
        const items = ((U.data(r) || {}).items || []).filter((x) => x.id !== o.id).slice(0, 3);
        host.innerHTML = items.length
            ? '<ul class="list-unstyled mb-0 po-previous">' + items.map((x) => '<li class="d-flex flex-wrap align-items-center gap-2 py-1 border-bottom"><a class="fw-medium" href="/Commercial/PreOrders/Details/' + encodeURIComponent(x.id) + '">' + U.bidi(x.code) + '</a><small class="text-muted">' + U.esc(U.day(x.createdAt)) + '</small><small class="text-muted">' + U.esc(U.T('LinesCount', window.PreOrdersCore.num(x.lineCount, U.culture(), 0))) + '</small><span class="ms-auto text-heading">' + U.esc(x.priceMode === 'priced' ? U.money(x.gross, x.currency) : L().QuantityModeShort) + '</span>' + U.statusBadge(x.status) + '</li>').join('') + '</ul>'
            : none;
    };

    const load = async () => {
        const r = await U.request('GET', endpoint + '/orders/' + encodeURIComponent(root.getAttribute('data-order-id')));
        const o = U.data(r);
        if (!o) { alertBox(U.errorText(r)); return; }
        order = o;
        alertBox('');
        draw();
    };

    const act = async (action, body) => {
        const r = await U.request('POST', endpoint + '/orders/' + encodeURIComponent(order.id) + '/' + action, body);
        if (!r.ok) { alertBox(U.errorText(r)); return null; }
        return U.data(r);
    };

    const init = () => {
        if (!root || !U) return;
        U.takeFlashToast();
        byId('po-cancel').addEventListener('click', async () => {
            const reason = await U.askReason(L().CancelTitle, L().CancelText, L().CancelConfirm);
            if (!reason) return;
            if (await act('cancel', { reason: reason, expectedVersion: order.version })) { U.toast(L().CancelledToast, 'success'); load(); }
        });
        byId('po-copy').addEventListener('click', async () => {
            const copy = await act('copy', {});
            if (copy) { window.location.href = '/Commercial/PreOrders/Edit/' + encodeURIComponent(copy.id); }
        });
        byId('po-retry').addEventListener('click', async () => {
            if (await act('retry-transmission', { expectedVersion: order.version })) { U.toast(L().RetryToast, 'info'); load(); }
        });
        load();
    };

    return { init: init };
})();

document.addEventListener('DOMContentLoaded', () => PreOrderDetails.init());
