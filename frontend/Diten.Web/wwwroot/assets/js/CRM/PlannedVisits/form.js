/**
 * MOD-0155-FU01 Planned Visits — the Create / Edit form (Golden Compact).
 *
 * Every vocabulary control is filled from the runtime CONTRACT (target type, purpose, visit type, resource type,
 * status) — no hardcoded list. The target picker is chained to the target type (accounts for account/pharmacy, contacts
 * for contact; a pharmacy narrows accounts to account-type=pharmacy). The journey → stage picker is chained too.
 *
 * WP-VW-W4-FIX-j — an edit never drops a journey / stage the user did not touch. The stored values stand in the fields
 * from the first paint; a list that cannot be read leaves its field read-only on the stored value (still posted); a
 * stored value that is not listed stays as an extra option. ContentSource changes only when the USER changes the target,
 * the journey or the stage (`manual`), and only `manual` has a badge.
 */
(function (window, document) {
    'use strict';
    const form = document.getElementById('plannedVisitForm');
    if (!form) return;

    const L = window.L10n || {};
    const accountsUrl = form.dataset.accountsUrl;
    const contactsUrl = form.dataset.contactsUrl;
    const journeysUrl = form.dataset.journeysUrl;
    const contractUrl = form.dataset.contractUrl;

    const targetTypeEl = document.getElementById('targetType');
    const targetIdEl = document.getElementById('targetId');
    const visitPurposeEl = document.getElementById('visitPurpose');
    const visitTypeEl = document.getElementById('visitType');
    const resourceTypeEl = document.getElementById('resourceType');
    const planStatusEl = document.getElementById('planStatus');
    const journeyEl = document.getElementById('journeyId');
    const stageEl = document.getElementById('stageId');
    const contentSourceEl = document.getElementById('contentSource');
    const contentSourceBadge = document.getElementById('contentSourceBadge');

    const esc = v => String(v ?? '').replace(/[&<>'"]/g, ch => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', "'": '&#39;', '"': '&quot;' }[ch]));
    const sel = el => el?.dataset?.selected || '';

    const labelForVocab = (group, v) => {
        const map = {
            targetTypes: { account: L.TargetTypeAccount, contact: L.TargetTypeContact, 'account-contact-link': L.TargetTypeAccountContactLink, pharmacy: L.TargetTypePharmacy }
        };
        return (map[group] && map[group][v]) || v;
    };

    const fillVocab = (el, values, group, restrict) => {
        if (!el) return;
        const current = sel(el);
        const list = (values || []).filter(v => !restrict || restrict.includes(v));
        el.innerHTML = list.map(v => `<option value="${esc(v)}"${v === current ? ' selected' : ''}>${esc(labelForVocab(group, v))}</option>`).join('');
        if (current && list.includes(current)) el.value = current;
    };

    const getJson = async url => {
        // null = could not be read (refused, offline, not JSON) — an empty list is an answer, this is not.
        try {
            const res = await fetch(url, { credentials: 'same-origin', headers: { Accept: 'application/json' } });
            const body = res.ok ? await res.json() : null;
            return body?.data ?? body;
        } catch (e) { return null; }
    };

    const asItems = data => Array.isArray(data) ? data : (data?.items || data?.Items || []);
    const pick = (o, keys) => { for (const k of keys) { if (o[k] !== undefined && o[k] !== null && o[k] !== '') return o[k]; } return ''; };

    // ── contract-driven vocab ────────────────────────────────────────────────────────────────────────────────────────
    const loadContract = async () => {
        const contract = await getJson(contractUrl);
        const vocab = contract?.vocabularies || {};
        fillVocab(targetTypeEl, vocab.targetTypes, 'targetTypes');
        fillVocab(visitPurposeEl, vocab.purposes, 'purposes');
        fillVocab(visitTypeEl, vocab.visitTypes, 'visitTypes');
        fillVocab(resourceTypeEl, vocab.resourceTypes, 'resourceTypes');
        // On create a plan may be born only draft or planned (the rest are reached through transitions).
        fillVocab(planStatusEl, vocab.statuses, 'statuses', ['draft', 'planned']);
    };

    // ── target picker (chained to target type) ───────────────────────────────────────────────────────────────────────
    const loadTargets = async () => {
        if (!targetIdEl) return;
        const type = targetTypeEl?.value || 'account';
        const current = sel(targetIdEl);
        const currentDisplay = targetIdEl.dataset.display || '';
        let source = accountsUrl, mapVal = ['accountId', 'id'], mapLabel = ['accountName', 'name', 'accountCode'];
        if (type === 'contact') { source = contactsUrl; mapVal = ['contactId', 'id']; mapLabel = ['displayName', 'name']; }
        if (type === 'account-contact-link') {
            // No dedicated link picker here (foundation). Keep the current id as the sole option so an edit is not lost.
            targetIdEl.innerHTML = `<option value="">${esc(L.SelectPlaceholder || '')}</option>`
                + (current ? `<option value="${esc(current)}" selected>${esc(currentDisplay || current)}</option>` : '');
            return;
        }

        let items = asItems(await getJson(source));
        if (type === 'pharmacy') {
            items = items.filter(i => String(pick(i, ['accountType', 'AccountType']) || '').toLowerCase() === 'pharmacy' || !pick(i, ['accountType', 'AccountType']));
        }

        const head = `<option value="">${esc(L.SelectPlaceholder || '')}</option>`;
        const opts = items.map(i => { const v = pick(i, mapVal); return `<option value="${esc(v)}">${esc(pick(i, mapLabel) || v)}</option>`; }).join('');
        const keeps = current && items.some(i => String(pick(i, mapVal)) === String(current));
        const orphan = current && !keeps ? `<option value="${esc(current)}" selected>${esc(currentDisplay || current)}</option>` : '';
        targetIdEl.innerHTML = head + orphan + opts;
        if (keeps) targetIdEl.value = current;
    };

    // ── journey → stage picker + content-source marker ──────────────────────────────────────────────────────────────
    const drawBadge = () => {
        if (!contentSourceBadge) return;
        const manual = contentSourceEl?.value === 'manual';
        contentSourceBadge.classList.toggle('d-none', !manual);
        contentSourceBadge.textContent = manual ? (L.ContentSourceManual || 'manual') : '';
    };

    // Called on a user change only: opening the form never rewrites the stored source.
    const markManual = () => {
        if (contentSourceEl) contentSourceEl.value = journeyEl?.value ? 'manual' : '';
        drawBadge();
    };

    const storedJourney = sel(journeyEl);
    const storedStage = storedJourney ? sel(stageEl) : '';

    const optionHtml = (value, label) => `<option value="${esc(value)}">${esc(label)}</option>`;
    const placeholder = optionHtml('', L.SelectPlaceholder || '');

    // A disabled select is not posted: while a field is read-only a hidden input of the same name carries its value.
    const carriers = new Map();
    const setReadOnly = (el, on) => {
        carriers.get(el)?.remove();
        carriers.delete(el);
        el.disabled = on;
        if (!on) return;
        const carrier = document.createElement('input');
        carrier.type = 'hidden';
        carrier.name = el.name;
        carrier.value = el.value;
        form.appendChild(carrier);
        carriers.set(el, carrier);
    };

    // The names the visit was planned with; read once, and only when a list does not hold the stored value.
    let plannedNames = null;
    const readPlannedNames = () => plannedNames ??= (async () => {
        const id = document.getElementById('PlannedVisitId')?.value;
        const content = id ? (await getJson(`/CRM/PlannedVisits/api/plans/${encodeURIComponent(id)}`))?.content : null;
        const sameJourney = content?.journeyId === storedJourney;
        return {
            journey: (sameJourney && content.journeyDisplayName) || storedJourney,
            stage: (sameJourney && content.stageId === storedStage && content.stageDisplayName) || storedStage
        };
    })();

    const placeStored = () => {
        [[journeyEl, storedJourney], [stageEl, storedStage]].forEach(([el, value]) => {
            if (!el || !value) return;
            el.innerHTML = placeholder + optionHtml(value, L.Loading || value);
            el.value = value;
            setReadOnly(el, true); // until its list answers
        });
    };

    const loadJourneys = async () => {
        if (!journeyEl) return;
        const data = await getJson(journeysUrl);
        // Only published journeys are selectable (the runtime enforces this too — V17).
        const items = asItems(data).filter(i => { const s = String(pick(i, ['journeyStatus', 'status']) || '').toLowerCase(); return !s || s === 'published'; });
        const idOf = i => String(pick(i, ['journeyId', 'id']));
        const extra = storedJourney && !items.some(i => idOf(i) === storedJourney)
            ? optionHtml(storedJourney, (await readPlannedNames()).journey) : '';
        journeyEl.innerHTML = placeholder + extra + items.map(i => optionHtml(idOf(i), pick(i, ['journeyName', 'name']) || idOf(i))).join('');
        journeyEl.value = storedJourney;
        setReadOnly(journeyEl, data === null);
        await loadStages(false);
    };

    let stageTurn = 0;
    const loadStages = async (userChanged) => {
        if (!stageEl || !journeyEl) return;
        const turn = ++stageTurn; // an answer for a journey that is no longer chosen is dropped
        const journeyId = journeyEl.value;
        if (userChanged || !journeyId) {
            stageEl.innerHTML = placeholder;
            setReadOnly(stageEl, false);
        }
        if (!journeyId) return;

        const data = await getJson(`/CRM/PlannedVisits/api/journeys/${journeyId}/stages`);
        const items = asItems(data);
        const idOf = i => String(pick(i, ['stageId', 'id']));
        const kept = journeyId === storedJourney ? storedStage : ''; // the stored stage belongs to the stored journey only
        const extra = kept && !items.some(i => idOf(i) === kept) ? optionHtml(kept, (await readPlannedNames()).stage) : '';
        if (turn !== stageTurn) return;
        stageEl.innerHTML = placeholder + extra + items.map(i => optionHtml(idOf(i), pick(i, ['stageName', 'name', 'stageCode']) || idOf(i))).join('');
        stageEl.value = userChanged && data !== null ? '' : kept;
        setReadOnly(stageEl, data === null);
    };

    targetTypeEl?.addEventListener('change', () => { markManual(); void loadTargets(); });
    targetIdEl?.addEventListener('change', markManual);
    journeyEl?.addEventListener('change', () => { markManual(); void loadStages(true); });
    stageEl?.addEventListener('change', markManual);

    placeStored();
    drawBadge();
    (async function init() {
        await loadContract();
        await loadTargets();
        await loadJourneys();
    })();
})(window, document);
