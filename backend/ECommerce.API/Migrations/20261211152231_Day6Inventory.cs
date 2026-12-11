using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECommerce.API.Migrations
{
    /// <inheritdoc />
    public partial class Day6Inventory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Inventory",
                columns: table => new
                {
                    InventoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    AvailableStock = table.Column<int>(type: "int", nullable: false),
                    ReorderLevel = table.Column<int>(type: "int", nullable: false, defaultValue: 5),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Inventory", x => x.InventoryId);
                    table.CheckConstraint("CK_Inventory_Reorder", "[ReorderLevel] >= 0");
                    table.CheckConstraint("CK_Inventory_Stock", "[AvailableStock] >= 0");
                    table.ForeignKey(
                        name: "FK_Inventory_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Inventory_ProductId",
                table: "Inventory",
                column: "ProductId",
                unique: true);

            migrationBuilder.Sql(@"INSERT INTO [dbo].[Inventory] ([ProductId],[AvailableStock],[ReorderLevel],[LastUpdated]) SELECT [ProductId],[Stock],5,SYSUTCDATETIME() FROM [dbo].[Products];");
            migrationBuilder.Sql(@"EXEC(N'CREATE TRIGGER [dbo].[TR_Products_InventorySync] ON [dbo].[Products] AFTER INSERT, UPDATE AS
BEGIN
 SET NOCOUNT ON;
 UPDATE inv SET AvailableStock=i.Stock,LastUpdated=SYSUTCDATETIME()
 FROM dbo.Inventory inv JOIN inserted i ON i.ProductId=inv.ProductId
 WHERE inv.AvailableStock<>i.Stock;
 INSERT INTO dbo.Inventory(ProductId,AvailableStock,ReorderLevel,LastUpdated)
 SELECT i.ProductId,i.Stock,5,SYSUTCDATETIME() FROM inserted i
 WHERE NOT EXISTS (SELECT 1 FROM dbo.Inventory inv WHERE inv.ProductId=i.ProductId);
END');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS [dbo].[TR_Products_InventorySync];");
            migrationBuilder.DropTable(
                name: "Inventory");
        }
    }
}
