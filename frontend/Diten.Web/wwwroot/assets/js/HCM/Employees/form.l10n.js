'use strict';

// MOD-0251 — the words of the hiring form, from #employeeform-l10n into window.L10n.
(function () {
    const payload = document.getElementById('employeeform-l10n');
    const toPascalCase = (key) => key.charAt(0).toUpperCase() + key.slice(1);
    window.L10n = window.L10n || {};
    if (!payload) {
        console.warn('[L10N WARNING] Missing localization payload of the employee form.');
        return;
    }

    try {
        const raw = JSON.parse(payload.textContent || '{}');
        const normalized = {};
        for (const key of Object.keys(raw)) normalized[toPascalCase(key)] = raw[key];
        window.L10n = Object.assign({}, window.L10n, normalized);
    } catch (error) {
        console.error('[EmployeeForm] Localization payload could not be parsed.', error);
    }
})();
