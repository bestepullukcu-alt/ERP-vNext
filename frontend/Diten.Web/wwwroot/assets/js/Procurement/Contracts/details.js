'use strict';

// MOD-0144 Contracting Details — contract lifecycle actions (activate / terminate). State-changing calls go
// through the same-origin controller proxy (/Contracts/...), which keeps the Idempotency-Key server-side.
// Confirmations use the premium shared helpers (window.showConfirm/showToast, premium-modal-standard MOD-0013).
(function () {
    const root = document.querySelector('.contracts-details');
    if (!root) return;
    const contractId = root.getAttribute('data-contract-id');
    if (!contractId) return;

    const L = Object.assign({}, window.L10n || {});
    try {
        const l10nPayload = document.getElementById('contracts-details-l10n');
        if (l10nPayload) Object.assign(L, JSON.parse(l10nPayload.textContent || '{}'));
    } catch (e) { console.error('[Contracts Details] L10n payload parse failed.', e); }
    const enc = encodeURIComponent(contractId);
    const toast = (msg, type) => window.showToast?.(msg, type);

    // WP-PROC-COMMON-01 DL-1: Procurement error codes are never shown raw — each maps to a page resource
    // (ContractsIndex.*.resx). An unmapped code, free text or a non-JSON body shows the shared GatewayError text;
    // 403 is AccessDenied, 401 is Unauthorized.
    const ERROR_CODE_KEYS = {
        INVALID_STATE: 'ErrorInvalidState',
        NOT_FOUND: 'ErrorNotFound',
        UNKNOWN_REFERENCE: 'ErrorUnknownReference',
        VALIDATION_FAILED: 'ErrorValidationFailed',
        DUPLICATE_CLAUSE: 'ErrorDuplicateClause',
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

    // ── Activate (Draft/InReview → Active; approval trail via MOD-0023) ──
    document.getElementById('btnActivateContract')?.addEventListener('click', () => {
        window.showConfirm?.(L.ConfirmActivate || L.AreYouSure, async () => {
            try {
                const res = await fetch(`/Contracts/activate/${enc}`, { method: 'POST', credentials: 'same-origin' });
                if (!res.ok) { toast(await readErrors(res), 'error'); return; }
                toast(L.ActivateSuccess || L.RecordSaved, 'success');
                setTimeout(() => window.location.reload(), 900);
            } catch (error) {
                console.error(error);
                toast(L.ErrorOccurred, 'error');
            }
        }, { type: 'question', confirmButtonText: L.ActionActivate });
    });

    // ── Terminate (Active → Terminated) ──
    document.getElementById('btnTerminateContract')?.addEventListener('click', () => {
        window.showConfirm?.(L.ConfirmTerminate || L.AreYouSure, async () => {
            try {
                const res = await fetch(`/Contracts/terminate/${enc}`, { method: 'POST', credentials: 'same-origin' });
                if (!res.ok) { toast(await readErrors(res), 'error'); return; }
                toast(L.TerminateSuccess || L.RecordSaved, 'success');
                setTimeout(() => window.location.reload(), 900);
            } catch (error) {
                console.error(error);
                toast(L.ErrorOccurred, 'error');
            }
        }, { type: 'danger', confirmButtonText: L.ActionTerminate });
    });
})();
