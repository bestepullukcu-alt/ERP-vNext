// MOD-0168-FU02 DL-1 (AC-42, F-29, F-30, F-33) — the pharmacist's signature on the pre-order form after the depot, a line or the
// selling distributor changed. The production scripts run in pre-order-form-harness.js; PreOrderFormSignatureWebTests.cs asks the
// same scenarios.
const { scenarios, REASON } = require('./pre-order-form-harness.js');

describe('pre-order form: the signature after a change', () => {
    test('422 signature required: the draft is read again, the pad is open and empty, the reason stays, the new version goes', async () => {
        const r = await scenarios.refused();

        expect(r.start).toMatchObject({ sendOpen: true, signedBy: 'First Signer', version: 6 });
        expect(r.reads).toBe(2);                                    // the page's first read and the one after the refusal
        expect(r.after).toMatchObject({ alert: REASON, alertVisible: true, padOpen: true, signedShown: false, signer: '', drawing: 'drawing:', saveOpen: false, sendOpen: false, version: 7 });
        expect(r.previews).toBeGreaterThan(0);
        expect(r.later.alert).toBe(REASON);
        expect(r.emptySaved).toBe(false);
        expect(r.signed).toBe(true);
        expect(r.signature).toMatchObject({ signerName: 'Second Signer', imageBase64: 'drawing:7', expectedVersion: 7 });
        expect(r.reasonGone.alertVisible).toBe(false);
        expect(r.sent).toBe(true);
        expect(r.submitVersion).toBe(8);
        expect(r.status).toBe('pending_approval');
        expect(r.saves).toBe(0);
    });

    test('a preview message replaces the reason only while it lasts', async () => {
        const r = await scenarios.previewError();
        expect(r.during.alert).toBe('unavailable');
        expect(r.after.alert).toBe(REASON);
    });

    test.each(['depot', 'line'])('signed draft, the %s changes: the old drawing is gone at once and the new one is saved in one go', async (what) => {
        const r = await scenarios.changed(what);
        expect(r.start).toMatchObject({ padOpen: false, signedShown: true });
        expect(r.after).toMatchObject({ padOpen: true, signedShown: false, signer: '', drawing: 'drawing:', saveOpen: false });
        expect(r.signed).toBe(true);
        expect(r.saves).toBe(1);
        expect(r.signature).toMatchObject({ signerName: 'New Signer', imageBase64: 'drawing:9', expectedVersion: 6 });
        expect(r.end).toMatchObject({ signedBy: 'New Signer', version: 7, sendOpen: true });
        expect(r.status).toBe('pending_approval');
    });

    test('a note or the same depot again keeps the signature and the drawing', async () => {
        const r = await scenarios.untouched();
        expect(r.signed).toMatchObject({ padOpen: false, signedShown: true });
        expect(r.drawing).toMatchObject({ signer: 'Signer', drawing: 'drawing:4', saveOpen: true });
    });
});
