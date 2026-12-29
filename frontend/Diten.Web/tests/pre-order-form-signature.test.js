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
        expect(r.calls).toEqual(['POST /orders/o1/submit', 'GET /orders/o1', 'POST /preview']);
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

    test.each(['depot', 'line', 'pharmacy', 'product'])('signed draft, the %s changes: the old drawing is gone at once and the new one is saved in one go', async (what) => {
        const r = await scenarios.changed(what);
        expect(r.start).toMatchObject({ padOpen: false, signedShown: true });
        expect(r.after).toMatchObject({ padOpen: true, signedShown: false, signer: '', drawing: 'drawing:', saveOpen: false });
        expect(r.signed).toBe(true);
        expect(r.saves).toBe(1);
        expect(r.signature).toMatchObject({ signerName: 'New Signer', imageBase64: 'drawing:9', expectedVersion: 6 });
        expect(r.end).toMatchObject({ signedBy: 'New Signer', version: 7, sendOpen: true });
        expect(r.status).toBe('pending_approval');
    });

    test('a removed line drops the old drawing too', async () => {
        expect(await scenarios.removed()).toMatchObject({ padOpen: true, signer: '', drawing: 'drawing:', saveOpen: false, sendOpen: false });
    });

    // 'depot' asks again on purpose (CT, F-33's first way): the drawing was made before the save told the page who sells now
    test.each(['note', 'sign', 'draft', 'depot'])('a save that finds another distributor (%s): the drawing is gone, nothing is signed, the reason stays until a new signature', async (how) => {
        const r = await scenarios.resold(how);
        expect(r.before.saveOpen).toBe(true);
        expect(r.after).toMatchObject({ alert: REASON, padOpen: true, signedShown: false, signer: '', drawing: 'drawing:', saveOpen: false, sendOpen: false, version: 7, signedBy: null });
        expect(r.sentEarly).toBe(0);
        expect(r.end).toMatchObject({ alertVisible: false, signedBy: 'Second Signer', sendOpen: true });
        expect(r.status).toBe('pending_approval');
    });

    test.each([['opened', '', 'drawing:', 'First Signer'], ['drawn', '', 'drawing:2', null], ['named', 'First Signer', 'drawing:', null]])(
        'another distributor (%s): a signature, a drawing or a name alone is enough to say why', async (how, signer, drawing, signedBy) => {
            const r = await scenarios.resold(how);
            expect(r.before).toMatchObject({ alert: '', signer, drawing, signedBy });
            expect(r.after).toMatchObject({ alert: REASON, padOpen: true, signer: '', drawing: 'drawing:', sendOpen: false, signedBy: null });
        });

    test('the same distributor: a drawing made after the change survives "save draft"; an unsigned draft shows no reason', async () => {
        const r = await scenarios.kept();
        expect(r.saved).toMatchObject({ alertVisible: false, padOpen: true, signer: 'New Signer', drawing: 'drawing:9', saveOpen: true, version: 6 });
        expect(r.end).toMatchObject({ signedBy: 'New Signer', version: 7 });
        expect(r.unsigned).toMatchObject({ alertVisible: false, version: 6 });
        expect(r.old).toMatchObject({ alertVisible: false, signedShown: true, signedBy: 'First Signer', signer: 'New Signer', drawing: 'drawing:6', version: 6 });
    });

    test('"sign again" opens an empty pad that stays open until the new signature is saved; never on a sent order', async () => {
        const r = await scenarios.resign();
        expect(r.opened).toMatchObject({ padOpen: true, drawing: 'drawing:', saveOpen: false });
        expect(r.later).toMatchObject({ padOpen: true, signer: 'Second Signer', drawing: 'drawing:4', saveOpen: true });
        expect(r.button).toBe(false);
        expect(r.end).toMatchObject({ padOpen: false, signedBy: 'Second Signer' });
        expect(r.buttonBack).toBe(true);
        expect(r.locked.padOpen).toBe(false);
    });

    test.each(['lines', 'quantity', 'depot', 'pharmacy', 'seller', 'signed'])('the draft read at last is not the one that was drawn for (%s): nothing is signed', async (what) => {
        const r = await scenarios.changedElsewhere(what);
        expect(r.calls).toEqual(['GET /orders/o1', 'POST /preview']);
        expect(r.after).toMatchObject({ signer: '', drawing: 'drawing:', saveOpen: false });
        expect(r.after).toMatchObject(what === 'signed' ? { alertVisible: false, padOpen: false, signedBy: 'Elsewhere', sendOpen: true } : { alert: REASON, padOpen: true, signedBy: null, sendOpen: false });
        expect(r.quantity).toBe(what === 'lines' || what === 'quantity' ? '500' : '10');
        expect(r.end).toMatchObject(what === 'signed' ? {} : { signedBy: 'Third Signer' });
    });

    test('discarding after an unread refusal reads first and never discards a draft that was not on the screen', async () => {
        const own = await scenarios.discarded(false);
        expect([own.unread, own.read, own.status]).toEqual([['GET /orders/o1'], ['GET /orders/o1', 'POST /orders/o1/discard'], 'discarded']);
        const other = await scenarios.discarded(true);
        expect([other.unread, other.read, other.status]).toEqual([['GET /orders/o1'], ['GET /orders/o1'], 'draft']);
    });

    test('another 422 keeps the signature and is told in its own words', async () => {
        const r = await scenarios.otherError();
        expect(r.after).toMatchObject({ alert: 'generic', signedShown: true, sendOpen: true });
        expect(r.reads).toBe(1);
    });

    test.each(['sign', 'typed', 'overtaken'])('the draft cannot be read after the 422 (%s): unsigned, the reason, closed; the next attempt reads first', async (how) => {
        const r = await scenarios.unread(how);
        expect(r.after).toMatchObject({ alert: REASON + ' unavailable', padOpen: true, signedShown: false, signer: '', drawing: 'drawing:', sendOpen: false });
        expect(r.later.alert).toBe(REASON);
        expect(r.again).toEqual(['GET /orders/o1']);
        expect(r.stillUnread).toMatchObject({ alert: REASON + ' unavailable', signer: 'Second Signer', drawing: 'drawing:7', sendOpen: false });
        if (how === 'overtaken') {
            expect(r.saved).toMatchObject({ alert: 'generic', version: 8 });
            expect([r.note, r.typed]).toEqual(['Somebody else', 'Typed meanwhile']);
            return;
        }
        expect(r.signedBy).toEqual(how === 'sign' ? ['GET /orders/o1', 'POST /orders/o1/signature'] : ['GET /orders/o1', 'PUT /orders/o1', 'POST /orders/o1/signature']);
        expect(r.signature).toMatchObject({ signerName: 'Second Signer', imageBase64: 'drawing:7' });
        expect(r.end).toMatchObject({ alertVisible: false, signedBy: 'Second Signer', sendOpen: true });
        expect(r.note).toBe(how === 'sign' ? null : 'Typed meanwhile');
        expect(r.status).toBe('pending_approval');
    });

    test('a note or the same depot again keeps the signature and the drawing', async () => {
        const r = await scenarios.untouched();
        expect(r.signed).toMatchObject({ padOpen: false, signedShown: true });
        expect(r.drawing).toMatchObject({ signer: 'Signer', drawing: 'drawing:4', saveOpen: true });
    });
});
