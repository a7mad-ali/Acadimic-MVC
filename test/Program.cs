using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using test.DAL;
using test.Models;
using test.NewFolder;
using test.Repo;

namespace test
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddScoped<IEntityRepository<Department>, DepartmentRepo>();
            builder.Services.AddScoped<IEntityRepository<Student>, StudentRepo>();
            builder.Services.AddScoped<DepartmentCourseRepo>();
            builder.Services.AddDbContext<ITIDbContext>(op=>op.UseSqlServer(builder.Configuration.GetConnectionString("connectionString1")));
            builder.Services.AddDbContext<AuthITIDbContext>(op=>op.UseSqlServer(builder.Configuration.GetConnectionString("connectionString2")));
            builder.Services.AddIdentity<IdentityUser, IdentityRole>(s =>
            {
                s.Password.RequiredLength = 5;
                s.Password.RequireUppercase = true;
                s.Password.RequireLowercase = true;
                s.Password.RequireNonAlphanumeric = false;
                s.Password.RequireDigit = true;



            })
            
                .AddEntityFrameworkStores<AuthITIDbContext>();
                


            var app = builder.Build();
            



            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
