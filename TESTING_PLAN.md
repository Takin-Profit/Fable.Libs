# Testing Plan for TakinProfit.Fable.Solid.Ionic

## Overview

Comprehensive testing strategy using Bun's test runner with F#-compiled-to-JS tests.

## Test Structure

```
tests/
├── unit/                           # Unit tests for F# builders
│   ├── builders/
│   │   ├── button.test.ts         # Ion.button builder tests
│   │   ├── input.test.ts          # Ion.input builder tests
│   │   ├── modal.test.ts          # Ion.modal builder tests
│   │   └── ...                    # 95 component tests
│   └── types/
│       ├── events.test.ts         # Event detail type tests
│       └── enums.test.ts          # Enum type tests
├── integration/                    # Integration tests
│   ├── form-validation.test.ts    # Complete form with validation
│   ├── modal-workflow.test.ts     # Modal open/close/dismiss
│   ├── router-navigation.test.ts  # Router navigation flows
│   └── ...
├── e2e/                           # Playwright end-to-end tests
│   ├── counter.spec.ts            # Simple counter app
│   ├── forms.spec.ts              # Form submission
│   ├── overlays.spec.ts           # Modal/toast/alert
│   └── navigation.spec.ts         # Tab/router navigation
└── bunfig.toml                    # Bun test configuration
```

## Phase 1: Builder Output Tests

### Goal
Verify that F# computation expressions generate correct HTML/JSX output with proper attributes.

### Strategy
- Compile F# to JS using Fable
- Import compiled builders in TypeScript tests
- Use snapshot testing for HTML output verification
- Test reactive attributes (both static and accessor functions)

### Example Test

```typescript
// tests/unit/builders/button.test.ts
import { test, expect, describe } from "bun:test";
import { Ion } from "../../../bin/Debug/net9.0/fable_modules/TakinProfit.Fable.Solid.Ionic/Ion.js";
import { renderToString } from "solid-js/web";

describe("Ion.button", () => {
  test("generates basic button element", () => {
    const button = Ion.button({
      children: ["Click Me"]
    });

    const html = renderToString(() => button);
    expect(html).toContain("<ion-button");
    expect(html).toContain("Click Me");
    expect(html).toContain("</ion-button>");
  });

  test("includes color attribute", () => {
    const button = Ion.button({
      color: "primary",
      children: ["Submit"]
    });

    const html = renderToString(() => button);
    expect(html).toContain('color="primary"');
  });

  test("includes multiple attributes", () => {
    const button = Ion.button({
      color: "danger",
      fill: "outline",
      size: "large",
      expand: "block",
      children: ["Delete"]
    });

    const html = renderToString(() => button);
    expect(html).toContain('color="danger"');
    expect(html).toContain('fill="outline"');
    expect(html).toContain('size="large"');
    expect(html).toContain('expand="block"');
  });

  test("handles disabled state", () => {
    const button = Ion.button({
      disabled: true,
      children: ["Disabled"]
    });

    const html = renderToString(() => button);
    expect(html).toContain("disabled");
  });

  test("reactive color attribute updates", () => {
    const [color, setColor] = createSignal("primary");

    const button = Ion.button({
      color: () => color(),
      children: ["Dynamic"]
    });

    // Test initial state
    let html = renderToString(() => button);
    expect(html).toContain('color="primary"');

    // Update signal and re-render
    setColor("danger");
    html = renderToString(() => button);
    expect(html).toContain('color="danger"');
  });
});
```

## Phase 2: Event Type Tests

### Goal
Verify that event handlers have correct TypeScript types and receive properly-typed event details.

### Strategy
- Test that event handlers compile with correct types
- Verify event detail types match CustomEvent<T> signatures
- Test event handler invocation with mock events

### Example Test

