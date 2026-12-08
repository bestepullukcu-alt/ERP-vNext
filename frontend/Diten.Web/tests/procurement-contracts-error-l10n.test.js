// WP-PROC-COMMON-01 DL-1 (MOD-0144 DL-2, AC-B1…AC-B3): the Contracts Details actions never show a Procurement error code
// raw. Measured on the PRODUCTION script (wwwroot/assets/js/Procurement/Contracts/details.js) mounted in jsdom: each
// mapped code shows the page text from the L10n payload; an unmapped code, free text and a non-JSON body show the
// shared GatewayError text; a 403 shows AccessDenied.
const fs = require('fs');
const path = require('path');

const root = path.resolve(__dirname, '..');
const script = fs.readFileSync(path.join(root, 'wwwroot/assets/js/Procurement/Contracts/details.js'), 'utf8');
const flush = () => new Promise((resolve) => setTimeout(resolve, 0));

const MAPPED = {
    'INVALID_STATE': 'ErrorInvalidState',
    'NOT_FOUND': 'ErrorNotFound',
    'UNKNOWN_REFERENCE': 'ErrorUnknownReference',
    'VALIDATION_FAILED': 'ErrorValidationFailed',
    'DUPLICATE_CLAUSE': 'ErrorDuplicateClause',
    'SUPPLIER_NOT_TRANSACTABLE': 'ErrorSupplierNotTransactable'
};
const WORDS = Object.assign(
    { GatewayError: 'TXT:GatewayError', AccessDenied: 'TXT:AccessDenied', Unauthorized: 'TXT:Unauthorized', ErrorOccurred: 'TXT:ErrorOccurred' },
    Object.fromEntries(Object.values(MAPPED).map((key) => [key, `TXT:${key}`])));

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

async function mount(actionResponse) {
    document.body.innerHTML = `<div class="contracts-details" data-contract-id="CON-1"></div><button id="btnActivateContract"></button>
        <script id="contracts-details-l10n" type="application/json">${JSON.stringify(WORDS)}</script>`;
    const toast = vi.fn();
    window.showToast = toast;
    window.showConfirm = (message, onConfirm) => onConfirm('approve');
    const fetchMock = vi.fn(async (url, init) => {
        if (!init || !init.method || init.method === 'GET') return respond(200, { data: { items: [] } });
        return actionResponse;
    });
    vi.stubGlobal('fetch', fetchMock);
    new Function(script)();
    await flush();
    return toast;
}

async function act(response, buttonId = 'btnActivateContract') {
    const toast = await mount(response);
    document.getElementById(buttonId).click();
    for (let i = 0; i < 4; i++) await flush();
    const errors = toast.mock.calls.filter((c) => c[1] === 'error').map((c) => c[0]);
    expect(errors).toHaveLength(1);
    return errors[0];
}

describe('Contracts Details — Procurement error codes are shown as page text (WP-PROC-COMMON-01 DL-1)', () => {
    afterEach(() => {
        vi.unstubAllGlobals();
        delete window.showToast;
        delete window.showConfirm;
        document.body.innerHTML = '';
    });

    it.each(Object.entries(MAPPED))('%s → %s', async (code, key) => {
        const text = await act(respond(422, { success: false, errors: [code] }));
        expect(text).toBe(`TXT:${key}`);
        expect(text).not.toContain(code);
    });

    it('an unmapped code and validator free text show the general text, never the raw value', async () => {
        expect(await act(respond(409, { success: false, errors: ['SOMETHING_NEW'] }))).toBe('TXT:GatewayError');
        const text = await act(respond(400, { success: false, errors: ["'Lines' must not be empty."] }));
        expect(text).toBe('TXT:GatewayError');
    });

    it('a non-JSON body shows the general text and a 403 shows access denied', async () => {
        expect(await act(respond(500, 'upstream exploded at line 42'))).toBe('TXT:GatewayError');
        expect(await act(respond(403, { errors: ['FORBIDDEN'] }))).toBe('TXT:AccessDenied');
    });
});
