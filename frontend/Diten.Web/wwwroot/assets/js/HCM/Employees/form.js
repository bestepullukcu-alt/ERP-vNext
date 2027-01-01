'use strict';

// MOD-0251 — the hiring form: its steps, saving on a button or on a step change, the check of the saved draft, the
// similar-person decision and the cancellation by the owner. Only what changed is sent. A sentence of a server is never
// shown: the code, then the status, chooses a text of the screen. A field that does not work yet has no data-field and is
// not listed here, so nothing of it is read, sent or asked for.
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
        ['legalEntityId', 'person', 'LegalEntity'], ['plannedStartDate', 'person', 'StartDate'], ['workerType', 'person', 'WorkerType'],
        ['legalFirstName', 'person', 'FirstName'], ['legalMiddleName', 'person', 'MiddleName'], ['legalLastName', 'person', 'LastName'],
        ['dateOfBirth', 'person', 'DateOfBirth'], ['workEmail', 'person', 'WorkEmail'], ['organizationUnitId', 'job', 'OrganizationUnit'],
        ['positionId', 'job', 'Position'], ['contractType', 'job', 'ContractType'], ['contractEndDate', 'job', 'ContractEndDate'],
        ['workMode', 'job', 'WorkMode'], ['probationEndDate', 'job', 'ProbationEndDate'], ['firstHireDate', 'job', 'FirstHireDate'],
        ['personalEmail', 'contact', 'PersonalEmail'], ['mobilePhone', 'contact', 'MobilePhone']
    ];
    const NAMES = FIELDS.map(([name]) => name);
    // What to say under a field whose value the service refuses; its own sentence is never shown. A field that is not
    // here gets the general one.
    const REFUSED_WORDS = {
        legalFirstName: 'RefusedName', legalMiddleName: 'RefusedName', legalLastName: 'RefusedName',
        workEmail: 'RefusedEmail', personalEmail: 'RefusedEmail', mobilePhone: 'RefusedPhone',
        plannedStartDate: 'RefusedDate', dateOfBirth: 'RefusedDate', contractEndDate: 'RefusedDate',
        probationEndDate: 'RefusedDate', firstHireDate: 'RefusedDate'
    };
    const REQUIRED = ['legalEntityId', 'plannedStartDate', 'workerType', 'legalFirstName', 'legalLastName', 'dateOfBirth',
        'workEmail', 'organizationUnitId', 'positionId', 'contractType'];
    const NAME_FIELDS = ['legalFirstName', 'legalMiddleName', 'legalLastName'];
    const FIXED_TERM = 'fixed-term';
    // What a choice was made under. A saved choice goes only when one of these changes.
    const PARENTS = {
        organizationUnitId: ['legalEntityId', 'plannedStartDate'],
        positionId: ['legalEntityId', 'plannedStartDate', 'organizationUnitId']
    };
    // A decision that says the person is already employed, or already has an open request: the draft cannot go on as it is.
    const BLOCKED = ['samePersonAlreadyEmployed', 'samePersonOpenRequest'];
    const DECIDED_SAME = ['samePerson', ...BLOCKED];
    // The panes drawn, in their order: a step that was not drawn is not here.
    const STEPS = Array.from(form.querySelectorAll('.bs-stepper-content > .content'), (pane) => pane.id.replace('hcm-step-', ''));

    const state = {
        draftId: root.dataset.draftId || '',
        draft: null,
        saved: {},
        under: {},
        queue: Promise.resolve(),
        createKey: null,
        attempts: {},
        // What was sent and never answered: the service may hold it.
        unanswered: null,
        // The choices could not be read because a save before them failed.
        optionsStale: false,
        optionsSequence: 0,
        checkSequence: 0,
        judging: null,
        candidates: [],
        checked: [],
        decision: null,
        applying: false,
        leaving: false,
        asking: 0,
        step: STEPS[0],
        // Step changes wait for one another; one that stays drops those that were asked for behind it.
        moves: Promise.resolve(),
        stays: 0,
        wanted: null,
        showing: false,
        check: null,
        checkStale: false,
        // What the reader marked and has not saved. It outlives a step change.
        picked: null,
        manager: null,
        // The reason of a cancellation that failed: kept in this page's memory only.
        cancelReason: '',
        // The company's units were read and there is none.
        noUnits: false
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
    const failed = (outcome) => outcome === 'failed' || outcome === 'stayed';
    // What the reader can put right. Anything else keeps them where they are.
    const correctable = (status) => [400, 409, 422].includes(status);
    const general = (status) => status === 0 || status >= 500;
    // Two shared sentences, neither written with a full stop: they are drawn as two lines.
    const noPermission = () => [t('NoViewPermission'), t('AskManagerForPermission')];
    const say = (node, text) => {
        if (!Array.isArray(text)) { node.textContent = text || ''; return; }
        node.textContent = '';
        text.forEach((line) => node.appendChild(element('span', 'd-block', line)));
    };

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
        form.querySelectorAll('[data-shares-row]').forEach((column) => {
            column.classList.toggle('col-md-4', fixed);
            column.classList.toggle('col-md-6', !fixed);
        });
        if (fixed) return;
        if (value('contractEndDate') || refusedText('contractEndDate')) set('contractEndDate', null);
        markField('contractEndDate', false);
    };

    const applyLocks = () => {
        const draft = state.draft || {};
        NAME_FIELDS.forEach((name) => { input(name).readOnly = draft.nameLocked === true; });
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
            // Writing into a refused field would take its mark away. A field that holds the stored value already is left
            // alone: a date that is being typed is only in the shown box until the box is left. Only a mark goes, when the
            // record took the field over.
            const writable = locked(name) || (!refusedText(name) && value(name) === sentValue);
            if (!sent || (writable && (value(name) !== stored || refusedText(name)))) set(name, stored);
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
                return { ok: false, status: window.HcmEmployeeUi.statusOf(response), data: null, code: '' };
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
    // A read is not a request of the reader's own: a general failure of it is said with the shared sentence.
    const errorKey = (result, context) => {
        const key = keyOfRefusal(result, context);
        return context === 'load' && key === 'RequestFailed' ? 'ErrorOccurred' : key;
    };

    const keyOfRefusal = (result, context) => {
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

    // The message stands right above the step's content; where the form itself is not drawn it stands in the page.
    const messageBox = find('#hcm-form-message');
    const messageHome = messageBox.parentElement;
    const placeMessage = (outside) => {
        if (outside) root.insertBefore(messageBox, find('#hcm-form-loading'));
        else if (messageBox.parentElement !== messageHome) messageHome.prepend(messageBox);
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
        const line = element('div', `alert ${kind} mb-4`);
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

    // What the reader can put right stays on the page and gets no notification; a general failure gets one.
    const refused = (result, context) => {
        const key = errorKey(result, context);
        message(key, 'danger', result.status === 409 && key !== 'PersonSearchLimit' && key !== 'SimilarPersonListChanged');
        if (context === 'load' || !general(result.status)) return;
        toast({ save: 'DraftSaveFailed', cancel: 'DraftCancelFailed' }[context] || key, 'error');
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
            return correctable(result.status) ? 'failed' : 'stayed';
        }
        state.draftId = result.data.draftSessionId;
        state.draft = { requestStatus: 'Draft', eTag: result.data.eTag };
        window.history.replaceState(null, '', `${base}/Edit/${state.draftId}`);
        offerCancel(true);
        return 'created';
    };

    // Nothing waits to be sent: once no date is refused, what was refused has been put right and the message about it
    // goes. Every other message stays, and so does one that stands in place of the form.
    const closeSettledMessage = () => {
        const box = find('#hcm-form-message');
        if (box.dataset.key === 'ValidationFailed' && !anyRefused() && !form.classList.contains('d-none')) box.classList.add('d-none');
    };

    // With nothing left to send, a date the field would not take is still said: a save and a step change agree.
    const nothingSent = (outcome) => {
        if (anyRefused()) message('ValidationFailed', 'danger');
        else closeSettledMessage();
        return outcome;
    };

    // Resolves to 'saved', 'unchanged', 'empty', 'failed' (the reader can put it right) or 'stayed' (they cannot).
    const saveOnce = async () => {
        if (state.draft && state.draft.requestStatus !== 'Draft') return 'unchanged';
        await datesJudged();
        if (!state.draftId) {
            // An empty form opens no draft.
            if (Object.keys(changes()).length === 0) return nothingSent('empty');
            const created = await create();
            if (created !== 'created') return created;
            // A date box may have been left while the draft was being opened.
            await datesJudged();
        }
        // A save without an answer is sent again as it was, with its own key: the service then stores it once and says
        // which version there is. What was typed since is sent after it.
        const repeated = state.unanswered;
        const changed = repeated || changes();
        if (Object.keys(changed).length === 0) return nothingSent('unchanged');
        const result = await request(
            'PATCH', `${base}/drafts/api/${state.draftId}`,
            Object.assign({ idempotencyKey: attempt('patch', changed) }, changed), state.draft?.eTag);
        if (!result.ok || !result.data) {
            // An answer that could not be read says nothing of what was stored. Neither does a repeated save that is turned
            // away for another reason, as when the session has ended: the first one may still be held by the service.
            const unknown = general(result.status) || (result.status >= 200 && result.status < 300);
            state.unanswered = unknown || (repeated && !correctable(result.status)) ? changed : null;
            // Refused for good: what stands in the form now is what counts.
            if (repeated && correctable(result.status)) return saveOnce();
            Object.keys(changed).forEach((name) => markField(name, false));
            refused(result, 'save');
            if (result.status === 400 && Array.isArray(result.data?.fields)) {
                result.data.fields.filter((name) => NAMES.includes(name))
                    .forEach((name) => markField(name, true, t(REFUSED_WORDS[name] || 'FieldRefused')));
            }
            return correctable(result.status) ? 'failed' : 'stayed';
        }
        state.unanswered = null;
        delete state.attempts.patch;
        Object.keys(changed).forEach((name) => markField(name, false));
        applyDraft(result.data, changed);
        state.checkStale = true;
        if (repeated && Object.keys(changes()).length > 0) return saveOnce();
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
    // What was saved is checked again, unless the caller reads the check itself. The same goes for the choices: read twice
    // after one save, the second answer still speaks of the unit that the first one took away.
    const save = async ({ reading = true, choosing = true } = {}) => {
        const outcome = await queued(saveOnce);
        if (reading && state.checkStale) readCheck();
        if (choosing && outcome === 'saved' && state.optionsStale) refreshOptions(outcome);
        return outcome;
    };

    // ---- company, unit, position, manager --------------------------------------------------------------------------------
    const note = (name, text) => {
        const target = wrapper(name)?.querySelector('[data-note]');
        if (target) say(target, text);
    };

    const offerControl = (name, visible) => show(wrapper(name)?.querySelector('[data-control]'), visible);

    const companyName = (company) => company?.displayName || company?.legalName || '';

    const forbidCompanies = () => {
        offerControl('legalEntityId', false);
        note('legalEntityId', noPermission());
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
            note('legalEntityId', t(result.status === 401 ? 'AuthenticationRequired' : 'DependencyUnavailable'));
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
        if (result.status === 401) message('AuthenticationRequired', 'danger');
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
            note(name, noPermission());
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

    // The manager is worked out, not typed. No position yet and a position without a manager are two different things.
    const managerView = () => {
        // Without a unit there is nothing to choose a position in: that is said first.
        if (state.noUnits) return { text: t('NoUnitsYet'), short: '', tone: 'warning', icon: 'bx-error' };
        const manager = state.manager;
        const views = {
            ok: () => ({ text: manager.name ? fill(t('ManagerFound'), manager.name) : '—', short: manager.name || '—', tone: 'primary', icon: 'bx-user-check' }),
            none: () => (value('positionId')
                ? { text: t('ManagerNone'), short: t('ManagerNone'), tone: 'warning', icon: 'bx-error' }
                : null),
            forbidden: () => ({ text: noPermission(), short: noPermission(), tone: 'secondary', icon: 'bx-lock-alt' }),
            unavailable: () => ({ text: t('NameUnavailable'), short: t('NameUnavailable'), tone: 'warning', icon: 'bx-error' })
        };
        return views[manager?.state]?.() || { text: t('ManagerAfterPosition'), short: '', tone: 'secondary', icon: 'bx-info-circle' };
    };

    const renderManager = (manager) => {
        state.manager = manager || null;
        const view = managerView();
        const box = find('[data-manager-box]');
        box.classList.remove('alert-primary', 'alert-warning', 'alert-secondary');
        box.classList.add(`alert-${view.tone}`);
        box.querySelector('i').className = `bx ${view.icon} mt-0`;
        say(find('#hcm-manager'), view.text);
    };

    const unread = () => ({ state: 'unavailable', items: [] });
    const waiting = (name) => ({ state: name, items: [] });

    // The choices follow the saved draft, so a changed field is saved before they are read. A late answer of an earlier
    // reading is dropped.
    const refreshOptions = async (saved) => {
        const sequence = ++state.optionsSequence;
        state.optionsStale = false;
        // Said only of an answer that is in: what was read before may be of another company.
        state.noUnits = false;
        // A step change has saved already; with nothing to send this asks nothing of the service.
        if (failed(saved ?? await save())) {
            state.optionsStale = true;
            // The choices are not read. A note that asks for a company that is chosen would be wrong.
            const note = wrapper('organizationUnitId')?.querySelector('[data-note]');
            if (value('legalEntityId') && note?.textContent === t('NeedsCompany')) note.textContent = '';
            return;
        }
        if (sequence !== state.optionsSequence) return;
        if (!state.draftId) {
            renderChoice('organizationUnitId', waiting('needsCompany'), (unit) => unit.name);
            renderChoice('positionId', waiting('needsUnit'), (position) => position.name);
            return;
        }
        const result = await request('GET', `${base}/drafts/api/${state.draftId}/options`);
        if (sequence !== state.optionsSequence) return;
        if (!result.ok || !result.data) {
            // Waiting does not help here, so the reason stands above the step.
            if (result.status === 401) message('AuthenticationRequired', 'danger');
            renderChoice('organizationUnitId', unread(), (unit) => unit.name);
            renderChoice('positionId', unread(), (position) => position.name);
            renderManager({ state: 'unavailable' });
            return;
        }
        state.noUnits = result.data.units?.state === 'ok' && !result.data.units.items?.length;
        // The answer speaks of the saved draft. The positions belong to its unit and the manager to its position: once the
        // form holds another one, or none, they say nothing about the form.
        const moved = (name) => value(name) !== (state.saved[name] ?? null);
        renderChoice('organizationUnitId', result.data.units, (unit) => unit.name);
        const unitGone = moved('organizationUnitId');
        renderChoice('positionId', unitGone ? waiting('needsUnit') : result.data.positions,
            (position) => (position.assignedToSameEmail ? `${position.name} — ${t('AssignedToSameEmail')}` : position.name));
        renderManager(unitGone || moved('positionId') ? null : result.data.manager);
    };

    // ---- the last step ----------------------------------------------------------------------------------------------------
    const labelOf = (field) => {
        const entry = FIELDS.find(([name]) => name === field);
        return entry ? t(entry[2]) : '';
    };

    const shownValue = (name) => {
        if (name === 'dateOfBirth' && state.draft?.dateOfBirthOnRecord) return t('DateOfBirthOnRecord');
        const control = input(name);
        if (!value(name)) return '';
        if (control.tagName === 'SELECT') return control.selectedOptions[0]?.textContent || '';
        return control._flatpickr?.altInput?.value || value(name);
    };

    // ---- the steps ------------------------------------------------------------------------------------------------------
    const showStep = (key) => {
        state.showing = true;
        state.stepper?.to(STEPS.indexOf(key) + 1);
        state.showing = false;
        state.step = key;
        // Below the large width one summary under the numbers says the chosen step.
        form.querySelectorAll('[data-step-summary]').forEach((summary) => summary.classList.toggle('d-none', summary.dataset.stepSummary !== key));
        const last = key === STEPS[STEPS.length - 1];
        show(find('[data-step-move="previous"]'), key !== STEPS[0]);
        show(find('[data-step-move="next"]'), !last);
        show(find('[data-skip]'), !last);
    };

    // A step change saves first. It waits where the failure is not the reader's to put right.
    const goTo = (key) => {
        if (!STEPS.includes(key)) return Promise.resolve();
        const born = state.stays;
        state.wanted = key;
        let reading = Promise.resolve();
        const turn = state.moves.then(async () => {
            if (born !== state.stays || key === state.step) return;
            const outcome = await save({ reading: key !== 'review', choosing: !['job', 'review'].includes(key) });
            if (outcome === 'stayed') {
                state.stays += 1;
                state.wanted = null;
                return;
            }
            showStep(key);
            reading = entered(key, outcome);
        });
        state.moves = turn.catch(() => {}).then(() => { if (state.wanted === key) state.wanted = null; });
        return turn.then(() => reading);
    };

    // Counted from the step last asked for, so that quick clicks go on from one another.
    const neighbour = (offset) => STEPS[STEPS.indexOf(state.wanted || state.step) + offset];

    const focusField = async (name) => {
        const entry = FIELDS.find(([field]) => field === name);
        if (!entry) return;
        await goTo(entry[1]);
        if (state.step !== entry[1]) return;
        window.setTimeout(() => focusTarget(name)?.focus(), 0);
    };

    // The review's cards are drawn by the server; their values are written here, as text.
    const writeReview = (name, text) => {
        const target = find(`#hcm-review-${name}`);
        if (!target) return;
        say(target, text || t('NotEntered'));
        target.closest('.backbone-preview-field')?.classList.toggle('backbone-preview-field-muted', !text);
    };

    const renderSummary = () => {
        NAMES.forEach((name) => writeReview(name, shownValue(name)));
        writeReview('manager', managerView().short);
        show(find('#hcm-review-contractEndDate')?.closest('.backbone-preview-field')?.parentElement,
            value('contractType') === FIXED_TERM);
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

    const savedChoice = () => {
        const decision = state.decision;
        if (!decision) return null;
        if (decision.state === 'differentPerson') return '';
        return DECIDED_SAME.includes(decision.state) ? decision.candidateKey || null : null;
    };
    const unsavedDecision = () => state.picked !== null && state.picked !== savedChoice();
    const blockedState = () => (!unsavedDecision() && BLOCKED.includes(state.decision?.state) ? state.decision.state : '');
    const decisionAwaited = () => unsavedDecision() || state.decision?.state === 'samePersonUnavailable'
        || (state.decision?.state === 'required' && state.candidates.length > 0);

    // Ready only when the service says so and nothing here is still waiting to be saved.
    const showResult = () => {
        const card = find('[data-review="status"]');
        const box = find('#hcm-check-result');
        box.classList.remove('d-none', 'alert-success', 'alert-warning');
        show(card, !!state.check);
        // A request that is no longer a draft cannot be saved: the line about saving it is not said.
        show(find('[data-review="send-closed"]'), !state.draft || state.draft.requestStatus === 'Draft');
        if (!state.check) {
            box.classList.add('d-none');
            box.textContent = '';
            return;
        }
        const ready = state.check.ready === true && !unsavedDecision() && !anyRefused() && Object.keys(changes()).length === 0;
        box.classList.add(ready ? 'alert-success' : 'alert-warning');
        box.dataset.ready = String(ready);
        box.textContent = t(ready ? 'ReviewReady' : 'ReviewNotReady');
        show(find('[data-review="decision"]'), decisionAwaited());
    };

    const unitText = (unit) => ({
        ok: () => unit.name,
        forbidden: () => noPermission(),
        unavailable: () => t('NameUnavailable')
    }[unit?.state] || (() => '—'))() || '—';

    const BADGES = { samePersonAlreadyEmployed: 'BadgeEmployed', samePersonOpenRequest: 'BadgeOpenRequest' };

    // What keeps a candidate from being taken on: an employee whose employment is over, and a person of the directory, only have a request.
    const isEmployed = (candidate) => !candidate.selectable && candidate.type === 'employee' && candidate.status !== 'Cancelled';

    // The theme's option box; the chosen one carries `checked`.
    const option = ({ key, checked, lines, badge, tone, icon }) => {
        const label = element('label', 'form-check custom-option custom-option-basic d-flex align-items-center gap-3 p-3 mb-0');
        label.classList.toggle('checked', checked);
        const choice = element('input', 'form-check-input flex-shrink-0 m-0');
        choice.type = 'radio';
        choice.name = 'hcm-candidate';
        choice.value = key;
        choice.checked = checked;
        label.appendChild(choice);
        const avatar = element('span', 'avatar flex-shrink-0');
        const initial = element('span', `avatar-initial rounded-circle bg-label-${tone}`);
        const glyph = element('i', `bx ${icon}`);
        glyph.setAttribute('aria-hidden', 'true');
        initial.appendChild(glyph);
        avatar.appendChild(initial);
        label.appendChild(avatar);
        const body = element('span', 'flex-grow-1');
        const head = element('span', 'd-flex flex-wrap align-items-center gap-2');
        head.appendChild(element('span', 'fw-medium text-heading', lines[0]));
        if (badge) head.appendChild(element('span', 'badge bg-label-danger', badge));
        body.appendChild(head);
        lines.slice(1).flat().filter(Boolean).forEach((line) => body.appendChild(element('span', 'd-block small text-body-secondary', line)));
        label.appendChild(body);
        return label;
    };

    const renderCandidates = (candidates, decision, limited) => {
        state.candidates = candidates;
        state.decision = decision;
        // A decision that was made stays in sight when its candidates are gone, so that it can be taken back.
        const made = [...DECIDED_SAME, 'differentPerson', 'samePersonUnavailable'].includes(decision.state);
        // A mark whose candidate is gone says nothing any more; neither does any mark once nobody is left to decide about.
        const nobody = candidates.length === 0 && !made;
        if (nobody || (state.picked && !candidates.some((candidate) => candidate.key === state.picked))) state.picked = null;
        const chosen = state.picked ?? savedChoice();
        const block = find('[data-review="candidates"]');
        const list = block.querySelector('[data-list]');
        list.textContent = '';
        candidates.forEach((candidate) => {
            const kinds = { employee: 'CandidateEmployee', request: 'CandidateRequest', directory: 'CandidateDirectory' };
            const reasons = { sameEmail: 'MatchSameEmail', sameNameAndBirthDate: 'MatchSameNameAndBirthDate', sameNameInDirectory: 'MatchSameNameInDirectory' };
            // A candidate who is employed or has a request can be chosen too: the decision then says so.
            list.appendChild(option({
                key: candidate.key,
                checked: chosen === candidate.key,
                tone: candidate.selectable ? 'primary' : 'danger',
                icon: 'bx-user',
                badge: candidate.selectable ? '' : t(isEmployed(candidate) ? 'BadgeEmployed' : 'BadgeOpenRequest'),
                lines: [
                    [candidate.fullName, candidate.employeeNumber].filter(Boolean).join(' · '),
                    [t(kinds[candidate.type]), candidate.status ? t(`Status${candidate.status}`) : ''].filter(Boolean).join(' · '),
                    unitText(candidate.organizationUnit),
                    (candidate.reasons || []).map((reason) => t(reasons[reason])).filter(Boolean).join(', ')
                ]
            }));
        });
        if (candidates.length > 0 || made) {
            list.appendChild(option({ key: '', checked: chosen === '', tone: 'secondary', icon: 'bx-user-plus', lines: [t('CandidateDifferent')] }));
        }
        show(block.querySelector('[data-action="decide"]'), !limited);
        show(block, candidates.length > 0 || made);
    };

    // What the decision stands at, said in three places: on the question, on the first step and in the step list.
    const renderSimilar = () => {
        const decision = state.decision?.state || 'none';
        const blocked = blockedState();
        const awaited = decisionAwaited();
        const states = {
            required: 'DecisionRequired', samePerson: 'DecisionSamePersonState', differentPerson: 'DecisionDifferentPersonState',
            samePersonUnavailable: 'DecisionSamePersonUnavailable', samePersonAlreadyEmployed: 'DecisionAlreadyEmployed',
            samePersonOpenRequest: 'DecisionOpenRequest'
        };
        const said = find('[data-decision-state]');
        said.textContent = t(states[decision]) || '';
        said.className = BLOCKED.includes(decision) ? 'alert alert-danger' : 'text-muted';

        const badge = find('[data-decision-badge]');
        const saved = { samePerson: 'BadgeSamePerson', differentPerson: 'BadgeDifferentPerson', ...BADGES }[decision];
        badge.textContent = t(awaited || !saved ? 'DecisionNeeded' : saved);
        window.HcmEmployeeUi.paint(badge, awaited || !saved ? 'bg-label-warning' : BADGES[decision] ? 'bg-label-danger' : 'bg-label-success');

        const step = blocked ? BADGES[blocked] : awaited ? 'DecisionNeeded' : '';
        // This step has no field to count; its empty count place would only push the mark to the side.
        form.querySelectorAll('[data-required-section-badge="review"]').forEach((place) => show(place, false));
        form.querySelectorAll('[data-step-status="review"]').forEach((mark) => {
            mark.textContent = step ? t(step) : '';
            show(mark, !!step);
            if (mark.classList.contains('badge')) window.HcmEmployeeUi.paint(mark, blocked ? 'bg-label-danger' : 'bg-label-warning');
        });

        const warning = find('[data-similar-warning]');
        const found = state.candidates.length > 0 && ['required', 'samePersonUnavailable'].includes(decision)
            && state.check?.search?.state === 'ok';
        const stands = BLOCKED.includes(decision);
        show(warning, stands || found);
        if (!stands && !found) return;
        const alert = warning.querySelector('.alert');
        alert.classList.toggle('alert-danger', stands);
        alert.classList.toggle('alert-warning', !stands);
        const button = alert.querySelector('button');
        button.classList.toggle('btn-danger', stands);
        button.classList.toggle('btn-warning', !stands);
        const employed = state.candidates.some(isEmployed);
        alert.querySelector('[data-message]').textContent = stands
            ? t(states[decision])
            : fill(t(employed ? 'SimilarFoundEmployed' : 'SimilarFound'), state.candidates.length);
    };

    // The values the check did not accept are marked where they are typed; a value typed since is not spoken for.
    const speaksFor = (name) => NAMES.includes(name) && value(name) === (state.saved[name] ?? null);

    const markChecked = (errors) => {
        state.checked.forEach((name) => markField(name, false));
        const known = errors.filter((item) => speaksFor(item.field));
        state.checked = known.map((item) => item.field);
        known.forEach((item) => markField(item.field, true, t(`Reason_${item.reason}`)));
    };

    // Unusual but allowed: said under the field, not counted, and nothing is held back for it.
    const warn = (name, text) => {
        const line = wrapper(name)?.querySelector('[data-warning]');
        if (!line) return;
        line.textContent = '';
        show(line, !!text);
        if (!text) return;
        const glyph = element('i', 'bx bx-error text-warning me-1');
        glyph.setAttribute('aria-hidden', 'true');
        line.appendChild(glyph);
        line.appendChild(document.createTextNode(text));
    };

    const markWarnings = (warnings) => {
        NAMES.forEach((name) => warn(name, ''));
        warnings.filter((item) => speaksFor(item.field)).forEach((item) => warn(item.field, t(`Reason_${item.reason}`)));
    };

    // The rules that look at a date of birth the reader may not see are said to be unshown, whatever they would find.
    const showBirthRules = (hidden) => {
        show(find('[data-birth-rules-hidden]'), hidden);
        show(find('[data-review="birth-rules"]'), hidden);
    };

    const renderCheck = (data) => {
        state.check = data;
        const reasoned = (item) => fieldLink(item.field, `${labelOf(item.field)}: ${t(`Reason_${item.reason}`)}`);
        markChecked(data.errors || []);
        markWarnings(data.warnings || []);
        showBirthRules(data.birthDateRulesHidden === true);
        section('missing', (data.missing || []).map((item) => fieldLink(item.field, labelOf(item.field))));
        section('errors', (data.errors || []).map(reasoned));
        section('warnings', (data.warnings || []).map(reasoned));
        section('dependencies', (data.dependencies || []).map((item) => {
            const [first, ...rest] = item.state === 'forbidden' ? noPermission() : [t('CheckUnreachable')];
            const row = element('li');
            say(row, [`${t(`Dependency_${item.name}`)}: ${first}`, ...rest]);
            return row;
        }));
        const search = data.search || { state: 'ok' };
        const notice = find('[data-review="search"]');
        notice.textContent = search.state === 'temporary' ? t('SearchTemporary')
            : search.state === 'limitExceeded'
                ? fill(t(search.scope === 'records' ? 'SearchLimitRecords' : 'SearchLimitExceeded'), search.limit) : '';
        show(notice, search.state !== 'ok');
        renderCandidates(data.candidates || [], data.decision || { state: 'none' }, search.state === 'limitExceeded');
        renderSimilar();
        showResult();
    };

    // Resolves to the answer, or to null where a later reading has taken its place.
    const readCheck = async () => {
        if (!state.draftId) return null;
        state.checkStale = false;
        const sequence = ++state.checkSequence;
        const answer = await request('GET', `${base}/drafts/api/${state.draftId}/check`);
        if (sequence !== state.checkSequence) return null;
        if (answer.ok && answer.data) renderCheck(answer.data);
        else {
            // What an earlier reading said may no longer hold: it leaves the first step, and the next save reads again.
            state.checkStale = true;
            show(find('[data-similar-warning]'), false);
        }
        return answer;
    };

    // What an empty form lacks, read from the form itself: there is no draft to ask about.
    const localCheck = () => {
        const required = value('contractType') === FIXED_TERM ? [...REQUIRED, 'contractEndDate'] : REQUIRED;
        return { ready: false, missing: required.filter((name) => !value(name)).map((field) => ({ field })) };
    };

    const review = async (saved) => {
        clearDecisionResult();
        renderSummary();
        const outcome = saved ?? await save({ reading: false, choosing: false });
        // The summary is written from what the choices leave in the form.
        if (!failed(outcome) && state.optionsStale) await refreshOptions(outcome);
        renderSummary();
        if (!state.draftId) {
            renderCheck(localCheck());
            return;
        }
        const answer = await readCheck();
        if (answer && (!answer.ok || !answer.data)) {
            refused(answer, 'load');
            state.check = { ...(state.check || {}), ready: false };
        }
        // A check of the stored draft does not speak for values that could not be saved.
        if (failed(outcome) && state.check) state.check = { ...state.check, ready: false };
        renderSummary();
        showResult();
    };

    const sendDecision = async () => {
        const chosen = form.querySelector('input[name="hcm-candidate"]:checked');
        clearDecisionResult();
        if (!chosen) {
            message('ChooseCandidate', 'danger');
            sayAtDecision();
            return;
        }
        if (failed(await save({ reading: false }))) {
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
                state.check = { ...(state.check || {}), ready: false };
                renderSimilar();
                showResult();
            }
            refused(answer, 'decision');
            sayAtDecision();
            return;
        }
        delete state.attempts.decision;
        state.picked = null;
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
            cancelButtonText: t('CancelDraftKeep'),
            // A reason that was not taken the last time is in the box again.
            didOpen: (popup) => {
                const box = popup?.querySelector('textarea');
                if (box && state.cancelReason) box.value = state.cancelReason;
            }
        });
        if (!asked?.isConfirmed || !reasonIsUsable(asked.value)) return;
        state.cancelReason = asked.value;
        await state.queue;
        const reason = oneLine(asked.value);
        const answer = await request(
            'POST', `${base}/drafts/api/${state.draftId}/cancel`,
            { idempotencyKey: attempt('cancel', { reason }), reason }, state.draft?.eTag);
        if (!answer.ok) {
            refused(answer, 'cancel');
            return;
        }
        state.cancelReason = '';
        // The list page says it: this one is left.
        window.BackboneShell?.handOverToast(t('DraftCancelled'), 'success');
        leave(base);
    };

    const unsaved = () => state.unanswered !== null || Object.keys(changes()).length > 0 || unsavedDecision();

    const discard = async () => {
        if (!unsaved()) return true;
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
        placeMessage(id !== null);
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
        state.picked = null;
        state.unanswered = null;
        onlyPanel('#hcm-form-loading');
        const answer = await request('GET', `${base}/drafts/api/${state.draftId}`);
        if (!answer.ok || !answer.data) {
            if (answer.code === 'HCM_PROTECTED_FIELD_UNREADABLE') showUnreadable(answer.data);
            else if (answer.status === 404) onlyPanel('#hcm-form-notfound');
            else {
                onlyPanel(null);
                form.classList.add('d-none');
                placeMessage(true);
                message(errorKey(answer, 'load'), 'danger', true);
            }
            return;
        }
        onlyPanel(null);
        find('#hcm-form-message').classList.add('d-none');
        applyDraft(answer.data);
        Object.keys(PARENTS).forEach((name) => { state.under[name] = underOf(name); });
        if (answer.data.requestStatus !== 'Draft') {
            const close = () => form.querySelectorAll('input, select, textarea').forEach((control) => { control.disabled = true; });
            close();
            root.querySelectorAll('[id^="hcm-review-fix-"]').forEach((button) => show(button, false));
            show(find('#hcm-form-save'), false);
            message('DraftNotEditable', 'info');
            // The company, the unit and the position are still named. Naming them opens no field.
            await resolveCompany();
            await refreshOptions('unchanged');
            close();
            return;
        }
        offerCancel(true);
        await resolveCompany();
        await refreshOptions();
        await readCheck();
    };

    const entered = (key, saved) => {
        if (key === 'job') return refreshOptions(saved);
        if (key === 'review') return review(saved);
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
        if (state.noUnits) {
            state.noUnits = false;
            renderManager(state.manager);
        }
        // Only a saved draft is read again; a form that has none yet is saved when its choices are asked for.
        if (state.draftId || state.step === 'job') refreshOptions();
    }));
    Object.keys(PARENTS).forEach((name) => onChange(name, () => { state.under[name] = underOf(name); }));
    onChange('positionId', () => {
        note('positionId', '');
        if (state.draftId) refreshOptions();
    });

    // The menu, the back button and closing the tab: the browser asks its own question, only while work is unsaved.
    window.addEventListener('beforeunload', (event) => {
        if (state.leaving || !unsaved()) return;
        event.preventDefault();
        event.returnValue = '';
    });

    form.addEventListener('submit', async (event) => {
        event.preventDefault();
        // A click while an earlier one is still on its way is answered by that one.
        const behind = state.asking > 0;
        state.asking += 1;
        const outcome = await save().finally(() => { state.asking -= 1; });
        // A refused date is already said on the page; what the reader can put right gets no notification.
        if (failed(outcome) || anyRefused()) return;
        if (outcome === 'empty') {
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
        const target = event.target.closest('[data-step-move], [data-goto-field], [data-action], #hcm-form-leave, [data-form-leave], [id^="hcm-review-fix-"]');
        if (!target || !root.contains(target)) return;
        const move = target.dataset.stepMove;
        if (move) goTo(move === 'review' ? 'review' : neighbour(move === 'next' ? 1 : -1));
        else if (target.id.startsWith('hcm-review-fix-')) goTo(target.id.slice('hcm-review-fix-'.length));
        else if (target.dataset.gotoField) focusField(target.dataset.gotoField);
        else if (target.id === 'hcm-form-leave' || target.hasAttribute('data-form-leave')) {
            // Opened in another tab or window, this page stays as it is.
            if (event.ctrlKey || event.metaKey || event.shiftKey) return;
            event.preventDefault();
            if (await discard()) leave(base);
        } else if (target.dataset.action === 'decide') await decide();
        else if (target.dataset.action === 'cancel-draft') await cancel();
        else if (target.dataset.action === 'reload' && (await discard())) await load();
    });

    find('[data-review="candidates"]').addEventListener('change', (event) => {
        if (event.target.name !== 'hcm-candidate') return;
        state.picked = event.target.value;
        event.currentTarget.querySelectorAll('.custom-option').forEach((box) => box.classList.toggle('checked', box.contains(event.target)));
        clearDecisionResult();
        renderSimilar();
        showResult();
    });

    NAMES.forEach((name) => {
        const changedByHand = () => {
            if (state.applying) return;
            markField(name, false);
            warn(name, '');
            followRefusedDate(name);
        };
        if (window.jQuery) window.jQuery(input(name)).on('input change', changedByHand);
        else ['input', 'change'].forEach((type) => input(name).addEventListener(type, changedByHand));
    });

    // What the service accepts: digits, spaces and + - . ( ). A pasted tab or non-breaking space becomes a plain space.
    form.querySelectorAll('.phone-mask').forEach((phone) => phone.addEventListener('input', () => {
        const kept = phone.value.replace(/\s/g, ' ').replace(/[^0-9 +\-().]/g, '');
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
    form.querySelectorAll('.flatpickr-date, [data-closed-date]').forEach((field) => { field.placeholder = datePlaceholder; });
    // A date is shown as the profile and the summary write it; what is sent stays year-month-day.
    window.DitenDateField?.enhance(form, {
        altInput: true,
        altFormat: window.HcmEmployeeUi.dateFieldFormat(),
        parseDate: window.HcmEmployeeUi.parseFieldDate,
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
    // Every select box of the form is the same widget, made before the counter starts so that it counts them.
    if (window.jQuery?.fn?.select2) {
        const noResults = (id) => () => t({ 'hcm-organizationUnitId': 'UnitNoMatches', 'hcm-positionId': 'PositionNoMatches' }[id] || 'ChoiceNoMatches');
        form.querySelectorAll('select.select2').forEach((select) => {
            const shared = { width: '100%', dropdownParent: window.jQuery(select.parentElement), language: { noResults: noResults(select.id) } };
            if (select.id === 'hcm-legalEntityId') {
                Object.assign(shared, {
                    language: { searching: () => t('LegalEntitySearching'), noResults: () => t('LegalEntityNoMatches') },
                    ajax: {
                        delay: 250,
                        transport: (params, success, failure) => {
                            searchCompanies(params.data?.term).then((results) => success({ results }), failure);
                        }
                    }
                });
            }
            window.jQuery(select).select2(shared);
            // The widget is named by its label and then by what is chosen in it.
            const label = form.querySelector(`label[for="${select.id}"]`);
            const box = select.nextElementSibling?.querySelector('.select2-selection');
            if (!label || !box) return;
            label.id = label.id || `${select.id}-label`;
            box.setAttribute('aria-labelledby', [label.id, box.getAttribute('aria-labelledby')].filter(Boolean).join(' '));
        });
    }
    if (root.dataset.canReadCompanies !== 'true') forbidCompanies();

    const stepper = find('#hcm-form-stepper');
    if (window.Stepper && stepper) {
        // Not linear: every step, the last one too, opens at any time. A click waits for the save like every other move.
        state.stepper = new window.Stepper(stepper, { linear: false, animation: false });
        stepper.addEventListener('show.bs-stepper', (event) => {
            if (state.showing) return;
            event.preventDefault();
            goTo(STEPS[event.detail.indexStep]);
        });
    }

    Object.assign(api, {
        navigate: (url) => window.location.assign(url),
        save, review, decide, cancel, load, changes, errorKey, searchCompanies, refreshOptions,
        goTo, step: () => state.step, draftId: () => state.draftId
    });
    window.HcmEmployeeForm = api;
    api.ready = load();
})();
