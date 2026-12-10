import { expect, test } from "@playwright/test";
import { SignupPage } from "@models/SignupPage.ts";
import { randomUUID } from "node:crypto";
import { LoginPage } from "@models/LoginPage.ts";

const houille = {
    name: "Jacques Houille",
    email: "jchouille@montmirail.fr",
    pwd: "okay",
    wrongPwd: "okay",
};

test(`Inscription d'un utilisateur déjà enregistré affiche une erreur`, {
    tag: [
        "@users",
    ],
}, async ({ page }) => {
    const signup = new SignupPage(page);
    await signup.goto();
    await signup.expectReached();

    const splet = houille.email.split("@");
    const randomMail = splet[0] + "_" + randomUUID().slice(0, 8) + "@" + splet[1];

    await signup.signup(
        houille.name,
        randomMail,
        houille.pwd,
        houille.pwd,
    );

    await signup.expectAlreadyExistError();
});

test(`Inscription d'un utilisateur avec un email déjà enregistré affiche une erreur`, {
    tag: [
        "@users",
    ],
}, async ({ page }) => {
    const signup = new SignupPage(page);
    await signup.goto();
    await signup.expectReached();

    await signup.signup(
        houille.name + randomUUID().slice(0, 8),
        houille.email,
        houille.pwd,
        houille.pwd,
    );

    await signup.expectAlreadyExistError(true);
    await expect.soft(page).not.toHaveURL("/login", { timeout: 3_000 });
    await expect(page.getByText(/Account created successfully/i)).not.toBeVisible({
        timeout: 3_000,
    });
});
