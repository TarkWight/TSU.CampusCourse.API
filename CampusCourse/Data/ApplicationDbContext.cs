using CampusCourse.Domain.Models.AuthModels;
using CampusCourse.Domain.Models.BaseModel;
using CampusCourse.Domain.Models.JoinTables;
using Microsoft.EntityFrameworkCore;

namespace CampusCourse.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<CampusCourses> CampusCourses { get; set; }
        public DbSet<Notifications> Notifications { get; set; }
        public DbSet<Group> Groups { get; set; }

        public DbSet<CampusCourseStudents> CampusCourseStudents { get; set; }
        public DbSet<CampusCourseTeachers> CampusCourseTeachers { get; set; }
        public DbSet<CampusCourseNotifications> CampusCourseNotifications { get; set; }
        public DbSet<StudentCourseMarks> StudentCourseMarks { get; set; }
        public DbSet<GroupCourses> GroupCourses { get; set; }
        public DbSet<TokenModel> BlacklistedTokens { get; set; }
    }
}
