using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Timoto.Migrations
{
    /// <inheritdoc />
    public partial class deploy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CarWeeklyAvailabilities_CarId",
                table: "CarWeeklyAvailabilities");

            migrationBuilder.CreateIndex(
                name: "IX_CarWeeklyAvailabilities_CarId",
                table: "CarWeeklyAvailabilities",
                column: "CarId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CarWeeklyAvailabilities_CarId",
                table: "CarWeeklyAvailabilities");

            migrationBuilder.CreateIndex(
                name: "IX_CarWeeklyAvailabilities_CarId",
                table: "CarWeeklyAvailabilities",
                column: "CarId",
                unique: true);
        }
    }
}
