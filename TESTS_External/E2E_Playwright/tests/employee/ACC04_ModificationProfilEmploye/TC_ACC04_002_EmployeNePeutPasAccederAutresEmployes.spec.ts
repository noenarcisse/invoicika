import { expect, test } from "@playwright/test";
import { InvoicesAllPage } from "@models/InvoicesAllPage.ts";

test(`IN-30 : Un employé ne doit pas atteindre le profil d'un autre utilisateur en acces direct.`, {
    tag: ["@bugs", "@jira-IN-30"],
}, async ({ page }) => {
    const to = 1_000;

    const invall = new InvoicesAllPage(page);

    const [res] = await Promise.all([
        page.waitForResponse(
            (response) =>
                response.url().includes("/api/customerinvoices") &&
                response.request().method() === "GET" &&
                response.status() === 200,
            { timeout: 5_000 },
        ),
        invall.goto(),
    ]);
    // console.log(await res.json());

    const body = await res.json();
    expect(Array.isArray(body)).toBe(true);
    expect(body.length).toBeGreaterThan(0);

    const userId = body[0].userId;

    await page.goto(`users/edit/${userId}`);

    await expect(page).not.toHaveURL(`users/edit/${userId}`, { timeout: to });
});
