using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMSApp.API.DAL.Entities
{
    // ASP.NET Core Identity-nin IdentityUser-indən genişlənir.
    // Bu sayədə Id, Email, PasswordHash, UserName kimi sahələr artıq daxildir.
    public class ApplicationUser : IdentityUser
    {
        public string Name { get; set; } = string.Empty;

        // Navigation property
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
