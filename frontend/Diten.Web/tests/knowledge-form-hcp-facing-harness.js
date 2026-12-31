// MOD-0162-FU06 (AC-21, K-FU06-25) — the content form's PRODUCTION script (CRM/Knowledge/form.js) in its own vm context, on a
// small stand-in page with a stand-in jQuery/select2 that behaves as select2 does: a pick fires 'change' through jQuery only,
// and trigger('change.select2') reaches no 'change' handler. No jsdom, so the same scenarios run in vitest and in
// KnowledgeFormHcpFacingScriptTests.
'use strict';

const fs = require('fs');
const path = require('path');
const vm = require('vm');

const script = path.resolve(__dirname, '..', 'wwwroot/assets/js/CRM/Knowledge/form.js');

function element(id, tag, extra) {
    const classes = new Set((extra && extra.classes) || []);
    const listeners = {};
    return Object.assign({
        id, tag, value: '', checked: false, type: tag === 'input' ? 'text' : '', dataset: {}, style: {}, children: [], text: '', select2: false,
        classList: {
            add: (c) => classes.add(c), remove: (c) => classes.delete(c), contains: (c) => classes.has(c),
            toggle: (c, on) => ((on === undefined ? !classes.has(c) : on) ? classes.add(c) : classes.delete(c))
        },
        hasAttribute: (name) => name === 'data-document-picker' && id === 'FileRef',
        getAttribute: () => null, setAttribute() {},
        // Emptying a select drops its value, as in a browser.
        set innerHTML(v) { this.children = []; if (tag === 'select') this.value = ''; }, get innerHTML() { return ''; },
        appendChild(child) { this.children.push(child); return child; },
        addEventListener(name, f) { (listeners[name] = listeners[name] || []).push(f); },
        native(name) { (listeners[name] || []).forEach((f) => f({ target: this })); (this.jq || []).filter((h) => h.name === name).forEach((h) => h.f({ target: this })); },
        querySelectorAll: () => []
    }, extra);
}

/** saved: the form as the server drew it. `edit: false` = the Create form (no re-pin box). */
function open(saved) {
    const s = Object.assign({ value: 'yes', state: '', fileRef: 'doc-1', url: '', body: '', asset: '', repin: false, edit: true, jquery: true }, saved);
    const els = {};
    const add = (id, tag, extra) => (els[id] = element(id, tag, extra));
    add('knowledgeForm', 'form');
    add('HcpFacingSetting', 'select', { value: s.value });
    add('HcpFacingState', 'input', { value: s.state, type: 'hidden' });
    add('hcpFacingReconfirm', 'div', { classes: s.state === 'reconfirm' ? [] : ['d-none'] });
    add('FileRef', 'select', { value: s.fileRef });
    add('Url', 'input', { value: s.url });
    add('ContentBodyRef', 'input', { value: s.body });
    add('ContentAssetRef', 'input', { value: s.asset });
    add('ContentTitle', 'input', { value: 'Title' });
    if (s.edit) add('RepinFileVersion', 'input', { type: 'checkbox', value: 'true', checked: s.repin });

    const inside = { document: ['FileRef', 'RepinFileVersion'], url: ['Url'], body: ['ContentBodyRef'], asset: ['ContentAssetRef'] };
    const fields = Object.keys(inside).map((source) => element(source + '-field', 'div', {
        dataset: { source },
        querySelectorAll: (q) => inside[source].map((id) => els[id]).filter((e) => e && q.split(',').map((x) => x.trim()).includes(e.tag))
    }));
    const radios = Object.keys(inside).map((source) => element('cs-' + source, 'input', { type: 'radio', value: source }));

    const timers = [];
    const windowListeners = {};
    const context = {
        console, JSON, Date, Array, Object, String, Number, Math, Map, Set, Promise, encodeURIComponent,
        fetch: () => Promise.resolve({ ok: true, json: () => Promise.resolve(page.documents) }),
        document: {
            readyState: 'complete', body: element('body', 'body'),
            getElementById: (id) => els[id] || null,
            createElement: (tag) => element('', tag),
            addEventListener() {},
            querySelectorAll: (q) => (q === '.content-source-radio' ? radios : q === '.content-pointer-field' ? fields : [])
        }
    };
    context.window = context;
    context.addEventListener = (name, f) => { windowListeners[name] = f; };
    context.setTimeout = (f) => timers.push(f);

    if (s.jquery) {
        const wrap = (list) => {
            const api = {
                length: list.length, 0: list[0],
                on(names, f) { names.split(' ').forEach((name) => list.forEach((e) => (e.jq = e.jq || []).push({ name, f }))); return api; },
                // 'change.select2' asks for the handlers of the select2 namespace only.
                trigger(name) { if (!name.includes('.')) list.forEach((e) => (e.jq || []).filter((h) => h.name === name).forEach((h) => h.f({ target: e }))); return api; },
                data: (key) => (key === 'select2' && list[0] ? list[0].select2 : undefined),
                select2(arg) { list.forEach((e) => { e.select2 = arg !== 'destroy'; }); return api; },
                val(v) { list.forEach((e) => { e.value = v; }); return api; },
                each(f) { list.forEach((e, i) => f.call(e, i, e)); return api; },
                wrap: () => api, parent: () => wrap([element('', 'div')]), hasClass: () => false
            };
            return api;
        };
        const jq = (q) => (typeof q === 'string' ? wrap(q.startsWith('.select2') ? Object.values(els).filter((e) => e.tag === 'select') : []) : wrap([q]));
        jq.fn = { select2: true };
        context.jQuery = jq;
    }

    const page = {
        documents: [], els,
        /** The user picks an option: select2 fires 'change' through jQuery only. */
        pick(id, value) { els[id].value = value; if (s.jquery) context.jQuery(els[id]).trigger('change'); else els[id].native('change'); },
        type(id, value) { els[id].value = value; els[id].native('input'); els[id].native('change'); },
        check(on) { els.RepinFileVersion.checked = on; els.RepinFileVersion.native('change'); },
        source(name) { radios.forEach((r) => { r.checked = r.value === name; }); radios.find((r) => r.value === name).native('change'); },
        async refresh(documents) { page.documents = documents; await windowListeners.focus(); },
        look: () => ({
            value: els.HcpFacingSetting.value, state: els.HcpFacingState.value, warning: !els.hcpFacingReconfirm.classList.contains('d-none'),
            fileRef: els.FileRef.value, url: els.Url.value,
            repin: els.RepinFileVersion ? els.RepinFileVersion.checked : null, repinValue: els.RepinFileVersion ? els.RepinFileVersion.value : null
        })
    };
    vm.runInNewContext(fs.readFileSync(script, 'utf8'), context, { filename: script });
    return page;
}

