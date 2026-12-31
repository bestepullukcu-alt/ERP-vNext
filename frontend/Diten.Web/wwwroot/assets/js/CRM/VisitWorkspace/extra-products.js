/**
 * WP-VW-W4-FIX-e — the ONE extra-product picker (search + chips + role), used by the unplanned-visit dialog and the
 * detail panel's "edit products" (Visit Workspace) and by "+ add product" (Visit Presentation). The rules are
 * extra-products-core.js (window.VisitExtraProductsCore, tested in Node); this file draws and wires. The search is the
 * Visit Planning product proxy (MDM selector, `search`), the "no presentation content" sign its product-content read
 * (a sign only: a failed read shows nothing and blocks nothing). Every text comes from the page's own labels (L).
 *
 *   VisitExtraProducts.create({ host, L, searchUrl, contentUrl, unplanned, chips, onChange }) → { chips(), set(chips, unplanned) }
 */
(function (window) {
    'use strict';

    const X = window.VisitExtraProductsCore;
    if (!X) { return; }

    const esc = s => String(s == null ? '' : s).replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;').replace(/'/g, '&#39;');
    const bidi = s => '<bdi>' + esc(s) + '</bdi>';
    const fmt = (t, ...a) => a.reduce((x, v, i) => x.split('{' + i + '}').join(String(v)), String(t || ''));
    const getJson = url => fetch(url, { credentials: 'same-origin', headers: { Accept: 'application/json' } })
        .then(r => r.text().then(t => { let b = null; try { b = t ? JSON.parse(t) : null; } catch (e) { b = null; } return { ok: r.ok, status: r.status, body: b }; }))
        .catch(() => ({ ok: false, status: 0, body: null }));

    let seq = 0;

    function create(options) {
        const o = options || {};
        const host = o.host;
        const L = o.L || {};
        const id = 'vxp' + (++seq);
        const state = { chips: (o.chips || []).slice(), unplanned: !!o.unplanned, results: [], journeys: {}, timer: null, asked: 0, note: '' };
        if (!host) { return { chips: () => state.chips.slice(), set: () => {} }; }

        host.innerHTML = '<ul class="list-unstyled mb-2 vxp-chips" id="' + id + '-chips"></ul>'
            + '<input type="search" class="form-control form-control-sm" id="' + id + '-search" autocomplete="off" placeholder="' + esc(L.XpSearch || '') + '" aria-label="' + esc(L.XpSearch || '') + '">'
            + '<div class="small text-muted mt-1 d-none" id="' + id + '-note" role="status"></div>'
            + '<div class="list-group mt-1 vxp-results" id="' + id + '-results"></div>';
        const node = suffix => host.querySelector('#' + id + '-' + suffix);

        const changed = () => { if (typeof o.onChange === 'function') { o.onChange(state.chips.slice()); } };

        function roleText(role) { return role === X.PROMO ? L.RolePromo || '' : L.RoleReminder || ''; }

        function journeyBadge(productId) {
            const n = state.journeys[productId];
            if (typeof n !== 'number') { return ''; }
            if (n === 0) { return ' <span class="vw-content-badge vw-content-badge-none">' + esc(L.XpNoContent || '') + '</span>'; }
            return n > 1 ? ' <span class="vw-content-badge vw-content-badge-several">' + esc(L.XpSeveralJourneys || '') + '</span>' : '';
        }

        function render() {
            const chips = node('chips');
            chips.innerHTML = state.chips.length
                ? state.chips.map(c => '<li class="d-flex justify-content-between align-items-center gap-2 py-1 vxp-chip' + (c.locked ? ' vxp-locked' : '') + '" data-pid="' + esc(c.productId) + '">'
                    + '<span class="d-flex gap-1 align-items-center flex-wrap" style="min-width:0">' + (c.locked ? '<i class="bx bx-lock-alt" aria-hidden="true"></i>' : '')
                    + '<span>' + bidi(c.name || '') + '</span>' + (c.extra ? '<span class="vw-extra-chip">' + esc(L.XpExtra || '') + '</span>' : '') + journeyBadge(c.productId) + '</span>'
                    + (c.locked
                        ? '<span class="d-flex gap-1 align-items-center"><span class="vw-role ' + (c.role === X.PROMO ? 'vw-role-promo' : 'vw-role-reminder') + '">' + esc(roleText(c.role)) + '</span>'
                            + '<span class="visually-hidden">' + esc(c.extra ? L.XpLockedExtra || '' : L.XpLocked || '') + '</span></span>'
                        : '<span class="d-flex gap-1 align-items-center"><select class="form-select form-select-sm vxp-role" data-pid="' + esc(c.productId) + '" aria-label="' + esc(L.XpRole || '') + '">'
                            + [X.PROMO, X.NON_PROMO].map(r => '<option value="' + r + '"' + (c.role === r ? ' selected' : '') + '>' + esc(roleText(r)) + '</option>').join('') + '</select>'
                            + '<button type="button" class="btn btn-sm btn-icon btn-text-secondary vxp-remove" data-pid="' + esc(c.productId) + '" aria-label="' + esc(L.XpRemove || '') + '"><i class="bx bx-x"></i></button></span>')
                    + '</li>').join('')
                : '<li class="text-muted small">' + esc(L.XpNone || '') + '</li>';
            const full = X.extraCount(state.chips) >= X.MAX;
            node('results').innerHTML = state.results.map(p => '<button type="button" class="list-group-item list-group-item-action vxp-add" data-pid="' + esc(p.productId) + '"'
                + (full || state.chips.some(c => c.productId === p.productId) ? ' disabled' : '') + '>' + bidi(p.productName || p.productCode || '') + journeyBadge(p.productId) + '</button>').join('');
            const note = node('note');
            const text = full ? fmt(L.XpMax || '{0}', X.MAX) : state.note;
            note.textContent = text || '';
            note.classList.toggle('d-none', !text);
        }

        function readContent(products) {
            if (!o.contentUrl) { return; }
            const ids = (products || []).map(p => p.productId).filter(x => x && !(x in state.journeys)).slice(0, 50);
            if (!ids.length) { return; }
            getJson(o.contentUrl + '?productIds=' + encodeURIComponent(ids.join(','))).then(r => {
                const rows = r.ok && r.body ? (Array.isArray(r.body) ? r.body : r.body.data || r.body.Data || []) : [];
                if (!Array.isArray(rows)) { return; }
                rows.forEach(x => { if (x && x.productId) { state.journeys[x.productId] = x.publishedJourneyCount; } });
                render();
            });
        }

        function search() {
            const q = node('search').value.trim();
            clearTimeout(state.timer);
            const asked = ++state.asked; // WP-VW-W4-FIX-n — also a too short text: an answer on its way draws nothing
            state.note = '';
            state.results = []; render(); // the rows of the text before are gone at once
            if (q.length < 2) { return; }
            state.timer = setTimeout(() => getJson(o.searchUrl + '?search=' + encodeURIComponent(q) + '&pageSize=20').then(r => {
                if (asked !== state.asked) { return; } // a newer search is on its way
                const body = r.body && r.body.data !== undefined ? r.body.data : r.body;
                state.results = r.ok && body && Array.isArray(body.options) ? body.options : [];
                state.note = !r.ok ? L.XpSearchFailed || '' : state.results.length ? '' : L.XpNoMatches || '';
                render();
                readContent(state.results);
            }), 250);
        }

        host.addEventListener('input', e => { if (e.target && e.target.id === id + '-search') { search(); } });
        host.addEventListener('change', e => {
            const sel = e.target && e.target.closest ? e.target.closest('.vxp-role') : null;
            if (sel) { state.chips = X.setRole(state.chips, sel.getAttribute('data-pid'), sel.value); changed(); }
        });
        host.addEventListener('click', e => {
            const add = e.target.closest('.vxp-add');
            if (add) {
                const p = state.results.find(x => x.productId === add.getAttribute('data-pid'));
                const res = X.addChip(state.chips, p, state.unplanned);
                state.chips = res.chips;
                state.note = res.refused === 'duplicate' ? L.XpDuplicate || '' : '';
                render(); changed();
                return;
            }
            const rm = e.target.closest('.vxp-remove');
            if (rm) { state.chips = X.removeChip(state.chips, rm.getAttribute('data-pid')); render(); changed(); }
        });

        render();
        readContent(state.chips);
        return {
            chips: () => state.chips.slice(),
            set: (chips, unplanned) => {
                state.chips = (chips || []).slice();
                if (unplanned !== undefined) { state.unplanned = !!unplanned; }
                clearTimeout(state.timer); state.asked++; // WP-VW-W4-FIX-n
                state.results = []; state.note = '';
                node('search').value = '';
                render();
                readContent(state.chips);
            }
        };
    }

    window.VisitExtraProducts = { create: create };
}(window));
