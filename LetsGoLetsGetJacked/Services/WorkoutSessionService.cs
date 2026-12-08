using LetsGoLetsGetJacked.Data;
using LetsGoLetsGetJacked.Models;
using Microsoft.EntityFrameworkCore;
namespace LetsGoLetsGetJacked.Services
{
    public class WorkoutSessionService
    {
        private readonly ApplicationDbContext context;
        public WorkoutSessionService(ApplicationDbContext context)
        {
            this.context = context;
        }
        public async Task<List<WorkoutSession>> GetUserWorkoutSessionsAsync(string userId)
        {
            return await context.WorkoutSessions
                .Where(ui => ui.UserId == userId)
                .OrderByDescending(d => d.Date)
                .ToListAsync();
        }
        public async Task CreateAsync(WorkoutSession workoutSession, string userId)
        {
            workoutSession.UserId = userId;
            context.WorkoutSessions.Add(workoutSession);
            await context.SaveChangesAsync();
        }
        public async Task<WorkoutSession?> GetWorkoutAsync(int id, string userId)
        {
            return await context.WorkoutSessions
                .Include(s => s.Sets)
                .ThenInclude(e => e.Exercise)
                .FirstOrDefaultAsync(i => i.Id == id && i.UserId == userId);
        }
        public async Task<List<Exercise>> GetAvailableExercisesAsync(string userId)
        {
            return await context.Exercises
                .Where(ui => ui.UserId == null || ui.UserId == userId)
                .OrderBy(n => n.Name)
                .ToListAsync();
        }
        public async Task<bool> IsExerciseAvailableAsync(int exerciseId, string userId)
        {
            return await context.Exercises.AnyAsync(i => i.Id == exerciseId && (i.UserId == null || i.UserId == userId));
        }
        public async Task<bool> AddSetAsync(WorkoutSet workoutSet, string userId)
        {
            var workoutExists = await context.WorkoutSessions.AnyAsync(i => i.Id == workoutSet.WorkoutSessionId && i.UserId == userId);
            if (!workoutExists) return false;
            var exerciseExists = await IsExerciseAvailableAsync(workoutSet.ExerciseId, userId);
            if (!exerciseExists) return false;
            workoutSet.Id = 0;
            context.WorkoutSets.Add(workoutSet);
            await context.SaveChangesAsync();
            return true;
        }
    }
}
