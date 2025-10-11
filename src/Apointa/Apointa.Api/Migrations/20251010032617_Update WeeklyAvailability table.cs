using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Apointa.Api.Migrations
{
    /// <inheritdoc />
    public partial class UpdateWeeklyAvailabilitytable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_WeeklyTimeAvailabilities",
                table: "WeeklyTimeAvailabilities");

            migrationBuilder.RenameColumn(
                name: "EndDateTime",
                table: "WeeklyTimeAvailabilities",
                newName: "EndTime");

            migrationBuilder.RenameColumn(
                name: "StartDateTime",
                table: "WeeklyTimeAvailabilities",
                newName: "StartTime");

            migrationBuilder.AddColumn<int>(
                name: "DayOfWeek",
                table: "WeeklyTimeAvailabilities",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_WeeklyTimeAvailabilities",
                table: "WeeklyTimeAvailabilities",
                columns: new[] { "UserId", "DayOfWeek", "StartTime", "EndTime" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_WeeklyTimeAvailabilities",
                table: "WeeklyTimeAvailabilities");

            migrationBuilder.DropColumn(
                name: "DayOfWeek",
                table: "WeeklyTimeAvailabilities");

            migrationBuilder.RenameColumn(
                name: "EndTime",
                table: "WeeklyTimeAvailabilities",
                newName: "EndDateTime");

            migrationBuilder.RenameColumn(
                name: "StartTime",
                table: "WeeklyTimeAvailabilities",
                newName: "StartDateTime");

            migrationBuilder.AddPrimaryKey(
                name: "PK_WeeklyTimeAvailabilities",
                table: "WeeklyTimeAvailabilities",
                columns: new[] { "UserId", "StartDateTime", "EndDateTime" });
        }
    }
}
