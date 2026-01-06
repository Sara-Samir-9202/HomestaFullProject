using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HomeFinish.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class deletProductImageFromCartITem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProductImageUrl",
                table: "CartItem");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ProductImageUrl",
                table: "CartItem",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
