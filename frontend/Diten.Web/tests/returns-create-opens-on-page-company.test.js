// MOD-0186 CT-T2 (DL-6 live tour 01, docs/records/audits/2026-12/mod-0186-dl6/ct-canli-tur-01.md §4.1): the "New Return"
// panel opened on the FIRST company of the list (AZERBAIJAN RO) instead of the one chosen on the page (GMG). The fill marks
// the choice with option.selected, and openCreate's form.reset() returns a select to its first option. Measured on the
// PRODUCTION script (wwwroot/assets/js/SupplyChain/Returns/index.js), mounted in jsdom with the page's real ids and opened
// through the real Add button.
const fs = require('fs');
const path = require('path');

const root = path.resolve(__dirname, '..');
const script = fs.readFileSync(path.join(root, 'wwwroot/assets/js/SupplyChain/Returns/index.js'), 'utf8');
const flush = () => new Promise((resolve) => setTimeout(resolve, 0));

const FIRST = '11111111-0000-0000-0000-000000000001';
const PAGE = '22222222-0000-0000-0000-000000000002';
const THIRD = '33333333-0000-0000-0000-000000000003';
const ENTITIES = [
    { legalEntityId: FIRST, displayName: 'AZERBAIJAN RO' },
    { legalEntityId: PAGE, displayName: 'GMG' },
    { legalEntityId: THIRD, displayName: 'DITEN TR' }
];

async function mount(scope) {
    document.body.innerHTML = `
        <div id="returnsCompanyScope" data-legal-entity-id="${scope}"></div>
        <script id="returns-permissions" type="application/json">{"canCreate":true}</script>
        <button type="button" class="add-new">Add</button>
        <table class="datatables-returns"></table>
        <div class="offcanvas" id="offcanvasCreateEdit">
            <form id="formReturn">
                <select id="formLegalEntity"></select>
                <select id="returnShipmentId"></select>
            </form>
        </div>`;
    window.DtDefaults = { create: (options) => options, exportButtons: () => [], showError: vi.fn(), updateVisualState: () => {} };
    const shown = vi.fn();
    vi.stubGlobal('bootstrap', { Offcanvas: { getOrCreateInstance: () => ({ show: shown, hide: () => {} }) } });
    // DataTables stand-in: the page's initComplete wires the Add button; nothing else of the table is under test here.
    vi.stubGlobal('DataTable', function (_el, options) {
        options.initComplete.call({ api: () => ({}) });
        return { on: () => {} };
    });
    vi.stubGlobal('fetch', vi.fn(async (url) => {
        if (String(url).startsWith('/SupplyChain/api/legal-entities')) return { ok: true, status: 200, json: async () => ENTITIES };
        return { ok: false, status: 404, json: async () => ({}), headers: { get: () => '' } };
    }));
    const starts = [];
    const add = document.addEventListener;
    document.addEventListener = (type, fn, options) => (type === 'DOMContentLoaded' ? starts.push(fn) : add.call(document, type, fn, options));
    let page;
    try { page = new Function(`${script}\n;return ReturnsList;`)(); } finally { document.addEventListener = add; }
    starts.forEach((start) => start());
    for (let i = 0; i < 6; i++) await flush();
    return { page, shown };
}

const company = () => document.getElementById('formLegalEntity');
const openCreate = () => document.querySelector('.add-new').click();

describe('MOD-0186 Returns — the create panel opens on the page company (CT-T2)', () => {
    afterEach(() => {
        vi.unstubAllGlobals();
        delete window.DtDefaults;
        document.body.innerHTML = '';
    });

    it('opens on the company chosen on the page, not the first of the list', async () => {
        const { shown } = await mount(PAGE);
        expect(company().options).toHaveLength(3);
        openCreate();
        expect(shown).toHaveBeenCalledTimes(1);
        expect(company().value).toBe(PAGE);
    });

    it('a company changed in a previous panel does not carry over: the next panel opens on the page company again', async () => {
        await mount(PAGE);
        openCreate();
        company().value = THIRD;
        openCreate();
        expect(company().value).toBe(PAGE);
    });

    it('follows the scope when it moves without a reload (adoptCompany), not the company at fill time', async () => {
        const { page } = await mount(PAGE);
        page.adoptCompany(THIRD);
        openCreate();
        expect(company().value).toBe(THIRD);
    });

    it('a scope the list does not hold keeps the reset (first company), never an empty select', async () => {
        await mount('44444444-0000-0000-0000-000000000004');
        openCreate();
        expect(company().value).toBe(FIRST);
    });
});
