// MOD-0162-FU06 (AC-21, S-27, S-58) — "can be shown to doctors" on the content form. The production script runs in
// knowledge-form-hcp-facing-harness.js; KnowledgeFormHcpFacingScriptTests.cs asks the same scenarios.
const fs = require('fs');
const path = require('path');
const { scenarios } = require('./knowledge-form-hcp-facing-harness.js');

const cleared = { value: '', state: 'reconfirm', warning: true };

describe('content form: can be shown to doctors', () => {
    test('options come from the contract', () => {
        const form = fs.readFileSync(path.resolve(__dirname, '..', 'Views/CRM/Knowledge/_Form.cshtml'), 'utf8');
        expect(form).toContain('@foreach (var x in Model.HcpFacingSettings) { <option value="@x">');
        expect(form).not.toMatch(/<option value="(auto|yes|no)"/);
    });

    test.each(['stored', 'picked'])('yes must be confirmed again after the material changes (%s)', (how) => {
        for (const what of ['document', 'documentEmptied', 'url']) {
            const r = scenarios.material(what, 'yes', how);
            expect(r.before).toMatchObject({ value: 'yes', warning: false });
            expect(r.after).toMatchObject(cleared);
        }
        expect(scenarios.again('yes').chosen).toMatchObject({ value: 'yes', state: 'chosen', warning: false });
        expect(scenarios.again('yes').after).toMatchObject({ value: 'yes', state: 'chosen', warning: false });
        expect(scenarios.back()).toMatchObject(cleared);
    });

    test.each(['sourceEmptiesDocument', 'sourceEmptiesUrl'])('yes is cleared when the source type empties the document or the url (%s)', (what) => {
        expect(scenarios.material(what, 'yes', 'stored').after).toMatchObject(Object.assign({ fileRef: '', url: '' }, cleared));
    });

    test('yes is cleared when the repin box is checked', () => {
        expect(scenarios.material('repinChecked', 'yes', 'stored').after).toMatchObject(cleared);
    });

    test('yes is cleared when the repin box is unchecked', () => {
        expect(scenarios.material('repinUnchecked', 'yes', 'picked').after).toMatchObject(cleared);
    });

    test.each(['document', 'url', 'sourceEmptiesDocument', 'sourceEmptiesUrl'])('yes chosen on create is cleared when the material changes (%s)', (what) => {
        expect(scenarios.material(what, 'yes', 'picked', { edit: false }).after).toMatchObject(cleared);
    });

    test.each(['no', 'auto'])('no and auto are never cleared (%s)', (value) => {
        for (const what of ['document', 'documentEmptied', 'url', 'sourceEmptiesDocument', 'sourceEmptiesUrl', 'repinChecked', 'repinUnchecked']) {
            expect(scenarios.material(what, value, 'stored').after).toMatchObject({ value, state: '', warning: false });
            expect(scenarios.material(what, value, 'picked', { value: 'yes' }).after).toMatchObject({ value, state: 'chosen', warning: false });
        }
    });

    test.each(['body-asset', 'refresh', 'refresh-gone', 'same-pick', 'other-field'])('nothing the confirmation was given for changed: yes stays (%s)', async (what) => {
        expect(await scenarios.kept(what)).toMatchObject({ value: 'yes', state: '', warning: false });
    });

    test('leaving the document source unchecks the repin box', () => {
        expect(scenarios.leaves()).toMatchObject({ repin: false, repinValue: 'true', fileRef: '' });
    });

    test('a redrawn form keeps what it was drawn with', () => {
        expect(scenarios.redrawn('yes', 'chosen').after).toMatchObject({ value: 'yes', state: 'chosen', warning: false });
        expect(scenarios.redrawn('', 'reconfirm').after).toMatchObject(cleared);
        expect(scenarios.redrawn('yes', '').after).toMatchObject({ value: 'yes', state: '', warning: false });
    });
});
