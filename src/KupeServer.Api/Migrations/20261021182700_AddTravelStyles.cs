using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KupeServer.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddTravelStyles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "travel_style_code",
                table: "users",
                type: "character varying(50)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "travel_style",
                columns: table => new
                {
                    code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_travel_style", x => x.code);
                });

            migrationBuilder.InsertData(
                table: "travel_style",
                column: "code",
                values: new object[]
                {
                    "adventurer",
                    "improviser",
                    "planner",
                    "relaxer"
                });

            migrationBuilder.CreateIndex(
                name: "ix_users_travel_style_code",
                table: "users",
                column: "travel_style_code");

            migrationBuilder.AddForeignKey(
                name: "fk_users_travel_style_travel_style_code",
                table: "users",
                column: "travel_style_code",
                principalTable: "travel_style",
                principalColumn: "code",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_users_travel_style_travel_style_code",
                table: "users");

            migrationBuilder.DropTable(
                name: "travel_style");

            migrationBuilder.DropIndex(
                name: "ix_users_travel_style_code",
                table: "users");

            migrationBuilder.DropColumn(
                name: "travel_style_code",
                table: "users");
        }
    }
}
