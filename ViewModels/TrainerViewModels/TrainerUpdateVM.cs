using System.ComponentModel.DataAnnotations;

namespace Fitness_Simulation.ViewModels.TrainerViewModels
{
    public class TrainerUpdateVM
    {
        public int Id { get; set; }
        [Required, MaxLength(100), MinLength(3)]
        public string Name { get; set; } = string.Empty;
        [Required, MaxLength(100), MinLength(3)]
        public string Position { get; set; } = string.Empty;
        public IFormFile? Image { get; set; } = null!;

        [Required, MaxLength(100), MinLength(3)]
        public string Description { get; set; } = string.Empty;
        [Required]
        public int CategoryId { get; set; }
    }
}
