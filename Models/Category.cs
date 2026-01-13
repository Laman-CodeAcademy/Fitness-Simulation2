using Fitness_Simulation.Models.Common;

namespace Fitness_Simulation.Models
{
    public class Category:BaseEntity
    {
        public string Name { get; set; } = null!;
        public ICollection<Trainer> Trainer { get; set; } = [];
    }
}
