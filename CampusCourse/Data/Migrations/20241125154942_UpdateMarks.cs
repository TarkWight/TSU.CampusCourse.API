using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CampusCourse.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateMarks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentCourseMark_CampusCourses_CampusCourseId",
                table: "StudentCourseMarks");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentCourseMark_Users_StudentId",
                table: "StudentCourseMarks");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StudentCourseMark",
                table: "StudentCourseMarks");

            migrationBuilder.RenameTable(
                name: "StudentCourseMarks",
                newName: "StudentCourseMarks");

            migrationBuilder.RenameIndex(
                name: "IX_StudentCourseMark_StudentId",
                table: "StudentCourseMarks",
                newName: "IX_StudentCourseMarks_StudentId");

            migrationBuilder.RenameIndex(
                name: "IX_StudentCourseMark_CampusCourseId",
                table: "StudentCourseMarks",
                newName: "IX_StudentCourseMarks_CampusCourseId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_StudentCourseMarks",
                table: "StudentCourseMarks",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentCourseMarks_CampusCourseStudents_StudentId",
                table: "StudentCourseMarks",
                column: "StudentId",
                principalTable: "CampusCourseStudents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentCourseMarks_CampusCourses_CampusCourseId",
                table: "StudentCourseMarks",
                column: "CampusCourseId",
                principalTable: "CampusCourses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentCourseMarks_CampusCourseStudents_StudentId",
                table: "StudentCourseMarks");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentCourseMarks_CampusCourses_CampusCourseId",
                table: "StudentCourseMarks");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StudentCourseMarks",
                table: "StudentCourseMarks");

            migrationBuilder.RenameTable(
                name: "StudentCourseMarks",
                newName: "StudentCourseMarks");

            migrationBuilder.RenameIndex(
                name: "IX_StudentCourseMarks_StudentId",
                table: "StudentCourseMarks",
                newName: "IX_StudentCourseMark_StudentId");

            migrationBuilder.RenameIndex(
                name: "IX_StudentCourseMarks_CampusCourseId",
                table: "StudentCourseMarks",
                newName: "IX_StudentCourseMark_CampusCourseId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_StudentCourseMark",
                table: "StudentCourseMarks",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentCourseMark_CampusCourses_CampusCourseId",
                table: "StudentCourseMarks",
                column: "CampusCourseId",
                principalTable: "CampusCourses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentCourseMark_Users_StudentId",
                table: "StudentCourseMarks",
                column: "StudentId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
