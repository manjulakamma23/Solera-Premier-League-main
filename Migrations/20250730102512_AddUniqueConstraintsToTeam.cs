using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Solera_Premier_League.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueConstraintsToTeam : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Teams_TeamHeadId",
                table: "Teams");

            migrationBuilder.AlterColumn<string>(
                name: "TeamName",
                table: "Teams",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Teams_TeamHeadId",
                table: "Teams",
                column: "TeamHeadId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Teams_TeamName",
                table: "Teams",
                column: "TeamName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Teams_TeamHeadId",
                table: "Teams");

            migrationBuilder.DropIndex(
                name: "IX_Teams_TeamName",
                table: "Teams");

            migrationBuilder.AlterColumn<string>(
                name: "TeamName",
                table: "Teams",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.CreateIndex(
                name: "IX_Teams_TeamHeadId",
                table: "Teams",
                column: "TeamHeadId");
        }
    }
}
