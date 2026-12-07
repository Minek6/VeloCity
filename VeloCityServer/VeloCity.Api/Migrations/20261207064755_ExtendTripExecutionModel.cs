using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace VeloCity.Api.Migrations
{
    /// <inheritdoc />
    public partial class ExtendTripExecutionModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Trips_ScheduledTrips_ScheduledTripId",
                table: "Trips");

            migrationBuilder.DropIndex(
                name: "IX_Trips_ScheduledTripId",
                table: "Trips");

            migrationBuilder.AddColumn<DateTime>(
                name: "ActualEndAt",
                table: "Trips",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ActualStartAt",
                table: "Trips",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TripStatusHistory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TripId = table.Column<int>(type: "integer", nullable: false),
                    PreviousStatus = table.Column<int>(type: "integer", nullable: true),
                    NewStatus = table.Column<int>(type: "integer", nullable: false),
                    ChangedByUserId = table.Column<int>(type: "integer", nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TripStatusHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TripStatusHistory_Trips_TripId",
                        column: x => x.TripId,
                        principalTable: "Trips",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TripStatusHistory_Users_ChangedByUserId",
                        column: x => x.ChangedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Trips_ScheduledTripId_Date",
                table: "Trips",
                columns: new[] { "ScheduledTripId", "Date" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TripStatusHistory_ChangedByUserId",
                table: "TripStatusHistory",
                column: "ChangedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_TripStatusHistory_TripId_ChangedAt",
                table: "TripStatusHistory",
                columns: new[] { "TripId", "ChangedAt" });

            migrationBuilder.AddForeignKey(
                name: "FK_Trips_ScheduledTrips_ScheduledTripId",
                table: "Trips",
                column: "ScheduledTripId",
                principalTable: "ScheduledTrips",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Trips_ScheduledTrips_ScheduledTripId",
                table: "Trips");

            migrationBuilder.DropTable(
                name: "TripStatusHistory");

            migrationBuilder.DropIndex(
                name: "IX_Trips_ScheduledTripId_Date",
                table: "Trips");

            migrationBuilder.DropColumn(
                name: "ActualEndAt",
                table: "Trips");

            migrationBuilder.DropColumn(
                name: "ActualStartAt",
                table: "Trips");

            migrationBuilder.CreateIndex(
                name: "IX_Trips_ScheduledTripId",
                table: "Trips",
                column: "ScheduledTripId");

            migrationBuilder.AddForeignKey(
                name: "FK_Trips_ScheduledTrips_ScheduledTripId",
                table: "Trips",
                column: "ScheduledTripId",
                principalTable: "ScheduledTrips",
                principalColumn: "Id");
        }
    }
}
