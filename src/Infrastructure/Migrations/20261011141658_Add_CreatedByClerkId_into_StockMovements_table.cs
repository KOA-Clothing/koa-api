using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Add_CreatedByClerkId_into_StockMovements_table : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "quantity",
                table: "stock_movements",
                newName: "quantity_changed");

            migrationBuilder.AddColumn<string>(
                name: "created_by_clerk_id",
                table: "stock_movements",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "created_by_clerk_id",
                table: "stock_movements");

            migrationBuilder.RenameColumn(
                name: "quantity_changed",
                table: "stock_movements",
                newName: "quantity");
        }
    }
}
