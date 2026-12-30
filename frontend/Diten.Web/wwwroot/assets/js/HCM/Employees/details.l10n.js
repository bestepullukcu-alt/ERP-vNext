'use strict';

// MOD-0251 — the words of the profile and the request summary, read from #employeemaster-detail-l10n into window.L10n.
(function () {
    const payload = document.getElementById('employeemaster-detail-l10n');
    const toPascalCase = (key) => key.charAt(0).toUpperCase() + key.slice(1);
    const requiredKeys = [
        'BackToList', 'ErrorForbidden', 'ErrorNotFound', 'ErrorServer', 'ErrorUnavailable', 'HiddenByPermission',
        'HistoryEmpty', 'LoadingState', 'NotEntered'
    ];
    const warnMissing = (dictionary) => requiredKeys.forEach((key) => {
        if (!dictionary[key]) console.warn(`[L10N WARNING] Missing localization key: ${key}`);
    });

    if (!payload) {
        window.L10n = window.L10n || {};
        warnMissing(window.L10n);
        return;
    }

    try {
        const raw = JSON.parse(payload.textContent || '{}');
        const normalized = {};
        for (const key of Object.keys(raw)) normalized[toPascalCase(key)] = raw[key];
        window.L10n = Object.assign({}, window.L10n || {}, normalized);
        warnMissing(window.L10n);
    } catch (error) {
        console.error('[EmployeeMasterDetail] Localization payload could not be parsed.', error);
        window.L10n = window.L10n || {};
        warnMissing(window.L10n);
    }
})();
