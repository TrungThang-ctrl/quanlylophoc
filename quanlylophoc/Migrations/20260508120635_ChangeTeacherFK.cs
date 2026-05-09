using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace quanlylophoc.Migrations
{
    /// <inheritdoc />
    public partial class ChangeTeacherFK : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SubjectClasses_Users_TeacherId",
                table: "SubjectClasses");

            migrationBuilder.AddForeignKey(
                name: "FK_SubjectClasses_Teachers_TeacherId",
                table: "SubjectClasses",
                column: "TeacherId",
                principalTable: "Teachers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SubjectClasses_Teachers_TeacherId",
                table: "SubjectClasses");

            migrationBuilder.AddForeignKey(
                name: "FK_SubjectClasses_Users_TeacherId",
                table: "SubjectClasses",
                column: "TeacherId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
