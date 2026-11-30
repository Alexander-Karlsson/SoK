using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Invoices.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTemplateActiveDates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "ActiveFrom",
                table: "InvoicesTemplates",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "ActiveUntil",
                table: "InvoicesTemplates",
                type: "date",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "InvoicesTemplates",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                columns: new[] { "ActiveFrom", "ActiveUntil" },
                values: new object[] { null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ActiveFrom",
                table: "InvoicesTemplates");

            migrationBuilder.DropColumn(
                name: "ActiveUntil",
                table: "InvoicesTemplates");
        }
    }
}
