using Microsoft.AspNetCore.Identity;

namespace ZavrsniRad.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? IdentifikatorPoslovnice { get; set; }
    }
}