```typescript
// tests/unit/types/events.test.ts
import { test, expect, describe, expectTypeOf } from "bun:test";
import type {
  InputChangeEventDetail,
  CheckboxChangeEventDetail,
  ModalBreakpointChangeEventDetail
} from "../../../src/Types";

describe("Event Detail Types", () => {
  test("InputChangeEventDetail has correct structure", () => {
    const detail: InputChangeEventDetail = {
      value: "test@email.com"
    };

    expectTypeOf(detail).toMatchTypeOf<{ value: string | undefined }>();
    expect(detail.value).toBe("test@email.com");
  });

  test("CheckboxChangeEventDetail has correct structure", () => {
    const detail: CheckboxChangeEventDetail = {
      value: "option1",
      checked: true
    };

    expectTypeOf(detail).toMatchTypeOf<{
      value: string | undefined;
      checked: boolean;
    }>();
    expect(detail.checked).toBe(true);
  });

  test("ModalBreakpointChangeEventDetail has breakpoint", () => {
    const detail: ModalBreakpointChangeEventDetail = {
      breakpoint: 0.5
    };

    expectTypeOf(detail).toMatchTypeOf<{ breakpoint: number | undefined }>();
    expect(detail.breakpoint).toBe(0.5);
  });
});
```

## Phase 3: Integration Tests

### Goal
Test complete workflows combining multiple components.

### Example Test

```typescript
// tests/integration/form-validation.test.ts
import { test, expect, describe } from "bun:test";
import { createRoot, createSignal } from "solid-js";
import { Ion } from "../../../bin/Debug/net9.0/fable_modules/TakinProfit.Fable.Solid.Ionic/Ion.js";

describe("Form Validation Workflow", () => {
  test("validates email input and enables submit", () => {
    return createRoot(dispose => {
      const [email, setEmail] = createSignal("");
      const [isValid, setValid] = createSignal(false);

      const form = Ion.content({
        children: [
          Ion.list({
            children: [
              Ion.item({
                children: [
                  Ion.input({
                    type: "email",
                    label: "Email",
                    value: () => email(),
                    onIonInput: (ev) => {
                      setEmail(ev.detail.value || "");
                      setValid(/\S+@\S+\.\S+/.test(ev.detail.value || ""));
                    }
                  })
                ]
              })
            ]
          }),
          Ion.button({
            disabled: () => !isValid(),
            children: ["Submit"]
          })
        ]
      });

      // Verify initial state
      expect(isValid()).toBe(false);

      // Simulate input event
      const mockEvent = {
        detail: { value: "test@example.com" }
      };

      // Find input and trigger event
      // (In real test, would query DOM)

      expect(isValid()).toBe(true);

      dispose();
    });
  });
});
```

## Phase 4: E2E Tests (Playwright)

### Goal
Test actual browser behavior with compiled example app.

### Example Test

```typescript
// tests/e2e/counter.spec.ts
import { test, expect } from "@playwright/test";

test.describe("Counter Component", () => {
  test.beforeEach(async ({ page }) => {
    await page.goto("http://localhost:3000/counter");
  });

  test("increments count on button click", async ({ page }) => {
    const badge = page.locator("ion-badge");
    await expect(badge).toHaveText("0");

    await page.click('ion-button:has-text("+")');
    await expect(badge).toHaveText("1");

    await page.click('ion-button:has-text("+")');
    await expect(badge).toHaveText("2");
  });

  test("decrements count on button click", async ({ page }) => {
    const badge = page.locator("ion-badge");

    // Increment first
    await page.click('ion-button:has-text("+")');
    await expect(badge).toHaveText("1");

    // Then decrement
    await page.click('ion-button:has-text("-")');
    await expect(badge).toHaveText("0");
  });

  test("count persists across refreshes", async ({ page }) => {
    // Increment
    await page.click('ion-button:has-text("+")');
    await page.click('ion-button:has-text("+")');

    const badge = page.locator("ion-badge");
    await expect(badge).toHaveText("2");

    // Reload page
    await page.reload();

    // Count should persist (if using localStorage)
    await expect(badge).toHaveText("2");
  });
});
```

