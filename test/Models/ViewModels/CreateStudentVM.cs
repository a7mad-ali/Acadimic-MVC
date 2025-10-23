using Microsoft.AspNetCore.Mvc.Rendering;

namespace test.Models.ViewModels
{
    public class CreateStudentVM
    {
        public Student Student { get; set; }
        public List<Department> departments { get; set; }
    }
}
