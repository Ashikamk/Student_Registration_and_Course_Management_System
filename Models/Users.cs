using Microsoft.AspNetCore.Identity;

namespace Scope_India_Projecct.Models
{
    public class Users : IdentityUser
    {
        public string FullName { get; set; }
    }
}
