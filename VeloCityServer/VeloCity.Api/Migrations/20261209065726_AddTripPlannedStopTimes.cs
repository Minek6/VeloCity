using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace VeloCity.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddTripPlannedStopTimes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TripPlannedStopTimes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TripId = table.Column<int>(type: "integer", nullable: false),
                    RouteStopId = table.Column<int>(type: "integer", nullable: false),
                    Sequence = table.Column<int>(type: "integer", nullable: false),
                    PlannedArrivalTime = table.Column<TimeSpan>(type: "interval", nullable: false),
                    PlannedDepartureTime = table.Column<TimeSpan>(type: "interval", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TripPlannedStopTimes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TripPlannedStopTimes_RouteStops_RouteStopId",
                        column: x => x.RouteStopId,
                        principalTable: "RouteStops",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TripPlannedStopTimes_Trips_TripId",
                        column: x => x.TripId,
                        principalTable: "Trips",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TripPlannedStopTimes_RouteStopId",
                table: "TripPlannedStopTimes",
                column: "RouteStopId");

            migrationBuilder.CreateIndex(
                name: "IX_TripPlannedStopTimes_TripId_RouteStopId",
                table: "TripPlannedStopTimes",
                columns: new[] { "TripId", "RouteStopId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TripPlannedStopTimes_TripId_Sequence",
                table: "TripPlannedStopTimes",
                columns: new[] { "TripId", "Sequence" },
                unique: true);

            migrationBuilder.Sql("""
                INSERT INTO "TripPlannedStopTimes"
                (
                    "TripId",
                    "RouteStopId",
                    "Sequence",
                    "PlannedArrivalTime",
                    "PlannedDepartureTime"
                )
                SELECT
                    t."Id",
                    sst."RouteStopId",
                    rs."Sequence",
                    sst."ArrivalTime",
                    sst."DepartureTime"
                FROM "Trips" t
                JOIN "ScheduledTrips" st
                    ON st."Id" = t."ScheduledTripId"
                JOIN "ScheduledStopTimes" sst
                    ON sst."ScheduledTripId" = st."Id"
                JOIN "RouteStops" rs
                    ON rs."Id" = sst."RouteStopId"
                AND rs."RouteId" = st."RouteId";
                """);

            migrationBuilder.Sql("""
                DO $$
                BEGIN
                    IF EXISTS (
                        SELECT 1
                        FROM "Trips" t
                        JOIN "ScheduledTrips" st
                            ON st."Id" = t."ScheduledTripId"
                        WHERE (
                            SELECT COUNT(*)
                            FROM "TripPlannedStopTimes" pst
                            WHERE pst."TripId" = t."Id"
                        ) < 2
                        OR EXISTS (
                            SELECT 1
                            FROM "RouteStops" rs
                            WHERE rs."RouteId" = st."RouteId"
                            AND NOT EXISTS (
                                SELECT 1
                                FROM "TripPlannedStopTimes" pst
                                WHERE pst."TripId" = t."Id"
                                AND pst."RouteStopId" = rs."Id"
                            )
                        )
                    ) THEN
                        RAISE EXCEPTION
                            'Niekompletny rozklad realizacji kursu.';
                    END IF;
                END $$;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TripPlannedStopTimes");
        }
    }
}
