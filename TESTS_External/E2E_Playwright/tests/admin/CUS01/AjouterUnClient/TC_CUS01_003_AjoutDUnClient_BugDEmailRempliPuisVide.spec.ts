import { test } from "@playwright/test";

import { SeedCustomer } from "@helpers/SeedData.ts";
import { CustomersAddPage } from "@models/CustomersAddPage.ts";

// vu en manuel, test pour fix et verifier une validation/regression eventuelle
test("bug : bug d'email rempli puis vidé", {
    tag: ["@bugs", "@customers", "@jira-IN-172"],
}, async ({ page }) => {
    const cusadd = new CustomersAddPage(page);
    await cusadd.goto();
    await cusadd.expectReached();

    const customer = SeedCustomer();

    await cusadd.addCustomer(customer);
    await cusadd.addEmail("");

    await cusadd.expectSubmitDisabled();
    await cusadd.expectErrorMessage(/Please input your email!/i);
});
