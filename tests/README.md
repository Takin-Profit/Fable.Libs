# Tests

Comprehensive test suite for TakinProfit.Fable.Solid.Ionic using Bun's test runner and Playwright.

## Directory Structure

```
tests/
├── unit/                       # Unit tests for F# builders
│   ├── builders/              # Component builder tests
│   └── types/                 # Type definition tests
├── integration/               # Integration tests for workflows
├── e2e/                       # Playwright E2E tests
└── setup.ts                   # Global test setup
```

## Running Tests

### All Tests (Unit + Integration)
```bash
bun test
# or
bun run test
```

### Unit Tests Only
```bash
bun run test:unit
```

### Integration Tests Only
```bash
bun run test:integration
```

### E2E Tests (Playwright)
```bash
bun run test:e2e
```

### Coverage Report
```bash
bun run test:coverage
```

### Watch Mode
```bash
bun run test:watch
```

## Test Status

Currently, the test infrastructure is set up with placeholder tests:

- ✅ Test infrastructure configured (bunfig.toml)
- ✅ Global setup/teardown (setup.ts)
- ✅ Directory structure created
- ✅ Playwright configuration
- ✅ Sample tests (smoke tests passing)
- ⏳ Component tests (marked as TODO)
- ⏳ Type tests (marked as TODO)
- ⏳ Integration tests (marked as TODO)
- ⏳ E2E tests (marked as TODO, requires example app)

## Test Configuration

### Bun Test (bunfig.toml)
- **Coverage**: Enabled by default
- **Reporters**: text, lcov
- **Coverage Thresholds**: 80% lines, 75% functions
- **Timeout**: 10 seconds per test
- **Preload**: Global setup (tests/setup.ts)

### Playwright (playwright.config.ts)
- **Browsers**: Chromium, Firefox, WebKit
- **Mobile**: Pixel 5, iPhone 12
- **Base URL**: http://localhost:3000
- **Web Server**: Starts example app automatically

## Writing Tests

### Unit Test Example

```typescript
// tests/unit/builders/button.test.ts
import { test, expect, describe } from "bun:test";

describe("Ion.button", () => {
  test("generates basic button element", () => {
    const button = Ion.button({ children: ["Click"] });
    const html = renderToString(() => button);
    expect(html).toContain("<ion-button");
  });
});
```

### Integration Test Example

```typescript
// tests/integration/form-validation.test.ts
import { test, expect, describe } from "bun:test";

describe("Form Validation", () => {
  test("validates email and enables submit", () => {
    // Test complete workflow
  });
});
```

### E2E Test Example

```typescript
// tests/e2e/counter.spec.ts
import { test, expect } from "@playwright/test";

test("increments count", async ({ page }) => {
  await page.goto("/counter");
  await page.click('ion-button:has-text("+")');
  await expect(page.locator("ion-badge")).toHaveText("1");
});
```

## Coverage Goals

- **Unit Tests**: 95 component builders
- **Line Coverage**: ≥ 80%
- **Function Coverage**: ≥ 75%
- **Statement Coverage**: ≥ 80%

## CI/CD Integration

Tests are configured to run in CI/CD pipelines:
- JUnit XML output: `test-results/junit.xml`
- Coverage LCOV: `coverage/lcov.info`
- Playwright HTML report: `playwright-report/`

See `.github/workflows/test.yml` for CI configuration (when created).
