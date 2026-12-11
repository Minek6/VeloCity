using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VeloCity.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddTripActualStopTimes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TripActualStopTimes",
                columns: table => new
                {
                    TripPlannedStopTimeId = table.Column<int>(type: "integer", nullable: false),
                    ActualArrivalAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ActualDepartureAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TripActualStopTimes", x => x.TripPlannedStopTimeId);
                    table.CheckConstraint("CK_TripActualStopTime_Chronology", "\"ActualArrivalAt\" IS NULL OR \"ActualDepartureAt\" IS NULL OR \"ActualArrivalAt\" <= \"ActualDepartureAt\"");
                    table.CheckConstraint("CK_TripActualStopTime_HasEvent", "\"ActualArrivalAt\" IS NOT NULL OR \"ActualDepartureAt\" IS NOT NULL");
                    table.ForeignKey(
                        name: "FK_TripActualStopTimes_TripPlannedStopTimes_TripPlannedStopTim~",
                        column: x => x.TripPlannedStopTimeId,
                        principalTable: "TripPlannedStopTimes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TripActualStopTimes");
        }
    }
}
