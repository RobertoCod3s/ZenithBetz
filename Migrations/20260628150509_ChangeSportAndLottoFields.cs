using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zenith.Migrations
{
    /// <inheritdoc />
    public partial class ChangeSportAndLottoFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Lotto_BetTarget_TargetId",
                table: "Lotto");

            migrationBuilder.DropForeignKey(
                name: "FK_SportEvents_BetTarget_TargetId",
                table: "SportEvents");

            migrationBuilder.RenameColumn(
                name: "TargetId",
                table: "SportEvents",
                newName: "EventId");

            migrationBuilder.RenameIndex(
                name: "IX_SportEvents_TargetId",
                table: "SportEvents",
                newName: "IX_SportEvents_EventId");

            migrationBuilder.RenameColumn(
                name: "TargetId",
                table: "Lotto",
                newName: "EventId");

            migrationBuilder.RenameIndex(
                name: "IX_Lotto_TargetId",
                table: "Lotto",
                newName: "IX_Lotto_EventId");

            migrationBuilder.AddForeignKey(
                name: "FK_Lotto_Events_EventId",
                table: "Lotto",
                column: "EventId",
                principalTable: "Events",
                principalColumn: "EventId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SportEvents_Events_EventId",
                table: "SportEvents",
                column: "EventId",
                principalTable: "Events",
                principalColumn: "EventId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Lotto_Events_EventId",
                table: "Lotto");

            migrationBuilder.DropForeignKey(
                name: "FK_SportEvents_Events_EventId",
                table: "SportEvents");

            migrationBuilder.RenameColumn(
                name: "EventId",
                table: "SportEvents",
                newName: "TargetId");

            migrationBuilder.RenameIndex(
                name: "IX_SportEvents_EventId",
                table: "SportEvents",
                newName: "IX_SportEvents_TargetId");

            migrationBuilder.RenameColumn(
                name: "EventId",
                table: "Lotto",
                newName: "TargetId");

            migrationBuilder.RenameIndex(
                name: "IX_Lotto_EventId",
                table: "Lotto",
                newName: "IX_Lotto_TargetId");

            migrationBuilder.AddForeignKey(
                name: "FK_Lotto_BetTarget_TargetId",
                table: "Lotto",
                column: "TargetId",
                principalTable: "BetTarget",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SportEvents_BetTarget_TargetId",
                table: "SportEvents",
                column: "TargetId",
                principalTable: "BetTarget",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
