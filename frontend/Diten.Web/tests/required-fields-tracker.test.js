/**
 * The shared required-fields tracker: a form that declares no sections keeps what it drew before, and a form that declares
 * them gets a count per section.
 */
const fs = require("fs");
const path = require("path");
const { loadScript } = require("./load-script");

// The step list exactly as Views/Shared/Components/Wizard/_StepList.cshtml draws it for three steps (person, job, review);
// Diten.Web.Tests/Wizard keeps the file and the view the same.
const STEP_LIST = fs.readFileSync(path.resolve(__dirname, "../../Diten.Web.Tests/Wizard/Fixtures/step-list.html"), "utf8");

// Every observer the tracker makes is guarded, in every test here: a counter that answers its own writing never lets a
// timer run, so after 50 turns without one the observers are cut, the test goes on, and it then fails with that reason.
const Real = window.MutationObserver;
const observers = [];
const turns = { all: 0, since: 0, looped: false };

class Watched extends Real {
  constructor(callback) {
    super((records, observer) => {
      turns.all += 1;
      turns.since += 1;
      if (turns.since <= 50) return callback(records, observer);
      turns.looped = true;
      observers.forEach((each) => each.disconnect());
    });
    observers.push(this);
  }
}

beforeAll(() => { global.MutationObserver = Watched; });
afterAll(() => { global.MutationObserver = Real; });
beforeEach(() => { turns.since = 0; turns.looped = false; });
afterEach(() => { expect(turns.looped, "the counter answered its own writing").toBe(false); });

const settle = () => new Promise((resolve) => setTimeout(resolve, 0)).then(() => { turns.since = 0; });

// The markup without the running number of the badge and without layout white space.
const drawn = (element) => element.outerHTML.replace(/unified-tracker-\d+/g, "unified-tracker-N").replace(/>\s+</g, "><").replace(/\s+/g, " ").trim();

function boot(html) {
  document.body.innerHTML = html;
  document.dispatchEvent(new window.Event("DOMContentLoaded"));
}

const type = (id, value) => {
  const input = document.getElementById(id);
  input.value = value;
  input.dispatchEvent(new window.Event("input"));
};

beforeAll(() => {
  loadScript("wwwroot/assets/js/custom/required-fields-tracker.js");
});

beforeEach(() => {
  // Stand-in for select2's jQuery: a select drawn by it carries the class, and its value is a list when it takes several.
  global.$ = (element) => ({
    hasClass: (name) => element.classList.contains(name),
    val: () => (element.multiple ? Array.from(element.selectedOptions, (option) => option.value) : element.value),
    on() { return this; }
  });
  window.RequiredProgressText = "{0} / {1}";
  window.ValidationErrorsText = "Errors: {0}";
});

// A form of the kind the product already has: no sections declared.
const PLAIN = `
  <form id="plain">
    <label for="name">Name <span class="text-danger">*</span></label><input id="name" />
    <input id="code" required />
    <select id="kind" required><option value="">-</option><option value="a">A</option></select>
    <select id="one" class="select2-hidden-accessible" required><option value="">-</option><option value="a">A</option></select>
    <select id="many" class="select2-hidden-accessible" multiple required><option value="a">A</option><option value="b">B</option></select>
    <input id="agree" type="checkbox" required />
    <input id="mail" type="email" value="broken" />
    <input id="note" class="is-invalid" />
    <input id="old" class="input-validation-error" />
    <div id="extra" class="d-none"><input id="hidden-required" required /></div>
    <div id="actions"><button type="submit">Save</button></div>
  </form>`;

