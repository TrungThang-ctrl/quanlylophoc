using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace quanlylophoc.Migrations
{
    /// <inheritdoc />
    public partial class tableSubjectClass : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TargetClassId",
                table: "SubjectClasses",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TargetClassId",
                table: "SubjectClasses");
        }
    }
}
