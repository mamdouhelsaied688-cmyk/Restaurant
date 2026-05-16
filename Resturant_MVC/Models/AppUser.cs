using Microsoft.AspNetCore.Identity;

namespace Resturant_MVC.Models
{
    public class AppUser:IdentityUser
    {
        public ICollection<Order> Orders { get; set; }
    }
}