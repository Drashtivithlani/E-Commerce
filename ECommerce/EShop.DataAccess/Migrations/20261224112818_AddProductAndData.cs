using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EShop.DataAccess.Migrations;

/// <inheritdoc />
public partial class _20261224112818_AddProductAndData : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Products",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Price = table.Column<double>(type: "float", nullable: false),
                CategoryId = table.Column<int>(type: "int", nullable: false),
                ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Products", x => x.Id);
                table.ForeignKey(
                    name: "FK_Products_Categories_CategoryId",
                    column: x => x.CategoryId,
                    principalTable: "Categories",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            table: "Products",
            columns: new[] { "Id", "CategoryId", "Description", "ImageUrl", "Price", "Title" },
            values: new object[,]
            {
                { 1, 1, "This is an related to action", null, 100.0, "Die Hard" },
                { 2, 2, "This is for the one's who enjoy romantic comedy", null, 200.0, "Unhitched" },
                { 3, 1, "This is an action matrix", null, 150.0, "The Matrix" },
                { 4, 3, "History lovers here what you need", null, 200.0, "Gladiator" },
                { 5, 2, "Romcom of 2 young friends", null, 150.0, "Jack and Jill" },
                { 6, 1, "An Action World", null, 300.0, "Damsel" }
            });

        migrationBuilder.CreateIndex(
            name: "IX_Products_CategoryId",
            table: "Products",
            column: "CategoryId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Products");
    }
}
