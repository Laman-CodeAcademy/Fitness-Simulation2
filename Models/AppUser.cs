using Microsoft.AspNetCore.Identity;

namespace Fitness_Simulation.Models
{
    public class AppUser :IdentityUser
    {
        public string FullName { get; set; } = null!;
    }
}
