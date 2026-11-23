/**
 * MOD-0049-FU01 DL-2 — Business Partner register (Master Data → Business Partners), tenant-shell Golden Compact list,
 * and the Details page's own actions (deactivate / activate, the history tab).
 *
 * The register stands on the list component (DitenDataTable.createList, server mode): the factory owns the table, the
 * inline filter, Save View, the toolbar and the server wire (start / length / search / orderBy / orderDir and the
 * filters → the same-origin MVC proxy → Gateway → MDM). This file keeps only the screen's own business: renderers, the
 * row menu, the deactivate / activate dialog and the history tab.
 *
 * Same-origin MVC proxy only — no service port and no Gateway address ever appears in browser code. There is no delete
 * and no role action here: a partner is deactivated; roles are given on create (C-5).
 */
'use strict';

const BusinessPartnersList = (function () {
    const endpoint = '/MasterData/BusinessPartners/api';
    const pageRoot = '/MasterData/BusinessPartners';
    const exportUrl = endpoint + '/export';
    const REASON_MIN = 10;
    const REASON_MAX = 500;
    const STATUS_ACTIVE = 'Active';

    const tableEl = document.getElementById('dt-businesspartners');
    const register = document.getElementById('businessPartnerRegister');
    const details = document.getElementById('businessPartnerDetails');
    const L = () => window.L10n || {};
    const flag = (name) => register?.getAttribute(`data-${name}`) === 'true';
    const canCreate = flag('can-create');
    const canUpdate = flag('can-update');
    const canDeactivate = flag('can-deactivate');
    const canActivate = flag('can-activate');
    const canExport = flag('can-export');

    // The data columns in the order _DataTable.cshtml declares them (0 = control, 10 = actions). The tax number (6) is
    // shown masked and is NOT an export column (MDM's export has no tax number at all).
    const dataColumnIndexes = [1, 2, 3, 4, 5, 6, 7, 8, 9];
    const exportColumnIndexes = [1, 2, 3, 4, 5, 7, 8, 9];
    const baseOrder = [[2, 'asc']];
    let list = null;

    const getAuthHeaders = () => ({ 'X-Requested-With': 'XMLHttpRequest', Accept: 'application/json' });
    const escapeHtml = (value) => String(value ?? '').replace(/[&<>"']/g, (ch) => ({
        '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;'
    }[ch]));
    const dash = '—';
    const text = (value) => (value === null || value === undefined || value === '' ? dash : escapeHtml(value));
    const statusLabel = (value) => L()[`Status_${value}`] || L().Unknown || dash;
    const roleLabel = (value) => L()[`Role_${value}`] || L().Unknown || dash;
    const uiLanguage = () => document.documentElement.lang || undefined;
    const formatDateTime = (value) => {
        const at = value ? new Date(value) : null;
        return at && !Number.isNaN(at.getTime())
            ? new Intl.DateTimeFormat(uiLanguage(), { dateStyle: 'medium', timeStyle: 'short' }).format(at)
            : dash;
    };

    // ── refusals — MDM's code becomes this screen's sentence (diten-refusal.js); MDM's English is never shown ───────
    const refusalSentence = (json) => {
        const bridge = window.DitenRefusal;
        if (!bridge) return L().ErrorOccurred || '';
        return bridge.messages(json, window.BusinessPartnerErrorKeys, L(), 'BusinessPartners').join(' ');
    };
    const readJson = async (response) => {
        try { return await response.json(); } catch (error) { return {}; }
    };
    const readXhrPayload = (xhr) => {
        if (xhr?.responseJSON && typeof xhr.responseJSON === 'object') return xhr.responseJSON;
        try { return JSON.parse(xhr?.responseText || '{}'); } catch (error) { return {}; }
    };
    const onListError = function (xhr) {
        const status = Number(xhr?.status) || 0;
        if (status === 401) {
            if (!this?._retried) window.DtDefaults?.handleUnauthorized?.(this);
            return;
        }
        if (xhr?.statusText === 'abort') return;
        window.showToast?.(refusalSentence(readXhrPayload(xhr)), 'error');
    };

    const antiForgeryToken = () =>
        document.querySelector('#businessPartnerToken input[name="__RequestVerificationToken"]')?.value || '';

    // ── deactivate / activate — one decision, with its reason (10..500), in the Premium confirmation (MOD-0013) ────
    /** Null when the reason is acceptable, otherwise the sentence to show under the box. */
    const reasonProblem = (value) => {
        const length = String(value ?? '').trim().length;
        return length < REASON_MIN || length > REASON_MAX ? (L().ReasonLength || L().ErrorOccurred || ' ') : null;
    };

    /** The options handed to the shared confirmation for a status change. */
    const statusDialogOptions = (action) => {
        const deactivate = action === 'deactivate';
        return {
            type: 'warning',
            subtext: deactivate ? L().DeactivateSubtext : L().ActivateSubtext,
            confirmButtonText: deactivate ? L().Deactivate : L().Activate,
            cancelButtonText: L().Cancel,
            // A reason is prose: the shared confirmation's default box (a textarea) — no type is named.
            showInput: true,
            inputLabel: L().ReasonLabel,
            inputAttributes: { maxlength: REASON_MAX },
            inputRequired: true,
            inputValidationMessage: L().ReasonLength,
            inputValidator: reasonProblem,
            // BL-586 — a consequential action: its primary button answers Ctrl+Enter, never a bare Enter.
            didOpen: (popup) => {
                popup?.querySelector?.('.swal2-confirm')?.setAttribute('data-dt-primary', 'chord');
            }
        };
    };

    const sendStatusChange = async (action, id, version, reason) => {
        const response = await fetch(`${endpoint}/${encodeURIComponent(id)}/${action}`, {
            method: 'POST',
            credentials: 'same-origin',
            headers: Object.assign(getAuthHeaders(), {
                'Content-Type': 'application/json',
                RequestVerificationToken: antiForgeryToken()
            }),
            body: JSON.stringify({ reason: String(reason ?? '').trim(), expectedVersion: Number(version) })
        });
        if (response.ok) return { ok: true };
        return { ok: false, sentence: refusalSentence(await readJson(response)) };
    };

    const openStatusDialog = ({ action, id, version, onDone }) => {
        if (!id || (action !== 'deactivate' && action !== 'activate')) return;
        const title = action === 'deactivate' ? L().DeactivateTitle : L().ActivateTitle;
        window.showConfirm?.(title, async (reason) => {
            // The dialog already refused a short reason; this keeps a caller that bypassed it from sending one.
            if (reasonProblem(reason)) {
                window.showToast?.(L().ReasonLength, 'error');
                return;
            }
            try {
                const result = await sendStatusChange(action, id, version, reason);
                if (!result.ok) {
                    window.showToast?.(result.sentence, 'error');
                    return;
                }
                window.showToast?.(action === 'deactivate' ? L().Deactivated : L().Activated, 'success');
                onDone?.();
            } catch (error) {
                console.error('[BusinessPartners] Status change failed.', error);
                window.showToast?.(L().ErrorOccurred, 'error');
            }
        }, statusDialogOptions(action));
    };

    // ── the row menu — only what the controller says this reader may do; Edit only on an active partner ───────────
    // "View" opens the partner's own page (Compact: there is no quick-view panel); the list component dispatches it.
    const rowActionPresentation = {
        details: { key: 'quickView', className: 'js-quick-view', icon: 'bx bx-show' }
    };
    const detailsUrl = (id) => `${pageRoot}/Details/${encodeURIComponent(id)}`;
    const renderActions = (row) => {
        const id = escapeHtml(row?.id);
        const active = row?.status === STATUS_ACTIVE;
        const view = rowActionPresentation.details;
        const items = [`<a class="dropdown-item ${view.className}" href="${pageRoot}/Details/${id}" data-row-action="${view.key}" data-id="${id}"><i class="${view.icon} me-2"></i>${escapeHtml(L().View)}</a>`];
        if (active && canUpdate) {
            items.push(`<a class="dropdown-item" href="${pageRoot}/Edit/${id}"><i class="bx bx-edit me-2"></i>${escapeHtml(L().Edit)}</a>`);
        }
        if (active && canDeactivate) {
            items.push(`<button type="button" class="dropdown-item text-warning" data-row-action="deactivate" data-id="${id}"><i class="bx bx-block me-2"></i>${escapeHtml(L().Deactivate)}</button>`);
        }
        if (!active && canActivate) {
            items.push(`<button type="button" class="dropdown-item text-success" data-row-action="activate" data-id="${id}"><i class="bx bx-revision me-2"></i>${escapeHtml(L().Activate)}</button>`);
        }
        return `<div class="dropdown"><button type="button" class="btn btn-sm btn-icon" data-bs-toggle="dropdown" aria-label="${escapeHtml(L().Actions)}"><i class="bx bx-dots-vertical-rounded"></i></button><div class="dropdown-menu dropdown-menu-end">${items.join('')}</div></div>`;
    };
    const openDetails = ({ id }) => { if (id) window.location.href = detailsUrl(id); };

    const rowOf = (id) => {
        const rows = list?.dt?.rows?.().data?.().toArray?.() || [];
        return rows.find((row) => String(row?.id) === String(id)) || null;
    };
    const reloadList = () => list?.dt?.ajax?.reload?.(null, false);
    const changeRowStatus = (action) => ({ id, row }) => {
        const source = row || rowOf(id);
        openStatusDialog({ action, id, version: source?.version, onDone: reloadList });
    };

    // The country filter's options come from the proxy; nothing is kept in this file. A reader the proxy does not
    // answer (no create / update key) has no country filter drawn at all (_Filter.cshtml).
    const loadFilterOptions = async ({ fillSelect }) => {
        const select = document.getElementById('filterCountry');
        if (!select) return;
        try {
            const response = await fetch(`${endpoint}/countries`, { method: 'GET', credentials: 'same-origin', headers: getAuthHeaders() });
            if (!response.ok) return;
            const json = await readJson(response);
            const items = Array.isArray(json?.data) ? json.data : [];
            fillSelect(select, items
                .filter((item) => item && item.code)
                .map((item) => ({ value: item.code, text: `${item.code} — ${item.name || item.code}` })), { showAllText: L().ShowAll || '' });
        } catch (error) {
            console.warn('[BusinessPartners] The country filter could not be filled.', error);
        }
    };

    const filterFields = () => [
        { id: 'filterRole', key: 'role', kind: 'single' },
        { id: 'filterStatus', key: 'status', kind: 'single' },
        { id: 'filterCountry', key: 'countryCode', kind: 'single' }
    ].filter((field) => document.getElementById(field.id));

    // The createList options of the register — one place, so the wire and the saved-view keys are measurable.
    const buildListOptions = () => ({
        tableEl,
        dataMode: 'server',
        ajax: { url: endpoint, type: 'GET', headers: getAuthHeaders(), error: onListError },
        // BL-452 — THE FILE IS THE SCREEN: CSV / Excel ask the server for every matching row. Without the export key the
        // toolbar draws no file entry (exportPermitted) and the proxy answers 403.
        export: { mode: 'server', url: exportUrl, fileName: 'business-partners' },
        actions: { onRowAction: { quickView: openDetails, deactivate: changeRowStatus('deactivate'), activate: changeRowStatus('activate') } },
        toolbar: {
            addNewText: canCreate ? L().AddNew : '',
            addNewAttr: { href: `${pageRoot}/Create` },
            onAddNew: () => { window.location.href = `${pageRoot}/Create`; },
            exportColumns: exportColumnIndexes,
            colvisColumns: dataColumnIndexes,
            exportPermitted: canExport
        },
        filters: {
            hostId: 'inlineFilterHost',
            collapseId: 'inlineFilterCollapse',
            applyBtn: 'btnFilterApply',
            resetBtn: 'btnFilterReset',
            fields: filterFields(),
            loadOptions: loadFilterOptions
        },
        savedView: {
            moduleKey: 'MasterData',
            pageKey: 'BusinessPartners',
            saveViewColumnIndexes: dataColumnIndexes,
            defaultVisibleColumnIndexes: dataColumnIndexes,
            baseOrder
        },
        config: {
            pageLength: 25,
            language: { emptyTable: L().EmptyState, processing: L().Loading },
            // `data` names are MDM's own: the sortable ones are its orderBy whitelist, the export ones its column keys.
            columns: [
                { data: 'id', name: 'control' },
                { data: 'code', name: 'code' },
                { data: 'shortName', name: 'shortName' },
                { data: 'legalName', name: 'legalName' },
                { data: 'countryCode', name: 'countryCode' },
                { data: 'city', name: 'city' },
                { data: 'taxNumberMasked', name: 'taxNumberMasked' },
                { data: 'roles', name: 'roles' },
                { data: 'status', name: 'status' },
                { data: 'updatedAt', name: 'updatedAt' },
                { data: null, name: 'action' }
            ],
            columnDefs: [
                { targets: 0, className: 'control', searchable: false, orderable: false, responsivePriority: 2, render: () => '' },
                { targets: 1, render: (data, type, row) => `<a class="fw-medium text-heading" href="${pageRoot}/Details/${escapeHtml(row?.id)}">${text(data)}</a>` },
                { targets: [2, 3], render: (data) => text(data) },
                { targets: [4, 5], orderable: false, render: (data) => text(data) },
                // Masked for everyone in the list (Q-4): the value MDM sends is already the mask.
                { targets: 6, orderable: false, render: (data) => (data ? `<span dir="ltr" title="${escapeHtml(L().MaskedBadge)}">${escapeHtml(data)}</span>` : dash) },
                { targets: 7, orderable: false, render: (data) => (Array.isArray(data) ? data : []).map((role) => `<span class="badge bg-label-info me-1">${escapeHtml(roleLabel(role))}</span>`).join('') || dash },
                { targets: 8, render: (data) => `<span class="badge bg-label-${data === STATUS_ACTIVE ? 'success' : 'secondary'}">${escapeHtml(statusLabel(data))}</span>` },
                { targets: 9, render: (data) => escapeHtml(formatDateTime(data)) },
                {
                    targets: -1,
                    searchable: false,
                    orderable: false,
                    className: 'cell-fit all text-end pe-3',
                    render: (data, type, row) => renderActions(row)
                }
            ]
        }
    });

    // ── Details page ──────────────────────────────────────────────────────────────────────────────────────────────
    // MOD-0049-FU01 FIX-03 (Beste 2026-11-23) — History is the Work Center "Activity" timeline (WorkCenterNext/Details): the
    // shared `.wcn-audit` list (a dot per entry and the line between them come from backbone-custom.css), each entry a person —
    // avatar, name — then what happened, the changed fields, the reason and a relative time. There is no comment box: a
    // business partner has no comments. History names fields and shows only the values the trail may hold.
    const FIELD_LABELS = {
        Code: 'Code', LegalName: 'LegalName', ShortName: 'ShortName', TaxNumber: 'TaxNumber', Contacts: 'Contacts',
        Roles: 'Roles', Role: 'Roles', Status: 'Status', CountryCode: 'CountryCode', City: 'City',
        'Address.CountryCode': 'CountryCode', 'Address.City': 'City', 'Address.District': 'District',
        'Address.AddressLine': 'AddressLine', 'Address.PostalCode': 'PostalCode'
    };
    const fieldLabel = (name) => L()[FIELD_LABELS[name]] || L().Unknown || dash;
    const historyValue = (key, value) => {
        if (value === null || value === undefined || value === '') return dash;
        if (key === 'Status') return statusLabel(value);
        if (key === 'Role') return String(value).split(',').map((role) => roleLabel(role.trim())).join(', ');
        return String(value);
    };
    const GUID = /^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i;
    // An actor that is only an id is not shown (no id is ever drawn on the screen): it is the unknown person.
    const actorName = (actor) => (actor && !GUID.test(String(actor).trim()) ? String(actor).trim() : '');
    const initials = (name) => String(name).split(/\s+/).filter(Boolean).slice(0, 2)
        .map((part) => Array.from(part)[0]).join('').toLocaleUpperCase(uiLanguage());

    /** "3 hours ago" in the interface language (Intl, no words of our own); the exact time is the tooltip. */
    const RELATIVE_STEPS = [['second', 60], ['minute', 60], ['hour', 24], ['day', 30], ['month', 12], ['year', Infinity]];
    const relativeTime = (value, now = Date.now()) => {
        const at = value ? new Date(value) : null;
        if (!at || Number.isNaN(at.getTime())) return dash;
        if (typeof Intl.RelativeTimeFormat !== 'function') return formatDateTime(value);
        let amount = (at.getTime() - now) / 1000;
        for (const [unit, size] of RELATIVE_STEPS) {
            if (Math.abs(amount) < size) {
                return new Intl.RelativeTimeFormat(uiLanguage(), { numeric: 'auto' }).format(Math.round(amount), unit);
            }
            amount /= size;
        }
        return formatDateTime(value);
    };

    const historyEntry = (entry, now) => {
        const before = entry?.valuesBefore || {};
        const after = entry?.valuesAfter || {};
        const keys = Object.keys(after).concat(Object.keys(before).filter((key) => !(key in after)));
        const changes = keys.map((key) => {
            const from = key in before ? `${escapeHtml(historyValue(key, before[key]))} → ` : '';
            return `<span class="wcn-audit-line d-block" data-bp-history-change><span class="fw-medium">${escapeHtml(fieldLabel(key))}:</span> ${from}${escapeHtml(historyValue(key, after[key]))}</span>`;
        });
        if (!changes.length) {
            const fields = (Array.isArray(entry?.changedFields) ? entry.changedFields : []).map(fieldLabel);
            const unique = fields.filter((name, index) => fields.indexOf(name) === index);
            if (unique.length) changes.push(`<span class="wcn-audit-line d-block" data-bp-history-change>${escapeHtml(unique.join(', '))}</span>`);
        }
        // WEB-ACTOR-NAME-01 (Beste 2026-11-23): the name the Web's history door read for the actor's id (actorName), else the
        // actor when it is already a name; an id that could not be named stays the unknown person
        const name = actorName(entry?.actorName) || actorName(entry?.actor);
        const avatar = name
            ? `<span class="diten-opt-avatar wcn-audit-avatar" aria-hidden="true">${escapeHtml(initials(name))}</span>`
            : '<span class="diten-opt-avatar diten-opt-avatar--glyph wcn-audit-avatar" aria-hidden="true"><i class="bx bx-user"></i></span>';
        const reason = String(entry?.reason ?? '').trim()
            ? `<span class="wcn-audit-reason" data-bp-history-reason>${escapeHtml(L().HistoryReason)}: ${escapeHtml(String(entry.reason).trim())}</span>`
            : '';
        const at = entry?.occurredAt;
        return `<li class="wcn-audit-item" data-bp-history-entry>
            ${avatar}
            <div class="wcn-audit-body">
                <span class="wcn-audit-author">${escapeHtml(name || L().HistoryActorUnknown || dash)}</span>
                <span class="wcn-audit-text">${escapeHtml(L()[`Event_${entry?.eventType}`] || L().Unknown || dash)}</span>
                ${changes.join('')}
                ${reason}
                <span class="wcn-audit-meta"><time datetime="${escapeHtml(at || '')}" title="${escapeHtml(formatDateTime(at))}">${escapeHtml(relativeTime(at, now))}</time></span>
            </div>
        </li>`;
    };

    let historyLoaded = false;
    const loadHistory = async () => {
        const list = document.getElementById('bpHistoryTimeline');
        const status = document.getElementById('bpHistoryStatus');
        const errorHost = document.getElementById('bpHistoryError');
        const count = document.getElementById('bpHistoryCount');
        const id = details?.getAttribute('data-id');
        if (!list || !id || historyLoaded) return;
        historyLoaded = true;
        const say = (sentence) => {
            if (!status) return;
            status.textContent = sentence || '';
            status.classList.toggle('d-none', !sentence);
        };
        const fail = (sentence) => {
            historyLoaded = false;
            list.innerHTML = '';
            say('');
            if (errorHost) { errorHost.textContent = sentence || L().HistoryLoadFailed || ''; errorHost.classList.remove('d-none'); }
        };
        try {
            const response = await fetch(`${endpoint}/${encodeURIComponent(id)}/history`, { method: 'GET', credentials: 'same-origin', headers: getAuthHeaders() });
            const json = await readJson(response);
            if (!response.ok) { fail(refusalSentence(json)); return; }
            const entries = Array.isArray(json?.data) ? json.data : [];
            errorHost?.classList.add('d-none');
            const now = Date.now();
            list.innerHTML = entries.map((entry) => historyEntry(entry, now)).join('');
            say(entries.length ? '' : L().HistoryEmpty);
            if (count) { count.textContent = String(entries.length); count.classList.remove('d-none'); }
        } catch (error) {
            console.error('[BusinessPartners] History could not be read.', error);
            fail(L().HistoryLoadFailed);
        }
    };

    const initDetails = () => {
        // Times in the language the interface is in (the server wrote a neutral UTC text as the fallback).
        details.querySelectorAll('time[data-bp-time]').forEach((element) => {
            const value = element.getAttribute('data-bp-time');
            if (value) element.textContent = formatDateTime(value);
        });
        details.querySelectorAll('[data-status-action]').forEach((button) => {
            button.addEventListener('click', () => openStatusDialog({
                action: button.getAttribute('data-status-action'),
                id: details.getAttribute('data-id'),
                version: details.getAttribute('data-version'),
                onDone: () => window.location.reload()
            }));
        });
        document.getElementById('bpTabHistoryButton')?.addEventListener('shown.bs.tab', loadHistory);
    };

    const init = async () => {
        if (details) initDetails();
        if (!tableEl || !window.DitenDataTable?.createList) return;
        list = await window.DitenDataTable.createList(buildListOptions());
    };

    return { init, buildListOptions, renderActions, statusDialogOptions, reasonProblem, openStatusDialog, refusalSentence, historyEntry, relativeTime };
})();

document.addEventListener('DOMContentLoaded', () => { BusinessPartnersList.init(); });
