import { defineConfig } from "vitest/config";
import solidPlugin from "vite-plugin-solid";

export default defineConfig({
  plugins: [solidPlugin()],

  // Ensure @solidjs packages are processed by Vite (they export .jsx files)
  optimizeDeps: {
    include: ["@solidjs/router", "@solidjs/meta"],
  },

  // Force @solidjs packages to be transformed
  ssr: {
    noExternal: ["@solidjs/router", "@solidjs/meta"],
  },

  test: {
    // Test environment - happy-dom for browser globals
    environment: "happy-dom",

    // Transform @solidjs packages that export .jsx files
    server: {
      deps: {
        inline: [/@solidjs/],
      },
    },

    // Setup file - runs before each test file
    setupFiles: ["./tests/setup.ts"],

    // Test file patterns - look in tests/fable_output for compiled F# tests
    include: ["tests/fable_output/**/*.test.{js,jsx}"],

    // Exclude patterns
    exclude: [
      "**/node_modules/**",
      "**/bin/**",
      "**/obj/**",
      "tests/e2e/**", // E2E tests use Playwright
    ],

    // Global test timeout (10 seconds)
    testTimeout: 10000,

    // Coverage configuration (only runs with --coverage flag)
    coverage: {
      provider: "v8",
      reporter: ["text", "lcov", "html"],
      reportsDirectory: "./coverage",
      include: [
        "src/TakinProfit.Solid/fable_output/**/*.{js,jsx}",
        "src/TakinProfit.Solid.Ionic/fable_output/**/*.{js,jsx}",
      ],
      exclude: ["**/node_modules/**", "**/*.test.{js,jsx}", "**/tests/**"],
    },

    // Reporter configuration
    reporters: ["default"],

    // Make tests faster by not isolating each file
    isolate: false,

    // Pool configuration
    pool: "forks",

    // Globals - we don't need them since we import from vitest
    globals: false,
  },

  // Resolve configuration for Solid.js
  resolve: {
    conditions: ["browser", "development"],
  },
});
