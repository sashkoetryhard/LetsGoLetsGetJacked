using LetsGoLetsGetJacked.Models;
using LetsGoLetsGetJacked.Repositories;
namespace LetsGoLetsGetJacked.Services
{
    public class WorkoutPlanService
    {
        private readonly WorkoutPlanRepository workoutPlanRepository;
        private readonly ExerciseRepository exerciseRepository;
        public WorkoutPlanService(WorkoutPlanRepository workoutPlanRepository, ExerciseRepository exerciseRepository)
        {
            this.workoutPlanRepository = workoutPlanRepository;
            this.exerciseRepository = exerciseRepository;
        }
        public async Task<List<WorkoutPlan>> GetUserPlansAsync(string userId)
        {
            return await workoutPlanRepository.GetByUserIdAsync(userId);
        }
        public async Task<WorkoutPlan?> GetPlanAsync(int id, string userId)
        {
            return await workoutPlanRepository.GetByIdAsync(id, userId);
        }
        public async Task CreatePlanAsync(WorkoutPlan workoutPlan)
        {
            await workoutPlanRepository.AddAsync(workoutPlan);
            await workoutPlanRepository.SaveChangesAsync();
        }
        public async Task DeletePlanAsync(int id, string userId)
        {
            var workoutPlan = await workoutPlanRepository.GetByIdAsync(id, userId);
            if (workoutPlan == null) return;
            workoutPlanRepository.Delete(workoutPlan);
            await workoutPlanRepository.SaveChangesAsync();
        }
        public async Task<List<WorkoutPlanExercise>> GetPlanExercisesAsync(int planId, string userId)
        {
            return await workoutPlanRepository.GetPlanExercisesAsync(planId, userId);
        }
        public async Task<bool> AddExerciseToPlanAsync(int planId, int exerciseId, string userId)
        {
            var plan = await workoutPlanRepository.GetByIdAsync(planId, userId);
            if(plan == null) return false;
            var exercise = await exerciseRepository.GetByIdAsync(exerciseId);
            if (exercise == null || (exercise.UserId != null && exercise.UserId != userId)) return false;
            var existingExercises = await workoutPlanRepository.GetPlanExercisesAsync(planId, userId);
            var workoutPlanExercise = new WorkoutPlanExercise
            {
                WorkoutPlanId = planId,
                ExerciseId = exerciseId,
                Order = existingExercises.Count + 1
            };
            await workoutPlanRepository.AddPlanExerciseAsync(workoutPlanExercise);
            await workoutPlanRepository.SaveChangesAsync();
            return true;
        }
        public async Task<List<Exercise>> GetAvailableExercisesAsync(string userId)
        {
            return await exerciseRepository.GetAvailableForUserAsync(userId);
        }
        public async Task<bool> RemoveExerciseFromPlanAsync(int planId, int exerciseId, string userId)
        {
            var workoutPlanExercise = await workoutPlanRepository.GetPlanExerciseAsync(planId, exerciseId, userId);
            if (workoutPlanExercise == null) return false;
            workoutPlanRepository.DeletePlanExercise(workoutPlanExercise);
            await workoutPlanRepository.SaveChangesAsync();
            return true;
        }
    }
}
