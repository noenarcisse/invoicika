using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebAPI.Migrations
{
    /// <inheritdoc />
    public partial class NonNegativeInvoiceLineAmounts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddCheckConstraint(
                name: "CK_CustomerInvoiceLines_Price_NonNegative",
                table: "CustomerInvoiceLines",
                sql: "\"Price\" >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_CustomerInvoiceLines_Quantity_NonNegative",
                table: "CustomerInvoiceLines",
                sql: "\"Quantity\" >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_CustomerInvoiceGroupItemLines_Price_NonNegative",
                table: "CustomerInvoiceGroupItemLines",
                sql: "\"Price\" >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_CustomerInvoiceGroupItemLines_Quantity_NonNegative",
                table: "CustomerInvoiceGroupItemLines",
                sql: "\"Quantity\" >= 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_CustomerInvoiceLines_Price_NonNegative",
                table: "CustomerInvoiceLines");

            migrationBuilder.DropCheckConstraint(
                name: "CK_CustomerInvoiceLines_Quantity_NonNegative",
                table: "CustomerInvoiceLines");

            migrationBuilder.DropCheckConstraint(
                name: "CK_CustomerInvoiceGroupItemLines_Price_NonNegative",
                table: "CustomerInvoiceGroupItemLines");

            migrationBuilder.DropCheckConstraint(
                name: "CK_CustomerInvoiceGroupItemLines_Quantity_NonNegative",
                table: "CustomerInvoiceGroupItemLines");
        }
    }
}
