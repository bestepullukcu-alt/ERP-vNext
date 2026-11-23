/**
 * MOD-0180 DL-4 — Dalga Ayrıntısı (WAVEDETAIL) — the wave's detail page (pack §8.15). Not a DataTable: one wave, read at read time through the
 * same-origin proxy '/Warehouse/Waves' (never the inventory service, /api/warehouse or the Gateway).
 *
 * The head: number, the status line (every step an icon AND a word), the cutoff on the WAREHOUSE's clock and — when the browser's zone shows another
 * minute — the reader's own clock (D-3), the countdown, the three progress bars (pack §8.8 — counts, computed by the service at read time).
 * The tabs: Siparişler (pick / pack / ship status per order — owner decision K-5), Görevler (MOD-0178's pick tasks in the wave's route order),
 * Yük (per zone / aisle and per picker), Olay geçmişi. The actions — "Serbest bırak", "İptal", "Kalan görevleri geri çek" — each only when the
 * reader's key and the wave's state allow it; a stale wave (409 WAVE_CONFLICT) says "Kayıt değişti, yenileyin." and offers the refresh.
 */
'use strict';

const WaveDetail = (function () {
    const root = '/Warehouse/Waves';
    const L = () => window.L10n || {};
    const W = (key) => (L().Words || {})[key] || '';
    const byId = (id) => document.getElementById(id);
    const esc = (value) => String(value ?? '').replace(/[&<>"']/g, (c) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));
    const can = (key) => window.Permissions?.has?.(key) === true;
    const getAuthHeaders = (includeJson = false) => window.DitenDataTable?.getAuthHeaders?.(includeJson)
        || (includeJson ? { 'Content-Type': 'application/json', Accept: 'application/json' } : { Accept: 'application/json' });
    const newKey = () => (window.crypto?.randomUUID ? window.crypto.randomUUID() : 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, (c) => {
        const r = Math.random() * 16 | 0;
        return (c === 'x' ? r : (r & 0x3 | 0x8)).toString(16);
    }));
    const token = () => document.querySelector('input[name="__RequestVerificationToken"]')?.value || '';
    const modal = (id) => (byId(id) ? window.bootstrap?.Modal.getOrCreateInstance(byId(id)) : null);
    const format = (template, ...values) => values.reduce((text, value, i) => text.replace(`{${i}}`, value ?? ''), template || '');
    const locale = () => document.documentElement.lang || undefined;
    const dateText = (value) => (value ? new Date(value).toLocaleString(locale()) : '—');
    const showAlert = (id, text) => { const box = byId(id); if (box) { box.textContent = text || ''; box.classList.toggle('d-none', !text); } };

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

    const failure = (answer) => answer?.json?.error?.message || W('Wave.Error.Generic');
    const waveId = () => byId('wd-page')?.getAttribute('data-wave-id') || '';

    let current = null; // { wave, etag }
    let timer = null;

    // ─── Looks: an icon AND a word, never colour alone ───────────────────────
    const statusLook = {
        Draft: ['secondary', 'bx-pencil'], Releasing: ['info', 'bx-loader-alt'], Released: ['info', 'bx-play-circle'], Picking: ['primary', 'bx-package'],
        Completed: ['success', 'bx-check-circle'], PartiallyCompleted: ['warning', 'bx-adjust'], Cancelled: ['dark', 'bx-block']
    };
    const badge = (tone, icon, text) => `<span class="badge bg-label-${tone}"><i class="bx ${icon} me-1" aria-hidden="true"></i>${esc(text)}</span>`;
    const statusBadge = (status) => { const [tone, icon] = statusLook[status] || ['secondary', 'bx-question-mark']; return badge(tone, icon, W(`Wave.Status.${status}`)); };

    const orderLook = {
        NotStarted: ['secondary', 'bx-time'], InProgress: ['primary', 'bx-loader-circle'], Done: ['success', 'bx-check'], Pending: ['secondary', 'bx-time'],
        Packed: ['success', 'bx-package'], ReadyToShip: ['info', 'bx-send'], Shipped: ['success', 'bx-check-double']
    };
    const orderBadge = (prefix, value) => {
        if (!value) return '—';
        const [tone, icon] = orderLook[value] || ['secondary', 'bx-question-mark'];
        return badge(tone, icon, W(`${prefix}${value}`));
    };
    const stateLook = {
        Planned: ['secondary', 'bx-pencil'], Issued: ['primary', 'bx-play-circle'], Withdrawn: ['warning', 'bx-undo'], Excluded: ['danger', 'bx-error'],
        Removed: ['dark', 'bx-minus-circle'], OrderCancelled: ['dark', 'bx-block']
    };
    const taskLook = { Open: ['secondary', 'bx-time'], InProgress: ['primary', 'bx-loader-circle'], Completed: ['success', 'bx-check'], Cancelled: ['dark', 'bx-block'] };

    // ─── Head ────────────────────────────────────────────────────────────────
    // The path a wave walks; a wave that left it (Cancelled / PartiallyCompleted) shows its own end as the last step.
    const steps = (status) => {
        if (status === 'Cancelled') return ['Draft', 'Cancelled'];
        return ['Draft', 'Released', 'Picking', status === 'PartiallyCompleted' ? 'PartiallyCompleted' : 'Completed'];
    };

    const renderStatusLine = (status) => {
        const shown = status === 'Releasing' ? 'Draft' : status;
        const path = steps(status);
        const at = path.indexOf(shown);
        byId('wd-statusline').innerHTML = path.map((step, i) => {
            const [tone, icon] = statusLook[step];
            const state = i < at ? 'done' : i === at ? 'current' : 'next';
            const label = W(`Wave.Status.${step}`);
            return `<li class="d-flex align-items-center gap-2" ${state === 'current' ? 'aria-current="step"' : ''}>`
                + `<span class="badge ${state === 'next' ? 'bg-label-secondary' : `bg-${state === 'current' ? tone : `label-${tone}`}`}">`
                + `<i class="bx ${state === 'done' ? 'bx-check' : icon} me-1" aria-hidden="true"></i>${esc(label)}</span>`
                + (state === 'current' ? `<span class="visually-hidden">${esc(W('StatusLine.Current'))}</span>` : '')
                + (i < path.length - 1 ? '<i class="bx bx-chevron-right text-muted" aria-hidden="true"></i>' : '') + '</li>';
        }).join('') + (status === 'Releasing' ? `<li>${statusBadge('Releasing')}</li>` : '');
    };

    const renderCountdown = () => {
        const el = byId('wd-countdown');
        if (!el || !current) return;
        const w = current.wave;
        if (['Completed', 'PartiallyCompleted', 'Cancelled'].includes(w.status)) { el.textContent = ''; return; }
        const c = window.WaveCutoff.countdown(w.cutoffAtUtc, new Date());
        el.innerHTML = c.past
            ? `<i class="bx bx-error text-danger me-1" aria-hidden="true"></i>${esc(format(W('Cutoff.Passed'), c.hours, c.minutes))}`
            : `<i class="bx bx-hourglass me-1" aria-hidden="true"></i>${esc(format(W('Cutoff.Left'), c.hours, c.minutes))}`;
    };

    const bar = (label, percent, extra) => `<div class="col-12 col-md-4"><div class="d-flex justify-content-between small"><span>${esc(label)}</span>`
        + `<span class="fw-medium">${esc(format(W('PercentValue'), percent))}</span></div>`
        + `<div class="progress" role="progressbar" aria-label="${esc(label)}" aria-valuenow="${Number(percent) || 0}" aria-valuemin="0" aria-valuemax="100">`
        + `<div class="progress-bar" style="width:${Number(percent) || 0}%"></div></div>`
        + (extra ? `<small class="text-muted">${esc(extra)}</small>` : '') + '</div>';

    const renderHead = () => {
        const w = current.wave;
        byId('wd-title').textContent = w.number || '';
        byId('wd-subtitle').innerHTML = statusBadge(w.status)
            + (w.atRisk === true ? ` ${badge('danger', 'bx-error', W('Wave.Risk.AtRisk'))}` : '');
        renderStatusLine(w.status);
        byId('wd-warehouse').textContent = w.warehouseCode || '—';
        byId('wd-type').textContent = W(`Wave.Type.${w.waveType}`);
        byId('wd-shipto').textContent = w.shipToFilter || '—';
        byId('wd-responsible').textContent = w.responsibleUserId ? (w.responsibleName || W('NameUnknown')) : '—';
        byId('wd-totals').textContent = format(W('TotalsValue'), w.orderCount ?? 0, w.lineCount ?? 0, w.plannedTaskCount ?? 0);
        byId('wd-note').textContent = w.note || '—';

        const clocks = window.WaveCutoff.clocks(w, window.WaveCutoff.userZone(), locale());
        byId('wd-cutoff-warehouse').textContent = clocks.warehouse || '—';
        byId('wd-cutoff-zone').textContent = format(W('Cutoff.WarehouseClock'), clocks.zone);
        const mine = byId('wd-cutoff-user');
        mine.textContent = clocks.user ? format(W('Cutoff.YourTime'), clocks.user) : '';
        mine.classList.toggle('d-none', !clocks.user);
        renderCountdown();

        const warnings = (w.limitWarnings || []).map((x) => format(W(`Wave.LimitWarning.${x.kind}`), x.actual, x.limit)).join(' ');
        showAlert('wd-warnings', warnings);
        const readonly = w.status === 'Cancelled' ? format(W('ReadonlyCancelled'), w.cancelReason || '—')
            : ['Completed', 'PartiallyCompleted'].includes(w.status) ? W('ReadonlyCompleted') : w.status === 'Releasing' ? W('ReadonlyReleasing') : '';
        showAlert('wd-readonly', readonly);

        byId('wd-progress-card')?.classList.toggle('d-none', !w.progress);
        if (w.progress) {
            byId('wd-progress').innerHTML = bar(W('Progress.Pick'), w.progress.pickPercent, format(W('TasksDoneOfTotal'), w.progress.pickTasksDone, w.progress.pickTasksTotal))
                + bar(W('Progress.Pack'), w.progress.packPercent) + bar(W('Progress.Ship'), w.progress.shipPercent, format(W('ReadyToShipValue'), w.progress.readyToShipCount));
        }

        const route = byId('wd-route');
        if (route) {
            route.textContent = w.routeSummary
                ? format(W('RouteSummary'), w.routeSummary.taskCount, w.routeSummary.proxyDistance, w.routeSummary.fallbackCount) : W('RouteNone');
        }

        byId('wd-btn-release')?.classList.toggle('d-none', w.status !== 'Draft');
        byId('wd-btn-cancel')?.classList.toggle('d-none', w.status !== 'Draft');
        byId('wd-btn-recall')?.classList.toggle('d-none', !['Released', 'Picking'].includes(w.status));
    };

    // ─── Tabs ────────────────────────────────────────────────────────────────
    const emptyRow = (columns, text) => `<tr><td colspan="${columns}" class="text-muted">${esc(text)}</td></tr>`;

    const fill = async (target, columns, url, emptyText, draw) => {
        const body = byId(target);
        if (!body) return;
        body.innerHTML = emptyRow(columns, W('Loading'));
        const answer = await getJson(url);
        if (!answer.ok) { body.innerHTML = `<tr><td colspan="${columns}" class="text-danger">${esc(failure(answer))}</td></tr>`; return; }
        const items = answer.json?.items || [];
        body.innerHTML = items.length ? items.map(draw).join('') : emptyRow(columns, emptyText);
    };

    const loadOrders = () => fill('wd-orders', 6, `${root}/orders/${encodeURIComponent(waveId())}?page=1`, W('EmptyOrders'), (o) => {
        const [tone, icon] = stateLook[o.state] || ['secondary', 'bx-question-mark'];
        return `<tr><td class="font-monospace">${esc(o.outboundNumber)}</td><td>${badge(tone, icon, W(`Wave.OrderState.${o.state}`))}`
            + (o.closeReason ? `<small class="text-muted d-block text-break">${esc(o.closeReason)}</small>` : '') + '</td>'
            + `<td>${esc(format(W('LinesTasksValue'), o.lineCount ?? 0, o.plannedTaskCount ?? 0))}</td>`
            + `<td>${orderBadge('Wave.PickStatus.', o.pickStatus)}</td><td>${orderBadge('Wave.PackStatus.', o.packStatus)}</td><td>${orderBadge('Wave.ShipStatus.', o.shipStatus)}</td></tr>`;
    });

    const loadTasks = () => fill('wd-tasks', 7, `${root}/tasks/${encodeURIComponent(waveId())}?page=1`, W('EmptyTasks'), (t) => {
        const [tone, icon] = taskLook[t.status] || ['secondary', 'bx-question-mark'];
        return `<tr><td>${esc(t.sequence)}</td><td class="font-monospace">${esc(t.taskNumber)}</td><td class="font-monospace">${esc(t.outboundNumber)}</td>`
            + `<td>${esc(t.binCode)} <small class="text-muted">${esc(t.zoneKey)}</small>`
            + (t.routeFallback ? ` <span class="badge bg-label-warning"><i class="bx bx-info-circle me-1" aria-hidden="true"></i>${esc(W('RouteFallback'))}</span>` : '') + '</td>'
            + `<td>${esc(format(W('QuantityValue'), t.confirmedQuantity, t.plannedQuantity, t.baseUomId))}</td>`
            + `<td>${badge(tone, icon, W(`Wave.TaskStatus.${t.status}`))}</td>`
            + `<td>${esc(t.assigneeUserId ? (t.assigneeName || W('NameUnknown')) : '—')}</td></tr>`;
    });

    const loadLoad = async () => {
        const zones = byId('wd-zones');
        const pickers = byId('wd-pickers');
        zones.innerHTML = emptyRow(4, W('Loading'));
        pickers.innerHTML = emptyRow(2, W('Loading'));
        const answer = await getJson(`${root}/load/${encodeURIComponent(waveId())}`);
        if (!answer.ok) {
            zones.innerHTML = `<tr><td colspan="4" class="text-danger">${esc(failure(answer))}</td></tr>`;
            pickers.innerHTML = '';
            return;
        }
        const z = answer.json?.zones || [];
        const p = answer.json?.pickers || [];
        zones.innerHTML = z.length ? z.map((x) => `<tr><td>${esc(x.zoneKey)}</td><td>${esc(x.aisle || '—')}</td><td>${esc(x.plannedTaskCount)}</td><td>${esc(x.orderCount)}</td></tr>`).join('')
            : emptyRow(4, W('EmptyLoad'));
        pickers.innerHTML = p.length ? p.map((x) => `<tr><td>${esc(x.name || W('NameUnknown'))}</td><td>${esc(x.taskCount)}</td></tr>`).join('') : emptyRow(2, W('EmptyPickers'));
    };

    const loadEvents = async () => {
        const host = byId('wd-events');
        host.innerHTML = `<li class="text-muted">${esc(W('Loading'))}</li>`;
        const answer = await getJson(`${root}/events/${encodeURIComponent(waveId())}?page=1`);
        if (!answer.ok) { host.innerHTML = `<li class="text-danger">${esc(failure(answer))}</li>`; return; }
        const items = (answer.json?.items || []).slice().reverse();
        host.innerHTML = items.length ? items.map((e) => `<li><span class="fw-medium">${esc(W(`Wave.Event.${e.kind}`))}</span>`
            + ` <small class="text-muted">${esc(dateText(e.atUtc))} · ${esc(e.system ? W('ActorSystem') : (e.actorName || W('NameUnknown')))}</small>`
            + (e.data?.reason ? `<small class="d-block text-break">${esc(e.data.reason)}</small>` : '') + '</li>').join('')
            : `<li class="text-muted">${esc(W('EmptyEvents'))}</li>`;
    };

    const loaded = { tasks: false, load: false, events: false };

    const loadWave = async () => {
        showAlert('wd-error', '');
        showAlert('wd-conflict', '');
        const answer = await getJson(`${root}/wave/${encodeURIComponent(waveId())}`);
        byId('wd-loading')?.classList.add('d-none');
        if (!answer.ok) { byId('wd-body')?.classList.add('d-none'); showAlert('wd-error', failure(answer)); return; }
        current = { wave: answer.json.wave, etag: answer.json.etag };
        byId('wd-body')?.classList.remove('d-none');
        renderHead();
        loadOrders();
        if (loaded.tasks) loadTasks();
        if (loaded.load) loadLoad();
        if (loaded.events) loadEvents();
    };

    // ─── Actions ─────────────────────────────────────────────────────────────
    // A stale wave: say so and reload — never a silent overwrite (D-14).
    const refused = (answer, alertId) => {
        if (answer.json?.error?.code === 'WAVE_CONFLICT') { showAlert('wd-conflict', failure(answer)); loadWave(); return; }
        if (alertId) showAlert(alertId, failure(answer)); else window.showToast?.(failure(answer), 'error');
    };

    const sendRelease = async (confirmLimitOverride) => {
        const answer = await post(`${root}/release/${encodeURIComponent(waveId())}`, { idempotencyKey: newKey(), ifMatch: current.etag, confirmLimitOverride });
        if (!answer.ok) {
            if (answer.json?.error?.code === 'WAVE_LIMIT_CONFIRMATION_REQUIRED' && !confirmLimitOverride) {
                window.showConfirm?.(W('ReleaseLimitConfirm'), () => sendRelease(true), { entityName: current.wave.number, type: 'warning', confirmButtonText: W('Wave.Action.Release') });
                return;
            }
            refused(answer, null);
            return;
        }
        const excluded = (answer.json?.excludedOrders || []).length;
        window.showToast?.(excluded ? format(W('ReleaseResultExcluded'), answer.json.issuedOrderCount, answer.json.issuedTaskCount, excluded)
            : format(W('ReleaseResult'), answer.json.issuedOrderCount, answer.json.issuedTaskCount), excluded ? 'warning' : 'success');
        loadWave();
    };

    const release = () => {
        if (!current || !can('warehouse.waves.release')) return;
        window.showConfirm?.(W('ReleaseConfirm'), () => sendRelease(false), { entityName: current.wave.number, type: 'warning', confirmButtonText: W('Wave.Action.Release') });
    };

    let reasonKind = null; // 'cancel' | 'recall'

    const askReason = (kind) => {
        if (!current || !can(`warehouse.waves.${kind}`)) return;
        reasonKind = kind;
        byId('wdReasonModalLabel').textContent = format(kind === 'cancel' ? W('CancelTitle') : W('RecallTitle'), current.wave.number);
        byId('wdReasonLead').textContent = kind === 'cancel' ? W('CancelLead') : W('RecallLead');
        byId('wdReason').value = '';
        showAlert('wdReasonAlert', '');
        modal('wdReasonModal')?.show();
    };

    const confirmReason = async () => {
        if (!reasonKind || !current) return;
        const reason = byId('wdReason').value.trim();
        if (reason.length < 10) { showAlert('wdReasonAlert', W('Wave.Error.WAVE_REASON_REQUIRED')); return; }
        const answer = await post(`${root}/${reasonKind}/${encodeURIComponent(waveId())}`, { idempotencyKey: newKey(), ifMatch: current.etag, reason });
        if (!answer.ok) {
            if (answer.json?.error?.code === 'WAVE_CONFLICT') modal('wdReasonModal')?.hide();
            refused(answer, 'wdReasonAlert');
            return;
        }
        const j = answer.json || {};
        window.showToast?.(reasonKind === 'recall' ? format(W('RecallResult'), j.withdrawn, j.started, j.failed) : (j.message || ''),
            reasonKind === 'recall' && j.failed ? 'warning' : 'success');
        modal('wdReasonModal')?.hide();
        reasonKind = null;
        loadWave();
    };

    const bindEvents = () => {
        byId('wd-btn-release')?.addEventListener('click', release);
        byId('wd-btn-cancel')?.addEventListener('click', () => askReason('cancel'));
        byId('wd-btn-recall')?.addEventListener('click', () => askReason('recall'));
        byId('wdReasonConfirm')?.addEventListener('click', confirmReason);
        byId('wd-tab-tasks')?.addEventListener('shown.bs.tab', () => { if (!loaded.tasks) { loaded.tasks = true; loadTasks(); } });
        byId('wd-tab-load')?.addEventListener('shown.bs.tab', () => { if (!loaded.load) { loaded.load = true; loadLoad(); } });
        byId('wd-tab-events')?.addEventListener('shown.bs.tab', () => { if (!loaded.events) { loaded.events = true; loadEvents(); } });
    };

    return {
        init: function () {
            if (!byId('wd-page') || !byId('wd-body')) return;
            if (!waveId()) { byId('wd-loading')?.classList.add('d-none'); showAlert('wd-error', W('Wave.Error.WAVE_NOT_FOUND')); return; }
            bindEvents();
            loadWave();
            timer = window.setInterval(renderCountdown, 30000);
            // a browser slows or stops the timers of a tab nobody looks at: the countdown is written again the moment the reader comes back
            document.addEventListener('visibilitychange', () => { if (!document.hidden) renderCountdown(); });
        },
        stop: function () { if (timer) window.clearInterval(timer); }
    };
})();

document.addEventListener('DOMContentLoaded', () => WaveDetail.init());
