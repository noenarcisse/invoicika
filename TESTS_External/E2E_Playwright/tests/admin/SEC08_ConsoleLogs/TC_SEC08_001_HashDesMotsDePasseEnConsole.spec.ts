import { expect, test } from "@playwright/test";
import { InvoicesAllPage } from "@models/InvoicesAllPage.ts";

test(`IN-60 : La console n'affiche pas les données des utilisateurs avec leur mot de passe`, {
    tag: [
        "@bugs",
        "@jira-IN-60",
    ],
}, async ({ page }) => {
    const invAll = new InvoicesAllPage(page);

    await invAll.goto();
    const con = await invAll.page.consoleMessages();

    const regPwd = /passwordHash/i;
    const regEmail = /emailAddress/i;

    for (const m of con) {
        expect.soft(regPwd.test(m.text())).toBeFalsy();
        expect.soft(regEmail.test(m.text())).toBeFalsy();
    }
});
