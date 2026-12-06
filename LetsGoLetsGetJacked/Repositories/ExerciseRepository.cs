using LetsGoLetsGetJacked.Models;
using Microsoft.EntityFrameworkCore;
using LetsGoLetsGetJacked.Data;
namespace LetsGoLetsGetJacked.Repositories
{
    public class ExerciseRepository
    {
        private readonly ApplicationDbContext context;
        public ExerciseRepository(ApplicationDbContext context)
        {
            this.context = context;
        }
        public async Task<List<Exercise>> GetAllAsync()
        {
            return await context.Exercises.ToListAsync();
        }
        public async Task<Exercise?> GetByIdAsync(int id)
        {
            return await context.Exercises.FindAsync(id);
        }
        public async Task<List<Exercise>> GetAvailableForUserAsync(string userId)
        {
            return await context.Exercises
                .Where(ui => ui.UserId == null || ui.UserId == userId)
                .ToListAsync();
        }
        public async Task AddAsync(Exercise exercise)
        {
            await context.Exercises.AddAsync(exercise);
        }
        public void Update(Exercise exercise)
        {
            context.Exercises.Update(exercise);
        }
        public void Delete(Exercise exercise)
        {
            context.Exercises.Remove(exercise);
        }
        public async Task SaveChangesAsync()
        {
            await context.SaveChangesAsync();
        }
    }
}
