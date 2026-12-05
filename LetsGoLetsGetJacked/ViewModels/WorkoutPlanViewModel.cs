using System.ComponentModel.DataAnnotations;
namespace LetsGoLetsGetJacked.ViewModels
{
    public class WorkoutPlanViewModel
    {
        public int Id { get; set; }
        [Required]
        [StringLength(50)]
        public string Name { get; set; } = null!;
        [StringLength(200)]
        public string? Description { get; set; }
        public int SelectedExerciseId { get; set; }
        public List<WorkoutPlanExerciseViewModel> Exercises { get; set; } = new();
    }
}
