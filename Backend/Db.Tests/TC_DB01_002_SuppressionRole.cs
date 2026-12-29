using Microsoft.EntityFrameworkCore;
using Npgsql;
using Shouldly;

namespace Db.Tests;

//devin + corrections

//tests obsoletes

[Collection("db")]
public class TC_DB01_002_SuppressionRole(PostgresFixture db)
{
    [Fact(Skip = "OBSOLETE : Test de cascade sur la table Role, celle-ci n'existe plus")]
    [Trait("Tag", "bugs")]
    [Trait("Tag", "jira-IN-42")]
    public async Task TC_DB01_002_SuppressionRole_UserSupprime_Bug()
    {
        var (seedUser, _, _) = await db.SeedUserItemGroupAsync();
        var userId = seedUser.UserId;

        await using (var ctx = db.CreateContext())
        {
            // var role = await ctx.Roles.FindAsync([roleId], TestContext.Current.CancellationToken);
            // role.ShouldNotBeNull();
            // ctx.Roles.Remove(role);


            var ex = await Should.ThrowAsync<DbUpdateException>(async () =>
                await ctx.SaveChangesAsync(TestContext.Current.CancellationToken));


            PostgresException psqlEx = ex.InnerException.ShouldBeOfType<PostgresException>();
            psqlEx.SqlState.ShouldBe(PostgresErrorCodes.ForeignKeyViolation);
        }

        await using var check = db.CreateContext();
        var user = await check.Users
            .FirstOrDefaultAsync(u => u.UserId == userId, TestContext.Current.CancellationToken);

        user.ShouldNotBeNull(
            "BUG: l'utilisateur a ete supprime en cascade avec son role. " +
            "La FK Users.Role_id devrait etre en Restrict, pas Cascade."
        );
    }

    [Fact(Skip = "OBSOLETE : Répétition du test précédent en SQL pur")]
    [Trait("Tag", "bugs")]
    [Trait("Tag", "jira-IN-42")]
    public async Task TC_DB01_002_SuppressionRole_SQL_UserSupprime_Bug()
    {
        var (seedUser, _, _) = await db.SeedUserItemGroupAsync();
        var roleId = Guid.NewGuid();
        var userId = seedUser.UserId;

        await using (var ctx = db.CreateContext())
        {
            await ctx.Database.ExecuteSqlInterpolatedAsync(
                $@"DELETE FROM ""Roles"" WHERE ""RoleId"" = {roleId}",
                TestContext.Current.CancellationToken);
        }

        await using var check = db.CreateContext();
        var user = await check.Users
            .FirstOrDefaultAsync(u => u.UserId == userId, TestContext.Current.CancellationToken);

        user.ShouldNotBeNull(
            "BUG: l'utilisateur a ete supprime en cascade par la contrainte " +
            "FK_Users_Roles_Role_id (ON DELETE CASCADE) au niveau de la base."
        );
    }

    [Fact(Skip = "OBSOLETE : Test de cascade sur la table Role, celle-ci n'existe plus")]
    [Trait("Tag", "bugs")]
    [Trait("Tag", "jira-IN-42")]
    public async Task TC_DB01_002_SuppressionRole_ItemSupprime_Bug()
    {
        var (_, seedItem, _) = await db.SeedUserItemGroupAsync();
        var itemId = seedItem.ItemId;

        await using (var ctx = db.CreateContext())
        {
            // var role = await ctx.Roles.FindAsync([roleId], TestContext.Current.CancellationToken);
            // role.ShouldNotBeNull();
            // ctx.Roles.Remove(role);

            var ex = await Should.ThrowAsync<DbUpdateException>(async () =>
                await ctx.SaveChangesAsync(TestContext.Current.CancellationToken));

            PostgresException psqlEx = ex.InnerException.ShouldBeOfType<PostgresException>();
            psqlEx.SqlState.ShouldBe(PostgresErrorCodes.ForeignKeyViolation);
        }

        await using var check = db.CreateContext();
        var item = await check.Items
            .FirstOrDefaultAsync(i => i.ItemId == itemId, TestContext.Current.CancellationToken);

        item.ShouldNotBeNull(
            "BUG: l'item du user a ete supprime en cascade (Role -> User -> Item). " +
            "Les FK Users.Role_id et Items.User_id devraient etre en Restrict, pas Cascade."
        );
    }
}
