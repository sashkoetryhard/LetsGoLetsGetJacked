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
        [Fact]
        public async Task AddAsync_AddsExercise()
        {
            using var context = GetDatabase();
            var repository = new ExerciseRepository(context);
            var service = new ExerciseService(repository);
            var exercise = new Exercise
            {
                Name = "Bench Press",
                MuscleGroup = "Chest",
                UserId = null
            };
            await service.AddAsync(exercise);
            Assert.Single(context.Exercises);
            Assert.Equal("Bench Press", context.Exercises.First().Name);
        }
        [Fact]
        public async Task GetByIdAsync_ReturnsCorrectExercise()
        {
            using var context = GetDatabase();
            var exercise = new Exercise
            {
                Name = "Squat",
                MuscleGroup = "Legs",
                UserId = null
            };
            context.Exercises.Add(exercise);
            await context.SaveChangesAsync();
            var repository = new ExerciseRepository(context);
            var service = new ExerciseService(repository);
            var result = await service.GetByIdAsync(exercise.Id);
            Assert.NotNull(result);
            Assert.Equal("Squat", result.Name);
            Assert.Equal("Legs", result.MuscleGroup);
        }
        [Fact]
        public async Task UpdateAsync_UpdatesExercise()
        {
            using var context = GetDatabase();
            var exercise = new Exercise
            {
                Name = "Squat",
                MuscleGroup = "Legs",
                UserId = null
            };
            context.Exercises.Add(exercise);
            await context.SaveChangesAsync();
            var repository = new ExerciseRepository(context);
            var service = new ExerciseService(repository);
            exercise.Name = "Front Squat";
            await service.UpdateAsync(exercise);
            var result = await context.Exercises.FindAsync(exercise.Id);
            Assert.NotNull(result);
            Assert.Equal("Front Squat", result.Name);
        }
        [Fact]
        public async Task DeleteAsync_RemovesExercise()
        {
            using var context = GetDatabase();
            var exercise = new Exercise
            {
                Name = "Bench Press",
                MuscleGroup = "Chest",
                UserId = null
            };
            context.Exercises.Add(exercise);
            await context.SaveChangesAsync();
            var repository = new ExerciseRepository(context);
            var service = new ExerciseService(repository);
            await service.DeleteAsync(exercise);
            Assert.Empty(context.Exercises);
        }
        [Fact]
        public async Task GetUserPlansAsync_ReturnsEmptyListWhenUserHasNoPlans()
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
            var result = await service.GetUserPlansAsync("user2");
            Assert.Empty(result);
        }
        [Fact]
        public async Task AddExerciseToPlanAsync_RejectsAnotherUsersPlan()
        {
            using var context = GetDatabase();
            context.WorkoutPlans.Add(new WorkoutPlan
            {
                Name = "Push day",
                UserId = "user1"
            });
            context.Exercises.Add(new Exercise
            {
                Name = "Bench Press",
                MuscleGroup = "Chest",
                UserId = null
            });
            await context.SaveChangesAsync();
            var repository = new WorkoutPlanRepository(context);
            var exerciseRepository = new ExerciseRepository(context);
            var service = new WorkoutPlanService(repository, exerciseRepository);
            var result = await service.AddExerciseToPlanAsync(1, 1, "user2");
            Assert.False(result);
            Assert.Empty(context.WorkoutPlanExercises);
        }
        [Fact]
        public async Task RemoveExerciseFromPlanAsync_RejectsAnotherUsersPlan()
        {
            using var context = GetDatabase();
            var plan = new WorkoutPlan
            {
                Name = "Push day",
                UserId = "user1"
            };
            var exercise = new Exercise
            {
                Name = "Bench Press",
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
            var result = await service.RemoveExerciseFromPlanAsync(plan.Id, exercise.Id, "user2");
            Assert.False(result);
            Assert.Single(context.WorkoutPlanExercises);
        }
        [Fact]
        public async Task AddExerciseToPlanAsync_RejectsNonexistentExercise()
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
            var result = await service.AddExerciseToPlanAsync(1, 999, "user1");
            Assert.False(result);
            Assert.Empty(context.WorkoutPlanExercises);
        }
        [Fact]
        public async Task GetByIdAsync_ReturnsNullForNonexistentExercise()
        {
            using var context = GetDatabase();
            var repository = new ExerciseRepository(context);
            var service = new ExerciseService(repository);
            var result = await service.GetByIdAsync(999);
            Assert.Null(result);
        }
        [Fact]
        public async Task GetAllAsync_ReturnsAllExercises()
        {
            using var context = GetDatabase();
            context.Exercises.AddRange(
                new Exercise
                {
                    Name = "Bench Press",
                    MuscleGroup = "Chest"
                },
                new Exercise
                {
                    Name = "Squat",
                    MuscleGroup = "Legs"
                },
                new Exercise
                {
                    Name = "Lat Pulldown",
                    MuscleGroup = "Back"
                }
            );
            await context.SaveChangesAsync();
            var repository = new ExerciseRepository(context);
            var service = new ExerciseService(repository);
            var result = await service.GetAllAsync();
            Assert.Equal(3, result.Count);
        }
        [Fact]
        public async Task DeleteAsync_OnlyRemovesSelectedExercise()
        {
            using var context = GetDatabase();
            var exercise1 = new Exercise
            {
                Name = "Bench Press",
                MuscleGroup = "Chest"
            };
            var exercise2 = new Exercise
            {
                Name = "Squat",
                MuscleGroup = "Legs"
            };
            context.Exercises.AddRange(exercise1, exercise2);
            await context.SaveChangesAsync();
            var repository = new ExerciseRepository(context);
            var service = new ExerciseService(repository);
            await service.DeleteAsync(exercise1);
            var remainingExercises = await context.Exercises.ToListAsync();
            Assert.Single(remainingExercises);
            Assert.Equal("Squat", remainingExercises[0].Name);
        }
    }
}
