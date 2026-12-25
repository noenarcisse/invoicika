import { VATAllPage } from "@models/VATAllPage.ts";
import { VATAddPage } from "@models/VATAddPage.ts";
import { expect, test } from "@playwright/test";
import { getToken } from "../../../helpers/adminToken.ts";

// 0 est deja dans les valeurs de base,
// rate car doublon interdit -> 409
test.describe("Tests positifs d'ajout de TVA", {
    tag: "@invoices",
}, () => {
    type vatDTO = {
        vatId: string;
        percentage: number;
    };

    let vatIdToClean: string = "";

    const cases = [
        {
            title: "Ajouter une valeur a 99.99% réussit",
            vat: 99.99,
        },
        {
            title: "Ajouter une valeur a 0.01% réussit",
            vat: 0.01,
        },
        {
            title: "Ajouter une valeur a 0% réussit",
            vat: 0,
        },
    ];

    test.beforeEach(async ({ request }) => {
        const res = await request.get(
            `http://localhost:5000/api/vat`,
            {
                headers: {
                    ["Authorization"]: `Bearer ${getToken()}`,
                },
            },
        );
        if (res.status() != 200) return;

        const vats: vatDTO[] = await res.json();
        const casesVats = new Set(cases.map((c) => c.vat));

        const vatToRemove = vats.filter((v) => casesVats.has(v.percentage));

        if (vatToRemove.length <= 0) return;
        vatIdToClean = vatToRemove[0].vatId;

        await request.delete(
            `http://localhost:5000/api/vat/${vatIdToClean}`,
            {
                headers: {
                    ["Authorization"]: `Bearer ${getToken()}`,
                },
            },
        );
    });

    //teardown
    test.afterEach(async ({ request }) => {
        if (vatIdToClean == "") return;

        const res = await request.get(
            `http://localhost:5000/api/vat/${vatIdToClean}`,
            {
                headers: {
                    ["Authorization"]: `Bearer ${getToken()}`,
                },
            },
        );
        if (res.status() != 200) return;

        await request.delete(
            `http://localhost:5000/api/vat/${vatIdToClean}`,
            {
                headers: {
                    ["Authorization"]: `Bearer ${getToken()}`,
                },
            },
        );
    });

    cases.forEach(({ title, vat }) => {
        test(title, async ({ page }) => {
            const vatadd = new VATAddPage(page);
            const vatall = new VATAllPage(page);
            await vatadd.goto();
            await vatadd.addVAT(vat);

            const [response] = await Promise.all([
                page.waitForResponse((r) =>
                    r.url().includes("/api/vat") &&
                    r.request().method() === "POST"
                ),
                vatadd.submit(),
            ]);

            const vatAdded: vatDTO = await response.json();
            vatIdToClean = vatAdded.vatId;

            await vatall.expectReached();

            await vatall.expectAddValidationMessage();
            await vatall.expectVAT(vat);
        });
    });
});

/***
 * Les valeurs ont été alignées sur les informations visibles par l'utilisateur dans l'UI
 * En réalité, l'API semble accepter des valeurs allant de 0 à 99.99
 * et renvoie un message d'erreur différent du frontend
 *
 * Les bornes 100 et 101 existent uniquement car j'ai observé une anomalie de gestion d'erreur
 * en test manuel exploratoire
 */
test.describe("Tests négatifs d'ajout de TVA", {
    tag: "@invoices",
}, () => {
    const cases = [
        {
            title: "Ajouter une valeur a 100% rate",
            vat: 100,
            err: /cannot be more than/,
        },
        {
            title: "Ajouter une valeur a 101% rate",
            vat: 101,
            err: /cannot be more than/,
        },
        {
            title: "Ajouter une valeur a -1% rate",
            vat: -1,
            err: /cannot be less than/,
        },
    ];

    cases.forEach(({ title, vat, err }) => {
        test(title, async ({ page }) => {
            const vatadd = new VATAddPage(page);
            await vatadd.goto();
            await vatadd.addVAT(vat);

            await vatadd.expectErrorMessage(err);
            await vatadd.expectSubmitDisabled();
        });
    });
});

test("Ajouter une valeur a 0.001% rate", {
    tag: ["@invoices", "@bugs"],
}, async ({ page }) => {
    const vatadd = new VATAddPage(page);
    await vatadd.goto();
    await vatadd.addVAT(0.001);

    await expect(vatadd.submitButton).toBeEnabled();
    await vatadd.submit();

    //must fail, bad format, expect a VAT with XX,XX%
    await vatadd.expectErrorMessage(/more than 2 decimal/, 3_000);
});

test.describe("Tests valides liés a la localisation", {
    tag: "@invoices",
}, () => {
    test.use({ locale: "fr-BE" });

    test("Ajouter une valeur a 0,01% réussit", async ({ page }) => {
        const vatadd = new VATAddPage(page);
        const vatall = new VATAllPage(page);
        await vatadd.goto();
        await vatadd.vatInput.pressSequentially("0,01");

        await vatadd.submit();

        await vatall.expectReached();
        await vatall.expectAddValidationMessage();
    });

    // le field etait trop large, c'est reduit a number depuis -> fixed et obsolete
    test.skip("Ajouter une valeur 'a' rate", async ({ page }) => {
        const vatadd = new VATAddPage(page);
        await vatadd.goto();
        await vatadd.vatInput.pressSequentially("aaa");

        await vatadd.expectEmptyError();
        await vatadd.expectSubmitDisabled();
    });
});
