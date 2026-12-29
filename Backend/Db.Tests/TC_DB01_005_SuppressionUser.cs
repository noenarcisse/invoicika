using Microsoft.EntityFrameworkCore;
using Npgsql;
using Shouldly;

namespace Db.Tests;

//devin

[Collection("db")]
public class TC_DB01_005_SuppressionUser(PostgresFixture db)
{

    //Bug connu ON CASCADE DELETE, IN-42
    [Fact(Explicit = true)]
    [Trait("Tag", "bugs")]
    [Trait("Tag", "jira-IN-42")]
    [Trait("Tag", "failed")]
    public async Task TC_DB01_005_SuppressionUser_ItemSupprime_Bug()
    {
        var (seedUser, seedItem, _) = await db.SeedUserItemGroupAsync();
        var userId = seedUser.UserId;
        var itemId = seedItem.ItemId;

        await using (var ctx = db.CreateContext())
        {
            var user = await ctx.Users.FindAsync([userId], TestContext.Current.CancellationToken);
            user.ShouldNotBeNull();
            ctx.Users.Remove(user);

            var ex = await Should.ThrowAsync<DbUpdateException>(async () =>
                await ctx.SaveChangesAsync(TestContext.Current.CancellationToken));

            PostgresException psqlEx = ex.InnerException.ShouldBeOfType<PostgresException>();
            psqlEx.SqlState.ShouldBe(PostgresErrorCodes.ForeignKeyViolation);
        }

        await using var check = db.CreateContext();
        var item = await check.Items
            .FirstOrDefaultAsync(i => i.ItemId == itemId, TestContext.Current.CancellationToken);

        item.ShouldNotBeNull(
            "BUG: l'item du user a ete supprime en cascade avec lui. " +
            "La FK Items.User_id devrait etre en Restrict, pas Cascade."
        );
    }

    //Bug connu ON CASCADE DELETE, IN-42
    [Fact(Explicit = true)]
    [Trait("Tag", "bugs")]
    [Trait("Tag", "jira-IN-42")]
    [Trait("Tag", "failed")]
    public async Task TC_DB01_005_SuppressionUser_ItemGroupSupprime_Bug()
    {
        var (seedUser, _, seedGroup) = await db.SeedUserItemGroupAsync();
        var userId = seedUser.UserId;
        var itemGroupId = seedGroup.ItemGroupId;

        await using (var ctx = db.CreateContext())
        {
            var user = await ctx.Users.FindAsync([userId], TestContext.Current.CancellationToken);
            user.ShouldNotBeNull();
            ctx.Users.Remove(user);

            var ex = await Should.ThrowAsync<DbUpdateException>(async () =>
                await ctx.SaveChangesAsync(TestContext.Current.CancellationToken));

            PostgresException psqlEx = ex.InnerException.ShouldBeOfType<PostgresException>();
            psqlEx.SqlState.ShouldBe(PostgresErrorCodes.ForeignKeyViolation);
        }

        await using var check = db.CreateContext();
        var itemGroup = await check.ItemGroups
            .FirstOrDefaultAsync(g => g.ItemGroupId == itemGroupId, TestContext.Current.CancellationToken);

        itemGroup.ShouldNotBeNull(
            "BUG: l'item group du user a ete supprime en cascade avec lui. " +
            "La FK ItemGroups.User_id devrait etre en Restrict, pas Cascade."
        );
    }

    //Bug connu ON CASCADE DELETE, IN-42
    [Fact(Explicit = true)]
    [Trait("Tag", "bugs")]
    [Trait("Tag", "jira-IN-42")]
    [Trait("Tag", "failed")]
    public async Task TC_DB01_005_SuppressionUser_FactureSupprime_Bug()
    {
        var seed = await db.SeedCustomerInvoiceAsync();
        var userId = seed.User.UserId;
        var invoiceId = seed.Invoice.CustomerInvoiceId;

        await using (var ctx = db.CreateContext())
        {
            var user = await ctx.Users.FindAsync([userId], TestContext.Current.CancellationToken);
            user.ShouldNotBeNull();
            ctx.Users.Remove(user);

            var ex = await Should.ThrowAsync<DbUpdateException>(async () =>
                await ctx.SaveChangesAsync(TestContext.Current.CancellationToken));

            PostgresException psqlEx = ex.InnerException.ShouldBeOfType<PostgresException>();
            psqlEx.SqlState.ShouldBe(PostgresErrorCodes.ForeignKeyViolation);
        }

        await using var check = db.CreateContext();
        var savedInvoice = await check.CustomerInvoices
            .FirstOrDefaultAsync(i => i.CustomerInvoiceId == invoiceId, TestContext.Current.CancellationToken);

        savedInvoice.ShouldNotBeNull(
            "BUG: la facture du user a ete supprimee en cascade avec lui. " +
            "La FK CustomerInvoices.User_id devrait etre en Restrict, pas Cascade."
        );
    }

}
