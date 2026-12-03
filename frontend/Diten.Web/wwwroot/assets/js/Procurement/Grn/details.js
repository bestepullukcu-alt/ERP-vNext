'use strict';

// MOD-0142 Receiving (GRN) Details — the Reverse lifecycle action (ASSUMPTION-GRN-02).
// The state-changing call goes through the same-origin controller proxy (/Grn/reverse/{id}), which keeps the
// Idempotency-Key server-side. Confirmation uses the premium shared helpers (window.showConfirm/showToast,
// premium-modal-standard MOD-0013). A Posted GRN is corrected by an INVENTORY REVERSAL, never by an edit.
(function () {
    const root = document.querySelector('.grn-details');
    if (!root) return;
    const grnId = root.getAttribute('data-grn-id');
    if (!grnId) return;

    const L = Object.assign({}, window.L10n || {});
    try {
        const l10nPayload = document.getElementById('grn-details-l10n');
        if (l10nPayload) Object.assign(L, JSON.parse(l10nPayload.textContent || '{}'));
    } catch (e) { console.error('[Grn Details] L10n payload parse failed.', e); }
    const enc = encodeURIComponent(grnId);
    const toast = (msg, type) => window.showToast?.(msg, type);

    // WP-PROC-COMMON-01 DL-1: Procurement error codes are never shown raw — each maps to a page resource
    // (GrnIndex.*.resx). An unmapped code, free text or a non-JSON body shows the shared GatewayError text;
    // 403 is AccessDenied, 401 is Unauthorized.
    const ERROR_CODE_KEYS = {
        CONFLICT: 'ErrorConflict',
        INVALID_STATE: 'ErrorInvalidState',
        NOT_FOUND: 'ErrorNotFound',
        UNKNOWN_GRN: 'ErrorUnknownGrn',
        UNKNOWN_ITEM: 'ErrorUnknownItem',
        UNKNOWN_PO: 'ErrorUnknownPo',
        VALIDATION_FAILED: 'ErrorValidationFailed'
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

    // ── Reverse ──
    const reverseBtn = document.getElementById('btnReverseGrn');
    reverseBtn?.addEventListener('click', () => {
        window.showConfirm?.(L.ConfirmReverse || L.AreYouSure, async () => {
            try {
                const res = await fetch(`/Grn/reverse/${enc}`, { method: 'POST', credentials: 'same-origin' });
                if (!res.ok) { toast(await readErrors(res), 'error'); return; }
                toast(L.ReverseSuccess || L.RecordSaved, 'success');
                setTimeout(() => window.location.reload(), 900);
            } catch (error) {
                console.error(error);
                toast(L.ErrorOccurred, 'error');
            }
        }, { type: 'danger', confirmButtonText: L.ActionReverse });
    });
})();
