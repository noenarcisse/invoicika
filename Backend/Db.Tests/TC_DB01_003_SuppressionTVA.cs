using Microsoft.EntityFrameworkCore;
using Npgsql;
using Shouldly;

namespace Db.Tests;

//todo:
//weak, il teste pas si la DB a throw DbUpdate exec et le code err de psql

//devin

[Collection("db")]
public class TC_DB01_003_SuppressionTVA(PostgresFixture db)
{
    //Bug connu ON CASCADE DELETE, IN-42
    [Fact(Explicit = true)]
    [Trait("Tag", "bugs")]
    [Trait("Tag", "jira-IN-42")]
    [Trait("Tag", "failed")]
    public async Task TC_DB01_003_SuppressionTVA_FactureSupprimee_Bug()
    {
        var seed = await db.SeedCustomerInvoiceAsync();
        var vatId = seed.Vat.VatId;
        var invoiceId = seed.Invoice.CustomerInvoiceId;

        await using (var ctx = db.CreateContext())
        {
            var vat = await ctx.VATs.FindAsync([vatId], TestContext.Current.CancellationToken);
            vat.ShouldNotBeNull();
            ctx.VATs.Remove(vat);

            var ex = await Should.ThrowAsync<DbUpdateException>(async () =>
                await ctx.SaveChangesAsync(TestContext.Current.CancellationToken));

            PostgresException psqlEx = ex.InnerException.ShouldBeOfType<PostgresException>();
            psqlEx.SqlState.ShouldBe(PostgresErrorCodes.ForeignKeyViolation);
        }

        await using var check = db.CreateContext();
        var invoice = await check.CustomerInvoices
            .FirstOrDefaultAsync(i => i.CustomerInvoiceId == invoiceId, TestContext.Current.CancellationToken);

        invoice.ShouldNotBeNull(
            "BUG: la facture a ete supprimee en cascade avec la TVA. " +
            "La FK CustomerInvoices.Vat_id devrait etre en Restrict, pas Cascade."
        );
    }
}
