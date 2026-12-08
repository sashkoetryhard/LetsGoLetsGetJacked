using LetsGoLetsGetJacked.Models;
using LetsGoLetsGetJacked.Services;
using LetsGoLetsGetJacked.Data;
using LetsGoLetsGetJacked.Repositories;
using Microsoft.EntityFrameworkCore;
namespace LetsGoLetsGetJacked.Tests
{
    public class UnitTest1
    {
        private ApplicationDbContext GetDatabase()
        {
            var optiond = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new ApplicationDbContext(optiond);
        }
        [Fact]
        public async Task GetUserPlansAsync_ReturnsOnlyUserPlans()
        {
            using var context = GetDatabase();
            context.WorkoutPlans.AddRange(
                new WorkoutPlan { Name = "Push day", UserId = "user1" },
                new WorkoutPlan { Name = "Pull day", UserId = "user1" },
                new WorkoutPlan { Name = "Leg day", UserId = "user2" }
            );
            await context.SaveChangesAsync();
            var repository = new WorkoutPlanRepository(context);
            var exerciseRepository = new ExerciseRepository(context);
            var service = new WorkoutPlanService(repository, exerciseRepository);
            var result = await service.GetUserPlansAsync("user1");
            Assert.Equal(2, result.Count);
            Assert.All(result, plan => Assert.Equal("user1", plan.UserId));
        }
        [Fact]
        public async Task GetPlanAsync_ReturnsNullForAnotherUser()
        {
            using var context = GetDatabase();
            context.WorkoutPlans.Add(new WorkoutPlan
            {
                Name = "Push day",
                UserId = "user1"
            });
            await context.SaveChangesAsync();
            var repository = new WorkoutPlanRepository(context);
            var exerciseRepository = new ExerciseRepository(context);
            var service = new WorkoutPlanService(repository, exerciseRepository);
            var result = await service.GetPlanAsync(1, "user2");
            Assert.Null(result);
        }
        [Fact]
        public async Task AddExerciseToPlanAsync_RejectsAnotherUsersExercise()
        {
            using var context = GetDatabase();
            context.WorkoutPlans.Add(new WorkoutPlan
            {
                Name = "Push day",
                UserId = "user1"
            });
            context.Exercises.Add(new Exercise
            {
                Name = "Private Exercise",
                MuscleGroup = "Chest",
                UserId = "user2"
            });
            await context.SaveChangesAsync();
            var repository = new WorkoutPlanRepository(context);
            var exerciseRepository = new ExerciseRepository(context);
            var service = new WorkoutPlanService(repository, exerciseRepository);
            var result = await service.AddExerciseToPlanAsync(1, 1, "user1");
            Assert.False(result);
            Assert.Empty(context.WorkoutPlanExercises);
        }
        [Fact]
        public async Task AddExerciseToPlanAsync_AllowSharedExercise()
        {
            using var context = GetDatabase();
            context.WorkoutPlans.Add(new WorkoutPlan
            {
                Name = "Push day",
                UserId = "user1"
            });
            context.Exercises.Add(new Exercise 
            {
                Name = "Bench press",
                MuscleGroup = "Chest",
                UserId = null
            });
            await context.SaveChangesAsync();
            var repository = new WorkoutPlanRepository(context);
            var exerciseRepository = new ExerciseRepository(context);
            var service = new WorkoutPlanService(repository, exerciseRepository);
            var result = await service.AddExerciseToPlanAsync(1, 1, "user1");
            Assert.True(result);
            Assert.Single(context.WorkoutPlanExercises);
        }
        [Fact]
        public async Task RemoveExerciseFromPlanAsync_RemovesExercise()
        {
            using var context = GetDatabase();
            var plan = new WorkoutPlan
            {
                Name = "Push day",
                UserId = "user1"
            };
            var exercise = new Exercise
            {
                Name = "Bench press",
                MuscleGroup = "Chest",
                UserId = null
            };
            context.WorkoutPlans.Add(plan);
            context.Exercises.Add(exercise);
            await context.SaveChangesAsync();
            context.WorkoutPlanExercises.Add(new WorkoutPlanExercise
            {
                WorkoutPlanId = plan.Id,
                ExerciseId = exercise.Id,
                Order = 1
            });
            await context.SaveChangesAsync();
            var repository = new WorkoutPlanRepository(context);
            var exerciseRepository = new ExerciseRepository(context);
            var service = new WorkoutPlanService(repository, exerciseRepository);
            var result = await service.RemoveExerciseFromPlanAsync(plan.Id, exercise.Id, "user1");
            Assert.True(result);
            Assert.Empty(context.WorkoutPlanExercises);
        }
    }
}
