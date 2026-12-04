using LetsGoLetsGetJacked.Models;
using LetsGoLetsGetJacked.Repositories;
namespace LetsGoLetsGetJacked.Services
{
    public class WorkoutPlanService
    {
        private readonly WorkoutPlanRepository workoutPlanRepository;
        public WorkoutPlanService(WorkoutPlanRepository workoutPlanRepository)
        {
            this.workoutPlanRepository = workoutPlanRepository;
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
    }
}
