using Microsoft.AspNetCore.Mvc;

namespace test.Controllers
{
    public class TestConttoller : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
