using System.ComponentModel.DataAnnotations;

namespace Scope_India_Projecct.Models
{
    public class Login
    {
        [Required(ErrorMessage ="Email is required")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name ="KeepMeLoggedIn")]
        public bool KeepMeLoggedIn { get; set; }

    }
}
