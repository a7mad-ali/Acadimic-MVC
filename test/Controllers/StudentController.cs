using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using test.DAL;
using test.Models;
using test.Models.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using test.Repo;
using test.NewFolder;
using System.Diagnostics;

namespace test.Controllers
{
    public class StudentController : Controller
    {
        //IEntityRepository<Student> StudentRepo = new StudentRepo();
        //IEntityRepository<Department> DepartmentRepo = new DepartmentRepo();
        private readonly IEntityRepository<Department> DepartmentRepo;
        private readonly IEntityRepository<Student> StudentRepo;

        public StudentController(IEntityRepository<Department> _DepartmentRepo, IEntityRepository<Student> _StudentRepo)
        {
            DepartmentRepo = _DepartmentRepo;
            StudentRepo = _StudentRepo;
            Debug.WriteLine($"from student controller : {StudentRepo.GetHashCode()}");

        }


        public IActionResult Index()
        {
            var Model = StudentRepo.GetAll();
            Debug.WriteLine($"from student controller : {StudentRepo.GetHashCode()}");

            return View(Model);
        }
        [HttpGet]
        public IActionResult Create()
        {
            var depts = DepartmentRepo.GetAll();
            CreateStudentVM Model = new CreateStudentVM()
            {
                Student = new Student()
            };
           Model.departments = depts; 
          


            return View(Model);
        }
        [HttpPost]
        public IActionResult Create(CreateStudentVM std)
        {
            if (ModelState.IsValid)
            {
                StudentRepo.Insert(std.Student);
                StudentRepo.Save();
                //db.Students.Add(std.Student);
                //  db.SaveChanges();
                return RedirectToAction("index");

            }
            std.departments= DepartmentRepo.GetAll(); 
            return View(std);
            //return Content("validation error");
           
        }
        public IActionResult Details(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }
            var Model = StudentRepo.Get(id.Value);
            if (Model == null)
            {
                return NotFound();
            }
            return View(Model);

        }
        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }
            var std = StudentRepo.Get(id.Value);
           
            if (std == null)
            {
                return NotFound();
            }
            var depts = DepartmentRepo.GetAll();
            CreateStudentVM Model = new CreateStudentVM() { Student =std };
            Model.departments = depts;
            return View(Model);

        }
        [HttpPost]
        public IActionResult Update(CreateStudentVM std)
        {
            //db.Students.Update(std.Student);
            // db.SaveChanges();
            StudentRepo.Update(std.Student);
            StudentRepo.Save();
            return RedirectToAction("index");
        }

        public IActionResult Delete(int? id)
        {

            if (id == null)
            {
                return BadRequest();
            }
            var Model = StudentRepo.Get(id.Value);
            if (Model == null)
            {
                return NotFound();
            }
            return View(Model);
        }
        [HttpPost]
        public IActionResult Delete(Student std)
        {

            StudentRepo.Delete(std.id);
            StudentRepo.Save();
            return RedirectToAction("index");

        }
    }
}