describe("a form that declares no sections", () => {
  // Written down from the tracker as it was before the sections were added.
  const chip = (badge, required, error, errorHidden) => `<div class="d-flex align-items-center me-4" data-required-tracker="">`
    + `<span id="unified-tracker-N" class="${badge}" style="opacity: 0.9; transition: all 0.3s ease; cursor: default;">`
    + `<div class="required-part d-flex align-items-center"><i class="bx bx-check-shield me-1 lh-1"></i> <span class="required-text">${required}</span></div>`
    + `<div class="${errorHidden}" style="border-color: rgba(0,0,0,0.1) !important;"><i class="bx bx-error-circle me-1 lh-1"></i> <span class="error-text">${error}</span></div></span></div>`;
  const wrapper = () => document.querySelector("#actions > [data-required-tracker]");

  const change = (id, apply) => {
    const element = document.getElementById(id);
    apply(element);
    element.dispatchEvent(new window.Event("change"));
  };
  const counted = () => [wrapper().querySelector(".required-text").textContent, wrapper().querySelector(".error-text").textContent];

  it("draws and recounts as before", async () => {
    boot(PLAIN);
    // Six required fields, none filled. Errors: the old mark, the broken address, and the unticked required box.
    expect(drawn(wrapper())).toMatchInlineSnapshot(`"<div class="d-flex align-items-center me-4" data-required-tracker=""><span id="unified-tracker-N" class="badge bg-label-danger fs-6 px-3 py-2 d-flex align-items-center" style="opacity: 0.9; transition: all 0.3s ease; cursor: default;"><div class="required-part d-flex align-items-center"><i class="bx bx-check-shield me-1 lh-1"></i><span class="required-text">0 / 6</span></div><div class="error-part d-flex align-items-center ms-2 ps-2 border-start" style="border-color: rgba(0,0,0,0.1) !important;"><i class="bx bx-error-circle me-1 lh-1"></i><span class="error-text">Errors: 3</span></div></span></div>"`);

    type("name", "a");
    type("code", "b");
    expect(counted()[0]).toMatchInlineSnapshot(`"2 / 6"`);
    change("kind", (select) => { select.value = "a"; });
    expect(counted()[0]).toMatchInlineSnapshot(`"3 / 6"`);
    change("one", (select) => { select.value = "a"; });
    expect(counted()[0]).toMatchInlineSnapshot(`"4 / 6"`);
    change("many", (select) => { select.options[1].selected = true; });
    expect(counted()[0]).toMatchInlineSnapshot(`"5 / 6"`);
    change("agree", (box) => { box.checked = true; });
    expect(drawn(wrapper())).toMatchInlineSnapshot(`"<div class="d-flex align-items-center me-4" data-required-tracker=""><span id="unified-tracker-N" class="badge fs-6 px-3 py-2 d-flex align-items-center bg-label-warning" style="opacity: 0.9; transition: all 0.3s ease; cursor: default;"><div class="required-part d-flex align-items-center"><i class="bx bx-check-shield me-1 lh-1"></i><span class="required-text">6 / 6</span></div><div class="error-part d-flex align-items-center ms-2 ps-2 border-start" style="border-color: rgba(0,0,0,0.1) !important;"><i class="bx bx-error-circle me-1 lh-1"></i><span class="error-text">Errors: 2</span></div></span></div>"`);

    // The newer invalid mark is not counted by a form without sections.
    document.getElementById("name").classList.add("is-invalid");
    document.getElementById("extra").classList.remove("d-none");
    await settle();
    expect(drawn(wrapper())).toMatchInlineSnapshot(`"<div class="d-flex align-items-center me-4" data-required-tracker=""><span id="unified-tracker-N" class="badge fs-6 px-3 py-2 d-flex align-items-center bg-label-danger" style="opacity: 0.9; transition: all 0.3s ease; cursor: default;"><div class="required-part d-flex align-items-center"><i class="bx bx-check-shield me-1 lh-1"></i><span class="required-text">6 / 7</span></div><div class="error-part d-flex align-items-center ms-2 ps-2 border-start" style="border-color: rgba(0,0,0,0.1) !important;"><i class="bx bx-error-circle me-1 lh-1"></i><span class="error-text">Errors: 2</span></div></span></div>"`);

    change("mail", (input) => { input.value = "a@example.org"; });
    expect(counted()).toMatchInlineSnapshot(`
      [
        "6 / 7",
        "Errors: 1",
      ]
    `);
    expect(document.querySelectorAll("[data-required-tracker]")).toHaveLength(1);
  });

  it("writes nothing on a step list it was not told about, and counts no theme mark", async () => {
    boot(`
      <form id="stepped">
        ${STEP_LIST}
        <div data-required-section="person"><input id="first" required /><input id="mail" class="is-invalid" /></div>
        <div id="actions"><button type="submit">Save</button></div>
      </form>`);
    const list = document.getElementById("sample-steps");
    const before = list.outerHTML;

    type("first", "a");
    await settle();

    expect(list.outerHTML).toBe(before);
    expect(document.querySelector("#actions .required-text").textContent).toBe("1 / 1");
    expect(document.querySelector("#actions .error-part").classList.contains("d-none")).toBe(true);
  });
});

// A form that names its step list: the list and the total place are both inside the form, as on a stepped page.
const stepped = (id, listId) => `
  <form id="${id}" data-required-tracker-target="#${id}-total" data-required-tracker-sections="#${listId}">
    <div id="${id}-total"></div>
    ${STEP_LIST.replace('id="sample-steps"', `id="${listId}"`)}
    <div id="pane-person" data-required-section="person">
      <input id="${id}-first" required />
      <input id="${id}-mail" type="email" />
    </div>
    <div id="pane-job" data-required-section="job">
      <input id="${id}-unit" required />
      <div id="${id}-until-row" class="d-none"><input id="${id}-until" required /></div>
    </div>
    <div id="pane-review" data-required-section="review"><input id="${id}-comment" /></div>
    <button type="submit">Save</button>
  </form>`;

