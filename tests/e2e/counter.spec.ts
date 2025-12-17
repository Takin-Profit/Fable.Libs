import { test, expect } from "@playwright/test";

// E2E tests for counter component (example app)
test.describe("Counter Component", () => {
  test.skip("increments count on button click", async ({ page }) => {
    // TODO: Enable after example app is running
    await page.goto("http://localhost:3000/counter");

    const badge = page.locator("ion-badge");
    await expect(badge).toHaveText("0");

    await page.click('ion-button:has-text("+")');
    await expect(badge).toHaveText("1");
  });

  test.skip("decrements count on button click", async ({ page }) => {
    // TODO: Enable after example app is running
    await page.goto("http://localhost:3000/counter");

    const badge = page.locator("ion-badge");

    // Increment first
    await page.click('ion-button:has-text("+")');
    await expect(badge).toHaveText("1");

    // Then decrement
    await page.click('ion-button:has-text("-")');
    await expect(badge).toHaveText("0");
  });
});
