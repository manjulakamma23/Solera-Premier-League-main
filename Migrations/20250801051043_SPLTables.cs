//using Microsoft.EntityFrameworkCore.Migrations;

//#nullable disable

//namespace Solera_Premier_League.Migrations
//{
//    /// <inheritdoc />
//    public partial class SPLTables : Migration
//    {
//        /// <inheritdoc />
//        protected override void Up(MigrationBuilder migrationBuilder)
//        {
//            migrationBuilder.DropForeignKey(
//                name: "FK_Players_Teams_TeamId",
//                table: "Players");

//            migrationBuilder.DropForeignKey(
//                name: "FK_Teams_Users_TeamHeadId",
//                table: "Teams");

//            migrationBuilder.AlterColumn<int>(
//                name: "TeamId",
//                table: "Players",
//                type: "int",
//                nullable: false,
//                defaultValue: 0,
//                oldClrType: typeof(int),
//                oldType: "int",
//                oldNullable: true);

//            migrationBuilder.AddForeignKey(
//                name: "FK_Players_Teams_TeamId",
//                table: "Players",
//                column: "TeamId",
//                principalTable: "Teams",
//                principalColumn: "Id",
//                onDelete: ReferentialAction.Cascade);
//        }

//        /// <inheritdoc />
//        protected override void Down(MigrationBuilder migrationBuilder)
//        {
//            migrationBuilder.DropForeignKey(
//                name: "FK_Players_Teams_TeamId",
//                table: "Players");

//            migrationBuilder.AlterColumn<int>(
//                name: "TeamId",
//                table: "Players",
//                type: "int",
//                nullable: true,
//                oldClrType: typeof(int),
//                oldType: "int");

//            migrationBuilder.AddForeignKey(
//                name: "FK_Players_Teams_TeamId",
//                table: "Players",
//                column: "TeamId",
//                principalTable: "Teams",
//                principalColumn: "Id");

//            migrationBuilder.AddForeignKey(
//                name: "FK_Teams_Users_TeamHeadId",
//                table: "Teams",
//                column: "TeamHeadId",
//                principalTable: "Users",
//                principalColumn: "Id",
//                onDelete: ReferentialAction.Cascade);
//        }
//    }
//}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Solera_Premier_League.Migrations
{
    /// <inheritdoc />
    public partial class SPLTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Players_Teams_TeamId",
                table: "Players");

            migrationBuilder.DropForeignKey(
                name: "FK_Teams_Users_TeamHeadId",
                table: "Teams");

            migrationBuilder.AlterColumn<int>(
                name: "TeamId",
                table: "Players",
                type: "int",
                nullable: true, // ✅ allow nulls
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Players_Teams_TeamId",
                table: "Players",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull); // optional

            migrationBuilder.AddForeignKey(
                name: "FK_Teams_Users_TeamHeadId",
                table: "Teams",
                column: "TeamHeadId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Players_Teams_TeamId",
                table: "Players");

            migrationBuilder.DropForeignKey(
                name: "FK_Teams_Users_TeamHeadId",
                table: "Teams");

            migrationBuilder.AlterColumn<int>(
                name: "TeamId",
                table: "Players",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Players_Teams_TeamId",
                table: "Players",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Teams_Users_TeamHeadId",
                table: "Teams",
                column: "TeamHeadId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
