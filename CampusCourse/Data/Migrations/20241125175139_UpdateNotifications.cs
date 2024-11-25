using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CampusCourse.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateNotifications : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Notifications_CampusCourses_CampusCourseId",
                table: "Notifications");

            migrationBuilder.DropIndex(
                name: "IX_Notifications_CampusCourseId",
                table: "Notifications");

            migrationBuilder.AddColumn<Guid>(
                name: "CampusCoursesModelId",
                table: "Notifications",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_CampusCoursesModelId",
                table: "Notifications",
                column: "CampusCoursesModelId");

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_CampusCourses_CampusCoursesModelId",
                table: "Notifications",
                column: "CampusCoursesModelId",
                principalTable: "CampusCourses",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Notifications_CampusCourses_CampusCoursesModelId",
                table: "Notifications");

            migrationBuilder.DropIndex(
                name: "IX_Notifications_CampusCoursesModelId",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "CampusCoursesModelId",
                table: "Notifications");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_CampusCourseId",
                table: "Notifications",
                column: "CampusCourseId");

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_CampusCourses_CampusCourseId",
                table: "Notifications",
                column: "CampusCourseId",
                principalTable: "CampusCourses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
