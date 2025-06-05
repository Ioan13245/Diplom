using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Diplom_Leontiev.Migrations
{
    /// <inheritdoc />
    public partial class rt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_Kvalification_RoleId",
                table: "AspNetUsers");

            migrationBuilder.RenameColumn(
                name: "RoleId",
                table: "AspNetUsers",
                newName: "KvalificationId");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUsers_RoleId",
                table: "AspNetUsers",
                newName: "IX_AspNetUsers_KvalificationId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Kvalification_KvalificationId",
                table: "AspNetUsers",
                column: "KvalificationId",
                principalTable: "Kvalification",
                principalColumn: "KvalificationId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_Kvalification_KvalificationId",
                table: "AspNetUsers");

            migrationBuilder.RenameColumn(
                name: "KvalificationId",
                table: "AspNetUsers",
                newName: "RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUsers_KvalificationId",
                table: "AspNetUsers",
                newName: "IX_AspNetUsers_RoleId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Kvalification_RoleId",
                table: "AspNetUsers",
                column: "RoleId",
                principalTable: "Kvalification",
                principalColumn: "KvalificationId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
