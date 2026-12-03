using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using LetsGoLetsGetJacked.Models;
namespace LetsGoLetsGetJacked.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<Exercise> Exercises { get; set; }
        public DbSet<WorkoutSession> WorkoutSessions { get; set; }
        public DbSet<WorkoutSet> WorkoutSets { get; set; }
        public DbSet<WorkoutPlan> WorkoutPlans { get; set; }
        public DbSet<WorkoutPlanExercise> WorkoutPlanExercises { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<WorkoutPlanExercise>()
                .HasOne(wpe => wpe.WorkoutPlan)
                .WithMany()
                .HasForeignKey(wpe => wpe.WorkoutPlanId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<WorkoutPlanExercise>()
                .HasOne(wpe => wpe.Exercise)
                .WithMany()
                .HasForeignKey(wpe => wpe.ExerciseId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
