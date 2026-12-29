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
    const cell = (name, value, empty, leftToRight) => U.fill(`hcm-detail-${name}`, value, empty, leftToRight);
    const plain = (name, value, leftToRight) => cell(name, U.entered(value), !value, leftToRight);
    const dated = (name, value) => cell(name, U.entered(U.formatDate(value)), !value);
    const coded = (name, value) => cell(name, U.coded(name, value), !value);
    const fromService = (name, value, text) => cell(name, text, value?.state !== 'ok');
    const sensitive = (detail, name, value, format, leftToRight) => {
        const hidden = detail.sensitiveHidden || !detail.sensitive;
        cell(name, hidden ? L().HiddenByPermission || '' : U.entered(format ? format(value) : value), hidden || !value, !hidden && leftToRight);
    };

    // A number is given on approval; a request that was closed before has none.
    const number = (detail) => detail.employeeNumber || L().NumberNotGiven || '';

    const people = (manager, position) => {
        const list = page.querySelector('[data-people]');
        const note = page.querySelector('[data-people-note]');
        if (!list || !note) return;
        list.textContent = '';
        const known = manager?.state === 'ok' && !!manager.name;
        note.textContent = known ? '' : U.withoutManager(manager, position);
        note.classList.toggle('d-none', known);
        if (known) U.person(list, manager.name, L().ManagerFromPosition || '', L().Manager || '');
    };

    // A leaving, its interview, the leave and the things in hand belong to an employee at work only.
    const onlyAtWork = (status) => {
        if (status === 'Active') return;
        page.querySelectorAll('[data-active-only]').forEach((element) => element.remove());
        document.getElementById('hcm-tab-leave-button')?.closest('li')?.remove();
        document.getElementById('hcm-tab-leave')?.remove();
    };

    const render = (detail) => {
        const set = (name, value) => U.setText(page, name, value);
        set('fullName', detail.fullName || '');
        set('employeeNumber', number(detail));
        set('status', U.statusText(detail.status));
        U.paint(page.querySelector('[data-field="status"]'), U.statusClass(detail.status));

        cell('firstName', U.entered(detail.firstName), !detail.firstName);
        plain('middleName', detail.middleName);
        plain('lastName', detail.lastName);
        sensitive(detail, 'dateOfBirth', detail.sensitive?.dateOfBirth, U.formatDate);
        plain('workEmail', detail.workEmail, true);
        sensitive(detail, 'personalEmail', detail.sensitive?.personalEmail, null, true);
        sensitive(detail, 'mobilePhone', detail.sensitive?.mobilePhone, null, true);

        fromService('legalEntity', detail.legalEntity, U.named(detail.legalEntity));
        dated('startDate', detail.startDate);
        coded('workerType', detail.workerType);
        fromService('organizationUnit', detail.organizationUnit, U.named(detail.organizationUnit));
        fromService('position', detail.position, U.named(detail.position));
        fromService('manager', detail.manager, U.managerName(detail.manager));
        coded('contractType', detail.contractType);
        dated('contractEndDate', detail.contractEndDate);
        // An end belongs to a fixed term; a date that was recorded is shown whatever the contract says.
        document.getElementById('hcm-detail-contractEndDate')?.closest('.backbone-preview-field')?.parentElement
            .classList.toggle('d-none', detail.contractType !== 'fixed-term' && !detail.contractEndDate);
        coded('workMode', detail.workMode);
        dated('probationEndDate', detail.probationEndDate);
        dated('firstHireDate', detail.firstHireDate);

        cell('summaryNumber', number(detail), !detail.employeeNumber, true);
        fromService('summaryLegalEntity', detail.legalEntity, U.named(detail.legalEntity));
        fromService('summaryPosition', detail.position, U.named(detail.position));
        fromService('summaryOrganizationUnit', detail.organizationUnit, U.named(detail.organizationUnit));
        dated('summaryStartDate', detail.startDate);
        const badge = document.getElementById('hcm-detail-summaryStatus');
        if (badge) badge.textContent = U.statusText(detail.status);
        U.paint(badge, U.statusClass(detail.status));

        people(detail.manager, detail.position);
        onlyAtWork(detail.status);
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
