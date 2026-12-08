using LetsGoLetsGetJacked.Models;
using LetsGoLetsGetJacked.Repositories;
namespace LetsGoLetsGetJacked.Services
{
    public class ExerciseService
    {
        private readonly ExerciseRepository exerciseRepository;
        public ExerciseService(ExerciseRepository exerciseRepository)
        {
            this.exerciseRepository = exerciseRepository;
        }
        public async Task<List<Exercise>> GetAllAsync()
        {
            return await exerciseRepository.GetAllAsync();
        }
        public async Task<Exercise?> GetByIdAsync(int id)
        {
            return await exerciseRepository.GetByIdAsync(id);
        }
        public async Task AddAsync(Exercise exercise)
        {
            await exerciseRepository.AddAsync(exercise);
            await exerciseRepository.SaveChangesAsync();
        }
        public async Task UpdateAsync(Exercise exercise)
        {
            exerciseRepository.Update(exercise);
            await exerciseRepository.SaveChangesAsync();
        }
        public async Task DeleteAsync(Exercise exercise)
        {
            exerciseRepository.Delete(exercise);
            await exerciseRepository.SaveChangesAsync();
        }
    }
}
