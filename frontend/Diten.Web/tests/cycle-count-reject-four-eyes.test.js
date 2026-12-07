// MOD-0181 DL-7 (pack r9 / 9b, owner decision AA-7 / D-26; §11 r9, AC-57) — four eyes on reject, the screen half: the PRODUCTION Variance Trace
// script (wwwroot/assets/js/Warehouse/CountVariances/index.js) runs in jsdom with the list component stubbed (emsal
// cycle-count-dashboard-variances-no-guid.test.js). On a selfApproval row (the line's counter / the count's submitter) in AwaitingApproval the
// decision form hides AND disables both "approve" and "reject"; "recount" stays with its key; with no recount key nothing is left, so the
// QuickView's decide button is hidden and SelfApprovalNote is shown. A row that is not selfApproval offers all three. The screen rule never replaces
// the server's 403 COUNT_SELF_APPROVAL_FORBIDDEN (InventoryService CycleCountRejectFourEyesTests).
const fs = require('fs');
const path = require('path');

const root = path.resolve(__dirname, '..');
const read = (relative) => fs.readFileSync(path.join(root, relative), 'utf8');
const flush = () => new Promise((resolve) => setTimeout(resolve, 0));
const ID = (n) => `${String(n).repeat(8)}-0000-0000-0000-00000000000${n}`;

const WORDS = { SelfApprovalNote: 'NOTE-SELF-APPROVAL', DecisionSummary: '{0} · {1} · {2} · {3}', NameUnknown: '?' };
const ALL_KEYS = ['cycle-count.variances.approve', 'cycle-count.variances.reject', 'cycle-count.variances.recount'];

async function boot(keys) {
    let options = null;
    window.L10n = { Words: WORDS, Actions: 'Actions', QuickView: 'QuickView' };
    window.Permissions = { has: (key) => keys.includes(key) };
    window.DitenDataTable = {
        createList: async (o) => { options = o; return { dt: { ajax: { reload() {} } } }; },
        renderActions: () => '', getAuthHeaders: () => ({})
    };
    vi.stubGlobal('fetch', vi.fn(async () => ({ ok: false, status: 500, json: async () => ({}) }))); // fresh() keeps the listed row
    const starts = [];
    const add = document.addEventListener;
    document.addEventListener = (type, fn, o) => (type === 'DOMContentLoaded' ? starts.push(fn) : add.call(document, type, fn, o));
    try { new Function(read('wwwroot/assets/js/Warehouse/CountVariances/index.js'))(); } finally { document.addEventListener = add; }
    starts.forEach((start) => start());
    for (let i = 0; i < 4; i++) await flush();
    return options;
}

const choice = (name) => `<div class="form-check" data-decision="${name}"><input type="radio" name="decision" value="${name}"></div>`;

const page = () => {
    document.body.innerHTML = `<table class="datatables-countvariances"></table>
        <div id="offcanvasDetailsPreview"><h5 id="offcanvasDetailsPreviewLabel"></h5><small id="oc-subtitle"></small><div id="oc-note" class="d-none"></div>
          <dl id="oc-fields"></dl><button id="oc-btn-decide"></button></div>
        <div id="offcanvasCreateEdit"><div id="formDecisionAlert"></div><div id="decisionSummary"></div>
          <div id="decisionChoices">${['approve', 'reject', 'recount', 'retry', 'accept-holder', 'reject-holder'].map(choice).join('')}</div>
          <div id="decisionNone"></div><div id="decisionReasonBlock"><textarea id="decisionReason"></textarea></div><button id="btnSaveDecision"></button>
          <form id="formDecision"></form></div>`;
};

const row = (selfApproval) => ({
    source: 'Count', countNumber: 'GMG-CNT-000001', countEtag: 'W/"7"', countStatus: 'Submitted', selfApproval,
    line: { lineId: ID(1), countId: ID(2), location: 'D01-A-01', sku: 'SKU-9', status: 'AwaitingApproval', expectedAtCount: '10.000',
        countedQuantity: '8.000', varianceQuantity: '-2.000', etag: 'W/"3"' }
});

const shown = (name) => {
    const el = document.querySelector(`#decisionChoices [data-decision="${name}"]`);
    return { visible: !el.classList.contains('d-none'), enabled: !el.querySelector('input').disabled };
};

describe('MOD-0181 DL-7 — the Variance Trace withholds approve AND reject from the counter / submitter (AC-57)', () => {
    afterEach(() => {
        vi.unstubAllGlobals();
        delete window.L10n; delete window.Permissions; delete window.DitenDataTable;
        document.body.innerHTML = '';
    });

    it('selfApproval + AwaitingApproval: approve and reject hidden and disabled, recount offered with its key', async () => {
        page();
        const options = await boot(ALL_KEYS);
        const self = row(true);

        await options.quickView.populate(self);
        expect(document.getElementById('oc-btn-decide').classList.contains('d-none')).toBe(false); // recount is left
        expect(document.getElementById('oc-note').textContent).toBe('NOTE-SELF-APPROVAL');

        options.actions.onRowAction.decide({ row: self });
        expect(shown('approve')).toEqual({ visible: false, enabled: false });
        expect(shown('reject')).toEqual({ visible: false, enabled: false });
        expect(shown('recount')).toEqual({ visible: true, enabled: true });
    });

    it('selfApproval without the recount key: nothing is left — the decide button is hidden and SelfApprovalNote is shown', async () => {
        page();
        const options = await boot(['cycle-count.variances.approve', 'cycle-count.variances.reject']);
        const self = row(true);

        await options.quickView.populate(self);
        expect(document.getElementById('oc-btn-decide').classList.contains('d-none')).toBe(true);
        const note = document.getElementById('oc-note');
        expect(note.textContent).toBe('NOTE-SELF-APPROVAL');
        expect(note.classList.contains('d-none')).toBe(false);

        // the decision form is never prepared with no choice: no summary is written
        options.actions.onRowAction.decide({ row: self });
        expect(document.getElementById('decisionSummary').textContent).toBe('');
    });

    it('a row that is not selfApproval offers approve, reject and recount, and shows no note', async () => {
        page();
        const options = await boot(ALL_KEYS);
        const other = row(false);

        await options.quickView.populate(other);
        expect(document.getElementById('oc-btn-decide').classList.contains('d-none')).toBe(false);
        expect(document.getElementById('oc-note').textContent).toBe('');

        options.actions.onRowAction.decide({ row: other });
        expect(shown('approve')).toEqual({ visible: true, enabled: true });
        expect(shown('reject')).toEqual({ visible: true, enabled: true });
        expect(shown('recount')).toEqual({ visible: true, enabled: true });
        expect(shown('retry')).toEqual({ visible: false, enabled: false });
    });
});
