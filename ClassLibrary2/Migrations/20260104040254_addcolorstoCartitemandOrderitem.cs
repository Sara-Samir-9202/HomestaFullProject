using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HomeFinish.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class addcolorstoCartitemandOrderitem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ColorId",
                table: "OrderItems",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ColorId",
                table: "CartItem",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_ColorId",
                table: "OrderItems",
                column: "ColorId");

            migrationBuilder.CreateIndex(
                name: "IX_CartItem_ColorId",
                table: "CartItem",
                column: "ColorId");

            migrationBuilder.AddForeignKey(
                name: "FK_CartItem_ColorProduct_ColorId",
                table: "CartItem",
                column: "ColorId",
                principalTable: "ColorProduct",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItems_ColorProduct_ColorId",
                table: "OrderItems",
                column: "ColorId",
                principalTable: "ColorProduct",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CartItem_ColorProduct_ColorId",
                table: "CartItem");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderItems_ColorProduct_ColorId",
                table: "OrderItems");

            migrationBuilder.DropIndex(
                name: "IX_OrderItems_ColorId",
                table: "OrderItems");

            migrationBuilder.DropIndex(
                name: "IX_CartItem_ColorId",
                table: "CartItem");

            migrationBuilder.DropColumn(
                name: "ColorId",
                table: "OrderItems");

            migrationBuilder.DropColumn(
                name: "ColorId",
                table: "CartItem");
        }
    }
}
