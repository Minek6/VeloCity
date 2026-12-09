using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VeloCity.Api.Migrations
{
    public partial class NormalizeTripRelationships : Migration
    {
        protected override void Up(
            MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DO $$
                BEGIN
                    IF EXISTS (
                        SELECT 1
                        FROM "Trips" t
                        LEFT JOIN "ScheduledTrips" st
                            ON st."Id" = t."ScheduledTripId"
                        LEFT JOIN "Routes" r
                            ON r."Id" = st."RouteId"
                        WHERE t."ScheduledTripId" IS NULL
                           OR r."Id" IS NULL
                           OR t."LineId" IS DISTINCT FROM r."LineId"
                    ) THEN
                        RAISE EXCEPTION
                            'Nieprawidlowe powiazania realizacji kursow.';
                    END IF;
                END $$;
                """);

            migrationBuilder.Sql("""
                ALTER TABLE "Trips"
                ALTER COLUMN "ScheduledTripId" SET NOT NULL;
                """);

            migrationBuilder.DropForeignKey(
                name: "FK_Trips_Lines_LineId",
                table: "Trips");

            migrationBuilder.DropIndex(
                name: "IX_Trips_LineId",
                table: "Trips");

            migrationBuilder.DropColumn(
                name: "LineId",
                table: "Trips");
        }

        protected override void Down(
            MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LineId",
                table: "Trips",
                type: "integer",
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE "Trips" t
                SET "LineId" = r."LineId"
                FROM "ScheduledTrips" st
                JOIN "Routes" r
                    ON r."Id" = st."RouteId"
                WHERE t."ScheduledTripId" = st."Id";
                """);

            migrationBuilder.Sql("""
                ALTER TABLE "Trips"
                ALTER COLUMN "LineId" SET NOT NULL;
                """);

            migrationBuilder.CreateIndex(
                name: "IX_Trips_LineId",
                table: "Trips",
                column: "LineId");

            migrationBuilder.AddForeignKey(
                name: "FK_Trips_Lines_LineId",
                table: "Trips",
                column: "LineId",
                principalTable: "Lines",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.Sql("""
                ALTER TABLE "Trips"
                ALTER COLUMN "ScheduledTripId" DROP NOT NULL;
                """);
        }
    }
}