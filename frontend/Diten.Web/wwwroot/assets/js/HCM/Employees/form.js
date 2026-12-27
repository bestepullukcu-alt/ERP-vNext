'use strict';

// MOD-0251 — the hiring form: four steps, explicit saves, the check of the saved draft, the similar-person decision and the
// cancellation by the owner. Only what changed is sent. A sentence of a server is never shown: the code, then the status,
// chooses a text of the screen.
// Not on DOMContentLoaded: the script ends the page, and the shared counter, which counts on that event, needs the fields ready.
(function () {
    const root = document.getElementById('hcm-employee-form-page');
    if (!root) return;

    const form = root.querySelector('#hcmEmployeeForm');
    const base = '/HCM/Employees';
    const L = () => window.L10n || {};
    const t = (key) => L()[key] || '';
    const fill = (template, value) => String(template || '').replace('{0}', value);

    // Name of the field in the service, step of the form, key of its label.
    const FIELDS = [
        ['legalEntityId', 1, 'LegalEntity'], ['plannedStartDate', 1, 'StartDate'], ['workerType', 1, 'WorkerType'],
        ['legalFirstName', 1, 'FirstName'], ['legalMiddleName', 1, 'MiddleName'], ['legalLastName', 1, 'LastName'],
        ['dateOfBirth', 1, 'DateOfBirth'], ['workEmail', 1, 'WorkEmail'], ['organizationUnitId', 2, 'OrganizationUnit'],
        ['positionId', 2, 'Position'], ['contractType', 2, 'ContractType'], ['contractEndDate', 2, 'ContractEndDate'],
        ['workMode', 2, 'WorkMode'], ['probationEndDate', 2, 'ProbationEndDate'], ['firstHireDate', 2, 'FirstHireDate'],
        ['personalEmail', 3, 'PersonalEmail'], ['mobilePhone', 3, 'MobilePhone']
    ];
    const NAMES = FIELDS.map(([name]) => name);
    const REQUIRED = ['legalEntityId', 'plannedStartDate', 'workerType', 'legalFirstName', 'legalLastName', 'dateOfBirth',
        'workEmail', 'organizationUnitId', 'positionId', 'contractType'];
    const NAME_FIELDS = ['legalFirstName', 'legalMiddleName', 'legalLastName'];
    const FIXED_TERM = 'fixed-term';
    // What a choice was made under. A saved choice goes only when one of these changes.
    const PARENTS = {
        organizationUnitId: ['legalEntityId', 'plannedStartDate'],
        positionId: ['legalEntityId', 'plannedStartDate', 'organizationUnitId']
    };
    const SEARCH_PERMISSION = 'mdm.legal-entities.read';
    const UNIT_PERMISSION = 'platform.organization-units.read';
    const POSITION_PERMISSION = 'platform.positions.read';

    const state = {
        draftId: root.dataset.draftId || '',
        draft: null,
        saved: {},
        under: {},
        queue: Promise.resolve(),
        createKey: null,
        attempts: {},
        optionsSequence: 0,
        checkSequence: 0,
        judging: null,
        candidates: [],
        checked: [],
        decision: null,
        applying: false,
        leaving: false,
        asking: 0,
        step: 1
    };

    const find = (selector) => root.querySelector(selector);
    const input = (name) => form.querySelector(`#hcm-${name}`);
    const wrapper = (name) => form.querySelector(`[data-field="${name}"]`);
    const show = (element, visible) => element?.classList.toggle('d-none', !visible);
    const newKey = () => (window.crypto?.randomUUID ? window.crypto.randomUUID() : `${Date.now()}-${Math.random().toString(16).slice(2)}`);
    const blank = (value) => (value === null || value === undefined || String(value).trim() === '' ? null : String(value).trim());
    const element = (tag, className, text) => {
        const node = document.createElement(tag);
        if (className) node.className = className;
        if (text !== undefined) node.textContent = text;
        return node;
    };

    const value = (name) => blank(input(name)?.value);

    // Text the date field would not take: the field was emptied for it and stays marked until a date is chosen.
    const refusedText = (name) => {
        const control = input(name);
        if (!control?._flatpickr || control.value) return false;
        return (control._flatpickr.altInput || control).classList.contains('is-invalid');
    };
    const anyRefused = () => NAMES.some(refusedText);

    const underOf = (name) => JSON.stringify(PARENTS[name].map(value));

    const locked = (name) => {
        if (state.draft?.nameLocked && NAME_FIELDS.includes(name)) return true;
        // Nor is a date of birth the answer did not give.
        return name === 'dateOfBirth' && (state.draft?.dateOfBirthLocked === true || state.draft?.dateOfBirthOnRecord === true);
    };

    const changes = () => NAMES.reduce((changed, name) => {
        const current = value(name);
        if (!locked(name) && !refusedText(name) && current !== (state.saved[name] ?? null)) changed[name] = current;
        return changed;
    }, {});

    // ---- writing a value into its control -------------------------------------------------------------------------------
    const ensureOption = (select, id, text) => {
        let option = Array.from(select.options).find((item) => item.value === id);
        if (!option) {
            option = element('option', '', text || '…');
            option.value = id;
            select.appendChild(option);
        } else if (text && option.textContent !== text) {
            // The select widget keeps what it first read of an option element, so a new text needs a new element.
            const chosen = select.value;
            const named = element('option', '', text);
            named.value = id;
            option.replaceWith(named);
            select.value = chosen;
            option = named;
        }
        return option;
    };

    const set = (name, next) => {
        const control = input(name);
        if (!control) return;
        const text = next ?? '';
        const before = control.value;
        state.applying = true;
        try {
            if (control.tagName === 'SELECT' && text) ensureOption(control, text);
            if (control._flatpickr) {
                if (text) control._flatpickr.setDate(text, false);
                else control._flatpickr.clear(false);
            }
            control.value = text;
            // The shared counter and the select widget follow the value through this event.
            control.dispatchEvent(new Event('change', { bubbles: true }));
        } finally {
            state.applying = false;
        }
        // What was said about a value does not hold for another one.
        if (control.value !== before) markField(name, false);
        // A date the page writes, or takes away, is no longer refused.
        followRefusedDate(name);
    };

    // A field that does not fit the contract type is hidden and emptied, also of a text it would not take.
    const followContractType = () => {
        const fixed = value('contractType') === FIXED_TERM;
        show(wrapper('contractEndDate'), fixed);
        if (fixed) return;
        if (value('contractEndDate') || refusedText('contractEndDate')) set('contractEndDate', null);
        markField('contractEndDate', false);
    };

    const applyLocks = () => {
        const draft = state.draft || {};
        NAME_FIELDS.forEach((name) => { input(name).readOnly = draft.nameLocked === true; });
        show(find('[data-name-locked-note]'), true);
        find('[data-name-locked-note]').hidden = draft.nameLocked !== true;
        const birth = input('dateOfBirth');
        birth.disabled = draft.dateOfBirthLocked === true;
        if (birth._flatpickr?.altInput) birth._flatpickr.altInput.disabled = birth.disabled;
        // A date the owner never wrote is not shown to them: it is only said that the record has one.
        show(wrapper('dateOfBirth'), draft.dateOfBirthOnRecord !== true);
        show(find('[data-birth-date-on-record]'), draft.dateOfBirthOnRecord === true);
    };

    // What the service answered. A field the user has typed in since the request left is not overwritten.
    const applyDraft = (draft, sent) => {
        state.draft = draft;
        // A record that was read anew carries none of the earlier remarks.
        if (!sent) NAMES.forEach((name) => { markField(name, false); feedback(name, ''); });
        NAMES.forEach((name) => {
            const stored = blank(draft[name]);
            const sentValue = sent && name in sent ? sent[name] : state.saved[name] ?? null;
            // Writing into a refused field would take its mark away.
            if (!sent || locked(name) || (!refusedText(name) && value(name) === sentValue)) set(name, stored);
            state.saved[name] = stored;
        });
        followContractType();
        applyLocks();
    };

    // ---- requests and messages ------------------------------------------------------------------------------------------
    const request = async (method, url, body, ifMatch) => {
        const headers = { Accept: 'application/json', 'X-Requested-With': 'XMLHttpRequest' };
        if (body !== undefined) headers['Content-Type'] = 'application/json';
        if (method !== 'GET') headers.RequestVerificationToken = form.querySelector('input[name="__RequestVerificationToken"]')?.value || '';
        if (ifMatch) headers['If-Match'] = ifMatch;
        try {
            const response = await window.fetch(url, {
                method, headers, credentials: 'same-origin', body: body === undefined ? undefined : JSON.stringify(body)
            });
            let payload;
            try {
                payload = JSON.parse((await response.text()) || '{}') || {};
            } catch {
                // Not the service's answer, whatever the status says.
                return { ok: false, status: response.status, data: null, code: '' };
            }
            return {
                ok: response.ok,
                status: response.status,
                data: payload.data ?? null,
                code: Array.isArray(payload.errors) ? String(payload.errors[0] || '') : ''
            };
        } catch {
            return { ok: false, status: 0, data: null, code: '' };
        }
    };

    const shownControl = (name) => input(name)?._flatpickr?.altInput || input(name);

    // Where the focus stands: a select widget hides its select and is reached through an element of its own.
    const focusTarget = (name) => {
        const drawn = shownControl(name);
        if (!drawn?.classList.contains('select2-hidden-accessible')) return drawn;
        return drawn.nextElementSibling?.querySelector('.select2-selection') || drawn;
    };

    const announceInvalid = (name, invalid) => {
        if (invalid) focusTarget(name)?.setAttribute('aria-invalid', 'true');
        else focusTarget(name)?.removeAttribute('aria-invalid');
    };

    // What is wrong with a field is said under it.
    const feedback = (name, text) => {
        const box = wrapper(name)?.querySelector('[data-feedback]');
        if (!box) return;
        box.textContent = text || '';
        box.classList.toggle('d-block', !!text);
        if (text) focusTarget(name)?.setAttribute('aria-describedby', box.id);
        else focusTarget(name)?.removeAttribute('aria-describedby');
    };

    // data-refused says that the page itself marked the field; a mark of the date field is left to the date field.
    const markField = (name, refused, text) => {
        const drawn = shownControl(name);
        if (!drawn || (!refused && drawn.dataset.refused !== 'true')) return;
        drawn.classList.toggle('is-invalid', refused);
        if (refused) drawn.dataset.refused = 'true';
        else delete drawn.dataset.refused;
        announceInvalid(name, refused);
        feedback(name, refused ? text || t('FieldRefused') : '');
    };

    // A typed date that could not be read is marked by the date field itself. Its sentence and state are added here, and
    // taken back when the field refuses no more.
    const followRefusedDate = (name) => {
        // What the page marked keeps its own words.
        if (!input(name)?._flatpickr || shownControl(name).dataset.refused === 'true') return;
        const unreadable = refusedText(name);
        announceInvalid(name, unreadable);
        feedback(name, unreadable ? t('FieldDateUnreadable') : '');
    };

    // When a date box is left, the calendar library writes its own reading of the text at once (nothing for text it cannot
    // read, another day for a day that does not exist) and the date field judges the text afterwards, at the latest one
    // turn later. The form is not read in between: the first turn lets the leaving reach every listener, and the wait after
    // it lets a judgement that was put off be made.
    const datesJudged = async () => {
        await new Promise((resolve) => window.setTimeout(resolve, 0));
        while (state.judging) await state.judging;
    };

    // The result of a command is also given by the product's notification. A missing permission is not one.
    const toast = (key, kind) => window.showToast?.(t(key), kind);

    // The code first, then the status. A 409 alone does not say the draft changed: that depends on what was being done.
    const errorKey = (result, context) => {
        const conflict = () => {
            if (context === 'save') return 'DraftChangedReload';
            if (context === 'decision' && Array.isArray(result.data?.candidates)) return 'SimilarPersonListChanged';
            return 'ConflictReload';
        };
        switch (result.code) {
            case 'HCM_CONFLICT': return conflict();
            case 'PERSON_SEARCH_LIMIT_EXCEEDED': return 'PersonSearchLimit';
            case 'mod0251_lifecycle_activation_not_enabled':
            case 'HCM_NO_APPROVER':
            case 'HCM_UNEXPECTED': return 'RequestFailed';
            case 'HCM_PROTECTED_FIELD_UNREADABLE': return 'ProtectedFieldUnreadable';
            default: break;
        }
        switch (result.status) {
            case 400:
            case 422: return 'ValidationFailed';
            case 401: return 'AuthenticationRequired';
            case 403: return 'PermissionDenied';
            case 404: return 'DraftNotFound';
            case 409: return conflict();
            case 0:
            case 502:
            case 503:
            case 504: return 'DependencyUnavailable';
            default: return 'RequestFailed';
        }
    };

    const message = (key, kind, reload) => {
        const box = find('#hcm-form-message');
        box.classList.remove('d-none', 'alert-success', 'alert-danger', 'alert-info');
        box.classList.add(`alert-${kind || 'danger'}`);
        box.dataset.key = key;
        box.querySelector('[data-message]').textContent = t(key);
        show(box.querySelector('[data-action="reload"]'), reload === true);
    };

    // What the decision button is answered with is said under the button: a message is moved there from the top.
    const clearDecisionResult = () => {
        const region = find('#hcm-decision-result');
        region.textContent = '';
        delete region.dataset.key;
    };
    const sayAtDecision = () => {
        const box = find('#hcm-form-message');
        if (box.classList.contains('d-none')) return;
        const region = find('#hcm-decision-result');
        const kind = ['alert-success', 'alert-info'].find((name) => box.classList.contains(name)) || 'alert-danger';
        const line = element('div', `alert ${kind} mt-3 mb-0`);
        const words = element('span', '', box.querySelector('[data-message]').textContent);
        words.dataset.message = '';
        line.appendChild(words);
        const reload = box.querySelector('[data-action="reload"]');
        if (!reload.classList.contains('d-none')) line.appendChild(reload.cloneNode(true));
        region.textContent = '';
        region.dataset.key = box.dataset.key;
        region.appendChild(line);
        box.classList.add('d-none');
    };

    const refused = (result, context) => {
        const key = errorKey(result, context);
        message(key, 'danger', result.status === 409 && key !== 'PersonSearchLimit' && key !== 'SimilarPersonListChanged');
        if (context !== 'load' && result.status !== 401 && result.status !== 403) toast(key, 'error');
    };

    const offerCancel = (visible) => root.querySelectorAll('#hcm-form-actions [data-action="cancel-draft"]')
        .forEach((button) => show(button, visible));

    // ---- saving ---------------------------------------------------------------------------------------------------------
    const attempt = (name, body) => {
        const signature = JSON.stringify(body);
        if (state.attempts[name]?.signature !== signature) state.attempts[name] = { signature, key: newKey() };
        return state.attempts[name].key;
    };

    const create = async () => {
        state.createKey = state.createKey || newKey();
        const result = await request('POST', `${base}/drafts/api`, { sourceContext: 'hcm-employee-form', idempotencyKey: state.createKey });
        if (!result.ok || !result.data?.draftSessionId) {
            refused(result, 'save');
            return false;
        }
        state.draftId = result.data.draftSessionId;
        state.draft = { requestStatus: 'Draft', eTag: result.data.eTag };
        window.history.replaceState(null, '', `${base}/Edit/${state.draftId}`);
        offerCancel(true);
        return true;
    };

    // Nothing waits to be sent: once no date is refused, what was refused has been put right and the message about it
    // goes. Every other message stays, and so does one that stands in place of the form.
    const closeSettledMessage = () => {
        const box = find('#hcm-form-message');
        if (box.dataset.key === 'ValidationFailed' && !anyRefused() && !form.classList.contains('d-none')) box.classList.add('d-none');
    };

    // Resolves to 'saved', 'unchanged', 'empty' or 'failed'.
    const saveOnce = async () => {
        await datesJudged();
        if (!state.draftId) {
            // An empty form opens no draft.
            if (Object.keys(changes()).length === 0) {
                closeSettledMessage();
                return 'empty';
            }
            if (!(await create())) return 'failed';
            // A date box may have been left while the draft was being opened.
            await datesJudged();
        }
        const changed = changes();
        if (Object.keys(changed).length === 0) {
            closeSettledMessage();
            return 'unchanged';
        }
        const result = await request(
            'PATCH', `${base}/drafts/api/${state.draftId}`,
            Object.assign({ idempotencyKey: attempt('patch', changed) }, changed), state.draft?.eTag);
        NAMES.forEach((name) => markField(name, false));
        if (!result.ok || !result.data) {
            refused(result, 'save');
            if (result.status === 400 && Array.isArray(result.data?.fields)) {
                result.data.fields.filter((name) => NAMES.includes(name)).forEach((name) => markField(name, true));
            }
            return 'failed';
        }
        delete state.attempts.patch;
        applyDraft(result.data, changed);
        if (anyRefused()) message('ValidationFailed', 'danger');
        else message('DraftSaved', 'success');
        return 'saved';
    };

    // One write at a time: a second click waits for the first and then finds nothing left to send.
    const queued = (work) => {
        const next = state.queue.then(work, work);
        state.queue = next.catch(() => 'failed');
        return next;
    };
    const save = () => queued(saveOnce);

    // ---- company, unit, position, manager --------------------------------------------------------------------------------
    const note = (name, text) => {
        const target = wrapper(name)?.querySelector('[data-note]');
        if (target) target.textContent = text || '';
    };

    const offerControl = (name, visible) => show(wrapper(name)?.querySelector('[data-control]'), visible);

    const companyName = (company) => company?.displayName || company?.legalName || '';

    const forbidCompanies = () => {
        offerControl('legalEntityId', false);
        note('legalEntityId', fill(t('PermissionRequired'), SEARCH_PERMISSION));
    };

    // The answer of the company search is a list in `data`. No lifecycle code is shown.
    const searchCompanies = async (term) => {
        const wanted = String(term || '').trim();
        const query = wanted ? `?query=${encodeURIComponent(wanted)}` : '';
        const result = await request('GET', `${base}/reference-api/legal-entities${query}`);
        if (result.status === 403) {
            forbidCompanies();
            return [];
        }
        if (!result.ok || !Array.isArray(result.data)) {
            note('legalEntityId', t('DependencyUnavailable'));
            return [];
        }
        const lower = wanted.toLocaleLowerCase(document.documentElement.lang || undefined);
        return result.data
            .filter((company) => company && company.referenceable !== false)
            .filter((company) => !lower || [company.displayName, company.legalName, company.code]
                .some((text) => String(text || '').toLocaleLowerCase(document.documentElement.lang || undefined).includes(lower)))
            .map((company) => ({ id: company.legalEntityId || company.id, text: companyName(company) }))
            .filter((company) => company.id && company.text);
    };

    const resolveCompany = async () => {
        const id = value('legalEntityId');
        if (!id || root.dataset.canReadCompanies !== 'true') return;
        const result = await request('GET', `${base}/reference-api/legal-entities/${id}/lookup-validation`);
        if (value('legalEntityId') !== id) return;
        if (result.status === 403) {
            forbidCompanies();
            return;
        }
        const name = result.ok ? companyName(result.data) : '';
        state.applying = true;
        ensureOption(input('legalEntityId'), id, name || t('NameUnavailable'));
        input('legalEntityId').dispatchEvent(new Event('change', { bubbles: true }));
        state.applying = false;
    };

    // Returns true when the chosen value no longer fits and was taken away.
    const renderChoice = (name, list, label) => {
        const select = input(name);
        const chosen = value(name);
        // The service names the saved choice also when it is not offered any more.
        if (chosen && list.selected?.id === chosen) ensureOption(select, chosen, list.selected.name);
        const chosenText = chosen ? select.selectedOptions[0]?.textContent || '' : '';
        offerControl(name, list.state !== 'forbidden');
        if (list.state === 'forbidden') {
            note(name, fill(t('PermissionRequired'), list.permission));
            return false;
        }
        if (list.state === 'unavailable') {
            note(name, t('DependencyUnavailable'));
            return false;
        }
        const needs = { needsCompany: 'NeedsCompany', needsUnit: 'NeedsUnit', needsStart: 'NeedsStart' }[list.state];
        const items = needs ? [] : list.items || [];
        state.applying = true;
        Array.from(select.options).forEach((option) => { if (option.value) option.remove(); });
        items.forEach((item) => ensureOption(select, item.id, label(item)));
        state.applying = false;
        const fits = chosen && items.some((item) => item.id === chosen);
        // Saved and no longer offered, with nothing changed above it: it stays, and the check says why.
        const kept = !fits && !!chosen && chosen === (state.saved[name] ?? null) && state.under[name] === underOf(name);
        if (kept) {
            state.applying = true;
            ensureOption(select, chosen, chosenText && chosenText !== '…' ? chosenText : t('NameUnavailable'));
            state.applying = false;
        }
        note(name, needs ? t(needs) : '');
        set(name, fits || kept ? chosen : null);
        if (fits) state.under[name] = underOf(name);
        if (chosen && !fits && !kept) {
            note(name, fill(t('SelectionRemoved'), chosenText && chosenText !== '…' ? chosenText : t(FIELDS.find(([field]) => field === name)[2])));
            return true;
        }
        return false;
    };

    const renderManager = (manager) => {
        const texts = {
            ok: () => manager.name || '—',
            // Without a position there is nobody to work out yet, which is not the same as having no manager.
            none: () => (value('positionId') ? t('NoManager') : '—'),
            forbidden: () => fill(t('PermissionRequired'), POSITION_PERMISSION),
            unavailable: () => t('NameUnavailable')
        };
        find('#hcm-manager').textContent = (texts[manager?.state] || (() => '—'))() || '—';
    };

    const unread = () => ({ state: 'unavailable', items: [] });
    const waiting = (name) => ({ state: name, items: [] });

    // The choices follow the saved draft, so a changed field is saved before they are read. A late answer of an earlier
    // reading is dropped.
    const refreshOptions = async () => {
        const sequence = ++state.optionsSequence;
        // With nothing to send this asks nothing of the service.
        if ((await save()) === 'failed') return;
        if (sequence !== state.optionsSequence) return;
        if (!state.draftId) {
            renderChoice('organizationUnitId', waiting('needsCompany'), (unit) => unit.name);
            renderChoice('positionId', waiting('needsUnit'), (position) => position.name);
            return;
        }
        const result = await request('GET', `${base}/drafts/api/${state.draftId}/options`);
        if (sequence !== state.optionsSequence) return;
        if (!result.ok || !result.data) {
            renderChoice('organizationUnitId', unread(), (unit) => unit.name);
            renderChoice('positionId', unread(), (position) => position.name);
            renderManager({ state: 'unavailable' });
            return;
        }
        const unitGone = renderChoice('organizationUnitId', result.data.units, (unit) => unit.name);
        // The positions and the manager belonged to the unit that was taken away.
        renderChoice('positionId', unitGone ? waiting('needsUnit') : result.data.positions,
            (position) => (position.assignedToSameEmail ? `${position.name} — ${t('AssignedToSameEmail')}` : position.name));
        renderManager(unitGone ? null : result.data.manager);
    };

    // ---- the last step ----------------------------------------------------------------------------------------------------
    const labelOf = (field) => {
        const entry = FIELDS.find(([name]) => name === field);
        return entry ? t(entry[2]) : '';
    };

    const shownValue = (name) => {
        if (name === 'dateOfBirth' && state.draft?.dateOfBirthOnRecord) return t('DateOfBirthOnRecord');
        const control = input(name);
        if (!value(name)) return t('NotEntered');
        if (control.tagName === 'SELECT') return control.selectedOptions[0]?.textContent || t('NotEntered');
        return control._flatpickr?.altInput?.value || value(name);
    };

    const goTo = (step) => {
        if (state.stepper) state.stepper.to(step);
        else entered(step);
    };

    const focusField = (name) => {
        const entry = FIELDS.find(([field]) => field === name);
        if (!entry) return;
        goTo(entry[1]);
        window.setTimeout(() => (input(name)?._flatpickr?.altInput || input(name))?.focus(), 0);
    };

    const renderSummary = () => {
        const summary = find('#hcm-summary');
        summary.textContent = '';
        [1, 2, 3].forEach((step) => {
            const head = element('div', 'd-flex justify-content-between align-items-center border-bottom pb-1 mb-2');
            head.appendChild(element('span', 'fw-medium', t(['StepIdentity', 'StepPlacement', 'StepContact'][step - 1])));
            const fix = element('button', 'btn btn-sm btn-label-secondary', t('Fix'));
            fix.type = 'button';
            fix.dataset.stepTo = String(step);
            head.appendChild(fix);
            summary.appendChild(head);
            const list = element('dl', 'row mb-3');
            const row = (name, label, text) => {
                list.appendChild(element('dt', 'col-sm-4 text-muted', label));
                const shown = element('dd', 'col-sm-8 text-break', text);
                shown.dataset.summary = name;
                list.appendChild(shown);
            };
            FIELDS.filter((field) => field[1] === step)
                .filter(([name]) => name !== 'contractEndDate' || value('contractType') === FIXED_TERM)
                .forEach(([name, , key]) => {
                    row(name, t(key), shownValue(name));
                    // The manager is worked out, not typed; it follows the position it belongs to.
                    if (name === 'positionId') row('manager', t('Manager'), find('#hcm-manager').textContent);
                });
            summary.appendChild(list);
        });
    };

    const section = (name, items) => {
        const block = find(`[data-review="${name}"]`);
        const list = block.querySelector('[data-list]');
        list.textContent = '';
        items.forEach((item) => list.appendChild(item));
        show(block, items.length > 0);
    };

    const fieldLink = (field, text) => {
        const row = element('li');
        const link = element('button', 'btn btn-link p-0 align-baseline', text);
        link.type = 'button';
        link.dataset.gotoField = field;
        row.appendChild(link);
        return row;
    };

    const result = (ready) => {
        const box = find('#hcm-check-result');
        box.classList.remove('d-none', 'alert-success', 'alert-warning');
        if (ready === null) {
            box.classList.add('d-none');
            box.textContent = '';
            return;
        }
        box.classList.add(ready ? 'alert-success' : 'alert-warning');
        box.dataset.ready = String(ready);
        box.textContent = t(ready ? 'ReviewReady' : 'ReviewNotReady');
    };

    const unitText = (unit) => ({
        ok: () => unit.name,
        forbidden: () => fill(t('PermissionRequired'), UNIT_PERMISSION),
        unavailable: () => t('NameUnavailable')
    }[unit?.state] || (() => '—'))() || '—';

    const radio = (key, checked, disabled, lines) => {
        const label = element('label', 'd-flex gap-2 border rounded p-3 mb-2');
        const choice = element('input', 'form-check-input mt-1');
        choice.type = 'radio';
        choice.name = 'hcm-candidate';
        choice.value = key;
        choice.checked = checked;
        choice.disabled = disabled;
        label.appendChild(choice);
        const body = element('span');
        lines.filter(Boolean).forEach((line, index) => body.appendChild(element('span', index === 0 ? 'd-block fw-medium' : 'd-block small text-muted', line)));
        label.appendChild(body);
        return label;
    };

    const renderCandidates = (candidates, decision, limited) => {
        state.candidates = candidates;
        state.decision = decision;
        const block = find('[data-review="candidates"]');
        const list = block.querySelector('[data-list]');
        list.textContent = '';
        candidates.forEach((candidate) => {
            const kinds = { employee: 'CandidateEmployee', request: 'CandidateRequest', directory: 'CandidateDirectory' };
            const reasons = { sameEmail: 'MatchSameEmail', sameNameAndBirthDate: 'MatchSameNameAndBirthDate', sameNameInDirectory: 'MatchSameNameInDirectory' };
            list.appendChild(radio(candidate.key, decision.state === 'samePerson' && decision.candidateKey === candidate.key, !candidate.selectable, [
                [candidate.fullName, candidate.employeeNumber].filter(Boolean).join(' · '),
                [t(kinds[candidate.type]), candidate.status ? t(`Status${candidate.status}`) : ''].filter(Boolean).join(' · '),
                unitText(candidate.organizationUnit),
                (candidate.reasons || []).map((reason) => t(reasons[reason])).filter(Boolean).join(', '),
                candidate.selectable ? '' : t('CandidateNotSelectable')
            ]));
        });
        // A decision that was made stays in sight when its candidates are gone, so that it can be taken back.
        const made = ['samePerson', 'differentPerson', 'samePersonUnavailable'].includes(decision.state);
        if (candidates.length > 0 || made) {
            list.appendChild(radio('', decision.state === 'differentPerson', false, [t('CandidateDifferent')]));
        }
        const states = {
            required: 'DecisionRequired', samePerson: 'DecisionSamePersonState', differentPerson: 'DecisionDifferentPersonState',
            samePersonUnavailable: 'DecisionSamePersonUnavailable'
        };
        block.querySelector('[data-decision-state]').textContent = t(states[decision.state]) || '';
        show(block.querySelector('[data-action="decide"]'), !limited);
        show(block, candidates.length > 0 || made);
    };

    // The values the check did not accept are also marked where they are typed.
    const markChecked = (errors) => {
        state.checked.forEach((name) => markField(name, false));
        const known = errors.filter((item) => NAMES.includes(item.field));
        state.checked = known.map((item) => item.field);
        known.forEach((item) => markField(item.field, true, t(`Reason_${item.reason}`)));
    };

    const renderCheck = (data) => {
        markChecked(data.errors || []);
        section('missing', (data.missing || []).map((item) => fieldLink(item.field, labelOf(item.field))));
        section('errors', (data.errors || []).map((item) => fieldLink(item.field, `${labelOf(item.field)}: ${t(`Reason_${item.reason}`)}`)));
        section('dependencies', (data.dependencies || []).map((item) => element('li', '',
            `${t(`Dependency_${item.name}`)}: ${item.state === 'forbidden' ? fill(t('PermissionRequired'), item.permission) : t('CheckUnreachable')}`)));
        const search = data.search || { state: 'ok' };
        const notice = find('[data-review="search"]');
        notice.textContent = search.state === 'temporary' ? t('SearchTemporary')
            : search.state === 'limitExceeded'
                ? fill(t(search.scope === 'records' ? 'SearchLimitRecords' : 'SearchLimitExceeded'), search.limit) : '';
        show(notice, search.state !== 'ok');
        renderCandidates(data.candidates || [], data.decision || { state: 'none' }, search.state === 'limitExceeded');
        result(data.ready === true);
    };

    // What an empty form lacks, read from the form itself: there is no draft to ask about.
    const localCheck = () => {
        const required = value('contractType') === FIXED_TERM ? [...REQUIRED, 'contractEndDate'] : REQUIRED;
        return { ready: false, missing: required.filter((name) => !value(name)).map((field) => ({ field })) };
    };

    const review = async () => {
        clearDecisionResult();
        const sequence = ++state.checkSequence;
        result(null);
        renderSummary();
        const outcome = await save();
        if (sequence !== state.checkSequence) return;
        renderSummary();
        if (!state.draftId) {
            renderCheck(localCheck());
            return;
        }
        const answer = await request('GET', `${base}/drafts/api/${state.draftId}/check`);
        if (sequence !== state.checkSequence) return;
        if (!answer.ok || !answer.data) {
            refused(answer, 'load');
            result(false);
            return;
        }
        renderCheck(answer.data);
        // A check of the stored draft does not speak for values that could not be saved.
        if (outcome === 'failed' || anyRefused()) result(false);
    };

    const sendDecision = async () => {
        const chosen = form.querySelector('input[name="hcm-candidate"]:checked');
        clearDecisionResult();
        if (!chosen) {
            message('ChooseCandidate', 'danger');
            sayAtDecision();
            return;
        }
        if ((await save()) === 'failed') {
            sayAtDecision();
            return;
        }
        const body = {
            decision: chosen.value ? 'SamePerson' : 'DifferentPerson',
            candidateKey: chosen.value || null,
            seenCandidateKeys: state.candidates.map((candidate) => candidate.key)
        };
        // Among the writes, so that no save goes out on the version this is about to replace.
        const answer = await queued(async () => {
            const sent = Object.fromEntries(NAMES.map((name) => [name, value(name)]));
            const reply = await request(
                'POST', `${base}/drafts/api/${state.draftId}/similar-person-decision`,
                Object.assign({ idempotencyKey: attempt('decision', body) }, body), state.draft?.eTag);
            if (reply.ok && reply.data?.draft) applyDraft(reply.data.draft, sent);
            return reply;
        });
        if (!answer.ok || !answer.data?.draft) {
            if (Array.isArray(answer.data?.candidates)) {
                renderCandidates(answer.data.candidates, { state: 'required' }, false);
                result(false);
            }
            refused(answer, 'decision');
            sayAtDecision();
            return;
        }
        delete state.attempts.decision;
        await review();
        message('DecisionSaved', 'success');
        sayAtDecision();
        toast('DecisionSaved', 'success');
    };

    const decide = async () => {
        if (state.deciding) return;
        const button = find('[data-action="decide"]');
        state.deciding = true;
        button.disabled = true;
        try {
            await sendDecision();
        } finally {
            state.deciding = false;
            button.disabled = false;
        }
    };

    // ---- cancelling, leaving, loading ----------------------------------------------------------------------------------
    const api = {};

    const leave = (url) => {
        state.leaving = true;
        api.navigate(url);
    };

    // Every question is asked through the product's one confirmation component.
    const confirmAsked = (title, options) => new Promise((resolve) => {
        window.showConfirm(title, (value) => resolve({ isConfirmed: true, value }),
            { ...options, onCancel: () => resolve({ isConfirmed: false }) });
    });

    // The box takes several lines so that Enter does not confirm; the service takes the reason as one line.
    const oneLine = (reason) => String(reason || '').replace(/[\u0000-\u001F\u007F-\u009F]+/g, ' ').trim();

    const reasonIsUsable = (reason) => {
        const trimmed = oneLine(reason);
        return trimmed.length >= 3 && trimmed.length <= 500;
    };

    const cancel = async () => {
        const asked = await confirmAsked(t('CancelDraftTitle'), {
            subtext: t('CancelDraftText'),
            type: 'danger',
            showInput: true,
            inputType: 'textarea',
            inputLabel: t('CancelReason'),
            inputAttributes: { maxlength: '500', autocomplete: 'off' },
            inputValidator: (reason) => (reasonIsUsable(reason) ? undefined : t('CancelReasonInvalid')),
            confirmButtonText: t('CancelDraft'),
            cancelButtonText: t('CancelDraftKeep')
        });
        if (!asked?.isConfirmed || !reasonIsUsable(asked.value)) return;
        await state.queue;
        const reason = oneLine(asked.value);
        const answer = await request(
            'POST', `${base}/drafts/api/${state.draftId}/cancel`,
            { idempotencyKey: attempt('cancel', { reason }), reason }, state.draft?.eTag);
        if (!answer.ok) {
            refused(answer, 'cancel');
            return;
        }
        // The list page says it: this one is left.
        window.BackboneShell?.handOverToast(t('DraftCancelled'), 'success');
        leave(base);
    };

    const discard = async () => {
        if (Object.keys(changes()).length === 0) return true;
        const asked = await confirmAsked(t('UnsavedChangesTitle'), {
            subtext: t('UnsavedChangesText'),
            type: 'warning',
            confirmButtonText: t('UnsavedChangesConfirm'),
            cancelButtonText: t('UnsavedChangesStay')
        });
        return asked?.isConfirmed === true;
    };

    const onlyPanel = (id) => {
        ['#hcm-form-loading', '#hcm-form-notfound', '#hcm-form-unreadable'].forEach((panel) => show(find(panel), panel === id));
        form.classList.toggle('d-none', id !== null);
        show(find('#hcm-form-actions'), id === null);
    };

    const showUnreadable = (data) => {
        onlyPanel('#hcm-form-unreadable');
        const draft = data?.requestStatus === 'Draft';
        state.draft = { requestStatus: data?.requestStatus, eTag: data?.eTag };
        show(find('#hcm-form-unreadable [data-action="cancel-draft"]'), draft);
    };

    const load = async () => {
        clearDecisionResult();
        if (!state.draftId) {
            await refreshOptions();
            return;
        }
        onlyPanel('#hcm-form-loading');
        const answer = await request('GET', `${base}/drafts/api/${state.draftId}`);
        if (!answer.ok || !answer.data) {
            if (answer.code === 'HCM_PROTECTED_FIELD_UNREADABLE') showUnreadable(answer.data);
            else if (answer.status === 404) onlyPanel('#hcm-form-notfound');
            else {
                onlyPanel(null);
                form.classList.add('d-none');
                message(errorKey(answer, 'load'), 'danger', true);
            }
            return;
        }
        onlyPanel(null);
        find('#hcm-form-message').classList.add('d-none');
        applyDraft(answer.data);
        Object.keys(PARENTS).forEach((name) => { state.under[name] = underOf(name); });
        if (answer.data.requestStatus !== 'Draft') {
            form.querySelectorAll('input, select').forEach((control) => { control.disabled = true; });
            show(find('#hcm-form-save'), false);
            message('DraftNotEditable', 'info');
            return;
        }
        offerCancel(true);
        await resolveCompany();
        await refreshOptions();
    };

    const entered = (step) => {
        state.step = step;
        show(find('[data-skip]'), step !== 4);
        if (step === 2) return refreshOptions();
        if (step === 4) return review();
        return Promise.resolve();
    };

    // ---- wiring -------------------------------------------------------------------------------------------------------
    const onChange = (name, handler) => {
        const control = input(name);
        const run = () => { if (!state.applying) handler(); };
        if (window.jQuery) window.jQuery(control).on('change', run);
        else control.addEventListener('change', run);
    };

    // The shared counter listens only to the fields that were visible when it started, and the contract end date was not:
    // typing it is announced through a field the counter does listen to.
    const recount = () => {
        const applying = state.applying;
        state.applying = true;
        input('contractType').dispatchEvent(new Event('change', { bubbles: true }));
        state.applying = applying;
    };
    ['input', 'change'].forEach((type) => input('contractEndDate').addEventListener(type, recount));

    onChange('contractType', followContractType);
    ['legalEntityId', 'organizationUnitId', 'plannedStartDate'].forEach((name) => onChange(name, () => {
        note(name, '');
        // Only a saved draft is read again; a form that has none yet is saved when its choices are asked for.
        if (state.draftId || state.step === 2) refreshOptions();
    }));
    Object.keys(PARENTS).forEach((name) => onChange(name, () => { state.under[name] = underOf(name); }));
    onChange('positionId', () => {
        note('positionId', '');
        if (state.draftId) refreshOptions();
    });

    form.addEventListener('submit', async (event) => {
        event.preventDefault();
        // A click while an earlier one is still on its way is answered by that one.
        const behind = state.asking > 0;
        state.asking += 1;
        const outcome = await save().finally(() => { state.asking -= 1; });
        if (outcome !== 'failed' && anyRefused()) {
            message('ValidationFailed', 'danger');
            toast('ValidationFailed', 'error');
        } else if (outcome === 'empty') {
            message('NothingToSave', 'info');
        } else if (outcome === 'saved' || (outcome === 'unchanged' && !behind && state.draft && !form.classList.contains('d-none'))) {
            // Asked for by the save button: the notification says it once. With nothing to send the draft is saved already,
            // and a message that says something else stays.
            const box = find('#hcm-form-message');
            if (outcome === 'saved' || box.dataset.key === 'DraftSaved') box.classList.add('d-none');
            toast('DraftSaved', 'success');
        }
    });

    root.addEventListener('click', async (event) => {
        const target = event.target.closest('[data-step-to], [data-goto-field], [data-action], #hcm-form-leave');
        if (!target || !root.contains(target)) return;
        if (target.dataset.stepTo) goTo(Number(target.dataset.stepTo));
        else if (target.dataset.gotoField) focusField(target.dataset.gotoField);
        else if (target.id === 'hcm-form-leave') {
            event.preventDefault();
            if (await discard()) leave(base);
        } else if (target.dataset.action === 'decide') await decide();
        else if (target.dataset.action === 'cancel-draft') await cancel();
        else if (target.dataset.action === 'reload' && (await discard())) await load();
    });

    find('[data-review="candidates"]').addEventListener('change', clearDecisionResult);

    NAMES.forEach((name) => {
        const changedByHand = () => {
            if (state.applying) return;
            markField(name, false);
            followRefusedDate(name);
        };
        if (window.jQuery) window.jQuery(input(name)).on('input change', changedByHand);
        else ['input', 'change'].forEach((type) => input(name).addEventListener(type, changedByHand));
    });

    // What the service accepts: digits, spaces and + - ( ). A pasted tab or non-breaking space becomes a plain space.
    form.querySelectorAll('.phone-mask').forEach((phone) => phone.addEventListener('input', () => {
        const kept = phone.value.replace(/\s/g, ' ').replace(/[^0-9 +\-()]/g, '');
        if (kept !== phone.value) phone.value = kept;
    }));

    // The box the reader types in is the one that carries the label.
    const nameShownBox = (instance) => {
        const source = instance.input;
        const shownBox = instance.altInput;
        shownBox.id = `${source.id}-shown`;
        const label = form.querySelector(`label[for="${source.id}"]`);
        if (label) label.htmlFor = shownBox.id;
    };
    // The empty box tells the order in which a date is written.
    const datePlaceholder = window.HcmEmployeeUi.dateFieldPlaceholder({
        day: t('DateLetterDay'), month: t('DateLetterMonth'), year: t('DateLetterYear')
    });
    form.querySelectorAll('.flatpickr-date').forEach((field) => { field.placeholder = datePlaceholder; });
    // A date is shown as the profile and the summary write it; what is sent stays year-month-day.
    window.DitenDateField?.enhance(form, {
        altInput: true,
        altFormat: window.HcmEmployeeUi.dateFieldFormat(),
        // A phone's own date input would write it its own way.
        disableMobile: true,
        // Typed text is in the shown box, so it is judged by the shown writing; the field is guarded once.
        onReady: [(dates, text, instance) => {
            window.DitenDateField.guardAgainstSilentMisparse(instance, 'altFormat');
            nameShownBox(instance);
        }]
    });
    NAMES.forEach((name) => {
        const box = input(name)?._flatpickr?.altInput;
        if (!box) return;
        // A new text ends what the page said about the old one.
        box.addEventListener('input', () => markField(name, false));
        // Leaving the box can end a refusal without any change of the value; the date field may judge one turn later.
        // This listener is added after the date field's own, so a judgement it puts off is made before this turn.
        box.addEventListener('blur', () => {
            const judging = new Promise((resolve) => window.setTimeout(() => {
                if (state.judging === judging) state.judging = null;
                resolve();
                followRefusedDate(name);
            }, 0));
            state.judging = judging;
        });
    });
    if (window.jQuery?.fn?.select2) {
        const select = window.jQuery(input('legalEntityId'));
        select.select2({
            width: '100%',
            dropdownParent: window.jQuery(wrapper('legalEntityId')),
            placeholder: t('Select'),
            language: {
                searching: () => t('LegalEntitySearching'),
                noResults: () => t('LegalEntityNoMatches')
            },
            ajax: {
                delay: 250,
                transport: (params, success, failure) => {
                    searchCompanies(params.data?.term).then((results) => success({ results }), failure);
                }
            }
        });
        ['organizationUnitId', 'positionId'].forEach((name) => window.jQuery(input(name)).select2({
            width: '100%',
            dropdownParent: window.jQuery(wrapper(name)),
            language: { noResults: () => (name === 'organizationUnitId' ? t('UnitNoMatches') : t('PositionNoMatches')) }
        }));
    }
    if (root.dataset.canReadCompanies !== 'true') forbidCompanies();

    const stepper = find('#hcm-form-stepper');
    if (window.Stepper && stepper) {
        // Not linear: every step, the last one too, opens at any time.
        state.stepper = new window.Stepper(stepper, { linear: false, animation: false });
        stepper.addEventListener('shown.bs-stepper', (event) => entered(event.detail.indexStep + 1));
    }

    Object.assign(api, {
        navigate: (url) => window.location.assign(url),
        save, review, decide, cancel, load, changes, errorKey, searchCompanies, refreshOptions,
        goTo, draftId: () => state.draftId
    });
    window.HcmEmployeeForm = api;
    api.ready = load();
})();
