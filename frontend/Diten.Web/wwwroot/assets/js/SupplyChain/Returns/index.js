'use strict';

/**
 * MOD-0186 Returns — tenant list page (pack §32, golden-reference slim, bounded DataTables v2 profile).
 * Built by R-2 (2026-10-04) from the Q160 draft overlay v2 and measured live end to end (record mvp6-r2-returns-ui-01).
 *
 * Bound operations only (pack §32.3): queryReturns (list/filter/reload), createReturn (create offcanvas),
 * transitionReturn (row action) and the Shipment resolve projection. Every request goes to the same-origin adapter
 * /SupplyChain/Returns/api*; the browser never calls the Gateway, never holds a token and never sends tenant/LE scope
 * (the adapter fills the scope headers from the signed session server-side).
 *
 * Out of scope and absent on purpose: checkbox and bulk (RU-SCR-01), edit and delete (RU-SCR-02), import and export
 * (RU-SCR-03), server paging/search/sort (RU-SCR-04), multi-select status (RU-SCR-05), by-ID return GET and Details page,
 * reason/disposition catalogue, entitlement-balance display, Inventory or Warehouse call (§32.3).
 *
 * Payload rule (pack §32.6/§32.8): values are sent exactly as typed — no trim, no number conversion; quantities are
 * JSON strings. One pending request per intent; a retry after network/500/503 re-sends the same Idempotency-Key with
 * identical body text; an edited payload is a new intent with a new key. There is no timer or polling in this file.
 */
