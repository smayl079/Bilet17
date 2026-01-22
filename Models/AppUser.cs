using Microsoft.AspNetCore.Identity;

namespace Bilet17.Models
{
    public class AppUser : IdentityUser
    {
        public string Name { get; set; }
        public string Surname { get; set; }
    }
}
