using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KupeServer.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddUpdatedAtToCompanionAndTripDestination : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "updated_at",
                table: "trip_destination",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");

            migrationBuilder.AddColumn<DateTime>(
                name: "updated_at",
                table: "companion",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "updated_at",
                table: "trip_destination");

            migrationBuilder.DropColumn(
                name: "updated_at",
                table: "companion");
        }
    }
}
