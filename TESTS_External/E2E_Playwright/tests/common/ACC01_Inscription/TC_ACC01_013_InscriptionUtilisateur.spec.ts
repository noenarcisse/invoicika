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

test("Test négatifs de la page d'inscription", {
    tag: [
        "@users",
    ],
}, async ({ page }) => {
    const signup = new SignupPage(page);

    const cases = [
        {
            user: makeUser("", smitty.email, smitty.pwd, smitty.pwd),
            expected: async () => (await signup.expectEmptyUsernameError(true)),
        },
        {
            user: makeUser(smitty.name, "", smitty.pwd, smitty.pwd),
            expected: async () => (await signup.expectInvalidEmailError(true)),
        },
        {
            user: makeUser(smitty.name, "smittygoogle.com", smitty.pwd, smitty.pwd),
            expected: async () => (await signup.expectInvalidEmailError(true)),
        },
        {
            user: makeUser(smitty.name, smitty.email, "", smitty.pwd),
            expected: async () => (await signup.expectEmptyPasswordError(true)),
        },
        {
            user: makeUser(smitty.name, smitty.email, smitty.pwd, ""),
            expected: async () => (await signup.expectEmptyConfirmPasswordError(true)),
        },
        {
            user: makeUser(smitty.name, smitty.email, smitty.pwd, smitty.wrongPwd),
            expected: async () => (await signup.expectDifferentPasswordError(true)),
        },
    ];

    await signup.goto();

    for (const c of cases) {
        await signup.signup(c.user.name, c.user.email, c.user.pwd, c.user.confirm);
        await c.expected();
    }
});
