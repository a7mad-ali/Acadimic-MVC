using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;


namespace test.DAL
{
    public class AuthITIDbContext : IdentityDbContext
    {
        public AuthITIDbContext(DbContextOptions<AuthITIDbContext> options) : base(options) { }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            var adminId = Guid.NewGuid().ToString();
            var studentId = Guid.NewGuid().ToString();
            var instructorId = Guid.NewGuid().ToString();
           var userId = Guid.NewGuid().ToString();
            var roles = new List<IdentityRole>
            { 
                new IdentityRole {  Id =adminId,Name="Admin",NormalizedName="ADMIN"},
                new IdentityRole {  Id =studentId,Name="Student",NormalizedName="Student".ToUpper()},
                new IdentityRole {  Id =instructorId,Name="Instructor",NormalizedName="INSTRUCTOR"}
            };

            var user = new IdentityUser
            {
                Id = userId,
                UserName = "admin@iti.gov",
                NormalizedUserName = "admin@iti.gov".ToUpper(),
                Email = "admin@iti.gov",
                NormalizedEmail = "admin@iti.gov".ToUpper()
            };
            user.PasswordHash = new PasswordHasher<IdentityUser>().HashPassword(user,"Admin@123");
            builder.Entity<IdentityRole>(i => i.HasData(roles));
            builder.Entity<IdentityUser>(i => i.HasData(user));


            builder.Entity<IdentityUserRole<string>>(ur =>
            {
                ur.HasData(new IdentityUserRole<string> { RoleId=adminId,UserId=userId});
            }
            );
            base.OnModelCreating(builder);
        }
    }
}
