using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KupeServer.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddTravelInterests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "created_at",
                table: "users",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "updated_at",
                table: "users",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateTable(
                name: "travel_interest",
                columns: table => new
                {
                    code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_travel_interest", x => x.code);
                });

            migrationBuilder.CreateTable(
                name: "user_travel_interest",
                columns: table => new
                {
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    travel_interest_code = table.Column<string>(type: "character varying(50)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_travel_interest", x => new { x.user_id, x.travel_interest_code });
                    table.ForeignKey(
                        name: "fk_user_travel_interest_travel_interest_travel_interest_code",
                        column: x => x.travel_interest_code,
                        principalTable: "travel_interest",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_user_travel_interest_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "travel_interest",
                column: "code",
                values: new object[]
                {
                    "architecture",
                    "art",
                    "beaches",
                    "castles",
                    "caves",
                    "cities",
                    "festivals",
                    "food",
                    "hiking",
                    "luxury",
                    "museums",
                    "parties",
                    "photography",
                    "road_trips",
                    "ruins",
                    "shops",
                    "sports",
                    "temples",
                    "theme_parks",
                    "towns",
                    "traditions"
                });

            migrationBuilder.CreateIndex(
                name: "ix_user_travel_interest_travel_interest_code",
                table: "user_travel_interest",
                column: "travel_interest_code");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "user_travel_interest");

            migrationBuilder.DropTable(
                name: "travel_interest");

            migrationBuilder.DropColumn(
                name: "created_at",
                table: "users");

            migrationBuilder.DropColumn(
                name: "updated_at",
                table: "users");
        }
    }
}
