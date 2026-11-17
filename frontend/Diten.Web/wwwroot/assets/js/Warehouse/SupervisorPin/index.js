/**
 * MOD-0182 DL-2 — Sorumlu PIN'i (SUPERVISORPIN) — the reader's OWN override PIN: its status and the form that sets it (not a DataTable).
 *
 * SAME-ORIGIN PROXY (pack §11): '/Warehouse/SupervisorPin/status' reads GET /barcode/supervisor-pin (setAt?, expiresAt?, lockedUntil?,
 * lastLockedUntil? + the proxy's `expired`), '/set' sends the new PIN. The browser never calls the inventory service (5067), /api/warehouse
 * or the Gateway.
 *
 * THE PIN: typed into autocomplete="off" fields, sent once in the request body and wiped from the fields at once — success or not. It is
 * never written to the page, to web storage, to the URL or to the console.
 *
 * WHAT THE STATUS SHOWS: the expiry date ("expired" once it has passed); the end of a RUNNING lock — the line is absent when there is none;
 * the last lock time — the line is absent when no lock was ever set, and stays after the lock ended and after a new PIN.
 */
'use strict';

const SupervisorPinPage = (function () {
    const root = '/Warehouse/SupervisorPin';
    const L = () => window.L10n || {};
    const W = (key) => (L().Words || {})[key] || '';
    const byId = (id) => document.getElementById(id);
    const getAuthHeaders = (includeJson = false) => window.DitenDataTable?.getAuthHeaders?.(includeJson) || (includeJson ? { 'Content-Type': 'application/json' } : {});
    const token = () => document.querySelector('#formSupervisorPin input[name="__RequestVerificationToken"]')?.value || '';
    const newKey = () => (window.crypto?.randomUUID ? window.crypto.randomUUID() : 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, (c) => {
        const r = Math.random() * 16 | 0;
        return (c === 'x' ? r : (r & 0x3 | 0x8)).toString(16);
    }));
    const format = (template, ...values) => values.reduce((text, value, i) => text.replace(`{${i}}`, value ?? ''), template || '');
    const locale = () => document.documentElement.lang || undefined;
    const day = (iso) => {
        const date = new Date(iso);
        return Number.isNaN(date.getTime()) ? '' : date.toLocaleDateString(locale(), { dateStyle: 'medium' });
    };
    const when = (iso) => {
        const date = new Date(iso);
        return Number.isNaN(date.getTime()) ? '' : date.toLocaleString(locale(), { dateStyle: 'medium', timeStyle: 'short' });
    };

    let key = newKey();

    const request = async (url, options) => {
        try {
            const res = await fetch(url, Object.assign({ credentials: 'same-origin', cache: 'no-store' }, options));
            let json = null;
            try { json = await res.json(); } catch (error) { json = null; }
            return { ok: res.ok, status: res.status, json };
        } catch (error) {
            return { ok: false, status: 0, json: null };
        }
    };

    const failure = (answer) => answer?.json?.error?.message || W('Barcode.Error.ServiceUnavailable');
    const show = (id, visible) => byId(id)?.classList.toggle('d-none', !visible);
    const alertBox = (text) => { const box = byId('sp-form-alert'); if (box) { box.textContent = text || ''; box.classList.toggle('d-none', !text); } };

    /** The four states of the status card: loading, error (+ retry), empty (no PIN yet), the dates. */
    const paint = (status) => {
        const has = !!status.setAt;
        show('sp-none', !has);
        show('sp-dates', has);
        if (has) {
            const state = byId('sp-state');
            state.innerHTML = '';
            const badge = document.createElement('span');
            badge.className = `badge ${status.expired ? 'bg-label-danger' : 'bg-label-success'}`;
            const icon = document.createElement('i');
            icon.className = `bx ${status.expired ? 'bx-error-circle' : 'bx-check-circle'} me-1`;
            icon.setAttribute('aria-hidden', 'true');
            badge.append(icon, document.createTextNode(W(status.expired ? 'StatusExpired' : 'StatusValid')));
            state.append(badge);
            byId('sp-setat').textContent = day(status.setAt);
            byId('sp-expiresat').textContent = day(status.expiresAt);
        }

        // the running lock: only when the answer carries lockedUntil
        show('sp-locked', !!status.lockedUntil);
        byId('sp-locked-text').textContent = status.lockedUntil ? format(W('StatusLockedUntil'), when(status.lockedUntil)) : '';
        // the last lock: only when the answer carries lastLockedUntil
        show('sp-lastlock', !!status.lastLockedUntil);
        byId('sp-lastlock-text').textContent = status.lastLockedUntil ? format(W('StatusLastLock'), when(status.lastLockedUntil)) : '';
    };

    const load = async () => {
        show('sp-loading', true);
        show('sp-error', false);
        show('sp-status', false);
        const answer = await request(`${root}/status`, { headers: getAuthHeaders() });
        show('sp-loading', false);
        if (!answer.ok || !answer.json?.status) {
            const target = byId('sp-error')?.querySelector('[data-sp-error-text]');
            if (target) target.textContent = failure(answer);
            show('sp-error', true);
            return;
        }
        paint(answer.json.status);
        show('sp-status', true);
    };

    const wipe = () => { document.querySelectorAll('#formSupervisorPin [data-pin]').forEach((input) => { input.value = ''; }); };

    const save = async (event) => {
        event.preventDefault();
        alertBox('');
        const pin = byId('sp-pin').value;
        const repeat = byId('sp-pin-repeat').value;
        const shaped = /^\d{4,8}$/.test(pin);
        byId('sp-pin-error').textContent = shaped ? '' : W('ValidationPin');
        byId('sp-pin-repeat-error').textContent = !shaped || pin === repeat ? '' : W('ValidationPinRepeat');
        if (!shaped || pin !== repeat) return;

        const button = byId('btnSaveSupervisorPin');
        button.disabled = true;
        const headers = Object.assign({}, getAuthHeaders(true), { RequestVerificationToken: token() });
        const answer = await request(`${root}/set`, { method: 'POST', headers, body: JSON.stringify({ idempotencyKey: key, pin }) });
        button.disabled = false;
        wipe(); // success or not: the PIN does not stay in the page
        key = newKey();
        if (!answer.ok) { alertBox(failure(answer)); return; }
        window.showToast?.(answer.json?.message || '', 'success');
        load();
    };

    return {
        init: function () {
            const form = byId('formSupervisorPin');
            if (!form) return;
            form.addEventListener('submit', save);
            byId('sp-retry')?.addEventListener('click', load);
            load();
        }
    };
})();

document.addEventListener('DOMContentLoaded', () => SupervisorPinPage.init());
