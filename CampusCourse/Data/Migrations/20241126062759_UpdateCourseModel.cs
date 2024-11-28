using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CampusCourse.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCourseModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "CampusCourses",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "StudentsEnrolledCount",
                table: "CampusCourses",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "StudentsInQueueCount",
                table: "CampusCourses",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "CampusCourses");

            migrationBuilder.DropColumn(
                name: "StudentsEnrolledCount",
                table: "CampusCourses");

            migrationBuilder.DropColumn(
                name: "StudentsInQueueCount",
                table: "CampusCourses");
        }
    }
}
