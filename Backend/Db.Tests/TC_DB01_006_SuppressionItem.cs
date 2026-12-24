using Microsoft.EntityFrameworkCore;
using Npgsql;
using Shouldly;

namespace Db.Tests;

//devin

// FK_CustomerInvoiceLines_Items_Item_id est en Restrict (a la difference des
// autres FK du schema). Ce test verifie que la suppression d'un Item reference
// par une ligne de facture est bien rejetee par la base (23503) et que
// ni l'item ni la ligne ne sont supprimes.
[Collection("db")]
public class TC_DB01_006_SuppressionItem(PostgresFixture db)
{
    [Fact]
    public async Task TC_DB01_006_SuppressionItem_CustomerInvoiceLines_Rejete()
    {
        var seed = await db.SeedInvoiceLineAsync();
        var itemId = seed.Item.ItemId;
        var invoiceLineId = seed.Line.InvoiceLineId;

        await using (var ctx = db.CreateContext())
        {
            var item = await ctx.Items.FindAsync([itemId], TestContext.Current.CancellationToken);
            item.ShouldNotBeNull();
            ctx.Items.Remove(item);

            var ex = await Should.ThrowAsync<DbUpdateException>(async () =>
                await ctx.SaveChangesAsync(TestContext.Current.CancellationToken),
                "La base aurait du rejeter la suppression d'un item reference par une ligne de facture");

            PostgresException psqlEx = ex.InnerException.ShouldBeOfType<PostgresException>();
            psqlEx.SqlState.ShouldBe(PostgresErrorCodes.ForeignKeyViolation);
            psqlEx.ConstraintName.ShouldBe("FK_CustomerInvoiceLines_Items_Item_id");
        }

        await using var check = db.CreateContext();
        var survivingItem = await check.Items
            .FirstOrDefaultAsync(i => i.ItemId == itemId, TestContext.Current.CancellationToken);
        var survivingLine = await check.CustomerInvoiceLines
            .FirstOrDefaultAsync(l => l.InvoiceLineId == invoiceLineId, TestContext.Current.CancellationToken);

        survivingItem.ShouldNotBeNull("L'item reference ne doit pas etre supprime");
        survivingLine.ShouldNotBeNull("La ligne de facture ne doit pas etre supprimee");
    }
}
