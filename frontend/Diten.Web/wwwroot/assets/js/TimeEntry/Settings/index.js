/*
 * MOD-0280-FU01 T2b — Time Entry settings.
 *
 * The time-administrator pool is one position (MOD-0288's own list, the existing positions reader). The timer switch is
 * per legal entity and OFF for every entity that has no row (D12): the page lists EVERY legal entity of the tenant
 * (MDM lookup) merged with the stored switch rows. Switching ON needs a reason — the legal basis — written on the page
 * (never a browser prompt): an empty reason is stopped here and refused by Platform too (TIMER_SWITCH_REASON_REQUIRED).
 * Every write carries the row's expectedVersion (0 when there is no row). No inline style (FG-003).
 *
 * T3 (pack §21.3 N3) — the weekly reminder switch rides the SAME settings PUT as the pool (one versioned, audited
 * command): it sends the pool as it stands, so turning the reminder on or off never clears the pool, and the pool save
 * leaves the reminder out (the server keeps it). A refused save puts the switch back where the server has it.
 *
 * DL-11 — each legal entity also shows its time zone (none: the organisation's time) and when it was last changed,
 * never by whom. The zone shares the row's version with the timer switch; "use organisation time" sends an explicit
 * null. The list of zones is the browser's and a few names it leaves out; Platform has the last word on what is a zone.
 *
 * A read or a write that fails is said on the notice line, which stays, and as a toast (one toast when the page opens).
 */
