using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KupeServer.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddLanguagesPositions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "position",
                table: "user_language",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "position",
                table: "user_language");
        }
    }
}
