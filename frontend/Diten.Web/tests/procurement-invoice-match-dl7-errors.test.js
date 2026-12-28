// MOD-0143 DL-7 (AC-X10, AC-X13; owner decisions D-03, H-5, J-2, UU-2): the two new refusals are shown as page text, measured
// on the PRODUCTION scripts mounted in jsdom.
//   - Details (details.js) and the queue's resolve path (index.js): a 403 that carries INVOICE_SELF_RESOLUTION_FORBIDDEN is the
//     segregation-of-duties rule — its explanation, not "access denied"; the mapped code is read BEFORE the status code. A 403
//     with an unmapped code is still access denied.
//   - 422 PO_NOT_INVOICEABLE shows its page text on "Match", on the Details resolve form and on the queue's resolve path.
// The raw code never reaches the user.
const fs = require('fs');
const path = require('path');

const root = path.resolve(__dirname, '..');
const detailsScript = fs.readFileSync(path.join(root, 'wwwroot/assets/js/Procurement/InvoiceMatch/details.js'), 'utf8');
const indexScript = fs.readFileSync(path.join(root, 'wwwroot/assets/js/Procurement/InvoiceMatch/index.js'), 'utf8');
const flush = () => new Promise((resolve) => setTimeout(resolve, 0));

const WORDS = {
    GatewayError: 'TXT:GatewayError',
    AccessDenied: 'TXT:AccessDenied',
    Unauthorized: 'TXT:Unauthorized',
    ErrorOccurred: 'TXT:ErrorOccurred',
    ErrorInvalidState: 'TXT:ErrorInvalidState',
    ErrorSelfResolutionForbidden: 'TXT:ErrorSelfResolutionForbidden',
    ErrorPoNotInvoiceable: 'TXT:ErrorPoNotInvoiceable'
};

function respond(status, body) {
    return {
        ok: status >= 200 && status < 300,
        status,
        json: async () => {
            if (typeof body === 'string') throw new SyntaxError('Unexpected token');
            return body;
        }
    };
}

function errorsOf(toast) {
    return toast.mock.calls.filter((c) => c[1] === 'error').map((c) => c[0]);
}

// ── Details (details.js) ──────────────────────────────────────────────────────────────────────────────────────────────
async function details(actionResponse, buttonId) {
    document.body.innerHTML = `<div class="invoice-match-details" data-invoice-id="INV-1" data-exception-id="EXC-1"></div>
        <button id="btnRunMatch"></button><button id="btnResolveException"></button>
        <script id="invoice-match-details-l10n" type="application/json">${JSON.stringify(WORDS)}</script>`;
    const toast = vi.fn();
    window.showToast = toast;
    window.showConfirm = (message, onConfirm) => onConfirm('approve');
    vi.stubGlobal('fetch', vi.fn(async (url, init) => {
        if (!init || !init.method || init.method === 'GET') return respond(200, { data: { items: [] } });
        return actionResponse;
    }));
    new Function(detailsScript)();
    await flush();
    document.getElementById(buttonId).click();
    for (let i = 0; i < 4; i++) await flush();
    const errors = errorsOf(toast);
    expect(errors).toHaveLength(1);
    return errors[0];
}

// ── the queue (index.js): the shared list component is stubbed; the row's resolve action is the production code ──────────
async function queueResolve(actionResponse) {
    document.body.innerHTML = '<table class="datatables-invoice-match"></table>'
        + '<script id="invoice-match-page-flags" type="application/json">{"resolve":true}</script>';
    window.L10n = Object.assign({}, WORDS);
    window.API = { procurement: 'http://gateway.test' };
    let options = null;
    window.DitenDataTable = {
        createList: vi.fn(async (o) => { options = o; return { reload: vi.fn() }; }),
        renderActions: () => '',
        getAuthHeaders: () => ({ 'Content-Type': 'application/json' })
    };
    const toast = vi.fn();
    window.showToast = toast;
    window.showConfirm = (message, onConfirm) => onConfirm('approve');
    vi.stubGlobal('fetch', vi.fn(async () => actionResponse));
    new Function(indexScript)();
    document.dispatchEvent(new Event('DOMContentLoaded'));
    for (let i = 0; i < 4; i++) await flush();
    expect(options).not.toBeNull();
    options.actions.onRowAction.resolve({ row: { exceptionId: 'EXC-1', invoiceId: 'INV-1' } });
    for (let i = 0; i < 4; i++) await flush();
    const errors = errorsOf(toast);
    expect(errors).toHaveLength(1);
    return errors[0];
}

describe('InvoiceMatch DL-7 — segregation of duties and the not-invoiceable order are page text (AC-X10, AC-X13)', () => {
    afterEach(() => {
        vi.unstubAllGlobals();
        delete window.showToast;
        delete window.showConfirm;
        delete window.L10n;
        delete window.API;
        delete window.DitenDataTable;
        document.body.innerHTML = '';
    });

    it('Details resolve: 403 INVOICE_SELF_RESOLUTION_FORBIDDEN shows the explanation, not access denied', async () => {
        const text = await details(respond(403, { success: false, errors: ['INVOICE_SELF_RESOLUTION_FORBIDDEN'] }), 'btnResolveException');
        expect(text).toBe('TXT:ErrorSelfResolutionForbidden');
        expect(text).not.toContain('INVOICE_SELF_RESOLUTION_FORBIDDEN');
    });

    it('Details: a 403 with an unmapped code or no body is still access denied', async () => {
        expect(await details(respond(403, { errors: ['FORBIDDEN'] }), 'btnResolveException')).toBe('TXT:AccessDenied');
        expect(await details(respond(403, 'not json'), 'btnRunMatch')).toBe('TXT:AccessDenied');
    });

    it('Details "Match" and the resolve form: 422 PO_NOT_INVOICEABLE shows its page text', async () => {
        for (const button of ['btnRunMatch', 'btnResolveException']) {
            const text = await details(respond(422, { success: false, errors: ['PO_NOT_INVOICEABLE'] }), button);
            expect(text).toBe('TXT:ErrorPoNotInvoiceable');
            expect(text).not.toContain('PO_NOT_INVOICEABLE');
        }
    });

    it('queue resolve: 403 INVOICE_SELF_RESOLUTION_FORBIDDEN shows the explanation, not access denied', async () => {
        const text = await queueResolve(respond(403, { success: false, errors: ['INVOICE_SELF_RESOLUTION_FORBIDDEN'] }));
        expect(text).toBe('TXT:ErrorSelfResolutionForbidden');
    });

    it('queue resolve: a 403 with an unmapped code is still access denied', async () => {
        expect(await queueResolve(respond(403, { errors: ['FORBIDDEN'] }))).toBe('TXT:AccessDenied');
    });

    it('queue resolve: 422 PO_NOT_INVOICEABLE shows its page text', async () => {
        expect(await queueResolve(respond(422, { success: false, errors: ['PO_NOT_INVOICEABLE'] }))).toBe('TXT:ErrorPoNotInvoiceable');
    });
});
