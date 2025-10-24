using Microsoft.AspNetCore.Identity;

namespace Household.Server.Models
{
    public class ApplicationUser: IdentityUser
    {
        public string? FullName { get; set; }
    }
}
