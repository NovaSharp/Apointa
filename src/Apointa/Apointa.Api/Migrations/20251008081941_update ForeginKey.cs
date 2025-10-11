using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Apointa.Api.Migrations
{
    /// <inheritdoc />
    public partial class updateForeginKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WeeklyTimeAvailabilities_AppUsers_AppUserId",
                table: "WeeklyTimeAvailabilities");

            migrationBuilder.DropIndex(
                name: "IX_WeeklyTimeAvailabilities_AppUserId",
                table: "WeeklyTimeAvailabilities");

            migrationBuilder.DropColumn(
                name: "AppUserId",
                table: "WeeklyTimeAvailabilities");

            migrationBuilder.AddForeignKey(
                name: "FK_WeeklyTimeAvailabilities_AppUsers_UserId",
                table: "WeeklyTimeAvailabilities",
                column: "UserId",
                principalTable: "AppUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WeeklyTimeAvailabilities_AppUsers_UserId",
                table: "WeeklyTimeAvailabilities");

            migrationBuilder.AddColumn<string>(
                name: "AppUserId",
                table: "WeeklyTimeAvailabilities",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_WeeklyTimeAvailabilities_AppUserId",
                table: "WeeklyTimeAvailabilities",
                column: "AppUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_WeeklyTimeAvailabilities_AppUsers_AppUserId",
                table: "WeeklyTimeAvailabilities",
                column: "AppUserId",
                principalTable: "AppUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