const ReturnsList = (function () {
    const endpoint = '/SupplyChain/Returns/api';
    const tableEl = document.querySelector('.datatables-returns');
    const personalizationClient = window.personalizationClient;
    // ASSUMPTION A6: module/page codes of the §33 manifest; the integration owner confirms the personalization codes.
    const personalizationContext = { moduleKey: 'reverse-logistics', pageKey: 'RETURNS' };
    const filterCollapseId = 'inlineFilterCollapse';
    // r10 §35.5: the customer column is drawn only with crm.account.read, so the column count follows the permission.
    const UUID_PATTERN = /^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}$/;
    const LINE_NUMBER_PATTERN = /^[0-9A-Za-z._-]{1,64}$/;

    // ReturnLifecycle.cs:4-9 (display only; the backend decides). InTransit→Cancelled does not exist (annex correction).
    const TRANSITIONS = Object.freeze({
        Requested: ['Authorized', 'Rejected'],
        Authorized: ['InTransit', 'Cancelled'],
        InTransit: ['Received'],
        Received: ['Dispositioned'],
        Dispositioned: ['Closed'],
        Rejected: [],
        Cancelled: [],
        Closed: []
    });
    // ReturnPermissions.ForTarget, expressed as the page permission flags (each also needs .transition + shipments.read).
    const TARGET_PERMISSION = Object.freeze({
        Authorized: 'canAuthorize', Rejected: 'canAuthorize', InTransit: 'canTransit', Cancelled: 'canCancel',
        Received: 'canReceive', Dispositioned: 'canDisposition', Closed: 'canClose'
    });
    const TARGET_ACTION_KEY = Object.freeze({
        Authorized: 'ActionAuthorize', Rejected: 'ActionReject', InTransit: 'ActionMarkInTransit',
        Cancelled: 'ActionCancelReturn', Received: 'ActionReceive', Dispositioned: 'ActionDisposition', Closed: 'ActionClose'
    });
    // Manifest §33: Reject and Cancel Return are the dangerous actions.
    const DANGEROUS_TARGETS = new Set(['Rejected', 'Cancelled']);
    // Optional inventoryTransactionReferenceId is offered on Dispositioned only: on Received the service sets each line's
    // reference and a client value is 400 (pack §34.2).
    const INVENTORY_REFERENCE_TARGETS = new Set(['Dispositioned']);
    const RETURN_STATUS_KEY = Object.freeze({
        Requested: 'StatusRequested', Authorized: 'StatusAuthorized', Rejected: 'StatusRejected', InTransit: 'StatusInTransit',
        Received: 'StatusReceived', Dispositioned: 'StatusDispositioned', Closed: 'StatusClosed', Cancelled: 'StatusCancelled'
    });
    const RETURN_STATUS_CSS = Object.freeze({
        Requested: 'info', Authorized: 'primary', Rejected: 'danger', InTransit: 'warning',
        Received: 'success', Dispositioned: 'success', Closed: 'dark', Cancelled: 'secondary'
    });
    const SHIPMENT_STATUS_KEY = Object.freeze({
        Draft: 'ShipmentStatusDraft', Planned: 'ShipmentStatusPlanned', Dispatched: 'ShipmentStatusDispatched',
        InTransit: 'ShipmentStatusInTransit', Delivered: 'ShipmentStatusDelivered', Exception: 'ShipmentStatusException',
        Closed: 'ShipmentStatusClosed', Cancelled: 'ShipmentStatusCancelled'
    });
    // ReturnRepository.cs:57 (display note + disabled submit; server 422 SHIPMENT_NOT_RETURNABLE stays authoritative).
    const ELIGIBLE_SHIPMENT_STATUSES = new Set(['Delivered', 'Closed']);
    // All published Returns codes (shipment-bundle.openapi.yaml 3.4.0 /returns operations), localized (pack §32.8/§32.9).
    const ERROR_KEY = Object.freeze({
        INVALID_REQUEST: 'ErrInvalidRequest',
        RETURN_NOT_FOUND: 'ErrReturnNotFound',
        SHIPMENT_NOT_FOUND: 'ErrShipmentNotFound',
        SHIPMENT_LINE_NOT_FOUND: 'ErrShipmentLineNotFound',
        INVALID_RETURN_TRANSITION: 'ErrInvalidReturnTransition',
        DISPOSITION_REQUIRED: 'ErrDispositionRequired',
        INVALID_RETURN_QUANTITY: 'ErrInvalidReturnQuantity',
        RETURN_QUANTITY_EXCEEDED: 'ErrReturnQuantityExceeded',
        RETURN_UOM_MISMATCH: 'ErrReturnUomMismatch',
        DUPLICATE_RETURN_LINE: 'ErrDuplicateReturnLine',
        SHIPMENT_NOT_RETURNABLE: 'ErrShipmentNotReturnable',
        IDEMPOTENCY_KEY_REUSED: 'ErrIdempotencyKeyReused',
        RETURN_SOURCE_CHANGED: 'ErrReturnSourceChanged',
        RETURN_SHIPMENT_ROOT_INVALID: 'ErrReturnShipmentRootInvalid',
        DEPENDENCY_RESPONSE_INVALID: 'ErrDependencyResponseInvalid',
        RETURN_SHIPMENT_ROOT_UNAVAILABLE: 'ErrReturnShipmentRootUnavailable',
        REFERENCE_STATE_UNAVAILABLE: 'ErrReferenceStateUnavailable',
        DEPENDENCY_UNAVAILABLE: 'ErrDependencyUnavailable',
        PERSISTENCE_UNAVAILABLE: 'ErrPersistenceUnavailable',
        INTERNAL_ERROR: 'ErrInternalError',
        INVENTORY_REFUSED: 'ErrInventoryRefused',
        RETURN_SOURCE_MOVEMENT_MISSING: 'ErrReturnSourceMovementMissing',
        RETURN_RECEIPT_IN_PROGRESS: 'ErrReturnReceiptInProgress',
        RETURN_LINE_NOT_UNPOSTABLE: 'ErrReturnLineNotUnpostable'
    });
    // MOD-0183 §23.3 closed list: details.inventoryCode of a refused receipt line → its reason text (pack MOD-0186 §34.3).
    const INVENTORY_CODE_KEY = Object.freeze({
        FEFO_BYPASS_REASON_REQUIRED: 'InventoryRefusedFefoBypassReasonRequired',
        FEFO_ORDER_VIOLATION: 'InventoryRefusedFefoOrderViolation',
        INSUFFICIENT_AVAILABLE: 'InventoryRefusedInsufficientAvailable',
        INSUFFICIENT_STOCK: 'InventoryRefusedInsufficientStock',
        ITEM_NOT_ACTIVE: 'InventoryRefusedItemNotActive',
        LOT_BELOW_MIN_REMAINING_SHELF_LIFE: 'InventoryRefusedLotBelowMinRemainingShelfLife',
        LOT_BLOCKED: 'InventoryRefusedLotBlocked',
        LOT_EXPIRED: 'InventoryRefusedLotExpired',
        LOT_NOT_ALLOWED: 'InventoryRefusedLotNotAllowed',
        LOT_REQUIRED: 'InventoryRefusedLotRequired',
        LOT_RETEST_DUE: 'InventoryRefusedLotRetestDue',
        LOT_SKU_MISMATCH: 'InventoryRefusedLotSkuMismatch',
        LOT_UNDER_RECALL: 'InventoryRefusedLotUnderRecall',
        PRODUCT_MASTER_DATA_INCOMPLETE: 'InventoryRefusedProductMasterDataIncomplete',
        RESERVATION_CONFLICT: 'InventoryRefusedReservationConflict',
        SERIAL_ALREADY_EXISTS: 'InventoryRefusedSerialAlreadyExists',
        SERIAL_COUNT_MISMATCH: 'InventoryRefusedSerialCountMismatch',
        SERIAL_LOT_MISMATCH: 'InventoryRefusedSerialLotMismatch',
        SERIAL_NOT_AVAILABLE: 'InventoryRefusedSerialNotAvailable',
        SKU_ITEM_MISMATCH: 'InventoryRefusedSkuItemMismatch',
        SKU_LEVEL_NOT_STOCKABLE: 'InventoryRefusedSkuLevelNotStockable',
        UNKNOWN_ITEM: 'InventoryRefusedUnknownItem',
        UNKNOWN_LOCATION: 'InventoryRefusedUnknownLocation',
        UNKNOWN_LOT: 'InventoryRefusedUnknownLot',
        UOM_CONVERSION_MISSING: 'InventoryRefusedUomConversionMissing'
    });
    // The refusals no retry can change (ReturnReceiptCoordinator Permanent, pack §34.2): only these offer the unposted exit.
    const PERMANENT_INVENTORY_CODES = new Set(['ITEM_NOT_ACTIVE', 'SKU_LEVEL_NOT_STOCKABLE', 'UNKNOWN_ITEM']);
    const POSTING_KEY = Object.freeze({ Posted: 'ReceiptLinePosted', NotPosted: 'ReceiptLineNotPosted' });
    // inventoryPostingReason of a NotPosted line (ReturnModels.cs); the three permanent codes reuse their refusal text.
    const POSTING_REASON_KEY = Object.freeze({
        PRE_WP_P1: 'ReceiptReasonPreWpP1',
        INTEGRITY_FAULT: 'ReceiptReasonIntegrityFault',
        ITEM_NOT_ACTIVE: 'InventoryRefusedItemNotActive',
        SKU_LEVEL_NOT_STOCKABLE: 'InventoryRefusedSkuLevelNotStockable',
        UNKNOWN_ITEM: 'InventoryRefusedUnknownItem'
    });
    // INVALID_REQUEST covers 400 schema, 401 auth, 403 context and 415 media (annex D186-05); the text follows the status.
    const INVALID_REQUEST_NOTICE = Object.freeze({ 401: 'NoticeSessionEnded', 403: 'NoticeForbidden', 415: 'NoticeUnsupportedMedia' });
    // Status → code when an envelope carries no known code (never raw text on screen).
    const STATUS_FALLBACK_CODE = Object.freeze({
        400: 'INVALID_REQUEST', 401: 'INVALID_REQUEST', 403: 'INVALID_REQUEST', 404: 'RETURN_NOT_FOUND',
        409: 'INVALID_REQUEST', 415: 'INVALID_REQUEST', 422: 'INVALID_REQUEST', 500: 'INTERNAL_ERROR',
        502: 'DEPENDENCY_RESPONSE_INVALID', 503: 'PERSISTENCE_UNAVAILABLE'
    });

    let L = window.L10n || {};
    let dt = null;
    let loadedOnce = false;
    let listState = 'skeleton';
    let saveViewArmed = false;
    let defaultViewRecord = null;
    let appliedFilters = { status: '', shipmentId: '' };
    // R-2 (SHIPMENT-BUNDLE 3.2.0): a REQUIRED scope on every call, not an optional filter — the service accepts
    // exactly one company per call, so there is no 'all companies' answer to ask for. The page sends it as a
    // query value; turning it into the downstream scope header is the adapter's job, never the browser's.
    let legalEntities = [];
    let legalEntityScope = document.getElementById('returnsCompanyScope')?.dataset.legalEntityId || '';
    const rowsById = new Map();
    const permissions = readPermissions();
    // Column-visibility indexes (VER F-5): the customer column is always index 2 and stays hidden without crm.account.read,
    // so no index moves with a permission; saved views store columns by data name, never by position.
    const colvisColumns = permissions.canReadCustomers ? [1, 2, 3, 4] : [1, 3, 4];
    const VIEW_COLUMNS = ['rmaNumber', 'customer', 'shipmentId', 'status'];

    // Create intent and resolve state.
    let createIntent = null;           // { key, bodyText, blocked, blockedFailure }
    let createPending = false;
    let resolveSequence = 0;
    let resolvedShipment = null;       // { shipmentId (exact typed text), shipmentNumber, status, lines }

    // Transition intent and state.
    let transitionContext = null;      // { returnId, shipmentId, rmaNumber, fromStatus }
    let transitionIntent = null;       // { returnId, key, bodyText, blocked, blockedFailure }
    let transitionPending = false;
    let unpostedCandidate = null;      // { shipmentLineNumber, reasonCode } of the last permanent refusal
    let storedReceipt = null;          // { fieldValue, occurredAt } of the 409 stored values, filled into the panel

    // ─── Basics ──────────────────────────────────────────────────────────────
    function readPermissions() {
        const island = document.getElementById('returns-permissions');
        const names = ['canCreate', 'canAuthorize', 'canTransit', 'canCancel', 'canReceive', 'canDisposition', 'canClose', 'canReadCustomers', 'canReadHolds'];
        const result = {};
        names.forEach((name) => { result[name] = false; });
        if (!island) return result;
        try {
            const parsed = JSON.parse(island.textContent || '{}');
            names.forEach((name) => { result[name] = parsed[name] === true; });
        } catch (error) {
            console.error('[Returns] Permission payload could not be parsed.', error);
        }
        return result;
    }

    const syncL10n = () => {
        const current = window.L10n;
        if (current && typeof current === 'object' && Object.keys(current).length) L = current;
    };
    const t = (key) => L[key] || '';
    const uuid = () => crypto.randomUUID();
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
    const returnStatusLabel = (status) => (isText(status) && RETURN_STATUS_KEY[status] ? t(RETURN_STATUS_KEY[status]) : '');
    const shipmentStatusLabel = (status) =>
        (isText(status) && SHIPMENT_STATUS_KEY[status] ? t(SHIPMENT_STATUS_KEY[status]) : t('NotProvided'));
    const targetLabel = (target) => (target === 'Received' ? t('TargetReceivedLabel') : returnStatusLabel(target));
    const offcanvas = (id) => {
        const el = document.getElementById(id);
        return el ? bootstrap.Offcanvas.getOrCreateInstance(el) : null;
    };

    // Checklist UI-PM-07 (Q64d-D2 pattern): the transition surface is opened from a row dropdown item, so keyboard focus
    // stays outside it and Escape (bound on the offcanvas element) does nothing. Focus its first field at once and again
    // when Bootstrap's focus trap settles on the container after the slide-in.
    const focusTransitionField = () => document.getElementById('transitionTarget')?.focus({ preventScroll: true });

    // Checklist UI-PM-09 (Q64d-D4 pattern; stable opener = Add, OD-Q164-09): after the create surface closes, keyboard
    // focus returns to the control that opened it, else to the Add button.
    let createOpener = null;
    const restoreCreateOpener = () => {
        const target = createOpener && createOpener.isConnected ? createOpener : document.querySelector('.add-new');
        createOpener = null;
        target?.focus({ preventScroll: true });
    };

    // Checklist UI-PM-10 (Q122-D5 pattern): Save is disabled while a create request is pending, so the focused button drops
    // focus to BODY and Escape (bound on the offcanvas element) does nothing after a rejected submit. While the surface is
    // still open and not hiding, bring focus back inside it: the first invalid field, else Save once it is enabled again,
    // else Shipment ID.
    const restoreCreateFocus = () => {
        const surface = document.getElementById('offcanvasCreateEdit');
        if (!surface || !surface.classList.contains('show') || surface.classList.contains('hiding')) return;
        if (surface.contains(document.activeElement)) return;
        const invalid = surface.querySelector('[aria-invalid="true"]:not([disabled]), .is-invalid:not([disabled])');
        const save = document.getElementById('btnSaveReturn');
        const target = invalid || (save && !save.disabled ? save : document.getElementById('returnShipmentId'));
        target?.focus({ preventScroll: true });
    };

    // R-2 (MODULE-RECIPE 3.4, Q374): the datetime-local field holds the user's LOCAL wall clock and the wire is UTC. The
    // field is filled and read as local time and converted once, at the body, so field, request and stored value are one
    // instant. A wall-clock time that does not exist (out-of-range parts, a skipped daylight-saving hour) is rejected,
    // not shifted. Same functions as Shipments details.js (Q374/Q382), kept module-local: that file is not shared.
    const pad = (n) => String(n).padStart(2, '0');
    const localInputValue = (when) => `${when.getFullYear()}-${pad(when.getMonth() + 1)}-${pad(when.getDate())}T${pad(when.getHours())}:${pad(when.getMinutes())}`;
    const zoneLabel = (when) => { const offset = -when.getTimezoneOffset(); const sign = offset < 0 ? '-' : '+';
        return `${Intl.DateTimeFormat().resolvedOptions().timeZone || ''} (UTC${sign}${pad(Math.floor(Math.abs(offset) / 60))}:${pad(Math.abs(offset) % 60)})`.trim(); };
    const parseLocalInput = (raw) => {
        const match = /^(\d{4})-(\d{2})-(\d{2})T(\d{2}):(\d{2})(?::(\d{2}))?$/.exec(raw);
        if (!match) return null;
        const [, year, month, day, hour, minute, second] = match.map(Number);
        const value = new Date(year, month - 1, day, hour, minute, second || 0);
        const exact = value.getFullYear() === year && value.getMonth() === month - 1 && value.getDate() === day
            && value.getHours() === hour && value.getMinutes() === minute;
        return exact ? value : null;
    };

    // ─── MOD-0186 r10 §35.3 pickers (Select2 through this module's same-origin adapters; no GUID as option text) ───
    const label = (code, name) => [code, name].filter((x) => isText(x) && x.trim()).join(' · ');
    const nameCell = (cell) => (cell?.state === 'resolved' && isText(cell.label) ? cell.label : t('NameUnavailable'));
    // r10 §35.5 / RB-24, RB-25: a customer is a name and code, "old record", "not found" or "name unavailable"; never an id.
    const customerText = (cell) => {
        switch (cell?.state) {
            case 'resolved': return label(cell.code, cell.name) || t('NameUnavailable');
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
    // Select2 drops the answer of a superseded search, so a stale response never fills a changed field (RB-3).
    const picker = (element, url, rows, extra = {}) => {
        if (!element || !window.jQuery?.fn?.select2) return;
        const $el = window.jQuery(element);
        if ($el.hasClass('select2-hidden-accessible')) $el.select2('destroy');
        $el.select2(Object.assign({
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
        }, extra));
    };
    const setOption = (element, id, text) => {
        if (!element) return;
        element.replaceChildren();
        element.value = '';
        if (isText(id) && id) {
            const option = document.createElement('option');
            option.value = id; option.textContent = text || t('NameUnavailable'); option.selected = true;
            element.replaceChildren(option);
        }
        if (window.jQuery) window.jQuery(element).trigger('change');
    };
    const shipmentRows = (data) => (Array.isArray(data?.items) ? data.items : []).filter((row) => isText(row?.id) && UUID_PATTERN.test(row.id))
        .map((row) => {
            const when = isText(row.date) && row.date ? new Date(row.date).toLocaleDateString(document.documentElement.lang || undefined) : '';
            const customer = row.customer === null || row.customer === undefined ? '' : customerText(row.customer);
            return { id: row.id, text: [row.number || t('NotProvided'), customer, when].filter(Boolean).join(' · ') };
        });
    const shipmentPicker = (element, any) => picker(element, (p) => withScope(`${endpoint}/eligible-shipments?page=${p.page || 1}${any ? '&any=true' : ''}${p.term ? `&search=${encodeURIComponent(p.term)}` : ''}`,
        any ? legalEntityScope : formScope()), shipmentRows);

    // Receiving place (RB-6): warehouse (Active), then the tree one layer at a time; only an isStockable node is chosen, a
    // node that is not a Bin can be opened; the layers never carry isStockable, so non-stockable parents stay visible.
    let placeLayers = [];
    const resetLocation = () => {
        const location = document.getElementById('transitionToLocationId');
        const warehouse = document.getElementById('transitionToWarehouseId')?.value || '';
        placeLayers = warehouse ? [warehouse] : [];
        if (location) { setOption(location, '', ''); location.disabled = !warehouse; }
        document.getElementById('transitionLocationHelp')?.classList.toggle('d-none', Boolean(warehouse));
    };
    const initPlacePickers = () => {
        const warehouse = document.getElementById('transitionToWarehouseId');
        const location = document.getElementById('transitionToLocationId');
        picker(warehouse, (p) => withScope(`${endpoint}/warehouses${p.term ? `?search=${encodeURIComponent(p.term)}` : ''}`),
            (data) => (data?.items || []).map((row) => ({ id: row.id, text: label(row.code, row.name) || t('NameUnavailable') })));
        picker(location, (p) => {
            const top = placeLayers[placeLayers.length - 1];
            return top ? withScope(`${endpoint}/locations?parentId=${encodeURIComponent(top)}${p.term ? `&search=${encodeURIComponent(p.term)}` : ''}`) : null;
        }, (data) => {
            const rows = placeLayers.length > 1 ? [{ id: 'up:', text: `← ${t('LocationBack')}` }] : [];
            (data?.items || []).forEach((node) => {
                const text = label(node.code, node.name) || t('NameUnavailable');
                if (node.isStockable) rows.push({ id: node.id, text });
                if (node.type !== 'Bin') rows.push({ id: `open:${node.id}`, text: `▸ ${text}` });
            });
            return rows;
        });
        if (!window.jQuery || !location) return;
        window.jQuery(warehouse).on('change', resetLocation);
        window.jQuery(location).on('select2:selecting', (event) => {
            const id = event.params?.args?.data?.id || '';
            if (!id.startsWith('open:') && id !== 'up:') return;
            event.preventDefault();
            if (id === 'up:') placeLayers.pop(); else placeLayers.push(id.slice(5));
            window.jQuery(location).select2('close'); window.jQuery(location).select2('open');
        });
    };
    // RB-7: a stored place id is shown by its name (the adapter reads the label), never as raw text.
    const placeName = async (id) => {
        try { return nameCell(await getJson(withScope(`${endpoint}/places/${encodeURIComponent(id)}`))); }
        catch (_) { return t('NameUnavailable'); }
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
        const rawDetails = body?.error?.details;
        const details = rawDetails !== null && typeof rawDetails === 'object' && !Array.isArray(rawDetails) ? rawDetails : {};
        // A 422 with a code this page does not know is an INVENTORY answer it cannot name: shown with the code, never as a
        // validation text (pack §34.3).
        const unknownCode = response.status === 422 && envelopeCode && !ERROR_KEY[envelopeCode] ? envelopeCode : '';
        // r10 §35.3 (RB-7): the stored receiving place of RETURN_RECEIPT_IN_PROGRESS is shown by name, never as raw ids.
        if (code === 'RETURN_RECEIPT_IN_PROGRESS' && isText(details.toWarehouseId)) {
            details.storedWarehouseName = await placeName(details.toWarehouseId);
            details.storedLocationName = isText(details.toLocationId) && details.toLocationId ? await placeName(details.toLocationId) : '';
        }
        return { status: response.status, code, reference, details, unknownCode };
    };
    const networkFailure = (code) => ({ status: 0, code, reference: '', details: {}, unknownCode: '' });
    // {0}-style text; a missing value shows NotProvided (the Returns resx has no Unknown key). Function replacement: a value
    // is never read as a replacement pattern.
    const format = (text, ...values) => values.reduce((result, value, index) => result.replace(`{${index}}`,
        () => (isText(value) && value !== '' ? value : t('NotProvided'))), text);
    const inventoryReason = (code) => (isText(code) && Object.hasOwn(INVENTORY_CODE_KEY, code)
        ? t(INVENTORY_CODE_KEY[code]) : format(t('InventoryRefusedUnknown'), code));
    const permanentRefusal = (failure) => failure.code === 'INVENTORY_REFUSED' && isText(failure.details?.shipmentLineNumber)
        && LINE_NUMBER_PATTERN.test(failure.details.shipmentLineNumber) && PERMANENT_INVENTORY_CODES.has(failure.details?.inventoryCode);
    // The stored instant is UTC on the wire and local in the field (Q374): shown the way the user would type it.
    const localStoredValue = (value) => {
        const when = new Date(value);
        if (!isText(value) || Number.isNaN(when.getTime())) return '';
        return `${localInputValue(when)}:${pad(when.getSeconds())}`;
    };
    const storedValues = (failure) => (failure.code === 'RETURN_RECEIPT_IN_PROGRESS' && isText(failure.details?.toWarehouseId)
        ? [failure.details.storedWarehouseName || t('NameUnavailable'),
            isText(failure.details.toLocationId) && failure.details.toLocationId ? (failure.details.storedLocationName || t('NameUnavailable')) : '',
            localStoredValue(failure.details.occurredAt).replace('T', ' ')] : null);
    const failureText = (failure) => {
        const details = failure.details || {};
        if (failure.unknownCode) return format(t('InventoryRefusedUnknown'), failure.unknownCode);
        if (failure.code === 'INVALID_REQUEST' && INVALID_REQUEST_NOTICE[failure.status]) return t(INVALID_REQUEST_NOTICE[failure.status]);
        if (failure.code === 'INVENTORY_REFUSED') {
            const refused = `${format(t('ErrInventoryRefused'), details.shipmentLineNumber)} ${inventoryReason(details.inventoryCode)}`;
            return permanentRefusal(failure) ? refused : `${refused} ${t('ReceiptPartialRetryHint')}`;
        }
        if (failure.code === 'RETURN_SOURCE_MOVEMENT_MISSING') return format(t('ErrReturnSourceMovementMissing'), details.shipmentLineNumber);
        if (failure.code === 'RETURN_LINE_NOT_UNPOSTABLE') return format(t('ErrReturnLineNotUnpostable'), details.shipmentLineNumber);
        if (storedValues(failure)) return `${t('ErrReturnReceiptInProgress')} ${format(t('ReceiptStoredValues'), ...storedValues(failure))}`;
        return t(ERROR_KEY[failure.code] || 'ErrInternalError');
    };
    const retryable = (failure) => failure.status === 0 || failure.status === 500 || failure.status === 503;

    // Toast/confirm text is resx text plus a shape-checked UUID reference only, so it is safe whether the shared wrapper
    // renders text or HTML (README NOT-VERIFIED).
    const safeReference = (value) => (isText(value) && UUID_PATTERN.test(value) ? value : '');
    const toastFailure = (failure) => {
        const ref = safeReference(failure.reference);
        const reference = ref ? ` ${t('SupportReference')}: ${ref}` : '';
        window.showToast?.(`${failureText(failure)}${reference}`, failure.status >= 500 || failure.status === 0 ? 'error' : 'warning');
    };

    // Identifiers and dates stay isolated inside an RTL sentence (localization-standard §5).
    const storedValuesRow = (values) => {
        const row = document.createElement('div');
        row.className = 'small mt-1';
        t('ReceiptStoredValues').split(/(\{\d\})/).forEach((part) => {
            const slot = /^\{(\d)\}$/.exec(part);
            if (!slot) { row.appendChild(document.createTextNode(part)); return; }
            const value = values[Number(slot[1])];
            const bdi = document.createElement('bdi');
            bdi.dir = 'ltr';
            bdi.textContent = isText(value) && value !== '' ? value : t('NotProvided');
            row.appendChild(bdi);
        });
        return row;
    };

    const showAlert = (alertId, failureOrText) => {
        const alert = document.getElementById(alertId);
        if (!alert) return;
        alert.replaceChildren();
        const message = document.createElement('div');
        const stored = typeof failureOrText === 'string' ? null : storedValues(failureOrText);
        message.textContent = stored ? t('ErrReturnReceiptInProgress') : (typeof failureOrText === 'string' ? failureOrText : failureText(failureOrText));
        alert.appendChild(message);
        if (stored) alert.appendChild(storedValuesRow(stored));
        const reference = typeof failureOrText === 'string' ? '' : safeReference(failureOrText.reference);
        if (reference) {
            const row = document.createElement('div');
            row.className = 'small mt-1';
            const label = document.createElement('span');
            label.textContent = `${t('SupportReference')}: `;
            const value = document.createElement('bdi');
            value.dir = 'ltr';
            value.className = 'font-monospace';
            value.textContent = reference;
            const copy = document.createElement('button');
            copy.type = 'button';
            copy.className = 'btn btn-sm btn-icon btn-text-secondary js-copy-value';
            copy.dataset.copyValue = reference;
            copy.setAttribute('aria-label', t('Copy'));
            const icon = document.createElement('i');
            icon.className = 'bx bx-copy';
            icon.setAttribute('aria-hidden', 'true');
            copy.appendChild(icon);
            row.append(label, value, copy);
            alert.appendChild(row);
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
    // A return created under another company: the list follows it. The shared selector keeps the choice for the next
    // pages (it writes the cookie and reloads); a token's company has no selector, so the list just rescopes.
    const adoptCompany = (company) => {
        if (!company || company === legalEntityScope) return;
        legalEntityScope = company;
        const selector = document.getElementById('inventoryCompany');
        if (!selector) return;
        selector.value = company;
        selector.dispatchEvent(new Event('change', { bubbles: true }));
    };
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
            // Checklist UI-PM-05/06 (Q64d-D1 pattern): the shared .backbone-skeleton rule is display:none, so toggling d-none
            // alone never shows it; and the shared DtDefaults drawCallback fades the skeleton out on DataTables' first draw,
            // before any data exists. Stop that fade and own the display here.
            window.jQuery?.(skeleton).stop(true);
            skeleton.style.opacity = '';
            skeleton.classList.toggle('d-none', state !== 'skeleton');
            skeleton.style.display = state === 'skeleton' ? 'block' : 'none';
        }
        document.getElementById('returns-table-host')?.classList.toggle('d-none', state !== 'table');
        const errorHost = document.getElementById('returns-error-state');
        errorHost?.classList.toggle('d-none', state !== 'error');
        if (state === 'error' && failure) {
            const message = document.getElementById('returns-error-message');
            // F-R2-5: the list panel is a READ surface; always use the read string, never the write-mutation
            // wording ("the outcome is not confirmed…") that failureText carries for 5xx. The correlation
            // reference is still shown below.
            if (message) message.textContent = t('ListErrorState');
            const referenceRow = document.getElementById('returns-error-reference');
            const referenceValue = document.getElementById('returns-error-reference-value');
            const referenceCopy = document.getElementById('returns-error-reference-copy');
            const reference = safeReference(failure.reference);
            if (referenceRow && referenceValue) {
                referenceValue.textContent = reference;
                referenceRow.classList.toggle('d-none', !reference);
                if (referenceCopy) referenceCopy.dataset.copyValue = reference;
            }
        }
    };

    const isListEnvelope = (body) => body !== null && typeof body === 'object' && Array.isArray(body.items)
        && body.items.every((item) => item !== null && typeof item === 'object' && !Array.isArray(item));

    const renderTotal = (total) => {
        const el = document.getElementById('returns-total');
        if (!el) return;
        el.textContent = `${t('TotalLabel')}: ${Number.isInteger(total) ? total : t('NotProvided')}`;
    };

    // DataTables ajax function (serverSide:false): one request per load, client paging/sort/search over the set.
    const loadReturns = async (_data, callback) => {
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
            body.items.forEach((item) => { if (isText(item.returnId) && item.returnId) rowsById.set(item.returnId, item); });
            loadedOnce = true;
            setListState('table');
            renderTotal(body.total);
            callback({ data: body.items });
        } catch (error) {
            console.error('[Returns] List request failed.', error);
            setListState('error', networkFailure('PERSISTENCE_UNAVAILABLE'));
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
        if (!isText(row?.returnId) || !row.returnId) return ''; // no action without returnId (pack §32.5)
        const id = escapeHtml(row.returnId);
        // r10 §35.5: the Details link is navigation, not a manifest action.
        const details = `<a class="btn btn-sm btn-icon btn-text-secondary rounded-pill" href="${escapeHtml(detailsUrl(row.returnId))}" `
            + `title="${escapeHtml(t('ViewDetails'))}" aria-label="${escapeHtml(t('ViewDetails'))}"><i class="bx bx-detail" aria-hidden="true"></i></a>`;
        const quickView = details + `<button type="button" class="btn btn-sm btn-icon btn-text-secondary rounded-pill js-quick-view" `
            + `data-return-id="${id}" title="${escapeHtml(t('QuickView'))}" aria-label="${escapeHtml(t('QuickView'))}">`
            + '<i class="bx bx-show" aria-hidden="true"></i></button>';
        const targets = isText(row.shipmentId) && UUID_PATTERN.test(row.shipmentId) ? allowedTargets(row) : [];
        if (!targets.length) return `<div class="d-inline-flex align-items-center gap-1">${quickView}</div>`;
        const items = targets.map((target) => `<button type="button" class="dropdown-item js-transition${DANGEROUS_TARGETS.has(target) ? ' text-danger' : ''}" `
            + `data-return-id="${id}" data-target-status="${escapeHtml(target)}">${escapeHtml(t(TARGET_ACTION_KEY[target]))}</button>`).join('');
        return `<div class="d-inline-flex align-items-center gap-1">${quickView}`
            + '<div class="dropdown">'
            + `<button type="button" class="btn btn-sm btn-icon btn-text-secondary rounded-pill dropdown-toggle hide-arrow" data-bs-toggle="dropdown" aria-expanded="false" aria-label="${escapeHtml(t('ActionsHeader'))}">`
            + '<i class="bx bx-dots-vertical-rounded" aria-hidden="true"></i></button>'
            + `<div class="dropdown-menu dropdown-menu-end">${items}</div></div></div>`;
    };

    const detailsUrl = (returnId) => withScope(`/SupplyChain/Returns/Details/${encodeURIComponent(returnId)}`);
    const renderCustomer = (cell, type) => (type === 'display' ? escapeHtml(customerText(cell)) : customerText(cell));
    const renderStatus = (status, type) => {
        const label = returnStatusLabel(status);
        if (type !== 'display') return label || (isText(status) ? status : '');
        if (!label) return notProvided();
        return `<span class="badge bg-label-${RETURN_STATUS_CSS[status] || 'secondary'}">${escapeHtml(label)}</span>`;
    };

    const renderCopyable = (value, type) => {
        if (!isText(value) || !value) return type === 'display' ? notProvided() : '';
        if (type !== 'display') return value;
        return `<span class="d-inline-flex align-items-center gap-1">${ltr(value, 'font-monospace')}`
            + `<button type="button" class="btn btn-sm btn-icon btn-text-secondary js-copy-value" data-copy-value="${escapeHtml(value)}" aria-label="${escapeHtml(t('Copy'))}">`
            + '<i class="bx bx-copy" aria-hidden="true"></i></button></span>';
    };

    // ─── QuickView (row summary only; no request, no Edit) ───────────────────
    const openQuickView = (returnId) => {
        const row = rowsById.get(returnId);
        if (!row) return;
        const setText = (id, value) => {
            const el = document.getElementById(id);
            if (el) el.textContent = isText(value) && value !== '' ? value : t('NotProvided');
        };
        setText('oc-rma-number', row.rmaNumber);
        setText('oc-return-id', row.returnId);
        setText('oc-shipment-id', row.shipmentId);
        const subtitle = document.getElementById('oc-subtitle');
        if (subtitle) subtitle.textContent = returnStatusLabel(row.status) || t('NotProvided');
        const status = document.getElementById('oc-status');
        if (status) status.innerHTML = renderStatus(row.status, 'display');
        const copy = document.getElementById('oc-return-id-copy');
        if (copy) copy.dataset.copyValue = row.returnId;
        const link = document.getElementById('oc-details-link');
        if (link) link.href = detailsUrl(row.returnId);
        const customer = document.getElementById('oc-customer');
        if (customer) customer.textContent = row.customer ? customerText(row.customer) : '';
        offcanvas('offcanvasDetailsPreview')?.show();
    };

    // ─── Create ──────────────────────────────────────────────────────────────
    const evidenceList = () => document.getElementById('returnEvidenceList');
    const lineRows = () => Array.from(document.querySelectorAll('#returnLinesBody .return-line-row'));

    const addEvidenceRow = () => {
        const template = document.getElementById('returnEvidenceRowTemplate');
        const list = evidenceList();
        if (!template || !list) return;
        list.appendChild(template.content.cloneNode(true));
        const rows = list.querySelectorAll('.return-evidence-row');
        const addedInput = rows[rows.length - 1]?.querySelector('.return-evidence-input');
        if (addedInput) {
            addedInput.id = `returnEvidence_${uuid()}`;
            addedInput.focus();
        }
    };

    // Removes every trace of the looked-up Shipment from the DOM (pack §32.6: 404 or a new UUID leaves nothing behind).
    const clearResolvedShipment = () => {
        resolveSequence += 1; // any in-flight resolve becomes stale (RU-10)
        resolvedShipment = null;
        document.getElementById('returnShipmentResolved')?.classList.add('d-none');
        const number = document.getElementById('returnShipmentNumber');
        const status = document.getElementById('returnShipmentStatus');
        if (number) number.textContent = '';
        if (status) status.textContent = '';
        document.getElementById('returnLinesBody')?.replaceChildren();
        document.getElementById('returnLinesTable')?.classList.add('d-none');
        document.getElementById('returnNoLines')?.classList.add('d-none');
        document.getElementById('returnIneligibleNote')?.classList.add('d-none');
        const save = document.getElementById('btnSaveReturn');
        if (save) save.disabled = true;
    };

    // One row per resolved source line; values written with textContent; unique ids and accessible names per row.
    const renderLines = (lines) => {
        const body = document.getElementById('returnLinesBody');
        const template = document.getElementById('returnLineRowTemplate');
        if (!body || !template) return;
        body.replaceChildren();
        lines.forEach((line, index) => {
            const fragment = template.content.cloneNode(true);
            const row = fragment.querySelector('.return-line-row');
            const usable = isText(line.lineNumber) && isText(line.uomId);
            row.dataset.lineNumber = usable ? line.lineNumber : '';
            row.dataset.uomId = usable ? line.uomId : '';
            const labelText = `${t('LineNumber')} ${isText(line.lineNumber) ? line.lineNumber : t('NotProvided')}`;
            row.querySelector('.js-line-number').textContent = isText(line.lineNumber) ? line.lineNumber : t('NotProvided');
            row.querySelector('.js-line-shipped').textContent = isText(line.quantity) ? line.quantity : t('NotProvided');
            row.querySelector('.js-line-uom').textContent = isText(line.uomId) ? line.uomId : t('NotProvided');
            // r10 §35.2 (RB-1, RB-2): product / SKU and lot, read-only; a failed read says so and keeps the row.
            row.querySelector('.js-line-sku').textContent = line.skuState === 'resolved' && isText(line.skuLabel) ? line.skuLabel : t('NameUnavailable');
            row.querySelector('.js-line-lot').textContent = line.lotState === 'resolved' && isText(line.lotNumber) ? line.lotNumber
                : (line.lotState === 'unavailable' ? t('NameUnavailable') : '—');
            const select = row.querySelector('.js-line-select');
            const quantity = row.querySelector('.js-line-quantity');
            select.id = `returnLineSelect_${index}_${uuid()}`;
            select.setAttribute('aria-label', `${t('SelectLine')} — ${labelText}`);
            select.disabled = !usable;
            quantity.id = `returnLineQuantity_${index}_${uuid()}`;
            quantity.setAttribute('aria-label', `${t('ReturnQuantity')} — ${labelText}`);
            body.appendChild(fragment);
        });
        document.getElementById('returnLinesTable')?.classList.toggle('d-none', lines.length === 0);
        document.getElementById('returnNoLines')?.classList.toggle('d-none', lines.length !== 0);
    };

    const openCreate = () => {
        if (!permissions.canCreate) return;
        const form = document.getElementById('formReturn');
        form?.reset();
        // CT-T2 (DL-6 live tour 01): reset() returns a select to its first option, since the fill marks the choice with
        // option.selected and not the selected attribute. The panel opens on the page's company, read now and not at fill
        // time, because adoptCompany can move the scope without a reload. A scope the list does not hold keeps the reset.
        const company = document.getElementById('formLegalEntity');
        if (company && legalEntities.some((item) => item.id === legalEntityScope)) company.value = legalEntityScope;
        const list = evidenceList();
        if (list) list.replaceChildren();
        hideAlert('formReturnAlert');
        setOption(document.getElementById('returnShipmentId'), '', '');
        clearResolvedShipment();
        // R-2 (MODULE-RECIPE 3.1, Q371): one Idempotency-Key per opened form, kept across edits and failures. A key re-minted
        // per payload let an edited retry after an unknown commit create a second record; under one key it gets 409.
        createIntent = { key: uuid(), bodyText: null, blocked: false, blockedFailure: null };
        createOpener = document.activeElement instanceof HTMLElement && document.activeElement !== document.body
            ? document.activeElement : document.querySelector('.add-new');
        offcanvas('offcanvasCreateEdit')?.show();
    };

    const closeCreateAsForbidden = (failure) => {
        offcanvas('offcanvasCreateEdit')?.hide();
        document.querySelectorAll('.add-new').forEach((button) => { button.disabled = true; button.classList.add('disabled'); });
        toastFailure(failure);
    };

    const resolveShipment = async () => {
        const input = document.getElementById('returnShipmentId');
        if (!input) return;
        hideAlert('formReturnAlert');
        clearResolvedShipment();
        const requested = input.value;
        if (!UUID_PATTERN.test(requested)) return; // nothing chosen (the picker clears to empty)
        const sequence = resolveSequence;
        const isCurrent = () => sequence === resolveSequence && input.value === requested;
        try {
            // The shipment lookup goes through this module's own adapter, so it carries the scope too — the
            // panel's company, since that is the company the return will be created in.
            const response = await fetch(withScope(`${endpoint}/shipments/${encodeURIComponent(requested)}`, formScope()),
                { credentials: 'same-origin', headers: traceHeaders() });
            if (!isCurrent()) return; // a late response for a previous UUID never populates
            if (!response.ok) {
                const failure = await readFailure(response);
                if (!isCurrent()) return;
                if (response.status === 401) { handleUnauthorized(); return; }
                if (response.status === 403) { closeCreateAsForbidden(failure); return; }
                showAlert('formReturnAlert', failure); // 404: one safe text; no shipment data kept in the DOM
                return;
            }
            let body = null;
            try { body = await response.json(); } catch (_) { body = null; }
            if (!isCurrent()) return;
            if (!body || typeof body !== 'object' || !Array.isArray(body.lines)
                || !body.lines.every((line) => line !== null && typeof line === 'object')) {
                showAlert('formReturnAlert', { status: 502, code: 'DEPENDENCY_RESPONSE_INVALID', reference: response.headers.get('X-Correlation-Id') || '' });
                return;
            }
            resolvedShipment = {
                shipmentId: requested,
                shipmentNumber: isText(body.shipmentNumber) ? body.shipmentNumber : '',
                status: isText(body.status) ? body.status : '',
                lines: body.lines
            };
            const number = document.getElementById('returnShipmentNumber');
            const status = document.getElementById('returnShipmentStatus');
            if (number) number.textContent = resolvedShipment.shipmentNumber || t('NotProvided');
            if (status) status.textContent = shipmentStatusLabel(resolvedShipment.status);
            document.getElementById('returnShipmentResolved')?.classList.remove('d-none');
            renderLines(resolvedShipment.lines);
            const eligible = ELIGIBLE_SHIPMENT_STATUSES.has(resolvedShipment.status);
            document.getElementById('returnIneligibleNote')?.classList.toggle('d-none', eligible);
            const save = document.getElementById('btnSaveReturn');
            if (save) save.disabled = !eligible;
        } catch (error) {
            if (!isCurrent()) return;
            console.error('[Returns] Shipment resolve failed.', error);
            showAlert('formReturnAlert', networkFailure('DEPENDENCY_UNAVAILABLE'));
        }
    };

    const selectedLines = () => lineRows()
        .filter((row) => row.querySelector('.js-line-select')?.checked === true && row.dataset.lineNumber !== '')
        .map((row) => ({
            shipmentLineNumber: row.dataset.lineNumber,
            quantity: row.querySelector('.js-line-quantity')?.value ?? '', // JSON string exactly as typed
            uomId: row.dataset.uomId
        }));

    // Body in contract order (CreateReturnCommand); every value exactly as typed (RU-08, RU-09).
    const buildCreateBody = () => {
        const body = {
            shipmentId: document.getElementById('returnShipmentId')?.value ?? '',
            reasonCode: document.getElementById('returnReasonCode')?.value ?? '',
            lines: selectedLines()
        };
        const evidence = Array.from(evidenceList()?.querySelectorAll('.return-evidence-input') || []).map((input) => input.value);
        if (evidence.length) body.evidenceReferenceIds = evidence; // omitted when empty; order/duplicates/empty kept
        return JSON.stringify(body);
    };

    const submitCreate = async () => {
        if (createPending) { window.showToast?.(t('RequestPending'), 'warning'); return; }
        const input = document.getElementById('returnShipmentId');
        // lines has minItems 1 (CreateReturnCommand): a return needs a looked-up shipment and one selected line.
        if (!resolvedShipment || !input || resolvedShipment.shipmentId !== input.value || selectedLines().length === 0) {
            showAlert('formReturnAlert', t('ResolveFirst'));
            return;
        }
        if (!ELIGIBLE_SHIPMENT_STATUSES.has(resolvedShipment.status)) return;
        hideAlert('formReturnAlert');
        const bodyText = buildCreateBody();
        if (!createIntent) createIntent = { key: uuid(), bodyText: null, blocked: false, blockedFailure: null };
        if (createIntent.blocked) {
            // 409 IDEMPOTENCY_KEY_REUSED: this form's intent is spent; a new form is a new one.
            showAlert('formReturnAlert', createIntent.blockedFailure);
            return;
        }
        createIntent.bodyText = bodyText;
        const intent = createIntent;
        const save = document.getElementById('btnSaveReturn');
        createPending = true;
        if (save) save.disabled = true;
        try {
            const createdScope = formScope();
            if (!createdScope) { showAlert('formReturnAlert', { status: 400, code: 'INVALID_REQUEST', reference: '' }); return; }
            const response = await fetch(withScope(endpoint, createdScope), {
                method: 'POST', credentials: 'same-origin', headers: mutationHeaders(intent.key), body: intent.bodyText
            });
            if (response.ok) {
                let result = null;
                try { result = await response.json(); } catch (_) { result = null; }
                createIntent = null;
                offcanvas('offcanvasCreateEdit')?.hide();
                window.showToast?.(t(result?.idempotentReplay === true ? 'ReturnCreateReplayed' : 'ReturnCreated'), 'success');
                adoptCompany(createdScope);
                reloadList(); // a replay snapshot is never shown as current state
                return;
            }
            handleCreateFailure(await readFailure(response), intent);
        } catch (error) {
            console.error('[Returns] Create request failed.', error);
            // Unknown outcome: keep the same key and body for the explicit retry.
            showAlert('formReturnAlert', networkFailure('PERSISTENCE_UNAVAILABLE'));
        } finally {
            createPending = false;
            if (save) save.disabled = !(resolvedShipment && ELIGIBLE_SHIPMENT_STATUSES.has(resolvedShipment.status));
            restoreCreateFocus();
        }
    };

    const handleCreateFailure = (failure, intent) => {
        if (failure.status === 401) { handleUnauthorized(); return; }
        if (failure.status === 403) { closeCreateAsForbidden(failure); return; }
        if (failure.status === 404 && failure.code !== 'SHIPMENT_LINE_NOT_FOUND') {
            // Safe-not-found: close, no shipment data left, one localized text + support reference, reload.
            clearResolvedShipment();
            offcanvas('offcanvasCreateEdit')?.hide();
            toastFailure(failure);
            reloadList();
            return;
        }
        if (failure.code === 'IDEMPOTENCY_KEY_REUSED') {
            // Stop; no automatic new key. A new user intent (an edited payload) is required.
            intent.blocked = true;
            intent.blockedFailure = failure;
        }
        // 400/415/422/409 RETURN_SOURCE_CHANGED/404 line: inputs kept. 500/503: same key + identical body on the
        // explicit retry (retryable). 502: shown once; there is no automatic retry anywhere.
        showAlert('formReturnAlert', failure);
    };

    // ─── Transition ──────────────────────────────────────────────────────────
    const openTransition = (returnId, target) => {
        const row = rowsById.get(returnId);
        if (!row || !isText(row.shipmentId) || !UUID_PATTERN.test(row.shipmentId)) return;
        const targets = allowedTargets(row);
        if (!targets.includes(target)) return;
        transitionContext = { returnId, shipmentId: row.shipmentId, rmaNumber: row.rmaNumber, fromStatus: row.status };
        transitionIntent = { returnId, key: uuid(), bodyText: null, blocked: false, blockedFailure: null }; // one key per opened panel
        hideAlert('formReturnTransitionAlert');
        const number = document.getElementById('transitionRmaNumber');
        if (number) number.textContent = isText(row.rmaNumber) ? row.rmaNumber : t('NotProvided');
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
        const now = new Date();
        if (occurredAt) occurredAt.value = localInputValue(now); // default now, local wall clock
        const zone = document.getElementById('transitionOccurredAtZone');
        if (zone) zone.textContent = zoneLabel(now);
        ['transitionDispositionCode', 'transitionInventoryReference'].forEach((id) => {
            const el = document.getElementById(id);
            if (el) el.value = '';
        });
        setOption(document.getElementById('transitionToWarehouseId'), '', '');
        resetLocation();
        // The marks of the panel closed last: the new one opens empty, not red.
        ['transitionToWarehouseId', 'transitionToLocationId'].forEach((id) => {
            const el = document.getElementById(id);
            el?.classList.remove('is-invalid');
            el?.setAttribute('aria-invalid', 'false');
        });
        resetReceiptSurfaces();
        syncTransitionTarget();
        const el = document.getElementById('offcanvasReturnTransition');
        if (el) el.inert = false;
        offcanvas('offcanvasReturnTransition')?.show();
        focusTransitionField();
    };

    const syncTransitionTarget = () => {
        const target = document.getElementById('transitionTarget')?.value || '';
        document.getElementById('transitionDispositionGroup')?.classList.toggle('d-none', target !== 'Dispositioned');
        document.getElementById('transitionInventoryGroup')?.classList.toggle('d-none', !INVENTORY_REFERENCE_TARGETS.has(target));
        document.getElementById('transitionReceiptGroup')?.classList.toggle('d-none', target !== 'Received');
        document.getElementById('transitionReceivedNote')?.classList.toggle('d-none', target !== 'Received');
    };

    // The unposted exit (Natig 2026-10-30, Q5): offered only after a permanent refusal of that line.
    const showUnpostedAction = (candidate) => {
        unpostedCandidate = candidate;
        document.getElementById('btnReceiveWithoutPosting')?.classList.toggle('d-none', !candidate);
    };
    const resetReceiptSurfaces = () => {
        showUnpostedAction(null);
        document.getElementById('transitionReceiptResult')?.classList.add('d-none');
        document.getElementById('transitionReceiptLines')?.replaceChildren();
        document.getElementById('formReturnTransition')?.classList.remove('d-none');
        document.getElementById('btnSubmitTransition')?.classList.remove('d-none');
        storedReceipt = null;
    };

    // The 409 asks for the stored values: they go into the fields, and an unchanged time is sent as the exact stored
    // instant, so the wall-clock field cannot turn it into another value and answer 409 again.
    const fillStoredReceipt = (failure) => {
        if (!storedValues(failure)) return;
        const details = failure.details;
        const warehouse = document.getElementById('transitionToWarehouseId');
        const location = document.getElementById('transitionToLocationId');
        setOption(warehouse, details.toWarehouseId, details.storedWarehouseName);
        placeLayers = [details.toWarehouseId];
        if (location) { location.disabled = false; setOption(location, isText(details.toLocationId) ? details.toLocationId : '', details.storedLocationName); }
        const fieldValue = localStoredValue(details.occurredAt);
        const occurredAt = document.getElementById('transitionOccurredAt');
        if (fieldValue && occurredAt) {
            occurredAt.value = fieldValue;
            storedReceipt = { fieldValue, occurredAt: details.occurredAt };
        }
    };

    // Pack §32.8: after an unknown outcome the unposted request is retried with the same key and the same body, so the
    // exit stays and the plain Submit, which would send another body under that key, leaves. Any definite answer ends it.
    const settleUnposted = (failure, intent, unposted) => {
        const unknownOutcome = Boolean(unposted) && retryable(failure);
        intent.retryBodyText = unknownOutcome ? intent.bodyText : null;
        document.getElementById('btnSubmitTransition')?.classList.toggle('d-none', unknownOutcome);
        if (unknownOutcome) showUnpostedAction(unposted);
        else if (permanentRefusal(failure)) showUnpostedAction({ shipmentLineNumber: failure.details.shipmentLineNumber, reasonCode: failure.details.inventoryCode });
        else showUnpostedAction(null);
    };

    // Checklist UI-PM-10 pattern: a hidden or disabled button drops focus to BODY and Escape does nothing.
    const restoreTransitionFocus = () => {
        const surface = document.getElementById('offcanvasReturnTransition');
        if (!surface?.classList.contains('show') || surface.contains(document.activeElement)) return;
        const candidates = ['transitionReceiptResult', 'btnReceiveWithoutPosting', 'btnSubmitTransition'];
        const target = candidates.map((id) => document.getElementById(id)).find((el) => el && !el.classList.contains('d-none'));
        target?.focus({ preventScroll: true });
    };

    const receiptPlaceMissing = () => {
        const missing = ['transitionToWarehouseId', 'transitionToLocationId'].map((id) => document.getElementById(id)).filter((field) => {
            const empty = (field?.value ?? '').trim() === '';
            field?.classList.toggle('is-invalid', empty);
            field?.setAttribute('aria-invalid', String(empty));
            return empty;
        });
        if (missing.length > 0) {
            showAlert('formReturnTransitionAlert', { status: 400, code: 'INVALID_REQUEST', reference: '' });
            missing[0]?.focus({ preventScroll: true });
        }
        return missing.length > 0;
    };

    // lines[] exists only on the Received answer (ReturnResponse, not the list), so the result is shown where it arrives.
    const postingReasonText = (reason) => {
        if (!isText(reason) || reason === '') return '';
        return Object.hasOwn(POSTING_REASON_KEY, reason) ? t(POSTING_REASON_KEY[reason]) : format(t('InventoryRefusedUnknown'), reason);
    };
    const receiptLineCells = (line) => [
        isText(line?.shipmentLineNumber) ? line.shipmentLineNumber : t('NotProvided'),
        isText(line?.inventoryPosting) && Object.hasOwn(POSTING_KEY, line.inventoryPosting) ? t(POSTING_KEY[line.inventoryPosting]) : t('NotProvided'),
        postingReasonText(line?.inventoryPostingReason),
        isText(line?.inventoryTransactionReferenceId) ? line.inventoryTransactionReferenceId : ''
    ];
    const showReceiptResult = (lines) => {
        const body = document.getElementById('transitionReceiptLines');
        if (!body) return;
        body.replaceChildren(...lines.map((line) => {
            const row = document.createElement('tr');
            receiptLineCells(line).forEach((value, index) => {
                const cell = document.createElement('td');
                if (index === 0 || index === 3) {
                    const bdi = document.createElement('bdi');
                    bdi.dir = 'ltr';
                    bdi.textContent = value;
                    cell.appendChild(bdi);
                } else {
                    cell.textContent = value;
                }
                row.appendChild(cell);
            });
            return row;
        }));
        document.getElementById('formReturnTransition')?.classList.add('d-none');
        document.getElementById('btnSubmitTransition')?.classList.add('d-none');
        showUnpostedAction(null);
        document.getElementById('transitionReceiptResult')?.classList.remove('d-none');
    };

    // TransitionReturnCommand: targetStatus + occurredAt (exact text); dispositionCode only for Dispositioned (sent as
    // typed, whitespace kept); inventoryTransactionReferenceId only for Dispositioned and omitted when empty (README A9);
    // toWarehouseId / toLocationId only for Received, the location omitted when empty (receiptPlaceMissing stops that first);
    // unpostedLines only for the unposted exit. Optional fields not listed for a target are omitted (pack §32.7).
    const buildTransitionBody = (unposted) => {
        const target = document.getElementById('transitionTarget')?.value || '';
        const when = parseLocalInput(document.getElementById('transitionOccurredAt')?.value ?? '');
        const body = { targetStatus: target, occurredAt: when ? when.toISOString() : '' };
        if (target === 'Received' && storedReceipt && document.getElementById('transitionOccurredAt')?.value === storedReceipt.fieldValue) {
            body.occurredAt = storedReceipt.occurredAt;
        }
        if (INVENTORY_REFERENCE_TARGETS.has(target)) {
            const reference = document.getElementById('transitionInventoryReference')?.value ?? '';
            if (reference !== '') body.inventoryTransactionReferenceId = reference;
        }
        if (target === 'Dispositioned') body.dispositionCode = document.getElementById('transitionDispositionCode')?.value ?? '';
        if (target === 'Received') {
            body.toWarehouseId = document.getElementById('transitionToWarehouseId')?.value ?? '';
            const location = document.getElementById('transitionToLocationId')?.value ?? '';
            if (location !== '') body.toLocationId = location;
            if (unposted) body.unpostedLines = [unposted];
        }
        return { target, bodyText: JSON.stringify(body) };
    };

    const closeTransition = () => {
        offcanvas('offcanvasReturnTransition')?.hide();
        transitionContext = null;
    };

    const requestTransition = () => {
        if (!transitionContext) return;
        if (transitionPending) { window.showToast?.(t('RequestPending'), 'warning'); return; }
        const { target } = buildTransitionBody();
        const occurredField = document.getElementById('transitionOccurredAt');
        const occurredValid = parseLocalInput(occurredField?.value ?? '') !== null;
        occurredField?.classList.toggle('is-invalid', !occurredValid);
        occurredField?.setAttribute('aria-invalid', String(!occurredValid));
        if (!occurredValid) {
            showAlert('formReturnTransitionAlert', t('OccurredAtInvalid'));
            occurredField?.focus({ preventScroll: true });
            return;
        }
        hideAlert('formReturnTransitionAlert'); // a corrected time must not leave the previous rejection on screen
        // Mirror of the annex rule only: Dispositioned needs dispositionCode length ≥ 1 (no trim; whitespace accepted).
        if (target === 'Dispositioned' && (document.getElementById('transitionDispositionCode')?.value ?? '') === '') {
            showAlert('formReturnTransitionAlert', t('ErrDispositionRequired'));
            return;
        }
        // Mirror of the business rule only: Received needs both places (400 otherwise; the backend stays authoritative).
        if (target === 'Received' && receiptPlaceMissing()) return;
        const subtext = target === 'Received' ? `${t('ConfirmTransition')} ${t('ReceivedPostsQuarantineNote')}` : t('ConfirmTransition');
        // Shared premium wrapper only (MOD-0286 (formerly MOD-0013) _GlobalConfirmation: showConfirm(title, callback, options));
        // no native dialog and no direct SweetAlert call. Title and subtext are resx text only.
        window.showConfirm?.(targetLabel(target), () => { void submitTransition(); }, {
            subtext,
            type: DANGEROUS_TARGETS.has(target) ? 'danger' : undefined,
            confirmButtonText: t('SubmitTransition')
        });
    };

    const requestReceiveWithoutPosting = () => {
        const candidate = unpostedCandidate;
        if (!transitionContext || !candidate) return;
        if (transitionPending) { window.showToast?.(t('RequestPending'), 'warning'); return; }
        if (receiptPlaceMissing()) return;
        window.showConfirm?.(t('ActionReceiveWithoutPosting'), () => { void submitTransition(candidate); }, {
            subtext: format(t('ConfirmReceiveWithoutPosting'), candidate.shipmentLineNumber),
            type: 'danger',
            confirmButtonText: t('ActionReceiveWithoutPosting')
        });
    };

    const submitTransition = async (unposted) => {
        const context = transitionContext;
        if (!context || transitionPending) return;
        hideAlert('formReturnTransitionAlert');
        const retryBodyText = unposted ? transitionIntent?.retryBodyText : null;
        const bodyText = retryBodyText || buildTransitionBody(unposted).bodyText;
        if (!transitionIntent || transitionIntent.returnId !== context.returnId) {
            transitionIntent = { returnId: context.returnId, key: uuid(), bodyText: null, blocked: false, blockedFailure: null };
        }
        if (transitionIntent.blocked) {
            showAlert('formReturnTransitionAlert', transitionIntent.blockedFailure);
            return;
        }
        transitionIntent.bodyText = bodyText;
        const intent = transitionIntent;
        const submit = document.getElementById('btnSubmitTransition');
        transitionPending = true;
        if (submit) submit.disabled = true;
        // A transition acts on a row the list is showing, so it carries the list scope.
        const url = withScope(`${endpoint}/${encodeURIComponent(context.returnId)}/transition?shipmentId=${encodeURIComponent(context.shipmentId)}`);
        try {
            const response = await fetch(url, {
                method: 'POST', credentials: 'same-origin', headers: mutationHeaders(intent.key), body: intent.bodyText
            });
            if (response.ok) {
                let result = null;
                try { result = await response.json(); } catch (_) { result = null; }
                transitionIntent = null;
                if (Array.isArray(result?.lines) && result.lines.length) showReceiptResult(result.lines);
                else closeTransition();
                window.showToast?.(t(result?.idempotentReplay === true ? 'TransitionReplayed' : 'TransitionCompleted'), 'success');
                reloadList(); // a replay snapshot is never shown as current state
                return;
            }
            handleTransitionFailure(await readFailure(response), intent, unposted);
        } catch (error) {
            console.error('[Returns] Transition request failed.', error);
            const failure = networkFailure('PERSISTENCE_UNAVAILABLE');
            showAlert('formReturnTransitionAlert', failure);
            settleUnposted(failure, intent, unposted);
        } finally {
            transitionPending = false;
            if (submit) submit.disabled = false;
            restoreTransitionFocus();
        }
    };

    const handleTransitionFailure = (failure, intent, unposted) => {
        if (failure.status === 401) { handleUnauthorized(); return; }
        if (failure.status === 403 || failure.status === 404) {
            // Close; hidden surface inert; one localized text + support reference; reload (RU-11).
            closeTransition();
            toastFailure(failure);
            reloadList();
            return;
        }
        if (failure.code === 'INVALID_RETURN_TRANSITION') {
            // Stale state: conflict text + support reference + reload (RU-17).
            closeTransition();
            toastFailure(failure);
            reloadList();
            return;
        }
        if (failure.code === 'IDEMPOTENCY_KEY_REUSED') {
            intent.blocked = true;
            intent.blockedFailure = failure;
        }
        // DISPOSITION_REQUIRED/400/415: inputs kept. 500/503: same key + identical body on the explicit retry.
        showAlert('formReturnTransitionAlert', failure);
        fillStoredReceipt(failure);
        settleUnposted(failure, intent, unposted);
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
        if (shipment && shipment.value !== appliedFilters.shipmentId) setOption(shipment, appliedFilters.shipmentId, appliedFilters.shipmentId ? t('ShipmentChosen') : '');
    };

    const applyFilters = () => {
        appliedFilters = {
            status: document.getElementById('filterStatus')?.value || '',
            shipmentId: document.getElementById('filterShipmentId')?.value ?? '' // chosen in the picker; backend validates
        };
        if (dt) window.DtDefaults?.updateVisualState?.(dt, getAppliedFilterCount());
        markViewDirty();
        reloadList();
    };

    const resetFilters = () => {
        appliedFilters = { status: '', shipmentId: '' };
        syncFilterControls();
        if (dt) window.DtDefaults?.updateVisualState?.(dt, getAppliedFilterCount());
        markViewDirty();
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
    const currentView = () => ({
        layout: 'r10',
        columns: Object.fromEntries(VIEW_COLUMNS.map((name, index) => [name, dt.column(index + 1).visible()])),
        order: dt.order().map(([index, dir]) => [VIEW_COLUMNS[Number(index) - 1] || '', dir]).filter(([name]) => name),
        search: dt.search(),
        filters: Object.assign({}, appliedFilters)
    });

    const setSaveViewVisible = (visible) => {
        document.querySelector('.dt-save-filter-btn')?.classList.toggle('d-none', !visible);
    };

    const markViewDirty = () => { if (saveViewArmed) setSaveViewVisible(true); };

    const viewDefinition = (record) => record?.viewDefinition || record?.ViewDefinition || null;
    const viewId = (record) => record?.id || record?.Id || record?.viewId || record?.ViewId || null;

    const loadDefaultView = async () => {
        defaultViewRecord = null;
        if (!personalizationClient?.getViews) return null;
        try {
            const views = await personalizationClient.getViews(personalizationContext.moduleKey, personalizationContext.pageKey);
            const items = Array.isArray(views) ? views : (views?.data || views?.Data || []);
            defaultViewRecord = Array.isArray(items)
                ? (items.find((v) => v?.isDefault === true || v?.IsDefault === true) || items[0] || null) : null;
            const definition = viewDefinition(defaultViewRecord);
            return typeof definition === 'string' ? JSON.parse(definition) : definition;
        } catch (error) {
            if (!error?.authHandled) console.error('[Returns SaveView] Failed to load saved views.', error);
            return null;
        }
    };

    const applyView = (view) => {
        if (!dt || !view || typeof view !== 'object') return;
        // VER F-5: only an r10 view carries named columns; a view saved before DL-4 keeps its filters, not its columns or order.
        const named = view.layout === 'r10' && view.columns && typeof view.columns === 'object';
        if (named) {
            VIEW_COLUMNS.forEach((name, index) => {
                if (name === 'customer' && !permissions.canReadCustomers) return;
                if (typeof view.columns[name] === 'boolean') dt.column(index + 1).visible(view.columns[name], false);
            });
        }
        const filters = view.filters && typeof view.filters === 'object' ? view.filters : {};
        appliedFilters = {
            status: isText(filters.status) ? filters.status : '',
            shipmentId: isText(filters.shipmentId) ? filters.shipmentId : ''
        };
        syncFilterControls();
        if (named && Array.isArray(view.order)) {
            const order = view.order.map(([name, dir]) => [VIEW_COLUMNS.indexOf(name) + 1, dir === 'desc' ? 'desc' : 'asc']).filter(([index]) => index > 0);
            if (order.length) dt.order(order);
        }
        if (isText(view.search)) dt.search(view.search);
        try { dt.columns.adjust(); dt.responsive?.recalc?.(); } catch (_) { /* layout only */ }
        window.DtDefaults?.updateVisualState?.(dt, getAppliedFilterCount());
    };

    const saveView = async () => {
        if (!dt || !personalizationClient?.saveView) return;
        const payload = {
            moduleKey: personalizationContext.moduleKey,
            pageKey: personalizationContext.pageKey,
            viewName: t('SaveView'),
            viewDefinition: currentView(),
            isDefault: true,
            visibility: 'private'
        };
        try {
            const existingId = viewId(defaultViewRecord);
            const saved = existingId
                ? await personalizationClient.updateView(existingId, payload)
                : await personalizationClient.saveView(payload);
            defaultViewRecord = saved && typeof saved === 'object' ? (saved.data || saved.Data || saved) : payload;
            setSaveViewVisible(false);
            window.showToast?.(t('RecordSaved'), 'success');
        } catch (error) {
            if (error?.authHandled) return;
            console.error('[Returns SaveView] Failed to save the view.', error);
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
        if (savedView?.filters) {
            appliedFilters = {
                status: isText(savedView.filters.status) ? savedView.filters.status : '',
                shipmentId: isText(savedView.filters.shipmentId) ? savedView.filters.shipmentId : ''
            };
        }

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
                action: () => { void saveView(); }
            }
        };
        // Toolbar: Add (only with create + shipments.read), filter, Save View, column visibility. No export and no import.
        const buttons = window.DtDefaults.exportButtons(permissions.canCreate ? t('AddNewReturns') : '', {}, extraButtons,
            { exportColumns: [], colvisColumns })
            .filter((feature) => !feature?.buttons?.some?.((button) => String(button?.className || '').includes('dt-export-collection-btn')));

        dt = new DataTable(tableEl, window.DtDefaults.create({
            serverSide: false,
            stateSave: false,
            processing: false,
            // DataTables 2 keeps the ajax function's return value as its jqXHR and calls .abort() on reload; an async
            // function returns a Promise (no abort), so ajax.reload() threw and the list never reloaded. Return nothing.
            ajax: (data, callback) => { void loadReturns(data, callback); },
            order: [[1, 'desc']],
            colReorder: { columns: ':gt(0):not(:last-child)' },
            responsive: { details: { type: 'column', target: 0 } },
            columns: [
                { data: null, defaultContent: '', className: 'control', orderable: false, searchable: false },
                { data: 'rmaNumber', render: (value, type) => (type === 'display' ? (isText(value) && value ? ltr(value) : notProvided()) : (isText(value) ? value : '')) },
                { data: 'customer', orderable: false, searchable: false, visible: permissions.canReadCustomers, render: renderCustomer },
                { data: 'shipmentId', render: renderCopyable },
                { data: 'status', render: renderStatus },
                { data: null, orderable: false, searchable: false, className: 'cell-fit text-end pe-3 all', render: (_v, type, row) => (type === 'display' ? renderActions(row) : '') }
            ],
            buttons,
            language: { emptyTable: t('EmptyState'), zeroRecords: t('EmptyState') },
            initComplete: function () {
                mountInlineFilter();
                setupFilterSelect();
                syncFilterControls();
                if (savedView) applyView(savedView);
                if (!permissions.canCreate) document.querySelectorAll('.add-new').forEach((el) => el.remove());
                document.querySelector('.add-new')?.addEventListener('click', (event) => { event.preventDefault(); openCreate(); });
                window.DtDefaults.updateVisualState?.(this.api(), getAppliedFilterCount());
                // Armed only after the saved view is applied; events raised while applying it do not mark the view dirty.
                saveViewArmed = true;
            },
            drawCallback: function () {
                window.DtDefaults.updateVisualState?.(this.api(), getAppliedFilterCount());
                if (listState === 'skeleton') setListState('skeleton'); // keep the first-load skeleton through DataTables' empty first draw
            }
        }));

        dt.on('column-visibility.dt order.dt search.dt column-reorder.dt columns-reordered.dt', () => {
            window.DtDefaults.updateVisualState?.(dt, getAppliedFilterCount());
            markViewDirty();
        });
    };

    // ─── Events ──────────────────────────────────────────────────────────────
    const bindEvents = () => {
        document.getElementById('btnFilterApply')?.addEventListener('click', applyFilters);
        document.getElementById('btnFilterReset')?.addEventListener('click', (event) => { event.preventDefault(); resetFilters(); });
        document.getElementById('btnReturnsRetry')?.addEventListener('click', () => {
            if (!dt) { void initDataTable(); return; }
            setListState(loadedOnce ? 'table' : 'skeleton');
            reloadList();
        });

        tableEl?.addEventListener('click', (event) => {
            const quick = event.target.closest('.js-quick-view');
            if (quick) { event.preventDefault(); openQuickView(quick.dataset.returnId); return; }
            const transition = event.target.closest('.js-transition');
            if (transition) { event.preventDefault(); openTransition(transition.dataset.returnId, transition.dataset.targetStatus); }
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
                console.error('[Returns] Copy failed.', error);
                window.showToast?.(t('ErrorOccurred'), 'error');
            }
        });

        // r10 §35.3: choosing a shipment in the picker runs the resolve with its stale-response guard (RU-10).
        const shipmentSelect = document.getElementById('returnShipmentId');
        shipmentPicker(shipmentSelect, false);
        shipmentPicker(document.getElementById('filterShipmentId'), true);
        initPlacePickers();
        const onShipmentChange = () => { clearResolvedShipment(); void resolveShipment(); };
        if (window.jQuery && shipmentSelect) window.jQuery(shipmentSelect).on('change', onShipmentChange);
        else shipmentSelect?.addEventListener('change', onShipmentChange);
        document.getElementById('returnLinesBody')?.addEventListener('change', (event) => {
            const select = event.target.closest('.js-line-select');
            if (!select) return;
            const quantity = select.closest('.return-line-row')?.querySelector('.js-line-quantity');
            if (quantity) {
                quantity.disabled = !select.checked;
                if (select.checked) quantity.focus();
            }
        });
        document.getElementById('btnAddEvidence')?.addEventListener('click', addEvidenceRow);
        evidenceList()?.addEventListener('click', (event) => {
            const remove = event.target.closest('.js-remove-evidence');
            if (!remove) return;
            event.preventDefault();
            remove.closest('.return-evidence-row')?.remove();
            document.getElementById('btnAddEvidence')?.focus();
        });
        document.getElementById('btnSaveReturn')?.addEventListener('click', () => { void submitCreate(); });

        document.getElementById('transitionTarget')?.addEventListener('change', syncTransitionTarget);
        document.getElementById('btnReceiveWithoutPosting')?.addEventListener('click', requestReceiveWithoutPosting);
        document.getElementById('btnSubmitTransition')?.addEventListener('click', requestTransition);
        ['formReturn', 'formReturnTransition'].forEach((id) => {
            document.getElementById(id)?.addEventListener('submit', (event) => event.preventDefault());
        });

        // Hidden surfaces are inert and not keyboard-reachable; late responses never re-open them (pack §32.8).
        ['offcanvasCreateEdit', 'offcanvasDetailsPreview', 'offcanvasReturnTransition'].forEach((id) => {
            const el = document.getElementById(id);
            if (!el) return;
            el.inert = true;
            el.addEventListener('show.bs.offcanvas', () => { el.inert = false; });
            el.addEventListener('hidden.bs.offcanvas', () => {
                el.inert = true;
                if (id === 'offcanvasReturnTransition') transitionContext = null;
                if (id === 'offcanvasCreateEdit') {
                    clearResolvedShipment();
                    restoreCreateOpener();
                }
            });
            if (id === 'offcanvasReturnTransition') el.addEventListener('shown.bs.offcanvas', focusTransitionField);
        });
    };

    return {
        adoptCompany,
        failureText, readFailure, permanentRefusal, receiptLineCells, buildTransitionBody, bindEvents, loadReturns, openTransition,
        init: function () {
            syncL10n();
            bindEvents();
            void initDataTable();
        }
    };
})();

document.addEventListener('DOMContentLoaded', () => ReturnsList.init());
