/**
 * MOD-0182 DL-2 — Barkod Ayarları (BARCODESETTINGS) — the company's one setting record as a form (not a DataTable).
 *
 * SAME-ORIGIN PROXY (pack §11): '/Warehouse/BarcodeSettings/data' reads, '/save' writes the WHOLE setting with the If-Match the read gave.
 * A stale form is refused 409 ("the record changed") and reloaded — never a silent overwrite. The browser never calls the inventory service
 * (5067), /api/warehouse or the Gateway. Without warehouse.barcode.settings.configure the fields are read-only and there is no save button.
 */
'use strict';

const BarcodeSettingsForm = (function () {
    const root = '/Warehouse/BarcodeSettings';
    const L = () => window.L10n || {};
    const W = (key) => (L().Words || {})[key] || '';
    const byId = (id) => document.getElementById(id);
    const form = () => byId('formBarcodeSettings');
    const inputs = () => Array.from(document.querySelectorAll('#formBarcodeSettings [data-setting]'));
    const canConfigure = () => form()?.getAttribute('data-can-configure') === 'true' && window.Permissions?.has?.('warehouse.barcode.settings.configure') === true;
    const getAuthHeaders = (includeJson = false) => window.DitenDataTable?.getAuthHeaders?.(includeJson) || (includeJson ? { 'Content-Type': 'application/json' } : {});
    const token = () => document.querySelector('#formBarcodeSettings input[name="__RequestVerificationToken"]')?.value || '';
    const newKey = () => (window.crypto?.randomUUID ? window.crypto.randomUUID() : 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, (c) => {
        const r = Math.random() * 16 | 0;
        return (c === 'x' ? r : (r & 0x3 | 0x8)).toString(16);
    }));
    const format = (template, ...values) => values.reduce((text, value, i) => text.replace(`{${i}}`, value ?? ''), template || '');
    const when = (iso) => {
        if (!iso) return '';
        const date = new Date(iso);
        return Number.isNaN(date.getTime()) ? '' : date.toLocaleString(document.documentElement.lang || undefined, { dateStyle: 'short', timeStyle: 'short' });
    };

    let state = null; // { settings, etag, key }
    let warehouses = null; // MOD-0182 DL-3: [{ value, text }] — the company's active warehouses (null = not loaded)
    const listField = () => document.querySelector('#formBarcodeSettings [data-setting-list="scanRequiredWarehouseIds"]');

    const request = async (url, options) => {
        try {
            const res = await fetch(url, Object.assign({ credentials: 'same-origin' }, options));
            let json = null;
            try { json = await res.json(); } catch (error) { json = null; }
            return { ok: res.ok, status: res.status, json };
        } catch (error) {
            return { ok: false, status: 0, json: null };
        }
    };

    const failure = (answer) => answer?.json?.error?.message || W('Barcode.Error.ServiceUnavailable');
    const show = (id, visible) => byId(id)?.classList.toggle('d-none', !visible);
    const alertBox = (text) => { const box = byId('bs-form-alert'); if (box) { box.textContent = text || ''; box.classList.toggle('d-none', !text); } };

    const paint = () => {
        inputs().forEach((input) => { input.value = state?.settings?.[input.getAttribute('data-setting')] ?? ''; });
        document.querySelectorAll('[data-setting-error]').forEach((el) => { el.textContent = ''; });
        const updated = byId('bs-updated');
        if (updated) updated.textContent = state?.settings?.updatedAt ? format(W('UpdatedAt'), when(state.settings.updatedAt)) : W('NeverUpdated');
        paintWarehouses();
    };

    /**
     * DL-3 (CCC-37 (a)) — the "scan required" warehouses: the active warehouses as options, the stored ids selected. A stored id that is no
     * longer an active warehouse stays visible (its id as text) so the user can remove it — it is never dropped silently.
     */
    const paintWarehouses = () => {
        const select = listField();
        if (!select) return;
        const stored = Array.isArray(state?.settings?.scanRequiredWarehouseIds) ? state.settings.scanRequiredWarehouseIds.map(String) : [];
        const options = (warehouses || []).map((o) => ({ value: String(o.value), text: o.text || String(o.value) }));
        stored.filter((id) => !options.some((o) => o.value === id)).forEach((id) => options.push({ value: id, text: id }));
        select.replaceChildren(...options.map((o) => {
            const option = document.createElement('option');
            option.value = o.value;
            option.textContent = o.text;
            option.selected = stored.includes(o.value);
            return option;
        }));
    };

    const loadWarehouses = async () => {
        if (!listField()) return;
        const answer = await request(`${root}/warehouses`, { headers: getAuthHeaders() });
        const items = answer.ok && Array.isArray(answer.json?.items) ? answer.json.items : [];
        warehouses = answer.ok ? items : null; // a failed read is asked again on the next load (retry)
        show('bs-warehouses-unavailable', !answer.ok || answer.json?.available === false);
    };

    const load = async () => {
        show('bs-loading', true);
        show('bs-error', false);
        show('bs-card', false);
        const [answer] = await Promise.all([request(`${root}/data`, { headers: getAuthHeaders() }), warehouses ? Promise.resolve() : loadWarehouses()]);
        show('bs-loading', false);
        if (!answer.ok || !answer.json?.settings) {
            const box = byId('bs-error');
            const target = box?.querySelector('[data-bs-error-text]');
            if (target) target.textContent = failure(answer);
            show('bs-error', true);
            return;
        }
        state = { settings: answer.json.settings, etag: answer.json.etag, key: newKey() };
        alertBox('');
        paint();
        show('bs-card', true);
    };

    /** Whole numbers inside each field's range (the same ranges the proxy and the service enforce). */
    const collect = () => {
        const body = {};
        let valid = true;
        inputs().forEach((input) => {
            const name = input.getAttribute('data-setting');
            const value = Number(input.value);
            const ok = input.value.trim() !== '' && Number.isInteger(value) && value >= Number(input.min) && value <= Number(input.max);
            const error = document.querySelector(`[data-setting-error="${name}"]`);
            if (error) error.textContent = ok ? '' : format(W('ValidationRange'), input.min, input.max);
            if (ok) body[name] = value; else valid = false;
        });
        const select = listField();
        if (select) {
            const ids = Array.from(select.selectedOptions).map((o) => o.value);
            const max = Number(select.getAttribute('data-max')) || 200;
            const error = document.querySelector('[data-setting-error="scanRequiredWarehouseIds"]');
            if (error) error.textContent = ids.length > max ? format(W('ValidationMaxWarehouses'), max) : '';
            if (ids.length > max) valid = false; else body.scanRequiredWarehouseIds = ids;
        }
        return valid ? body : null;
    };

    const save = async (event) => {
        event?.preventDefault();
        if (!state || !canConfigure()) return;
        alertBox('');
        const body = collect();
        if (!body) return;
        const button = byId('btnSaveBarcodeSettings');
        if (button) button.disabled = true;
        const headers = Object.assign({}, getAuthHeaders(true), { RequestVerificationToken: token() });
        const answer = await request(`${root}/save`, { method: 'POST', headers, body: JSON.stringify(Object.assign(body, { idempotencyKey: state.key, ifMatch: state.etag })) });
        if (button) button.disabled = false;
        if (!answer.ok) {
            alertBox(failure(answer));
            // "the record changed": the form is stale — take the current record so the next save carries the new If-Match
            if (answer.status === 409) { const current = await request(`${root}/data`, { headers: getAuthHeaders() }); if (current.ok && current.json?.settings) { state = { settings: current.json.settings, etag: current.json.etag, key: newKey() }; paint(); } }
            return;
        }
        state = { settings: answer.json.settings, etag: answer.json.etag, key: newKey() };
        paint();
        window.showToast?.(answer.json?.message || '', 'success');
    };

    return {
        init: function () {
            if (!form()) return;
            form().addEventListener('submit', save);
            byId('btnResetBarcodeSettings')?.addEventListener('click', () => { alertBox(''); paint(); });
            byId('bs-retry')?.addEventListener('click', load);
            load();
        }
    };
})();

document.addEventListener('DOMContentLoaded', () => BarcodeSettingsForm.init());