(function (root) {
    'use strict';

    var doc = root.document;
    var core = root.TimeEntryCore;
    var L = {};
    var state = { settings: null, switches: [], entities: [], opening: null, zoning: null, zoneBusy: {} };

    function t(key) { return L[key] || key; }
    function fmt(text) {
        var args = Array.prototype.slice.call(arguments, 1);
        return args.reduce(function (out, value, i) { return out.split('{' + i + '}').join(String(value)); }, String(text || ''));
    }
    function byId(id) { return doc.getElementById(id); }
    function el(tag, cls, text) {
        var node = doc.createElement(tag);
        if (cls) { node.className = cls; }
        if (text !== undefined && text !== null) { node.textContent = text; }
        return node;
    }
    function clear(node) { while (node && node.firstChild) { node.removeChild(node.firstChild); } return node; }
    function announce(message, kind) {
        var line = byId('tsNotice');
        if (!line) { return; }
        line.textContent = message || '';
        line.className = 'time-entry-notice time-entry-notice-' + (kind || 'info');
    }
    /** A read or a write that failed: the notice line stays, the toast calls the eye to it. */
    function sayFailure(message) {
        announce(message, 'warning');
        if (typeof root.showToast === 'function') { root.showToast(message, 'error'); }
    }
    function failure(result) {
        return core.failureMessage({ status: result.status, reasonCode: result.reasonCode }, t);
    }
    function instant(iso) {
        if (!iso) { return t('NeverChanged'); }
        try { return new Intl.DateTimeFormat(doc.documentElement.getAttribute('lang') || 'en', { dateStyle: 'medium', timeStyle: 'short' }).format(new Date(iso)); } catch (e) { return iso; }
    }

    function readL10n() {
        var read = function (id) {
            var node = byId(id);
            try { return node ? JSON.parse(node.textContent || '{}') : {}; } catch (e) { return {}; }
        };
        return Object.assign({}, read('time-entry-errors-l10n'), read('timesettings-l10n'));
    }

    function unwrapList(payload) {
        if (Array.isArray(payload)) { return payload; }
        var data = payload && (payload.data !== undefined ? payload.data : payload.Data);
        if (Array.isArray(data)) { return data; }
        return (payload && payload.items) || (data && data.items) || [];
    }

    function request(method, url, body) {
        var options = { method: method, credentials: 'same-origin', headers: { 'Accept': 'application/json' } };
        if (body !== undefined) {
            options.headers['Content-Type'] = 'application/json';
            options.body = JSON.stringify(body);
        }
        return root.fetch(url, options).then(function (response) {
            return response.text().then(function (text) {
                var parsed = null;
                try { parsed = text ? JSON.parse(text) : null; } catch (e) { parsed = null; }
                return { ok: response.ok, status: response.status, body: parsed, data: parsed && parsed.data !== undefined ? parsed.data : parsed, reasonCode: parsed && (parsed.reason_code || parsed.reasonCode) || null };
            });
        }, function () { return { ok: false, status: 0, body: null, data: null, reasonCode: null }; });
    }

    /** Both pickers: searchable, "nothing found" in the page's language, the drawn box named by the field's label,
     *  and the field's icon opens the list. */
    function dressPicker(select, options) {
        var $ = root.jQuery;
        if (!$ || !$.fn || !$.fn.select2) { return; }
        $(select).select2(Object.assign({ width: '100%', language: { noResults: function () { return t('DtZeroRecords'); } } }, options));
        var icon = select.previousElementSibling;
        if (icon && icon.classList.contains('diten-field-icon')) { icon.onclick = function () { $(select).select2('open'); }; }
        var drawn = select.nextElementSibling;
        var box = drawn && drawn.querySelector('.select2-selection');
        if (box) { box.setAttribute('aria-labelledby', (select.id + 'Label ' + (box.getAttribute('aria-labelledby') || '')).trim()); }
    }

    // ── pool ───────────────────────────────────────────────────────────────────────────────────────────────────

    function renderPool(positions) {
        var select = byId('tsPoolPosition');
        var none = select.querySelector('option[value=""]');
        clear(select);
        select.appendChild(none || el('option', null, t('PoolNone')));
        positions.forEach(function (p) {
            var id = p.id || p.Id;
            if (!id) { return; }
            var code = p.code || p.Code || '';
            var name = p.name || p.Name || '';
            var option = el('option', null, code ? code + ' — ' + name : name);
            option.value = id;
            select.appendChild(option);
        });
        select.value = state.settings && state.settings.timeAdminPoolPositionId ? state.settings.timeAdminPoolPositionId : '';
        select.disabled = !!state.settingsUnreadable;
        var saveButton = byId('tsSavePool');
        if (saveButton) { saveButton.disabled = !!state.settingsUnreadable; }
        dressPicker(select);
    }

    function savePool() {
        if (state.settingsUnreadable) { return Promise.resolve(null); }
        var value = byId('tsPoolPosition').value || null;
        return request('PUT', '/TimeEntry/api/settings', {
            expectedVersion: state.settings ? state.settings.version : 0, timeAdminPoolPositionId: value
        }).then(function (result) {
            if (!result.ok) { sayFailure(failure(result)); return result; }
            state.settings = result.data;
            announce(t('PoolSaved'));
            if (typeof root.showToast === 'function') { root.showToast(t('PoolSaved'), 'success'); }
            return result;
        });
    }

    // ── weekly reminder ─────────────────────────────────────────────────────────────────────────────────────────

    function renderReminder() {
        var box = byId('tsWeeklyReminder');
        if (!box) { return; }
        box.checked = !!(state.settings && state.settings.weeklyReminderEnabled);
        box.disabled = !!state.settingsUnreadable;
        // M4 — the switch is on but this server's scheduler does not run the reminder job: say so, visibly.
        var warning = byId('tsReminderJobOff');
        if (warning) { warning.hidden = !(box.checked && state.settings && state.settings.reminderJobEnabled === false); }
    }

    function saveReminder(enabled) {
        if (state.settingsUnreadable) { return Promise.resolve(null); }
        var box = byId('tsWeeklyReminder');
        if (box) { box.disabled = true; }
        return request('PUT', '/TimeEntry/api/settings', {
            expectedVersion: state.settings ? state.settings.version : 0,
            timeAdminPoolPositionId: state.settings ? state.settings.timeAdminPoolPositionId || null : null,
            weeklyReminderEnabled: !!enabled
        }).then(function (result) {
            if (!result.ok) {
                announce(result.reasonCode ? failure(result) : t('ReminderSaveFailed'), 'warning');
                renderReminder();
                return result;
            }
            state.settings = result.data;
            renderReminder();
            var message = state.settings.weeklyReminderEnabled ? t('ReminderSavedOn') : t('ReminderSavedOff');
            announce(message);
            if (typeof root.showToast === 'function') { root.showToast(message, 'success'); }
            return result;
        });
    }

    // ── switches ───────────────────────────────────────────────────────────────────────────────────────────────

    /** Every legal entity of the tenant with its switch — a missing row is OFF (D12). Rows for entities the lookup did
     * not return are still shown, so a switched-on entity can always be switched off. */
    function mergedRows() {
        var byEntity = {};
        state.switches.forEach(function (s) { byEntity[String(s.legalEntityId)] = s; });
        var rows = state.entities.map(function (e) {
            var id = String(e.legalEntityId || e.id);
            return { legalEntityId: id, name: e.displayName || e.legalName || e.code || id, code: e.code || '', setting: byEntity[id] || null };
        });
        state.switches.forEach(function (s) {
            if (!rows.some(function (r) { return r.legalEntityId === String(s.legalEntityId); })) {
                rows.push({ legalEntityId: String(s.legalEntityId), name: String(s.legalEntityId), code: '', setting: s });
            }
        });
        return rows;
    }

    function renderSwitches() {
        var held = holdOpenZoneForm(byId('tsSwitches'));
        var host = clear(byId('tsSwitches'));
        byId('tsLoading').hidden = true;
        if (state.switchesUnreadable) {
            host.appendChild(el('p', 'text-muted', t('SettingsUnavailable')));
            return;
        }
        var rows = mergedRows();
        if (!rows.length) {
            host.appendChild(el('p', 'text-muted', t('NoLegalEntities')));
            return;
        }
        var table = el('table', 'table time-entry-switches');
        var head = el('tr');
        [t('ColLegalEntity'), t('ColTimer'), t('ColChanged'), t('ColReason'), t('ColTimeZone'), ''].forEach(function (h) { head.appendChild(el('th', null, h)); });
        var thead = el('thead'); thead.appendChild(head); table.appendChild(thead);
        var body = el('tbody');
        rows.forEach(function (row) {
            var on = !!(row.setting && row.setting.timerEnabled);
            var tr = el('tr', 'time-entry-switch-row');
            tr.setAttribute('data-legal-entity', row.legalEntityId);
            var name = el('td');
            name.appendChild(el('span', 'fw-medium', row.name));
            if (row.code) { name.appendChild(el('small', 'text-muted d-block', row.code)); }
            tr.appendChild(name);
            var status = el('td');
            status.appendChild(el('span', 'badge ' + (on ? 'bg-label-success' : 'bg-label-secondary'), on ? t('TimerOn') : t('TimerOff')));
            tr.appendChild(status);
            tr.appendChild(el('td', 'text-muted', row.setting ? instant(row.setting.changedAtUtc) : t('NeverChanged')));
            tr.appendChild(el('td', 'time-entry-switch-reason', row.setting && row.setting.reason ? row.setting.reason : '—'));
            tr.appendChild(zoneCell(row));
            var action = el('td', 'text-end');
            var button = el('button', 'btn btn-sm ' + (on ? 'btn-label-danger' : 'btn-label-primary'), on ? t('SwitchOff') : t('SwitchOn'));
            button.type = 'button';
            button.setAttribute('data-switch', on ? 'off' : 'on');
            button.addEventListener('click', function () {
                if (on) { switchOff(row); } else { state.opening = row.legalEntityId; state.zoning = null; renderSwitches(); }
            });
            action.appendChild(button);
            tr.appendChild(action);
            body.appendChild(tr);

            if (!on && state.opening === row.legalEntityId) {
                var formRow = el('tr', 'time-entry-switch-form');
                var cell = el('td');
                cell.colSpan = 6;
                var label = el('label', 'form-label', t('SwitchReason'));
                label.setAttribute('for', 'tsReason-' + row.legalEntityId);
                var field = el('textarea', 'form-control');
                field.id = 'tsReason-' + row.legalEntityId;
                field.rows = 2; field.maxLength = 1000;
                var error = el('div', 'invalid-feedback time-entry-inline-error');
                error.id = 'tsReasonError'; error.hidden = true;
                var actions = el('div', 'time-entry-correction-actions');
                var save = el('button', 'btn btn-sm btn-primary', t('SwitchSave'));
                save.type = 'button'; save.id = 'tsSwitchSave';
                save.addEventListener('click', function () { switchOn(row, field.value); });
                var cancel = el('button', 'btn btn-sm btn-label-secondary', t('Cancel'));
                cancel.type = 'button';
                cancel.addEventListener('click', function () { state.opening = null; renderSwitches(); });
                actions.appendChild(save); actions.appendChild(cancel);
                cell.appendChild(label); cell.appendChild(field); cell.appendChild(error); cell.appendChild(actions);
                formRow.appendChild(cell);
                body.appendChild(formRow);
            }

            if (state.zoning === row.legalEntityId) { body.appendChild(zoneFormRow(row, held)); }
        });
        table.appendChild(body);
        var wrap = el('div', 'table-responsive');
        wrap.appendChild(table);
        host.appendChild(wrap);
        var zonePicker = host.querySelector('.time-entry-zone-form select');
        if (zonePicker) { dressPicker(zonePicker, { matcher: matchZone }); }
        if (held && held.focus && held.id === state.zoning && zonePicker) { (byId(held.focus) || zonePicker).focus(); }
    }

    /** What the open zone form holds, read before the table is drawn again: an answer for another row must not put the
     *  stored zone back over the one being chosen, nor drop the keyboard out of the form. */
    function holdOpenZoneForm(host) {
        var form = host.querySelector('.time-entry-zone-form');
        if (!form) { return null; }
        var select = form.querySelector('select');
        // An open search list lives outside the form (its box holds the keyboard); close it before the select goes.
        var open = !!form.querySelector('.select2-container--open');
        var within = form.contains(doc.activeElement) ? doc.activeElement.id || select.id : null;
        var held = { id: form.getAttribute('data-legal-entity'), value: select.value, focus: open ? select.id : within };
        if (open) { root.jQuery(select).select2('close'); }
        return held;
    }

    // ── time zone (DL-11) ──────────────────────────────────────────────────────────────────────────────────────

    /** The company's zone (none: the organisation's time) and when it last changed. Never who changed it. */
    function zoneCell(row) {
        var cell = el('td', 'time-entry-switch-zone');
        var zone = row.setting && row.setting.timeZoneId;
        cell.appendChild(el('span', 'time-entry-zone-name d-block', zone || t('TimeZoneTenant')));
        var changed = row.setting && row.setting.timeZoneChangedAtUtc;
        if (changed) { cell.appendChild(el('small', 'time-entry-zone-changed text-muted d-block', fmt(t('TimeZoneChangedOn'), instant(changed)))); }
        var button = el('button', 'btn btn-sm btn-label-secondary', t('TimeZoneChange'));
        button.type = 'button';
        button.setAttribute('data-zone', 'change');
        button.setAttribute('aria-label', [t('TimeZoneChange'), t('ColTimeZone'), row.name].join(', '));
        button.addEventListener('click', function () {
            state.zoning = row.legalEntityId; state.opening = null; renderSwitches();
            var picker = byId('tsZone-' + row.legalEntityId);
            if (picker) { picker.focus(); }
        });
        cell.appendChild(button);
        return cell;
    }

    // A browser's list may keep the older spelling of these zones: each pair is one choice, named by the newer name.
    var RENAMED_ZONES = {
        'Asia/Kolkata': 'Asia/Calcutta', 'Asia/Ho_Chi_Minh': 'Asia/Saigon', 'Asia/Kathmandu': 'Asia/Katmandu',
        'Asia/Yangon': 'Asia/Rangoon', 'Europe/Kyiv': 'Europe/Kiev'
    };

    /** An IANA name as it is read: the underscores are spaces. Only the text of a choice, never its value. */
    function spaced(name) { return name.replace(/_/g, ' '); }

    /** What two spellings are compared as: spaces for underscores, no case, no accents, and one i for İ, I, ı, i. */
    function folded(text) {
        return spaced(String(text)).normalize('NFD').replace(/[\u0300-\u036f]/g, '').replace(/\u0131/g, 'i').toLowerCase();
    }

    /** A zone is found by its text however it is typed. Only the comparison is folded, never the choice's value. */
    function matchZone(params, option) {
        var term = folded(params.term || '');
        if (!term.trim()) { return option; }
        return folded(option.text).indexOf(term) > -1 ? option : null;
    }

    /** The choices: the browser's zones, UTC (its list has none) and the pairs, in order. The stored value is always one
     *  of them, written as it is stored, so that saving without a change sends it back unchanged. */
    function zoneChoices(current) {
        var names = typeof Intl.supportedValuesOf === 'function' ? Intl.supportedValuesOf('timeZone') : [];
        var texts = Object.create(null);
        names.concat('UTC').forEach(function (name) { texts[name] = spaced(name); });
        Object.keys(RENAMED_ZONES).forEach(function (newer) {
            var older = RENAMED_ZONES[newer];
            delete texts[older];
            delete texts[newer];
            texts[current === older ? older : newer] = spaced(newer + ' (' + older + ')');
        });
        if (current && !texts[current]) { texts[current] = spaced(current); }
        return Object.keys(texts)
            .map(function (value) { return { value: value, text: texts[value] }; })
            .sort(function (a, b) { return a.text < b.text ? -1 : 1; });
    }

    function zoneFormRow(row, held) {
        var current = (row.setting && row.setting.timeZoneId) || '';
        var formRow = el('tr', 'time-entry-zone-form');
        formRow.setAttribute('data-legal-entity', row.legalEntityId);
        var cell = el('td');
        cell.colSpan = 6;
        var label = el('label', 'form-label', t('TimeZonePick'));
        label.setAttribute('for', 'tsZone-' + row.legalEntityId);
        label.id = 'tsZone-' + row.legalEntityId + 'Label';
        var select = el('select', 'form-select');
        select.id = 'tsZone-' + row.legalEntityId;
        var none = el('option', null, t('TimeZonePick'));
        none.value = '';
        select.appendChild(none);
        zoneChoices(current).forEach(function (choice) {
            var option = el('option', null, choice.text);
            option.value = choice.value;
            select.appendChild(option);
        });
        select.value = held && held.id === row.legalEntityId ? held.value : current;
        var field = el('div', 'diten-field');
        var icon = el('i', 'bx bx-time-five diten-field-icon');
        icon.setAttribute('aria-hidden', 'true');
        field.appendChild(icon); field.appendChild(select);
        var error = el('div', 'invalid-feedback time-entry-inline-error');
        error.id = 'tsZoneError'; error.hidden = true;
        error.setAttribute('role', 'alert');
        var actions = el('div', 'time-entry-correction-actions');
        var save = el('button', 'btn btn-sm btn-primary', t('TimeZoneSave'));
        save.type = 'button'; save.id = 'tsZoneSave';
        save.addEventListener('click', function () {
            if (!select.value) { error.textContent = t('TimeZonePick'); error.hidden = false; return; }
            putZone(row, select.value);
        });
        actions.appendChild(save);
        if (current) {
            var remove = el('button', 'btn btn-sm btn-label-primary', t('TimeZoneRemove'));
            remove.type = 'button'; remove.id = 'tsZoneRemove';
            remove.addEventListener('click', function () { putZone(row, null); });
            actions.appendChild(remove);
        }
        var cancel = el('button', 'btn btn-sm btn-label-secondary', t('Cancel'));
        cancel.type = 'button';
        cancel.addEventListener('click', function () { closeZone(row.legalEntityId); });
        actions.appendChild(cancel);
        if (state.zoneBusy[row.legalEntityId]) {
            Array.prototype.forEach.call(actions.children, function (button) { button.disabled = true; });
        }
        cell.appendChild(label); cell.appendChild(field); cell.appendChild(error); cell.appendChild(actions);
        formRow.appendChild(cell);
        return formRow;
    }

    /** The answer of a write replaces the row, so the next write carries its version; the list is not read again. */
    function keep(row, saved) {
        state.switches = state.switches.filter(function (s) { return String(s.legalEntityId) !== row.legalEntityId; }).concat([saved]);
    }

    /** The zone form is gone: the keyboard goes back to the button that opened it. */
    function closeZone(legalEntityId) {
        state.zoning = null;
        renderSwitches();
        var button = doc.querySelector('#tsSwitches tr[data-legal-entity="' + legalEntityId + '"] button[data-zone="change"]');
        if (button) { button.focus(); }
    }

    /** The zone form's own error line: what the last save of the open company was refused for, or nothing. */
    function zoneError(legalEntityId, message) {
        var line = state.zoning === legalEntityId ? byId('tsZoneError') : null;
        if (!line) { return; }
        line.textContent = message;
        line.hidden = !message;
    }

    /** While a zone write is on its way its form's buttons are off: a second click would be answered as a stale version. */
    function holdZoneForm(legalEntityId, busy) {
        state.zoneBusy[legalEntityId] = busy;
        if (state.zoning !== legalEntityId) { return; }
        Array.prototype.forEach.call(doc.querySelectorAll('#tsSwitches .time-entry-zone-form button'), function (button) {
            button.disabled = busy;
        });
    }

    /** timeZoneId is always in the body: null is how the organisation's time is asked for. */
    function putZone(row, timeZoneId) {
        holdZoneForm(row.legalEntityId, true);
        zoneError(row.legalEntityId, '');
        return request('PUT', '/TimeEntry/api/settings/legal-entities/' + encodeURIComponent(row.legalEntityId) + '/time-zone', {
            expectedVersion: row.setting ? row.setting.version : 0, timeZoneId: timeZoneId
        }).catch(function () {
            // request() answers a fetch that fails; an answer that breaks off half way is rejected, and said here.
            return { ok: false, status: 0, data: null, reasonCode: null };
        }).then(function (result) {
            holdZoneForm(row.legalEntityId, false);
            if (!result.ok) {
                var why = failure(result);
                sayFailure(why);
                zoneError(row.legalEntityId, why);
                return result;
            }
            keep(row, result.data);
            var message = fmt(t('TimeZoneSaved'), row.name);
            announce(message);
            if (typeof root.showToast === 'function') { root.showToast(message, 'success'); }
            if (state.zoning === row.legalEntityId) { closeZone(row.legalEntityId); } else { renderSwitches(); }
            return result;
        });
    }

    function putSwitch(row, enabled, reason) {
        return request('PUT', '/TimeEntry/api/settings/legal-entities/' + encodeURIComponent(row.legalEntityId), {
            expectedVersion: row.setting ? row.setting.version : 0, timerEnabled: enabled, reason: reason
        }).then(function (result) {
            if (!result.ok) { sayFailure(failure(result)); return result; }
            keep(row, result.data);
            state.opening = null;
            var message = fmt(enabled ? t('SwitchSavedOn') : t('SwitchSavedOff'), row.name);
            announce(message);
            if (typeof root.showToast === 'function') { root.showToast(message, 'success'); }
            renderSwitches();
            return result;
        });
    }

    /** ON needs its reason — stopped here before anything is sent. */
    function switchOn(row, reason) {
        var text = String(reason || '').trim();
        if (!text) {
            var error = byId('tsReasonError');
            if (error) { error.textContent = t('SwitchReasonRequired'); error.hidden = false; }
            return Promise.resolve({ ok: false });
        }
        return putSwitch(row, true, text);
    }

    function switchOff(row) {
        var go = function () { putSwitch(row, false, null); };
        if (typeof root.showConfirm === 'function') { root.showConfirm(fmt(t('SwitchOffConfirm'), row.name), go); } else { go(); }
    }

    // ── boot ───────────────────────────────────────────────────────────────────────────────────────────────────

    function init() {
        if (!byId('timeEntrySettings')) { return Promise.resolve(null); }
        L = readL10n();
        byId('tsSavePool').addEventListener('click', savePool);
        var reminder = byId('tsWeeklyReminder');
        if (reminder) { reminder.addEventListener('change', function () { saveReminder(reminder.checked); }); }
        return Promise.all([
            request('GET', '/TimeEntry/api/settings'),
            request('GET', '/TimeEntry/Settings/lookup/positions'),
            request('GET', '/TimeEntry/api/settings/legal-entities'),
            request('GET', '/TimeEntry/Settings/lookup/legal-entities')
        ]).then(function (results) {
            // CT (BL-486 #2): a settings or switch read that failed is UNREADABLE, not "empty": a made-up version 0 would be
            // refused at best, and a missing switch row would show a switched-on entity as OFF. Nothing on that part saves.
            state.settingsUnreadable = !results[0].ok;
            state.switchesUnreadable = !results[2].ok;
            state.settings = results[0].ok ? results[0].data : null;
            var unread = [];
            if (state.settingsUnreadable || state.switchesUnreadable) { unread.push(t('SettingsUnavailable')); }
            if (!results[1].ok && !state.settingsUnreadable) { unread.push(t('PositionsUnavailable')); }
            if (!results[3].ok && !state.switchesUnreadable) { unread.push(t('LegalEntitiesUnavailable')); }
            // One toast, for the first thing that could not be read; the line takes each in turn and keeps the last.
            if (unread.length) { sayFailure(unread[0]); }
            unread.slice(1).forEach(function (message) { announce(message, 'warning'); });
            renderReminder();
            renderPool(results[1].ok ? unwrapList(results[1].body) : []);
            state.switches = results[2].ok ? unwrapList(results[2].body) : [];
            state.entities = results[3].ok ? unwrapList(results[3].body) : [];
            renderSwitches();
            return state;
        });
    }

    root.TimeEntrySettings = { init: init, switchOn: switchOn, switchOff: switchOff, savePool: savePool, saveReminder: saveReminder, rows: mergedRows, state: function () { return state; } };

    if (doc.readyState === 'loading') { doc.addEventListener('DOMContentLoaded', init); }
    else if (!root.__timeSettingsNoAutoInit) { init(); }
})(typeof window !== 'undefined' ? window : globalThis);
