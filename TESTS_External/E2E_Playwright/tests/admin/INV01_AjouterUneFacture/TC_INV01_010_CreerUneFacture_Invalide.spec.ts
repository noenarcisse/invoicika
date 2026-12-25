import { InvoicesAddPage } from "@models/InvoicesAddPage.ts";
import { expect, test } from "@playwright/test";
import { getToken } from "@helpers/adminToken.ts";

/***
 * The frontend doesn't display any errors. Should be added later in the tests
 */
test.describe("Tests négatifs d'ajout d'une facture", {
    tag: "@invoices",
}, () => {
    let guuidsSeenBefore = new Set<string>();

    test.beforeEach(async ({ page }) => {
        await page.goto("/invoices/all");
        const firstCells = page.locator("tbody tr td:first-child");

        for (const c of await firstCells.all()) {
            const content = await c.innerText();
            guuidsSeenBefore.add(content);
        }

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

    test(`Ajouter une facture sans objet échoue`, {
        tag: ["@bugs", "@jira-IN-100"],
    }, async ({ page }) => {
        const invAdd = new InvoicesAddPage(page);
        await invAdd.goto();

        await invAdd.selectCustomer(/jotaro/i);
        await invAdd.fillDate();

        await invAdd.minusButton.click();

        await invAdd.submit();
        await invAdd.expectNoItemError();

        //pas de redir
        await expect(page).toHaveURL("/invoices/add");
    });

    test(`Ajouter une facture avec un objet vide échoue`, async ({ page }) => {
        const invAdd = new InvoicesAddPage(page);
        await invAdd.goto();

        await invAdd.selectCustomer(/jotaro/i);
        await invAdd.fillDate();

        await invAdd.submit();
        await invAdd.expectRequiredFieldsError();

        //pas de redir
        await expect(page).toHaveURL("/invoices/add");
    });
    test(`Ajouter une facture sans client échoue`, async ({ page }) => {
        const invAdd = new InvoicesAddPage(page);
        await invAdd.goto();

        await invAdd.fillDate();
        await invAdd.selectItem(/billy/i);

        await invAdd.submit();
        await invAdd.expectRequiredFieldsError();
        //pas de redir
        await expect(page).toHaveURL("/invoices/add");
    });
    test(`Ajouter une facture sans date échoue`, async ({ page }) => {
        const invAdd = new InvoicesAddPage(page);
        await invAdd.goto();

        await invAdd.selectCustomer(/jotaro/i);
        await invAdd.selectItem(/billy/i);

        await invAdd.submit();
        await invAdd.expectRequiredFieldsError();
        //pas de redir
        await expect(page).toHaveURL("/invoices/add");
    });
});
