/**
 * MOD-0251 Summary of a request (read only): /HCM/Employees/Requests/{draftId}
 */
'use strict';

window.HcmEmployeeRequest = (function () {
    const page = document.getElementById('hcm-employee-request-page');
    const U = window.HcmEmployeeUi;
    const L = () => window.L10n || {};
    const getAuthHeaders = () => window.DitenDataTable?.getAuthHeaders?.() || {};
    const api = () => `/HCM/Employees/requests/api/${encodeURIComponent(page.getAttribute('data-draft-id') || '')}`;
    const show = (id, visible) => document.getElementById(id)?.classList.toggle('d-none', !visible);

    const cell = (name, value, empty, leftToRight) => U.fill(`hcm-request-${name}`, value, empty, leftToRight);
    const fromService = (name, value, text) => cell(name, text, value?.state !== 'ok');
    const sensitive = (summary, name, value, format, leftToRight) => {
        const hidden = summary.sensitiveHidden || !summary.sensitive;
        cell(name, hidden ? L().HiddenByPermission || '' : U.entered(format ? format(value) : value), hidden || !value, !hidden && leftToRight);
    };
    // What the answer says is shown in one place: the head, the cards and the side.
    const showContent = (visible) => ['hcm-request-head', 'hcm-request-content', 'hcm-request-side'].forEach((id) => show(id, visible));

    const draftId = () => encodeURIComponent(page.getAttribute('data-draft-id') || '');
    // The reason of a cancellation that failed is kept in this page's memory only.
    const state = { eTag: '', attempt: null, history: null, cancelReason: '', requestStatus: '' };

    // The button is drawn by the server only for a holder of the key; it is shown only for a draft.
    const offerCancel = (requestStatus, eTag) => {
        state.eTag = eTag || '';
        show('hcm-request-actions', requestStatus === 'Draft' && !!state.eTag);
    };

    const paintStatus = (requestStatus) => {
        state.requestStatus = requestStatus;
        const summaryBadge = document.getElementById('hcm-request-summaryStatus');
        if (summaryBadge) summaryBadge.textContent = U.requestStatusText(requestStatus);
        U.paint(summaryBadge, U.requestStatusClass(requestStatus));
    };

    const say = (id, message) => {
        const box = document.getElementById(id);
        if (box) box.textContent = message || '';
        show(id, !!message);
    };

    // Every question is asked through the product's one confirmation component.
    const confirmAsked = (title, options) => new Promise((resolve) => {
        window.showConfirm(title, (value) => resolve({ isConfirmed: true, value }),
            { ...options, onCancel: () => resolve({ isConfirmed: false }) });
    });

    // The box takes several lines so that Enter does not confirm; the service takes the reason as one line.
    const oneLine = (reason) => String(reason || '').replace(/[\u0000-\u001F\u007F-\u009F]+/g, ' ').trim();
    const usable = (reason) => oneLine(reason).length >= 3 && oneLine(reason).length <= 500;

    const cancel = async () => {
        const asked = await confirmAsked(L().CancelDraftTitle, {
            subtext: L().CancelDraftText,
            type: 'danger',
            showInput: true,
            inputType: 'textarea',
            inputLabel: L().CancelReason,
            inputAttributes: { maxlength: '500', autocomplete: 'off' },
            inputValidator: (reason) => (usable(reason) ? undefined : L().CancelReasonInvalid),
            confirmButtonText: L().CancelDraft,
            cancelButtonText: L().CancelDraftKeep,
            // A reason that was not taken the last time is in the box again.
            didOpen: (popup) => {
                const box = popup?.querySelector('textarea');
                if (box && state.cancelReason) box.value = state.cancelReason;
            }
        });
        if (!asked?.isConfirmed || !usable(asked.value)) return;
        state.cancelReason = asked.value;
        const reason = oneLine(asked.value);
        // The same reason sent again after a lost answer is the same request.
        if (state.attempt?.reason !== reason) state.attempt = { reason, key: window.crypto?.randomUUID?.() || `${Date.now()}-${Math.random()}` };
        const button = document.getElementById('hcm-request-cancel');
        button.disabled = true;
        let status = 0;
        let payload = null;
        try {
            const response = await fetch(`/HCM/Employees/drafts/api/${draftId()}/cancel-any`, {
                method: 'POST',
                headers: Object.assign({}, getAuthHeaders(), {
                    'Content-Type': 'application/json',
                    'If-Match': state.eTag,
                    RequestVerificationToken: page.querySelector('input[name="__RequestVerificationToken"]')?.value || ''
                }),
                body: JSON.stringify({ idempotencyKey: state.attempt.key, reason })
            });
            status = U.statusOf(response);
            payload = U.parse(await response.text());
            // Cancelled only when the service itself says so.
            if (!response.ok || !payload) throw new Error('cancel');
        } catch (error) {
            const said = status === 409 ? L().CancelConflict : U.errorText(status, payload);
            // The shared sentence for a refusal speaks of seeing the record, not of cancelling it.
            say('hcm-request-error', status === 403 && said === L().ErrorForbidden ? L().CancelForbidden : said);
            // What can be put right stays on the page; only a failure of the connection or the service is a notification.
            if (!status || status >= 500) window.showToast?.(L().DraftCancelFailed, 'error');
            button.disabled = false;
            return;
        }

        state.attempt = null;
        state.cancelReason = '';
        say('hcm-request-error', '');
        window.showToast?.(L().DraftCancelled, 'success');
        offerCancel('Cancelled', '');
        // Said at once: the reading that follows may fail.
        paintStatus('Cancelled');
        await load();
    };

    const span = (parent, className, text) => {
        const element = document.createElement('span');
        element.className = className;
        element.textContent = text;
        parent.appendChild(element);
    };

    // The decision, and the records that were looked at or chosen for it. Why they looked alike is not told.
    const decision = (similar) => {
        const word = similar ? U.decisionText(similar.decision) || L().ValueUnknown || '' : L().NoDecision || '';
        cell('summaryDecision', word, !similar);
        const element = document.getElementById('hcm-request-summaryDecision');
        const records = similar?.records || [];
        if (!element || !records.length) return;
        span(element, 'd-block small fw-normal text-body-secondary mt-1', similar.decision === 'DifferentPerson' ? L().LookedRecords || '' : L().ChosenRecord || '');
        records.forEach((record) => {
            // A record that can no longer be read is listed all the same.
            const known = record.status ? U.statusText(record.status) || U.requestStatusText(record.status) || L().ValueUnknown || '' : '';
            span(element, 'd-block small fw-normal', record.readable
                ? [record.fullName, record.employeeNumber, known].filter(Boolean).join(' · ')
                : L().NameUnavailable || '');
        });
    };

    const people = (manager, owner, position) => {
        const list = page.querySelector('[data-people]');
        const note = page.querySelector('[data-people-note]');
        if (!list || !note) return;
        list.textContent = '';
        const notes = [];
        if (manager?.state === 'ok' && manager.name) U.person(list, manager.name, L().ManagerFromPosition || '', L().Manager || '');
        else notes.push(U.withoutManager(manager, position));
        if (owner?.state === 'ok' && owner.name) U.person(list, owner.name, L().Owner || '', L().EnteredBy || '');
        else notes.push(`${L().EnteredBy || ''}: ${U.named(owner)}`);
        note.textContent = '';
        notes.forEach((text) => span(note, 'd-block', text));
        note.classList.toggle('d-none', !notes.length);
    };

    // The version tag of the answer is for a later command; it is not drawn.
    const render = (summary) => {
        const name = summary.fullName || L().UnnamedDraft || '';
        U.setText(page, 'fullName', name);
        paintStatus(summary.requestStatus);

        fromService('legalEntity', summary.legalEntity, U.cardName(summary.legalEntity));
        cell('startDate', U.entered(U.formatDate(summary.startDate)), !summary.startDate);
        cell('workerType', U.coded('workerType', summary.workerType), !summary.workerType);
        cell('fullName', name, !summary.fullName);
        sensitive(summary, 'dateOfBirth', summary.sensitive?.dateOfBirth, U.formatDate);
        cell('workEmail', U.entered(summary.workEmail), !summary.workEmail, true);

        fromService('organizationUnit', summary.organizationUnit, U.cardName(summary.organizationUnit));
        fromService('position', summary.position, U.cardName(summary.position));
        fromService('manager', summary.manager, U.managerField(summary.manager, summary.position));
        cell('contractType', U.coded('contractType', summary.contractType), !summary.contractType);
        cell('contractEndDate', U.entered(U.formatDate(summary.contractEndDate)), !summary.contractEndDate);
        // An end belongs to a fixed term; a date that was recorded is shown whatever the contract says.
        document.getElementById('hcm-request-contractEndDate')?.closest('.backbone-preview-field')?.parentElement
            .classList.toggle('d-none', summary.contractType !== 'fixed-term' && !summary.contractEndDate);
        cell('workMode', U.coded('workMode', summary.workMode), !summary.workMode);

        sensitive(summary, 'personalEmail', summary.sensitive?.personalEmail, null, true);
        sensitive(summary, 'mobilePhone', summary.sensitive?.mobilePhone, null, true);

        // A number is given on approval; a request that was closed before has none.
        cell('summaryNumber', summary.requestStatus === 'Cancelled' ? '—' : L().NumberAfterApproval || '', true);
        cell('summarySubmitted', U.formatMoment(summary.submittedAtUtc) || L().NotSubmitted || '', !summary.submittedAtUtc);
        decision(summary.similarPerson);
        people(summary.manager, summary.owner, summary.position);
    };

    // The reason of a cancellation is history: it stands above the record only for a reader of the history.
    const cancelNote = (items) => {
        const reason = state.requestStatus === 'Cancelled'
            ? (items || []).find((item) => item.event === 'hcm.employee-draft.cancelled')?.reason
            : '';
        const text = document.querySelector('#hcm-request-closed-note [data-reason]');
        if (text) text.textContent = reason || '';
        show('hcm-request-closed-note', !!reason);
    };

    const load = async () => {
        if (!page || !U) return;
        let status = 0;
        let payload = null;
        try {
            const response = await fetch(`${api()}/summary`, { method: 'GET', headers: getAuthHeaders() });
            status = U.statusOf(response);
            payload = U.parse(await response.text());
            if (!response.ok || !payload?.data) throw new Error('summary');
        } catch (error) {
            const box = document.getElementById('hcm-request-error');
            if (box) box.textContent = U.errorText(status, payload);
            show('hcm-request-error', true);
            show('hcm-request-loading', false);
            // An unreadable record is still cancelled: its refusal carries the state and the version, nothing else.
            offerCancel(payload?.errors?.[0] === 'HCM_PROTECTED_FIELD_UNREADABLE' ? payload.data?.requestStatus : '', payload?.data?.eTag);
            return;
        }

        render(payload.data);
        offerCancel(payload.data.requestStatus, payload.data.eTag);
        show('hcm-request-loading', false);
        showContent(true);

        const historyRoot = document.querySelector('#hcm-request-history [data-history]');
        if (historyRoot) {
            // One list for the page: a second reading of the summary reads the history again into the same one.
            state.history = state.history || U.history(historyRoot, `${api()}/history`, getAuthHeaders, cancelNote);
            state.history.reload();
        }
    };

    document.addEventListener('DOMContentLoaded', () => {
        document.getElementById('hcm-request-cancel')?.addEventListener('click', cancel);
        return load();
    });

    return { load: load };
})();
