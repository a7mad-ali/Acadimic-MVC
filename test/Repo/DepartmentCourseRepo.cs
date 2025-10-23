using Microsoft.EntityFrameworkCore;
using test.DAL;
using test.Models.ViewModels;

namespace test.Repo
{
    public class DepartmentCourseRepo
    {
        ITIDbContext dbContext;
        public DepartmentCourseRepo(ITIDbContext _dbContext)
        {
            dbContext = _dbContext;
        }
        public DepartmentCourseVM GetDepartmentCourse(int id)
        {
            DepartmentCourseVM Model = new DepartmentCourseVM();
            Model.Department= dbContext.Departments.Include(d=>d.courses).FirstOrDefault(d => d.DepId == id);
            var allCourses = dbContext.Courses.ToList();
            Model.CoursesNotInDepartment = allCourses.Except(Model.CoursesInDepartment).ToList();
            return Model;

        }

    }
}
