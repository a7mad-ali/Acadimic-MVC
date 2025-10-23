using Microsoft.EntityFrameworkCore;
using ModelLayer;
using test.Models;
namespace test.DAL
{
    public class ITIDbContext : DbContext
    {
       public DbSet<Department> Departments { get; set; }
       public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public ITIDbContext() { }
        public ITIDbContext(DbContextOptions<ITIDbContext> options) : base(options)
        {

        }
        
        
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer("Data Source=.\\SQLEXPRESS;Initial Catalog=ITIDb;Integrated Security=True;Trust Server Certificate=True");
            
        //}
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Course>(c =>
            c.HasData(
                new Course { CourseId = 100, CourseName = "C#", CourseHours = 40 },
                new Course { CourseId = 200, CourseName = "Network+", CourseHours = 30 },
                new Course { CourseId = 300, CourseName = "ASP.NET", CourseHours = 20 } 
                )
            );
            modelBuilder.Entity<Department>(d =>
            d.HasData(
                new Department { DepId = 100, DepName = ".net",capacity=40 },
                new Department { DepId = 200, DepName = ".Open Source",capacity=30 },
                new Department { DepId = 300, DepName = "Cyber Security",capacity=20 }
                )
            ); 
            
        }
        
    }
}
