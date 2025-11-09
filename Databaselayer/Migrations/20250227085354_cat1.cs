using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Databaselayer.Migrations
{
    /// <inheritdoc />
    public partial class cat1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CATIamge",
                table: "CategoryMs",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CATIamge",
                table: "CategoryMs");
        }
    }
}