describe("a form that names its step list", () => {
  const list = () => document.getElementById("steps");
  const badge = (key) => list().querySelector(`[data-required-section-badge="${key}"]`);
  const said = (key) => badge(key).textContent;
  const tone = (key) => badge(key).firstElementChild.className;
  const marks = (kind, key) => Array.from(list().querySelectorAll(`[data-required-section-${kind}="${key}"]`));
  const shown = (kind, key) => marks(kind, key).map((mark) => !mark.classList.contains("d-none"));
  const total = () => document.querySelector("#f-total .required-text").textContent;
  const totalError = () => {
    const part = document.querySelector("#f-total .error-part");
    return part.classList.contains("d-none") ? "" : part.textContent.trim();
  };
  const status = () => Array.from(list().querySelectorAll('[data-step-status="job"]'), (element) => element.textContent);
  const invalid = async (id, on) => {
    document.getElementById(id).classList.toggle("is-invalid", on);
    await settle();
  };

  beforeEach(() => boot(stepped("f", "steps")));

  it("starts every step with required fields at nothing filled and leaves the others bare", () => {
    expect([said("person"), said("job"), said("review")]).toEqual(["0 / 1", "0 / 1", ""]);
    expect(tone("person")).toBe("badge bg-label-danger");
    expect(total()).toBe("0 / 2");
    expect([shown("done", "person"), shown("error", "person")]).toEqual([[false, false], [false, false]]);
    expect(badge("review").firstElementChild).toBeNull();
  });

  it("fills a step, ticks it, and keeps the total the sum of the steps", async () => {
    type("f-first", "a");
    expect([said("person"), tone("person"), total()]).toEqual(["1 / 1", "badge bg-label-success", "1 / 2"]);
    // The tick is drawn and also said to a screen reader.
    expect(shown("done", "person")).toEqual([true, true]);
    expect(shown("done", "job")).toEqual([false, false]);

    // A field that appears is counted in its step and in the total.
    document.getElementById("f-until-row").classList.remove("d-none");
    await settle();
    expect([said("job"), total()]).toEqual(["0 / 2", "1 / 3"]);
    type("f-unit", "u");
    expect([said("job"), tone("job"), total()]).toEqual(["1 / 2", "badge bg-label-warning", "2 / 3"]);
    type("f-until", "v");
    expect([said("job"), total()]).toEqual(["2 / 2", "3 / 3"]);
    expect(shown("done", "job")).toEqual([true, true]);
  });

  it("turns a step with a refused field into its error count, on the step and on the total", async () => {
    type("f-first", "a");

    // An optional, empty field the page refused: the theme's mark alone says so.
    await invalid("f-mail", true);
    expect([said("person"), tone("person")]).toEqual(["Errors: 1", "badge bg-label-danger"]);
    expect([shown("done", "person"), shown("error", "person")]).toEqual([[false, false], [true, true]]);
    expect([total(), totalError()]).toEqual(["1 / 2", "Errors: 1"]);
    expect(shown("error", "job")).toEqual([false, false]);

    await invalid("f-mail", false);
    expect([said("person"), totalError()]).toEqual(["1 / 1", ""]);
    expect([shown("done", "person"), shown("error", "person")]).toEqual([[true, true], [false, false]]);
  });

  it("gives a step with nothing required no tick and no count, and takes its own error marks back", async () => {
    expect(shown("done", "review")).toEqual([false, false]);

    await invalid("f-comment", true);
    expect([said("review"), shown("done", "review"), shown("error", "review")]).toEqual(["Errors: 1", [false, false], [true, true]]);

    await invalid("f-comment", false);
    expect([said("review"), shown("done", "review"), shown("error", "review")]).toEqual(["", [false, false], [false, false]]);
  });

  it("keeps a tick the page drew on a step it does not count", () => {
    marks("done", "review").forEach((mark) => mark.classList.remove("d-none"));

    type("f-first", "a");

    expect(shown("done", "review")).toEqual([true, true]);
  });

  it("never writes a step's second state", async () => {
    type("f-unit", "u");
    await invalid("f-unit", true);
    await invalid("f-unit", false);

    expect(said("job")).toBe("1 / 1");
    expect(status()).toEqual(["L:Decision", "L:Decision"]);
    expect(list().querySelector('[data-step-status="job"]').classList.contains("d-none")).toBe(false);
  });
});

describe("the counter's own writing", () => {
  let runs = 0;

  beforeEach(() => {
    runs = 0;
    delete window.RequiredProgressText;
    // Read once on every count.
    Object.defineProperty(window, "RequiredProgressText", { configurable: true, get: () => { runs += 1; return "{0} / {1}"; } });
  });

  afterEach(() => { delete window.RequiredProgressText; });

  it("does not set the counter off again, with two forms on the page", async () => {
    turns.all = 0;
    boot(stepped("f", "steps") + stepped("g", "more-steps"));
    await settle();
    expect(turns.all, "turns after the first drawing").toBeLessThan(10);

    runs = 0;
    turns.all = 0;
    type("f-first", "a");
    await settle();

    expect(runs, "one typed value is one count, of one form").toBe(1);
    expect(turns.all, "turns after one typed value").toBeLessThan(10);
    expect(document.querySelector('#more-steps [data-required-section-badge="person"]').textContent).toBe("0 / 1");
  });
});
