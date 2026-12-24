using Microsoft.EntityFrameworkCore;
using WebAPI.Models;

namespace WebAPI.Data
{
    public class InvoicikaDbContext : DbContext
    {
        public InvoicikaDbContext(DbContextOptions<InvoicikaDbContext> options)
            : base(options) { }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<CustomerInvoice> CustomerInvoices { get; set; }
        public DbSet<CustomerInvoiceLine> CustomerInvoiceLines { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<ItemGroup> ItemGroups { get; set; }
        public DbSet<ItemGroupItem> ItemGroupItems { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<VAT> VATs { get; set; }
        public DbSet<CustomerInvoiceGroupLine> CustomerInvoiceGroupLines { get; set; }
        public DbSet<CustomerInvoiceGroupItemLine> CustomerInvoiceGroupItemLines { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.EmailAddress)
                .IsUnique();

            modelBuilder.Entity<Customer>()
                .HasIndex(c => c.Email)
                .IsUnique();

            modelBuilder.Entity<VAT>()
                .HasIndex(v => v.Percentage)
                .IsUnique();

            modelBuilder.Entity<CustomerInvoiceLine>()
                .HasOne(cil => cil.Item)
                .WithMany(i => i.CustomerInvoiceLines)
                .HasForeignKey(cil => cil.Item_id)
                .OnDelete(DeleteBehavior.Restrict); // Prevent cascade delete, keeps foreign key reference intact

            modelBuilder.Entity<CustomerInvoiceLine>()
                .ToTable(t =>
                {
                    t.HasCheckConstraint("CK_CustomerInvoiceLines_Quantity_NonNegative", "\"Quantity\" >= 0");
                    t.HasCheckConstraint("CK_CustomerInvoiceLines_Price_NonNegative", "\"Price\" >= 0");
                });

            modelBuilder.Entity<CustomerInvoiceGroupItemLine>()
                .ToTable(t =>
                {
                    t.HasCheckConstraint("CK_CustomerInvoiceGroupItemLines_Quantity_NonNegative", "\"Quantity\" >= 0");
                    t.HasCheckConstraint("CK_CustomerInvoiceGroupItemLines_Price_NonNegative", "\"Price\" >= 0");
                });
        }

    }
}
