'use strict';

// MOD-0251 — what the three employee screens share: words for codes, states and errors, dates and the history list.
window.HcmEmployeeUi = (function () {
    const L = () => window.L10n || {};

    // Only these codes have their own sentence; every other failure is told from the HTTP status. The server's own
    // sentences are never shown.
    const CODE_KEYS = {
        HCM_PROTECTED_FIELD_UNREADABLE: 'ErrorProtectedUnreadable',
        HCM_DEPENDENCY_UNAVAILABLE: 'ErrorDependency',
        HCM_ACCESS_REFUSED: 'ErrorAccessRefused'
    };
    const STATUS_KEYS = { 400: 'ErrorBadRequest', 401: 'ErrorUnauthorized', 403: 'ErrorForbidden', 404: 'ErrorNotFound', 500: 'ErrorServer', 502: 'ErrorUnavailable', 503: 'ErrorUnavailable', 504: 'ErrorUnavailable' };

    const errorText = (status, payload) => {
        const code = payload && Array.isArray(payload.errors) ? payload.errors[0] : null;
        const key = (Object.prototype.hasOwnProperty.call(CODE_KEYS, code) && CODE_KEYS[code]) || STATUS_KEYS[status] || (status ? 'ErrorGeneric' : 'ErrorUnavailable');
        return L()[key] || '';
    };

    // When the session is over the request is sent on to the sign-in page, and that page answers 200: nothing was done.
    const statusOf = (response) => {
        const signIn = response.redirected && /\/login$/i.test(new URL(response.url, window.location.href).pathname);
        return signIn ? 401 : response.status;
    };

    const parse = (text) => {
        try { return text ? JSON.parse(text) : null; } catch (error) { return null; }
    };

    const language = () => document.documentElement.getAttribute('lang') || 'en';

    // A calendar date has no time zone: its parts are read, so that no reader sees the day before.
    const dateFormatter = () => new Intl.DateTimeFormat(language(), { year: 'numeric', month: '2-digit', day: '2-digit', timeZone: 'UTC' });
    const formatDate = (value) => {
        const match = /^(\d{4})-(\d{2})-(\d{2})$/.exec(value || '');
        if (!match) return '';
        return dateFormatter().format(new Date(Date.UTC(Number(match[1]), Number(match[2]) - 1, Number(match[3]))));
    };
    // The same writing as tokens of the date field, so that a form shows a date as every other screen does.
    const dateFieldFormat = () => {
        const tokens = { day: 'd', month: 'm', year: 'Y' };
        return dateFormatter().formatToParts(new Date(Date.UTC(2001, 10, 22)))
            .map((part) => tokens[part.type] || part.value.replace(/[A-Za-z]/g, '\\$&'))
            .join('');
    };

    // A right-to-left date carries marks that are not seen. The date field takes them out of what is typed, and the calendar
    // library reads text and format letter by letter, so they are taken out of both.
    const withoutMarks = (text) => String(text ?? '').replace(/[\u200E\u200F\u061C]/g, '');
    const parseFieldDate = (text, format) => window.flatpickr.parseDate(withoutMarks(text), withoutMarks(format));

    // The same order and separators as letters, for an empty box: the letters are words of the screen.
    const dateFieldPlaceholder = (letters) => dateFormatter().formatToParts(new Date(Date.UTC(2001, 10, 22)))
        .map((part) => letters[part.type] || part.value)
        .join('');

    const formatMoment = (value) => {
        const moment = value ? new Date(value) : null;
        if (!moment || Number.isNaN(moment.getTime())) return '';
        return new Intl.DateTimeFormat(language(), { dateStyle: 'short', timeStyle: 'short' }).format(moment);
    };

    const STATUS = { Draft: 'StatusDraft', PendingApproval: 'StatusPendingApproval', PendingStart: 'StatusPendingStart', Active: 'StatusActive', Cancelled: 'StatusCancelled' };
    const REQUEST_STATUS = { Draft: 'StatusDraft', Submitting: 'StatusPendingApproval', PendingApproval: 'StatusPendingApproval', Withdrawing: 'StatusPendingApproval', Approved: 'RequestApproved', Cancelled: 'StatusCancelled' };
    const CODES = {
        workerType: { permanent: 'WorkerPermanent', intern: 'WorkerIntern' },
        contractType: { indefinite: 'ContractIndefinite', 'fixed-term': 'ContractFixedTerm' },
        workMode: { 'full-time': 'WorkFullTime', 'part-time': 'WorkPartTime' }
    };

    const word = (map, value) => (Object.prototype.hasOwnProperty.call(map, value) ? L()[map[value]] || '' : '');
    // One colour for one status, on every screen.
    const STATUS_CLASS = { Draft: 'bg-label-secondary', PendingApproval: 'bg-label-warning', PendingStart: 'bg-label-info', Active: 'bg-label-success', Cancelled: 'bg-label-danger' };
    const REQUEST_STATUS_CLASS = { Draft: 'bg-label-secondary', Submitting: 'bg-label-warning', PendingApproval: 'bg-label-warning', Withdrawing: 'bg-label-warning', Approved: 'bg-label-success', Cancelled: 'bg-label-danger' };
    const colour = (map, value) => (Object.prototype.hasOwnProperty.call(map, value) ? map[value] : '');
    const statusClass = (value) => colour(STATUS_CLASS, value);
    const requestStatusClass = (value) => colour(REQUEST_STATUS_CLASS, value);
    // A badge that is filled again keeps one colour only.
    const paint = (badge, className) => {
        if (!badge) return;
        Array.from(badge.classList).filter((name) => name.startsWith('bg-label-')).forEach((name) => badge.classList.remove(name));
        if (className) badge.classList.add(className);
    };

    const decisionText = (value) => word(DECISIONS, value);
    const statusText = (value) => word(STATUS, value);
    const requestStatusText = (value) => word(REQUEST_STATUS, value);
    const codeText = (kind, value) => word(CODES[kind], value);

    // A name from another service: the name, nothing to show, or why it could not be read.
    const named = (value) => {
        switch (value?.state) {
            case 'ok': return value.name || '';
            case 'none': return '—';
            case 'forbidden': return L().NameForbidden || '';
            case 'notFound': return L().NameNotFound || '';
            case 'removed': return L().NameRemoved || '';
            default: return L().NameUnavailable || '';
        }
    };

    // With no position chosen the list has nothing to say about a manager: like its unit and position, a dash.
    const managerName = (value, position) => (value?.state === 'none' && position?.state !== 'none' ? L().NoManager || '' : named(value));
    // A name in a read-only card: one that was never chosen is not entered, like any empty field of that card.
    const cardName = (value) => (value?.state === 'none' ? L().NotEntered || '' : named(value));
    // A field of a read-only card: with no position chosen the manager is not entered yet, as the card's other empty fields.
    const managerField = (value, position) => (value?.state === 'none' && position?.state === 'none'
        ? L().NotEntered || '' : managerName(value, position));
    // The people card never stays empty. Only a manager that is known to be missing is said to be missing.
    const withoutManager = (manager, position) => (manager?.state === 'none'
        ? (position?.state === 'none' ? L().PeopleManagerLater : L().PeopleNoManager) || ''
        : named(manager));
    // A code of the record: nothing recorded says so, a word this screen does not know is left blank.
    const coded = (kind, value) => (value ? codeText(kind, value) : L().NotEntered || '');

    const entered = (value) => (value === null || value === undefined || value === '' ? L().NotEntered || '' : String(value));

    const setText = (root, name, value) => {
        const element = root.querySelector(`[data-field="${name}"]`);
        if (element) element.textContent = value;
    };

    // A value of a read-only card: the element carries the field's id, and an empty one is drawn quietly. A number or an
    // address keeps its order on a page that is read from the right.
    const fill = (id, value, empty, leftToRight) => {
        const element = document.getElementById(id);
        if (!element) return;
        element.textContent = value;
        element.closest('.backbone-preview-field')?.classList.toggle('backbone-preview-field-muted', !!empty);
        if (leftToRight && !empty) element.setAttribute('dir', 'ltr');
        else element.removeAttribute('dir');
    };

    // One person of the record: the initials, the name, where the name comes from and what the person is to the record.
    const person = (list, name, source, role) => {
        const row = line(list, 'li', 'd-flex align-items-center gap-3', '');
        const avatar = line(row, 'span', 'avatar avatar-sm flex-shrink-0', '');
        const initials = name.split(' ').filter(Boolean).slice(0, 2).map((part) => Array.from(part)[0].toLocaleUpperCase(language())).join('');
        line(avatar, 'span', 'avatar-initial rounded-circle bg-label-primary', initials).setAttribute('aria-hidden', 'true');
        const words = line(row, 'span', 'flex-grow-1 min-w-0', '');
        line(words, 'span', 'd-block fw-medium text-heading text-break', name);
        line(words, 'span', 'd-block small text-body-secondary', source);
        line(row, 'span', 'badge bg-label-secondary flex-shrink-0', role);
    };

    const FIELDS = {
        LegalEntityId: 'LegalEntity', PlannedStartDate: 'StartDate', WorkerType: 'WorkerType', LegalFirstName: 'FirstName',
        LegalMiddleName: 'MiddleName', LegalLastName: 'LastName', WorkEmail: 'WorkEmail', OrganizationUnitId: 'OrganizationUnit',
        PositionId: 'Position', ContractType: 'ContractType', ContractEndDate: 'ContractEndDate', WorkMode: 'WorkMode',
        ProbationEndDate: 'ProbationEndDate', FirstHireDate: 'FirstHireDate', DateOfBirth: 'DateOfBirth',
        PersonalEmail: 'PersonalEmail', MobilePhone: 'MobilePhone', RequestStatus: 'RequestStatus',
        SimilarPersonDecision: 'SimilarPersonDecision', LinkedEmployeeId: 'LinkedEmployee', LinkedPersonId: 'LinkedPerson'
    };
    const EVENTS = {
        'hcm.employee-draft.created': 'EventCreated', 'hcm.employee-draft.updated': 'EventUpdated', 'hcm.employee-draft.submission-requested': 'EventSubmitted',
        'hcm.employee-draft.similar-person-decided': 'EventSimilarPersonDecided', 'hcm.employee-draft.cancelled': 'EventCancelled'
    };
    const DECISIONS = { SamePerson: 'DecisionSamePerson', DifferentPerson: 'DecisionDifferentPerson', SamePersonAlreadyEmployed: 'DecisionSamePersonEmployed', SamePersonOpenRequest: 'DecisionSamePersonRequest' };
    const DATE_FIELDS = ['PlannedStartDate', 'ContractEndDate', 'ProbationEndDate', 'FirstHireDate', 'DateOfBirth'];

    const historyValue = (field, value) => {
        if (value === null || value === undefined || value === '') return '—';
        if (DATE_FIELDS.includes(field)) return formatDate(value) || '—';
        // A code this screen does not know is said to be unknown: an empty one is a different thing, and the code is not shown.
        const unknown = () => L().ValueUnknown || '';
        if (field === 'WorkerType') return codeText('workerType', value) || unknown();
        if (field === 'ContractType') return codeText('contractType', value) || unknown();
        if (field === 'WorkMode') return codeText('workMode', value) || unknown();
        if (field === 'RequestStatus') return requestStatusText(value) || unknown();
        if (field === 'SimilarPersonDecision') return word(DECISIONS, value) || unknown();
        return String(value);
    };

    const line = (parent, tag, className, text) => {
        const element = document.createElement(tag);
        element.className = className;
        element.textContent = text;
        parent.appendChild(element);
        return element;
    };

    // Right to left the old value stands on the right, so the arrow points left. Each value is kept to itself there, so
    // that one in Latin letters or digits does not draw the arrow into its own direction.
    const fromTo = (before, after) => (document.documentElement.getAttribute('dir') === 'rtl'
        ? `\u2068${before}\u2069 ← \u2068${after}\u2069`
        : `${before} → ${after}`);

    const historyRow = (item) => {
        const row = document.createElement('li');
        row.className = 'border-bottom pb-3 mb-3';
        line(row, 'div', 'fw-medium text-heading', Object.prototype.hasOwnProperty.call(EVENTS, item.event) ? L()[EVENTS[item.event]] || '' : L().EventOther || '');
        line(row, 'div', 'small text-muted', [formatMoment(item.occurredAtUtc), named(item.actor)].filter(Boolean).join(' · '));
        if (item.reason) line(row, 'div', 'small text-break', `${L().Reason || ''}: ${item.reason}`);
        (item.changes || []).forEach((change) => {
            const label = word(FIELDS, change.field) || '—';
            let text;
            if (change.hidden) text = L().ValueHidden || '';
            else if (change.reference) text = L().ValueChanged || '';
            else text = fromTo(historyValue(change.field, change.oldValue), historyValue(change.field, change.newValue));
            line(row, 'div', 'small text-break', `${label}: ${text}`);
        });
        return row;
    };

    // The history list under `root`, read a page at a time; `newest` is told the rows of the first page.
    const history = (root, url, headers, newest) => {
        const find = (name) => root.querySelector(`[data-history-${name}]`);
        const toggle = (name, visible) => find(name)?.classList.toggle('d-none', !visible);
        let start = 0;
        let busy = false;
        let reading = 0;

        const load = async () => {
            if (busy) return;
            busy = true;
            const asked = reading;
            toggle('loading', true);
            toggle('error', false);
            toggle('more', false);
            let status = 0;
            let payload = null;
            try {
                const response = await fetch(`${url}?start=${start}&length=20`, { method: 'GET', headers: headers() });
                status = statusOf(response);
                payload = parse(await response.text());
                if (asked !== reading) return;
                if (!response.ok || !payload?.data) throw new Error('history');

                const items = payload.data.items || [];
                items.forEach((item) => find('list').appendChild(historyRow(item)));
                if (start === 0) newest?.(items);
                start += items.length;
                toggle('empty', start === 0);
                toggle('more', items.length > 0 && start < payload.data.total);
            } catch (error) {
                if (asked !== reading) return;
                find('error').textContent = errorText(status, payload);
                toggle('error', true);
                toggle('more', start > 0);
            } finally {
                // A reading that was dropped says nothing about the one that took its place.
                if (asked === reading) {
                    toggle('loading', false);
                    busy = false;
                }
            }
        };

        // The record changed: the list is emptied and read again from its first row, and an answer to an earlier
        // question that is still on its way is dropped.
        const reload = () => {
            reading += 1;
            start = 0;
            busy = false;
            find('list').textContent = '';
            toggle('empty', false);
            return load();
        };

        find('more')?.addEventListener('click', load);
        return { load, reload };
    };

    return { errorText, statusOf, parse, formatDate, dateFieldFormat, parseFieldDate, dateFieldPlaceholder, formatMoment, statusText, requestStatusText, decisionText, statusClass, requestStatusClass, paint, codeText, coded, named, managerName, withoutManager, managerField, cardName, entered, setText, fill, person, history, historyRow };
})();
