'use strict';

// MOD-0180 DL-4 — merges the screen's words (Views/Warehouse/Waves/_IndexL10n.cshtml, or the detail page's own payload) into window.L10n. The page's
// own vocabulary arrives as L10n.Words (keys kept as written). A missing key is reported, never replaced by hardcoded text.
//
// It also carries WaveCutoff — the ONE place the dashboard and the detail page turn a wave's cutoff into what the reader sees (pack §8.4, D-3): the
// WAREHOUSE's wall clock always, and the reader's own clock next to it only when the two differ. Pure functions: the zone and the "now" are passed in.
(function () {
    const payload = document.getElementById('waves-l10n');
    const requiredKeys = ['Actions', 'QuickView', 'Cancel', 'Search', 'Filter', 'Apply', 'Reset', 'Save', 'Searching', 'NoResults', 'ErrorOccurred', 'Words'];

    const logMissingKeys = (dictionary) => {
        requiredKeys.forEach((key) => {
            if (!dictionary[key]) console.warn(`[L10N WARNING] Missing localization key: ${key}`);
        });
    };

    // ASP.NET Json.Serialize writes camelCase members; the page reads PascalCase (L().QuickView). Dictionary keys (Words) are kept.
    const toPascalCase = (key) => key.charAt(0).toUpperCase() + key.slice(1);

    if (!payload) {
        window.L10n = window.L10n || {};
        logMissingKeys(window.L10n);
    } else {
        try {
            const raw = JSON.parse(payload.textContent || '{}');
            const normalized = {};
            for (const key of Object.keys(raw)) {
                normalized[toPascalCase(key)] = raw[key];
            }
            window.L10n = Object.assign({}, window.L10n || {}, normalized);
            logMissingKeys(window.L10n);
        } catch (error) {
            console.error('[Waves] Localization payload could not be parsed.', error);
            window.L10n = window.L10n || {};
            logMissingKeys(window.L10n);
        }
    }

    const pad = (n) => String(n).padStart(2, '0');

    /** 'yyyy-MM-ddTHH:mm' of an instant on the wall clock of a zone (IANA id); null when the zone or the instant cannot be read. */
    const wallClock = (instant, zone) => {
        try {
            const parts = new Intl.DateTimeFormat('en-CA', {
                timeZone: zone, year: 'numeric', month: '2-digit', day: '2-digit', hour: '2-digit', minute: '2-digit', hourCycle: 'h23'
            }).formatToParts(new Date(instant));
            const get = (type) => parts.find((p) => p.type === type)?.value;
            const value = `${get('year')}-${get('month')}-${get('day')}T${get('hour')}:${get('minute')}`;
            return /^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}$/.test(value) ? value : null;
        } catch (error) {
            return null;
        }
    };

    /** A wall clock minute ('yyyy-MM-ddTHH:mm') in the reader's date format — the digits are never shifted by any zone. */
    const formatWall = (local, locale) => {
        const m = /^(\d{4})-(\d{2})-(\d{2})T(\d{2}):(\d{2})/.exec(local || '');
        if (!m) return '';
        const asUtc = new Date(Date.UTC(+m[1], +m[2] - 1, +m[3], +m[4], +m[5]));
        try {
            return new Intl.DateTimeFormat(locale || undefined, {
                timeZone: 'UTC', year: 'numeric', month: '2-digit', day: '2-digit', hour: '2-digit', minute: '2-digit', hourCycle: 'h23'
            }).format(asUtc);
        } catch (error) {
            return `${m[1]}-${m[2]}-${m[3]} ${m[4]}:${m[5]}`;
        }
    };

    window.WaveCutoff = {
        wallClock,
        formatWall,

        /**
         * What to show for a wave's cutoff: { warehouse, zone, user } — `user` is null when the reader's clock shows the same minute as the
         * warehouse's (one clock is drawn), else the reader's own wall clock (two clocks are drawn, D-3).
         */
        clocks(wave, userZone, locale) {
            const warehouseLocal = wave?.cutoffLocal || '';
            const mine = wave?.cutoffAtUtc && userZone ? wallClock(wave.cutoffAtUtc, userZone) : null;
            return {
                warehouse: formatWall(warehouseLocal, locale),
                zone: wave?.timeZoneId || '',
                user: mine && mine !== warehouseLocal.slice(0, 16) ? formatWall(mine, locale) : null
            };
        },

        /** Whole minutes from `now` to the cutoff: { past, hours, minutes } (past = the cutoff is behind us). */
        countdown(cutoffAtUtc, now) {
            const diff = Math.round((new Date(cutoffAtUtc).getTime() - new Date(now).getTime()) / 60000);
            const abs = Math.abs(diff);
            return { past: diff < 0, hours: Math.floor(abs / 60), minutes: abs % 60 };
        },

        /** The reader's own IANA zone, as the browser knows it. */
        userZone() {
            try { return Intl.DateTimeFormat().resolvedOptions().timeZone || null; } catch (error) { return null; }
        },

        pad
    };
})();
