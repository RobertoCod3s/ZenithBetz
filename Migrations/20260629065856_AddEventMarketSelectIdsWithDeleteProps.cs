using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zenith.Migrations
{
    /// <inheritdoc />
    public partial class AddEventMarketSelectIdsWithDeleteProps : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bets_Selection_SelectionId",
                table: "Bets");

            migrationBuilder.AddColumn<int>(
                name: "EventId",
                table: "Bets",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MarketId",
                table: "Bets",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Bets_EventId",
                table: "Bets",
                column: "EventId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bets_Events_EventId",
                table: "Bets",
                column: "EventId",
                principalTable: "Events",
                principalColumn: "EventId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Bets_Markets_SelectionId",
                table: "Bets",
                column: "SelectionId",
                principalTable: "Markets",
                principalColumn: "MarketId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Bets_Selection_SelectionId",
                table: "Bets",
                column: "SelectionId",
                principalTable: "Selection",
                principalColumn: "SelectionId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bets_Events_EventId",
                table: "Bets");

            migrationBuilder.DropForeignKey(
                name: "FK_Bets_Markets_SelectionId",
                table: "Bets");

            migrationBuilder.DropForeignKey(
                name: "FK_Bets_Selection_SelectionId",
                table: "Bets");

            migrationBuilder.DropIndex(
                name: "IX_Bets_EventId",
                table: "Bets");

            migrationBuilder.DropColumn(
                name: "EventId",
                table: "Bets");

            migrationBuilder.DropColumn(
                name: "MarketId",
                table: "Bets");

            migrationBuilder.AddForeignKey(
                name: "FK_Bets_Selection_SelectionId",
                table: "Bets",
                column: "SelectionId",
                principalTable: "Selection",
                principalColumn: "SelectionId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
