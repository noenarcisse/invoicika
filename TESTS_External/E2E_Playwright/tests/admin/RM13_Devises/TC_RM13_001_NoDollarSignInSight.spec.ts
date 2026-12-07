import { expect, test } from "@playwright/test";
import { InvoicesAllPage } from "@models/InvoicesAllPage.ts";
import { ItemsAllPage } from "@models/ItemsAllPage.ts";

test("IN-145 : Devise uniforme en €. Aucun signe $ présent dans les pages de l'application.", {
    tag: [
        "@bugs",
        "@jira-in-145",
    ],
}, async ({ page }) => {
    const invall = new InvoicesAllPage(page);
    const itemsall = new ItemsAllPage(page);

    await invall.goto();
    const dollarsOnInvAll = invall.page.getByText("$");

    await expect(dollarsOnInvAll).not.toBeVisible({ timeout: 1_000 });

    const invoiceIds = await invall.getAllInvoiceIds();
    expect(invoiceIds.size).toBeGreaterThan(0);
    const [firstId] = invoiceIds;
    await page.goto(`/invoices/show/${firstId}`);
    const dolls = page.getByText("$");

    await expect(dolls).not.toBeVisible({ timeout: 1_000 });

    await itemsall.goto();
    const dollarsOnItemsAll = itemsall.page.getByText("$");

    await expect(dollarsOnItemsAll).not.toBeVisible({ timeout: 1_000 });
});
