using Fitness_Simulation.Models.Common;

namespace Fitness_Simulation.Models
{
    public class Trainer : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public string ImageUrl { get; set; }= string.Empty;
        public string Description { get; set; }= string.Empty;
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
    }
}
