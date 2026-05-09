using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace quanlylophoc.Migrations
{
    public partial class AddGradeColumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Thêm cột điểm thi
            migrationBuilder.AddColumn<double>(
                name: "ExamScore",
                table: "Grades",
                type: "float",
                nullable: true);

            // 2. Thêm cột điểm quá trình
            migrationBuilder.AddColumn<double>(
                name: "ProgressScore",
                table: "Grades",
                type: "float",
                nullable: true);

            // 3. Thêm cột SubjectClassId (Để nullable: true để tránh lỗi dữ liệu cũ)
            migrationBuilder.AddColumn<int>(
                name: "SubjectClassId",
                table: "Grades",
                type: "int",
                nullable: true);

            // 4. Tạo Index
            migrationBuilder.CreateIndex(
                name: "IX_Grades_SubjectClassId",
                table: "Grades",
                column: "SubjectClassId");

            // 5. Thêm Foreign Key với ReferentialAction.NoAction (SỬA LỖI CYCLES)
            migrationBuilder.AddForeignKey(
                name: "FK_Grades_SubjectClasses_SubjectClassId",
                table: "Grades",
                column: "SubjectClassId",
                principalTable: "SubjectClasses",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction); // Thay đổi từ Cascade sang NoAction
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Grades_SubjectClasses_SubjectClassId",
                table: "Grades");

            migrationBuilder.DropIndex(
                name: "IX_Grades_SubjectClassId",
                table: "Grades");

            migrationBuilder.DropColumn(
                name: "ExamScore",
                table: "Grades");

            migrationBuilder.DropColumn(
                name: "ProgressScore",
                table: "Grades");

            migrationBuilder.DropColumn(
                name: "SubjectClassId",
                table: "Grades");
        }
    }
}