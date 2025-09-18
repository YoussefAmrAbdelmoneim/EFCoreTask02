using EFCoreTask02.models;
using Microsoft.EntityFrameworkCore;

namespace EFCoreTask02
{
    internal class dbContext: DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=ITI ;Trusted_Connection=true; TrustServerCertificate = true");
        }
        public DbSet<StudentModel> Students { get; set; }
        public DbSet<StudentCourse> studentCourses { get; set; }
        public DbSet<DepartmentModel> DepartmentModels { get; set; }
        public DbSet<InstructorModel> instructors  { get; set; }
        public DbSet<TopicModel> topics { get; set; }
        public DbSet<CourseModel> courses { get; set; }
    }
}
