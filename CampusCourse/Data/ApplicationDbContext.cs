using CampusCourse.Domain.Models.User;
using Microsoft.EntityFrameworkCore;

namespace CampusCourse.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }

    }
}
