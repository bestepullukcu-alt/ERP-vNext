// MOD-0184 (live 2026-12-04, owner decision BBB-3; WP-0184-DL3 Ek A): on /SupplyChain/Carriers with the filter company GMG,
// "Add Carrier" opened the create panel on the FIRST company of the list (AZERBAIJAN RO). The fill marks the choice with
// option.selected, and showCreate's form.reset() returns a select to its first option. Measured on the PRODUCTION script
// (wwwroot/assets/js/SupplyChain/Carriers/index.js), mounted in jsdom with the page's real ids, the scope moved through the
// real filter Apply button and the panel opened through the real Add button. Same approach as MOD-0186 Returns (adc6d29c9)
// and MOD-0187 Claims (e16def18a).
const fs = require('fs');
const path = require('path');

const root = path.resolve(__dirname, '..');
const script = fs.readFileSync(path.join(root, 'wwwroot/assets/js/SupplyChain/Carriers/index.js'), 'utf8');
const flush = () => new Promise((resolve) => setTimeout(resolve, 0));

const FIRST = '11111111-0000-0000-0000-000000000001';
const PAGE = '22222222-0000-0000-0000-000000000002';
const THIRD = '33333333-0000-0000-0000-000000000003';
const ENTITIES = [
    { legalEntityId: FIRST, displayName: 'AZERBAIJAN RO' },
    { legalEntityId: PAGE, displayName: 'GMG' },
    { legalEntityId: THIRD, displayName: 'DITEN TR' }
];

// jQuery stand-in for the calls the page makes (select2 setup, val, trigger, hasClass); it reads and writes the real DOM.
const jq = (selector) => {
    const el = typeof selector === 'string' ? document.querySelector(selector) : selector;
    const api = {
        hasClass: (name) => !!el?.classList?.contains(name),
        select2: () => api,
        trigger: () => api,
        val: (value) => {
            if (value === undefined) return el?.multiple ? [] : (el?.value ?? '');
            if (el && !el.multiple && !Array.isArray(value)) el.value = value;
            return api;
        }
    };
    return api;
};

async function mount(permissions = { canCreate: true }) {
    document.body.innerHTML = `
        <script id="carrier-permissions" type="application/json">${JSON.stringify(permissions)}</script>
        <div class="collapse" id="inlineFilterCollapse">
            <select id="filterStatus"></select>
            <select id="filterLegalEntity"></select>
            <button type="button" id="btnFilterApply">Apply</button>
        </div>
        <button type="button" class="add-new">Add</button>
        <table class="datatables-carriers"></table>
        <div class="offcanvas" id="offcanvasCreateEdit">
            <div id="formCarrierAlert" class="alert d-none"></div>
            <form id="formCarrier">
                <select id="formLegalEntity" required></select>
                <input id="carrierCode" />
                <input id="displayName" />
                <select id="supportedModes" multiple><option value="Road">Road</option></select>
                <input id="externalReference" />
            </form>
        </div>`;
    window.DtDefaults = { create: (options) => options, exportButtons: () => [], showError: vi.fn(), updateVisualState: () => {} };
    const shown = vi.fn();
    vi.stubGlobal('$', jq);
    vi.stubGlobal('bootstrap', {
        Offcanvas: { getOrCreateInstance: () => ({ show: shown, hide: () => {} }), getInstance: () => null },
        Collapse: { getOrCreateInstance: () => ({ hide: () => {}, toggle: () => {} }) }
    });
    // DataTables stand-in: the page's initComplete wires the Add button and the filter; Apply reloads through ajax.reload.
    // Nothing else of the table is under test here.
    let tableOptions = null;
    vi.stubGlobal('DataTable', function (_el, options) {
        tableOptions = options;
        options.initComplete.call({ api: () => ({}) });
        return {
            on: () => {},
            ajax: { reload: () => {} },
            search: () => '',
            order: () => [[1, 'asc']],
            column: () => ({ visible: () => true })
        };
    });
    vi.stubGlobal('fetch', vi.fn(async (url) => {
        if (String(url).startsWith('/SupplyChain/api/legal-entities')) return { ok: true, status: 200, json: async () => ENTITIES };
        return { ok: false, status: 404, json: async () => ({}), headers: { get: () => '' } };
    }));
    const starts = [];
    const add = document.addEventListener;
    document.addEventListener = (type, fn, options) => (type === 'DOMContentLoaded' ? starts.push(fn) : add.call(document, type, fn, options));
    try { new Function(`${script}\n;return CarrierList;`)(); } finally { document.addEventListener = add; }
    starts.forEach((start) => start());
    for (let i = 0; i < 6; i++) await flush();
    return { shown, tableOptions: () => tableOptions };
}

const company = () => document.getElementById('formLegalEntity');
const openCreate = () => document.querySelector('.add-new').click();
const applyFilterCompany = (id) => {
    document.getElementById('filterLegalEntity').value = id;
    document.getElementById('btnFilterApply').click();
};

describe('MOD-0184 Carriers — the create panel opens on the page company (BBB-3)', () => {
    afterEach(() => {
        vi.unstubAllGlobals();
        delete window.DtDefaults;
        document.body.innerHTML = '';
    });

    it('opens on the company applied in the filter, not the first of the list', async () => {
        const { shown } = await mount();
        expect(company().options).toHaveLength(3);
        applyFilterCompany(PAGE);
        openCreate();
        expect(shown).toHaveBeenCalledTimes(1);
        expect(company().value).toBe(PAGE);
    });

    it('a company changed in a previous panel does not carry over: the next panel opens on the page company again', async () => {
        await mount();
        applyFilterCompany(PAGE);
        openCreate();
        company().value = THIRD;
        openCreate();
        expect(company().value).toBe(PAGE);
    });

    it('follows the scope when Apply moves it without a reload, not the company at fill time', async () => {
        await mount();
        applyFilterCompany(PAGE);
        openCreate();
        applyFilterCompany(THIRD);
        openCreate();
        expect(company().value).toBe(THIRD);
    });

    it('with the filter untouched the page scope is the first company, and the panel opens on it', async () => {
        await mount();
        openCreate();
        expect(company().value).toBe(FIRST);
    });

    it('there is no edit panel to protect: row actions offer quick view and status change only, never an edit', async () => {
        const { tableOptions } = await mount({ canCreate: true, canChangeStatus: true });
        const actions = tableOptions().columnDefs.find((def) => def.targets === -1);
        const html = actions.render(null, 'display', { carrierId: 'c-1', carrierCode: 'C-1', status: 'Active' });
        const cell = document.createElement('div');
        cell.innerHTML = html;
        expect(cell.querySelector('.js-quick-view')).not.toBeNull();
        expect(cell.querySelector('.js-change-status')).not.toBeNull();
        cell.querySelectorAll('a, button').forEach((el) => {
            expect(el.classList.contains('js-quick-view') || el.classList.contains('js-change-status')).toBe(true);
        });
    });
});
