using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ticket_Management_System.Migrations
{
    /// <inheritdoc />
    public partial class TableUpdationTickets : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TicketComments_Users_UserId",
                table: "TicketComments");

            migrationBuilder.DropForeignKey(
                name: "FK_TicketStatusLogs_Users_ChangedUserId",
                table: "TicketStatusLogs");

            migrationBuilder.DropIndex(
                name: "IX_TicketStatusLogs_ChangedUserId",
                table: "TicketStatusLogs");

            migrationBuilder.DropColumn(
                name: "ChangedUserId",
                table: "TicketStatusLogs");

            migrationBuilder.RenameColumn(
                name: "Old_Status",
                table: "TicketStatusLogs",
                newName: "OldStatus");

            migrationBuilder.RenameColumn(
                name: "New_Status",
                table: "TicketStatusLogs",
                newName: "NewStatus");

            migrationBuilder.CreateIndex(
                name: "IX_TicketStatusLogs_ChangedBy",
                table: "TicketStatusLogs",
                column: "ChangedBy");

            migrationBuilder.AddForeignKey(
                name: "FK_TicketComments_Users_UserId",
                table: "TicketComments",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TicketStatusLogs_Users_ChangedBy",
                table: "TicketStatusLogs",
                column: "ChangedBy",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TicketComments_Users_UserId",
                table: "TicketComments");

            migrationBuilder.DropForeignKey(
                name: "FK_TicketStatusLogs_Users_ChangedBy",
                table: "TicketStatusLogs");

            migrationBuilder.DropIndex(
                name: "IX_TicketStatusLogs_ChangedBy",
                table: "TicketStatusLogs");

            migrationBuilder.RenameColumn(
                name: "OldStatus",
                table: "TicketStatusLogs",
                newName: "Old_Status");

            migrationBuilder.RenameColumn(
                name: "NewStatus",
                table: "TicketStatusLogs",
                newName: "New_Status");

            migrationBuilder.AddColumn<int>(
                name: "ChangedUserId",
                table: "TicketStatusLogs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_TicketStatusLogs_ChangedUserId",
                table: "TicketStatusLogs",
                column: "ChangedUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_TicketComments_Users_UserId",
                table: "TicketComments",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TicketStatusLogs_Users_ChangedUserId",
                table: "TicketStatusLogs",
                column: "ChangedUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
