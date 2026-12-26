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

    const sensitive = (summary, value, format) => {
        if (summary.sensitiveHidden || !summary.sensitive) return L().HiddenByPermission || '';
        return U.entered(format ? format(value) : value);
    };

    const draftId = () => encodeURIComponent(page.getAttribute('data-draft-id') || '');
    const state = { eTag: '', attempt: null, history: null };

    // The button is drawn by the server only for a holder of the key; it is shown only for a draft.
    const offerCancel = (requestStatus, eTag) => {
        state.eTag = eTag || '';
        show('hcm-request-actions', requestStatus === 'Draft' && !!state.eTag);
    };

    const paintStatus = (requestStatus) => {
        U.setText(page, 'requestStatus', U.requestStatusText(requestStatus));
        U.paint(page.querySelector('[data-field="requestStatus"]'), U.requestStatusClass(requestStatus));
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
            cancelButtonText: L().CancelDraftKeep
        });
        if (!asked?.isConfirmed || !usable(asked.value)) return;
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
            status = response.status;
            payload = U.parse(await response.text());
            if (!response.ok) throw new Error('cancel');
        } catch (error) {
            const text = status === 409 ? L().CancelConflict : U.errorText(status, payload);
            say('hcm-request-error', text);
            // A missing permission is not a notification.
            if (status !== 401 && status !== 403) window.showToast?.(text, 'error');
            button.disabled = false;
            return;
        }

        state.attempt = null;
        say('hcm-request-error', '');
        window.showToast?.(L().DraftCancelled, 'success');
        offerCancel('Cancelled', '');
        // Said at once: the reading that follows may fail.
        paintStatus('Cancelled');
        await load();
    };

    // The version tag of the answer is for a later command; it is not drawn.
    const render = (summary) => {
        const set = (name, value) => U.setText(page, name, value);
        set('fullName', summary.fullName || L().UnnamedDraft || '');
        paintStatus(summary.requestStatus);
        set('legalEntity', U.named(summary.legalEntity));
        set('startDate', U.entered(U.formatDate(summary.startDate)));
        set('workerType', U.coded('workerType', summary.workerType));
        set('dateOfBirth', sensitive(summary, summary.sensitive?.dateOfBirth, U.formatDate));
        set('personalEmail', sensitive(summary, summary.sensitive?.personalEmail));
        set('mobilePhone', sensitive(summary, summary.sensitive?.mobilePhone));
        set('workEmail', U.entered(summary.workEmail));
        set('organizationUnit', U.directoryName('organizationUnit', summary.organizationUnit));
        set('position', U.directoryName('position', summary.position));
        set('manager', U.managerName(summary.manager));
        set('contractType', U.coded('contractType', summary.contractType));
        set('contractEndDate', U.entered(U.formatDate(summary.contractEndDate)));
        set('workMode', U.coded('workMode', summary.workMode));
        set('owner', U.named(summary.owner));
        set('submittedAtUtc', U.entered(U.formatMoment(summary.submittedAtUtc)));
    };

    const load = async () => {
        if (!page || !U) return;
        let status = 0;
        let payload = null;
        try {
            const response = await fetch(`${api()}/summary`, { method: 'GET', headers: getAuthHeaders() });
            status = response.status;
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
        show('hcm-request-content', true);

        const historyRoot = document.querySelector('#hcm-request-history [data-history]');
        if (historyRoot) {
            // One list for the page: a second reading of the summary reads the history again into the same one.
            state.history = state.history || U.history(historyRoot, `${api()}/history`, getAuthHeaders);
            state.history.reload();
        }
    };

    document.addEventListener('DOMContentLoaded', () => {
        document.getElementById('hcm-request-cancel')?.addEventListener('click', cancel);
        return load();
    });

    return { load: load };
})();
