using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CampusCourse.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddNotificationJoinTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Notifications_CampusCourses_CampusCoursesModelId",
                table: "Notifications");

            migrationBuilder.DropIndex(
                name: "IX_Notifications_CampusCoursesModelId",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "CampusCourseId",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "CampusCoursesModelId",
                table: "Notifications");

            migrationBuilder.CreateTable(
                name: "CampusCourseNotifications",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CampusCourseId = table.Column<Guid>(type: "uuid", nullable: false),
                    NotificationId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CampusCourseNotifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CampusCourseNotifications_CampusCourses_CampusCourseId",
                        column: x => x.CampusCourseId,
                        principalTable: "CampusCourses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CampusCourseNotifications_Notifications_NotificationId",
                        column: x => x.NotificationId,
                        principalTable: "Notifications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CampusCourseNotifications_CampusCourseId",
                table: "CampusCourseNotifications",
                column: "CampusCourseId");

            migrationBuilder.CreateIndex(
                name: "IX_CampusCourseNotifications_NotificationId",
                table: "CampusCourseNotifications",
                column: "NotificationId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CampusCourseNotifications");

            migrationBuilder.AddColumn<Guid>(
                name: "CampusCourseId",
                table: "Notifications",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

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
    }
}
