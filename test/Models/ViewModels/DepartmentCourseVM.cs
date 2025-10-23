using ModelLayer;

namespace test.Models.ViewModels
{
    public class DepartmentCourseVM
    {
        public Department Department { get; set; }
        public List<Course> CoursesInDepartment { get; set; } = new List<Course>();
        public List<Course> CoursesNotInDepartment { get; set; } = new List<Course>();
    }
}
