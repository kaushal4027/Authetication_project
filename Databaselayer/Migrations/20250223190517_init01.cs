using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Databaselayer.Migrations
{
    /// <inheritdoc />
    public partial class init01 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_UserMS",
                table: "UserMS");

            migrationBuilder.RenameTable(
                name: "UserMS",
                newName: "UserMs");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserMs",
                table: "UserMs",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_UserMs",
                table: "UserMs");

            migrationBuilder.RenameTable(
                name: "UserMs",
                newName: "UserMS");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserMS",
                table: "UserMS",
                column: "Id");
        }
    }
}
