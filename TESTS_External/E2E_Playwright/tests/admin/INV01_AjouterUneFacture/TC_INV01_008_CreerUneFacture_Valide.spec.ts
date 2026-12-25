import { expect, test } from "@playwright/test";
import { InvoicesAddPage } from "@models/InvoicesAddPage.ts";
import { InvoicesAllPage } from "@models/InvoicesAllPage.ts";
import { getToken } from "@helpers/adminToken.ts";

test.describe("Test positif d'ajout d'une facture", {
    tag: ["@invoices"],
}, () => {
    let guuidsSeenBefore = new Set<string>();

    test.beforeEach(async ({ page }) => {
        const invAll = new InvoicesAllPage(page);
        await invAll.goto();

        guuidsSeenBefore = await invAll.getAllInvoiceIds();
        console.log(guuidsSeenBefore);
    });

    // impossible de passer par la request, l'API renvoie des valeurs bugguées
    // cette methode est weak et flaky af
    // a refactor apres correctifs de l'API
    test.afterEach(async ({ page, request }) => {
        await page.goto("/invoices/all");

        const firstCells = page.locator("tbody tr td:first-child");
        await firstCells.first().waitFor();

        for (const c of await firstCells.all()) {
            const id = await c.innerText();
            if (!guuidsSeenBefore.has(id)) {
                const res = await request.delete(
                    `http://localhost:5000/api/CustomerInvoices/${id}`,
                    {
                        headers: {
                            ["Authorization"]: `Bearer ${getToken()}`,
                        },
                    },
                );
                console.log(res.status());
                if (!res.status()) {
                    console.log(`Test invoice ${id} couldn't be cleaned up`);
                }
            }
        }
    });

    /***
     * Adding an invoice with correct values
     * Cannot be mocked as the validation message appears after the click on the next page
     */
    test(`Ajouter une facture correcte réussit`, async ({ page }) => {
        const invAdd = new InvoicesAddPage(page);
        const invAll = new InvoicesAllPage(page);

        await invAdd.goto();

        await invAdd.selectCustomer(/jotaro/i);
        await invAdd.fillDate();
        await invAdd.selectItem(/billy/i);

        await invAdd.submit();

        await expect(page).toHaveURL("/invoices/all");
        await invAll.expectValidationMessage();
    });
});
