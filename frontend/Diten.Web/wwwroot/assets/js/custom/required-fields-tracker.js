/**
 * Enhanced Unified Form Tracker
 * Per-form: scans each form on the page and renders a dedicated required/error badge.
 */
document.addEventListener("DOMContentLoaded", function () {
    const forms = document.querySelectorAll("form:not([data-no-tracker])");
    if (forms.length === 0) return;

    const cssEscape = (value) => {
        if (window.CSS && typeof window.CSS.escape === "function") {
            return window.CSS.escape(value);
        }
        return String(value).replace(/["\\]/g, "\\$&");
    };

    const findSubmitButtonForForm = (form) => {
        if (!form) return null;
        if (form.id) {
            const escapedId = cssEscape(form.id);
            const externalSubmit = document.querySelector(
                `button[type="submit"][form="${escapedId}"], input[type="submit"][form="${escapedId}"]`
            );
            if (externalSubmit) return externalSubmit;
        }
        return form.querySelector('button[type="submit"], input[type="submit"], .btn-primary');
    };

    const isVisibleInForm = (el, form) => {
        let node = el;
        while (node && node !== form) {
            if (node.classList && node.classList.contains('d-none')) return false;
            node = node.parentElement;
        }
        return true;
    };

    const collectFormInputs = (form) => {
        const required = [];
        const tracked = [];
        const inputs = form.querySelectorAll("input, select, textarea");
        inputs.forEach(input => {
            if (input.type === 'hidden') return;
            if (!isVisibleInForm(input, form)) return;

            const hasHtmlRequired = input.hasAttribute("required");
            const hasValidationRequired = input.hasAttribute("data-val-required");

            let labelHasAsterisk = false;
            if (input.id) {
                const label = document.querySelector(`label[for="${cssEscape(input.id)}"]`);
                if (label && label.querySelector('.text-danger:not(.js-partner-asterisk)')) {
                    labelHasAsterisk = true;
                }
            }

            const shouldTrackRequired = (input.type === "checkbox" || input.type === "radio")
                ? (hasHtmlRequired || labelHasAsterisk)
                : (hasHtmlRequired || hasValidationRequired || labelHasAsterisk);

            if (shouldTrackRequired) required.push(input);
            tracked.push(input);
        });
        return { required, tracked };
    };

    let trackerSeq = 0;

    const initTrackerForForm = (form) => {
        const { required, tracked } = collectFormInputs(form);
        if (tracked.length === 0) return;

        const targetSelector = form.dataset?.requiredTrackerTarget;
        const targetContainer = targetSelector ? document.querySelector(targetSelector) : null;
        const submitBtn = findSubmitButtonForForm(form);
        const actionContainer = targetContainer || (submitBtn ? submitBtn.parentNode : null);

        // No place to render and no required fields to surface — skip silently.
        if (!actionContainer) return;
        if (!targetContainer && required.length === 0) return;

        const trackerId = `unified-tracker-${++trackerSeq}`;
        const wrapper = document.createElement("div");
        wrapper.className = form.dataset?.requiredTrackerWrapperClass || "d-flex align-items-center me-4";
        // Marks everything the tracker itself renders. updateProgress rewrites the badge's classes and text, so
        // any mutation inside a marked element must never trigger a recount — otherwise the badge reacts to
        // itself, and two badges on one page would bounce recounts off each other until the tab locks up.
        wrapper.setAttribute("data-required-tracker", "");

        const badgeClass = form.dataset?.requiredTrackerBadgeClass || "badge bg-label-danger fs-6 px-3 py-2 d-flex align-items-center";

        wrapper.innerHTML = `
            <span id="${trackerId}" class="${badgeClass}" style="opacity: 0.9; transition: all 0.3s ease; cursor: default;">
                <div class="required-part d-flex align-items-center">
                    <i class="bx bx-check-shield me-1 lh-1"></i> <span class="required-text">0 / 0</span>
                </div>
                <div class="error-part d-none d-flex align-items-center ms-2 ps-2 border-start" style="border-color: rgba(0,0,0,0.1) !important;">
                    <i class="bx bx-error-circle me-1 lh-1"></i> <span class="error-text">0</span>
                </div>
            </span>
        `;

        actionContainer.insertBefore(wrapper, actionContainer.firstChild);
        const badge = document.getElementById(trackerId);

        /*
         * Sections (steps). A form may name, in data-required-tracker-sections, the element that holds the count places of
         * its sections; the form's own data-required-section="key" elements say which fields each one holds, and every
         * counted field belongs to one. A form that names nothing draws and counts exactly as before.
         */
        const sectionsSelector = form.dataset?.requiredTrackerSections;
        const sectionList = sectionsSelector ? document.querySelector(sectionsSelector) : null;
        const countedSections = new Set();

        const isFilled = (el) => {
            if (el.tagName === "SELECT") {
                const $el = $(el);
                if ($el.hasClass('select2-hidden-accessible')) {
                    const val = $el.val();
                    return Array.isArray(val) ? val.length > 0 : (val !== null && String(val).trim() !== "");
                }
                return el.value.trim() !== "";
            }
            if (el.type === "radio" || el.type === "checkbox") return el.checked;
            return el.value.trim() !== "";
        };

        const isRefused = (el) => {
            const isInvalidNative = el.value.trim() !== "" && !el.checkValidity();
            const hasValidationErrorClass = el.classList.contains('input-validation-error');
            // A form with sections also counts the theme's invalid mark, which its script puts on a refused field.
            const isMarked = Boolean(sectionsSelector) && el.classList.contains('is-invalid');
            return isInvalidNative || hasValidationErrorClass || isMarked;
        };

        const updateSections = (required, tracked, errTemplate) => {
            if (!sectionList) return;
            const sectionOf = (el) => el.closest('[data-required-section]')?.getAttribute('data-required-section');
            const keys = new Set(Array.from(form.querySelectorAll('[data-required-section]'),
                (section) => section.getAttribute('data-required-section')));

            keys.forEach((key) => {
                const needed = required.filter((el) => sectionOf(el) === key);
                const filled = needed.filter(isFilled).length;
                const errors = tracked.filter((el) => sectionOf(el) === key && isRefused(el)).length;
                const counted = needed.length > 0 || errors > 0;
                const places = (kind) => sectionList.querySelectorAll(`[data-required-section-${kind}="${cssEscape(key)}"]`);
                // The observers skip what carries data-required-tracker: without it, writing here would recount for ever.
                const own = (element) => element.setAttribute("data-required-tracker", "");

                places('badge').forEach((place) => {
                    own(place);
                    if (!counted) {
                        place.textContent = "";
                        return;
                    }
                    const chip = place.firstElementChild || place.appendChild(document.createElement("span"));
                    const complete = errors === 0 && filled === needed.length;
                    const tone = complete ? "success" : (errors === 0 && filled > 0 ? "warning" : "danger");
                    chip.className = `badge bg-label-${tone}`;
                    // "1 / 2" must not turn round in a right-to-left page.
                    chip.setAttribute("dir", "ltr");
                    chip.textContent = errors > 0 ? errTemplate.replace("{0}", errors) : `${filled} / ${needed.length}`;
                });

                // A section with nothing to count keeps the marks the page drew, unless the counter set them before.
                if (!counted && !countedSections.has(key)) return;
                if (counted) countedSections.add(key); else countedSections.delete(key);

                const show = (kind, on) => places(kind).forEach((mark) => {
                    own(mark);
                    mark.classList.toggle('d-none', !on);
                });
                show('done', needed.length > 0 && filled === needed.length && errors === 0);
                show('error', errors > 0);
            });
        };

        const updateProgress = () => {
            if (!badge) return;

            // Re-scan visible fields each time to handle dynamic show/hide
            const { required: currentRequired, tracked: currentTracked } = collectFormInputs(form);
            // A field a section reveals after load was not bound then; on a form with sections, typing in it must recount.
            if (sectionsSelector) currentTracked.forEach(bindInput);

            const filledCount = currentRequired.filter(isFilled).length;
            const errorCount = currentTracked.filter(isRefused).length;

            const totalRequired = currentRequired.length;
            const requiredTextSpan = badge.querySelector('.required-text');
            const errorTextSpan = badge.querySelector('.error-text');
            const errorPart = badge.querySelector('.error-part');

            let reqTemplate = window.RequiredProgressText || (window.L10n && window.L10n.RequiredProgressText);
            if (typeof reqTemplate !== 'string' || (!reqTemplate.includes("{0}") && !reqTemplate.includes("{{0}}"))) {
                reqTemplate = "Required: {0} / {1}";
            } else {
                reqTemplate = reqTemplate.replace("{{0}}", "{0}").replace("{{1}}", "{1}");
            }

            let errTemplate = window.ValidationErrorsText || (window.L10n && window.L10n.ValidationErrorsText);
            if (typeof errTemplate !== 'string' || (!errTemplate.includes("{0}") && !errTemplate.includes("{{0}}"))) {
                errTemplate = "Errors: {0}";
            } else {
                errTemplate = errTemplate.replace("{{0}}", "{0}");
            }

            requiredTextSpan.textContent = reqTemplate.replace("{0}", filledCount).replace("{1}", totalRequired);

            if (errorCount > 0) {
                errorTextSpan.textContent = errTemplate.replace("{0}", errorCount);
                errorPart.classList.remove('d-none');
                badge.classList.remove('bg-label-success');
                if (filledCount === totalRequired) {
                    badge.classList.add('bg-label-warning');
                    badge.classList.remove('bg-label-danger');
                } else {
                    badge.classList.add('bg-label-danger');
                    badge.classList.remove('bg-label-warning');
                }
            } else {
                errorPart.classList.add('d-none');
                if (filledCount === totalRequired) {
                    badge.classList.remove('bg-label-danger', 'bg-label-warning');
                    badge.classList.add('bg-label-success');
                } else if (filledCount > 0) {
                    badge.classList.remove('bg-label-danger', 'bg-label-success');
                    badge.classList.add('bg-label-warning');
                } else {
                    badge.classList.add('bg-label-danger');
                    badge.classList.remove('bg-label-warning', 'bg-label-success');
                }
            }

            updateSections(currentRequired, currentTracked, errTemplate);
        };

        const observer = new MutationObserver((mutations) => {
            mutations.forEach((mutation) => {
                if (mutation.type === "attributes" && mutation.attributeName === "class") {
                    updateProgress();
                }
            });
        });

        const bound = new WeakSet();
        const bindInput = (el) => {
            if (bound.has(el)) return;
            bound.add(el);
            el.addEventListener("input", updateProgress);
            el.addEventListener("change", updateProgress);
            el.addEventListener("focusout", updateProgress);
            observer.observe(el, { attributes: true, attributeFilter: ["class"] });

            if (el.tagName === "SELECT" && $(el).hasClass('select2-hidden-accessible')) {
                $(el).on('select2:select select2:unselect select2:clear change.select2', updateProgress);
            }
        };

        tracked.forEach(bindInput);

        /*
         * Forms whose fields are BUILT AFTER LOAD (a tenant's configurable fields, a wizard step) used to be
         * counted once and then never again: updateProgress re-scans, but nothing called it, because the new
         * controls carried none of the listeners above. The badge then showed "2 / 2 complete" while a required
         * field the user had not touched sat right below it. Watching the form for added controls binds them the
         * moment they appear; a form with no dynamic fields sees no mutations and behaves exactly as before.
         */
        const additionObserver = new MutationObserver((mutations) => {
            let dirty = false;
            mutations.forEach((mutation) => {
                // Anything the tracker rendered — this badge or another form's — is ignored: updateProgress
                // rewrites badge classes and text, and reacting to that is a loop with no exit.
                const target = mutation.target;
                const owner = target.nodeType === 1 ? target : target.parentElement;
                if (owner?.closest?.("[data-required-tracker]")) return;

                if (mutation.type === "attributes") { dirty = true; return; }

                mutation.addedNodes.forEach((node) => {
                    if (node.nodeType !== 1) return;
                    if (node.matches?.("input, select, textarea")) { bindInput(node); dirty = true; }
                    node.querySelectorAll?.("input, select, textarea").forEach((child) => {
                        bindInput(child);
                        dirty = true;
                    });
                });
            });
            if (dirty) updateProgress();
        });
        // `class` too, not only added nodes: a section that is rendered hidden and REVEALED afterwards (the task
        // form's configurable-field card does exactly this) changes no children at the moment it becomes
        // countable, and collectFormInputs skips anything inside a .d-none.
        additionObserver.observe(form, { childList: true, subtree: true, attributes: true, attributeFilter: ["class"] });

        updateProgress();
    };

    forms.forEach(initTrackerForForm);
});