## Test Configuration (bunfig.toml)

```toml
[test]
# Run tests from compiled output directory
root = "tests"

# Preload Solid.js and test utilities
preload = [
  "./tests/setup.ts"
]

# 10 second timeout for most tests
timeout = 10000

# Enable coverage
coverage = true
coverageReporter = ["text", "lcov", "html"]
coverageDir = "./coverage"

# Skip test files from coverage
coverageSkipTestFiles = true

# Ignore patterns
coveragePathIgnorePatterns = [
  "**/node_modules/**",
  "**/bin/**",
  "**/obj/**",
  "**/*.test.ts",
  "**/*.spec.ts"
]

# Coverage thresholds
coverageThreshold = {
  lines = 0.80,
  functions = 0.75,
  statements = 0.80
}

[test.reporter]
junit = "./test-results/junit.xml"
```

## Test Setup File

```typescript
// tests/setup.ts
import { beforeAll, afterAll } from "bun:test";

// Global setup
beforeAll(() => {
  console.log("Setting up test environment...");

  // Mock browser APIs if needed
  global.customElements = global.customElements || {
    define: () => {},
    get: () => undefined
  };
});

afterAll(() => {
  console.log("Cleaning up test environment...");
});
```

## Running Tests

### Unit Tests
```bash
bun test tests/unit
```

### Integration Tests
```bash
bun test tests/integration
```

### E2E Tests (requires example app running)
```bash
# Start example app
cd example && bun run dev &

# Run E2E tests
bunx playwright test
```

### Coverage Report
```bash
bun test --coverage
```

### Watch Mode (during development)
```bash
bun test --watch
```

## Test Priority Order

### Phase 1: Core Components (Week 1)
- [ ] Ion.app builder output
- [ ] Ion.button (all attributes)
- [ ] Ion.input (all types, events)
- [ ] Ion.icon (with Ionicon constants)
- [ ] Event detail types

### Phase 2: Forms & Validation (Week 2)
- [ ] Ion.select with options
- [ ] Ion.checkbox/toggle
- [ ] Ion.radio-group
- [ ] Form integration test
- [ ] Validation workflow test

### Phase 3: Overlays (Week 3)
- [ ] Ion.modal (isOpen, breakpoints, events)
- [ ] Ion.alert (buttons, inputs)
- [ ] Ion.toast (position, duration)
- [ ] Modal workflow integration test

### Phase 4: Navigation (Week 4)
- [ ] Ion.router
- [ ] Ion.route (guards)
- [ ] Ion.tabs
- [ ] Navigation E2E tests

### Phase 5: Full Coverage (Week 5+)
- [ ] All 95 components tested
- [ ] E2E suite for example app
- [ ] Performance benchmarks
- [ ] 80%+ code coverage

## CI/CD Integration

```yaml
# .github/workflows/test.yml
name: Tests

on: [push, pull_request]

jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v3

      - name: Setup Bun
        uses: oven-sh/setup-bun@v1
        with:
          bun-version: latest

      - name: Setup .NET
        uses: actions/setup-dotnet@v3
        with:
          dotnet-version: '9.0.x'

      - name: Install Fable
        run: dotnet tool install -g fable

      - name: Build F# project
        run: dotnet build

      - name: Compile F# to JS
        run: fable src --outDir bin/Debug/net9.0/fable_modules

      - name: Install test dependencies
        run: bun install

      - name: Run unit tests
        run: bun test tests/unit --coverage

      - name: Run integration tests
        run: bun test tests/integration

      - name: Upload coverage
        uses: codecov/codecov-action@v3
        with:
          files: ./coverage/lcov.info
```

## Success Metrics

- ✅ All 95 component builders have unit tests
- ✅ 80%+ line coverage
- ✅ 75%+ function coverage
- ✅ All event types tested
- ✅ Integration tests for common workflows
- ✅ E2E tests for example app
- ✅ Tests run in CI/CD pipeline
- ✅ < 30 second test suite execution time
