using Microsoft.EntityFrameworkCore;
using Scope_India_Projecct.Models;
using Scope_India_Projecct.Models;

namespace Scope_India_Projecct.Data
{
    public class MVCDbContext : DbContext
    {
        public MVCDbContext(DbContextOptions<MVCDbContext> options) : base(options) { }

        public DbSet<Student> RegistrationTable { get; set; }
        public DbSet<ChangePassword> ChangePasswordTable { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<StudentCourse> StudentCourses { get; set; }
    }
}
