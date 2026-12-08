using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GemJam.Migrations;

/// <inheritdoc />
public partial class _20261208185906_PrimaryCategoryValidation : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "Name",
            table: "Categories",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)");

        migrationBuilder.UpdateData(
            table: "Categories",
            keyColumn: "CategoryId",
            keyValue: 6,
            columns: new[] { "DisplayOrder", "Name" },
            values: new object[] { 6, "Colliers" });

        migrationBuilder.UpdateData(
            table: "Categories",
            keyColumn: "CategoryId",
            keyValue: 7,
            columns: new[] { "DisplayOrder", "Name" },
            values: new object[] { 7, "Piercings" });

    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {

        migrationBuilder.AlterColumn<string>(
            name: "Name",
            table: "Categories",
            type: "nvarchar(max)",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(100)",
            oldMaxLength: 100);

        migrationBuilder.UpdateData(
            table: "Categories",
            keyColumn: "CategoryId",
            keyValue: 6,
            columns: new[] { "DisplayOrder", "Name" },
            values: new object[] { 7, "Piercings" });

        migrationBuilder.UpdateData(
            table: "Categories",
            keyColumn: "CategoryId",
            keyValue: 7,
            columns: new[] { "DisplayOrder", "Name" },
            values: new object[] { 6, "Colliers" });
    }
}
