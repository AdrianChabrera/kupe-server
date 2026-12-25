using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KupeServer.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddCountryCapitalPlace : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "capital_place_id",
                table: "country",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_country_capital_place_id",
                table: "country",
                column: "capital_place_id",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "fk_country_places_capital_place_id",
                table: "country",
                column: "capital_place_id",
                principalTable: "place",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_country_places_capital_place_id",
                table: "country");

            migrationBuilder.DropIndex(
                name: "ix_country_capital_place_id",
                table: "country");

            migrationBuilder.DropColumn(
                name: "capital_place_id",
                table: "country");
        }
    }
}
