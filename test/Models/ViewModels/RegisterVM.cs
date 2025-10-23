using System.ComponentModel.DataAnnotations;

namespace test.Models.ViewModels
{
    public class RegisterVM
    {
        [Required,EmailAddress]
        public string UserName { get; set; }
        [Required,MaxLength(25),MinLength(5)]
        public string Password { get; set; }
        [Compare("Password",ErrorMessage ="Password doesn't match together")]
        public string ConfirmPassword { get; set; }
    }
}
