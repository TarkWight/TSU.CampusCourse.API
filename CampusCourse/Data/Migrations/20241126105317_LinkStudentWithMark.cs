using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CampusCourse.Data.Migrations
{
    /// <inheritdoc />
    public partial class LinkStudentWithMark : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_StudentCourseMarks_StudentId",
                table: "StudentCourseMarks");

            migrationBuilder.AddColumn<Guid>(
                name: "StudentMarkId",
                table: "CampusCourseStudents",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_StudentCourseMarks_StudentId",
                table: "StudentCourseMarks",
                column: "StudentId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_StudentCourseMarks_StudentId",
                table: "StudentCourseMarks");

            migrationBuilder.DropColumn(
                name: "StudentMarkId",
                table: "CampusCourseStudents");

            migrationBuilder.CreateIndex(
                name: "IX_StudentCourseMarks_StudentId",
                table: "StudentCourseMarks",
                column: "StudentId");
        }
    }
}
