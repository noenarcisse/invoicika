using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebAPI.Migrations
{
    /// <inheritdoc />
    public partial class UniqueVatPercentage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                WITH ranked AS (
                    SELECT "VatId", "Percentage",
                           FIRST_VALUE("VatId") OVER (PARTITION BY "Percentage" ORDER BY "CreationDate", "VatId") AS keep_id,
                           ROW_NUMBER() OVER (PARTITION BY "Percentage" ORDER BY "CreationDate", "VatId") AS rn
                    FROM "VATs"
                )
                UPDATE "CustomerInvoices" ci
                SET "Vat_id" = r.keep_id
                FROM ranked r
                WHERE ci."Vat_id" = r."VatId" AND r.rn > 1;
                """);

            migrationBuilder.Sql("""
                WITH ranked AS (
                    SELECT "VatId",
                           ROW_NUMBER() OVER (PARTITION BY "Percentage" ORDER BY "CreationDate", "VatId") AS rn
                    FROM "VATs"
                )
                DELETE FROM "VATs" v
                USING ranked r
                WHERE v."VatId" = r."VatId" AND r.rn > 1;
                """);

            migrationBuilder.CreateIndex(
                name: "IX_VATs_Percentage",
                table: "VATs",
                column: "Percentage",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_VATs_Percentage",
                table: "VATs");
        }
    }
}
