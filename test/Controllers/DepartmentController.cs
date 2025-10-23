using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Diagnostics;
using test.DAL;
using test.Models;
using test.NewFolder;
using test.Repo;
using static test.Repo.DepartmentRepo;

namespace test.Controllers
{
    public class DepartmentController : Controller
    {
        //create object form my dbcontext that calledITIDbContext to can open connection with my database
        //IEntityRepository<Department> DepartmentRepo = new DepartmentRepo();
        private readonly IEntityRepository<Department> DepartmentRepo;
        private readonly DepartmentCourseRepo DepartmentCourseRepo;
        public DepartmentController(IEntityRepository<Department> _DepartmentRepo ,DepartmentCourseRepo _DepartmentCourseRepo)
        {
            DepartmentRepo = _DepartmentRepo;
            DepartmentCourseRepo = _DepartmentCourseRepo;
            Debug.WriteLine($"from Department controller : {DepartmentRepo.GetHashCode()}");
        }

        public IActionResult Index()
        {
            var Model = DepartmentRepo.GetAll();
            Debug.WriteLine($"from Department controller : {DepartmentRepo.GetHashCode()}");

            return View(Model);
        }
        [HttpGet]
        public IActionResult Create()
        {
           
            return View();
        }
        [HttpPost]
        public IActionResult Create(Department dept)
        {
            DepartmentRepo.Insert(dept);
            DepartmentRepo.Save();
           // db.Departments.Add(dept);
           // db.SaveChanges();
            return RedirectToAction("index") ;
        }
        public IActionResult Details(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }
            var Model = DepartmentRepo.Get(id.Value);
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
            var Model = DepartmentRepo.Get(id.Value);
            if (Model == null)
            {
                return NotFound();
            }
            return View(Model);

        }
        [HttpPost]
        public IActionResult Update(Department dept)
        {
            //db.Departments.Update(dept);
            //db.SaveChanges();

            DepartmentRepo.Update(dept);
            DepartmentRepo.Save();
            return RedirectToAction("index");
        }

        public IActionResult Delete(int? id)
        {

            if (id == null)
            {
                return BadRequest();
            }
            var Model =DepartmentRepo.Get(id.Value);
            if (Model == null)
            {
                return NotFound();
            }
            return View(Model);
        }
        [HttpPost]
        public IActionResult Delete(Department dept)
        {
            DepartmentRepo.Delete(dept.DepId);
            DepartmentRepo.Save();
            //db.Departments.Remove(dept);
            //db.SaveChanges();
            return RedirectToAction("index");
           
        }

        public IActionResult EditCourse(int id )
        {
            var model = DepartmentCourseRepo.GetDepartmentCourse(id);
            return View(model);


        }




    }
}
