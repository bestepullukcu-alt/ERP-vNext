'use strict';

// MOD-0141 Purchase Order Details — approve lifecycle action (Draft → Approved).
// State-changing call goes through the same-origin controller proxy (/PurchaseOrders/approve/{id}), which keeps the
// Idempotency-Key server-side. Confirmation uses the premium shared helpers (window.showConfirm/showToast,
// premium-modal-standard MOD-0013).
(function () {
    const root = document.querySelector('.purchase-order-details');
    if (!root) return;
    const poId = root.getAttribute('data-po-id');
    if (!poId) return;

    const L = Object.assign({}, window.L10n || {});
    try {
        const l10nPayload = document.getElementById('purchase-order-details-l10n');
        if (l10nPayload) Object.assign(L, JSON.parse(l10nPayload.textContent || '{}'));
    } catch (e) { console.error('[PurchaseOrder Details] L10n payload parse failed.', e); }
    const enc = encodeURIComponent(poId);
    const toast = (msg, type) => window.showToast?.(msg, type);

    // WP-PROC-COMMON-01 DL-1: Procurement error codes are never shown raw — each maps to a page resource
    // (PurchaseOrdersIndex.*.resx). An unmapped code, free text or a non-JSON body shows the shared GatewayError text;
    // 403 is AccessDenied, 401 is Unauthorized.
    const ERROR_CODE_KEYS = {
        INVALID_STATE: 'ErrorInvalidState',
        NOT_FOUND: 'ErrorNotFound',
        UNKNOWN_REFERENCE: 'ErrorUnknownReference',
        VALIDATION_FAILED: 'ErrorValidationFailed',
        SUPPLIER_NOT_TRANSACTABLE: 'ErrorSupplierNotTransactable'
    };
    const errorText = (value) => {
        const key = ERROR_CODE_KEYS[String(value ?? '').trim()];
        return (key && L[key]) || L.GatewayError || L.ErrorOccurred || '';
    };
    const readErrors = async (res) => {
        if (res?.status === 403) return L.AccessDenied || L.ErrorOccurred || '';
        if (res?.status === 401) return L.Unauthorized || L.ErrorOccurred || '';
        try {
            const body = await res.json();
            const errs = body?.errors || body?.Errors;
            if (Array.isArray(errs) && errs.length) return [...new Set(errs.map(errorText).filter(Boolean))].join(' ');
            const code = body?.error?.code || body?.data?.error?.code;
            if (code) return errorText(code);
        } catch (e) { }
        return L.GatewayError || L.ErrorOccurred || '';
    };

    // ── Approve (Draft → Approved) ──
    const approveBtn = document.getElementById('btnApprovePo');
    approveBtn?.addEventListener('click', () => {
        window.showConfirm?.(L.ConfirmApprove || L.AreYouSure, async () => {
            try {
                const res = await fetch(`/PurchaseOrders/approve/${enc}`, { method: 'POST', credentials: 'same-origin' });
                if (!res.ok) { toast(await readErrors(res), 'error'); return; }
                toast(L.ApproveSuccess || L.RecordSaved, 'success');
                setTimeout(() => window.location.reload(), 900);
            } catch (error) {
                console.error(error);
                toast(L.ErrorOccurred, 'error');
            }
        }, { type: 'question', confirmButtonText: L.ActionApprove });
    });
})();
