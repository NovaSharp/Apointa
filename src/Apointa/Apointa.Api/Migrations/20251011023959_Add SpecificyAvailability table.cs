using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Apointa.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddSpecificyAvailabilitytable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SpecificTimeAvailabilities",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    Date = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    StartTime = table.Column<TimeOnly>(type: "TEXT", nullable: false),
                    EndTime = table.Column<TimeOnly>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpecificTimeAvailabilities", x => new { x.UserId, x.Date, x.StartTime, x.EndTime });
                    table.ForeignKey(
                        name: "FK_SpecificTimeAvailabilities_AppUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AppUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SpecificTimeAvailabilities");
        }
    }
}
