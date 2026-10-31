using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SideWebsite.Models
{
    /// <inheritdoc />
    public partial class SyncPendingModelChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ScheduledEmails_Status_ScheduledAt",
                table: "ScheduledEmails");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_ScheduledEmails_Status_ScheduledAt",
                table: "ScheduledEmails",
                columns: new[] { "Status", "ScheduledAt" });
        }
    }
}
