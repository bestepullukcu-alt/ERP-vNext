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
        for (const key of Object.keys(raw)) {
            const name = toPascalCase(key);
            normalized[name] = raw[key];
            // An empty text, or a name of several words given back as its own text, is a translation that is not there.
            if (!raw[key] || (raw[key] === name && /[a-z][A-Z]|_/.test(name))) {
                console.warn(`[L10N WARNING] Missing localization key: ${name}`);
            }
        }
        window.L10n = Object.assign({}, window.L10n, normalized);
    } catch (error) {
        console.error('[EmployeeForm] Localization payload could not be parsed.', error);
    }
})();
