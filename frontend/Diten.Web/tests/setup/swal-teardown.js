/*
 * Shared teardown for the tests that load the REAL vendored SweetAlert (11.14.5).
 *
 * Every open schedules `setTimeout(() => setScrollingVisibility(...), SHOW_CLASS_TIMEOUT /* 10 ms *\/)` in openPopup, and
 * Swal.close() does not cancel it. When a file's last test opens a dialog and the file ends inside those 10 ms, the timer
 * fires after the jsdom environment is torn down: `window.getComputedStyle is not a function`, reported by vitest as an
 * unhandled error that turns the whole run red although every test passed.
 *
 * After each test: close the dialog, then let that timer run while the window still exists. Only the real library has
 * getContainer — the test doubles assigned to window.Swal do not, so they cost nothing here. Under fake timers the
 * library's timer sits on the fake clock and never fires after teardown, so there is nothing to wait for.
 */
const SWAL_SHOW_CLASS_TIMEOUT_MS = 10;

afterEach(async () => {
  const swal = globalThis.Swal;
  if (!swal || typeof swal.getContainer !== "function") return;
  if (typeof swal.isVisible === "function" && swal.isVisible()) swal.close();
  if (vi.isFakeTimers()) return;
  await new Promise((resolve) => setTimeout(resolve, SWAL_SHOW_CLASS_TIMEOUT_MS * 2));
});
