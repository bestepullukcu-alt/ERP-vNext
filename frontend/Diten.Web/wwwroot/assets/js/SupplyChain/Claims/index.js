'use strict';

/**
 * MOD-0187 Claims — tenant list page (pack §32, golden-reference slim, bounded DataTables v2 profile).
 * Built by R-4c from the September draft v4 (mvp6-claims-ui-draft-04), held against MODULE-RECIPE.md.
 *
 * Bound operations only (pack §32.3): queryClaims (list/filter/reload), createClaim (create offcanvas),
 * transitionClaim (row action) and the Shipment resolve projection. Every request goes to the same-origin adapter
 * /SupplyChain/Claims/api*; the browser never calls the Gateway, never holds a token and never sends tenant/LE scope.
 *
 * Out of scope and absent on purpose: checkbox and bulk (CU-SCR-01), edit and delete (CU-SCR-02), import and export (CU-SCR-03),
 * server paging/search/sort (CU-SCR-04), multi-select status (CU-SCR-05), by-ID claim GET and Details page (§32.3).
 *
 * Payload rule (pack §32.6/§32.8): values are sent exactly as typed — no trim, no uppercase, no number conversion.
 * WP-0187-BRD-01 (CCC-4, CCC-8): reason and currency are chosen from Reference Data lists (api/create-options); the option
 * value is the code itself, so the body still carries the chosen code as the frozen reasonCode / currency string.
 * One pending request per intent. An intent is one opened create form or transition panel, not one payload (Q403,
 * MODULE-RECIPE 3.1): the Idempotency-Key is minted when the form or panel opens and kept across edits, failures and
 * retries until it closes. An edited retry after a lost response therefore answers 409 IDEMPOTENCY_KEY_REUSED instead of
 * creating a second claim, and the form stops there (R-4c; the September draft re-minted the key per payload).
 */
