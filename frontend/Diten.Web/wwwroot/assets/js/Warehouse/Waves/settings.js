/**
 * MOD-0180 DL-4 — the warehouse's wave setting (FU-0180-SETTINGS-UI; pack §4.5, §8.13, §8.19): the side panel of the Wave Dashboard.
 *
 * A warehouse takes waves only when wave management is switched on AND its time zone is set (otherwise every wave write answers
 * WAVE_SETTINGS_REQUIRED). This panel reads the setting of ONE warehouse and writes the whole of it back with a reason: the same-origin proxy
 * '/Warehouse/Waves/settings/{warehouseId}' (GET = warehouse.waves.read, POST = warehouse.waves.settings.configure) → Gateway → the service's own
 * endpoint. The write carries a fresh Idempotency-Key and If-Match = the setting's ETag (W/"0" before the first write). Switching wave management
 * OFF makes the service open the pending orders' tasks without a wave in the same request — its answer (pendingRelease) is written here in words.
 * The panel is absent for a reader without the configure key; the service's [HasPermission] and rules stay the authority.
 */
'use strict';

window.WaveSettings = (function () {
    const root = '/Warehouse/Waves';
    const configureKey = 'warehouse.waves.settings.configure';
    const L = () => window.L10n || {};
    const W = (key) => (L().Words || {})[key] || '';
    const byId = (id) => document.getElementById(id);
    const can = (key) => window.Permissions?.has?.(key) === true;
    const getAuthHeaders = (includeJson = false) => window.DitenDataTable?.getAuthHeaders?.(includeJson) || (includeJson ? { 'Content-Type': 'application/json' } : {});
    const newKey = () => (window.crypto?.randomUUID ? window.crypto.randomUUID() : 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, (c) => {
        const r = Math.random() * 16 | 0;
        return (c === 'x' ? r : (r & 0x3 | 0x8)).toString(16);
    }));
    const token = () => document.querySelector('#formWaveSettings input[name="__RequestVerificationToken"]')?.value
        || document.querySelector('input[name="__RequestVerificationToken"]')?.value || '';
    const offcanvas = () => (byId('offcanvasWaveSettings') ? window.bootstrap?.Offcanvas.getOrCreateInstance(byId('offcanvasWaveSettings')) : null);
    const format = (template, ...values) => values.reduce((text, value, i) => text.replace(`{${i}}`, value ?? ''), template || '');
    const locale = () => document.documentElement.lang || undefined;
    const dateText = (value) => (value ? new Date(value).toLocaleString(locale()) : '');
    const text = (id, value) => { const el = byId(id); if (el) el.textContent = value || ''; };
    const show = (id, visible) => byId(id)?.classList.toggle('d-none', !visible);
    const failure = (answer) => answer?.json?.error?.message || W('Wave.Error.Generic');

    let state = null;      // { warehouseId, etag, key }
    let onSaved = null;

    const getJson = async (url) => {
        const res = await fetch(url, { credentials: 'same-origin', headers: getAuthHeaders() });
        let json = null;
        try { json = await res.json(); } catch (error) { json = null; }
        return { ok: res.ok, status: res.status, json };
    };

    const post = async (url, body) => {
        const headers = Object.assign({}, getAuthHeaders(true), { RequestVerificationToken: token() });
        const res = await fetch(url, { method: 'POST', credentials: 'same-origin', headers, body: JSON.stringify(body) });
        let json = null;
        try { json = await res.json(); } catch (error) { json = null; }
        return { ok: res.ok, status: res.status, json };
    };

    // The IANA zones this browser knows (the service decides whether it accepts one); the stored zone is always offered, even when unknown here.
    const zones = () => { try { return Intl.supportedValuesOf('timeZone'); } catch (error) { return []; } };
    const fillZones = (current) => {
        const select = byId('wsTimeZone');
        if (!select) return;
        const list = zones();
        if (current && list.indexOf(current) === -1) list.unshift(current);
        select.replaceChildren(new Option(select.dataset.placeholder || '', ''), ...list.map((zone) => new Option(zone, zone)));
        select.value = current || '';
    };

    const clearErrors = () => {
        ['wsAlert', 'wsTimeZoneError', 'wsThresholdError', 'wsReasonError'].forEach((id) => text(id, ''));
        show('wsAlert', false);
    };
    const alertText = (message) => { text('wsAlert', message); show('wsAlert', !!message); };

    // What the service counts for the warehouse (read only): the orders waiting for a wave, the ones being released, and the stuck list.
    const renderFacts = (settings) => {
        text('wsDeferred', format(W('Settings.Deferred'), settings.deferredOrderCount ?? 0));
        text('wsReleasing', format(W('Settings.Releasing'), settings.releasingOrderCount ?? 0));
        const stuck = Array.isArray(settings.stuckOrders) ? settings.stuckOrders : [];
        const list = byId('wsStuck');
        if (list) list.replaceChildren(...stuck.map((order) => {
            const item = document.createElement('li');
            item.textContent = [order.outboundNumber, dateText(order.firstFailedAtUtc)].filter(Boolean).join(' · ');
            return item;
        }));
        show('wsStuckBlock', stuck.length > 0);
    };

    // The answer of the write that switched wave management off (draft §3.9 PendingRelease), in words — never a code.
    const renderPending = (pending) => {
        const box = byId('wsResult');
        if (!box) return;
        box.replaceChildren();
        show('wsResult', !!pending);
        if (!pending) return;
        const line = (value) => { const p = document.createElement('p'); p.className = 'mb-1'; p.textContent = value; box.appendChild(p); };
        line(format(W('Settings.PendingRelease'), pending.issuedCount ?? 0, pending.remainingCount ?? 0));
        const failed = Array.isArray(pending.failed) ? pending.failed : [];
        if (failed.length) line(format(W('Settings.PendingFailed'), failed.length, failed.map((f) => f.outboundNumber).filter(Boolean).join(', ')));
        if (pending.stopReason) line(W(`Settings.Stop.${pending.stopReason}`) || W('Settings.StopOther'));
    };

    const fill = (settings) => {
        byId('wsManaged').checked = settings.waveManaged === true;
        fillZones(settings.timeZoneId || '');
        byId('wsRiskMinutes').value = settings.riskMinutesBeforeCutoff ?? '';
        byId('wsRiskPercent').value = settings.riskProgressPercent ?? '';
        byId('wsPendingMinutes').value = settings.pendingTaskMinutes ?? '';
        renderFacts(settings);
    };

    /** Opens the panel for one warehouse ({ id, text }); false when the reader may not configure, no warehouse is given or the read fails. */
    const open = async (warehouse, options = {}) => {
        if (!can(configureKey) || !warehouse?.id || !byId('offcanvasWaveSettings')) return false;
        const answer = await getJson(`${root}/settings/${encodeURIComponent(warehouse.id)}`);
        if (!answer.ok || !answer.json?.settings) { window.showToast?.(failure(answer), 'error'); return false; }
        onSaved = typeof options.onSaved === 'function' ? options.onSaved : null;
        state = { warehouseId: warehouse.id, etag: answer.json.etag, key: newKey() };
        clearErrors();
        renderPending(null);
        byId('wsWarehouse').value = warehouse.text || W('NameUnknown');
        byId('wsReason').value = '';
        fill(answer.json.settings);
        offcanvas()?.show();
        return true;
    };

    const whole = (id) => { const raw = (byId(id).value || '').trim(); return raw === '' ? null : Number(raw); };
    const inRange = (n, max) => Number.isInteger(n) && n >= 1 && n <= max;

    const submit = async () => {
        if (!state || !can(configureKey)) return false;
        clearErrors();
        const body = {
            idempotencyKey: state.key,
            ifMatch: state.etag,
            waveManaged: byId('wsManaged').checked,
            timeZoneId: byId('wsTimeZone').value || null,
            riskMinutesBeforeCutoff: whole('wsRiskMinutes'),
            riskProgressPercent: whole('wsRiskPercent'),
            pendingTaskMinutes: whole('wsPendingMinutes'),
            reason: byId('wsReason').value.trim()
        };
        // the service owns every rule; these only spare the reader a round trip
        if (body.waveManaged && !body.timeZoneId) { text('wsTimeZoneError', W('Settings.ValidationTimeZone')); return false; }
        if (!inRange(body.riskMinutesBeforeCutoff, 1440) || !inRange(body.riskProgressPercent, 100) || !inRange(body.pendingTaskMinutes, 1440)) {
            text('wsThresholdError', W('Settings.ValidationThresholds'));
            return false;
        }
        if (body.reason.length < 10 || body.reason.length > 500) { text('wsReasonError', W('Settings.ValidationReason')); return false; }

        const answer = await post(`${root}/settings/${encodeURIComponent(state.warehouseId)}`, body);
        if (!answer.ok) {
            alertText(failure(answer));
            // a refusal is final for this key (a corrected form is another request); an unknown outcome keeps the key so a retry cannot write twice
            if (answer.status >= 400 && answer.status < 500) state.key = newKey();
            if (answer.status === 409 || answer.status === 412) {
                // somebody else wrote the setting: show what is stored now with its new ETag (the reader's reason is kept)
                const fresh = await getJson(`${root}/settings/${encodeURIComponent(state.warehouseId)}`);
                if (fresh.ok && fresh.json?.settings) { state.etag = fresh.json.etag; fill(fresh.json.settings); }
            }
            return false;
        }

        const settings = answer.json?.settings || {};
        state.etag = answer.json?.etag || state.etag;
        state.key = newKey();
        byId('wsReason').value = '';
        fill(settings);
        window.showToast?.(answer.json?.message || '', 'success');
        if (settings.pendingRelease) renderPending(settings.pendingRelease);     // the panel stays open: the reader must see what the switch did
        else offcanvas()?.hide();
        onSaved?.(settings);
        return true;
    };

    const bind = () => { byId('btnSaveWaveSettings')?.addEventListener('click', submit); };

    return { open, submit, bind };
})();

document.addEventListener('DOMContentLoaded', () => window.WaveSettings.bind());