/** What the user does; each one is a change of the material. */
const MATERIAL = {
    document: (p) => p.pick('FileRef', 'doc-2'),
    documentEmptied: (p) => p.pick('FileRef', ''),
    url: (p) => p.type('Url', 'https://video.example/2'),
    sourceEmptiesDocument: (p) => p.source('url'),
    sourceEmptiesUrl: (p) => p.source('document'),
    repinChecked: (p) => p.check(true),
    repinUnchecked: (p) => p.check(false)
};
/** The form each one starts from. */
const START = {
    url: { fileRef: '', url: 'https://video.example/1' },
    sourceEmptiesUrl: { fileRef: '', url: 'https://video.example/1' },
    repinUnchecked: { repin: true }
};

const scenarios = {
    /** One material change on a form that shows `value`; `how`: stored (untouched) or picked in this opening. */
    material(what, value, how, form) {
        const page = open(Object.assign({ value: how === 'picked' ? 'auto' : value }, START[what], form));
        if (how === 'picked') page.pick('HcpFacingSetting', value);
        const before = page.look();
        MATERIAL[what](page);
        return { before, after: page.look() };
    },
    /** Cleared, then chosen again; then nothing else changes. */
    again(value) {
        const page = open();
        page.pick('FileRef', 'doc-2');
        page.pick('HcpFacingSetting', value);
        const chosen = page.look();
        page.type('ContentTitle', 'Other');
        return { chosen, after: page.look() };
    },
    /** Chosen again after a change, and the material changes once more — back to the first document. */
    back() {
        const page = open();
        page.pick('FileRef', 'doc-2');
        page.pick('HcpFacingSetting', 'yes');
        page.pick('FileRef', 'doc-1');
        return page.look();
    },
    /** B-3: nothing the confirmation was given for changes. */
    async kept(what) {
        const page = open(what === 'body-asset' ? { fileRef: '', body: 'b' } : {});
        if (what === 'body-asset') page.source('asset');
        if (what === 'refresh') await page.refresh([{ value: 'doc-1', label: 'Doc' }, { value: 'doc-9', label: 'New' }]);
        if (what === 'refresh-gone') await page.refresh([{ value: 'doc-9', label: 'New' }]);
        if (what === 'same-pick') page.pick('FileRef', 'doc-1');
        if (what === 'other-field') page.type('ContentTitle', 'Other');
        return page.look();
    },
    /** A form redrawn after a failed save. */
    redrawn(value, state) {
        const page = open({ value, state });
        const start = page.look();
        page.type('ContentTitle', 'Other');
        return { start, after: page.look() };
    },
    /** The box is checked and the source type leaves the document. */
    leaves() {
        const page = open({ value: 'auto', repin: true });
        page.source('url');
        return page.look();
    }
};

module.exports = { open, scenarios, MATERIAL };
