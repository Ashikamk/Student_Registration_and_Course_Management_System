using System.ComponentModel.DataAnnotations;

namespace Scope_India_Projecct.Models
{
    public class VerifyEmail
    {
        [Required(ErrorMessage ="Email is required")]
        [EmailAddress]

        public string Email { get; set; }
    }
}
