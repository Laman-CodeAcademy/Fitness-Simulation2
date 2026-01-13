using Fitness_Simulation.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Fitness_Simulation.Context
{
    public class AppDbContext :DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {

        } 

        public DbSet<Category> Category { get; set; }
        public DbSet<Trainer> Trainer { get; set; }

    }
}
