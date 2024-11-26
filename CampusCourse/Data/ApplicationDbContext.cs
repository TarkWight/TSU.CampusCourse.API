using CampusCourse.Domain.Models.BaseModel;
using CampusCourse.Domain.Models.JoinTables;
using Microsoft.EntityFrameworkCore;

namespace CampusCourse.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<UserModel> Users { get; set; }
        public DbSet<CampusCoursesModel> CampusCourses { get; set; }
        public DbSet<CampusCourseStudents> CampusCourseStudents { get; set; }
        public DbSet<CampusCourseTeachers> CampusCourseTeachers { get; set; }
        public DbSet<StudentCourseMark> StudentCourseMarks { get; set; }
        public DbSet<Notifications> Notifications { get; set; }
        
    }
}
