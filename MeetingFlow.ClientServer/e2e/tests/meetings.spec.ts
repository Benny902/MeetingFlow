import { test, expect } from "@playwright/test";

test("the public catalogue only shows published meetings", async ({ page }) => {
  await page.goto("/");

  await expect(page.getByRole("heading", { level: 3 })).toHaveCount(3);

  for (const title of [
    "Frontend Architecture Summit",
    "Cloud Integration Day",
    "Product Engineering Meetup",
  ]) {
    await expect(page.getByRole("link", { name: title })).toBeVisible();
  }

  await expect(page.getByText("Distributed Systems Workshop")).toHaveCount(0);
  await expect(page.getByText("AI Tools for Developers")).toHaveCount(0);
});
