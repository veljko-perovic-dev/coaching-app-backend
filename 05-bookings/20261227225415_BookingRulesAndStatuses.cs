using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Project.Infrastructure.Migrations.App
{
    /// <inheritdoc />
    public partial class BookingRulesAndStatuses : Migration
    {
        private static readonly (string Table, string Column)[] StatusColumns =
        [
            ("Bookings", "Status"),
            ("Coaches", "ApprovalStatus"),
            ("CoachPackages", "PackageType"),
            ("CoachApprovalRequests", "Status"),
            ("CoachClientRelationships", "Status"),
            ("Conversations", "Status"),
            ("Inquiries", "Status"),
            ("RefundCases", "Status"),
            ("Reviews", "Status"),
            ("SupportTickets", "Status")
        ];

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Statuses are enums now. "in_progress" becomes "InProgress", so old rows can still be read.
            foreach (var (table, column) in StatusColumns)
            {
                migrationBuilder.Sql(
                    $"""UPDATE "{table}" SET "{column}" = replace(initcap("{column}"), '_', '');""");
            }

            // One coach cannot have two active bookings at the same time. The code cannot promise that,
            // because two requests can check the calendar at the same moment and both see it empty.
            // EF Core has no method for this kind of constraint, so it is plain SQL.
            migrationBuilder.Sql("""
                CREATE EXTENSION IF NOT EXISTS btree_gist;

                ALTER TABLE "Bookings"
                ADD CONSTRAINT "EX_Bookings_NoOverlap"
                EXCLUDE USING gist ("CoachId" WITH =, tstzrange("StartAt", "EndAt") WITH &&)
                WHERE ("Status" IN ('Requested', 'Confirmed') AND NOT "IsDeleted");
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""ALTER TABLE "Bookings" DROP CONSTRAINT "EX_Bookings_NoOverlap";""");

            // InProgress goes back to in_progress.
            foreach (var (table, column) in StatusColumns)
            {
                migrationBuilder.Sql(
                    $"""UPDATE "{table}" SET "{column}" = lower(regexp_replace("{column}", '([a-z])([A-Z])', '\1_\2', 'g'));""");
            }
        }
    }
}
