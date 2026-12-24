using WebAPI.Data;
using WebAPI.Models;

namespace Db.Tests;

public static class SeedData
{
    public static Task<User> SeedUserAsync(this PostgresFixture db, RoleRank roleRank = RoleRank.Employee)
        => SeedAsync(db, ctx =>
        {
            var user = NewUser(roleRank);
            ctx.Users.Add(user);
            return user;
        });

    public static Task<Customer> SeedCustomerAsync(this PostgresFixture db)
        => SeedAsync(db, ctx =>
        {
            var customer = NewCustomer();
            ctx.Customers.Add(customer);
            return customer;
        });

    public static Task<VAT> SeedVatAsync(this PostgresFixture db, decimal? percentage = null)
        => SeedAsync(db, ctx =>
        {
            var vat = NewVat(percentage);
            ctx.VATs.Add(vat);
            return vat;
        });

    public static Task<Item> SeedItemAsync(this PostgresFixture db, Guid? userId = null, int quantity = 1)
        => SeedAsync(db, ctx =>
        {
            Item item;
            if (userId is { } id)
            {
                item = NewItem(quantity);
                item.User_id = id;
            }
            else
            {
                var user = NewUser();
                item = NewItem(user, quantity);
                ctx.Users.Add(user);
            }

            ctx.Items.Add(item);
            return item;
        });

    public static Task<(User User, Item Item, ItemGroup ItemGroup)> SeedUserItemGroupAsync(this PostgresFixture db)
        => SeedAsync(db, ctx =>
        {
            var user = NewUser();
            var item = NewItem(user);
            var group = NewItemGroup(user);

            ctx.Items.Add(item);
            ctx.ItemGroups.Add(group);
            return (user, item, group);
        });

    public static Task<(User User, Customer Customer, VAT Vat, CustomerInvoice Invoice)> SeedCustomerInvoiceAsync(this PostgresFixture db)
        => SeedAsync(db, ctx =>
        {
            var user = NewUser();
            var customer = NewCustomer();
            var vat = NewVat();
            var invoice = NewInvoice(customer, user, vat);

            ctx.CustomerInvoices.Add(invoice);
            return (user, customer, vat, invoice);
        });

    public static Task<(User User, Item Item, CustomerInvoice Invoice, CustomerInvoiceLine Line)> SeedInvoiceLineAsync(this PostgresFixture db)
        => SeedAsync(db, ctx =>
        {
            var user = NewUser();
            var customer = NewCustomer();
            var vat = NewVat();
            var item = NewItem(user);
            var invoice = NewInvoice(customer, user, vat);
            var line = new CustomerInvoiceLine
            {
                CustomerInvoice = invoice,
                Item = item,
                Quantity = 1,
                Price = 15.00m
            };

            ctx.CustomerInvoiceLines.Add(line);
            return (user, item, invoice, line);
        });

    private static async Task<T> SeedAsync<T>(PostgresFixture db, Func<InvoicikaDbContext, T> seed)
    {
        await using var ctx = db.CreateContext();
        var entity = seed(ctx);
        await ctx.SaveChangesAsync(TestContext.Current.CancellationToken);
        return entity;
    }

    private static User NewUser(RoleRank roleRank = RoleRank.Employee) => new()
    {
        Username = $"user_{Guid.NewGuid()}",
        EmailAddress = $"{Guid.NewGuid()}@test.com",
        PasswordHash = "hash",
        RoleRank = roleRank
    };

    private static Customer NewCustomer() => new()
    {
        Name = $"Customer_{Guid.NewGuid()}",
        Email = $"{Guid.NewGuid()}@test.com",
        Address = $"Address_{Guid.NewGuid()}"
    };

    private static VAT NewVat(decimal? percentage = null) => new()
    {
        Percentage = percentage ?? UniquePercentage()
    };

    private static int _vatSeedCounter;

    private static decimal UniquePercentage()
        => 20.00m + Interlocked.Increment(ref _vatSeedCounter) / 100m;

    private static Item NewItem(int quantity = 1) => new()
    {
        Name = $"Item_{Guid.NewGuid()}",
        PurchasePrice = 10.00m,
        SalePrice = 15.00m,
        Quantity = quantity
    };

    private static Item NewItem(User user, int quantity = 1)
    {
        var item = NewItem(quantity);
        item.User = user;
        return item;
    }

    private static ItemGroup NewItemGroup(User user) => new()
    {
        Title = $"Group_{Guid.NewGuid()}",
        User = user
    };

    private static CustomerInvoice NewInvoice(Customer customer, User user, VAT vat) => new()
    {
        Customer = customer,
        User = user,
        VAT = vat,
        SubTotalAmount = 100.00m,
        VatAmount = 20.00m,
        TotalAmount = 120.00m
    };
}
