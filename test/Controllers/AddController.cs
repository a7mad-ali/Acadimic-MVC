using Microsoft.AspNetCore.Mvc;

namespace test.Controllers
{
    public class AddController : Controller
    {
        public int Add()
        {
            return 10;
        }
        public int Add1(/*[FromQuery]*/ int x ,int y)

        {
            //int x = int.Parse(Request.Query["x"]);       // if requests method is get
            //int y = int.Parse(Request.Query["y"]);       // if requests method is get

            //int x = int.Parse(Request.Form["x"]);    // if requests method is post
            //int y = int.Parse(Request.Form["y"]);    // if requests method is post


            return x + y;
        }
        public IActionResult Index(int i)
        {
            

            if (i == 0)
                return NotFound();
            if (i == 1)
                return new ContentResult
                {
                    Content = $"hello from <h1>index</h1> controller where {i}",

                    ContentType = "text/html"
                };


            if (i == 2)
                return Redirect("http://www.google.com");
            if (i == 3)
                return RedirectPermanent("http://www.facebook.com");
            if (i == 4)
                return File("~/Files/names.txt","text/plain","Ahmed Ali.txt");
           

            return View();

            //if (i==0)
            //{
            //    return NotFound;
            //}
            //if (i == 0)
            //{
            //    return 10;
            //}
            //return View();

        }
    }
}
