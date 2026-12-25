import { CustomersAddPage } from "@models/CustomersAddPage.ts";
import { CustomersAllPage } from "@models/CustomersAllPage.ts";
import { test } from "@playwright/test";
import { SeedCustomer } from "@helpers/SeedData.ts";

//todo : il manque un teardown ici
test("ajouter un client avec email réussit", {
    tag: "@customers",
}, async ({ page }) => {
    const cusadd = new CustomersAddPage(page);
    const cusall = new CustomersAllPage(page);
    await cusadd.goto();

    await cusadd.addCustomer(SeedCustomer());

    await cusadd.submit();

    await cusall.expectReached();
    await cusall.expectErrorMessage(cusall.validationMessage.add);
});

//doit echouer -> voir RM
test("ajouter un client sans email échoue", {
    tag: "@customers",
}, async ({ page }) => {
    const cusadd = new CustomersAddPage(page);
    await cusadd.goto();

    const customer = SeedCustomer();
    customer.email = "";

    await cusadd.addCustomer(customer);
    await cusadd.expectSubmitDisabled();
});
