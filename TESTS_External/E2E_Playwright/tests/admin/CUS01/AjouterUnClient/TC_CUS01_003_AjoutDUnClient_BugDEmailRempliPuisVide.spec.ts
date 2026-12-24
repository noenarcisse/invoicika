import { expect, test } from "@playwright/test";

// vu en manuel, test pour fix et verifier une validation/regression eventuelle
test.fail("un client est créé quand l'email est rempli, puis vidé", {
    tag: ["@bugs", "@customers", "@jira-IN-111", "@failed"],
}, async ({ page }) => {
    await page.goto("/customers/add");

    const nameInput = page.getByPlaceholder(/customer name/);
    const emailInput = page.getByPlaceholder(/email/);
    const createButton = page.getByRole("button", { name: /create/i });
    await expect(nameInput).toBeVisible();
    await expect(emailInput).toBeVisible();

    await nameInput.fill("Smitty Werbenjägermanjansen");
    await emailInput.fill("smitty@werberjagermanjansen.com");
    await emailInput.fill("");

    await expect(createButton).not.toBeDisabled();
    await createButton.click();

    await expect(page).toHaveURL(/customers\/all/, { timeout: 6_000 });
    await expect(page.getByText(/customer added successfully/i)).toBeVisible();
});
