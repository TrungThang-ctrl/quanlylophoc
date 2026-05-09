using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace quanlylophoc.Migrations
{
    /// <inheritdoc />
    public partial class AddUsernameToStudent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Username",
                table: "Students",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Username",
                table: "Students");
        }
    }
}
