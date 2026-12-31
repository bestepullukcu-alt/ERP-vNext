'use strict';

// A refused request says one sentence of the resx (list and Details): the first code of the answer that has one, else the
// general error. The server's English sentence, an unknown code and the browser's own message are never shown.
window.plannedVisitError = body => {
    const L = window.L10n || {};
    const code = (Array.isArray(body?.errors) ? body.errors : []).find(e => Object.prototype.hasOwnProperty.call(L.Errors || {}, e));
    return code ? L.Errors[code] : L.ErrorOccurred;
};

(function () {
    const payload = document.getElementById('plannedvisits-l10n');
    const requiredKeys = [
        'Actions', 'Apply', 'AreYouSure', 'ArchivePlannedVisit', 'ArchivePlannedVisitConfirm', 'Cancel',
        'CancelPlannedVisit', 'CancelPlannedVisitConfirm', 'CancellationReasonPrompt', 'ColumnVisibility',
        'ConfirmPlannedVisit', 'ConfirmPlannedVisitConfirm', 'Consent', 'ConsentAllowed', 'ConsentBlocked',
        'ConsentNotApplicable', 'ConsentUnknown', 'ContentSourceManual', 'ContentSourceStrategy',
        'ContractUnavailable', 'CreatePlannedVisit', 'Details', 'Edit', 'EmptyState', 'ErrorOccurred', 'Errors', 'Export',
        'Filter', 'FormTitleCreate', 'FormTitleEdit', 'FormValidationError', 'FreqConflict', 'FreqNotApplicable',
        'FreqResolved', 'FreqUnknown', 'Frequency', 'Import', 'JourneyStage', 'Loading', 'NotAvailable',
        'PeopleSearchMinimumLength', 'PeopleSearchNoResults', 'PeopleSearchRateLimited', 'PeopleSearching', 'PlannedDate', 'PlannedVisitsTitle', 'RecordArchived', 'RecordCancelled', 'RecordConfirmed',
        'RecordCreated', 'RecordUpdated', 'Reset', 'ResourceId', 'ResourceLockedHint', 'Save', 'SaveView', 'Search', 'SelectPlaceholder',
        'ShowAll', 'Status', 'Statuses', 'Target', 'TargetId', 'TargetType', 'TargetTypes', 'UnknownPerson', 'VisitCode',
        'VisitPurpose', 'VisitPurposes', 'VisitType', 'VisitTypes', 'ViewDetails'
    ];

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

    // The bridge MUST PascalCase every key: the JSON payload is serialized camelCase, and the pages read PascalCase.
    // Skipping this is why a toast shows up as "(undefined: <correlationId>)".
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
        console.error('[PlannedVisits] Localization payload could not be parsed.', error);
        window.L10n = window.L10n || {};
        logMissingKeys(window.L10n);
    }
})();
