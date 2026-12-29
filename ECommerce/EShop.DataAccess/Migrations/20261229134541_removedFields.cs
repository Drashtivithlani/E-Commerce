using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EShop.DataAccess.Migrations;

/// <inheritdoc />
public partial class _20261229134541_removedFields : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "ImageUrl",
            table: "Products");

        migrationBuilder.DropColumn(
            name: "Carrier",
            table: "OrderHeaders");

        migrationBuilder.DropColumn(
            name: "TrackingNumber",
            table: "OrderHeaders");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "ImageUrl",
            table: "Products",
            type: "nvarchar(max)",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Carrier",
            table: "OrderHeaders",
            type: "nvarchar(max)",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "TrackingNumber",
            table: "OrderHeaders",
            type: "nvarchar(max)",
            nullable: true);

        migrationBuilder.UpdateData(
            table: "Products",
            keyColumn: "Id",
            keyValue: 1,
            column: "ImageUrl",
            value: null);

        migrationBuilder.UpdateData(
            table: "Products",
            keyColumn: "Id",
            keyValue: 2,
            column: "ImageUrl",
            value: null);

        migrationBuilder.UpdateData(
            table: "Products",
            keyColumn: "Id",
            keyValue: 3,
            column: "ImageUrl",
            value: null);

        migrationBuilder.UpdateData(
            table: "Products",
            keyColumn: "Id",
            keyValue: 4,
            column: "ImageUrl",
            value: null);

        migrationBuilder.UpdateData(
            table: "Products",
            keyColumn: "Id",
            keyValue: 5,
            column: "ImageUrl",
            value: null);

        migrationBuilder.UpdateData(
            table: "Products",
            keyColumn: "Id",
            keyValue: 6,
            column: "ImageUrl",
            value: null);
    }
}
