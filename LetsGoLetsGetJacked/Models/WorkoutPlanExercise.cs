namespace LetsGoLetsGetJacked.Models
{
    public class WorkoutPlanExercise
    {
        public int Id { get; set; }
        public int WorkoutPlanId { get; set; }
        public WorkoutPlan WorkoutPlan { get; set; } = null!;
        public int ExerciseId { get; set; }
        public Exercise Exercise { get; set; } = null!;
        public int Order { get; set; }
    }
}
