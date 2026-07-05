using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zenith.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedForeignKeyConnections : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bets_Markets_SelectionId",
                table: "Bets");

            migrationBuilder.CreateIndex(
                name: "IX_Bets_MarketId",
                table: "Bets",
                column: "MarketId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bets_Markets_MarketId",
                table: "Bets",
                column: "MarketId",
                principalTable: "Markets",
                principalColumn: "MarketId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bets_Markets_MarketId",
                table: "Bets");

            migrationBuilder.DropIndex(
                name: "IX_Bets_MarketId",
                table: "Bets");

            migrationBuilder.AddForeignKey(
                name: "FK_Bets_Markets_SelectionId",
                table: "Bets",
                column: "SelectionId",
                principalTable: "Markets",
                principalColumn: "MarketId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
