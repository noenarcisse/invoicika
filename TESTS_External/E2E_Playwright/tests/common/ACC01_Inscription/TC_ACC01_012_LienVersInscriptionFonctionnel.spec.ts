import { test } from "@playwright/test";
import { LoginPage } from "@models/LoginPage.ts";
import { SignupPage } from "@models/SignupPage.ts";

test(`IN-6 : Le lien vers la page pour créer un compte fonctionne`, {
    tag: [
        "@bugs",
        "@jira-IN-6",
    ],
}, async ({ page }) => {
    const login = new LoginPage(page);
    const signup = new SignupPage(page);

    await login.goto();
    await login.gotoSignup();

    await signup.expectReached();
});
