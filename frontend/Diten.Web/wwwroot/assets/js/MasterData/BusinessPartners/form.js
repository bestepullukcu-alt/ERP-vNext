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
 *
 * FIX-03 (Beste 2026-11-23): the contacts are a standard DataTable (shared list shell, client mode) and one contact is added /
 * edited in the side panel. The contacts the request carries keep their shape: { contactId, type, name, email, phone }.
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

    // ── contacts — 0..10, a standard DataTable (client mode) fed from the form's own list; added / edited in the side panel ──
    // MOD-0049-FU01 FIX-03 (Beste 2026-11-23): the table is the shared list shell (_ListShell, DataTable v2, data mode "client")
    // driven by the shared list component (DitenDataTable.createList); a contact is added / edited in #offcanvasBusinessPartnerContact
    // (the Golden Reference Slim panel). The list lives here until the partner is saved: the request body is unchanged.
    const contactsTable = () => byId('dt-businesspartner-contacts');
    const contactPanel = () => byId('offcanvasBusinessPartnerContact');
    const panelInstance = () => (contactPanel() && window.bootstrap?.Offcanvas ? window.bootstrap.Offcanvas.getOrCreateInstance(contactPanel()) : null);
    const maxContacts = () => Number(byId('businessPartnerContacts')?.getAttribute('data-max')) || 10;
    const escapeHtml = (value) => String(value ?? '').replace(/[&<>"']/g, (ch) => ({
        '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;'
    }[ch]));
    const dash = '—';
    const cell = (value) => (value === null || value === undefined || value === '' ? dash : escapeHtml(value));
    const typeLabel = (type) => L()[`ContactType_${type}`] || L().ContactType_Other || dash;
    let contacts = [];
    let contactSeq = 0;
    let contactsDt = null;
    let editingUid = null;

    const nextUid = () => { contactSeq += 1; return `contact-${contactSeq}`; };
    const toContact = (source) => ({
        uid: nextUid(),
        contactId: orNull(String(source?.contactId ?? '').trim()),
        type: String(source?.type ?? '').trim(),
        name: String(source?.name ?? '').trim(),
        email: orNull(String(source?.email ?? '').trim()),
        phone: orNull(String(source?.phone ?? '').trim())
    });
    /** What is sent: exactly the contact shape the form always sent (contactId, type, name, email, phone). */
    const readContact = (contact) => ({
        contactId: contact.contactId,
        type: contact.type,
        name: contact.name,
        email: contact.email,
        phone: contact.phone
    });
    /** The contact rule (pack §4.2): a name of 2..120, and an e-mail or a phone, each well formed when given. */
    const contactProblem = (contact) => {
        if (!contact.type || contact.name.length < 2 || contact.name.length > 120) return true;
        if (!contact.email && !contact.phone) return true;
        if (contact.email && (contact.email.length > 256 || !EMAIL.test(contact.email))) return true;
        return Boolean(contact.phone && !PHONE.test(contact.phone));
    };

    const refreshContactsState = () => {
        const full = contacts.length >= maxContacts();
        try { contactsDt?.button?.(0)?.enable?.(!full); } catch (error) { /* no toolbar button yet */ }
        const add = contactsTable()?.closest('.card')?.parentElement?.querySelector('.add-new');
        if (add) add.title = full ? (L().ContactsLimit || '') : '';
    };
    const redrawContacts = () => {
        contactsDt?.ajax?.reload?.(null, false);
        refreshContactsState();
    };

    const renderContactActions = (row) => window.DitenDataTable?.renderActions?.([
        { key: 'editContact', className: 'text-body', icon: 'bx bx-edit', attrs: { 'data-id': row.uid, title: L().EditContact, 'aria-label': L().EditContact } },
        { key: 'removeContact', className: 'text-danger', icon: 'bx bx-trash', text: L().RemoveContact, attrs: { 'data-id': row.uid } }
    ]) || '';

    const panelAlert = (sentence) => {
        const box = byId('businessPartnerContactAlert');
        if (!box) return;
        box.textContent = sentence || '';
        box.classList.toggle('d-none', !sentence);
    };
    const openContactPanel = (uid) => {
        const contact = uid ? contacts.find((item) => item.uid === uid) : null;
        if (uid && !contact) return;
        if (!contact && contacts.length >= maxContacts()) {
            showFieldError('contacts', L().ContactsLimit);
            return;
        }
        editingUid = contact ? contact.uid : null;
        const title = byId('offcanvasBusinessPartnerContactLabel');
        if (title) title.textContent = (contact ? title.dataset.titleEdit : title.dataset.titleAdd) || title.textContent;
        const typeSelect = byId('bpContactType');
        if (typeSelect) typeSelect.value = contact?.type || typeSelect.options[0]?.value || '';
        byId('bpContactName').value = contact?.name || '';
        byId('bpContactEmail').value = contact?.email || '';
        byId('bpContactPhone').value = contact?.phone || '';
        panelAlert('');
        panelInstance()?.show();
    };
    /** "Save" in the panel: the form's list only — nothing is sent until the partner is saved. */
    const saveContactPanel = () => {
        const draft = {
            type: trimmed('bpContactType'),
            name: trimmed('bpContactName'),
            email: orNull(trimmed('bpContactEmail')),
            phone: orNull(trimmed('bpContactPhone'))
        };
        if (contactProblem(draft)) {
            panelAlert(L().ContactRule);
            return;
        }
        if (editingUid) {
            contacts = contacts.map((item) => (item.uid === editingUid ? Object.assign({}, item, draft) : item));
        } else {
            if (contacts.length >= maxContacts()) { panelAlert(L().ContactsLimit); return; }
            contacts.push(Object.assign(toContact(null), draft));
        }
        editingUid = null;
        errorHost('contacts')?.classList.add('d-none');
        panelInstance()?.hide();
        redrawContacts();
    };
    const removeContact = ({ id }) => {
        contacts = contacts.filter((item) => item.uid !== id);
        redrawContacts();
    };

    const initContacts = async (stored) => {
        contacts = (Array.isArray(stored) ? stored : []).slice(0, maxContacts()).map(toContact);
        const table = contactsTable();
        if (!table || !window.DitenDataTable?.createList) return;
        byId('btnSaveContact')?.addEventListener('click', saveContactPanel);
        byId('formBusinessPartnerContact')?.addEventListener('submit', (event) => { event.preventDefault(); saveContactPanel(); });
        // The table sits inside the partner's form: Enter in its search box must not save the partner.
        table.closest('.card')?.addEventListener('keydown', (event) => {
            if (event.key === 'Enter' && event.target?.matches?.('input')) event.preventDefault();
        });

        const list = await window.DitenDataTable.createList({
            tableEl: table,
            dataMode: 'client',
            // The source is the form's own list (client mode): DataTables asks this function, never a URL.
            ajax: (request, callback) => callback({ data: contacts.slice() }),
            actions: { onRowAction: { editContact: ({ id }) => openContactPanel(id), removeContact } },
            // The columns a reader may hide / order; there is no Save View button here (the toolbar is only "Add Contact").
            savedView: {
                moduleKey: 'MasterData',
                pageKey: 'BusinessPartnerContacts',
                saveViewColumnIndexes: [1, 2, 3, 4],
                defaultVisibleColumnIndexes: [1, 2, 3, 4],
                baseOrder: [[2, 'asc']]
            },
            config: {
                order: [[2, 'asc']],
                pageLength: 10,
                language: { emptyTable: L().NoContacts },
                buttons: [{
                    text: `<i class="icon-base bx bx-plus icon-sm me-0 me-sm-2"></i><span class="d-none d-sm-inline-block">${escapeHtml(L().AddContact)}</span>`,
                    className: 'add-new btn btn-primary',
                    attr: { type: 'button', id: 'btnAddContact' },
                    action: () => openContactPanel(null)
                }],
                columns: [
                    { data: 'uid', name: 'control' },
                    { data: 'type', name: 'type' },
                    { data: 'name', name: 'name' },
                    { data: 'email', name: 'email' },
                    { data: 'phone', name: 'phone' },
                    { data: 'uid', name: 'action' }
                ],
                columnDefs: [
                    { targets: 0, className: 'control', searchable: false, orderable: false, responsivePriority: 2, render: () => '' },
                    { targets: 1, render: (data, type) => (type === 'display' ? escapeHtml(typeLabel(data)) : typeLabel(data)) },
                    { targets: 2, render: (data) => `<span class="fw-medium text-heading">${cell(data)}</span>` },
                    { targets: [3, 4], render: (data) => (data ? `<span dir="ltr">${escapeHtml(data)}</span>` : dash) },
                    { targets: -1, searchable: false, orderable: false, className: 'cell-fit all text-end pe-3', render: (data, type, row) => renderContactActions(row) }
                ],
                initComplete: () => refreshContactsState()
            }
        });
        contactsDt = list?.dt || null;
        refreshContactsState();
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
            contacts: contacts.map(readContact)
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
        // The panel already refused a bad contact; a list that still holds one (or too many) is said at the table.
        if (payload.contacts.length > maxContacts()) {
            showFieldError('contacts', L().ContactsLimit);
            clean = false;
        } else if (payload.contacts.some(contactProblem)) {
            showFieldError('contacts', L().ContactRule);
            clean = false;
        }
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
        initContacts(stored);
        form.addEventListener('submit', submit);
        loadCountries();
    };

    return { init, buildPayload, validate, contactProblem, openContactPanel, saveContactPanel, removeContact };
})();

document.addEventListener('DOMContentLoaded', () => { BusinessPartnerForm.init(); });
