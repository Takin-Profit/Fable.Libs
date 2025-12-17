// Global test setup for TakinProfit.Fable.Solid.Ionic
import { beforeAll, afterAll } from "bun:test";

// Global setup - runs once before all tests
beforeAll(() => {
  console.log("🧪 Initializing test environment...");

  // Mock browser APIs that Ionic/Solid might need
  if (typeof global.customElements === "undefined") {
    (global as any).customElements = {
      define: () => {},
      get: () => undefined,
      whenDefined: () => Promise.resolve()
    };
  }

  // Mock window.matchMedia for responsive tests
  if (typeof global.matchMedia === "undefined") {
    (global as any).matchMedia = (query: string) => ({
      matches: false,
      media: query,
      onchange: null,
      addListener: () => {},
      removeListener: () => {},
      addEventListener: () => {},
      removeEventListener: () => {},
      dispatchEvent: () => true
    });
  }

  // Set test environment
  process.env.NODE_ENV = "test";
});

// Global teardown - runs once after all tests
afterAll(() => {
  console.log("✅ Test environment cleanup complete");
});
