using LetsGoLetsGetJacked.Models;
using Microsoft.EntityFrameworkCore;
using LetsGoLetsGetJacked.Data;
namespace LetsGoLetsGetJacked.Repositories
{
    public class WorkoutPlanRepository
    {
        private readonly ApplicationDbContext context;
        public WorkoutPlanRepository(ApplicationDbContext context)
        {
            this.context = context;
        }
        public async Task<List<WorkoutPlan>> GetByUserIdAsync(string userId)
        {
            return await context.WorkoutPlans
                .Where(wp => wp.UserId == userId)
                .ToListAsync();
        }
        public async Task<WorkoutPlan?> GetByIdAsync(int id, string userId)
        {
            return await context.WorkoutPlans.FirstOrDefaultAsync(wp => wp.Id == id && wp.UserId == userId);
        }
        public async Task<List<WorkoutPlanExercise>> GetPlanExercisesAsync(int workoutPlanId, string userId)
        {
            return await context.WorkoutPlanExercises
                .Where(wpe => wpe.WorkoutPlanId == workoutPlanId && wpe.WorkoutPlan.UserId == userId)
                .Include(wpe => wpe.Exercise)
                .OrderBy(wpe => wpe.Order)
                .ToListAsync();
        }
        public async Task<WorkoutPlanExercise?> GetPlanExerciseAsync(int planId, int exerciseId, string userId)
        {
            return await context.WorkoutPlanExercises
                .FirstOrDefaultAsync(wpe => wpe.WorkoutPlanId == planId && wpe.ExerciseId == exerciseId && wpe.WorkoutPlan.UserId == userId);
        }
        public async Task AddPlanExerciseAsync(WorkoutPlanExercise workoutPlanExercise)
        {
            await context.WorkoutPlanExercises.AddAsync(workoutPlanExercise);
        }
        public async Task AddAsync(WorkoutPlan workoutPlan)
        {
            await context.WorkoutPlans.AddAsync(workoutPlan);
        }
        public void Update(WorkoutPlan workoutPlan)
        {
            context.WorkoutPlans.Update(workoutPlan);
        }
        public void Delete(WorkoutPlan workoutPlan)
        {
            context.WorkoutPlans.Remove(workoutPlan);
        }
        public void DeletePlanExercise(WorkoutPlanExercise workoutPlanExercise)
        {
            context.WorkoutPlanExercises.Remove(workoutPlanExercise);
        }
        public async Task SaveChangesAsync()
        {
            await context.SaveChangesAsync();
        }
    }
}
