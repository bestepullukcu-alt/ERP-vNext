'use strict';

/*
 * MOD-0049-FU01 DL-2 — the Business Partner screen's words for its scripts (window.L10n), read from the JSON block that
 * _IndexL10n.cshtml writes, and the refusal map the shared bridge (diten-refusal.js) needs.
 *
 * MDM answers a refusal with a CODE (errorCodes[{ code }]) and a technical English sentence that is never shown. The
 * sentence the reader sees is this screen's own, stored under `Error.{CODE}` in seven languages. The map below names
 * that key for every code MDM can answer with on the business partner endpoints (19). A code that is not here is said
 * with the general sentence (ErrorOccurred) and a console warning — never with MDM's English.
 */
(function () {
    const payload = document.getElementById('businesspartners-l10n');

    window.BusinessPartnerErrorKeys = {
        MDM_BP_NOT_FOUND: 'Error.MDM_BP_NOT_FOUND',
        MDM_BP_SHORT_NAME_DUPLICATE: 'Error.MDM_BP_SHORT_NAME_DUPLICATE',
        MDM_BP_TAX_NUMBER_DUPLICATE: 'Error.MDM_BP_TAX_NUMBER_DUPLICATE',
        MDM_BP_EXPECTED_VERSION_REQUIRED: 'Error.MDM_BP_EXPECTED_VERSION_REQUIRED',
        MDM_BP_VERSION_CONFLICT: 'Error.MDM_BP_VERSION_CONFLICT',
        MDM_BP_INACTIVE: 'Error.MDM_BP_INACTIVE',
        MDM_BP_ALREADY_ACTIVE: 'Error.MDM_BP_ALREADY_ACTIVE',
        MDM_BP_ALREADY_INACTIVE: 'Error.MDM_BP_ALREADY_INACTIVE',
        MDM_BP_REASON_REQUIRED: 'Error.MDM_BP_REASON_REQUIRED',
        MDM_BP_ROLE_UNKNOWN: 'Error.MDM_BP_ROLE_UNKNOWN',
        MDM_BP_STATUS_UNKNOWN: 'Error.MDM_BP_STATUS_UNKNOWN',
        MDM_BP_ROLES_REQUIRED: 'Error.MDM_BP_ROLES_REQUIRED',
        MDM_BP_CONTACT_INVALID: 'Error.MDM_BP_CONTACT_INVALID',
        MDM_BP_RECORD_CODE_UNAVAILABLE: 'Error.MDM_BP_RECORD_CODE_UNAVAILABLE',
        RECORD_CODE_PERMISSION_MISSING: 'Error.RECORD_CODE_PERMISSION_MISSING',
        MDM_BP_VALIDATION_FAILED: 'Error.MDM_BP_VALIDATION_FAILED',
        EXPORT_TOO_LARGE: 'Error.EXPORT_TOO_LARGE',
        MDM_BP_STORE_UNAVAILABLE: 'Error.MDM_BP_STORE_UNAVAILABLE',
        MDM_BP_UNEXPECTED_ERROR: 'Error.MDM_BP_UNEXPECTED_ERROR'
    };

    const requiredKeys = [
        'Actions', 'Activate', 'Activated', 'ActivateTitle', 'AddNew', 'Cancel', 'Code', 'CountriesUnavailable',
        'Deactivate', 'Deactivated', 'DeactivateTitle', 'Edit', 'EmptyState', 'ErrorOccurred', 'FormInvalid',
        'HistoryEmpty', 'HistoryLoadFailed', 'LegalName', 'Loading', 'MaskedBadge', 'ReasonLabel', 'ReasonLength',
        'Roles', 'ShortName', 'ShowAll', 'Status', 'Status_Active',
        'Status_Inactive', 'Unknown', 'UpdatedAt', 'View',
        // FIX-03 — the contacts table + panel and the history timeline.
        'AddContact', 'EditContact', 'RemoveContact', 'NoContacts', 'ContactRule', 'ContactsLimit', 'ContactType_Other',
        'HistoryActorUnknown', 'HistoryReason'
    ].concat(Object.keys(window.BusinessPartnerErrorKeys).map((code) => window.BusinessPartnerErrorKeys[code]));

    const logMissingKeys = (dictionary) => {
        requiredKeys.forEach((key) => {
            if (!dictionary[key]) {
                console.warn(`[L10N WARNING] Missing localization key: ${key}`);
            }
        });
    };

    if (!payload) {
        window.L10n = window.L10n || {};
        logMissingKeys(window.L10n);
        return;
    }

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
        console.error('[BusinessPartners] Localization payload could not be parsed.', error);
        window.L10n = window.L10n || {};
        logMissingKeys(window.L10n);
    }
})();
