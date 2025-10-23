using Microsoft.AspNetCore.Mvc;
using test.Models;

namespace test.Controllers
{
    public class DisplayController : Controller
    {
        public ViewResult Show()
        {
            return View();
        }
        public ViewResult Details()
        {
            List<Student> std = new List<Student>()
            {
                 new Student(){ id = 1, name = "ahmed", age = 25 },
                 new Student(){ id = 2, name = "ali", age = 55 },
                 new Student(){ id = 3, name = "abdullah", age = 88 },
                 new Student(){ id = 4, name = "waed", age = 24 },
            };
            Department dpt = new Department() { DepId = 1, DepName = ".net" };
            int x = 30;
            string fname = "aliiiiiiiiiii";
            
            ViewData["name"] = fname;
            ViewData["x"] = x;
            DeptStudent stdDept = new DeptStudent()
            {
                std1 = std,
                dept1 = dpt

            };

            return View(stdDept);
        }

    }
}
