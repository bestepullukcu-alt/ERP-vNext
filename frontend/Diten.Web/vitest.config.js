/** @type {import('vitest').UserConfig} */
module.exports = {
  test: {
    environment: "jsdom",
    include: ["tests/**/*.test.js"],
    globals: true,
    restoreMocks: true,
    clearMocks: true,
    setupFiles: ["./tests/setup/swal-teardown.js"],
  },
};
