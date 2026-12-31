/**
 * MOD-0155-FU01 Planned Visits — the Create / Edit form (Golden Compact).
 *
 * Every vocabulary control is filled from the runtime CONTRACT (target type, purpose, visit type, status) — no hardcoded list. The target picker is chained to the target type (accounts for account/pharmacy, contacts
 * for contact; a pharmacy narrows accounts to account-type=pharmacy). The journey → stage picker is chained too.
 *
 * WP-VW-W4-FIX-j — an edit never drops a journey / stage the user did not touch. The stored values stand in the fields
 * from the first paint; a list that cannot be read leaves its field read-only on the stored value (still posted); a
 * stored value that is not listed stays as an extra option. ContentSource changes only when the USER changes the target,
 * the journey or the stage (`manual`), and only `manual` has a badge.
 *
 * WP-VW-W4-FIX-m — names, not ids: the rep is searched and picked by name (id and type travel in hidden fields), the
 * territory is read-only text. A list that cannot be read never changes what is saved. A target, journey or stage whose name
 * is not known says so; its id is only the value of the option.
 */
(function (window, document) {
    'use strict';
    const L = window.L10n || {};

    const getJson = async url => {
        // null = could not be read (refused, offline, not JSON) — an empty list is an answer, this is not.
        try {
            const res = await fetch(url, { credentials: 'same-origin', headers: { Accept: 'application/json' } });
            const body = res.ok ? await res.json() : null;
            return body?.data ?? body;
        } catch (e) { return null; }
    };

    const asItems = data => Array.isArray(data) ? data : (data?.items || data?.Items || []);

    // ── territory name (Edit and Details): the page is drawn with a dash, and keeps it when the name cannot be read ───
    const showTerritory = async () => {
        const el = document.getElementById('territoryName');
        const id = el?.dataset.territoryNodeId;
        if (!id) return;
        const nodes = asItems(await getJson(`/CRM/PlannedVisits/api/territory-nodes?ids=${encodeURIComponent(id)}`));
        const name = nodes.find(n => String(n.id).toLowerCase() === id.toLowerCase())?.name;
        if (name) el.textContent = name;
    };
    void showTerritory();

    const form = document.getElementById('plannedVisitForm');
    if (!form) return; // Details

    const accountsUrl = form.dataset.accountsUrl;
    const contactsUrl = form.dataset.contactsUrl;
    const journeysUrl = form.dataset.journeysUrl;
    const contractUrl = form.dataset.contractUrl;

    const targetTypeEl = document.getElementById('targetType');
    const targetIdEl = document.getElementById('targetId');
    const visitPurposeEl = document.getElementById('visitPurpose');
    const visitTypeEl = document.getElementById('visitType');
    const planStatusEl = document.getElementById('planStatus');
    const journeyEl = document.getElementById('journeyId');
    const stageEl = document.getElementById('stageId');
    const contentSourceEl = document.getElementById('contentSource');
    const contentSourceBadge = document.getElementById('contentSourceBadge');

    const esc = v => String(v ?? '').replace(/[&<>'"]/g, ch => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', "'": '&#39;', '"': '&quot;' }[ch]));
    const sel = el => el?.dataset?.selected || '';

    const labelForVocab = (group, v) => {
        const map = {
            targetTypes: L.TargetTypes,
            purposes: L.VisitPurposes,
            visitTypes: L.VisitTypes,
            statuses: L.Statuses
        };
        return map[group]?.[v] || L.Unknown; // the list says the same; the code is only the value of the option
    };

    const fillVocab = (el, values, group, restrict) => {
        if (!el) return;
        const current = sel(el);
        const list = (values || []).filter(v => !restrict || restrict.includes(v));
        el.innerHTML = list.map(v => `<option value="${esc(v)}"${v === current ? ' selected' : ''}>${esc(labelForVocab(group, v))}</option>`).join('');
        if (current && list.includes(current)) el.value = current;
    };

    const pick = (o, keys) => { for (const k of keys) { if (o[k] !== undefined && o[k] !== null && o[k] !== '') return o[k]; } return ''; };

    // The "Required: x / y" badge counts again on an input event only, and a list filled by a script raises none: without
    // this an opened record kept the count of its empty selects (2 / 6). No "change" here: that one means the user changed it.
    const recount = () => targetIdEl?.dispatchEvent(new Event('input', { bubbles: true }));

    // ── contract-driven vocab ────────────────────────────────────────────────────────────────────────────────────────
    const loadContract = async () => {
        const contract = await getJson(contractUrl);
        const vocab = contract?.vocabularies || {};
        fillVocab(targetTypeEl, vocab.targetTypes, 'targetTypes');
        // A campaign is not offered: a representative never sees one. An older record that has it keeps it under its word "Other",
        // in place of the real "other" — the list would say the same word twice.
        const unlisted = sel(visitPurposeEl) === 'campaign' ? 'other' : 'campaign';
        fillVocab(visitPurposeEl, (vocab.purposes || []).filter(v => v !== unlisted), 'purposes');
        fillVocab(visitTypeEl, vocab.visitTypes, 'visitTypes');
        // On create a plan may be born only draft or planned (the rest are reached through transitions).
        fillVocab(planStatusEl, vocab.statuses, 'statuses', ['draft', 'planned']);
        recount();
    };

    // ── representative: searched by name, never typed as an id ──────────────────────────────────────────────────────
    const initRepPicker = () => {
        const picker = document.getElementById('repPicker'); // drawn only for a caller who may choose and may search
        if (!picker) return;
        const idEl = document.getElementById('resourceId');
        const typeEl = document.getElementById('resourceType');
        const nameEl = document.getElementById('repName');
        const stored = { id: idEl.value, type: typeEl.value };
        const isStored = id => String(id).toLowerCase() === stored.id.toLowerCase();
        const names = new Map([[stored.id.toLowerCase(), nameEl.value]]);
        const nameOf = line => names.get(String(line.id).toLowerCase()) || line.text;
        const $ = window.jQuery;

        // The list cannot be read: the current rep stays, as a read-only name.
        const lock = () => {
            document.getElementById('repPickerField').classList.add('d-none');
            document.getElementById('repNameField').classList.remove('d-none');
        };
        if (!$?.fn?.select2 || !window.DitenPeopleSearch) { lock(); return; }

        const search = async term => {
            let status = 0, people = null;
            try {
                const res = await fetch(`${picker.dataset.peopleUrl}?search=${encodeURIComponent(term)}`, { credentials: 'same-origin', headers: { Accept: 'application/json' } });
                status = res.status;
                people = res.ok ? (await res.json())?.data?.people : null;
            } catch (e) { /* offline or not JSON: unreadable */ }
            const ok = Array.isArray(people);
            if (!ok && status !== 429) { $(picker).select2('close'); lock(); } // 429 = wait and search again
            (people || []).forEach(p => names.set(String(p.userId).toLowerCase(), p.displayName || L.UnknownPerson));
            return { ok, status, data: people || [] };
        };

        $(picker).select2(Object.assign({ dropdownParent: $(document.body), width: '100%', templateSelection: nameOf }, window.DitenPeopleSearch.options({
            search,
            text: {
                minimumLength: L.PeopleSearchMinimumLength, noResults: L.PeopleSearchNoResults, searching: L.PeopleSearching,
                unknown: L.UnknownPerson, rateLimited: L.PeopleSearchRateLimited, failed: L.ResourceLockedHint
            }
        })));
        $(picker).on('select2:select', e => {
            const line = e.params.data;
            idEl.value = isStored(line.id) ? stored.id : line.id;
            typeEl.value = isStored(line.id) ? stored.type : 'user'; // the search lists users
            nameEl.value = nameOf(line);
        });
    };

    // ── target picker (chained to target type) ───────────────────────────────────────────────────────────────────────
    let targetTurn = 0;
    const loadTargets = async (userChanged) => {
        if (!targetIdEl) return;
        const turn = ++targetTurn; // the answer of a target type that is no longer chosen is dropped
        const type = targetTypeEl?.value || 'account';
        const current = userChanged ? '' : sel(targetIdEl); // the stored target is of the stored type only
        if (userChanged) { // empty at once, not when the new list comes: the old target must not be saved with the new type
            targetIdEl.innerHTML = `<option value="">${esc(L.SelectPlaceholder || '')}</option>`;
            recount();
        }
        // a contact at an account has no picker here: the hint says which types have one
        document.getElementById('targetHint')?.classList.toggle('d-none', type === 'account-contact-link');
        document.getElementById('targetLinkHint')?.classList.toggle('d-none', type !== 'account-contact-link');
        const currentDisplay = targetIdEl.dataset.display || '';
        let source = accountsUrl, mapVal = ['accountId', 'id'], mapLabel = ['accountName', 'name', 'accountCode'];
        if (type === 'contact') { source = contactsUrl; mapVal = ['contactId', 'id']; mapLabel = ['displayName', 'name']; }
        if (type === 'account-contact-link') {
            // No dedicated link picker here (foundation). Keep the current id as the sole option so an edit is not lost.
            targetIdEl.innerHTML = `<option value="">${esc(L.SelectPlaceholder || '')}</option>`
                + (current ? `<option value="${esc(current)}" selected>${esc(currentDisplay || L.TargetUnknown)}</option>` : '');
            recount();
            return;
        }

        let items = asItems(await getJson(source));
        if (turn !== targetTurn) return;
        if (type === 'pharmacy') {
            items = items.filter(i => String(pick(i, ['accountType', 'AccountType']) || '').toLowerCase() === 'pharmacy' || !pick(i, ['accountType', 'AccountType']));
        }

        const head = `<option value="">${esc(L.SelectPlaceholder || '')}</option>`;
        const opts = items.map(i => { const v = pick(i, mapVal); return `<option value="${esc(v)}">${esc(pick(i, mapLabel) || L.TargetUnknown)}</option>`; }).join('');
        const keeps = current && items.some(i => String(pick(i, mapVal)) === String(current));
        const orphan = current && !keeps ? `<option value="${esc(current)}" selected>${esc(currentDisplay || L.TargetUnknown)}</option>` : '';
        targetIdEl.innerHTML = head + orphan + opts;
        if (keeps) targetIdEl.value = current;
        recount();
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
            journey: (sameJourney && content.journeyDisplayName) || L.Unknown,
            stage: (sameJourney && content.stageId === storedStage && content.stageDisplayName) || L.Unknown
        };
    })();

    const placeStored = () => {
        [[journeyEl, storedJourney], [stageEl, storedStage]].forEach(([el, value]) => {
            if (!el || !value) return;
            el.innerHTML = placeholder + optionHtml(value, L.Loading);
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
        journeyEl.innerHTML = placeholder + extra + items.map(i => optionHtml(idOf(i), pick(i, ['journeyName', 'name']) || L.Unknown)).join('');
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
        stageEl.innerHTML = placeholder + extra + items.map(i => optionHtml(idOf(i), pick(i, ['stageName', 'name', 'stageCode']) || L.Unknown)).join('');
        stageEl.value = userChanged && data !== null ? '' : kept;
        setReadOnly(stageEl, data === null);
    };

    // The name that travels with the form belongs to the stored target: a refused save must not show it for another one.
    const forgetName = () => { const el = document.getElementById('targetDisplay'); if (el) el.value = ''; };

    targetTypeEl?.addEventListener('change', () => { markManual(); forgetName(); void loadTargets(true); });
    targetIdEl?.addEventListener('change', () => { markManual(); forgetName(); });
    journeyEl?.addEventListener('change', () => { markManual(); void loadStages(true); });
    stageEl?.addEventListener('change', markManual);

    placeStored();
    drawBadge();
    initRepPicker();
    (async function init() {
        await loadContract();
        await loadTargets(false);
        await loadJourneys();
    })();
})(window, document);
