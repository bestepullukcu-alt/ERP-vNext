/**
 * WP-VW-W4-FIX-e — the extra products' PURE rules (no DOM, no fetch), shared by the Visit Workspace (the unplanned-visit
 * dialog, the detail panel's "edit products") and the Visit Presentation ("+ add product"). Browser:
 * window.VisitExtraProductsCore. Node: module.exports (the Web tests run THIS file).
 *
 *   MAX                                 at most 5 extra products a visit (an unplanned visit: its whole list)
 *   isExtra(item)                       a frozen item the rep added after the plan (source 'rep-extra')
 *   defaultRole(index, unplanned)       unplanned: the first promo, the others non-promo; a planned visit's extra: non-promo
 *   editMode(visit)                     the §0.7 table: 'full' (not started), 'append' (in progress) or null (draft / closed)
 *   chipsOf(content, mode)              the chips of a visit's list: plan items locked; extras locked while in progress
 *   addChip / removeChip / setRole      the chip edits (a locked chip never changes; no duplicate; at most MAX extras)
 *   extraCount(chips) / productsBody(chips)   the extras sent to the CRM, in order, with their roles
 *   linkChoice(links)                   the doctor's institutions: none → contact target; one → automatic; several → the rep picks
 */
(function (root, factory) {
    const api = factory();
    if (typeof module === 'object' && module.exports) { module.exports = api; }
    if (root) { root.VisitExtraProductsCore = api; }
})(typeof window !== 'undefined' ? window : null, function () {
    'use strict';

    const MAX = 5;
    const EXTRA = 'rep-extra';
    const PROMO = 'promo';
    const NON_PROMO = 'non-promo';

    const isExtra = item => !!item && String(item.source || '').toLowerCase() === EXTRA;
    const normRole = role => (String(role || '').toLowerCase() === PROMO ? PROMO : NON_PROMO);
    const defaultRole = (index, unplanned) => (unplanned && index === 0 ? PROMO : NON_PROMO);

    /**
     * The §0.7 table for the detail panel and the presentation: a stored (approved or unplanned) visit not started yet →
     * 'full' (add, remove, role, order); in progress → 'append' (add only); a draft week, a finished / cancelled / missed
     * visit → null (no edit). The CRM checks the same again (it is the authority).
     */
    const editMode = visit => {
        const v = visit || {};
        if (!v.plannedVisitId) { return null; }
        const work = String(v.workStatus || '').toLowerCase();
        if (work === 'draft' || String(v.planStatus || '').toLowerCase() === 'draft' || v.isDraft === true) { return null; }
        if (work === 'in_progress') { return 'append'; }
        if (work === 'planned' || work === 'today') { return 'full'; }
        return null;
    };

    const nameOf = p => (p && (p.productName || p.name || p.productCode || p.code)) || '';

    /** The chips of a visit's frozen list: plan items locked (never sent); extras editable unless the visit is in progress. */
    const chipsOf = (content, mode) => (content || []).map(item => {
        const extra = isExtra(item);
        return {
            productId: item.productId,
            name: nameOf(item),
            role: normRole(item.role),
            extra: extra,
            locked: !extra || mode === 'append',
            stored: true
        };
    });

    const extraCount = chips => (chips || []).filter(c => c.extra).length;

    /** Adds a product at the end: { chips, refused } — refused 'duplicate' (already in the list) or 'max' (5 extras). */
    const addChip = (chips, product, unplanned) => {
        const list = (chips || []).slice();
        if (!product || !product.productId) { return { chips: list, refused: null }; }
        if (list.some(c => c.productId === product.productId)) { return { chips: list, refused: 'duplicate' }; }
        if (extraCount(list) >= MAX) { return { chips: list, refused: 'max' }; }
        list.push({
            productId: product.productId,
            name: nameOf(product),
            role: defaultRole(list.length, unplanned),
            extra: true,
            locked: false,
            stored: false
        });
        return { chips: list, refused: null };
    };

    const removeChip = (chips, productId) => (chips || []).filter(c => c.locked || c.productId !== productId);

    const setRole = (chips, productId, role) => (chips || []).map(c => (c.locked || c.productId !== productId ? c : Object.assign({}, c, { role: normRole(role) })));

    /** The extras the CRM receives, in the chips' order, at most MAX. */
    const productsBody = chips => (chips || []).filter(c => c.extra).slice(0, MAX).map(c => ({ productId: c.productId, role: normRole(c.role) }));

    /** Something to save: a new extra, a removed one or a changed role. */
    const changed = (before, after) => JSON.stringify(productsBody(before)) !== JSON.stringify(productsBody(after));

    /**
     * The doctor's institutions (GET contacts/{id}/accounts): only the live links. none → the contact target (as before);
     * one → chosen automatically; several → the rep must pick one (linkId null until then).
     */
    const linkChoice = links => {
        const live = (Array.isArray(links) ? links : []).filter(l => l && l.linkId && (!l.status || String(l.status).toLowerCase() === 'active'));
        if (!live.length) { return { mode: 'none', links: [], linkId: null }; }
        if (live.length === 1) { return { mode: 'auto', links: live, linkId: live[0].linkId }; }
        return { mode: 'choose', links: live, linkId: null };
    };

    return { MAX, EXTRA, PROMO, NON_PROMO, isExtra, defaultRole, editMode, chipsOf, extraCount, addChip, removeChip, setRole, productsBody, changed, linkChoice };
});
