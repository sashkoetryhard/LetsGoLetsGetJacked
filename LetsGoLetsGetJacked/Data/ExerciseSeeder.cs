using LetsGoLetsGetJacked.Models;
namespace LetsGoLetsGetJacked.Data
{
    public class ExerciseSeeder
    {
        private readonly ApplicationDbContext context;
        public ExerciseSeeder(ApplicationDbContext context)
        {
            this.context = context;
        }
        public async Task SeedExercisesAsync()
        {
            var exercises = new List<Exercise>()
            {
                new Exercise
                {
                    Name = "Bench Press",
                    MuscleGroup = "Chest",
                    UserId = null
                },
                new Exercise
                {
                    Name = "Squat",
                    MuscleGroup = "Legs",
                    UserId = null
                },
                new Exercise
                {
                    Name = "Deadlift",
                    MuscleGroup = "Legs",
                    UserId = null
                },
                new Exercise
                {
                    Name = "Bicep Curl",
                    MuscleGroup = "Arms",
                    UserId = null
                },
                new Exercise
                {
                    Name = "Shoulder Press",
                    MuscleGroup = "Shoulders",
                    UserId = null
                },
                new Exercise
                {
                    Name = "Lat Pulldown",
                    MuscleGroup = "Back",
                    UserId = null
                }
            };
            foreach(var exercise in exercises)
            {
                bool exists = context.Exercises.Any(n => n.Name == exercise.Name && n.UserId == null);
                if(!exists)
                {
                    await context.Exercises.AddAsync(exercise);
                }
            }
            await context.SaveChangesAsync();
        }
    }
}
