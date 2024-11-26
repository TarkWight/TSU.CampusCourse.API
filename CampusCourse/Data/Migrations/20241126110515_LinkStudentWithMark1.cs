using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CampusCourse.Data.Migrations
{
    /// <inheritdoc />
    public partial class LinkStudentWithMark1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentCourseMarks_CampusCourseStudents_StudentId",
                table: "StudentCourseMarks");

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

            migrationBuilder.AddForeignKey(
                name: "FK_StudentCourseMarks_Users_StudentId",
                table: "StudentCourseMarks",
                column: "StudentId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentCourseMarks_Users_StudentId",
                table: "StudentCourseMarks");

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

            migrationBuilder.AddForeignKey(
                name: "FK_StudentCourseMarks_CampusCourseStudents_StudentId",
                table: "StudentCourseMarks",
                column: "StudentId",
                principalTable: "CampusCourseStudents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
