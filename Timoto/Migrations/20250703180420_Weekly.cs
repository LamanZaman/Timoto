using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Timoto.Migrations
{
    /// <inheritdoc />
    public partial class Weekly : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CarWeeklyAvailabilities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CarId = table.Column<int>(type: "int", nullable: false),
                    IsMondayActive = table.Column<bool>(type: "bit", nullable: false),
                    IsTuesdayActive = table.Column<bool>(type: "bit", nullable: false),
                    IsWednesdayActive = table.Column<bool>(type: "bit", nullable: false),
                    IsThursdayActive = table.Column<bool>(type: "bit", nullable: false),
                    IsFridayActive = table.Column<bool>(type: "bit", nullable: false),
                    IsSaturdayActive = table.Column<bool>(type: "bit", nullable: false),
                    IsSundayActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CarWeeklyAvailabilities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CarWeeklyAvailabilities_Cars_CarId",
                        column: x => x.CarId,
                        principalTable: "Cars",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CarWeeklyAvailabilities_CarId",
                table: "CarWeeklyAvailabilities",
                column: "CarId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CarWeeklyAvailabilities");
        }
    }
}
