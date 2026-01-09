using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ProductService.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    StockQuantity = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CreatedAt", "Description", "Name", "Price", "StockQuantity", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 12, 11, 22, 12, 1, 994, DateTimeKind.Utc).AddTicks(6947), "High-performance laptop for developers", "Laptop Pro", 1299.99m, 50, null },
                    { 2, new DateTime(2025, 12, 11, 22, 12, 1, 994, DateTimeKind.Utc).AddTicks(7504), "Ergonomic wireless mouse", "Wireless Mouse", 49.99m, 200, null },
                    { 3, new DateTime(2025, 12, 11, 22, 12, 1, 994, DateTimeKind.Utc).AddTicks(7508), "RGB mechanical keyboard with Cherry MX switches", "Mechanical Keyboard", 149.99m, 75, null },
                    { 4, new DateTime(2025, 12, 11, 22, 12, 1, 994, DateTimeKind.Utc).AddTicks(7510), "27-inch 4K IPS display", "4K Monitor", 399.99m, 30, null },
                    { 5, new DateTime(2025, 12, 11, 22, 12, 1, 994, DateTimeKind.Utc).AddTicks(7512), "7-in-1 USB-C hub with HDMI", "USB-C Hub", 59.99m, 150, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");
        }
    }
}
