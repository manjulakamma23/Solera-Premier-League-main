using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Solera_Premier_League.Migrations
{
    /// <inheritdoc />
    public partial class update : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Teams_TeamHeadId",
                table: "Teams");

            migrationBuilder.AlterColumn<int>(
                name: "TeamHeadId",
                table: "Teams",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_Teams_TeamHeadId",
                table: "Teams",
                column: "TeamHeadId",
                unique: true,
                filter: "[TeamHeadId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Teams_TeamHeadId",
                table: "Teams");

            migrationBuilder.AlterColumn<int>(
                name: "TeamHeadId",
                table: "Teams",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Teams_TeamHeadId",
                table: "Teams",
                column: "TeamHeadId",
                unique: true);
        }
    }
}
