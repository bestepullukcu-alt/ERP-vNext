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

    // The version tag of the answer is for a later command; it is not drawn.
    const render = (summary) => {
        const set = (name, value) => U.setText(page, name, value);
        set('fullName', summary.fullName || L().UnnamedDraft || '');
        set('requestStatus', U.requestStatusText(summary.requestStatus));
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
            return;
        }

        render(payload.data);
        show('hcm-request-loading', false);
        show('hcm-request-content', true);

        const historyRoot = document.querySelector('#hcm-request-history [data-history]');
        if (historyRoot) U.history(historyRoot, `${api()}/history`, getAuthHeaders).load();
    };

    document.addEventListener('DOMContentLoaded', load);

    return { load: load };
})();
