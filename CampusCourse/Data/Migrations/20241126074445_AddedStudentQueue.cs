using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CampusCourse.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddedStudentQueue : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CampusCourseStudentsQueue",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CampusCourseId = table.Column<Guid>(type: "uuid", nullable: false),
                    StudentId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CampusCourseStudentsQueue", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CampusCourseStudentsQueue_CampusCourses_CampusCourseId",
                        column: x => x.CampusCourseId,
                        principalTable: "CampusCourses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CampusCourseStudentsQueue_Users_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CampusCourseStudentsQueue_CampusCourseId",
                table: "CampusCourseStudentsQueue",
                column: "CampusCourseId");

            migrationBuilder.CreateIndex(
                name: "IX_CampusCourseStudentsQueue_StudentId",
                table: "CampusCourseStudentsQueue",
                column: "StudentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CampusCourseStudentsQueue");
        }
    }
}
