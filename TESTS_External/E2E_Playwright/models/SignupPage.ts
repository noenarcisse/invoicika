import { expect, Locator, Page } from "@playwright/test";

export class SignupPage {
    readonly page: Page;
    // readonly defaultTimeout = 1_000;

    readonly usernameInput: Locator;
    readonly emailInput: Locator;
    readonly passwordInput: Locator;
    readonly confirmPasswordInput: Locator;
    readonly submitButton: Locator;
    readonly loginLink: Locator;

    readonly emptyUsernameErr = /input your username/i;
    readonly invalidEmailErr = /not valid E-mail/i;
    readonly emptyPasswordErr = /input your password/i;
    readonly emptyConfirmPasswordErr = /confirm your password/i;
    readonly differentPasswordErr = /Two passwords that you enter is inconsistent/i;
    readonly alreadyExistErr = /Username already exists/i;

    constructor(p: Page) {
        this.page = p;
        this.usernameInput = p.getByPlaceholder("Username");
        this.emailInput = p.getByPlaceholder("Email");
        this.passwordInput = p.getByPlaceholder("Password");
        this.confirmPasswordInput = p.getByPlaceholder("Confirm password");
        this.submitButton = p.getByRole("button", { name: /sign\s*up/i });
        this.loginLink = p.getByRole("link", { name: /log\s*in/i });
    }

    async goto() {
        await this.page.goto("/signup");
    }

    /***
     * Sign up on the SignupPage
     * @param u - Username
     * @param e - Email
     * @param p - Password
     * @param cp - Confirm password
     */
    async signup(u: string, e: string, p: string, cp: string) {
        await this.usernameInput.fill(u);
        await this.emailInput.fill(e);
        await this.passwordInput.fill(p);
        await this.confirmPasswordInput.fill(cp);
        await this.submitButton.click();
    }

    async gotoLogin() {
        await this.loginLink.click();
    }

    async expectEmptyUsernameError() {
        await expect(this.page.getByText(this.emptyUsernameErr))
            .toBeVisible();
    }

    async expectInvalidEmailError() {
        await expect(this.page.getByText(this.invalidEmailErr))
            .toBeVisible();
    }

    async expectEmptyPasswordError() {
        await expect(this.page.getByText(this.emptyPasswordErr))
            .toBeVisible();
    }

    async expectEmptyConfirmPasswordError() {
        await expect(this.page.getByText(this.emptyConfirmPasswordErr))
            .toBeVisible();
    }

    async expectDifferentPasswordError() {
        await expect(this.page.getByText(this.differentPasswordErr))
            .toBeVisible();
    }

    async expectAlreadyExistError() {
        await expect(this.page.getByText(this.alreadyExistErr))
            .toBeVisible();
    }

    async expectReached() {
        await expect(this.page).toHaveURL("/signup");
    }
}
