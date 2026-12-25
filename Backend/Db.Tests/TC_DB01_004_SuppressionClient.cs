using Microsoft.EntityFrameworkCore;
using Npgsql;
using Shouldly;

namespace Db.Tests;

//weak, il teste pas si la DB a throw DbUpdate exec et le code err de psql


//devin

[Collection("db")]
public class TC_DB01_004_SuppressionClient(PostgresFixture db)
{
    [Fact(Skip = "Bug connu ON CASCADE DELETE, IN-42")]
    [Trait("Tag", "bugs")]
    [Trait("Tag", "jira-IN-42")]
    [Trait("Tag", "failed")]
    public async Task TC_DB01_004_SuppressionClient_FactureSupprimee_Bug()
    {
        var seed = await db.SeedCustomerInvoiceAsync();
        var customerId = seed.Customer.CustomerId;
        var invoiceId = seed.Invoice.CustomerInvoiceId;

        await using (var ctx = db.CreateContext())
        {
            var customer = await ctx.Customers.FindAsync([customerId], TestContext.Current.CancellationToken);
            customer.ShouldNotBeNull();
            ctx.Customers.Remove(customer);

            var ex = await Should.ThrowAsync<DbUpdateException>(async () =>
                await ctx.SaveChangesAsync(TestContext.Current.CancellationToken));

            PostgresException psqlEx = ex.InnerException.ShouldBeOfType<PostgresException>();
            psqlEx.SqlState.ShouldBe(PostgresErrorCodes.ForeignKeyViolation);
        }

        await using var check = db.CreateContext();
        var invoice = await check.CustomerInvoices
            .FirstOrDefaultAsync(i => i.CustomerInvoiceId == invoiceId, TestContext.Current.CancellationToken);

        invoice.ShouldNotBeNull(
            "BUG: la facture a ete supprimee en cascade avec le client. " +
            "La FK CustomerInvoices.Customer_id devrait etre en Restrict, pas Cascade."
        );
    }
}
