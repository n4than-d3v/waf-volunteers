using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Api.Migrations
{
    /// <inheritdoc />
    public partial class Merchandise : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MerchandiseCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    WooCommerceCategoryId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    ImageUrl = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MerchandiseCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MerchandiseItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    WooCommerceProductId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    ImageUrl = table.Column<string>(type: "text", nullable: false),
                    Price = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MerchandiseItems", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MerchandiseCategoryMerchandiseItem",
                columns: table => new
                {
                    MerchandiseCategoriesId = table.Column<int>(type: "integer", nullable: false),
                    MerchandiseItemsId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MerchandiseCategoryMerchandiseItem", x => new { x.MerchandiseCategoriesId, x.MerchandiseItemsId });
                    table.ForeignKey(
                        name: "FK_MerchandiseCategoryMerchandiseItem_MerchandiseCategories_Me~",
                        column: x => x.MerchandiseCategoriesId,
                        principalTable: "MerchandiseCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MerchandiseCategoryMerchandiseItem_MerchandiseItems_Merchan~",
                        column: x => x.MerchandiseItemsId,
                        principalTable: "MerchandiseItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MerchandiseCategoryMerchandiseItem_MerchandiseItemsId",
                table: "MerchandiseCategoryMerchandiseItem",
                column: "MerchandiseItemsId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MerchandiseCategoryMerchandiseItem");

            migrationBuilder.DropTable(
                name: "MerchandiseCategories");

            migrationBuilder.DropTable(
                name: "MerchandiseItems");
        }
    }
}
