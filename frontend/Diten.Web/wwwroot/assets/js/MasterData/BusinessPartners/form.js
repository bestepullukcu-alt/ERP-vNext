/**
 * MOD-0049-FU01 DL-2 — Business Partner Create / Edit form (shared by Create.cshtml and Edit.cshtml).
 *
 * The form is sent as JSON to the same-origin proxy with the page's anti-forgery token. Nothing here names a service
 * port or the Gateway.
 *
 * COUNTRIES come from the proxy only (Platform's ISO list). No country list is kept in this file: if the list cannot be
 * read, the field says so and the form cannot be saved — it never falls back to a list of its own.
 *
 * There is no code field (the code is given on create and never changes) and an edit never sends roles (C-5).
 */
'use strict';

const BusinessPartnerForm = (function () {
    const endpoint = '/MasterData/BusinessPartners/api';
    const pageRoot = '/MasterData/BusinessPartners';
    const PHONE = /^\+?[0-9 ()-]{5,32}$/;
    const EMAIL = /^[^@\s]+@[^@\s]+\.[^@\s]+$/;

    const L = () => window.L10n || {};
    const form = document.getElementById('businessPartnerForm');
    const byId = (id) => document.getElementById(id);
    const getAuthHeaders = () => ({ 'X-Requested-With': 'XMLHttpRequest', Accept: 'application/json' });
    const trimmed = (id) => String(byId(id)?.value ?? '').trim();
    const orNull = (value) => (value === '' ? null : value);
    let countriesReady = false;
    let saving = false;

    // ── field messages ───────────────────────────────────────────────────────────────────────────────────────────
    const errorHost = (field) => form?.querySelector(`[data-error-for="${field}"]`);
    const showFieldError = (field, sentence) => {
        const host = errorHost(field);
        if (!host) return;
        if (sentence) host.textContent = sentence;
        host.classList.remove('d-none');
    };
    const clearFieldErrors = () => {
        form?.querySelectorAll('[data-error-for]').forEach((host) => {
            host.classList.add('d-none');
            // A field whose message was replaced by a refusal sentence gets its own hint back.
            const hint = host.getAttribute('data-hint');
            if (hint) host.textContent = hint;
        });
        form?.querySelectorAll('[data-contact-error]').forEach((host) => host.classList.add('d-none'));
        const summary = byId('businessPartnerFormErrors');
        if (summary) { summary.textContent = ''; summary.classList.add('d-none'); }
    };
    const showSummary = (sentences) => {
        const summary = byId('businessPartnerFormErrors');
        if (!summary) return;
        summary.textContent = sentences.filter(Boolean).join(' ');
        summary.classList.remove('d-none');
        summary.scrollIntoView?.({ block: 'nearest' });
    };

    // ── countries — from the proxy only ──────────────────────────────────────────────────────────────────────────
    const loadCountries = async () => {
        const select = byId('bpCountry');
        if (!select) return;
        try {
            const response = await fetch(`${endpoint}/countries`, { method: 'GET', credentials: 'same-origin', headers: getAuthHeaders() });
            let json = {};
            try { json = await response.json(); } catch (error) { json = {}; }
            const items = response.ok && Array.isArray(json?.data) ? json.data.filter((item) => item && item.code) : [];
            if (!items.length) throw new Error('The country list is empty or could not be read.');

            const selected = select.getAttribute('data-selected') || '';
            items.forEach((item) => {
                const option = document.createElement('option');
                option.value = item.code;
                option.textContent = `${item.code} — ${item.name || item.code}`;
                if (item.code === selected) option.selected = true;
                select.appendChild(option);
            });
            countriesReady = true;
        } catch (error) {
            // The field's error state: the list is missing, so no country can be chosen and nothing can be saved.
            console.error('[BusinessPartners] The country list could not be read.', error);
            select.disabled = true;
            select.classList.add('is-invalid');
            showFieldError('countryCode', L().CountriesUnavailable);
            byId('btnSaveBusinessPartner')?.setAttribute('disabled', 'disabled');
        }
        if (window.jQuery && window.jQuery.fn?.select2) {
            const $select = window.jQuery(select);
            $select.wrap('<div class="position-relative"></div>').select2({
                dropdownParent: $select.parent(),
                placeholder: $select.find('option[value=""]').text() || ''
            });
        }
    };

    // ── contacts — a repeating group, 0..10 ──────────────────────────────────────────────────────────────────────
    const contactsHost = () => byId('businessPartnerContacts');
    const contactRows = () => Array.from(contactsHost()?.querySelectorAll('[data-contact-row]') || []);
    const maxContacts = () => Number(contactsHost()?.getAttribute('data-max')) || 10;
    const refreshContactsState = () => {
        const count = contactRows().length;
        byId('businessPartnerNoContacts')?.classList.toggle('d-none', count > 0);
        const add = byId('btnAddContact');
        if (add) {
            add.disabled = count >= maxContacts();
            add.title = count >= maxContacts() ? (L().ContactsLimit || '') : '';
        }
    };
    const addContact = (contact) => {
        const template = byId('businessPartnerContactTemplate');
        const host = contactsHost();
        if (!template || !host || contactRows().length >= maxContacts()) return;
        const row = template.content.firstElementChild.cloneNode(true);
        const set = (name, value) => {
            const field = row.querySelector(`[data-contact="${name}"]`);
            if (field && value !== null && value !== undefined) field.value = value;
        };
        if (contact) {
            set('contactId', contact.contactId);
            set('type', contact.type);
            set('name', contact.name);
            set('email', contact.email);
            set('phone', contact.phone);
        }
        row.querySelector('[data-contact-remove]')?.addEventListener('click', () => {
            row.remove();
            refreshContactsState();
        });
        host.appendChild(row);
        refreshContactsState();
    };
    const readContact = (row) => {
        const value = (name) => String(row.querySelector(`[data-contact="${name}"]`)?.value ?? '').trim();
        return {
            contactId: orNull(value('contactId')),
            type: value('type'),
            name: value('name'),
            email: orNull(value('email')),
            phone: orNull(value('phone'))
        };
    };
    /** The contact rule (pack §4.2): a name of 2..120, and an e-mail or a phone, each well formed when given. */
    const contactProblem = (contact) => {
        if (!contact.type || contact.name.length < 2 || contact.name.length > 120) return true;
        if (!contact.email && !contact.phone) return true;
        if (contact.email && (contact.email.length > 256 || !EMAIL.test(contact.email))) return true;
        return Boolean(contact.phone && !PHONE.test(contact.phone));
    };

    // ── the request ──────────────────────────────────────────────────────────────────────────────────────────────
    const isEdit = () => form?.getAttribute('data-mode') === 'edit';
    const buildPayload = () => {
        const payload = {
            legalName: trimmed('bpLegalName'),
            shortName: trimmed('bpShortName'),
            taxNumber: orNull(trimmed('bpTaxNumber')),
            address: {
                countryCode: trimmed('bpCountry'),
                city: trimmed('bpCity'),
                district: orNull(trimmed('bpDistrict')),
                addressLine: orNull(trimmed('bpAddressLine')),
                postalCode: orNull(trimmed('bpPostalCode'))
            },
            contacts: contactRows().map(readContact)
        };
        if (isEdit()) {
            // The read this edit was made on; roles are never sent on an edit.
            payload.expectedVersion = Number(form.getAttribute('data-version'));
        } else {
            payload.roles = Array.from(form.querySelectorAll('input[name="roles"]:checked')).map((input) => input.value);
        }
        return payload;
    };

    /** The form's own check before anything is sent; MDM checks again and is the judge. Returns true when clean. */
    const validate = (payload) => {
        let clean = true;
        const fail = (field) => { showFieldError(field); clean = false; };
        if (payload.legalName.length < 2 || payload.legalName.length > 200) fail('legalName');
        if (payload.shortName.length < 2 || payload.shortName.length > 60) fail('shortName');
        if (payload.taxNumber !== null && !/^[A-Za-z0-9-]{1,30}$/.test(payload.taxNumber)) fail('taxNumber');
        if (!/^[A-Z]{2}$/.test(payload.address.countryCode)) fail('countryCode');
        if (payload.address.city.length < 1 || payload.address.city.length > 100) fail('city');
        if (payload.address.postalCode !== null && !/^[A-Za-z0-9 -]{1,20}$/.test(payload.address.postalCode)) fail('postalCode');
        if (!isEdit() && payload.roles.length === 0) fail('roles');
        contactRows().forEach((row) => {
            if (contactProblem(readContact(row))) {
                row.querySelector('[data-contact-error]')?.classList.remove('d-none');
                clean = false;
            }
        });
        return clean;
    };

    // A refusal that belongs to one field is shown at that field as well as in the summary.
    const FIELD_OF_CODE = {
        MDM_BP_SHORT_NAME_DUPLICATE: 'shortName',
        MDM_BP_TAX_NUMBER_DUPLICATE: 'taxNumber',
        MDM_BP_ROLES_REQUIRED: 'roles',
        MDM_BP_CONTACT_INVALID: 'contacts'
    };
    const showRefusal = (json) => {
        const bridge = window.DitenRefusal;
        const keys = window.BusinessPartnerErrorKeys || {};
        const sentences = bridge ? bridge.messages(json, keys, L(), 'BusinessPartners') : [L().ErrorOccurred];
        (bridge ? bridge.codesOf(json) : []).forEach((code) => {
            const field = FIELD_OF_CODE[code];
            if (field && L()[keys[code]]) showFieldError(field, L()[keys[code]]);
        });
        showSummary(sentences);
    };

    const antiForgeryToken = () => form?.querySelector('input[name="__RequestVerificationToken"]')?.value || '';

    const submit = async (event) => {
        event.preventDefault();
        if (saving) return;
        clearFieldErrors();
        if (!countriesReady) {
            showFieldError('countryCode', L().CountriesUnavailable);
            return;
        }
        const payload = buildPayload();
        if (!validate(payload)) {
            showSummary([L().FormInvalid]);
            return;
        }

        saving = true;
        const button = byId('btnSaveBusinessPartner');
        button?.setAttribute('disabled', 'disabled');
        try {
            const id = form.getAttribute('data-id');
            const response = await fetch(isEdit() ? `${endpoint}/${encodeURIComponent(id)}` : endpoint, {
                method: isEdit() ? 'PUT' : 'POST',
                credentials: 'same-origin',
                headers: Object.assign(getAuthHeaders(), {
                    'Content-Type': 'application/json',
                    RequestVerificationToken: antiForgeryToken()
                }),
                body: JSON.stringify(payload)
            });
            let json = {};
            try { json = await response.json(); } catch (error) { json = {}; }
            if (!response.ok) {
                showRefusal(json);
                return;
            }
            const savedId = isEdit() ? id : json?.data;
            window.location.href = savedId ? `${pageRoot}/Details/${encodeURIComponent(savedId)}` : pageRoot;
        } catch (error) {
            console.error('[BusinessPartners] The form could not be saved.', error);
            showSummary([L().ErrorOccurred]);
        } finally {
            saving = false;
            button?.removeAttribute('disabled');
        }
    };

    const init = () => {
        if (!form) return;
        let stored = [];
        try { stored = JSON.parse(byId('businesspartner-contacts')?.textContent || '[]') || []; } catch (error) { stored = []; }
        stored.forEach(addContact);
        refreshContactsState();
        byId('btnAddContact')?.addEventListener('click', () => addContact(null));
        form.addEventListener('submit', submit);
        loadCountries();
    };

    return { init, buildPayload, validate, contactProblem };
})();

document.addEventListener('DOMContentLoaded', () => { BusinessPartnerForm.init(); });
