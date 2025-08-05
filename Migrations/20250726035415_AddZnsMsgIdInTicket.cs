using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OmiZns.Migrations
{
    /// <inheritdoc />
    public partial class AddZnsMsgIdInTicket : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ZnsMessageId",
                table: "Tickets",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ZnsMessageId",
                table: "Tickets");
        }
    }
}
