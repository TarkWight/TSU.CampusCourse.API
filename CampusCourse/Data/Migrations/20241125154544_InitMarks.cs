using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CampusCourse.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitMarks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "StudentCourseMarks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CampusCourseId = table.Column<Guid>(type: "uuid", nullable: false),
                    StudentId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    MidtermResult = table.Column<int>(type: "integer", nullable: false),
                    FinalResult = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentCourseMark", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentCourseMark_CampusCourses_CampusCourseId",
                        column: x => x.CampusCourseId,
                        principalTable: "CampusCourses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudentCourseMark_Users_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StudentCourseMark_CampusCourseId",
                table: "StudentCourseMarks",
                column: "CampusCourseId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentCourseMark_StudentId",
                table: "StudentCourseMarks",
                column: "StudentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StudentCourseMarks");
        }
    }
}
