using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zenith.Migrations
{
    /// <inheritdoc />
    public partial class RemoveTargetIdField : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bets_BetTarget_TargetId",
                table: "Bets");

            migrationBuilder.DropTable(
                name: "BetTarget");

            migrationBuilder.DropIndex(
                name: "IX_Bets_TargetId",
                table: "Bets");

            migrationBuilder.DropColumn(
                name: "TargetId",
                table: "Bets");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TargetId",
                table: "Bets",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "BetTarget",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Type = table.Column<int>(type: "int", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BetTarget", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bets_TargetId",
                table: "Bets",
                column: "TargetId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bets_BetTarget_TargetId",
                table: "Bets",
                column: "TargetId",
                principalTable: "BetTarget",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
