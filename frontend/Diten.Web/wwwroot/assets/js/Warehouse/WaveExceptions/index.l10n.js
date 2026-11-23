'use strict';

// MOD-0180 DL-4 — merges the queue's words (Views/Warehouse/WaveExceptions/_IndexL10n.cshtml) into window.L10n. The page's own vocabulary arrives
// as L10n.Words (keys kept as written). A missing key is reported, never replaced by hardcoded text.
(function () {
    const payload = document.getElementById('waveexceptions-l10n');
    const requiredKeys = ['Actions', 'QuickView', 'Cancel', 'Search', 'Filter', 'Apply', 'Reset', 'Searching', 'NoResults', 'ErrorOccurred', 'Words'];

    const logMissingKeys = (dictionary) => {
        requiredKeys.forEach((key) => {
            if (!dictionary[key]) console.warn(`[L10N WARNING] Missing localization key: ${key}`);
        });
    };

    if (!payload) {
        window.L10n = window.L10n || {};
        logMissingKeys(window.L10n);
        return;
    }

    // ASP.NET Json.Serialize writes camelCase members; the page reads PascalCase (L().Searching). Dictionary keys (Words) are kept.
    const toPascalCase = (key) => key.charAt(0).toUpperCase() + key.slice(1);

    try {
        const raw = JSON.parse(payload.textContent || '{}');
        const normalized = {};
        for (const key of Object.keys(raw)) {
            normalized[toPascalCase(key)] = raw[key];
        }
        window.L10n = Object.assign({}, window.L10n || {}, normalized);
        logMissingKeys(window.L10n);
    } catch (error) {
        console.error('[WaveExceptions] Localization payload could not be parsed.', error);
        window.L10n = window.L10n || {};
        logMissingKeys(window.L10n);
    }
})();
