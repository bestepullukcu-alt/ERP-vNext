/**
 * MOD-0182 DL-4 — the "Yeni basım" preview gate (E-1, AC-52).
 *
 * "Bas" is enabled ONLY while the preview of the CURRENT form has loaded: opening the panel, any change to the form and a preview that is
 * being read or has failed all keep it disabled. The preview writes nothing (previewLabel); it is read through the same-origin proxy
 * (/Warehouse/LabelPrints/preview) with the anti-forgery token — the browser never calls the Gateway.
 *
 * window.LabelPrintPreview.create({ panel, button, read, words }) → { invalidate(), load(body) → Promise<boolean>, ready() }
 *   panel  — the [data-preview] section (state line, card, image, lines, count)
 *   button — the "Bas" button
 *   read   — async (body) → { ok, json } (the page's POST helper)
 *   words  — key → text (the page's W)
 *
 * WP-0182-DL4-FIX-01 (KK-12, RR-1 = B): the preview's lines are in the language the PDF draws (pdfLanguage). When that is not the language
 * asked for (zh / ar → English), the panel says so in the page's language — window.LabelPrintPreview.languageNote(words, language, pdfLanguage)
 * is that one sentence, also used by the job panel (index.js); '' when the two are the same.
 */
'use strict';

(function () {
    const esc = (value) => String(value ?? '').replace(/[&<>"']/g, (c) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));
    const format = (template, ...values) => values.reduce((text, value, i) => text.replace(`{${i}}`, value ?? ''), template || '');

    /** "The words on the PDF are drawn in {0}; the language chosen is {1}" — only when the PDF's language is not the one asked for. */
    const languageNote = (words, language, pdfLanguage) => {
        const W = words || (() => '');
        if (!language || !pdfLanguage || pdfLanguage === language) return '';
        return format(W('PdfLanguageNote'), W(`Label.Language.${pdfLanguage}`), W(`Label.Language.${language}`));
    };

    const create = ({ panel, button, read, words }) => {
        const W = words || (() => '');
        const part = (name) => panel?.querySelector(`[data-preview-${name}]`);
        let loaded = false;
        let generation = 0;

        const lock = () => {
            loaded = false;
            if (button) button.disabled = true;
        };

        const state = (text) => { const el = part('state'); if (el) el.textContent = text || ''; };

        const clear = () => {
            part('card')?.classList.add('d-none');
            part('image')?.removeAttribute('src');
            const lines = part('lines');
            if (lines) lines.innerHTML = '';
            const count = part('count');
            if (count) count.textContent = '';
            const note = part('language');
            if (note) { note.textContent = ''; note.classList.add('d-none'); }
        };

        /** The form changed (or the panel opened): the old preview no longer describes what "Bas" would print. */
        const invalidate = () => {
            generation++;
            lock();
            clear();
            state(W('PreviewNeeded'));
        };

        /** Reads the preview of <body>; "Bas" is enabled only if THIS read is still the latest and it succeeded. */
        const load = async (body) => {
            const mine = ++generation;
            lock();
            clear();
            state(W('PreviewLoading'));
            const answer = await read(body);
            if (mine !== generation) return false; // a newer change or read took over
            const preview = answer?.ok ? answer.json : null;
            if (!preview?.imagePng) {
                state(answer?.json?.error?.message || W('PreviewFailed'));
                return false;
            }

            part('image')?.setAttribute('src', `data:image/png;base64,${preview.imagePng}`);
            const lines = part('lines');
            if (lines) {
                lines.innerHTML = (preview.fields || [])
                    .map((f, i) => `<li class="${i === 0 ? 'fw-bold' : ''}"><span class="text-muted">${esc(f.label)}:</span> ${esc(f.value)}</li>`).join('');
            }
            part('card')?.classList.remove('d-none');
            const note = part('language');
            if (note) {
                note.textContent = languageNote(W, preview.language, preview.pdfLanguage);
                note.classList.toggle('d-none', !note.textContent);
            }
            const count = part('count');
            if (count) count.textContent = format(W('PreviewCount'), String(preview.labelCount));
            state(format(W('PreviewOf'), preview.barcodeContent));
            loaded = true;
            if (button) button.disabled = false;
            return true;
        };

        invalidate();
        return { invalidate, load, ready: () => loaded };
    };

    window.LabelPrintPreview = { create, languageNote };
})();
