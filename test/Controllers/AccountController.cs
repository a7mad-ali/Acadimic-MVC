using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using test.Models.ViewModels;

namespace test.Controllers
{
    public class AccountController : Controller
    {
        public UserManager<IdentityUser> UserManager;
        public SignInManager<IdentityUser> SignInManager;

        public AccountController(UserManager<IdentityUser> _userManager,SignInManager<IdentityUser> _signInManager)
        {
            UserManager = _userManager;
            SignInManager = _signInManager;


        }
        public IActionResult Register()
        
        {
            return View();

        }
        [HttpPost]
        public async  Task<IActionResult>  Register(RegisterVM model)

        {
            if (ModelState.IsValid)
            {
                var user = new IdentityUser
                {
                    UserName = model.UserName,
                    Email=model.UserName
                };
               var res= await UserManager.CreateAsync(user, model.Password);
                if(res.Succeeded)
                {
                    await UserManager.AddToRoleAsync(user, "Student");
                    return RedirectToAction("login");


                }
                 
                foreach(var i in res.Errors)
                {
                    ModelState.AddModelError("", i.Description);
                }
            }
            return View(model);
            

        }
        public IActionResult LogIn()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult>  LogIn(LogInVM model)
        {
            if (ModelState.IsValid)
            {
               
                var res = await SignInManager.PasswordSignInAsync(model.UserName, model.Password,false,false);
                if (res.Succeeded)
                {
                    
                    return RedirectToAction("index", "home");

                }

                    ModelState.AddModelError("","Invalid UserName or Password");
                
            }
            return View(model);
        }
        public async Task<IActionResult> LogOut()
        {
           await SignInManager.SignOutAsync();
            return RedirectToAction("login");
        }

    }
}