const ClaimsList = (function () {
    const endpoint = '/SupplyChain/Claims/api';
    const tableEl = document.querySelector('.datatables-claims');
    const personalizationClient = window.personalizationClient;
    // ASSUMPTION A6: module/page codes of the §33 manifest; the integration owner confirms the personalization codes.
    const personalizationContext = { moduleKey: 'claims-management', pageKey: 'CLAIMS' };
    const filterCollapseId = 'inlineFilterCollapse';
    const colvisColumns = [1, 2, 3, 4, 5];
    const totalColumnCount = 7;
    const baseOrder = [[1, 'desc']];
    const UUID_PATTERN = /^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}$/;

    // ClaimLifecycle.cs:4-7 (display only; the backend decides).
    const TRANSITIONS = Object.freeze({
        Open: ['Investigating', 'Withdrawn'],
        Investigating: ['Approved', 'Rejected'],
        Approved: ['Settled'],
        Rejected: ['Closed'],
        Settled: ['Closed'],
        Closed: [],
        Withdrawn: []
    });
    // ClaimModels.cs:45 target map, expressed as the page permission flags (each also needs shipments.read).
    const TARGET_PERMISSION = Object.freeze({
        Investigating: 'canInvestigate', Withdrawn: 'canInvestigate',
        Approved: 'canDecide', Rejected: 'canDecide', Closed: 'canDecide',
        Settled: 'canSettle'
    });
    const TARGET_ACTION_KEY = Object.freeze({
        Investigating: 'ActionInvestigate', Withdrawn: 'ActionWithdraw', Approved: 'ActionApprove',
        Rejected: 'ActionReject', Settled: 'ActionSettle', Closed: 'ActionClose'
    });
    const DANGEROUS_TARGETS = new Set(['Withdrawn', 'Rejected']);
    const CLAIM_STATUS_KEY = Object.freeze({
        Open: 'StatusOpen', Investigating: 'StatusInvestigating', Approved: 'StatusApproved', Rejected: 'StatusRejected',
        Settled: 'StatusSettled', Closed: 'StatusClosed', Withdrawn: 'StatusWithdrawn'
    });
    const CLAIM_STATUS_CSS = Object.freeze({
        Open: 'info', Investigating: 'warning', Approved: 'success', Rejected: 'danger',
        Settled: 'primary', Closed: 'dark', Withdrawn: 'secondary'
    });
    const SHIPMENT_STATUS_KEY = Object.freeze({
        Draft: 'ShipmentStatusDraft', Planned: 'ShipmentStatusPlanned', Dispatched: 'ShipmentStatusDispatched',
        InTransit: 'ShipmentStatusInTransit', Delivered: 'ShipmentStatusDelivered', Exception: 'ShipmentStatusException',
        Closed: 'ShipmentStatusClosed', Cancelled: 'ShipmentStatusCancelled'
    });
    // ClaimLifecycle.cs:10 (display note + disabled submit; server 422 CLAIM_SHIPMENT_INELIGIBLE stays authoritative).
    const ELIGIBLE_SHIPMENT_STATUSES = new Set(['Dispatched', 'InTransit', 'Delivered', 'Exception', 'Closed']);
    // Annex D187-05 — all 18 codes, localized (pack §32.8/§32.9).
    const ERROR_KEY = Object.freeze({
        INVALID_REQUEST: 'ErrInvalidRequest',
        UNAUTHENTICATED: 'ErrUnauthenticated',
        FORBIDDEN: 'ErrForbidden',
        CLAIM_NOT_FOUND: 'ErrClaimNotFound',
        UNSUPPORTED_MEDIA_TYPE: 'ErrUnsupportedMediaType',
        CLAIM_SHIPMENT_INELIGIBLE: 'ErrClaimShipmentIneligible',
        CLAIM_CARRIER_MISMATCH: 'ErrClaimCarrierMismatch',
        CLAIM_AMOUNT_INVALID: 'ErrClaimAmountInvalid',
        CLAIM_APPROVAL_AMOUNT_INVALID: 'ErrClaimApprovalAmountInvalid',
        CLAIM_APPROVED_AMOUNT_NOT_ALLOWED: 'ErrClaimApprovedAmountNotAllowed',
        INVALID_CLAIM_TRANSITION: 'ErrInvalidClaimTransition',
        CLAIM_CORRELATION_MISMATCH: 'ErrClaimCorrelationMismatch',
        IDEMPOTENCY_KEY_REUSED: 'ErrIdempotencyKeyReused',
        CLAIM_REFERENCE_INVALID: 'ErrClaimReferenceInvalid',
        CLAIM_REFERENCE_INCOMPLETE: 'ErrClaimReferenceIncomplete',
        CLAIM_REFERENCE_UNAVAILABLE: 'ErrClaimReferenceUnavailable',
        CLAIM_STORAGE_UNAVAILABLE: 'ErrClaimStorageUnavailable',
        INTERNAL_ERROR: 'ErrInternalError'
    });
    // Status → code when an envelope carries no known code (never raw text on screen).
    const STATUS_FALLBACK_CODE = Object.freeze({
        400: 'INVALID_REQUEST', 401: 'UNAUTHENTICATED', 403: 'FORBIDDEN', 404: 'CLAIM_NOT_FOUND',
        415: 'UNSUPPORTED_MEDIA_TYPE', 422: 'INVALID_REQUEST', 409: 'INVALID_REQUEST',
        502: 'CLAIM_REFERENCE_INVALID', 503: 'CLAIM_STORAGE_UNAVAILABLE'
    });

    let L = window.L10n || {};
    let dt = null;
    let loadedOnce = false;
    let listState = 'skeleton';
    let saveViewArmed = false;
    let defaultViewRecord = null;
    let defaultViewState = null;
    let appliedFilters = { status: '', shipmentId: '' };
    // R-2 (SHIPMENT-BUNDLE 3.2.0): a REQUIRED scope on every call, not an optional filter — the service accepts
    // exactly one company per call, so there is no 'all companies' answer to ask for. The page sends it as a
    // query value; turning it into the downstream scope header is the adapter's job, never the browser's.
    let legalEntities = [];
    let legalEntityScope = '';
    const rowsById = new Map();
    const permissions = readPermissions();

    // Create intent and resolve state.
    let createIntent = null;           // { key, blocked, blockedFailure } — minted when the form opens
    let createPending = false;
    let resolveSequence = 0;
    let resolvedShipment = null;       // { shipmentId (the picked option value), shipmentNumber, status, carrierId }
    let appliedShipmentText = '';      // the filter picker's chosen row text, shown again when the filter is restored

    // Transition intent and state.
    let transitionContext = null;      // { claimId, shipmentId, claimNumber, fromStatus }
    let transitionIntent = null;       // { claimId, key, blocked, blockedFailure } — minted when the panel opens
    let transitionPending = false;

    // ─── Basics ──────────────────────────────────────────────────────────────
    function readPermissions() {
        const island = document.getElementById('claims-permissions');
        const fallback = { canCreate: false, canInvestigate: false, canDecide: false, canSettle: false };
        if (!island) return fallback;
        try {
            const parsed = JSON.parse(island.textContent || '{}');
            return {
                canCreate: parsed.canCreate === true,
                canInvestigate: parsed.canInvestigate === true,
                canDecide: parsed.canDecide === true,
                canSettle: parsed.canSettle === true
            };
        } catch (error) {
            console.error('[Claims] Permission payload could not be parsed.', error);
            return fallback;
        }
    }

    const syncL10n = () => {
        const current = window.L10n;
        if (current && typeof current === 'object' && Object.keys(current).length) L = current;
    };
    const t = (key) => L[key] || '';
    const uuid = () => crypto.randomUUID();
    const newIntent = (extra) => Object.assign({ key: uuid(), blocked: false, blockedFailure: null }, extra);
    const escapeHtml = (value) => String(value ?? '').replaceAll('&', '&amp;').replaceAll('<', '&lt;')
        .replaceAll('>', '&gt;').replaceAll('"', '&quot;').replaceAll("'", '&#039;');
    const isText = (value) => typeof value === 'string';
    const ltr = (value, extraClass = '') =>
        `<bdi dir="ltr"${extraClass ? ` class="${extraClass}"` : ''}>${escapeHtml(value)}</bdi>`;
    const notProvided = () => `<span class="text-muted">${escapeHtml(t('NotProvided'))}</span>`;
    const antiForgeryToken = () =>
        document.querySelector('input[name="__RequestVerificationToken"]')?.value || '';
    const traceHeaders = () => ({ 'X-Requested-With': 'XMLHttpRequest', 'X-Correlation-Id': uuid() });
    const mutationHeaders = (key) => Object.assign(traceHeaders(), {
        'Content-Type': 'application/json',
        'Idempotency-Key': key,
        'RequestVerificationToken': antiForgeryToken()
    });
    const claimStatusLabel = (status) => (isText(status) && CLAIM_STATUS_KEY[status] ? t(CLAIM_STATUS_KEY[status]) : '');
    const shipmentStatusLabel = (status) =>
        (isText(status) && SHIPMENT_STATUS_KEY[status] ? t(SHIPMENT_STATUS_KEY[status]) : t('NotProvided'));
    const targetLabel = (target) => (target === 'Settled' ? t('TargetSettledLabel') : claimStatusLabel(target));
    const offcanvas = (id) => {
        const el = document.getElementById(id);
        return el ? bootstrap.Offcanvas.getOrCreateInstance(el) : null;
    };

    // Q64d-D2: the transition surface is opened from a row dropdown item, so keyboard focus stayed outside it and Escape
    // (bound on the offcanvas element) did nothing. Focus its first field at once and again when Bootstrap's focus trap
    // settles on the container after the slide-in.
    const focusTransitionField = () => document.getElementById('transitionTarget')?.focus({ preventScroll: true });

    // Q64d-D4: after the create surface closes, keyboard focus returns to the control that opened it.
    let createOpener = null;
    const restoreCreateOpener = () => {
        const target = createOpener && createOpener.isConnected ? createOpener : document.querySelector('.add-new');
        createOpener = null;
        target?.focus({ preventScroll: true });
    };

    // Q122-D5 (CU-25): Save is disabled while a create request is pending, so the focused button drops focus to BODY and
    // Escape (bound on the offcanvas element) does nothing after a rejected submit. While the surface is still open and not
    // hiding, bring focus back inside it: the first invalid field, else Save once it is enabled again, else the shipment
    // picker (WP-0187-PICK-01: its visible Select2 box; the select itself is hidden behind it).
    const shipmentFocusTarget = () => {
        const select = document.getElementById('claimShipmentId');
        return select?.nextElementSibling?.querySelector?.('.select2-selection') || select;
    };
    const restoreCreateFocus = () => {
        const surface = document.getElementById('offcanvasCreateEdit');
        if (!surface || !surface.classList.contains('show') || surface.classList.contains('hiding')) return;
        if (surface.contains(document.activeElement)) return;
        const invalid = surface.querySelector('[aria-invalid="true"]:not([disabled]), .is-invalid:not([disabled])');
        const save = document.getElementById('btnSaveClaim');
        const target = invalid || (save && !save.disabled ? save : shipmentFocusTarget());
        target?.focus({ preventScroll: true });
    };

    // Exact decimal text → lexical sort key (ordering only; the displayed/sent text is never converted).
    const amountSortKey = (value) => {
        if (!isText(value)) return '';
        const match = /^(\d+)(?:\.(\d+))?$/.exec(value);
        if (!match) return `~${value}`;
        return `${match[1].replace(/^0+(?=\d)/, '').padStart(160, '0')}.${(match[2] || '').padEnd(80, '0')}`;
    };

    // Local "now" with explicit offset, e.g. 2026-09-26T16:40:12+03:00 (G-DATETIME: plain text input for now).
    const nowWithOffset = () => {
        const d = new Date();
        const pad = (n) => String(n).padStart(2, '0');
        const offset = -d.getTimezoneOffset();
        const sign = offset >= 0 ? '+' : '-';
        const abs = Math.abs(offset);
        return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}T${pad(d.getHours())}:`
            + `${pad(d.getMinutes())}:${pad(d.getSeconds())}${sign}${pad(Math.floor(abs / 60))}:${pad(abs % 60)}`;
    };

    // ─── Failure envelope → localized message + support reference ────────────
    const readFailure = async (response) => {
        let body = null;
        try { body = await response.json(); } catch (_) { body = null; }
        const envelopeCode = isText(body?.error?.code) ? body.error.code : '';
        const code = ERROR_KEY[envelopeCode] ? envelopeCode
            : (STATUS_FALLBACK_CODE[response.status] || (response.status >= 500 ? 'INTERNAL_ERROR' : 'INVALID_REQUEST'));
        const headerReference = response.headers.get('X-Correlation-Id');
        const reference = isText(body?.error?.correlationId) ? body.error.correlationId : (headerReference || '');
        return { status: response.status, code, reference };
    };
    const networkFailure = (code) => ({ status: 0, code, reference: '' });
    const failureText = (failure) => t(ERROR_KEY[failure.code] || 'ErrInternalError');
    const retryable = (failure) => failure.status === 0 || failure.status === 500 || failure.status === 503;

    // Toast/confirm text is resx text plus values that are shape-checked first (UUID reference, decimal amount), so it
    // is safe whether the shared wrapper renders text or HTML (README NOT-VERIFIED N7).
    const safeReference = (value) => (isText(value) && UUID_PATTERN.test(value) ? value : '');
    const safeDecimal = (value) => (isText(value) && /^-?\d+(\.\d+)?$/.test(value) ? value : '');
    const toastFailure = (failure) => {
        const ref = safeReference(failure.reference);
        const reference = ref ? ` ${t('SupportReference')}: ${ref}` : '';
        window.showToast?.(`${failureText(failure)}${reference}`, failure.status >= 500 || failure.status === 0 ? 'error' : 'warning');
    };

    const showAlert = (alertId, failureOrText) => {
        const alert = document.getElementById(alertId);
        if (!alert) return;
        alert.replaceChildren();
        const message = document.createElement('div');
        message.textContent = typeof failureOrText === 'string' ? failureOrText : failureText(failureOrText);
        alert.appendChild(message);
        if (typeof failureOrText !== 'string' && failureOrText.reference) {
            const reference = document.createElement('div');
            reference.className = 'small mt-1';
            const label = document.createElement('span');
            label.textContent = `${t('SupportReference')}: `;
            const value = document.createElement('bdi');
            value.dir = 'ltr';
            value.className = 'font-monospace';
            value.textContent = failureOrText.reference;
            const copy = document.createElement('button');
            copy.type = 'button';
            copy.className = 'btn btn-sm btn-icon btn-text-secondary js-copy-value';
            copy.dataset.copyValue = failureOrText.reference;
            copy.setAttribute('aria-label', t('Copy'));
            copy.innerHTML = '<i class="bx bx-copy" aria-hidden="true"></i>';
            reference.append(label, value, copy);
            alert.appendChild(reference);
        }
        alert.classList.remove('d-none');
    };
    const hideAlert = (alertId) => {
        const alert = document.getElementById(alertId);
        if (!alert) return;
        alert.replaceChildren();
        alert.classList.add('d-none');
    };

    const handleUnauthorized = () => { window.DtDefaults?.handleUnauthorized?.(); };
    const withScope = (url, scope) => {
        const value = scope || legalEntityScope;
        if (!value) return url;
        return `${url}${url.includes('?') ? '&' : '?'}legalEntityId=${encodeURIComponent(value)}`;
    };
    // The create panel's own select scopes a create and its shipment lookup, not the list scope, or the
    // panel's required changeable field would be decorative.
    const formScope = () => String(document.getElementById('formLegalEntity')?.value || legalEntityScope || '');
    const fillLegalEntitySelect = (element, selected) => {
        if (!element) return;
        element.innerHTML = '';
        legalEntities.forEach((item) => {
            const option = document.createElement('option');
            option.value = item.id;
            option.textContent = item.name;
            if (item.id === selected) option.selected = true;
            element.appendChild(option);
        });
    };
    // ─── WP-0187-PICK-01 shipment pickers (Select2 through this module's api/eligible-shipments; no GUID as text) ───
    // Same shape as the MOD-0186 Returns picker. A row shows number · customer · status · date; the search matches the
    // shipment number or source document only. The create picker searches in the panel's company (formScope), the filter
    // picker with any=true in the company chosen in the filter now (filterScope) — WP-0187-BRD-01 §2.8 B-1 (CCC-108): not
    // the last applied one, which made a changed-but-not-applied filter company search the old company.
    const customerText = (cell) => {
        switch (cell?.state) {
            case 'resolved': return [cell.code, cell.name].filter((x) => isText(x) && x.trim()).join(' · ') || t('NameUnavailable');
            case 'oldRecord': return t('OldRecord');
            case 'notFound': return t('NameNotFound');
            default: return t('NameUnavailable');
        }
    };
    const getJson = async (url) => {
        const response = await fetch(url, { credentials: 'same-origin', headers: traceHeaders() });
        if (response.status === 401) { handleUnauthorized(); throw new Error('unauthorized'); }
        if (!response.ok) throw new Error(`picker ${response.status}`);
        return response.json();
    };
    // Select2 drops the answer of a superseded search, so a stale response never fills a changed field.
    const picker = (element, url, rows) => {
        if (!element || !window.jQuery?.fn?.select2) return;
        const $el = window.jQuery(element);
        if ($el.hasClass('select2-hidden-accessible')) $el.select2('destroy');
        $el.select2({
            width: '100%', placeholder: element.dataset.placeholder || '', allowClear: true,
            dropdownParent: window.jQuery(element.closest('.offcanvas') || document.body),
            language: { searching: () => t('PickerSearching'), noResults: () => t('PickerNoResults'), errorLoading: () => t('PickerUnavailable') },
            ajax: {
                delay: 250,
                transport: (params, success, failure) => {
                    const target = url(params.data || {});
                    if (!target) { success({ items: [] }); return { abort() { } }; }
                    let cancelled = false;
                    getJson(target).then((data) => { if (!cancelled) success(data); }).catch(() => { if (!cancelled) failure(); });
                    return { abort() { cancelled = true; } };
                },
                processResults: (data) => ({ results: rows(data), pagination: { more: Boolean(data?.hasMore) } })
            }
        });
    };
    const setOption = (element, id, text) => {
        if (!element) return;
        element.replaceChildren();
        element.value = '';
        if (isText(id) && id) {
            const option = document.createElement('option');
            option.value = id; option.textContent = text || t('ShipmentId'); option.selected = true;
            element.replaceChildren(option);
        }
        if (window.jQuery) window.jQuery(element).trigger('change');
        else element.dispatchEvent(new Event('change'));
    };
    const shipmentRows = (data) => (Array.isArray(data?.items) ? data.items : []).filter((row) => isText(row?.id) && UUID_PATTERN.test(row.id))
        .map((row) => {
            const when = isText(row.date) && row.date ? new Date(row.date).toLocaleDateString(document.documentElement.lang || undefined) : '';
            const customer = row.customer === null || row.customer === undefined ? '' : customerText(row.customer);
            const status = isText(row.status) && SHIPMENT_STATUS_KEY[row.status] ? t(SHIPMENT_STATUS_KEY[row.status]) : '';
            return { id: row.id, text: [(isText(row.number) && row.number) || t('NotProvided'), customer, status, when].filter(Boolean).join(' · ') };
        });
    const filterScope = () => String(document.getElementById('filterLegalEntity')?.value || legalEntityScope || '');
    const shipmentPicker = (element, any) => picker(element, (p) => withScope(`${endpoint}/eligible-shipments?page=${p.page || 1}${any ? '&any=true' : ''}${p.term ? `&search=${encodeURIComponent(p.term)}` : ''}`,
        any ? filterScope() : formScope()), shipmentRows);

    // WP-0187-BRD-01 §2.8 G-1 (CCC-108): Escape on an open picker list closes only the list; the panel stays open and focus
    // stays on the picker. Select2 closes its list on Escape but lets the key bubble to the offcanvas, whose Escape handler
    // closed the whole panel and lost what was typed. A capture listener on the document runs first: with a tracked list
    // open it closes that list itself and stops the key. With no list open the key goes on as before (Bootstrap closes the
    // panel and focus returns to "Add claim").
    let openPickerList = null;
    const trackPickerList = (element) => {
        if (!element || !window.jQuery) return;
        window.jQuery(element).on('select2:open', () => { openPickerList = element; });
        window.jQuery(element).on('select2:close', () => { if (openPickerList === element) openPickerList = null; });
    };
    const closePickerListOnEscape = (event) => {
        if (event.key !== 'Escape' || !openPickerList) return;
        const element = openPickerList;
        openPickerList = null;
        event.stopPropagation();
        event.preventDefault();
        window.jQuery?.(element).select2?.('close');
        (element.nextElementSibling?.querySelector?.('.select2-selection') || element).focus({ preventScroll: true });
    };

    const loadLegalEntities = async () => {
        try {
            const response = await fetch('/SupplyChain/api/legal-entities',
                { credentials: 'same-origin', headers: traceHeaders() });
            if (response.status === 401) { handleUnauthorized(); return false; }
            if (!response.ok) { window.DtDefaults?.showError?.(t('LegalEntityUnavailable')); return false; }
            let payload = null;
            try { payload = await response.json(); } catch (_) { payload = null; }
            const rows = Array.isArray(payload) ? payload : (payload?.data ?? payload?.items ?? []);
            legalEntities = rows.map((row) => ({
                id: String(row.legalEntityId ?? row.LegalEntityId ?? ''),
                name: String(row.displayName ?? row.DisplayName ?? row.legalName ?? row.LegalName ?? row.code ?? '')
            })).filter((row) => row.id);
            // An empty answer is not an outage: the tenant genuinely has none.
            if (legalEntities.length === 0) { window.DtDefaults?.showError?.(t('LegalEntityNone')); return false; }
            legalEntityScope = legalEntities[0].id;
            fillLegalEntitySelect(document.getElementById('filterLegalEntity'), legalEntityScope);
            fillLegalEntitySelect(document.getElementById('formLegalEntity'), legalEntityScope);
            return true;
        } catch (error) {
            window.DtDefaults?.showError?.(t('LegalEntityUnavailable'));
            return false;
        }
    };

    // ─── List: three distinct states (skeleton / table incl. empty / error) ──
    const setListState = (state, failure) => {
        listState = state;
        const skeleton = document.getElementById('skeleton-loader');
        if (skeleton) {
            // Q64d-D1: the shared .backbone-skeleton rule is display:none, so toggling d-none alone never shows it; and the
            // shared DtDefaults drawCallback fades the skeleton out on DataTables' first draw, before any data exists
            // (Q64e rc1 timeline). Stop that fade and own the display here.
            window.jQuery?.(skeleton).stop(true);
            skeleton.style.opacity = '';
            skeleton.classList.toggle('d-none', state !== 'skeleton');
            skeleton.style.display = state === 'skeleton' ? 'block' : 'none';
        }
        document.getElementById('claims-table-host')?.classList.toggle('d-none', state !== 'table');
        const errorHost = document.getElementById('claims-error-state');
        errorHost?.classList.toggle('d-none', state !== 'error');
        if (state === 'error' && failure) {
            // MODULE-RECIPE 3.11: a failed read uses read wording. The write texts ("the outcome is not confirmed; try the
            // same request again") belong to an intent, and a list load has none (R-4c; the draft chose them by code).
            const message = document.getElementById('claims-error-message');
            if (message) message.textContent = t('ListErrorState');
            const referenceRow = document.getElementById('claims-error-reference');
            const referenceValue = document.getElementById('claims-error-reference-value');
            const referenceCopy = document.getElementById('claims-error-reference-copy');
            if (referenceRow && referenceValue) {
                referenceValue.textContent = failure.reference || '';
                referenceRow.classList.toggle('d-none', !failure.reference);
                if (referenceCopy) referenceCopy.dataset.copyValue = failure.reference || '';
            }
        }
    };

    // MODULE-RECIPE 3.6: a 403 on the list is the denied card inside the shell, never the error state or a toast.
    const showListDenied = () => {
        const surface = document.getElementById('claimsListSurface');
        const denied = document.getElementById('claimsListDenied');
        if (!surface || !denied) return;
        surface.hidden = true; surface.setAttribute('inert', ''); denied.hidden = false;
    };

    const isListEnvelope = (body) => body !== null && typeof body === 'object' && Array.isArray(body.items)
        && body.items.every((item) => item !== null && typeof item === 'object' && !Array.isArray(item));

    const renderTotal = (total) => {
        const el = document.getElementById('claims-total');
        if (!el) return;
        el.textContent = `${t('TotalLabel')}: ${Number.isInteger(total) ? total : t('NotProvided')}`;
    };

    // DataTables ajax function (serverSide:false): one request per load, client paging/sort/search over the set.
    const loadClaims = async (_data, callback) => {
        const params = new URLSearchParams();
        if (appliedFilters.shipmentId !== '') params.set('shipmentId', appliedFilters.shipmentId);
        if (appliedFilters.status !== '') params.set('status', appliedFilters.status);
        if (legalEntityScope) params.set('legalEntityId', legalEntityScope);
        const url = params.toString() ? `${endpoint}?${params.toString()}` : endpoint;
        rowsById.clear();
        try {
            const response = await fetch(url, { credentials: 'same-origin', headers: traceHeaders() });
            if (!response.ok) {
                const failure = await readFailure(response);
                if (response.status === 401) handleUnauthorized();
                if (response.status === 403) { showListDenied(); callback({ data: [] }); return; }
                setListState('error', failure);
                callback({ data: [] });
                return;
            }
            let body = null;
            try { body = await response.json(); } catch (_) { body = null; }
            if (!isListEnvelope(body)) {
                // A malformed envelope is an error, never an empty list (pack §32.5).
                setListState('error', { status: response.status, code: 'INTERNAL_ERROR', reference: response.headers.get('X-Correlation-Id') || '' });
                callback({ data: [] });
                return;
            }
            body.items.forEach((item) => { if (isText(item.claimId) && item.claimId) rowsById.set(item.claimId, item); });
            loadedOnce = true;
            setListState('table');
            renderTotal(body.total);
            callback({ data: body.items });
        } catch (error) {
            console.error('[Claims] List request failed.', error);
            setListState('error', networkFailure('CLAIM_STORAGE_UNAVAILABLE'));
            callback({ data: [] });
        }
    };

    const reloadList = () => {
        if (!dt) return;
        if (!loadedOnce) setListState('skeleton');
        dt.ajax.reload(null, false);
    };

    // ─── Row rendering ───────────────────────────────────────────────────────
    const allowedTargets = (row) => {
        const targets = TRANSITIONS[row?.status] || [];
        return targets.filter((target) => permissions[TARGET_PERMISSION[target]] === true);
    };

    const renderActions = (row) => {
        if (!isText(row?.claimId) || !row.claimId) return ''; // no action without claimId (pack §32.5)
        const id = escapeHtml(row.claimId);
        const quickView = `<button type="button" class="btn btn-sm btn-icon btn-text-secondary rounded-pill js-quick-view" `
            + `data-claim-id="${id}" title="${escapeHtml(t('QuickView'))}" aria-label="${escapeHtml(t('QuickView'))}">`
            + '<i class="bx bx-show" aria-hidden="true"></i></button>';
        const targets = isText(row.shipmentId) ? allowedTargets(row) : [];
        if (!targets.length) return `<div class="d-inline-flex align-items-center gap-1">${quickView}</div>`;
        const items = targets.map((target) => `<button type="button" class="dropdown-item js-transition${DANGEROUS_TARGETS.has(target) ? ' text-danger' : ''}" `
            + `data-claim-id="${id}" data-target-status="${escapeHtml(target)}">${escapeHtml(t(TARGET_ACTION_KEY[target]))}</button>`).join('');
        return `<div class="d-inline-flex align-items-center gap-1">${quickView}`
            + '<div class="dropdown">'
            + `<button type="button" class="btn btn-sm btn-icon btn-text-secondary rounded-pill dropdown-toggle hide-arrow" data-bs-toggle="dropdown" aria-expanded="false" aria-label="${escapeHtml(t('ActionsHeader'))}">`
            + '<i class="bx bx-dots-vertical-rounded" aria-hidden="true"></i></button>'
            + `<div class="dropdown-menu dropdown-menu-end">${items}</div></div></div>`;
    };

    const renderStatus = (status, type) => {
        const label = claimStatusLabel(status);
        if (type !== 'display') return label || (isText(status) ? status : '');
        if (!label) return notProvided();
        return `<span class="badge bg-label-${CLAIM_STATUS_CSS[status] || 'secondary'}">${escapeHtml(label)}</span>`;
    };

    const renderCopyable = (value, type) => {
        if (!isText(value) || !value) return type === 'display' ? notProvided() : '';
        if (type !== 'display') return value;
        return `<span class="d-inline-flex align-items-center gap-1">${ltr(value, 'font-monospace')}`
            + `<button type="button" class="btn btn-sm btn-icon btn-text-secondary js-copy-value" data-copy-value="${escapeHtml(value)}" aria-label="${escapeHtml(t('Copy'))}">`
            + '<i class="bx bx-copy" aria-hidden="true"></i></button></span>';
    };

    // ─── QuickView (row summary only; no request, no Edit) ───────────────────
    const openQuickView = (claimId) => {
        const row = rowsById.get(claimId);
        if (!row) return;
        const setText = (id, value) => {
            const el = document.getElementById(id);
            if (el) el.textContent = isText(value) && value !== '' ? value : t('NotProvided');
        };
        setText('oc-claim-number', row.claimNumber);
        setText('oc-claim-id', row.claimId);
        setText('oc-shipment-id', row.shipmentId);
        setText('oc-claimed-amount', row.claimedAmount);
        setText('oc-currency', row.currency);
        const subtitle = document.getElementById('oc-subtitle');
        if (subtitle) subtitle.textContent = claimStatusLabel(row.status) || t('NotProvided');
        const status = document.getElementById('oc-status');
        if (status) status.innerHTML = renderStatus(row.status, 'display');
        const copy = document.getElementById('oc-claim-id-copy');
        if (copy) copy.dataset.copyValue = row.claimId;
        offcanvas('offcanvasDetailsPreview')?.show();
    };

    // ─── Create ──────────────────────────────────────────────────────────────
    const evidenceList = () => document.getElementById('claimEvidenceList');

    const addEvidenceRow = () => {
        const template = document.getElementById('claimEvidenceRowTemplate');
        const list = evidenceList();
        if (!template || !list) return;
        list.appendChild(template.content.cloneNode(true));
        const rows = list.querySelectorAll('.claim-evidence-row');
        const addedInput = rows[rows.length - 1]?.querySelector('.claim-evidence-input');
        if (addedInput) {
            addedInput.id = `claimEvidence_${uuid()}`;
            addedInput.focus();
        }
    };

    const clearResolvedShipment = () => {
        resolveSequence += 1; // any in-flight resolve becomes stale (CU-13)
        resolvedShipment = null;
        document.getElementById('claimShipmentResolved')?.classList.add('d-none');
        const number = document.getElementById('claimShipmentNumber');
        const status = document.getElementById('claimShipmentStatus');
        if (number) number.textContent = '';
        if (status) status.textContent = '';
        const link = document.getElementById('claimLinkCarrier');
        if (link) { link.checked = false; link.disabled = true; }
        document.getElementById('claimIneligibleNote')?.classList.add('d-none');
        const save = document.getElementById('btnSaveClaim');
        if (save) save.disabled = true;
    };

    // ─── WP-0187-BRD-01 (CCC-4, CCC-8, CCC-41…CCC-44): reason and currency from Reference Data ─────────────
    // Read once per page life (GET api/create-options, no company in the query); a set answered 'ok' is kept, an
    // 'unavailable' one is read again on the next open. Options are built with new Option() — BRD labels are data, never
    // markup. A list that could not be read shows its warning, stays disabled and keeps Save shut; there is no free-text
    // fallback and no list written in this script (CCC-42, D-4). Both lists must be chosen before Save opens (CCC-41).
    const REFERENCE_LISTS = Object.freeze([
        { set: 'reasons', select: 'claimReasonCode', warning: 'claimReasonCodeUnavailable', text: (item) => item.label || item.code },
        { set: 'currencies', select: 'claimCurrency', warning: 'claimCurrencyUnavailable', text: (item) => (item.label ? `${item.code} — ${item.label}` : item.code) }
    ]);
    const referenceItems = { reasons: null, currencies: null }; // null = not read yet, or unavailable on the last read
    let referenceLoad = null;

    const showReferenceList = (list, state) => {
        const select = document.getElementById(list.select);
        if (select && state === 'ok') {
            const placeholder = select.options[0] && select.options[0].value === '' ? [select.options[0]] : [];
            select.replaceChildren(...placeholder);
            referenceItems[list.set].forEach((item) => select.add(new Option(list.text(item), item.code)));
            select.value = '';
        }
        if (select) select.disabled = state !== 'ok';
        document.getElementById(list.warning)?.classList.toggle('d-none', state !== 'unavailable');
    };
    const referenceRows = (answer) => (answer?.state === 'ok' && Array.isArray(answer.items)
        ? answer.items.filter((item) => isText(item?.code) && item.code).map((item) => ({ code: item.code, label: isText(item.label) ? item.label : '' }))
        : null);
    const loadReferenceLists = async () => {
        if (referenceLoad) return referenceLoad;
        const missing = REFERENCE_LISTS.filter((list) => referenceItems[list.set] === null);
        if (missing.length === 0) return undefined;
        missing.forEach((list) => showReferenceList(list, 'loading'));
        referenceLoad = (async () => {
            let body = null;
            try {
                const response = await fetch(`${endpoint}/create-options`, { credentials: 'same-origin', headers: traceHeaders() });
                if (response.status === 401) handleUnauthorized();
                else if (response.status === 403) closeCreateAsForbidden(await readFailure(response));
                else if (response.ok) { try { body = await response.json(); } catch (_) { body = null; } }
            } catch (error) {
                console.error('[Claims] Reference lists could not be read.', error);
            }
            missing.forEach((list) => {
                referenceItems[list.set] = referenceRows(body?.[list.set]);
                showReferenceList(list, referenceItems[list.set] === null ? 'unavailable' : 'ok');
            });
            syncCreateSave();
        })();
        try { await referenceLoad; } finally { referenceLoad = null; }
        return undefined;
    };
    const referenceChosen = () => REFERENCE_LISTS.every((list) => {
        const select = document.getElementById(list.select);
        return Boolean(select && !select.disabled && select.value);
    });
    const createReady = () => Boolean(resolvedShipment && ELIGIBLE_SHIPMENT_STATUSES.has(resolvedShipment.status)) && referenceChosen();
    const syncCreateSave = () => {
        const save = document.getElementById('btnSaveClaim');
        if (save && !createPending) save.disabled = !createReady();
    };

    const openCreate = () => {
        if (!permissions.canCreate) return;
        const form = document.getElementById('formClaim');
        form?.reset();
        // reset() returns a select to its first option, since the fill marks the choice with option.selected and not
        // the selected attribute. The panel opens on the page's company (the applied filter scope), read now and not at
        // fill time, because Apply moves the scope without a reload. A scope the list does not hold keeps the reset.
        const company = document.getElementById('formLegalEntity');
        if (company && legalEntities.some((item) => item.id === legalEntityScope)) company.value = legalEntityScope;
        setOption(document.getElementById('claimShipmentId'), '', ''); // the picker then searches in that company
        const list = evidenceList();
        if (list) list.replaceChildren();
        hideAlert('formClaimAlert');
        clearResolvedShipment();
        createIntent = newIntent();
        createOpener = document.activeElement instanceof HTMLElement && document.activeElement !== document.body
            ? document.activeElement : document.querySelector('.add-new');
        offcanvas('offcanvasCreateEdit')?.show();
        void loadReferenceLists(); // form.reset() put both lists back on their empty first option
    };

    const resolveShipment = async () => {
        const input = document.getElementById('claimShipmentId');
        if (!input) return;
        hideAlert('formClaimAlert');
        clearResolvedShipment();
        const requested = input.value;
        if (!requested) return; // a cleared picker: no warning, nothing resolved, Save stays disabled
        if (!UUID_PATTERN.test(requested)) {
            // The adapter route needs a UUID segment; nothing else is checked here.
            showAlert('formClaimAlert', { status: 400, code: 'INVALID_REQUEST', reference: '' });
            return;
        }
        const sequence = resolveSequence;
        const isCurrent = () => sequence === resolveSequence && input.value === requested;
        try {
            // The shipment lookup goes through this module's own adapter, so it carries the panel's company —
            // the company the claim will be created in.
            const response = await fetch(withScope(`${endpoint}/shipments/${encodeURIComponent(requested)}`, formScope()),
                { credentials: 'same-origin', headers: traceHeaders() });
            if (!isCurrent()) return; // late response for a previous choice never populates
            if (!response.ok) {
                const failure = await readFailure(response);
                if (!isCurrent()) return;
                if (response.status === 401) { handleUnauthorized(); return; }
                if (response.status === 403) { closeCreateAsForbidden(failure); return; }
                showAlert('formClaimAlert', failure); // 404: one safe text; no shipment data kept in the DOM
                return;
            }
            let body = null;
            try { body = await response.json(); } catch (_) { body = null; }
            if (!isCurrent()) return;
            if (!body || typeof body !== 'object') {
                showAlert('formClaimAlert', { status: 502, code: 'CLAIM_REFERENCE_INVALID', reference: response.headers.get('X-Correlation-Id') || '' });
                return;
            }
            resolvedShipment = {
                shipmentId: requested,
                shipmentNumber: isText(body.shipmentNumber) ? body.shipmentNumber : '',
                status: isText(body.status) ? body.status : '',
                carrierId: isText(body.carrierId) && body.carrierId ? body.carrierId : null
            };
            const number = document.getElementById('claimShipmentNumber');
            const status = document.getElementById('claimShipmentStatus');
            if (number) number.textContent = resolvedShipment.shipmentNumber || t('NotProvided');
            if (status) status.textContent = shipmentStatusLabel(resolvedShipment.status);
            document.getElementById('claimShipmentResolved')?.classList.remove('d-none');
            const link = document.getElementById('claimLinkCarrier');
            if (link) link.disabled = resolvedShipment.carrierId === null;
            const eligible = ELIGIBLE_SHIPMENT_STATUSES.has(resolvedShipment.status);
            document.getElementById('claimIneligibleNote')?.classList.toggle('d-none', eligible);
            syncCreateSave(); // eligible shipment + a chosen reason and currency (CCC-41)
        } catch (error) {
            if (!isCurrent()) return;
            console.error('[Claims] Shipment resolve failed.', error);
            showAlert('formClaimAlert', networkFailure('CLAIM_REFERENCE_UNAVAILABLE'));
        }
    };

    const closeCreateAsForbidden = (failure) => {
        offcanvas('offcanvasCreateEdit')?.hide();
        document.querySelectorAll('.add-new').forEach((button) => { button.disabled = true; button.classList.add('disabled'); });
        toastFailure(failure);
    };

    // Body built in contract order; every value exactly as typed (CU-09, CU-11, CU-12).
    const buildCreateBody = () => {
        const body = { shipmentId: document.getElementById('claimShipmentId')?.value ?? '' };
        const link = document.getElementById('claimLinkCarrier');
        if (link?.checked && resolvedShipment?.carrierId) body.carrierId = resolvedShipment.carrierId;
        body.reasonCode = document.getElementById('claimReasonCode')?.value ?? '';
        body.claimedAmount = document.getElementById('claimClaimedAmount')?.value ?? '';
        body.currency = document.getElementById('claimCurrency')?.value ?? '';
        const evidence = Array.from(evidenceList()?.querySelectorAll('.claim-evidence-input') || []).map((input) => input.value);
        if (evidence.length) body.evidenceReferenceIds = evidence; // omitted when empty; order/duplicates/empty kept
        return JSON.stringify(body);
    };

    const submitCreate = async () => {
        if (createPending) { window.showToast?.(t('RequestPending'), 'warning'); return; }
        const input = document.getElementById('claimShipmentId');
        if (!resolvedShipment || !input || resolvedShipment.shipmentId !== input.value) return; // Save is disabled until a pick resolves
        if (!ELIGIBLE_SHIPMENT_STATUSES.has(resolvedShipment.status)) return;
        if (!referenceChosen()) return; // Save is shut until both Reference Data lists are chosen (CCC-41, CCC-42)
        hideAlert('formClaimAlert');
        const bodyText = buildCreateBody();
        if (!createIntent) createIntent = newIntent();
        if (createIntent.blocked) {
            showAlert('formClaimAlert', createIntent.blockedFailure);
            return;
        }
        const intent = createIntent;
        const save = document.getElementById('btnSaveClaim');
        createPending = true;
        if (save) save.disabled = true;
        try {
            const createdScope = formScope();
            if (!createdScope) { showAlert('formClaimAlert', { status: 400, code: 'INVALID_REQUEST', reference: '' }); return; }
            const response = await fetch(withScope(endpoint, createdScope), {
                method: 'POST', credentials: 'same-origin', headers: mutationHeaders(intent.key), body: bodyText
            });
            if (response.ok) {
                let result = null;
                try { result = await response.json(); } catch (_) { result = null; }
                createIntent = null;
                offcanvas('offcanvasCreateEdit')?.hide();
                window.showToast?.(t(result?.idempotentReplay === true ? 'ClaimCreateReplayed' : 'ClaimCreated'), 'success');
                reloadList();
                return;
            }
            const failure = await readFailure(response);
            handleCreateFailure(failure, intent);
        } catch (error) {
            console.error('[Claims] Create request failed.', error);
            // Unknown outcome: keep the same key and body for the explicit retry.
            showAlert('formClaimAlert', networkFailure('CLAIM_STORAGE_UNAVAILABLE'));
        } finally {
            createPending = false;
            if (save) save.disabled = !createReady();
            restoreCreateFocus();
        }
    };

    const handleCreateFailure = (failure, intent) => {
        switch (failure.status) {
            case 401:
                handleUnauthorized();
                return;
            case 403:
                closeCreateAsForbidden(failure);
                return;
            case 404:
                offcanvas('offcanvasCreateEdit')?.hide();
                toastFailure(failure);
                reloadList();
                return;
            case 409:
                // IDEMPOTENCY_KEY_REUSED / CLAIM_CORRELATION_MISMATCH: stop; no automatic new key.
                intent.blocked = true;
                intent.blockedFailure = failure;
                showAlert('formClaimAlert', failure);
                return;
            default:
                // 400/415/422 keep the inputs; 500/502/503 keep the outcome open. The key stays with the opened form either
                // way: only closing the form ends the intent (Q403).
                showAlert('formClaimAlert', failure);
        }
    };

    // ─── Transition ──────────────────────────────────────────────────────────
    const openTransition = (claimId, target) => {
        const row = rowsById.get(claimId);
        if (!row || !isText(row.shipmentId)) return;
        const targets = allowedTargets(row);
        if (!targets.includes(target)) return;
        transitionContext = { claimId, shipmentId: row.shipmentId, claimNumber: row.claimNumber, fromStatus: row.status };
        transitionIntent = newIntent({ claimId });
        hideAlert('formClaimTransitionAlert');
        const number = document.getElementById('transitionClaimNumber');
        if (number) number.textContent = isText(row.claimNumber) ? row.claimNumber : t('NotProvided');
        const select = document.getElementById('transitionTarget');
        if (select) {
            select.replaceChildren(...targets.map((value) => {
                const option = document.createElement('option');
                option.value = value;
                option.textContent = targetLabel(value);
                option.selected = value === target;
                return option;
            }));
        }
        const occurredAt = document.getElementById('transitionOccurredAt');
        if (occurredAt) occurredAt.value = nowWithOffset();
        ['transitionApprovedAmount', 'transitionResolutionCode', 'transitionNote'].forEach((id) => {
            const el = document.getElementById(id);
            if (el) el.value = '';
        });
        syncTransitionTarget();
        const el = document.getElementById('offcanvasClaimTransition');
        if (el) el.inert = false;
        offcanvas('offcanvasClaimTransition')?.show();
        focusTransitionField();
    };

    const syncTransitionTarget = () => {
        const target = document.getElementById('transitionTarget')?.value || '';
        document.getElementById('transitionApprovedAmountGroup')?.classList.toggle('d-none', target !== 'Approved');
        document.getElementById('transitionSettleNote')?.classList.toggle('d-none', target !== 'Settled');
    };

    // approvedAmount only for Approved; optional texts omitted when empty (ASSUMPTION A9); occurredAt exact text.
    const buildTransitionBody = () => {
        const target = document.getElementById('transitionTarget')?.value || '';
        const body = { targetStatus: target, occurredAt: document.getElementById('transitionOccurredAt')?.value ?? '' };
        const resolution = document.getElementById('transitionResolutionCode')?.value ?? '';
        if (resolution !== '') body.resolutionCode = resolution;
        if (target === 'Approved') body.approvedAmount = document.getElementById('transitionApprovedAmount')?.value ?? '';
        const note = document.getElementById('transitionNote')?.value ?? '';
        if (note !== '') body.note = note;
        return { target, bodyText: JSON.stringify(body) };
    };

    const closeTransition = () => {
        offcanvas('offcanvasClaimTransition')?.hide();
        transitionContext = null;
    };

    const requestTransition = () => {
        if (!transitionContext) return;
        if (transitionPending) { window.showToast?.(t('RequestPending'), 'warning'); return; }
        const { target } = buildTransitionBody();
        const subtext = target === 'Settled' ? `${t('ConfirmTransition')} ${t('SettledNoPaymentNote')}` : t('ConfirmTransition');
        // Shared premium wrapper only (MOD-0286 (formerly MOD-0013) _GlobalConfirmation: showConfirm(title, callback, options));
        // no native dialog and no direct SweetAlert call. Title and subtext are resx text only.
        window.showConfirm?.(targetLabel(target), () => { void submitTransition(); }, {
            subtext,
            type: DANGEROUS_TARGETS.has(target) ? 'danger' : undefined,
            confirmButtonText: t('SubmitTransition')
        });
    };

    const submitTransition = async () => {
        const context = transitionContext;
        if (!context || transitionPending) return;
        hideAlert('formClaimTransitionAlert');
        const { target, bodyText } = buildTransitionBody();
        if (!transitionIntent || transitionIntent.claimId !== context.claimId) transitionIntent = newIntent({ claimId: context.claimId });
        if (transitionIntent.blocked) {
            showAlert('formClaimTransitionAlert', transitionIntent.blockedFailure);
            return;
        }
        const intent = transitionIntent;
        const submit = document.getElementById('btnSubmitTransition');
        transitionPending = true;
        if (submit) submit.disabled = true;
        // A transition acts on a row the list is showing, so it carries the list scope.
        const url = withScope(`${endpoint}/${encodeURIComponent(context.claimId)}/transition?shipmentId=${encodeURIComponent(context.shipmentId)}`);
        try {
            const response = await fetch(url, {
                method: 'POST', credentials: 'same-origin', headers: mutationHeaders(intent.key), body: bodyText
            });
            if (response.ok) {
                let result = null;
                try { result = await response.json(); } catch (_) { result = null; }
                transitionIntent = null;
                closeTransition();
                let message = t(result?.idempotentReplay === true ? 'TransitionReplayed' : 'TransitionCompleted');
                const approved = target === 'Approved' ? safeDecimal(result?.approvedAmount) : '';
                if (approved) message = `${message} ${t('ApprovedAmountResult')}: ${approved}`;
                window.showToast?.(message, 'success');
                reloadList(); // a replay snapshot is never shown as current state
                return;
            }
            const failure = await readFailure(response);
            handleTransitionFailure(failure, intent);
        } catch (error) {
            console.error('[Claims] Transition request failed.', error);
            showAlert('formClaimTransitionAlert', networkFailure('CLAIM_STORAGE_UNAVAILABLE'));
        } finally {
            transitionPending = false;
            if (submit) submit.disabled = false;
        }
    };

    const handleTransitionFailure = (failure, intent) => {
        switch (failure.status) {
            case 401:
                handleUnauthorized();
                return;
            case 403:
            case 404:
                // Close; hidden surface inert; one localized text + support reference; reload.
                closeTransition();
                toastFailure(failure);
                reloadList();
                return;
            case 409:
                intent.blocked = true;
                intent.blockedFailure = failure;
                showAlert('formClaimTransitionAlert', failure);
                return;
            case 422:
                if (failure.code === 'INVALID_CLAIM_TRANSITION') {
                    closeTransition();
                    toastFailure(failure);
                    reloadList();
                    return;
                }
                showAlert('formClaimTransitionAlert', failure);
                return;
            default:
                showAlert('formClaimTransitionAlert', failure);
        }
    };

    // ─── Filters ─────────────────────────────────────────────────────────────
    const getAppliedFilterCount = () => [appliedFilters.status, appliedFilters.shipmentId].filter((v) => v !== '').length;

    const setupFilterSelect = () => {
        if (!window.jQuery?.fn?.select2) return;
        const $s = window.jQuery('#filterStatus');
        if ($s.hasClass('select2-hidden-accessible')) $s.select2('destroy');
        $s.select2({
            dropdownParent: window.jQuery('body'),
            dropdownCssClass: 'dt-inline-filter-dropdown',
            selectionCssClass: 'form-select form-select-sm',
            placeholder: $s.data('placeholder') || '',
            minimumResultsForSearch: Infinity,
            width: 'element'
        });
    };

    const syncFilterControls = () => {
        const status = document.getElementById('filterStatus');
        const shipment = document.getElementById('filterShipmentId');
        if (status) {
            status.value = appliedFilters.status;
            if (window.jQuery) window.jQuery(status).trigger('change');
        }
        if (shipment && shipment.value !== appliedFilters.shipmentId) {
            setOption(shipment, appliedFilters.shipmentId, appliedFilters.shipmentId ? appliedShipmentText : '');
        }
    };

    const applyFilters = () => {
        appliedFilters = {
            status: document.getElementById('filterStatus')?.value || '',
            shipmentId: document.getElementById('filterShipmentId')?.value ?? '' // chosen in the picker; backend validates
        };
        const chosen = document.getElementById('filterShipmentId')?.selectedOptions?.[0];
        appliedShipmentText = appliedFilters.shipmentId && chosen ? chosen.textContent : '';
        legalEntityScope = String(document.getElementById('filterLegalEntity')?.value || legalEntityScope);
        if (dt) window.DtDefaults?.updateVisualState?.(dt, getAppliedFilterCount());
        reloadList();
    };

    const mountInlineFilter = () => {
        const host = document.getElementById('inlineFilterHost');
        const filterBtn = document.querySelector('.dt-filter-btn');
        const toolbarRow = filterBtn?.closest('.dt-layout-row') || filterBtn?.closest('.row')
            || filterBtn?.closest('.dt-layout-end')?.parentElement;
        if (host && toolbarRow) {
            toolbarRow.insertAdjacentElement('afterend', host);
            host.classList.add('px-3');
        }
        const collapseEl = document.getElementById(filterCollapseId);
        if (filterBtn && collapseEl && !filterBtn.dataset.bound) {
            filterBtn.dataset.bound = '1';
            collapseEl.addEventListener('shown.bs.collapse', () => filterBtn.setAttribute('aria-expanded', 'true'));
            collapseEl.addEventListener('hidden.bs.collapse', () => filterBtn.setAttribute('aria-expanded', 'false'));
        }
    };

    const toggleInlineFilter = () => {
        const collapseEl = document.getElementById(filterCollapseId);
        if (collapseEl) bootstrap.Collapse.getOrCreateInstance(collapseEl, { toggle: false }).toggle();
    };

    // ─── Save View (shared personalizationClient only; no browser storage) ───
    // View state follows the golden-reference slim shape: filters, search, colVis, columnOrder, order. Save View is visible
    // only while the applied state differs from the saved default (or from the factory state when nothing is saved).
    const emptyFilters = () => ({ status: '', shipmentId: '' });
    const normalizeFilters = (filters) => ({
        status: isText(filters?.status) ? filters.status : '',
        shipmentId: isText(filters?.shipmentId) ? filters.shipmentId : ''
    });
    const defaultColVis = () => colvisColumns.reduce((acc, index) => { acc[index] = true; return acc; }, {});
    const normalizeColVis = (colVis) => {
        if (!colVis || typeof colVis !== 'object') return null;
        const result = {};
        colvisColumns.forEach((index) => { if (typeof colVis[index] === 'boolean') result[index] = colVis[index]; });
        return Object.keys(result).length ? Object.assign(defaultColVis(), result) : null;
    };
    const normalizeColOrder = (order) => {
        if (!Array.isArray(order) || order.length !== totalColumnCount) return null;
        const numbers = order.map(Number).filter((i) => Number.isInteger(i) && i >= 0 && i < totalColumnCount);
        return numbers.length === totalColumnCount && new Set(numbers).size === totalColumnCount ? numbers : null;
    };
    const normalizeOrder = (order) => (Array.isArray(order) ? order : baseOrder);
    const captureColVis = (api) => colvisColumns.reduce((acc, index) => { acc[index] = api.column(index).visible(); return acc; }, {});
    const captureColOrder = (api) => { try { return normalizeColOrder(api?.colReorder?.order?.()); } catch (_) { return null; } };
    const applyColOrder = (api, order) => {
        const normalized = normalizeColOrder(order);
        if (!normalized || typeof api?.colReorder?.order !== 'function') return;
        api.colReorder.order(normalized, true);
    };
    const applyColVis = (api, colVis) => {
        const normalized = normalizeColVis(colVis);
        if (!normalized) return;
        colvisColumns.forEach((index) => api.column(index).visible(normalized[index], false));
    };

    const getCurrentView = (api) => ({
        filters: Object.assign({}, appliedFilters),
        search: api.search() || '',
        colVis: captureColVis(api),
        columnOrder: captureColOrder(api),
        order: api.order()
    });
    const normalizeViewState = (view) => ({
        filters: normalizeFilters(view?.filters || emptyFilters()),
        search: isText(view?.search) ? view.search : '',
        colVis: normalizeColVis(view?.colVis) || defaultColVis(),
        columnOrder: normalizeColOrder(view?.columnOrder) || Array.from({ length: totalColumnCount }, (_, i) => i),
        order: normalizeOrder(view?.order)
    });
    const serializeView = (view) => JSON.stringify(normalizeViewState(view));
    const getResetBaselineState = () => normalizeViewState({
        filters: emptyFilters(),
        search: '',
        colVis: defaultColVis(),
        columnOrder: Array.from({ length: totalColumnCount }, (_, i) => i),
        order: baseOrder
    });

    const setSaveFilterVisible = (visible) => {
        const btn = document.querySelector('.dt-save-filter-btn');
        if (!btn) return;
        btn.classList.toggle('d-none', !visible);
        window.DtDefaults?.refreshButtonGroupRadii?.();
    };
    const isDirtyComparedToDefault = (api) =>
        serializeView(getCurrentView(api)) !== serializeView(defaultViewState || getResetBaselineState());
    const syncSaveFilterVisibility = () => { if (saveViewArmed && dt) setSaveFilterVisible(isDirtyComparedToDefault(dt)); };

    // Applies a whole view (saved default or factory baseline). Filters are server query parameters (pack §32.5), so a
    // filter change reloads the list through the adapter; otherwise a local redraw is enough.
    const applySavedTableState = (api, view) => {
        if (!api || !view) return;
        const state = normalizeViewState(view);
        const filtersChanged = JSON.stringify(normalizeFilters(appliedFilters)) !== JSON.stringify(state.filters);
        appliedFilters = state.filters;
        syncFilterControls();
        applyColOrder(api, state.columnOrder);
        applyColVis(api, state.colVis);
        api.search(state.search);
        api.order(state.order);
        try { api.columns.adjust(); api.responsive?.recalc?.(); } catch (_) { /* layout only */ }
        window.DtDefaults?.updateVisualState?.(api, getAppliedFilterCount());
        if (filtersChanged) reloadList();
        else api.draw(false);
    };

    const viewDefinition = (record) => record?.viewDefinition || record?.ViewDefinition || null;
    const viewId = (record) => record?.id || record?.Id || record?.viewId || record?.ViewId || null;
    const getSavedViewName = (record) => record?.viewName || record?.ViewName || '';

    const loadDefaultView = async () => {
        defaultViewRecord = null;
        defaultViewState = null;
        if (!personalizationClient?.getViews) return null;
        try {
            const views = await personalizationClient.getViews(personalizationContext.moduleKey, personalizationContext.pageKey);
            const items = Array.isArray(views) ? views : (views?.data || views?.Data || []);
            defaultViewRecord = Array.isArray(items)
                ? (items.find((v) => v?.isDefault === true || v?.IsDefault === true) || items[0] || null) : null;
            const definition = viewDefinition(defaultViewRecord);
            const parsed = typeof definition === 'string' ? JSON.parse(definition) : definition;
            defaultViewState = parsed && typeof parsed === 'object' ? normalizeViewState(parsed) : null;
            return defaultViewState;
        } catch (error) {
            if (!error?.authHandled) console.error('[Claims SaveView] Failed to load saved views.', error);
            return null;
        }
    };

    const saveDefaultView = async () => {
        if (!dt || !personalizationClient?.saveView) return;
        const view = normalizeViewState(getCurrentView(dt));
        const payload = {
            moduleKey: personalizationContext.moduleKey,
            pageKey: personalizationContext.pageKey,
            viewName: (getSavedViewName(defaultViewRecord) || L.SaveView || 'Default').trim(),
            viewDefinition: view,
            isDefault: true,
            visibility: 'private'
        };
        try {
            const existingId = viewId(defaultViewRecord);
            const saved = existingId
                ? await personalizationClient.updateView(existingId, payload)
                : await personalizationClient.saveView(payload);
            defaultViewRecord = saved && typeof saved === 'object' ? (saved.data || saved.Data || saved) : payload;
            defaultViewState = view;
            setSaveFilterVisible(false);
            window.showToast?.(t('RecordSaved'), 'success');
        } catch (error) {
            if (error?.authHandled) return;
            console.error('[Claims SaveView] Failed to save the view.', error);
            window.showToast?.(t('ErrorOccurred'), 'error');
        }
    };

    // ─── DataTable ───────────────────────────────────────────────────────────
    const initDataTable = async () => {
        if (!tableEl || typeof DataTable === 'undefined' || !window.DtDefaults) return;
        syncL10n();
        setListState('skeleton');
        // Resolved BEFORE the table asks for rows: every list call needs it, so a table drawn first would
        // fire one guaranteed 400.
        if (!await loadLegalEntities()) return;
        const savedView = await loadDefaultView();
        if (savedView) appliedFilters = savedView.filters; // the first list request already carries the saved filters

        const extraButtons = {
            filterBtn: {
                text: '<i class="icon-base bx bx-filter-alt icon-sm" aria-hidden="true"></i>',
                className: 'btn btn-icon btn-label-secondary dt-filter-btn position-relative',
                attr: { title: t('Filter'), 'aria-label': t('Filter'), 'aria-controls': filterCollapseId, 'aria-expanded': 'false', 'data-bs-toggle': 'tooltip' },
                action: () => toggleInlineFilter()
            },
            saveFilterBtn: {
                text: `<i class="icon-base bx bx-save icon-sm" aria-hidden="true"></i><span class="ms-2 d-none d-lg-inline-block">${escapeHtml(t('SaveView'))}</span>`,
                className: 'btn btn-label-primary d-none dt-save-filter-btn',
                attr: { title: t('SaveView'), 'data-bs-toggle': 'tooltip' },
                action: () => { void saveDefaultView(); }
            }
        };
        // Toolbar: Add (only with create + shipments.read), filter, Save View, column visibility. No export and no import.
        const buttons = window.DtDefaults.exportButtons(permissions.canCreate ? t('AddNewClaims') : '', {}, extraButtons,
            { exportColumns: [], colvisColumns })
            .filter((feature) => !feature?.buttons?.some?.((button) => String(button?.className || '').includes('dt-export-collection-btn')));

        dt = new DataTable(tableEl, window.DtDefaults.create({
            serverSide: false,
            stateSave: false,
            processing: false,
            // DataTables 2 keeps the ajax function's return value as its jqXHR and calls .abort() on reload; an async
            // function returns a Promise (no abort), so ajax.reload() threw and the list never reloaded. Return nothing.
            ajax: (data, callback) => { void loadClaims(data, callback); },
            order: baseOrder,
            colReorder: { columns: ':gt(0):not(:last-child)' },
            responsive: { details: { type: 'column', target: 0 } },
            columns: [
                { data: null, defaultContent: '', className: 'control', orderable: false, searchable: false },
                { data: 'claimNumber', render: (value, type) => (type === 'display' ? (isText(value) && value ? ltr(value) : notProvided()) : (isText(value) ? value : '')) },
                { data: 'shipmentId', render: renderCopyable },
                { data: 'status', render: renderStatus },
                {
                    data: 'claimedAmount', className: 'text-end',
                    render: (value, type) => {
                        if (type === 'sort' || type === 'type') return amountSortKey(value);
                        if (type !== 'display') return isText(value) ? value : '';
                        return isText(value) ? ltr(value) : notProvided(); // exact wire text, no grouping/rounding
                    }
                },
                { data: 'currency', render: (value, type) => (type === 'display' ? (isText(value) ? ltr(value) : notProvided()) : (isText(value) ? value : '')) },
                { data: null, orderable: false, searchable: false, className: 'cell-fit text-end pe-3 all', render: (_v, type, row) => (type === 'display' ? renderActions(row) : '') }
            ],
            buttons,
            language: { emptyTable: t('EmptyState'), zeroRecords: t('EmptyState') },
            initComplete: function () {
                mountInlineFilter();
                setupFilterSelect();
                syncFilterControls();
                if (savedView) applySavedTableState(this.api(), savedView);
                if (!permissions.canCreate) document.querySelectorAll('.add-new').forEach((el) => el.remove());
                document.querySelector('.add-new')?.addEventListener('click', (event) => { event.preventDefault(); openCreate(); });
                window.DtDefaults.updateVisualState?.(this.api(), getAppliedFilterCount());
                setTimeout(() => { saveViewArmed = true; }, 0);
            },
            drawCallback: function () {
                window.DtDefaults.updateVisualState?.(this.api(), getAppliedFilterCount());
                if (listState === 'skeleton') setListState('skeleton'); // keep the first-load skeleton through DataTables' empty first draw
            }
        }));

        dt.on('column-visibility.dt order.dt search.dt column-reorder.dt columns-reordered.dt', () => {
            window.DtDefaults.updateVisualState?.(dt, getAppliedFilterCount());
            syncSaveFilterVisibility();
        });
    };

    // ─── Events ──────────────────────────────────────────────────────────────
    const bindEvents = () => {
        document.getElementById('btnFilterApply')?.addEventListener('click', () => {
            applyFilters();
            if (saveViewArmed && dt) setSaveFilterVisible(isDirtyComparedToDefault(dt));
        });
        // Reset restores the whole factory state at once (filters, search, column visibility and order, sort); it never
        // restores the saved view and never needs a second Apply.
        document.getElementById('btnFilterReset')?.addEventListener('click', (event) => {
            event.preventDefault();
            if (!dt) return;
            applySavedTableState(dt, getResetBaselineState());
            if (saveViewArmed) setSaveFilterVisible(isDirtyComparedToDefault(dt));
        });
        document.getElementById('btnClaimsRetry')?.addEventListener('click', () => {
            if (!dt) { void initDataTable(); return; }
            setListState(loadedOnce ? 'table' : 'skeleton');
            reloadList();
        });

        tableEl?.addEventListener('click', (event) => {
            const quick = event.target.closest('.js-quick-view');
            if (quick) { event.preventDefault(); openQuickView(quick.dataset.claimId); return; }
            const transition = event.target.closest('.js-transition');
            if (transition) { event.preventDefault(); openTransition(transition.dataset.claimId, transition.dataset.targetStatus); }
        });

        document.addEventListener('click', async (event) => {
            const copy = event.target.closest('.js-copy-value');
            if (!copy) return;
            event.preventDefault();
            const source = copy.dataset.copySource ? document.getElementById(copy.dataset.copySource) : null;
            const value = copy.dataset.copyValue || source?.textContent || '';
            if (!value) return;
            try {
                await navigator.clipboard.writeText(value);
                window.showToast?.(t('CopyDone'), 'success');
            } catch (error) {
                console.error('[Claims] Copy failed.', error);
                window.showToast?.(t('ErrorOccurred'), 'error');
            }
        });

        // WP-0187-PICK-01: choosing a shipment in the picker runs the resolve with its stale-response guard (CU-13).
        const shipmentSelect = document.getElementById('claimShipmentId');
        const filterShipment = document.getElementById('filterShipmentId');
        shipmentPicker(shipmentSelect, false);
        shipmentPicker(filterShipment, true);
        trackPickerList(shipmentSelect);
        trackPickerList(filterShipment);
        document.addEventListener('keydown', closePickerListOnEscape, true);
        const onShipmentChange = () => { clearResolvedShipment(); void resolveShipment(); };
        if (window.jQuery && shipmentSelect) window.jQuery(shipmentSelect).on('change', onShipmentChange);
        else shipmentSelect?.addEventListener('change', onShipmentChange);
        // A pick belongs to one company: changing the panel's company clears the create pick, changing the filter's
        // company clears the filter pick.
        const onFormCompany = () => { if (shipmentSelect?.value) setOption(shipmentSelect, '', ''); };
        const onFilterCompany = () => { if (filterShipment?.value) setOption(filterShipment, '', ''); };
        const formCompany = document.getElementById('formLegalEntity');
        const filterCompany = document.getElementById('filterLegalEntity');
        if (window.jQuery) {
            if (formCompany) window.jQuery(formCompany).on('change', onFormCompany);
            if (filterCompany) window.jQuery(filterCompany).on('change', onFilterCompany);
        } else {
            formCompany?.addEventListener('change', onFormCompany);
            filterCompany?.addEventListener('change', onFilterCompany);
        }
        document.getElementById('btnAddEvidence')?.addEventListener('click', addEvidenceRow);
        evidenceList()?.addEventListener('click', (event) => {
            const remove = event.target.closest('.js-remove-evidence');
            if (!remove) return;
            event.preventDefault();
            remove.closest('.claim-evidence-row')?.remove();
            document.getElementById('btnAddEvidence')?.focus();
        });
        document.getElementById('btnSaveClaim')?.addEventListener('click', () => { void submitCreate(); });
        REFERENCE_LISTS.forEach((list) => document.getElementById(list.select)?.addEventListener('change', syncCreateSave));

        document.getElementById('transitionTarget')?.addEventListener('change', syncTransitionTarget);
        document.getElementById('btnSubmitTransition')?.addEventListener('click', requestTransition);

        // Hidden surfaces are inert and not keyboard-reachable; late responses never re-open them (CU-15).
        ['offcanvasCreateEdit', 'offcanvasDetailsPreview', 'offcanvasClaimTransition'].forEach((id) => {
            const el = document.getElementById(id);
            if (!el) return;
            el.inert = true;
            el.addEventListener('show.bs.offcanvas', () => { el.inert = false; });
            el.addEventListener('hidden.bs.offcanvas', () => {
                el.inert = true;
                if (id === 'offcanvasClaimTransition') { transitionContext = null; transitionIntent = null; }
                if (id === 'offcanvasCreateEdit') {
                    createIntent = null;
                    clearResolvedShipment();
                    restoreCreateOpener();
                }
            });
            if (id === 'offcanvasClaimTransition') el.addEventListener('shown.bs.offcanvas', focusTransitionField);
        });
    };

    return {
        init: function () {
            syncL10n();
            bindEvents();
            void initDataTable();
        }
    };
})();

document.addEventListener('DOMContentLoaded', () => ClaimsList.init());
