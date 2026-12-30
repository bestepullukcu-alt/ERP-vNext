/**
 * MOD-0251 Employee profile (read only): /HCM/Employees/Details/{id}
 */
'use strict';

window.HcmEmployeeDetail = (function () {
    const page = document.getElementById('hcm-employee-detail-page');
    const U = window.HcmEmployeeUi;
    const L = () => window.L10n || {};
    const getAuthHeaders = () => window.DitenDataTable?.getAuthHeaders?.() || {};
    const api = () => `/HCM/Employees/api/${encodeURIComponent(page.getAttribute('data-employee-id') || '')}`;
    const show = (id, visible) => document.getElementById(id)?.classList.toggle('d-none', !visible);

    const fail = (message) => {
        const box = document.getElementById('hcm-detail-error');
        if (box) box.textContent = message;
        show('hcm-detail-error', true);
        show('hcm-detail-loading', false);
        show('hcm-detail-content', false);
    };

    // Not entered, hidden by permission and unreadable are three different things; the last one fails the whole read.
    const sensitive = (detail, value, format) => {
        if (detail.sensitiveHidden || !detail.sensitive) return L().HiddenByPermission || '';
        return U.entered(format ? format(value) : value);
    };

    const render = (detail) => {
        const set = (name, value) => U.setText(page, name, value);
        set('fullName', detail.fullName || '');
        set('employeeNumber', detail.employeeNumber || '');
        set('status', U.statusText(detail.status));
        U.paint(page.querySelector('[data-field="status"]'), U.statusClass(detail.status));
        set('legalEntity', U.named(detail.legalEntity));
        set('startDate', U.entered(U.formatDate(detail.startDate)));
        set('workerType', U.coded('workerType', detail.workerType));
        set('firstName', U.entered(detail.firstName));
        set('middleName', U.entered(detail.middleName));
        set('lastName', U.entered(detail.lastName));
        set('dateOfBirth', sensitive(detail, detail.sensitive?.dateOfBirth, U.formatDate));
        set('workEmail', U.entered(detail.workEmail));
        set('organizationUnit', U.directoryName('organizationUnit', detail.organizationUnit));
        set('position', U.directoryName('position', detail.position));
        set('manager', U.managerName(detail.manager));
        set('contractType', U.coded('contractType', detail.contractType));
        set('contractEndDate', U.entered(U.formatDate(detail.contractEndDate)));
        set('workMode', U.coded('workMode', detail.workMode));
        set('probationEndDate', U.entered(U.formatDate(detail.probationEndDate)));
        set('firstHireDate', U.entered(U.formatDate(detail.firstHireDate)));
        set('personalEmail', sensitive(detail, detail.sensitive?.personalEmail));
        set('mobilePhone', sensitive(detail, detail.sensitive?.mobilePhone));
    };

    const load = async () => {
        if (!page || !U) return;
        let status = 0;
        let payload = null;
        try {
            const response = await fetch(api(), { method: 'GET', headers: getAuthHeaders() });
            status = response.status;
            payload = U.parse(await response.text());
            if (!response.ok || !payload?.data) throw new Error('profile');
        } catch (error) {
            fail(U.errorText(status, payload));
            return;
        }

        render(payload.data);
        show('hcm-detail-loading', false);
        show('hcm-detail-content', true);

        const historyRoot = document.querySelector('#hcm-tab-history [data-history]');
        if (historyRoot) U.history(historyRoot, `${api()}/history`, getAuthHeaders).load();
    };

    document.addEventListener('DOMContentLoaded', load);

    return { load: load };
})();
