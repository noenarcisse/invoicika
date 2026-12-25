import { test } from "@playwright/test";
import { SignupPage } from "@models/SignupPage.ts";

const smitty = {
    name: "Smitty Werbenjägermanjansen",
    email: "smitty@Werbenjagermanjansen.bb",
    pwd: "number1",
    wrongPwd: "dumber1",
};

function makeUser(u: string, e: string, p: string, c: string) {
    return {
        name: u,
        email: e,
        pwd: p,
        confirm: c,
    };
}

test(`Inscription d'un utilisateur valide`, {
    tag: [
        "@users",
    ],
}, async ({ page }) => {
    const signup = new SignupPage(page);
    await signup.goto();
    await signup.expectReached();

    await signup.signup(
        smitty.name,
        smitty.email,
        smitty.pwd,
        smitty.pwd,
    );
});

test.describe("Test négatifs de la page d'inscription", {
    tag: [
        "@users",
    ],
}, () => {
    const cases = [
        {
            title: "Username manquant rate",
            user: makeUser("", smitty.email, smitty.pwd, smitty.pwd),
            expected: async (s: SignupPage) => (await s.expectEmptyUsernameError(true)),
        },
        {
            title: "Email manquant rate",
            user: makeUser(smitty.name, "", smitty.pwd, smitty.pwd),
            expected: async (s: SignupPage) => (await s.expectInvalidEmailError(true)),
        },
        {
            title: "Email invalide rate",
            user: makeUser(smitty.name, "smittygoogle.com", smitty.pwd, smitty.pwd),
            expected: async (s: SignupPage) => (await s.expectInvalidEmailError(true)),
        },
        {
            title: "Mot de passe manquant rate",
            user: makeUser(smitty.name, smitty.email, "", smitty.pwd),
            expected: async (s: SignupPage) => (await s.expectEmptyPasswordError(true)),
        },
        {
            title: "Confirmation du mot de passe manquant rate",
            user: makeUser(smitty.name, smitty.email, smitty.pwd, ""),
            expected: async (s: SignupPage) => (await s.expectEmptyConfirmPasswordError(true)),
        },
        {
            title: "Mot de passe et confirmation différentes rate",
            user: makeUser(smitty.name, smitty.email, smitty.pwd, smitty.wrongPwd),
            expected: async (s: SignupPage) => (await s.expectDifferentPasswordError(true)),
        },
    ];

    cases.forEach((c) => {
        test(c.title, async ({ page }) => {
            const signup = new SignupPage(page);
            await signup.goto();
            await signup.signup(c.user.name, c.user.email, c.user.pwd, c.user.confirm);
            await c.expected(signup);
        });
    });
});
