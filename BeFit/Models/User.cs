using Microsoft.AspNetCore.Identity;

namespace BeFit.Models
{
    public class User : IdentityUser
    {
        public string NazwaUzytkownika { get; set; } = string.Empty;
        
    }
}
